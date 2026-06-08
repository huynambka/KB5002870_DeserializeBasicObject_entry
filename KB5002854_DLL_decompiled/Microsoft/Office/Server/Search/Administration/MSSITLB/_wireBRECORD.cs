using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct _wireBRECORD
{
	public uint fFlags;

	public uint clSize;

	[MarshalAs(UnmanagedType.Interface)]
	public IRecordInfo pRecInfo;

	[ComConversionLoss]
	public IntPtr pRecord;
}
