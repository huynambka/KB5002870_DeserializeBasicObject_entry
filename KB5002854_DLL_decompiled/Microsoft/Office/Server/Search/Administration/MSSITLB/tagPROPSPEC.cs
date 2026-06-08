using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct tagPROPSPEC
{
	public uint ulKind;

	public __MIDL___MIDL_itf_mssitlb_0004_0100_0002 DUMMYUNIONNAME;
}
