using System.Collections.Generic;
using System.Net.Mail;

namespace Microsoft.SharePoint.Internal;

internal class OutlookMessageDataContract
{
	public EmailMessage Message { get; set; }

	public string SaveToSentItems { get; set; }

	internal OutlookMessageDataContract(System.Net.Mail.MailMessage mailMsg)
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
		foreach (MailAddress item in mailMsg.To)
		{
			list.Add(new EmailRecipient
			{
				EmailAddress = new OutlookEmailAddress
				{
					Address = item.ToString()
				}
			});
		}
		emailMessage.ToRecipients = list;
		Message = emailMessage;
		SaveToSentItems = "true";
	}
}
