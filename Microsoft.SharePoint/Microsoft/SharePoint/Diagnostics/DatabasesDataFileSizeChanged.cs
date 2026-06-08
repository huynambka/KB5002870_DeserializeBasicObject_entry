using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B73 RID: 11123
	internal sealed class DatabasesDataFileSizeChanged : SqlExtendedEvent
	{
		// Token: 0x170087E6 RID: 34790
		// (get) Token: 0x0601ACD3 RID: 109779 RVA: 0x0094E073 File Offset: 0x0094C273
		// (set) Token: 0x0601ACD4 RID: 109780 RVA: 0x0094E07B File Offset: 0x0094C27B
		public ulong Count { get; set; }

		// Token: 0x170087E7 RID: 34791
		// (get) Token: 0x0601ACD5 RID: 109781 RVA: 0x0094E084 File Offset: 0x0094C284
		// (set) Token: 0x0601ACD6 RID: 109782 RVA: 0x0094E08C File Offset: 0x0094C28C
		public ushort DatabaseId { get; set; }

		// Token: 0x170087E8 RID: 34792
		// (get) Token: 0x0601ACD7 RID: 109783 RVA: 0x0094E095 File Offset: 0x0094C295
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_data_file_size_changed";
			}
		}

		// Token: 0x0601ACD8 RID: 109784 RVA: 0x0094E09C File Offset: 0x0094C29C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
