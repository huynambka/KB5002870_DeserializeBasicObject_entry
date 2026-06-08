using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200008D RID: 141
	internal class AccessUserFeedback : SPSimpleUsageEvent
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x0007DCBC File Offset: 0x0007BEBC
		public AccessUserFeedback(string pTag, string pFeedback, string pUserAgent, DateTime pClientTime, int pFeedbackType, string pSessionId, string pMisc)
		{
			this.Tag = pTag;
			this.Feedback = pFeedback;
			this.UserAgent = pUserAgent;
			this.ClientTime = pClientTime;
			this.FeedbackType = pFeedbackType;
			this.SessionId = pSessionId;
			this.Misc = pMisc;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0007DCF9 File Offset: 0x0007BEF9
		internal AccessUserFeedback()
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0007DD04 File Offset: 0x0007BF04
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Tag", this.Tag },
					{ "Feedback", this.Feedback },
					{ "UserAgent", this.UserAgent },
					{ "ClientTime", this.ClientTime },
					{ "FeedbackType", this.FeedbackType },
					{ "SessionId", this.SessionId },
					{ "Misc", this.Misc }
				};
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0007DD99 File Offset: 0x0007BF99
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("AccessUserFeedback", this.PropertyDictionary);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0007DDAC File Offset: 0x0007BFAC
		public static void WriteLog(string pTag, string pFeedback, string pUserAgent, DateTime pClientTime, int pFeedbackType, string pSessionId, string pMisc)
		{
			SPSimpleUsageEventLog.WriteLog("AccessUserFeedback", new Dictionary<string, object>
			{
				{ "Tag", pTag },
				{ "Feedback", pFeedback },
				{ "UserAgent", pUserAgent },
				{ "ClientTime", pClientTime },
				{ "FeedbackType", pFeedbackType },
				{ "SessionId", pSessionId },
				{ "Misc", pMisc }
			});
		}

		// Token: 0x04000391 RID: 913
		internal string Tag;

		// Token: 0x04000392 RID: 914
		internal string Feedback;

		// Token: 0x04000393 RID: 915
		internal string UserAgent;

		// Token: 0x04000394 RID: 916
		internal DateTime ClientTime;

		// Token: 0x04000395 RID: 917
		internal int FeedbackType;

		// Token: 0x04000396 RID: 918
		internal string SessionId;

		// Token: 0x04000397 RID: 919
		internal string Misc;
	}
}
