using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200374B RID: 14155
	[Guid("DC81ADA7-49E6-41fb-8667-1818A9E15EA7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class PersistedSafetyNetStruct : SPPersistedObject
	{
		// Token: 0x06020BFA RID: 134138 RVA: 0x00B5B22B File Offset: 0x00B5942B
		public PersistedSafetyNetStruct()
		{
		}

		// Token: 0x06020BFB RID: 134139 RVA: 0x00B5B234 File Offset: 0x00B59434
		internal PersistedSafetyNetStruct(string name, SPPersistedObject parent, SafetyNetStruct safetyNetStruct)
			: base(name, parent)
		{
			this.throttleScope = safetyNetStruct.ThrottleScope;
			this.throttleType = safetyNetStruct.ThrottleType;
			this.maxLimit = safetyNetStruct.MaxLimit;
			this.defaultLimit = safetyNetStruct.DefaultLimit;
			this.enabled = safetyNetStruct.Enabled;
			this.proxyId = safetyNetStruct.ProxyId;
		}

		// Token: 0x06020BFC RID: 134140 RVA: 0x00B5B291 File Offset: 0x00B59491
		internal SafetyNetStruct GetSafetyNetStruct()
		{
			return new SafetyNetStruct(this.throttleScope, this.throttleType, this.maxLimit, this.defaultLimit, this.enabled, this.proxyId);
		}

		// Token: 0x06020BFD RID: 134141 RVA: 0x00B5B2BC File Offset: 0x00B594BC
		internal void Update(SafetyNetStruct safetyNetStruct)
		{
			this.throttleScope = safetyNetStruct.ThrottleScope;
			this.throttleType = safetyNetStruct.ThrottleType;
			this.maxLimit = safetyNetStruct.MaxLimit;
			this.defaultLimit = safetyNetStruct.DefaultLimit;
			this.enabled = safetyNetStruct.Enabled;
			this.proxyId = safetyNetStruct.ProxyId;
		}

		// Token: 0x0401AA99 RID: 109209
		[Persisted]
		private ThrottleScope throttleScope;

		// Token: 0x0401AA9A RID: 109210
		[Persisted]
		private ThrottleType throttleType;

		// Token: 0x0401AA9B RID: 109211
		[Persisted]
		private int maxLimit;

		// Token: 0x0401AA9C RID: 109212
		[Persisted]
		private int defaultLimit;

		// Token: 0x0401AA9D RID: 109213
		[Persisted]
		private bool enabled;

		// Token: 0x0401AA9E RID: 109214
		[Persisted]
		private Guid proxyId;
	}
}
