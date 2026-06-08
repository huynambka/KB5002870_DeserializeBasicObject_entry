using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002887 RID: 10375
	internal sealed class BrokerActivationTaskStarted : SqlDenaliExtendedEvent
	{
		// Token: 0x170077DB RID: 30683
		// (get) Token: 0x06018A10 RID: 100880 RVA: 0x00928FC9 File Offset: 0x009271C9
		// (set) Token: 0x06018A11 RID: 100881 RVA: 0x00928FD1 File Offset: 0x009271D1
		public ulong Count { get; set; }

		// Token: 0x170077DC RID: 30684
		// (get) Token: 0x06018A12 RID: 100882 RVA: 0x00928FDA File Offset: 0x009271DA
		// (set) Token: 0x06018A13 RID: 100883 RVA: 0x00928FE2 File Offset: 0x009271E2
		public uint DatabaseId { get; set; }

		// Token: 0x170077DD RID: 30685
		// (get) Token: 0x06018A14 RID: 100884 RVA: 0x00928FEB File Offset: 0x009271EB
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_task_started";
			}
		}

		// Token: 0x06018A15 RID: 100885 RVA: 0x00928FF4 File Offset: 0x009271F4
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
