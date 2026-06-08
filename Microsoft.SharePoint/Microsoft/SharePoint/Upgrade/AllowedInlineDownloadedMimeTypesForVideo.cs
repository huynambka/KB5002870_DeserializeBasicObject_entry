using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003285 RID: 12933
	[TargetSchemaVersion("15.0.1.0")]
	internal class AllowedInlineDownloadedMimeTypesForVideo : SPWebApplicationAction
	{
		// Token: 0x0601E9BD RID: 125373 RVA: 0x00A88544 File Offset: 0x00A86744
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
}
