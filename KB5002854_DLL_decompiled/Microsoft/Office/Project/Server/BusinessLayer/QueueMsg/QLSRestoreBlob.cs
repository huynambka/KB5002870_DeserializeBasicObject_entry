using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSRestoreBlob
{
	private Guid _projectUID;

	private Guid _versionUID;

	private int _revNextSeed;

	private int _revRank;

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

	public Guid VersionUID
	{
		get
		{
			return _versionUID;
		}
		set
		{
			_versionUID = value;
		}
	}

	public int RevNextSeed
	{
		get
		{
			return _revNextSeed;
		}
		set
		{
			_revNextSeed = value;
		}
	}

	public int RevRank
	{
		get
		{
			return _revRank;
		}
		set
		{
			_revRank = value;
		}
	}

	public QLSRestoreBlob()
	{
		_projectUID = Guid.Empty;
		_versionUID = Guid.Empty;
	}
}
