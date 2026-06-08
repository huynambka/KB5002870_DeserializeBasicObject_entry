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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetAttachmentType : BaseRequestType
{
	private AttachmentResponseShapeType attachmentShapeField;

	private RequestAttachmentIdType[] attachmentIdsField;

	[XmlElement(Order = 0)]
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

	[XmlArray(Order = 1)]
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
