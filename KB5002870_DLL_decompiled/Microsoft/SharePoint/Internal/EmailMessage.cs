using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal;

internal class EmailMessage
{
	public string Subject { get; set; }

	public MessageBody Body { get; set; }

	public List<EmailRecipient> ToRecipients { get; set; }
}
