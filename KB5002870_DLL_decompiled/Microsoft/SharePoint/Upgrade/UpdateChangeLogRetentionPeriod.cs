using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.4.0")]
internal class UpdateChangeLogRetentionPeriod : SPWebApplicationAction
{
	public override string Description => "Update the change log retention period from 120 days to 60 days";

	public override void Upgrade()
	{
		SPWebApplication wssWebApplication = base.WssWebApplication;
		if (wssWebApplication.ChangeLogRetentionPeriod.Days == 120)
		{
			wssWebApplication.ChangeLogRetentionPeriod = new TimeSpan(60, 0, 0, 0);
			wssWebApplication.Update();
		}
	}
}
