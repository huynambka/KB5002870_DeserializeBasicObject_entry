namespace Microsoft.Office.Access.Services.Database;

internal class BlankDatabase : ApplicationDatabase
{
	private readonly IDatabase m_database;

	public override ApplicationDatabaseType Type => ApplicationDatabaseType.Blank;

	protected override IDatabase Database => m_database;

	internal BlankDatabase(DatabaseContext databaseContext, IDatabase database)
		: base(databaseContext)
	{
		m_database = database;
	}

	internal override void ProvisionInternal(bool fromPackage)
	{
		Database.Users.GrantPermission("DatabaseProvider", "db_owner");
	}

	protected override void ValidateIsUpgradable()
	{
	}

	protected override void PostUpgradeActions()
	{
		ProvisionInternal(fromPackage: true);
	}
}
