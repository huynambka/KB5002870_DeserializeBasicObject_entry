using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SerializedEntityInstance
{
	private SerializedField[] fields;

	private SerializedText[] inlineText;

	private SerializedAttachment[] attachments;

	private string displayUri;

	private string title;

	private DateTime lastModifiedTime;

	private bool lastModifiedTimeSpecified;

	private long deletedCount;

	private bool deletedCountSpecified;

	private string author;

	private ChangeLogCrawlRole changeLogCrawlRole;

	[XmlElement("FS")]
	public SerializedField[] Fields
	{
		get
		{
			return fields;
		}
		set
		{
			fields = value;
		}
	}

	[XmlElement("TS")]
	public SerializedText[] InlineText
	{
		get
		{
			return inlineText;
		}
		set
		{
			inlineText = value;
		}
	}

	[XmlElement("AS")]
	public SerializedAttachment[] Attachments
	{
		get
		{
			return attachments;
		}
		set
		{
			attachments = value;
		}
	}

	[XmlAttribute("DU")]
	public string DisplayUri
	{
		get
		{
			return displayUri;
		}
		set
		{
			displayUri = value;
		}
	}

	[XmlAttribute("T")]
	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	[XmlAttribute("LMT")]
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

	[XmlAttribute("LMTS")]
	public bool LastModifiedTimeSpecified
	{
		get
		{
			return lastModifiedTimeSpecified;
		}
		set
		{
			lastModifiedTimeSpecified = value;
		}
	}

	[XmlAttribute("DC")]
	public long DeletedCount
	{
		get
		{
			return deletedCount;
		}
		set
		{
			deletedCount = value;
		}
	}

	[XmlAttribute("DCS")]
	public bool DeletedCountSpecified
	{
		get
		{
			return deletedCountSpecified;
		}
		set
		{
			deletedCountSpecified = value;
		}
	}

	[XmlAttribute("AU")]
	public string Author
	{
		get
		{
			return author;
		}
		set
		{
			author = value;
		}
	}

	[XmlAttribute("CLCR")]
	public ChangeLogCrawlRole ChangeLogCrawlRole
	{
		get
		{
			return changeLogCrawlRole;
		}
		set
		{
			changeLogCrawlRole = value;
		}
	}

	public SerializedEntityInstance()
	{
	}

	internal SerializedEntityInstance(EntityInstanceContent content)
	{
		Util.EnsureNotNull("content", content);
		if (content.Fields != null)
		{
			fields = new SerializedField[content.Fields.Count];
			int num = 0;
			foreach (IField field in content.Fields)
			{
				fields[num++] = new SerializedField(field);
			}
		}
		if (content.InlineText != null)
		{
			inlineText = new SerializedText[content.InlineText.Count];
			int num2 = 0;
			foreach (IText item in content.InlineText)
			{
				inlineText[num2++] = new SerializedText(item);
			}
		}
		if (content.InlineAttachments != null)
		{
			List<SerializedAttachment> list = new List<SerializedAttachment>();
			foreach (IAttachment inlineAttachment in content.InlineAttachments)
			{
				if (inlineAttachment is InlineEntityAttachment)
				{
					list.Add(new SerializedAttachment((InlineEntityAttachment)inlineAttachment));
				}
			}
			attachments = list.ToArray();
		}
		lastModifiedTimeSpecified = content.LastModifiedTime.HasValue;
		if (lastModifiedTimeSpecified)
		{
			LastModifiedTime = content.LastModifiedTime.Value;
		}
		deletedCountSpecified = content.DeletedCount.HasValue;
		if (deletedCountSpecified)
		{
			DeletedCount = content.DeletedCount.Value;
		}
		if (content.DisplayUri != null)
		{
			displayUri = content.DisplayUri.OriginalString;
		}
		else
		{
			displayUri = string.Empty;
		}
		if (!string.IsNullOrEmpty(content.Title))
		{
			Title = content.Title;
		}
		else
		{
			Title = string.Empty;
		}
		if (!string.IsNullOrEmpty(content.Author))
		{
			Author = content.Author;
		}
		else
		{
			Author = string.Empty;
		}
		ChangeLogCrawlRole = content.ChangeLogCrawlRole;
	}
}
