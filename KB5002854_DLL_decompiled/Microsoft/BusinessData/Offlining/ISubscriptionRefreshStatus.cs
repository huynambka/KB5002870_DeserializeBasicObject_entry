using System;

namespace Microsoft.BusinessData.Offlining;

public interface ISubscriptionRefreshStatus
{
	bool HighPriority { get; }

	RefreshStatus RefreshStatus { get; }

	DateTime? LastRefreshed { get; }
}
