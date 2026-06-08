using System;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectPostPublishEventArgs : PostEventArgs
{
	private string _projectName;

	private Guid _projectGuid;

	private string _wssUrl;

	private Guid _jobGuid;

	private bool _fullPublish;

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

	public string WssUrl
	{
		get
		{
			return _wssUrl;
		}
		set
		{
			_wssUrl = value;
		}
	}

	public Guid JobGuid
	{
		get
		{
			return _jobGuid;
		}
		set
		{
			_jobGuid = value;
		}
	}

	public bool FullPublish
	{
		get
		{
			return _fullPublish;
		}
		set
		{
			_fullPublish = value;
		}
	}
}
