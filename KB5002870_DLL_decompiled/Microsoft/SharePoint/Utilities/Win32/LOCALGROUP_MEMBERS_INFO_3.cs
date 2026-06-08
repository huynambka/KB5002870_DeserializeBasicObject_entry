using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities.Win32;

internal struct LOCALGROUP_MEMBERS_INFO_3
{
	[MarshalAs(UnmanagedType.LPWStr)]
	public string lgrmi3_domainandname;
}
