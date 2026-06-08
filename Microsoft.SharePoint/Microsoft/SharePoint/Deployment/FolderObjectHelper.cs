using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001789 RID: 6025
	internal sealed class FolderObjectHelper : ObjectHelper
	{
		// Token: 0x0600F9F2 RID: 63986 RVA: 0x006201C4 File Offset: 0x0061E3C4
		public FolderObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
			: base(site, sqlSession, settings)
		{
		}

		// Token: 0x0600F9F3 RID: 63987 RVA: 0x006201CF File Offset: 0x0061E3CF
		public override void RetrieveData(ExportObject exportObject)
		{
			if (!exportObject.IsDeleted)
			{
				this.RetrieveDataFromDatabase(exportObject);
			}
			exportObject.Type = typeof(SPFolder);
		}

		// Token: 0x0600F9F4 RID: 63988 RVA: 0x006201F4 File Offset: 0x0061E3F4
		protected override SqlCommand GetNextBatchQuery()
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = "exec proc_DeplGetFolderData @SiteId, @LastOrdinal, @VersionSetting";
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
			sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
			sqlCommand.Parameters["@LastOrdinal"].Value = this.m_lastObjectOrdinal;
			sqlCommand.Parameters.Add(new SqlParameter("@VersionSetting", SqlDbType.Int));
			sqlCommand.Parameters["@VersionSetting"].Value = (int)((SPExportSettings)base.Settings).IncludeVersions;
			return sqlCommand;
		}
	}
}
