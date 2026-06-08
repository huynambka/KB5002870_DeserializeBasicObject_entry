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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SidAndAttributesType
{
	private string securityIdentifierField;

	private uint attributesField;

	public string SecurityIdentifier
	{
		get
		{
			return securityIdentifierField;
		}
		set
		{
			securityIdentifierField = value;
		}
	}

	[XmlAttribute]
	public uint Attributes
	{
		get
		{
			return attributesField;
		}
		set
		{
			attributesField = value;
		}
	}
}
