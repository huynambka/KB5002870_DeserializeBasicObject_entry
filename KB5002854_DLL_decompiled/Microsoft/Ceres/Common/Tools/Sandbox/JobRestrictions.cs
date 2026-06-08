using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.Common.Tools.Sandbox;

public sealed class JobRestrictions
{
	private UIntPtr _memoryLimitInBytes;

	private ulong _userTimeLimitInMilliSeconds;

	public ulong UserTimeLimitInMilliSeconds
	{
		get
		{
			return _userTimeLimitInMilliSeconds;
		}
		set
		{
			_userTimeLimitInMilliSeconds = value;
		}
	}

	public UIntPtr MemoryLimitInBytes
	{
		get
		{
			return _memoryLimitInBytes;
		}
		set
		{
			_memoryLimitInBytes = value;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsMemoryLimitSet()
	{
		return (_memoryLimitInBytes != UIntPtr.Zero) ? true : false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsUserTimeLimitSet()
	{
		return (_userTimeLimitInMilliSeconds != 0) ? true : false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsAnyLimitSet()
	{
		int num = ((IsMemoryLimitSet() || _userTimeLimitInMilliSeconds != 0L) ? 1 : 0);
		return (byte)num != 0;
	}
}
