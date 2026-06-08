using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003315 RID: 13077
	[TargetSchemaVersion("15.0.30.0")]
	internal class RemoveOldNamedMasterpages : SPWebWssAction
	{
		// Token: 0x17009EB1 RID: 40625
		// (get) Token: 0x0601EB62 RID: 125794 RVA: 0x00A8CA81 File Offset: 0x00A8AC81
		public override string Description
		{
			get
			{
				return "Upgrade action that deletes old master pages (v15, belltown, overlay).";
			}
		}

		// Token: 0x0601EB63 RID: 125795 RVA: 0x00A8CA88 File Offset: 0x00A8AC88
		public override void Upgrade()
		{
			bool eventFiringDisabled = SPEventManager.EventFiringDisabled;
			try
			{
				SPEventManager.EventFiringDisabled = true;
				SPList catalog = this.Web.GetCatalog(SPListTemplateType.MasterPageCatalog);
				if (catalog == null)
				{
					base.Log.WarningTag(2466696U, "Could not find master page gallery in web. Old master pages will not be deleted.");
				}
				else
				{
					base.Log.InfoTag(2458711U, "Attempting to delete v15.master");
					SPUtility.RemoveFileFromMasterPageGallery(this.Web, catalog, "v15.master", null, true, false);
					base.Log.InfoTag(2458712U, "Attempting to delete v15.preview");
					SPUtility.RemoveFileFromMasterPageGallery(this.Web, catalog, "v15.preview", null, true, false);
					base.Log.InfoTag(2458713U, "Attempting to delete belltown.master");
					SPUtility.RemoveFileFromMasterPageGallery(this.Web, catalog, "belltown.master", null, true, false);
					base.Log.InfoTag(2458714U, "Attempting to delete belltown.preview");
					SPUtility.RemoveFileFromMasterPageGallery(this.Web, catalog, "belltown.preview", null, true, false);
					base.Log.InfoTag(2458715U, "Attempting to delete overlay.master");
					SPUtility.RemoveFileFromMasterPageGallery(this.Web, catalog, "overlay.master", null, true, false);
					base.Log.InfoTag(2458716U, "Attempting to delete overlay.preview");
					SPUtility.RemoveFileFromMasterPageGallery(this.Web, catalog, "overlay.preview", null, true, false);
				}
			}
			finally
			{
				SPEventManager.EventFiringDisabled = eventFiringDisabled;
			}
		}
	}
}
