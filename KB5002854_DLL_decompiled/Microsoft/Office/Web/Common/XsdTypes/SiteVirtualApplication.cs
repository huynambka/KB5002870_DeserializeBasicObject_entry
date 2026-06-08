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
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class SiteVirtualApplication
{
	private string nameField;

	private string agentField;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string Agent
	{
		get
		{
			return agentField;
		}
		set
		{
			agentField = value;
		}
	}
}
