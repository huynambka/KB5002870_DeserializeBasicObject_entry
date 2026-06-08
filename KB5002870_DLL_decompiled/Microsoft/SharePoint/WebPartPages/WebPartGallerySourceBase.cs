using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class WebPartGallerySourceBase : WebPartGallerySource
{
	private readonly Page page;

	private WebPartGalleryItem[] items;

	public override string Id => GetType().FullName;

	public override bool InvalidateAfterAdd => false;

	protected Page Page => page;

	protected WebPartGallerySourceBase(Page page)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		this.page = page;
	}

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
		System.Web.UI.WebControls.WebParts.WebPart webPart = ((WebPartGalleryItemBase)item).Instantiate();
		if (!item.IsSafeAgainstScript)
		{
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
			SPWebPartManager sPWebPartManager = currentWebPartManager as SPWebPartManager;
			if (!SPWebPartManager.CanUserScript(SPContext.Current.Web))
			{
				sPWebPartManager.SafeForScriptingManager.ProcessAllowContributorScriptPropertiesRollback(webPart);
			}
		}
		if (!string.IsNullOrEmpty(wpid))
		{
			webPart.ID = wpid;
		}
		AddItemToPage(zone, zoneIndex, webPart);
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				if (webPart is XsltListViewWebPart { ListViewXmlDom: not null, SPList: not null } xsltListViewWebPart && xsltListViewWebPart.WebId == xsltListViewWebPart.Web.ID && !string.IsNullOrEmpty(xsltListViewWebPart.ViewGuid))
				{
					xsltListViewWebPart.SPList.LightweightViews.SetViewsStateAsDirty();
					xsltListViewWebPart.SPList.LightweightViews.EnsureViewSchema(fullBlownSchema: true, bNeedInitallViews: true);
					SPView sPView = xsltListViewWebPart.SPList.LightweightViews.TryGetById(new Guid(xsltListViewWebPart.ViewGuid));
					if (sPView != null)
					{
						sPView.ListViewXml = xsltListViewWebPart.ListViewXmlDom.InnerXml;
						sPView.SetToolbarType("Freeform");
						sPView.Update();
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		if (InvalidateAfterAdd)
		{
			InvalidateItemCache();
		}
	}

	public override WebPartGalleryItem[] GetItems()
	{
		if (items == null)
		{
			items = GetItemsCore();
		}
		return items;
	}

	protected virtual void AddItemToPage(WebPartZoneBase zone, int zoneIndex, System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
		if (currentWebPartManager is SPWebPartManager sPWebPartManager)
		{
			sPWebPartManager.AddWebPartInternal(new SPSupersetWebPart(webPart, zone.ID, zoneIndex));
		}
		else
		{
			currentWebPartManager.AddWebPart(webPart, zone, zoneIndex);
		}
	}

	protected abstract WebPartGalleryItemBase[] GetItemsCore();

	private void InvalidateItemCache()
	{
		items = null;
	}
}
