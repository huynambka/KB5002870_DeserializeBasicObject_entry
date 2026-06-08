using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

namespace Microsoft.Office.ServiceInfrastructure.Runtime;

[Export(typeof(IOsiSettings))]
[GeneratedCode("OsiSettingsWrapperGen", "16.0.10417.20114")]
public class RuntimeSettings : AOsiSettings, IRuntimeSettings, IOsiSettings
{
	private static IRuntimeSettings _instance = new RuntimeSettings();

	private IOsiSetting<int> _defaultSeverityForWatchdogFailures = new OsiClusterSpecificSetting<int>("DefaultSeverityForWatchdogFailures", "DefaultSeverityForWatchdogFailures", "The default severity to set for escalations caused by watchdog failures");

	private IOsiSetting<double> _minimumPercentageMachinesOnline = new OsiClusterSpecificSetting<double>("MinimumPercentageMachinesOnline", "MinimumPercentageMachinesOnline", "The minimum percentage of machines that should be online, otherwise an escalation will be raised.");

	private IOsiSetting<int> _defaultSeverityForLowCapacityAlert = new OsiClusterSpecificSetting<int>("DefaultSeverityForLowCapacityAlert", "DefaultSeverityForLowCapacityAlert", "The default severity to set for escalations caused by low capacity alert");

	private IOsiSetting<TimeSpan> _globalListRefreshInterval = new OsiClusterSpecificSetting<TimeSpan>("RuntimeGlobalListRefreshInterval", "GlobalListRefreshInterval", "How often the global service list is refreshed from the ServiceInstanceFinder. Consequently, the maximum time before a reported failed instance would be retried.");

	private IOsiSetting<string> _osiDeploymentId = new OsiClusterSpecificSetting<string>("OsiDeploymentId", "OsiDeploymentId", "The OSI deployment id GUID for the current deployment", brsEnabled: false);

	private IOsiSetting<string> _ulsTraceLogfilePath = new OsiBrsSetting<string>("UlsTraceLogfilePath", "UlsTraceLogfilePath", "Where the ULS files should go", "%datadir%\\Logs\\ULS", "%datadir%\\Logs\\ULS");

	private IOsiSetting<bool> _ulsDownloadErrorReportingUpdates = new OsiBrsSetting<bool>("UlsDownloadErrorReportingUpdates", "UlsDownloadErrorReportingUpdates", "Whether or not to download Error reporting updates", defaultValue: true, "true");

	private IOsiSetting<bool> _ulsWatsonEnabled = new OsiBrsSetting<bool>("UlsWatsonEnabled", "UlsWatsonEnabled", "Whether or not Watson is enabled", defaultValue: true, "true");

	private IOsiSetting<int> _ulsSessionExtractionCacheRetentionInMinutes = new OsiBrsSetting<int>("UlsSessionExtractionCacheRetentionInMinutes", "UlsSessionExtractionCacheRetentionInMinutes", "The number of minutes to keep session identifiers in memory; 0 to turn off the feature or -1 to default to the registry key setting. This feature, when enabled, listens to xmnv log statements for UserSessionId columns and prepends the value to the Correlation id of all subsequent traces within the correlation.", -1, "-1");

	private IOsiSetting<string> _ulsTraceThresholdOverride = new OsiClusterSpecificSetting<string>("UlsTraceThresholdOverride", "UlsTraceThresholdOverride", "The generic trace threshold override for ULS categories");

	private IOsiSetting<string> _ulsEventThresholdOverride = new OsiClusterSpecificSetting<string>("UlsEventThresholdOverride", "UlsEventThresholdOverride", "The generic event threshold override for ULS categories");

	private IOsiSetting<Dictionary<string, string>> _ulsTagsToPromoteOrDemote = new OsiBrsSetting<Dictionary<string, string>>("UlsTagsToPromoteOrDemote", "UlsTagsToPromoteOrDemote", "Tags that should be promoted or demoted regardless of their category level threshold.", new Dictionary<string, string>(), "<List>\n      </List>");

	private IOsiSetting<string> _ulsVersionRegistryKey = new OsiBrsSetting<string>("UlsVersionRegistryKey", "UlsVersionRegistryKey", "Registry key name that points to ULS version info", "SOFTWARE\\Microsoft\\OSI", "SOFTWARE\\Microsoft\\OSI");

