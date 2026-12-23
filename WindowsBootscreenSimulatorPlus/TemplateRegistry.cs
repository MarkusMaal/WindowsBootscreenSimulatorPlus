using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;

namespace WindowsBootscreenSimulatorPlus
{
    public class TemplateRegistry
    {

        public TemplateRegistry(bool nonMain = false)
        {
            InitDefaultTemplates();
            if (!nonMain)
            {
                Program.LogLine("Initialized template registry");
                return;
            }
            Program.LogLine("Initialized secondary template registry");
        }

        private List<BootscreenTemplate> _templates = [];

        private static readonly JsonSerializerOptions JsonSerializerOptionIndented = new() { WriteIndented = true };

        public List<BootscreenTemplate> Templates => [.. _templates.Where(p => System.Windows.Application.Current == null || (!((App)System.Windows.Application.Current).UserPreferences?.Bools["Hide betas"] ?? false) || !p.GetBoolValue("Beta"))];

        public List<BootscreenTemplate> AllTemplates
        {
            get => _templates;
            set => _templates = value;
        }

        public static readonly List<string> BetaVariants = [
            "Multimedia Extensions Pre-Release",
            "Whistler build 2257",
            "Media Center Edition",
            "Tablet PC Edition",
            "Release Candidate",
            "Build 5308.6"
        ];

