namespace Microsoft.SharePoint.Administration.Claims;

public interface IMigrateEntityCallback
{
	SPMigrateEntityCallbackResult ConvertEntity(SPClaimMigrationContext context, SPMigrationEntity entity);
}
