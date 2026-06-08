using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.MossHost;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public class TDocumentation
{
	private XmlElement summaryField;

	private XmlElement longDescriptionField;

	private XmlAttribute[] anyAttrField;

	[XmlAnyElement(Name = "Summary", Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
	public XmlElement Summary
	{
		get
		{
			return summaryField;
		}
		set
		{
			summaryField = value;
		}
	}

	[XmlAnyElement(Name = "LongDescription", Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
	public XmlElement LongDescription
	{
		get
		{
			return longDescriptionField;
		}
		set
		{
			longDescriptionField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
