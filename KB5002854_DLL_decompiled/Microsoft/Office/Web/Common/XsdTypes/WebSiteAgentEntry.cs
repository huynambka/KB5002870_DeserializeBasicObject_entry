using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Web.Common.XsdTypes;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.1")]
[Serializable]
[XmlInclude(typeof(ObserverAgentEntry))]
[XmlType(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class WebSiteAgentEntry : AgentEntry
{
	private WebSiteAgentEntryIisApplicationRoot[] iisApplicationRootField;

	private string internalEndpointField;

	private string endpointRelativeUrlField;

	[XmlElement("IisApplicationRoot")]
	public WebSiteAgentEntryIisApplicationRoot[] IisApplicationRoot
	{
		get
		{
			return iisApplicationRootField;
		}
		set
		{
			iisApplicationRootField = value;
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
	public string EndpointRelativeUrl
	{
		get
		{
			return endpointRelativeUrlField;
		}
		set
		{
			endpointRelativeUrlField = value;
		}
	}
}
