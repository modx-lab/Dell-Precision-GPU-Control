using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using WF = System.Windows.Forms;

// Обновление через GitHub Releases
static class Updater
{
    public const string Releases = "https://github.com/modx-lab/Dell-Precision-GPU-Control/releases/";
    const string Api = "https://api.github.com/repos/modx-lab/Dell-Precision-GPU-Control/releases/latest";
    const string AssetName = "Dell.Precision.GPU.Control.exe";
    const int MaxSize = 64 * 1024 * 1024;

    [DataContract]
    internal class Release
    {
        [DataMember] public string tag_name { get; set; }
        [DataMember] public bool draft { get; set; }
        [DataMember] public bool prerelease { get; set; }
        [DataMember] public Asset[] assets { get; set; }
        public Version Version;
        public Asset File;
    }

    [DataContract]
    internal class Asset
    {
        [DataMember] public string name { get; set; }
        [DataMember] public string digest { get; set; }
        [DataMember] public long size { get; set; }
        [DataMember] public string state { get; set; }
    }

    static HttpWebResponse Request(string url)
    {
        var request = (HttpWebRequest)WebRequest.Create(url);
        request.UserAgent = "Dell-Precision-GPU-Control";
        request.Timeout = request.ReadWriteTimeout = 15000;
        request.AllowAutoRedirect = false;
        return (HttpWebResponse)request.GetResponse();
    }

    internal static Release Parse(Stream json)
    {
        var release = (Release)new DataContractJsonSerializer(typeof(Release)).ReadObject(json);
        Version version;
        if (release == null || release.draft || release.prerelease || string.IsNullOrEmpty(release.tag_name) ||
            !Version.TryParse(release.tag_name.Substring(1), out version) || version.Build < 0 ||
            release.tag_name != "v" + version.ToString(3)) throw new InvalidDataException();
        release.Version = version;
        if (release.assets != null)
            release.File = release.assets.FirstOrDefault(a => a != null && a.name == AssetName &&
                a.state == "uploaded" && a.size > 0 && a.size <= MaxSize &&
                a.digest != null && a.digest.StartsWith("sha256:", StringComparison.Ordinal) &&
                a.digest.Length == 71 && a.digest.Skip(7).All(Uri.IsHexDigit));
        return release;
    }

    public static Release Latest()
    {
        using (var response = Request(Api))
        {
            if (response.StatusCode != HttpStatusCode.OK || response.ContentLength > 1024 * 1024)
                throw new InvalidDataException();
            using (var json = response.GetResponseStream()) return Parse(json);
        }
    }

