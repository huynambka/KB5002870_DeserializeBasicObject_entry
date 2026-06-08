using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B47 RID: 11079
	internal sealed class BufferManagerStolenPages : SqlExtendedEvent
	{
		// Token: 0x17008737 RID: 34615
		// (get) Token: 0x0601AB49 RID: 109385 RVA: 0x0094C6B5 File Offset: 0x0094A8B5
		// (set) Token: 0x0601AB4A RID: 109386 RVA: 0x0094C6BD File Offset: 0x0094A8BD
		public ulong Count { get; set; }

		// Token: 0x17008738 RID: 34616
		// (get) Token: 0x0601AB4B RID: 109387 RVA: 0x0094C6C6 File Offset: 0x0094A8C6
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_stolen_pages";
			}
		}

		// Token: 0x0601AB4C RID: 109388 RVA: 0x0094C6D0 File Offset: 0x0094A8D0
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
