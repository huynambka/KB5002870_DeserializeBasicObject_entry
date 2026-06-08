namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransportConnectionState
{
	None,
	WaitLN,
	OneISC,
	OneASC,
	TwoISC,
	TwoASC,
	WaitISCConf,
	WaitASCConf,
	WaitReject,
	WaitPMS,
	WaitValidation,
	WaitArb,
	Online,
	Error,
	MaxState
}
