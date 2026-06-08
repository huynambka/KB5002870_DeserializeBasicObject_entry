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
[XmlRoot(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd", IsNullable = false)]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class ServiceInfo
{
	private ServiceInfoSetting[] configurationField;

	private Machine[] machineField;

	private RoleEntry[] roleField;

	private string servicePoolHostnameField;

	private string cdnHostnameField;

	[XmlArrayItem("Setting", IsNullable = false)]
	public ServiceInfoSetting[] Configuration
	{
		get
		{
			return configurationField;
		}
		set
		{
			configurationField = value;
		}
	}

	[XmlElement("Machine")]
	public Machine[] Machine
	{
		get
		{
			return machineField;
		}
		set
		{
			machineField = value;
		}
	}

	[XmlElement("Role")]
	public RoleEntry[] Role
	{
		get
		{
			return roleField;
		}
		set
		{
			roleField = value;
		}
	}

	[XmlAttribute]
	public string ServicePoolHostname
	{
		get
		{
			return servicePoolHostnameField;
		}
		set
		{
			servicePoolHostnameField = value;
		}
	}

	[XmlAttribute]
	public string CdnHostname
	{
		get
		{
			return cdnHostnameField;
		}
		set
		{
			cdnHostnameField = value;
		}
	}
}
