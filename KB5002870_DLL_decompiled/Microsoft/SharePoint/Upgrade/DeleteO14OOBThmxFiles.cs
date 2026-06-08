using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.32.0")]
internal class DeleteO14OOBThmxFiles : SPSiteWssAction
{
	private static readonly string[] OOBThmxFilenames = new string[20]
	{
		"Azure.thmx", "Berry.thmx", "Bittersweet.thmx", "Cay.thmx", "Classic.thmx", "Construct.thmx", "Convention.thmx", "Felt.thmx", "Graham.thmx", "Grapello.thmx",
		"Laminate.thmx", "Mission.thmx", "Modern Rose.thmx", "Municipal.thmx", "Pinnate.thmx", "Ricasso.thmx", "Summer.thmx", "Vantage.thmx", "Viewpoint.thmx", "Yoshi.thmx"
	};

	public override string Description => "Delete O14 OOB theme files (.thmx) if they haven't been customized";

	public override void Upgrade()
	{
		SPList catalog = base.Site.GetCatalog(SPListTemplateType.ThemeCatalog);
		if (catalog == null)
		{
			base.Log.WarningTag(2466702u, "Could not file a theme gallery on this site collection so there can't be any OOB thmx files to delete.");
			return;
		}
		SPWeb rootWeb = base.Site.RootWeb;
		string rootFolderUrl = catalog.RootFolderUrl;
		string[] oOBThmxFilenames = OOBThmxFilenames;
		foreach (string text in oOBThmxFilenames)
		{
			string text2 = SPUrlUtility.CombineUrl(rootFolderUrl, text);
			SPFile file = rootWeb.GetFile(text2);
			if (file == null || !file.Exists)
			{
				base.Log.InfoTag(2466703u, "Cannot find OOB thmx file {0} so there is no need to delete it.", text);
			}
			else if (file.CheckOutType != SPFile.SPCheckOutType.None)
			{
				base.Log.WarningTag(2651166u, "The thmx file with server-relative URL {0} is checked out for editing, so it is not being deleted. However, please note that it cannot be reverted (reghosted) anymore.", text2);
			}
			else if (file.CustomizedPageStatus != SPCustomizedPageStatus.Customized)
			{
				base.Log.InfoTag(2466704u, "The thmx file with server-relative URL {0} is not customized. Deleting it.", text2);
				file.Delete();
			}
			else
			{
				base.Log.WarningTag(2466705u, "The thmx file with server-relative URL {0} is customized, so it is not being deleted. However, please note that it cannot be reverted (reghosted) anymore.", text2);
			}
		}
	}
}
