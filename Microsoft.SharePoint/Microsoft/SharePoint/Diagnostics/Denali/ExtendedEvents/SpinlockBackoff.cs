using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002863 RID: 10339
	internal sealed class SpinlockBackoff : SqlDenaliExtendedEvent
	{
		// Token: 0x17007722 RID: 30498
		// (get) Token: 0x0601887A RID: 100474 RVA: 0x0092757B File Offset: 0x0092577B
		// (set) Token: 0x0601887B RID: 100475 RVA: 0x00927583 File Offset: 0x00925783
		public string SpinlockAddress { get; set; }

		// Token: 0x17007723 RID: 30499
		// (get) Token: 0x0601887C RID: 100476 RVA: 0x0092758C File Offset: 0x0092578C
		// (set) Token: 0x0601887D RID: 100477 RVA: 0x00927594 File Offset: 0x00925794
		public string Worker { get; set; }

		// Token: 0x17007724 RID: 30500
		// (get) Token: 0x0601887E RID: 100478 RVA: 0x0092759D File Offset: 0x0092579D
		// (set) Token: 0x0601887F RID: 100479 RVA: 0x009275A5 File Offset: 0x009257A5
		public uint Backoffs { get; set; }

		// Token: 0x17007725 RID: 30501
		// (get) Token: 0x06018880 RID: 100480 RVA: 0x009275AE File Offset: 0x009257AE
		// (set) Token: 0x06018881 RID: 100481 RVA: 0x009275B6 File Offset: 0x009257B6
		public uint Duration { get; set; }

		// Token: 0x17007726 RID: 30502
		// (get) Token: 0x06018882 RID: 100482 RVA: 0x009275BF File Offset: 0x009257BF
		// (set) Token: 0x06018883 RID: 100483 RVA: 0x009275C7 File Offset: 0x009257C7
		public SqlosSpinlockTypes Type { get; set; }

		// Token: 0x17007727 RID: 30503
		// (get) Token: 0x06018884 RID: 100484 RVA: 0x009275D0 File Offset: 0x009257D0
		public override string EventName
		{
			get
			{
				return "sqlos.spinlock_backoff";
			}
		}

		// Token: 0x06018885 RID: 100485 RVA: 0x009275D8 File Offset: 0x009257D8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SpinlockAddress = value;
				return;
			case 1:
				this.Worker = value;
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
