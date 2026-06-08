using Microsoft.SharePoint.Email;

namespace Microsoft.SharePoint;

internal interface ISendInvitationMail
{
	SPWeb CurrentWeb { get; set; }

	bool SendAnonymousItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string anonymousItemLink, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode);

	bool SendAuthenticatedItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode);

	bool SendSiteSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string siteName, string authenticatedSiteLink, out SPSmtpClient.EmailStatusCode errorCode);
}
