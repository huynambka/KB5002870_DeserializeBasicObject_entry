using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingTablePermissionCollection : IEnumerable<DataModelingTablePermission>, IEnumerable
{
	protected Dictionary<string, DataModelingTablePermission> permissionsDic;

	internal DataModelingTablePermissionCollection()
	{
		permissionsDic = new Dictionary<string, DataModelingTablePermission>(StringComparer.OrdinalIgnoreCase);
	}

	internal abstract bool RemoveItemsForRole(string roleId);

	public virtual bool Remove(DataModelingTablePermission permission)
	{
		if (!permissionsDic.ContainsKey(permission.RoleId))
		{
			return false;
		}
		return permissionsDic.Remove(permission.RoleId);
	}

	internal DataModelingTablePermission GetPermissionByRole(string roleId)
	{
		if (!permissionsDic.ContainsKey(roleId))
		{
			return null;
		}
		return permissionsDic[roleId];
	}

	public virtual void Add(DataModelingTablePermission permission)
	{
		permissionsDic.Add(permission.RoleId, permission);
	}

	public string ExpressionOfRole(string roleId)
	{
		if (permissionsDic.ContainsKey(roleId))
		{
			return permissionsDic[roleId].AllowedRowsExpression;
		}
		return null;
	}

	internal void Clear()
	{
		permissionsDic.Clear();
	}

	public IEnumerator<DataModelingTablePermission> GetEnumerator()
	{
		return permissionsDic.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return permissionsDic.GetEnumerator();
	}
}