	private IOsiSetting<string> _ulsVersionRegistryValue = new OsiBrsSetting<string>("UlsVersionRegistryValue", "UlsVersionRegistryValue", "Registry value name that points to ULS version info", "Version", "Version");

	private IOsiSetting<string> _ulsControlGUID = new OsiBrsSetting<string>("UlsControlGUID", "UlsControlGUID", "ETW provider ULS communicates as", "{E7752D29-8FAF-4449-8773-CDCB3F8C8E5F}", "{E7752D29-8FAF-4449-8773-CDCB3F8C8E5F}");

	private IOsiSetting<int> _ulsSqmApp = new OsiBrsSetting<int>("UlsSqmApp", "UlsSqmApp", "SQM reporting AppId", 93, "93");

	private IOsiSetting<string> _ulsStorageLocation = new OsiBrsSetting<string>("UlsStorageLocation", "UlsStorageLocation", "General storage location for ULS (not logs)", "%DATADIR%\\logs\\SQM", "%DATADIR%\\logs\\SQM");

	private IOsiSetting<bool> _ulsEventSourceConfigurationEnabled = new OsiClusterSpecificSetting<bool>("UlsEventSourceConfigurationEnabled", "UlsEventSourceConfigurationEnabled", "Determines if the environment should use the new EventSource ULS configuration. Remove when everyone can use EventSource uls.");

	private IOsiSetting<string> _commonEnvironmentName = new OsiClusterSpecificSetting<string>("CommonEnvironmentName", "CommonEnvironmentName", "The common environment name.");

	private IOsiSetting<TimeSpan> _certificateManagerExpiringCertTolerance = new OsiBrsSetting<TimeSpan>("CertificateManagerExpiringCertTolerance", "CertificateManagerExpiringCertTolerance", "Timespan before valid partner certificate's expiration, after which a warning will be logged.", new TimeSpan(8640000000000L), "10:0:0:0");

	private IOsiSetting<bool> _useRemoteServiceCallExecutorLegacy = new OsiBrsSetting<bool>("UseRemoteServiceCallExecutorLegacy", "UseRemoteServiceCallExecutorLegacy", "Used to revert to the old (legacy) implementation of the RemoteServiceAdapterBase WCF client that is used to access services such as the ImagingService, the MetricsService, the OneNoteMergeService, and the ProofingService (requires iisreset).", defaultValue: false, "False");

	private IOsiSetting<TimeSpan> _watchdogPersistentErrorTime = new OsiBrsSetting<TimeSpan>("WatchdogPersistentErrorTime", "WatchdogPersistentErrorTime", "The amount of time it takes for a watchdog error to be promoted to a repair action.", new TimeSpan(12000000000L), "0:20:0");

	private IOsiSetting<TimeSpan> _watchdogHealthTimeSpan = new OsiBrsSetting<TimeSpan>("WatchdogHealthTimeSpan", "WatchdogHealthTimeSpan", "The amount of time of the event log that should be scanned when calculating the service health status.", new TimeSpan(27000000000L), "0:45:0");

	private IOsiSetting<TimeSpan> _timerThresholdLoggerThreshold = new OsiBrsSetting<TimeSpan>("TimerThresholdLoggerThreshold", "TimerThresholdLoggerThreshold", "Time beyond which TimerThresholdLogger should log a message", new TimeSpan(10000000L), "0:0:1");

	private IOsiSetting<TimeSpan> _crlHelperSoftExpiry = new OsiBrsSetting<TimeSpan>("CrlHelperSoftExpiry", "CrlHelperSoftExpiry", "How long before a CRL should be downloaded again.", new TimeSpan(432000000000L), "12:0:0");

	private IOsiSetting<TimeSpan> _crlHelperHardExpiry = new OsiBrsSetting<TimeSpan>("CrlHelperHardExpiry", "CrlHelperHardExpiry", "How long before a CRL is declared invalid because it has been too long since it was updated.", new TimeSpan(864000000000L), "1:0:0:0");

	private IOsiSetting<TimeSpan> _crlHelperUrlFetchTimeout = new OsiBrsSetting<TimeSpan>("CrlHelperUrlFetchTimeout", "CrlHelperUrlFetchTimeout", "How long CRL operations are allowed to take before failing.", new TimeSpan(100000000L), "0:0:10");

