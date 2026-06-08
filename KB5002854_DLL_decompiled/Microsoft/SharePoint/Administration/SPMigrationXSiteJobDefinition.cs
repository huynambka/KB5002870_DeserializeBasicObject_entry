namespace Microsoft.SharePoint.Administration;

internal class SPMigrationXSiteJobDefinition : SPMigrationJobDefinition
{
	public SPMigrationXSiteJobDefinition()
	{
	}

	public SPMigrationXSiteJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}
}
