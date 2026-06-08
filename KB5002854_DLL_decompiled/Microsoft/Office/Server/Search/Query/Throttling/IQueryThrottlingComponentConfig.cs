using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Office.Server.Search.Query.Throttling;

public interface IQueryThrottlingComponentConfig
{
	[ConfigProperty(DefaultValue = null)]
	string NodeName { get; }
}
