using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Web.UI.WebControls;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class SiteSubscriptionUtils
{
	internal const string FormSettingsDelegationEnabledProperty = "IPFSFormsTenantAdminEnabled";

	internal const string WebProxyDelegationEnabledProperty = "IPFSWebProxyTenantAdminEnabled";

	internal static bool GetBooleanProperty(string propertyKey, SPServiceContext serviceContext)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (serviceContext != (SPServiceContext)null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext, UseCache(propertyKey));
			if (settings == null)
			{
				throw new SPException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.HostingServiceApplicationNotDefined));
			}
			if (!settings.TryGetProperty(propertyKey, ref flag))
			{
				switch (propertyKey)
				{
				case "InfoPath_AllowUserFormBrowser_Enabling":
				case "InfoPath_AllowUserFormBrowser_Rendering":
					flag = true;
					ULS.SendTraceTag(5641605u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Medium, "GetBooleanProperty: Value for {0} property is not set. Default its value to: {1}", propertyKey, flag);
					break;
				default:
					flag = false;
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(5641606u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Medium, "GetBooleanProperty: The {0} property's current value is: {1}", propertyKey, flag);
			}
		}
		return flag;
	}

	internal static void SetBooleanProperty(string propertyKey, SPSiteSubscription siteSubscription, bool value)
	{
		if (siteSubscription == null)
		{
			return;
		}
		SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
		if (local != null)
		{
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
			if (properties != null)
			{
				properties.SetValue(propertyKey, value);
				((SPSiteSubscriptionSettingsObject)properties).Update();
				ULS.SendTraceTag(5641607u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Medium, "SetBooleanProperty: The {0} property's value is set to: {1}", propertyKey, value);
			}
		}
	}

	internal static ICollection<ExemptUserAgent> GetExemptUserAgents(SPServiceContext serviceContext)
	{
		string empty = string.Empty;
		string[] array = null;
		if (serviceContext != (SPServiceContext)null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			settings.TryGetProperty("InfoPath_ExemptUserAgent_Collection", ref empty);
			if (empty == null)
			{
				ULS.SendTraceTag(1831958327u, ULSCat.msoulscat_formservices_administration, ULSTraceLevel.Verbose, "The list of exempt user agents was null");
				return new List<ExemptUserAgent>();
			}
		}
		if (empty != null && empty.Length > 0)
		{
			string text = "\n";
			array = empty.Split(text.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
		}
		else
		{
			array = new string[0];
		}
		ICollection<ExemptUserAgent> collection = new List<ExemptUserAgent>(array.Length);
		string[] array2 = array;
		foreach (string partialMatch in array2)
		{
			collection.Add(new ExemptUserAgent(partialMatch, SPFarm.Local));
		}
		return collection;
	}

	internal static void SetExemptUserAgents(SPSiteSubscription siteSubscription, ICollection agents)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		if (siteSubscription != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			IEnumerator enumerator = agents.GetEnumerator();
			while (enumerator.MoveNext())
			{
				stringBuilder.Append(((ListItem)enumerator.Current).Text.Trim());
				stringBuilder.Append('\n');
			}
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local != null)
			{
				SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
				properties.SetValue("InfoPath_ExemptUserAgent_Collection", stringBuilder.ToString());
				((SPSiteSubscriptionSettingsObject)properties).Update();
			}
		}
		if (SPAuditLog.Enabled)
		{
			SharePointAuditRecord val = new SharePointAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)26).ToString();
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val);
		}
	}

	internal static bool HasFormServerConfigDelegated(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			return false;
		}
		return HasDelegated("IPFSFormsTenantAdminEnabled", siteSubscription);
	}

	internal static bool HasWebProxyConfigDelegated(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			return false;
		}
		return HasDelegated("IPFSWebProxyTenantAdminEnabled", siteSubscription);
	}

	private static bool HasDelegated(string delegationEnabledProperty, SPSiteSubscription siteSubscription)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, UseCache(delegationEnabledProperty));
		bool result = default(bool);
		if (settings != null && settings.TryGetProperty(delegationEnabledProperty, ref result))
		{
			return result;
		}
		return false;
	}

	internal static bool IsTenantAdminSite(SPSite site)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)site.AdministrationSiteType == 1)
		{
			return true;
		}
		return false;
	}

	internal static bool IsSiteSubscription(out SPSite spSite)
	{
		spSite = SiteAndWebCache.Fetch().EnsureRequestSite();
		if (spSite != null && spSite.SiteSubscription != null)
		{
			return true;
		}
		return false;
	}

	internal static bool UseCache(string property)
	{
		bool flag = false;
		switch (property)
		{
		case "InfoPath_ExemptUserAgents_Customize":
		case "IPFSFormsTenantAdminEnabled":
			return true;
		default:
			return false;
		}
	}
}
