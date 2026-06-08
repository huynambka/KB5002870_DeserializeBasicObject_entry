using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPComplianceConfigurationSettings
{
	private const int Default_PolicyFileSync_BestEffortIntervalInSeconds = 120;

	protected static SPComplianceConfigurationSettings defaultInstance = new SPComplianceConfigurationSettings();

	public static SPComplianceConfigurationSettings Instance => defaultInstance;

	public static SPComplianceSettings ConfigurableComplianceSettings => SPWebService.ContentService.ComplianceSettings;

	public TimeSpan PolicyFileSyncBestEffortTimeSpan => TimeSpan.FromSeconds(120.0);

	public TimeSpan PolicyFileSyncSlaTimeSpan => TimeSpan.FromMinutes(SPWebService.ContentService.ComplianceSettings.PolicyFileSyncSlaInMinutes);
}
