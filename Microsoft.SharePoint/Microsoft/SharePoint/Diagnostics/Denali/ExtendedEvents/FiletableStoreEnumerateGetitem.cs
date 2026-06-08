using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002824 RID: 10276
	internal sealed class FiletableStoreEnumerateGetitem : SqlDenaliExtendedEvent
	{
		// Token: 0x170074FA RID: 29946
		// (get) Token: 0x060183EB RID: 99307 RVA: 0x009225B1 File Offset: 0x009207B1
		// (set) Token: 0x060183EC RID: 99308 RVA: 0x009225B9 File Offset: 0x009207B9
		public uint CorrelationProcessId { get; set; }

		// Token: 0x170074FB RID: 29947
		// (get) Token: 0x060183ED RID: 99309 RVA: 0x009225C2 File Offset: 0x009207C2
		// (set) Token: 0x060183EE RID: 99310 RVA: 0x009225CA File Offset: 0x009207CA
		public uint CorrelationThreadId { get; set; }

		// Token: 0x170074FC RID: 29948
		// (get) Token: 0x060183EF RID: 99311 RVA: 0x009225D3 File Offset: 0x009207D3
		// (set) Token: 0x060183F0 RID: 99312 RVA: 0x009225DB File Offset: 0x009207DB
		public uint CorrelationHandleId { get; set; }

		// Token: 0x170074FD RID: 29949
		// (get) Token: 0x060183F1 RID: 99313 RVA: 0x009225E4 File Offset: 0x009207E4
		// (set) Token: 0x060183F2 RID: 99314 RVA: 0x009225EC File Offset: 0x009207EC
		public uint CorrelationIrpId { get; set; }

		// Token: 0x170074FE RID: 29950
		// (get) Token: 0x060183F3 RID: 99315 RVA: 0x009225F5 File Offset: 0x009207F5
		// (set) Token: 0x060183F4 RID: 99316 RVA: 0x009225FD File Offset: 0x009207FD
		public uint CorrelationRequestId { get; set; }

		// Token: 0x170074FF RID: 29951
		// (get) Token: 0x060183F5 RID: 99317 RVA: 0x00922606 File Offset: 0x00920806
		// (set) Token: 0x060183F6 RID: 99318 RVA: 0x0092260E File Offset: 0x0092080E
		public uint FileContext { get; set; }

		// Token: 0x17007500 RID: 29952
		// (get) Token: 0x060183F7 RID: 99319 RVA: 0x00922617 File Offset: 0x00920817
		// (set) Token: 0x060183F8 RID: 99320 RVA: 0x0092261F File Offset: 0x0092081F
		public ulong Duration { get; set; }

		// Token: 0x17007501 RID: 29953
		// (get) Token: 0x060183F9 RID: 99321 RVA: 0x00922628 File Offset: 0x00920828
		// (set) Token: 0x060183FA RID: 99322 RVA: 0x00922630 File Offset: 0x00920830
		public DateTime StartTimestamp { get; set; }

		// Token: 0x17007502 RID: 29954
		// (get) Token: 0x060183FB RID: 99323 RVA: 0x00922639 File Offset: 0x00920839
		// (set) Token: 0x060183FC RID: 99324 RVA: 0x00922641 File Offset: 0x00920841
		public DateTime EndTimestamp { get; set; }

		// Token: 0x17007503 RID: 29955
		// (get) Token: 0x060183FD RID: 99325 RVA: 0x0092264A File Offset: 0x0092084A
		// (set) Token: 0x060183FE RID: 99326 RVA: 0x00922652 File Offset: 0x00920852
		public FilestreamFiletableStoreEnumerateType OperationType { get; set; }

		// Token: 0x17007504 RID: 29956
		// (get) Token: 0x060183FF RID: 99327 RVA: 0x0092265B File Offset: 0x0092085B
		// (set) Token: 0x06018400 RID: 99328 RVA: 0x00922663 File Offset: 0x00920863
		public string FileName { get; set; }

		// Token: 0x17007505 RID: 29957
		// (get) Token: 0x06018401 RID: 99329 RVA: 0x0092266C File Offset: 0x0092086C
		// (set) Token: 0x06018402 RID: 99330 RVA: 0x00922674 File Offset: 0x00920874
		public byte[] ItemId { get; set; }

		// Token: 0x17007506 RID: 29958
		// (get) Token: 0x06018403 RID: 99331 RVA: 0x0092267D File Offset: 0x0092087D
		public override string EventName
		{
			get
			{
				return "filestream.filetable_store_enumerate_getitem";
			}
		}

		// Token: 0x06018404 RID: 99332 RVA: 0x00922684 File Offset: 0x00920884
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CorrelationProcessId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CorrelationThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CorrelationHandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.CorrelationIrpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.CorrelationRequestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileContext = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.OperationType = (FilestreamFiletableStoreEnumerateType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.FileName = value;
				return;
			case 11:
				this.ItemId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
