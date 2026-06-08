using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200343A RID: 13370
	internal class ChunkedAllItemsQuery : SingleChunkQueryBase
	{
		// Token: 0x0601F2F7 RID: 127735 RVA: 0x00AB959A File Offset: 0x00AB779A
		public ChunkedAllItemsQuery(bool parsableFilesOnly)
		{
			this.m_parsableFilesOnly = parsableFilesOnly;
		}

		// Token: 0x1700A0BB RID: 41147
		// (get) Token: 0x0601F2F8 RID: 127736 RVA: 0x00AB95A9 File Offset: 0x00AB77A9
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return SPQuery.SPQueryOpt.None;
			}
		}

		// Token: 0x1700A0BC RID: 41148
		// (get) Token: 0x0601F2F9 RID: 127737 RVA: 0x00AB95AC File Offset: 0x00AB77AC
		public override string Query
		{
			get
			{
				if (!this.m_parsableFilesOnly)
				{
					return "<OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
				}
				return "<Where><Eq><FieldRef Name='_Parsable'/><Value Type='Lookup'>4</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' Ascending='TRUE' /></OrderBy>";
			}
		}

		// Token: 0x04019A8E RID: 105102
		private bool m_parsableFilesOnly;
	}
}
