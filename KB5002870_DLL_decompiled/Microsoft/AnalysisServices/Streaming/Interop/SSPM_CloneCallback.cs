using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming.Interop;

public delegate void SSPM_CloneCallback(IntPtr pThis, [MarshalAs(UnmanagedType.BStr)] string bstrServer, [MarshalAs(UnmanagedType.BStr)] string bstrSourceCatalog, [MarshalAs(UnmanagedType.BStr)] string bstrTargetCatalog);
