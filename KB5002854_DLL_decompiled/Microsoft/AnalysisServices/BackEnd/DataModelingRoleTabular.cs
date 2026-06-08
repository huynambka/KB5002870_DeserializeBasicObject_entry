using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingRoleTabular : DataModelingRole
{
	private readonly string IdentityProvider = "MsoID";

	private DataModelingSandboxTabular _parentSandbox;

	public ModelRole Role
	{
		get
		{
			ModelRole result = null;
			if (((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles).Contains(base.Id))
			{
				result = ((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles)[base.Id];
			}
			return result;
		}
	}

	internal DataModelingRoleTabular(DataModelingSandboxTabular sandbox, string id, string name, string description, IEnumerable roleMembers, IEnumerable roleExternalMembers, DataModelingRolePermission permission)
		: base(sandbox.Sandbox, id, name, description, permission)
	{
		_parentSandbox = sandbox;
		base.Members = new DataModelingRoleMemberCollectionTabular(sandbox.Sandbox, this);
		base.ExternalMembers = new DataModelingRoleExternalMemberCollectionTabular(sandbox.Sandbox, this);
		LoadRoleMembers(roleMembers);
		LoadRoleMembers(roleExternalMembers);
	}

	internal DataModelingRoleTabular(DataModelingSandboxTabular sandbox, string id, string name, string description, IEnumerable<string> roleMembers, DataModelingRolePermission permission)
		: base(sandbox.Sandbox, id, name, description, permission)
	{
		_parentSandbox = sandbox;
		base.Members = new DataModelingRoleMemberCollectionTabular(sandbox.Sandbox, this);
		base.ExternalMembers = new DataModelingRoleExternalMemberCollectionTabular(sandbox.Sandbox, this);
		LoadRoleMembers(roleMembers);
	}

	internal DataModelingRoleTabular(DataModelingSandboxTabular sandbox, ModelRole role)
		: this(sandbox, ((NamedMetadataObject)role).Name, ((NamedMetadataObject)role).Name, role.Description, ((IEnumerable<ModelRoleMember>)role.Members).Where((ModelRoleMember x) => x is WindowsModelRoleMember), ((IEnumerable<ModelRoleMember>)role.Members).Where((ModelRoleMember x) => x is ExternalModelRoleMember), CalculateDMPermissionFromDBPermission(role.ModelPermission))
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		base.Permission = GetPermission(role);
		LoadRoleMembers((IEnumerable)role.Members);
	}

	internal void Update(List<string> tablesToRemove = null)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		string text = string.Empty;
		ModelRole val2;
		if (!((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles).Contains(base.Id))
		{
			ModelRole val = new ModelRole();
			((NamedMetadataObject)val).Name = base.Name;
			val.Description = base.Description;
			val2 = val;
			((MetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Database.Model.Roles).Add(val2);
		}
		else
		{
			val2 = ((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles)[base.Id];
			val2.Description = base.Description;
			try
			{
				((NamedMetadataObject)val2).Name = base.Name;
			}
			catch (Exception ex)
			{
				throw new Exception(StorageSR.FailToRenameRole(((NamedMetadataObject)val2).Name, base.Name, ex.Message));
			}
			if (!string.Equals(base.Id, base.Name))
			{
				text = base.Id;
			}
			base.Id = base.Name;
		}
		UpdateMembers(val2);
		if (tablesToRemove != null)
		{
			foreach (string item in tablesToRemove)
			{
				((NamedMetadataObjectCollection<TablePermission, ModelRole>)(object)val2.TablePermissions).Remove(item);
			}
		}
		UpdatePermission();
		_parentSandbox.UpdateDatabase();
		if (!string.IsNullOrEmpty(text))
		{
			((DataModelingRoleCollectionTabular)_parentSandbox.Sandbox.Roles).UpdateRoleListId(text, this);
		}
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
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, string> tableDaxPair in tableDaxPairs)
				{
					DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)sandbox.Tables[tableDaxPair.Key];
					DataModelingTablePermissionTabular dataModelingTablePermissionTabular = (DataModelingTablePermissionTabular)dataModelingTableTabular.Permissions.Where((DataModelingTablePermission x) => ((DataModelingTablePermissionTabular)x).RoleId == base.Id).FirstOrDefault();
					if (permission == DataModelingRolePermission.Read || permission == DataModelingRolePermission.ReadRefresh)
					{
						if (dataModelingTablePermissionTabular != null)
						{
							dataModelingTablePermissionTabular.AllowedRowsExpression = tableDaxPair.Value;
							dataModelingTablePermissionTabular.Update(dataModelingTableTabular, permission);
							if (!string.Equals(base.Id, base.Name))
							{
								dataModelingTableTabular.FixUpRoleNamesInTablePermissionsCollection(base.Id, base.Name);
							}
							if (string.IsNullOrEmpty(tableDaxPair.Value))
							{
								dataModelingTableTabular.Permissions.Remove(dataModelingTablePermissionTabular);
								list.Add(dataModelingTableTabular.Name);
							}
						}
						else if (!string.IsNullOrEmpty(tableDaxPair.Value))
						{
							DataModelingTablePermissionTabular dataModelingTablePermissionTabular2 = new DataModelingTablePermissionTabular(this, tableDaxPair.Value, name, name, tableDaxPair.Key);
							dataModelingTablePermissionTabular2.Update(dataModelingTableTabular, permission);
							dataModelingTableTabular.Permissions.Add(dataModelingTablePermissionTabular2);
						}
					}
					else
					{
						dataModelingTableTabular.Permissions.RemoveItemsForRole(base.Id);
					}
				}
				Update(list);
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
				if (((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles).Contains(base.Id))
				{
					_ = ((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles)[base.Id];
					DeletePermission();
					DeleteTablePermissions();
					((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles).Remove(base.Id);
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
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (roleMembers == null)
		{
			return;
		}
		foreach (object roleMember in roleMembers)
		{
			if (roleMember.GetType() == typeof(string))
			{
				string text = roleMember as string;
				if (text.Contains("@"))
				{
					ExternalModelRoleMember val = new ExternalModelRoleMember();
					val.IdentityProvider = IdentityProvider;
					((ModelRoleMember)val).MemberName = text;
					((ModelRoleMember)val).MemberID = text;
					base.ExternalMembers.Add(new DataModelingRoleExternalMemberTabular(val));
				}
				else
				{
					WindowsModelRoleMember val2 = new WindowsModelRoleMember();
					((ModelRoleMember)val2).MemberName = Convert.ToString(roleMember, CultureInfo.CurrentCulture);
					base.Members.Add(new DataModelingRoleMemberTabular((ModelRoleMember)(object)val2));
				}
			}
			else if (roleMember.GetType() == typeof(ExternalModelRoleMember))
			{
				ExternalModelRoleMember val3 = (ExternalModelRoleMember)((roleMember is ExternalModelRoleMember) ? roleMember : null);
				if (base.ExternalMembers.ContainsName(((ModelRoleMember)val3).MemberName))
				{
					break;
				}
				base.ExternalMembers.Add(new DataModelingRoleExternalMemberTabular(val3));
			}
			else
			{
				WindowsModelRoleMember val4 = (WindowsModelRoleMember)((roleMember is WindowsModelRoleMember) ? roleMember : null);
				if (base.Members.ContainsName(((NamedMetadataObject)val4).Name))
				{
					break;
				}
				base.Members.Add(new DataModelingRoleMemberTabular((ModelRoleMember)(object)val4));
			}
		}
	}

	private void UpdateMembers(ModelRole role)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		((MetadataObjectCollection<ModelRoleMember, ModelRole>)(object)role.Members).Clear();
		foreach (DataModelingRoleMember member in base.Members)
		{
			ModelRoleMemberCollection members = role.Members;
			WindowsModelRoleMember val = new WindowsModelRoleMember();
			((ModelRoleMember)val).MemberName = member.Name;
			((ModelRoleMember)val).MemberID = member.Sid;
			((MetadataObjectCollection<ModelRoleMember, ModelRole>)(object)members).Add((ModelRoleMember)(object)val);
		}
		foreach (DataModelingRoleExternalMember externalMember in base.ExternalMembers)
		{
			ModelRoleMemberCollection members2 = role.Members;
			ExternalModelRoleMember val2 = new ExternalModelRoleMember();
			val2.IdentityProvider = externalMember.IdentityProvider;
			((ModelRoleMember)val2).MemberID = externalMember.ID;
			((ModelRoleMember)val2).MemberName = externalMember.Name;
			((MetadataObjectCollection<ModelRoleMember, ModelRole>)(object)members2).Add((ModelRoleMember)(object)val2);
		}
	}

	private void UpdatePermission()
	{
		UpdateDatabasePermission();
	}

	private void DeletePermission()
	{
		DeleteDatabasePermission();
	}

	private void DeleteDatabasePermission()
	{
	}

	private void DeleteTablePermissions()
	{
		foreach (DataModelingTable table in _parentSandbox.Tables)
		{
			table.Permissions.RemoveItemsForRole(base.Name);
		}
	}

	private DataModelingRolePermission GetPermission(ModelRole role)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CalculateDMPermissionFromDBPermission(role.ModelPermission);
	}

	private void UpdateDatabasePermission()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ModelPermission modelPermission = MapDataModelingPermissionToModelPermission(base.Permission);
		((NamedMetadataObjectCollection<ModelRole, Model>)(object)_parentSandbox.Model.Roles)[base.Name].ModelPermission = modelPermission;
	}

	public static DataModelingRolePermission CalculateDMPermissionFromDBPermission(ModelPermission dbPermission)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		DataModelingRolePermission result = DataModelingRolePermission.None;
		switch (dbPermission - 1)
		{
		case 0:
			result = DataModelingRolePermission.None;
			break;
		case 1:
			result = DataModelingRolePermission.Read;
			break;
		case 3:
			result = DataModelingRolePermission.Refresh;
			break;
		case 2:
			result = DataModelingRolePermission.ReadRefresh;
			break;
		case 4:
			result = DataModelingRolePermission.Administrator;
			break;
		}
		return result;
	}

	public static ModelPermission MapDataModelingPermissionToModelPermission(DataModelingRolePermission dataModelingPermission)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ModelPermission result = (ModelPermission)1;
		switch (dataModelingPermission)
		{
		case DataModelingRolePermission.None:
			result = (ModelPermission)1;
			break;
		case DataModelingRolePermission.Read:
			result = (ModelPermission)2;
			break;
		case DataModelingRolePermission.Refresh:
			result = (ModelPermission)4;
			break;
		case DataModelingRolePermission.ReadRefresh:
			result = (ModelPermission)3;
			break;
		case DataModelingRolePermission.Administrator:
			result = (ModelPermission)5;
			break;
		}
		return result;
	}
}
