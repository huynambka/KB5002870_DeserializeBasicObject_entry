using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PostItemType : ItemType
{
	private byte[] conversationIndexField;

	private string conversationTopicField;

	private SingleRecipientType fromField;

	private string internetMessageIdField;

	private bool isReadField;

	private bool isReadFieldSpecified;

	private DateTime postedTimeField;

	private bool postedTimeFieldSpecified;

	private string referencesField;

	private SingleRecipientType senderField;

	[XmlElement(DataType = "base64Binary", Order = 0)]
	public byte[] ConversationIndex
	{
		get
		{
			return conversationIndexField;
		}
		set
		{
			conversationIndexField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string ConversationTopic
	{
		get
		{
			return conversationTopicField;
		}
		set
		{
			conversationTopicField = value;
		}
	}

	[XmlElement(Order = 2)]
	public SingleRecipientType From
	{
		get
		{
			return fromField;
		}
		set
		{
			fromField = value;
		}
	}

	[XmlElement(Order = 3)]
	public string InternetMessageId
	{
		get
		{
			return internetMessageIdField;
		}
		set
		{
			internetMessageIdField = value;
		}
	}

	[XmlElement(Order = 4)]
	public bool IsRead
	{
		get
		{
			return isReadField;
		}
		set
		{
			isReadField = value;
		}
	}

	[XmlIgnore]
	public bool IsReadSpecified
	{
		get
		{
			return isReadFieldSpecified;
		}
		set
		{
			isReadFieldSpecified = value;
		}
	}

	[XmlElement(Order = 5)]
	public DateTime PostedTime
	{
		get
		{
			return postedTimeField;
		}
		set
		{
			postedTimeField = value;
		}
	}

	[XmlIgnore]
	public bool PostedTimeSpecified
	{
		get
		{
			return postedTimeFieldSpecified;
		}
		set
		{
			postedTimeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 6)]
	public string References
	{
		get
		{
			return referencesField;
		}
		set
		{
			referencesField = value;
		}
	}

	[XmlElement(Order = 7)]
	public SingleRecipientType Sender
	{
		get
		{
			return senderField;
		}
		set
		{
			senderField = value;
		}
	}
}
