using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.MicroService.Internal;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct SPMediaAnalysisDataContractComparer : IEqualityComparer<SPMediaAnalysisDataContract>
{
	public bool Equals(SPMediaAnalysisDataContract x, SPMediaAnalysisDataContract y)
	{
		if (x == null)
		{
			return y == null;
		}
		if (y == null)
		{
			return false;
		}
		if (x.WebId.Equals(y.WebId) && x.SiteId.Equals(y.SiteId) && x.ListId.Equals(y.ListId))
		{
			return x.ItemUniqueId.Equals(y.ItemUniqueId);
		}
		return false;
	}

	public int GetHashCode(SPMediaAnalysisDataContract obj)
	{
		if (obj == null)
		{
			return -1;
		}
		return obj.WebId.GetHashCode() ^ obj.SiteId.GetHashCode() ^ obj.ListId.GetHashCode() ^ obj.ItemUniqueId.GetHashCode();
	}
}
