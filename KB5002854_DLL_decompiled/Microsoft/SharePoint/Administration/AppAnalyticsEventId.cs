namespace Microsoft.SharePoint.Administration;

public enum AppAnalyticsEventId
{
	None = 0,
	AppInstall = 512,
	AppUninstall = 513,
	AppLaunch = 514,
	AppInstallError = 515,
	AppRunTimeError = 516,
	AppUpgradeError = 517,
	AppBCSCalls = 518,
	AppRecycle = 519,
	AppRestore = 520,
	ViewProgress = 544
}
