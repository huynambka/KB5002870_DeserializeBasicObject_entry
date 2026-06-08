using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal abstract class SPCorporateCuratedGalleryManagerBase
{
	private SPCorporateCuratedGallerySettingsBase settings;

	private Uri corporateCatalogUrl;

	private Uri hostSiteUrl;

	private Uri hostSiteFullUrl;

	private bool useSiteAdministration;

	internal SPCorporateCuratedGallerySettingsBase Settings
	{
		get
		{
			return settings;
		}
		set
		{
			settings = value;
		}
	}

	internal Guid HostSiteId => settings.HostSiteId;

	internal Uri CorporateCatalogUrl
	{
		get
		{
			if (corporateCatalogUrl == null)
			{
				corporateCatalogUrl = settings.CorporateCatalogUrl;
			}
			return corporateCatalogUrl;
		}
		set
		{
			corporateCatalogUrl = value;
		}
	}

	internal Uri HostSiteUrl
	{
		get
		{
			if (hostSiteUrl == null)
			{
				hostSiteUrl = settings.HostSiteUrl;
			}
			return hostSiteUrl;
		}
	}

	internal Uri HostSiteFullUrl
	{
		get
		{
			if (hostSiteFullUrl == null)
			{
				hostSiteFullUrl = settings.HostSiteFullUrl;
			}
			return hostSiteFullUrl;
		}
	}

	protected SPCorporateCuratedGalleryManagerBase(bool useSiteAdministration)
	{
		this.useSiteAdministration = useSiteAdministration;
	}

	internal abstract Guid CreateHostSite(string siteUrl, string title, string description, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, SPQuota quota, bool overwrite);

	internal Guid CreateHostSite(string siteUrl, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, bool overwrite)
	{
		return CreateHostSite(siteUrl, "$Resources:core,Marketplace_CorporateCuratedGalleryHostSiteTitle;", "$Resources:core,Marketplace_CorporateCuratedGalleryHostSiteDescription;", ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, lcid, null, overwrite);
	}

	internal bool ValidateHostSiteUrl(string siteUrl, out string errorMessage)
	{
		errorMessage = null;
		bool flag = true;
		Uri result = null;
		if (string.IsNullOrWhiteSpace(siteUrl) || !Uri.TryCreate(siteUrl, UriKind.Absolute, out result))
		{
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_InvalidAppCatalogSiteURL", siteUrl);
			flag = false;
		}
		string text = null;
		if (flag)
		{
			text = result.ToString();
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
			{
				text = UrlConverter.ConvertUrlHostPartToAscii(text, returnUrlOnFailure: false);
				if (text == null)
				{
					errorMessage = SPResource.GetString("IdnUrlConversionFailed");
					flag = false;
				}
			}
		}
		if (flag)
		{
			try
			{
				if (useSiteAdministration)
				{
					using SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(text);
					flag = Settings.IsValidHostSite(sPSiteAdministration.Site, checkWebTemplate: true, out errorMessage);
				}
				else
				{
					using SPSite site = new SPSite(text);
					flag = Settings.IsValidHostSite(site, checkWebTemplate: true, out errorMessage);
				}
			}
			catch (FileNotFoundException)
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_HostSiteWithURLNotExist", siteUrl);
				flag = false;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(2131870u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "App catalog host site URL validation failed. Error: {0}", errorMessage);
		}
		return flag;
	}

	internal bool TryGetHostSiteInfo(out string siteFullUrl, out string primaryAdmin, out string settingsPageUrl)
	{
		siteFullUrl = null;
		primaryAdmin = null;
		settingsPageUrl = null;
		if (HostSiteId == Guid.Empty)
		{
			ULS.SendTraceTag(2131871u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "App catalog site has not been created yet.");
			return false;
		}
		try
		{
			if (useSiteAdministration)
			{
				using SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(HostSiteId);
				GetHostSiteInfo(out siteFullUrl, out primaryAdmin, out settingsPageUrl, sPSiteAdministration.Site);
			}
			else
			{
				using SPSite site = new SPSite(HostSiteId);
				GetHostSiteInfo(out siteFullUrl, out primaryAdmin, out settingsPageUrl, site);
			}
			return true;
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(2131872u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "App catalog site with Id {0} does not exist.", HostSiteId);
			return false;
		}
	}

	internal void SetHostSite(string siteUrl)
	{
		Settings.UpdateSettings(siteUrl, checkWebTemplate: true);
	}

	internal void GrantReadAccessToHostSite(List<string> userList, List<string> groupList, List<SPUserInfo> userInfoList)
	{
		if (useSiteAdministration)
		{
			using (SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(Settings.HostSiteId))
			{
				GrantReadAccessToWeb(sPSiteAdministration.RootWeb, userList, groupList, userInfoList);
				return;
			}
		}
		using SPSite sPSite = new SPSite(settings.HostSiteId);
		GrantReadAccessToWeb(sPSite.RootWeb, userList, groupList, userInfoList);
	}

	private static void GetHostSiteInfo(out string hostSiteFullUrl, out string primaryAdmin, out string settingsPageUrl, SPSite site)
	{
		hostSiteFullUrl = site.Url.ToString();
		primaryAdmin = site.Owner.Name;
		settingsPageUrl = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(site.RootWeb), "settings.aspx");
	}

	private static void GrantReadAccessToWeb(SPWeb web, List<string> userList, List<string> groupList, List<SPUserInfo> userInfoList)
	{
		SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
		SPRoleDefinition byType = web.RoleDefinitions.GetByType(SPRoleType.Reader);
		sPRoleDefinitionBindingCollection.Add(byType);
		SPRoleAssignmentCollection roleAssignments = web.RoleAssignments;
		if (userInfoList != null && userInfoList.Count != 0)
		{
			foreach (SPUserInfo userInfo in userInfoList)
			{
				SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(userInfo.LoginName, userInfo.Email, userInfo.Name, userInfo.Notes);
				sPRoleAssignment.ImportRoleDefinitionBindings(sPRoleDefinitionBindingCollection);
				roleAssignments.Add(sPRoleAssignment);
			}
		}
		if (userList != null && userList.Count != 0)
		{
			SPUserCollection collection = web.SiteUsers.GetCollection(userList.ToArray());
			foreach (SPUser item in collection)
			{
				SPRoleAssignment sPRoleAssignment2 = new SPRoleAssignment(item);
				sPRoleAssignment2.ImportRoleDefinitionBindings(sPRoleDefinitionBindingCollection);
				roleAssignments.Add(sPRoleAssignment2);
			}
		}
		if (groupList == null || groupList.Count == 0)
		{
			return;
		}
		SPGroupCollection collection2 = web.SiteGroups.GetCollection(groupList.ToArray());
		foreach (SPGroup item2 in collection2)
		{
			SPRoleAssignment sPRoleAssignment3 = new SPRoleAssignment(item2);
			sPRoleAssignment3.ImportRoleDefinitionBindings(sPRoleDefinitionBindingCollection);
			roleAssignments.Add(sPRoleAssignment3);
		}
	}
}
