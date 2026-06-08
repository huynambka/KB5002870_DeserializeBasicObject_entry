using System;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

public static class YammerSwitch
{
	private const string IsDisabledName = "YammerDisabled";

	private const string YammerPlanName = "YammerEnterprise";

	private const int TimeoutForFbiQuery = 1000;

	internal const string IsEnabledName = "YammerEnabled";

	private const string EffectiveName = "YammerSwitchEffective";

	private const int CacheDuration = 15;

	private const string EnabledStateClientScriptFormat = " (function()\r\n{{\r\n    if(typeof(window.SP) == \"undefined\") window.SP = {{}};\r\n    if(typeof(window.SP.YammerSwitch) == \"undefined\") window.SP.YammerSwitch = {{}};\r\n\r\n    var ysObj = window.SP.YammerSwitch;\r\n    ysObj.IsEnabled = {0};\r\n    ysObj.TargetYammerHostName = \"www.yammer.com\";\r\n}} )(); ";

	private static bool? disabled;

	private static readonly Tuple<bool?, DateTime?> sharedDefault = new Tuple<bool?, DateTime?>(null, null);

	private static readonly SPAsyncCache<Guid, Tuple<bool?, DateTime?>> cache = new SPAsyncCache<Guid, Tuple<bool?, DateTime?>>("YammerSwitchCache", GetValue)
	{
		CacheDuration = new TimeSpan(0, 15, 0)
	};

	public static bool Disabled
	{
		get
		{
			if (!disabled.HasValue)
			{
				try
				{
					SPFarm local = SPFarm.Local;
					if (local == null)
					{
						disabled = false;
						return false;
					}
					object obj = local.Properties["YammerDisabled"];
					disabled = obj != null && (bool)obj;
					ULS.SendTraceTag(3990287u, (ULSCat)0, (ULSTraceLevel)100, "Yammer Integration; YammerSwitch.Disabled; farm property {0}={1}", new object[2] { "YammerDisabled", disabled });
				}
				catch (Exception ex)
				{
					disabled = false;
					ULS.SendExceptionTag(3990288u, ULSCatBase.msoulscat_Unknown, ex, "Yammer Integration; Failed to read Yammer farm property '{0}'", "YammerDisabled");
				}
			}
			return disabled.Value;
		}
	}

	public static bool IsEnabled
	{
		get
		{
			bool? isEnabledNullable = IsEnabledNullable;
			if (isEnabledNullable.HasValue)
			{
				return isEnabledNullable.Value;
			}
			return false;
		}
	}

