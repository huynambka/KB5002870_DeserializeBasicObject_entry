using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPostEntitiesDeletedEventArgs : ProjectPostEventArgs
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
