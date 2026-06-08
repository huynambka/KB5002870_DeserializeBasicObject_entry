namespace Microsoft.SharePoint.Taxonomy.Hybrid;

public interface ITaxonomyMigrator
{
	void MigrateGroups(string[] groupName);
}
