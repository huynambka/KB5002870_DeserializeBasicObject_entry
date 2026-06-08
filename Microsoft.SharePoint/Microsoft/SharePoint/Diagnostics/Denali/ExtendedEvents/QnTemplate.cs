using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029EB RID: 10731
	internal sealed class QnTemplate : SqlDenaliExtendedEvent
	{
		// Token: 0x170080E0 RID: 32992
		// (get) Token: 0x06019D7E RID: 105854 RVA: 0x0093DC73 File Offset: 0x0093BE73
		// (set) Token: 0x06019D7F RID: 105855 RVA: 0x0093DC7B File Offset: 0x0093BE7B
		public SqlserverQnTemplateActivity Activity { get; set; }

		// Token: 0x170080E1 RID: 32993
		// (get) Token: 0x06019D80 RID: 105856 RVA: 0x0093DC84 File Offset: 0x0093BE84
		// (set) Token: 0x06019D81 RID: 105857 RVA: 0x0093DC8C File Offset: 0x0093BE8C
		public string QueryNotificationXmlInformation { get; set; }

		// Token: 0x170080E2 RID: 32994
		// (get) Token: 0x06019D82 RID: 105858 RVA: 0x0093DC95 File Offset: 0x0093BE95
		public override string EventName
		{
			get
			{
				return "sqlserver.qn_template";
			}
		}

		// Token: 0x06019D83 RID: 105859 RVA: 0x0093DC9C File Offset: 0x0093BE9C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Activity = (SqlserverQnTemplateActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
