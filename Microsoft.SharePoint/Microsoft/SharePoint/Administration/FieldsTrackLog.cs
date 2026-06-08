using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000070 RID: 112
	internal class FieldsTrackLog : SPSimpleUsageEvent
	{
		// Token: 0x060003E5 RID: 997 RVA: 0x000794ED File Offset: 0x000776ED
		public FieldsTrackLog(string pActionType, string pTypeName, string pHostAgent)
		{
			this.ActionType = pActionType;
			this.TypeName = pTypeName;
			this.HostAgent = pHostAgent;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0007950A File Offset: 0x0007770A
		internal FieldsTrackLog()
		{
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00079514 File Offset: 0x00077714
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ActionType", this.ActionType },
					{ "TypeName", this.TypeName },
					{ "HostAgent", this.HostAgent }
				};
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0007955B File Offset: 0x0007775B
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("FieldsTrackLog", this.PropertyDictionary);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00079570 File Offset: 0x00077770
		public static void WriteLog(string pActionType, string pTypeName, string pHostAgent)
		{
			SPSimpleUsageEventLog.WriteLog("FieldsTrackLog", new Dictionary<string, object>
			{
				{ "ActionType", pActionType },
				{ "TypeName", pTypeName },
				{ "HostAgent", pHostAgent }
			});
		}

		// Token: 0x04000226 RID: 550
		internal string ActionType;

		// Token: 0x04000227 RID: 551
		internal string TypeName;

		// Token: 0x04000228 RID: 552
		internal string HostAgent;
	}
}
