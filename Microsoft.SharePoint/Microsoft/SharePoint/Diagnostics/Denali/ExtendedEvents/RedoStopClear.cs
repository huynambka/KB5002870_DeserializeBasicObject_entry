using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A34 RID: 10804
	internal sealed class RedoStopClear : SqlDenaliExtendedEvent
	{
		// Token: 0x1700823A RID: 33338
		// (get) Token: 0x0601A07B RID: 106619 RVA: 0x00940E55 File Offset: 0x0093F055
		// (set) Token: 0x0601A07C RID: 106620 RVA: 0x00940E5D File Offset: 0x0093F05D
		public uint DatabaseId { get; set; }

		// Token: 0x1700823B RID: 33339
		// (get) Token: 0x0601A07D RID: 106621 RVA: 0x00940E66 File Offset: 0x0093F066
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_stop_clear";
			}
		}

		// Token: 0x0601A07E RID: 106622 RVA: 0x00940E70 File Offset: 0x0093F070
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
