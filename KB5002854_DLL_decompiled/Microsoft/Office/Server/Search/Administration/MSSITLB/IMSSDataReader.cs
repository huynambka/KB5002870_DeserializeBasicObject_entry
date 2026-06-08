using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[ComImport]
[Guid("2F9549AE-FA06-46BB-8E46-3BD73CEA822D")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IMSSDataReader
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RowsetType(out tagMSSRequestedType eType);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RowCount(out uint pulCount);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetColumnNames([Out] IntPtr papwcsColNames, out uint pulLength);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetColumnTypes([Out] IntPtr paVT, out uint pulLength);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Read();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetItems([Out] IntPtr pavValues, out uint pulLength);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetColumnPids([Out] IntPtr paPids, out uint pulLength);
}
