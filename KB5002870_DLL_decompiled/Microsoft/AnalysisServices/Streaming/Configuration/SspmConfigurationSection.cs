using System;
using System.Configuration;

namespace Microsoft.AnalysisServices.Streaming.Configuration;

public sealed class SspmConfigurationSection : ConfigurationSection
{
	[ConfigurationProperty("clientCertificate")]
	public ClientCertificateConfigElement ClientCertificate => (ClientCertificateConfigElement)base["clientCertificate"];

	[ConfigurationProperty("servers", IsRequired = true, IsDefaultCollection = false)]
	public ServersConfigCollection DataSources => (ServersConfigCollection)base["servers"];

	[ConfigurationProperty("usageTracker", IsRequired = false)]
	public string UsageTrackerFQTN => (string)base["usageTracker"];

	public Guid ServiceId => (Guid)base["serviceId"];

	public SspmConfigurationSection()
	{
		ConfigurationProperty property = new ConfigurationProperty("serviceId", typeof(Guid), Guid.Empty);
		Properties.Add(property);
	}

	internal static SspmConfigurationSection GetConfiguration()
	{
		object section = ConfigurationManager.GetSection("sspm");
		return section as SspmConfigurationSection;
	}
}
