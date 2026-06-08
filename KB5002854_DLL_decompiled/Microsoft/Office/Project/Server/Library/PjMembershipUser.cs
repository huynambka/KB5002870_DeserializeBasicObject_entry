using System;

namespace Microsoft.Office.Project.Server.Library;

[Obsolete("in o15")]
[Serializable]
public class PjMembershipUser : IPjMembershipUser
{
	private Guid _userId;

	private string _userName;

	private string _passwordQuestion;

	private string _comment;

	private string _email;

	private bool _isOnline;

	private DateTime _lastLoginDate;

	private DateTime _lastActivityDate;

	private bool _isLockedOut;

	private DateTime _lastLockoutDate;

	private bool _isApproved;

	private DateTime _lastPasswordChangeDate;

	private DateTime _creationDate;

	private Guid _delegateGuid;

	private string _delegateName;

	public Guid UserId
	{
		get
		{
			return _userId;
		}
		set
		{
			_userId = value;
		}
	}

	public string UserName
	{
		get
		{
			return _userName;
		}
		set
		{
			_userName = value;
		}
	}

	public string PasswordQuestion
	{
		get
		{
			return _passwordQuestion;
		}
		set
		{
			_passwordQuestion = value;
		}
	}

	public string Comment
	{
		get
		{
			return _comment;
		}
		set
		{
			_comment = value;
		}
	}

	public string Email
	{
		get
		{
			return _email;
		}
		set
		{
			_email = value;
		}
	}

	public bool IsOnline
	{
		get
		{
			return _isOnline;
		}
		set
		{
			_isOnline = value;
		}
	}

	public DateTime LastLoginDate
	{
		get
		{
			return _lastLoginDate;
		}
		set
		{
			_lastLoginDate = value;
		}
	}

	public DateTime LastActivityDate
	{
		get
		{
			return _lastActivityDate;
		}
		set
		{
			_lastActivityDate = value;
		}
	}

	public bool IsLockedOut
	{
		get
		{
			return _isLockedOut;
		}
		set
		{
			_isLockedOut = value;
		}
	}

	public DateTime LastLockoutDate
	{
		get
		{
			return _lastLockoutDate;
		}
		set
		{
			_lastLockoutDate = value;
		}
	}

	public bool IsApproved
	{
		get
		{
			return _isApproved;
		}
		set
		{
			_isApproved = value;
		}
	}

	public DateTime LastPasswordChangeDate
	{
		get
		{
			return _lastPasswordChangeDate;
		}
		set
		{
			_lastPasswordChangeDate = value;
		}
	}

	public DateTime CreationDate
	{
		get
		{
			return _creationDate;
		}
		set
		{
			_creationDate = value;
		}
	}

	public Guid DelegateGuid
	{
		get
		{
			return _delegateGuid;
		}
		set
		{
			_delegateGuid = value;
		}
	}

	public string DelegateName
	{
		get
		{
			return _delegateName;
		}
		set
		{
			_delegateName = value;
		}
	}

	public PjMembershipUser()
	{
	}

	public PjMembershipUser(Guid UserId, string UserName, string PasswordQuestion, string Comment, string Email, bool IsOnline, DateTime LastLoginDate, DateTime LastActivityDate, bool IsLockedOut, DateTime LastLockoutDate, bool IsApproved, DateTime LastPasswordChangeDate, DateTime CreationDate, Guid DelegateId, string DelegateName)
	{
		_userId = UserId;
		_userName = UserName;
		_passwordQuestion = PasswordQuestion;
		_comment = Comment;
		_email = Email;
		_isOnline = IsOnline;
		_lastLoginDate = LastLoginDate;
		_lastActivityDate = LastActivityDate;
		_isLockedOut = IsLockedOut;
		_lastLockoutDate = LastLockoutDate;
		_isApproved = IsApproved;
		_lastPasswordChangeDate = LastPasswordChangeDate;
		_creationDate = CreationDate;
		_delegateGuid = DelegateId;
		_delegateName = DelegateName;
	}
}
