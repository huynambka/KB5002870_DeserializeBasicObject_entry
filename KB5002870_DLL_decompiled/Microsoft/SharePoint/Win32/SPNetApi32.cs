using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Win32;

internal static class SPNetApi32
{
	internal enum NET_API_STATUS
	{
		NERR_Success = 0,
		ERROR_ACCESS_DENIED = 5,
		ERROR_NONE_MAPPED = 1332,
		ERROR_NO_SUCH_MEMBER = 1387,
		ERROR_MEMBER_NOT_IN_ALIAS = 1377,
		ERROR_MEMBER_IN_ALIAS = 1378,
		ERROR_INVALID_MEMBER = 1388,
		ERROR_NO_SUCH_ALIAS = 1376,
		ERROR_ALIAS_EXISTS = 1379,
		NERR_BASE = 2100,
		NERR_RedirectedPath = 2117,
		NERR_DuplicateShare = 2118,
		NERR_GroupNotFound = 2220,
		NERR_UserNotFound = 2221,
		NERR_NotPrimary = 2226,
		NERR_SpeGroupOp = 2234,
		NERR_UserInGroup = 2236,
		NERR_PasswordTooShort = 2245,
		NERR_NetNameNotFound = 2310,
		NERR_InvalidComputer = 2351
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct LOCALGROUP_INFO_1
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string lgrpi1_name;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string lgrpi1_comment;
	}

