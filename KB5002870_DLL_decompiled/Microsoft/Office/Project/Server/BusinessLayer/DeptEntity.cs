using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DeptEntity
{
	private Guid _entityUid;

	private SortedList<Guid, bool> _departments;

	public Guid EntityUid => _entityUid;

	public IList<Guid> Departments => _departments.Keys;

	public DeptEntity(Guid entityUid)
	{
		_entityUid = entityUid;
		_departments = new SortedList<Guid, bool>();
	}

	public void AddDepartment(Guid departmentUid)
	{
		_departments.Add(departmentUid, value: true);
	}

	public void AddUpdateDepartment(Guid departmentUid)
	{
		_departments[departmentUid] = true;
	}

	public void RemoveDepartmentIfExists(Guid departmentUid)
	{
		if (_departments.ContainsKey(departmentUid))
		{
			_departments.Remove(departmentUid);
		}
	}

	public bool ContainsDepartment(Guid departmentUid)
	{
		return _departments.ContainsKey(departmentUid);
	}
}
