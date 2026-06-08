using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200005D RID: 93
	public class StackTraceHash : SPSimpleUsageEvent
	{
		// Token: 0x06000386 RID: 902 RVA: 0x00077F72 File Offset: 0x00076172
		public StackTraceHash(string pStackTrace, string pHashValue)
		{
			this.StackTrace = pStackTrace;
			this.HashValue = pHashValue;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00077F88 File Offset: 0x00076188
		internal StackTraceHash()
		{
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00077F90 File Offset: 0x00076190
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "StackTrace", this.StackTrace },
					{ "HashValue", this.HashValue }
				};
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00077FC6 File Offset: 0x000761C6
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("StackTraceHash", this.PropertyDictionary);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00077FD8 File Offset: 0x000761D8
		public static void WriteLog(string pStackTrace, string pHashValue)
		{
			SPSimpleUsageEventLog.WriteLog("StackTraceHash", new Dictionary<string, object>
			{
				{ "StackTrace", pStackTrace },
				{ "HashValue", pHashValue }
			});
		}

		// Token: 0x040001CB RID: 459
		internal string StackTrace;

		// Token: 0x040001CC RID: 460
		internal string HashValue;
	}
}
