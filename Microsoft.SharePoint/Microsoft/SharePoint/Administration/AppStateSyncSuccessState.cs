using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200068A RID: 1674
	internal class AppStateSyncSuccessState
	{
		// Token: 0x060041EB RID: 16875 RVA: 0x0020DBC8 File Offset: 0x0020BDC8
		public AppStateSyncSuccessState()
		{
			this.atLeastOneAppStateQueryFailed = false;
			this.atLeastOneDatabaseReadWriteFailed = false;
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x060041EC RID: 16876 RVA: 0x0020DBDE File Offset: 0x0020BDDE
		// (set) Token: 0x060041ED RID: 16877 RVA: 0x0020DBE6 File Offset: 0x0020BDE6
		public bool AtLeastOneAppStateQueryFailed
		{
			get
			{
				return this.atLeastOneAppStateQueryFailed;
			}
			set
			{
				this.atLeastOneAppStateQueryFailed = value;
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x060041EE RID: 16878 RVA: 0x0020DBEF File Offset: 0x0020BDEF
		// (set) Token: 0x060041EF RID: 16879 RVA: 0x0020DBF7 File Offset: 0x0020BDF7
		public bool AtLeastOneDatabaseReadWriteFailed
		{
			get
			{
				return this.atLeastOneDatabaseReadWriteFailed;
			}
			set
			{
				this.atLeastOneDatabaseReadWriteFailed = value;
			}
		}

		// Token: 0x04002A67 RID: 10855
		private bool atLeastOneAppStateQueryFailed;

		// Token: 0x04002A68 RID: 10856
		private bool atLeastOneDatabaseReadWriteFailed;
	}
}
