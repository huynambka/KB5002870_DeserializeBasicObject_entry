using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002884 RID: 10372
	internal sealed class BrokerActivationStoredProcedureInvoked : SqlDenaliExtendedEvent
	{
		// Token: 0x170077D2 RID: 30674
		// (get) Token: 0x060189FB RID: 100859 RVA: 0x00928E6D File Offset: 0x0092706D
		// (set) Token: 0x060189FC RID: 100860 RVA: 0x00928E75 File Offset: 0x00927075
		public ulong Count { get; set; }

		// Token: 0x170077D3 RID: 30675
		// (get) Token: 0x060189FD RID: 100861 RVA: 0x00928E7E File Offset: 0x0092707E
		// (set) Token: 0x060189FE RID: 100862 RVA: 0x00928E86 File Offset: 0x00927086
		public uint DatabaseId { get; set; }

		// Token: 0x170077D4 RID: 30676
		// (get) Token: 0x060189FF RID: 100863 RVA: 0x00928E8F File Offset: 0x0092708F
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_stored_procedure_invoked";
			}
		}

		// Token: 0x06018A00 RID: 100864 RVA: 0x00928E98 File Offset: 0x00927098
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
