using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003777 RID: 14199
	internal interface ISecureStoreDetails
	{
		// Token: 0x1700A74D RID: 42829
		// (get) Token: 0x06020E3D RID: 134717
		// (set) Token: 0x06020E3E RID: 134718
		string TargetApplicationId { get; set; }

		// Token: 0x1700A74E RID: 42830
		// (get) Token: 0x06020E3F RID: 134719
		// (set) Token: 0x06020E40 RID: 134720
		ISecureStoreProvider SecureStoreProvider { get; set; }

		// Token: 0x06020E41 RID: 134721
		void Reset();
	}
}
