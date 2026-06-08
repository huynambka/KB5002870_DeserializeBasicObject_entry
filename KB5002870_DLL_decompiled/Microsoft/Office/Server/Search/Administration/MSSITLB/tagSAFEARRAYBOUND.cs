using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct tagSAFEARRAYBOUND
{
	public uint cElements;

	public int lLbound;
}
