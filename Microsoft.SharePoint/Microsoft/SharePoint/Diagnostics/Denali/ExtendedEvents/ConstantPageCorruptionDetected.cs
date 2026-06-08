using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C6 RID: 10438
	internal sealed class ConstantPageCorruptionDetected : SqlDenaliExtendedEvent
	{
		// Token: 0x1700798F RID: 31119
		// (get) Token: 0x06018DB7 RID: 101815 RVA: 0x0092CE5A File Offset: 0x0092B05A
		// (set) Token: 0x06018DB8 RID: 101816 RVA: 0x0092CE62 File Offset: 0x0092B062
		public uint DatabaseId { get; set; }

		// Token: 0x17007990 RID: 31120
		// (get) Token: 0x06018DB9 RID: 101817 RVA: 0x0092CE6B File Offset: 0x0092B06B
		// (set) Token: 0x06018DBA RID: 101818 RVA: 0x0092CE73 File Offset: 0x0092B073
		public ushort FileId { get; set; }

		// Token: 0x17007991 RID: 31121
		// (get) Token: 0x06018DBB RID: 101819 RVA: 0x0092CE7C File Offset: 0x0092B07C
		// (set) Token: 0x06018DBC RID: 101820 RVA: 0x0092CE84 File Offset: 0x0092B084
		public uint PageId { get; set; }

		// Token: 0x17007992 RID: 31122
		// (get) Token: 0x06018DBD RID: 101821 RVA: 0x0092CE8D File Offset: 0x0092B08D
		// (set) Token: 0x06018DBE RID: 101822 RVA: 0x0092CE95 File Offset: 0x0092B095
		public string FilePath { get; set; }

		// Token: 0x17007993 RID: 31123
		// (get) Token: 0x06018DBF RID: 101823 RVA: 0x0092CE9E File Offset: 0x0092B09E
		public override string EventName
		{
			get
			{
				return "sqlserver.constant_page_corruption_detected";
			}
		}

		// Token: 0x06018DC0 RID: 101824 RVA: 0x0092CEA8 File Offset: 0x0092B0A8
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
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
