using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A36 RID: 10806
	internal sealed class RedoTargetSet : SqlDenaliExtendedEvent
	{
		// Token: 0x1700823F RID: 33343
		// (get) Token: 0x0601A087 RID: 106631 RVA: 0x00940F07 File Offset: 0x0093F107
		// (set) Token: 0x0601A088 RID: 106632 RVA: 0x00940F0F File Offset: 0x0093F10F
		public ulong LogBlockId { get; set; }

		// Token: 0x17008240 RID: 33344
		// (get) Token: 0x0601A089 RID: 106633 RVA: 0x00940F18 File Offset: 0x0093F118
		// (set) Token: 0x0601A08A RID: 106634 RVA: 0x00940F20 File Offset: 0x0093F120
		public uint DatabaseId { get; set; }

		// Token: 0x17008241 RID: 33345
		// (get) Token: 0x0601A08B RID: 106635 RVA: 0x00940F29 File Offset: 0x0093F129
		public override string EventName
		{
			get
			{
				return "sqlserver.redo_target_set";
			}
		}

		// Token: 0x0601A08C RID: 106636 RVA: 0x00940F30 File Offset: 0x0093F130
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
