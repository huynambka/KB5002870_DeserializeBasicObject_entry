using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IPhraseSink
{
	void PutSmallPhrase(IntPtr nounBuffer, [MarshalAs(UnmanagedType.U4)] int nounLength, IntPtr modifierBuffer, [MarshalAs(UnmanagedType.U4)] int modifierLength, [MarshalAs(UnmanagedType.U4)] int attachmentType);

	void PutPhrase(IntPtr phraseBuffer, [MarshalAs(UnmanagedType.U4)] int phraseLength);
}
