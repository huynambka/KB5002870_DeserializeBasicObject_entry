using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001082 RID: 4226
	internal enum SPClientSideFrameworkExceptionType
	{
		// Token: 0x040061F0 RID: 25072
		ClassicPageAppManifestNotFound = 2001,
		// Token: 0x040061F1 RID: 25073
		ClassicPageCSWPManifestNotFound,
		// Token: 0x040061F2 RID: 25074
		ClassicPageRenderError,
		// Token: 0x040061F3 RID: 25075
		ClassicPageWebPartManifestNotFound,
		// Token: 0x040061F4 RID: 25076
		ClassicPageWebPartManifestParsingFailed,
		// Token: 0x040061F5 RID: 25077
		ClassicPageWebPartComponentDisabled,
		// Token: 0x040061F6 RID: 25078
		ClassicPageWebPartNoScriptEnabled,
		// Token: 0x040061F7 RID: 25079
		ClassicPageWebPartFeatureNotEnabled,
		// Token: 0x040061F8 RID: 25080
		ClassicPageWebPartUnknownError = 2099
	}
}
