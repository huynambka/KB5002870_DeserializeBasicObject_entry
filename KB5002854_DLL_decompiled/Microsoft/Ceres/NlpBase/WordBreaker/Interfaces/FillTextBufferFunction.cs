using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
[return: MarshalAs(UnmanagedType.U4)]
public delegate uint FillTextBufferFunction([MarshalAs(UnmanagedType.Struct)] ref TextSource textSource);
