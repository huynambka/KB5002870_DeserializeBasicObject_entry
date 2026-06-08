using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("3.2.1.0")]
internal class BlockCntHpjFileType : SPWebApplicationAction
{
	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (!wssWebApplication.BlockedFileExtensions.Contains("cnt"))
		{
			wssWebApplication.BlockedFileExtensions.Add("cnt");
		}
		if (!wssWebApplication.BlockedFileExtensions.Contains("hpj"))
		{
			wssWebApplication.BlockedFileExtensions.Add("hpj");
		}
	}
}
