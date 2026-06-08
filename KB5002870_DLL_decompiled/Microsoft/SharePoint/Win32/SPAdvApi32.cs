using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Win32;

internal static class SPAdvApi32
{
	[SuppressUnmanagedCodeSecurity]
	[SuppressUnmanagedCodeSecurity]
	internal class UnsafeNativeMethods
	{
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptAcquireContext(out IntPtr phProv, string pszContainer, string pszProvider, uint dwProvType, uint dwFlags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptReleaseContext(IntPtr hProv, uint dwFlags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptCreateHash(IntPtr hProv, uint Algid, IntPtr hKey, uint dwFlags, out IntPtr phHash);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDestroyHash(IntPtr hHash);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptHashData(IntPtr hHash, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, uint dwDataLen, uint dwFlags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDeriveKey(IntPtr hProv, uint Algid, IntPtr hBaseData, uint dwFlags, out IntPtr phKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDestroyKey(IntPtr hKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptExportKey(IntPtr hKey, IntPtr hExpKey, uint dwBlobType, uint dwFlags, [MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptImportKey(IntPtr hProv, [In][MarshalAs(UnmanagedType.LPArray)] byte[] pbData, uint dwDataLen, IntPtr hPubKey, uint dwFlags, out IntPtr phKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptGenKey(IntPtr hProv, uint Algid, uint dwFlags, out IntPtr phKey);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CryptEncrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [In][MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen, uint dwBufLen);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CryptDecrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [In][MarshalAs(UnmanagedType.LPArray)][Out] byte[] pbData, ref uint pdwDataLen);

		[DllImport("Advapi32.dll", SetLastError = true)]
		internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, out uint data, ref uint length, uint flags);

		[DllImport("Advapi32.dll", SetLastError = true)]
		internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, [MarshalAs(UnmanagedType.LPArray)][Out] byte[] digest, ref uint length, uint flags);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern uint GetSecurityDescriptorDacl(IntPtr pSecurityDescriptor, out int lpbDaclPresent, ref IntPtr pDacl, out int lpbDaclDefaulted);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern void BuildExplicitAccessWithName(IntPtr pExplicitAccess, string pTrusteeName, uint AccessPermissions, ACCESS_MODE AccessMode, INHERITANCE_MODE Inheritance);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern uint SetEntriesInAcl(uint cCountOfExplicitEntries, IntPtr pExplicitAccess, IntPtr OldAcl, out IntPtr NewAcl);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern uint InitializeSecurityDescriptor(IntPtr pSecurityDescriptor, SecurityDescriptorRevision dwRevision);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern uint SetSecurityDescriptorDacl(IntPtr pSecurityDescriptor, int bDaclPresent, IntPtr pDacl, int bDaclDefaulted);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CreateWellKnownSid(WELL_KNOWN_SID_TYPE WellKnownSidType, IntPtr DomainSid, IntPtr pSid, ref int cbSid);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SID_NAME_USE peUse);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out SID_NAME_USE peUse);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool LogonUser(string UserName, string Domain, string Password, LogonType LogonType, LogonProvider LogonProvider, out SPLogonUserSafeHandle phToken);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool OpenProcessToken(IntPtr ProcessHandle, TokenAccessRights DesiredAccess, out IntPtr TokenHandle);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "ImpersonateSelf", SetLastError = true)]
		internal static extern bool Win32ImpersonateSelf(SECURITY_IMPERSONATION_LEVEL ImpersonationLevel);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CheckTokenMembership(IntPtr hToken, ref IntPtr Sid, ref bool pfIsMember);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool ConvertStringSidToSid(string stringSid, out IntPtr pSid);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaOpenPolicy([MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING SystemName, [MarshalAs(UnmanagedType.LPStruct)] LSA_OBJECT_ATTRIBUTES ObjectAttributes, PolicyAccessMask DesiredAccess, out IntPtr PolicyHandle);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaAddAccountRights(IntPtr PolicyHandle, byte[] AccountSid, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING UserRights, uint CountOfRights);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NTSTATUS LsaClose(IntPtr ObjectHandle);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool ImpersonateAnonymousToken(IntPtr threadHandle);

		[DllImport("Kernel32.DLL", CharSet = CharSet.Unicode)]
		public static extern IntPtr LocalFree(IntPtr hlocal);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern SPServiceSafeHandle OpenSCManager(string lpMachineName, string lpDatabaseName, ServiceControlManagerAccessRights desiredAccess);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern SPServiceSafeHandle OpenService(SPServiceSafeHandle hSCManager, string lpServiceName, uint desiredAccess);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool CloseServiceHandle(IntPtr hSCObject);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool QueryServiceConfig(SPServiceSafeHandle hService, IntPtr lpServiceConfig, int cbBufSize, out int cbBytesNeeded);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool QueryServiceConfig(SPServiceSafeHandle hService, [MarshalAs(UnmanagedType.LPStruct)] QUERY_SERVICE_CONFIG lpServiceConfig, int cbBufSize, out int cbBytesNeeded);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool ChangeServiceConfig(SPServiceSafeHandle hService, ServiceType dwServiceType, ServiceStartType dwStartType, ServiceErrorControlType dwErrorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool ChangeServiceConfig2(SPServiceSafeHandle hService, ServiceConfigInfoLevel dwInfoLevel, IntPtr lpInfo);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern uint QueryServiceObjectSecurity(SPServiceSafeHandle hService, SECURITY_INFORMATION dwSecurityInformation, IntPtr pSecurityDescriptor, uint cbBufSize, out uint cbBytesNeeded);

		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern uint SetServiceObjectSecurity(SPServiceSafeHandle hService, SECURITY_INFORMATION dwSecurityInformation, IntPtr pSecurityDescriptor);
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

	[Flags]
	internal enum StandardAccessRights
	{
		DELETE = 0x10000,
		READ_CONTROL = 0x20000,
		WRITE_DAC = 0x40000,
		WRITE_OWNER = 0x80000,
		SYNCHRONIZE = 0x100000,
		STANDARD_RIGHTS_REQUIRED = 0xF0000,
		STANDARD_RIGHTS_READ = 0x20000,
		STANDARD_RIGHTS_WRITE = 0x20000,
		STANDARD_RIGHTS_EXECUTE = 0x20000,
		STANDARD_RIGHTS_ALL = 0x1F0000,
		SPECIFIC_RIGHTS_ALL = 0xFFFF,
		ACCESS_SYSTEM_SECURITY = 0x1000000,
		MAXIMUM_ALLOWED = 0x2000000,
		GENERIC_READ = int.MinValue,
		GENERIC_WRITE = 0x40000000,
		GENERIC_EXECUTE = 0x20000000,
		GENERIC_ALL = 0x10000000
	}

	[Flags]
	internal enum PolicyAccessMask
	{
		POLICY_VIEW_LOCAL_INFORMATION = 1,
		POLICY_VIEW_AUDIT_INFORMATION = 2,
		POLICY_GET_PRIVATE_INFORMATION = 4,
		POLICY_TRUST_ADMIN = 8,
		POLICY_CREATE_ACCOUNT = 0x10,
		POLICY_CREATE_SECRET = 0x20,
		POLICY_CREATE_PRIVILEGE = 0x40,
		POLICY_SET_DEFAULT_QUOTA_LIMITS = 0x80,
		POLICY_SET_AUDIT_REQUIREMENTS = 0x100,
		POLICY_AUDIT_LOG_ADMIN = 0x200,
		POLICY_SERVER_ADMIN = 0x400,
		POLICY_LOOKUP_NAMES = 0x800,
		POLICY_NOTIFICATION = 0x1000,
		POLICY_ALL_ACCESS = 0xF0FFF
	}

	[Flags]
	internal enum TokenAccessRights
	{
		TOKEN_ASSIGN_PRIMARY = 1,
		TOKEN_DUPLICATE = 2,
		TOKEN_IMPERSONATE = 4,
		TOKEN_QUERY = 8,
		TOKEN_QUERY_SOURCE = 0x10,
		TOKEN_ADJUST_PRIVILEGES = 0x20,
		TOKEN_ADJUST_GROUPS = 0x40,
		TOKEN_ADJUST_DEFAULT = 0x80,
		TOKEN_ADJUST_SESSIONID = 0x100
	}

	internal enum SID_NAME_USE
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

	internal enum LogonType
	{
		LOGON32_LOGON_INTERACTIVE = 2,
		LOGON32_LOGON_NETWORK = 3,
		LOGON32_LOGON_BATCH = 4,
		LOGON32_LOGON_SERVICE = 5,
		LOGON32_LOGON_UNLOCK = 7,
		LOGON32_LOGON_NETWORK_CLEARTEXT = 8,
		LOGON32_LOGON_NEW_CREDENTIALS = 9
	}

	internal enum LogonProvider
	{
		LOGON32_PROVIDER_DEFAULT,
		LOGON32_PROVIDER_WINNT35,
		LOGON32_PROVIDER_WINNT40,
		LOGON32_PROVIDER_WINNT50
	}

	internal enum SECURITY_IMPERSONATION_LEVEL
	{
		SecurityAnonymous,
		SecurityIdentification,
		SecurityImpersonation,
		SecurityDelegation
	}

	internal enum NTSTATUS
	{
		STATUS_SUCCESS = 0,
		STATUS_OBJECT_NAME_NOT_FOUND = -1073741772
	}

	[Flags]
	internal enum SECURITY_INFORMATION
	{
		OWNER_SECURITY_INFORMATION = 1,
		GROUP_SECURITY_INFORMATION = 2,
		DACL_SECURITY_INFORMATION = 4,
		SACL_SECURITY_INFORMATION = 8,
		LABEL_SECURITY_INFORMATION = 0x10,
		UNPROTECTED_SACL_SECURITY_INFORMATION = 0x10000000,
		UNPROTECTED_DACL_SECURITY_INFORMATION = 0x20000000,
		PROTECTED_SACL_SECURITY_INFORMATION = 0x40000000,
		PROTECTED_DACL_SECURITY_INFORMATION = int.MinValue
	}

	internal enum ACCESS_MODE
	{
		NOT_USED_ACCESS,
		GRANT_ACCESS,
		SET_ACCESS,
		DENY_ACCESS,
		REVOKE_ACCESS,
		SET_AUDIT_SUCCESS,
		SET_AUDIT_FAILURE
	}

	internal enum INHERITANCE_MODE
	{
		NO_INHERITANCE = 0,
		SUB_OBJECTS_ONLY_INHERIT = 1,
		SUB_CONTAINERS_ONLY_INHERIT = 2,
		SUB_CONTAINERS_AND_OBJECTS_INHERIT = 3,
		INHERIT_NO_PROPAGATE = 4,
		INHERIT_ONLY = 8
	}

	internal enum MULTIPLE_TRUSTEE_OPERATION : uint
	{
		NO_MULTIPLE_TRUSTEE,
		TRUSTEE_IS_IMPERSONATE
	}

	internal enum TRUSTEE_FORM : uint
	{
		TRUSTEE_IS_SID,
		TRUSTEE_IS_NAME,
		TRUSTEE_BAD_FORM,
		TRUSTEE_IS_OBJECTS_AND_SID,
		TRUSTEE_IS_OBJECTS_AND_NAME
	}

	internal enum TRUSTEE_TYPE : uint
	{
		TRUSTEE_IS_UNKNOWN,
		TRUSTEE_IS_USER,
		TRUSTEE_IS_GROUP,
		TRUSTEE_IS_DOMAIN,
		TRUSTEE_IS_ALIAS,
		TRUSTEE_IS_WELL_KNOWN_GROUP,
		TRUSTEE_IS_DELETED,
		TRUSTEE_IS_INVALID,
		TRUSTEE_IS_COMPUTER
	}

	public enum SecurityDescriptorRevision : uint
	{
		SECURITY_DESCRIPTOR_REVISION = 1u
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class SECURITY_DESCRIPTOR
	{
		internal static readonly int SizeOf = Marshal.SizeOf(typeof(SECURITY_DESCRIPTOR));

		internal byte revision;

		internal byte size;

		internal ushort control;

		internal IntPtr owner;

		internal IntPtr group;

		internal IntPtr sacl;

		internal IntPtr dacl;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class ACL
	{
		internal byte AclRevision;

		internal byte Sbz1;

		internal short AclSize;

		internal short AceCount;

		internal short Sbz2;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class TRUSTEE
	{
		internal IntPtr pMultipleTrustee;

		internal MULTIPLE_TRUSTEE_OPERATION MultipleTrusteeOperation;

		internal TRUSTEE_FORM TrusteeForm;

		internal TRUSTEE_TYPE TrusteeType;

		internal IntPtr ptstrName;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class EXPLICIT_ACCESS
	{
		internal static readonly int SizeOf = Marshal.SizeOf(typeof(EXPLICIT_ACCESS));

		internal uint grfAccessPermissions;

		internal ACCESS_MODE grfAccessMode;

		internal uint grfInheritance;

		internal TRUSTEE Trustee;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class LSA_OBJECT_ATTRIBUTES
	{
		public ulong Length;

		public IntPtr RootDirectory = IntPtr.Zero;

		public IntPtr ObjectName = IntPtr.Zero;

		public ulong Attributes;

		public IntPtr SecurityDescriptor = IntPtr.Zero;

		public IntPtr SecurityQualityOfService = IntPtr.Zero;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class LSA_UNICODE_STRING
	{
		public ushort Length;

		public ushort MaximumLength;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string Buffer;

		public LSA_UNICODE_STRING()
			: this(string.Empty)
		{
		}

		public LSA_UNICODE_STRING(string buffer)
		{
			Buffer = buffer;
			if (buffer != null)
			{
				Length = (ushort)(Buffer.Length * 2);
				MaximumLength = Length;
			}
		}

		public override string ToString()
		{
			return Buffer;
		}
	}

	internal class LsaAccountRights
	{
		internal const string SE_INTERACTIVE_LOGON_NAME = "SeInteractiveLogonRight";

		internal const string SE_NETWORK_LOGON_NAME = "SeNetworkLogonRight";

		internal const string SE_BATCH_LOGON_NAME = "SeBatchLogonRight";

		internal const string SE_SERVICE_LOGON_NAME = "SeServiceLogonRight";

		internal const string SE_DENY_INTERACTIVE_LOGON_NAME = "SeDenyInteractiveLogonRight";

		internal const string SE_DENY_NETWORK_LOGON_NAME = "SeDenyNetworkLogonRight";

		internal const string SE_DENY_BATCH_LOGON_NAME = "SeDenyBatchLogonRight";

		internal const string SE_DENY_SERVICE_LOGON_NAME = "SeDenyServiceLogonRight";

		internal const string SE_REMOTE_INTERACTIVE_LOGON_NAME = "SeRemoteInteractiveLogonRight";

		internal const string SE_DENY_REMOTE_INTERACTIVE_LOGON_NAME = "SeDenyRemoteInteractiveLogonRight";

		internal const string SE_ASSIGNPRIMARYTOKEN_NAME = "SeAssignPrimaryTokenPrivilege";

		internal const string SE_INCREASE_QUOTA_NAME = "SeIncreaseQuotaPrivilege";
	}

	[Flags]
	internal enum ServiceControlManagerAccessRights
	{
		SC_MANAGER_CONNECT = 1,
		SC_MANAGER_CREATE_SERVICE = 2,
		SC_MANAGER_ENUMERATE_SERVICE = 4,
		SC_MANAGER_LOCK = 8,
		SC_MANAGER_QUERY_LOCK_STATUS = 0x10,
		SC_MANAGER_MODIFY_BOOT_CONFIG = 0x20,
		SC_MANAGER_ALL_ACCESS = 0xF003F
	}

	[Flags]
	internal enum ServiceAccessRights
	{
		SERVICE_QUERY_CONFIG = 1,
		SERVICE_CHANGE_CONFIG = 2,
		SERVICE_QUERY_STATUS = 4,
		SERVICE_ENUMERATE_DEPENDENTS = 8,
		SERVICE_START = 0x10,
		SERVICE_STOP = 0x20,
		SERVICE_PAUSE_CONTINUE = 0x40,
		SERVICE_INTERROGATE = 0x80,
		SERVICE_USER_DEFINED_CONTROL = 0x100,
		SERVICE_ALL_ACCESS = 0xF01FF
	}

	[Flags]
	internal enum ServiceType
	{
		SERVICE_NO_CHANGE = -1,
		SERVICE_KERNEL_DRIVER = 1,
		SERVICE_FILE_SYSTEM_DRIVER = 2,
		SERVICE_ADAPTER = 4,
		SERVICE_RECOGNIZER_DRIVER = 8,
		SERVICE_DRIVER = 0xB,
		SERVICE_WIN32_OWN_PROCESS = 0x10,
		SERVICE_WIN32_SHARE_PROCESS = 0x20,
		SERVICE_WIN32 = 0x30,
		SERVICE_INTERACTIVE_PROCESS = 0x100,
		SERVICE_TYPE_ALL = 0x13F
	}

	internal enum ServiceStartType
	{
		SERVICE_NO_CHANGE = -1,
		SERVICE_BOOT_START,
		SERVICE_SYSTEM_START,
		SERVICE_AUTO_START,
		SERVICE_DEMAND_START,
		SERVICE_DISABLED
	}

	internal enum ServiceErrorControlType
	{
		SERVICE_NO_CHANGE = -1,
		SERVICE_ERROR_IGNORE,
		SERVICE_ERROR_NORMAL,
		SERVICE_ERROR_SEVERE,
		SERVICE_ERROR_CRITICAL
	}

	internal enum ServiceConfigInfoLevel
	{
		SERVICE_CONFIG_DESCRIPTION = 1,
		SERVICE_CONFIG_FAILURE_ACTIONS,
		SERVICE_CONFIG_DELAYED_AUTO_START_INFO,
		SERVICE_CONFIG_FAILURE_ACTIONS_FLAG,
		SERVICE_CONFIG_SERVICE_SID_INFO,
		SERVICE_CONFIG_REQUIRED_PRIVILEGES_INFO,
		SERVICE_CONFIG_PRESHUTDOWN_INFO
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class SERVICE_FAILURE_ACTIONS_FLAG
	{
		internal bool fFailureActionsOnNonCrashFailures;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class QUERY_SERVICE_CONFIG
	{
		internal int dwServiceType;

		internal int dwStartType;

		internal int dwErrorControl;

		internal IntPtr lpBinaryPathName = IntPtr.Zero;

		internal IntPtr lpLoadOrderGroup = IntPtr.Zero;

		internal int dwTagId;

		internal IntPtr lpDependencies = IntPtr.Zero;

		internal IntPtr lpServiceStartName = IntPtr.Zero;

		internal IntPtr lpDisplayName = IntPtr.Zero;
	}

	internal sealed class SPServiceSafeHandle : SafeHandle
	{
		public override bool IsInvalid => handle == IntPtr.Zero;

		private SPServiceSafeHandle()
			: base(IntPtr.Zero, ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			if (!UnsafeNativeMethods.CloseServiceHandle(handle))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				throw new Win32Exception(lastWin32Error);
			}
			return true;
		}
	}

	internal sealed class SPLogonUserSafeHandle : SafeHandle
	{
		public override bool IsInvalid => handle == IntPtr.Zero;

		private SPLogonUserSafeHandle()
			: base(IntPtr.Zero, ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			return SPKernel32.CloseHandle(handle);
		}
	}

	private const string AdvApi = "Advapi32.dll";

	internal const uint ALG_CLASS_ANY = 0u;

	internal const uint ALG_CLASS_DATA_ENCRYPT = 24576u;

	internal const uint ALG_CLASS_HASH = 32768u;

	internal const uint ALG_CLASS_ALL = 57344u;

	internal const uint ALG_TYPE_ANY = 0u;

	internal const uint ALG_TYPE_BLOCK = 1536u;

	internal const uint ALG_SID_ANY = 0u;

	internal const uint ALG_SID_DES = 1u;

	internal const uint ALG_SID_3DES = 3u;

	internal const uint ALG_SID_3DES_112 = 9u;

	internal const uint ALG_SID_AES_128 = 14u;

	internal const uint ALG_SID_AES_192 = 15u;

	internal const uint ALG_SID_AES_256 = 16u;

	internal const uint ALG_SID_AES = 17u;

	internal const uint ALG_SID_MD5 = 3u;

	internal const uint ALG_SID_SHA = 4u;

	internal const uint ALG_SID_SHA1 = 4u;

	internal const uint ALG_SID_SHA_256 = 12u;

	internal const uint ALG_SID_SHA_384 = 13u;

	internal const uint ALG_SID_SHA_512 = 14u;

	internal const uint CALG_MD5 = 32771u;

	internal const uint CALG_SHA = 32772u;

	internal const uint CALG_SHA1 = 32772u;

	internal const uint CALG_DES = 26113u;

	internal const uint CALG_3DES_112 = 26121u;

	internal const uint CALG_3DES = 26115u;

	internal const uint CALG_AES_128 = 26126u;

	internal const uint CALG_AES_192 = 26127u;

	internal const uint CALG_AES_256 = 26128u;

	internal const uint CALG_AES = 26129u;

	internal const uint CALG_SHA_256 = 32780u;

	internal const uint CALG_SHA_384 = 32781u;

	internal const uint CALG_SHA_512 = 32782u;

	internal const uint CRYPT_VERIFYCONTEXT = 4026531840u;

	internal const uint CRYPT_NEWKEYSET = 8u;

	internal const uint CRYPT_DELETEKEYSET = 16u;

	internal const uint CRYPT_MACHINE_KEYSET = 32u;

	internal const uint CRYPT_SILENT = 64u;

	internal const uint CRYPT_EXPORTABLE = 1u;

	internal const uint CRYPT_CREATE_SALT = 4u;

	internal const uint CRYPT_UPDATE_KEY = 8u;

	internal const uint CRYPT_NO_SALT = 16u;

	internal const uint SIMPLEBLOB = 1u;

	internal const uint PUBLICKEYBLOB = 6u;

	internal const uint PRIVATEKEYBLOB = 7u;

	internal const uint PLAINTEXTKEYBLOB = 8u;

	internal const uint OPAQUEKEYBLOB = 9u;

	internal const uint PROV_RSA_FULL = 1u;

	internal const uint PROV_RSA_AES = 24u;

	internal const uint CRYPTPROTECT_UI_FORBIDDEN = 1u;

	internal const uint CRYPTPROTECT_LOCAL_MACHINE = 4u;

	internal const uint CRYPTPROTECT_CRED_SYNC = 8u;

	internal const uint CRYPTPROTECT_AUDIT = 16u;

	internal const uint HP_HASHVAL = 2u;

	internal const uint HP_HASHSIZE = 4u;

	internal const int SID_MAX_SUB_AUTHORITIES = 15;

	internal static readonly int SECURITY_MAX_SID_SIZE = 8 + 15 * IntPtr.Size;

	internal static bool GenerateProtectedKey(out byte[] rgbProtectedKey, out int sec)
	{
		rgbProtectedKey = null;
		sec = 0;
		IntPtr phProv = IntPtr.Zero;
		IntPtr phKey = IntPtr.Zero;
		if (!UnsafeNativeMethods.CryptAcquireContext(out phProv, null, null, 24u, 4026531904u))
		{
			sec = Marshal.GetLastWin32Error();
			return false;
		}
		try
		{
			if (!UnsafeNativeMethods.CryptGenKey(phProv, 26128u, 16777221u, out phKey))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			return ExportAndProtectKey(phKey, out rgbProtectedKey, out sec);
		}
		finally
		{
			if (phKey != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptDestroyKey(phKey);
			}
			if (phProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(phProv, 0u);
			}
		}
	}

	private static bool ExportAndProtectKey(IntPtr hKey, out byte[] rgbProtectedKey, out int sec)
	{
		rgbProtectedKey = null;
		sec = 0;
		byte[] array = new byte[256];
		uint pdwDataLen = 256u;
		if (!UnsafeNativeMethods.CryptExportKey(hKey, IntPtr.Zero, 8u, 0u, array, ref pdwDataLen))
		{
			sec = Marshal.GetLastWin32Error();
			if (sec != 234)
			{
				return false;
			}
			array = new byte[pdwDataLen];
			if (!UnsafeNativeMethods.CryptExportKey(hKey, IntPtr.Zero, 8u, 0u, array, ref pdwDataLen))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
		}
		rgbProtectedKey = array;
		return true;
	}

	private static bool GetProviderAndKey(byte[] rgbProtectedKey, out IntPtr hProv, out IntPtr hKey, out int sec)
	{
		hProv = IntPtr.Zero;
		hKey = IntPtr.Zero;
		sec = 0;
		if (!UnsafeNativeMethods.CryptAcquireContext(out hProv, null, null, 24u, 4026531904u))
		{
			sec = Marshal.GetLastWin32Error();
			return false;
		}
		try
		{
			if (!UnsafeNativeMethods.CryptImportKey(hProv, rgbProtectedKey, (uint)rgbProtectedKey.Length, IntPtr.Zero, 0u, out hKey))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			return true;
		}
		catch
		{
			if (hProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(hProv, 0u);
			}
			throw;
		}
	}

	internal static bool DeriveProtectedKey(SecureString sstrPassphrase, out byte[] rgbProtectedKey, out int sec)
	{
		rgbProtectedKey = null;
		sec = 0;
		IntPtr phProv = IntPtr.Zero;
		IntPtr phHash = IntPtr.Zero;
		IntPtr phKey = IntPtr.Zero;
		if (!UnsafeNativeMethods.CryptAcquireContext(out phProv, null, null, 24u, 4026531904u))
		{
			sec = Marshal.GetLastWin32Error();
			return false;
		}
		try
		{
			if (!UnsafeNativeMethods.CryptCreateHash(phProv, 32782u, IntPtr.Zero, 0u, out phHash))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			byte[] bytes = new UnicodeEncoding().GetBytes(SPSecureString.ToString(sstrPassphrase));
			if (!UnsafeNativeMethods.CryptHashData(phHash, bytes, (uint)bytes.Length, 0u))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			if (!UnsafeNativeMethods.CryptDeriveKey(phProv, 26128u, phHash, 16777221u, out phKey))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			return ExportAndProtectKey(phKey, out rgbProtectedKey, out sec);
		}
		finally
		{
			if (phKey != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptDestroyKey(phKey);
			}
			if (phHash != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptDestroyHash(phHash);
			}
			if (phProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(phProv, 0u);
			}
		}
	}

	internal static bool EncryptWithProtectedKey(SecureString sstrPassphrase, byte[] rgbProtectedKey, out byte[] rgbEncryptedPassphrase, out int sec)
	{
		rgbEncryptedPassphrase = null;
		sec = 0;
		byte[] array = new UnicodeEncoding().GetBytes(SPSecureString.ToString(sstrPassphrase));
		if (rgbProtectedKey == null)
		{
			rgbEncryptedPassphrase = array;
			return true;
		}
		IntPtr hProv = IntPtr.Zero;
		IntPtr hKey = IntPtr.Zero;
		if (!GetProviderAndKey(rgbProtectedKey, out hProv, out hKey, out sec))
		{
			return false;
		}
		try
		{
			uint pdwDataLen = (uint)array.Length;
			uint pdwDataLen2 = pdwDataLen;
			if (!UnsafeNativeMethods.CryptEncrypt(hKey, IntPtr.Zero, Final: true, 0u, array, ref pdwDataLen2, pdwDataLen))
			{
				sec = Marshal.GetLastWin32Error();
				if (sec != 234)
				{
					return false;
				}
				byte[] array2 = new byte[pdwDataLen2];
				array.CopyTo(array2, 0);
				array = array2;
				if (!UnsafeNativeMethods.CryptEncrypt(hKey, IntPtr.Zero, Final: true, 0u, array, ref pdwDataLen, pdwDataLen2))
				{
					sec = Marshal.GetLastWin32Error();
					return false;
				}
			}
			rgbEncryptedPassphrase = array;
			return true;
		}
		finally
		{
			if (hKey != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptDestroyKey(hKey);
			}
			if (hProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(hProv, 0u);
			}
		}
	}

	internal static bool DecryptWithProtectedKey(byte[] rgbEncryptedPassphrase, byte[] rgbProtectedKey, out SecureString sstrPassphrase, out int sec)
	{
		sstrPassphrase = null;
		sec = 0;
		uint pdwDataLen = (uint)rgbEncryptedPassphrase.Length;
		if (rgbProtectedKey == null)
		{
			sstrPassphrase = SPSecureString.FromString(new UnicodeEncoding().GetString(rgbEncryptedPassphrase, 0, (int)pdwDataLen));
			return true;
		}
		IntPtr hProv = IntPtr.Zero;
		IntPtr hKey = IntPtr.Zero;
		if (!GetProviderAndKey(rgbProtectedKey, out hProv, out hKey, out sec))
		{
			return false;
		}
		try
		{
			byte[] array = new byte[pdwDataLen];
			rgbEncryptedPassphrase.CopyTo(array, 0);
			if (!UnsafeNativeMethods.CryptDecrypt(hKey, IntPtr.Zero, Final: true, 0u, array, ref pdwDataLen))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			sstrPassphrase = SPSecureString.FromString(new UnicodeEncoding().GetString(array, 0, (int)pdwDataLen));
			return true;
		}
		finally
		{
			if (hKey != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptDestroyKey(hKey);
			}
			if (hProv != IntPtr.Zero)
			{
				UnsafeNativeMethods.CryptReleaseContext(hProv, 0u);
			}
		}
	}

	internal static string LookupAccountByWellKnownSidType(WELL_KNOWN_SID_TYPE sidType)
	{
		int cbSid = SECURITY_MAX_SID_SIZE * 8;
		IntPtr intPtr = Marshal.AllocHGlobal(cbSid);
		try
		{
			if (UnsafeNativeMethods.CreateWellKnownSid(sidType, IntPtr.Zero, intPtr, ref cbSid))
			{
				SID_NAME_USE peUse = SID_NAME_USE.SidTypeUnknown;
				int cbDomainName = 256;
				StringBuilder stringBuilder = new StringBuilder(cbDomainName);
				int cbName = 256;
				StringBuilder stringBuilder2 = new StringBuilder(cbName);
				if (UnsafeNativeMethods.LookupAccountSid(null, intPtr, stringBuilder2, ref cbName, stringBuilder, ref cbDomainName, ref peUse))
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

	internal static byte[] LookupAccountName(string strAccountName)
	{
		string strDomainName;
		return LookupAccountName(strAccountName, out strDomainName);
	}

	internal static byte[] LookupAccountName(string strAccountName, out string strDomainName)
	{
		SID_NAME_USE sidUse = SID_NAME_USE.SidTypeUser;
		return LookupAccountName(strAccountName, out strDomainName, out sidUse);
	}

	internal static byte[] LookupAccountName(string strAccountName, out string strDomainName, out SID_NAME_USE sidUse)
	{
		if (strAccountName == null)
		{
			throw new ArgumentNullException("strAccountName");
		}
		int cbSid = 0;
		int cchReferencedDomainName = 64;
		StringBuilder stringBuilder = new StringBuilder(cchReferencedDomainName);
		IntPtr intPtr = Marshal.AllocHGlobal(cbSid);
		try
		{
			if (!UnsafeNativeMethods.LookupAccountName(null, strAccountName, intPtr, ref cbSid, stringBuilder, ref cchReferencedDomainName, out sidUse))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 122)
				{
					throw new Win32Exception(lastWin32Error, strAccountName);
				}
				if (cbSid > 0)
				{
					intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr(cbSid));
				}
				if (64 < cchReferencedDomainName)
				{
					stringBuilder.EnsureCapacity(cchReferencedDomainName);
				}
				if (!UnsafeNativeMethods.LookupAccountName(null, strAccountName, intPtr, ref cbSid, stringBuilder, ref cchReferencedDomainName, out sidUse))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), strAccountName);
				}
			}
			byte[] array = new byte[cbSid];
			Marshal.Copy(intPtr, array, 0, cbSid);
			strDomainName = stringBuilder.ToString();
			return array;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
		}
	}

	internal static void LsaAddAccountRights(string strAccountName, string strUserRight)
	{
		if (strAccountName == null || strUserRight == null)
		{
			throw new ArgumentNullException();
		}
		byte[] accountSid = LookupAccountName(strAccountName);
		LSA_OBJECT_ATTRIBUTES objectAttributes = new LSA_OBJECT_ATTRIBUTES();
		IntPtr PolicyHandle;
		NTSTATUS nTSTATUS = UnsafeNativeMethods.LsaOpenPolicy(null, objectAttributes, PolicyAccessMask.POLICY_CREATE_ACCOUNT | PolicyAccessMask.POLICY_LOOKUP_NAMES, out PolicyHandle);
		if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
		{
			throw new Win32Exception((int)nTSTATUS, strAccountName);
		}
		try
		{
			LSA_UNICODE_STRING userRights = new LSA_UNICODE_STRING(strUserRight);
			nTSTATUS = UnsafeNativeMethods.LsaAddAccountRights(PolicyHandle, accountSid, userRights, 1u);
			if (nTSTATUS != NTSTATUS.STATUS_SUCCESS)
			{
				throw new Win32Exception((int)nTSTATUS, strAccountName);
			}
		}
		finally
		{
			UnsafeNativeMethods.LsaClose(PolicyHandle);
			PolicyHandle = IntPtr.Zero;
		}
	}

	internal static bool ImpersonateAnonymousToken()
	{
		IntPtr currentThread = SPKernel32.GetCurrentThread();
		if (currentThread != IntPtr.Zero)
		{
			if (!UnsafeNativeMethods.ImpersonateAnonymousToken(currentThread))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}
		return false;
	}

	internal static string GetServiceControllerUsername(string username, IdentityType identityType, string servicename)
	{
		return identityType switch
		{
			IdentityType.LocalSystem => ".\\LocalSystem", 
			IdentityType.NetworkService => "NT AUTHORITY\\NetworkService", 
			IdentityType.LocalService => "NT AUTHORITY\\LocalService", 
			IdentityType.WindowsServiceVirtualAccount => SPUserUtility.GetNTServiceVirtualAccountName(servicename), 
			_ => username, 
		};
	}

	internal static string GetServiceControllerPassword(IdentityType identityType, SecureString sstrPassword)
	{
		string text = null;
		return identityType switch
		{
			IdentityType.LocalSystem => string.Empty, 
			IdentityType.NetworkService => string.Empty, 
			IdentityType.LocalService => string.Empty, 
			IdentityType.WindowsServiceVirtualAccount => null, 
			IdentityType.SpecificUser => (sstrPassword == null) ? string.Empty : SPSecureString.ToString(sstrPassword), 
			_ => throw new InvalidOperationException(), 
		};
	}

	internal static bool ServiceExists(string strServiceName)
	{
		bool result = false;
		try
		{
			using SPServiceSafeHandle sPServiceSafeHandle = UnsafeNativeMethods.OpenSCManager(null, null, (ServiceControlManagerAccessRights)131072);
			if (!sPServiceSafeHandle.IsInvalid)
			{
				using SPServiceSafeHandle sPServiceSafeHandle2 = UnsafeNativeMethods.OpenService(sPServiceSafeHandle, strServiceName, 1u);
				result = !sPServiceSafeHandle2.IsInvalid;
			}
		}
		catch
		{
		}
		return result;
	}

	internal static void ChangeServiceConfiguration(string strServiceName, string strAccountName, SecureString sstrPassword, IdentityType identityType, bool bDontRestartService)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPAdvApi32.ChangeServiceConfiguration ({0},{1},{2},{3})", strServiceName, strAccountName, identityType, bDontRestartService));
		string serviceControllerUsername = GetServiceControllerUsername(strAccountName, identityType, strServiceName);
		string text = null;
		text = ((!SPUserUtility.VirtualAccountEnabled) ? ((sstrPassword == null) ? string.Empty : SPSecureString.ToString(sstrPassword)) : GetServiceControllerPassword(identityType, sstrPassword));
		using (SPServiceSafeHandle sPServiceSafeHandle = UnsafeNativeMethods.OpenSCManager(null, null, ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
		{
			if (sPServiceSafeHandle.IsInvalid)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
			}
			using SPServiceSafeHandle sPServiceSafeHandle2 = UnsafeNativeMethods.OpenService(sPServiceSafeHandle, strServiceName, 3u);
			if (sPServiceSafeHandle2.IsInvalid)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
			}
			if (!UnsafeNativeMethods.ChangeServiceConfig(sPServiceSafeHandle2, ServiceType.SERVICE_NO_CHANGE, ServiceStartType.SERVICE_NO_CHANGE, ServiceErrorControlType.SERVICE_NO_CHANGE, null, null, IntPtr.Zero, null, serviceControllerUsername, text, null))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { strServiceName, serviceControllerUsername }));
			}
			if (identityType == IdentityType.SpecificUser)
			{
				LsaAddAccountRights(strAccountName, "SeServiceLogonRight");
			}
			if (!bDontRestartService)
			{
				QUERY_SERVICE_CONFIG qUERY_SERVICE_CONFIG = new QUERY_SERVICE_CONFIG();
				int cbBytesNeeded = 0;
				if (!UnsafeNativeMethods.QueryServiceConfig(sPServiceSafeHandle2, qUERY_SERVICE_CONFIG, Marshal.SizeOf((object)qUERY_SERVICE_CONFIG), out cbBytesNeeded) && Marshal.GetLastWin32Error() != 122)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
				}
				if (qUERY_SERVICE_CONFIG.dwStartType != 4)
				{
					try
					{
						if (StopService(strServiceName))
						{
							try
							{
								StartService(strServiceName);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to complete SPAdvApi32.StartService operation: {0}", ex);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to complete SPAdvApi32.StopService operation: {0}", ex2);
						throw;
					}
				}
			}
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", "Exiting SPAdvApi32.ChangeServiceConfiguration");
	}

	internal static void CheckRestartService(string strServiceName)
	{
		CheckRestartService(strServiceName, restartInDifferentProcess: false);
	}

	internal static void CheckRestartService(string strServiceName, bool restartInDifferentProcess)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPAdvApi32.CheckRestartService({0})", new object[1] { strServiceName }));
		using (SPServiceSafeHandle sPServiceSafeHandle = UnsafeNativeMethods.OpenSCManager(null, null, ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
		{
			if (sPServiceSafeHandle.IsInvalid)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
			}
			using SPServiceSafeHandle sPServiceSafeHandle2 = UnsafeNativeMethods.OpenService(sPServiceSafeHandle, strServiceName, 17u);
			if (sPServiceSafeHandle2.IsInvalid)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
			}
			QUERY_SERVICE_CONFIG qUERY_SERVICE_CONFIG = new QUERY_SERVICE_CONFIG();
			int cbBytesNeeded = 0;
			if (!UnsafeNativeMethods.QueryServiceConfig(sPServiceSafeHandle2, qUERY_SERVICE_CONFIG, Marshal.SizeOf((object)qUERY_SERVICE_CONFIG), out cbBytesNeeded) && Marshal.GetLastWin32Error() != 122)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
			}
			if (qUERY_SERVICE_CONFIG.dwStartType != 4)
			{
				try
				{
					RestartService(strServiceName, restartInDifferentProcess);
				}
				catch
				{
				}
			}
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", "Exiting SPAdvApi32.CheckRestartService");
	}

	internal static void StartService(string strServiceName)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entered SPAdvApi32.StartService({0})", strServiceName);
		if (!ServiceExists(strServiceName))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Start service {0} will not be successful. Service does not exist or is not accessible.", strServiceName);
		}
		using (ServiceController serviceController = new ServiceController(strServiceName))
		{
			TimeSpan timeout = new TimeSpan(0, 0, 180);
			switch (serviceController.Status)
			{
			case ServiceControllerStatus.Paused:
				serviceController.Continue();
				break;
			case ServiceControllerStatus.PausePending:
				serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeout);
				serviceController.Continue();
				break;
			case ServiceControllerStatus.Running:
				return;
			case ServiceControllerStatus.Stopped:
				serviceController.Start();
				break;
			case ServiceControllerStatus.StopPending:
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
				serviceController.Start();
				break;
			}
			serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.StartService");
	}

	internal static bool IsServiceRunning(string strServiceName)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPAdvApi32.IsServiceRunning({0})", new object[1] { strServiceName }));
		using ServiceController serviceController = new ServiceController(strServiceName);
		return serviceController.Status == ServiceControllerStatus.Running;
	}

