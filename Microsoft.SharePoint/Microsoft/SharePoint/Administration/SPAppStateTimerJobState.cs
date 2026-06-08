using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000684 RID: 1668
	[Guid("AF6026AC-890E-4CA4-8453-48EB6283D2C9")]
	[Serializable]
	internal class SPAppStateTimerJobState : SPPersistedObject
	{
		// Token: 0x060041C5 RID: 16837 RVA: 0x0020D3B0 File Offset: 0x0020B5B0
		public SPAppStateTimerJobState()
		{
		}

		// Token: 0x060041C6 RID: 16838 RVA: 0x0020D3B8 File Offset: 0x0020B5B8
		public SPAppStateTimerJobState(SPService parent)
			: base("SPAppStateTimerJobState" + parent.Id, parent)
		{
			this.revokedClientIds = new List<Guid>();
			this.lastAppStateSyncTime = new DateTime(0L);
			this.lastFastAppRevokeSyncTime = new DateTime(0L);
			this.numberOfSubsequentFastRevocationFailures = 0;
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x060041C7 RID: 16839 RVA: 0x0020D40D File Offset: 0x0020B60D
		// (set) Token: 0x060041C8 RID: 16840 RVA: 0x0020D415 File Offset: 0x0020B615
		internal List<Guid> RevokedClientIds
		{
			get
			{
				return this.revokedClientIds;
			}
			set
			{
				this.revokedClientIds = value;
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x060041C9 RID: 16841 RVA: 0x0020D41E File Offset: 0x0020B61E
		// (set) Token: 0x060041CA RID: 16842 RVA: 0x0020D426 File Offset: 0x0020B626
		internal List<string> RevokedAssets
		{
			get
			{
				return this.revokedAssets;
			}
			set
			{
				this.revokedAssets = value;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x060041CB RID: 16843 RVA: 0x0020D42F File Offset: 0x0020B62F
		// (set) Token: 0x060041CC RID: 16844 RVA: 0x0020D437 File Offset: 0x0020B637
		internal DateTime LastAppStateSyncTime
		{
			get
			{
				return this.lastAppStateSyncTime;
			}
			set
			{
				this.lastAppStateSyncTime = value;
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x060041CD RID: 16845 RVA: 0x0020D440 File Offset: 0x0020B640
		// (set) Token: 0x060041CE RID: 16846 RVA: 0x0020D448 File Offset: 0x0020B648
		internal DateTime LastFastAppRevokeSyncTime
		{
			get
			{
				return this.lastFastAppRevokeSyncTime;
			}
			set
			{
				this.lastFastAppRevokeSyncTime = value;
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x060041CF RID: 16847 RVA: 0x0020D451 File Offset: 0x0020B651
		// (set) Token: 0x060041D0 RID: 16848 RVA: 0x0020D459 File Offset: 0x0020B659
		internal int NumberOfSubsequentFastRevocationFailures
		{
			get
			{
				return this.numberOfSubsequentFastRevocationFailures;
			}
			set
			{
				this.numberOfSubsequentFastRevocationFailures = value;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x060041D1 RID: 16849 RVA: 0x0020D462 File Offset: 0x0020B662
		// (set) Token: 0x060041D2 RID: 16850 RVA: 0x0020D46A File Offset: 0x0020B66A
		internal int NumberOfSubsequentAppStateSyncFailures
		{
			get
			{
				return this.numberOfSubsequentAppStateSyncFailures;
			}
			set
			{
				this.numberOfSubsequentAppStateSyncFailures = value;
			}
		}

		// Token: 0x04002A54 RID: 10836
		[Persisted]
		private DateTime lastAppStateSyncTime;

		// Token: 0x04002A55 RID: 10837
		[Persisted]
		private DateTime lastFastAppRevokeSyncTime;

		// Token: 0x04002A56 RID: 10838
		[Persisted]
		private List<string> revokedAssets;

		// Token: 0x04002A57 RID: 10839
		[Persisted]
		private List<Guid> revokedClientIds;

		// Token: 0x04002A58 RID: 10840
		[Persisted]
		private int numberOfSubsequentFastRevocationFailures;

		// Token: 0x04002A59 RID: 10841
		[Persisted]
		private int numberOfSubsequentAppStateSyncFailures;
	}
}
