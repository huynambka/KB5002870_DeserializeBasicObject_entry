using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200339B RID: 13211
	internal class Killswitch
	{
		// Token: 0x0601EEE6 RID: 126694 RVA: 0x00AA9A97 File Offset: 0x00AA7C97
		private Killswitch(string name, int debugFlag, Killswitch.DefaultKillswitchBehavior type)
		{
			this.m_name = name;
			this.m_debugFlag = debugFlag;
			this.m_type = type;
		}

		// Token: 0x17009FE4 RID: 40932
		// (get) Token: 0x0601EEE7 RID: 126695 RVA: 0x00AA9AB4 File Offset: 0x00AA7CB4
		public int DebugFlag
		{
			get
			{
				return this.m_debugFlag;
			}
		}

		// Token: 0x0601EEE8 RID: 126696 RVA: 0x00AA9ABC File Offset: 0x00AA7CBC
		public void Test()
		{
			bool flag = SPFarm.LocalOrThrow.ServerDebugFlags.Contains(this.m_debugFlag);
			if (this.m_type == Killswitch.DefaultKillswitchBehavior.ThrowException)
			{
				flag = !flag;
			}
			if (flag)
			{
				throw new SyncDriveNotAvailableException("SPFileSync_Disabled");
			}
		}

		// Token: 0x040198BC RID: 104636
		private string m_name;

		// Token: 0x040198BD RID: 104637
		private int m_debugFlag;

		// Token: 0x040198BE RID: 104638
		private Killswitch.DefaultKillswitchBehavior m_type;

		// Token: 0x040198BF RID: 104639
		public static readonly Killswitch Global = new Killswitch("DisableSkyDriveSync", 100, Killswitch.DefaultKillswitchBehavior.DoNothing);

		// Token: 0x040198C0 RID: 104640
		public static readonly Killswitch WriteAccess = new Killswitch("DisableSkyDriveSync_Write", 102, Killswitch.DefaultKillswitchBehavior.DoNothing);

		// Token: 0x0200339C RID: 13212
		private enum DefaultKillswitchBehavior
		{
			// Token: 0x040198C2 RID: 104642
			DoNothing,
			// Token: 0x040198C3 RID: 104643
			ThrowException
		}
	}
}
