using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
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

	[XmlElement(DataType = "base64Binary")]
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
