using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200343C RID: 13372
	internal class ChunkedFileDirRefQuery : ChunkedWhereInQueryBase
	{
		// Token: 0x0601F2FD RID: 127741 RVA: 0x00AB95E0 File Offset: 0x00AB77E0
		public ChunkedFileDirRefQuery(string fileDirRef)
			: this(new string[] { fileDirRef })
		{
		}

		// Token: 0x0601F2FE RID: 127742 RVA: 0x00AB95FF File Offset: 0x00AB77FF
		public ChunkedFileDirRefQuery(IEnumerable<string> fileDirRefs)
			: base("FileDirRef", "Text", fileDirRefs)
		{
		}

		// Token: 0x0601F2FF RID: 127743 RVA: 0x00AB9614 File Offset: 0x00AB7814
		protected override string FormatValue(object value)
		{
			string text = ((string)value).TrimStart(new char[] { '/' });
			return HttpUtility.HtmlEncode(text);
		}

		// Token: 0x1700A0BF RID: 41151
		// (get) Token: 0x0601F300 RID: 127744 RVA: 0x00AB9640 File Offset: 0x00AB7840
		protected override string OrderBy
		{
			get
			{
				return "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";
			}
		}

		// Token: 0x1700A0C0 RID: 41152
		// (get) Token: 0x0601F301 RID: 127745 RVA: 0x00AB9647 File Offset: 0x00AB7847
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return SPQuery.SPQueryOpt.FileRef;
			}
		}
	}
}
