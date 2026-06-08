using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200326C RID: 12908
	[TargetSchemaVersion("16.0.9.0")]
	internal class AlertTemplatesUpdate : SPWebServiceAction
	{
		// Token: 0x17009E02 RID: 40450
		// (get) Token: 0x0601E973 RID: 125299 RVA: 0x00A879BA File Offset: 0x00A85BBA
		public override string Description
		{
			get
			{
				return "Update Alert Templates.";
			}
		}

		// Token: 0x0601E974 RID: 125300 RVA: 0x00A879C4 File Offset: 0x00A85BC4
		public override void Upgrade()
		{
			SPAlertTemplateCollection spalertTemplateCollection = new SPAlertTemplateCollection(base.WebService);
			spalertTemplateCollection.InitAlertTemplatesFromFile(null);
			base.WebService.Update();
		}
	}
}
