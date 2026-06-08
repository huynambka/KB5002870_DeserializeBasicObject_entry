using System.Configuration;

namespace Microsoft.AnalysisServices.Streaming.Configuration;

public sealed class ClientCertificateConfigElement : ConfigurationElement
{
	public string Thumbprint
	{
		get
		{
			return (string)base["thumbprint"];
		}
		set
		{
			base["thumbprint"] = value;
		}
	}

	public ClientCertificateConfigElement()
	{
		StringValidator validator = new StringValidator(1);
		ConfigurationProperty property = new ConfigurationProperty("thumbprint", typeof(string), null, null, validator, ConfigurationPropertyOptions.IsRequired);
		Properties.Add(property);
	}
}
