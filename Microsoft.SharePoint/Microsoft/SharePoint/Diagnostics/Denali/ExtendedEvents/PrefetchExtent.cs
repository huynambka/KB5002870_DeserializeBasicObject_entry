using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E1 RID: 10721
	internal sealed class PrefetchExtent : SqlDenaliExtendedEvent
	{
		// Token: 0x170080B9 RID: 32953
		// (get) Token: 0x06019D26 RID: 105766 RVA: 0x0093D6FD File Offset: 0x0093B8FD
		// (set) Token: 0x06019D27 RID: 105767 RVA: 0x0093D705 File Offset: 0x0093B905
		public uint DatabaseId { get; set; }

		// Token: 0x170080BA RID: 32954
		// (get) Token: 0x06019D28 RID: 105768 RVA: 0x0093D70E File Offset: 0x0093B90E
		// (set) Token: 0x06019D29 RID: 105769 RVA: 0x0093D716 File Offset: 0x0093B916
		public ushort FileId { get; set; }

		// Token: 0x170080BB RID: 32955
		// (get) Token: 0x06019D2A RID: 105770 RVA: 0x0093D71F File Offset: 0x0093B91F
		// (set) Token: 0x06019D2B RID: 105771 RVA: 0x0093D727 File Offset: 0x0093B927
		public uint ExtentId { get; set; }

		// Token: 0x170080BC RID: 32956
		// (get) Token: 0x06019D2C RID: 105772 RVA: 0x0093D730 File Offset: 0x0093B930
		public override string EventName
		{
			get
			{
				return "sqlserver.prefetch_extent";
			}
		}

		// Token: 0x06019D2D RID: 105773 RVA: 0x0093D738 File Offset: 0x0093B938
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ExtentId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
