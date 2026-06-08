using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSProjectDeleteBlob
{
	private Guid _projectUID;

	private string _projectName;

	private Guid _projectVersionUID;

	private Guid _wstsServerUID;

	private string _wstsSubwebName;

	public Guid ProjectUID
	{
		get
		{
			return _projectUID;
		}
		set
		{
			_projectUID = value;
		}
	}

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

	public Guid ProjectVersionUID
	{
		get
		{
			return _projectVersionUID;
		}
		set
		{
			_projectVersionUID = value;
		}
	}

	public Guid WSTSServerUID
	{
		get
		{
			return _wstsServerUID;
		}
		set
		{
			_wstsServerUID = value;
		}
	}

	public string WSTSSubwebName
	{
		get
		{
			return _wstsSubwebName;
		}
		set
		{
			_wstsSubwebName = value;
		}
	}

	public QLSProjectDeleteBlob()
	{
		_projectUID = Guid.Empty;
		_projectVersionUID = Guid.Empty;
		_projectName = string.Empty;
		_wstsServerUID = Guid.Empty;
		_wstsSubwebName = string.Empty;
	}
}
