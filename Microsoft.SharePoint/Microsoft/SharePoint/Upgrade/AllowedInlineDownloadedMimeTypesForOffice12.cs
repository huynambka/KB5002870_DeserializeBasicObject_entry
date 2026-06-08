using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200328B RID: 12939
	[TargetSchemaVersion("15.0.8.0")]
	internal class AllowedInlineDownloadedMimeTypesForOffice12 : SPWebApplicationAction
	{
		// Token: 0x0601E9CE RID: 125390 RVA: 0x00A886F0 File Offset: 0x00A868F0
		public override void Upgrade()
		{
			SPWebApplication wssWebApplication = base.WssWebApplication;
			foreach (string text in new string[]
			{
				"application/vnd.ms-excel.addin.macroEnabled.12", "application/vnd.ms-excel.sheet.binary.macroEnabled.12", "application/vnd.ms-excel.sheet.macroEnabled.12", "application/vnd.ms-excel.template.macroEnabled.12", "application/vnd.ms-powerpoint.addin.macroEnabled.12", "application/vnd.ms-powerpoint.presentation.macroEnabled.12", "application/vnd.ms-powerpoint.slideshow.macroEnabled.12", "application/vnd.openxmlformats-officedocument.presentationml.presentation", "application/vnd.openxmlformats-officedocument.presentationml.slideshow", "application/vnd.openxmlformats-officedocument.presentationml.template",
				"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.openxmlformats-officedocument.spreadsheetml.template", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/vnd.openxmlformats-officedocument.wordprocessingml.template", "application/vnd.ms-outlook", "application/x-shockwave-flash"
			})
			{
				if (!wssWebApplication.AllowedInlineDownloadedMimeTypes.Contains(text))
				{
					wssWebApplication.AllowedInlineDownloadedMimeTypes.Add(text);
				}
			}
		}
	}
}
