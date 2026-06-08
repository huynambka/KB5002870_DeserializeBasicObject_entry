using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStorePermissions
{
	private readonly List<SignalStorePermissionElement> _permissions;

	public SignalStorePermissions()
	{
		_permissions = new List<SignalStorePermissionElement>();
	}

	public void Add(SignalStorePermissionElement element)
	{
		_permissions.Add(element);
	}

	public bool PermissionsCorrect()
	{
		if (RoleOk() && ProcedureOk() && TableTypeOk())
		{
			return DatawriterRoleOk();
		}
		return false;
	}

	private bool RoleOk()
	{
		return _permissions.Any((SignalStorePermissionElement x) => x.Id == "users");
	}

	private bool ProcedureOk()
	{
		return _permissions.Any((SignalStorePermissionElement x) => x.Id == "procedure" && x.ControlType == "control");
	}

	private bool TableTypeOk()
	{
		return _permissions.Any((SignalStorePermissionElement x) => x.Id == "tabletype" && x.ControlType == "control");
	}

	private bool DatawriterRoleOk()
	{
		return _permissions.Any((SignalStorePermissionElement x) => x.Id == "datawriter" && x.ObjectName == SignalStoreSqlScripts.SqlRoleName.ToLowerInvariant() && x.RoleName == "db_datawriter");
	}

	public string Reason()
	{
		string text = "";
		if (!TableTypeOk())
		{
			text += $"SPSearchDBAdmin does not control {SignalStoreSqlScripts.TypeNameSignals_tbltype} {Environment.NewLine}";
		}
		if (!ProcedureOk())
		{
			text += $"SPSearchDBAdmin does not control {SignalStoreSqlScripts.SprocNameBatchAppendSignals} {Environment.NewLine}";
		}
		if (!RoleOk())
		{
			text += $"No SPOApp user has the SPSearchDBAdmin role {Environment.NewLine}";
		}
		if (!DatawriterRoleOk())
		{
			text += $"The SPSearchDbAdmin role is not db_datawriter {Environment.NewLine}";
		}
		return text;
	}
}
