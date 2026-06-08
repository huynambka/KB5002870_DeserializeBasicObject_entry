using System;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D16 RID: 11542
	// (Invoke) Token: 0x0601BEF2 RID: 114418
	internal delegate byte[] GenerateCustomXsl(STransform baseXslt, string Xsl, string baseViewID, string templateType, string viewStyleID);
}
