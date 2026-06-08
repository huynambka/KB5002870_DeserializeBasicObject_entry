using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class ContentTypeObjectHelper : ObjectHelper
{
	protected ContentTypeObjectHelper()
	{
	}

	public ContentTypeObjectHelper(SPSite site, SqlSession sqlSession)
		: base(site, sqlSession)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		if (!exportObject.IsDeleted)
		{
			RetrieveDataFromDatabase(exportObject);
		}
		exportObject.Type = typeof(SPContentType);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "exec proc_DeplGetContentTypeData @LastOrdinal ";
		sqlCommand.Parameters.Add(new SqlParameter("@LastOrdinal", SqlDbType.Int));
		sqlCommand.Parameters["@LastOrdinal"].Value = m_lastObjectOrdinal;
		return sqlCommand;
	}
}
