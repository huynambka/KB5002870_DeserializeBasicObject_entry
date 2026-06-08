using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200097D RID: 2429
	internal sealed class SPFarmProcessIdentityCollection : SPPersistedTypeCollection<SPProcessIdentity>
	{
		// Token: 0x06006491 RID: 25745 RVA: 0x002F68A1 File Offset: 0x002F4AA1
		internal SPFarmProcessIdentityCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
