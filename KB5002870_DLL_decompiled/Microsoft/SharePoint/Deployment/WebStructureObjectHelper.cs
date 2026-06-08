using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Deployment;

internal class WebStructureObjectHelper : ObjectHelper
{
	public override void RetrieveData(ExportObject exportObject)
	{
		exportObject.Type = typeof(DeploymentWebStructure);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		throw new NotImplementedException();
	}
}
