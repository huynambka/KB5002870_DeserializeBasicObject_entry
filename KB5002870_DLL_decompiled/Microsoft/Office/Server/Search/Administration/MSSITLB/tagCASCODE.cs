using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct tagCASCODE
{
	public uint cElems;

	[ComConversionLoss]
	public IntPtr pElems;
}
