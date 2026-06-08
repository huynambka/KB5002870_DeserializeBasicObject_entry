using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A4 RID: 1700
	[Guid("3DFF317A-1DD9-4971-A9EE-AC7603BC71C5")]
	[Serializable]
	internal class SPInternalAppStateTimerJobState : SPPersistedObject
	{
		// Token: 0x060042FA RID: 17146 RVA: 0x00212DAA File Offset: 0x00210FAA
		public SPInternalAppStateTimerJobState()
		{
		}

		// Token: 0x060042FB RID: 17147 RVA: 0x00212DB2 File Offset: 0x00210FB2
		public SPInternalAppStateTimerJobState(SPService parent)
			: base("SPInternalAppStateTimerJobState" + parent.Id, parent)
		{
			this.lastAppStateSyncTime = new DateTime(0L);
			this.numberOfSubsequentAppStateSyncFailures = 0;
		}

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x060042FC RID: 17148 RVA: 0x00212DE4 File Offset: 0x00210FE4
		// (set) Token: 0x060042FD RID: 17149 RVA: 0x00212DEC File Offset: 0x00210FEC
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

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x060042FE RID: 17150 RVA: 0x00212DF5 File Offset: 0x00210FF5
		// (set) Token: 0x060042FF RID: 17151 RVA: 0x00212DFD File Offset: 0x00210FFD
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

		// Token: 0x04002AC3 RID: 10947
		[Persisted]
		private DateTime lastAppStateSyncTime;

		// Token: 0x04002AC4 RID: 10948
		[Persisted]
		private int numberOfSubsequentAppStateSyncFailures;
	}
}
