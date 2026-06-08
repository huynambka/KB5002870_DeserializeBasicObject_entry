using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;

namespace Microsoft.SharePoint.Publishing;

internal class CachedMappingTargetMasterPage
{
	public string MasterPageUrl { get; private set; }

	public CachedMappingTargetMasterPage(MappingTargetMasterPage mapping)
	{
		MasterPageUrl = mapping.MasterPageUrl;
	}

	internal int EstimateSize()
	{
		return CachedObjectUtils.EstimateSize(MasterPageUrl);
	}
}
