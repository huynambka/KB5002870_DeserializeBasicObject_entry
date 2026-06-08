using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200287C RID: 10364
	internal sealed class BadMemoryFixed : SqlDenaliExtendedEvent
	{
		// Token: 0x170077A9 RID: 30633
		// (get) Token: 0x060189A1 RID: 100769 RVA: 0x00928899 File Offset: 0x00926A99
		// (set) Token: 0x060189A2 RID: 100770 RVA: 0x009288A1 File Offset: 0x00926AA1
		public ulong DatabaseId { get; set; }

		// Token: 0x170077AA RID: 30634
		// (get) Token: 0x060189A3 RID: 100771 RVA: 0x009288AA File Offset: 0x00926AAA
		// (set) Token: 0x060189A4 RID: 100772 RVA: 0x009288B2 File Offset: 0x00926AB2
		public string PageAddress { get; set; }

		// Token: 0x170077AB RID: 30635
		// (get) Token: 0x060189A5 RID: 100773 RVA: 0x009288BB File Offset: 0x00926ABB
		// (set) Token: 0x060189A6 RID: 100774 RVA: 0x009288C3 File Offset: 0x00926AC3
		public ushort FileId { get; set; }

		// Token: 0x170077AC RID: 30636
		// (get) Token: 0x060189A7 RID: 100775 RVA: 0x009288CC File Offset: 0x00926ACC
		// (set) Token: 0x060189A8 RID: 100776 RVA: 0x009288D4 File Offset: 0x00926AD4
		public uint PageId { get; set; }

		// Token: 0x170077AD RID: 30637
		// (get) Token: 0x060189A9 RID: 100777 RVA: 0x009288DD File Offset: 0x00926ADD
		// (set) Token: 0x060189AA RID: 100778 RVA: 0x009288E5 File Offset: 0x00926AE5
		public bool DirtyPage { get; set; }

		// Token: 0x170077AE RID: 30638
		// (get) Token: 0x060189AB RID: 100779 RVA: 0x009288EE File Offset: 0x00926AEE
		// (set) Token: 0x060189AC RID: 100780 RVA: 0x009288F6 File Offset: 0x00926AF6
		public string DatabaseName { get; set; }

		// Token: 0x170077AF RID: 30639
		// (get) Token: 0x060189AD RID: 100781 RVA: 0x009288FF File Offset: 0x00926AFF
		// (set) Token: 0x060189AE RID: 100782 RVA: 0x00928907 File Offset: 0x00926B07
		public string FilePath { get; set; }

		// Token: 0x170077B0 RID: 30640
		// (get) Token: 0x060189AF RID: 100783 RVA: 0x00928910 File Offset: 0x00926B10
		public override string EventName
		{
			get
			{
				return "sqlserver.bad_memory_fixed";
			}
		}

		// Token: 0x060189B0 RID: 100784 RVA: 0x00928918 File Offset: 0x00926B18
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PageAddress = value;
				return;
			case 2:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DirtyPage = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DatabaseName = value;
				return;
			case 6:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
