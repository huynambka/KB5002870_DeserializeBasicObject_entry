using System.Configuration;

namespace Microsoft.SharePoint.Client;

internal class ClientServiceHostElement : ConfigurationElement
{
	[ConfigurationProperty("type", IsRequired = true, IsKey = true)]
	public string Type
	{
		get
		{
			return (string)base["type"];
		}
		set
		{
			base["type"] = value;
		}
	}
}
