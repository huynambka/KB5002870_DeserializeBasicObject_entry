using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Services;

internal sealed class NativeMethods
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct LUID
	{
		internal uint LowPart;

		internal uint HighPart;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct LUID_AND_ATTRIBUTES
	{
		internal LUID Luid;

		internal uint Attributes;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct TOKEN_PRIVILEGE
	{
		internal uint PrivilegeCount;

		internal LUID_AND_ATTRIBUTES Privilege;
	}

	internal struct PROCESS_INFORMATION
	{
		public IntPtr hProcess;

		public IntPtr hThread;

		public int dwProcessId;

		public int dwThreadId;
	}

	internal struct STARTUPINFO
	{
		public int cb;

		public string lpReserved;

		public string lpDesktop;

		public string lpTitle;

		public int dwX;

		public int dwY;

		public int dwXSize;

		public int dwYSize;

		public int dwXCountChars;

		public int dwYCountChars;

		public int dwFillAttribute;

		public int dwFlags;

		public short wShowWindow;

		public short cbReserved2;

		public IntPtr lpReserved2;

		public IntPtr hStdInput;

		public IntPtr hStdOutput;

		public IntPtr hStdError;
	}

	internal enum StartupInfoFlags : uint
	{
		STARTF_FORCEONFEEDBACK = 64u,
		STARTF_FORCEOFFFEEDBACK = 128u,
		STARTF_PREVENTPINNING = 8192u,
		STARTF_RUNFULLSCREEN = 32u,
		STARTF_TITLEISAPPID = 4096u,
		STARTF_TITLEISLINKNAME = 2048u,
		STARTF_USECOUNTCHARS = 8u,
		STARTF_USEFILLATTRIBUTE = 16u,
		STARTF_USEHOTKEY = 512u,
		STARTF_USEPOSITION = 4u,
		STARTF_USESHOWWINDOW = 1u,
		STARTF_USESIZE = 2u,
		STARTF_USESTDHANDLES = 256u
	}

	internal enum ProcessPriorities : uint
	{
		ABOVE_NORMAL_PRIORITY_CLASS = 32768u,
		BELOW_NORMAL_PRIORITY_CLASS = 16384u,
		HIGH_PRIORITY_CLASS = 128u,
		IDLE_PRIORITY_CLASS = 64u,
		NORMAL_PRIORITY_CLASS = 32u,
		REALTIME_PRIORITY_CLASS = 256u
	}

	internal const uint SE_PRIVILEGE_DISABLED = 0u;

	internal const uint SE_PRIVILEGE_ENABLED = 2u;

	internal const int UOI_COMPOSED = 7;

	internal const int UOI_FLAGS = 1;

	internal const int UOI_HEAPSIZE = 5;

	internal const int UOI_IO = 5;

	internal const int UOI_NAME = 2;

	internal const int UOI_TYPE = 3;

	internal const int UOI_USER_SID = 4;

	public const uint SYNCHRONIZE = 1048576u;

	internal const string ADVAPI32 = "advapi32.dll";

	internal const string KERNEL32 = "kernel32.dll";

	internal const string USER32 = "user32.dll";

	internal const int ERROR_SUCCESS = 0;

	internal const int ERROR_ACCESS_DENIED = 5;

	internal const int ERROR_NOT_ENOUGH_MEMORY = 8;

	internal const int ERROR_NO_TOKEN = 1008;

	internal const int ERROR_NOT_ALL_ASSIGNED = 1300;

	internal const int ERROR_NO_SUCH_PRIVILEGE = 1313;

	internal const int ERROR_CANT_OPEN_ANONYMOUS = 1347;

	[DllImport("kernel32.dll", SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool CloseHandle(IntPtr handle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool AdjustTokenPrivileges([In] SafeTokenHandle TokenHandle, [In] bool DisableAllPrivileges, [In] ref TOKEN_PRIVILEGE NewState, [In] uint BufferLength, [In][Out] ref TOKEN_PRIVILEGE PreviousState, [In][Out] ref uint ReturnLength);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool RevertToSelf();

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, EntryPoint = "LookupPrivilegeValueW", SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool LookupPrivilegeValue([In] string lpSystemName, [In] string lpName, [In][Out] ref LUID Luid);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern IntPtr GetCurrentThread();

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool OpenProcessToken([In] IntPtr ProcessToken, [In] TokenAccessLevels DesiredAccess, [In][Out] ref SafeTokenHandle TokenHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool OpenThreadToken([In] IntPtr ThreadToken, [In] TokenAccessLevels DesiredAccess, [In] bool OpenAsSelf, [In][Out] ref SafeTokenHandle TokenHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool DuplicateTokenEx([In] SafeTokenHandle ExistingToken, [In] TokenAccessLevels DesiredAccess, [In] IntPtr TokenAttributes, [In] SecurityImpersonationLevel ImpersonationLevel, [In] TokenType TokenType, [In][Out] ref SafeTokenHandle NewToken);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern bool SetThreadToken([In] IntPtr Thread, [In] SafeTokenHandle Token);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	internal static extern IntPtr OpenProcess([In] uint access, [In] bool inherit, [In] uint processId);

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, SetLastError = true, ThrowOnUnmappableChar = true)]
	internal static extern bool CreateProcess([MarshalAs(UnmanagedType.LPStr)] string lpApplicationName, [MarshalAs(UnmanagedType.LPStr)] string lpCommandLine, IntPtr lpProcessAttributes, IntPtr lpThreadAttributes, bool bInheritHandles, uint dwCreationFlags, IntPtr lpEnvironment, [MarshalAs(UnmanagedType.LPStr)] string lpCurrentDirectory, ref STARTUPINFO lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern bool GetUserObjectInformation(IntPtr hObj, int nIndex, IntPtr pvInfo, int nLength, ref int lpnLengthNeeded);
}
