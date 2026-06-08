using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B7E RID: 11134
	internal sealed class DatabasesShrinkDataMovement : SqlExtendedEvent
	{
		// Token: 0x17008809 RID: 34825
		// (get) Token: 0x0601AD24 RID: 109860 RVA: 0x0094E5B5 File Offset: 0x0094C7B5
		// (set) Token: 0x0601AD25 RID: 109861 RVA: 0x0094E5BD File Offset: 0x0094C7BD
		public ulong Count { get; set; }

		// Token: 0x1700880A RID: 34826
		// (get) Token: 0x0601AD26 RID: 109862 RVA: 0x0094E5C6 File Offset: 0x0094C7C6
		// (set) Token: 0x0601AD27 RID: 109863 RVA: 0x0094E5CE File Offset: 0x0094C7CE
		public long Increment { get; set; }

		// Token: 0x1700880B RID: 34827
		// (get) Token: 0x0601AD28 RID: 109864 RVA: 0x0094E5D7 File Offset: 0x0094C7D7
		// (set) Token: 0x0601AD29 RID: 109865 RVA: 0x0094E5DF File Offset: 0x0094C7DF
		public ushort DatabaseId { get; set; }

		// Token: 0x1700880C RID: 34828
		// (get) Token: 0x0601AD2A RID: 109866 RVA: 0x0094E5E8 File Offset: 0x0094C7E8
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_shrink_data_movement";
			}
		}

		// Token: 0x0601AD2B RID: 109867 RVA: 0x0094E5F0 File Offset: 0x0094C7F0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