	public static bool? IsEnabledNullable
	{
		get
		{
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
				return null;
			}
			return IsEnabledOnSubscription(sPSiteSubscriptionIdentifier.Id);
		}
	}

	private static SPSiteSubscriptionSettings GetSubscriptionSettings(Guid id)
	{
		SPSiteSubscriptionIdentifier siteSubscriptionId = new SPSiteSubscriptionIdentifier(id);
		return SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId);
	}

	private static bool GetValueFromFbi(Guid id)
	{
		Task<bool> task = Task<bool>.Factory.StartNew(delegate
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Expected O, but got Unknown
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected O, but got Unknown
			try
			{
				DirectorySessionOptions val = (DirectorySessionOptions)0;
				DirectorySession val2 = new DirectorySession(val);
				TenantRequestSchema val3 = new TenantRequestSchema();
				((RequestSchema)val3).Properties.Add(Tenant.BuiltInSchema.Properties.AssignedPlans);
				Tenant tenant = val2.GetTenant(val3);
				if (tenant.AssignedPlans != null && tenant.AssignedPlans.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					bool flag = false;
					foreach (AssignedPlan assignedPlan in tenant.AssignedPlans)
					{
						if (assignedPlan != null && assignedPlan.Service != null && assignedPlan.CapabilityStatus != null)
						{
							stringBuilder.Append($"{assignedPlan.Service}:{assignedPlan.CapabilityStatus}, ");
							if (assignedPlan.Service.Equals("YammerEnterprise", StringComparison.InvariantCultureIgnoreCase) && assignedPlan.CapabilityStatus.Equals("Enabled", StringComparison.InvariantCultureIgnoreCase))
							{
								flag = true;
								break;
							}
						}
					}
					ULS.SendTraceTag(8258716u, (ULSCat)0, (ULSTraceLevel)50, "Yammer Integration; YammerEnabled={0} Assigned Plans and status for tenant {1} [{2}]", new object[3]
					{
						flag,
						id,
						stringBuilder.ToString()
					});
					return flag;
				}
				ULS.SendTraceTag(8258717u, (ULSCat)0, (ULSTraceLevel)10, "Yammer Integration; Tenant {0} doesn't have any assigned plans", new object[1] { id });
				return false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16848547u, (ULSCat)0, (ULSTraceLevel)10, "Failed to get assigned plans for Tenant {0} with exception {1} {2}", new object[3] { id, ex.Message, ex.StackTrace });
				return false;
			}
		});
		task.Wait(1000);
		if (!task.IsCompleted)
		{
			throw new TimeoutException($"Call to FBI took longer than {1000} milliseconds");
		}
		return task.Result;
	}

	internal static bool GetValueFromSiteSubscriptionSettingsCache(Guid id)
	{
		bool result = false;
		try
		{
			result = SPContext.Current.Web.SiteSubscriptionSettingsCache.IsYammerEnabled;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9266780u, (ULSCat)0, (ULSTraceLevel)10, "Yammer Integration; GetValueFromSiteSubscriptionSettingsCache failed: {0}", new object[1] { ex.ToString() });
		}
		return result;
	}

	internal static Tuple<bool?, DateTime?> GetValueFromSiteSubscriptionSettings(Guid id)
	{
		SPSiteSubscriptionSettings subscriptionSettings = GetSubscriptionSettings(id);
		if (subscriptionSettings != null)
		{
			if (subscriptionSettings.TryGetProperty("YammerEnabled", out bool value))
			{
				DateTime value2;
				DateTime? dateTime = (subscriptionSettings.TryGetProperty("YammerSwitchEffective", out value2) ? new DateTime?(value2) : ((DateTime?)null));
				ULS.SendTraceTag(3990290u, (ULSCat)0, (ULSTraceLevel)100, "Yammer Integration; YammerSwitch.GetValue; tenant={0}; {1}={{{2},{3}}}", new object[4] { id, "YammerEnabled", value, dateTime });
				return new Tuple<bool?, DateTime?>(value, dateTime);
			}
		}
		else
		{
			ULS.SendTraceTag(3990291u, (ULSCat)0, (ULSTraceLevel)100, "Yammer Integration; GetValue couldn't get the site subscription settings", new object[0]);
		}
		return sharedDefault;
	}

	private static Tuple<bool?, DateTime?> GetValue(Guid id)
	{
		if (Disabled)
		{
			ULS.SendTraceTag(3990289u, (ULSCat)0, (ULSTraceLevel)100, "Yammer Integration; Farm property {0} is true. Returning false.", new object[1] { "YammerDisabled" });
			return sharedDefault;
		}
		try
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
			{
				return new Tuple<bool?, DateTime?>(GetValueFromFbi(id), DateTime.Now);
			}
			return GetValueFromSiteSubscriptionSettings(id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3990292u, (ULSCat)0, (ULSTraceLevel)10, "Yammer Integration; GetValue failed: {0}", new object[1] { ex.ToString() });
			Tuple<bool?, DateTime?> tuple = cache.PeekValue(id);
			if (tuple != null)
			{
				return tuple;
			}
		}
		ULS.SendTraceTag(3990293u, (ULSCat)0, (ULSTraceLevel)100, "Yammer Integration; Returning default value {1} for property {0}.", new object[2] { "YammerEnabled", sharedDefault.Item1 });
		return sharedDefault;
	}

	internal static bool? IsEnabledOnSubscription(Guid subscriptionId)
	{
		Tuple<bool?, DateTime?> tuple = null;
		try
		{
			tuple = cache.GetValue(subscriptionId, asynchronous: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3990294u, (ULSCat)0, (ULSTraceLevel)10, "Yammer Integration; IsEnabled failed: {0}", new object[1] { ex.ToString() });
			return null;
		}
		if (tuple == null || !tuple.Item1.HasValue)
		{
			return null;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
		{
			return tuple.Item1;
		}
		bool num = tuple.Item2.HasValue && DateTime.UtcNow < tuple.Item2.Value;
		return tuple.Item1 ^ num;
	}

	public static bool RegisterEnabledStateClientScript(Page currentPage)
	{
		if (currentPage != null)
		{
			string script = string.Format(CultureInfo.InvariantCulture, " (function()\r\n{{\r\n    if(typeof(window.SP) == \"undefined\") window.SP = {{}};\r\n    if(typeof(window.SP.YammerSwitch) == \"undefined\") window.SP.YammerSwitch = {{}};\r\n\r\n    var ysObj = window.SP.YammerSwitch;\r\n    ysObj.IsEnabled = {0};\r\n    ysObj.TargetYammerHostName = \"www.yammer.com\";\r\n}} )(); ", new object[1] { IsEnabled ? "true" : "false" });
			SPPageContentManager.RegisterClientScriptBlock(currentPage, typeof(YammerSwitch), "YammerSwitch.RegisterEnabledStateClientScript", script);
		}
		return IsEnabled;
	}
}
