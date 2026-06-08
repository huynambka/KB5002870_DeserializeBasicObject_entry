using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SettingsPage : WebAdminPageBase
{
	protected FeatureLinkSections SettingLinks;

	protected bool m_LinksVisible;

	private bool? m_isSiteAuditor;

	internal static Guid s_guidPublishingFeatureId = new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA");

	internal static Guid s_guidCommunityFeatureId = new Guid("961D6A9C-4388-4cf2-9733-38EE8C89AFD4");

	private bool IsSiteAuditor
	{
		get
		{
			if (!m_isSiteAuditor.HasValue)
			{
				SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
				if (currentUser != null)
				{
					m_isSiteAuditor = currentUser.IsSiteAuditor;
				}
				else
				{
					m_isSiteAuditor = false;
				}
			}
			return m_isSiteAuditor.Value;
		}
	}

	public override RequestResources RequestResources
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			RequestResources requestResources = ((UnsecuredLayoutsPageBase)this).RequestResources;
			return (RequestResources)(requestResources | 4);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RedirectToOneDrivePageIfDonMTSettingIsOn();
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
		SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
		if (web != null && web.IsAppWeb)
		{
			string nonAppDomainWebLayoutsFolder = SPUtility.GetNonAppDomainWebLayoutsFolder(web.ParentWeb);
			string text = SPUrlUtility.CombineUrl(nonAppDomainWebLayoutsFolder, "settings.aspx");
			HttpContext context = ((Control)(object)this).Context;
			string components = SPAlternateUrl.ContextUri.GetComponents(UriComponents.Query, UriFormat.SafeUnescaped);
			SPUtility.Redirect(text, (SPRedirectFlags)1, context, components);
		}
		((UnsecuredLayoutsPageBase)this).AllowDeferRenderModuleLink = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}

	private void InitCatalogLink(SPListTemplateType templateType, HyperLink link)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool visible = false;
		if (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				SPList catalog = ((UnsecuredLayoutsPageBase)this).Site.GetCatalog(templateType, true);
				if (catalog != null)
				{
					string defaultViewUrl = catalog.DefaultViewUrl;
					if (!string.IsNullOrEmpty(defaultViewUrl))
					{
						link.NavigateUrl = SPHttpUtility.UrlPathEncode(defaultViewUrl, false, false);
						visible = true;
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		link.Visible = visible;
	}

	protected void OnAddGroup(object sender, AddGroupEventArgs e)
	{
		LinkSection linkSection = e.LinkSection;
		if (linkSection != null && ((Control)(object)linkSection).ID == "SiteCollectionAdmin")
		{
			if (IsSiteAuditor && !((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
			{
				linkSection.Links.Controls.Clear();
				HyperLink hyperLink = new HyperLink();
				hyperLink.Text = SPResource.GetString("GoToTopLevelSiteSettings", new object[0]);
				string text = ((UnsecuredLayoutsPageBase)this).Web.Site.ServerRelativeUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(text, true) + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site) + "/settings.aspx";
				linkSection.Links.Controls.Add(hyperLink);
			}
			if (!IsSiteAuditor)
			{
				((Control)(object)linkSection).Controls.Clear();
				((Control)(object)linkSection).Visible = false;
			}
			else
			{
				_ = m_LinksVisible;
				m_LinksVisible = true;
			}
		}
		else if (linkSection != null)
		{
			bool flag = linkSection.Links.Controls.Count != 0;
			m_LinksVisible |= flag;
			if (!flag)
			{
				((Control)(object)linkSection).Visible = false;
			}
		}
	}

	protected void OnAddLink(object sender, AddLinkEventArgs e)
	{
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		HyperLink link = e.Link;
		if (link == null)
		{
			return;
		}
		switch (link.ID)
		{
		case "AccessRequests":
			if (ShouldShowAccessRequestsLink())
			{
				link.NavigateUrl = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(((UnsecuredLayoutsPageBase)this).Web, (RequestsPageType)0);
				link.Visible = true;
			}
			else
			{
				link.Visible = false;
			}
			break;
		case "Workspace":
			link.Visible = ((UnsecuredLayoutsPageBase)this).Web.HasUniqueRoleDefinitions;
			break;
		case "RSS":
			link.Visible = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.SyndicationEnabled && (((UnsecuredLayoutsPageBase)this).Web.Site.SyndicationEnabled || (((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser != null && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAuditor));
			break;
		case "MasterPageCatalog":
		{
			bool visible3 = false;
			SPList catalog3 = ((UnsecuredLayoutsPageBase)this).Web.GetCatalog((SPListTemplateType)116);
			if (catalog3 != null)
			{
				string defaultViewUrl2 = catalog3.DefaultViewUrl;
				if (!string.IsNullOrEmpty(defaultViewUrl2))
				{
					link.NavigateUrl = SPHttpUtility.UrlPathEncode(defaultViewUrl2, false, false);
					visible3 = true;
				}
			}
			link.Visible = visible3;
			break;
		}
		case "SiteTemplates":
			InitCatalogLink((SPListTemplateType)111, link);
			break;
		case "ListTemplates":
			InitCatalogLink((SPListTemplateType)114, link);
			break;
		case "WebParts":
			InitCatalogLink((SPListTemplateType)113, link);
			break;
		case "Themes":
			InitCatalogLink((SPListTemplateType)123, link);
			break;
		case "Designs":
		{
			bool visible2 = false;
			SPList catalog2 = ((UnsecuredLayoutsPageBase)this).Web.GetCatalog((SPListTemplateType)124);
			if (catalog2 != null)
			{
				string defaultViewUrl = catalog2.DefaultViewUrl;
				if (!string.IsNullOrEmpty(defaultViewUrl))
				{
					link.NavigateUrl = SPHttpUtility.UrlPathEncode(defaultViewUrl, false, false);
					visible2 = true;
				}
			}
			link.Visible = visible2;
			break;
		}
		case "SiteCollectionAdministrators":
			link.Visible = IsSiteAuditor && ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
			break;
		case "Workflows":
			link.Visible = IsSiteAuditor && ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb;
			break;
		case "Solutions":
			InitCatalogLink((SPListTemplateType)121, link);
			break;
		case "Email":
			link.Visible = ((SPPersistedObjectCollection<SPService>)(object)((SPPersistedObject)((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication).Farm.Services).GetValue<SPIncomingEmailService>().Enabled;
			break;
		case "SaveAsTemplate":
		{
			bool visible = false;
			if (((UnsecuredLayoutsPageBase)this).Web.SaveSiteAsTemplateEnabled && ((UnsecuredLayoutsPageBase)this).Web.Site.Features[s_guidPublishingFeatureId] == null && ((UnsecuredLayoutsPageBase)this).Web.Features[s_guidCommunityFeatureId] == null)
			{
				SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
				try
				{
					SPList catalog = ((UnsecuredLayoutsPageBase)this).Site.GetCatalog((SPListTemplateType)121, true);
					if (catalog != null)
					{
						visible = catalog.DoesUserHavePermissionsForUI((SPBasePermissions)264194);
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			link.Visible = visible;
			break;
		}
		case "UserAlerts":
			link.Visible = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)274877906944L) || IsSiteAuditor;
			break;
		case "RegionalSettings":
			link.Visible = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) || ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)4611686018427387904L);
			break;
		case "LanguageSettings":
			link.Visible = ((SPBaseCollection)SPContext.Current.RegionalSettings.InstalledLanguages).Count > 1;
			break;
		case "ExportTranslations":
		case "ImportTranslations":
			link.Visible = ((UnsecuredLayoutsPageBase)this).Web.IsMultilingual;
			break;
		case "Storage":
			link.Visible = ((UnsecuredLayoutsPageBase)this).Web.Site.Quota.StorageMaximumLevel > 0;
			break;
		case "QuickLaunch":
			link.Visible = !SPMeeting.IsMeetingWorkspaceWeb(((UnsecuredLayoutsPageBase)this).Web);
			break;
		case "SiteCollectionUsage":
			link.Visible = ((UnsecuredLayoutsPageBase)this).Web.IsRootWeb && (IsSiteAuditor || ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2097152));
			break;
		case "AllPeople":
			if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
			{
				link.Visible = false;
			}
			break;
		case "Theme":
			if (((UnsecuredLayoutsPageBase)this).Site.WebApplication.IsAdministrationWebApplication)
			{
				link.Visible = false;
			}
			break;
		case "ManageAppRequests":
			if (!SPCorporateCuratedGallerySettingsFactory.IsSPCorporateCuratedGallery(((UnsecuredLayoutsPageBase)this).Web.Site) || !SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
			{
				link.Visible = false;
			}
			break;
		}
		link.Attributes["onclick"] = "_WriteDocEngagement(\"SiteSettingsClick_" + link.ID + "\", \"OneDriveSiteSettingsClick_" + link.ID + "\");" + link.Attributes["onclick"];
	}

	private bool ShouldShowAccessRequestsLink()
	{
		bool flag = ((UnsecuredLayoutsPageBase)this).Web.Site.ShareByEmailEnabled || (((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled && ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RequestAccessEnabled);
		if (SPUtilityInternal.IsUserAuthenticated && ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).HasUniqueRoleAssignments && flag)
		{
			return ((UnsecuredLayoutsPageBase)this).Web.AllProperties.ContainsKey(SPAccessRequestsUtility._VTI_ACCREQ_PENDREQVWID);
		}
		return false;
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		((Page)(object)this).OnPreRenderComplete(e);
		if (!m_LinksVisible)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}
}
