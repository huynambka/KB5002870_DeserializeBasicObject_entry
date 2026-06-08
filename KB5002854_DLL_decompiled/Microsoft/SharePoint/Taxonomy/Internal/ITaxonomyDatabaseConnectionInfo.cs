using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal interface ITaxonomyDatabaseConnectionInfo
{
	string ConnectionString { get; }

	TaxonomyDatabaseKind DatabaseKind { get; }

	Guid ContentDatabaseId { get; }

	Version DatabaseSprocsVersion { get; }
}
