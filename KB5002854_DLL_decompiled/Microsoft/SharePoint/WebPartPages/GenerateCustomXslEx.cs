using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

internal delegate DeltaCompilationResult GenerateCustomXslEx(STransform baseXslt, string webUrl, string Xsl, string baseViewID, string templateType, string viewStyleID);
