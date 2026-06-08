using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

namespace Microsoft.Office.ServiceInfrastructure.Runtime;

[GeneratedCode("OsiSettingsWrapperGen", "16.0.10417.20128")]
public interface IRuntimeSettings : IOsiSettings
{
	IOsiSetting<int> DefaultSeverityForWatchdogFailures { get; }

	IOsiSetting<double> MinimumPercentageMachinesOnline { get; }

	IOsiSetting<int> DefaultSeverityForLowCapacityAlert { get; }

	IOsiSetting<TimeSpan> GlobalListRefreshInterval { get; }

	IOsiSetting<string> OsiDeploymentId { get; }

	IOsiSetting<string> UlsTraceLogfilePath { get; }

	IOsiSetting<bool> UlsDownloadErrorReportingUpdates { get; }

	IOsiSetting<bool> UlsWatsonEnabled { get; }

	IOsiSetting<int> UlsSessionExtractionCacheRetentionInMinutes { get; }

	IOsiSetting<string> UlsTraceThresholdOverride { get; }

	IOsiSetting<string> UlsEventThresholdOverride { get; }

	IOsiSetting<Dictionary<string, string>> UlsTagsToPromoteOrDemote { get; }

	IOsiSetting<string> UlsVersionRegistryKey { get; }

	IOsiSetting<string> UlsVersionRegistryValue { get; }

	IOsiSetting<string> UlsControlGUID { get; }

	IOsiSetting<int> UlsSqmApp { get; }

	IOsiSetting<string> UlsStorageLocation { get; }

	IOsiSetting<bool> UlsEventSourceConfigurationEnabled { get; }

	IOsiSetting<string> CommonEnvironmentName { get; }

	IOsiSetting<TimeSpan> CertificateManagerExpiringCertTolerance { get; }

	IOsiSetting<bool> UseRemoteServiceCallExecutorLegacy { get; }

	IOsiSetting<TimeSpan> WatchdogPersistentErrorTime { get; }

	IOsiSetting<TimeSpan> WatchdogHealthTimeSpan { get; }

	IOsiSetting<TimeSpan> TimerThresholdLoggerThreshold { get; }

	IOsiSetting<TimeSpan> CrlHelperSoftExpiry { get; }

	IOsiSetting<TimeSpan> CrlHelperHardExpiry { get; }

	IOsiSetting<TimeSpan> CrlHelperUrlFetchTimeout { get; }

	IOsiSetting<bool> IsDevFabric { get; }

	IOsiSetting<bool> IsProduction { get; }

	IOsiSetting<string> OsiServicePoolHostName { get; }

	IOsiSetting<bool> ServiceToServiceAuthShouldTrustPrssCerts { get; }

	IOsiSetting<bool> HealthReportingHealthAnnotationsEnabled { get; }

	IOsiSetting<bool> HealthReportingSendObserverReportEnabled { get; }

	IOsiSetting<bool> HealthReportingSendWatchdogReportsEnabled { get; }

	IOsiSetting<string> MonitoringAgentTenant { get; }
}
