using System;
using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.SharePoint.Taxonomy;

internal interface ITaxonomyDatabaseMapperContext
{
	bool IsPartitioned { get; }

	string Name { get; }

	MetadataWebServiceDatabase Database { get; }

	bool UseServiceDataMap { get; set; }

	void CheckPermission(SPIisWebServiceApplicationRights requiredPermissions);

	bool DoesUserHavePermissions(SPIisWebServiceApplicationRights requiredPermissions);

	Guid ResolvePartitionId(Guid rawPartitionId);
}
