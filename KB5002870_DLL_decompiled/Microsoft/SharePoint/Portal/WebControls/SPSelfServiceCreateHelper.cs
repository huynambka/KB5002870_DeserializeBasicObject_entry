using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class SPSelfServiceCreateHelper
{
	public enum SecondaryContactOptions
	{
		NotRequired,
		Required
	}

	public enum SiteProvisioningOptions
	{
		Disabled,
		TeamSiteOnly,
		UnifiedGroupOnly,
		UnifiedGroupOrTeamSite
	}

	private const string PortalUrlAdminPropertyName = "PortalUrl";

	private const string ShowStartASiteMenuItemPropertyName = "SSCShow";

	private const string ShowNewGroupMenuItemPropertyName = "SSCShowNewGroup";

	private const string NewGroupManagedPathPropertyName = "SSCShowNewGroupManagedPath";

	private const string NewGroupManagedPathDefaultValue = "sites";

	private const string CustomFormUrlPropertyName = "SSCFormUrl";

	private const string ParentSiteUrlPropertyName = "SSCParentUrl";

	private const string SecondaryContactPropertyName = "SSC2ndAdmin";

	private const string AllowSiteConfidentialityPropertyName = "AllowSiteConfidentiality";

	private const string AllowSiteConfidentialityHelpLinkPropertyName = "AllowSiteConfidentialityHelpLink";

	private const string CreateSiteWithUnifiedGroupPropertyName = "GroupCreationNewUX";

	public static bool ShowNewGroupMenuItem
	{
		get
		{
			bool showNewGroupMenuItem = false;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UnifiedGroups2))
			{
				if (SPContext.Current.SiteSubscription != null)
				{
					if (!GetShowNewGroupMenuItemFromTenant(SPContext.Current.SiteSubscription, out showNewGroupMenuItem))
					{
						showNewGroupMenuItem = true;
					}
				}
				else
				{
					showNewGroupMenuItem = SPContext.Current.Site.WebApplication.ShowNewGroupMenuItem;
				}
			}
			return showNewGroupMenuItem;
		}
	}

	public static string NewGroupManagedPath
	{
		get
		{
			string result = "sites";
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
			{
				result = GetNewGroupManagedPath(SPContext.Current.SiteSubscription);
			}
			return result;
		}
	}

	public static bool AllowSiteConfidentiality
	{
		get
		{
			if (GetAllowSiteConfidentialityFromTenant(SPContext.Current.SiteSubscription, out var allowSiteConfidentialitySetting))
			{
				return allowSiteConfidentialitySetting;
			}
			return false;
		}
	}

	public static string AllowSiteConfidentialityHelpLinkUrl => GetAllowSiteConfidentialityHelpLinkUrlWithDefault(SPContext.Current.SiteSubscription);

	public static bool ShowStartASiteMenuItem
	{
		get
		{
			if (GetShowStartASiteMenuItemFromTenant(SPContext.Current.SiteSubscription, out var showStartASiteMenuItem))
			{
				return showStartASiteMenuItem;
			}
			return false;
		}
	}

	public static bool CreateSiteWithUnifiedGroup
	{
		get
		{
			if (GetCreateSiteWithUnifiedGroupFromTenant(SPContext.Current.SiteSubscription, out var createSiteWithGroup))
			{
				return createSiteWithGroup;
			}
			return true;
		}
	}

	public static string CustomFormUrl
	{
		get
		{
			if (GetCustomFormUrlFromTenant(SPContext.Current.SiteSubscription, out var customFormUrl))
			{
				return customFormUrl;
			}
			return null;
		}
	}

	public static string ParentSiteRelativeUrl
	{
		get
		{
			if (GetParentSiteUrlFromTenant(SPContext.Current.SiteSubscription, out var parentSiteUrl))
			{
				return parentSiteUrl;
			}
			return null;
		}
	}

	public static ProjectPolicyOption ProjectPolicyClassification
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (GetProjectPolicyFromTenant(SPContext.Current.SiteSubscription, out var policyOption))
			{
				return policyOption;
			}
			return (ProjectPolicyOption)0;
		}
	}

	public static bool RequireSecondaryContacts
	{
		get
		{
			if (GetRequireSecondaryContactsFromTenant(SPContext.Current.SiteSubscription, out var requireContactForSelfServiceSiteCreation))
			{
				return requireContactForSelfServiceSiteCreation;
			}
			return false;
		}
	}

	public static string GetNewGroupManagedPath(SPSiteSubscription siteSubscription)
	{
		string newGroupManagedPathOption = "sites";
		if (siteSubscription != null)
		{
			GetNewGroupManagedPathFromTenant(siteSubscription, out newGroupManagedPathOption);
			if (string.IsNullOrEmpty(newGroupManagedPathOption))
			{
				newGroupManagedPathOption = "sites";
			}
		}
		return newGroupManagedPathOption;
	}

	public static bool GetShowNewGroupMenuItemFromTenant(SPSiteSubscription subscription, out bool showNewGroupMenuItem)
	{
		string propertyValue = null;
		showNewGroupMenuItem = false;
		if (GetProperty(subscription, "SSCShowNewGroup", out propertyValue))
		{
			if (bool.TryParse(propertyValue, out showNewGroupMenuItem))
			{
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[1] { "SSCShowNewGroup" }));
		}
		return false;
	}

	public static bool GetNewGroupManagedPathFromTenant(SPSiteSubscription subscription, out string newGroupManagedPathOption)
	{
		return GetProperty(subscription, "SSCShowNewGroupManagedPath", out newGroupManagedPathOption);
	}

	public static bool GetAllowSiteConfidentialityFromTenant(SPSiteSubscription subscription, out bool allowSiteConfidentialitySetting)
	{
		string propertyValue = null;
		allowSiteConfidentialitySetting = false;
		if (GetProperty(subscription, "AllowSiteConfidentiality", out propertyValue))
		{
			if (bool.TryParse(propertyValue, out allowSiteConfidentialitySetting))
			{
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[1] { "AllowSiteConfidentiality" }));
		}
		return false;
	}

	public static bool GetAllowSiteConfidentialityHelpLinkUrlFromTenant(SPSiteSubscription subscription, out string siteConfidentialityHelpLinkUrl)
	{
		return GetProperty(subscription, "AllowSiteConfidentialityHelpLink", out siteConfidentialityHelpLinkUrl);
	}

	public static string GetAllowSiteConfidentialityHelpLinkUrlWithDefault(SPSiteSubscription subscription)
	{
		string siteConfidentialityHelpLinkUrl = null;
		if (subscription == null || !GetAllowSiteConfidentialityHelpLinkUrlFromTenant(subscription, out siteConfidentialityHelpLinkUrl))
		{
			siteConfidentialityHelpLinkUrl = string.Empty;
		}
		return siteConfidentialityHelpLinkUrl;
	}

	public static bool GetShowStartASiteMenuItemFromTenant(SPSiteSubscription subscription, out bool showStartASiteMenuItem)
	{
		string propertyValue = null;
		showStartASiteMenuItem = false;
		if (GetProperty(subscription, "SSCShow", out propertyValue))
		{
			if (bool.TryParse(propertyValue, out showStartASiteMenuItem))
			{
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[1] { "SSCShow" }));
		}
		return false;
	}

	public static bool GetCreateSiteWithUnifiedGroupFromTenant(SPSiteSubscription subscription, out bool createSiteWithGroup)
	{
		string propertyValue = null;
		createSiteWithGroup = false;
		if (GetProperty(subscription, "GroupCreationNewUX", out propertyValue))
		{
			if (bool.TryParse(propertyValue, out createSiteWithGroup))
			{
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[1] { "GroupCreationNewUX" }));
		}
		return false;
	}

	public static bool GetCustomFormUrlFromTenant(SPSiteSubscription subscription, out string customFormUrl)
	{
		return GetProperty(subscription, "SSCFormUrl", out customFormUrl);
	}

	public static bool GetParentSiteUrlFromTenant(SPSiteSubscription subscription, out string parentSiteUrl)
	{
		return GetProperty(subscription, "SSCParentUrl", out parentSiteUrl);
	}

	public static bool GetProjectPolicyFromTenant(SPSiteSubscription subscription, out ProjectPolicyOption policyOption)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		string propertyValue = null;
		policyOption = (ProjectPolicyOption)0;
		if (GetProperty(subscription, "PolicyOption", out propertyValue))
		{
			if (!string.IsNullOrEmpty(propertyValue))
			{
				policyOption = (ProjectPolicyOption)(int)(ProjectPolicyOption)Enum.Parse(typeof(ProjectPolicyOption), propertyValue);
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to determine a value for property {0}", new object[1] { "PolicyOption" }));
		}
		return false;
	}

	public static bool GetRequireSecondaryContactsFromTenant(SPSiteSubscription subscription, out bool requireContactForSelfServiceSiteCreation)
	{
		string propertyValue = null;
		requireContactForSelfServiceSiteCreation = false;
		if (GetProperty(subscription, "SSC2ndAdmin", out propertyValue))
		{
			if (bool.TryParse(propertyValue, out requireContactForSelfServiceSiteCreation))
			{
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Failed to parse property value for {0} to a boolean.", new object[1] { "SSC2ndAdmin" }));
		}
		return false;
	}

	public static bool GetPortalUrlForTenant(SPSiteSubscription siteSubscription, out string portalUrl)
	{
		portalUrl = null;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null && settings.TryGetAdminProperty("PortalUrl", ref portalUrl))
			{
				return true;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving admin property {0} from site subscription.", new object[1] { "PortalUrl" }));
		}
		else
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
		}
		return false;
	}

	public static void InitializeSiteClassificationLearnMoreLink(HyperLink learnMoreLink, bool shouldBeVisible)
	{
		bool visible = false;
		if (shouldBeVisible)
		{
			learnMoreLink.NavigateUrl = AllowSiteConfidentialityHelpLinkUrl;
			if (!string.IsNullOrEmpty(learnMoreLink.NavigateUrl))
			{
				visible = true;
			}
		}
		learnMoreLink.Visible = visible;
	}

	private static bool GetProperty(SPSiteSubscription siteSubscription, string propertyName, out string propertyValue)
	{
		propertyValue = null;
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null)
			{
				if (settings.TryGetProperty(propertyName, ref propertyValue))
				{
					return true;
				}
				return false;
			}
			LogErrorMessage(string.Format(CultureInfo.InvariantCulture, "Error while retrieving property {0} from site subscription.", new object[1] { propertyName }));
		}
		else
		{
			LogErrorMessage("Site subscription for the current tenant does not exist.");
		}
		return false;
	}

	internal static void LogErrorMessage(string message)
	{
		LogMessage(message, error: true);
	}

	internal static void LogMessage(string message, bool error = false)
	{
		ULS.SendTraceTag(2142486u, ULSCat.msoulscat_SPS_UserProfiles, error ? ULSTraceLevel.Unexpected : ULSTraceLevel.Medium, message);
	}
}
