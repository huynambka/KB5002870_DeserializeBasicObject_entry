using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B49 RID: 11081
	internal sealed class BufferManagerTotalPages : SqlExtendedEvent
	{
		// Token: 0x1700873B RID: 34619
		// (get) Token: 0x0601AB53 RID: 109395 RVA: 0x0094C745 File Offset: 0x0094A945
		// (set) Token: 0x0601AB54 RID: 109396 RVA: 0x0094C74D File Offset: 0x0094A94D
		public ulong Count { get; set; }

		// Token: 0x1700873C RID: 34620
		// (get) Token: 0x0601AB55 RID: 109397 RVA: 0x0094C756 File Offset: 0x0094A956
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_total_pages";
			}
		}

		// Token: 0x0601AB56 RID: 109398 RVA: 0x0094C760 File Offset: 0x0094A960
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
