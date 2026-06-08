using System;
using System.IO;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003310 RID: 13072
	[TargetSchemaVersion("15.0.23.0")]
	internal class AddDefaultCssFieldToMasterPageGalleries : SPWebWssAction
	{
		// Token: 0x17009EAC RID: 40620
		// (get) Token: 0x0601EB51 RID: 125777 RVA: 0x00A8C1F3 File Offset: 0x00A8A3F3
		public override string Description
		{
			get
			{
				return "Add CustomCssFile field to masterpage galleries in all webs.";
			}
		}

		// Token: 0x0601EB52 RID: 125778 RVA: 0x00A8C1FC File Offset: 0x00A8A3FC
		public override void Upgrade()
		{
			try
			{
				base.Log.InfoTag(2458656U, "Adding DefaultCssFile field to the _catalogs/masterpage gallery in site: {0}\r\nSite Url: {1}", new object[]
				{
					this.Web.Name,
					this.Web.Url
				});
				SPList splist = null;
				try
				{
					splist = this.Web.GetCatalog(SPListTemplateType.MasterPageCatalog);
				}
				catch (FileNotFoundException)
				{
					splist = null;
					base.Log.InfoTag(2458657U, "Skipping DefaultCssFile file upgrade work for {0}\r\nSite Url: {1} which does not have a masterpage library at _catalogs/masterpage.", new object[]
					{
						this.Web.Name,
						this.Web.Url
					});
				}
				if (splist != null)
				{
					base.Log.InfoTag(2458658U, "Getting the masterpage gallery field collection.  This should cause the new field DefaultCssFile to get added");
					SPFieldCollection fields = splist.Fields;
					base.Log.InfoTag(2458659U, "Setting DefaultCssFile to 'corev15app.css' for seattle.master in _catalogs/masterpage gallery in site: {0}\r\nSite Url: {1}", new object[]
					{
						this.Web.Name,
						this.Web.Url
					});
					SPFile file = this.Web.GetFile("_catalogs/masterpage/seattle.master");
					if (file.Exists)
					{
						file.Item["DefaultCssFile"] = "corev15app.css";
						file.Item.SystemUpdate();
					}
					else
					{
						base.Log.InfoTag(2458688U, "Unable to find seattle.master");
					}
					base.Log.InfoTag(2458689U, "Setting DefaultCssFile to 'osloapp.css' for oslo.master in _catalogs/masterpage gallery in site: {0}\r\nSite Url: {1}", new object[]
					{
						this.Web.Name,
						this.Web.Url
					});
					SPFile file2 = this.Web.GetFile("_catalogs/masterpage/oslo.master");
					if (file2.Exists)
					{
						file2.Item["DefaultCssFile"] = "osloapp.css";
						file2.Item.SystemUpdate();
					}
					else
					{
						base.Log.InfoTag(2458690U, "Unable to find oslo.master");
					}
				}
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(2458691U, "Error when attempting to add DefaultCssFile and set values in _catalogs/masterpage in  site: {0}\r\nSite Url: {1}\r\nErrorMessage: {2}", new object[]
				{
					this.Web.Name,
					this.Web.Url,
					ex.Message
				});
			}
		}
	}
}
