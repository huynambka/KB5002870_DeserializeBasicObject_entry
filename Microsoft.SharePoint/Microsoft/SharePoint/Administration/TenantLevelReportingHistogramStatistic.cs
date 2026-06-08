using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000067 RID: 103
	internal class TenantLevelReportingHistogramStatistic : SPSimpleUsageEvent
	{
		// Token: 0x060003B8 RID: 952 RVA: 0x00078937 File Offset: 0x00076B37
		public TenantLevelReportingHistogramStatistic(string pName, string pTenantId, string pBucket, double pValue, DateTime pLoggerRunTime)
		{
			this.Name = pName;
			this.TenantId = pTenantId;
			this.Bucket = pBucket;
			this.Value = pValue;
			this.LoggerRunTime = pLoggerRunTime;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00078964 File Offset: 0x00076B64
		internal TenantLevelReportingHistogramStatistic()
		{
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0007896C File Offset: 0x00076B6C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Name", this.Name },
					{ "TenantId", this.TenantId },
					{ "Bucket", this.Bucket },
					{ "Value", this.Value },
					{ "LoggerRunTime", this.LoggerRunTime }
				};
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000789DF File Offset: 0x00076BDF
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TenantLevelReportingHistogramStatistic", this.PropertyDictionary);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000789F4 File Offset: 0x00076BF4
		public static void WriteLog(string pName, string pTenantId, string pBucket, double pValue, DateTime pLoggerRunTime)
		{
			SPSimpleUsageEventLog.WriteLog("TenantLevelReportingHistogramStatistic", new Dictionary<string, object>
			{
				{ "Name", pName },
				{ "TenantId", pTenantId },
				{ "Bucket", pBucket },
				{ "Value", pValue },
				{ "LoggerRunTime", pLoggerRunTime }
			});
		}

		// Token: 0x040001F4 RID: 500
		internal string Name;

		// Token: 0x040001F5 RID: 501
		internal string TenantId;

		// Token: 0x040001F6 RID: 502
		internal string Bucket;

		// Token: 0x040001F7 RID: 503
		internal double Value;

		// Token: 0x040001F8 RID: 504
		internal DateTime LoggerRunTime;
	}
}
