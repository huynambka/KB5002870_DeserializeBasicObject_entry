using System;
using System.Globalization;

namespace Microsoft.Office.Access.Services.Host;

[Serializable]
internal sealed class HostLockException : Exception
{
	internal enum HostLockExceptionType
	{
		FileLocked,
		FileNotLocked,
		UserUnableToAcquireLock,
		UnexpectedFailure
	}

	private HostLockExceptionType m_exceptionType;

	private string m_lockId;

	private string m_lockedBy;

	internal HostLockExceptionType ExceptionType => m_exceptionType;

	internal string LockId
	{
		get
		{
			return m_lockId;
		}
		set
		{
			m_lockId = value;
		}
	}

	internal string LockedBy
	{
		get
		{
			return m_lockedBy;
		}
		set
		{
			m_lockedBy = value;
		}
	}

	internal HostLockException(HostLockExceptionType exceptionType)
		: this(exceptionType, string.Empty)
	{
	}

	internal HostLockException(HostLockExceptionType exceptionType, string message)
		: this(exceptionType, message, null)
	{
	}

	internal HostLockException(HostLockExceptionType exceptionType, Exception innerException)
		: this(exceptionType, string.Empty, innerException)
	{
	}

	internal HostLockException(HostLockExceptionType exceptionType, string message, Exception innerException)
		: base(message, innerException)
	{
		m_exceptionType = exceptionType;
	}

	public override string ToString()
	{
		string format = "{0}: Type:{1} LockId:{2} LockedBy:{3} {4}";
		return string.Format(CultureInfo.InvariantCulture, format, GetType().Name, m_exceptionType.ToString(), m_lockId, m_lockedBy, base.ToString());
	}

	internal static HostLockException NewFileLockedException(string lockId, string lockedBy)
	{
		HostLockException ex = new HostLockException(HostLockExceptionType.FileLocked);
		ex.LockId = lockId;
		ex.LockedBy = lockedBy;
		return ex;
	}

	internal static HostLockException NewUserUnableToAcquireLockException()
	{
		return NewUserUnableToAcquireLockException(string.Empty);
	}

	internal static HostLockException NewUserUnableToAcquireLockException(string lockedBy)
	{
		HostLockException ex = new HostLockException(HostLockExceptionType.UserUnableToAcquireLock);
		ex.LockedBy = lockedBy;
		return ex;
	}
}
