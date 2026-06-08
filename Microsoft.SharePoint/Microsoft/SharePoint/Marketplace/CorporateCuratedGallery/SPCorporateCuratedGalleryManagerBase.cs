using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CA9 RID: 7337
	internal abstract class SPCorporateCuratedGalleryManagerBase
	{
		// Token: 0x060122C2 RID: 74434 RVA: 0x006FD1E3 File Offset: 0x006FB3E3
		protected SPCorporateCuratedGalleryManagerBase(bool useSiteAdministration)
		{
			this.useSiteAdministration = useSiteAdministration;
		}

		// Token: 0x1700585C RID: 22620
		// (get) Token: 0x060122C3 RID: 74435 RVA: 0x006FD1F2 File Offset: 0x006FB3F2
		// (set) Token: 0x060122C4 RID: 74436 RVA: 0x006FD1FA File Offset: 0x006FB3FA
		internal SPCorporateCuratedGallerySettingsBase Settings
		{
			get
			{
				return this.settings;
			}
			set
			{
				this.settings = value;
			}
		}

		// Token: 0x1700585D RID: 22621
		// (get) Token: 0x060122C5 RID: 74437 RVA: 0x006FD203 File Offset: 0x006FB403
		internal Guid HostSiteId
		{
			get
			{
				return this.settings.HostSiteId;
			}
		}

		// Token: 0x1700585E RID: 22622
		// (get) Token: 0x060122C6 RID: 74438 RVA: 0x006FD210 File Offset: 0x006FB410
		// (set) Token: 0x060122C7 RID: 74439 RVA: 0x006FD237 File Offset: 0x006FB437
		internal Uri CorporateCatalogUrl
		{
			get
			{
				if (this.corporateCatalogUrl == null)
				{
					this.corporateCatalogUrl = this.settings.CorporateCatalogUrl;
				}
				return this.corporateCatalogUrl;
			}
			set
			{
				this.corporateCatalogUrl = value;
			}
		}

		// Token: 0x1700585F RID: 22623
		// (get) Token: 0x060122C8 RID: 74440 RVA: 0x006FD240 File Offset: 0x006FB440
		internal Uri HostSiteUrl
		{
			get
			{
				if (this.hostSiteUrl == null)
				{
					this.hostSiteUrl = this.settings.HostSiteUrl;
				}
				return this.hostSiteUrl;
			}
		}

		// Token: 0x17005860 RID: 22624
		// (get) Token: 0x060122C9 RID: 74441 RVA: 0x006FD267 File Offset: 0x006FB467
		internal Uri HostSiteFullUrl
		{
			get
			{
				if (this.hostSiteFullUrl == null)
				{
					this.hostSiteFullUrl = this.settings.HostSiteFullUrl;
				}
				return this.hostSiteFullUrl;
			}
		}

		// Token: 0x060122CA RID: 74442
		internal abstract Guid CreateHostSite(string siteUrl, string title, string description, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, SPQuota quota, bool overwrite);

		// Token: 0x060122CB RID: 74443 RVA: 0x006FD290 File Offset: 0x006FB490
		internal Guid CreateHostSite(string siteUrl, string ownerLogin, string ownerName, string ownerEmail, string contactLogin, string contactName, string contactEmail, uint lcid, bool overwrite)
		{
			return this.CreateHostSite(siteUrl, "$Resources:core,Marketplace_CorporateCuratedGalleryHostSiteTitle;", "$Resources:core,Marketplace_CorporateCuratedGalleryHostSiteDescription;", ownerLogin, ownerName, ownerEmail, contactLogin, contactName, contactEmail, lcid, null, overwrite);
		}

		// Token: 0x060122CC RID: 74444 RVA: 0x006FD2C0 File Offset: 0x006FB4C0
		internal bool ValidateHostSiteUrl(string siteUrl, out string errorMessage)
		{
			errorMessage = null;
			bool flag = true;
			Uri uri = null;
			if (string.IsNullOrWhiteSpace(siteUrl) || !Uri.TryCreate(siteUrl, UriKind.Absolute, out uri))
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_InvalidAppCatalogSiteURL", new object[] { siteUrl });
				flag = false;
			}
			string text = null;
			if (flag)
			{
				text = uri.ToString();
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
				{
					text = UrlConverter.ConvertUrlHostPartToAscii(text, false);
					if (text == null)
					{
						errorMessage = SPResource.GetString("IdnUrlConversionFailed", new object[0]);
						flag = false;
					}
				}
			}
			if (flag)
			{
				try
				{
					if (this.useSiteAdministration)
					{
						using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(text))
						{
							flag = this.Settings.IsValidHostSite(spsiteAdministration.Site, true, out errorMessage);
							goto IL_00CD;
						}
					}
					using (SPSite spsite = new SPSite(text))
					{
						flag = this.Settings.IsValidHostSite(spsite, true, out errorMessage);
					}
					IL_00CD:;
				}
				catch (FileNotFoundException)
				{
					errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_HostSiteWithURLNotExist", new object[] { siteUrl });
					flag = false;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(2131870U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "App catalog host site URL validation failed. Error: {0}", new object[] { errorMessage });
			}
			return flag;
		}

		// Token: 0x060122CD RID: 74445 RVA: 0x006FD414 File Offset: 0x006FB614
		internal bool TryGetHostSiteInfo(out string siteFullUrl, out string primaryAdmin, out string settingsPageUrl)
		{
			siteFullUrl = null;
			primaryAdmin = null;
			settingsPageUrl = null;
			if (this.HostSiteId == Guid.Empty)
			{
				ULS.SendTraceTag(2131871U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "App catalog site has not been created yet.");
				return false;
			}
			bool flag;
			try
			{
				if (this.useSiteAdministration)
				{
					using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(this.HostSiteId))
					{
						SPCorporateCuratedGalleryManagerBase.GetHostSiteInfo(out siteFullUrl, out primaryAdmin, out settingsPageUrl, spsiteAdministration.Site);
						goto IL_0082;
					}
				}
				using (SPSite spsite = new SPSite(this.HostSiteId))
				{
					SPCorporateCuratedGalleryManagerBase.GetHostSiteInfo(out siteFullUrl, out primaryAdmin, out settingsPageUrl, spsite);
				}
				IL_0082:
				flag = true;
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(2131872U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "App catalog site with Id {0} does not exist.", new object[] { this.HostSiteId });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060122CE RID: 74446 RVA: 0x006FD504 File Offset: 0x006FB704
		internal void SetHostSite(string siteUrl)
		{
			this.Settings.UpdateSettings(siteUrl, true);
		}

		// Token: 0x060122CF RID: 74447 RVA: 0x006FD514 File Offset: 0x006FB714
		internal void GrantReadAccessToHostSite(List<string> userList, List<string> groupList, List<SPUserInfo> userInfoList)
		{
			if (this.useSiteAdministration)
			{
				using (SPSiteAdministration spsiteAdministration = new SPSiteAdministration(this.Settings.HostSiteId))
				{
					SPCorporateCuratedGalleryManagerBase.GrantReadAccessToWeb(spsiteAdministration.RootWeb, userList, groupList, userInfoList);
					return;
				}
			}
			using (SPSite spsite = new SPSite(this.settings.HostSiteId))
			{
				SPCorporateCuratedGalleryManagerBase.GrantReadAccessToWeb(spsite.RootWeb, userList, groupList, userInfoList);
			}
		}

		// Token: 0x060122D0 RID: 74448 RVA: 0x006FD59C File Offset: 0x006FB79C
		private static void GetHostSiteInfo(out string hostSiteFullUrl, out string primaryAdmin, out string settingsPageUrl, SPSite site)
		{
			hostSiteFullUrl = site.Url.ToString();
			primaryAdmin = site.Owner.Name;
			settingsPageUrl = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(site.RootWeb), "settings.aspx");
		}

		// Token: 0x060122D1 RID: 74449 RVA: 0x006FD5D0 File Offset: 0x006FB7D0
		private static void GrantReadAccessToWeb(SPWeb web, List<string> userList, List<string> groupList, List<SPUserInfo> userInfoList)
		{
			SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			SPRoleDefinition byType = web.RoleDefinitions.GetByType(SPRoleType.Reader);
			sproleDefinitionBindingCollection.Add(byType);
			SPRoleAssignmentCollection roleAssignments = web.RoleAssignments;
			if (userInfoList != null && userInfoList.Count != 0)
			{
				foreach (SPUserInfo spuserInfo in userInfoList)
				{
					SPRoleAssignment sproleAssignment = new SPRoleAssignment(spuserInfo.LoginName, spuserInfo.Email, spuserInfo.Name, spuserInfo.Notes);
					sproleAssignment.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
					roleAssignments.Add(sproleAssignment);
				}
			}
			if (userList != null && userList.Count != 0)
			{
				SPUserCollection collection = web.SiteUsers.GetCollection(userList.ToArray());
				foreach (object obj in collection)
				{
					SPUser spuser = (SPUser)obj;
					SPRoleAssignment sproleAssignment2 = new SPRoleAssignment(spuser);
					sproleAssignment2.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
					roleAssignments.Add(sproleAssignment2);
				}
			}
			if (groupList != null && groupList.Count != 0)
			{
				SPGroupCollection collection2 = web.SiteGroups.GetCollection(groupList.ToArray());
				foreach (object obj2 in collection2)
				{
					SPGroup spgroup = (SPGroup)obj2;
					SPRoleAssignment sproleAssignment3 = new SPRoleAssignment(spgroup);
					sproleAssignment3.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
					roleAssignments.Add(sproleAssignment3);
				}
			}
		}

		// Token: 0x0400BD13 RID: 48403
		private SPCorporateCuratedGallerySettingsBase settings;

		// Token: 0x0400BD14 RID: 48404
		private Uri corporateCatalogUrl;

		// Token: 0x0400BD15 RID: 48405
		private Uri hostSiteUrl;

		// Token: 0x0400BD16 RID: 48406
		private Uri hostSiteFullUrl;

		// Token: 0x0400BD17 RID: 48407
		private bool useSiteAdministration;
	}
}
