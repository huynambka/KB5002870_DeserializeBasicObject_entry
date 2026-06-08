using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomyDatabaseAdapter : SqlDataAccessReadWrite
{
	internal TaxonomyDatabaseAdapter(ITaxonomyDatabaseConnectionInfo connectionInfo)
		: base(connectionInfo)
	{
	}
}
