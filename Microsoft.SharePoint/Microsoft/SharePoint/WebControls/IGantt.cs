using System;
using System.Data;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C8 RID: 9160
	internal interface IGantt
	{
		// Token: 0x17006BDE RID: 27614
		// (get) Token: 0x0601682A RID: 92202
		// (set) Token: 0x0601682B RID: 92203
		DataTable DataSource { get; set; }

		// Token: 0x17006BDF RID: 27615
		// (get) Token: 0x0601682C RID: 92204
		SPList DataSourceList { get; }

		// Token: 0x17006BE0 RID: 27616
		// (set) Token: 0x0601682D RID: 92205
		SPListItemCollection DataSourceItemCollection { set; }

		// Token: 0x17006BE1 RID: 27617
		// (get) Token: 0x0601682E RID: 92206
		bool RequiresData { get; }
	}
}
