using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

public static class NativeMethods
{
	[Flags]
	public enum STGM : uint
	{
		READ = 0u,
		WRITE = 1u,
		READWRITE = 2u,
		CREATE = 0x1000u
	}

	internal struct POINT
	{
		private int x;

		private int y;

		public int X
		{
			get
			{
				return x;
			}
			set
			{
				x = value;
			}
		}

		public int Y
		{
			get
			{
				return y;
			}
			set
			{
				y = value;
			}
		}
	}

	internal struct RECT
	{
		private int left;

		private int top;

		private int right;

		private int bottom;

		public int Top
		{
			get
			{
				return top;
			}
			set
			{
				top = value;
			}
		}

		public int Left
		{
			get
			{
				return left;
			}
			set
			{
				left = value;
			}
		}

		public int Right
		{
			get
			{
				return right;
			}
			set
			{
				right = value;
			}
		}

		public int Bottom
		{
			get
			{
				return bottom;
			}
			set
			{
				bottom = value;
			}
		}
	}

	internal struct PAINTSTRUCT
	{
		private IntPtr hdc;

		public int fErase;

		public RECT rcPaint;

		public int fRestore;

		public int fIncUpdate;

		public int Reserved1;

		public int Reserved2;

		public int Reserved3;

		public int Reserved4;

		public int Reserved5;

		public int Reserved6;

		public int Reserved7;

		public int Reserved8;
	}

	internal struct NativeMessage
	{
		private IntPtr handle;

		public uint msg;

		private IntPtr wParam;

		private IntPtr lParam;

		public uint time;

		public Point p;

		public int WParam => (int)wParam;

		public int LParam => (int)lParam;
	}

	internal struct COMBOBOXINFO
	{
		private int cbSize;

		private RECT rcItem;

		private RECT rcButton;

		private int buttonState;

		private IntPtr hwndCombo;

		private IntPtr hwndEdit;

		private IntPtr hwndList;

		public int Size
		{
			get
			{
				return cbSize;
			}
			set
			{
				cbSize = value;
			}
		}

		public RECT RectItem
		{
			get
			{
				return rcItem;
			}
			set
			{
				rcItem = value;
			}
		}

		public RECT RectButton
		{
			get
			{
				return rcButton;
			}
			set
			{
				rcButton = value;
			}
		}

		public int ButtonState
		{
			get
			{
				return buttonState;
			}
			set
			{
				buttonState = value;
			}
		}

		public IntPtr HwndList
		{
			get
			{
				return hwndList;
			}
			set
			{
				hwndList = value;
			}
		}

		public IntPtr HwndEdit
		{
			get
			{
				return hwndEdit;
			}
			set
			{
				hwndEdit = value;
			}
		}

		public IntPtr HwndCombo
		{
			get
			{
				return hwndCombo;
			}
			set
			{
				hwndCombo = value;
			}
		}
	}

	internal struct NMHDR
	{
		public IntPtr hwndFrom;

		public UIntPtr idFrom;

		public uint code;
	}

	internal struct NMTTDISPINFO
	{
		public NMHDR hdr;

		public IntPtr lpszText;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string szText;

		public IntPtr hinst;

		public uint uFlags;

		public IntPtr lParam;
	}

	internal struct NMCUSTOMDRAW
	{
		public NMHDR hdr;

		public uint dwDrawStage;

		public IntPtr hdc;

		public RECT rc;

		public UIntPtr dwItemSpec;

		public uint uItemState;

		public IntPtr lItemlParam;
	}

	internal struct NMTVCUSTOMDRAW
	{
		public NMCUSTOMDRAW nmcd;

		public uint clrText;

		public uint clrTextBk;

		private int iLevel;
	}

	[Serializable]
	internal struct SCROLLINFO
	{
		public uint cbSize;

		public uint fMask;

		public int nMin;

		public int nMax;

		public uint nPage;

		public int nPos;

		public int nTrackPos;
	}

	internal struct MemoryStatusEx
	{
		internal uint dwLength;

		internal uint dwMemoryLoad;

		internal ulong ullTotalPhys;

		internal ulong ullAvailPhys;

		internal ulong ullTotalPageFile;

		internal ulong ullAvailPageFile;

		internal ulong ullTotalVirtual;

		internal ulong ullAvailVirtual;

