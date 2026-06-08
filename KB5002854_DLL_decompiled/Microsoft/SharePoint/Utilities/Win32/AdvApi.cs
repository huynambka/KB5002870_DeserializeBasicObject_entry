using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities.Win32;

[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
[SuppressUnmanagedCodeSecurity]
internal sealed class AdvApi
{
	public enum SID_AUTHORITY
	{
		SECURITY_NULL_SID_AUTHORITY = 0,
		SECURITY_WORLD_SID_AUTHORITY = 1,
		SECURITY_LOCAL_SID_AUTHORITY = 2,
		SECURITY_CREATOR_SID_AUTHORITY = 3,
		SECURITY_NT_AUTHORITY = 5
	}

	public enum RID_AUTHORITY
	{
		SECURITY_WORLD_RID
	}

	public struct SID_IDENTIFIER_AUTHORITY
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
		public byte[] Value;
	}

	public struct SID
	{
		public byte Revision;

		public byte SubAuthorityCount;

		[MarshalAs(UnmanagedType.Struct)]
		public SID_IDENTIFIER_AUTHORITY IdentifierAuthority;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
		public int[] SubAuthority;
	}

	public enum SID_NAME_USE
	{
		SidTypeUser = 1,
		SidTypeGroup,
		SidTypeDomain,
		SidTypeAlias,
		SidTypeWellKnownGroup,
		SidTypeDeletedAccount,
		SidTypeInvalid,
		SidTypeUnknown,
		SidTypeComputer
	}

	public struct LUID
	{
		public long LowPart;

		public long HighPart;
	}

	public struct LUID_AND_ATTRIBUTES
	{
		[MarshalAs(UnmanagedType.Struct)]
		public LUID Luid;

		public long Attributes;
	}

	public struct TOKEN_PRIVILEGES
	{
		public long PrivilegeCount;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public LUID_AND_ATTRIBUTES[] Privileges;
	}

	public enum LogonType
	{
		Interactive = 2,
		Network = 3,
		Batch = 4,
		Service = 5,
		Unlock = 7,
		ClearText = 8,
		NewCredentials = 9
	}

	public enum LogonProvider
	{
		Default,
		WinNT35,
		WinNT40,
		WinNT50
	}

	public enum DS_NAME_FLAGS
	{
		DS_NAME_NO_FLAGS,
		DS_NAME_FLAG_SYNTACTICAL_ONLY,
		DS_NAME_FLAG_EVAL_AT_DC
	}

	public enum DS_NAME_FORMAT
	{
		DS_UNKNOWN_NAME = 0,
		DS_FQDN_1779_NAME = 1,
		DS_NT4_ACCOUNT_NAME = 2,
		DS_DISPLAY_NAME = 3,
		DS_UNIQUE_ID_NAME = 6,
		DS_CANONICAL_NAME = 7,
		DS_USER_PRINCIPAL_NAME = 8,
		DS_CANONICAL_NAME_EX = 9,
		DS_SERVICE_PRINCIPAL_NAME = 10,
		DS_SID_OR_SID_HISTORY_NAME = 11
	}

	public struct DS_NAME_RESULT
	{
		public int cItems;

		public IntPtr prItem;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DS_NAME_RESULT_ITEM
	{
		public DS_NAME_ERROR status;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string pDomain;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string pName;
	}

	public enum DS_NAME_ERROR
	{
		DS_NAME_NO_ERROR,
		DS_NAME_ERROR_RESOLVING,
		DS_NAME_ERROR_NOT_FOUND,
		DS_NAME_ERROR_NOT_UNIQUE,
		DS_NAME_ERROR_NO_MAPPING,
		DS_NAME_ERROR_DOMAIN_ONLY,
		DS_NAME_ERROR_NO_SYNTACTICAL_MAPPING
	}

	public enum EXTENDED_NAME_FORMAT
	{
		NameUnknown = 0,
		NameFullyQualifiedDN = 1,
		NameSamCompatible = 2,
		NameDisplay = 3,
		NameUniqueId = 6,
		NameCanonical = 7,
		NameUserPrincipal = 8,
		NameCanonicalEx = 9,
		NameServicePrincipal = 10,
		NameDnsDomain = 12
	}

	public struct _USER_INFO_10
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string name;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string comment;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string usr_comment;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string fullname;
	}

	internal enum WELL_KNOWN_SID_TYPE
	{
		WinNullSid,
		WinWorldSid,
		WinLocalSid,
		WinCreatorOwnerSid,
		WinCreatorGroupSid,
		WinCreatorOwnerServerSid,
		WinCreatorGroupServerSid,
		WinNtAuthoritySid,
		WinDialupSid,
		WinNetworkSid,
		WinBatchSid,
		WinInteractiveSid,
		WinServiceSid,
		WinAnonymousSid,
		WinProxySid,
		WinEnterpriseControllersSid,
		WinSelfSid,
		WinAuthenticatedUserSid,
		WinRestrictedCodeSid,
		WinTerminalServerSid,
		WinRemoteLogonIdSid,
		WinLogonIdsSid,
		WinLocalSystemSid,
		WinLocalServiceSid,
		WinNetworkServiceSid,
		WinBuiltinDomainSid,
		WinBuiltinAdministratorsSid,
		WinBuiltinUsersSid,
		WinBuiltinGuestsSid,
		WinBuiltinPowerUsersSid,
		WinBuiltinAccountOperatorsSid,
		WinBuiltinSystemOperatorsSid,
		WinBuiltinPrintOperatorsSid,
		WinBuiltinBackupOperatorsSid,
		WinBuiltinReplicatorSid,
		WinBuiltinPreWindows2000CompatibleAccessSid,
		WinBuiltinRemoteDesktopUsersSid,
		WinBuiltinNetworkConfigurationOperatorsSid,
		WinAccountAdministratorSid,
		WinAccountGuestSid,
		WinAccountKrbtgtSid,
		WinAccountDomainAdminsSid,
		WinAccountDomainUsersSid,
		WinAccountDomainGuestsSid,
		WinAccountComputersSid,
		WinAccountControllersSid,
		WinAccountCertAdminsSid,
		WinAccountSchemaAdminsSid,
		WinAccountEnterpriseAdminsSid,
		WinAccountPolicyAdminsSid,
		WinAccountRasAndIasServersSid,
		WinNTLMAuthenticationSid,
		WinDigestAuthenticationSid,
		WinSChannelAuthenticationSid,
		WinThisOrganizationSid,
		WinOtherOrganizationSid,
		WinBuiltinIncomingForestTrustBuildersSid,
		WinBuiltinPerfMonitoringUsersSid,
		WinBuiltinPerfLoggingUsersSid
	}

	internal static class NativeMethods
	{
		[DllImport("secur32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern byte GetUserNameEx(EXTENDED_NAME_FORMAT NameFormat, StringBuilder lpNameBuffer, ref ulong nSize);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int DsBind(StringBuilder DomainController, StringBuilder DnsDomainName, out IntPtr hDS);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int DsUnBind(IntPtr hDS);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int DsCrackNames(SafeDirectoryServiceHandle hDS, DS_NAME_FLAGS flags, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] rpNames, out IntPtr ppResult);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		public static extern void DsFreeNameResult(IntPtr pResult);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool ConvertSidToStringSid(ref SID Sid, out IntPtr StringSid);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool LookupAccountSid(string SystemName, ref SID Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SID_NAME_USE peUse);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool LookupAccountName(string strlpSystemName, string strAccountName, out SID Sid, ref int cbSid, StringBuilder DomainName, ref int cbDomainName, out SID_NAME_USE peUse);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool ConvertStringSidToSid(string strSid, out IntPtr pSid);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr LocalFree(IntPtr hMem);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool InitializeSid(ref SID Sid, ref SID_IDENTIFIER_AUTHORITY pIdentifierAuthority, byte nSubAuthorityCount);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool CheckTokenMembership(IntPtr hToken, ref SID Sid, ref bool pfIsMember);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool IsValidSid(ref SID Sid);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int GetLengthSid(ref SID Sid);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int GetSidLengthRequired(byte nSubAuthorityCount);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool LogonUser(string UserName, string Domain, string Password, LogonType LogonType, LogonProvider LogonProvider, out IntPtr phToken);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool DuplicateToken(IntPtr existingTokenHandle, SECURITY_IMPERSONATION_LEVEL impersonationLevel, out IntPtr duplicateTokenHandle);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ImpersonateSelf(SECURITY_IMPERSONATION_LEVEL ImpersonationLevel);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool RevertToSelf();

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool OpenProcessToken(IntPtr ProcessHandle, TokenAccessRights DesiredAccess, out IntPtr TokenHandle);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaOpenPolicy([MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING SystemName, [MarshalAs(UnmanagedType.LPStruct)] LSA_OBJECT_ATTRIBUTES ObjectAttributes, PolicyAccessMask DesiredAccess, out IntPtr PolicyHandle);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaStorePrivateData(IntPtr PolicyHandle, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING KeyName, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING PrivateData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaRetrievePrivateData(IntPtr PolicyHandle, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING KeyName, [MarshalAs(UnmanagedType.LPStruct)] out LSA_UNICODE_STRING PrivateData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaAddAccountRights(IntPtr PolicyHandle, byte[] AccountSid, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING UserRights, uint CountOfRights);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaFreeMemory(IntPtr Buffer);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaFreeMemory([MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING Buffer);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaClose(IntPtr ObjectHandle);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int LsaNtStatusToWinError(NTSTATUS status);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SID_NAME_USE peUse);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern NTSTATUS CrackSingleName(DS_NAME_FORMAT FormatOffered, bool PerformAtGC, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING NameInput, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING Prefix, DS_NAME_FORMAT RequestedFormat, [MarshalAs(UnmanagedType.LPStruct)] out LSA_UNICODE_STRING CrackedName, [MarshalAs(UnmanagedType.LPStruct)] out LSA_UNICODE_STRING DnsDomainName, out uint SubStatus);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CreateWellKnownSid(WELL_KNOWN_SID_TYPE WellKnownSidType, IntPtr DomainSid, IntPtr pSid, ref int cbSid);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool IsWellKnownSid(byte[] pSid, WELL_KNOWN_SID_TYPE WellKnownSidType);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out SID_NAME_USE peUse);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr OpenSCManager(string lpMachineName, string lpDatabaseName, ServiceControlManagerAccessRights desiredAccess);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr OpenService(IntPtr hSCManager, string lpServiceName, ServiceAccessRights desiredAccess);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CloseServiceHandle(IntPtr hSCObject);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ChangeServiceConfig(IntPtr hService, ServiceType serviceType, ServiceStartType startType, ServiceErrorControlType errorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegCreateKeyEx(UIntPtr hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, RegistryAccessRights samDesired, SECURITY_ATTRIBUTES lpSecurityAttributes, out UIntPtr phkResult, out int lpdwDisposition);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegDeleteKey(UIntPtr hKey, string lpSubKey);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegOpenKeyEx(UIntPtr hKey, string lpSubKey, int ulOptions, RegistryAccessRights samDesired, out UIntPtr phkResult);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegCloseKey(UIntPtr hKey);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, ref int lpData, int cbData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, string lpData, int cbData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, [Out] byte[] lpData, ref int lpcbData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, ref int lpData, ref int lpcbData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, StringBuilder lpData, ref int lpcbData);

		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern Win32Error RegDeleteValue(UIntPtr hKey, string lpValueName);
	}

	internal sealed class SafeDirectoryServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		private SafeDirectoryServiceHandle()
			: base(ownsHandle: true)
		{
		}

		public static SafeDirectoryServiceHandle Bind()
		{
			return Bind(null, null);
		}

		public static SafeDirectoryServiceHandle Bind(string domainControllerName, string dnsDomainName)
		{
			SafeDirectoryServiceHandle directoryServiceHandle;
			int num = DsBind(domainControllerName, dnsDomainName, out directoryServiceHandle);
			if (num != 0)
			{
				directoryServiceHandle.SetHandleAsInvalid();
				throw new Win32Exception(num);
			}
			return directoryServiceHandle;
		}

		protected override bool ReleaseHandle()
		{
			return 0 == DsUnBind(handle);
		}

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		private static extern int DsBind(string domainControllerName, string dnsDomainName, out SafeDirectoryServiceHandle directoryServiceHandle);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		private static extern int DsUnBind(IntPtr directoryServiceHandle);
	}

	public const int SECURITY_BUILTIN_DOMAIN_RID = 32;

	public const int DOMAIN_ALIAS_RID_ADMINS = 544;

	internal const int SID_MAX_SUB_AUTHORITIES = 15;

	internal static readonly int SECURITY_MAX_SID_SIZE = 8 + 15 * IntPtr.Size;

	public static string str_EveryoneAccount
	{
		get
		{
			SID Sid = default(SID);
			SID_IDENTIFIER_AUTHORITY pIdentifierAuthority = new SID_IDENTIFIER_AUTHORITY
			{
				Value = new byte[6] { 0, 0, 0, 0, 0, 1 }
			};
			int[] subAuthority = new int[15];
			Sid.SubAuthority = subAuthority;
			Sid.IdentifierAuthority = pIdentifierAuthority;
			if (!InitializeSid(ref Sid, ref pIdentifierAuthority, 1))
			{
				return null;
			}
			Sid.SubAuthority[0] = 0;
			StringBuilder stringBuilder = new StringBuilder(256);
			StringBuilder domainName = new StringBuilder(256);
			int cbName = 256;
			int cbDomainName = 256;
			SID_NAME_USE peUse = SID_NAME_USE.SidTypeUnknown;
			if (!LookupAccountSid(null, ref Sid, stringBuilder, ref cbName, domainName, ref cbDomainName, ref peUse))
			{
				return null;
			}
			return stringBuilder.ToString();
		}
	}

	public static byte[] EveryoneSID
	{
		get
		{
			SID Sid = default(SID);
			SID_IDENTIFIER_AUTHORITY pIdentifierAuthority = new SID_IDENTIFIER_AUTHORITY
			{
				Value = new byte[6] { 0, 0, 0, 0, 0, 1 }
			};
			int[] subAuthority = new int[15];
			Sid.SubAuthority = subAuthority;
			Sid.IdentifierAuthority = pIdentifierAuthority;
			if (!InitializeSid(ref Sid, ref pIdentifierAuthority, 1))
			{
				return null;
			}
			Sid.SubAuthority[0] = 0;
			if (IsValidSid(ref Sid))
			{
				int lengthSid = GetLengthSid(ref Sid);
				byte[] array = new byte[lengthSid];
				if (array != null && lengthSid > 8)
				{
					int num = 0;
					array[num++] = Sid.Revision;
					array[num++] = Sid.SubAuthorityCount;
					int i;
					for (i = 0; i < 6; i++)
					{
						if (num >= lengthSid)
						{
							break;
						}
						array[num++] = Sid.IdentifierAuthority.Value[i];
					}
					if (i < 6)
					{
						return null;
					}
					for (i = 0; i < Sid.SubAuthorityCount; i++)
					{
						if (num >= lengthSid)
						{
							break;
						}
						byte[] bytes = BitConverter.GetBytes(Sid.SubAuthority[i]);
						for (int j = 0; j < bytes.Length; j++)
						{
							array[num++] = bytes[j];
						}
					}
					if (i < Sid.SubAuthorityCount)
					{
						return null;
					}
					return (byte[])array.Clone();
				}
				return null;
			}
			return null;
		}
	}

	private AdvApi()
	{
	}

	public static bool ConvertStringSidToSid(string strSid, out SID Sid)
	{
		IntPtr pSid = (IntPtr)0;
		if (ConvertStringSidToSid(strSid, out pSid))
		{
			Sid = (SID)Marshal.PtrToStructure(pSid, typeof(SID));
			LocalFree(pSid);
			return true;
		}
		Sid = default(SID);
		return false;
	}

	public static bool NetUserGetInfo(string servername, string username, int level, ref _USER_INFO_10 info)
	{
		IntPtr pInfo;
		int num = NetUserGetInfo(servername, username, level, out pInfo);
		if (username.IndexOf('\\') > 0)
		{
			username = username.Substring(username.IndexOf('\\'));
		}
		NetUserGetInfo(servername, username, level, out pInfo);
		if (num == 0)
		{
			info = (_USER_INFO_10)Marshal.PtrToStructure(pInfo, typeof(_USER_INFO_10));
			return true;
		}
		return false;
	}

	public static bool IsCurrentUserMemberOfLocalAdmin()
	{
		SID Sid = default(SID);
		SID_IDENTIFIER_AUTHORITY pIdentifierAuthority = default(SID_IDENTIFIER_AUTHORITY);
		bool pfIsMember = false;
		pIdentifierAuthority.Value = new byte[6] { 0, 0, 0, 0, 0, 5 };
		Sid.SubAuthority = new int[15]
		{
			32, 544, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0
		};
		Sid.IdentifierAuthority = pIdentifierAuthority;
		if (!InitializeSid(ref Sid, ref pIdentifierAuthority, 2))
		{
			throw new Win32Exception();
		}
		IntPtr hToken = new IntPtr(0);
		if (IsValidSid(ref Sid))
		{
			if (!CheckTokenMembership(hToken, ref Sid, ref pfIsMember))
			{
				throw new Win32Exception();
			}
			return pfIsMember;
		}
		throw new Win32Exception();
	}

	internal static void LsaAddAccountRights(string accountName, string userRight)
	{
		if (accountName == null)
		{
			throw new ArgumentNullException("accountName");
		}
		if (userRight == null)
		{
			throw new ArgumentNullException("userRight");
		}
		byte[] accountSid = LookupAccountName(accountName);
		LSA_OBJECT_ATTRIBUTES objectAttributes = new LSA_OBJECT_ATTRIBUTES();
		IntPtr PolicyHandle;
		NTSTATUS nTSTATUS = LsaOpenPolicy(null, objectAttributes, PolicyAccessMask.POLICY_CREATE_ACCOUNT | PolicyAccessMask.POLICY_LOOKUP_NAMES, out PolicyHandle);
		if (nTSTATUS == NTSTATUS.STATUS_SUCCESS)
		{
			try
			{
				LSA_UNICODE_STRING userRights = new LSA_UNICODE_STRING(userRight);
				nTSTATUS = LsaAddAccountRights(PolicyHandle, accountSid, userRights, 1u);
				if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
				{
					throw new Win32Exception(LsaNtStatusToWinError(nTSTATUS));
				}
				return;
			}
			finally
			{
				LsaClose(PolicyHandle);
				PolicyHandle = IntPtr.Zero;
			}
		}
		throw new Win32Exception(LsaNtStatusToWinError(nTSTATUS));
	}

	internal static string LookupAccountByWellKnownSidType(WELL_KNOWN_SID_TYPE sidType)
	{
		int cbSid = SECURITY_MAX_SID_SIZE * 8;
		IntPtr intPtr = Marshal.AllocHGlobal(cbSid);
		try
		{
			if (CreateWellKnownSid(sidType, IntPtr.Zero, intPtr, ref cbSid))
			{
				SID_NAME_USE peUse = SID_NAME_USE.SidTypeUnknown;
				int cbDomainName = 256;
				StringBuilder stringBuilder = new StringBuilder(cbDomainName);
				int cbName = 256;
				StringBuilder stringBuilder2 = new StringBuilder(cbName);
				if (LookupAccountSid(null, intPtr, stringBuilder2, ref cbName, stringBuilder, ref cbDomainName, ref peUse))
				{
					return string.Concat(stringBuilder, "\\", stringBuilder2);
				}
				throw new Win32Exception();
			}
			throw new Win32Exception();
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
	}

	internal static string LookupAccountByStringSid(string sid)
	{
		string text = null;
		if (ConvertStringSidToSid(sid, out IntPtr pSid))
		{
			try
			{
				SID_NAME_USE peUse = SID_NAME_USE.SidTypeUnknown;
				int cbDomainName = 256;
				StringBuilder stringBuilder = new StringBuilder(cbDomainName);
				int cbName = 256;
				StringBuilder stringBuilder2 = new StringBuilder(cbName);
				if (!LookupAccountSid(null, pSid, stringBuilder2, ref cbName, stringBuilder, ref cbDomainName, ref peUse))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				return string.Concat(stringBuilder, "\\", stringBuilder2);
			}
			finally
			{
				Kernel.LocalFree(pSid);
				pSid = IntPtr.Zero;
			}
		}
		throw new Win32Exception(Marshal.GetLastWin32Error());
	}

	internal static byte[] LookupAccountName(string accountName)
	{
		string domainName;
		return LookupAccountName(accountName, out domainName);
	}

	internal static string GetLoginFromAccountName(string accountName)
	{
		LookupAccountName(accountName, out var domainName);
		return domainName.TrimEnd() + "\\" + accountName.TrimStart();
	}

	internal static byte[] LookupAccountName(string accountName, out string domainName)
	{
		SID_NAME_USE use;
		return LookupAccountName(accountName, out domainName, out use);
	}

	internal static byte[] LookupAccountName(string accountName, out string domainName, out SID_NAME_USE use)
	{
		if (accountName == null)
		{
			throw new ArgumentNullException("accountName");
		}
		int cbSid = 64;
		int cchReferencedDomainName = 64;
		StringBuilder stringBuilder = new StringBuilder(cchReferencedDomainName);
		IntPtr intPtr = Marshal.AllocHGlobal(cbSid);
		try
		{
			if (!LookupAccountName(null, accountName, intPtr, ref cbSid, stringBuilder, ref cchReferencedDomainName, out use))
			{
				if (122 != Marshal.GetLastWin32Error())
				{
					throw new Win32Exception();
				}
				if (64 < cbSid)
				{
					intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr(cbSid));
				}
				if (64 < cchReferencedDomainName)
				{
					stringBuilder.EnsureCapacity(cchReferencedDomainName);
				}
				if (!LookupAccountName(null, accountName, intPtr, ref cbSid, stringBuilder, ref cchReferencedDomainName, out use))
				{
					throw new Win32Exception();
				}
			}
			byte[] array = new byte[cbSid];
			Marshal.Copy(intPtr, array, 0, cbSid);
			domainName = stringBuilder.ToString();
			return array;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
	}

	public static int GetUserNameEx(EXTENDED_NAME_FORMAT NameFormat, StringBuilder lpNameBuffer, ref ulong nSize)
	{
		int userNameEx = NativeMethods.GetUserNameEx(NameFormat, lpNameBuffer, ref nSize);
		if (userNameEx == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return userNameEx;
	}

	public static int DsBind(StringBuilder DomainController, StringBuilder DnsDomainName, out IntPtr hDS)
	{
		int num = NativeMethods.DsBind(DomainController, DnsDomainName, out hDS);
		if (num != 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return num;
	}

	public static int DsUnBind(IntPtr hDS)
	{
		int num = NativeMethods.DsUnBind(hDS);
		if (num != 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return num;
	}

	public static int DsCrackNames(SafeDirectoryServiceHandle hDS, DS_NAME_FLAGS flags, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired, int cNames, string[] rpNames, out IntPtr ppResult)
	{
		int num = NativeMethods.DsCrackNames(hDS, flags, formatOffered, formatDesired, cNames, rpNames, out ppResult);
		if (num != 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return num;
	}

	public static void DsFreeNameResult(IntPtr pResult)
	{
		NativeMethods.DsFreeNameResult(pResult);
	}

	public static bool ConvertSidToStringSid(ref SID Sid, out IntPtr StringSid)
	{
		if (!NativeMethods.ConvertSidToStringSid(ref Sid, out StringSid))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static bool LookupAccountSid(string SystemName, ref SID Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SID_NAME_USE peUse)
	{
		if (!NativeMethods.LookupAccountSid(SystemName, ref Sid, Name, ref cbName, DomainName, ref cbDomainName, ref peUse))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static bool LookupAccountName(string strlpSystemName, string strAccountName, out SID Sid, ref int cbSid, StringBuilder DomainName, ref int cbDomainName, out SID_NAME_USE peUse)
	{
		bool flag = NativeMethods.LookupAccountName(strlpSystemName, strAccountName, out Sid, ref cbSid, DomainName, ref cbDomainName, out peUse);
		if (!flag)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error != 122)
			{
				throw new Win32Exception(lastWin32Error);
			}
		}
		return flag;
	}

	public static bool ConvertStringSidToSid(string strSid, out IntPtr pSid)
	{
		if (!NativeMethods.ConvertStringSidToSid(strSid, out pSid))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static IntPtr LocalFree(IntPtr hMem)
	{
		IntPtr intPtr = NativeMethods.LocalFree(hMem);
		if (intPtr != IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return intPtr;
	}

	public static int NetUserGetInfo(string servername, string username, int level, out IntPtr pInfo)
	{
		int num = NetApi.NetUserGetInfo(servername, username, level, out pInfo);
		if (num != 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return num;
	}

	public static bool InitializeSid(ref SID Sid, ref SID_IDENTIFIER_AUTHORITY pIdentifierAuthority, byte nSubAuthorityCount)
	{
		if (!NativeMethods.InitializeSid(ref Sid, ref pIdentifierAuthority, nSubAuthorityCount))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static bool CheckTokenMembership(IntPtr hToken, ref SID Sid, ref bool pfIsMember)
	{
		if (!NativeMethods.CheckTokenMembership(hToken, ref Sid, ref pfIsMember))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static bool IsValidSid(ref SID Sid)
	{
		if (!NativeMethods.IsValidSid(ref Sid))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static int GetLengthSid(ref SID Sid)
	{
		return NativeMethods.GetLengthSid(ref Sid);
	}

	public static int GetSidLengthRequired(byte nSubAuthorityCount)
	{
		return NativeMethods.GetSidLengthRequired(nSubAuthorityCount);
	}

	public static bool LogonUser(string UserName, string Domain, string Password, LogonType LogonType, LogonProvider LogonProvider, out IntPtr phToken)
	{
		if (!NativeMethods.LogonUser(UserName, Domain, Password, LogonType, LogonProvider, out phToken))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	public static bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes)
	{
		if (!NativeMethods.GetDiskFreeSpaceEx(directoryName, out freeBytesAvailable, out totalNumberOfBytes, out totalNumberOfFreeBytes))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool DuplicateToken(IntPtr existingTokenHandle, SECURITY_IMPERSONATION_LEVEL impersonationLevel, out IntPtr duplicateTokenHandle)
	{
		if (!NativeMethods.DuplicateToken(existingTokenHandle, impersonationLevel, out duplicateTokenHandle))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool ImpersonateLoggedOnUser(IntPtr hToken)
	{
		if (!NativeMethods.ImpersonateLoggedOnUser(hToken))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool ImpersonateSelf(SECURITY_IMPERSONATION_LEVEL ImpersonationLevel)
	{
		if (!NativeMethods.ImpersonateSelf(ImpersonationLevel))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool RevertToSelf()
	{
		if (!NativeMethods.RevertToSelf())
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool OpenProcessToken(IntPtr ProcessHandle, TokenAccessRights DesiredAccess, out IntPtr TokenHandle)
	{
		if (!NativeMethods.OpenProcessToken(ProcessHandle, DesiredAccess, out TokenHandle))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle)
	{
		return NativeMethods.OpenThreadToken(ThreadHandle, DesiredAccess, OpenAsSelf, out TokenHandle);
	}

	internal static bool SetThreadToken(IntPtr Thread, IntPtr Token)
	{
		if (!NativeMethods.SetThreadToken(Thread, Token))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static NTSTATUS LsaOpenPolicy(LSA_UNICODE_STRING SystemName, LSA_OBJECT_ATTRIBUTES ObjectAttributes, PolicyAccessMask DesiredAccess, out IntPtr PolicyHandle)
	{
		return NativeMethods.LsaOpenPolicy(SystemName, ObjectAttributes, DesiredAccess, out PolicyHandle);
	}

	internal static NTSTATUS LsaStorePrivateData(IntPtr PolicyHandle, LSA_UNICODE_STRING KeyName, LSA_UNICODE_STRING PrivateData)
	{
		return NativeMethods.LsaStorePrivateData(PolicyHandle, KeyName, PrivateData);
	}

	internal static NTSTATUS LsaRetrievePrivateData(IntPtr PolicyHandle, LSA_UNICODE_STRING KeyName, out LSA_UNICODE_STRING PrivateData)
	{
		return NativeMethods.LsaRetrievePrivateData(PolicyHandle, KeyName, out PrivateData);
	}

	private static NTSTATUS LsaAddAccountRights(IntPtr PolicyHandle, byte[] AccountSid, LSA_UNICODE_STRING UserRights, uint CountOfRights)
	{
		return NativeMethods.LsaAddAccountRights(PolicyHandle, AccountSid, UserRights, CountOfRights);
	}

	internal static NTSTATUS LsaFreeMemory(IntPtr Buffer)
	{
		return NativeMethods.LsaFreeMemory(Buffer);
	}

	internal static NTSTATUS LsaFreeMemory(LSA_UNICODE_STRING Buffer)
	{
		return NativeMethods.LsaFreeMemory(Buffer);
	}

	internal static NTSTATUS LsaClose(IntPtr ObjectHandle)
	{
		return NativeMethods.LsaClose(ObjectHandle);
	}

	internal static int LsaNtStatusToWinError(NTSTATUS status)
	{
		return NativeMethods.LsaNtStatusToWinError(status);
	}

	private static bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SID_NAME_USE peUse)
	{
		if (!NativeMethods.LookupAccountSid(SystemName, Sid, Name, ref cbName, DomainName, ref cbDomainName, ref peUse))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static NTSTATUS CrackSingleName(DS_NAME_FORMAT FormatOffered, bool PerformAtGC, LSA_UNICODE_STRING NameInput, LSA_UNICODE_STRING Prefix, DS_NAME_FORMAT RequestedFormat, out LSA_UNICODE_STRING CrackedName, out LSA_UNICODE_STRING DnsDomainName, out uint SubStatus)
	{
		NTSTATUS nTSTATUS = NativeMethods.CrackSingleName(FormatOffered, PerformAtGC, NameInput, Prefix, RequestedFormat, out CrackedName, out DnsDomainName, out SubStatus);
		if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return nTSTATUS;
	}

	private static bool CreateWellKnownSid(WELL_KNOWN_SID_TYPE WellKnownSidType, IntPtr DomainSid, IntPtr pSid, ref int cbSid)
	{
		if (!NativeMethods.CreateWellKnownSid(WellKnownSidType, DomainSid, pSid, ref cbSid))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool IsWellKnownSid(byte[] pSid, WELL_KNOWN_SID_TYPE WellKnownSidType)
	{
		return NativeMethods.IsWellKnownSid(pSid, WellKnownSidType);
	}

	internal static bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out SID_NAME_USE peUse)
	{
		bool flag = NativeMethods.LookupAccountName(lpSystemName, lpAccountName, Sid, ref cbSid, ReferencedDomainName, ref cchReferencedDomainName, out peUse);
		if (!flag)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error != 122)
			{
				throw new Win32Exception(lastWin32Error);
			}
		}
		return flag;
	}

	internal static IntPtr OpenSCManager(string lpMachineName, string lpDatabaseName, ServiceControlManagerAccessRights desiredAccess)
	{
		IntPtr intPtr = NativeMethods.OpenSCManager(lpMachineName, lpDatabaseName, desiredAccess);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return intPtr;
	}

	internal static IntPtr OpenService(IntPtr hSCManager, string lpServiceName, ServiceAccessRights desiredAccess)
	{
		IntPtr intPtr = NativeMethods.OpenService(hSCManager, lpServiceName, desiredAccess);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return intPtr;
	}

	internal static bool CloseServiceHandle(IntPtr hSCObject)
	{
		if (!NativeMethods.CloseServiceHandle(hSCObject))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static bool ChangeServiceConfig(IntPtr hService, ServiceType serviceType, ServiceStartType startType, ServiceErrorControlType errorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName)
	{
		if (!NativeMethods.ChangeServiceConfig(hService, serviceType, startType, errorControl, lpBinaryPathName, lpLoadOrderGroup, lpdwTagId, lpDependencies, lpServiceStartName, lpPassword, lpDisplayName))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static Win32Error RegCreateKeyEx(UIntPtr hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, RegistryAccessRights samDesired, SECURITY_ATTRIBUTES lpSecurityAttributes, out UIntPtr phkResult, out int lpdwDisposition)
	{
		return NativeMethods.RegCreateKeyEx(hKey, lpSubKey, Reserved, lpClass, dwOptions, samDesired, lpSecurityAttributes, out phkResult, out lpdwDisposition);
	}

	internal static Win32Error RegDeleteKey(UIntPtr hKey, string lpSubKey)
	{
		return NativeMethods.RegDeleteKey(hKey, lpSubKey);
	}

	internal static Win32Error RegOpenKeyEx(UIntPtr hKey, string lpSubKey, int ulOptions, RegistryAccessRights samDesired, out UIntPtr phkResult)
	{
		return NativeMethods.RegOpenKeyEx(hKey, lpSubKey, ulOptions, samDesired, out phkResult);
	}

	internal static Win32Error RegCloseKey(UIntPtr hKey)
	{
		return NativeMethods.RegCloseKey(hKey);
	}

	internal static Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, ref int lpData, int cbData)
	{
		return NativeMethods.RegSetValueEx(hKey, lpValueName, Reserved, dwType, ref lpData, cbData);
	}

	internal static Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, string lpData, int cbData)
	{
		return NativeMethods.RegSetValueEx(hKey, lpValueName, Reserved, dwType, lpData, cbData);
	}

	internal static Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, [Out] byte[] lpData, ref int lpcbData)
	{
		return NativeMethods.RegQueryValueEx(hKey, lpValueName, lpReserved, ref lpType, lpData, ref lpcbData);
	}

	internal static Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, ref int lpData, ref int lpcbData)
	{
		return NativeMethods.RegQueryValueEx(hKey, lpValueName, lpReserved, ref lpType, ref lpData, ref lpcbData);
	}

	internal static Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, StringBuilder lpData, ref int lpcbData)
	{
		return NativeMethods.RegQueryValueEx(hKey, lpValueName, lpReserved, ref lpType, lpData, ref lpcbData);
	}

	internal static Win32Error RegDeleteValue(UIntPtr hKey, string lpValueName)
	{
		return NativeMethods.RegDeleteValue(hKey, lpValueName);
	}

	internal static string GetNT4AccountName(string name)
	{
		string text = null;
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (0 >= name.IndexOf('@'))
		{
			if (0 >= name.IndexOf('\\'))
			{
				string domainName = null;
				LookupAccountName(name, out domainName, out var _);
				return domainName + "\\" + name;
			}
			return name;
		}
		return TranslateUserName(name, DS_NAME_FORMAT.DS_USER_PRINCIPAL_NAME, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME);
	}

	private static string TranslateUserName(string name, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		string text = null;
		IntPtr ppResult = IntPtr.Zero;
		try
		{
			using SafeDirectoryServiceHandle hDS = SafeDirectoryServiceHandle.Bind();
			int num = NativeMethods.DsCrackNames(hDS, DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[1] { name }, out ppResult);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			if (IntPtr.Zero == ppResult)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An unexpected error occurred while translating user name '{0}' to a Windows account name.", new object[1] { name }));
			}
			DS_NAME_RESULT dS_NAME_RESULT = (DS_NAME_RESULT)Marshal.PtrToStructure(ppResult, typeof(DS_NAME_RESULT));
			if (dS_NAME_RESULT.cItems != 1)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Name '{0}' could not translated to a Windows account name.", new object[1] { name }));
			}
			IntPtr prItem = dS_NAME_RESULT.prItem;
			DS_NAME_RESULT_ITEM dS_NAME_RESULT_ITEM = (DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(prItem, typeof(DS_NAME_RESULT_ITEM));
			if (dS_NAME_RESULT_ITEM.status != DS_NAME_ERROR.DS_NAME_NO_ERROR)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An error occurred while translating user name '{0}' to a Windows account name. ({1})", new object[2] { name, dS_NAME_RESULT_ITEM.status }));
			}
			return dS_NAME_RESULT_ITEM.pName;
		}
		finally
		{
			if (ppResult != IntPtr.Zero)
			{
				NativeMethods.DsFreeNameResult(ppResult);
				ppResult = IntPtr.Zero;
			}
		}
	}
}
