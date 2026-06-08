using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002821 RID: 10273
	internal sealed class FiletableNsoKill : SqlDenaliExtendedEvent
	{
		// Token: 0x170074D0 RID: 29904
		// (get) Token: 0x06018394 RID: 99220 RVA: 0x00921F71 File Offset: 0x00920171
		// (set) Token: 0x06018395 RID: 99221 RVA: 0x00921F79 File Offset: 0x00920179
		public uint CorrelationProcessId { get; set; }

		// Token: 0x170074D1 RID: 29905
		// (get) Token: 0x06018396 RID: 99222 RVA: 0x00921F82 File Offset: 0x00920182
		// (set) Token: 0x06018397 RID: 99223 RVA: 0x00921F8A File Offset: 0x0092018A
		public uint CorrelationThreadId { get; set; }

		// Token: 0x170074D2 RID: 29906
		// (get) Token: 0x06018398 RID: 99224 RVA: 0x00921F93 File Offset: 0x00920193
		// (set) Token: 0x06018399 RID: 99225 RVA: 0x00921F9B File Offset: 0x0092019B
		public uint CorrelationHandleId { get; set; }

		// Token: 0x170074D3 RID: 29907
		// (get) Token: 0x0601839A RID: 99226 RVA: 0x00921FA4 File Offset: 0x009201A4
		// (set) Token: 0x0601839B RID: 99227 RVA: 0x00921FAC File Offset: 0x009201AC
		public uint CorrelationIrpId { get; set; }

		// Token: 0x170074D4 RID: 29908
		// (get) Token: 0x0601839C RID: 99228 RVA: 0x00921FB5 File Offset: 0x009201B5
		// (set) Token: 0x0601839D RID: 99229 RVA: 0x00921FBD File Offset: 0x009201BD
		public uint CorrelationRequestId { get; set; }

		// Token: 0x170074D5 RID: 29909
		// (get) Token: 0x0601839E RID: 99230 RVA: 0x00921FC6 File Offset: 0x009201C6
		// (set) Token: 0x0601839F RID: 99231 RVA: 0x00921FCE File Offset: 0x009201CE
		public uint FileContext { get; set; }

		// Token: 0x170074D6 RID: 29910
		// (get) Token: 0x060183A0 RID: 99232 RVA: 0x00921FD7 File Offset: 0x009201D7
		// (set) Token: 0x060183A1 RID: 99233 RVA: 0x00921FDF File Offset: 0x009201DF
		public ulong Duration { get; set; }

		// Token: 0x170074D7 RID: 29911
		// (get) Token: 0x060183A2 RID: 99234 RVA: 0x00921FE8 File Offset: 0x009201E8
		// (set) Token: 0x060183A3 RID: 99235 RVA: 0x00921FF0 File Offset: 0x009201F0
		public DateTime StartTimestamp { get; set; }

		// Token: 0x170074D8 RID: 29912
		// (get) Token: 0x060183A4 RID: 99236 RVA: 0x00921FF9 File Offset: 0x009201F9
		// (set) Token: 0x060183A5 RID: 99237 RVA: 0x00922001 File Offset: 0x00920201
		public DateTime EndTimestamp { get; set; }

		// Token: 0x170074D9 RID: 29913
		// (get) Token: 0x060183A6 RID: 99238 RVA: 0x0092200A File Offset: 0x0092020A
		// (set) Token: 0x060183A7 RID: 99239 RVA: 0x00922012 File Offset: 0x00920212
		public uint DatabaseId { get; set; }

		// Token: 0x170074DA RID: 29914
		// (get) Token: 0x060183A8 RID: 99240 RVA: 0x0092201B File Offset: 0x0092021B
		// (set) Token: 0x060183A9 RID: 99241 RVA: 0x00922023 File Offset: 0x00920223
		public uint TableId { get; set; }

		// Token: 0x170074DB RID: 29915
		// (get) Token: 0x060183AA RID: 99242 RVA: 0x0092202C File Offset: 0x0092022C
		// (set) Token: 0x060183AB RID: 99243 RVA: 0x00922034 File Offset: 0x00920234
		public uint HandleId { get; set; }

		// Token: 0x170074DC RID: 29916
		// (get) Token: 0x060183AC RID: 99244 RVA: 0x0092203D File Offset: 0x0092023D
		// (set) Token: 0x060183AD RID: 99245 RVA: 0x00922045 File Offset: 0x00920245
		public bool Killed { get; set; }

		// Token: 0x170074DD RID: 29917
		// (get) Token: 0x060183AE RID: 99246 RVA: 0x0092204E File Offset: 0x0092024E
		public override string EventName
		{
			get
			{
				return "filestream.filetable_nso_kill";
			}
		}

		// Token: 0x060183AF RID: 99247 RVA: 0x00922058 File Offset: 0x00920258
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.HandleId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.Killed = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
