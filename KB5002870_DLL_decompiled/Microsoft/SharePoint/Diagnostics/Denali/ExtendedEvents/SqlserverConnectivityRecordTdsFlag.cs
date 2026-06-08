namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverConnectivityRecordTdsFlag
{
	PhysicalConnectionIsKilled = 1,
	DisconnectDueToReadError = 2,
	NetworkErrorFoundInInputStream = 4,
	ErrorFoundBeforeLogin = 8,
	SessionIsKilled = 0x10,
	NormalDisconnect = 0x20,
	NormalLogout = 0x40,
	RoutingCompleted = 0x80
}
