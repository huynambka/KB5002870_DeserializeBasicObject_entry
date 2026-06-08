using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032ED RID: 13037
	[TargetSchemaVersion("16.0.7.4")]
	internal class AddPreConditionToAMSIGlobalModule : SPServerAction
	{
		// Token: 0x17009E86 RID: 40582
		// (get) Token: 0x0601EAF1 RID: 125681 RVA: 0x00A8B3AC File Offset: 0x00A895AC
		public override string Description
		{
			get
			{
				return "Add pre-condition to AMSI to each server.";
			}
		}

		// Token: 0x0601EAF2 RID: 125682 RVA: 0x00A8B3B3 File Offset: 0x00A895B3
		public override void Upgrade()
		{
			AntimalwareScanFeatureReceiver.ChangeGlobalConfiguration();
		}
	}
}
