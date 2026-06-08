using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleAmo : DataModelingRole
{
	private readonly string IdentityProvider = "MsoID";

	private DataModelingSandboxAmo _parentSandbox;

	internal DataModelingRoleAmo(DataModelingSandboxAmo sandbox, string id, string name, string description, IEnumerable roleMembers, IEnumerable roleExternalMembers, DataModelingRolePermission permission)
		: base(sandbox.Sandbox, id, name, description, permission)
	{
		_parentSandbox = sandbox;
		base.Members = new DataModelingRoleMemberCollectionAmo(sandbox.Sandbox, this);
		base.ExternalMembers = new DataModelingRoleExternalMemberCollectionAmo(sandbox.Sandbox, this);
		LoadRoleMembers(roleMembers);
		LoadRoleMembers(roleExternalMembers);
	}

	internal DataModelingRoleAmo(DataModelingSandboxAmo sandbox, string id, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission)
		: base(sandbox.Sandbox, id, name, description, permission)
	{
		_parentSandbox = sandbox;
		base.Members = new DataModelingRoleMemberCollectionAmo(sandbox.Sandbox, this);
		base.ExternalMembers = new DataModelingRoleExternalMemberCollectionAmo(sandbox.Sandbox, this);
		LoadRoleMembers(roleMembers);
	}

	internal DataModelingRoleAmo(DataModelingSandboxAmo sandbox, Role role)
		: this(sandbox, ((NamedComponent)role).ID, ((NamedComponent)role).Name, ((NamedComponent)role).Description, (IEnumerable)((Role)role).Members, (IEnumerable)((Role)role).ExternalMembers, DataModelingRolePermission.None)
	{
		base.Permission = GetPermission();
		LoadRoleMembers((IEnumerable)((Role)role).Members);
	}

	internal void Update()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		Role val2;
		if (!_parentSandbox.Database.Roles.Contains(base.Id))
		{
			Role val = new Role(base.Name, base.Id);
			((NamedComponent)val).Description = base.Description;
			val2 = val;
			_parentSandbox.Database.Roles.Add(val2);
		}
		else
		{
			val2 = _parentSandbox.Database.Roles[base.Id];
		}
		((NamedComponent)val2).Description = base.Description;
		((NamedComponent)val2).Name = base.Name;
		UpdateMembers(val2);
		_parentSandbox.UpdateServerObject((MajorObject)(object)val2, (UpdateOptions)1);
		UpdatePermission();
		_parentSandbox.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[2] { "Roles", base.Name }));
	}

	public override void Update(DataModelingSandbox sandbox, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission, Dictionary<string, string> tableDaxPairs)
	{
		base.Name = name;
		base.Description = description;
		base.Permission = permission;
		base.Members.Clear();
		base.ExternalMembers.Clear();
		LoadRoleMembers(roleMembers);
		try
		{
			sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				foreach (KeyValuePair<string, string> tableDaxPair in tableDaxPairs)
				{
					DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)sandbox.Tables[tableDaxPair.Key];
					dataModelingTableAmo.Permissions.RemoveItemsForRole(base.Id);
					if (!string.IsNullOrEmpty(tableDaxPair.Value) && (permission == DataModelingRolePermission.Read || permission == DataModelingRolePermission.ReadRefresh))
					{
						DataModelingTablePermissionCollectionAmo dataModelingTablePermissionCollectionAmo = dataModelingTableAmo.Permissions as DataModelingTablePermissionCollectionAmo;
						dataModelingTablePermissionCollectionAmo.Add(this, tableDaxPair.Value, permission);
					}
				}
				Update();
			});
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	public override void Delete()
	{
		try
		{
			_parentSandbox.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Delete, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
			{
				if (_parentSandbox.Database.Roles.Contains(base.Id))
				{
					_ = _parentSandbox.Database.Roles[base.Id];
					DeletePermission();
					foreach (DataModelingTable table in _parentSandbox.Tables)
					{
						table.Permissions.RemoveItemsForRole(base.Id);
					}
					_parentSandbox.Database.Roles.Remove(base.Id);
				}
			});
		}
		catch (Exception ex)
		{
			throw new StorageException(ex.Message, ex);
		}
	}

	internal void LoadRoleMembers(IEnumerable roleMembers)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (roleMembers == null)
		{
			return;
		}
		foreach (object roleMember2 in roleMembers)
		{
			if (roleMember2.GetType() == typeof(string))
			{
				string text = roleMember2 as string;
				if (text.Contains("@"))
				{
					ExternalRoleMember roleExternalMember = new ExternalRoleMember(IdentityProvider, text, text);
					base.ExternalMembers.Add(new DataModelingRoleExternalMemberAmo(roleExternalMember));
				}
				else
				{
					RoleMember roleMember = new RoleMember(Convert.ToString(roleMember2, CultureInfo.CurrentCulture));
					base.Members.Add(new DataModelingRoleMemberAmo(roleMember));
				}
			}
			else if (roleMember2.GetType() == typeof(ExternalRoleMember))
			{
				ExternalRoleMember val = (ExternalRoleMember)((roleMember2 is ExternalRoleMember) ? roleMember2 : null);
				if (base.ExternalMembers.ContainsName(val.Name))
				{
					break;
				}
				base.ExternalMembers.Add(new DataModelingRoleExternalMemberAmo(val));
			}
			else
			{
				RoleMember val2 = (RoleMember)((roleMember2 is RoleMember) ? roleMember2 : null);
				if (base.Members.ContainsName(val2.Name))
				{
					break;
				}
				base.Members.Add(new DataModelingRoleMemberAmo(val2));
			}
		}
	}

	private void UpdateMembers(Role role)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		((Role)role).Members.Clear();
		((Role)role).ExternalMembers.Clear();
		foreach (DataModelingRoleMemberAmo member in base.Members)
		{
			((Role)role).Members.Add(new RoleMember(member.Name, member.Sid));
		}
		foreach (DataModelingRoleExternalMemberAmo externalMember in base.ExternalMembers)
		{
			((Role)role).ExternalMembers.Add(new ExternalRoleMember(externalMember.IdentityProvider, externalMember.ID, externalMember.Name));
		}
	}

	private void UpdatePermission()
	{
		UpdateDatabasePermission();
		UpdateCubePermission();
	}

	private void DeletePermission()
	{
		DeleteDatabasePermission();
		DeleteCubePermission();
	}

	private void DeleteDatabasePermission()
	{
		DatabasePermissionCollection databasePermissions = _parentSandbox.Database.DatabasePermissions;
		for (int num = ((ModelComponentCollection)databasePermissions).Count - 1; num >= 0; num--)
		{
			if (string.Compare(((Permission)databasePermissions[num]).RoleID, base.Id, StringComparison.Ordinal) == 0)
			{
				((ModelComponentCollection)databasePermissions).RemoveAt(num);
				break;
			}
		}
	}

	private void DeleteCubePermission()
	{
		if (_parentSandbox.Cube == null)
		{
			return;
		}
		CubePermissionCollection cubePermissions = _parentSandbox.Cube.CubePermissions;
		for (int num = ((ModelComponentCollection)cubePermissions).Count - 1; num >= 0; num--)
		{
			if (string.Compare(((Permission)cubePermissions[num]).RoleID, base.Id, StringComparison.Ordinal) == 0)
			{
				((ModelComponentCollection)cubePermissions).RemoveAt(num);
				break;
			}
		}
	}

	private DataModelingRolePermission GetPermission()
	{
		DatabasePermissionCollection databasePermissions = _parentSandbox.Database.DatabasePermissions;
		if (databasePermissions == null || ((ModelComponentCollection)databasePermissions).Count == 0)
		{
			return DataModelingRolePermission.None;
		}
		DatabasePermission databasePermissionForRole = GetDatabasePermissionForRole(databasePermissions);
		if (databasePermissionForRole == null)
		{
			return DataModelingRolePermission.None;
		}
		return CalculateDMPermissionFromDBPermission(databasePermissionForRole);
	}

	private DatabasePermission GetDatabasePermissionForRole(DatabasePermissionCollection dbPermissions)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (DatabasePermission item in (ModelComponentCollection)dbPermissions)
		{
			DatabasePermission val = item;
			if (string.Compare(((Permission)val).RoleID, base.Id, StringComparison.Ordinal) == 0)
			{
				return val;
			}
		}
		return null;
	}

	private void UpdateDatabasePermission()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		DatabasePermissionCollection databasePermissions = _parentSandbox.Database.DatabasePermissions;
		foreach (DatabasePermission item in (ModelComponentCollection)databasePermissions)
		{
			DatabasePermission val = item;
			if (string.Compare(((Permission)val).RoleID, base.Id, StringComparison.Ordinal) == 0)
			{
				SetDatabasePermission(val, base.Permission);
				return;
			}
		}
		string newID = ((NamedComponentCollection)databasePermissions).GetNewID();
		string newName = ((NamedComponentCollection)databasePermissions).GetNewName();
		DatabasePermission val2 = new DatabasePermission(base.Id, newName, newID);
		SetDatabasePermission(val2, base.Permission);
		databasePermissions.Add(val2);
		_parentSandbox.UpdateServerObject((MajorObject)(object)val2, (UpdateOptions)1);
	}

	private void UpdateCubePermission()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		if (_parentSandbox.Cube == null)
		{
			return;
		}
		CubePermissionCollection cubePermissions = _parentSandbox.Cube.CubePermissions;
		if (base.Permission == DataModelingRolePermission.None || base.Permission == DataModelingRolePermission.Administrator)
		{
			for (int i = 0; i < ((ModelComponentCollection)cubePermissions).Count; i++)
			{
				if (string.Compare(((Permission)cubePermissions[i]).RoleID, base.Id, StringComparison.Ordinal) == 0)
				{
					((ModelComponentCollection)cubePermissions).RemoveAt(i);
				}
			}
		}
		foreach (CubePermission item in (ModelComponentCollection)cubePermissions)
		{
			CubePermission val = item;
			if (string.Compare(((Permission)val).RoleID, base.Id, StringComparison.Ordinal) == 0)
			{
				SetCubePermission(val, base.Permission);
				return;
			}
		}
		string newID = ((NamedComponentCollection)cubePermissions).GetNewID();
		string newName = ((NamedComponentCollection)cubePermissions).GetNewName();
		CubePermission val2 = new CubePermission(base.Id, newName, newID);
		SetCubePermission(val2, base.Permission);
		_parentSandbox.Cube.CubePermissions.Add(val2);
		_parentSandbox.UpdateServerObject((MajorObject)(object)val2, (UpdateOptions)1);
	}

	private static DataModelingRolePermission CalculateDMPermissionFromDBPermission(DatabasePermission dbPermission)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (dbPermission.Administer)
		{
			return DataModelingRolePermission.Administrator;
		}
		DataModelingRolePermission dataModelingRolePermission = DataModelingRolePermission.None;
		if (((Permission)dbPermission).Process)
		{
			dataModelingRolePermission = DataModelingRolePermission.Refresh;
		}
		if ((int)((Permission)dbPermission).Read == 1)
		{
			dataModelingRolePermission |= DataModelingRolePermission.Read;
		}
		return dataModelingRolePermission;
	}

	private static void SetDatabasePermission(DatabasePermission dbPermission, DataModelingRolePermission dataModelingPermission)
	{
		((Permission)dbPermission).ReadDefinition = (ReadDefinitionAccess)0;
		switch (dataModelingPermission)
		{
		case DataModelingRolePermission.None:
			((Permission)dbPermission).Read = (ReadAccess)0;
			dbPermission.Administer = false;
			((Permission)dbPermission).Process = false;
			break;
		case DataModelingRolePermission.Read:
			((Permission)dbPermission).Read = (ReadAccess)1;
			dbPermission.Administer = false;
			((Permission)dbPermission).Process = false;
			break;
		case DataModelingRolePermission.Refresh:
			((Permission)dbPermission).Process = true;
			((Permission)dbPermission).Read = (ReadAccess)0;
			dbPermission.Administer = false;
			break;
		case DataModelingRolePermission.ReadRefresh:
			((Permission)dbPermission).Read = (ReadAccess)1;
			((Permission)dbPermission).Process = true;
			dbPermission.Administer = false;
			break;
		case DataModelingRolePermission.Administrator:
			dbPermission.Administer = true;
			((Permission)dbPermission).ReadDefinition = (ReadDefinitionAccess)2;
			break;
		}
	}

	private static void SetCubePermission(CubePermission cubePermission, DataModelingRolePermission dataModelingPermission)
	{
		((Permission)cubePermission).ReadDefinition = (ReadDefinitionAccess)0;
		switch (dataModelingPermission)
		{
		case DataModelingRolePermission.Read:
			((Permission)cubePermission).Read = (ReadAccess)1;
			((Permission)cubePermission).Process = false;
			break;
		case DataModelingRolePermission.Refresh:
			((Permission)cubePermission).Process = true;
			((Permission)cubePermission).Read = (ReadAccess)0;
			break;
		case DataModelingRolePermission.ReadRefresh:
			((Permission)cubePermission).Read = (ReadAccess)1;
			((Permission)cubePermission).Process = true;
			break;
		}
	}
}
