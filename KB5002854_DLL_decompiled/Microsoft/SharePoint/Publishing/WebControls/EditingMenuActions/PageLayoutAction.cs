using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageLayoutAction : ConsoleAction
{
	[DataContract]
	internal class JsonPageLayout
	{
		[DataMember]
		internal string url;

		[DataMember]
		internal string title;

		[DataMember]
		internal string image;

		[DataMember]
		internal string section;
	}

	[DataContract]
	internal class JsonPageLayoutsInfo
	{
		[DataMember]
		internal string currentPageLayoutUrl;

		[DataMember]
		internal string changePageLayoutFn;

		[DataMember]
		internal string inputPageLayoutClientId;

		[DataMember]
		internal List<JsonPageLayout> layouts = new List<JsonPageLayout>();

		[DataMember]
		internal bool isPageDisconnectedFromPageLayout;
	}

	internal const string InputPageLayoutClientId = "newPageLayoutId";

	private const string ChangePageLayoutEvent = "ChangePageLayoutEvent";

	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingPageTrue | AuthoringStates.InEditModeTrue | AuthoringStates.IsCheckedOutToOtherUserFalse | AuthoringStates.InSharedView | AuthoringStates.SaveConflictExistsFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	internal JsonPageLayoutsInfo GetJsonPageLayoutsInfo()
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Web);
		if (publishingWeb == null)
		{
			return null;
		}
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedPage pageForCurrentItem = managerForContextSite.ObjectFactory.GetPageForCurrentItem();
		CachedPageLayoutInMasterPageGalleryCache[] availableCachedPageLayouts = publishingWeb.GetAvailableCachedPageLayouts();
		JsonPageLayoutsInfo jsonPageLayoutsInfo = new JsonPageLayoutsInfo();
		jsonPageLayoutsInfo.isPageDisconnectedFromPageLayout = pageForCurrentItem.IsDisconnected;
		jsonPageLayoutsInfo.currentPageLayoutUrl = pageForCurrentItem.PageLayoutUrl;
		jsonPageLayoutsInfo.inputPageLayoutClientId = "newPageLayoutId";
		jsonPageLayoutsInfo.changePageLayoutFn = Page.ClientScript.GetPostBackEventReference(this, "ChangePageLayoutEvent");
		string defaultPageLayoutPreviewImageUrl = CommonUtilities.GetDefaultPageLayoutPreviewImageUrl(SPContext.Current.Site);
		CachedPageLayoutInMasterPageGalleryCache[] array = availableCachedPageLayouts;
		foreach (CachedPageLayoutInMasterPageGalleryCache cachedPageLayoutInMasterPageGalleryCache in array)
		{
			string urlToDecode = ((!string.IsNullOrEmpty(cachedPageLayoutInMasterPageGalleryCache.PreviewImageUrl)) ? cachedPageLayoutInMasterPageGalleryCache.PreviewImageUrl : defaultPageLayoutPreviewImageUrl);
			JsonPageLayout jsonPageLayout = new JsonPageLayout();
			jsonPageLayout.url = cachedPageLayoutInMasterPageGalleryCache.Url;
			jsonPageLayout.title = cachedPageLayoutInMasterPageGalleryCache.Title;
			jsonPageLayout.image = HttpEncodingUtility.UrlPathEncode(HttpEncodingUtility.UrlPathDecode(urlToDecode));
			jsonPageLayout.section = cachedPageLayoutInMasterPageGalleryCache.AssociatedContentTypeName;
			jsonPageLayoutsInfo.layouts.Add(jsonPageLayout);
		}
		return jsonPageLayoutsInfo;
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PagePreRenderComplete(object sender, EventArgs e)
	{
		if (AreTabsShowing() && ConsoleUtilities.CheckPermissions((SPBasePermissions)4))
		{
			AuthoringStates currentState = ConsoleNode.CurrentState(Page);
			bool flag;
			if (ConsoleNode.IsValidStateForNode(AuthoringStates.CheckOutRequiredFalse, currentState))
			{
				AuthoringStates requiredState = (AuthoringStates)((ulong)(RequiredStates | AuthoringStates.InEditModeTrue | AuthoringStates.IsCheckedOutToOtherUserFalse) & 0xFFFFFFFFFFFFEFFFuL);
				flag = ConsoleNode.IsValidStateForNode(requiredState, currentState);
			}
			else
			{
				flag = IsCurrentlyEnabled(currentState);
			}
			if (flag && ConsoleUtilities.ContextualListItemCached is ICachedPage)
			{
				JsonPageLayoutsInfo jsonPageLayoutsInfo = GetJsonPageLayoutsInfo();
				if (jsonPageLayoutsInfo.layouts.Count > 0)
				{
					jsonPageLayoutsInfo.OutputJson(Page, "pageLayouts");
					SPPageContentManager.RegisterHiddenField(Page, "newPageLayoutId", "");
				}
			}
		}
		base.PagePreRenderComplete(sender, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "ChangePageLayoutEvent")
		{
			string newPageLayoutUrl = Page.Request.Form["newPageLayoutId"];
			changePageLayout(newPageLayoutUrl);
		}
	}

	private static void changePageLayout(string newPageLayoutUrl)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SPListItem listItem = SPContext.Current.Site.RootWeb.GetListItem(newPageLayoutUrl);
		if (listItem == null)
		{
			throw new SPException("ErrorLayoutFileDoesNotExists");
		}
		PageLayout pageLayout = new PageLayout(listItem);
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Web);
		if (publishingWeb == null)
		{
			return;
		}
		SPContentTypeId contentType = publishingWeb.AddPageLayoutOnListIfNeeded(pageLayout);
		SPListItem contextualListItem = ConsoleUtilities.ContextualListItem;
		if (contextualListItem != null)
		{
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(contextualListItem);
			if (publishingPage == null)
			{
				throw new SPException("ErrorInvalidPageIdentifier");
			}
			publishingPage.Layout = pageLayout;
			publishingPage.SetContentType(contentType);
			publishingPage.Update();
			PublishingPage.CopyAllWebParts(publishingPage.Url, SPContext.Current.Web, pageLayout.ServerRelativeUrl, pageLayout.ListItem.Web, shouldOverwriteDestinationWebParts: false);
			SPUtility.Redirect(ConsoleUtilities.DesignModeUrl(PublishingPageStateControl.GetRedirectUrlForCurrentPage(publishingPage, wasRouted: false)), (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
	}
}
