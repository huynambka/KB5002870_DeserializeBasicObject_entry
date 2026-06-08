namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrUndomgrTestPoints
{
	TestPointAfterLayingDownVLFHeader = 6,
	TestPointAfterPhysicalFileCreate = 5,
	TestPointAfterPhysicalFileGrow = 3,
	TestPointAfterRecreatingLogFile = 9,
	TestPointAfterSyncingLogs = 8,
	TestPointAfterUndoLSNSet = 1,
	TestPointBeforeDBInfoUpdate = 2,
	TestPointBeforePhysicalFileShrink = 4,
	TestPointLast = 10,
	TestPointNULL = 0,
	TestPointScanPassedFailoverLSN = 7
}
