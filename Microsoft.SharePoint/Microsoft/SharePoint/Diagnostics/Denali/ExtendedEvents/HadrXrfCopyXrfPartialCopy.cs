using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002971 RID: 10609
	internal sealed class HadrXrfCopyXrfPartialCopy : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D24 RID: 32036
		// (get) Token: 0x0601958C RID: 103820 RVA: 0x009350ED File Offset: 0x009332ED
		// (set) Token: 0x0601958D RID: 103821 RVA: 0x009350F5 File Offset: 0x009332F5
		public int DbId { get; set; }

		// Token: 0x17007D25 RID: 32037
		// (get) Token: 0x0601958E RID: 103822 RVA: 0x009350FE File Offset: 0x009332FE
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_xrf_copyXrf_partialCopy";
			}
		}

		// Token: 0x0601958F RID: 103823 RVA: 0x00935108 File Offset: 0x00933308
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DbId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
