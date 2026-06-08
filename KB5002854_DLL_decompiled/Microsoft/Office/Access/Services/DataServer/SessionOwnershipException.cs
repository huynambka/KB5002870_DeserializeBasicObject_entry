using System;

namespace Microsoft.Office.Access.Services.DataServer;

[Serializable]
internal sealed class SessionOwnershipException : Exception
{
	internal enum ExceptionType
	{
		WrongEcs,
		NoOwner,
		LockedToOtherClient,
		UserUnableToAcquireLock,
		UnexpectedFailure
	}

	private ExceptionType m_exceptionType;

	private string m_ownerId;

	private string m_lockedBy;

	internal ExceptionType Type => m_exceptionType;

	internal string OwnerId
	{
		get
		{
			return m_ownerId;
		}
		set
		{
			m_ownerId = value;
		}
	}

	internal string LockedBy => m_lockedBy;

	internal SessionOwnershipException(ExceptionType exceptionType)
		: this(exceptionType, string.Empty)
	{
	}

	internal SessionOwnershipException(ExceptionType exceptionType, string lockedBy)
		: this(exceptionType, lockedBy, null)
	{
	}

	internal SessionOwnershipException(ExceptionType exceptionType, string lockedBy, Exception innerException)
		: base(string.Empty, innerException)
	{
		m_exceptionType = exceptionType;
		m_lockedBy = lockedBy;
	}
}
