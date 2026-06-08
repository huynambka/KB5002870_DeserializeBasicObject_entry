using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("93F41446-20ED-44c1-B4BC-D44E87770220")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchLinksDatabase : SearchDatabase
{
	protected override string FriendlyName => StringResourceManager.GetString(LocStringId.SearchLinksDatabase_BR_TypeFmt_Text);

	protected override string Description => StringResourceManager.GetString(LocStringId.SearchLinksDatabase_BR_Description_Text);

	internal override DatabaseManager DatabaseManager => new ApplicationLinksDatabaseManager(base.SqlSession);

	protected override Guid VersionGuid => typeof(SearchLinksDatabaseSequence).GUID;

	protected override string InvalidDatabaseLocalizedExceptionMessage => StringResourceManager.GetString(LocStringId.InvalidSearchLinksDatabase);

	public SearchLinksDatabase()
	{
	}

	public SearchLinksDatabase(string name, SPDatabaseServiceInstance databaseService)
		: base(name, databaseService)
	{
	}

	public static SearchLinksDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		return CreateInstance(farm, databaseParameters, (SPDatabaseValidation)0);
	}

	public static SearchLinksDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SearchDatabase.CreateInstance<SearchLinksDatabase>(new SearchDatabaseParameters(databaseParameters), validationParameters);
	}

	public static SearchLinksDatabase CreateNew(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		SearchLinksDatabase searchLinksDatabase = CreateInstance(farm, databaseParameters);
		((SPPersistedObject)searchLinksDatabase).Provision();
		return searchLinksDatabase;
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

	public void EnsureTopologyInConfigDB(LinksStore lnk)
	{
	}
}
