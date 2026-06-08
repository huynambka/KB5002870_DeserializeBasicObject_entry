using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000043 RID: 67
	internal class TouchApp2 : SPSimpleUsageEvent
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00075782 File Offset: 0x00073982
		public TouchApp2(string pTag, int pLevel, string pMessage, string pUserAgent, string pLastSeenCorrelationId)
		{
			this.Tag = pTag;
			this.Level = pLevel;
			this.Message = pMessage;
			this.UserAgent = pUserAgent;
			this.LastSeenCorrelationId = pLastSeenCorrelationId;
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000757AF File Offset: 0x000739AF
		internal TouchApp2()
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000757B8 File Offset: 0x000739B8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Tag", this.Tag },
					{ "Level", this.Level },
					{ "Message", this.Message },
					{ "UserAgent", this.UserAgent },
					{ "LastSeenCorrelationId", this.LastSeenCorrelationId }
				};
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00075826 File Offset: 0x00073A26
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TouchApp2", this.PropertyDictionary);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00075838 File Offset: 0x00073A38
		public static void WriteLog(string pTag, int pLevel, string pMessage, string pUserAgent, string pLastSeenCorrelationId)
		{
			SPSimpleUsageEventLog.WriteLog("TouchApp2", new Dictionary<string, object>
			{
				{ "Tag", pTag },
				{ "Level", pLevel },
				{ "Message", pMessage },
				{ "UserAgent", pUserAgent },
				{ "LastSeenCorrelationId", pLastSeenCorrelationId }
			});
		}

		// Token: 0x04000113 RID: 275
		internal string Tag;

		// Token: 0x04000114 RID: 276
		internal int Level;

		// Token: 0x04000115 RID: 277
		internal string Message;

		// Token: 0x04000116 RID: 278
		internal string UserAgent;

		// Token: 0x04000117 RID: 279
		internal string LastSeenCorrelationId;
	}
}
