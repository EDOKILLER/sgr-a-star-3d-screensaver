// Sgr A* in 3D - salvaschermo per Windows (versione 1.0)
// (c) 2026 Edoardo Battistel - licenza BSD 3-Clause
//
// Un salvaschermo di Windows e' un programma .scr che Windows avvia con:
//   /s        mostra il salvaschermo
//   /c        impostazioni   (qui: una finestra con le spiegazioni)
//   /p HWND   anteprima nella finestra delle impostazioni (qui: niente)
// Questo programma apre la scena di Sgr A* (pagina HTML accanto al .scr) in Microsoft Edge
// in modalita' «kiosk» a schermo intero, con un profilo separato, e la chiude al primo
// movimento del mouse o tasto (GetLastInputInfo di Windows: conta solo l'input vero).
// Si compila con il compilatore C# che c'e' gia' in Windows (.NET Framework 4): vedi installa.bat.
// Scritto in C# 5 (niente sintassi nuova) perche' quel compilatore e' vecchio.

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Sgr A* in 3D - salvaschermo")]
[assembly: System.Reflection.AssemblyDescription("Il buco nero al centro della Galassia, le stelle S e le loro orbite")]
[assembly: System.Reflection.AssemblyCopyright("(c) 2026 Edoardo Battistel")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

static class Salvaschermo
{
    const string VERSIONE = "1.0";
    const string PAGINA = "sgr_a_salvaschermo.html";
    const double SECONDI_DI_GRAZIA = 3.0;   // mentre Edge compare non si guarda l'input

    [StructLayout(LayoutKind.Sequential)]
    struct LASTINPUTINFO
    {
        public uint cbSize;
        public uint dwTime;
    }

    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref LASTINPUTINFO info);

    static uint UltimoInput()
    {
        LASTINPUTINFO l = new LASTINPUTINFO();
        l.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
        if (!GetLastInputInfo(ref l)) return 0;
        return l.dwTime;
    }

    static string Cartella()
    {
        return Path.GetDirectoryName(Application.ExecutablePath);
    }

    static void Registra(string testo)
    {
        try
        {
            File.AppendAllText(Path.Combine(Cartella(), "salvaschermo.log"),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + testo + Environment.NewLine, Encoding.UTF8);
        }
        catch (Exception) { }
    }

    [STAThread]
    static int Main(string[] argomenti)
    {
        // Windows passa «/s», «/S», «/c», «/c:1234», «/p 1234» o «/p:1234»
        string a = argomenti.Length > 0 ? argomenti[0].Trim().ToLowerInvariant() : "/c";
        if (a.StartsWith("/p")) return 0;
        if (a.StartsWith("/c") || a.Length == 0)
        {
            Impostazioni();
            return 0;
        }
        if (!a.StartsWith("/s")) { Impostazioni(); return 0; }

        bool nuovo;
        using (Mutex m = new Mutex(true, "SgrA3D-Salvaschermo-Edoardo", out nuovo))
        {
            if (!nuovo) return 0;      // gia' acceso
            return Mostra();
        }
    }

    static void Impostazioni()
    {
        MessageBox.Show(
            "Sgr A* in 3D - salvaschermo " + VERSIONE + "\n\n" +
            "Mostra il buco nero al centro della Via Lattea con il gas che gli gira intorno, " +
            "le stelle S, le loro orbite vere e i nomi. Si chiude muovendo il mouse o premendo un tasto.\n\n" +
            "Dopo quanti minuti parte: si sceglie qui sotto nella finestra «Impostazioni screen saver» " +
            "di Windows (casella «Attendi»).\n\n" +
            "Serve Microsoft Edge (c'e' gia' in Windows 11) oppure Google Chrome.\n" +
            "Registro: " + Path.Combine(Cartella(), "salvaschermo.log") + "\n\n" +
            "(c) 2026 Edoardo Battistel",
            "Sgr A* in 3D - salvaschermo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    static string TrovaBrowser()
    {
        string[] basi = new string[] {
            Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
            Environment.GetEnvironmentVariable("ProgramFiles"),
            Environment.GetEnvironmentVariable("LOCALAPPDATA")
        };
        string[] relativi = new string[] {
            @"Microsoft\Edge\Application\msedge.exe",
            @"Google\Chrome\Application\chrome.exe"
        };
        foreach (string r in relativi)
            foreach (string b in basi)
            {
                if (string.IsNullOrEmpty(b)) continue;
                string p = Path.Combine(b, r);
                if (File.Exists(p)) return p;
            }
        return null;
    }

    static int Mostra()
    {
        string pagina = Path.Combine(Cartella(), PAGINA);
        if (!File.Exists(pagina))
        {
            Registra("manca la pagina " + pagina);
            return 1;
        }
        string browser = TrovaBrowser();
        if (browser == null)
        {
            Registra("non trovo ne' Microsoft Edge ne' Google Chrome");
            return 1;
        }
        string profilo = Path.Combine(Cartella(), "profilo-browser");
        Directory.CreateDirectory(profilo);
        string url = new Uri(pagina).AbsoluteUri;
        string arg = "--kiosk \"" + url + "\" --edge-kiosk-type=fullscreen --no-first-run --no-default-browser-check " +
                     "--disable-features=Translate --hide-crash-restore-bubble --disable-session-crashed-bubble --user-data-dir=\"" + profilo + "\"";
        ProcessStartInfo psi = new ProcessStartInfo(browser, arg);
        psi.UseShellExecute = false;
        Process p;
        try { p = Process.Start(psi); }
        catch (Exception e)
        {
            Registra("non riesco ad avviare " + browser + ": " + e.Message);
            return 1;
        }
        Registra("salvaschermo aperto con " + Path.GetFileName(browser));

        DateTime inizio = DateTime.Now;
        uint riferimento = UltimoInput();
        string motivo = "";
        while (true)
        {
            Thread.Sleep(200);
            double secondi = (DateTime.Now - inizio).TotalSeconds;
            if (p.HasExited) { motivo = "il browser si e' chiuso da solo"; break; }
            uint ora = UltimoInput();
            if (secondi <= SECONDI_DI_GRAZIA) { riferimento = ora; continue; }
            if (ora != riferimento) { motivo = "mouse o tastiera"; break; }
        }
        Chiudi(p);
        Registra("salvaschermo chiuso dopo " + ((int)(DateTime.Now - inizio).TotalSeconds) + " s: " + motivo);
        return 0;
    }

    static void Chiudi(Process p)
    {
        try
        {
            if (!p.HasExited)
            {
                // tutto l'albero dei processi del browser (solo quelli avviati qui, con il profilo separato)
                ProcessStartInfo k = new ProcessStartInfo("taskkill", "/F /T /PID " + p.Id);
                k.UseShellExecute = false;
                k.CreateNoWindow = true;
                Process tk = Process.Start(k);
                tk.WaitForExit(5000);
            }
        }
        catch (Exception e) { Registra("chiusura: " + e.Message); }
    }
}
