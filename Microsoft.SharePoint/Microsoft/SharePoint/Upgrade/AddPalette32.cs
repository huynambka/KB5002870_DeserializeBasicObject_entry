using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003246 RID: 12870
	[TargetSchemaVersion("15.0.30.0")]
	internal class AddPalette32 : SPSiteWssAction
	{
		// Token: 0x17009DD1 RID: 40401
		// (get) Token: 0x0601E8EC RID: 125164 RVA: 0x00A85DD8 File Offset: 0x00A83FD8
		public override string Description
		{
			get
			{
				return "Upgrade action that provisions palette032.spcolor.";
			}
		}

		// Token: 0x0601E8ED RID: 125165 RVA: 0x00A85DDF File Offset: 0x00A83FDF
		public override void Upgrade()
		{
			base.Log.InfoTag(2458572U, "Attempting to provision palette032.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "palette032.spcolor", "Lists\\Themes", "15", "palette032");
		}
	}
}
