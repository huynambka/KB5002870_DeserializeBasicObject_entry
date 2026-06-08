using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPreEventArgs : PreEventArgs
{
	private string _projectName;

	private Guid _projectGuid;

	private ProjectDataSet _projectDataSet;

	private bool _isWorkingStore;

	public string ProjectName
	{
		get
		{
			return _projectName;
		}
		set
		{
			_projectName = value;
		}
	}

	public Guid ProjectGuid
	{
		get
		{
			return _projectGuid;
		}
		set
		{
			_projectGuid = value;
		}
	}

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

	public bool IsWorkingStore
	{
		get
		{
			return _isWorkingStore;
		}
		set
		{
			_isWorkingStore = value;
		}
	}

	public ProjectPreEventArgs()
	{
		_isWorkingStore = true;
	}
}
