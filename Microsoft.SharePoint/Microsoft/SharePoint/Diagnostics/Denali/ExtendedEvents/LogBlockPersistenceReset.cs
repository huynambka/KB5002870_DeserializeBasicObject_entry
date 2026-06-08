using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200299B RID: 10651
	internal sealed class LogBlockPersistenceReset : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EE4 RID: 32484
		// (get) Token: 0x06019936 RID: 104758 RVA: 0x009392E3 File Offset: 0x009374E3
		// (set) Token: 0x06019937 RID: 104759 RVA: 0x009392EB File Offset: 0x009374EB
		public uint DatabaseId { get; set; }

		// Token: 0x17007EE5 RID: 32485
		// (get) Token: 0x06019938 RID: 104760 RVA: 0x009392F4 File Offset: 0x009374F4
		// (set) Token: 0x06019939 RID: 104761 RVA: 0x009392FC File Offset: 0x009374FC
		public ulong LogBlockId { get; set; }

		// Token: 0x17007EE6 RID: 32486
		// (get) Token: 0x0601993A RID: 104762 RVA: 0x00939305 File Offset: 0x00937505
		// (set) Token: 0x0601993B RID: 104763 RVA: 0x0093930D File Offset: 0x0093750D
		public ulong ConsumerId { get; set; }

		// Token: 0x17007EE7 RID: 32487
		// (get) Token: 0x0601993C RID: 104764 RVA: 0x00939316 File Offset: 0x00937516
		public override string EventName
		{
			get
			{
				return "sqlserver.log_block_persistence_reset";
			}
		}

		// Token: 0x0601993D RID: 104765 RVA: 0x00939320 File Offset: 0x00937520
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
