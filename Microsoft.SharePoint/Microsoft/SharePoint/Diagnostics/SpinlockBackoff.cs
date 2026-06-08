using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF2 RID: 10994
	internal sealed class SpinlockBackoff : SqlExtendedEvent
	{
		// Token: 0x17008562 RID: 34146
		// (get) Token: 0x0601A74A RID: 108362 RVA: 0x0094834D File Offset: 0x0094654D
		// (set) Token: 0x0601A74B RID: 108363 RVA: 0x00948355 File Offset: 0x00946555
		public long SpinlockAddress { get; set; }

		// Token: 0x17008563 RID: 34147
		// (get) Token: 0x0601A74C RID: 108364 RVA: 0x0094835E File Offset: 0x0094655E
		// (set) Token: 0x0601A74D RID: 108365 RVA: 0x00948366 File Offset: 0x00946566
		public long Worker { get; set; }

		// Token: 0x17008564 RID: 34148
		// (get) Token: 0x0601A74E RID: 108366 RVA: 0x0094836F File Offset: 0x0094656F
		// (set) Token: 0x0601A74F RID: 108367 RVA: 0x00948377 File Offset: 0x00946577
		public uint Backoffs { get; set; }

		// Token: 0x17008565 RID: 34149
		// (get) Token: 0x0601A750 RID: 108368 RVA: 0x00948380 File Offset: 0x00946580
		// (set) Token: 0x0601A751 RID: 108369 RVA: 0x00948388 File Offset: 0x00946588
		public uint Duration { get; set; }

		// Token: 0x17008566 RID: 34150
		// (get) Token: 0x0601A752 RID: 108370 RVA: 0x00948391 File Offset: 0x00946591
		// (set) Token: 0x0601A753 RID: 108371 RVA: 0x00948399 File Offset: 0x00946599
		public SqlosSpinlockTypes Type { get; set; }

		// Token: 0x17008567 RID: 34151
		// (get) Token: 0x0601A754 RID: 108372 RVA: 0x009483A2 File Offset: 0x009465A2
		public override string EventName
		{
			get
			{
				return "sqlos.spinlock_backoff";
			}
		}

		// Token: 0x0601A755 RID: 108373 RVA: 0x009483AC File Offset: 0x009465AC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SpinlockAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Worker = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Backoffs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Duration = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Type = (SqlosSpinlockTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
