using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A1 RID: 10657
	internal sealed class LogConsumerLife : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F01 RID: 32513
		// (get) Token: 0x06019976 RID: 104822 RVA: 0x00939727 File Offset: 0x00937927
		// (set) Token: 0x06019977 RID: 104823 RVA: 0x0093972F File Offset: 0x0093792F
		public uint DatabaseId { get; set; }

		// Token: 0x17007F02 RID: 32514
		// (get) Token: 0x06019978 RID: 104824 RVA: 0x00939738 File Offset: 0x00937938
		// (set) Token: 0x06019979 RID: 104825 RVA: 0x00939740 File Offset: 0x00937940
		public ulong ConsumerId { get; set; }

		// Token: 0x17007F03 RID: 32515
		// (get) Token: 0x0601997A RID: 104826 RVA: 0x00939749 File Offset: 0x00937949
		// (set) Token: 0x0601997B RID: 104827 RVA: 0x00939751 File Offset: 0x00937951
		public bool IsAlive { get; set; }

		// Token: 0x17007F04 RID: 32516
		// (get) Token: 0x0601997C RID: 104828 RVA: 0x0093975A File Offset: 0x0093795A
		// (set) Token: 0x0601997D RID: 104829 RVA: 0x00939762 File Offset: 0x00937962
		public string ConsumerName { get; set; }

		// Token: 0x17007F05 RID: 32517
		// (get) Token: 0x0601997E RID: 104830 RVA: 0x0093976B File Offset: 0x0093796B
		public override string EventName
		{
			get
			{
				return "sqlserver.log_consumer_life";
			}
		}

		// Token: 0x0601997F RID: 104831 RVA: 0x00939774 File Offset: 0x00937974
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsAlive = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ConsumerName = value;
				return;
			default:
				return;
			}
		}
	}
}
