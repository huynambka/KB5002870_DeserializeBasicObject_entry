using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface ICacheChangeInfo
{
	long Token { get; }

	bool IsDeleted { get; }

	Identity Identity { get; }

	IOfflineEntityInstance GetOfflineEntityInstance();
}
