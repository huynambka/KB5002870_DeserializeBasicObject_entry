using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Office.Server.Search.Query;

public interface ISharePointFlowConfigurationComponentConfig
{
	[ConfigProperty(DefaultValue = null)]
	string NodeName { get; }
}
