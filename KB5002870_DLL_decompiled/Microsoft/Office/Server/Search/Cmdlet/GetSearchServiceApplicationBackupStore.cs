using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchServiceApplicationBackupStore", SupportsShouldProcess = true)]
internal class GetSearchServiceApplicationBackupStore : SPCmdlet
{
	private readonly string FarmPath = SPResource.GetString(SPGlobalAdmin.ServerCulture, "FarmTypeName", new object[0]);

	private readonly string SharedServicesPath = SPResource.GetString(SPGlobalAdmin.ServerCulture, "SharedServicesTypeName", new object[0]);

	private readonly string SharedServicesApplicationsPath = SPResource.GetString(SPGlobalAdmin.ServerCulture, "SharedServicesApplicationsTypeName", new object[0]);

	private SPRestoreSettings RestoreSettings;

	private Guid RestoreJob;

	[Parameter(Position = 0, Mandatory = true)]
	public string BackupFolder { get; set; }

	[Parameter(Position = 1, Mandatory = true)]
	public string Name { get; set; }

	[Parameter(Position = 3, Mandatory = false, ValueFromPipeline = true)]
	public string BackupId { get; set; }

	[Parameter(Position = 4, Mandatory = false)]
	public SwitchParameter UseMostRecent { get; set; }

	[Parameter(Position = 5, Mandatory = false)]
	public SwitchParameter IsVerbose { get; set; }

	protected override void InternalValidate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((SPCmdlet)this).InternalValidate();
		if (SwitchParameter.op_Implicit(UseMostRecent) && !string.IsNullOrEmpty(BackupId))
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString((LocStringId)2111)), (ErrorCategory)5, (object)this);
		}
	}

	protected override void InternalProcessRecord()
	{
		if (CanWriteBackupInformation())
		{
			WriteRestoreStoresForBackup();
		}
		else
		{
			WriteBackupHistory(BackupFolder);
		}
	}

	private void WriteRestoreStoresForBackup()
	{
		CreateRestoreSettings();
		CreateRestoreJob();
		try
		{
			SPBackupRestoreObject rootBackupRestoreObject = EnsureAndRetrieveUniqueRootRestoreObject();
			IList<SPBackupRestoreObject> list = new List<SPBackupRestoreObject>();
			GetStoresForRestore(rootBackupRestoreObject, list);
			foreach (SPBackupRestoreObject item in list)
			{
				SPBackupRestoreInformation information = item.Information;
				string fileLocation = GetFileLocation(item);
				((Cmdlet)this).WriteObject((object)new RestoreStore
				{
					StoreName = item.Name,
					HostName = information.GetParameter("SPServer"),
					StoreFile = fileLocation,
					StoreType = ((object)item.IBackupRestore).GetType().FullName
				});
			}
		}
		catch (Exception ex)
		{
			((SPCmdlet)this).ThrowTerminatingError(ex, (ErrorCategory)23, (object)((SPBackupRestoreSettings)RestoreSettings).IndividualItem);
		}
		finally
		{
			try
			{
				RemoveRestoreJob();
			}
			catch (Exception ex2)
			{
				((SPCmdlet)this).WriteError(ex2, (ErrorCategory)23, (object)this);
			}
		}
	}

	private static string GetFileLocation(SPBackupRestoreObject restoreObject)
	{
		SPBackupRestoreInformation information = restoreObject.Information;
		if (restoreObject.IBackupRestore is BRIndexComponent)
		{
			return information.Location;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}:{1}.dat", new object[2]
		{
			information.GetParameter("SPServer"),
			restoreObject.Name
		});
		string parameter = information.GetParameter(text);
		return Path.Combine(information.Location, parameter);
	}

	private void CreateRestoreSettings()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		string text = ((object)(SPRestoreMethodType)2).ToString();
		SPRestoreSettings restoreSettings = SPBackupRestoreSettings.GetRestoreSettings(BackupFolder, text);
		((SPBackupRestoreSettings)restoreSettings).IndividualItem = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", FarmPath, SharedServicesPath, SharedServicesApplicationsPath, Name);
		((SPBackupRestoreSettings)restoreSettings).IsVerbose = SwitchParameter.op_Implicit(IsVerbose);
		if (((SPBackupRestoreSettings)restoreSettings).IsVerbose)
		{
			((Cmdlet)this).WriteObject((object)string.Format(StringResourceManager.GetString((LocStringId)2112), ((SPBackupRestoreSettings)restoreSettings).IndividualItem));
		}
		if (!SwitchParameter.op_Implicit(UseMostRecent))
		{
			restoreSettings.BackupId = new Guid(BackupId);
			if (((SPBackupRestoreSettings)restoreSettings).IsVerbose)
			{
				((Cmdlet)this).WriteObject((object)string.Format(StringResourceManager.GetString((LocStringId)2114), restoreSettings.BackupId));
			}
		}
		RestoreSettings = restoreSettings;
	}

	private void RemoveRestoreJob()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!SPBackupRestoreConsole.Remove(RestoreJob))
		{
			throw new InvalidJobStateException(string.Format(StringResourceManager.GetString((LocStringId)2115), RestoreJob));
		}
	}

	private void CreateRestoreJob()
	{
		RestoreJob = SPBackupRestoreConsole.CreateBackupRestore((SPBackupRestoreSettings)(object)RestoreSettings);
	}

	private SPBackupRestoreObject EnsureAndRetrieveUniqueRootRestoreObject()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		SPBackupRestoreObjectCollection val = SPBackupRestoreConsole.FindItems(RestoreJob, ((SPBackupRestoreSettings)RestoreSettings).IndividualItem);
		if (val.Count < 1)
		{
			throw new GetValueException(string.Format(StringResourceManager.GetString((LocStringId)2113), ((SPBackupRestoreSettings)RestoreSettings).IndividualItem));
		}
		if (val.Count > 1)
		{
			throw new GetValueException(string.Format(StringResourceManager.GetString((LocStringId)2116), ((SPBackupRestoreSettings)RestoreSettings).IndividualItem));
		}
		return val[0];
	}

	private static void GetStoresForRestore(SPBackupRestoreObject rootBackupRestoreObject, IList<SPBackupRestoreObject> spBackupRestoreObjects)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (rootBackupRestoreObject.IBackupRestore is SPDatabase || rootBackupRestoreObject.IBackupRestore is BRIndexComponent)
		{
			spBackupRestoreObjects.Add(rootBackupRestoreObject);
		}
		foreach (SPBackupRestoreObject child in rootBackupRestoreObject.Children)
		{
			SPBackupRestoreObject rootBackupRestoreObject2 = child;
			GetStoresForRestore(rootBackupRestoreObject2, spBackupRestoreObjects);
		}
	}

	private void WriteBackupHistory(string backupShare)
	{
		SPBackupRestoreHistoryList history = SPBackupRestoreConsole.GetHistory(backupShare, true);
		for (int i = 0; i < history.Count; i++)
		{
			SPBackupRestoreHistoryObject val = history[i];
			if (!val.IsFailure)
			{
				((Cmdlet)this).WriteObject((object)val);
			}
		}
	}

	private bool CanWriteBackupInformation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!SwitchParameter.op_Implicit(UseMostRecent))
		{
			return !string.IsNullOrEmpty(BackupId);
		}
		return true;
	}
}
