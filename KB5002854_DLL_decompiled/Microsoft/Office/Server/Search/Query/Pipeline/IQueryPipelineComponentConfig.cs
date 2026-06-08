using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

public interface IQueryPipelineComponentConfig
{
	[ConfigProperty(DefaultValue = null)]
	int TestProperty { get; }
}
