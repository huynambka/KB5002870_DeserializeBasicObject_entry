using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class AttachmentFieldType : BasePathToElementType
{
	private AttachmentFieldURIType fieldURIField;

	private string contentIdField;

	[XmlAttribute]
	public AttachmentFieldURIType FieldURI
	{
		get
		{
			return fieldURIField;
		}
		set
		{
			fieldURIField = value;
		}
	}

	[XmlAttribute]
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
}
