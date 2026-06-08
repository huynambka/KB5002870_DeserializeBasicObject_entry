using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002874 RID: 10356
	internal sealed class Attention : SqlDenaliExtendedEvent
	{
		// Token: 0x17007777 RID: 30583
		// (get) Token: 0x06018935 RID: 100661 RVA: 0x00928167 File Offset: 0x00926367
		// (set) Token: 0x06018936 RID: 100662 RVA: 0x0092816F File Offset: 0x0092636F
		public ulong Duration { get; set; }

		// Token: 0x17007778 RID: 30584
		// (get) Token: 0x06018937 RID: 100663 RVA: 0x00928178 File Offset: 0x00926378
		// (set) Token: 0x06018938 RID: 100664 RVA: 0x00928180 File Offset: 0x00926380
		public int RequestId { get; set; }

		// Token: 0x17007779 RID: 30585
		// (get) Token: 0x06018939 RID: 100665 RVA: 0x00928189 File Offset: 0x00926389
		public override string EventName
		{
			get
			{
				return "sqlserver.attention";
			}
		}

		// Token: 0x0601893A RID: 100666 RVA: 0x00928190 File Offset: 0x00926390
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RequestId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
