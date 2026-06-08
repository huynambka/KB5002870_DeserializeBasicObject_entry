using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200008C RID: 140
	public class PJContentDatabaseVersionLog : SPSimpleUsageEvent
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x0007DBA7 File Offset: 0x0007BDA7
		public PJContentDatabaseVersionLog(Guid pContentDatabaseId, string pContentDatabaseName, string pNormalizedDataSource, string pBuildVersion, string pDatabaseVersion)
		{
			this.ContentDatabaseId = pContentDatabaseId;
			this.ContentDatabaseName = pContentDatabaseName;
			this.NormalizedDataSource = pNormalizedDataSource;
			this.BuildVersion = pBuildVersion;
			this.DatabaseVersion = pDatabaseVersion;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0007DBD4 File Offset: 0x0007BDD4
		internal PJContentDatabaseVersionLog()
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0007DBDC File Offset: 0x0007BDDC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ContentDatabaseId", this.ContentDatabaseId },
					{ "ContentDatabaseName", this.ContentDatabaseName },
					{ "NormalizedDataSource", this.NormalizedDataSource },
					{ "BuildVersion", this.BuildVersion },
					{ "DatabaseVersion", this.DatabaseVersion }
				};
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0007DC4A File Offset: 0x0007BE4A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("PJContentDatabaseVersionLog", this.PropertyDictionary);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0007DC5C File Offset: 0x0007BE5C
		public static void WriteLog(Guid pContentDatabaseId, string pContentDatabaseName, string pNormalizedDataSource, string pBuildVersion, string pDatabaseVersion)
		{
			SPSimpleUsageEventLog.WriteLog("PJContentDatabaseVersionLog", new Dictionary<string, object>
			{
				{ "ContentDatabaseId", pContentDatabaseId },
				{ "ContentDatabaseName", pContentDatabaseName },
				{ "NormalizedDataSource", pNormalizedDataSource },
				{ "BuildVersion", pBuildVersion },
				{ "DatabaseVersion", pDatabaseVersion }
			});
		}

		// Token: 0x0400038C RID: 908
		internal Guid ContentDatabaseId;

		// Token: 0x0400038D RID: 909
		internal string ContentDatabaseName;

		// Token: 0x0400038E RID: 910
		internal string NormalizedDataSource;

		// Token: 0x0400038F RID: 911
		internal string BuildVersion;

		// Token: 0x04000390 RID: 912
		internal string DatabaseVersion;
	}
}
