using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200343E RID: 13374
	internal class ChunkedFileRefQuery : ChunkedWhereInQueryBase
	{
		// Token: 0x0601F307 RID: 127751 RVA: 0x00AB96C6 File Offset: 0x00AB78C6
		public ChunkedFileRefQuery(IEnumerable<string> fileRefs)
			: base("FileRef", "Text", fileRefs)
		{
		}

		// Token: 0x0601F308 RID: 127752 RVA: 0x00AB96DC File Offset: 0x00AB78DC
		protected override string FormatValue(object value)
		{
			string text = value.ToString();
			return HttpUtility.HtmlEncode(text);
		}

		// Token: 0x1700A0C3 RID: 41155
		// (get) Token: 0x0601F309 RID: 127753 RVA: 0x00AB96F6 File Offset: 0x00AB78F6
		protected override string OrderBy
		{
			get
			{
				return "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";
			}
		}

		// Token: 0x1700A0C4 RID: 41156
		// (get) Token: 0x0601F30A RID: 127754 RVA: 0x00AB96FD File Offset: 0x00AB78FD
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return SPQuery.SPQueryOpt.FileRef | SPQuery.SPQueryOpt.OptimizeSyncFolders;
			}
		}
	}
}
