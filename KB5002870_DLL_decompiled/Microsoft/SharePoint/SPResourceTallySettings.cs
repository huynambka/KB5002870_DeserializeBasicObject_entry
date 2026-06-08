using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPResourceTallySettings
{
	internal SPLongTickTimer Timer { get; private set; }

	internal SPResourceKind ResourceKind { get; private set; }

	internal SPResourceTallyDistributedCache DistributedCache { get; private set; }

	internal int LogLimit { get; private set; }

	internal int Limit { get; private set; }

	internal SPResourceTallyType ResourceTallyType { get; private set; }

	internal Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits { get; private set; }

	internal SPResourceTallySettings(SPLongTickTimer timer, SPResourceKind resourceKind, SPResourceTallyDistributedCache distributedCache, int logLimit, int limit, SPResourceTallyType tallyType, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
	{
		Timer = timer;
		ResourceKind = resourceKind;
		DistributedCache = distributedCache;
		LogLimit = logLimit;
		Limit = limit;
		ResourceTallyType = tallyType;
		CustomThrottlingLimits = customThrottlingLimits;
	}
}
