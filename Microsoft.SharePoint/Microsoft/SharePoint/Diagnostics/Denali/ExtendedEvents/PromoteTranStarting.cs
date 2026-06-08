using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E7 RID: 10727
	internal sealed class PromoteTranStarting : SqlDenaliExtendedEvent
	{
		// Token: 0x170080D5 RID: 32981
		// (get) Token: 0x06019D64 RID: 105828 RVA: 0x0093DAFE File Offset: 0x0093BCFE
		// (set) Token: 0x06019D65 RID: 105829 RVA: 0x0093DB06 File Offset: 0x0093BD06
		public string Statement { get; set; }

		// Token: 0x170080D6 RID: 32982
		// (get) Token: 0x06019D66 RID: 105830 RVA: 0x0093DB0F File Offset: 0x0093BD0F
		public override string EventName
		{
			get
			{
				return "sqlserver.promote_tran_starting";
			}
		}

		// Token: 0x06019D67 RID: 105831 RVA: 0x0093DB18 File Offset: 0x0093BD18
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Statement = value;
		}
	}
}