	private struct LOCALGROUP_MEMBERS_INFO_3
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string lgrmi3_domainandname;
	}

	[Flags]
	public enum GET_DC_NAME_FLAGS : uint
	{
		DS_FORCE_REDISCOVERY = 1u,
		DS_DIRECTORY_SERVICE_REQUIRED = 0x10u,
		DS_DIRECTORY_SERVICE_PREFERRED = 0x20u,
		DS_GC_SERVER_REQUIRED = 0x40u,
		DS_PDC_REQUIRED = 0x80u,
		DS_BACKGROUND_ONLY = 0x100u,
		DS_IP_REQUIRED = 0x200u,
		DS_KDC_REQUIRED = 0x400u,
		DS_TIMESERV_REQUIRED = 0x800u,
		DS_WRITABLE_REQUIRED = 0x1000u,
		DS_GOOD_TIMESERV_PREFERRED = 0x2000u,
		DS_AVOID_SELF = 0x4000u,
		DS_ONLY_LDAP_NEEDED = 0x8000u,
		DS_IS_FLAT_NAME = 0x10000u,
		DS_IS_DNS_NAME = 0x20000u,
		DS_DIRECTORY_SERVICES_6_FULL = 0x80000u,
		DS_DIRECTORY_SERVICES_FULL = 0x100000u,
		DS_RETURN_DNS_NAME = 0x40000000u,
		DS_RETURN_FLAT_NAME = 0x80000000u
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DomainControllerInfo
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string DomainControllerName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string DomainControllerAddress;

		public int DomainControllerAddressType;

		public Guid DomainGuid;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string DomainName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string DnsForestName;

		private int Flags;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string DcSiteName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string ClientSiteName;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct USER_INFO_1
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string usri1_name;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string usri1_password;

		public uint usri1_password_age;

		public uint usri1_priv;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string usri1_home_dir;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string usri1_comment;

		public uint usri1_flags;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string usri1_script_path;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct USER_MODALS_INFO_0
	{
		public uint usrmod0_min_passwd_len;

		public uint usrmod0_max_passwd_age;

		public uint usrmod0_min_passwd_age;

		public uint usrmod0_force_logoff;

		public uint usrmod0_password_hist_len;
	}

	private enum SHARE_TYPE : uint
	{
		STYPE_DISKTREE = 0u,
		STYPE_PRINTQ = 1u,
		STYPE_DEVICE = 2u,
		STYPE_IPC = 3u,
		STYPE_SPECIAL = 2147483648u
	}

	private enum PARAM_ERROR
	{
		SHARE_NETNAME_PARMNUM = 1,
		SHARE_TYPE_PARMNUM = 3,
		SHARE_REMARK_PARMNUM = 4,
		SHARE_PERMISSIONS_PARMNUM = 5,
		SHARE_MAX_USES_PARMNUM = 6,
		SHARE_CURRENT_USES_PARMNUM = 7,
		SHARE_PATH_PARMNUM = 8,
		SHARE_PASSWD_PARMNUM = 9,
		SHARE_FILE_SD_PARMNUM = 501,
		SHARE_SERVER_PARMNUM = 503
	}

	private struct SHARE_INFO_502
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_netname;

		public SHARE_TYPE shi502_type;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_remark;

		public int shi502_permissions;

		public int shi502_max_uses;

		public int shi502_current_uses;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string shi502_path;

		public IntPtr shi502_passwd;

		public int shi502_reserved;

		public IntPtr shi502_security_descriptor;
	}

	[SuppressUnmanagedCodeSecurity]
	private class UnsafeNativeMethods
	{
		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetLocalGroupDelMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetLocalGroupSetMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetLocalGroupGetMembers(string serverName, string groupName, int level, out IntPtr buffer, int prefMaxLen, out int entriesRead, out int totalEntries, ref int resumeHandle);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int DsGetDcName(string ComputerName, string DomainName, IntPtr pDomainGuid, string SiteName, GET_DC_NAME_FLAGS flags, out IntPtr pDomainControllerInfo);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int DsGetDcNameW(string computerName, string domainName, IntPtr domainGuid, string siteName, uint flags, out IntPtr domainControllerInfo);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetApiBufferFree(IntPtr Buffer);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetLocalGroupDel(string serverName, string groupName);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetLocalGroupAdd(string serverName, int level, ref LOCALGROUP_INFO_1 buf, ref int parm_err);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetUserGetInfo(string servername, string username, uint level, out IntPtr bufptr);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetUserModalsGet(string servername, uint level, out IntPtr bufptr);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetUserChangePassword(string domainname, string username, string oldpassword, string newpassword);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetShareAdd(string servername, int level, ref SHARE_INFO_502 buf, ref uint parm_err);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		public static extern NET_API_STATUS NetShareDel(string serverName, string netName, int reserved);
	}

	private const string NetApi = "netapi32.dll";

	private const uint DS_RETURN_DNS_NAME = 1073741824u;

	private const uint DS_DIRECTORY_SERVICE_REQUIRED = 16u;

	public const uint TIMEQ_FOREVER = uint.MaxValue;

	public const uint UF_PASSWD_CANT_CHANGE = 64u;

	public const uint UF_ACCOUNTDISABLE = 2u;

	public const uint UF_PASSWORD_EXPIRED = 8388608u;

	internal static string IisWorkerProcessGroupName
	{
		get
		{
			if (Environment.OSVersion.Version.Major > 5)
			{
				return "IIS_IUSRS";
			}
			return "IIS_WPG";
		}
	}

	internal static bool CanAddMembersToLocalGroups
	{
		get
		{
			LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
			string userName = (array[0].lgrmi3_domainandname = securityIdentifier.Translate(typeof(NTAccount)).Value);
			switch (UnsafeNativeMethods.NetLocalGroupAddMembers(null, SPConstants.WorkerProcessGroupName, 3, array, array.Length))
			{
			case NET_API_STATUS.NERR_Success:
				NetLocalGroupDelMember(SPConstants.WorkerProcessGroupName, userName);
				break;
			default:
				return false;
			case NET_API_STATUS.ERROR_MEMBER_IN_ALIAS:
				break;
			}
			return true;
		}
	}

	internal static void NetLocalGroupAddMember(string groupName, string userName)
	{
		try
		{
			LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
			array[0].lgrmi3_domainandname = userName;
			NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetLocalGroupAddMembers(null, groupName, 3, array, array.Length);
			if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != nET_API_STATUS)
			{
				int num = (int)nET_API_STATUS;
				throw new InvalidOperationException(num.ToString(NumberFormatInfo.InvariantInfo));
			}
		}
		catch
		{
			if (!CanAddMembersToLocalGroups)
			{
				ULS.SendTraceTag(1768514420u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", SPResource.GetString("CannotAddBuiltInGroupsToDomainGroups", userName, groupName));
				return;
			}
			throw;
		}
	}

	internal static void NetLocalGroupDelMember(string groupName, string userName)
	{
		LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
		array[0].lgrmi3_domainandname = userName;
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetLocalGroupDelMembers(null, groupName, 3, array, array.Length);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_MEMBER_NOT_IN_ALIAS != nET_API_STATUS && NET_API_STATUS.ERROR_NO_SUCH_MEMBER != nET_API_STATUS)
		{
			int num = (int)nET_API_STATUS;
			throw new InvalidOperationException(num.ToString(NumberFormatInfo.InvariantInfo));
		}
	}

	internal static void NetLocalGroupSetMember(string groupName, string userName)
	{
		bool flag = false;
		try
		{
			LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
			array[0].lgrmi3_domainandname = userName;
			NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetLocalGroupSetMembers(null, groupName, 3, array, array.Length);
			if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
			{
				int num = (int)nET_API_STATUS;
				throw new InvalidOperationException(num.ToString(NumberFormatInfo.InvariantInfo));
			}
		}
		catch
		{
			if (CanAddMembersToLocalGroups)
			{
				throw;
			}
			ULS.SendTraceTag(1768514421u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", SPResource.GetString("CannotAddBuiltInGroupsToDomainGroups", userName, groupName));
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		try
		{
			string[] array2 = NetLocalGroupGetMembers(groupName);
			string[] array3 = array2;
			foreach (string userName2 in array3)
			{
				NetLocalGroupDelMember(groupName, userName2);
			}
		}
		catch
		{
			ULS.SendTraceTag(1768514422u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "There was an exception clearing members of group {0}, please fix manually", groupName);
		}
	}

	internal static string[] NetLocalGroupGetMembers(string groupName)
	{
		IntPtr buffer = IntPtr.Zero;
		int resumeHandle = 0;
		try
		{
			int entriesRead;
			int totalEntries;
			NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetLocalGroupGetMembers(null, groupName, 3, out buffer, -1, out entriesRead, out totalEntries, ref resumeHandle);
			if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
			{
				throw new Win32Exception((int)nET_API_STATUS);
			}
			string[] array = new string[entriesRead];
			int num = Marshal.SizeOf(typeof(LOCALGROUP_MEMBERS_INFO_3));
			for (int i = 0; i < entriesRead; i++)
			{
				array[i] = ((LOCALGROUP_MEMBERS_INFO_3)Marshal.PtrToStructure((IntPtr)((long)buffer + num * i), typeof(LOCALGROUP_MEMBERS_INFO_3))).lgrmi3_domainandname;
			}
			return array;
		}
		finally
		{
			if (buffer != IntPtr.Zero)
			{
				UnsafeNativeMethods.NetApiBufferFree(buffer);
			}
		}
	}

	internal static int DsGetDcName(string domainName, GET_DC_NAME_FLAGS flags, out DomainControllerInfo dcInfo)
	{
		dcInfo = default(DomainControllerInfo);
		IntPtr pDomainControllerInfo = IntPtr.Zero;
		int num = UnsafeNativeMethods.DsGetDcName(null, domainName, IntPtr.Zero, null, flags, out pDomainControllerInfo);
		if (num == 0)
		{
			dcInfo = (DomainControllerInfo)Marshal.PtrToStructure(pDomainControllerInfo, typeof(DomainControllerInfo));
		}
		if (pDomainControllerInfo != IntPtr.Zero)
		{
			UnsafeNativeMethods.NetApiBufferFree(pDomainControllerInfo);
		}
		return num;
	}

	internal static void NetLocalGroupAdd(string groupName, string comment)
	{
		LOCALGROUP_INFO_1 buf = default(LOCALGROUP_INFO_1);
		buf.lgrpi1_name = groupName;
		buf.lgrpi1_comment = comment;
		int parm_err = 0;
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetLocalGroupAdd(null, 1, ref buf, ref parm_err);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != nET_API_STATUS && NET_API_STATUS.ERROR_ALIAS_EXISTS != nET_API_STATUS)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	internal static void NetLocalGroupDelete(string groupName)
	{
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetLocalGroupDel(null, groupName);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_NO_SUCH_ALIAS != nET_API_STATUS && NET_API_STATUS.NERR_GroupNotFound != nET_API_STATUS)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	internal static DomainControllerInfo GetDomainControllerInfo(string domain)
	{
		IntPtr domainControllerInfo = IntPtr.Zero;
		int num = UnsafeNativeMethods.DsGetDcNameW(null, domain, IntPtr.Zero, null, 1073741840u, out domainControllerInfo);
		if (num != 0)
		{
			if (1355 == num)
			{
				throw new DirectoryNotFoundException();
			}
			if (1212 == num)
			{
				throw new FormatException();
			}
			throw new Win32Exception(num);
		}
		DomainControllerInfo result = (DomainControllerInfo)Marshal.PtrToStructure(domainControllerInfo, typeof(DomainControllerInfo));
		num = (int)UnsafeNativeMethods.NetApiBufferFree(domainControllerInfo);
		if (num != 0)
		{
			throw new Win32Exception(num);
		}
		return result;
	}

	internal static USER_MODALS_INFO_0 NetUserModalsGet0(string server)
	{
		IntPtr bufptr;
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetUserModalsGet(server, 0u, out bufptr);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
		USER_MODALS_INFO_0 uSER_MODALS_INFO_ = default(USER_MODALS_INFO_0);
		uSER_MODALS_INFO_ = (USER_MODALS_INFO_0)Marshal.PtrToStructure(bufptr, typeof(USER_MODALS_INFO_0));
		UnsafeNativeMethods.NetApiBufferFree(bufptr);
		return uSER_MODALS_INFO_;
	}

	internal static USER_INFO_1 NetUserGetInfo1(string server, string name)
	{
		IntPtr bufptr;
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetUserGetInfo(server, name, 1u, out bufptr);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
		{
			Win32Exception ex = new Win32Exception((int)nET_API_STATUS);
			throw new InvalidOperationException(SPResource.GetString("ErrorGettingUserInfo", name, server, ex.Message));
		}
		USER_INFO_1 uSER_INFO_ = default(USER_INFO_1);
		uSER_INFO_ = (USER_INFO_1)Marshal.PtrToStructure(bufptr, typeof(USER_INFO_1));
		UnsafeNativeMethods.NetApiBufferFree(bufptr);
		return uSER_INFO_;
	}

	internal static void NetUserChangePassword(string loginName, SecureString oldPassword, SecureString password)
	{
		int num = loginName.IndexOf('\\');
		if (0 >= num)
		{
			throw new Win32Exception(1212);
		}
		string text = loginName.Substring(0, num);
		string username = loginName.Substring(num + 1);
		CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
		string domainname;
		if (compareInfo.Compare(text, Environment.MachineName, CompareOptions.IgnoreCase) == 0)
		{
			domainname = text;
		}
		else
		{
			DomainControllerInfo dcInfo = default(DomainControllerInfo);
			int num2 = DsGetDcName(text, GET_DC_NAME_FLAGS.DS_DIRECTORY_SERVICE_REQUIRED | GET_DC_NAME_FLAGS.DS_WRITABLE_REQUIRED | GET_DC_NAME_FLAGS.DS_IS_FLAT_NAME | GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out dcInfo);
			if (num2 != 0)
			{
				throw new Win32Exception(num2);
			}
			domainname = dcInfo.DomainName;
		}
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetUserChangePassword(domainname, username, SPSecureString.ToString(oldPassword), SPSecureString.ToString(password));
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	internal static void CreateFileShare(string name, string description, string path)
	{
		string sddl = CreateShareSecurityDescriptor(null, new string[1] { SPConstants.WorkerProcessGroupName }, null);
		CreateFileShareWithSecurity(name, description, path, sddl);
	}

	internal static void CreateFileShareWithSecurity(string name, string description, string path, string sddl)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(path) || !new DirectoryInfo(path).Exists)
		{
			throw new ArgumentNullException("path");
		}
		ULS.SendTraceTag(1651599416u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "creating file share {0} at {1}", name, path);
		RawSecurityDescriptor rawSecurityDescriptor = new RawSecurityDescriptor(sddl);
		byte[] array = new byte[rawSecurityDescriptor.BinaryLength];
		rawSecurityDescriptor.GetBinaryForm(array, 0);
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.AllocCoTaskMem(rawSecurityDescriptor.BinaryLength);
			for (int i = 0; i < rawSecurityDescriptor.BinaryLength; i++)
			{
				Marshal.WriteByte(intPtr, i, array[i]);
			}
			DeleteFileShare(name);
			SHARE_INFO_502 buf = default(SHARE_INFO_502);
			buf.shi502_netname = name;
			buf.shi502_type = SHARE_TYPE.STYPE_DISKTREE;
			buf.shi502_remark = description;
			buf.shi502_permissions = 0;
			buf.shi502_max_uses = -1;
			buf.shi502_current_uses = 0;
			buf.shi502_path = path;
			buf.shi502_passwd = IntPtr.Zero;
			buf.shi502_reserved = 0;
			buf.shi502_security_descriptor = intPtr;
			uint parm_err = 0u;
			NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetShareAdd(null, 502, ref buf, ref parm_err);
			switch (nET_API_STATUS)
			{
			case (NET_API_STATUS)87:
			{
				PARAM_ERROR pARAM_ERROR = (PARAM_ERROR)parm_err;
				ULS.SendTraceTag(1651599417u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "NetShareAdd for {0} failed due to bad parameter {1} (path {2}, SDDL {3})", name, pARAM_ERROR.ToString(), path, sddl);
				break;
			}
			default:
				ULS.SendTraceTag(1651599664u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "NetShareAdd for {0} failed with code {1} (path {2}, SDDL {3})", name, (int)nET_API_STATUS, path, sddl);
				break;
			case NET_API_STATUS.NERR_Success:
				return;
			}
			throw new Win32Exception((int)nET_API_STATUS);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(intPtr);
			}
		}
	}

	internal static void DeleteFileShare(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		ULS.SendTraceTag(1651599665u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "deleting file share {0}", name);
		NET_API_STATUS nET_API_STATUS = UnsafeNativeMethods.NetShareDel(null, name, 0);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && nET_API_STATUS != NET_API_STATUS.NERR_NetNameNotFound)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	internal static string CreateShareSecurityDescriptor(string[] readNames, string[] changeNames, string[] fullControlNames)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1651599666u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "creating a share security descriptor with permissions: read {0}; change {1}; full control {2}", (readNames == null) ? string.Empty : string.Join(", ", readNames), (changeNames == null) ? string.Empty : string.Join(", ", changeNames), (fullControlNames == null) ? string.Empty : string.Join(", ", fullControlNames));
		}
		StringBuilder stringBuilder = new StringBuilder("O:BAG:DUD:");
		AppendShareAces(stringBuilder, readNames, "FRWP");
		AppendShareAces(stringBuilder, changeNames, "FRWPFWSD");
		AppendShareAces(stringBuilder, fullControlNames, "FA");
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(1651599667u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "created share security descriptor with SDDL {0}", text);
		return text;
	}

	private static void AppendShareAces(StringBuilder sb, string[] accountNames, string permissionsSddl)
	{
		if (accountNames == null)
		{
			return;
		}
		foreach (string text in accountNames)
		{
			sb.Append("(A;;");
			sb.Append(permissionsSddl);
			sb.Append(";;;");
			NTAccount nTAccount = new NTAccount(text);
			if (nTAccount == null)
			{
				throw new ArgumentException(SPResource.GetString("NoAccountWasFound", text));
			}
			sb.Append(nTAccount.Translate(typeof(SecurityIdentifier)).Value);
			sb.Append(")");
		}
	}
}
