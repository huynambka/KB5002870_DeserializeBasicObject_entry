using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003270 RID: 12912
	[TargetSchemaVersion("16.0.23.0")]
	internal class AlertTemplatesUpdateNewTemplateBugFixes : SPWebServiceAction
	{
		// Token: 0x17009E06 RID: 40454
		// (get) Token: 0x0601E97F RID: 125311 RVA: 0x00A87BAF File Offset: 0x00A85DAF
		public override string Description
		{
			get
			{
				return "Update Alert Templates.";
			}
		}

		// Token: 0x0601E980 RID: 125312 RVA: 0x00A87BB8 File Offset: 0x00A85DB8
		public override void Upgrade()
		{
			SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection(base.WebService);
			spalertTemplateCollection.InitAlertTemplatesFromFile(null);
			base.WebService.Update();
		}
	}
}
