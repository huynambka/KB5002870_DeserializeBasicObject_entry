using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.7.0")]
internal class SetNewMaxFileSize : SPWebApplicationAction
{
	public override string Description => "Set the new maximum file size value.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		wssWebApplication.MaximumFileSize = Math.Max(10240, wssWebApplication.MaximumFileSize);
		wssWebApplication.Update();
	}
}
