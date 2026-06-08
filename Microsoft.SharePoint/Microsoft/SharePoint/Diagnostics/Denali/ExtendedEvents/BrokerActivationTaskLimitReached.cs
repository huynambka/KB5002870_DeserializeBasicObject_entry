using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002886 RID: 10374
	internal sealed class BrokerActivationTaskLimitReached : SqlDenaliExtendedEvent
	{
		// Token: 0x170077D8 RID: 30680
		// (get) Token: 0x06018A09 RID: 100873 RVA: 0x00928F55 File Offset: 0x00927155
		// (set) Token: 0x06018A0A RID: 100874 RVA: 0x00928F5D File Offset: 0x0092715D
		public ulong Count { get; set; }

		// Token: 0x170077D9 RID: 30681
		// (get) Token: 0x06018A0B RID: 100875 RVA: 0x00928F66 File Offset: 0x00927166
		// (set) Token: 0x06018A0C RID: 100876 RVA: 0x00928F6E File Offset: 0x0092716E
		public uint DatabaseId { get; set; }

		// Token: 0x170077DA RID: 30682
		// (get) Token: 0x06018A0D RID: 100877 RVA: 0x00928F77 File Offset: 0x00927177
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_task_limit_reached";
			}
		}

		// Token: 0x06018A0E RID: 100878 RVA: 0x00928F80 File Offset: 0x00927180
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
