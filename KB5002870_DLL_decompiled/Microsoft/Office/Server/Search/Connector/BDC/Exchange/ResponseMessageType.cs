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
[XmlInclude(typeof(AddDelegateResponseMessageType))]
[XmlInclude(typeof(AttachmentInfoResponseMessageType))]
[XmlInclude(typeof(BaseDelegateResponseMessageType))]
[XmlInclude(typeof(ConvertIdResponseMessageType))]
[XmlInclude(typeof(DelegateUserResponseMessageType))]
[XmlInclude(typeof(DeleteAttachmentResponseMessageType))]
[XmlInclude(typeof(ExpandDLResponseMessageType))]
[XmlInclude(typeof(FindFolderResponseMessageType))]
[XmlInclude(typeof(FindItemResponseMessageType))]
[XmlInclude(typeof(FolderInfoResponseMessageType))]
[XmlInclude(typeof(GetDelegateResponseMessageType))]
[XmlInclude(typeof(GetEventsResponseMessageType))]
[XmlInclude(typeof(ItemInfoResponseMessageType))]
[XmlInclude(typeof(RemoveDelegateResponseMessageType))]
[XmlInclude(typeof(ResolveNamesResponseMessageType))]
[XmlInclude(typeof(SendNotificationResponseMessageType))]
[XmlInclude(typeof(SubscribeResponseMessageType))]
[XmlInclude(typeof(SyncFolderHierarchyResponseMessageType))]
[XmlInclude(typeof(SyncFolderItemsResponseMessageType))]
[XmlInclude(typeof(UpdateDelegateResponseMessageType))]
[XmlInclude(typeof(UpdateItemResponseMessageType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ResponseMessageType
{
	private string messageTextField;

	private ResponseCodeType responseCodeField;

	private bool responseCodeFieldSpecified;

	private int descriptiveLinkKeyField;

	private bool descriptiveLinkKeyFieldSpecified;

	private ResponseMessageTypeMessageXml messageXmlField;

	private ResponseClassType responseClassField;

	public string MessageText
	{
		get
		{
			return messageTextField;
		}
		set
		{
			messageTextField = value;
		}
	}

	public ResponseCodeType ResponseCode
	{
		get
		{
			return responseCodeField;
		}
		set
		{
			responseCodeField = value;
		}
	}

	[XmlIgnore]
	public bool ResponseCodeSpecified
	{
		get
		{
			return responseCodeFieldSpecified;
		}
		set
		{
			responseCodeFieldSpecified = value;
		}
	}

	public int DescriptiveLinkKey
	{
		get
		{
			return descriptiveLinkKeyField;
		}
		set
		{
			descriptiveLinkKeyField = value;
		}
	}

	[XmlIgnore]
	public bool DescriptiveLinkKeySpecified
	{
		get
		{
			return descriptiveLinkKeyFieldSpecified;
		}
		set
		{
			descriptiveLinkKeyFieldSpecified = value;
		}
	}

	public ResponseMessageTypeMessageXml MessageXml
	{
		get
		{
			return messageXmlField;
		}
		set
		{
			messageXmlField = value;
		}
	}

	[XmlAttribute]
	public ResponseClassType ResponseClass
	{
		get
		{
			return responseClassField;
		}
		set
		{
			responseClassField = value;
		}
	}
}
