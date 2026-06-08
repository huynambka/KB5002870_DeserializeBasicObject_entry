using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPreEntitiesDeletingEventArgs : ProjectPreEventArgs
{
	private Guid[] _entities;

	public Guid[] Entities
	{
		get
		{
			return _entities;
		}
		set
		{
			_entities = value;
		}
	}
}
