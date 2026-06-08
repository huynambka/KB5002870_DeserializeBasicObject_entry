using System;
using System.Collections.Generic;
using System.Net.Mail;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200208D RID: 8333
	internal class OutlookMessageDataContract
	{
		// Token: 0x060147C0 RID: 83904 RVA: 0x007EE128 File Offset: 0x007EC328
		internal OutlookMessageDataContract(MailMessage mailMsg)
		{
			EmailMessage emailMessage = new EmailMessage
			{
				Subject = mailMsg.Subject,
				Body = new MessageBody
				{
					ContentType = "Text",
					Content = mailMsg.Body
				}
			};
			List<EmailRecipient> list = new List<EmailRecipient>();
			foreach (MailAddress mailAddress in mailMsg.To)
			{
				list.Add(new EmailRecipient
				{
					EmailAddress = new OutlookEmailAddress
					{
						Address = mailAddress.ToString()
					}
				});
			}
			emailMessage.ToRecipients = list;
			this.Message = emailMessage;
			this.SaveToSentItems = "true";
		}

		// Token: 0x17006240 RID: 25152
		// (get) Token: 0x060147C1 RID: 83905 RVA: 0x007EE204 File Offset: 0x007EC404
		// (set) Token: 0x060147C2 RID: 83906 RVA: 0x007EE20C File Offset: 0x007EC40C
		public EmailMessage Message { get; set; }

		// Token: 0x17006241 RID: 25153
		// (get) Token: 0x060147C3 RID: 83907 RVA: 0x007EE215 File Offset: 0x007EC415
		// (set) Token: 0x060147C4 RID: 83908 RVA: 0x007EE21D File Offset: 0x007EC41D
		public string SaveToSentItems { get; set; }
	}
}
