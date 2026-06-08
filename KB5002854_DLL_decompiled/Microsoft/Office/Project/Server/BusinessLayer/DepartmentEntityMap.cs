using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class DepartmentEntityMap
{
	private Hashtable _map;

	public DepartmentEntityMap()
	{
		_map = new Hashtable();
	}

	public void AddEntitiesLink(Guid mainEntityUid, Guid childEntityUid)
	{
		if (!_map.ContainsKey(childEntityUid))
		{
			_map.Add(childEntityUid, mainEntityUid);
		}
	}

	public Guid GetMainEntityUid(Guid childEntityUid)
	{
		return (Guid)_map[childEntityUid];
	}
}
