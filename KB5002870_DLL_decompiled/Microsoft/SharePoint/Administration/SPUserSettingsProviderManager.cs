using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserSettingsProviderManager : SPPersistedObject, IBackupRestore
{
	private const string LocalUserSettingsProviderManagerName = "LocalUserSettingsProviderManager";

	[Persisted]
	private Dictionary<Guid, SPUserSettingsProviderDefinition> m_userSettingsProviderDefinitions;

	private Dictionary<Guid, SPUserSettingsProvider> m_userSettingsProviders;

	public static SPUserSettingsProviderManager Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
			}
			SPUserSettingsProviderManager sPUserSettingsProviderManager = (SPUserSettingsProviderManager)local.GetObject("LocalUserSettingsProviderManager", local.Id, typeof(SPUserSettingsProviderManager));
			if (null == sPUserSettingsProviderManager)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable"));
			}
			return sPUserSettingsProviderManager;
		}
	}

	public IEnumerable<SPUserSettingsProvider> UserSettingsProviders
	{
		get
		{
			EnsureUserSettingsProviderLoaded();
			return m_userSettingsProviders.Values.AsEnumerable();
		}
	}

	bool IBackupRestore.CanSelectForBackup
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	ulong IBackupRestore.DiskSizeRequired
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return 0uL;
		}
	}

	bool IBackupRestore.CanSelectForRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		set
		{
		}
	}

	bool IBackupRestore.CanRenameOnRestore
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public SPUserSettingsProviderManager()
	{
	}

	internal SPUserSettingsProviderManager(SPFarm farm)
		: base("LocalUserSettingsProviderManager", farm)
	{
		m_userSettingsProviderDefinitions = new Dictionary<Guid, SPUserSettingsProviderDefinition>();
	}

	private void EnsureUserSettingsProviderLoaded()
	{
		if (m_userSettingsProviders != null)
		{
			return;
		}
		m_userSettingsProviders = new Dictionary<Guid, SPUserSettingsProvider>();
		foreach (KeyValuePair<Guid, SPUserSettingsProviderDefinition> userSettingsProviderDefinition in m_userSettingsProviderDefinitions)
		{
			m_userSettingsProviders.Add(userSettingsProviderDefinition.Key, CreateUserSettingsProvider(userSettingsProviderDefinition.Key, userSettingsProviderDefinition.Value));
		}
	}

	private SPUserSettingsProvider CreateUserSettingsProvider(Guid uspIdentifier, SPUserSettingsProviderDefinition uspDefinition)
	{
		SPUserSettingsProvider sPUserSettingsProvider = null;
		Type userSettingsProviderType = uspDefinition.UserSettingsProviderType;
		if (null != userSettingsProviderType)
		{
			sPUserSettingsProvider = (SPUserSettingsProvider)Activator.CreateInstance(userSettingsProviderType);
			if (sPUserSettingsProvider != null)
			{
				sPUserSettingsProvider.ProviderDefinition = uspDefinition;
				sPUserSettingsProvider.ProviderIdentifier = uspIdentifier;
			}
		}
		return sPUserSettingsProvider;
	}

	internal static void CreateGlobalUserSettingsProviderManager(SPFarm farm)
	{
		SPUserSettingsProviderManager sPUserSettingsProviderManager = (SPUserSettingsProviderManager)farm.GetObject("LocalUserSettingsProviderManager", farm.Id, typeof(SPUserSettingsProviderManager));
		if (sPUserSettingsProviderManager == null)
		{
			sPUserSettingsProviderManager = new SPUserSettingsProviderManager(farm);
			sPUserSettingsProviderManager.Update();
		}
	}

	internal void AddUserSettingsProvider(Guid uspIdentifier, SPUserSettingsProviderDefinition uspDefinition)
	{
		if (uspDefinition == null)
		{
			throw new ArgumentNullException("uspDefinition");
		}
		EnsureUserSettingsProviderLoaded();
		m_userSettingsProviderDefinitions.Add(uspIdentifier, uspDefinition);
		m_userSettingsProviders.Add(uspIdentifier, CreateUserSettingsProvider(uspIdentifier, uspDefinition));
	}

	internal void RemoveUserSettingsProvider(Guid providerId)
	{
		EnsureUserSettingsProviderLoaded();
		m_userSettingsProviderDefinitions.Remove(providerId);
		m_userSettingsProviders.Remove(providerId);
	}

	public SPUserSettingsProvider GetUserSettingsProvider(Guid providerId)
	{
		SPUserSettingsProvider value = null;
		if (providerId != Guid.Empty)
		{
			EnsureUserSettingsProviderLoaded();
			if (!m_userSettingsProviders.TryGetValue(providerId, out value))
			{
				ULS.SendTraceTag(820618u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Unable to retrieve User Settings Provider: '{0}'", providerId);
				value = null;
			}
		}
		return value;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
	{
		throw new NotImplementedException();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
	{
		throw new NotImplementedException();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
	{
		args.CurrentProgress = 50;
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
		}
		SPUserSettingsProviderManager sPUserSettingsProviderManager = args.Self.IBackupRestore as SPUserSettingsProviderManager;
		SPUserSettingsProviderManager local2 = Local;
		if (local2 == null)
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderBRManagerNotFound"));
			args.ChangePersistedObjectParentId(local.Id);
			sPUserSettingsProviderManager.Update();
		}
		else
		{
			args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderBRManagerFoundAndOverwritten"));
			if (sPUserSettingsProviderManager != null)
			{
				foreach (SPUserSettingsProvider userSettingsProvider in sPUserSettingsProviderManager.UserSettingsProviders)
				{
					if (local2.GetUserSettingsProvider(userSettingsProvider.ProviderIdentifier) != null)
					{
						local2.RemoveUserSettingsProvider(userSettingsProvider.ProviderIdentifier);
					}
				}
			}
			args.MergeSPPersistedObjectState(local2);
			local2.Update();
		}
		args.CurrentProgress = 100;
		return true;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
