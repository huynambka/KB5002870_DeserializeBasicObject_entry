using System;
using System.Collections.Generic;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D59 RID: 3417
	internal interface ICalendarAccessor
	{
		// Token: 0x17002BF6 RID: 11254
		// (get) Token: 0x060092A4 RID: 37540
		Guid Id { get; }

		// Token: 0x17002BF7 RID: 11255
		// (get) Token: 0x060092A5 RID: 37541
		// (set) Token: 0x060092A6 RID: 37542
		string Title { get; set; }

		// Token: 0x17002BF8 RID: 11256
		// (get) Token: 0x060092A7 RID: 37543
		// (set) Token: 0x060092A8 RID: 37544
		string Description { get; set; }

		// Token: 0x17002BF9 RID: 11257
		// (get) Token: 0x060092A9 RID: 37545
		// (set) Token: 0x060092AA RID: 37546
		string Color { get; set; }

		// Token: 0x17002BFA RID: 11258
		// (get) Token: 0x060092AB RID: 37547
		// (set) Token: 0x060092AC RID: 37548
		string AccessorType { get; set; }

		// Token: 0x17002BFB RID: 11259
		// (get) Token: 0x060092AD RID: 37549
		// (set) Token: 0x060092AE RID: 37550
		string LinkUrl { get; set; }

		// Token: 0x17002BFC RID: 11260
		// (get) Token: 0x060092AF RID: 37551
		Dictionary<string, string> Properties { get; }

		// Token: 0x17002BFD RID: 11261
		// (get) Token: 0x060092B0 RID: 37552
		// (set) Token: 0x060092B1 RID: 37553
		bool ShowAlways { get; set; }

		// Token: 0x060092B2 RID: 37554
		string GetFormUrl();

		// Token: 0x060092B3 RID: 37555
		IEnumerable<ISPCalendarItem> Retrieve(string selectedDate, string viewType, Dictionary<string, string> entityInfo);

		// Token: 0x060092B4 RID: 37556
		void AfterLoad();

		// Token: 0x060092B5 RID: 37557
		void BeforeUpdate();
	}
}
