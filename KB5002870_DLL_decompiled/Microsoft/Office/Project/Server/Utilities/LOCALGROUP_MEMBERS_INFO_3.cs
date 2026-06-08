using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Utilities;

internal struct LOCALGROUP_MEMBERS_INFO_3
{
	[MarshalAs(UnmanagedType.LPWStr)]
	public string lgrmi3_domainandname;
}
