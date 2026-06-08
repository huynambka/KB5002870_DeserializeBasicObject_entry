using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming.Interop;

public delegate void SSPM_LoadCallback(IntPtr pThis, [MarshalAs(UnmanagedType.BStr)] string bstrServer, [MarshalAs(UnmanagedType.BStr)] string bstrCatalog, [MarshalAs(UnmanagedType.VariantBool)] bool fIsReadWrite);
