using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A5 RID: 1701
	[Guid("A9A78582-47ED-4565-A95B-80AB3BE7A08D")]
	[Serializable]
	internal class SPInternalAppStateTimerJobSettings : SPPersistedObject
	{
		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06004300 RID: 17152 RVA: 0x00212E06 File Offset: 0x00211006
		// (set) Token: 0x06004301 RID: 17153 RVA: 0x00212E0E File Offset: 0x0021100E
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

		// Token: 0x06004302 RID: 17154 RVA: 0x00212E17 File Offset: 0x00211017
		public SPInternalAppStateTimerJobSettings()
		{
		}

		// Token: 0x06004303 RID: 17155 RVA: 0x00212E1F File Offset: 0x0021101F
		public SPInternalAppStateTimerJobSettings(SPService parent, int appStateTimeInterval)
			: base("SPInternalAppStateTimerJobSettings" + parent.Id, parent)
		{
			this.appStateTimeInterval = appStateTimeInterval;
		}

		// Token: 0x04002AC5 RID: 10949
		[Persisted]
		private int appStateTimeInterval;
	}
}
