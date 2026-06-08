namespace Microsoft.SharePoint.Diagnostics;

internal delegate void SendTraceHandler(ref uint tagID, ref ULSCatBase categoryID, ref ULSTraceLevel level, ref string output);
