using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct _HYPER_SIZEDARR
{
	public uint clSize;

	[ComConversionLoss]
	public IntPtr pData;
}
