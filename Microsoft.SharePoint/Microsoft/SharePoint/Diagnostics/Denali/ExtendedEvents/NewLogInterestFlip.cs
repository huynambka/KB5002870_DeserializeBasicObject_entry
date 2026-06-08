using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C5 RID: 10693
	internal sealed class NewLogInterestFlip : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FD2 RID: 32722
		// (get) Token: 0x06019B3C RID: 105276 RVA: 0x0093B56F File Offset: 0x0093976F
		// (set) Token: 0x06019B3D RID: 105277 RVA: 0x0093B577 File Offset: 0x00939777
		public uint DatabaseId { get; set; }

		// Token: 0x17007FD3 RID: 32723
		// (get) Token: 0x06019B3E RID: 105278 RVA: 0x0093B580 File Offset: 0x00939780
		// (set) Token: 0x06019B3F RID: 105279 RVA: 0x0093B588 File Offset: 0x00939788
		public bool Interest { get; set; }

		// Token: 0x17007FD4 RID: 32724
		// (get) Token: 0x06019B40 RID: 105280 RVA: 0x0093B591 File Offset: 0x00939791
		public override string EventName
		{
			get
			{
				return "sqlserver.new_log_interest_flip";
			}
		}

		// Token: 0x06019B41 RID: 105281 RVA: 0x0093B598 File Offset: 0x00939798
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Interest = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
