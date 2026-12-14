# Windows bootscreen simulator plus
Simulate various bootscreens from different Windows versions! This program aims to be as exhaustive and accurate as possible for this task. Uses WPF as the framework with MaterialDesignInXaml for styling.

![Screenshot](Snap.png)

## Note
The project is currently in development with most of the planned feature have been implementated. However, the program will (likely) have some bugs at this stage of development.

## List of boot screens

This is a list of every single boot screen variation available with this simulator:

* Windows 1.0 Beta (Startup)
* Windows 1.0 Premiere Edition (Startup)
* Windows 1.x (Startup)
* Windows 2.x (Startup)
* Windows 3.0 Beta (Build 33) (Startup)
* Windows 3.0 (Startup)
* Windows 3.0A (Startup)
* Windows 3.0 Multimedia Extensions (pre-release Startup)
* Windows 3.0 Multimedia Extensions (Startup)
* Windows 3.1 Beta: Build 26 (Startup)
* Windows 3.1 Beta 1 (Startup)
* Windows 3.1 Beta 2 (Startup)
* Windows 3.1 Final Beta (Startup)
* Windows 3.1 Final Beta, Build 57 (Startup)
* Windows 3.1 Incremental Beta (Startup)
* Windows 3.11 Beta (Startup)
* Windows 3.1 (Startup)
* Windows 3.11 (Startup)
* Windows 3.1 for Workgroups (Startup)
* Windows 3.11 for Workgroups (Startup)
* Windows for Pen Computing 1.0 (Startup)
* Windows Chicago: Build 58s (Startup)
* Windows Chicago: Beta 2 (Startup)
* Windows Chicago: Final Beta (Startup)
* Windows Chicago: Build 405 (Startup)
* Windows 95: Standard (Startup)
* Windows 95: Plus (Startup)
* Windows 95: Internet Explorer (Startup)
* Windows 95 (first startup)
* Windows NT 3.1 (Startup)
* Windows NT 3.5 (Startup)
* Windows NT 3.51 (Startup)
* Windows NT 4 (Startup)
* Windows Memphis: Developer Release (Startup)
* Windows Memphis: Beta 1 (Startup)
* Windows Memphis: Beta 2 (Startup)
* Windows Memphis: Beta 2.1 (Startup)
* Windows Memphis: Beta 3 (Startup)
* Windows 98: Standard (Startup)
* Windows 98: Plus (Startup)
* Windows Millennium (Beta): Beta 1 (Startup)
* Windows Millennium (Beta): Beta 2 (Startup)
* Windows ME (Startup)
* Windows NT 5.0 (Beta 1): Workstation (Startup)
* Windows NT 5.0 (Beta 1): Server (Startup)
* Windows NT 5.0 (Beta 2): Workstation (Startup)
* Windows NT 5.0 (Beta 2): Server (Startup)
* Windows NT 5.0 (Beta 3): Professional (Startup)
* Windows NT 5.0 (Beta 3): Server (Startup)
* Windows 2000: Professional (Startup)
* Windows 2000: Server Family (Startup)
* Windows Whistler (Build 2257) (Startup)
* Windows Neptune (Build 5111) (Startup)
* Windows Whistler (Beta 1) (Startup)
* Windows Whistler (Build 2419) (Startup)
* Windows Whistler (Beta 2) (Startup)
* Windows Whistler (Build 2474) (Startup)
* Windows Whistler (Build 2481): Home Edition (Startup)
* Windows Whistler (Build 2481): Professional (Startup)
* Windows XP: Generic (SP2+) (Startup)
* Windows XP: Home Edition (RTM/SP1) (Startup)
* Windows XP: Professional (RTM/SP1) (Startup)
* Windows XP: x64 Edition (Startup)
* Windows XP: 64-Bit Edition (Startup)
* Windows XP: Setup/Hidden (Startup)
* Windows XP: Media Center Edition (Startup)
* Windows XP: Tablet PC Edition (Startup)
* Windows Server 2003 (Startup)
* Windows Longhorn (Milestone 5) (Startup)
* Windows Longhorn (Milestone 6) (Startup)
* Windows Longhorn (Milestone 6 LDDM variant) (Startup)
* Windows Longhorn (Milestone 9) (Startup)
* Windows Vista (logoless): Release To Manufacturing (Startup)
* Windows Vista (logoless): Release Candidate (Startup)
* Windows Vista (logoless): Build 5308.6 (Startup)
* Windows Vista (logo) (Startup)
* Windows Vista (aurora): RTM (Startup)
* Windows Vista (aurora): RTM (Resuming)
* Windows Vista (aurora): SP1/SP2 (Startup)
* Windows Vista (aurora): SP1/SP2 (Resuming)
* Windows 7 Beta (Milestone 1) (Startup)
* Windows 7 Beta (Milestone 2) (Startup)
* Windows 7 Beta (early Milestone 3) (Startup)
* Windows 7 Beta (late Milestone 3) (Startup)
* Windows 7 (Startup)
* Windows 7 (Resuming)
* Windows 8 Developer Preview (build 7985) (Startup)
* Windows 8 Developer Preview (build 7989) (Startup)
* Windows 8 Developer Preview (build 8102) (Startup)
* Windows Server 2012 (build 7965) (Startup)
* Windows 8 Consumer Preview (Startup)
* Windows 8 Release Preview (Startup)
* Windows 8.1 Beta (Startup)
* Windows 8.x/10 (Startup)
* Windows 10 (OneCore-based editions) (Startup)
* Windows 10X (Startup)
* Windows 11 (Startup)

In total, this program has 94+3 different boot screen variations (extra ones are resuming screens), 53 boot screen templates and 14 simulators.

## Features

* Customize each boot screen with different delays, custom text, fonts, colors and logos
* Realistic progress bar for Windows 2000-style boot screens
	* Adjust exactly when each block on the progress bar appears
* Import real boot screens and simulate them
	* Windows 9x LOGO.SYS and Stardock BootSkin XP files are supported
* First class Windows display scaling support
	* Works with multi-monitor setups, where each monitor has a different display scale
* Store custom boot screens as separate templates using the preset system
* Export and import your modifications as files
	* Drag and drop support for these files
* Simulate a completely random boot screen using the "?" button
* Windows 7 SP1 support
* Adjust settings to your preferences
	* Full screen mode \w support for blanking secondary monitors
	* Show/hide cursor
	* Update notifications and automatic installation (can be turned off if you like)
	* Hide beta versions option
	* Specify stretch mode: Uniform, Stretch or 1:1 scale
	* Dark and light theme
	* Scale filtering options: Auto, Nearest neighbor, High quality
* Command line interface for automation purposes
* Localization support based on UI (currently only Estonian is available as an alternate language, if you are good at translating, see the translation guide)


## License
This project uses MIT license, which allows you to use the project however you like. Please see full details under LICENSE.txt (it's only a few paragraphs :)).
