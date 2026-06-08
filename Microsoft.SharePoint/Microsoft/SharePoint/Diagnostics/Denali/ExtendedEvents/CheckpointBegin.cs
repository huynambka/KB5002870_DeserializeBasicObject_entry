using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028BC RID: 10428
	internal sealed class CheckpointBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x1700794D RID: 31053
		// (get) Token: 0x06018D29 RID: 101673 RVA: 0x0092C499 File Offset: 0x0092A699
		// (set) Token: 0x06018D2A RID: 101674 RVA: 0x0092C4A1 File Offset: 0x0092A6A1
		public uint DatabaseId { get; set; }

		// Token: 0x1700794E RID: 31054
		// (get) Token: 0x06018D2B RID: 101675 RVA: 0x0092C4AA File Offset: 0x0092A6AA
		public override string EventName
		{
			get
			{
				return "sqlserver.checkpoint_begin";
			}
		}

		// Token: 0x06018D2C RID: 101676 RVA: 0x0092C4B4 File Offset: 0x0092A6B4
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
