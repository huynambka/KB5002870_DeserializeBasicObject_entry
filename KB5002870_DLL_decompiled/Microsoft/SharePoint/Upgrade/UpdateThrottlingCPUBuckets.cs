using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.39.0")]
internal class UpdateThrottlingCPUBuckets : SPWebApplicationAction
{
	public override string Description => "Update CPU Throttling Buckets";

	public override void Upgrade()
	{
		DoUpgrade(base.WssWebApplication);
	}

	public static void DoUpgrade(SPWebApplication wa)
	{
	}
}
