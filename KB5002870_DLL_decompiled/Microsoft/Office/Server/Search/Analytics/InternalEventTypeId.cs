namespace Microsoft.Office.Server.Search.Analytics;

internal enum InternalEventTypeId
{
	AppInstall = 512,
	AppUninstall = 513,
	AppLaunch = 514,
	AppInstallError = 515,
	AppRunTimeError = 516,
	AppUpgradeError = 517,
	AppBCSCalls = 518,
	ViewProgress = 544,
	FirstAppEvent = 512,
	LastAppEvent = 518,
	First = 512,
	Last = 544
}
