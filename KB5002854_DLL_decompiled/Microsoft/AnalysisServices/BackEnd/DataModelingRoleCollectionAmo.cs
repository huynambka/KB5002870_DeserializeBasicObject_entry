using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingRoleCollectionAmo : DataModelingRoleCollection
{
	private DataModelingSandboxAmo sandboxImpl;

	public DataModelingRoleCollectionAmo(DataModelingSandbox sandbox)
		: base(sandbox)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		sandboxImpl = (DataModelingSandboxAmo)sandbox.Impl;
		foreach (Role item in (ModelComponentCollection)sandboxImpl.Database.Roles)
		{
			Role amoRole = item;
			Add(amoRole);
		}
	}

	internal void Add(Role amoRole)
	{
		DataModelingRoleAmo item = new DataModelingRoleAmo(sandboxImpl, amoRole);
		base.Add((DataModelingRole)item);
	}

	public override void Add(string id, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission, Dictionary<string, string> tableDaxPairs)
	{
		try
		{
			if (sandboxImpl == null)
			{
				throw new TabularNotImplementedException("DataModelingRoleCollection.Add");
			}
			DataModelingRoleAmo dataModelingRoleAmo = new DataModelingRoleAmo(sandboxImpl, id, name, description, roleMembers, permission);
			dataModelingRoleAmo.Update();
			if (permission == DataModelingRolePermission.ReadRefresh || permission == DataModelingRolePermission.Read)
			{
				foreach (KeyValuePair<string, string> tableDaxPair in tableDaxPairs)
				{
					if (!string.IsNullOrEmpty(tableDaxPair.Value))
					{
						DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)sandboxImpl.Tables[tableDaxPair.Key];
						DataModelingTablePermissionCollectionAmo dataModelingTablePermissionCollectionAmo = dataModelingTableAmo.Permissions as DataModelingTablePermissionCollectionAmo;
						dataModelingTablePermissionCollectionAmo.Add(dataModelingRoleAmo, tableDaxPair.Value, permission);
						sandboxImpl.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.Dimension, (UpdateOptions)1);
					}
				}
			}
			base.Add((DataModelingRole)dataModelingRoleAmo);
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public override void WriteToServer()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		sandboxImpl.UpdateServerObject((MajorObject)(object)sandboxImpl.Database, (UpdateOptions)1);
		base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[1] { "Roles" }));
	}

	public override string GetNewID()
	{
		return ((NamedComponentCollection)sandboxImpl.Database.Roles).GetNewID();
	}

	public override string GetNewName(string roleNamePrefix)
	{
		return ((NamedComponentCollection)sandboxImpl.Database.Roles).GetNewName(roleNamePrefix);
	}

	public override void Refresh()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (roleList != null)
		{
			roleList.Clear();
		}
		foreach (Role item in (ModelComponentCollection)sandboxImpl.Database.Roles)
		{
			Role amoRole = item;
			Add(amoRole);
		}
	}
}
