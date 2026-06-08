using System;
using Microsoft.SharePoint.Email;

namespace Microsoft.SharePoint
{
	// Token: 0x020011CC RID: 4556
	internal interface ISendInvitationMail
	{
		// Token: 0x170036DD RID: 14045
		// (get) Token: 0x0600B635 RID: 46645
		// (set) Token: 0x0600B636 RID: 46646
		SPWeb CurrentWeb { get; set; }

		// Token: 0x0600B637 RID: 46647
		bool SendAnonymousItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string anonymousItemLink, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode);

		// Token: 0x0600B638 RID: 46648
		bool SendAuthenticatedItemSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string itemName, string authenticatedItemLink, out SPSmtpClient.EmailStatusCode errorCode);

		// Token: 0x0600B639 RID: 46649
		bool SendSiteSharingMail(string inviterName, string inviterEmail, string inviteeEmail, string message, string siteName, string authenticatedSiteLink, out SPSmtpClient.EmailStatusCode errorCode);
	}
}
