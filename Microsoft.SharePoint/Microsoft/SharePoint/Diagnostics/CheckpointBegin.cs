using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B5C RID: 11100
	internal sealed class CheckpointBegin : SqlExtendedEvent
	{
		// Token: 0x170087A3 RID: 34723
		// (get) Token: 0x0601AC36 RID: 109622 RVA: 0x0094D68D File Offset: 0x0094B88D
		// (set) Token: 0x0601AC37 RID: 109623 RVA: 0x0094D695 File Offset: 0x0094B895
		public ushort DatabaseId { get; set; }

		// Token: 0x170087A4 RID: 34724
		// (get) Token: 0x0601AC38 RID: 109624 RVA: 0x0094D69E File Offset: 0x0094B89E
		public override string EventName
		{
			get
			{
				return "sqlserver.checkpoint_begin";
			}
		}

		// Token: 0x0601AC39 RID: 109625 RVA: 0x0094D6A8 File Offset: 0x0094B8A8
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
