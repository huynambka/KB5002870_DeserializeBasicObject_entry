namespace Microsoft.Office.Server.Diagnostics;

internal delegate string PreProcessTraceHandler(ref uint tagID, ref string categoryID, ref ULSTraceLevel level, ref string output);
