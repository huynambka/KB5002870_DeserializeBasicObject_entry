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
[XmlInclude(typeof(FileAttachmentType))]
[XmlInclude(typeof(ItemAttachmentType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AttachmentType
{
	private AttachmentIdType attachmentIdField;

	private string nameField;

	private string contentTypeField;

	private string contentIdField;

	private string contentLocationField;

	[XmlElement(Order = 0)]
	public AttachmentIdType AttachmentId
	{
		get
		{
			return attachmentIdField;
		}
		set
		{
			attachmentIdField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlElement(Order = 2)]
	public string ContentType
	{
		get
		{
			return contentTypeField;
		}
		set
		{
			contentTypeField = value;
		}
	}

	[XmlElement(Order = 3)]
	public string ContentId
	{
		get
		{
			return contentIdField;
		}
		set
		{
			contentIdField = value;
		}
	}

	[XmlElement(Order = 4)]
	public string ContentLocation
	{
		get
		{
			return contentLocationField;
		}
		set
		{
			contentLocationField = value;
		}
	}
}
