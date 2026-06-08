using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class CreateAttachmentType : BaseRequestType
{
	private ItemIdType parentItemIdField;

	private AttachmentType[] attachmentsField;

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
