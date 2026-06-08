using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003280 RID: 12928
	[TargetSchemaVersion("4.0.12.0")]
	internal class RemoveSPUsageSettings : SPWebApplicationAction
	{
		// Token: 0x17009E14 RID: 40468
		// (get) Token: 0x0601E9AF RID: 125359 RVA: 0x00A882FC File Offset: 0x00A864FC
		public override string Description
		{
			get
			{
				return "Removes all legacy usage objects/settings from previous version.";
			}
		}

		// Token: 0x0601E9B0 RID: 125360 RVA: 0x00A88304 File Offset: 0x00A86504
		public override void Upgrade()
		{
			base.Log.InfoTag(2458722U, "Getting SPWebApplication object.");
			SPWebApplication wssWebApplication = base.WssWebApplication;
			if (null == wssWebApplication)
			{
				throw new SPUpgradeException("Can't ensure removal of usage settings because this.WssWebApplication is null.");
			}
			base.Log.InfoTag(2458723U, "Getting usage analysis job definition...");
			SPUsageAnalysisJobDefinition value = wssWebApplication.JobDefinitions.GetValue<SPUsageAnalysisJobDefinition>("job-usage-analysis");
			if (value != null)
			{
				base.Log.InfoTag(2458752U, "Deleting usage analysis job definition...");
				value.Delete();
				base.Log.InfoTag(2458753U, "Deleted usage analysis job definition successfully.");
				return;
			}
			base.Log.InfoTag(2458754U, "Current web application doesn't have usage an analysis job definition.");
		}
	}
}
