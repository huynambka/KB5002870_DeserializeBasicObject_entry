using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003778 RID: 14200
	internal class SecureStoreDetails : ISecureStoreDetails
	{
		// Token: 0x1700A74F RID: 42831
		// (get) Token: 0x06020E42 RID: 134722 RVA: 0x00B64C0A File Offset: 0x00B62E0A
		// (set) Token: 0x06020E43 RID: 134723 RVA: 0x00B64C12 File Offset: 0x00B62E12
		public string TargetApplicationId { get; set; }

		// Token: 0x1700A750 RID: 42832
		// (get) Token: 0x06020E44 RID: 134724 RVA: 0x00B64C1B File Offset: 0x00B62E1B
		// (set) Token: 0x06020E45 RID: 134725 RVA: 0x00B64C23 File Offset: 0x00B62E23
		public ISecureStoreProvider SecureStoreProvider { get; set; }

		// Token: 0x06020E46 RID: 134726 RVA: 0x00B64C2C File Offset: 0x00B62E2C
		public void Reset()
		{
			this.TargetApplicationId = string.Empty;
			this.SecureStoreProvider = null;
		}
	}
}
