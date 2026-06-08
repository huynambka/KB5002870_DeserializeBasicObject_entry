using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DepartmentHelper
{
	private delegate DeptEntity GetDeptEntityDelegate(Guid departmentUid);

	private struct DepartmentEntityEntry
	{
		private Guid _entityUid;

		private Guid _departmentUid;

		public Guid EntityUid => _entityUid;

		public Guid DepartmentUid => _departmentUid;

		public DepartmentEntityEntry(Guid entityUid, Guid departmentUid)
		{
			_entityUid = entityUid;
			_departmentUid = departmentUid;
		}
	}

	private static Guid _projectEntityTypeUid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);

	private static Guid _taskEntityTypeUid = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);

	private static Guid _resourceEntityTypeUid = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);

	private IPlatformContext _context;

	private Guid _entityTypeUid;

	private Guid _departmentEntityTypeUid;

	private DepartmentEntityMap _departmentEntityMap;

	private DeptEntities _deptEntities;

	private DeptEntities _addedDeptEntities;

	private DeptEntities _deletedDeptEntities;

	public DepartmentHelper(IPlatformContext context, Guid entityTypeUid, ModifiedDeptEntities modifiedDeptEntities, DepartmentEntityMap departmentEntityMap)
	{
		if (modifiedDeptEntities == null)
		{
			throw new ArgumentException("Modified Department Entities are required.", "modifiedDeptEntities");
		}
		if (entityTypeUid == _taskEntityTypeUid && departmentEntityMap == null)
		{
			throw new ArgumentException("Department Entity Map is required for tasks since they use Project Departments.", "departmentEntityMap");
		}
		_context = context;
		_entityTypeUid = entityTypeUid;
		_departmentEntityTypeUid = DetermineDepartmentEntityType(entityTypeUid);
		_deptEntities = new DeptEntities();
		_addedDeptEntities = modifiedDeptEntities.AddedDeptEntities;
		_deletedDeptEntities = modifiedDeptEntities.DeletedDeptEntities;
		_departmentEntityMap = departmentEntityMap;
	}

	public bool IsCustomFieldRequiredForEntity(CustomFieldDataSet.CustomFieldsRow cfrow, Guid entityUid)
	{
		if (cfrow.IsMD_PROP_DEPARTMENT_UIDNull())
		{
			return true;
		}
		if (_entityTypeUid != _projectEntityTypeUid && _entityTypeUid != _taskEntityTypeUid && _entityTypeUid != _resourceEntityTypeUid)
		{
			return true;
		}
		Guid entityUid2 = DetermineDepartmentMainEntity(_departmentEntityMap, entityUid, _entityTypeUid);
		DeptEntity deptEntity = GetDeptEntity(entityUid2, _departmentEntityTypeUid);
		return deptEntity.ContainsDepartment(cfrow.MD_PROP_DEPARTMENT_UID);
	}

	private DeptEntity GetDeptEntity(Guid entityUid, Guid entityTypeUid)
	{
		if (_deptEntities.TryGetEntity(entityUid, out var entity))
		{
			return entity;
		}
		DepartmentsDataSet departmentsDataSet = new Admin(_context).ReadDepartmentsByEntityInternal(entityUid, entityTypeUid, _context.LCID);
		entity = new DeptEntity(entityUid);
		foreach (DepartmentsDataSet.DepartmentsRow department in departmentsDataSet.Departments)
		{
			entity.AddDepartment(department.DEPARTMENT_UID);
		}
		UpdateDepartmentWithNewData(entity, _addedDeptEntities, _deletedDeptEntities);
		_deptEntities.AddEntity(entity);
		return entity;
	}

	public static ModifiedDeptEntities GetModifiedDeptEntities(DataTable customFieldsTable, string entityUidColumnName, Guid entityTypeUid)
	{
		List<DepartmentEntityEntry> addedDepartmentEntries = null;
		List<DepartmentEntityEntry> deletedDepartmentEntries = null;
		GetUpdatedDepartmentEntityEntries(customFieldsTable, entityUidColumnName, entityTypeUid, out addedDepartmentEntries, out deletedDepartmentEntries);
		return new ModifiedDeptEntities(CreateDeptEntities(addedDepartmentEntries), CreateDeptEntities(deletedDepartmentEntries));
	}

	public static DepartmentEntityMap CreateDepartmentEntityMap(DataTable customFieldValuesTable)
	{
		DepartmentEntityMap departmentEntityMap = new DepartmentEntityMap();
		foreach (DataRow row in customFieldValuesTable.Rows)
		{
			if (row.RowState != DataRowState.Deleted)
			{
				departmentEntityMap.AddEntitiesLink((Guid)row["PROJ_UID"], (Guid)row["TASK_UID"]);
			}
		}
		return departmentEntityMap;
	}

	private static Guid DetermineDepartmentEntityType(Guid entityTypeUid)
	{
		if (entityTypeUid == _projectEntityTypeUid || entityTypeUid == _taskEntityTypeUid)
		{
			return _projectEntityTypeUid;
		}
		if (entityTypeUid == _resourceEntityTypeUid)
		{
			return _resourceEntityTypeUid;
		}
		throw new ArgumentException($"Unhandled entity type: {entityTypeUid}");
	}

	private static Guid DetermineDepartmentMainEntity(DepartmentEntityMap departmentEntityMap, Guid entityUid, Guid entityTypeUid)
	{
		if (entityTypeUid == _taskEntityTypeUid)
		{
			return departmentEntityMap.GetMainEntityUid(entityUid);
		}
		return entityUid;
	}

	private static void GetUpdatedDepartmentEntityEntries(DataTable customFieldsTable, string entityUidColumnName, Guid entityTypeUid, out List<DepartmentEntityEntry> addedDepartmentEntries, out List<DepartmentEntityEntry> deletedDepartmentEntries)
	{
		addedDepartmentEntries = new List<DepartmentEntityEntry>();
		deletedDepartmentEntries = new List<DepartmentEntityEntry>();
		Guid entityCfUid;
		if (entityTypeUid == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
		{
			entityCfUid = CustomField.PROJECT_DEPARTMENT_MD_PROP_UID;
		}
		else
		{
			if (!(entityTypeUid == new Guid(EntityCollection.Entities.ResourceEntity.UniqueId)))
			{
				return;
			}
			entityCfUid = CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID;
		}
		foreach (DataRow row in customFieldsTable.Rows)
		{
			if (row.RowState == DataRowState.Added)
			{
				AddDepartmentEntityEntryFromDataRow(addedDepartmentEntries, row, DataRowVersion.Current, entityUidColumnName, entityCfUid);
			}
			else if (row.RowState == DataRowState.Modified)
			{
				AddDepartmentEntityEntryFromDataRow(deletedDepartmentEntries, row, DataRowVersion.Original, entityUidColumnName, entityCfUid);
				AddDepartmentEntityEntryFromDataRow(addedDepartmentEntries, row, DataRowVersion.Current, entityUidColumnName, entityCfUid);
			}
			else if (row.RowState == DataRowState.Deleted)
			{
				AddDepartmentEntityEntryFromDataRow(deletedDepartmentEntries, row, DataRowVersion.Original, entityUidColumnName, entityCfUid);
			}
		}
	}

	private static void AddDepartmentEntityEntryFromDataRow(List<DepartmentEntityEntry> list, DataRow row, DataRowVersion rowVersion, string entityUidColumnName, Guid entityCfUid)
	{
		if (row.HasVersion(rowVersion) && row["MD_PROP_UID", rowVersion] != DBNull.Value && (Guid)row["MD_PROP_UID", rowVersion] == entityCfUid && row["CODE_VALUE", rowVersion] != DBNull.Value)
		{
			Guid entityUid = (Guid)row[entityUidColumnName, rowVersion];
			Guid departmentUid = (Guid)row["CODE_VALUE", rowVersion];
			DepartmentEntityEntry item = new DepartmentEntityEntry(entityUid, departmentUid);
			list.Add(item);
		}
	}

	private static DeptEntities CreateDeptEntities(List<DepartmentEntityEntry> departmentEntityEntries)
	{
		DeptEntities deptEntities = new DeptEntities();
		foreach (DepartmentEntityEntry departmentEntityEntry in departmentEntityEntries)
		{
			if (!deptEntities.TryGetEntity(departmentEntityEntry.EntityUid, out var entity))
			{
				entity = new DeptEntity(departmentEntityEntry.EntityUid);
				deptEntities.AddEntity(entity);
			}
			entity.AddUpdateDepartment(departmentEntityEntry.DepartmentUid);
		}
		return deptEntities;
	}

	private static void UpdateDepartmentWithNewData(DeptEntity department, DeptEntities addedDepartments, DeptEntities deletedDepartments)
	{
		if (deletedDepartments.TryGetEntity(department.EntityUid, out var entity))
		{
			foreach (Guid department2 in entity.Departments)
			{
				department.RemoveDepartmentIfExists(department2);
			}
		}
		if (!addedDepartments.TryGetEntity(department.EntityUid, out entity))
		{
			return;
		}
		foreach (Guid department3 in entity.Departments)
		{
			department.AddUpdateDepartment(department3);
		}
	}
}
