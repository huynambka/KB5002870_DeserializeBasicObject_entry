using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F2 RID: 10482
	internal sealed class DatabasesLogGrowth : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A26 RID: 31270
		// (get) Token: 0x06018F11 RID: 102161 RVA: 0x0092E461 File Offset: 0x0092C661
		// (set) Token: 0x06018F12 RID: 102162 RVA: 0x0092E469 File Offset: 0x0092C669
		public ulong Count { get; set; }

		// Token: 0x17007A27 RID: 31271
		// (get) Token: 0x06018F13 RID: 102163 RVA: 0x0092E472 File Offset: 0x0092C672
		// (set) Token: 0x06018F14 RID: 102164 RVA: 0x0092E47A File Offset: 0x0092C67A
		public uint DatabaseId { get; set; }

		// Token: 0x17007A28 RID: 31272
		// (get) Token: 0x06018F15 RID: 102165 RVA: 0x0092E483 File Offset: 0x0092C683
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_growth";
			}
		}

		// Token: 0x06018F16 RID: 102166 RVA: 0x0092E48C File Offset: 0x0092C68C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
