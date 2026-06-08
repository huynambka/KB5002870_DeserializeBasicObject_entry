using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class FieldTemplateObjectHelper : ObjectHelper
{
	protected FieldTemplateObjectHelper()
	{
	}

	public FieldTemplateObjectHelper(SPSite site, SqlSession sqlSession)
		: base(site, sqlSession)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		exportObject.Type = typeof(DeploymentFieldTemplate);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		return null;
	}
}
