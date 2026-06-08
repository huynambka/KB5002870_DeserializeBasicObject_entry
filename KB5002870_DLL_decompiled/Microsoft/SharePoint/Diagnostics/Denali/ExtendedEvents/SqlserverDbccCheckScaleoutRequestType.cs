namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDbccCheckScaleoutRequestType
{
	xERequestCheckAllocPhaseBegin = 3,
	xERequestCheckTablesPhaseBegin = 4,
	xERequestExtendedIndex = 7,
	xERequestGetNextCrossRowsetFact = 6,
	xERequestGetNextResultSetRow = 5,
	xERequestInstallDbccTLS = 1,
	xERequestShutdownRemote = 8,
	xERequestSysTablesPhaseBegin = 2,
	xERequestUnknownType = 0
}
