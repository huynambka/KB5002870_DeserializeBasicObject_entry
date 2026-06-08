using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "{AA7F12FA-FFE8-4607-A085-09A563D77EEB}", IsBeta = true)]
public static class SPSocialSwitch
{
	private const string IsEnabledName = "SPSocialEnabled";

	private const int CacheDuration = 5;

	private const string EnabledStateClientScriptFormat = " IsSPSocialSwitchEnabled = function() {{ return {0}; }};";

	private static readonly bool? sharedDefault = null;

	private static readonly Guid FollowingContentFeatureGuid = Guid.Parse("A7A2793E-67CD-4dc1-9FD0-43F61581207A");

	private static readonly SPAsyncCache<Guid, bool?> cache = new SPAsyncCache<Guid, bool?>("SPSocialSwitchCache", GetValue)
	{
		CacheDuration = new TimeSpan(0, 5, 0)
	};

	public static bool IsEnabled
	{
		get
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
			{
				return true;
			}
			SPSiteSubscriptionIdentifier sPSiteSubscriptionIdentifier = null;
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
			{
				sPSiteSubscriptionIdentifier = SPContext.Current.SiteSubscription.Id;
			}
			else if (SPServiceContext.Current != null)
			{
				sPSiteSubscriptionIdentifier = SPServiceContext.Current.SiteSubscriptionId;
			}
			if (sPSiteSubscriptionIdentifier == null)
			{
				return true;
			}
			return IsEnabledOnSubscription(sPSiteSubscriptionIdentifier.Id);
		}
	}

	private static SPSiteSubscriptionSettings GetSubscriptionSettings(Guid id)
	{
		SPSiteSubscriptionIdentifier siteSubscriptionId = new SPSiteSubscriptionIdentifier(id);
		return SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId);
	}

	private static bool? GetValue(Guid id)
	{
		try
		{
			SPSiteSubscriptionSettings subscriptionSettings = GetSubscriptionSettings(id);
			if (subscriptionSettings != null)
			{
				if (subscriptionSettings.TryGetProperty("SPSocialEnabled", out bool value))
				{
					return value;
				}
			}
			else
			{
				ULS.SendTraceTag(7935827u, (ULSCat)0, (ULSTraceLevel)100, "SPSocial off by default; GetValue couldn't get the site subscription settings", new object[0]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7935828u, (ULSCat)0, (ULSTraceLevel)10, "SPSocial off by default; GetValue failed: {0}", new object[1] { ex.ToString() });
			bool? result = cache.PeekValue(id);
			if (result.HasValue)
			{
				return result;
			}
		}
		ULS.SendTraceTag(7935829u, (ULSCat)0, (ULSTraceLevel)100, "SPSocial off by default; Returning default value {1} for property {0}.", new object[2] { "SPSocialEnabled", sharedDefault });
		return sharedDefault;
	}

	public static bool IsEnabledOnSubscription(Guid subscriptionId, bool bypassCache = false)
	{
		if (bypassCache)
		{
			bool? value = GetValue(subscriptionId);
			bool result = !value.HasValue || value.Value;
			ULS.SendTraceTag(7935830u, (ULSCat)0, (ULSTraceLevel)50, "Bypassing cache for SPSocialEnabled flag, value = {0} for subscription {1}", new object[2]
			{
				result.ToString(),
				subscriptionId.ToString()
			});
			return result;
		}
		bool? flag = null;
		try
		{
			flag = cache.GetValue(subscriptionId, asynchronous: false);
			if (!flag.HasValue && YammerSwitch.GetValueFromSiteSubscriptionSettingsCache(subscriptionId))
			{
				SetSPSocialSwitchState(enabled: false);
				return false;
			}
			if (!flag.HasValue || !flag.HasValue)
			{
				return true;
			}
			return flag.Value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7935831u, (ULSCat)0, (ULSTraceLevel)10, "SPSocial off by default; IsEnabled failed: {0}", new object[1] { ex.ToString() });
			return true;
		}
	}

	private static void SetSPSocialSwitchState(bool enabled, SPSiteSubscription siteSubscription = null)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
		{
			SPSiteSubscription sPSiteSubscription = ((siteSubscription != null) ? siteSubscription : SPContext.Current.Site.SiteSubscription);
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(sPSiteSubscription);
			properties.SetValue("SPSocialEnabled", enabled);
			properties.Update();
			ULS.SendTraceTag(7935832u, (ULSCat)0, (ULSTraceLevel)50, "Changing SPSocialEnabled flag to {0} for subscription {1}", new object[2]
			{
				enabled.ToString(),
				sPSiteSubscription.Id.ToString()
			});
		}
	}

	[ClientCallable(IsBeta = true)]
	public static bool IsFollowingFeatureEnabled()
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			SPWeb web = current.Web;
			if (web != null && web.Features != null)
			{
				if (web.Features[FollowingContentFeatureGuid] != null)
				{
					return IsEnabled;
				}
				return false;
			}
		}
		return IsEnabled;
	}

	public static bool RegisterEnabledStateClientScript(Page currentPage)
	{
		if (currentPage != null)
		{
			string script = string.Format(CultureInfo.InvariantCulture, " IsSPSocialSwitchEnabled = function() {{ return {0}; }};", new object[1] { IsEnabled ? "true" : "false" });
			SPPageContentManager.RegisterStartupScript(currentPage, typeof(SPSocialSwitch), "SPSocialSwitch.RegisterEnabledStateClientScript", script);
		}
		return IsEnabled;
	}

	public static void Enable(SPSiteSubscription siteSubscription = null)
	{
		SetSPSocialSwitchState(enabled: true, siteSubscription);
	}

	public static void Disable(SPSiteSubscription siteSubscription = null)
	{
		SetSPSocialSwitchState(enabled: false, siteSubscription);
	}
}
