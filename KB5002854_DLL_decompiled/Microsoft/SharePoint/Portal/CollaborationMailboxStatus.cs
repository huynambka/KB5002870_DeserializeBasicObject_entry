using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(Name = "CollaborationMailboxStatus", ServerTypeId = "{068CC5AB-98D8-477A-80D7-7148E9BFD65F}")]
public enum CollaborationMailboxStatus
{
	ShowOwaFrame = 0,
	ShowProvisionFrame = 1,
	ErrorStart = 49,
	NotSiteOwner = 50,
	UnsupportedExchangeVersion = 51,
	UnsupportedExchangeTopology = 52,
	AutoDiscoverFailed = 53,
	UnsupportedSharePointConfiguration = 54,
	EwsClientMissing = 55,
	WebUrlChanged = 56,
	MailboxNotReady = 57,
	MemberGroupsNotAvailable = 58,
	ServiceError = 98,
	ErrorEnd = 99,
	LoadShowOwaFrame = 100,
	LoadShowProvisionFrame = 101,
	DefaultStatus = 1000
}
