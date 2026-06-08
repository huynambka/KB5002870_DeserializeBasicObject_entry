using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.SharedService;

[Guid("423F8D6C-4274-4221-BA88-78AC060B00E1")]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ApplicationRegistryServiceApplicationProxy : SPServiceApplicationProxy, IBackupRestore
{
	private const string UpgradedSspIdName = "UpgradedSspId";

	[Persisted]
	private ApplicationRegistryServiceDatabase serviceDatabase;

	[Persisted]
	private string delegatedConnectionString;

	[Persisted]
	private Guid upgradedSspId = Guid.Empty;

	private SqlSession sqlSession;

	private object syncRoot = new object();

	public Guid UpgradedSspId
	{
		get
		{
			return upgradedSspId;
		}
		internal set
		{
			upgradedSspId = value;
		}
	}

	internal SqlSession SqlSession
	{
		get
		{
			if (sqlSession == null)
			{
				lock (syncRoot)
				{
					if (sqlSession == null)
					{
						sqlSession = new SqlSession(GetDatabaseConnectionString(), SPFeatureId.SPDatabase_Apps);
					}
				}
			}
			return sqlSession;
		}
	}

	public override string TypeName => StringResourceManager.GetString((LocStringId)9027);

	bool IBackupRestore.CanRenameOnRestore => false;

	bool IBackupRestore.CanSelectForBackup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired => 0uL;

	Guid IBackupRestore.Id
	{
		get
		{
			return ((SPPersistedObject)this).Id;
		}
		set
		{
			((SPPersistedObject)this).Id = value;
		}
	}

	string IBackupRestore.Name
	{
		get
		{
			return ((SPPersistedObject)this).Name;
		}
		set
		{
			((SPPersistedObject)this).Name = value;
		}
	}

	public ApplicationRegistryServiceApplicationProxy()
	{
	}

	internal ApplicationRegistryServiceApplicationProxy(string name, ApplicationRegistryServiceProxy serviceProxy, ApplicationRegistryServiceDatabase database)
		: base(name, (SPServiceProxy)(object)serviceProxy)
	{
		serviceDatabase = database;
	}

	internal ApplicationRegistryServiceApplicationProxy(string name, ApplicationRegistryServiceProxy serviceProxy, string delegatedConnectionString)
		: base(name, (SPServiceProxy)(object)serviceProxy)
	{
		this.delegatedConnectionString = delegatedConnectionString;
	}

	internal string GetDatabaseConnectionString()
	{
		if ((SPPersistedObject)(object)serviceDatabase != (SPPersistedObject)null)
		{
			return ((SPDatabase)serviceDatabase).DatabaseConnectionString;
		}
		return delegatedConnectionString;
	}

	internal static ApplicationRegistryServiceApplicationProxy CreateDelegatedApplicationProxy(string name, string databaseConenctionString)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(databaseConenctionString))
		{
			throw new ArgumentNullException("databaseConenctionString");
		}
		ApplicationRegistryServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<ApplicationRegistryServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9018));
		}
		ApplicationRegistryServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<ApplicationRegistryServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
		{
			value2 = new ApplicationRegistryServiceApplicationProxy(name, value, databaseConenctionString);
			((SPPersistedObject)value2).Provision();
			((SPPersistedObject)value2).Update();
			return value2;
		}
		throw new SPDuplicateObjectException();
	}

	public override void Provision()
	{
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
	}

	public override void Unprovision(bool deleteData)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)2;
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
	}

	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (!(((object)parent.IBackupRestore).GetType() != typeof(ApplicationRegistryServiceApplication)))
		{
			SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString((LocStringId)9027));
			val.Information.SetParameter("SPDescription", (object)string.Empty);
		}
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation info)
	{
		((SPBackupRestoreInformation)info).SetParameter("SPName", (object)((SPPersistedObject)this).Name);
		((SPBackupRestoreInformation)info).SetParameter("UpgradedSspId", (object)UpgradedSspId.ToString());
		return true;
	}

	bool IBackupRestore.OnBackup(object sender, SPBackupInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation info)
	{
		return true;
	}

	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation info)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		ApplicationRegistryServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<ApplicationRegistryServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)9018));
		}
		if ((int)info.RestoreMethod == 2)
		{
			info.Rename();
			ApplicationRegistryServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<ApplicationRegistryServiceApplicationProxy>(((SPPersistedObject)this).Name);
			if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9021), new object[1] { ((SPPersistedObject)this).Name }));
			}
		}
		info.ChangePersistedObjectParentId(((SPPersistedObject)value).Id);
		((SPPersistedObject)this).Update();
		((SPBackupRestoreInformation)info).CurrentProgress = 50;
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation info)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		if (info == null || ((SPBackupRestoreInformation)info).Parent == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9024), new object[1] { ((SPPersistedObject)this).Name }));
		}
		ApplicationRegistryServiceDatabase applicationRegistryServiceDatabase = null;
		foreach (SPBackupRestoreObject child in ((SPBackupRestoreInformation)info).Parent.Children)
		{
			SPBackupRestoreObject val = child;
			ApplicationRegistryServiceDatabase applicationRegistryServiceDatabase2 = val.IBackupRestore as ApplicationRegistryServiceDatabase;
			if ((SPPersistedObject)(object)applicationRegistryServiceDatabase2 != (SPPersistedObject)null)
			{
				applicationRegistryServiceDatabase = applicationRegistryServiceDatabase2;
			}
		}
		if ((SPPersistedObject)(object)applicationRegistryServiceDatabase == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9025), new object[2]
			{
				((SPPersistedObject)this).Name,
				((SPPersistedObject)this).Id
			}));
		}
		string parameter = ((SPBackupRestoreInformation)info).GetParameter("UpgradedSspId");
		if (!TryParseGuid(parameter, out var guid))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)9024), new object[1] { ((SPPersistedObject)this).Name }));
		}
		UpgradedSspId = guid;
		serviceDatabase = applicationRegistryServiceDatabase;
		((SPPersistedObject)this).Update();
		((SPPersistedObject)this).Provision();
		return true;
	}

	private static bool TryParseGuid(string token, out Guid guid)
	{
		guid = Guid.Empty;
		if (string.IsNullOrEmpty(token))
		{
			return false;
		}
		try
		{
			guid = new Guid(token);
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		return true;
	}
}
