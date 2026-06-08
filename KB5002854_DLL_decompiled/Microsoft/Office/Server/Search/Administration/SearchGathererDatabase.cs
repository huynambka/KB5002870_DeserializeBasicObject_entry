using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("1903996E-5F34-4B4E-8EC1-5002D7CC63A7")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchGathererDatabase : SearchDatabase
{
	protected override string FriendlyName => StringResourceManager.GetString(LocStringId.SearchGathererDatabase_BR_TypeFmt_Text);

	protected override string Description => StringResourceManager.GetString(LocStringId.SearchGathererDatabase_BR_Description_Text);

	internal override DatabaseManager DatabaseManager => new ApplicationGathererDatabaseManager(base.SqlSession);

	protected override Guid VersionGuid => typeof(SearchGathererDatabaseSequence).GUID;

	protected override string InvalidDatabaseLocalizedExceptionMessage => StringResourceManager.GetString(LocStringId.InvalidCrawlStoreId);

	public SearchGathererDatabase()
	{
	}

	public SearchGathererDatabase(string name, SPDatabaseServiceInstance databaseService)
		: base(name, databaseService)
	{
	}

	internal static SearchGathererDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		return CreateInstance(farm, databaseParameters, (SPDatabaseValidation)0);
	}

	internal static SearchGathererDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SearchDatabase.CreateInstance<SearchGathererDatabase>(new SearchDatabaseParameters(databaseParameters), validationParameters);
	}

	internal static SearchGathererDatabase CreateNew(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		SearchGathererDatabase searchGathererDatabase = CreateInstance(farm, databaseParameters);
		((SPPersistedObject)searchGathererDatabase).Provision();
		return searchGathererDatabase;
	}

	public Version GetDBVersion()
	{
		return ((SPDatabase)this).GetVersionForId(typeof(SearchGathererDatabaseSequence).GUID, (Version)null);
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
}
