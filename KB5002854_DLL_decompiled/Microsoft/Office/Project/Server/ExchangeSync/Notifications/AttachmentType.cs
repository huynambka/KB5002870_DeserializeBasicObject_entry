using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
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
