using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct tagDBPROPSET
{
	[ComConversionLoss]
	public IntPtr rgProperties;

	public uint cProperties;

	public Guid guidPropertySet;
}
