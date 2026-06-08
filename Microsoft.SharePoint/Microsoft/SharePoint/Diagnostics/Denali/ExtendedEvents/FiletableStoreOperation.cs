using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002828 RID: 10280
	internal sealed class FiletableStoreOperation : SqlDenaliExtendedEvent
	{
		// Token: 0x17007552 RID: 30034
		// (get) Token: 0x0601849F RID: 99487 RVA: 0x0092328D File Offset: 0x0092148D
		// (set) Token: 0x060184A0 RID: 99488 RVA: 0x00923295 File Offset: 0x00921495
		public ulong Duration { get; set; }

		// Token: 0x17007553 RID: 30035
		// (get) Token: 0x060184A1 RID: 99489 RVA: 0x0092329E File Offset: 0x0092149E
		// (set) Token: 0x060184A2 RID: 99490 RVA: 0x009232A6 File Offset: 0x009214A6
		public DateTime StartTimestamp { get; set; }

		// Token: 0x17007554 RID: 30036
		// (get) Token: 0x060184A3 RID: 99491 RVA: 0x009232AF File Offset: 0x009214AF
		// (set) Token: 0x060184A4 RID: 99492 RVA: 0x009232B7 File Offset: 0x009214B7
		public DateTime EndTimestamp { get; set; }

		// Token: 0x17007555 RID: 30037
		// (get) Token: 0x060184A5 RID: 99493 RVA: 0x009232C0 File Offset: 0x009214C0
		// (set) Token: 0x060184A6 RID: 99494 RVA: 0x009232C8 File Offset: 0x009214C8
		public FilestreamFiletableStoreOperationType OperationType { get; set; }

		// Token: 0x17007556 RID: 30038
		// (get) Token: 0x060184A7 RID: 99495 RVA: 0x009232D1 File Offset: 0x009214D1
		// (set) Token: 0x060184A8 RID: 99496 RVA: 0x009232D9 File Offset: 0x009214D9
		public bool EnableOutOfBandAccess { get; set; }

		// Token: 0x17007557 RID: 30039
		// (get) Token: 0x060184A9 RID: 99497 RVA: 0x009232E2 File Offset: 0x009214E2
		// (set) Token: 0x060184AA RID: 99498 RVA: 0x009232EA File Offset: 0x009214EA
		public Guid ConnectionId { get; set; }

		// Token: 0x17007558 RID: 30040
		// (get) Token: 0x060184AB RID: 99499 RVA: 0x009232F3 File Offset: 0x009214F3
		// (set) Token: 0x060184AC RID: 99500 RVA: 0x009232FB File Offset: 0x009214FB
		public string InstanceName { get; set; }

		// Token: 0x17007559 RID: 30041
		// (get) Token: 0x060184AD RID: 99501 RVA: 0x00923304 File Offset: 0x00921504
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_operation";
			}
		}

		// Token: 0x060184AE RID: 99502 RVA: 0x0092330C File Offset: 0x0092150C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.OperationType = (FilestreamFiletableStoreOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EnableOutOfBandAccess = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 6:
				this.InstanceName = value;
				return;
			default:
				return;
			}
		}
	}
}
