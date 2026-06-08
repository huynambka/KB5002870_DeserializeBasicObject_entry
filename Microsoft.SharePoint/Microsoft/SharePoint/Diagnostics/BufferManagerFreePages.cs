using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B45 RID: 11077
	internal sealed class BufferManagerFreePages : SqlExtendedEvent
	{
		// Token: 0x17008733 RID: 34611
		// (get) Token: 0x0601AB3F RID: 109375 RVA: 0x0094C625 File Offset: 0x0094A825
		// (set) Token: 0x0601AB40 RID: 109376 RVA: 0x0094C62D File Offset: 0x0094A82D
		public ulong Count { get; set; }

		// Token: 0x17008734 RID: 34612
		// (get) Token: 0x0601AB41 RID: 109377 RVA: 0x0094C636 File Offset: 0x0094A836
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_free_pages";
			}
		}

		// Token: 0x0601AB42 RID: 109378 RVA: 0x0094C640 File Offset: 0x0094A840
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
