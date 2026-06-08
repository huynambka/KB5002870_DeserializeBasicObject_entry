using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct tagDBID
{
	public __MIDL_DBStructureDefinitions_0001 uGuid;

	public uint eKind;

	public __MIDL_DBStructureDefinitions_0002 uName;
}
