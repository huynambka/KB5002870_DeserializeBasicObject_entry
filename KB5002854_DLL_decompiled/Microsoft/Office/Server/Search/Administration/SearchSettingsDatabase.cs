using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchSettingsDatabase : SearchDatabase
{
	protected override string FriendlyName => StringResourceManager.GetString(LocStringId.SearchSettingsDatabase_BR_TypeFmt_Text);

	protected override string Description => StringResourceManager.GetString(LocStringId.SearchSettingsDatabase_BR_Description_Text);

	internal override DatabaseManager DatabaseManager => new ApplicationSearchSettingsDatabaseManager(base.SqlSession);

	internal bool SupportsSaveClassificationContext => ((SPDatabase)this).GetVersionForId(VersionGuid, (Version)null) >= new Version("16.0.57.0");

	protected override Guid VersionGuid => typeof(SearchSettingsDatabaseSequence).GUID;

	protected override string InvalidDatabaseLocalizedExceptionMessage => StringResourceManager.GetString(LocStringId.InvalidSearchSettingsDatabase);

	public SearchSettingsDatabase()
	{
	}

	public SearchSettingsDatabase(string name, SPDatabaseServiceInstance databaseService)
		: base(name, databaseService)
	{
	}

	public static SearchSettingsDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		return CreateInstance(farm, databaseParameters, (SPDatabaseValidation)0);
	}

	public static SearchSettingsDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SearchDatabase.CreateInstance<SearchSettingsDatabase>(new SearchDatabaseParameters(databaseParameters), validationParameters);
	}

	public static SearchSettingsDatabase CreateNew(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		SearchSettingsDatabase searchSettingsDatabase = CreateInstance(farm, databaseParameters);
		((SPPersistedObject)searchSettingsDatabase).Provision();
		return searchSettingsDatabase;
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)FriendlyName);
		val.Information.SetParameter("SPDescription", (object)Description);
	}

	public void EnsureTopologyInConfigDB(AdminComponent ac)
	{
	}

	public bool IsMajorVersion15OrAbove()
	{
		return true;
	}
}
