namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDbccCheckScaleoutReplyType
{
	xEReplyCrossRowsetFact = 4,
	xEReplyExtendedIndex = 5,
	xEReplyRemotePhaseComplete = 2,
	xEReplyRemoteThreadInitialized = 1,
	xEReplyResultSetRow = 3,
	xEReplyShutdownRemote = 6,
	xEReplyUnknownType = 0
}
