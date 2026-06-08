using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSPublishBlob
{
	private bool _fullPublish;

	private Guid _projectUID;

	private int _lastPubRev;

	private int _lastPubSum;

	private bool _wssSiteExists;

	private bool _wssSiteCreationQueued;

	private bool _existsInPublishedStore;

	private int _lockWaitCount;

	private string _wssURL;

	private int _initialPublishStatus;

	private bool _gotWriteLock;

	private Guid _projectSiteModeFeatureUID;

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

	public int LastPubRev
	{
		get
		{
			return _lastPubRev;
		}
		set
		{
			_lastPubRev = value;
		}
	}

	public int LastPubSum
	{
		get
		{
			return _lastPubSum;
		}
		set
		{
			_lastPubSum = value;
		}
	}

	public bool WssSiteExists
	{
		get
		{
			return _wssSiteExists;
		}
		set
		{
			_wssSiteExists = value;
		}
	}

	public bool WssSiteCreationQueued
	{
		get
		{
			return _wssSiteCreationQueued;
		}
		set
		{
			_wssSiteCreationQueued = value;
		}
	}

	public bool ExistsInPublishedStore
	{
		get
		{
			return _existsInPublishedStore;
		}
		set
		{
			_existsInPublishedStore = value;
		}
	}

	public int LockWaitCount
	{
		get
		{
			return _lockWaitCount;
		}
		set
		{
			_lockWaitCount = value;
		}
	}

	public string WssURL
	{
		get
		{
			return _wssURL;
		}
		set
		{
			_wssURL = value;
		}
	}

	public int InitialPublishStatus
	{
		get
		{
			return _initialPublishStatus;
		}
		set
		{
			_initialPublishStatus = value;
		}
	}

	public bool GotWriteLock
	{
		get
		{
			return _gotWriteLock;
		}
		set
		{
			_gotWriteLock = value;
		}
	}

	public Guid ProjectSiteModeFeatureUID
	{
		get
		{
			return _projectSiteModeFeatureUID;
		}
		set
		{
			_projectSiteModeFeatureUID = value;
		}
	}

	public QLSPublishBlob()
	{
		_projectUID = Guid.Empty;
		_lastPubRev = int.MinValue;
		_wssURL = string.Empty;
	}
}
