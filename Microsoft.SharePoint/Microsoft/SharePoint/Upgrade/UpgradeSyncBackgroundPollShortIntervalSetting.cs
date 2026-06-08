using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003294 RID: 12948
	[TargetSchemaVersion("16.0.7.0")]
	internal class UpgradeSyncBackgroundPollShortIntervalSetting : SPWebApplicationAction
	{
		// Token: 0x17009E25 RID: 40485
		// (get) Token: 0x0601E9E8 RID: 125416 RVA: 0x00A88B10 File Offset: 0x00A86D10
		public override string Description
		{
			get
			{
				return "Sets BackgroundPollShortIntervalStart and BackgroundPollShortIntervalEnd to around 5 minutes.";
			}
		}

		// Token: 0x0601E9E9 RID: 125417 RVA: 0x00A88B17 File Offset: 0x00A86D17
		public override void Upgrade()
		{
		}
	}
}
