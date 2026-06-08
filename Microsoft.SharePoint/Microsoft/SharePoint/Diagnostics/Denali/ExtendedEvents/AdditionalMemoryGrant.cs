using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200286D RID: 10349
	internal sealed class AdditionalMemoryGrant : SqlDenaliExtendedEvent
	{
		// Token: 0x17007747 RID: 30535
		// (get) Token: 0x060188CE RID: 100558 RVA: 0x00927A83 File Offset: 0x00925C83
		// (set) Token: 0x060188CF RID: 100559 RVA: 0x00927A8B File Offset: 0x00925C8B
		public long RequestedMemoryKb { get; set; }

		// Token: 0x17007748 RID: 30536
		// (get) Token: 0x060188D0 RID: 100560 RVA: 0x00927A94 File Offset: 0x00925C94
		// (set) Token: 0x060188D1 RID: 100561 RVA: 0x00927A9C File Offset: 0x00925C9C
		public long GrantedMemoryKb { get; set; }

		// Token: 0x17007749 RID: 30537
		// (get) Token: 0x060188D2 RID: 100562 RVA: 0x00927AA5 File Offset: 0x00925CA5
		// (set) Token: 0x060188D3 RID: 100563 RVA: 0x00927AAD File Offset: 0x00925CAD
		public uint ResourcePoolId { get; set; }

		// Token: 0x1700774A RID: 30538
		// (get) Token: 0x060188D4 RID: 100564 RVA: 0x00927AB6 File Offset: 0x00925CB6
		public override string EventName
		{
			get
			{
				return "sqlserver.additional_memory_grant";
			}
		}

		// Token: 0x060188D5 RID: 100565 RVA: 0x00927AC0 File Offset: 0x00925CC0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.RequestedMemoryKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.GrantedMemoryKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ResourcePoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
