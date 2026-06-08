namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class Attachment
{
	private string attachmentId;

	private AttachmentContent content;

	public string AttachmentId
	{
		get
		{
			return attachmentId;
		}
		set
		{
			attachmentId = value;
		}
	}

	public AttachmentContent Content
	{
		get
		{
			return content;
		}
		set
		{
			content = value;
		}
	}

	public Attachment()
	{
	}

	public Attachment(AttachmentType attachmentType)
	{
		Util.EnsureNotNull("attachmentType", attachmentType);
		attachmentId = attachmentType.AttachmentId.Id;
		if (attachmentType is FileAttachmentType fileAttachment)
		{
			content = new AttachmentContent(fileAttachment);
		}
		else
		{
			content = new AttachmentContent((ItemAttachmentType)attachmentType);
		}
	}
}
