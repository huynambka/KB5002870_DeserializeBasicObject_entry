namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverLogConsumptionHistory
{
	ComputedNextLogBlock = 8,
	Constructed = 0,
	DerefedCurrentLogBlock = 9,
	GotNextBlock = 7,
	HasSetFutureInterest = 4,
	LockedLogBlock = 5,
	LogBlocksProcessed = 12,
	LogConsumerClosed = 13,
	LogConsumerEndedScan = 3,
	LogConsumerInited = 1,
	LogConsumerReadAhead = 11,
	LogConsumerStartedScan = 2,
	RefedCurrentLogBlock = 10,
	UnlockedLogBlock = 6
}
