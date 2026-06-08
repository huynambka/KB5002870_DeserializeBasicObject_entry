using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Web.Common.XsdTypes;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.1")]
[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class WebSiteAgentEntryIisApplicationRoot
{
	private WebSiteAgentEntryIisApplicationRootStaticContent[] staticContentField;

	private string rootField;

	private XmlAttribute[] anyAttrField;

	[XmlElement("StaticContent")]
	public WebSiteAgentEntryIisApplicationRootStaticContent[] StaticContent
	{
		get
		{
			return staticContentField;
		}
		set
		{
			staticContentField = value;
		}
	}

	[XmlAttribute]
	public string root
	{
		get
		{
			return rootField;
		}
		set
		{
			rootField = value;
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
