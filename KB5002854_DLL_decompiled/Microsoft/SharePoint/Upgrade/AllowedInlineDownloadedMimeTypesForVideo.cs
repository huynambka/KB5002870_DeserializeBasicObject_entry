using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class AllowedInlineDownloadedMimeTypesForVideo : SPWebApplicationAction
{
	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.AllowedInlineDownloadedMimeTypes.Contains("application/ogg"))
		{
			wssWebApplication.AllowedInlineDownloadedMimeTypes.Add("application/ogg");
		}
		if (!wssWebApplication.AllowedInlineDownloadedMimeTypes.Contains("video/mp4"))
		{
			wssWebApplication.AllowedInlineDownloadedMimeTypes.Add("video/mp4");
		}
		if (!wssWebApplication.AllowedInlineDownloadedMimeTypes.Contains("video/webm"))
		{
			wssWebApplication.AllowedInlineDownloadedMimeTypes.Add("video/webm");
		}
	}
}
