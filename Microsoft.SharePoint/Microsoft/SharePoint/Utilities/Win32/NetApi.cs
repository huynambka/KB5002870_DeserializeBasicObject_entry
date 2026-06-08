using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037FA RID: 14330
	[SuppressUnmanagedCodeSecurity]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal sealed class NetApi
	{
		// Token: 0x0602119A RID: 135578 RVA: 0x00B7C590 File Offset: 0x00B7A790
		private NetApi()
		{
		}

		// Token: 0x0602119B RID: 135579 RVA: 0x00B7C598 File Offset: 0x00B7A798
		internal static void NetLocalGroupAddMember(string groupName, string userName)
		{
			LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
			array[0].lgrmi3_domainandname = userName;
			NET_API_STATUS net_API_STATUS = NetApi.NetLocalGroupAddMembers(null, groupName, 3, array, array.Length);
			if (net_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != net_API_STATUS)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
		}

		// Token: 0x0602119C RID: 135580 RVA: 0x00B7C5D8 File Offset: 0x00B7A7D8
		internal static void NetLocalGroupDelete(string groupName)
		{
			NET_API_STATUS net_API_STATUS = NetApi.NetLocalGroupDel(null, groupName);
			if (net_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_NO_SUCH_ALIAS != net_API_STATUS && NET_API_STATUS.NERR_GroupNotFound != net_API_STATUS)
			{
				throw new Win32Exception((int)net_API_STATUS);
			}
		}

		// Token: 0x0602119D RID: 135581 RVA: 0x00B7C607 File Offset: 0x00B7A807
		internal static NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries)
		{
			return NetApi.NativeMethods.NetLocalGroupAddMembers(serverName, groupName, level, buf, totalEntries);
		}

		// Token: 0x0602119E RID: 135582 RVA: 0x00B7C614 File Offset: 0x00B7A814
		internal static NET_API_STATUS NetLocalGroupDel(string serverName, string groupName)
		{
			return NetApi.NativeMethods.NetLocalGroupDel(serverName, groupName);
		}

		// Token: 0x0602119F RID: 135583 RVA: 0x00B7C620 File Offset: 0x00B7A820
		internal static int NetUserGetInfo(string servername, string username, int level, out IntPtr pInfo)
		{
			int num = NetApi.NetUserGetInfo(servername, username, level, out pInfo);
			if (num != 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return num;
		}

		// Token: 0x020037FB RID: 14331
		internal static class NativeMethods
		{
			// Token: 0x060211A0 RID: 135584
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

			// Token: 0x060211A1 RID: 135585
			[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NET_API_STATUS NetLocalGroupDel(string serverName, string groupName);

			// Token: 0x060211A2 RID: 135586
			[DllImport("Netapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern int NetUserGetInfo(string servername, string username, int level, out IntPtr pInfo);
		}
	}
}
