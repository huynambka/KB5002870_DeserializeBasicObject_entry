using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200329E RID: 12958
	[TargetSchemaVersion("16.0.17.0")]
	internal class EnableIdentityColumnMaintenanceJob : SPWebApplicationAction
	{
		// Token: 0x17009E2F RID: 40495
		// (get) Token: 0x0601EA06 RID: 125446 RVA: 0x00A88DE2 File Offset: 0x00A86FE2
		public override string Description
		{
			get
			{
				return "Enable SPIdentityColumnMaintenanceJobDefinition timer job.";
			}
		}

		// Token: 0x0601EA07 RID: 125447 RVA: 0x00A88DEC File Offset: 0x00A86FEC
		public override void Upgrade()
		{
			SPIdentityColumnMaintenanceJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPIdentityColumnMaintenanceJobDefinition>("job-identity-column-maintenance");
			if (value == null)
			{
				new SPIdentityColumnMaintenanceJobDefinition("job-identity-column-maintenance", base.WssWebApplication)
				{
					Schedule = SPSchedule.FromString("weekly at sat 05:00:00")
				}.Update();
			}
		}
	}
}
