using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.PerformancePoint.Scorecards;

internal static class NativeMethods
{
	internal enum CredPersist : uint
	{
		Session = 1u,
		LocalMachine,
		Enterprise
	}

	internal enum CredTypes : uint
	{
		CRED_TYPE_GENERIC = 1u,
		CRED_TYPE_DOMAIN_PASSWORD,
		CRED_TYPE_DOMAIN_CERTIFICATE,
		CRED_TYPE_DOMAIN_VISIBLE_PASSWORD
	}

	[Flags]
	internal enum CREDUI_FLAGS
	{
		INCORRECT_PASSWORD = 1,
		DO_NOT_PERSIST = 2,
		REQUEST_ADMINISTRATOR = 4,
		EXCLUDE_CERTIFICATES = 8,
		REQUIRE_CERTIFICATE = 0x10,
		SHOW_SAVE_CHECK_BOX = 0x40,
		ALWAYS_SHOW_UI = 0x80,
		REQUIRE_SMARTCARD = 0x100,
		PASSWORD_ONLY_OK = 0x200,
		VALIDATE_USERNAME = 0x400,
		COMPLETE_USERNAME = 0x800,
		PERSIST = 0x1000,
		SERVER_CREDENTIAL = 0x4000,
		EXPECT_CONFIRMATION = 0x20000,
		GENERIC_CREDENTIALS = 0x40000,
		USERNAME_TARGET_CREDENTIALS = 0x80000,
		KEEP_USERNAME = 0x100000
	}

	[Flags]
	internal enum CredUIWinFlags
	{
		Generic = 1,
		Checkbox = 2,
		AutoPackageOnly = 0x10,
		InCredOnly = 0x20,
		EnumerateAdmins = 0x100,
		EnumerateCurrentUser = 0x200,
		SecurePrompt = 0x1000,
		Pack32Wow = 0x10000000
	}

