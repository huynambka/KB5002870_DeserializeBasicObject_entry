namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrThreadPoolTaskType
{
	ArMgrDbOp = 8,
	ArMgrDbSerializedAccess = 10,
	Base = 0,
	BuildMsgAndSend = 4,
	Conversation = 3,
	DbMsg = 2,
	DbRedo = 13,
	DbRestart = 12,
	EndpointChange = 7,
	EvalReadonlyRoutingInfo = 14,
	LogPoolTrunc = 15,
	MaxTask = 18,
	NewLogReady = 16,
	SyncProgress = 11,
	Test = 17,
	Timer = 6,
	TransportNotification = 5,
	TransportRouting = 1,
	TransportVersioned = 9
}
