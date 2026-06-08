using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200325C RID: 12892
	[TargetSchemaVersion("4.0.4.0")]
	internal class EnsureExternalApplicationSettings : SPWebServiceAction
	{
		// Token: 0x17009DF2 RID: 40434
		// (get) Token: 0x0601E943 RID: 125251 RVA: 0x00A87390 File Offset: 0x00A85590
		public override string Description
		{
			get
			{
				return "Ensure that ExternalApplicationSettings are created.";
			}
		}

		// Token: 0x0601E944 RID: 125252 RVA: 0x00A87397 File Offset: 0x00A85597
		public override void Upgrade()
		{
			base.WebService.EnsureExternalApplicationSettings();
			base.WebService.Update();
		}
	}
}
