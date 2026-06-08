using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.8.0")]
internal class AllowedInlineDownloadedMimeTypesForOffice12 : SPWebApplicationAction
{
	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		string[] array = new string[16]
		{
			"application/vnd.ms-excel.addin.macroEnabled.12", "application/vnd.ms-excel.sheet.binary.macroEnabled.12", "application/vnd.ms-excel.sheet.macroEnabled.12", "application/vnd.ms-excel.template.macroEnabled.12", "application/vnd.ms-powerpoint.addin.macroEnabled.12", "application/vnd.ms-powerpoint.presentation.macroEnabled.12", "application/vnd.ms-powerpoint.slideshow.macroEnabled.12", "application/vnd.openxmlformats-officedocument.presentationml.presentation", "application/vnd.openxmlformats-officedocument.presentationml.slideshow", "application/vnd.openxmlformats-officedocument.presentationml.template",
			"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/vnd.openxmlformats-officedocument.spreadsheetml.template", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/vnd.openxmlformats-officedocument.wordprocessingml.template", "application/vnd.ms-outlook", "application/x-shockwave-flash"
		};
		foreach (string item in array)
		{
			if (!wssWebApplication.AllowedInlineDownloadedMimeTypes.Contains(item))
			{
				wssWebApplication.AllowedInlineDownloadedMimeTypes.Add(item);
			}
		}
	}
}
