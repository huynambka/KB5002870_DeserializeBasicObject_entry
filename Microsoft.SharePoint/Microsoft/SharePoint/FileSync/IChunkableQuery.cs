using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003434 RID: 13364
	internal interface IChunkableQuery
	{
		// Token: 0x1700A0A4 RID: 41124
		// (get) Token: 0x0601F2D1 RID: 127697
		IEnumerable<string> ChunkedQuery { get; }

		// Token: 0x1700A0A5 RID: 41125
		// (get) Token: 0x0601F2D2 RID: 127698
		string Query { get; }

		// Token: 0x1700A0A6 RID: 41126
		// (get) Token: 0x0601F2D3 RID: 127699
		SPQuery.SPQueryOpt QueryOpt { get; }

		// Token: 0x1700A0A7 RID: 41127
		// (get) Token: 0x0601F2D4 RID: 127700
		SPFolder Folder { get; }
	}
}
