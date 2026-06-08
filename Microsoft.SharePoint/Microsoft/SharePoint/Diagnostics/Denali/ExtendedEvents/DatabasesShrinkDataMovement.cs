using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F5 RID: 10485
	internal sealed class DatabasesShrinkDataMovement : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A2F RID: 31279
		// (get) Token: 0x06018F26 RID: 102182 RVA: 0x0092E5BD File Offset: 0x0092C7BD
		// (set) Token: 0x06018F27 RID: 102183 RVA: 0x0092E5C5 File Offset: 0x0092C7C5
		public ulong Count { get; set; }

		// Token: 0x17007A30 RID: 31280
		// (get) Token: 0x06018F28 RID: 102184 RVA: 0x0092E5CE File Offset: 0x0092C7CE
		// (set) Token: 0x06018F29 RID: 102185 RVA: 0x0092E5D6 File Offset: 0x0092C7D6
		public long Increment { get; set; }

		// Token: 0x17007A31 RID: 31281
		// (get) Token: 0x06018F2A RID: 102186 RVA: 0x0092E5DF File Offset: 0x0092C7DF
		// (set) Token: 0x06018F2B RID: 102187 RVA: 0x0092E5E7 File Offset: 0x0092C7E7
		public uint DatabaseId { get; set; }

		// Token: 0x17007A32 RID: 31282
		// (get) Token: 0x06018F2C RID: 102188 RVA: 0x0092E5F0 File Offset: 0x0092C7F0
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_shrink_data_movement";
			}
		}

		// Token: 0x06018F2D RID: 102189 RVA: 0x0092E5F8 File Offset: 0x0092C7F8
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
