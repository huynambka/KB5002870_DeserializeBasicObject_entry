using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class SecureStoreServiceAdministrationAccessRights
{
	public const SPCentralAdministrationRights AllTargetApplications = (SPCentralAdministrationRights)72057594037927944uL;

	public const SPCentralAdministrationRights CreateTargetApplication = (SPCentralAdministrationRights)72057594037927937uL;

	public const SPCentralAdministrationRights DeleteTargetApplication = (SPCentralAdministrationRights)72057594037927938uL;

	public const SPCentralAdministrationRights FullControl = (SPCentralAdministrationRights)18446744073709551615uL;

	public const SPCentralAdministrationRights ManageTargetApplication = (SPCentralAdministrationRights)72057594037927940uL;
}
