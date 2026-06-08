namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingTablePermissionCollectionAmo : DataModelingTablePermissionCollection
{
	private DataModelingTableAmo _parentTable;

	internal DataModelingTablePermissionCollectionAmo(DataModelingTableAmo table)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		_parentTable = table;
		foreach (DimensionPermission item in (ModelComponentCollection)table.Dimension.DimensionPermissions)
		{
			DimensionPermission permission = item;
			Add(new DataModelingTablePermissionAmo(permission));
		}
	}

	internal void Add(DataModelingRoleAmo role, string expression, DataModelingRolePermission permission)
	{
		string newName = ((NamedComponentCollection)_parentTable.Dimension.DimensionPermissions).GetNewName();
		string newID = ((NamedComponentCollection)_parentTable.Dimension.DimensionPermissions).GetNewID();
		DataModelingTablePermissionAmo dataModelingTablePermissionAmo = new DataModelingTablePermissionAmo(role, expression, newName, newID);
		dataModelingTablePermissionAmo.Update(_parentTable, permission);
		Add(dataModelingTablePermissionAmo);
	}

	internal override bool RemoveItemsForRole(string roleId)
	{
		DataModelingTablePermission permissionByRole = GetPermissionByRole(roleId);
		if (permissionByRole == null)
		{
			return false;
		}
		DataModelingTablePermissionAmo dataModelingTablePermissionAmo = permissionByRole as DataModelingTablePermissionAmo;
		dataModelingTablePermissionAmo.RemoveMeFromDimension(_parentTable);
		return Remove(permissionByRole);
	}
}
