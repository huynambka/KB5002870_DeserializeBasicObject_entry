namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.30.0")]
internal class RemoveOldNamedMasterpages : SPWebWssAction
{
	public override string Description => "Upgrade action that deletes old master pages (v15, belltown, overlay).";

	public override void Upgrade()
	{
		bool eventFiringDisabled = SPEventManager.EventFiringDisabled;
		try
		{
			SPEventManager.EventFiringDisabled = true;
			SPList catalog = Web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog == null)
			{
				base.Log.WarningTag(2466696u, "Could not find master page gallery in web. Old master pages will not be deleted.");
				return;
			}
			base.Log.InfoTag(2458711u, "Attempting to delete v15.master");
			SPUtility.RemoveFileFromMasterPageGallery(Web, catalog, "v15.master", null, keepFileIfCustomized: true, throwOnFailure: false);
			base.Log.InfoTag(2458712u, "Attempting to delete v15.preview");
			SPUtility.RemoveFileFromMasterPageGallery(Web, catalog, "v15.preview", null, keepFileIfCustomized: true, throwOnFailure: false);
			base.Log.InfoTag(2458713u, "Attempting to delete belltown.master");
			SPUtility.RemoveFileFromMasterPageGallery(Web, catalog, "belltown.master", null, keepFileIfCustomized: true, throwOnFailure: false);
			base.Log.InfoTag(2458714u, "Attempting to delete belltown.preview");
			SPUtility.RemoveFileFromMasterPageGallery(Web, catalog, "belltown.preview", null, keepFileIfCustomized: true, throwOnFailure: false);
			base.Log.InfoTag(2458715u, "Attempting to delete overlay.master");
			SPUtility.RemoveFileFromMasterPageGallery(Web, catalog, "overlay.master", null, keepFileIfCustomized: true, throwOnFailure: false);
			base.Log.InfoTag(2458716u, "Attempting to delete overlay.preview");
			SPUtility.RemoveFileFromMasterPageGallery(Web, catalog, "overlay.preview", null, keepFileIfCustomized: true, throwOnFailure: false);
		}
		finally
		{
			SPEventManager.EventFiringDisabled = eventFiringDisabled;
		}
	}
}
