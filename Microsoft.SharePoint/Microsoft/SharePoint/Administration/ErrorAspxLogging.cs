using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200007A RID: 122
	internal class ErrorAspxLogging : SPSimpleUsageEvent
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0007B800 File Offset: 0x00079A00
		public ErrorAspxLogging(string pPUID, string pUrl, string pCallingFunction, string pCallStack, string pDisplayTitle, string pDisplayDescription, string pDisplayDetails, string pUserAgent, bool pIsIncidentTriggered)
		{
			this.PUID = pPUID;
			this.Url = pUrl;
			this.CallingFunction = pCallingFunction;
			this.CallStack = pCallStack;
			this.DisplayTitle = pDisplayTitle;
			this.DisplayDescription = pDisplayDescription;
			this.DisplayDetails = pDisplayDetails;
			this.UserAgent = pUserAgent;
			this.IsIncidentTriggered = pIsIncidentTriggered;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0007B858 File Offset: 0x00079A58
		internal ErrorAspxLogging()
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0007B860 File Offset: 0x00079A60
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "PUID", this.PUID },
					{ "Url", this.Url },
					{ "CallingFunction", this.CallingFunction },
					{ "CallStack", this.CallStack },
					{ "DisplayTitle", this.DisplayTitle },
					{ "DisplayDescription", this.DisplayDescription },
					{ "DisplayDetails", this.DisplayDetails },
					{ "UserAgent", this.UserAgent },
					{ "IsIncidentTriggered", this.IsIncidentTriggered }
				};
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0007B912 File Offset: 0x00079B12
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ErrorAspxLogging", this.PropertyDictionary);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0007B924 File Offset: 0x00079B24
		public static void WriteLog(string pPUID, string pUrl, string pCallingFunction, string pCallStack, string pDisplayTitle, string pDisplayDescription, string pDisplayDetails, string pUserAgent, bool pIsIncidentTriggered)
		{
			SPSimpleUsageEventLog.WriteLog("ErrorAspxLogging", new Dictionary<string, object>
			{
				{ "PUID", pPUID },
				{ "Url", pUrl },
				{ "CallingFunction", pCallingFunction },
				{ "CallStack", pCallStack },
				{ "DisplayTitle", pDisplayTitle },
				{ "DisplayDescription", pDisplayDescription },
				{ "DisplayDetails", pDisplayDetails },
				{ "UserAgent", pUserAgent },
				{ "IsIncidentTriggered", pIsIncidentTriggered }
			});
		}

		// Token: 0x040002D8 RID: 728
		internal string PUID;

		// Token: 0x040002D9 RID: 729
		internal string Url;

		// Token: 0x040002DA RID: 730
		internal string CallingFunction;

		// Token: 0x040002DB RID: 731
		internal string CallStack;

		// Token: 0x040002DC RID: 732
		internal string DisplayTitle;

		// Token: 0x040002DD RID: 733
		internal string DisplayDescription;

		// Token: 0x040002DE RID: 734
		internal string DisplayDetails;

		// Token: 0x040002DF RID: 735
		internal string UserAgent;

		// Token: 0x040002E0 RID: 736
		internal bool IsIncidentTriggered;
	}
}