        public void InitDefaultTemplates()
        {
            _templates.Clear();

            var newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows1to2, "Windows 1.0 Beta");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Beta", "Premiere Edition"]
            });
            newTemplate.SetValue("Logo", ResourceTool.GetBinaryResource("Msft1.dat"), false);
            newTemplate.SetValue("Operating system", "Microsoft Windows");
            newTemplate.SetValue("Version", "   Beta Release");
            newTemplate.SetValue("Version (Premiere)", " Premiere Edition");
            newTemplate.SetValue("Copyright", "Copyright (c) Microsoft Corporation, 1985. All Rights Reserved.");
            newTemplate.SetValue("Trademark", "     Microsoft is a registered trademark of Microsoft Corp.");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 0xAA));
            newTemplate.SetValue("Foreground", Colors.White);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows1to2, "Windows 1.x");
            newTemplate.SetValue("Logo", ResourceTool.GetBinaryResource("Msft1.dat"), false);
            newTemplate.SetValue("Operating system", "Microsoft Windows");
            newTemplate.SetValue("Version", "  Version 1.01");
            newTemplate.SetValue("Copyright", "Copyright (c) Microsoft Corporation, 1985. All Rights Reserved.");
            newTemplate.SetValue("Trademark", "     Microsoft is a registered trademark of Microsoft Corp.");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 0xAA));
            newTemplate.SetValue("Foreground", Colors.White);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows1to2, "Windows 2.x");
            newTemplate.SetValue("Logo", ResourceTool.GetBinaryResource("Msft2.dat"), false);
            newTemplate.SetValue("Operating system", "Microsoft Windows");
            newTemplate.SetValue("Operating system (386)", "Microsoft Windows/386");
            newTemplate.SetValue("386 version", false);
            newTemplate.SetValue("Version", "   Version 2.03");
            newTemplate.SetValue("Copyright", "Copyright (c) Microsoft Corporation, 1987. All Rights Reserved.");
            newTemplate.SetValue("Trademark", "     Microsoft is a registered trademark of Microsoft Corp.");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 0xAA));
            newTemplate.SetValue("Foreground", Colors.White);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows1to2, "Windows 3.0 Beta (Build 33)");
            newTemplate.SetValue("Logo", ResourceTool.GetBinaryResource("win3betasplash.dat"), false);
            newTemplate.SetValue("Operating system", "We Believe in Magic!");
            newTemplate.SetValue("Copyright", "Copyright (c) Microsoft Corporation, 1989. All Rights Reserved.");
            newTemplate.SetValue("Trademark", "     Microsoft is a registered trademark of Microsoft Corp.");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 0xAA));
            newTemplate.SetValue("Foreground", Colors.White);
            newTemplate.SetValue("Version", "");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Version");
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows3, "Windows 3.0");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["3.0", "3.0A", "Multimedia Extensions", "Multimedia Extensions Pre-Release"]
            });
            newTemplate.SetValue("Graphic (3.0)", ResourceTool.GetBinaryResource("Win30rc6boot.png"), true);
            newTemplate.SetValue("Graphic (3.0A)", ResourceTool.GetBinaryResource("Win3A.png"), true);
            newTemplate.SetValue("Graphic (Multimedia Extensions Pre-Release)", ResourceTool.GetBinaryResource("Win3_MME_Pre.png"), true);
            newTemplate.SetValue("Graphic (Multimedia Extensions)", ResourceTool.GetBinaryResource("Win3_MME.png"), true);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows3, "Windows 3.1x Beta");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Build 26", "Beta 1", "Beta 2", "Final Beta", "Final Beta, Build 57", "Incremental Beta", "3.11 Beta"]
            });
            newTemplate.SetValue("Graphic (Build 26)", ResourceTool.GetBinaryResource("Win31_Build26.png"), true);
            newTemplate.SetValue("Graphic (Beta 1)", ResourceTool.GetBinaryResource("Win31_Beta1.png"), true);
            newTemplate.SetValue("Graphic (Beta 2)", ResourceTool.GetBinaryResource("Win31_Beta2.png"), true);
            newTemplate.SetValue("Graphic (Final Beta)", ResourceTool.GetBinaryResource("Win31_Final_Beta.png"), true);
            newTemplate.SetValue("Graphic (Final Beta, Build 57)", ResourceTool.GetBinaryResource("Win31_Build57.png"), true);
            newTemplate.SetValue("Graphic (Incremental Beta)", ResourceTool.GetBinaryResource("Win31_Incremental_Beta.png"), true);
            newTemplate.SetValue("Graphic (3.11 Beta)", ResourceTool.GetBinaryResource("Win311_Beta.png"), true);
            newTemplate.SetValue("Background", Colors.Black);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows3, "Windows 3.1x");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["3.1", "3.11", "3.1 for Workgroups", "3.11 for Workgroups", "Pen Computing"]
            });
            newTemplate.SetValue("Graphic (3.1)", ResourceTool.GetBinaryResource("win31.bmp"), true);
            newTemplate.SetValue("Graphic (3.11)", ResourceTool.GetBinaryResource("win311.png"), true);
            newTemplate.SetValue("Graphic (3.1 for Workgroups)", ResourceTool.GetBinaryResource("wfw31.png"), true);
            newTemplate.SetValue("Graphic (3.11 for Workgroups)", ResourceTool.GetBinaryResource("wfw311.png"), true);
            newTemplate.SetValue("Graphic (Pen Computing)", ResourceTool.GetBinaryResource("wfpc.png"), true);
            newTemplate.SetValue("Background", Colors.Black);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.PaletteCycleSimulator, "Windows Chicago");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Build 58s", "Beta 2", "Final Beta", "Build 405"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Chicago58sBoot.bmp"), true);
            newTemplate.SetValue("Graphic (Beta 2)", ResourceTool.GetBinaryResource("Memphis Beta 1.bmp"), true);
            newTemplate.SetValue("Graphic (Final Beta)", ResourceTool.GetBinaryResource("Win95FinalBeta.bmp"), true);
            newTemplate.SetValue("Graphic (Build 405)", ResourceTool.GetBinaryResource("Win95b405.bmp"), true);
            newTemplate.SetValue("Chicago", true);
            newTemplate.HideValue("Chicago");
            newTemplate.SetValue("Frame delay (ms)", 150);
            newTemplate.SetValue("Final beta frame delay (ms)", 100);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows9x, "Windows 95");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Win95Boot.png"), true);
            newTemplate.SetValue("Graphic (Plus)", ResourceTool.GetBinaryResource("Win95Plus.png"), true);
            newTemplate.SetValue("Graphic (IE)", ResourceTool.GetBinaryResource("Win95OSR2.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slit95.png"), true);
            newTemplate.SetValue("Slit (alternate)", ResourceTool.GetBinaryResource("slit.png"), true);
            newTemplate.SetValue("Invert", true);
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Standard", "Plus", "Internet Explorer"]
            });
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.PaletteCycleSimulator, "Windows 95 (first boot)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("win95setup.dat"), true);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsNT, "Windows NT 3.1");
            newTemplate.SetValue("OS information", "Microsoft (R) Windows NT (TM) Version 3.1 [{0} Kb Memory]");
            newTemplate.SetValue("Computer information", "");
            newTemplate.HideValue("Computer information");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 160));
            newTemplate.SetValue("Foreground", Color.FromArgb(255, 170, 170, 170));
            newTemplate.SetValue("Caret", true);
            newTemplate.HideValue("Caret");
            newTemplate.Progressors.Remove("Dots progress");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsNT, "Windows NT 3.5");
            newTemplate.SetValue("OS information", "Microsoft (R) Windows NT (TM) Version 3.50 (Build 807)");
            newTemplate.SetValue("Computer information", "1 System Processor [{0} Kb Memory]");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 160));
            newTemplate.SetValue("Foreground", Color.FromArgb(255, 170, 170, 170));
            newTemplate.SetValue("Caret", true);
            newTemplate.HideValue("Caret");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsNT, "Windows NT 3.51");
            newTemplate.SetValue("OS information", "Microsoft (R) Windows NT (TM) Version 3.51 (Build 1057)");
            newTemplate.SetValue("Computer information", "1 System Processor [{0} Kb Memory]");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 160));
            newTemplate.SetValue("Foreground", Color.FromArgb(255, 170, 170, 170));
            newTemplate.SetValue("Caret", true);
            newTemplate.HideValue("Caret");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsNT, "Windows NT 4");
            newTemplate.SetValue("OS information", "Microsoft (R) Windows NT (TM) Version 4.0 (Build 1381: Service Pack 4).");
            newTemplate.SetValue("Computer information", "1 System Processor [{0} MB Memory]");
            newTemplate.SetValue("Background", Color.FromArgb(255, 0, 0, 160));
            newTemplate.SetValue("Foreground", Color.FromArgb(255, 170, 170, 170));
            for (int i = 0; i < 3; i++)
            {
                newTemplate.PushProgressorValue("Dots progress", Program.RNG.Next(0, 100));
            }
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.PaletteCycleSimulator, "Windows Memphis");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Developer Release", "Beta 1", "Beta 2", "Beta 2.1", "Beta 3"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Memphis Developer Release.bmp"), true);
            newTemplate.SetValue("Graphic (Beta 1)", ResourceTool.GetBinaryResource("Memphis Beta 1.bmp"), true);
            newTemplate.SetValue("Graphic (Beta 2)", ResourceTool.GetBinaryResource("Memphis Beta 2.bmp"), true);
            newTemplate.SetValue("Graphic (Beta 2.1)", ResourceTool.GetBinaryResource("Memphis Beta 2.1.bmp"), true);
            newTemplate.SetValue("Graphic (Beta 3)", ResourceTool.GetBinaryResource("Memphis Beta 3.bmp"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows9x, "Windows 98");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Windows-98-4.10.1998-Boot.png"), true);
            newTemplate.SetValue("Graphic (Plus)", ResourceTool.GetBinaryResource("Win98Plus.png"), true);
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Standard", "Plus"]
            });
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slit.png"), true);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows9x, "Windows Millennium (Beta)");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 1,
                Values = ["Beta 1", "Beta 2"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("WindowsMEBeta2Boot.png"), true);
            newTemplate.SetValue("Graphic (Beta 1)", ResourceTool.GetBinaryResource("WindowsMEBeta1Boot.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slit.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows9x, "Windows ME");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Windows-ME-4.90.3000-Boot.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slit.png"), true);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows2000, "Windows NT 5.0 (Beta 1)");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Workstation", "Server"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("WinNT_5_IDR.png"), true);
            newTemplate.SetValue("Graphic (server)", ResourceTool.GetBinaryResource("WinNT_5_IDR_Server.png"), true);
            newTemplate.SetValue("Progress", Color.FromRgb(0x30, 0x30, 0x98));
            newTemplate.SetValue("Background", Color.FromRgb(0x0, 0x80, 0x80));
            newTemplate.SetValue("ProgressL", 283);
            newTemplate.SetValue("ProgressT", 326);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("ProgressL");
            newTemplate.HideValue("ProgressT");
            newTemplate.HideValue("Graphic (Bottom)");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows2000, "Windows NT 5.0 (Beta 2)");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Workstation", "Server"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("WinNT_5_B2_Workstation.png"), true);
            newTemplate.SetValue("Graphic (server)", ResourceTool.GetBinaryResource("WinNT_5_B2_Server.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slitnt5.png"), true);
            newTemplate.SetValue("Progress", Color.FromRgb(0x30, 0x30, 0x98));
            newTemplate.SetValue("Background", Color.FromRgb(0x38, 0x6C, 0xA4));
            newTemplate.SetValue("ProgressL", 283);
            newTemplate.SetValue("ProgressT", 326);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("ProgressL");
            newTemplate.HideValue("ProgressT");
            newTemplate.SetValue("AnimateBar", true);
            newTemplate.HideValue("AnimateBar");
            newTemplate.SetValue("Frame step (pixels)", 1);
            newTemplate.HideValue("Graphic (Bottom)");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows2000, "Windows NT 5.0 (Beta 3)");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Professional (2000)", "Server (2000)"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Win2K_B3_Professional.png"), true);
            newTemplate.SetValue("Graphic (server)", ResourceTool.GetBinaryResource("Win2K_B3_Server.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slitnt5.png"), true);
            newTemplate.SetValue("Slit (server)", ResourceTool.GetBinaryResource("slitnt5srv.png"), true);
            newTemplate.SetValue("Progress", Color.FromRgb(0x30, 0x30, 0x98));
            newTemplate.SetValue("Background", Color.FromRgb(0x38, 0x6C, 0xA4));
            newTemplate.SetValue("ProgressL", 283);
            newTemplate.SetValue("ProgressT", 326);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("ProgressL");
            newTemplate.HideValue("ProgressT");
            newTemplate.SetValue("AnimateBar", true);
            newTemplate.HideValue("AnimateBar");
            newTemplate.SetValue("Frame step (pixels)", 2);
            newTemplate.HideValue("Graphic (Bottom)");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows2000, "Windows 2000");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Professional", "Server Family", "Whistler build 2257"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Windows-2000-Pro.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slit2k.png"), true);
            newTemplate.SetValue("Graphic (server)", ResourceTool.GetBinaryResource("Windows-2000-Server.png"), true);
            newTemplate.SetValue("Graphic (Whistler)", ResourceTool.GetBinaryResource("Whistler2257_BootScreen.png"), true);
            newTemplate.SetValue("Slit (server)", ResourceTool.GetBinaryResource("slit2kserver.png"), true);
            newTemplate.SetValue("Progress (Professional)", Color.FromArgb(0xFF, 0x00, 0x28, 0x9C));
            newTemplate.SetValue("Progress (Server)", Color.FromArgb(0xFF, 0x30, 0x30, 0x98));
            newTemplate.SetValue("Slit animation duration (ms)", 5000);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows2000, "Windows Neptune (Build 5111)");
            newTemplate.SetValue("Fast boot", false);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Neptune.png"), true);
            newTemplate.SetValue("Slit", ResourceTool.GetBinaryResource("slitneptune.png"), true);
            newTemplate.SetValue("Progress", Color.FromArgb(0xFF, 0x00, 0x48, 0xBF));
            newTemplate.SetValue("Progress (fast boot)", Color.FromArgb(0xFF, 0x69, 0xC6, 0x38));
            newTemplate.SetValue("Slit animation duration (ms)", 5000);
            newTemplate.SetValue("Beta", true);
            newTemplate.SetValue("Neptune", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Neptune");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsWhistler, "Windows Whistler (Beta 1)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("WhistlerBeta1.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("WhistlerHighlight.png"), true);
            newTemplate.SetValue("Throbber frame delay (ms)", 100);
            newTemplate.SetValue("Beta1", true);
            newTemplate.HideValue("Beta1");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsWhistler, "Windows Whistler (Build 2419)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Whistler2419-Boot.png"), true);
            newTemplate.SetValue("Simulate fade-in", true);
            newTemplate.SetValue("Simulate fade-out", true);
            newTemplate.SetValue("Fade-in frame delay (ms)", 100);
            newTemplate.SetValue("Fade-out frame delay (ms)", 50);
            newTemplate.SetValue("Segment frame delay (ms)", 50);
            newTemplate.SetValue("Segment fade offset (ms)", 120);
            newTemplate.SetValue("Segment (red)", Color.FromRgb(0xFA, 0x30, 0x0C));
            newTemplate.SetValue("Segment (green)", Color.FromRgb(0x67, 0xBE, 0x32));
            newTemplate.SetValue("Segment (blue)", Color.FromRgb(0x1C, 0x90, 0xC0));
            newTemplate.SetValue("Segment (yellow)", Color.FromRgb(0xED, 0xBF, 0x0E));
            newTemplate.SetValue("AltMode", true);
            newTemplate.HideValue("AltMode");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);
            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsWhistler, "Windows Whistler (Beta 2)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Whistler24282469Boot.png"), true);
            newTemplate.SetValue("Simulate fade-in", true);
            newTemplate.SetValue("Simulate fade-out", true);
            newTemplate.SetValue("Fade-in frame delay (ms)", 100);
            newTemplate.SetValue("Fade-out frame delay (ms)", 50);
            newTemplate.SetValue("Segment frame delay (ms)", 50);
            newTemplate.SetValue("Segment fade offset (ms)", 120);
            newTemplate.SetValue("Segment (red)", Color.FromRgb(0xFA, 0x30, 0x0C));
            newTemplate.SetValue("Segment (green)", Color.FromRgb(0x67, 0xBE, 0x32));
            newTemplate.SetValue("Segment (blue)", Color.FromRgb(0x1C, 0x90, 0xC0));
            newTemplate.SetValue("Segment (yellow)", Color.FromRgb(0xED, 0xBF, 0x0E));
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);
            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsWhistler, "Windows Whistler (Build 2474)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Whistler2474.png"), true);
            newTemplate.SetValue("Simulate fade-in", true);
            newTemplate.SetValue("Fade-in frame delay (ms)", 100);
            newTemplate.SetValue("Fade frame delay (ms)", 100);
            newTemplate.SetValue("Build2474", true);
            newTemplate.HideValue("Build2474");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);
            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows Whistler (Build 2481)");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Home Edition", "Professional"]
            });
            newTemplate.SetValue("Graphic (Home Edition)", ResourceTool.GetBinaryResource("Windows-XP-PreRelease-Home-Boot.png"), true);
            newTemplate.SetValue("Graphic (Professional)", ResourceTool.GetBinaryResource("Windows-XP-PreRelease-Professional-Boot.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("xp_blue_throbber.png"), true);
            newTemplate.SetValue("Throbber (olive)", ResourceTool.GetBinaryResource("xp_olive_throbber.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);
            

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows XP");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Windows-XP-SP2-Boot.png"), true);
            newTemplate.SetValue("Graphic (Home Edition)", ResourceTool.GetBinaryResource("Windows-XP-SP1-Home-Boot.png"), true);
            newTemplate.SetValue("Graphic (Professional)", ResourceTool.GetBinaryResource("Windows-XP-SP1-Professional-Boot.png"), true);
            newTemplate.SetValue("Graphic (Setup)", ResourceTool.GetBinaryResource("Windows-XP-Setup-Boot.png"), true);
            newTemplate.SetValue("Graphic (x64)", ResourceTool.GetBinaryResource("Windows-XP-x64-Boot.png"), true);
            newTemplate.SetValue("Graphic (64-bit)", ResourceTool.GetBinaryResource("Windows-XP-64-bit-Boot.png"), true);
            newTemplate.SetValue("Graphic (Tablet PC)", ResourceTool.GetBinaryResource("Windows-XP-TPC-Boot.png"), true);
            newTemplate.SetValue("Graphic (Media Center)", ResourceTool.GetBinaryResource("Windows-XP-MCE-Boot.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("xp_blue_throbber.png"), true);
            newTemplate.SetValue("Throbber (olive)", ResourceTool.GetBinaryResource("xp_olive_throbber.png"), true);
            newTemplate.SetValue("Throbber (silver)", ResourceTool.GetBinaryResource("xp_silver_throbber.png"), true);
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["Generic (SP2+)", "Home Edition (RTM/SP1)", "Professional (RTM/SP1)", "x64 Edition", "64-Bit Edition", "Setup/Hidden", "Media Center Edition", "Tablet PC Edition"]
            });
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows Server 2003");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Windows-2003-Server.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("xp_silver_throbber.png"), true);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows Longhorn (Milestone 5)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Longhorn4015.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("xp_blue_throbber.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows Longhorn (Milestone 6)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("LonghornM6.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("longhorn_orange_throbber.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows7BetaM3, "Windows Longhorn (Milestone 6 LDDM variant)");
            newTemplate.SetValue("Frame delay (ms)", 100);
            newTemplate.SetValue("Background", Colors.Black);
            newTemplate.SetValue("Progress", ResourceTool.GetBinaryResource("lh_ladm.png"), true);
            newTemplate.SetValue("Left", 308);
            newTemplate.SetValue("Top", 667);
            newTemplate.SetValue("Frame count", 216);
            newTemplate.SetValue("Frame width", 410);
            newTemplate.SetValue("Frame height", 50);
            newTemplate.SetValue("Initial delay (ms)", 0);
            newTemplate.SetValue("Loop start frame", 0);
            newTemplate.SetValue("Loop end frame", 216);
            newTemplate.SetValue("Simulate fade-in", false);
            newTemplate.HideValue("Left");
            newTemplate.HideValue("Top");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Initial delay (ms)");
            newTemplate.HideValue("Loop start frame");
            newTemplate.HideValue("Loop end frame");
            newTemplate.HideValue("Simulate fade-in");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows Longhorn (Milestone 9)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("LonghornM9.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("vista_beta_throbber.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsXPVista, "Windows Vista (logoless)");
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["RTM", "Release Candidate", "Build 5308.6"]
            });
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("WindowsVista-RTM-Boot.png"), true);
            newTemplate.SetValue("Graphic (Beta)", ResourceTool.GetBinaryResource("WindowsVista-Beta-Boot.png"), true);
            newTemplate.SetValue("Graphic (RC)", ResourceTool.GetBinaryResource("WindowsVista-RC1-Boot.png"), true);
            newTemplate.SetValue("Throbber", ResourceTool.GetBinaryResource("vista_golden_throbber.png"), true);
            newTemplate.SetValue("Throbber (Beta)", ResourceTool.GetBinaryResource("vista_beta_throbber.png"), true);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsVistaOrb, "Windows Vista (logo)");
            newTemplate.SetValue("Logo 1", ResourceTool.GetBinaryResource("vista1.png"), true);
            newTemplate.SetValue("Logo 2", ResourceTool.GetBinaryResource("vista2.png"), true);
            newTemplate.SetValue("Logo 3", ResourceTool.GetBinaryResource("vista3.png"), true);
            newTemplate.SetValue("Logo 4", ResourceTool.GetBinaryResource("vista4.png"), true);
            newTemplate.SetValue("Startup sound", ResourceTool.GetBinaryResource("vistart.wav"), false);
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsVistaNative, "Windows Vista (aurora)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("vistahiberpng.png"), true);
            newTemplate.SetValue("Graphic (RTM)", ResourceTool.GetBinaryResource("vistartmaurora.png"), true);
            newTemplate.SetValue("Foreground", Colors.LightGray);
            newTemplate.SetValue("Startup text", "Starting Windows Vista");
            newTemplate.SetValue("Resuming text", "Resuming Windows...");
            newTemplate.SetValue("Resume from hibernation", false);
            newTemplate.SetValue("Progress bar", ResourceTool.GetBinaryResource("vistahiberbar.png"), true);
            newTemplate.SetValue("Progress bar (glow)", ResourceTool.GetBinaryResource("vista_fullw_glowbar.png"), true);
            newTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
            {
                SelectedIndex = 0,
                Values = ["RTM", "SP1/SP2"]
            });
            newTemplate.SetValue("Bottom text font", new BootscreenTemplate.TemplateFont
            {
                FontFamily = "Lucida Console",
                FontSize = 20,
            });
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsVistaNative, "Windows 7 Beta (Milestone 1)");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Windows7-6.1.6469-GUIBoot.png"), true);
            newTemplate.SetValue("Startup text", "");
            newTemplate.HideValue("Startup text");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows7BetaM2, "Windows 7 Beta (Milestone 2)");
            newTemplate.SetValue("Frame delay (ms)", 100);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Seven6608Background.png"), true);
            newTemplate.SetValue("Progress", ResourceTool.GetBinaryResource("Seven6608Progress.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows7BetaM3, "Windows 7 Beta (early Milestone 3)");
            newTemplate.SetValue("Frame delay (ms)", 100);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("Build6730Background.png"), true);
            newTemplate.SetValue("Progress", ResourceTool.GetBinaryResource("Build6730Throbber.png"), true);
            newTemplate.SetValue("Startup text", "Preparing system resources...");
            newTemplate.SetValue("Foreground", Colors.White);
            newTemplate.SetValue("Center text font", new BootscreenTemplate.TemplateFont
            {
                FontFamily = "Segoe UI",
                FontSize = 20,
            });
            newTemplate.SetValue("EarlyM3", true);
            newTemplate.HideValue("EarlyM3");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows7BetaM3, "Windows 7 Beta (late Milestone 3)");
            newTemplate.SetValue("Frame delay (ms)", 100);
            newTemplate.SetValue("Initial delay (ms)", 500);
            newTemplate.SetValue("Startup text", "Starting Windows...");
            newTemplate.SetValue("Copyright", "© Microsoft Corporation");
            newTemplate.SetValue("Background", Colors.Black);
            newTemplate.SetValue("Foreground", Colors.White);
            newTemplate.SetValue("Secondary", Colors.DimGray);
            newTemplate.SetValue("Frame count", 120);
            newTemplate.SetValue("Frame width", 225);
            newTemplate.SetValue("Frame height", 34);
            newTemplate.SetValue("Loop start frame", 60);
            newTemplate.SetValue("Loop end frame", 90);
            newTemplate.SetValue("Simulate fade-in", true);
            newTemplate.SetValue("Center text font", new BootscreenTemplate.TemplateFont
            {
                FontFamily = "Segoe UI Semilight",
                FontSize = 24,
            });
            newTemplate.SetValue("Copyright font", new BootscreenTemplate.TemplateFont
            {
                FontFamily = "Segoe UI",
                FontSize = 13.5,
            });
            newTemplate.SetValue("Progress", ResourceTool.GetBinaryResource("Seven6780Progress.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.Windows7, "Windows 7");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("activity_compressed.png"), true);
            newTemplate.SetValue("Initial delay (ms)", 5000);
            newTemplate.SetValue("Startup text", "Starting Windows");
            newTemplate.SetValue("Resuming text", "Resuming Windows");
            newTemplate.SetValue("Copyright", "© Microsoft Corporation");
            newTemplate.SetValue("Background", Colors.Black);
            newTemplate.SetValue("Foreground", Colors.White);
            newTemplate.SetValue("Secondary", Colors.DimGray);
            newTemplate.SetValue("Frame count", 105);
            newTemplate.SetValue("Frame width", 200);
            newTemplate.SetValue("Frame height", 200);
            newTemplate.SetValue("Center text font", new BootscreenTemplate.TemplateFont
            {
                FontFamily = "Segoe UI",
                FontSize = 24,
            });
            newTemplate.SetValue("Copyright font", new BootscreenTemplate.TemplateFont
            {
                FontFamily = "Segoe UI",
                FontSize = 14,
            });
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 8 Developer Preview (build 7985)");
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.HideValue("Enable BGRT");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("betta.png"), true);
            newTemplate.SetValue("Loading bar size", 118);
            newTemplate.SetValue("Progress bar offset", 105);
            newTemplate.SetValue("Logo size", 300);
            newTemplate.SetValue("Logo offset", 80);
            newTemplate.SetValue("BottomText", true);
            newTemplate.SetValue("DeveloperPreview", true);
            newTemplate.HideValue("DeveloperPreview");
            newTemplate.HideValue("BottomText");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = _templates[^1].Clone();
            newTemplate.SetValue("FriendlyName", "Windows 8 Developer Preview (build 7989)");
            newTemplate.SetValue("SmallBottomText", true);
            newTemplate.SetValue("BottomText", false);
            newTemplate.HideValue("SmallBottomText");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 8 Developer Preview (build 8102)");
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.HideValue("Enable BGRT");
            newTemplate.SetValue("Logo size", 402);
            newTemplate.SetValue("Logo offset", 285);
            newTemplate.SetValue("Loading bar size", 60);
            newTemplate.SetValue("Progress bar offset", 137);
            newTemplate.SetValue("DeveloperPreview", true);
            newTemplate.HideValue("DeveloperPreview");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("wdp.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows Server 2012 (build 7965)");
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.HideValue("Enable BGRT");
            newTemplate.SetValue("Logo size", 342);
            newTemplate.SetValue("Logo offset", 77);
            newTemplate.SetValue("Loading bar size", 100);
            newTemplate.SetValue("Progress bar offset", 131);
            newTemplate.SetValue("SmallBottomText", true);
            newTemplate.SetValue("DeveloperPreview", true);
            newTemplate.HideValue("DeveloperPreview");
            newTemplate.HideValue("SmallBottomText");
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("flat_flag.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 8 Consumer Preview");
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.HideValue("Enable BGRT");
            newTemplate.SetValue("Logo size", 238);
            newTemplate.SetValue("Logo offset", 203);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("betta_metro.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 8 Release Preview");
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.HideValue("Enable BGRT");
            newTemplate.SetValue("Logo size", 260);
            newTemplate.SetValue("Logo offset", 269);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("wintext.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 8.1 Beta");
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.HideValue("Enable BGRT");
            newTemplate.SetValue("Logo size", 150);
            newTemplate.SetValue("Logo offset", 207);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("betta_metro2.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 8.x/10");
            newTemplate.SetValue("Logo", Color.FromRgb(0x00, 0xCC, 0xFF));
            newTemplate.SetValue("Logo size", 150);
            _templates.Add(newTemplate);
            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 10 (OneCore-based editions)");
            newTemplate.SetValue("Logo", Color.FromRgb(0x00, 0xCC, 0xFF));
            newTemplate.SetValue("Logo size", 112);
            newTemplate.SetValue("Logo offset", 247);
            newTemplate.SetValue("Enable BGRT", true);
            newTemplate.SetValue("Graphic", ResourceTool.GetBinaryResource("oc.png"), true);
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            newTemplate.HideValue("Enable BGRT");
            newTemplate.HideValue("Logo");
            newTemplate.HideValue("Line thickness");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 10X");
            newTemplate.SetValue("Logo", Color.FromRgb(0x00, 0xCC, 0xFF));
            newTemplate.SetValue("Logo size", 150);
            newTemplate.SetValue("Modern loading bar", true);
            newTemplate.HideValue("Modern loading bar");
            newTemplate.SetValue("Beta", true);
            newTemplate.HideValue("Beta");
            _templates.Add(newTemplate);

            newTemplate = new BootscreenTemplate(BootscreenTemplate.Simulator.WindowsMetro, "Windows 11");
            newTemplate.SetValue("FlatLogo", true);
            newTemplate.HideValue("FlatLogo");
            newTemplate.SetValue("Logo gradient A", Color.FromRgb(0x14, 0x93, 0xDF));
            newTemplate.SetValue("Logo gradient B", Color.FromRgb(0x00, 0x77, 0xD3));
            newTemplate.SetValue("Modern loading bar", true);
            newTemplate.SetValue("Logo offset", 232);
            newTemplate.SetValue("Logo size", 130);
            _templates.Add(newTemplate);
        }

        public string[] GetTemplates() => [.. Templates.Select(p => p.GetStringValue("FriendlyName"))];

        public void Simulate(int idx, Window? parent) => Templates[idx].Show(parent);

        public string Serialize(bool indent) => JsonSerializer.Serialize(_templates, indent ? JsonSerializerOptionIndented : JsonSerializerOptions.Default);

        public void Deserialize(string jsonData)
        {
            _templates = JsonSerializer.Deserialize<List<BootscreenTemplate>>(jsonData) ?? [];
            Program.LogLine("Imported templates");
        }
    }
}
