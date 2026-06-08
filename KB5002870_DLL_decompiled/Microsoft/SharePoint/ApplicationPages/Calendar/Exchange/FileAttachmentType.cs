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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FileAttachmentType : AttachmentType
{
	private byte[] contentField;

	[XmlElement(DataType = "base64Binary", Order = 0)]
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
