using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B2E RID: 2862
	internal class SPConnectedServiceApplicationCollection : SPPersistedChildCollection<SPConnectedServiceApplication>
	{
		// Token: 0x06007A7E RID: 31358 RVA: 0x00387138 File Offset: 0x00385338
		public SPConnectedServiceApplicationCollection(SPTopologyWebServiceApplicationProxy proxy)
			: base(proxy)
		{
		}
	}
}
