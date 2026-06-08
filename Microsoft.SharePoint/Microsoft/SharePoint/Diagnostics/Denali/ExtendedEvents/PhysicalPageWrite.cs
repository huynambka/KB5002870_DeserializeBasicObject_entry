using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029DA RID: 10714
	internal sealed class PhysicalPageWrite : SqlDenaliExtendedEvent
	{
		// Token: 0x17008094 RID: 32916
		// (get) Token: 0x06019CD5 RID: 105685 RVA: 0x0093D1AD File Offset: 0x0093B3AD
		// (set) Token: 0x06019CD6 RID: 105686 RVA: 0x0093D1B5 File Offset: 0x0093B3B5
		public ushort FileId { get; set; }

		// Token: 0x17008095 RID: 32917
		// (get) Token: 0x06019CD7 RID: 105687 RVA: 0x0093D1BE File Offset: 0x0093B3BE
		// (set) Token: 0x06019CD8 RID: 105688 RVA: 0x0093D1C6 File Offset: 0x0093B3C6
		public uint PageId { get; set; }

		// Token: 0x17008096 RID: 32918
		// (get) Token: 0x06019CD9 RID: 105689 RVA: 0x0093D1CF File Offset: 0x0093B3CF
		public override string EventName
		{
			get
			{
				return "sqlserver.physical_page_write";
			}
		}

		// Token: 0x06019CDA RID: 105690 RVA: 0x0093D1D8 File Offset: 0x0093B3D8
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
