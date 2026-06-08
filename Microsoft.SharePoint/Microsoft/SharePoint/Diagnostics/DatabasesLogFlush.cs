using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B79 RID: 11129
	internal sealed class DatabasesLogFlush : SqlExtendedEvent
	{
		// Token: 0x170087FA RID: 34810
		// (get) Token: 0x0601AD01 RID: 109825 RVA: 0x0094E371 File Offset: 0x0094C571
		// (set) Token: 0x0601AD02 RID: 109826 RVA: 0x0094E379 File Offset: 0x0094C579
		public ulong Count { get; set; }

		// Token: 0x170087FB RID: 34811
		// (get) Token: 0x0601AD03 RID: 109827 RVA: 0x0094E382 File Offset: 0x0094C582
		// (set) Token: 0x0601AD04 RID: 109828 RVA: 0x0094E38A File Offset: 0x0094C58A
		public ushort DatabaseId { get; set; }

		// Token: 0x170087FC RID: 34812
		// (get) Token: 0x0601AD05 RID: 109829 RVA: 0x0094E393 File Offset: 0x0094C593
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_flush";
			}
		}

		// Token: 0x0601AD06 RID: 109830 RVA: 0x0094E39C File Offset: 0x0094C59C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
