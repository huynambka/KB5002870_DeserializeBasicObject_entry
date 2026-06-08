using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B39 RID: 11065
	internal sealed class BrokerTransportConnectionSendIoComplete : SqlExtendedEvent
	{
		// Token: 0x17008702 RID: 34562
		// (get) Token: 0x0601AAD1 RID: 109265 RVA: 0x0094BF42 File Offset: 0x0094A142
		// (set) Token: 0x0601AAD2 RID: 109266 RVA: 0x0094BF4A File Offset: 0x0094A14A
		public long BoxcarAddress { get; set; }

		// Token: 0x17008703 RID: 34563
		// (get) Token: 0x0601AAD3 RID: 109267 RVA: 0x0094BF53 File Offset: 0x0094A153
		// (set) Token: 0x0601AAD4 RID: 109268 RVA: 0x0094BF5B File Offset: 0x0094A15B
		public bool LeavingFlowControl { get; set; }

		// Token: 0x17008704 RID: 34564
		// (get) Token: 0x0601AAD5 RID: 109269 RVA: 0x0094BF64 File Offset: 0x0094A164
		// (set) Token: 0x0601AAD6 RID: 109270 RVA: 0x0094BF6C File Offset: 0x0094A16C
		public bool LetReadyBoxcarGo { get; set; }

		// Token: 0x17008705 RID: 34565
		// (get) Token: 0x0601AAD7 RID: 109271 RVA: 0x0094BF75 File Offset: 0x0094A175
		// (set) Token: 0x0601AAD8 RID: 109272 RVA: 0x0094BF7D File Offset: 0x0094A17D
		public bool LetReadyBoxcarSit { get; set; }

		// Token: 0x17008706 RID: 34566
		// (get) Token: 0x0601AAD9 RID: 109273 RVA: 0x0094BF86 File Offset: 0x0094A186
		// (set) Token: 0x0601AADA RID: 109274 RVA: 0x0094BF8E File Offset: 0x0094A18E
		public bool InlineSend { get; set; }

		// Token: 0x17008707 RID: 34567
		// (get) Token: 0x0601AADB RID: 109275 RVA: 0x0094BF97 File Offset: 0x0094A197
		// (set) Token: 0x0601AADC RID: 109276 RVA: 0x0094BF9F File Offset: 0x0094A19F
		public bool InCleanupTask { get; set; }

		// Token: 0x17008708 RID: 34568
		// (get) Token: 0x0601AADD RID: 109277 RVA: 0x0094BFA8 File Offset: 0x0094A1A8
		// (set) Token: 0x0601AADE RID: 109278 RVA: 0x0094BFB0 File Offset: 0x0094A1B0
		public string Error { get; set; }

		// Token: 0x17008709 RID: 34569
		// (get) Token: 0x0601AADF RID: 109279 RVA: 0x0094BFB9 File Offset: 0x0094A1B9
		// (set) Token: 0x0601AAE0 RID: 109280 RVA: 0x0094BFC1 File Offset: 0x0094A1C1
		public Guid ConnectionId { get; set; }

		// Token: 0x1700870A RID: 34570
		// (get) Token: 0x0601AAE1 RID: 109281 RVA: 0x0094BFCA File Offset: 0x0094A1CA
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_connection_send_io_complete";
			}
		}

		// Token: 0x0601AAE2 RID: 109282 RVA: 0x0094BFD4 File Offset: 0x0094A1D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LeavingFlowControl = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LetReadyBoxcarGo = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LetReadyBoxcarSit = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.InlineSend = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.InCleanupTask = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Error = value;
				return;
			case 7:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
