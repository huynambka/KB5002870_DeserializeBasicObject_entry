namespace Microsoft.SharePoint.MobileMessage;

public enum SPMobileMessageDeliveryCode
{
	Succeeded,
	ServiceUpdated,
	InvalidUser,
	UnregisteredUser,
	ExpiredUser,
	UnregisteredService,
	InvalidRecipient,
	CrossCarrier,
	InvalidChar,
	InvalidMedia,
	PerDayMessageLimit,
	PerMonthMessageLimit,
	PerBatchMessageLimit,
	LengthLimit,
	SizeLimit,
	SlidesLimit,
	InvalidFormat,
	ServiceNetwork,
	NoScheduled,
	LowBalance,
	CeasedService,
	UnknownError
}
