using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200003E RID: 62
	public class SPUserProfilePage : SPSimpleUsageEvent
	{
		// Token: 0x060002EB RID: 747 RVA: 0x0007529B File Offset: 0x0007349B
		public SPUserProfilePage(string pAction, string pProfileOwner, string pYammerSwitchOn)
		{
			this.Action = pAction;
			this.ProfileOwner = pProfileOwner;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000752B8 File Offset: 0x000734B8
		internal SPUserProfilePage()
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000752C0 File Offset: 0x000734C0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Action", this.Action },
					{ "ProfileOwner", this.ProfileOwner },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00075307 File Offset: 0x00073507
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPUserProfilePage", this.PropertyDictionary);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0007531C File Offset: 0x0007351C
		public static void WriteLog(string pAction, string pProfileOwner, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPUserProfilePage", new Dictionary<string, object>
			{
				{ "Action", pAction },
				{ "ProfileOwner", pProfileOwner },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000FF RID: 255
		internal string Action;

		// Token: 0x04000100 RID: 256
		internal string ProfileOwner;

		// Token: 0x04000101 RID: 257
		internal string YammerSwitchOn;
	}
}
