using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002864 RID: 10340
	internal sealed class SpinlockBackoffWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x17007728 RID: 30504
		// (get) Token: 0x06018887 RID: 100487 RVA: 0x0092764F File Offset: 0x0092584F
		// (set) Token: 0x06018888 RID: 100488 RVA: 0x00927657 File Offset: 0x00925857
		public string SpinlockAddress { get; set; }

		// Token: 0x17007729 RID: 30505
		// (get) Token: 0x06018889 RID: 100489 RVA: 0x00927660 File Offset: 0x00925860
		// (set) Token: 0x0601888A RID: 100490 RVA: 0x00927668 File Offset: 0x00925868
		public string Worker { get; set; }

		// Token: 0x1700772A RID: 30506
		// (get) Token: 0x0601888B RID: 100491 RVA: 0x00927671 File Offset: 0x00925871
		// (set) Token: 0x0601888C RID: 100492 RVA: 0x00927679 File Offset: 0x00925879
		public uint Backoffs { get; set; }

		// Token: 0x1700772B RID: 30507
		// (get) Token: 0x0601888D RID: 100493 RVA: 0x00927682 File Offset: 0x00925882
		// (set) Token: 0x0601888E RID: 100494 RVA: 0x0092768A File Offset: 0x0092588A
		public SqlosSpinlockTypes Type { get; set; }

		// Token: 0x1700772C RID: 30508
		// (get) Token: 0x0601888F RID: 100495 RVA: 0x00927693 File Offset: 0x00925893
		public override string EventName
		{
			get
			{
				return "sqlos.spinlock_backoff_warning";
			}
		}

		// Token: 0x06018890 RID: 100496 RVA: 0x0092769C File Offset: 0x0092589C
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
				this.Type = (SqlosSpinlockTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
