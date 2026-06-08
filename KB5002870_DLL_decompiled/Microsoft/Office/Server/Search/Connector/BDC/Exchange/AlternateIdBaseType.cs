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
[XmlInclude(typeof(AlternateIdType))]
[XmlInclude(typeof(AlternatePublicFolderIdType))]
[XmlInclude(typeof(AlternatePublicFolderItemIdType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public abstract class AlternateIdBaseType
{
	private IdFormatType formatField;

	[XmlAttribute]
	public IdFormatType Format
	{
		get
		{
			return formatField;
		}
		set
		{
			formatField = value;
		}
	}
}
