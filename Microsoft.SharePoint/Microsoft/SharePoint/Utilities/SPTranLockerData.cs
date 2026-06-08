using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200214E RID: 8526
	internal class SPTranLockerData
	{
		// Token: 0x06014DD0 RID: 85456 RVA: 0x0080A042 File Offset: 0x00808242
		public SPTranLockerData()
		{
			this.m_tranLockerId = Guid.Empty;
		}

		// Token: 0x17006416 RID: 25622
		// (get) Token: 0x06014DD1 RID: 85457 RVA: 0x0080A055 File Offset: 0x00808255
		// (set) Token: 0x06014DD2 RID: 85458 RVA: 0x0080A05D File Offset: 0x0080825D
		public Guid LockerId
		{
			get
			{
				return this.m_tranLockerId;
			}
			set
			{
				this.m_tranLockerId = value;
			}
		}

		// Token: 0x0400D94B RID: 55627
		private Guid m_tranLockerId;
	}
}
