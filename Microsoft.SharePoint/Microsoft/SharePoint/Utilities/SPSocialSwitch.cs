using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002194 RID: 8596
	[ClientCallableType(ServerTypeId = "{AA7F12FA-FFE8-4607-A085-09A563D77EEB}", IsBeta = true)]
	public static class SPSocialSwitch
	{
		// Token: 0x06015205 RID: 86533 RVA: 0x00823A68 File Offset: 0x00821C68
		private static SPSiteSubscriptionSettings GetSubscriptionSettings(Guid id)
		{
			SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(id);
			return SPSiteSubscriptionSettings.GetSettings(spsiteSubscriptionIdentifier);
		}

		// Token: 0x06015206 RID: 86534 RVA: 0x00823A84 File Offset: 0x00821C84
		private static bool? GetValue(Guid id)
		{
			try
			{
				SPSiteSubscriptionSettings subscriptionSettings = SPSocialSwitch.GetSubscriptionSettings(id);
				if (subscriptionSettings != null)
				{
					bool flag;
					if (subscriptionSettings.TryGetProperty("SPSocialEnabled", out flag))
					{
						return new bool?(flag);
					}
				}
				else
				{
					ULS.SendTraceTag(7935827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSocial off by default; GetValue couldn't get the site subscription settings", new object[0]);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7935828U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSocial off by default; GetValue failed: {0}", new object[] { ex.ToString() });
				bool? flag2 = SPSocialSwitch.cache.PeekValue(id);
				if (flag2 != null)
				{
					return flag2;
				}
			}
			ULS.SendTraceTag(7935829U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSocial off by default; Returning default value {1} for property {0}.", new object[]
			{
				"SPSocialEnabled",
				SPSocialSwitch.sharedDefault
			});
			return SPSocialSwitch.sharedDefault;
		}

		// Token: 0x06015207 RID: 86535 RVA: 0x00823B60 File Offset: 0x00821D60
		public static bool IsEnabledOnSubscription(Guid subscriptionId, bool bypassCache = false)
		{
			if (bypassCache)
			{
				bool? value = SPSocialSwitch.GetValue(subscriptionId);
				bool flag = value == null || value.Value;
				ULS.SendTraceTag(7935830U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Bypassing cache for SPSocialEnabled flag, value = {0} for subscription {1}", new object[]
				{
					flag.ToString(),
					subscriptionId.ToString()
				});
				return flag;
			}
			bool? flag2 = null;
			bool flag3;
			try
			{
				flag2 = SPSocialSwitch.cache.GetValue(subscriptionId, false);
				if (flag2 == null)
				{
					bool valueFromSiteSubscriptionSettingsCache = YammerSwitch.GetValueFromSiteSubscriptionSettingsCache(subscriptionId);
					if (valueFromSiteSubscriptionSettingsCache)
					{
						SPSocialSwitch.SetSPSocialSwitchState(false, null);
						return false;
					}
				}
				if (flag2 == null || flag2 == null)
				{
					flag3 = true;
				}
				else
				{
					flag3 = flag2.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7935831U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSocial off by default; IsEnabled failed: {0}", new object[] { ex.ToString() });
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x06015208 RID: 86536 RVA: 0x00823C5C File Offset: 0x00821E5C
		private static void SetSPSocialSwitchState(bool enabled, SPSiteSubscription siteSubscription = null)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
			{
				return;
			}
			SPSiteSubscription spsiteSubscription = ((siteSubscription != null) ? siteSubscription : SPContext.Current.Site.SiteSubscription);
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			SPSiteSubscriptionPropertyCollection properties = local.GetProperties(spsiteSubscription);
			properties.SetValue("SPSocialEnabled", enabled);
			properties.Update();
			ULS.SendTraceTag(7935832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Changing SPSocialEnabled flag to {0} for subscription {1}", new object[]
			{
				enabled.ToString(),
				spsiteSubscription.Id.ToString()
			});
		}

		// Token: 0x06015209 RID: 86537 RVA: 0x00823CE0 File Offset: 0x00821EE0
		[ClientCallable(IsBeta = true)]
		public static bool IsFollowingFeatureEnabled()
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext != null)
			{
				SPWeb web = spcontext.Web;
				if (web != null && web.Features != null)
				{
					bool flag = web.Features[SPSocialSwitch.FollowingContentFeatureGuid] != null;
					return flag && SPSocialSwitch.IsEnabled;
				}
			}
			return SPSocialSwitch.IsEnabled;
		}

		// Token: 0x170064D2 RID: 25810
		// (get) Token: 0x0601520A RID: 86538 RVA: 0x00823D30 File Offset: 0x00821F30
		public static bool IsEnabled
		{
			get
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
				{
					return true;
				}
				SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = null;
				if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
				{
					spsiteSubscriptionIdentifier = SPContext.Current.SiteSubscription.Id;
				}
				else if (SPServiceContext.Current != null)
				{
					spsiteSubscriptionIdentifier = SPServiceContext.Current.SiteSubscriptionId;
				}
				return spsiteSubscriptionIdentifier == null || SPSocialSwitch.IsEnabledOnSubscription(spsiteSubscriptionIdentifier.Id, false);
			}
		}

		// Token: 0x0601520B RID: 86539 RVA: 0x00823DA4 File Offset: 0x00821FA4
		public static bool RegisterEnabledStateClientScript(Page currentPage)
		{
			if (currentPage != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, " IsSPSocialSwitchEnabled = function() {{ return {0}; }};", new object[] { SPSocialSwitch.IsEnabled ? "true" : "false" });
				SPPageContentManager.RegisterStartupScript(currentPage, typeof(SPSocialSwitch), "SPSocialSwitch.RegisterEnabledStateClientScript", text);
			}
			return SPSocialSwitch.IsEnabled;
		}

		// Token: 0x0601520C RID: 86540 RVA: 0x00823DFD File Offset: 0x00821FFD
		public static void Enable(SPSiteSubscription siteSubscription = null)
		{
			SPSocialSwitch.SetSPSocialSwitchState(true, siteSubscription);
		}

		// Token: 0x0601520D RID: 86541 RVA: 0x00823E06 File Offset: 0x00822006
		public static void Disable(SPSiteSubscription siteSubscription = null)
		{
			SPSocialSwitch.SetSPSocialSwitchState(false, siteSubscription);
		}

		// Token: 0x0400DBF5 RID: 56309
		private const string IsEnabledName = "SPSocialEnabled";

		// Token: 0x0400DBF6 RID: 56310
		private const int CacheDuration = 5;

		// Token: 0x0400DBF7 RID: 56311
		private const string EnabledStateClientScriptFormat = " IsSPSocialSwitchEnabled = function() {{ return {0}; }};";

		// Token: 0x0400DBF8 RID: 56312
		private static readonly bool? sharedDefault = null;

		// Token: 0x0400DBF9 RID: 56313
		private static readonly Guid FollowingContentFeatureGuid = Guid.Parse("A7A2793E-67CD-4dc1-9FD0-43F61581207A");

		// Token: 0x0400DBFA RID: 56314
		private static readonly SPAsyncCache<Guid, bool?> cache = new SPAsyncCache<Guid, bool?>("SPSocialSwitchCache", new SPAsyncCache<Guid, bool?>.RefreshCallback(SPSocialSwitch.GetValue))
		{
			CacheDuration = new TimeSpan(0, 5, 0)
		};
	}
}
