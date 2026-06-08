using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003248 RID: 12872
	[TargetSchemaVersion("15.0.32.0")]
	internal class DeleteO14OOBThmxFiles : SPSiteWssAction
	{
		// Token: 0x17009DD3 RID: 40403
		// (get) Token: 0x0601E8F2 RID: 125170 RVA: 0x00A85FDA File Offset: 0x00A841DA
		public override string Description
		{
			get
			{
				return "Delete O14 OOB theme files (.thmx) if they haven't been customized";
			}
		}

		// Token: 0x0601E8F3 RID: 125171 RVA: 0x00A85FE4 File Offset: 0x00A841E4
		public override void Upgrade()
		{
			SPList catalog = base.Site.GetCatalog(SPListTemplateType.ThemeCatalog);
			if (catalog == null)
			{
				base.Log.WarningTag(2466702U, "Could not file a theme gallery on this site collection so there can't be any OOB thmx files to delete.");
				return;
			}
			SPWeb rootWeb = base.Site.RootWeb;
			string rootFolderUrl = catalog.RootFolderUrl;
			foreach (string text in DeleteO14OOBThmxFiles.OOBThmxFilenames)
			{
				string text2 = SPUrlUtility.CombineUrl(rootFolderUrl, text);
				SPFile file = rootWeb.GetFile(text2);
				if (file == null || !file.Exists)
				{
					base.Log.InfoTag(2466703U, "Cannot find OOB thmx file {0} so there is no need to delete it.", new object[] { text });
				}
				else if (file.CheckOutType != SPFile.SPCheckOutType.None)
				{
					base.Log.WarningTag(2651166U, "The thmx file with server-relative URL {0} is checked out for editing, so it is not being deleted. However, please note that it cannot be reverted (reghosted) anymore.", new object[] { text2 });
				}
				else if (file.CustomizedPageStatus != SPCustomizedPageStatus.Customized)
				{
					base.Log.InfoTag(2466704U, "The thmx file with server-relative URL {0} is not customized. Deleting it.", new object[] { text2 });
					file.Delete();
				}
				else
				{
					base.Log.WarningTag(2466705U, "The thmx file with server-relative URL {0} is customized, so it is not being deleted. However, please note that it cannot be reverted (reghosted) anymore.", new object[] { text2 });
				}
			}
		}

		// Token: 0x04019379 RID: 103289
		private static readonly string[] OOBThmxFilenames = new string[]
		{
			"Azure.thmx", "Berry.thmx", "Bittersweet.thmx", "Cay.thmx", "Classic.thmx", "Construct.thmx", "Convention.thmx", "Felt.thmx", "Graham.thmx", "Grapello.thmx",
			"Laminate.thmx", "Mission.thmx", "Modern Rose.thmx", "Municipal.thmx", "Pinnate.thmx", "Ricasso.thmx", "Summer.thmx", "Vantage.thmx", "Viewpoint.thmx", "Yoshi.thmx"
		};
	}
}
