using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSArchiveBlob
{
	private Guid _projectUID;

	private Guid _archiveUID;

	private int _retentionPolicy;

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

	public Guid ArchiveUID
	{
		get
		{
			return _archiveUID;
		}
		set
		{
			_archiveUID = value;
		}
	}

	public int RetentionPolicy
	{
		get
		{
			return _retentionPolicy;
		}
		set
		{
			_retentionPolicy = value;
		}
	}

	public QLSArchiveBlob()
	{
		_projectUID = Guid.Empty;
		_archiveUID = Guid.Empty;
	}
}
