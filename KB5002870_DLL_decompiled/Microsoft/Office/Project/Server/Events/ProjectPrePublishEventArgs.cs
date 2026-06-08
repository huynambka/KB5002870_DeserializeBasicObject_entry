using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Events;

[DataContract]
[Serializable]
public class ProjectPrePublishEventArgs : PreEventArgs
{
	private string _projectName;

	private Guid _projectGuid;

	private string _wssUrl;

	private Guid _jobGuid;

	private bool _fullPublish;

	[DataMember]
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

	[DataMember]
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

	[DataMember]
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

	[DataMember]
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

	[DataMember]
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
