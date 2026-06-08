using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Office.Project.Server.Utilities;

[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
[SuppressUnmanagedCodeSecurity]
internal static class NativeMethods
{
	private const string AdvApi = "advapi32.dll";

	private const string NetApi = "netapi32.dll";

	private const string NtDsApi = "ntdsapi.dll";

	private const string Kernel32 = "kernel32.dll";

	private const string MSI = "msi.dll";

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool LogonUser(string userName, string domain, string password, LogonType logonType, LogonProvider logonProvider, out IntPtr phToken);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out SID_NAME_USE peUse);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool CloseHandle(IntPtr hObject);

	[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
	internal static extern NET_API_STATUS NetLocalGroupAddMembers(string serverName, string groupName, int level, LOCALGROUP_MEMBERS_INFO_3[] buf, int totalEntries);

	[DllImport("netapi32.dll", CharSet = CharSet.Unicode)]
	internal static extern NET_API_STATUS NetLocalGroupDel(string serverName, string groupName);

	[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
	internal static extern int DsCrackNames(SafeDirectoryServiceHandle hDS, DS_NAME_FLAGS flags, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] rpNames, out IntPtr ppResult);

	[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
	internal static extern void DsFreeNameResult(IntPtr pResult);

	[DllImport("msi.dll", CharSet = CharSet.Unicode)]
	internal static extern uint MsiEnumProducts(uint productIndex, StringBuilder returnedProductCode);
}
