using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ICompatibleSearchDatabaseSchemaVersioned
{
	Version BackwardsCompatibleSchemaVersionForAdminComponent { get; }

	Version BackwardsCompatibleSchemaVersionForCrawlComponent { get; }

	Version BackwardsCompatibleSchemaVersionForQueryComponent { get; }
}
