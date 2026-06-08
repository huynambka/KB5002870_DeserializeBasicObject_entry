using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B19 RID: 11033
	internal sealed class BrokerTransmissionTimerSet : SqlExtendedEvent
	{
		// Token: 0x17008661 RID: 34401
		// (get) Token: 0x0601A96F RID: 108911 RVA: 0x0094A868 File Offset: 0x00948A68
		// (set) Token: 0x0601A970 RID: 108912 RVA: 0x0094A870 File Offset: 0x00948A70
		public ulong AsbId { get; set; }

		// Token: 0x17008662 RID: 34402
		// (get) Token: 0x0601A971 RID: 108913 RVA: 0x0094A879 File Offset: 0x00948A79
		// (set) Token: 0x0601A972 RID: 108914 RVA: 0x0094A881 File Offset: 0x00948A81
		public uint DatabaseId { get; set; }

		// Token: 0x17008663 RID: 34403
		// (get) Token: 0x0601A973 RID: 108915 RVA: 0x0094A88A File Offset: 0x00948A8A
		// (set) Token: 0x0601A974 RID: 108916 RVA: 0x0094A892 File Offset: 0x00948A92
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008664 RID: 34404
		// (get) Token: 0x0601A975 RID: 108917 RVA: 0x0094A89B File Offset: 0x00948A9B
		// (set) Token: 0x0601A976 RID: 108918 RVA: 0x0094A8A3 File Offset: 0x00948AA3
		public ulong UniqueId { get; set; }

		// Token: 0x17008665 RID: 34405
		// (get) Token: 0x0601A977 RID: 108919 RVA: 0x0094A8AC File Offset: 0x00948AAC
		// (set) Token: 0x0601A978 RID: 108920 RVA: 0x0094A8B4 File Offset: 0x00948AB4
		public SqlserverBrokerTransmissionTimer Timer { get; set; }

		// Token: 0x17008666 RID: 34406
		// (get) Token: 0x0601A979 RID: 108921 RVA: 0x0094A8BD File Offset: 0x00948ABD
		// (set) Token: 0x0601A97A RID: 108922 RVA: 0x0094A8C5 File Offset: 0x00948AC5
		public uint Expires { get; set; }

		// Token: 0x17008667 RID: 34407
		// (get) Token: 0x0601A97B RID: 108923 RVA: 0x0094A8CE File Offset: 0x00948ACE
		// (set) Token: 0x0601A97C RID: 108924 RVA: 0x0094A8D6 File Offset: 0x00948AD6
		public Guid DialogId { get; set; }

		// Token: 0x17008668 RID: 34408
		// (get) Token: 0x0601A97D RID: 108925 RVA: 0x0094A8DF File Offset: 0x00948ADF
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_timer_set";
			}
		}

		// Token: 0x0601A97E RID: 108926 RVA: 0x0094A8E8 File Offset: 0x00948AE8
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
				this.Expires = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
