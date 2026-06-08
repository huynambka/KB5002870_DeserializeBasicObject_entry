using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000059 RID: 89
	public class SignalStoreDatabaseStatistics : SPSimpleUsageEvent
	{
		// Token: 0x06000372 RID: 882 RVA: 0x00077684 File Offset: 0x00075884
		public SignalStoreDatabaseStatistics(string pDatabaseName, double pServerTotalDiskMegabytes, double pServerFreeDiskMegabytes, double pDatabaseLogTotalMegabytes, double pDatabaseLogUsedMegabytes, double pDatabaseLogFreeMegabytes, double pDatabaseTotalMegabytes, double pDatabaseFreeMegabytes, double pSignalCount, double pTotalMegabytes, double pDataMegabytes, double pIndexSizeMegabytes, double pFreeMegabytes, int pAvgSignalSizeInBytes)
		{
			this.DatabaseName = pDatabaseName;
			this.ServerTotalDiskMegabytes = pServerTotalDiskMegabytes;
			this.ServerFreeDiskMegabytes = pServerFreeDiskMegabytes;
			this.DatabaseLogTotalMegabytes = pDatabaseLogTotalMegabytes;
			this.DatabaseLogUsedMegabytes = pDatabaseLogUsedMegabytes;
			this.DatabaseLogFreeMegabytes = pDatabaseLogFreeMegabytes;
			this.DatabaseTotalMegabytes = pDatabaseTotalMegabytes;
			this.DatabaseFreeMegabytes = pDatabaseFreeMegabytes;
			this.SignalCount = pSignalCount;
			this.TotalMegabytes = pTotalMegabytes;
			this.DataMegabytes = pDataMegabytes;
			this.IndexSizeMegabytes = pIndexSizeMegabytes;
			this.FreeMegabytes = pFreeMegabytes;
			this.AvgSignalSizeInBytes = pAvgSignalSizeInBytes;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00077704 File Offset: 0x00075904
		internal SignalStoreDatabaseStatistics()
		{
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0007770C File Offset: 0x0007590C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DatabaseName", this.DatabaseName },
					{ "ServerTotalDiskMegabytes", this.ServerTotalDiskMegabytes },
					{ "ServerFreeDiskMegabytes", this.ServerFreeDiskMegabytes },
					{ "DatabaseLogTotalMegabytes", this.DatabaseLogTotalMegabytes },
					{ "DatabaseLogUsedMegabytes", this.DatabaseLogUsedMegabytes },
					{ "DatabaseLogFreeMegabytes", this.DatabaseLogFreeMegabytes },
					{ "DatabaseTotalMegabytes", this.DatabaseTotalMegabytes },
					{ "DatabaseFreeMegabytes", this.DatabaseFreeMegabytes },
					{ "SignalCount", this.SignalCount },
					{ "TotalMegabytes", this.TotalMegabytes },
					{ "DataMegabytes", this.DataMegabytes },
					{ "IndexSizeMegabytes", this.IndexSizeMegabytes },
					{ "FreeMegabytes", this.FreeMegabytes },
					{ "AvgSignalSizeInBytes", this.AvgSignalSizeInBytes }
				};
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0007784F File Offset: 0x00075A4F
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SignalStoreDatabaseStatistics", this.PropertyDictionary);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00077864 File Offset: 0x00075A64
		public static void WriteLog(string pDatabaseName, double pServerTotalDiskMegabytes, double pServerFreeDiskMegabytes, double pDatabaseLogTotalMegabytes, double pDatabaseLogUsedMegabytes, double pDatabaseLogFreeMegabytes, double pDatabaseTotalMegabytes, double pDatabaseFreeMegabytes, double pSignalCount, double pTotalMegabytes, double pDataMegabytes, double pIndexSizeMegabytes, double pFreeMegabytes, int pAvgSignalSizeInBytes)
		{
			SPSimpleUsageEventLog.WriteLog("SignalStoreDatabaseStatistics", new Dictionary<string, object>
			{
				{ "DatabaseName", pDatabaseName },
				{ "ServerTotalDiskMegabytes", pServerTotalDiskMegabytes },
				{ "ServerFreeDiskMegabytes", pServerFreeDiskMegabytes },
				{ "DatabaseLogTotalMegabytes", pDatabaseLogTotalMegabytes },
				{ "DatabaseLogUsedMegabytes", pDatabaseLogUsedMegabytes },
				{ "DatabaseLogFreeMegabytes", pDatabaseLogFreeMegabytes },
				{ "DatabaseTotalMegabytes", pDatabaseTotalMegabytes },
				{ "DatabaseFreeMegabytes", pDatabaseFreeMegabytes },
				{ "SignalCount", pSignalCount },
				{ "TotalMegabytes", pTotalMegabytes },
				{ "DataMegabytes", pDataMegabytes },
				{ "IndexSizeMegabytes", pIndexSizeMegabytes },
				{ "FreeMegabytes", pFreeMegabytes },
				{ "AvgSignalSizeInBytes", pAvgSignalSizeInBytes }
			});
		}

		// Token: 0x0400019F RID: 415
		internal string DatabaseName;

		// Token: 0x040001A0 RID: 416
		internal double ServerTotalDiskMegabytes;

		// Token: 0x040001A1 RID: 417
		internal double ServerFreeDiskMegabytes;

		// Token: 0x040001A2 RID: 418
		internal double DatabaseLogTotalMegabytes;

		// Token: 0x040001A3 RID: 419
		internal double DatabaseLogUsedMegabytes;

		// Token: 0x040001A4 RID: 420
		internal double DatabaseLogFreeMegabytes;

		// Token: 0x040001A5 RID: 421
		internal double DatabaseTotalMegabytes;

		// Token: 0x040001A6 RID: 422
		internal double DatabaseFreeMegabytes;

		// Token: 0x040001A7 RID: 423
		internal double SignalCount;

		// Token: 0x040001A8 RID: 424
		internal double TotalMegabytes;

		// Token: 0x040001A9 RID: 425
		internal double DataMegabytes;

		// Token: 0x040001AA RID: 426
		internal double IndexSizeMegabytes;

		// Token: 0x040001AB RID: 427
		internal double FreeMegabytes;

		// Token: 0x040001AC RID: 428
		internal int AvgSignalSizeInBytes;
	}
}
