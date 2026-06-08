using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataModelingTablePermissionCollectionTabular : DataModelingTablePermissionCollection
{
	private DataModelingTableTabular _parentTable;

	internal DataModelingTablePermissionCollectionTabular(DataModelingTableTabular table)
	{
		_parentTable = table;
		foreach (ModelRole item in (MetadataObjectCollection<ModelRole, Model>)(object)((MetadataObject)table.Table).Model.Roles)
		{
			foreach (TablePermission item2 in (MetadataObjectCollection<TablePermission, ModelRole>)(object)item.TablePermissions)
			{
				if (item2.Table == table.Table)
				{
					Add(new DataModelingTablePermissionTabular(item2));
				}
			}
		}
	}

	internal void Add(DataModelingTableTabular parentTable, DataModelingRoleTabular roleTabular, string expression)
	{
		string newName = ((NamedMetadataObjectCollection<TablePermission, ModelRole>)(object)roleTabular.Role.TablePermissions).GetNewName();
		string id = newName;
		DataModelingTablePermissionTabular dataModelingTablePermissionTabular = new DataModelingTablePermissionTabular(roleTabular, expression, newName, id, parentTable.Name);
		dataModelingTablePermissionTabular.Update(parentTable, roleTabular.Permission);
		Add(dataModelingTablePermissionTabular);
	}

	internal override bool RemoveItemsForRole(string roleId)
	{
		DataModelingTablePermission permissionByRole = GetPermissionByRole(roleId);
		if (permissionByRole == null)
		{
			return false;
		}
		DataModelingTablePermissionTabular dataModelingTablePermissionTabular = permissionByRole as DataModelingTablePermissionTabular;
		dataModelingTablePermissionTabular.RemoveMeFromDimension();
		return Remove(permissionByRole);
	}
}