	private IOsiSetting<bool> _isDevFabric = new OsiClusterSpecificSetting<bool>("IsDevFabric", "IsDevFabric", "Are we running in DevFabric/OneBox or the cloud?", brsEnabled: false);

	private IOsiSetting<bool> _isProduction = new OsiClusterSpecificSetting<bool>("IsProduction", "IsProduction", "Are we running in a Production environment?", brsEnabled: false);

	private IOsiSetting<string> _osiServicePoolHostName = new OsiClusterSpecificSetting<string>("OsiServicePoolHostName", "OsiServicePoolHostName", "The FQDN of this slice", brsEnabled: false);

	private IOsiSetting<bool> _serviceToServiceAuthShouldTrustPrssCerts = new OsiClusterSpecificSetting<bool>("ServiceToServiceAuthShouldTrustPrssCerts", "ServiceToServiceAuthShouldTrustPrssCerts", "Should service-to-service auth trust PRSS certificates?", brsEnabled: false);

	private IOsiSetting<bool> _healthReportingHealthAnnotationsEnabled = new OsiBrsSetting<bool>("HealthReportingHealthAnnotationsEnabled", "HealthReportingHealthAnnotationsEnabled", "Whether or not health annotations are sent to the Geneva health system.", defaultValue: true, "true");

	private IOsiSetting<bool> _healthReportingSendObserverReportEnabled = new OsiBrsSetting<bool>("HealthReportingSendObserverReportEnabled", "HealthReportingSendObserverReportEnabled", "Whether or not observer health reports are sent to the Geneva health system.", defaultValue: true, "true");

	private IOsiSetting<bool> _healthReportingSendWatchdogReportsEnabled = new OsiBrsSetting<bool>("HealthReportingSendWatchdogReportsEnabled", "HealthReportingSendWatchdogReportsEnabled", "Whether or not health reports are sent to the Geneva health system.", defaultValue: true, "true");

	private IOsiSetting<string> _monitoringAgentTenant = new OsiClusterSpecificSetting<string>("MonitoringAgentTenant", "MonitoringAgentTenant", "Monitoring Tenant name for Geneva resources.");

	public static IRuntimeSettings Instance => _instance;

	public override IEnumerable<IOsiSetting> DefinedSettings
	{
		get
		{
			yield return DefaultSeverityForWatchdogFailures;
			yield return MinimumPercentageMachinesOnline;
			yield return DefaultSeverityForLowCapacityAlert;
			yield return GlobalListRefreshInterval;
			yield return OsiDeploymentId;
			yield return UlsTraceLogfilePath;
			yield return UlsDownloadErrorReportingUpdates;
			yield return UlsWatsonEnabled;
			yield return UlsSessionExtractionCacheRetentionInMinutes;
			yield return UlsTraceThresholdOverride;
			yield return UlsEventThresholdOverride;
			yield return UlsTagsToPromoteOrDemote;
			yield return UlsVersionRegistryKey;
			yield return UlsVersionRegistryValue;
			yield return UlsControlGUID;
			yield return UlsSqmApp;
			yield return UlsStorageLocation;
			yield return UlsEventSourceConfigurationEnabled;
			yield return CommonEnvironmentName;
			yield return CertificateManagerExpiringCertTolerance;
			yield return UseRemoteServiceCallExecutorLegacy;
			yield return WatchdogPersistentErrorTime;
			yield return WatchdogHealthTimeSpan;
			yield return TimerThresholdLoggerThreshold;
			yield return CrlHelperSoftExpiry;
			yield return CrlHelperHardExpiry;
			yield return CrlHelperUrlFetchTimeout;
			yield return IsDevFabric;
			yield return IsProduction;
			yield return OsiServicePoolHostName;
			yield return ServiceToServiceAuthShouldTrustPrssCerts;
			yield return HealthReportingHealthAnnotationsEnabled;
			yield return HealthReportingSendObserverReportEnabled;
			yield return HealthReportingSendWatchdogReportsEnabled;
			yield return MonitoringAgentTenant;
		}
	}

	public virtual IOsiSetting<int> DefaultSeverityForWatchdogFailures => _defaultSeverityForWatchdogFailures;

