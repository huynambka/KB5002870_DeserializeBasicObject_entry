using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032EB RID: 13035
	[TargetSchemaVersion("16.0.7.2")]
	internal class UpdateAMSIGlobalModule : SPServerAction
	{
		// Token: 0x17009E84 RID: 40580
		// (get) Token: 0x0601EAE9 RID: 125673 RVA: 0x00A8B0B0 File Offset: 0x00A892B0
		public override string Description
		{
			get
			{
				return "Add AMSI to each server as global module.";
			}
		}

		// Token: 0x0601EAEA RID: 125674 RVA: 0x00A8B0B7 File Offset: 0x00A892B7
		public override void Upgrade()
		{
			AntimalwareScanFeatureReceiver.EnsureGlobalConfiguration();
		}
	}
}
