using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.SharepointIsolation;
using Microsoft.Office.Server.Search.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("05F62BE6-0050-4C9D-89A7-AE1A25AFA175")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchAdminDatabase : SearchDatabase
{
	[Persisted]
	private bool hasBackupComponent;

	protected override string FriendlyName => StringResourceManager.GetString(LocStringId.SearchAdminDatabase_BR_TypeFmt_Text);

	protected override string Description => StringResourceManager.GetString(LocStringId.SearchAdminDatabase_BR_Description_Text);

	internal override DatabaseManager DatabaseManager => new ApplicationAdminDatabaseManager(base.SqlSession);

	protected override Guid VersionGuid => typeof(SearchAdminDatabaseSequence).GUID;

	protected override string InvalidDatabaseLocalizedExceptionMessage => StringResourceManager.GetString(LocStringId.InvalidSearchAdminDatabase);

	internal bool SupportsSaveClassificationContext => GetDBVersion() >= new Version("16.0.105.0");

	public SearchAdminDatabase()
	{
	}

	public SearchAdminDatabase(string name, SPDatabaseServiceInstance databaseService)
		: base(name, databaseService)
	{
	}

	public static SearchAdminDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		return CreateInstance(farm, databaseParameters, (SPDatabaseValidation)0);
	}

	public static SearchAdminDatabase CreateInstance(SPFarm farm, SPDatabaseParameters databaseParameters, SPDatabaseValidation validationParameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return SearchDatabase.CreateInstance<SearchAdminDatabase>(new SearchDatabaseParameters(databaseParameters), validationParameters);
	}

	public static SearchAdminDatabase CreateNew(SPFarm farm, SPDatabaseParameters databaseParameters)
	{
		SearchAdminDatabase searchAdminDatabase = CreateInstance(farm, databaseParameters);
		((SPPersistedObject)searchAdminDatabase).Provision();
		return searchAdminDatabase;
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
		if (hasBackupComponent)
		{
			BRAdminComponent child = ((SPPersistedObject)this).GetChild<BRAdminComponent>();
			((IBackupRestore)child).AddBackupObjects(val);
		}
	}

	public override bool OnBackup(object sender, SPBackupInformation args)
	{
		((SPBackupRestoreInformation)args).SetParameter("SearchServiceApplicationName", (object)((SPBackupRestoreInformation)args).Parent.IBackupRestore.Name);
		return base.OnBackup(sender, args);
	}

	public override bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		SPBackupRestoreParameter parameterObject = ((SPBackupRestoreInformation)args).GetParameterObject("SearchServiceApplicationName");
		if (parameterObject != null)
		{
			if (args.Initializing)
			{
				parameterObject.InputDescription = StringResourceManager.GetString(LocStringId.BackupRestore_NewSearchServiceApplicationName);
			}
			else
			{
				((SPBackupRestoreInformation)args).Parent.Information.SetParameter("SPNewName", (object)parameterObject.InputValue);
				if ((int)((SPBackupRestoreInformation)args).Parent.CurrentPhase == -2)
				{
					SearchServiceApplication obj = (SearchServiceApplication)(object)((SPBackupRestoreInformation)args).Parent.IBackupRestore;
					SPBackupRestoreInformation information = ((SPBackupRestoreInformation)args).Parent.Information;
					obj.OnPreRestore((SPRestoreInformation)(object)((information is SPRestoreInformation) ? information : null));
				}
			}
		}
		return ((SPDatabase)this).OnPreRestore(sender, args);
	}

	public override bool OnRestore(object sender, SPRestoreInformation args)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		SearchAdminUtils.ValidateRestoreTypeForSPFSKU(args.RestoreMethod);
		if ((int)((SPBackupRestoreInformation)args).Parent.CurrentPhase == -2)
		{
			SearchServiceApplication.UpdateIgnoreSPUpdatedConcurrencyException("Restoring SearchServiceApplication - OnRestoreEvent", delegate
			{
				_003F val3 = ((SPBackupRestoreInformation)args).Parent.IBackupRestore;
				object obj2 = sender;
				SPBackupRestoreInformation information2 = ((SPBackupRestoreInformation)args).Parent.Information;
				((IBackupRestore)val3).OnRestore(obj2, (SPRestoreInformation)(object)((information2 is SPRestoreInformation) ? information2 : null));
			}, delegate
			{
				IBackupRestore iBackupRestore = ((SPBackupRestoreInformation)args).Parent.IBackupRestore;
				SPPersistedObject val3 = (SPPersistedObject)(object)((iBackupRestore is SPPersistedObject) ? iBackupRestore : null);
				object obj2 = val3.Clone();
				_003F val4 = ((obj2 is IBackupRestore) ? obj2 : null);
				object obj3 = sender;
				SPBackupRestoreInformation information2 = ((SPBackupRestoreInformation)args).Parent.Information;
				((IBackupRestore)val4).OnRestore(obj3, (SPRestoreInformation)(object)((information2 is SPRestoreInformation) ? information2 : null));
				val3.Uncache();
			}, 3);
			foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Parent.Children)
			{
				SPBackupRestoreObject val = child;
				if (val.IBackupRestore is SPIisWebServiceEndpoint)
				{
					_003F val2 = val.IBackupRestore;
					object obj = sender;
					SPBackupRestoreInformation information = val.Information;
					((IBackupRestore)val2).OnRestore(obj, (SPRestoreInformation)(object)((information is SPRestoreInformation) ? information : null));
				}
			}
		}
		return base.OnRestore(sender, args);
	}

	public override bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		if ((int)((SPBackupRestoreInformation)args).Parent.CurrentPhase == -2)
		{
			SearchServiceApplication.UpdateIgnoreSPUpdatedConcurrencyException("Restoring SearchServiceApplication - OnPostRestoreEvent", delegate
			{
				_003F val3 = ((SPBackupRestoreInformation)args).Parent.IBackupRestore;
				object obj2 = sender;
				SPBackupRestoreInformation information2 = ((SPBackupRestoreInformation)args).Parent.Information;
				((IBackupRestore)val3).OnPostRestore(obj2, (SPRestoreInformation)(object)((information2 is SPRestoreInformation) ? information2 : null));
			}, delegate
			{
				IBackupRestore iBackupRestore = ((SPBackupRestoreInformation)args).Parent.IBackupRestore;
				SPPersistedObject val3 = (SPPersistedObject)(object)((iBackupRestore is SPPersistedObject) ? iBackupRestore : null);
				object obj2 = val3.Clone();
				_003F val4 = ((obj2 is IBackupRestore) ? obj2 : null);
				object obj3 = sender;
				SPBackupRestoreInformation information2 = ((SPBackupRestoreInformation)args).Parent.Information;
				((IBackupRestore)val4).OnPostRestore(obj3, (SPRestoreInformation)(object)((information2 is SPRestoreInformation) ? information2 : null));
				val3.Uncache();
			}, 3);
			foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)args).Parent.Children)
			{
				SPBackupRestoreObject val = child;
				if (val.IBackupRestore is SPIisWebServiceEndpoint)
				{
					_003F val2 = val.IBackupRestore;
					object obj = sender;
					SPBackupRestoreInformation information = val.Information;
					((IBackupRestore)val2).OnPostRestore(obj, (SPRestoreInformation)(object)((information is SPRestoreInformation) ? information : null));
				}
			}
		}
		return ((SPDatabase)this).OnPostRestore(sender, args);
	}

	public void EnsureTopologyInConfigDB(AdminComponent ac)
	{
		if (!hasBackupComponent)
		{
			hasBackupComponent = true;
			((SPPersistedObject)this).Update();
		}
		BRAdminComponent bRAdminComponent = ((SPPersistedObject)this).GetChild<BRAdminComponent>();
		if ((SPPersistedObject)(object)bRAdminComponent == (SPPersistedObject)null)
		{
			bRAdminComponent = new BRAdminComponent(string.Empty, this, ac);
			((SPPersistedObject)bRAdminComponent).Provision();
			((SPPersistedObject)bRAdminComponent).Update();
		}
		bRAdminComponent.EnsureTopologyInConfigDB(ac);
	}

	public bool IsMajorVersion15OrAbove()
	{
		Version dBVersion = GetDBVersion();
		return dBVersion.Major >= 15;
	}

	public Version GetDBVersion()
	{
		Version versionForId = ((SPDatabase)this).GetVersionForId(typeof(SearchAdminDatabaseSequence).GUID, (Version)null);
		if (versionForId == null)
		{
			ULS.SendTraceTag(1127436u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}.{1} is not a valid search admin database", ((SPPersistedObject)((SPDatabase)this).Server).Name, ((SPPersistedObject)this).Name);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.InvalidSearchAdminDatabase), new object[2]
			{
				((SPPersistedObject)((SPDatabase)this).Server).Name,
				((SPPersistedObject)this).Name
			}));
		}
		return versionForId;
	}
}
