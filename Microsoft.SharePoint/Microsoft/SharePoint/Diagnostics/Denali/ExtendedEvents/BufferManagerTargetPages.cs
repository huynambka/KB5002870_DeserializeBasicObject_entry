using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028AF RID: 10415
	internal sealed class BufferManagerTargetPages : SqlDenaliExtendedEvent
	{
		// Token: 0x17007900 RID: 30976
		// (get) Token: 0x06018C82 RID: 101506 RVA: 0x0092B979 File Offset: 0x00929B79
		// (set) Token: 0x06018C83 RID: 101507 RVA: 0x0092B981 File Offset: 0x00929B81
		public ulong Count { get; set; }

		// Token: 0x17007901 RID: 30977
		// (get) Token: 0x06018C84 RID: 101508 RVA: 0x0092B98A File Offset: 0x00929B8A
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_target_pages";
			}
		}

		// Token: 0x06018C85 RID: 101509 RVA: 0x0092B994 File Offset: 0x00929B94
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
