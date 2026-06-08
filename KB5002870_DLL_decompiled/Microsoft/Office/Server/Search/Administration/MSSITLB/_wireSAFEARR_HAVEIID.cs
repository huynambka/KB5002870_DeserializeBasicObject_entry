using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct _wireSAFEARR_HAVEIID
{
	public uint Size;

	[ComConversionLoss]
	public IntPtr apUnknown;

	public Guid iid;
}
