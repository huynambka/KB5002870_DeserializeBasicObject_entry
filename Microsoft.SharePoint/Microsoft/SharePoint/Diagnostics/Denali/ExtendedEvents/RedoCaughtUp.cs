using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A32 RID: 10802
	internal sealed class RedoCaughtUp : SqlDenaliExtendedEvent
	{
		// Token: 0x17008232 RID: 33330
		// (get) Token: 0x0601A069 RID: 106601 RVA: 0x00940D2D File Offset: 0x0093EF2D
		// (set) Token: 0x0601A06A RID: 106602 RVA: 0x00940D35 File Offset: 0x0093EF35
		public uint DatabaseId { get; set; }

		// Token: 0x17008233 RID: 33331
		// (get) Token: 0x0601A06B RID: 106603 RVA: 0x00940D3E File Offset: 0x0093EF3E
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_caught_up";
			}
		}

		// Token: 0x0601A06C RID: 106604 RVA: 0x00940D48 File Offset: 0x0093EF48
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
