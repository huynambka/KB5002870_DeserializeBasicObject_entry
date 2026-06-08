using System;
using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class Message : Item
{
	public List<Recipient> BccRecipients { get; set; }

	public string BodyPreview { get; set; }

	public List<string> Categories { get; set; }

	public List<Recipient> CcRecipients { get; set; }

	public string ChangeKey { get; set; }

	public string ConversationId { get; set; }

	public string EntryId { get; set; }

	public Recipient From { get; set; }

	public bool HasAttachments { get; set; }

	public Importance Importance { get; set; }

	public bool IsDraft { get; set; }

	public bool IsRead { get; set; }

	public string ParentFolderId { get; set; }

	public DateTimeOffset ReceivedDateTime { get; set; }

	public Recipient Sender { get; set; }

	public DateTimeOffset SentDateTime { get; set; }

	public string Subject { get; set; }

	public List<Recipient> ToRecipients { get; set; }

	public string WebLink { get; set; }
}
