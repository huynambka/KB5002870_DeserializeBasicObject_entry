using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Utils.Azure;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public interface IAzureBackendApiConfiguration : IAzureApiConfiguration
{
	[ConfigProperty(DefaultValue = 2)]
	int NumberOfFlows { get; }

	[ConfigProperty(DefaultValue = false)]
	bool ProfileFlows { get; }

	[ConfigProperty(DefaultValue = 2)]
	int NumberOfGetWorkThreads { get; }

	[ConfigProperty(DefaultValue = 2)]
	int NumberOfSendUpdateThreads { get; }

	[ConfigProperty(DefaultValue = false)]
	bool SsaPaused { get; }

	[ConfigProperty(DefaultValue = true)]
	bool ShouldRunContentPush { get; }
}
