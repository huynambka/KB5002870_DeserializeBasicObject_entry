using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Deployment;

internal class SiteObjectHelper : ObjectHelper
{
	public override void RetrieveData(ExportObject exportObject)
	{
		exportObject.Type = typeof(SPSite);
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		throw new NotImplementedException();
	}
}
