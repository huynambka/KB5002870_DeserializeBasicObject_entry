using System;
using System.Text;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003438 RID: 13368
	internal class ChunkedFolderItemsQuery : SingleChunkQueryBase
	{
		// Token: 0x0601F2EA RID: 127722 RVA: 0x00AB9372 File Offset: 0x00AB7572
		public ChunkedFolderItemsQuery(SPFolder folder, bool foldersOnly)
		{
			this.m_folder = folder;
			this.m_foldersOnly = foldersOnly;
		}

		// Token: 0x1700A0B4 RID: 41140
		// (get) Token: 0x0601F2EB RID: 127723 RVA: 0x00AB9388 File Offset: 0x00AB7588
		public override string Query
		{
			get
			{
				if (this.m_camlQuery == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (this.m_foldersOnly)
					{
						stringBuilder.Append("<Where><Eq><FieldRef Name='FSObjType' /><Value Type='Integer'>1</Value></Eq></Where>");
					}
					stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='FileDirRef' Ascending='TRUE' /><FieldRef Name='FileLeafRef' Ascending='TRUE' /></OrderBy>");
					this.m_camlQuery = stringBuilder.ToString();
				}
				return this.m_camlQuery;
			}
		}

		// Token: 0x1700A0B5 RID: 41141
		// (get) Token: 0x0601F2EC RID: 127724 RVA: 0x00AB93D5 File Offset: 0x00AB75D5
		public override SPQuery.SPQueryOpt QueryOpt
		{
			get
			{
				return SPQuery.SPQueryOpt.FileRef;
			}
		}

		// Token: 0x1700A0B6 RID: 41142
		// (get) Token: 0x0601F2ED RID: 127725 RVA: 0x00AB93DC File Offset: 0x00AB75DC
		public override SPFolder Folder
		{
			get
			{
				return this.m_folder;
			}
		}

		// Token: 0x04019A87 RID: 105095
		private bool m_foldersOnly;

		// Token: 0x04019A88 RID: 105096
		private SPFolder m_folder;

		// Token: 0x04019A89 RID: 105097
		private string m_camlQuery;
	}
}
