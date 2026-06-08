namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransportConnectionAction
{
	Null,
	ReadConfig,
	SendLNM,
	Negotiate,
	InitiateSSPI,
	AcceptSSPI,
	VerifySSPI,
	RecvConfirmSSPI,
	NextSSPI,
	RejectSSPI,
	SendConfirmSSPI,
	FinishSSPI,
	HashMessage,
	SendPMS,
	ReceivePMS,
	SendValidation,
	ValidateHandshake,
	StartArbitration,
	CreateArbitrator,
	SendArbReq,
	SendArbResponse,
	HandleArbReq,
	HandleArbResp,
	Arbitrate,
	Online,
	Error,
	Dispatch,
	StopEncryption,
	MaxAction
}
