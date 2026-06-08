namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransportConnectionEvent
{
	InitHandshake,
	RecvLNM,
	RecvSSPI,
	RecvPMS,
	RecvValidation,
	RecvArbReq,
	RecvArbResp,
	AuthComplete,
	AuthError,
	AuthSuccess,
	RecvSSPIConfirm,
	RecvSSPIReject,
	StartAuth,
	StartAuthTwo,
	SkipAuth,
	SkipAuthAndArb,
	StartArbitration,
	SkipArbitration,
	ProtocolError,
	Dispatch,
	MaxEvent
}
