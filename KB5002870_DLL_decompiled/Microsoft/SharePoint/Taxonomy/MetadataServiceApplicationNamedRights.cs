using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal static class MetadataServiceApplicationNamedRights
{
	internal const SPIisWebServiceApplicationRights MetadataReadRights = (SPIisWebServiceApplicationRights)4096uL;

	internal const SPIisWebServiceApplicationRights MetadataReadMostlyRights = (SPIisWebServiceApplicationRights)12288uL;

	internal const SPIisWebServiceApplicationRights MetadataFullRights = (SPIisWebServiceApplicationRights)28672uL;

	internal static readonly SPNamedIisWebServiceApplicationRights MetadataRead = new SPNamedIisWebServiceApplicationRights(Resources.GetString("BackEndReadonlyPermissionsName"), (SPIisWebServiceApplicationRights)4096);

	internal static readonly SPNamedIisWebServiceApplicationRights MetadataReadMostly = new SPNamedIisWebServiceApplicationRights(Resources.GetString("BackEndRestricedPermissionsName"), (SPIisWebServiceApplicationRights)12288);

	internal static readonly SPNamedIisWebServiceApplicationRights MetadataFull = new SPNamedIisWebServiceApplicationRights(Resources.GetString("BackEndFullPermissionsName"), (SPIisWebServiceApplicationRights)28672);
}
