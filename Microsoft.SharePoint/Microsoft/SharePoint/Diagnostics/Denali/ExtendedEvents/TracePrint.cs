using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A68 RID: 10856
	internal sealed class TracePrint : SqlDenaliExtendedEvent
	{
		// Token: 0x17008360 RID: 33632
		// (get) Token: 0x0601A2FB RID: 107259 RVA: 0x009438CF File Offset: 0x00941ACF
		// (set) Token: 0x0601A2FC RID: 107260 RVA: 0x009438D7 File Offset: 0x00941AD7
		public string Message { get; set; }

		// Token: 0x17008361 RID: 33633
		// (get) Token: 0x0601A2FD RID: 107261 RVA: 0x009438E0 File Offset: 0x00941AE0
		public override string EventName
		{
			get
			{
				return "sqlserver.trace_print";
			}
		}

		// Token: 0x0601A2FE RID: 107262 RVA: 0x009438E8 File Offset: 0x00941AE8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Message = value;
		}
	}
}
