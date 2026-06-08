using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

internal delegate byte[] GenerateCustomXsl(STransform baseXslt, string Xsl, string baseViewID, string templateType, string viewStyleID);
