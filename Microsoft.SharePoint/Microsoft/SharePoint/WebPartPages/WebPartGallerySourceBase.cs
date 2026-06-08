using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E8F RID: 11919
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class WebPartGallerySourceBase : WebPartGallerySource
	{
		// Token: 0x0601CD45 RID: 118085 RVA: 0x009D6F69 File Offset: 0x009D5169
		protected WebPartGallerySourceBase(Page page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			this.page = page;
		}

		// Token: 0x1700958C RID: 38284
		// (get) Token: 0x0601CD46 RID: 118086 RVA: 0x009D6F86 File Offset: 0x009D5186
		public override string Id
		{
			get
			{
				return base.GetType().FullName;
			}
		}

		// Token: 0x1700958D RID: 38285
		// (get) Token: 0x0601CD47 RID: 118087 RVA: 0x009D6F93 File Offset: 0x009D5193
		public override bool InvalidateAfterAdd
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601CD48 RID: 118088 RVA: 0x009D6F98 File Offset: 0x009D5198
		public override void AddItemToPage(WebPartZoneBase zone, int zoneIndex, WebPartGalleryItem item, string wpid)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			WebPart webPart = ((WebPartGalleryItemBase)item).Instantiate();
			if (!item.IsSafeAgainstScript)
			{
				WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
				SPWebPartManager spwebPartManager = currentWebPartManager as SPWebPartManager;
				if (!SPWebPartManager.CanUserScript(SPContext.Current.Web))
				{
					spwebPartManager.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
				}
			}
			if (!string.IsNullOrEmpty(wpid))
			{
				webPart.ID = wpid;
			}
			this.AddItemToPage(zone, zoneIndex, webPart);
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
					if (xsltListViewWebPart != null && xsltListViewWebPart.ListViewXmlDom != null && xsltListViewWebPart.SPList != null && xsltListViewWebPart.WebId == xsltListViewWebPart.Web.ID && !string.IsNullOrEmpty(xsltListViewWebPart.ViewGuid))
					{
						xsltListViewWebPart.SPList.LightweightViews.SetViewsStateAsDirty();
						xsltListViewWebPart.SPList.LightweightViews.EnsureViewSchema(true, true);
						SPView spview = xsltListViewWebPart.SPList.LightweightViews.TryGetById(new Guid(xsltListViewWebPart.ViewGuid));
						if (spview != null)
						{
							spview.ListViewXml = xsltListViewWebPart.ListViewXmlDom.InnerXml;
							spview.SetToolbarType("Freeform");
							spview.Update();
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if (this.InvalidateAfterAdd)
			{
				this.InvalidateItemCache();
			}
		}

		// Token: 0x0601CD49 RID: 118089 RVA: 0x009D7114 File Offset: 0x009D5314
		public override WebPartGalleryItem[] GetItems()
		{
			if (this.items == null)
			{
				this.items = this.GetItemsCore();
			}
			return this.items;
		}

		// Token: 0x1700958E RID: 38286
		// (get) Token: 0x0601CD4A RID: 118090 RVA: 0x009D7130 File Offset: 0x009D5330
		protected Page Page
		{
			get
			{
				return this.page;
			}
		}

		// Token: 0x0601CD4B RID: 118091 RVA: 0x009D7138 File Offset: 0x009D5338
		protected virtual void AddItemToPage(WebPartZoneBase zone, int zoneIndex, WebPart webPart)
		{
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
			SPWebPartManager spwebPartManager = currentWebPartManager as SPWebPartManager;
			if (spwebPartManager != null)
			{
				spwebPartManager.AddWebPartInternal(new SPSupersetWebPart(webPart, zone.ID, zoneIndex));
				return;
			}
			currentWebPartManager.AddWebPart(webPart, zone, zoneIndex);
		}

		// Token: 0x0601CD4C RID: 118092
		protected abstract WebPartGalleryItemBase[] GetItemsCore();

		// Token: 0x0601CD4D RID: 118093 RVA: 0x009D717A File Offset: 0x009D537A
		private void InvalidateItemCache()
		{
			this.items = null;
		}

		// Token: 0x04018030 RID: 98352
		private readonly Page page;

		// Token: 0x04018031 RID: 98353
		private WebPartGalleryItem[] items;
	}
}
