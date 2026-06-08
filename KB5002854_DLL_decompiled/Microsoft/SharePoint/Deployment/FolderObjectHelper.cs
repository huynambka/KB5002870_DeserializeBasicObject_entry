using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class FolderObjectHelper : ObjectHelper
{
	public FolderObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		: base(site, sqlSession, settings)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		if (!exportObject.IsDeleted)
		{
			RetrieveDataFromDatabase(exportObject);
		}
		exportObject.Type = typeof(SPFolder);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "exec proc_DeplGetFolderData @SiteId, @LastOrdinal, @VersionSetting";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@SiteId"].Value = base.Site.ID;
		sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
		sqlCommand.Parameters["@LastOrdinal"].Value = m_lastObjectOrdinal;
		sqlCommand.Parameters.Add(new SqlParameter("@VersionSetting", SqlDbType.Int));
		sqlCommand.Parameters["@VersionSetting"].Value = (int)((SPExportSettings)base.Settings).IncludeVersions;
		return sqlCommand;
	}
}
