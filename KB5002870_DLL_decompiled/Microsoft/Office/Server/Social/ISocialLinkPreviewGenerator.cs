using System;

namespace Microsoft.Office.Server.Social;

internal interface ISocialLinkPreviewGenerator
{
	bool CanHandleUrl(Uri url);

	SPSocialAttachment TryGeneratePreview(Uri url, out bool tryOtherPreviewers);
}
