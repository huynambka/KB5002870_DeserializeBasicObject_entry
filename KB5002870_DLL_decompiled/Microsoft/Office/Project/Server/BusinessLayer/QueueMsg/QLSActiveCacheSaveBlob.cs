using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSActiveCacheSaveBlob
{
	private bool _writeLockAcquired;

	private Guid _projectGuid;

	private Guid _userGuid;

	private Guid _sessionGuid;

	private DataStoreEnum _store;

	private bool _ignoreCheckOutSession;

	internal bool WriteLockAcquired
	{
		get
		{
			return _writeLockAcquired;
		}
		set
		{
			_writeLockAcquired = value;
		}
	}

	internal Guid ProjectGuid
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

	internal Guid UserGuid
	{
		get
		{
			return _userGuid;
		}
		set
		{
			_userGuid = value;
		}
	}

	internal Guid SessionGuid
	{
		get
		{
			return _sessionGuid;
		}
		set
		{
			_sessionGuid = value;
		}
	}

	internal DataStoreEnum Store
	{
		get
		{
			return _store;
		}
		set
		{
			_store = value;
		}
	}

	internal bool IgnoreCheckOutSession
	{
		get
		{
			return _ignoreCheckOutSession;
		}
		set
		{
			_ignoreCheckOutSession = value;
		}
	}

	public QLSActiveCacheSaveBlob()
	{
		_projectGuid = Guid.Empty;
		_sessionGuid = Guid.Empty;
		_userGuid = Guid.Empty;
	}
}
