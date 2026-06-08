using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B2 RID: 178
	internal class BaseSlapiEvent
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00083D88 File Offset: 0x00081F88
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x00083D90 File Offset: 0x00081F90
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid CorrelationId { get; private set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x00083D99 File Offset: 0x00081F99
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x00083DA1 File Offset: 0x00081FA1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid FarmId { get; private set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x00083DAA File Offset: 0x00081FAA
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00083DB2 File Offset: 0x00081FB2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MachineName { get; private set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00083DBB File Offset: 0x00081FBB
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00083DC3 File Offset: 0x00081FC3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ParentType { get; private set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00083DCC File Offset: 0x00081FCC
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00083DD4 File Offset: 0x00081FD4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ParentTypeGuid { get; private set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00083DDD File Offset: 0x00081FDD
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x00083DE5 File Offset: 0x00081FE5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteSubscriptionId { get; private set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00083DEE File Offset: 0x00081FEE
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x00083DF6 File Offset: 0x00081FF6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime Timestamp { get; private set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00083DFF File Offset: 0x00081FFF
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00083E07 File Offset: 0x00082007
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime TimestampUtc { get; private set; }

		// Token: 0x0600053B RID: 1339 RVA: 0x00083E10 File Offset: 0x00082010
		public BaseSlapiEvent(SPLogEventUsageEntry entry)
		{
			this.CorrelationId = entry.CorrelationId;
			this.FarmId = entry.FarmId;
			this.MachineName = entry.MachineName;
			this.ParentType = entry.ParentType.ToString();
			this.ParentTypeGuid = entry.ParentTypeGuid;
			this.SiteSubscriptionId = entry.SiteSubscriptionId;
			this.Timestamp = entry.Timestamp;
			this.TimestampUtc = entry.TimestampUtc;
		}
	}
}