	internal enum CredUIReturnCodes
	{
		NO_ERROR = 0,
		ERROR_CANCELLED = 1223,
		ERROR_NO_SUCH_LOGON_SESSION = 1312,
		ERROR_NOT_FOUND = 1168,
		ERROR_INVALID_ACCOUNT_NAME = 1315,
		ERROR_INSUFFICIENT_BUFFER = 122,
		ERROR_INVALID_PARAMETER = 87,
		ERROR_INVALID_FLAGS = 1004
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CREDENTIAL : IDisposable
	{
		public int Flags;

		public CredTypes Type;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string TargetName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string Comment;

		public long LastWritten;

		public uint CredentialBlobSize;

		public IntPtr CredentialBlob;

		[MarshalAs(UnmanagedType.U4)]
		public CredPersist Persist;

		public int AttributeCount;

		public IntPtr Attributes;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string TargetAlias;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string UserName;

		public void Dispose()
		{
			CredentialBlob = IntPtr.Zero;
			Attributes = IntPtr.Zero;
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CREDUI_INFO
	{
		public uint cbSize;

		public IntPtr hwndParent;

		public string pszMessageText;

		public string pszCaptionText;

		private IntPtr hbmBanner;
	}

	internal const int INTERNET_COOKIE_HTTPONLY = 8192;

	internal static bool IsWindowsVistaOrLater
	{
		get
		{
			if (Environment.OSVersion.Platform == PlatformID.Win32NT)
			{
				return Environment.OSVersion.Version >= new Version(6, 0, 6000);
			}
			return false;
		}
	}

	internal static bool IsWindowsXpOrLater
	{
		get
		{
			if (Environment.OSVersion.Platform == PlatformID.Win32NT)
			{
				return Environment.OSVersion.Version >= new Version(5, 1, 2600);
			}
			return false;
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredReadW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredRead(string targetName, CredTypes type, int flags, out IntPtr credential);

	[DllImport("advapi32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	internal static extern void CredFree(IntPtr buffer);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredDeleteW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredDelete(string targetName, CredTypes type, int flags);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredWriteW", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredWrite(ref CREDENTIAL credential, int flags);

	[DllImport("credui.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredPackAuthenticationBuffer(uint dwFlags, string pszUserName, string pszPassword, IntPtr pPackedCredentials, ref uint pcbPackedCredentials);

	[DllImport("credui.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredPackAuthenticationBuffer(uint dwFlags, string pszUserName, IntPtr pszPassword, IntPtr pPackedCredentials, ref uint pcbPackedCredentials);

	[DllImport("credui.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredUnPackAuthenticationBuffer(uint dwFlags, IntPtr pAuthBuffer, uint cbAuthBuffer, StringBuilder pszUserName, ref int pcchMaxUserName, StringBuilder pszDomainName, ref int pcchMaxDomainName, StringBuilder pszPassword, ref int pcchMaxPassword);

	[DllImport("credui.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CredUnPackAuthenticationBuffer(uint dwFlags, IntPtr pAuthBuffer, uint cbAuthBuffer, StringBuilder pszUserName, ref int pcchMaxUserName, StringBuilder pszDomainName, ref int pcchMaxDomainName, IntPtr pszPassword, ref int pcchMaxPassword);

	[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
	internal static extern IntPtr GetActiveWindow();

	[DllImport("credui.dll", CharSet = CharSet.Unicode)]
	internal static extern CredUIReturnCodes CredUIPromptForCredentials(ref CREDUI_INFO pUiInfo, string targetName, IntPtr reserved, int dwAuthError, StringBuilder pszUserName, uint ulUserNameMaxChars, StringBuilder pszPassword, uint ulPaswordMaxChars, [In][MarshalAs(UnmanagedType.Bool)][Out] ref bool pfSave, CREDUI_FLAGS dwFlags);

	[DllImport("credui.dll", CharSet = CharSet.Unicode)]
	internal static extern CredUIReturnCodes CredUIPromptForCredentials(ref CREDUI_INFO pUiInfo, string targetName, IntPtr reserved, int dwAuthError, StringBuilder pszUserName, uint ulUserNameMaxChars, IntPtr pszPassword, uint ulPaswordMaxChars, [In][MarshalAs(UnmanagedType.Bool)][Out] ref bool pfSave, CREDUI_FLAGS dwFlags);

	[DllImport("credui.dll", CharSet = CharSet.Unicode)]
	internal static extern CredUIReturnCodes CredUIPromptForWindowsCredentials(ref CREDUI_INFO pUiInfo, uint dwAuthError, ref uint pulAuthPackage, IntPtr pvInAuthBuffer, uint ulInAuthBufferSize, out IntPtr ppvOutAuthBuffer, out uint pulOutAuthBufferSize, [MarshalAs(UnmanagedType.Bool)] ref bool pfSave, CredUIWinFlags dwFlags);

	[DllImport("credui.dll", CharSet = CharSet.Unicode, EntryPoint = "CredUIConfirmCredentialsW", SetLastError = true)]
	internal static extern int CredUIConfirmCredentials(string targetName, bool confirm);

	[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "CredDeleteW", SetLastError = true)]
	internal static extern bool CredDelete(string pszTargetName, uint type, uint flags);

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "InternetGetCookieExW", ExactSpelling = true, SetLastError = true)]
	internal static extern bool InternetGetCookieEx([In] string url, [In] string cookieName, [Out] StringBuilder cookieData, [In][Out] ref uint pchCookieData, uint flags, IntPtr reserved);

	[DllImport("wininet.dll", CharSet = CharSet.Unicode, EntryPoint = "InternetSetCookieExW", ExactSpelling = true, SetLastError = true)]
	internal static extern bool InternetSetCookieEx([In] string lpszUrlName, [In] string lpszCookieName, [In] string lpszCookieData, [In] uint dwFlags, [In] IntPtr dwReserved);

	[DllImport("credui.dll", CharSet = CharSet.Unicode, EntryPoint = "CredUIParseUserNameW")]
	internal static extern CredUIReturnCodes CredUIParseUserName(string userName, StringBuilder user, int userMaxChars, StringBuilder domain, int domainMaxChars);
}
