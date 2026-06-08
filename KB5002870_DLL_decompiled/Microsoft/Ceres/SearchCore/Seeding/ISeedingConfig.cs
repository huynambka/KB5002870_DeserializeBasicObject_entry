using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Ceres.SearchCore.Seeding;

public interface ISeedingConfig
{
	[ConfigProperty(DefaultValue = null)]
	string IndexSystem { get; }

	[ConfigProperty(DefaultValue = null)]
	string IndexCell { get; }
}
