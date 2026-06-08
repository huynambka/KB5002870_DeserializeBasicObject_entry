using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001754 RID: 5972
	[Guid("BAA5F77F-77F5-4294-9A17-4DB655EAA915")]
	internal class SPXmlDocCacheRefreshSentinel : SPPersistedObject
	{
		// Token: 0x0600F777 RID: 63351 RVA: 0x00609505 File Offset: 0x00607705
		public SPXmlDocCacheRefreshSentinel()
		{
		}

		// Token: 0x0600F778 RID: 63352 RVA: 0x0060950D File Offset: 0x0060770D
		private SPXmlDocCacheRefreshSentinel(SPFarm farm)
			: base(string.Empty, farm, SPXmlDocCacheRefreshSentinel.WellKnownId)
		{
		}

		// Token: 0x0600F779 RID: 63353 RVA: 0x00609520 File Offset: 0x00607720
		public static void FlushAllCachesInFarm(SPFarm farm)
		{
			SPXmlDocCacheRefreshSentinel spxmlDocCacheRefreshSentinel = new SPXmlDocCacheRefreshSentinel(farm);
			spxmlDocCacheRefreshSentinel.Update(true);
			spxmlDocCacheRefreshSentinel.Update();
		}

		// Token: 0x040099CE RID: 39374
		public static Guid WellKnownId = new Guid("586E0958-C3F4-46bf-ADDA-C348467914D4");
	}
}
