using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E8 RID: 10728
	internal sealed class QnDynamics : SqlDenaliExtendedEvent
	{
		// Token: 0x170080D7 RID: 32983
		// (get) Token: 0x06019D69 RID: 105833 RVA: 0x0093DB3B File Offset: 0x0093BD3B
		// (set) Token: 0x06019D6A RID: 105834 RVA: 0x0093DB43 File Offset: 0x0093BD43
		public SqlserverQnBackgroundThreadActivity Activity { get; set; }

		// Token: 0x170080D8 RID: 32984
		// (get) Token: 0x06019D6B RID: 105835 RVA: 0x0093DB4C File Offset: 0x0093BD4C
		// (set) Token: 0x06019D6C RID: 105836 RVA: 0x0093DB54 File Offset: 0x0093BD54
		public string QueryNotificationXmlInformation { get; set; }

		// Token: 0x170080D9 RID: 32985
		// (get) Token: 0x06019D6D RID: 105837 RVA: 0x0093DB5D File Offset: 0x0093BD5D
		public override string EventName
		{
			get
			{
				return "sqlserver.qn_dynamics";
			}
		}

		// Token: 0x06019D6E RID: 105838 RVA: 0x0093DB64 File Offset: 0x0093BD64
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Activity = (SqlserverQnBackgroundThreadActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.QueryNotificationXmlInformation = value;
				return;
			default:
				return;
			}
		}
	}
}
