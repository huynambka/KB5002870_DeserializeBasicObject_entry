using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200338E RID: 13198
	internal interface ISyncView
	{
		// Token: 0x17009FD8 RID: 40920
		// (get) Token: 0x0601EEC2 RID: 126658
		string Name { get; }

		// Token: 0x17009FD9 RID: 40921
		// (get) Token: 0x0601EEC3 RID: 126659
		ISyncView SummaryView { get; }

		// Token: 0x17009FDA RID: 40922
		// (get) Token: 0x0601EEC4 RID: 126660
		IEnumerable<string> FieldRefs { get; }

		// Token: 0x17009FDB RID: 40923
		// (get) Token: 0x0601EEC5 RID: 126661
		IEnumerable<SyncRecordField> ViewFields { get; }

		// Token: 0x17009FDC RID: 40924
		// (get) Token: 0x0601EEC6 RID: 126662
		string ViewFieldsXml { get; }

		// Token: 0x0601EEC7 RID: 126663
		bool HasField(ViewFieldInfo fieldInfo);
	}
}
