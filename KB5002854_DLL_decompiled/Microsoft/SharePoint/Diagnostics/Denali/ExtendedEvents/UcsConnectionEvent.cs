namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionEvent
{
	AuthComplete = 7,
	AuthError = 8,
	AuthSuccess = 9,
	Dispatch = 19,
	InitHandshake = 0,
	MaxEvent = 20,
	ProtocolError = 18,
	RecvArbReq = 5,
	RecvArbResp = 6,
	RecvLNM = 1,
	RecvPMS = 3,
	RecvSSPI = 2,
	RecvSSPIConfirm = 10,
	RecvSSPIReject = 11,
	RecvValidation = 4,
	SkipArbitration = 17,
	SkipAuth = 14,
	SkipAuthAndArb = 15,
	StartArbitration = 16,
	StartAuth = 12,
	StartAuthTwo = 13
}
