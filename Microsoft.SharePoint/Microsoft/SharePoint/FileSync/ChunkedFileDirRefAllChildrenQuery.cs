using System;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200343D RID: 13373
	internal class ChunkedFileDirRefAllChildrenQuery : ChunkedWhereBeginsWithQueryBase
	{
		// Token: 0x0601F302 RID: 127746 RVA: 0x00AB964E File Offset: 0x00AB784E
		public ChunkedFileDirRefAllChildrenQuery(string fileDirRef)
			: base("FileDirRef", "Text", fileDirRef)
		{
		}

		// Token: 0x0601F303 RID: 127747 RVA: 0x00AB9664 File Offset: 0x00AB7864
		protected override string FormatValue(string value)
		{
			string text = value.TrimStart(new char[] { '/' });
			return HttpUtility.HtmlEncode(text);
		}

		// Token: 0x1700A0C1 RID: 41153
		// (get) Token: 0x0601F304 RID: 127748 RVA: 0x00AB968B File Offset: 0x00AB788B
		protected override string OrderBy
		{
			get
			{
				return "<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>";
			}
		}

		// Token: 0x1700A0C2 RID: 41154
		// (get) Token: 0x0601F305 RID: 127749 RVA: 0x00AB9692 File Offset: 0x00AB7892
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				if (!SPKillSwitch.IsActivated(ChunkedFileDirRefAllChildrenQuery.s_guidSkySyncIgnoreCollation, "3/13/2017", "SNAP_SkySyncIgnoreCollation"))
				{
					return SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.FileRef;
				}
				return SPQuery.SPQueryOpt.FileRef;
			}
		}

		// Token: 0x04019A8F RID: 105103
		private static readonly Guid s_guidSkySyncIgnoreCollation = new Guid("ba16312c-2c8c-41d1-a2dd-f07ef603afa4");
	}
}
