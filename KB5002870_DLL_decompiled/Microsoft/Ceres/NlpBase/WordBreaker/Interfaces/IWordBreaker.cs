using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
[ComImport]
[Guid("D53552C8-77E3-101A-B552-08002B33B0E6")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWordBreaker
{
	void Init([MarshalAs(UnmanagedType.Bool)] bool query, [MarshalAs(UnmanagedType.U4)] uint maxTokenSize, [MarshalAs(UnmanagedType.Bool)] out bool license);

	void BreakText([MarshalAs(UnmanagedType.Struct)] ref TextSource textSource, [MarshalAs(UnmanagedType.Interface)] IWordSink wordSink, [MarshalAs(UnmanagedType.Interface)] IPhraseSink phraseSink);

	void GetLicenseToUse([MarshalAs(UnmanagedType.LPWStr)] out string license);
}
