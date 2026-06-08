using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B23 RID: 11043
	internal sealed class BrokerTransmitterDialogRegister : SqlExtendedEvent
	{
		// Token: 0x17008695 RID: 34453
		// (get) Token: 0x0601A9E1 RID: 109025 RVA: 0x0094AFC8 File Offset: 0x009491C8
		// (set) Token: 0x0601A9E2 RID: 109026 RVA: 0x0094AFD0 File Offset: 0x009491D0
		public long SessionAddress { get; set; }

		// Token: 0x17008696 RID: 34454
		// (get) Token: 0x0601A9E3 RID: 109027 RVA: 0x0094AFD9 File Offset: 0x009491D9
		// (set) Token: 0x0601A9E4 RID: 109028 RVA: 0x0094AFE1 File Offset: 0x009491E1
		public ulong ServiceId { get; set; }

		// Token: 0x17008697 RID: 34455
		// (get) Token: 0x0601A9E5 RID: 109029 RVA: 0x0094AFEA File Offset: 0x009491EA
		// (set) Token: 0x0601A9E6 RID: 109030 RVA: 0x0094AFF2 File Offset: 0x009491F2
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008698 RID: 34456
		// (get) Token: 0x0601A9E7 RID: 109031 RVA: 0x0094AFFB File Offset: 0x009491FB
		// (set) Token: 0x0601A9E8 RID: 109032 RVA: 0x0094B003 File Offset: 0x00949203
		public int Result { get; set; }

		// Token: 0x17008699 RID: 34457
		// (get) Token: 0x0601A9E9 RID: 109033 RVA: 0x0094B00C File Offset: 0x0094920C
		// (set) Token: 0x0601A9EA RID: 109034 RVA: 0x0094B014 File Offset: 0x00949214
		public Guid DialogId { get; set; }

		// Token: 0x1700869A RID: 34458
		// (get) Token: 0x0601A9EB RID: 109035 RVA: 0x0094B01D File Offset: 0x0094921D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_dialog_register";
			}
		}

		// Token: 0x0601A9EC RID: 109036 RVA: 0x0094B024 File Offset: 0x00949224
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Result = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
