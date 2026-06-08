using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB4 RID: 11188
	internal sealed class PageSplit : SqlExtendedEvent
	{
		// Token: 0x170089A9 RID: 35241
		// (get) Token: 0x0601B09A RID: 110746 RVA: 0x0095221D File Offset: 0x0095041D
		// (set) Token: 0x0601B09B RID: 110747 RVA: 0x00952225 File Offset: 0x00950425
		public ushort FileId { get; set; }

		// Token: 0x170089AA RID: 35242
		// (get) Token: 0x0601B09C RID: 110748 RVA: 0x0095222E File Offset: 0x0095042E
		// (set) Token: 0x0601B09D RID: 110749 RVA: 0x00952236 File Offset: 0x00950436
		public uint PageId { get; set; }

		// Token: 0x170089AB RID: 35243
		// (get) Token: 0x0601B09E RID: 110750 RVA: 0x0095223F File Offset: 0x0095043F
		public override string EventName
		{
			get
			{
				return "sqlserver.page_split";
			}
		}

		// Token: 0x0601B09F RID: 110751 RVA: 0x00952248 File Offset: 0x00950448
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
