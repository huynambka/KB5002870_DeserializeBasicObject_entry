using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
[SuppressUnmanagedCodeSecurity]
internal sealed class NetApi
{
	internal static class NativeMethods
	{
		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

		[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern NET_API_STATUS NetLocalGroupDel(string serverName, string groupName);

		[DllImport("Netapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int NetUserGetInfo(string servername, string username, int level, out IntPtr pInfo);
	}

	private NetApi()
	{
	}

	internal static void NetLocalGroupAddMember(string groupName, string userName)
	{
		LOCALGROUP_MEMBERS_INFO_3[] array = new LOCALGROUP_MEMBERS_INFO_3[1];
		array[0].lgrmi3_domainandname = userName;
		NET_API_STATUS nET_API_STATUS = NetLocalGroupAddMembers(null, groupName, 3, array, array.Length);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_MEMBER_IN_ALIAS != nET_API_STATUS)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	internal static void NetLocalGroupDelete(string groupName)
	{
		NET_API_STATUS nET_API_STATUS = NetLocalGroupDel(null, groupName);
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success && NET_API_STATUS.ERROR_NO_SUCH_ALIAS != nET_API_STATUS && NET_API_STATUS.NERR_GroupNotFound != nET_API_STATUS)
		{
			throw new Win32Exception((int)nET_API_STATUS);
		}
	}

	internal static NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries)
	{
		return NativeMethods.NetLocalGroupAddMembers(serverName, groupName, level, buf, totalEntries);
	}

	internal static NET_API_STATUS NetLocalGroupDel(string serverName, string groupName)
	{
		return NativeMethods.NetLocalGroupDel(serverName, groupName);
	}

	internal static int NetUserGetInfo(string servername, string username, int level, out IntPtr pInfo)
	{
		int num = NetUserGetInfo(servername, username, level, out pInfo);
		if (num != 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return num;
	}
}