		internal ulong ullAvailExtendedVirtual;
	}

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void SetAppVersionHandler(uint hSession, uint dwVersionHigh, uint dwVersionLow);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void IncrementHandler(uint hSession, uint dwId, uint dwInc);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode, SetLastError = true)]
	public delegate void SetHandler(uint hSession, uint dwId, uint dwVal);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate uint GetSessionHandler(string sessionIdentifier, uint maxSessionSize, uint flags);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void StartSessionHandler(uint hSession);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void EndSessionHanlder(uint hSession, string pszDirOrFilePath, uint dwMaxFilesToQueue, uint saveFlag);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate bool ReadSharedMachineIdHandler(ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate bool CreateNewIdHandler(ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate bool WriteSharedMachineIdHandler(ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void SetMachineIdHandler(uint hSession, ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate bool WriteSharedUserIdHandler(ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate bool ReadSharedUserIdHandler(ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void GetUserIdHandler(uint hSession, ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void SetUserIdHandler(uint hSession, ref Guid pGuid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void SetEnabledHandler(uint hSession, bool fEnabled);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate bool GetEnabledHandler(uint hSession);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate void SetBoolHandler(uint hSession, uint dwId, uint dwVal);

	public delegate uint UploadCallBack(uint hr, [MarshalAs(UnmanagedType.LPWStr)] string filePath, uint dwHttpResponse);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate uint StartUploadHandler(string szPattern, string szUrl, string szSecureUrl, uint dwFlags, UploadCallBack pfnCallback);

	[UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
	public delegate uint WaitForUploadCompleteHandler(uint dwTimeoutMilliseconds, uint dwFlags);

	public const int EM_GETMARGINS = 212;

	public const int EM_LINESCROLL = 182;

	public const int EM_GETFIRSTVISIBLELINE = 206;

	public const int SC_CLOSE = 61536;

	public const int WM_PARENTNOTIFY = 528;

	public const int MF_GRAYED = 1;

	public const int MF_ENABLED = 0;

	public const int WM_HSCROLL = 276;

	public const int WM_VSCROLL = 277;

	public const int LCID_INSTALLED = 1;

	public const int LCID_SUPPORTED = 2;

	public const int WM_PAINT = 15;

	public const int WM_ERASEBKGND = 20;

	public const int WM_PRINTCLIENT = 792;

	public const int WM_CONTEXTMENU = 123;

	public const int WM_NCRBUTTONUP = 165;

	public const int WM_CHANGEUISTATE = 295;

	public const int UIS_CLEAR = 2;

	public const int UISF_HIDEFOCUS = 1;

	public const int WM_MOUSEACTIVATE = 33;

	public const int WM_NCHITTEST = 132;

	public const int WM_SETCURSOR = 32;

	public const int WM_NCLBUTTONDOWN = 161;

	public const int WM_KEYFIRST = 256;

	public const int WM_KEYLAST = 264;

	public const int WM_KEYDOWN = 256;

	public const int WM_KEYUP = 257;

	public const int WM_CHAR = 258;

	public const int HTNOWHERE = 0;

	public const int HT_CAPTION = 2;

	public const int HTCLIENT = 1;

	public const int HTLEFT = 10;

	public const int HTRIGHT = 11;

	public const int HTTOP = 12;

	public const int HTTOPLEFT = 13;

	public const int HTTOPRIGHT = 14;

	public const int HTBOTTOM = 15;

	public const int HTBOTTOMLEFT = 16;

	public const int HTBOTTOMRIGHT = 17;

	public const int HTTRANSPARENT = -1;

	public const int LB_GETCURSEL = 392;

	public const int LB_GETITEMRECT = 408;

	public const int CB_GETCOMBOBOXINFO = 356;

	public const int SC_SIZE = 61440;

	public const int SC_MOVE = 61456;

	public const int SC_CONTEXTHELP = 61824;

	public const int WS_EX_TRANSPARENT = 32;

	public const int WS_EX_RIGHT = 4096;

	public const int WS_EX_RTLREADING = 8192;

	public const int WS_EX_LEFTSCROLLBAR = 16384;

	public const int MA_ACTIVATEANDEAT = 2;

	public const int SW_RESTORE = 9;

	public const int WS_CAPTION = 12582912;

	public const int WS_THICKFRAME = 262144;

	public const int WS_SYSMENU = 524288;

	public const int WM_GETSYSMENU = 787;

	public const int WM_ACTIVATE = 6;

	public const int WM_ENABLE = 10;

	public const int WM_ACTIVATEAPP = 28;

	public const int WM_WINDOWPOSCHANGED = 71;

	public const int WM_SETTINGCHANGE = 26;

	public const int WM_NCCALCSIZE = 131;

	public const int WM_NCACTIVATE = 134;

	public const int WM_NOTIFY = 78;

	public const int WM_REFLECT = 8192;

	public const int WM_MOUSEMOVE = 512;

	public const int WM_RBUTTONDOWN = 516;

	public const int WM_LBUTTONDOWN = 513;

	public const int WM_SYSCOMMAND = 274;

	public const int WM_SETREDRAW = 11;

	public const int WM_CREATE = 1;

	public const int WM_DRAWCLIPBOARD = 776;

	public const int WM_CHANGECBCHAIN = 781;

	public const uint NM_CUSTOMDRAW = 4294967284u;

	public const uint TTN_GETDISPINFOA = 4294966776u;

	public const uint TTN_GETDISPINFOW = 4294966766u;

	public const int PM_REMOVE = 1;

	public const int WA_INACTIVE = 0;

	public const int GWL_HWNDPARENT = -8;

	public const int GWL_EXSTYLE = -20;

	public const int GA_ROOT = 2;

	public const int LAYOUT_RTL = 1;

	public const int VK_ESCAPE = 27;

	public const int VK_F1 = 112;

	public const uint TTF_RTLREADING = 4u;

	public const uint CDDS_ITEM = 65536u;

	public const uint CDDS_PREPAINT = 1u;

	public const uint CDDS_POSTPAINT = 2u;

	public const uint CDDS_ITEMPREPAINT = 65537u;

	public const uint CDDS_ITEMPOSTPAINT = 65538u;

	public const uint CDRF_NEWFONT = 2u;

	public const uint CDRF_NOTIFYPOSTPAINT = 16u;

	public const uint CDIS_SELECTED = 1u;

	public const uint CDIS_FOCUS = 16u;

	public const uint CDIS_CHECKED = 8u;

	public const uint SIF_RANGE = 1u;

	public const int SB_HORZ = 0;

	public const int SB_THUMBPOSITION = 4;

	public const uint LoadLibraryAsDatafileImageResource = 34u;

	public const uint WM_GETTEXTLENGTH = 14u;

	public const uint WM_GETTEXT = 13u;

	public const uint KEY_QUERY_VALUE = 1u;

	public const uint KEY_READ = 131097u;

	public const uint KEY_WOW64_64KEY = 256u;

	public const uint KEY_WOW64_32KEY = 512u;

	public const uint RRF_RT_ANY = 65535u;

	public const uint REG_NONE = 0u;

	public const uint REG_SZ = 1u;

	public const int ERROR_SUCCESS = 0;

	public const uint LOGON32_LOGON_INTERACTIVE = 2u;

	public const uint LOGON32_LOGON_NETWORK = 3u;

	public const uint LOGON32_PROVIDER_DEFAULT = 0u;

	[DllImport("ole32.dll")]
	public static extern int GetRunningObjectTable(int reserved, out IRunningObjectTable prot);

	[DllImport("ole32.dll")]
	public static extern int CreateItemMoniker(byte[] lpszDelim, byte[] lpszItem, out IMoniker ppmk);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

	[DllImport("user32.dll")]
	internal static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

	[DllImport("user32.dll")]
	public static extern int SendMessageW(IntPtr hWnd, uint msg, int wParam, byte[] lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
	internal static extern IntPtr SendMessageCb(IntPtr hWnd, int msg, IntPtr wp, out COMBOBOXINFO lp);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
	internal static extern IntPtr SendMessageRc(IntPtr hWnd, int msg, IntPtr wp, out RECT lp);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool AdjustWindowRectEx(ref RECT lpRect, int dwStyle, bool hMenu, int dwExStyle);

	[DllImport("USER32.DLL")]
	public static extern bool IsIconic(IntPtr hwnd);

	[DllImport("USER32.DLL")]
	public static extern bool ShowWindow(IntPtr hwnd, int nCmdShow);

	[DllImport("USER32.DLL")]
	public static extern void SwitchToThisWindow(IntPtr hwnd, bool fAltTab);

	[DllImport("USER32.DLL")]
	internal static extern bool ScrollWindow(IntPtr hwnd, int XAmount, int YAmount, ref RECT lpRect, ref RECT lpClipRect);

	[DllImport("User32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool PeekMessage(out NativeMessage message, IntPtr handle, uint filterMin, uint filterMax, uint flags);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern IntPtr GetClipboardData(uint uFormat);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool OpenClipboard(IntPtr hWndNewOwner);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool CloseClipboard();

	[DllImport("USER32.DLL", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint RegisterClipboardFormat(string format);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool IsClipboardFormatAvailable(uint format);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr GlobalLock(IntPtr hMem);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern uint GlobalSize(IntPtr hMem);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr GlobalUnlock(IntPtr hMem);

	[DllImport("User32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr SetClipboardViewer(IntPtr hWndNewViewer);

	[DllImport("User32.dll", CharSet = CharSet.Auto)]
	public static extern bool ChangeClipboardChain(IntPtr hWndRemove, IntPtr hWndNewNext);

	[DllImport("Kernel32.dll")]
	public static extern IntPtr GetModuleHandle(IntPtr intPtr);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr reserved, uint dwFlags);

	[DllImport("ole32.dll")]
	public static extern int CreateStreamOnHGlobal(IntPtr hGlobal, bool fDeleteOnRelease, out IStream ppstm);

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsWow64Process([In] IntPtr hProcess, out bool wow64Process);

	[DllImport("Kernel32.dll")]
	public static extern int GetSystemWow64Directory([In][MarshalAs(UnmanagedType.LPWStr)][Out] StringBuilder lpBuffer, [MarshalAs(UnmanagedType.U4)] uint size);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	public static extern int RegOpenKeyEx(UIntPtr hKey, string lpSubKey, uint ulOptions, uint samDesired, out UIntPtr phkResult);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	public static extern int RegGetValue(UIntPtr hkey, string lpSubKey, string lpValue, uint dwFlags, out uint pdwType, IntPtr pvData, ref uint pcbData);

	[DllImport("advapi32.dll", SetLastError = true)]
	public static extern int RegCloseKey(UIntPtr hKey);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, Keys[] lpKeyState, StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);

	[DllImport("user32.dll", ExactSpelling = true)]
	private static extern IntPtr GetKeyboardLayout(uint threadId);

	[DllImport("user32.dll", ExactSpelling = true)]
	private static extern bool GetKeyboardState(Keys[] keyStates);

	[DllImport("user32.dll", ExactSpelling = true)]
	private static extern uint GetWindowThreadProcessId(IntPtr hwindow, out uint processId);

	[DllImport("gdi32.dll")]
	public static extern uint GetLayout(IntPtr hdc);

	[DllImport("gdi32.dll")]
	public static extern bool DeleteObject(IntPtr hObject);

	[DllImport("sqltoolsvsnativehelpers.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
	public static extern string GetSelectedObjects(HandleRef parentWnd, [MarshalAs(UnmanagedType.Bool)] bool singleObject);

	[DllImport("sqltoolsvsnativehelpers.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
	public static extern string GetSelectedObjectsOnTarget([MarshalAs(UnmanagedType.LPWStr)] string targetMachine, HandleRef parentWnd, [MarshalAs(UnmanagedType.Bool)] bool singleObject);

	[DllImport("Imm32.dll")]
	public static extern IntPtr ImmGetContext(IntPtr hWnd);

	[DllImport("Imm32.dll")]
	public static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

	[DllImport("Imm32.dll", CharSet = CharSet.Unicode)]
	public static extern int ImmGetCompositionStringW(IntPtr hIMC, int dwIndex, byte[] lpBuf, int dwBufLen);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool EnableWindow(IntPtr hWnd, int bEnable);

	[DllImport("User32.dll")]
	internal static extern IntPtr BeginPaint(IntPtr hWnd, ref PAINTSTRUCT paintStruct);

	[DllImport("User32.dll")]
	internal static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT paintStruct);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool GetWindowRect(IntPtr hWnd, ref RECT rect);

	[DllImport("user32.dll")]
	public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetAncestor(IntPtr hWnd, int flags);

	[DllImport("user32.dll")]
	public static extern IntPtr SetFocus(IntPtr hwnd);

	[DllImport("user32.DLL")]
	public static extern IntPtr GetFocus();

	[DllImport("user32.dll")]
	public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll")]
	public static extern IntPtr SetActiveWindow(IntPtr hWnd);

	[DllImport("User32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	public static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

	[DllImport("user32.dll")]
	public static extern int EnableMenuItem(IntPtr hMenu, int wIDEnableItem, int wEnable);

	[DllImport("user32.dll")]
	public static extern bool SetForegroundWindow(IntPtr hwnd);

	[DllImport("Kernel32.dll", SetLastError = true)]
	public static extern int EnumSystemLocales(IntPtr lpLocaleEnumProc, uint dwFlags);

	[DllImport("User32.dll")]
	internal static extern int GetUpdateRect(IntPtr hwnd, ref RECT rect, bool erase);

	[DllImport("User32.dll")]
	internal static extern int MapWindowPoints(IntPtr hwndFrom, IntPtr hwndTo, ref POINT lpPoints, [MarshalAs(UnmanagedType.U4)] int cPoints);

	[DllImport("user32.dll")]
	internal static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, [In][Out] ref RECT rc, int points);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CreateCaret(IntPtr hWnd, IntPtr hBitmap, int nWidth, int nHeight);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ShowCaret(IntPtr hWnd);

	[DllImport("User32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool HideCaret(IntPtr hwnd);

	[DllImport("user32.dll")]
	internal static extern bool GetComboBoxInfo(IntPtr hWnd, ref COMBOBOXINFO pcbi);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetScrollInfo(IntPtr hwnd, int fnBar, ref SCROLLINFO lpsi);

	public static IntPtr GetWindowLong(IntPtr hWnd, int nIndex)
	{
		if (IntPtr.Size == 4)
		{
			return GetWindowLong32(hWnd, nIndex);
		}
		return GetWindowLongPtr64(hWnd, nIndex);
	}

	[DllImport("User32.DLL")]
	public static extern uint GetForegroundWindow();

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLong")]
	private static extern IntPtr GetWindowLong32(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetWindowLongPtr")]
	private static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);

	public static IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
	{
		if (IntPtr.Size == 4)
		{
			return SetWindowLong32(hWnd, nIndex, dwNewLong);
		}
		return SetWindowLongPtr64(hWnd, nIndex, dwNewLong);
	}

	[DllImport("user32.dll", EntryPoint = "SetWindowLong")]
	private static extern IntPtr SetWindowLong32(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
	private static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	public static Point MakePoint(IntPtr lParam)
	{
		return new Point(LOWORD(lParam), HIWORD(lParam));
	}

	public static short LOWORD(IntPtr lParam)
	{
		return (short)(lParam.ToInt32() & 0xFFFF);
	}

	public static short HIWORD(IntPtr lParam)
	{
		return (short)(lParam.ToInt32() >> 16);
	}

	public static IntPtr MakeLong(int loWord, int hiWord)
	{
		int num = 65536 * hiWord;
		num = loWord | num;
		return new IntPtr(num);
	}

	public static uint FromRGB(byte r, byte g, byte b)
	{
		return (uint)((r << 16) + (g << 8) + b);
	}

	public static bool SetWaitCursor(IntPtr hwnd)
	{
		bool useWaitCursor = Application.UseWaitCursor;
		Application.UseWaitCursor = true;
		if (hwnd != IntPtr.Zero)
		{
			SendMessage(hwnd, 32u, hwnd, (IntPtr)1);
		}
		return useWaitCursor;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern IntPtr LoadLibrary(string dllToLoad);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern uint GetModuleFileName([In] HandleRef hModule, [Out] StringBuilder lpFilename, [In][MarshalAs(UnmanagedType.U4)] int nSize);

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetProcAddress(IntPtr hModule, string procedureName);

	[DllImport("kernel32.dll")]
	public static extern bool FreeLibrary(IntPtr hModule);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool LogonUser(string userName, string domainName, string password, uint logonType, uint logonProvider, ref IntPtr tokenHandle);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
	public static extern bool CloseHandle(IntPtr handle);

	public static string KeyCodeToString(int scanCode)
	{
		uint processId;
		uint windowThreadProcessId = GetWindowThreadProcessId(Process.GetCurrentProcess().MainWindowHandle, out processId);
		IntPtr keyboardLayout = GetKeyboardLayout(windowThreadProcessId);
		if (keyboardLayout == IntPtr.Zero)
		{
			return string.Empty;
		}
		Keys[] array = new Keys[256];
		if (!GetKeyboardState(array))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(10);
		ToUnicodeEx((uint)scanCode, (uint)scanCode, array, stringBuilder, stringBuilder.Capacity, 0u, keyboardLayout);
		return stringBuilder.ToString();
	}

	public static void FlushKeyboardMessages(IntPtr handle)
	{
		NativeMessage message = default(NativeMessage);
		GCHandle gCHandle = GCHandle.Alloc(message);
		while (PeekMessage(out message, handle, 0u, 0u, 1u))
		{
		}
		gCHandle.Free();
	}
}
