using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class ExchangeMail
{
	private string owaUriFormat = "/OWA/?a=Open&id={0}&t={1}&ae={2}";

	private string tValue = "IPM.Note";

	private string aeValue = "Item";

	private string owaUri;

	private DateTime lastModifiedTime = DateTime.Now;

	private string[] attachmentIds;

	private string culture;

	private string displayTo;

	private string displayCC;

	private string sender;

	private string importance;

	private static string[] importanceChoices = new string[3] { "Low", "Normal", "High" };

	private string mailId;

	private string folderId;

	private Body body;

	private string subject;

	public string Sender
	{
		get
		{
			return sender;
		}
		set
		{
			sender = value;
		}
	}

	public string CC
	{
		get
		{
			return displayCC;
		}
		set
		{
			displayCC = value;
		}
	}

	public string To
	{
		get
		{
			return displayTo;
		}
		set
		{
			displayTo = value;
		}
	}

	public string Culture
	{
		get
		{
			return culture;
		}
		set
		{
			culture = value;
		}
	}

	public string[] AttachmentIds
	{
		get
		{
			return attachmentIds;
		}
		set
		{
			attachmentIds = value;
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTime;
		}
		set
		{
			lastModifiedTime = value;
		}
	}

	public string OwaUri
	{
		get
		{
			return owaUri;
		}
		set
		{
			owaUri = value;
		}
	}

	public string MailId
	{
		get
		{
			return mailId;
		}
		set
		{
			mailId = value;
		}
	}

	public string FolderId
	{
		get
		{
			return folderId;
		}
		set
		{
			folderId = value;
		}
	}

	public Body Body
	{
		get
		{
			return body;
		}
		set
		{
			body = value;
		}
	}

	public string Subject
	{
		get
		{
			return subject;
		}
		set
		{
			subject = value;
		}
	}

	public string Importance
	{
		get
		{
			return importance;
		}
		set
		{
			importance = value;
		}
	}

	public ExchangeMail()
	{
	}

	internal ExchangeMail(ItemType item, string folderId)
		: this()
	{
		Util.EnsureNotNullOrEmpty("folderId", folderId);
		Util.EnsureNotNull("item", item);
		this.folderId = folderId;
		InitializeContent(item);
	}

	internal void InitializeContent(ItemType item)
	{
		mailId = item.ItemId.Id;
		body = new Body(item.Body);
		if (!string.IsNullOrEmpty(item.Subject))
		{
			subject = item.Subject;
		}
		else
		{
			subject = StringResourceManager.GetStringWithCultureInfo(LocStringId.ExchangeConnector_NoTitle, CultureInfo.InvariantCulture);
		}
		culture = item.Culture;
		displayCC = item.DisplayCc;
		displayTo = item.DisplayTo;
		int num = (int)item.Importance;
		if (num >= 0 && num <= 2)
		{
			importance = importanceChoices[num];
		}
		else
		{
			importance = "";
		}
		tValue = item.ItemClass;
		if (item is MessageType { Sender: not null } messageType && messageType.Sender.Item != null)
		{
			sender = messageType.Sender.Item.Name;
		}
		if (item is PostItemType { Sender: not null } postItemType && postItemType.Sender.Item != null)
		{
			sender = postItemType.Sender.Item.Name;
		}
		InitializeAttachments(item.Attachments);
		lastModifiedTime = (item.LastModifiedTimeSpecified ? item.LastModifiedTime : DateTime.Now);
	}

	private void InitializeAttachments(AttachmentType[] attachments)
	{
		if (attachments != null)
		{
			attachmentIds = new string[attachments.Length];
			for (int i = 0; i < attachments.Length; i++)
			{
				attachmentIds[i] = attachments[i].AttachmentId.Id;
			}
		}
		else
		{
			attachmentIds = new string[0];
		}
	}

	internal void SetOwaUriFromOwaId(string owaId)
	{
		Util.EnsureNotNullOrEmpty("owaId", owaId);
		owaUri = string.Format(CultureInfo.InvariantCulture, owaUriFormat, new object[3]
		{
			SPHttpUtility.UrlKeyValueEncode(owaId),
			tValue,
			aeValue
		});
	}
}
