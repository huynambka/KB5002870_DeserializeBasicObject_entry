using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("3583FD38-7FA4-4E48-A356-7EF482E51B9E")]
internal class BRTopologyComponent : SPPersistedObject, IBackupRestore
{
	[Persisted]
	private string _compType;

	[Persisted]
	private string _serverName;

	[Persisted]
	private string _compName;

	[Persisted]
	private Guid _compId;

	[Persisted]
	private Dictionary<string, string> _properties;

	public Dictionary<string, string> ComponentProperties => _properties;

	public Guid CompId => _compId;

	public string CompType => _compType;

	public string ServerName => _serverName;

	public string CompName => _compName;

	string IBackupRestore.Name
	{
		get
		{
			if (!string.IsNullOrEmpty(_compName) && !string.IsNullOrEmpty(_serverName))
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.BackupRestore_SearchTopologyComponent_Text), new object[2] { _compName, _serverName });
			}
			return string.Empty;
		}
		set
		{
		}
	}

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

	ulong IBackupRestore.DiskSizeRequired => 0uL;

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

	bool IBackupRestore.CanRenameOnRestore => true;

	public BRTopologyComponent()
	{
	}

	public BRTopologyComponent(string name, SPPersistedObject parent, Component component)
		: base(name, parent)
	{
		_compName = component.Name;
		_serverName = component.ServerName;
		_compType = component.GetType().Name;
		_compId = component.ComponentId;
		_properties = component.Properties;
	}

	public void EnsureTopologyInConfigDB(Component component)
	{
		if (_serverName != component.ServerName || _compName != component.Name || _compType != component.GetType().Name || _compId != component.ComponentId)
		{
			_serverName = component.ServerName;
			_compName = component.Name;
			_compType = component.GetType().Name;
			_compId = component.ComponentId;
			_properties = component.Properties;
			((SPPersistedObject)this).Update();
		}
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		switch (_compType)
		{
		case "AdminComponent":
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_SearchAdminComponent_Type_Text));
			val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_SearchAdminComponent_Description_Text));
			break;
		case "AnalyticsProcessingComponent":
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_AnalyticProcessingComponent_Type_Text));
			val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_AnalyticProcessingComponent_Description_Text));
			break;
		case "QueryProcessingComponent":
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_QueryProcessingComponent_Type_Text));
			val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_QueryProcessingComponent_Description_Text));
			break;
		case "ContentProcessingComponent":
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_ContentProcessingComponent_Type_Text));
			val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_ContentProcessingComponent_Description_Text));
			break;
		case "IndexComponent":
			val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_IndexComponent_Type_Text));
			val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_IndexComponent_Description_Text));
			break;
		}
	}

	bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
	{
		return true;
	}

	bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
	{
		((SPBackupRestoreInformation)args).SetParameter("SPServer", (object)_serverName);
		return true;
	}

	public virtual bool OnBackup(object sender, SPBackupInformation args)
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

	public virtual bool OnBackupComplete(object sender, SPBackupInformation args)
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

	bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)args.RestoreMethod == 2)
		{
			_serverName = ((SPBackupRestoreInformation)args).GetParameter("SPNewServer");
		}
		else
		{
			_serverName = ((SPBackupRestoreInformation)args).GetParameter("SPServer");
		}
		return true;
	}

	bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
	{
		return true;
	}
}
