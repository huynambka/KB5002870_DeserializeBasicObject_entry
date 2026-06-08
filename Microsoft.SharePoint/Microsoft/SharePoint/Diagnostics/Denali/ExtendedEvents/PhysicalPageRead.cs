using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D9 RID: 10713
	internal sealed class PhysicalPageRead : SqlDenaliExtendedEvent
	{
		// Token: 0x17008091 RID: 32913
		// (get) Token: 0x06019CCE RID: 105678 RVA: 0x0093D13B File Offset: 0x0093B33B
		// (set) Token: 0x06019CCF RID: 105679 RVA: 0x0093D143 File Offset: 0x0093B343
		public ushort FileId { get; set; }

		// Token: 0x17008092 RID: 32914
		// (get) Token: 0x06019CD0 RID: 105680 RVA: 0x0093D14C File Offset: 0x0093B34C
		// (set) Token: 0x06019CD1 RID: 105681 RVA: 0x0093D154 File Offset: 0x0093B354
		public uint PageId { get; set; }

		// Token: 0x17008093 RID: 32915
		// (get) Token: 0x06019CD2 RID: 105682 RVA: 0x0093D15D File Offset: 0x0093B35D
		public override string EventName
		{
			get
			{
				return "sqlserver.physical_page_read";
			}
		}

		// Token: 0x06019CD3 RID: 105683 RVA: 0x0093D164 File Offset: 0x0093B364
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
