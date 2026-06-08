namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionAction
{
	AcceptSSPI = 5,
	Arbitrate = 23,
	CreateArbitrator = 18,
	Dispatch = 26,
	Error = 25,
	FinishSSPI = 11,
	HandleArbReq = 21,
	HandleArbResp = 22,
	HashMessage = 12,
	InitiateSSPI = 4,
	MaxAction = 28,
	Negotiate = 3,
	NextSSPI = 8,
	Null = 0,
	Online = 24,
	ReadConfig = 1,
	ReceivePMS = 14,
	RecvConfirmSSPI = 7,
	RejectSSPI = 9,
	SendArbReq = 19,
	SendArbResponse = 20,
	SendConfirmSSPI = 10,
	SendLNM = 2,
	SendPMS = 13,
	SendValidation = 15,
	StartArbitration = 17,
	StopEncryption = 27,
	ValidateHandshake = 16,
	VerifySSPI = 6
}
