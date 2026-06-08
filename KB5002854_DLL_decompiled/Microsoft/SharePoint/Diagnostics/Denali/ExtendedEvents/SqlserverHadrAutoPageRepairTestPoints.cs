namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrAutoPageRepairTestPoints
{
	TestPointBeforeClearingSuspectEntry = 7,
	TestPointBeforeFixingPage = 3,
	TestPointBeforePageRecorded = 2,
	TestPointBeforeRequestSent = 1,
	TestPointBeforeRestartingDB = 5,
	TestPointBeforeRestorePendingReset = 8,
	TestPointBeforeSendingPageBack = 4,
	TestPointBeforeSuspendingDB = 6,
	TestPointInGettingCorruptedPage = 9,
	TestPointLast = 10,
	TestPointNULL = 0
}
