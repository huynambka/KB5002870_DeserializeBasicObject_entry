namespace Microsoft.Office.Project.Server.Database;

public static class ModifiableDatabaseMetadataFactory
{
	public static IModifiableDatabaseMetadata GetModifiableDatabaseMetadata(IDatabaseMetadata metadata)
	{
		return new ModifiableDatabaseMetadata(metadata);
	}
}
