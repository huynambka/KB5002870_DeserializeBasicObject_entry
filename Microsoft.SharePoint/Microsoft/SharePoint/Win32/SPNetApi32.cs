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

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002483 RID: 9347
	internal static class SPNetApi32
	{
		// Token: 0x17006DBE RID: 28094
		// (get) Token: 0x06016EB6 RID: 93878 RVA: 0x008BE75B File Offset: 0x008BC95B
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

		// Token: 0x06016EB7 RID: 93879 RVA: 0x008BE77C File Offset: 0x008BC97C
		internal static void NetLocalGroupAddMember(string groupName, string userName)
		{
			try
			{
				SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] array = new SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[1];
				array[0].lgrmi3_domainandname = userName;
				SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupAddMembers(null, groupName, 3, array, array.Length);
				if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success && SPNetApi32.NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != net_API_STATUS)
				{
					int num = (int)net_API_STATUS;
					throw new InvalidOperationException(num.ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			catch
			{
				if (SPNetApi32.CanAddMembersToLocalGroups)
				{
					throw;
				}
				ULS.SendTraceTag(1768514420U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("CannotAddBuiltInGroupsToDomainGroups", new object[] { userName, groupName }) });
			}
		}

		// Token: 0x06016EB8 RID: 93880 RVA: 0x008BE828 File Offset: 0x008BCA28
		internal static void NetLocalGroupDelMember(string groupName, string userName)
		{
			SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] array = new SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[1];
			array[0].lgrmi3_domainandname = userName;
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupDelMembers(null, groupName, 3, array, array.Length);
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success && SPNetApi32.NET_API_STATUS.ERROR_MEMBER_NOT_IN_ALIAS != net_API_STATUS && SPNetApi32.NET_API_STATUS.ERROR_NO_SUCH_MEMBER != net_API_STATUS)
			{
				int num = (int)net_API_STATUS;
				throw new InvalidOperationException(num.ToString(NumberFormatInfo.InvariantInfo));
			}
		}

		// Token: 0x06016EB9 RID: 93881 RVA: 0x008BE880 File Offset: 0x008BCA80
		internal static void NetLocalGroupSetMember(string groupName, string userName)
		{
			bool flag = false;
			try
			{
				SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] array = new SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[1];
				array[0].lgrmi3_domainandname = userName;
				SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupSetMembers(null, groupName, 3, array, array.Length);
				if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success)
				{
					int num = (int)net_API_STATUS;
					throw new InvalidOperationException(num.ToString(NumberFormatInfo.InvariantInfo));
				}
			}
			catch
			{
				if (SPNetApi32.CanAddMembersToLocalGroups)
				{
					throw;
				}
				ULS.SendTraceTag(1768514421U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("CannotAddBuiltInGroupsToDomainGroups", new object[] { userName, groupName }) });
				flag = true;
			}
			if (flag)
			{
				try
				{
					string[] array2 = SPNetApi32.NetLocalGroupGetMembers(groupName);
					foreach (string text in array2)
					{
						SPNetApi32.NetLocalGroupDelMember(groupName, text);
					}
				}
				catch
				{
					ULS.SendTraceTag(1768514422U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "There was an exception clearing members of group {0}, please fix manually", new object[] { groupName });
				}
			}
		}

		// Token: 0x06016EBA RID: 93882 RVA: 0x008BE994 File Offset: 0x008BCB94
		internal static string[] NetLocalGroupGetMembers(string groupName)
		{
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			string[] array2;
			try
			{
				int num2;
				int num3;
				SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupGetMembers(null, groupName, 3, out zero, -1, out num2, out num3, ref num);
				if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success)
				{
					throw new Win32Exception((int)net_API_STATUS);
				}
				string[] array = new string[num2];
				int num4 = Marshal.SizeOf(typeof(SPNetApi32.LOCALGROUP_MEMBERS_INFO_3));
				for (int i = 0; i < num2; i++)
				{
					array[i] = ((SPNetApi32.LOCALGROUP_MEMBERS_INFO_3)Marshal.PtrToStructure((IntPtr)((long)zero + (long)(num4 * i)), typeof(SPNetApi32.LOCALGROUP_MEMBERS_INFO_3))).lgrmi3_domainandname;
				}
				array2 = array;
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					SPNetApi32.UnsafeNativeMethods.NetApiBufferFree(zero);
				}
			}
			return array2;
		}

		// Token: 0x06016EBB RID: 93883 RVA: 0x008BEA54 File Offset: 0x008BCC54
		internal static int DsGetDcName(string domainName, SPNetApi32.GET_DC_NAME_FLAGS flags, out SPNetApi32.DomainControllerInfo dcInfo)
		{
			dcInfo = default(SPNetApi32.DomainControllerInfo);
			IntPtr zero = IntPtr.Zero;
			int num = SPNetApi32.UnsafeNativeMethods.DsGetDcName(null, domainName, IntPtr.Zero, null, flags, out zero);
			if (num == 0)
			{
				dcInfo = (SPNetApi32.DomainControllerInfo)Marshal.PtrToStructure(zero, typeof(SPNetApi32.DomainControllerInfo));
			}
			if (zero != IntPtr.Zero)
			{
				SPNetApi32.UnsafeNativeMethods.NetApiBufferFree(zero);
			}
			return num;
		}

		// Token: 0x17006DBF RID: 28095
		// (get) Token: 0x06016EBC RID: 93884 RVA: 0x008BEAB4 File Offset: 0x008BCCB4
		internal static bool CanAddMembersToLocalGroups
		{
			get
			{
				SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] array = new SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[1];
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
				string text = (array[0].lgrmi3_domainandname = securityIdentifier.Translate(typeof(NTAccount)).Value);
				SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupAddMembers(null, SPConstants.WorkerProcessGroupName, 3, array, array.Length);
				SPNetApi32.NET_API_STATUS net_API_STATUS2 = net_API_STATUS;
				if (net_API_STATUS2 != SPNetApi32.NET_API_STATUS.NERR_Success)
				{
					if (net_API_STATUS2 != SPNetApi32.NET_API_STATUS.ERROR_MEMBER_IN_ALIAS)
					{
						return false;
					}
				}
				else
				{
					SPNetApi32.NetLocalGroupDelMember(SPConstants.WorkerProcessGroupName, text);
				}
				return true;
			}
		}

		// Token: 0x06016EBD RID: 93885 RVA: 0x008BEB2C File Offset: 0x008BCD2C
		internal static void NetLocalGroupAdd(string groupName, string comment)
		{
			SPNetApi32.LOCALGROUP_INFO_1 localgroup_INFO_;
			localgroup_INFO_.lgrpi1_name = groupName;
			localgroup_INFO_.lgrpi1_comment = comment;
			int num = 0;
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupAdd(null, 1, ref localgroup_INFO_, ref num);
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success && SPNetApi32.NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != net_API_STATUS && SPNetApi32.NET_API_STATUS.ERROR_ALIAS_EXISTS != net_API_STATUS)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
		}

		// Token: 0x06016EBE RID: 93886 RVA: 0x008BEB74 File Offset: 0x008BCD74
		internal static void NetLocalGroupDelete(string groupName)
		{
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetLocalGroupDel(null, groupName);
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success && SPNetApi32.NET_API_STATUS.ERROR_NO_SUCH_ALIAS != net_API_STATUS && SPNetApi32.NET_API_STATUS.NERR_GroupNotFound != net_API_STATUS)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
		}

		// Token: 0x06016EBF RID: 93887 RVA: 0x008BEBA4 File Offset: 0x008BCDA4
		internal static SPNetApi32.DomainControllerInfo GetDomainControllerInfo(string domain)
		{
			IntPtr zero = IntPtr.Zero;
			int num = SPNetApi32.UnsafeNativeMethods.DsGetDcNameW(null, domain, IntPtr.Zero, null, 1073741840U, out zero);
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
			else
			{
				SPNetApi32.DomainControllerInfo domainControllerInfo = (SPNetApi32.DomainControllerInfo)Marshal.PtrToStructure(zero, typeof(SPNetApi32.DomainControllerInfo));
				num = (int)SPNetApi32.UnsafeNativeMethods.NetApiBufferFree(zero);
				if (num != 0)
				{
					throw new Win32Exception(num);
				}
				return domainControllerInfo;
			}
		}

		// Token: 0x06016EC0 RID: 93888 RVA: 0x008BEC1C File Offset: 0x008BCE1C
		internal static SPNetApi32.USER_MODALS_INFO_0 NetUserModalsGet0(string server)
		{
			IntPtr intPtr;
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetUserModalsGet(server, 0U, out intPtr);
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
			SPNetApi32.USER_MODALS_INFO_0 user_MODALS_INFO_ = default(SPNetApi32.USER_MODALS_INFO_0);
			user_MODALS_INFO_ = (SPNetApi32.USER_MODALS_INFO_0)Marshal.PtrToStructure(intPtr, typeof(SPNetApi32.USER_MODALS_INFO_0));
			SPNetApi32.UnsafeNativeMethods.NetApiBufferFree(intPtr);
			return user_MODALS_INFO_;
		}

		// Token: 0x06016EC1 RID: 93889 RVA: 0x008BEC64 File Offset: 0x008BCE64
		internal static SPNetApi32.USER_INFO_1 NetUserGetInfo1(string server, string name)
		{
			IntPtr intPtr;
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetUserGetInfo(server, name, 1U, out intPtr);
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success)
			{
				Win32Exception ex = new Win32Exception((int)net_API_STATUS);
				throw new InvalidOperationException(SPResource.GetString("ErrorGettingUserInfo", new object[] { name, server, ex.Message }));
			}
			SPNetApi32.USER_INFO_1 user_INFO_ = default(SPNetApi32.USER_INFO_1);
			user_INFO_ = (SPNetApi32.USER_INFO_1)Marshal.PtrToStructure(intPtr, typeof(SPNetApi32.USER_INFO_1));
			SPNetApi32.UnsafeNativeMethods.NetApiBufferFree(intPtr);
			return user_INFO_;
		}

		// Token: 0x06016EC2 RID: 93890 RVA: 0x008BECDC File Offset: 0x008BCEDC
		internal static void NetUserChangePassword(string loginName, SecureString oldPassword, SecureString password)
		{
			int num = loginName.IndexOf('\\');
			if (0 >= num)
			{
				throw new Win32Exception(1212);
			}
			string text = loginName.Substring(0, num);
			string text2 = loginName.Substring(num + 1);
			CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
			string text3;
			if (compareInfo.Compare(text, Environment.MachineName, CompareOptions.IgnoreCase) == 0)
			{
				text3 = text;
			}
			else
			{
				SPNetApi32.DomainControllerInfo domainControllerInfo = default(SPNetApi32.DomainControllerInfo);
				int num2 = SPNetApi32.DsGetDcName(text, SPNetApi32.GET_DC_NAME_FLAGS.DS_DIRECTORY_SERVICE_REQUIRED | SPNetApi32.GET_DC_NAME_FLAGS.DS_WRITABLE_REQUIRED | SPNetApi32.GET_DC_NAME_FLAGS.DS_IS_FLAT_NAME | SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out domainControllerInfo);
				if (num2 != 0)
				{
					throw new Win32Exception(num2);
				}
				text3 = domainControllerInfo.DomainName;
			}
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetUserChangePassword(text3, text2, SPSecureString.ToString(oldPassword), SPSecureString.ToString(password));
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
		}

		// Token: 0x06016EC3 RID: 93891 RVA: 0x008BED80 File Offset: 0x008BCF80
		internal static void CreateFileShare(string name, string description, string path)
		{
			string text = SPNetApi32.CreateShareSecurityDescriptor(null, new string[] { SPConstants.WorkerProcessGroupName }, null);
			SPNetApi32.CreateFileShareWithSecurity(name, description, path, text);
		}

		// Token: 0x06016EC4 RID: 93892 RVA: 0x008BEDB0 File Offset: 0x008BCFB0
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
			ULS.SendTraceTag(1651599416U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "creating file share {0} at {1}", new object[] { name, path });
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
				SPNetApi32.DeleteFileShare(name);
				SPNetApi32.SHARE_INFO_502 share_INFO_;
				share_INFO_.shi502_netname = name;
				share_INFO_.shi502_type = SPNetApi32.SHARE_TYPE.STYPE_DISKTREE;
				share_INFO_.shi502_remark = description;
				share_INFO_.shi502_permissions = 0;
				share_INFO_.shi502_max_uses = -1;
				share_INFO_.shi502_current_uses = 0;
				share_INFO_.shi502_path = path;
				share_INFO_.shi502_passwd = IntPtr.Zero;
				share_INFO_.shi502_reserved = 0;
				share_INFO_.shi502_security_descriptor = intPtr;
				uint num = 0U;
				SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetShareAdd(null, 502, ref share_INFO_, ref num);
				if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success)
				{
					if (net_API_STATUS == (SPNetApi32.NET_API_STATUS)87)
					{
						SPNetApi32.PARAM_ERROR param_ERROR = (SPNetApi32.PARAM_ERROR)num;
						ULS.SendTraceTag(1651599417U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "NetShareAdd for {0} failed due to bad parameter {1} (path {2}, SDDL {3})", new object[]
						{
							name,
							param_ERROR.ToString(),
							path,
							sddl
						});
					}
					else
					{
						ULS.SendTraceTag(1651599664U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "NetShareAdd for {0} failed with code {1} (path {2}, SDDL {3})", new object[]
						{
							name,
							(int)net_API_STATUS,
							path,
							sddl
						});
					}
					throw new Win32Exception((int)net_API_STATUS);
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
		}

		// Token: 0x06016EC5 RID: 93893 RVA: 0x008BEF98 File Offset: 0x008BD198
		internal static void DeleteFileShare(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ULS.SendTraceTag(1651599665U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "deleting file share {0}", new object[] { name });
			SPNetApi32.NET_API_STATUS net_API_STATUS = SPNetApi32.UnsafeNativeMethods.NetShareDel(null, name, 0);
			if (net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_Success && net_API_STATUS != SPNetApi32.NET_API_STATUS.NERR_NetNameNotFound)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
		}

		// Token: 0x06016EC6 RID: 93894 RVA: 0x008BEFF8 File Offset: 0x008BD1F8
		internal static string CreateShareSecurityDescriptor(string[] readNames, string[] changeNames, string[] fullControlNames)
		{
			bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose);
			if (flag)
			{
				ULS.SendTraceTag(1651599666U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "creating a share security descriptor with permissions: read {0}; change {1}; full control {2}", new object[]
				{
					(readNames == null) ? string.Empty : string.Join(", ", readNames),
					(changeNames == null) ? string.Empty : string.Join(", ", changeNames),
					(fullControlNames == null) ? string.Empty : string.Join(", ", fullControlNames)
				});
			}
			StringBuilder stringBuilder = new StringBuilder("O:BAG:DUD:");
			SPNetApi32.AppendShareAces(stringBuilder, readNames, "FRWP");
			SPNetApi32.AppendShareAces(stringBuilder, changeNames, "FRWPFWSD");
			SPNetApi32.AppendShareAces(stringBuilder, fullControlNames, "FA");
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(1651599667U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "created share security descriptor with SDDL {0}", new object[] { text });
			return text;
		}

		// Token: 0x06016EC7 RID: 93895 RVA: 0x008BF0D8 File Offset: 0x008BD2D8
		private static void AppendShareAces(StringBuilder sb, string[] accountNames, string permissionsSddl)
		{
			if (accountNames != null)
			{
				foreach (string text in accountNames)
				{
					sb.Append("(A;;");
					sb.Append(permissionsSddl);
					sb.Append(";;;");
					NTAccount ntaccount = new NTAccount(text);
					if (ntaccount == null)
					{
						throw new ArgumentException(SPResource.GetString("NoAccountWasFound", new object[] { text }));
					}
					sb.Append(ntaccount.Translate(typeof(SecurityIdentifier)).Value);
					sb.Append(")");
				}
			}
		}

		// Token: 0x0400EB6C RID: 60268
		private const string NetApi = "netapi32.dll";

		// Token: 0x0400EB6D RID: 60269
		private const uint DS_RETURN_DNS_NAME = 1073741824U;

		// Token: 0x0400EB6E RID: 60270
		private const uint DS_DIRECTORY_SERVICE_REQUIRED = 16U;

		// Token: 0x0400EB6F RID: 60271
		public const uint TIMEQ_FOREVER = 4294967295U;

		// Token: 0x0400EB70 RID: 60272
		public const uint UF_PASSWD_CANT_CHANGE = 64U;

		// Token: 0x0400EB71 RID: 60273
		public const uint UF_ACCOUNTDISABLE = 2U;

		// Token: 0x0400EB72 RID: 60274
		public const uint UF_PASSWORD_EXPIRED = 8388608U;

		// Token: 0x02002484 RID: 9348
		internal enum NET_API_STATUS
		{
			// Token: 0x0400EB74 RID: 60276
			NERR_Success,
			// Token: 0x0400EB75 RID: 60277
			ERROR_ACCESS_DENIED = 5,
			// Token: 0x0400EB76 RID: 60278
			ERROR_NONE_MAPPED = 1332,
			// Token: 0x0400EB77 RID: 60279
			ERROR_NO_SUCH_MEMBER = 1387,
			// Token: 0x0400EB78 RID: 60280
			ERROR_MEMBER_NOT_IN_ALIAS = 1377,
			// Token: 0x0400EB79 RID: 60281
			ERROR_MEMBER_IN_ALIAS,
			// Token: 0x0400EB7A RID: 60282
			ERROR_INVALID_MEMBER = 1388,
			// Token: 0x0400EB7B RID: 60283
			ERROR_NO_SUCH_ALIAS = 1376,
			// Token: 0x0400EB7C RID: 60284
			ERROR_ALIAS_EXISTS = 1379,
			// Token: 0x0400EB7D RID: 60285
			NERR_BASE = 2100,
			// Token: 0x0400EB7E RID: 60286
			NERR_RedirectedPath = 2117,
			// Token: 0x0400EB7F RID: 60287
			NERR_DuplicateShare,
			// Token: 0x0400EB80 RID: 60288
			NERR_GroupNotFound = 2220,
			// Token: 0x0400EB81 RID: 60289
			NERR_UserNotFound,
			// Token: 0x0400EB82 RID: 60290
			NERR_NotPrimary = 2226,
			// Token: 0x0400EB83 RID: 60291
			NERR_SpeGroupOp = 2234,
			// Token: 0x0400EB84 RID: 60292
			NERR_UserInGroup = 2236,
			// Token: 0x0400EB85 RID: 60293
			NERR_PasswordTooShort = 2245,
			// Token: 0x0400EB86 RID: 60294
			NERR_NetNameNotFound = 2310,
			// Token: 0x0400EB87 RID: 60295
			NERR_InvalidComputer = 2351
		}

		// Token: 0x02002485 RID: 9349
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct LOCALGROUP_INFO_1
		{
			// Token: 0x0400EB88 RID: 60296
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lgrpi1_name;

			// Token: 0x0400EB89 RID: 60297
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lgrpi1_comment;
		}

		// Token: 0x02002486 RID: 9350
		private struct LOCALGROUP_MEMBERS_INFO_3
		{
			// Token: 0x0400EB8A RID: 60298
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lgrmi3_domainandname;
		}

		// Token: 0x02002487 RID: 9351
		[Flags]
		public enum GET_DC_NAME_FLAGS : uint
		{
			// Token: 0x0400EB8C RID: 60300
			DS_FORCE_REDISCOVERY = 1U,
			// Token: 0x0400EB8D RID: 60301
			DS_DIRECTORY_SERVICE_REQUIRED = 16U,
			// Token: 0x0400EB8E RID: 60302
			DS_DIRECTORY_SERVICE_PREFERRED = 32U,
			// Token: 0x0400EB8F RID: 60303
			DS_GC_SERVER_REQUIRED = 64U,
			// Token: 0x0400EB90 RID: 60304
			DS_PDC_REQUIRED = 128U,
			// Token: 0x0400EB91 RID: 60305
			DS_BACKGROUND_ONLY = 256U,
			// Token: 0x0400EB92 RID: 60306
			DS_IP_REQUIRED = 512U,
			// Token: 0x0400EB93 RID: 60307
			DS_KDC_REQUIRED = 1024U,
			// Token: 0x0400EB94 RID: 60308
			DS_TIMESERV_REQUIRED = 2048U,
			// Token: 0x0400EB95 RID: 60309
			DS_WRITABLE_REQUIRED = 4096U,
			// Token: 0x0400EB96 RID: 60310
			DS_GOOD_TIMESERV_PREFERRED = 8192U,
			// Token: 0x0400EB97 RID: 60311
			DS_AVOID_SELF = 16384U,
			// Token: 0x0400EB98 RID: 60312
			DS_ONLY_LDAP_NEEDED = 32768U,
			// Token: 0x0400EB99 RID: 60313
			DS_IS_FLAT_NAME = 65536U,
			// Token: 0x0400EB9A RID: 60314
			DS_IS_DNS_NAME = 131072U,
			// Token: 0x0400EB9B RID: 60315
			DS_DIRECTORY_SERVICES_6_FULL = 524288U,
			// Token: 0x0400EB9C RID: 60316
			DS_DIRECTORY_SERVICES_FULL = 1048576U,
			// Token: 0x0400EB9D RID: 60317
			DS_RETURN_DNS_NAME = 1073741824U,
			// Token: 0x0400EB9E RID: 60318
			DS_RETURN_FLAT_NAME = 2147483648U
		}

		// Token: 0x02002488 RID: 9352
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct DomainControllerInfo
		{
			// Token: 0x0400EB9F RID: 60319
			[MarshalAs(UnmanagedType.LPWStr)]
			public string DomainControllerName;

			// Token: 0x0400EBA0 RID: 60320
			[MarshalAs(UnmanagedType.LPWStr)]
			public string DomainControllerAddress;

			// Token: 0x0400EBA1 RID: 60321
			public int DomainControllerAddressType;

			// Token: 0x0400EBA2 RID: 60322
			public Guid DomainGuid;

			// Token: 0x0400EBA3 RID: 60323
			[MarshalAs(UnmanagedType.LPWStr)]
			public string DomainName;

			// Token: 0x0400EBA4 RID: 60324
			[MarshalAs(UnmanagedType.LPWStr)]
			public string DnsForestName;

			// Token: 0x0400EBA5 RID: 60325
			private int Flags;

			// Token: 0x0400EBA6 RID: 60326
			[MarshalAs(UnmanagedType.LPWStr)]
			public string DcSiteName;

			// Token: 0x0400EBA7 RID: 60327
			[MarshalAs(UnmanagedType.LPWStr)]
			public string ClientSiteName;
		}

		// Token: 0x02002489 RID: 9353
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct USER_INFO_1
		{
			// Token: 0x0400EBA8 RID: 60328
			[MarshalAs(UnmanagedType.LPWStr)]
			public string usri1_name;

			// Token: 0x0400EBA9 RID: 60329
			[MarshalAs(UnmanagedType.LPWStr)]
			public string usri1_password;

			// Token: 0x0400EBAA RID: 60330
			public uint usri1_password_age;

			// Token: 0x0400EBAB RID: 60331
			public uint usri1_priv;

			// Token: 0x0400EBAC RID: 60332
			[MarshalAs(UnmanagedType.LPWStr)]
			public string usri1_home_dir;

			// Token: 0x0400EBAD RID: 60333
			[MarshalAs(UnmanagedType.LPWStr)]
			public string usri1_comment;

			// Token: 0x0400EBAE RID: 60334
			public uint usri1_flags;

			// Token: 0x0400EBAF RID: 60335
			[MarshalAs(UnmanagedType.LPWStr)]
			public string usri1_script_path;
		}

		// Token: 0x0200248A RID: 9354
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct USER_MODALS_INFO_0
		{
			// Token: 0x0400EBB0 RID: 60336
			public uint usrmod0_min_passwd_len;

			// Token: 0x0400EBB1 RID: 60337
			public uint usrmod0_max_passwd_age;

			// Token: 0x0400EBB2 RID: 60338
			public uint usrmod0_min_passwd_age;

			// Token: 0x0400EBB3 RID: 60339
			public uint usrmod0_force_logoff;

			// Token: 0x0400EBB4 RID: 60340
			public uint usrmod0_password_hist_len;
		}

		// Token: 0x0200248B RID: 9355
		private enum SHARE_TYPE : uint
		{
			// Token: 0x0400EBB6 RID: 60342
			STYPE_DISKTREE,
			// Token: 0x0400EBB7 RID: 60343
			STYPE_PRINTQ,
			// Token: 0x0400EBB8 RID: 60344
			STYPE_DEVICE,
			// Token: 0x0400EBB9 RID: 60345
			STYPE_IPC,
			// Token: 0x0400EBBA RID: 60346
			STYPE_SPECIAL = 2147483648U
		}

		// Token: 0x0200248C RID: 9356
		private enum PARAM_ERROR
		{
			// Token: 0x0400EBBC RID: 60348
			SHARE_NETNAME_PARMNUM = 1,
			// Token: 0x0400EBBD RID: 60349
			SHARE_TYPE_PARMNUM = 3,
			// Token: 0x0400EBBE RID: 60350
			SHARE_REMARK_PARMNUM,
			// Token: 0x0400EBBF RID: 60351
			SHARE_PERMISSIONS_PARMNUM,
			// Token: 0x0400EBC0 RID: 60352
			SHARE_MAX_USES_PARMNUM,
			// Token: 0x0400EBC1 RID: 60353
			SHARE_CURRENT_USES_PARMNUM,
			// Token: 0x0400EBC2 RID: 60354
			SHARE_PATH_PARMNUM,
			// Token: 0x0400EBC3 RID: 60355
			SHARE_PASSWD_PARMNUM,
			// Token: 0x0400EBC4 RID: 60356
			SHARE_FILE_SD_PARMNUM = 501,
			// Token: 0x0400EBC5 RID: 60357
			SHARE_SERVER_PARMNUM = 503
		}

		// Token: 0x0200248D RID: 9357
		private struct SHARE_INFO_502
		{
			// Token: 0x0400EBC6 RID: 60358
			[MarshalAs(UnmanagedType.LPWStr)]
			public string shi502_netname;

			// Token: 0x0400EBC7 RID: 60359
			public SPNetApi32.SHARE_TYPE shi502_type;

			// Token: 0x0400EBC8 RID: 60360
			[MarshalAs(UnmanagedType.LPWStr)]
			public string shi502_remark;

			// Token: 0x0400EBC9 RID: 60361
			public int shi502_permissions;

			// Token: 0x0400EBCA RID: 60362
			public int shi502_max_uses;

			// Token: 0x0400EBCB RID: 60363
			public int shi502_current_uses;

			// Token: 0x0400EBCC RID: 60364
			[MarshalAs(UnmanagedType.LPWStr)]
			public string shi502_path;

			// Token: 0x0400EBCD RID: 60365
			public IntPtr shi502_passwd;

			// Token: 0x0400EBCE RID: 60366
			public int shi502_reserved;

			// Token: 0x0400EBCF RID: 60367
			public IntPtr shi502_security_descriptor;
		}

		// Token: 0x0200248E RID: 9358
		[SuppressUnmanagedCodeSecurity]
		private class UnsafeNativeMethods
		{
			// Token: 0x06016EC8 RID: 93896
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

			// Token: 0x06016EC9 RID: 93897
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetLocalGroupDelMembers(string serverName, string groupName, int level, SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

			// Token: 0x06016ECA RID: 93898
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetLocalGroupSetMembers(string serverName, string groupName, int level, SPNetApi32.LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

			// Token: 0x06016ECB RID: 93899
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetLocalGroupGetMembers(string serverName, string groupName, int level, out IntPtr buffer, int prefMaxLen, out int entriesRead, out int totalEntries, ref int resumeHandle);

			// Token: 0x06016ECC RID: 93900
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern int DsGetDcName(string ComputerName, string DomainName, IntPtr pDomainGuid, string SiteName, SPNetApi32.GET_DC_NAME_FLAGS flags, out IntPtr pDomainControllerInfo);

			// Token: 0x06016ECD RID: 93901
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern int DsGetDcNameW(string computerName, string domainName, IntPtr domainGuid, string siteName, uint flags, out IntPtr domainControllerInfo);

			// Token: 0x06016ECE RID: 93902
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetApiBufferFree(IntPtr Buffer);

			// Token: 0x06016ECF RID: 93903
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetLocalGroupDel(string serverName, string groupName);

			// Token: 0x06016ED0 RID: 93904
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetLocalGroupAdd(string serverName, int level, ref SPNetApi32.LOCALGROUP_INFO_1 buf, ref int parm_err);

			// Token: 0x06016ED1 RID: 93905
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetUserGetInfo(string servername, string username, uint level, out IntPtr bufptr);

			// Token: 0x06016ED2 RID: 93906
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetUserModalsGet(string servername, uint level, out IntPtr bufptr);

			// Token: 0x06016ED3 RID: 93907
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetUserChangePassword(string domainname, string username, string oldpassword, string newpassword);

			// Token: 0x06016ED4 RID: 93908
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetShareAdd(string servername, int level, ref SPNetApi32.SHARE_INFO_502 buf, ref uint parm_err);

			// Token: 0x06016ED5 RID: 93909
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			public static extern SPNetApi32.NET_API_STATUS NetShareDel(string serverName, string netName, int reserved);
		}
	}
}
