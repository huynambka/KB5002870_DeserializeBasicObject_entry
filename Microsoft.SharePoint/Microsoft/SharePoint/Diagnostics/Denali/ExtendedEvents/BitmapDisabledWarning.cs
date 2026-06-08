using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002881 RID: 10369
	internal sealed class BitmapDisabledWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x170077BC RID: 30652
		// (get) Token: 0x060189CC RID: 100812 RVA: 0x00928B3B File Offset: 0x00926D3B
		// (set) Token: 0x060189CD RID: 100813 RVA: 0x00928B43 File Offset: 0x00926D43
		public int QueryOperationNodeId { get; set; }

		// Token: 0x170077BD RID: 30653
		// (get) Token: 0x060189CE RID: 100814 RVA: 0x00928B4C File Offset: 0x00926D4C
		public override string EventName
		{
			get
			{
				return "sqlserver.bitmap_disabled_warning";
			}
		}

		// Token: 0x060189CF RID: 100815 RVA: 0x00928B54 File Offset: 0x00926D54
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.QueryOperationNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
