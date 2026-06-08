using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class LockedByOtherInterfaceException : IStorageException
{
	private LockFailureType _failType;

	public LockFailureType Type
	{
		get
		{
			return _failType;
		}
		set
		{
			_failType = value;
		}
	}

	public LockedByOtherInterfaceException()
	{
	}

	public LockedByOtherInterfaceException(string s)
		: base(s)
	{
	}

	public LockedByOtherInterfaceException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
