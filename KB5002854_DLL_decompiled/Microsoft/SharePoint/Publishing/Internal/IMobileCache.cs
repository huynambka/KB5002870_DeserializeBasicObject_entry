using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface IMobileCache : ICacheAble
{
	Dictionary<string, CachedMobileChannelBase> AllMobileChannels { get; }

	CachedMobileChannelBase[] ActiveMobileChannels { get; }

	Dictionary<string, CachedMappingTargetMasterPage> GetMasterPageMapping(SPWeb web, bool isElevatedWeb = false);
}
