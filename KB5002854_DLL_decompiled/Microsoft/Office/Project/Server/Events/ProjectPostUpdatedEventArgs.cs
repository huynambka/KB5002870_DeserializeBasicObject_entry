using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPostUpdatedEventArgs : ProjectPostEventArgs
{
	private ProjectDataSet _projectDataSet;

	public ProjectDataSet ProjectDataSet
	{
		get
		{
			return _projectDataSet;
		}
		set
		{
			_projectDataSet = value;
		}
	}
}
