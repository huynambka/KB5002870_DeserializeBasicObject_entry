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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002193 RID: 8595
	public static class YammerSwitch
	{
		// Token: 0x170064CF RID: 25807
		// (get) Token: 0x060151FA RID: 86522 RVA: 0x008232AC File Offset: 0x008214AC
		public static bool Disabled
		{
			get
			{
				if (YammerSwitch.disabled == null)
				{
					try
					{
						SPFarm local = SPFarm.Local;
						if (local == null)
						{
							YammerSwitch.disabled = new bool?(false);
							return false;
						}
						object obj = local.Properties["YammerDisabled"];
						YammerSwitch.disabled = new bool?(obj != null && (bool)obj);
						Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990287U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Verbose, "Yammer Integration; YammerSwitch.Disabled; farm property {0}={1}", new object[]
						{
							"YammerDisabled",
							YammerSwitch.disabled
						});
					}
					catch (Exception ex)
					{
						YammerSwitch.disabled = new bool?(false);
						Microsoft.SharePoint.Diagnostics.ULS.SendExceptionTag(3990288U, ULSCatBase.msoulscat_Unknown, ex, "Yammer Integration; Failed to read Yammer farm property '{0}'", new object[] { "YammerDisabled" });
					}
				}
				return YammerSwitch.disabled.Value;
			}
		}

		// Token: 0x060151FB RID: 86523 RVA: 0x00823398 File Offset: 0x00821598
		private static SPSiteSubscriptionSettings GetSubscriptionSettings(Guid id)
		{
			SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(id);
			return SPSiteSubscriptionSettings.GetSettings(spsiteSubscriptionIdentifier);
		}

		// Token: 0x060151FC RID: 86524 RVA: 0x008235A8 File Offset: 0x008217A8
		private static bool GetValueFromFbi(Guid id)
		{
			Task<bool> task = Task<bool>.Factory.StartNew(delegate
			{
				bool flag2;
				try
				{
					DirectorySessionOptions directorySessionOptions = DirectorySessionOptions.None;
					DirectorySession directorySession = new DirectorySession(directorySessionOptions);
					Tenant tenant = directorySession.GetTenant(new TenantRequestSchema
					{
						Properties = { Tenant.BuiltInSchema.Properties.AssignedPlans }
					});
					if (tenant.AssignedPlans != null && tenant.AssignedPlans.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						bool flag = false;
						foreach (AssignedPlan assignedPlan in tenant.AssignedPlans)
						{
							if (assignedPlan != null && assignedPlan.Service != null && assignedPlan.CapabilityStatus != null)
							{
								stringBuilder.Append(string.Format("{0}:{1}, ", assignedPlan.Service, assignedPlan.CapabilityStatus));
								if (assignedPlan.Service.Equals("YammerEnterprise", StringComparison.InvariantCultureIgnoreCase) && assignedPlan.CapabilityStatus.Equals("Enabled", StringComparison.InvariantCultureIgnoreCase))
								{
									flag = true;
									break;
								}
							}
						}
						Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(8258716U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Medium, "Yammer Integration; YammerEnabled={0} Assigned Plans and status for tenant {1} [{2}]", new object[]
						{
							flag,
							id,
							stringBuilder.ToString()
						});
						flag2 = flag;
					}
					else
					{
						Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(8258717U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Unexpected, "Yammer Integration; Tenant {0} doesn't have any assigned plans", new object[] { id });
						flag2 = false;
					}
				}
				catch (Exception ex)
				{
					Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(16848547U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Unexpected, "Failed to get assigned plans for Tenant {0} with exception {1} {2}", new object[] { id, ex.Message, ex.StackTrace });
					flag2 = false;
				}
				return flag2;
			});
			task.Wait(1000);
			if (!task.IsCompleted)
			{
				throw new TimeoutException(string.Format("Call to FBI took longer than {0} milliseconds", 1000));
			}
			return task.Result;
		}

		// Token: 0x060151FD RID: 86525 RVA: 0x00823610 File Offset: 0x00821810
		internal static bool GetValueFromSiteSubscriptionSettingsCache(Guid id)
		{
			bool flag = false;
			try
			{
				flag = SPContext.Current.Web.SiteSubscriptionSettingsCache.IsYammerEnabled;
			}
			catch (Exception ex)
			{
				Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(9266780U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Unexpected, "Yammer Integration; GetValueFromSiteSubscriptionSettingsCache failed: {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x060151FE RID: 86526 RVA: 0x00823670 File Offset: 0x00821870
		internal static Tuple<bool?, DateTime?> GetValueFromSiteSubscriptionSettings(Guid id)
		{
			SPSiteSubscriptionSettings subscriptionSettings = YammerSwitch.GetSubscriptionSettings(id);
			if (subscriptionSettings != null)
			{
				bool flag;
				if (subscriptionSettings.TryGetProperty("YammerEnabled", out flag))
				{
					DateTime dateTime2;
					DateTime? dateTime = (subscriptionSettings.TryGetProperty("YammerSwitchEffective", out dateTime2) ? new DateTime?(dateTime2) : null);
					Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990290U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Verbose, "Yammer Integration; YammerSwitch.GetValue; tenant={0}; {1}={{{2},{3}}}", new object[] { id, "YammerEnabled", flag, dateTime });
					return new Tuple<bool?, DateTime?>(new bool?(flag), dateTime);
				}
			}
			else
			{
				Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990291U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Verbose, "Yammer Integration; GetValue couldn't get the site subscription settings", new object[0]);
			}
			return YammerSwitch.sharedDefault;
		}

		// Token: 0x060151FF RID: 86527 RVA: 0x0082372C File Offset: 0x0082192C
		private static Tuple<bool?, DateTime?> GetValue(Guid id)
		{
			if (YammerSwitch.Disabled)
			{
				Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990289U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Verbose, "Yammer Integration; Farm property {0} is true. Returning false.", new object[] { "YammerDisabled" });
				return YammerSwitch.sharedDefault;
			}
			try
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
				{
					return new Tuple<bool?, DateTime?>(new bool?(YammerSwitch.GetValueFromFbi(id)), new DateTime?(DateTime.Now));
				}
				return YammerSwitch.GetValueFromSiteSubscriptionSettings(id);
			}
			catch (Exception ex)
			{
				Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990292U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Unexpected, "Yammer Integration; GetValue failed: {0}", new object[] { ex.ToString() });
				Tuple<bool?, DateTime?> tuple = YammerSwitch.cache.PeekValue(id);
				if (tuple != null)
				{
					return tuple;
				}
			}
			Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990293U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Verbose, "Yammer Integration; Returning default value {1} for property {0}.", new object[]
			{
				"YammerEnabled",
				YammerSwitch.sharedDefault.Item1
			});
			return YammerSwitch.sharedDefault;
		}

		// Token: 0x06015200 RID: 86528 RVA: 0x00823828 File Offset: 0x00821A28
		internal static bool? IsEnabledOnSubscription(Guid subscriptionId)
		{
			Tuple<bool?, DateTime?> tuple = null;
			try
			{
				tuple = YammerSwitch.cache.GetValue(subscriptionId, false);
			}
			catch (Exception ex)
			{
				Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(3990294U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Unexpected, "Yammer Integration; IsEnabled failed: {0}", new object[] { ex.ToString() });
				return null;
			}
			if (tuple == null || tuple.Item1 == null)
			{
				return null;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NewsfeedOffByDefault))
			{
				return tuple.Item1;
			}
			bool flag = tuple.Item2 != null && DateTime.UtcNow < tuple.Item2.Value;
			bool? item = tuple.Item1;
			bool flag2 = flag;
			if (item == null)
			{
				return null;
			}
			return new bool?(item.GetValueOrDefault() ^ flag2);
		}

		// Token: 0x170064D0 RID: 25808
		// (get) Token: 0x06015201 RID: 86529 RVA: 0x00823920 File Offset: 0x00821B20
		public static bool IsEnabled
		{
			get
			{
				bool? isEnabledNullable = YammerSwitch.IsEnabledNullable;
				return isEnabledNullable != null && isEnabledNullable.Value;
			}
		}

		// Token: 0x170064D1 RID: 25809
		// (get) Token: 0x06015202 RID: 86530 RVA: 0x00823948 File Offset: 0x00821B48
		public static bool? IsEnabledNullable
		{
			get
			{
				SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = null;
				if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
				{
					spsiteSubscriptionIdentifier = SPContext.Current.SiteSubscription.Id;
				}
				else if (SPServiceContext.Current != null)
				{
					spsiteSubscriptionIdentifier = SPServiceContext.Current.SiteSubscriptionId;
				}
				if (spsiteSubscriptionIdentifier == null)
				{
					return null;
				}
				return YammerSwitch.IsEnabledOnSubscription(spsiteSubscriptionIdentifier.Id);
			}
		}

		// Token: 0x06015203 RID: 86531 RVA: 0x008239B4 File Offset: 0x00821BB4
		public static bool RegisterEnabledStateClientScript(Page currentPage)
		{
			if (currentPage != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, " (function()\r\n{{\r\n    if(typeof(window.SP) == \"undefined\") window.SP = {{}};\r\n    if(typeof(window.SP.YammerSwitch) == \"undefined\") window.SP.YammerSwitch = {{}};\r\n\r\n    var ysObj = window.SP.YammerSwitch;\r\n    ysObj.IsEnabled = {0};\r\n    ysObj.TargetYammerHostName = \"www.yammer.com\";\r\n}} )(); ", new object[] { YammerSwitch.IsEnabled ? "true" : "false" });
				SPPageContentManager.RegisterClientScriptBlock(currentPage, typeof(YammerSwitch), "YammerSwitch.RegisterEnabledStateClientScript", text);
			}
			return YammerSwitch.IsEnabled;
		}

		// Token: 0x0400DBEB RID: 56299
		private const string IsDisabledName = "YammerDisabled";

		// Token: 0x0400DBEC RID: 56300
		private const string YammerPlanName = "YammerEnterprise";

		// Token: 0x0400DBED RID: 56301
		private const int TimeoutForFbiQuery = 1000;

		// Token: 0x0400DBEE RID: 56302
		internal const string IsEnabledName = "YammerEnabled";

		// Token: 0x0400DBEF RID: 56303
		private const string EffectiveName = "YammerSwitchEffective";

		// Token: 0x0400DBF0 RID: 56304
		private const int CacheDuration = 15;

		// Token: 0x0400DBF1 RID: 56305
		private const string EnabledStateClientScriptFormat = " (function()\r\n{{\r\n    if(typeof(window.SP) == \"undefined\") window.SP = {{}};\r\n    if(typeof(window.SP.YammerSwitch) == \"undefined\") window.SP.YammerSwitch = {{}};\r\n\r\n    var ysObj = window.SP.YammerSwitch;\r\n    ysObj.IsEnabled = {0};\r\n    ysObj.TargetYammerHostName = \"www.yammer.com\";\r\n}} )(); ";

		// Token: 0x0400DBF2 RID: 56306
		private static bool? disabled;

		// Token: 0x0400DBF3 RID: 56307
		private static readonly Tuple<bool?, DateTime?> sharedDefault = new Tuple<bool?, DateTime?>(null, null);

		// Token: 0x0400DBF4 RID: 56308
		private static readonly SPAsyncCache<Guid, Tuple<bool?, DateTime?>> cache = new SPAsyncCache<Guid, Tuple<bool?, DateTime?>>("YammerSwitchCache", new SPAsyncCache<Guid, Tuple<bool?, DateTime?>>.RefreshCallback(YammerSwitch.GetValue))
		{
			CacheDuration = new TimeSpan(0, 15, 0)
		};
	}
}
