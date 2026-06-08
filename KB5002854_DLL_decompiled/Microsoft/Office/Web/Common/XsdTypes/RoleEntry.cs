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
[XmlType(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class RoleEntry
{
	private RoleEntryAgents agentsField;

	private Site[] sitesField;

	private string nameField;

	public RoleEntryAgents Agents
	{
		get
		{
			return agentsField;
		}
		set
		{
			agentsField = value;
		}
	}

	[XmlArrayItem(IsNullable = false)]
	public Site[] Sites
	{
		get
		{
			return sitesField;
		}
		set
		{
			sitesField = value;
		}
	}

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
