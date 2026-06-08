using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001ABB RID: 6843
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class VariantConfiguration
	{
		// Token: 0x0601116B RID: 69995 RVA: 0x0069DF04 File Offset: 0x0069C104
		static VariantConfiguration()
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8741342U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} VariantConfiguration static constructor failed. Message:{1}\t StackTrack:{2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					ex.Message,
					ex.StackTrace
				});
			}
		}

		// Token: 0x0601116C RID: 69996 RVA: 0x0069DF88 File Offset: 0x0069C188
		public static VariantConfigurationSnapshot GetNewSnapshot(params KeyValuePair<string, string>[] context)
		{
			return VariantConfiguration.GetNewSnapshot(null, context);
		}

		// Token: 0x0601116D RID: 69997 RVA: 0x0069DF94 File Offset: 0x0069C194
		public static VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return VariantConfiguration.CurrentVariantConfiguration.GetNewSnapshot(context, extraContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5911445U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get new snapshot from CurrentVariantConfiguration. Message:{0}\tStackTrack:{1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x0601116E RID: 69998 RVA: 0x0069DFFC File Offset: 0x0069C1FC
		public static VariantConfigurationSnapshot GetGlobalSnapshot()
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return VariantConfiguration.CurrentVariantConfiguration.GetGlobalSnapshot();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836450U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get global snapshot from CurrentVariantConfiguration. Message:{0}\tStackTrack:{1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x0601116F RID: 69999 RVA: 0x0069E064 File Offset: 0x0069C264
		public static VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return VariantConfiguration.CurrentVariantConfiguration.GetDefaultSnapshot(spContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836451U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get default snapshot from CurrentVariantConfiguration. Message:{0}\tStackTrack:{1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x06011170 RID: 70000 RVA: 0x0069E0CC File Offset: 0x0069C2CC
		public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId, null);
		}

		// Token: 0x06011171 RID: 70001 RVA: 0x0069E0D6 File Offset: 0x0069C2D6
		public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, string flightName)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId);
		}

		// Token: 0x06011172 RID: 70002 RVA: 0x0069E0E0 File Offset: 0x0069C2E0
		public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string> extraContext)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId, new KeyValuePair<string, string>[] { extraContext });
		}

		// Token: 0x06011173 RID: 70003 RVA: 0x0069E10C File Offset: 0x0069C30C
		public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string> extraContext, string flightName)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId, new KeyValuePair<string, string>[] { extraContext });
		}

		// Token: 0x06011174 RID: 70004 RVA: 0x0069E138 File Offset: 0x0069C338
		public static bool IsGlobalExpFeatureToggleEnabled(ExpFeatureId featureId)
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				if (globalSnapshot == null)
				{
					ULS.SendTraceTag(4776136U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Couldn't get snapshot for global context.");
					return false;
				}
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
				if (expFeature == null)
				{
					ULS.SendTraceTag(4776137U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Couldn't get feature toggle. FeatureID: '{0}'", new object[] { featureId });
					return false;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(4776138U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Got feature toggle. FeatureID: '{0}', Toggle: '{1}'", new object[] { featureId, expFeature.Enabled });
				}
				return expFeature.Enabled;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5911448U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to check global feature toggle for {0} due to exception. Message: {1}\tStackTrace: {2}", new object[] { featureId, ex.Message, ex.StackTrace });
			}
			return false;
		}

		// Token: 0x06011175 RID: 70005 RVA: 0x0069E258 File Offset: 0x0069C458
		public static bool IsGlobalExpFeatureToggleEnabled(ExpFeatureId featureId, string flightName)
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
		}

		// Token: 0x06011176 RID: 70006 RVA: 0x0069E260 File Offset: 0x0069C460
		public static string GetActiveFlight(SPContext spContext, ExpFeatureId featureId)
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				IExpFeatureToggle expFeature = VariantConfiguration.GetExpFeature<IExpFeatureToggle>(spContext, featureId, new KeyValuePair<string, string>[0]);
				if (expFeature == null)
				{
					ULS.SendTraceTag(6381762U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get active flight for feature {0} because feature is null", new object[] { featureId });
					return string.Empty;
				}
				FlightHelper.LogActiveFlight(featureId, expFeature);
				return expFeature.ActiveFlight;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5911447U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get active flight for feature {0} due to exception. Message: {1}\tStackTrace: {2}", new object[] { featureId, ex.Message, ex.StackTrace });
			}
			return string.Empty;
		}

		// Token: 0x06011177 RID: 70007 RVA: 0x0069E31C File Offset: 0x0069C51C
		public static T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return VariantConfiguration.CurrentVariantConfiguration.GetExpFeature<T>(spContext, featureId, extraContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836480U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get expFeature. featureId:{0}\t Message:{1}\tStackTrace:{2}", new object[] { featureId, ex.Message, ex.StackTrace });
			}
			return default(T);
		}

		// Token: 0x06011178 RID: 70008 RVA: 0x0069E398 File Offset: 0x0069C598
		public static void LogActiveFlight(ExpFeatureId featureId, string activeFlight)
		{
			FlightHelper.LogActiveFlight(featureId, activeFlight);
		}

		// Token: 0x06011179 RID: 70009 RVA: 0x0069E3A4 File Offset: 0x0069C5A4
		public static KeyValuePair<string, string>[] GetDefaultContext(SPContext spContext)
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return FlightContext.GetKeyValuePairs(spContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5911450U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get default context due to exception. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x0601117A RID: 70010 RVA: 0x0069E408 File Offset: 0x0069C608
		public static KeyValuePair<string, string>[] GetGlobalContext()
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return FlightContext.GetKeyValuePairs(null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5911451U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get global context due to exception. Message: {0}\tStackTrace:{1}", new object[] { ex.Message, ex.StackTrace });
			}
			return null;
		}

		// Token: 0x0601117B RID: 70011 RVA: 0x0069E46C File Offset: 0x0069C66C
		public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, SPSiteSubscription subscription)
		{
			bool flag = false;
			try
			{
				if (subscription == null)
				{
					ULS.SendTraceTag(22856403U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsExpFeatureEnabled For Subscription received a null or empty subscription. Feature: '{0}'.", new object[] { featureId });
				}
				else
				{
					using (new SPMonitoredScope("IsExpFeatureToggleEnabled"))
					{
						if (SPGlobal.IsSPO)
						{
							List<KeyValuePair<string, string>> list = FlightContext.GetFarmContext().ToList<KeyValuePair<string, string>>();
							list.Add(new KeyValuePair<string, string>("tenant", subscription.Id.ToString()));
							VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(list.ToArray());
							IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
							flag = expFeature.Enabled;
						}
						else
						{
							VariantConfigurationSnapshot newSnapshot2 = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[] { default(KeyValuePair<string, string>) });
							IExpFeatureToggle expFeature2 = newSnapshot2.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
							flag = expFeature2.Enabled;
						}
					}
				}
				ULS.SendTraceTag(22856404U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsExpFeatureEnabled For Subscription checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", new object[] { featureId, subscription.Id, flag });
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22856405U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsExpFeatureEnabled For Subscription caught an exception checking flight status for Subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", new object[]
				{
					featureId,
					(subscription == null) ? "Null" : subscription.Id.ToString(),
					ex
				});
			}
			return flag;
		}

		// Token: 0x0601117C RID: 70012 RVA: 0x0069E61C File Offset: 0x0069C81C
		public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, SPSiteSubscription subscription, string flightName)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(featureId, subscription);
		}

		// Token: 0x0601117D RID: 70013 RVA: 0x0069E628 File Offset: 0x0069C828
		public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, Guid subscriptionId)
		{
			bool flag = false;
			try
			{
				using (new SPMonitoredScope("IsExpFeatureToggleEnabled"))
				{
					if (SPGlobal.IsSPO)
					{
						List<KeyValuePair<string, string>> list = FlightContext.GetFarmContext().ToList<KeyValuePair<string, string>>();
						list.Add(new KeyValuePair<string, string>("tenant", subscriptionId.ToString()));
						VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(list.ToArray());
						IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
						flag = expFeature.Enabled;
					}
					else
					{
						VariantConfigurationSnapshot newSnapshot2 = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[] { default(KeyValuePair<string, string>) });
						IExpFeatureToggle expFeature2 = newSnapshot2.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
						flag = expFeature2.Enabled;
					}
				}
				ULS.SendTraceTag(22856406U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsExpFeatureEnabled For SubscriptionId checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", new object[] { featureId, subscriptionId, flag });
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(22856407U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsExpFeatureEnabled For SubscriptionId caught an exception checking flight status for subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", new object[] { featureId, subscriptionId, ex });
			}
			return flag;
		}

		// Token: 0x0601117E RID: 70014 RVA: 0x0069E780 File Offset: 0x0069C980
		public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, Guid subscriptionId, string flightName)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(featureId, subscriptionId);
		}

		// Token: 0x0601117F RID: 70015 RVA: 0x0069E78C File Offset: 0x0069C98C
		internal static bool Refresh()
		{
			try
			{
				return VariantConfiguration.CurrentVariantConfiguration.Refresh();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5838340U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Exception to refresh variant configuration. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
			return false;
		}

		// Token: 0x06011180 RID: 70016 RVA: 0x0069E7EC File Offset: 0x0069C9EC
		private static void EnsureInitialized()
		{
			if (VariantConfiguration.CurrentVariantConfiguration != null)
			{
				return;
			}
			using (new SPLoggingLockTag(18667151U, VariantConfiguration.InitializationLock))
			{
				if (VariantConfiguration.CurrentVariantConfiguration == null)
				{
					if (VariantConfiguration.IsInitializing)
					{
						ULS.SendTraceTag(8722396U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Flighting initialization is already in progress, return directly to avoid infinite recurrsion. StackTrace: {1}", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							new StackTrace(true).ToString()
						});
					}
					else
					{
						using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667152U), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Initializing flighting CurrentVariantConfiguration.", new ISPScopedPerformanceMonitor[]
						{
							new SPCPUCycleCounter()
						}))
						{
							try
							{
								ULS.SendTraceTag(8722397U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Flighting initialization started", new object[] { FlightHelper.GetCurrentAppDomain() });
								VariantConfiguration.IsInitializing = true;
								SPFarm local = SPFarm.Local;
								if (local == null)
								{
									ULS.SendTraceTag(18903130U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFarm is NULL, use flighting OnPrem NoFarm", new object[] { FlightHelper.GetCurrentAppDomain() });
									VariantConfiguration.CurrentVariantConfiguration = VariantConfigurationOnPremNoFarm.Instance;
								}
								else
								{
									ULS.SendTraceTag(6836448U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} EnableFlighting is not set, use flighting OnPrem", new object[] { FlightHelper.GetCurrentAppDomain() });
									VariantConfiguration.CurrentVariantConfiguration = VariantConfigurationOnPrem.Instance;
								}
								ULS.SendTraceTag(8722398U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Flighting initialization finished successfully", new object[] { FlightHelper.GetCurrentAppDomain() });
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(8722399U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Flighiting initialization failed. Message:{1}\t StackTrack:{2}", new object[]
								{
									FlightHelper.GetCurrentAppDomain(),
									ex.Message,
									ex.StackTrace
								});
								VariantConfiguration.CurrentVariantConfiguration = null;
								throw;
							}
							finally
							{
								VariantConfiguration.IsInitializing = false;
							}
						}
					}
				}
			}
		}

		// Token: 0x06011181 RID: 70017 RVA: 0x0069EA2C File Offset: 0x0069CC2C
		private static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
		{
			try
			{
				VariantConfiguration.EnsureInitialized();
				return VariantConfiguration.CurrentVariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId, extraContext);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6836481U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to run IsExpFeatureToggleEnabaled. featureId:{0}\t Message:{1}\t StackTrack:{2}", new object[] { featureId, ex.Message, ex.StackTrace });
			}
			return false;
		}

		// Token: 0x0400AF17 RID: 44823
		private static IVariantConfigurationHandler CurrentVariantConfiguration = null;

		// Token: 0x0400AF18 RID: 44824
		private static object InitializationLock = new object();

		// Token: 0x0400AF19 RID: 44825
		private static bool IsInitializing = false;

		// Token: 0x0400AF1A RID: 44826
		private static readonly Guid FlightelemetryKillSwitch = new Guid("a252cbe9-4be6-4556-bc58-462c4b3c413c");
	}
}
