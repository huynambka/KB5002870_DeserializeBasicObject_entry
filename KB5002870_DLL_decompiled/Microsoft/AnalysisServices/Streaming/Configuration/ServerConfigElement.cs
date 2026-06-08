using System.Configuration;

namespace Microsoft.AnalysisServices.Streaming.Configuration;

public sealed class ServerConfigElement : ConfigurationElement
{
	public string Server
	{
		get
		{
			return (string)base["server"];
		}
		set
		{
			base["server"] = value;
		}
	}

	public ServerConfigElement()
	{
		StringValidator validator = new StringValidator(1);
		ConfigurationProperty property = new ConfigurationProperty("server", typeof(string), null, null, validator, ConfigurationPropertyOptions.IsRequired);
		Properties.Add(property);
	}

	public ServerConfigElement(string dataSource)
		: this()
	{
		Server = dataSource;
	}
}
