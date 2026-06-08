using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200013A RID: 314
	internal class SqlClientLog : BaseSlapiEvent
	{
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00095F4C File Offset: 0x0009414C
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x00095F54 File Offset: 0x00094154
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SqlServerName { get; private set; }

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00095F5D File Offset: 0x0009415D
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x00095F65 File Offset: 0x00094165
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DatabaseName { get; private set; }

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x00095F6E File Offset: 0x0009416E
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x00095F76 File Offset: 0x00094176
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IsSqlAzure { get; private set; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x00095F7F File Offset: 0x0009417F
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x00095F87 File Offset: 0x00094187
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IsReadOnlyIntent { get; private set; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x00095F90 File Offset: 0x00094190
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00095F98 File Offset: 0x00094198
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IsSproc { get; private set; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00095FA1 File Offset: 0x000941A1
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x00095FA9 File Offset: 0x000941A9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Name { get; private set; }

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00095FB2 File Offset: 0x000941B2
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x00095FBA File Offset: 0x000941BA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LatencyMs { get; private set; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x00095FC3 File Offset: 0x000941C3
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x00095FCB File Offset: 0x000941CB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectionDurationMs { get; private set; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x00095FD4 File Offset: 0x000941D4
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x00095FDC File Offset: 0x000941DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorType { get; private set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00095FE5 File Offset: 0x000941E5
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00095FED File Offset: 0x000941ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ErrorCode { get; private set; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00095FF6 File Offset: 0x000941F6
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x00095FFE File Offset: 0x000941FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ProcessName { get; private set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00096007 File Offset: 0x00094207
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0009600F File Offset: 0x0009420F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CallerName { get; private set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00096018 File Offset: 0x00094218
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00096020 File Offset: 0x00094220
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AppTitle { get; private set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x00096029 File Offset: 0x00094229
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00096031 File Offset: 0x00094231
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string RequestType { get; private set; }

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0009603A File Offset: 0x0009423A
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x00096042 File Offset: 0x00094242
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerUrl { get; private set; }

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0009604B File Offset: 0x0009424B
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x00096053 File Offset: 0x00094253
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string DocumentPath { get; private set; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0009605C File Offset: 0x0009425C
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x00096064 File Offset: 0x00094264
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0009606D File Offset: 0x0009426D
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x00096075 File Offset: 0x00094275
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Referrer { get; private set; }

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0009607E File Offset: 0x0009427E
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x00096086 File Offset: 0x00094286
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string RequestId { get; private set; }

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0009608F File Offset: 0x0009428F
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x00096097 File Offset: 0x00094297
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Props { get; private set; }

		// Token: 0x06001033 RID: 4147 RVA: 0x000960A0 File Offset: 0x000942A0
		public SqlClientLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SqlServerName", out obj))
			{
				this.SqlServerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DatabaseName", out obj))
			{
				this.DatabaseName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsSqlAzure", out obj) && obj is int)
			{
				this.IsSqlAzure = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsReadOnlyIntent", out obj) && obj is int)
			{
				this.IsReadOnlyIntent = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsSproc", out obj) && obj is int)
			{
				this.IsSproc = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Name", out obj))
			{
				this.Name = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LatencyMs", out obj) && obj is long)
			{
				this.LatencyMs = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ConnectionDurationMs", out obj) && obj is long)
			{
				this.ConnectionDurationMs = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ErrorType", out obj))
			{
				this.ErrorType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ErrorCode", out obj))
			{
				this.ErrorCode = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ProcessName", out obj))
			{
				this.ProcessName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CallerName", out obj))
			{
				this.CallerName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AppTitle", out obj))
			{
				this.AppTitle = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RequestType", out obj))
			{
				this.RequestType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ServerUrl", out obj))
			{
				this.ServerUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DocumentPath", out obj))
			{
				this.DocumentPath = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Referrer", out obj))
			{
				this.Referrer = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RequestId", out obj))
			{
				this.RequestId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Props", out obj))
			{
				this.Props = obj as string;
			}
		}
	}
}
