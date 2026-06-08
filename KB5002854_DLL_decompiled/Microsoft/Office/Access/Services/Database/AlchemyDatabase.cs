namespace Microsoft.Office.Access.Services.Database;

internal class AlchemyDatabase : AccessDatabase
{
	public override ApplicationDatabaseType Type => ApplicationDatabaseType.Alchemy;

	internal AlchemyDatabase(DatabaseContext databaseContext, SqlDatabase database)
		: base(databaseContext, database)
	{
	}

	protected override void AttachHostPropertiesInternal(bool fromPackage)
	{
		HostProperties.AttachHostInfoForAlchemyApp(m_database.Connection, base.DatabaseContext);
	}
}
