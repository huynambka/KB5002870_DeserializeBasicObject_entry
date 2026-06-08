namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingTablePermissionAmo : DataModelingTablePermission
{
	private string name;

	private DataModelingTablePermissionAmo(string roleId, string expression, string id)
	{
		base.RoleId = roleId;
		base.AllowedRowsExpression = expression;
		base.Id = id;
	}

	public DataModelingTablePermissionAmo(DataModelingRoleAmo role, string expression, string name, string id)
		: this(role.Id, expression, id)
	{
		this.name = name;
	}

	public DataModelingTablePermissionAmo(DimensionPermission permission)
		: this(((Permission)permission).RoleID, permission.AllowedRowsExpression, ((NamedComponent)permission).ID)
	{
		name = ((NamedComponent)permission).Name;
	}

	internal void RemoveMeFromDimension(DataModelingTableAmo table)
	{
		DimensionPermissionCollection dimensionPermissions = table.Dimension.DimensionPermissions;
		if (dimensionPermissions.Contains(base.Id))
		{
			dimensionPermissions.Remove(base.Id);
		}
	}

	internal void Update(DataModelingTableAmo parentTable, DataModelingRolePermission permission)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		_ = parentTable.Sandbox;
		DimensionPermissionCollection dimensionPermissions = parentTable.Dimension.DimensionPermissions;
		DimensionPermission val;
		if (dimensionPermissions.Contains(base.Id))
		{
			val = dimensionPermissions[base.Id];
		}
		else
		{
			val = new DimensionPermission(base.RoleId, name, base.Id);
			dimensionPermissions.Add(val);
		}
		val.AllowedRowsExpression = base.AllowedRowsExpression;
		SetDimensionPermission(val, permission);
	}

	private void SetDimensionPermission(DimensionPermission permission, DataModelingRolePermission dataModelingPermission)
	{
		((Permission)permission).Read = (ReadAccess)1;
		switch (dataModelingPermission)
		{
		case DataModelingRolePermission.Refresh:
		case DataModelingRolePermission.ReadRefresh:
			((Permission)permission).Process = true;
			break;
		}
	}
}
