using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Guid("BAA5F77F-77F5-4294-9A17-4DB655EAA915")]
internal class SPXmlDocCacheRefreshSentinel : SPPersistedObject
{
	public static Guid WellKnownId = new Guid("586E0958-C3F4-46bf-ADDA-C348467914D4");

	public SPXmlDocCacheRefreshSentinel()
	{
	}

	private SPXmlDocCacheRefreshSentinel(SPFarm farm)
		: base(string.Empty, farm, WellKnownId)
	{
	}

	public static void FlushAllCachesInFarm(SPFarm farm)
	{
		SPXmlDocCacheRefreshSentinel sPXmlDocCacheRefreshSentinel = new SPXmlDocCacheRefreshSentinel(farm);
		sPXmlDocCacheRefreshSentinel.Update(ensure: true);
		sPXmlDocCacheRefreshSentinel.Update();
	}
}
