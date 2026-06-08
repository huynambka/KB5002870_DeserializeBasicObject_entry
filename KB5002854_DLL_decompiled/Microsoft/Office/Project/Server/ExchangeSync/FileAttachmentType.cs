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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FileAttachmentType : AttachmentType
{
	private bool isContactPhotoField;

	private bool isContactPhotoFieldSpecified;

	private byte[] contentField;

	public bool IsContactPhoto
	{
		get
		{
			return isContactPhotoField;
		}
		set
		{
			isContactPhotoField = value;
		}
	}

	[XmlIgnore]
	public bool IsContactPhotoSpecified
	{
		get
		{
			return isContactPhotoFieldSpecified;
		}
		set
		{
			isContactPhotoFieldSpecified = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] Content
	{
		get
		{
			return contentField;
		}
		set
		{
			contentField = value;
		}
	}
}
