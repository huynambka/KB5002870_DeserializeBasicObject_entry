using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("BAEFDB14-1F83-43ab-AE86-30D325602C44")]
internal class BRCrawlComponent : BRSearchComponent, IBackupRestore
{
	[Persisted]
	private int componentNumber = int.MaxValue;

	[Persisted]
	private Guid componentGuid;

	public Guid ComponentGuid => componentGuid;

	string IBackupRestore.Name
	{
		get
		{
			if (!string.IsNullOrEmpty(indexLocation) && !string.IsNullOrEmpty(serverName))
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.BackupRestore_CrawlComponent_Name_Text), new object[3]
				{
					componentNumber,
					indexLocation.Substring(0, 2),
					serverName
				});
			}
			return "";
		}
		set
		{
		}
	}

	public BRCrawlComponent()
	{
	}

	public BRCrawlComponent(string name, SearchServiceApplication parent, CrawlComponent component)
		: base(name, (SPPersistedObject)(object)parent, component.ServerName, component.IndexLocation)
	{
		componentGuid = component.Id;
		componentNumber = component.Number;
	}

	public override bool OnBackup(object sender, SPBackupInformation args)
	{
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		return true;
	}

	public override bool OnBackupComplete(object sender, SPBackupInformation args)
	{
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		return true;
	}

	public void EnsureTopologyInConfigDB(CrawlComponent component)
	{
		if (serverName != component.ServerName || indexLocation != component.IndexLocation || componentGuid != component.Id || componentNumber != component.Number)
		{
			serverName = component.ServerName;
			indexLocation = component.IndexLocation;
			componentGuid = component.Id;
			componentNumber = component.Number;
			((SPPersistedObject)this).Update();
		}
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_CrawlComponent_Type_Text));
		val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_CrawlComponent_Description_Text));
	}
}
