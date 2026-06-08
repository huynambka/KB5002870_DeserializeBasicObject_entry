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

	private int sizeField;

	private bool sizeFieldSpecified;

	private DateTime lastModifiedTimeField;

	private bool lastModifiedTimeFieldSpecified;

	private bool isInlineField;

	private bool isInlineFieldSpecified;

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

	public int Size
	{
		get
		{
			return sizeField;
		}
		set
		{
			sizeField = value;
		}
	}

	[XmlIgnore]
	public bool SizeSpecified
	{
		get
		{
			return sizeFieldSpecified;
		}
		set
		{
			sizeFieldSpecified = value;
		}
	}

	public DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTimeField;
		}
		set
		{
			lastModifiedTimeField = value;
		}
	}

	[XmlIgnore]
	public bool LastModifiedTimeSpecified
	{
		get
		{
			return lastModifiedTimeFieldSpecified;
		}
		set
		{
			lastModifiedTimeFieldSpecified = value;
		}
	}

	public bool IsInline
	{
		get
		{
			return isInlineField;
		}
		set
		{
			isInlineField = value;
		}
	}

	[XmlIgnore]
	public bool IsInlineSpecified
	{
		get
		{
			return isInlineFieldSpecified;
		}
		set
		{
			isInlineFieldSpecified = value;
		}
	}
}
