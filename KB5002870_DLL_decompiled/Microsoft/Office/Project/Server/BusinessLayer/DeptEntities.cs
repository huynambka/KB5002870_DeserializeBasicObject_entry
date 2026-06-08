using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DeptEntities
{
	private Dictionary<Guid, DeptEntity> _entities;

	public DeptEntities()
	{
		_entities = new Dictionary<Guid, DeptEntity>();
	}

	public void AddEntity(DeptEntity entity)
	{
		_entities.Add(entity.EntityUid, entity);
	}

	public bool TryGetEntity(Guid entityUid, out DeptEntity entity)
	{
		return _entities.TryGetValue(entityUid, out entity);
	}
}
