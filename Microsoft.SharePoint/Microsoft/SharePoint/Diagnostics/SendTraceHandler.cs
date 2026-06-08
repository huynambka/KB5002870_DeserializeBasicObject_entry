using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BE2 RID: 11234
	// (Invoke) Token: 0x0601B244 RID: 111172
	internal delegate void SendTraceHandler(ref uint tagID, ref ULSCatBase categoryID, ref ULSTraceLevel level, ref string output);
}
