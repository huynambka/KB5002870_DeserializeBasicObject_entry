using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartRenderInDesignerResponse : SPUserCodeWebPartWrapperContextResponse
{
	internal string _htmlContent;
}
