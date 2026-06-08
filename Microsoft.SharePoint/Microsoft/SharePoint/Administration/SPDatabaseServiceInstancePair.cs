using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200082A RID: 2090
	public class SPDatabaseServiceInstancePair
	{
		// Token: 0x17001803 RID: 6147
		// (get) Token: 0x060055FB RID: 22011 RVA: 0x00299B14 File Offset: 0x00297D14
		public SPDatabaseServiceInstance ServiceInstance
		{
			get
			{
				return this._serviceInstance;
			}
		}

		// Token: 0x17001804 RID: 6148
		// (get) Token: 0x060055FC RID: 22012 RVA: 0x00299B1C File Offset: 0x00297D1C
		public SPDatabaseServiceInstance FailoverServiceInstance
		{
			get
			{
				return this._failoverServiceInstance;
			}
		}

		// Token: 0x060055FD RID: 22013 RVA: 0x00299B24 File Offset: 0x00297D24
		public SPDatabaseServiceInstancePair(SPDatabaseServiceInstance serviceInstance, SPDatabaseServiceInstance failoverServiceInstance)
		{
			this._serviceInstance = serviceInstance;
			this._failoverServiceInstance = failoverServiceInstance;
		}

		// Token: 0x04003488 RID: 13448
		private readonly SPDatabaseServiceInstance _serviceInstance;

		// Token: 0x04003489 RID: 13449
		private readonly SPDatabaseServiceInstance _failoverServiceInstance;
	}
}
