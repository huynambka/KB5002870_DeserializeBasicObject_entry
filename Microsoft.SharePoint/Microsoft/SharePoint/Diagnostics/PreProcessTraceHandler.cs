using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BE0 RID: 11232
	// (Invoke) Token: 0x0601B23C RID: 111164
	internal delegate string PreProcessTraceHandler(ref uint tagID, ref string categoryID, ref ULSTraceLevel level, ref string output);
}
