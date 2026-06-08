using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D4 RID: 10708
	internal sealed class PageSplit : SqlDenaliExtendedEvent
	{
		// Token: 0x1700803E RID: 32830
		// (get) Token: 0x06019C23 RID: 105507 RVA: 0x0093C4B9 File Offset: 0x0093A6B9
		// (set) Token: 0x06019C24 RID: 105508 RVA: 0x0093C4C1 File Offset: 0x0093A6C1
		public ushort FileId { get; set; }

		// Token: 0x1700803F RID: 32831
		// (get) Token: 0x06019C25 RID: 105509 RVA: 0x0093C4CA File Offset: 0x0093A6CA
		// (set) Token: 0x06019C26 RID: 105510 RVA: 0x0093C4D2 File Offset: 0x0093A6D2
		public uint PageId { get; set; }

		// Token: 0x17008040 RID: 32832
		// (get) Token: 0x06019C27 RID: 105511 RVA: 0x0093C4DB File Offset: 0x0093A6DB
		// (set) Token: 0x06019C28 RID: 105512 RVA: 0x0093C4E3 File Offset: 0x0093A6E3
		public uint DatabaseId { get; set; }

		// Token: 0x17008041 RID: 32833
		// (get) Token: 0x06019C29 RID: 105513 RVA: 0x0093C4EC File Offset: 0x0093A6EC
		// (set) Token: 0x06019C2A RID: 105514 RVA: 0x0093C4F4 File Offset: 0x0093A6F4
		public ulong RowsetId { get; set; }

		// Token: 0x17008042 RID: 32834
		// (get) Token: 0x06019C2B RID: 105515 RVA: 0x0093C4FD File Offset: 0x0093A6FD
		// (set) Token: 0x06019C2C RID: 105516 RVA: 0x0093C505 File Offset: 0x0093A705
		public SqlserverPageSplitOperationState SplitOperation { get; set; }

		// Token: 0x17008043 RID: 32835
		// (get) Token: 0x06019C2D RID: 105517 RVA: 0x0093C50E File Offset: 0x0093A70E
		// (set) Token: 0x06019C2E RID: 105518 RVA: 0x0093C516 File Offset: 0x0093A716
		public ushort NewPageFileId { get; set; }

		// Token: 0x17008044 RID: 32836
		// (get) Token: 0x06019C2F RID: 105519 RVA: 0x0093C51F File Offset: 0x0093A71F
		// (set) Token: 0x06019C30 RID: 105520 RVA: 0x0093C527 File Offset: 0x0093A727
		public uint NewPagePageId { get; set; }

		// Token: 0x17008045 RID: 32837
		// (get) Token: 0x06019C31 RID: 105521 RVA: 0x0093C530 File Offset: 0x0093A730
		public override string EventName
		{
			get
			{
				return "sqlserver.page_split";
			}
		}

		// Token: 0x06019C32 RID: 105522 RVA: 0x0093C538 File Offset: 0x0093A738
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.SplitOperation = (SqlserverPageSplitOperationState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.NewPageFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.NewPagePageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
