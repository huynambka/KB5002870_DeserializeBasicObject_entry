using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000685 RID: 1669
	[Guid("992BBC46-9779-4632-AD15-DE9E4B2CF255")]
	[Serializable]
	internal class SPAppStateTimerJobSettings : SPPersistedObject
	{
		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x060041D3 RID: 16851 RVA: 0x0020D473 File Offset: 0x0020B673
		// (set) Token: 0x060041D4 RID: 16852 RVA: 0x0020D47B File Offset: 0x0020B67B
		public int AppStateTimeInterval
		{
			get
			{
				return this.appStateTimeInterval;
			}
			set
			{
				this.appStateTimeInterval = value;
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x060041D5 RID: 16853 RVA: 0x0020D484 File Offset: 0x0020B684
		// (set) Token: 0x060041D6 RID: 16854 RVA: 0x0020D48C File Offset: 0x0020B68C
		public int FastRevocationTimeInterval
		{
			get
			{
				return this.fastRevocationTimeInterval;
			}
			set
			{
				this.fastRevocationTimeInterval = value;
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x060041D7 RID: 16855 RVA: 0x0020D495 File Offset: 0x0020B695
		// (set) Token: 0x060041D8 RID: 16856 RVA: 0x0020D49D File Offset: 0x0020B69D
		public bool IsDisableListSyncEnabled
		{
			get
			{
				return this.isDisableListSyncEnabled;
			}
			set
			{
				this.isDisableListSyncEnabled = value;
			}
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x0020D4A6 File Offset: 0x0020B6A6
		public SPAppStateTimerJobSettings()
		{
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x0020D4AE File Offset: 0x0020B6AE
		public SPAppStateTimerJobSettings(SPService parent, int appStateTimeInterval, int fastRevokedStateTimeInterval, bool isDisableListSyncEnabled)
			: base("SPAppStateTimerJobSettings" + parent.Id, parent)
		{
			this.appStateTimeInterval = appStateTimeInterval;
			this.fastRevocationTimeInterval = fastRevokedStateTimeInterval;
			this.isDisableListSyncEnabled = isDisableListSyncEnabled;
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x0020D4E2 File Offset: 0x0020B6E2
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x04002A5A RID: 10842
		[Persisted]
		private bool isDisableListSyncEnabled;

		// Token: 0x04002A5B RID: 10843
		[Persisted]
		private int appStateTimeInterval;

		// Token: 0x04002A5C RID: 10844
		[Persisted]
		private int fastRevocationTimeInterval;
	}
}
