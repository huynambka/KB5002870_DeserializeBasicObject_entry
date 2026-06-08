using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface ISPContentDatabaseEnumerator
{
	IEnumerable<SPContentDatabase> GetContentDatabasesToMigrate();
}
