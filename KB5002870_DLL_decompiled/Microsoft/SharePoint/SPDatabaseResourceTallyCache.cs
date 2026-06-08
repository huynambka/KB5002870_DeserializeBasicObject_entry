using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPDatabaseResourceTallyCache
{
	internal static string GetIdentityFromConnectionString(SafeSqlConnectionStringBuilder connectionStringBuilder)
	{
		string result = null;
		if (HttpContext.Current != null && connectionStringBuilder != null)
		{
			result = connectionStringBuilder.DataSource + ';' + connectionStringBuilder.FailoverPartner + ':' + connectionStringBuilder.InitialCatalog;
		}
		return result;
	}

	internal static SPResourceTally GetTally(string name, SPResourceKind kind)
	{
		return null;
	}
}
