using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B24 RID: 11044
	internal sealed class BrokerTransmitterDialogUnregister : SqlExtendedEvent
	{
		// Token: 0x1700869B RID: 34459
		// (get) Token: 0x0601A9EE RID: 109038 RVA: 0x0094B0AA File Offset: 0x009492AA
		// (set) Token: 0x0601A9EF RID: 109039 RVA: 0x0094B0B2 File Offset: 0x009492B2
		public long SessionAddress { get; set; }

		// Token: 0x1700869C RID: 34460
		// (get) Token: 0x0601A9F0 RID: 109040 RVA: 0x0094B0BB File Offset: 0x009492BB
		// (set) Token: 0x0601A9F1 RID: 109041 RVA: 0x0094B0C3 File Offset: 0x009492C3
		public ulong ServiceId { get; set; }

		// Token: 0x1700869D RID: 34461
		// (get) Token: 0x0601A9F2 RID: 109042 RVA: 0x0094B0CC File Offset: 0x009492CC
		// (set) Token: 0x0601A9F3 RID: 109043 RVA: 0x0094B0D4 File Offset: 0x009492D4
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700869E RID: 34462
		// (get) Token: 0x0601A9F4 RID: 109044 RVA: 0x0094B0DD File Offset: 0x009492DD
		// (set) Token: 0x0601A9F5 RID: 109045 RVA: 0x0094B0E5 File Offset: 0x009492E5
		public Guid DialogId { get; set; }

		// Token: 0x1700869F RID: 34463
		// (get) Token: 0x0601A9F6 RID: 109046 RVA: 0x0094B0EE File Offset: 0x009492EE
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_dialog_unregister";
			}
		}

		// Token: 0x0601A9F7 RID: 109047 RVA: 0x0094B0F8 File Offset: 0x009492F8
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
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
