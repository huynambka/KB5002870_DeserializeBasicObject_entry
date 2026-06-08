using System;

namespace Microsoft.BusinessData.Offlining;

public interface IAuthoritativeDataInformation
{
	AuthoritativeDataStatus Status { get; }

	int RetryCount { get; }

	DateTime LastRefreshed { get; }

	DateTime ExpireAfter { get; }

	Exception LastException { get; }
}
