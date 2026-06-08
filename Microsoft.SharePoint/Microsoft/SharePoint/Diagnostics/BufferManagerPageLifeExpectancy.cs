using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B46 RID: 11078
	internal sealed class BufferManagerPageLifeExpectancy : SqlExtendedEvent
	{
		// Token: 0x17008735 RID: 34613
		// (get) Token: 0x0601AB44 RID: 109380 RVA: 0x0094C66D File Offset: 0x0094A86D
		// (set) Token: 0x0601AB45 RID: 109381 RVA: 0x0094C675 File Offset: 0x0094A875
		public ulong Count { get; set; }

		// Token: 0x17008736 RID: 34614
		// (get) Token: 0x0601AB46 RID: 109382 RVA: 0x0094C67E File Offset: 0x0094A87E
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_page_life_expectancy";
			}
		}

		// Token: 0x0601AB47 RID: 109383 RVA: 0x0094C688 File Offset: 0x0094A888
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
