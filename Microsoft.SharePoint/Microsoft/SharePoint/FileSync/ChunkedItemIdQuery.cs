using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200343B RID: 13371
	internal class ChunkedItemIdQuery : ChunkedWhereInQueryBase
	{
		// Token: 0x0601F2FA RID: 127738 RVA: 0x00AB95C1 File Offset: 0x00AB77C1
		public ChunkedItemIdQuery(IEnumerable<int> values)
			: base("ID", "Counter", values)
		{
		}

		// Token: 0x1700A0BD RID: 41149
		// (get) Token: 0x0601F2FB RID: 127739 RVA: 0x00AB95D4 File Offset: 0x00AB77D4
		protected override string OrderBy
		{
			get
			{
				return "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
			}
		}

		// Token: 0x1700A0BE RID: 41150
		// (get) Token: 0x0601F2FC RID: 127740 RVA: 0x00AB95DB File Offset: 0x00AB77DB
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return SPQuery.SPQueryOpt.ManyItemIds;
			}
		}
	}
}
