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
[XmlInclude(typeof(AdminAgentEntry))]
[XmlInclude(typeof(ConsoleAgentEntry))]
[XmlInclude(typeof(ObserverAgentEntry))]
[XmlInclude(typeof(StartupAgentEntry))]
[XmlInclude(typeof(WatchdogEntry))]
[XmlInclude(typeof(WebSiteAgentEntry))]
[XmlType(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class AgentEntry
{
	private string nameField;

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
}
