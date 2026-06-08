using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200003D RID: 61
	public class SPSocialFollowing : SPSimpleUsageEvent
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x0007518F File Offset: 0x0007338F
		public SPSocialFollowing(string pFollowingType, string pTargetObjectType, string pTargetObjectId, string pResultType, string pYammerSwitchOn)
		{
			this.FollowingType = pFollowingType;
			this.TargetObjectType = pTargetObjectType;
			this.TargetObjectId = pTargetObjectId;
			this.ResultType = pResultType;
			this.YammerSwitchOn = pYammerSwitchOn;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000751BC File Offset: 0x000733BC
		internal SPSocialFollowing()
		{
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x000751C4 File Offset: 0x000733C4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "FollowingType", this.FollowingType },
					{ "TargetObjectType", this.TargetObjectType },
					{ "TargetObjectId", this.TargetObjectId },
					{ "ResultType", this.ResultType },
					{ "YammerSwitchOn", this.YammerSwitchOn }
				};
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0007522D File Offset: 0x0007342D
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialFollowing", this.PropertyDictionary);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00075240 File Offset: 0x00073440
		public static void WriteLog(string pFollowingType, string pTargetObjectType, string pTargetObjectId, string pResultType, string pYammerSwitchOn)
		{
			SPSimpleUsageEventLog.WriteLog("SPSocialFollowing", new Dictionary<string, object>
			{
				{ "FollowingType", pFollowingType },
				{ "TargetObjectType", pTargetObjectType },
				{ "TargetObjectId", pTargetObjectId },
				{ "ResultType", pResultType },
				{ "YammerSwitchOn", pYammerSwitchOn }
			});
		}

		// Token: 0x040000FA RID: 250
		internal string FollowingType;

		// Token: 0x040000FB RID: 251
		internal string TargetObjectType;

		// Token: 0x040000FC RID: 252
		internal string TargetObjectId;

		// Token: 0x040000FD RID: 253
		internal string ResultType;

		// Token: 0x040000FE RID: 254
		internal string YammerSwitchOn;
	}
}
