using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D2 RID: 10706
	internal sealed class PageCompressionTracing : SqlDenaliExtendedEvent
	{
		// Token: 0x1700802C RID: 32812
		// (get) Token: 0x06019BFD RID: 105469 RVA: 0x0093C1FF File Offset: 0x0093A3FF
		// (set) Token: 0x06019BFE RID: 105470 RVA: 0x0093C207 File Offset: 0x0093A407
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x1700802D RID: 32813
		// (get) Token: 0x06019BFF RID: 105471 RVA: 0x0093C210 File Offset: 0x0093A410
		// (set) Token: 0x06019C00 RID: 105472 RVA: 0x0093C218 File Offset: 0x0093A418
		public uint DatabaseId { get; set; }

		// Token: 0x1700802E RID: 32814
		// (get) Token: 0x06019C01 RID: 105473 RVA: 0x0093C221 File Offset: 0x0093A421
		// (set) Token: 0x06019C02 RID: 105474 RVA: 0x0093C229 File Offset: 0x0093A429
		public ushort FileId { get; set; }

		// Token: 0x1700802F RID: 32815
		// (get) Token: 0x06019C03 RID: 105475 RVA: 0x0093C232 File Offset: 0x0093A432
		// (set) Token: 0x06019C04 RID: 105476 RVA: 0x0093C23A File Offset: 0x0093A43A
		public uint PageId { get; set; }

		// Token: 0x17008030 RID: 32816
		// (get) Token: 0x06019C05 RID: 105477 RVA: 0x0093C243 File Offset: 0x0093A443
		// (set) Token: 0x06019C06 RID: 105478 RVA: 0x0093C24B File Offset: 0x0093A44B
		public ulong RowsetId { get; set; }

		// Token: 0x17008031 RID: 32817
		// (get) Token: 0x06019C07 RID: 105479 RVA: 0x0093C254 File Offset: 0x0093A454
		// (set) Token: 0x06019C08 RID: 105480 RVA: 0x0093C25C File Offset: 0x0093A45C
		public ulong CallDuration { get; set; }

		// Token: 0x17008032 RID: 32818
		// (get) Token: 0x06019C09 RID: 105481 RVA: 0x0093C265 File Offset: 0x0093A465
		public override string EventName
		{
			get
			{
				return "sqlserver.page_compression_tracing";
			}
		}

		// Token: 0x06019C0A RID: 105482 RVA: 0x0093C26C File Offset: 0x0093A46C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.CallDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
