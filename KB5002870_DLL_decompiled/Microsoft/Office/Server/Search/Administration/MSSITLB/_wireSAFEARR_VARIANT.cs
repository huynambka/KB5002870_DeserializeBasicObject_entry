using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct _wireSAFEARR_VARIANT
{
	public uint Size;

	[ComConversionLoss]
	public IntPtr aVariant;
}
