using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B18 RID: 11032
	internal sealed class BrokerTransmissionTimerReset : SqlExtendedEvent
	{
		// Token: 0x1700865A RID: 34394
		// (get) Token: 0x0601A960 RID: 108896 RVA: 0x0094A75C File Offset: 0x0094895C
		// (set) Token: 0x0601A961 RID: 108897 RVA: 0x0094A764 File Offset: 0x00948964
		public ulong AsbId { get; set; }

		// Token: 0x1700865B RID: 34395
		// (get) Token: 0x0601A962 RID: 108898 RVA: 0x0094A76D File Offset: 0x0094896D
		// (set) Token: 0x0601A963 RID: 108899 RVA: 0x0094A775 File Offset: 0x00948975
		public uint DatabaseId { get; set; }

		// Token: 0x1700865C RID: 34396
		// (get) Token: 0x0601A964 RID: 108900 RVA: 0x0094A77E File Offset: 0x0094897E
		// (set) Token: 0x0601A965 RID: 108901 RVA: 0x0094A786 File Offset: 0x00948986
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700865D RID: 34397
		// (get) Token: 0x0601A966 RID: 108902 RVA: 0x0094A78F File Offset: 0x0094898F
		// (set) Token: 0x0601A967 RID: 108903 RVA: 0x0094A797 File Offset: 0x00948997
		public ulong UniqueId { get; set; }

		// Token: 0x1700865E RID: 34398
		// (get) Token: 0x0601A968 RID: 108904 RVA: 0x0094A7A0 File Offset: 0x009489A0
		// (set) Token: 0x0601A969 RID: 108905 RVA: 0x0094A7A8 File Offset: 0x009489A8
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x1700865F RID: 34399
		// (get) Token: 0x0601A96A RID: 108906 RVA: 0x0094A7B1 File Offset: 0x009489B1
		// (set) Token: 0x0601A96B RID: 108907 RVA: 0x0094A7B9 File Offset: 0x009489B9
		public Guid DialogId { get; set; }

		// Token: 0x17008660 RID: 34400
		// (get) Token: 0x0601A96C RID: 108908 RVA: 0x0094A7C2 File Offset: 0x009489C2
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_reset";
			}
		}

		// Token: 0x0601A96D RID: 108909 RVA: 0x0094A7CC File Offset: 0x009489CC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Timer = (SqlserverBrokerTransmissionTimer)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