	internal static bool StopService(string strServiceName)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entered SPAdvApi32.StopService({0})", strServiceName);
		if (!ServiceExists(strServiceName))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot stop service {0}. Service does not exist or is not accessible.", strServiceName);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.StopService without stopping service.");
			return false;
		}
		using (ServiceController serviceController = new ServiceController(strServiceName))
		{
			int seconds = 180;
			if (strServiceName == "AppFabricCachingService")
			{
				seconds = 1200;
			}
			TimeSpan timeout = new TimeSpan(0, 0, seconds);
			switch (serviceController.Status)
			{
			case ServiceControllerStatus.ContinuePending:
				serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
				serviceController.Stop();
				break;
			case ServiceControllerStatus.Paused:
				serviceController.Stop();
				break;
			case ServiceControllerStatus.PausePending:
				serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeout);
				serviceController.Stop();
				break;
			case ServiceControllerStatus.Running:
				serviceController.Stop();
				break;
			case ServiceControllerStatus.StartPending:
				serviceController.WaitForStatus(ServiceControllerStatus.Running, timeout);
				serviceController.Stop();
				break;
			case ServiceControllerStatus.Stopped:
				return false;
			}
			serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeout);
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.StopService");
		return true;
	}

	internal static bool RestartService(string serviceName)
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entered SPAdvApi32.RestartService({0})", serviceName);
		StopService(serviceName);
		StartService(serviceName);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.RestartService({0})", serviceName);
		return true;
	}

	internal static bool RestartService(string serviceName, bool restartInDifferentProcess)
	{
		if (!restartInDifferentProcess)
		{
			return RestartService(serviceName);
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = SPAdministrationServiceUtilities.GetRootSetupPath("16\\bin\\stsadm.exe");
		processStartInfo.Arguments = "restartservice " + serviceName;
		processStartInfo.UseShellExecute = false;
		Process process = Process.Start(processStartInfo);
		DateTime dateTime = DateTime.Now.AddMinutes(10.0);
		while (!process.HasExited)
		{
			TimeSpan timeout = new TimeSpan(0, 0, 2);
			Thread.Sleep(timeout);
			if (DateTime.Now > dateTime)
			{
				break;
			}
		}
		if (!process.HasExited)
		{
			process.Kill();
			throw new InvalidOperationException();
		}
		return true;
	}

	internal static int GetServiceStartupType(string serviceName)
	{
		using SPServiceSafeHandle sPServiceSafeHandle = UnsafeNativeMethods.OpenSCManager(null, null, ServiceControlManagerAccessRights.SC_MANAGER_ENUMERATE_SERVICE);
		if (!sPServiceSafeHandle.IsInvalid)
		{
			using (SPServiceSafeHandle sPServiceSafeHandle2 = UnsafeNativeMethods.OpenService(sPServiceSafeHandle, serviceName, 1u))
			{
				if (sPServiceSafeHandle2.IsInvalid)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
				}
				QUERY_SERVICE_CONFIG qUERY_SERVICE_CONFIG = new QUERY_SERVICE_CONFIG();
				int cbBytesNeeded = 0;
				if (!UnsafeNativeMethods.QueryServiceConfig(sPServiceSafeHandle2, qUERY_SERVICE_CONFIG, Marshal.SizeOf((object)qUERY_SERVICE_CONFIG), out cbBytesNeeded) && 122 != Marshal.GetLastWin32Error())
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
				}
				return qUERY_SERVICE_CONFIG.dwStartType;
			}
		}
		throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
	}

	internal static void SetServiceStartupType(string serviceName, int startupType)
	{
		using SPServiceSafeHandle sPServiceSafeHandle = UnsafeNativeMethods.OpenSCManager(null, null, ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS);
		if (!sPServiceSafeHandle.IsInvalid)
		{
			using (SPServiceSafeHandle sPServiceSafeHandle2 = UnsafeNativeMethods.OpenService(sPServiceSafeHandle, serviceName, 3u))
			{
				if (sPServiceSafeHandle2.IsInvalid)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
				}
				QUERY_SERVICE_CONFIG qUERY_SERVICE_CONFIG = new QUERY_SERVICE_CONFIG();
				int cbBytesNeeded = 0;
				if (!UnsafeNativeMethods.QueryServiceConfig(sPServiceSafeHandle2, qUERY_SERVICE_CONFIG, Marshal.SizeOf((object)qUERY_SERVICE_CONFIG), out cbBytesNeeded) && 122 != Marshal.GetLastWin32Error())
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
				}
				if (qUERY_SERVICE_CONFIG.dwStartType != startupType && !UnsafeNativeMethods.ChangeServiceConfig(sPServiceSafeHandle2, ServiceType.SERVICE_NO_CHANGE, (ServiceStartType)startupType, ServiceErrorControlType.SERVICE_NO_CHANGE, null, null, IntPtr.Zero, null, null, null, null))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
				}
				return;
			}
		}
		throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
	}

	internal static void EnableFailureActionsForServiceErrors(string serviceName)
	{
		using SPServiceSafeHandle sPServiceSafeHandle = UnsafeNativeMethods.OpenSCManager(null, null, ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS);
		if (sPServiceSafeHandle.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
		}
		using SPServiceSafeHandle sPServiceSafeHandle2 = UnsafeNativeMethods.OpenService(sPServiceSafeHandle, serviceName, 3u);
		if (sPServiceSafeHandle2.IsInvalid)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
		}
		SERVICE_FAILURE_ACTIONS_FLAG sERVICE_FAILURE_ACTIONS_FLAG = new SERVICE_FAILURE_ACTIONS_FLAG();
		sERVICE_FAILURE_ACTIONS_FLAG.fFailureActionsOnNonCrashFailures = true;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)sERVICE_FAILURE_ACTIONS_FLAG));
		try
		{
			Marshal.StructureToPtr((object)sERVICE_FAILURE_ACTIONS_FLAG, intPtr, fDeleteOld: false);
			if (!UnsafeNativeMethods.ChangeServiceConfig2(sPServiceSafeHandle2, ServiceConfigInfoLevel.SERVICE_CONFIG_FAILURE_ACTIONS_FLAG, intPtr))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
			}
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully enabled failure actions when errors occur for the service: {0}", serviceName);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}
}
