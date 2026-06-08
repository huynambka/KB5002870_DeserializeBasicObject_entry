using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
[ComImport]
[Guid("7397F3D9-582A-4b33-8EB5-57DCE2F4BB38")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWordBreaker2
{
	void Init([MarshalAs(UnmanagedType.Bool)] bool query, [MarshalAs(UnmanagedType.U4)] uint maxTokenSize, [MarshalAs(UnmanagedType.U4)] uint typeOutputMask, [MarshalAs(UnmanagedType.Bool)] out bool license);

	void BreakText([MarshalAs(UnmanagedType.Struct)] ref TextSource textSource, [MarshalAs(UnmanagedType.Interface)] IWordSink2 wordSink, [MarshalAs(UnmanagedType.Interface)] IPhraseSink phraseSink);

	void GetLicenseToUse([MarshalAs(UnmanagedType.LPWStr)] out string license);
}
