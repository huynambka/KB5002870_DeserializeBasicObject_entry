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
public class CreateAttachmentType : BaseRequestType
{
	private ItemIdType parentItemIdField;

	private AttachmentType[] attachmentsField;

	[XmlElement(Order = 0)]
	public ItemIdType ParentItemId
	{
		get
		{
			return parentItemIdField;
		}
		set
		{
			parentItemIdField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("FileAttachment", typeof(FileAttachmentType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("ItemAttachment", typeof(ItemAttachmentType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public AttachmentType[] Attachments
	{
		get
		{
			return attachmentsField;
		}
		set
		{
			attachmentsField = value;
		}
	}
}
