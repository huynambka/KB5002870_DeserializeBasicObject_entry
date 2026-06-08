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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetAttachmentType : BaseRequestType
{
	private AttachmentResponseShapeType attachmentShapeField;

	private RequestAttachmentIdType[] attachmentIdsField;

	public AttachmentResponseShapeType AttachmentShape
	{
		get
		{
			return attachmentShapeField;
		}
		set
		{
			attachmentShapeField = value;
		}
	}

	[XmlArrayItem("AttachmentId", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public RequestAttachmentIdType[] AttachmentIds
	{
		get
		{
			return attachmentIdsField;
		}
		set
		{
			attachmentIdsField = value;
		}
	}
}
