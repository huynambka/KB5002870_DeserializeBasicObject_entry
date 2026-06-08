using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000035 RID: 53
	public class SPSocialActionLog : SPSimpleUsageEvent
	{
		// Token: 0x060002BE RID: 702 RVA: 0x000744A7 File Offset: 0x000726A7
		public SPSocialActionLog(string pName, string pMBEntityType, string pYammerSwitchOn)
		{
			this.Name = pName;
			this.MBEntityType = pMBEntityType;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000744C4 File Offset: 0x000726C4
		internal SPSocialActionLog()
		{
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x000744CC File Offset: 0x000726CC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Name", this.Name },
					{ "MBEntityType", this.MBEntityType },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00074513 File Offset: 0x00072713
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialActionLog", this.PropertyDictionary);
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00074528 File Offset: 0x00072728
		public static void WriteLog(string pName, string pMBEntityType, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialActionLog", new Dictionary<string, object>
			{
				{ "Name", pName },
				{ "MBEntityType", pMBEntityType },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000BA RID: 186
		internal string Name;

		// Token: 0x040000BB RID: 187
		internal string MBEntityType;

		// Token: 0x040000BC RID: 188
		internal string YammerSwitchOn;
	}
}
