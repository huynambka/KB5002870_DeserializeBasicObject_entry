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
public class ConsoleAgentEntryEndpoint
{
	private uint requestedPortField;

	private string internalEndpointField;

	private string externalEndpointField;

	private XmlAttribute[] anyAttrField;

	[XmlAttribute]
	public uint RequestedPort
	{
		get
		{
			return requestedPortField;
		}
		set
		{
			requestedPortField = value;
		}
	}

	[XmlAttribute]
	public string InternalEndpoint
	{
		get
		{
			return internalEndpointField;
		}
		set
		{
			internalEndpointField = value;
		}
	}

	[XmlAttribute]
	public string ExternalEndpoint
	{
		get
		{
			return externalEndpointField;
		}
		set
		{
			externalEndpointField = value;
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
