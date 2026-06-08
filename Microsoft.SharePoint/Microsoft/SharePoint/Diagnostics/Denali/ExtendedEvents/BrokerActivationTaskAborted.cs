using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002885 RID: 10373
	internal sealed class BrokerActivationTaskAborted : SqlDenaliExtendedEvent
	{
		// Token: 0x170077D5 RID: 30677
		// (get) Token: 0x06018A02 RID: 100866 RVA: 0x00928EE1 File Offset: 0x009270E1
		// (set) Token: 0x06018A03 RID: 100867 RVA: 0x00928EE9 File Offset: 0x009270E9
		public ulong Count { get; set; }

		// Token: 0x170077D6 RID: 30678
		// (get) Token: 0x06018A04 RID: 100868 RVA: 0x00928EF2 File Offset: 0x009270F2
		// (set) Token: 0x06018A05 RID: 100869 RVA: 0x00928EFA File Offset: 0x009270FA
		public uint DatabaseId { get; set; }

		// Token: 0x170077D7 RID: 30679
		// (get) Token: 0x06018A06 RID: 100870 RVA: 0x00928F03 File Offset: 0x00927103
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_task_aborted";
			}
		}

		// Token: 0x06018A07 RID: 100871 RVA: 0x00928F0C File Offset: 0x0092710C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
