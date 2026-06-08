using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200286E RID: 10350
	internal sealed class AfterSnippingSomeLog : SqlDenaliExtendedEvent
	{
		// Token: 0x1700774B RID: 30539
		// (get) Token: 0x060188D7 RID: 100567 RVA: 0x00927B1F File Offset: 0x00925D1F
		// (set) Token: 0x060188D8 RID: 100568 RVA: 0x00927B27 File Offset: 0x00925D27
		public ushort DatabaseId { get; set; }

		// Token: 0x1700774C RID: 30540
		// (get) Token: 0x060188D9 RID: 100569 RVA: 0x00927B30 File Offset: 0x00925D30
		public override string EventName
		{
			get
			{
				return "sqlserver.after_snipping_some_log";
			}
		}

		// Token: 0x060188DA RID: 100570 RVA: 0x00927B38 File Offset: 0x00925D38
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
	}
}
