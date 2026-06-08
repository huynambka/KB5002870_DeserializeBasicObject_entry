using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal sealed class AlertObjectHelper : ObjectHelper
{
	public AlertObjectHelper(SPSite site, SqlSession sqlSession, SPDeploymentSettings settings)
		: base(site, sqlSession, settings)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		if (!exportObject.IsDeleted)
		{
			RetrieveDataFromDatabase(exportObject);
		}
		exportObject.Type = typeof(SPAlert);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		return SPStoredProceduresContent.proc_DeplGetAlertData(base.Site.ID, m_lastObjectOrdinal);
	}
}
