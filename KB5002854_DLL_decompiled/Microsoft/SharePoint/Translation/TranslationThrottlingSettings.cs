using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class TranslationThrottlingSettings : SPPersistedObject, IBackupRestore
{
	private const int minimumExecutionTimeInSeconds = 60;

	internal static string persistedObjectName = "TranslationThrottlingSettings";

	[Persisted]
	private int siteMaximumTimeInSeconds = 900;

	[Persisted]
	private int tenantMaximumTimeInSeconds = 900;

	public ulong DiskSizeRequired => 8uL;

	public bool CanSelectForBackup
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool CanSelectForRestore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool CanRenameOnRestore => false;

	public int SiteQuota
	{
		get
		{
			return siteMaximumTimeInSeconds;
		}
		set
		{
			if (value >= 60)
			{
				siteMaximumTimeInSeconds = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}
	}

	public int TenantQuota
	{
		get
		{
			return tenantMaximumTimeInSeconds;
		}
		set
		{
			if (value >= 60 && value >= siteMaximumTimeInSeconds)
			{
				tenantMaximumTimeInSeconds = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}
	}

	internal TimeSpan SiteMaximumTimeSpan => new TimeSpan(0, 0, SiteQuota);

	internal TimeSpan TenantMaximumTimeSpan => new TimeSpan(0, 0, TenantQuota);

	public TranslationThrottlingSettings()
	{
	}

	internal TranslationThrottlingSettings(SPFarm parent)
		: base(persistedObjectName, (SPPersistedObject)(object)parent)
	{
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)((object)this).GetType());
		val.Information.SetParameter("SPDescription", (object)TranslationResources.GetString("ThrottlingSettingsBackupRestoreDescription"));
	}

	public bool OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	public bool OnPrepareBackup(object sender, SPBackupInformation args)
	{
		CommonUtilities.ConfirmNotNull((object)args, "args");
		((SPBackupRestoreInformation)args).SetParameter("SPName", (object)((SPPersistedObject)this).Name);
		return true;
	}

	public bool OnBackup(object sender, SPBackupInformation args)
	{
		CommonUtilities.ConfirmNotNull((object)args, "args");
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		return true;
	}

	public bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		CommonUtilities.ConfirmNotNull((object)args, "args");
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}

	public bool OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public bool OnRestore(object sender, SPRestoreInformation args)
	{
		if (args == null || ((SPBackupRestoreInformation)args).Self == null)
		{
			return false;
		}
		TranslationThrottlingSettings translationThrottlingSettings = ((SPBackupRestoreInformation)args).Self.IBackupRestore as TranslationThrottlingSettings;
		TranslationThrottlingSettings translationThrottlingSettings2 = ((SPPersistedObject)SPFarm.Local).GetChild<TranslationThrottlingSettings>(persistedObjectName);
		if ((SPPersistedObject)(object)translationThrottlingSettings != (SPPersistedObject)null)
		{
			bool flag = false;
			if ((SPPersistedObject)(object)translationThrottlingSettings2 == (SPPersistedObject)null)
			{
				translationThrottlingSettings2 = new TranslationThrottlingSettings(SPFarm.Local);
			}
			if (translationThrottlingSettings2.siteMaximumTimeInSeconds != translationThrottlingSettings.siteMaximumTimeInSeconds)
			{
				translationThrottlingSettings2.siteMaximumTimeInSeconds = translationThrottlingSettings.siteMaximumTimeInSeconds;
				flag = true;
			}
			if (translationThrottlingSettings2.tenantMaximumTimeInSeconds != translationThrottlingSettings.tenantMaximumTimeInSeconds)
			{
				translationThrottlingSettings2.tenantMaximumTimeInSeconds = translationThrottlingSettings.tenantMaximumTimeInSeconds;
				flag = true;
			}
			if (flag)
			{
				((SPPersistedObject)translationThrottlingSettings2).Update();
			}
		}
		((SPBackupRestoreInformation)args).CurrentProgress = 50;
		return true;
	}

	public bool OnPostRestore(object sender, SPRestoreInformation args)
	{
		CommonUtilities.ConfirmNotNull((object)args, "args");
		((SPBackupRestoreInformation)args).CurrentProgress = 100;
		return true;
	}
}
