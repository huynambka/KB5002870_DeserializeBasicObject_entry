using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint
{
	// Token: 0x02001644 RID: 5700
	internal static class SPSelfServiceCreateHelper
	{
		// Token: 0x170046C7 RID: 18119
		// (get) Token: 0x0600E7FD RID: 59389 RVA: 0x005B0070 File Offset: 0x005AE270
		public static bool ShowNewGroupMenuItem
		{
			get
			{
				bool flag = false;
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UnifiedGroups2))
				{
					if (SPContext.Current.SiteSubscription != null)
					{
						if (!SPSelfServiceCreateHelper.GetShowNewGroupMenuItemFromTenant(SPContext.Current.SiteSubscription, out flag))
						{
							flag = true;
						}
					}
					else
					{
						flag = SPContext.Current.Site.WebApplication.ShowNewGroupMenuItem;
					}
				}
				return flag;
			}
		}

		// Token: 0x170046C8 RID: 18120
		// (get) Token: 0x0600E7FE RID: 59390 RVA: 0x005B00D0 File Offset: 0x005AE2D0
		public static string NewGroupManagedPath
		{
			get
			{
				string text = "sites";
				if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
				{
					text = SPSelfServiceCreateHelper.GetNewGroupManagedPath(SPContext.Current.SiteSubscription);
				}
				return text;
			}
		}

		// Token: 0x0600E7FF RID: 59391 RVA: 0x005B0108 File Offset: 0x005AE308
		public static string GetNewGroupManagedPath(SPSiteSubscription siteSubscription)
		{
			string text = "sites";
			if (siteSubscription != null)
			{
				SPSelfServiceCreateHelper.GetNewGroupManagedPathFromTenant(siteSubscription, out text);
				if (string.IsNullOrEmpty(text))
				{
					text = "sites";
				}
			}
			return text;
		}

		// Token: 0x170046C9 RID: 18121
		// (get) Token: 0x0600E800 RID: 59392 RVA: 0x005B0138 File Offset: 0x005AE338
		public static bool AllowSiteConfidentiality
		{
			get
			{
				bool flag;
				return SPSelfServiceCreateHelper.GetAllowSiteConfidentialityFromTenant(SPContext.Current.SiteSubscription, out flag) && flag;
			}
		}

		// Token: 0x170046CA RID: 18122
		// (get) Token: 0x0600E801 RID: 59393 RVA: 0x005B015B File Offset: 0x005AE35B
		public static string AllowSiteConfidentialityHelpLinkUrl
		{
			get
			{
				return SPSelfServiceCreateHelper.GetAllowSiteConfidentialityHelpLinkUrlWithDefault(SPContext.Current.SiteSubscription);
			}
		}

		// Token: 0x170046CB RID: 18123
		// (get) Token: 0x0600E802 RID: 59394 RVA: 0x005B016C File Offset: 0x005AE36C
		public static bool ShowStartASiteMenuItem
		{
			get
			{
				bool flag;
				return SPSelfServiceCreateHelper.GetShowStartASiteMenuItemFromTenant(SPContext.Current.SiteSubscription, out flag) && flag;
			}
		}

		// Token: 0x170046CC RID: 18124
		// (get) Token: 0x0600E803 RID: 59395 RVA: 0x005B0190 File Offset: 0x005AE390
		public static bool CreateSiteWithUnifiedGroup
		{
			get
			{
				bool flag;
				return !SPSelfServiceCreateHelper.GetCreateSiteWithUnifiedGroupFromTenant(SPContext.Current.SiteSubscription, out flag) || flag;
			}
		}

		// Token: 0x170046CD RID: 18125
		// (get) Token: 0x0600E804 RID: 59396 RVA: 0x005B01B4 File Offset: 0x005AE3B4
		public static string CustomFormUrl
		{
			get
			{
				string text;
				if (SPSelfServiceCreateHelper.GetCustomFormUrlFromTenant(SPContext.Current.SiteSubscription, out text))
				{
					return text;
				}
				return null;
			}
		}

		// Token: 0x170046CE RID: 18126
		// (get) Token: 0x0600E805 RID: 59397 RVA: 0x005B01D8 File Offset: 0x005AE3D8
		public static string ParentSiteRelativeUrl
		{
			get
			{
				string text;
				if (SPSelfServiceCreateHelper.GetParentSiteUrlFromTenant(SPContext.Current.SiteSubscription, out text))
				{
					return text;
				}
				return null;
			}
		}

		// Token: 0x170046CF RID: 18127
		// (get) Token: 0x0600E806 RID: 59398 RVA: 0x005B01FC File Offset: 0x005AE3FC
		public static ProjectPolicyOption ProjectPolicyClassification
		{
			get
			{
				ProjectPolicyOption projectPolicyOption;
				if (SPSelfServiceCreateHelper.GetProjectPolicyFromTenant(SPContext.Current.SiteSubscription, out projectPolicyOption))
				{
					return projectPolicyOption;
				}
				return ProjectPolicyOption.NotHavePolicy;
			}
		}

		// Token: 0x170046D0 RID: 18128
		// (get) Token: 0x0600E807 RID: 59399 RVA: 0x005B0220 File Offset: 0x005AE420
		public static bool RequireSecondaryContacts
		{
			get
			{
				bool flag;
				return SPSelfServiceCreateHelper.GetRequireSecondaryContactsFromTenant(SPContext.Current.SiteSubscription, out flag) && flag;
			}
		}

		// Token: 0x0600E808 RID: 59400 RVA: 0x005B0244 File Offset: 0x005AE444
		public static bool GetShowNewGroupMenuItemFromTenant(SPSiteSubscription subscription, out bool showNewGroupMenuItem)
		{
			string text = null;
			showNewGroupMenuItem = false;
			if (SPSelfServiceCreateHelper.GetProperty(subscription, "SSCShowNewGroup", out text))
			{
				if (bool.TryParse(text, out showNewGroupMenuItem))
				{
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[] { "SSCShowNewGroup" }));
			}
			return false;
		}

		// Token: 0x0600E809 RID: 59401 RVA: 0x005B0295 File Offset: 0x005AE495
		public static bool GetNewGroupManagedPathFromTenant(SPSiteSubscription subscription, out string newGroupManagedPathOption)
		{
			return SPSelfServiceCreateHelper.GetProperty(subscription, "SSCShowNewGroupManagedPath", out newGroupManagedPathOption);
		}

		// Token: 0x0600E80A RID: 59402 RVA: 0x005B02A4 File Offset: 0x005AE4A4
		public static bool GetAllowSiteConfidentialityFromTenant(SPSiteSubscription subscription, out bool allowSiteConfidentialitySetting)
		{
			string text = null;
			allowSiteConfidentialitySetting = false;
			if (SPSelfServiceCreateHelper.GetProperty(subscription, "AllowSiteConfidentiality", out text))
			{
				if (bool.TryParse(text, out allowSiteConfidentialitySetting))
				{
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[] { "AllowSiteConfidentiality" }));
			}
			return false;
		}

		// Token: 0x0600E80B RID: 59403 RVA: 0x005B02F5 File Offset: 0x005AE4F5
		public static bool GetAllowSiteConfidentialityHelpLinkUrlFromTenant(SPSiteSubscription subscription, out string siteConfidentialityHelpLinkUrl)
		{
			return SPSelfServiceCreateHelper.GetProperty(subscription, "AllowSiteConfidentialityHelpLink", out siteConfidentialityHelpLinkUrl);
		}

		// Token: 0x0600E80C RID: 59404 RVA: 0x005B0304 File Offset: 0x005AE504
		public static string GetAllowSiteConfidentialityHelpLinkUrlWithDefault(SPSiteSubscription subscription)
		{
			string text = null;
			if (subscription == null || !SPSelfServiceCreateHelper.GetAllowSiteConfidentialityHelpLinkUrlFromTenant(subscription, out text))
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600E80D RID: 59405 RVA: 0x005B0328 File Offset: 0x005AE528
		public static bool GetShowStartASiteMenuItemFromTenant(SPSiteSubscription subscription, out bool showStartASiteMenuItem)
		{
			string text = null;
			showStartASiteMenuItem = false;
			if (SPSelfServiceCreateHelper.GetProperty(subscription, "SSCShow", out text))
			{
				if (bool.TryParse(text, out showStartASiteMenuItem))
				{
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[] { "SSCShow" }));
			}
			return false;
		}

		// Token: 0x0600E80E RID: 59406 RVA: 0x005B037C File Offset: 0x005AE57C
		public static bool GetCreateSiteWithUnifiedGroupFromTenant(SPSiteSubscription subscription, out bool createSiteWithGroup)
		{
			string text = null;
			createSiteWithGroup = false;
			if (SPSelfServiceCreateHelper.GetProperty(subscription, "GroupCreationNewUX", out text))
			{
				if (bool.TryParse(text, out createSiteWithGroup))
				{
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[] { "GroupCreationNewUX" }));
			}
			return false;
		}

		// Token: 0x0600E80F RID: 59407 RVA: 0x005B03CD File Offset: 0x005AE5CD
		public static bool GetCustomFormUrlFromTenant(SPSiteSubscription subscription, out string customFormUrl)
		{
			return SPSelfServiceCreateHelper.GetProperty(subscription, "SSCFormUrl", out customFormUrl);
		}

		// Token: 0x0600E810 RID: 59408 RVA: 0x005B03DB File Offset: 0x005AE5DB
		public static bool GetParentSiteUrlFromTenant(SPSiteSubscription subscription, out string parentSiteUrl)
		{
			return SPSelfServiceCreateHelper.GetProperty(subscription, "SSCParentUrl", out parentSiteUrl);
		}

		// Token: 0x0600E811 RID: 59409 RVA: 0x005B03EC File Offset: 0x005AE5EC
		public static bool GetProjectPolicyFromTenant(SPSiteSubscription subscription, out ProjectPolicyOption policyOption)
		{
			string text = null;
			policyOption = ProjectPolicyOption.NotHavePolicy;
			if (SPSelfServiceCreateHelper.GetProperty(subscription, "PolicyOption", out text))
			{
				if (!string.IsNullOrEmpty(text))
				{
					policyOption = (ProjectPolicyOption)Enum.Parse(typeof(ProjectPolicyOption), text);
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to determine a value for property {0}", new object[] { "PolicyOption" }));
			}
			return false;
		}

		// Token: 0x0600E812 RID: 59410 RVA: 0x005B0454 File Offset: 0x005AE654
		public static bool GetRequireSecondaryContactsFromTenant(SPSiteSubscription subscription, out bool requireContactForSelfServiceSiteCreation)
		{
			string text = null;
			requireContactForSelfServiceSiteCreation = false;
			if (SPSelfServiceCreateHelper.GetProperty(subscription, "SSC2ndAdmin", out text))
			{
				if (bool.TryParse(text, out requireContactForSelfServiceSiteCreation))
				{
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[] { "SSC2ndAdmin" }));
			}
			return false;
		}

		// Token: 0x0600E813 RID: 59411 RVA: 0x005B04A8 File Offset: 0x005AE6A8
		public static bool GetPortalUrlForTenant(SPSiteSubscription siteSubscription, out string portalUrl)
		{
			portalUrl = null;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings != null && settings.TryGetAdminProperty("PortalUrl", out portalUrl))
				{
					return true;
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving admin property {0} from site subscription.", new object[] { "PortalUrl" }));
			}
			else
			{
				SPSelfServiceCreateHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
			}
			return false;
		}

		// Token: 0x0600E814 RID: 59412 RVA: 0x005B0508 File Offset: 0x005AE708
		public static void InitializeSiteClassificationLearnMoreLink(HyperLink learnMoreLink, bool shouldBeVisible)
		{
			bool flag = false;
			if (shouldBeVisible)
			{
				learnMoreLink.NavigateUrl = SPSelfServiceCreateHelper.AllowSiteConfidentialityHelpLinkUrl;
				if (!string.IsNullOrEmpty(learnMoreLink.NavigateUrl))
				{
					flag = true;
				}
			}
			learnMoreLink.Visible = flag;
		}

		// Token: 0x0600E815 RID: 59413 RVA: 0x005B053C File Offset: 0x005AE73C
		private static bool GetProperty(SPSiteSubscription siteSubscription, string propertyName, out string propertyValue)
		{
			propertyValue = null;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings != null)
				{
					return settings.TryGetProperty(propertyName, out propertyValue);
				}
				SPSelfServiceCreateHelper.LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving property {0} from site subscription.", new object[] { propertyName }));
			}
			else
			{
				SPSelfServiceCreateHelper.LogErrorMessage("Site subscription for the current tenant does not exist.");
			}
			return false;
		}

		// Token: 0x0600E816 RID: 59414 RVA: 0x005B0594 File Offset: 0x005AE794
		internal static void LogErrorMessage(string message)
		{
			SPSelfServiceCreateHelper.LogMessage(message, true);
		}

		// Token: 0x0600E817 RID: 59415 RVA: 0x005B059D File Offset: 0x005AE79D
		internal static void LogMessage(string message, bool error = false)
		{
			ULS.SendTraceTag(2101275U, ULSCat.msoulscat_WSS_General, error ? ULSTraceLevel.Unexpected : ULSTraceLevel.Medium, message);
		}

		// Token: 0x040091EA RID: 37354
		private const string PortalUrlAdminPropertyName = "PortalUrl";

		// Token: 0x040091EB RID: 37355
		private const string ShowStartASiteMenuItemPropertyName = "SSCShow";

		// Token: 0x040091EC RID: 37356
		private const string ShowNewGroupMenuItemPropertyName = "SSCShowNewGroup";

		// Token: 0x040091ED RID: 37357
		private const string NewGroupManagedPathPropertyName = "SSCShowNewGroupManagedPath";

		// Token: 0x040091EE RID: 37358
		private const string NewGroupManagedPathDefaultValue = "sites";

		// Token: 0x040091EF RID: 37359
		private const string CustomFormUrlPropertyName = "SSCFormUrl";

		// Token: 0x040091F0 RID: 37360
		private const string ParentSiteUrlPropertyName = "SSCParentUrl";

		// Token: 0x040091F1 RID: 37361
		private const string SecondaryContactPropertyName = "SSC2ndAdmin";

		// Token: 0x040091F2 RID: 37362
		private const string AllowSiteConfidentialityPropertyName = "AllowSiteConfidentiality";

		// Token: 0x040091F3 RID: 37363
		private const string AllowSiteConfidentialityHelpLinkPropertyName = "AllowSiteConfidentialityHelpLink";

		// Token: 0x040091F4 RID: 37364
		private const string CreateSiteWithUnifiedGroupPropertyName = "GroupCreationNewUX";

		// Token: 0x02001645 RID: 5701
		public enum SecondaryContactOptions
		{
			// Token: 0x040091F6 RID: 37366
			NotRequired,
			// Token: 0x040091F7 RID: 37367
			Required
		}

		// Token: 0x02001646 RID: 5702
		public enum SiteProvisioningOptions
		{
			// Token: 0x040091F9 RID: 37369
			Disabled,
			// Token: 0x040091FA RID: 37370
			TeamSiteOnly,
			// Token: 0x040091FB RID: 37371
			UnifiedGroupOnly,
			// Token: 0x040091FC RID: 37372
			UnifiedGroupOrTeamSite
		}
	}
}
