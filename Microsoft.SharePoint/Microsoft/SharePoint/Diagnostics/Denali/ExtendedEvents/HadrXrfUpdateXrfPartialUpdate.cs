using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002975 RID: 10613
	internal sealed class HadrXrfUpdateXrfPartialUpdate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D2C RID: 32044
		// (get) Token: 0x060195A0 RID: 103840 RVA: 0x0093520D File Offset: 0x0093340D
		// (set) Token: 0x060195A1 RID: 103841 RVA: 0x00935215 File Offset: 0x00933415
		public int DbId { get; set; }

		// Token: 0x17007D2D RID: 32045
		// (get) Token: 0x060195A2 RID: 103842 RVA: 0x0093521E File Offset: 0x0093341E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_xrf_updateXrf_partialUpdate";
			}
		}

		// Token: 0x060195A3 RID: 103843 RVA: 0x00935228 File Offset: 0x00933428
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
