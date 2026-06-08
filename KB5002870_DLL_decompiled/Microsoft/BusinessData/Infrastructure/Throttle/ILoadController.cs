using Microsoft.BusinessData.SystemSpecific;

namespace Microsoft.BusinessData.Infrastructure.Throttle;

public interface ILoadController
{
	bool ContainsThrottleRule(ThrottleScope throttleScope, ThrottleType throttleType);

	bool IsThrottleRuleEnabled(ThrottleScope throttleScope, ThrottleType throttleType);

	int GetThrottleRuleDefault(ThrottleScope throttleScope, ThrottleType throttleType);

	int GetThrottleRuleMax(ThrottleScope throttleScope, ThrottleType throttleType);

	void OverrideThrottleRuleDefault(ThrottleScope throttleScope, ThrottleType throttleType, int defaultValue);
}
