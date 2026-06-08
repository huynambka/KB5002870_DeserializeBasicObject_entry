using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B3 RID: 10419
	internal sealed class BufferPoolPageFreed : SqlDenaliExtendedEvent
	{
		// Token: 0x17007911 RID: 30993
		// (get) Token: 0x06018CA8 RID: 101544 RVA: 0x0092BBFB File Offset: 0x00929DFB
		// (set) Token: 0x06018CA9 RID: 101545 RVA: 0x0092BC03 File Offset: 0x00929E03
		public string WorkerAddress { get; set; }

		// Token: 0x17007912 RID: 30994
		// (get) Token: 0x06018CAA RID: 101546 RVA: 0x0092BC0C File Offset: 0x00929E0C
		// (set) Token: 0x06018CAB RID: 101547 RVA: 0x0092BC14 File Offset: 0x00929E14
		public ulong NumberPages { get; set; }

		// Token: 0x17007913 RID: 30995
		// (get) Token: 0x06018CAC RID: 101548 RVA: 0x0092BC1D File Offset: 0x00929E1D
		// (set) Token: 0x06018CAD RID: 101549 RVA: 0x0092BC25 File Offset: 0x00929E25
		public ulong PageSize { get; set; }

		// Token: 0x17007914 RID: 30996
		// (get) Token: 0x06018CAE RID: 101550 RVA: 0x0092BC2E File Offset: 0x00929E2E
		// (set) Token: 0x06018CAF RID: 101551 RVA: 0x0092BC36 File Offset: 0x00929E36
		public ulong PageLocation { get; set; }

		// Token: 0x17007915 RID: 30997
		// (get) Token: 0x06018CB0 RID: 101552 RVA: 0x0092BC3F File Offset: 0x00929E3F
		// (set) Token: 0x06018CB1 RID: 101553 RVA: 0x0092BC47 File Offset: 0x00929E47
		public uint NumaNodeId { get; set; }

		// Token: 0x17007916 RID: 30998
		// (get) Token: 0x06018CB2 RID: 101554 RVA: 0x0092BC50 File Offset: 0x00929E50
		// (set) Token: 0x06018CB3 RID: 101555 RVA: 0x0092BC58 File Offset: 0x00929E58
		public SqlserverStealOption StealOptions { get; set; }

		// Token: 0x17007917 RID: 30999
		// (get) Token: 0x06018CB4 RID: 101556 RVA: 0x0092BC61 File Offset: 0x00929E61
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_pool_page_freed";
			}
		}

		// Token: 0x06018CB5 RID: 101557 RVA: 0x0092BC68 File Offset: 0x00929E68
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkerAddress = value;
				return;
			case 1:
				this.NumberPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageLocation = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.NumaNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.StealOptions = (SqlserverStealOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
