using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class FixMaxFileSize : SPWebApplicationAction
{
	public override string Description => "Set the maximum file size value if not at allowed max/min.";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		wssWebApplication.MaximumFileSize = Math.Min(2047, wssWebApplication.MaximumFileSize);
		wssWebApplication.MaximumFileSize = Math.Max(0, wssWebApplication.MaximumFileSize);
		wssWebApplication.Update();
	}
}
