namespace Microsoft.Office.Project.Server.Diagnostics;

internal delegate string PreProcessTraceHandler(ref uint tagID, ref string categoryID, ref ULSTraceLevel level, ref string output);
