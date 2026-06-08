using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002822 RID: 10274
	internal sealed class FiletableNsoOperation : SqlDenaliExtendedEvent
	{
		// Token: 0x170074DE RID: 29918
		// (get) Token: 0x060183B1 RID: 99249 RVA: 0x00922193 File Offset: 0x00920393
		// (set) Token: 0x060183B2 RID: 99250 RVA: 0x0092219B File Offset: 0x0092039B
		public uint CorrelationProcessId { get; set; }

		// Token: 0x170074DF RID: 29919
		// (get) Token: 0x060183B3 RID: 99251 RVA: 0x009221A4 File Offset: 0x009203A4
		// (set) Token: 0x060183B4 RID: 99252 RVA: 0x009221AC File Offset: 0x009203AC
		public uint CorrelationThreadId { get; set; }

		// Token: 0x170074E0 RID: 29920
		// (get) Token: 0x060183B5 RID: 99253 RVA: 0x009221B5 File Offset: 0x009203B5
		// (set) Token: 0x060183B6 RID: 99254 RVA: 0x009221BD File Offset: 0x009203BD
		public uint CorrelationHandleId { get; set; }

		// Token: 0x170074E1 RID: 29921
		// (get) Token: 0x060183B7 RID: 99255 RVA: 0x009221C6 File Offset: 0x009203C6
		// (set) Token: 0x060183B8 RID: 99256 RVA: 0x009221CE File Offset: 0x009203CE
		public uint CorrelationIrpId { get; set; }

		// Token: 0x170074E2 RID: 29922
		// (get) Token: 0x060183B9 RID: 99257 RVA: 0x009221D7 File Offset: 0x009203D7
		// (set) Token: 0x060183BA RID: 99258 RVA: 0x009221DF File Offset: 0x009203DF
		public uint CorrelationRequestId { get; set; }

		// Token: 0x170074E3 RID: 29923
		// (get) Token: 0x060183BB RID: 99259 RVA: 0x009221E8 File Offset: 0x009203E8
		// (set) Token: 0x060183BC RID: 99260 RVA: 0x009221F0 File Offset: 0x009203F0
		public uint FileContext { get; set; }

		// Token: 0x170074E4 RID: 29924
		// (get) Token: 0x060183BD RID: 99261 RVA: 0x009221F9 File Offset: 0x009203F9
		// (set) Token: 0x060183BE RID: 99262 RVA: 0x00922201 File Offset: 0x00920401
		public ulong Duration { get; set; }

		// Token: 0x170074E5 RID: 29925
		// (get) Token: 0x060183BF RID: 99263 RVA: 0x0092220A File Offset: 0x0092040A
		// (set) Token: 0x060183C0 RID: 99264 RVA: 0x00922212 File Offset: 0x00920412
		public DateTime StartTimestamp { get; set; }

		// Token: 0x170074E6 RID: 29926
		// (get) Token: 0x060183C1 RID: 99265 RVA: 0x0092221B File Offset: 0x0092041B
		// (set) Token: 0x060183C2 RID: 99266 RVA: 0x00922223 File Offset: 0x00920423
		public DateTime EndTimestamp { get; set; }

		// Token: 0x170074E7 RID: 29927
		// (get) Token: 0x060183C3 RID: 99267 RVA: 0x0092222C File Offset: 0x0092042C
		// (set) Token: 0x060183C4 RID: 99268 RVA: 0x00922234 File Offset: 0x00920434
		public FilestreamFiletableNsoOperationType OperationType { get; set; }

		// Token: 0x170074E8 RID: 29928
		// (get) Token: 0x060183C5 RID: 99269 RVA: 0x0092223D File Offset: 0x0092043D
		// (set) Token: 0x060183C6 RID: 99270 RVA: 0x00922245 File Offset: 0x00920445
		public uint DatabaseId { get; set; }

		// Token: 0x170074E9 RID: 29929
		// (get) Token: 0x060183C7 RID: 99271 RVA: 0x0092224E File Offset: 0x0092044E
		// (set) Token: 0x060183C8 RID: 99272 RVA: 0x00922256 File Offset: 0x00920456
		public uint TableId { get; set; }

		// Token: 0x170074EA RID: 29930
		// (get) Token: 0x060183C9 RID: 99273 RVA: 0x0092225F File Offset: 0x0092045F
		// (set) Token: 0x060183CA RID: 99274 RVA: 0x00922267 File Offset: 0x00920467
		public Guid ConnectionId { get; set; }

		// Token: 0x170074EB RID: 29931
		// (get) Token: 0x060183CB RID: 99275 RVA: 0x00922270 File Offset: 0x00920470
		// (set) Token: 0x060183CC RID: 99276 RVA: 0x00922278 File Offset: 0x00920478
		public string DatabaseDirectoryName { get; set; }

		// Token: 0x170074EC RID: 29932
		// (get) Token: 0x060183CD RID: 99277 RVA: 0x00922281 File Offset: 0x00920481
		// (set) Token: 0x060183CE RID: 99278 RVA: 0x00922289 File Offset: 0x00920489
		public string TableDirectoryName { get; set; }

		// Token: 0x170074ED RID: 29933
		// (get) Token: 0x060183CF RID: 99279 RVA: 0x00922292 File Offset: 0x00920492
		public override string EventName
		{
			get
			{
				return "filestream.filetable_nso_operation";
			}
		}

		// Token: 0x060183D0 RID: 99280 RVA: 0x0092229C File Offset: 0x0092049C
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
				this.OperationType = (FilestreamFiletableNsoOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 13:
				this.DatabaseDirectoryName = value;
				return;
			case 14:
				this.TableDirectoryName = value;
				return;
			default:
				return;
			}
		}
	}
}
