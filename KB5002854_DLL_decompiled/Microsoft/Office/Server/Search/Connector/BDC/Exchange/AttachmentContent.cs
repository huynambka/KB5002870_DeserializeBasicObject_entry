namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class AttachmentContent
{
	private string extension;

	private byte[] content;

	public string Extension
	{
		get
		{
			return extension;
		}
		set
		{
			extension = value;
		}
	}

	public byte[] Content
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

	public AttachmentContent(ItemAttachmentType itemAttachment)
	{
		if (itemAttachment != null)
		{
			ItemType item = itemAttachment.Item;
			Body body = new Body(item.Body);
			extension = "html";
			content = body.Text;
		}
	}

	public AttachmentContent(FileAttachmentType fileAttachment)
	{
		if (fileAttachment != null)
		{
			extension = "txt";
			int num = fileAttachment.Name.LastIndexOf('.');
			if (num > 0 && num < fileAttachment.Name.Length - 1)
			{
				extension = fileAttachment.Name.Substring(num + 1);
			}
			if (fileAttachment.Content != null)
			{
				content = fileAttachment.Content;
			}
			else
			{
				content = new byte[0];
			}
		}
	}
}
