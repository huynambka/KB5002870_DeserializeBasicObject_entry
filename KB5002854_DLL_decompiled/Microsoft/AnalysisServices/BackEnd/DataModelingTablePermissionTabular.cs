using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingTablePermissionTabular : DataModelingTablePermission
{
	private string _name;

	private ModelRole _role;

	private string _tableName;

	public string TableName => _tableName;

	private DataModelingTablePermissionTabular(string roleId, string expression, string id, string tableName)
	{
		base.RoleId = roleId;
		base.AllowedRowsExpression = expression;
		base.Id = id;
		_tableName = tableName;
	}

	public DataModelingTablePermissionTabular(DataModelingRoleTabular role, string expression, string name, string id, string tableName)
		: this(role.Name, expression, id, tableName)
	{
		_name = name;
		_role = role.Role;
	}

	public DataModelingTablePermissionTabular(TablePermission permission)
		: this(((NamedMetadataObject)permission.Role).Name, permission.FilterExpression, ((NamedMetadataObject)permission).Name, ((NamedMetadataObject)permission.Table).Name)
	{
		_name = ((NamedMetadataObject)permission).Name;
		_role = permission.Role;
	}

	internal void RemoveMeFromDimension()
	{
		TablePermission val = ((IEnumerable<TablePermission>)_role.TablePermissions).Where((TablePermission x) => ((NamedMetadataObject)x.Table).Name == _tableName).FirstOrDefault();
		((MetadataObjectCollection<TablePermission, ModelRole>)(object)_role.TablePermissions).Remove(val);
	}

	internal void Update(DataModelingTableTabular parentTable, DataModelingRolePermission permission)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		TablePermissionCollection val = null;
		TablePermission val2 = null;
		if (_role != null)
		{
			val = _role.TablePermissions;
			val2 = ((IEnumerable<TablePermission>)val).Where((TablePermission x) => ((NamedMetadataObject)x.Table).Name == parentTable.Name).FirstOrDefault();
		}
		TablePermission val3;
		if (val2 != null)
		{
			val3 = val2;
		}
		else
		{
			val3 = new TablePermission();
			val3.Table = parentTable.Table;
			((MetadataObjectCollection<TablePermission, ModelRole>)(object)val).Add(val3);
		}
		val3.FilterExpression = base.AllowedRowsExpression;
		SetTablePermission(val3, permission);
	}

	private void SetTablePermission(TablePermission permission, DataModelingRolePermission dataModelingPermission)
	{
		switch (dataModelingPermission)
		{
		case DataModelingRolePermission.None:
			permission.Role.ModelPermission = (ModelPermission)1;
			break;
		case DataModelingRolePermission.Read:
			permission.Role.ModelPermission = (ModelPermission)2;
			break;
		case DataModelingRolePermission.Refresh:
			permission.Role.ModelPermission = (ModelPermission)4;
			break;
		case DataModelingRolePermission.ReadRefresh:
			permission.Role.ModelPermission = (ModelPermission)3;
			break;
		case DataModelingRolePermission.Administrator:
			permission.Role.ModelPermission = (ModelPermission)5;
			break;
		}
	}
}
