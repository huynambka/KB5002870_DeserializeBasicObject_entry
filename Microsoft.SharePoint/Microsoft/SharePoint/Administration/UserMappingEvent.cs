using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000037 RID: 55
	internal class UserMappingEvent : SPSimpleUsageEvent
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x0007486C File Offset: 0x00072A6C
		public UserMappingEvent(string pName, bool psuccess, string pdetailedInfo)
		{
			this.Name = pName;
			this.success = psuccess;
			this.detailedInfo = pdetailedInfo;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00074889 File Offset: 0x00072A89
		internal UserMappingEvent()
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00074894 File Offset: 0x00072A94
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Name", this.Name },
					{ "success", this.success },
					{ "detailedInfo", this.detailedInfo }
				};
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000748E0 File Offset: 0x00072AE0
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("UserMappingEvent", this.PropertyDictionary);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000748F4 File Offset: 0x00072AF4
		public static void WriteLog(string pName, bool psuccess, string pdetailedInfo)
		{
			SPSimpleUsageEventLog.WriteLog("UserMappingEvent", new Dictionary<string, object>
			{
				{ "Name", pName },
				{ "success", psuccess },
				{ "detailedInfo", pdetailedInfo }
			});
		}

		// Token: 0x040000CC RID: 204
		internal string Name;

		// Token: 0x040000CD RID: 205
		internal bool success;

		// Token: 0x040000CE RID: 206
		internal string detailedInfo;
	}
}
