using Microsoft.Ceres.CoreServices.Services.Configuration;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

public interface IJournalShipperConfig
{
	[ConfigProperty(DefaultValue = null)]
	string IndexSystem { get; }

	[ConfigProperty(DefaultValue = null)]
	string IndexCell { get; }

	[ConfigProperty(DefaultValue = 900)]
	int LeaveBehindTimeoutInSeconds { get; }

	[ConfigProperty(DefaultValue = 10)]
	int OptimisticLeaveBehindInSeconds { get; }
}