    // Размер и SHA-256
    static void Verify(Stream stream, Asset asset)
    {
        if (stream.Length != asset.size) throw new InvalidDataException();
        stream.Position = 0;
        using (var sha = SHA256.Create())
        {
            string digest = "sha256:" + BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
            if (!digest.Equals(asset.digest,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException();
        }
    }

    internal static void Download(Release release, Stream output)
    {
        string url = Releases + "download/" + release.tag_name + "/" + AssetName;
        for (int i = 0; i < 4; i++)
        using (var response = Request(url))
        {
            if (response.StatusCode != HttpStatusCode.OK)
            {
                Uri next;
                if (!Uri.TryCreate(response.Headers["Location"], UriKind.Absolute, out next) ||
                    next.Scheme != Uri.UriSchemeHttps || !next.IsDefaultPort || next.UserInfo != "" ||
                    (next.Host != "release-assets.githubusercontent.com" && next.Host != "objects.githubusercontent.com"))
                    throw new InvalidDataException();
                url = next.AbsoluteUri;
                continue;
            }
            using (var input = response.GetResponseStream())
            {
                byte[] buffer = new byte[65536];
                int n;
                while ((n = input.Read(buffer,0,buffer.Length)) > 0)
                {
                    if (output.Length + n > release.File.size) throw new InvalidDataException();
                    output.Write(buffer,0,n);
                }
            }
            output.Flush();
            Verify(output,release.File);
            return;
        }
        throw new InvalidDataException();
    }

    // Адрес и путь не берутся из аргументов программы
    public static void Install(Release release)
    {
        var current = Assembly.GetExecutingAssembly().GetName();
        if (release.File == null || release.Version <= new Version(current.Version.ToString(3)))
            throw new InvalidDataException();
        string exe = Assembly.GetExecutingAssembly().Location;
        string suffix = Guid.NewGuid().ToString("N");
        string staged = exe + "." + suffix + ".tmp";
        string backup = exe + ".v" + current.Version.ToString(3) + "." + suffix.Substring(0,8) + ".bak";
        bool created = false;
        try
        {
            using (var stream = new FileStream(staged,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None))
            {
                created = true;
                Download(release,stream);
            }
            using (var check = File.OpenRead(staged))
            {
                Verify(check,release.File);
                AssemblyName candidate = AssemblyName.GetAssemblyName(staged);
                if (candidate.Name != current.Name || candidate.Version.ToString(3) != release.Version.ToString())
                    throw new InvalidDataException();
            }
            // Windows разрешает переименовать запущенный файл
            File.Move(exe,backup);
            bool moved = false;
            try
            {
                File.Move(staged,exe);
                moved = true;
                created = false;
                using (var locked = File.OpenRead(exe))
                {
                    Verify(locked,release.File);
                    using (var child = Process.Start(new ProcessStartInfo(exe,
                        "--after-update " + Process.GetCurrentProcess().Id) { UseShellExecute=false }))
                    {
                        if (child == null || child.WaitForExit(500)) throw new IOException();
                    }
                }
            }
            catch
            {
                if (moved) { File.Move(exe,staged); created = true; }
                File.Move(backup,exe);
                throw;
            }
        }
        finally
        {
            if (created) try { File.Delete(staged); } catch (IOException) { }
        }
    }

    // Ждёт завершения старой версии
    public static bool WaitForRestart(string[] args)
    {
        if (args.Length != 2 || args[0] != "--after-update") return true;
        int id;
        if (!int.TryParse(args[1], out id) || id <= 0) return false;
        try { using (var parent = Process.GetProcessById(id)) return parent.WaitForExit(30000); }
        catch (ArgumentException) { return true; }
    }
}

partial class Ui
{
    readonly DispatcherTimer updateTimer = new DispatcherTimer { Interval = TimeSpan.FromDays(1) };
    Updater.Release available;
    bool checking, installing, initialized;
    string updateMessage;
    int checkGeneration;

    void SetupUpdates()
    {
        var toggle = F<CheckBox>("AutoUpdates");
        toggle.IsChecked = Sys.Read("AutoUpdates",1) != 0;
        toggle.Click += delegate {
            bool enabled = toggle.IsChecked == true;
            SaveOption("AutoUpdates",enabled ? 1 : 0);
            if (enabled) StartUpdateChecks();
            else { updateTimer.Stop(); checkGeneration++; }
        };
        updateTimer.Tick += async delegate { await CheckUpdates(true); };
        F<Button>("Updates").Click += async delegate { if (CanInstall) await InstallUpdate(); else await CheckUpdates(false); };
        F<Button>("Release").Click += delegate {
            try { Process.Start(Updater.Releases + "latest"); }
            catch (System.ComponentModel.Win32Exception e) { Say(e.Message); }
        };
        tray.BalloonTipClicked += delegate { Open(); ShowPage("Page"); F<ScrollViewer>("Scroll").ScrollToBottom(); };
        win.Closing += delegate(object sender, System.ComponentModel.CancelEventArgs e) {
            if (installing) e.Cancel = true;
        };
    }

    async void StartUpdateChecks()
    {
        if (F<CheckBox>("AutoUpdates").IsChecked != true) return;
        updateTimer.Start();
        await CheckUpdates(true);
    }

    bool CanInstall { get { return available != null && available.File != null; } }

    void DisplayUpdate()
    {
        string text = L.T("Установлена версия ") + CurrentVersion;
        if (updateMessage != null) text = L.T(updateMessage);
        else if (available != null) text = L.T("Доступна версия ") + available.Version;
        F<TextBlock>("UpdateStatus").Text = text;
        F<Button>("Updates").IsEnabled = !checking && !installing;
        F<Button>("Updates").Content = L.T(CanInstall ? "Обновить и перезапустить" : "Проверить");
        F<TextBlock>("cUpdate").SetResourceReference(TextBlock.ForegroundProperty,available != null && updateMessage == null ? "Accent" : "Fg");
        F<Button>("Gear").ToolTip = available == null ? L.T("Настройки") : L.T("Доступна версия ") + available.Version;
        F<Button>("Gear").SetResourceReference(Control.ForegroundProperty,available == null ? "Fg" : "Accent");
        if (available != null && page == "Page" && !Classic)
            F<ScrollViewer>("Scroll").ScrollToBottom();
    }

    async Task CheckUpdates(bool automatic)
    {
        if (checking || installing) return;
        int generation = checkGeneration;
        checking = true;
        if (!automatic) updateMessage = "Проверка…";
        DisplayUpdate();
        try
        {
            var latest = await Task.Run(() => Updater.Latest());
            if (automatic && generation != checkGeneration) return;
            bool notify = available == null || latest.Version > available.Version;
            available = latest.Version > CurrentVersion ? latest : null;
            updateMessage = available == null && !automatic ? "Обновлений нет" : null;
            if (automatic && available != null && notify)
                tray.ShowBalloonTip(5000,"Dell Precision GPU Control",
                    L.T("Доступна версия ") + available.Version,WF.ToolTipIcon.Info);
        }
        catch (Exception)
        {
            if (!automatic) { available = null; updateMessage = "Не удалось проверить обновления"; }
        }
        finally { checking = false; DisplayUpdate(); }
    }

    async Task InstallUpdate()
    {
        if (installing || checking || available == null || available.File == null) return;
        if (working || boosting || starting || !initialized)
        {
            updateMessage = "Дождитесь завершения текущей операции";
            DisplayUpdate();
            return;
        }
        var selected = available;
        if (MessageBox.Show(win,L.T("Скачать обновление, заменить файл и перезапустить программу?") +
            "\n\nv" + CurrentVersion + " → v" + selected.Version + "\n" + Assembly.GetExecutingAssembly().Location,
            "Dell Precision GPU Control",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)
            != MessageBoxResult.Yes) return;
        if (working || boosting || starting || available != selected) return;
        installing = true;
        updateMessage = "Загрузка и проверка…";
        timer.Stop();
        win.IsEnabled = false;
        tray.ContextMenuStrip.Enabled = false;
        DisplayUpdate();
        try { await Task.Run(() => Updater.Install(selected)); }
        catch (Exception e)
        {
            installing = false;
            win.IsEnabled = true;
            tray.ContextMenuStrip.Enabled = true;
            if (ready) timer.Start();
            updateMessage = "Не удалось установить обновление";
            DisplayUpdate();
            Say(L.T(updateMessage) + ". " + e.Message);
            return;
        }
        installing = false;
        Quit();
    }
}
