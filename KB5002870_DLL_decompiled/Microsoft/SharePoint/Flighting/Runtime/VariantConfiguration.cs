using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class VariantConfiguration
{
	private static IVariantConfigurationHandler CurrentVariantConfiguration;

	private static object InitializationLock;

	private static bool IsInitializing;

	private static readonly Guid FlightelemetryKillSwitch;

	static VariantConfiguration()
	{
		CurrentVariantConfiguration = null;
		InitializationLock = new object();
		IsInitializing = false;
		FlightelemetryKillSwitch = new Guid("a252cbe9-4be6-4556-bc58-462c4b3c413c");
		try
		{
			EnsureInitialized();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8741342u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} VariantConfiguration static constructor failed. Message:{1}\t StackTrack:{2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
		}
	}

	public static VariantConfigurationSnapshot GetNewSnapshot(params KeyValuePair<string, string>[] context)
	{
		return GetNewSnapshot(null, context);
	}

	public static VariantConfigurationSnapshot GetNewSnapshot(KeyValuePair<string, string>[] context, params KeyValuePair<string, string>[] extraContext)
	{
		try
		{
			EnsureInitialized();
			return CurrentVariantConfiguration.GetNewSnapshot(context, extraContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5911445u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get new snapshot from CurrentVariantConfiguration. Message:{0}\tStackTrack:{1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public static VariantConfigurationSnapshot GetGlobalSnapshot()
	{
		try
		{
			EnsureInitialized();
			return CurrentVariantConfiguration.GetGlobalSnapshot();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836450u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get global snapshot from CurrentVariantConfiguration. Message:{0}\tStackTrack:{1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public static VariantConfigurationSnapshot GetDefaultSnapshot(SPContext spContext)
	{
		try
		{
			EnsureInitialized();
			return CurrentVariantConfiguration.GetDefaultSnapshot(spContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836451u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get default snapshot from CurrentVariantConfiguration. Message:{0}\tStackTrack:{1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId)
	{
		return IsExpFeatureToggleEnabled(spContext, featureId, (KeyValuePair<string, string>[])null);
	}

	public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, string flightName)
	{
		return IsExpFeatureToggleEnabled(spContext, featureId);
	}

	public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string> extraContext)
	{
		return IsExpFeatureToggleEnabled(spContext, featureId, new KeyValuePair<string, string>[1] { extraContext });
	}

	public static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string> extraContext, string flightName)
	{
		return IsExpFeatureToggleEnabled(spContext, featureId, new KeyValuePair<string, string>[1] { extraContext });
	}

	public static bool IsGlobalExpFeatureToggleEnabled(ExpFeatureId featureId)
	{
		try
		{
			EnsureInitialized();
			VariantConfigurationSnapshot globalSnapshot = GetGlobalSnapshot();
			if (globalSnapshot == null)
			{
				ULS.SendTraceTag(4776136u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Couldn't get snapshot for global context.");
				return false;
			}
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
			if (expFeature == null)
			{
				ULS.SendTraceTag(4776137u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Couldn't get feature toggle. FeatureID: '{0}'", featureId);
				return false;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(4776138u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Got feature toggle. FeatureID: '{0}', Toggle: '{1}'", featureId, expFeature.Enabled);
			}
			return expFeature.Enabled;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5911448u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to check global feature toggle for {0} due to exception. Message: {1}\tStackTrace: {2}", featureId, ex.Message, ex.StackTrace);
		}
		return false;
	}

	public static bool IsGlobalExpFeatureToggleEnabled(ExpFeatureId featureId, string flightName)
	{
		return IsGlobalExpFeatureToggleEnabled(featureId);
	}

	public static string GetActiveFlight(SPContext spContext, ExpFeatureId featureId)
	{
		try
		{
			EnsureInitialized();
			IExpFeatureToggle expFeature = GetExpFeature<IExpFeatureToggle>(spContext, featureId, new KeyValuePair<string, string>[0]);
			if (expFeature == null)
			{
				ULS.SendTraceTag(6381762u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get active flight for feature {0} because feature is null", featureId);
				return string.Empty;
			}
			FlightHelper.LogActiveFlight(featureId, expFeature);
			return expFeature.ActiveFlight;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5911447u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get active flight for feature {0} due to exception. Message: {1}\tStackTrace: {2}", featureId, ex.Message, ex.StackTrace);
		}
		return string.Empty;
	}

	public static T GetExpFeature<T>(SPContext spContext, ExpFeatureId featureId, params KeyValuePair<string, string>[] extraContext) where T : class, IExpFeature
	{
		try
		{
			EnsureInitialized();
			return CurrentVariantConfiguration.GetExpFeature<T>(spContext, featureId, extraContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836480u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get expFeature. featureId:{0}\t Message:{1}\tStackTrace:{2}", featureId, ex.Message, ex.StackTrace);
		}
		return null;
	}

	public static void LogActiveFlight(ExpFeatureId featureId, string activeFlight)
	{
		FlightHelper.LogActiveFlight(featureId, activeFlight);
	}

	public static KeyValuePair<string, string>[] GetDefaultContext(SPContext spContext)
	{
		try
		{
			EnsureInitialized();
			return FlightContext.GetKeyValuePairs(spContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5911450u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get default context due to exception. Message: {0}\tStackTrace: {1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public static KeyValuePair<string, string>[] GetGlobalContext()
	{
		try
		{
			EnsureInitialized();
			return FlightContext.GetKeyValuePairs();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5911451u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to get global context due to exception. Message: {0}\tStackTrace:{1}", ex.Message, ex.StackTrace);
		}
		return null;
	}

	public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, SPSiteSubscription subscription)
	{
		bool flag = false;
		try
		{
			if (subscription == null)
			{
				ULS.SendTraceTag(22856403u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsExpFeatureEnabled For Subscription received a null or empty subscription. Feature: '{0}'.", featureId);
			}
			else
			{
				using (new SPMonitoredScope("IsExpFeatureToggleEnabled"))
				{
					if (SPGlobal.IsSPO)
					{
						List<KeyValuePair<string, string>> list = FlightContext.GetFarmContext().ToList();
						list.Add(new KeyValuePair<string, string>("tenant", subscription.Id.ToString()));
						VariantConfigurationSnapshot newSnapshot = GetNewSnapshot(list.ToArray());
						IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
						flag = expFeature.Enabled;
					}
					else
					{
						KeyValuePair<string, string> keyValuePair = default(KeyValuePair<string, string>);
						VariantConfigurationSnapshot newSnapshot2 = GetNewSnapshot(keyValuePair);
						IExpFeatureToggle expFeature2 = newSnapshot2.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
						flag = expFeature2.Enabled;
					}
				}
			}
			ULS.SendTraceTag(22856404u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsExpFeatureEnabled For Subscription checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", featureId, subscription.Id, flag);
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(22856405u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsExpFeatureEnabled For Subscription caught an exception checking flight status for Subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", featureId, (subscription == null) ? "Null" : subscription.Id.ToString(), ex);
		}
		return flag;
	}

	public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, SPSiteSubscription subscription, string flightName)
	{
		return IsExpFeatureToggleEnabled(featureId, subscription);
	}

	public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, Guid subscriptionId)
	{
		bool flag = false;
		try
		{
			using (new SPMonitoredScope("IsExpFeatureToggleEnabled"))
			{
				if (SPGlobal.IsSPO)
				{
					List<KeyValuePair<string, string>> list = FlightContext.GetFarmContext().ToList();
					list.Add(new KeyValuePair<string, string>("tenant", subscriptionId.ToString()));
					VariantConfigurationSnapshot newSnapshot = GetNewSnapshot(list.ToArray());
					IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
					flag = expFeature.Enabled;
				}
				else
				{
					KeyValuePair<string, string> keyValuePair = default(KeyValuePair<string, string>);
					VariantConfigurationSnapshot newSnapshot2 = GetNewSnapshot(keyValuePair);
					IExpFeatureToggle expFeature2 = newSnapshot2.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
					flag = expFeature2.Enabled;
				}
			}
			ULS.SendTraceTag(22856406u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "IsExpFeatureEnabled For SubscriptionId checked flight status for a Subscription. Feature: '{0}', Subscription: '{1}', Enabled: '{2}'.", featureId, subscriptionId, flag);
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(22856407u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "IsExpFeatureEnabled For SubscriptionId caught an exception checking flight status for subscription. Feature: '{0}', Subscription: '{1}', Exception: '{2}'.", featureId, subscriptionId, ex);
		}
		return flag;
	}

	public static bool IsExpFeatureToggleEnabled(ExpFeatureId featureId, Guid subscriptionId, string flightName)
	{
		return IsExpFeatureToggleEnabled(featureId, subscriptionId);
	}

	internal static bool Refresh()
	{
		try
		{
			return CurrentVariantConfiguration.Refresh();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5838340u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Exception to refresh variant configuration. Message: {0}\tStackTrace: {1}", ex.Message, ex.StackTrace);
		}
		return false;
	}

	private static void EnsureInitialized()
	{
		if (CurrentVariantConfiguration != null)
		{
			return;
		}
		using (new SPLoggingLockTag(18667151u, InitializationLock))
		{
			if (CurrentVariantConfiguration != null)
			{
				return;
			}
			if (IsInitializing)
			{
				ULS.SendTraceTag(8722396u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Flighting initialization is already in progress, return directly to avoid infinite recurrsion. StackTrace: {1}", FlightHelper.GetCurrentAppDomain(), new StackTrace(fNeedFileInfo: true).ToString());
				return;
			}
			using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18667152u), ULSCat.msoulscat_WSS_Flighting, TraceSeverity.Medium, "Initializing flighting CurrentVariantConfiguration.", new SPCPUCycleCounter()))
			{
				try
				{
					ULS.SendTraceTag(8722397u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Flighting initialization started", FlightHelper.GetCurrentAppDomain());
					IsInitializing = true;
					SPFarm local = SPFarm.Local;
					if (local == null)
					{
						ULS.SendTraceTag(18903130u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFarm is NULL, use flighting OnPrem NoFarm", FlightHelper.GetCurrentAppDomain());
						CurrentVariantConfiguration = VariantConfigurationOnPremNoFarm.Instance;
					}
					else
					{
						ULS.SendTraceTag(6836448u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} EnableFlighting is not set, use flighting OnPrem", FlightHelper.GetCurrentAppDomain());
						CurrentVariantConfiguration = VariantConfigurationOnPrem.Instance;
					}
					ULS.SendTraceTag(8722398u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Flighting initialization finished successfully", FlightHelper.GetCurrentAppDomain());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8722399u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "{0} Flighiting initialization failed. Message:{1}\t StackTrack:{2}", FlightHelper.GetCurrentAppDomain(), ex.Message, ex.StackTrace);
					CurrentVariantConfiguration = null;
					throw;
				}
				finally
				{
					IsInitializing = false;
				}
			}
		}
	}

	private static bool IsExpFeatureToggleEnabled(SPContext spContext, ExpFeatureId featureId, KeyValuePair<string, string>[] extraContext)
	{
		try
		{
			EnsureInitialized();
			return CurrentVariantConfiguration.IsExpFeatureToggleEnabled(spContext, featureId, extraContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6836481u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Failed to run IsExpFeatureToggleEnabaled. featureId:{0}\t Message:{1}\t StackTrack:{2}", featureId, ex.Message, ex.StackTrace);
		}
		return false;
	}
}
