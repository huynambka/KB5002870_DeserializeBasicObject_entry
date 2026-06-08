using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingRoleCollectionTabular : DataModelingRoleCollection
{
	private DataModelingSandboxTabular sandboxImpl;

	public override DataModelingRole this[string id]
	{
		get
		{
			string keyForRoleIdInRoleList = GetKeyForRoleIdInRoleList(id);
			if (!string.IsNullOrEmpty(keyForRoleIdInRoleList))
			{
				return roleList[keyForRoleIdInRoleList];
			}
			return null;
		}
	}

	public DataModelingRoleCollectionTabular(DataModelingSandbox sandbox)
		: base(sandbox)
	{
		sandboxImpl = (DataModelingSandboxTabular)sandbox.Impl;
		foreach (ModelRole item in (MetadataObjectCollection<ModelRole, Model>)(object)sandboxImpl.Database.Model.Roles)
		{
			Add(item);
		}
	}

	internal void Add(ModelRole role)
	{
		DataModelingRoleTabular item = new DataModelingRoleTabular(sandboxImpl, role);
		base.Add((DataModelingRole)item);
	}

	public override void Add(string id, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission, Dictionary<string, string> tableDaxPairs)
	{
		try
		{
			DataModelingRoleTabular dataModelingRoleTabular = new DataModelingRoleTabular(sandboxImpl, name, name, description, roleMembers, permission);
			dataModelingRoleTabular.Update();
			if (permission == DataModelingRolePermission.ReadRefresh || permission == DataModelingRolePermission.Read)
			{
				foreach (KeyValuePair<string, string> tableDaxPair in tableDaxPairs)
				{
					if (!string.IsNullOrEmpty(tableDaxPair.Value))
					{
						DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)sandboxImpl.Tables[tableDaxPair.Key];
						DataModelingTablePermissionCollectionTabular dataModelingTablePermissionCollectionTabular = dataModelingTableTabular.Permissions as DataModelingTablePermissionCollectionTabular;
						dataModelingTablePermissionCollectionTabular.Add(dataModelingTableTabular, dataModelingRoleTabular, tableDaxPair.Value);
						sandboxImpl.UpdateDatabase();
					}
				}
			}
			base.Add((DataModelingRole)dataModelingRoleTabular);
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public override bool Remove(DataModelingRole item)
	{
		string roleId = item.Id;
		item.Delete();
		KeyValuePair<string, DataModelingRole> keyValuePair = roleList.Where((KeyValuePair<string, DataModelingRole> x) => x.Value.Id == roleId).FirstOrDefault();
		roleList.Remove(keyValuePair.Key);
		return true;
	}

	public override void Refresh()
	{
		if (roleList != null)
		{
			roleList.Clear();
		}
		foreach (ModelRole item in (MetadataObjectCollection<ModelRole, Model>)(object)sandboxImpl.Database.Model.Roles)
		{
			Add(item);
		}
	}

	public void UpdateRoleListId(string oldId, DataModelingRoleTabular item)
	{
		KeyValuePair<string, DataModelingRole> keyValuePair = roleList.First((KeyValuePair<string, DataModelingRole> x) => x.Key == oldId);
		roleList.Remove(keyValuePair.Key);
		roleList.Add(item.Id, item);
	}

	public override void WriteToServer()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		sandboxImpl.UpdateDatabase();
		base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[1] { "Roles" }));
	}

	public override string GetNewID()
	{
		return ((NamedMetadataObjectCollection<ModelRole, Model>)(object)sandboxImpl.Database.Model.Roles).GetNewName();
	}

	public override string GetNewName(string roleNamePrefix)
	{
		return ((NamedMetadataObjectCollection<ModelRole, Model>)(object)sandboxImpl.Database.Model.Roles).GetNewName(roleNamePrefix);
	}

	private string GetKeyForRoleIdInRoleList(string roleId)
	{
		string result = string.Empty;
		var anon = (from c in roleList
			where c.Value.Id == roleId
			select new { c.Key, c.Value }).FirstOrDefault();
		if (anon != null)
		{
			result = anon.Key;
		}
		return result;
	}
}
