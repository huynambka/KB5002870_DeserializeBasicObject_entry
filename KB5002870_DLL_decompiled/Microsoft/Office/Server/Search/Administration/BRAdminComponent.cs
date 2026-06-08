using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("BB3D7F80-36C9-486e-A796-FF2068886209")]
internal class BRAdminComponent : BRSearchComponent, IBackupRestore
{
	string IBackupRestore.Name
	{
		get
		{
			if (!string.IsNullOrEmpty(indexLocation) && !string.IsNullOrEmpty(serverName))
			{
				return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.BackupRestore_AdminComponent_Name_Text), new object[2]
				{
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

	public BRAdminComponent()
	{
	}

	public BRAdminComponent(string name, SearchAdminDatabase parent, AdminComponent component)
		: base(name, (SPPersistedObject)(object)parent, component.ServerName, component.IndexLocation)
	{
	}

	public void EnsureTopologyInConfigDB(AdminComponent component)
	{
		if (serverName != component.ServerName || indexLocation != component.IndexLocation)
		{
			serverName = component.ServerName;
			indexLocation = component.IndexLocation;
			((SPPersistedObject)this).Update();
		}
	}

	public override void AddBackupObjects(SPBackupRestoreObject parent)
	{
		SPBackupRestoreObject val = parent.AddChild((IBackupRestore)(object)this);
		val.Information.SetParameter("SPTypeName", (object)StringResourceManager.GetString(LocStringId.BackupRestore_AdminComponent_Type_Text));
		val.Information.SetParameter("SPDescription", (object)StringResourceManager.GetString(LocStringId.BackupRestore_AdminComponent_Description_Text));
	}

	public override bool OnRestore(object sender, SPRestoreInformation args)
	{
		if (SearchServiceApplication.HasFailures(((SPBackupRestoreInformation)args).Parent.Parent.Information))
		{
			if (!((SPBackupRestoreInformation)args).IsFailure)
			{
				((SPBackupRestoreInformation)args).FailureMessage = StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted);
			}
			return false;
		}
		base.OnRestore(sender, args);
		return true;
	}
}
