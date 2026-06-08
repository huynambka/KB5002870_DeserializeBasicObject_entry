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
public class RoleEntryAgents
{
	private AgentEntry[] itemsField;

	[XmlElement("AdminAgent", typeof(AdminAgentEntry))]
	[XmlElement("ConsoleAgent", typeof(ConsoleAgentEntry))]
	[XmlElement("ObserverAgent", typeof(ObserverAgentEntry))]
	[XmlElement("StartupAgent", typeof(StartupAgentEntry))]
	[XmlElement("Watchdog", typeof(WatchdogEntry))]
	[XmlElement("WebSiteAgent", typeof(WebSiteAgentEntry))]
	public AgentEntry[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
		}
	}
}
