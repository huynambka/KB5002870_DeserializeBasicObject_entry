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
public class SidAndAttributesType
{
	private string securityIdentifierField;

	private uint attributesField;

	[XmlElement(Order = 0)]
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
