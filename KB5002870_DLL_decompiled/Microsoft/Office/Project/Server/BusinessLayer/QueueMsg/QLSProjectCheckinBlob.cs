using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSProjectCheckinBlob
{
	private bool _writeLockAcquired;

	private Guid _projectGuid;

	private Guid _userGuid;

	private Guid _sessionGuid;

	private bool _force;

	private byte[] _oauthToken;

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

	internal bool Force
	{
		get
		{
			return _force;
		}
		set
		{
			_force = value;
		}
	}

	internal byte[] OAuthToken
	{
		get
		{
			return _oauthToken;
		}
		set
		{
			_oauthToken = value;
		}
	}

	public QLSProjectCheckinBlob()
	{
		_projectGuid = Guid.Empty;
		_sessionGuid = Guid.Empty;
		_userGuid = Guid.Empty;
		_oauthToken = null;
	}
}
