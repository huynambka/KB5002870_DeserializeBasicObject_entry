namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionState
{
	Error = 13,
	MaxState = 14,
	None = 0,
	OneASC = 3,
	OneISC = 2,
	Online = 12,
	TwoASC = 5,
	TwoISC = 4,
	WaitArb = 11,
	WaitASCConf = 7,
	WaitISCConf = 6,
	WaitLN = 1,
	WaitPMS = 9,
	WaitReject = 8,
	WaitValidation = 10
}
