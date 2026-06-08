using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetServiceConfigurationType : BaseRequestType
{
	private EmailAddressType actingAsField;

	private ServiceConfigurationType[] requestedConfigurationField;

	public EmailAddressType ActingAs
	{
		get
		{
			return actingAsField;
		}
		set
		{
			actingAsField = value;
		}
	}

	[XmlArrayItem("ConfigurationName", IsNullable = false)]
	public ServiceConfigurationType[] RequestedConfiguration
	{
		get
		{
			return requestedConfigurationField;
		}
		set
		{
			requestedConfigurationField = value;
		}
	}
}
