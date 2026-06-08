using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200290A RID: 10506
	internal sealed class FailedHresultMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AB0 RID: 31408
		// (get) Token: 0x0601903D RID: 102461 RVA: 0x0092F849 File Offset: 0x0092DA49
		// (set) Token: 0x0601903E RID: 102462 RVA: 0x0092F851 File Offset: 0x0092DA51
		public int Hresult { get; set; }

		// Token: 0x17007AB1 RID: 31409
		// (get) Token: 0x0601903F RID: 102463 RVA: 0x0092F85A File Offset: 0x0092DA5A
		// (set) Token: 0x06019040 RID: 102464 RVA: 0x0092F862 File Offset: 0x0092DA62
		public string Description { get; set; }

		// Token: 0x17007AB2 RID: 31410
		// (get) Token: 0x06019041 RID: 102465 RVA: 0x0092F86B File Offset: 0x0092DA6B
		public override string EventName
		{
			get
			{
				return "sqlserver.failed_hresult_msg";
			}
		}

		// Token: 0x06019042 RID: 102466 RVA: 0x0092F874 File Offset: 0x0092DA74
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Description = value;
				return;
			default:
				return;
			}
		}
	}
}
