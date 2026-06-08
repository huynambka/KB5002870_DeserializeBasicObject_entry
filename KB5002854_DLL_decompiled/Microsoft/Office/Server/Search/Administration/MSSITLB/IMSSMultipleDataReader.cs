using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComConversionLoss]
[ComImport]
[Guid("A991CC6A-E117-4EF5-8B84-4C02CFBA7F57")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IMSSMultipleDataReader
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetNextReader([MarshalAs(UnmanagedType.Interface)] out IMSSDataReader ppDataReader);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetProperty([In] tagMSS_PROPERTY prop, [Out] IntPtr ppvValue);
}
