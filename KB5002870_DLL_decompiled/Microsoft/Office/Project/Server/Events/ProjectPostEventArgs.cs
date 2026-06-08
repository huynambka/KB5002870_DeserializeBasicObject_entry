using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPostEventArgs : PostEventArgs
{
	private string _projectName;

	private Guid _projectGuid;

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

	public ProjectPostEventArgs()
	{
		_isWorkingStore = true;
	}
}
