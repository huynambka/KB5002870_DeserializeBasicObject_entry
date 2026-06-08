using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200007D RID: 125
	public class PSCacheLog : SPSimpleUsageEvent
	{
		// Token: 0x06000426 RID: 1062 RVA: 0x0007BC9A File Offset: 0x00079E9A
		public PSCacheLog(string pLoggingKey, string pCacheContainer, bool pIsCacheHit, int pDurationMilliseconds)
		{
			this.LoggingKey = pLoggingKey;
			this.CacheContainer = pCacheContainer;
			this.IsCacheHit = pIsCacheHit;
			this.DurationMilliseconds = pDurationMilliseconds;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0007BCBF File Offset: 0x00079EBF
		internal PSCacheLog()
		{
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0007BCC8 File Offset: 0x00079EC8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "LoggingKey", this.LoggingKey },
					{ "CacheContainer", this.CacheContainer },
					{ "IsCacheHit", this.IsCacheHit },
					{ "DurationMilliseconds", this.DurationMilliseconds }
				};
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0007BD2A File Offset: 0x00079F2A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PSCacheLog", this.PropertyDictionary);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0007BD3C File Offset: 0x00079F3C
		public static void WriteLog(string pLoggingKey, string pCacheContainer, bool pIsCacheHit, int pDurationMilliseconds)
		{
			SPSimpleUsageEventLog.WriteLog("PSCacheLog", new Dictionary<string, object>
			{
				{ "LoggingKey", pLoggingKey },
				{ "CacheContainer", pCacheContainer },
				{ "IsCacheHit", pIsCacheHit },
				{ "DurationMilliseconds", pDurationMilliseconds }
			});
		}

		// Token: 0x040002EE RID: 750
		internal string LoggingKey;

		// Token: 0x040002EF RID: 751
		internal string CacheContainer;

		// Token: 0x040002F0 RID: 752
		internal bool IsCacheHit;

		// Token: 0x040002F1 RID: 753
		internal int DurationMilliseconds;
	}
}
