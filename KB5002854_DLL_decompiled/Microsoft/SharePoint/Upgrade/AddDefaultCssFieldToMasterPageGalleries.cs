using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.23.0")]
internal class AddDefaultCssFieldToMasterPageGalleries : SPWebWssAction
{
	public override string Description => "Add CustomCssFile field to masterpage galleries in all webs.";

	public override void Upgrade()
	{
		try
		{
			base.Log.InfoTag(2458656u, "Adding DefaultCssFile field to the _catalogs/masterpage gallery in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
			SPList sPList = null;
			try
			{
				sPList = Web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			}
			catch (FileNotFoundException)
			{
				sPList = null;
				base.Log.InfoTag(2458657u, "Skipping DefaultCssFile file upgrade work for {0}\r\nSite Url: {1} which does not have a masterpage library at _catalogs/masterpage.", Web.Name, Web.Url);
			}
			if (sPList != null)
			{
				base.Log.InfoTag(2458658u, "Getting the masterpage gallery field collection.  This should cause the new field DefaultCssFile to get added");
				_ = sPList.Fields;
				base.Log.InfoTag(2458659u, "Setting DefaultCssFile to 'corev15app.css' for seattle.master in _catalogs/masterpage gallery in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
				SPFile file = Web.GetFile("_catalogs/masterpage/seattle.master");
				if (file.Exists)
				{
					file.Item["DefaultCssFile"] = "corev15app.css";
					file.Item.SystemUpdate();
				}
				else
				{
					base.Log.InfoTag(2458688u, "Unable to find seattle.master");
				}
				base.Log.InfoTag(2458689u, "Setting DefaultCssFile to 'osloapp.css' for oslo.master in _catalogs/masterpage gallery in site: {0}\r\nSite Url: {1}", Web.Name, Web.Url);
				SPFile file2 = Web.GetFile("_catalogs/masterpage/oslo.master");
				if (file2.Exists)
				{
					file2.Item["DefaultCssFile"] = "osloapp.css";
					file2.Item.SystemUpdate();
				}
				else
				{
					base.Log.InfoTag(2458690u, "Unable to find oslo.master");
				}
			}
		}
		catch (Exception ex2)
		{
			base.Log.ErrorTag(2458691u, "Error when attempting to add DefaultCssFile and set values in _catalogs/masterpage in  site: {0}\r\nSite Url: {1}\r\nErrorMessage: {2}", Web.Name, Web.Url, ex2.Message);
		}
	}
}
