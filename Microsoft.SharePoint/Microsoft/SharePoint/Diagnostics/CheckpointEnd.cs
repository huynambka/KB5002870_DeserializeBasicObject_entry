using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B5D RID: 11101
	internal sealed class CheckpointEnd : SqlExtendedEvent
	{
		// Token: 0x170087A5 RID: 34725
		// (get) Token: 0x0601AC3B RID: 109627 RVA: 0x0094D6D5 File Offset: 0x0094B8D5
		// (set) Token: 0x0601AC3C RID: 109628 RVA: 0x0094D6DD File Offset: 0x0094B8DD
		public ushort DatabaseId { get; set; }

		// Token: 0x170087A6 RID: 34726
		// (get) Token: 0x0601AC3D RID: 109629 RVA: 0x0094D6E6 File Offset: 0x0094B8E6
		public override string EventName
		{
			get
			{
				return "sqlserver.checkpoint_end";
			}
		}

		// Token: 0x0601AC3E RID: 109630 RVA: 0x0094D6F0 File Offset: 0x0094B8F0
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
	}
}
