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
[XmlInclude(typeof(WatchdogEntry))]
[XmlType(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class ConsoleAgentEntry : AgentEntry
{
	private ConsoleAgentEntryEndpoint[] endpointField;

	private int restartIntervalField;

	private string executableField;

	[XmlElement("Endpoint")]
	public ConsoleAgentEntryEndpoint[] Endpoint
	{
		get
		{
			return endpointField;
		}
		set
		{
			endpointField = value;
		}
	}

	[XmlAttribute]
	public int RestartInterval
	{
		get
		{
			return restartIntervalField;
		}
		set
		{
			restartIntervalField = value;
		}
	}

	[XmlAttribute]
	public string Executable
	{
		get
		{
			return executableField;
		}
		set
		{
			executableField = value;
		}
	}
}
