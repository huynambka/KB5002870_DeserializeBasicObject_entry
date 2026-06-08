using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A7E RID: 2686
	internal class SPWellKnownAppPermission : SPAutoSerializingObject
	{
		// Token: 0x17002138 RID: 8504
		// (get) Token: 0x060072CB RID: 29387 RVA: 0x0034DB7D File Offset: 0x0034BD7D
		// (set) Token: 0x060072CC RID: 29388 RVA: 0x0034DB85 File Offset: 0x0034BD85
		internal Guid ProviderTypeId
		{
			get
			{
				return this.providerTypeId;
			}
			set
			{
				this.providerTypeId = value;
			}
		}

		// Token: 0x17002139 RID: 8505
		// (get) Token: 0x060072CD RID: 29389 RVA: 0x0034DB8E File Offset: 0x0034BD8E
		// (set) Token: 0x060072CE RID: 29390 RVA: 0x0034DB96 File Offset: 0x0034BD96
		internal byte[] Permissions
		{
			get
			{
				return this.permissions;
			}
			set
			{
				this.permissions = value;
			}
		}

		// Token: 0x04004292 RID: 17042
		[Persisted]
		private Guid providerTypeId;

		// Token: 0x04004293 RID: 17043
		[Persisted]
		private byte[] permissions;
	}
}