	public virtual IOsiSetting<double> MinimumPercentageMachinesOnline => _minimumPercentageMachinesOnline;

	public virtual IOsiSetting<int> DefaultSeverityForLowCapacityAlert => _defaultSeverityForLowCapacityAlert;

	public virtual IOsiSetting<TimeSpan> GlobalListRefreshInterval => _globalListRefreshInterval;

	public virtual IOsiSetting<string> OsiDeploymentId => _osiDeploymentId;

	public virtual IOsiSetting<string> UlsTraceLogfilePath => _ulsTraceLogfilePath;

	public virtual IOsiSetting<bool> UlsDownloadErrorReportingUpdates => _ulsDownloadErrorReportingUpdates;

	public virtual IOsiSetting<bool> UlsWatsonEnabled => _ulsWatsonEnabled;

	public virtual IOsiSetting<int> UlsSessionExtractionCacheRetentionInMinutes => _ulsSessionExtractionCacheRetentionInMinutes;

	public virtual IOsiSetting<string> UlsTraceThresholdOverride => _ulsTraceThresholdOverride;

	public virtual IOsiSetting<string> UlsEventThresholdOverride => _ulsEventThresholdOverride;

	public virtual IOsiSetting<Dictionary<string, string>> UlsTagsToPromoteOrDemote => _ulsTagsToPromoteOrDemote;

	public virtual IOsiSetting<string> UlsVersionRegistryKey => _ulsVersionRegistryKey;

	public virtual IOsiSetting<string> UlsVersionRegistryValue => _ulsVersionRegistryValue;

	public virtual IOsiSetting<string> UlsControlGUID => _ulsControlGUID;

	public virtual IOsiSetting<int> UlsSqmApp => _ulsSqmApp;

	public virtual IOsiSetting<string> UlsStorageLocation => _ulsStorageLocation;

	public virtual IOsiSetting<bool> UlsEventSourceConfigurationEnabled => _ulsEventSourceConfigurationEnabled;

	public virtual IOsiSetting<string> CommonEnvironmentName => _commonEnvironmentName;

	public virtual IOsiSetting<TimeSpan> CertificateManagerExpiringCertTolerance => _certificateManagerExpiringCertTolerance;

	public virtual IOsiSetting<bool> UseRemoteServiceCallExecutorLegacy => _useRemoteServiceCallExecutorLegacy;

	public virtual IOsiSetting<TimeSpan> WatchdogPersistentErrorTime => _watchdogPersistentErrorTime;

	public virtual IOsiSetting<TimeSpan> WatchdogHealthTimeSpan => _watchdogHealthTimeSpan;

	public virtual IOsiSetting<TimeSpan> TimerThresholdLoggerThreshold => _timerThresholdLoggerThreshold;

	public virtual IOsiSetting<TimeSpan> CrlHelperSoftExpiry => _crlHelperSoftExpiry;

	public virtual IOsiSetting<TimeSpan> CrlHelperHardExpiry => _crlHelperHardExpiry;

	public virtual IOsiSetting<TimeSpan> CrlHelperUrlFetchTimeout => _crlHelperUrlFetchTimeout;

	public virtual IOsiSetting<bool> IsDevFabric => _isDevFabric;

	public virtual IOsiSetting<bool> IsProduction => _isProduction;

	public virtual IOsiSetting<string> OsiServicePoolHostName => _osiServicePoolHostName;

	public virtual IOsiSetting<bool> ServiceToServiceAuthShouldTrustPrssCerts => _serviceToServiceAuthShouldTrustPrssCerts;

	public virtual IOsiSetting<bool> HealthReportingHealthAnnotationsEnabled => _healthReportingHealthAnnotationsEnabled;

	public virtual IOsiSetting<bool> HealthReportingSendObserverReportEnabled => _healthReportingSendObserverReportEnabled;

	public virtual IOsiSetting<bool> HealthReportingSendWatchdogReportsEnabled => _healthReportingSendWatchdogReportsEnabled;

	public virtual IOsiSetting<string> MonitoringAgentTenant => _monitoringAgentTenant;

	public static void UseMocks(IRuntimeSettings settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		Interlocked.Exchange(ref _instance, settings);
	}
}
