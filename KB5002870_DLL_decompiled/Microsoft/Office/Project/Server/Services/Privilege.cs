using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Services;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Privilege : IDisposable
{
	private sealed class TlsContents : IDisposable
	{
		private bool _disposed;

		private int referenceCount = 1;

		private SafeTokenHandle threadHandle = new SafeTokenHandle(IntPtr.Zero);

		private bool isImpersonating;

		private static SafeTokenHandle processHandle = new SafeTokenHandle(IntPtr.Zero);

		private static readonly object syncRoot = new object();

		public int ReferenceCountValue => referenceCount;

		public SafeTokenHandle ThreadHandle => threadHandle;

		public bool IsImpersonating => isImpersonating;

		public TlsContents()
		{
			int num = 0;
			int num2 = 0;
			bool flag = true;
			if (processHandle.IsInvalid)
			{
				lock (syncRoot)
				{
					if (processHandle.IsInvalid && !NativeMethods.OpenProcessToken(NativeMethods.GetCurrentProcess(), TokenAccessLevels.Duplicate, ref processHandle))
					{
						num2 = Marshal.GetLastWin32Error();
						flag = false;
					}
				}
			}
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				if (!NativeMethods.OpenThreadToken(NativeMethods.GetCurrentThread(), TokenAccessLevels.Query | TokenAccessLevels.AdjustPrivileges, OpenAsSelf: true, ref threadHandle))
				{
					if (flag)
					{
						num = Marshal.GetLastWin32Error();
						if (num != 1008)
						{
							flag = false;
						}
						if (flag)
						{
							num = 0;
							if (!NativeMethods.DuplicateTokenEx(processHandle, TokenAccessLevels.Impersonate | TokenAccessLevels.Query | TokenAccessLevels.AdjustPrivileges, IntPtr.Zero, SecurityImpersonationLevel.Impersonation, TokenType.Impersonation, ref threadHandle))
							{
								num = Marshal.GetLastWin32Error();
								flag = false;
							}
						}
						if (flag && !NativeMethods.SetThreadToken(IntPtr.Zero, threadHandle))
						{
							num = Marshal.GetLastWin32Error();
							flag = false;
						}
						if (flag)
						{
							isImpersonating = true;
						}
					}
					else
					{
						num = num2;
					}
				}
				else
				{
					flag = true;
				}
			}
			finally
			{
				if (!flag)
				{
					Dispose();
				}
			}
			switch (num)
			{
			case 8:
				throw new OutOfMemoryException();
			case 5:
			case 1347:
				throw new UnauthorizedAccessException("The caller does not have the rights to perform the operation");
			default:
				throw new Win32Exception(num);
			case 0:
				break;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (!_disposed)
			{
				if (disposing && threadHandle != null)
				{
					threadHandle.Dispose();
					threadHandle = null;
				}
				if (isImpersonating)
				{
					NativeMethods.RevertToSelf();
				}
				_disposed = true;
			}
		}

		public void IncrementReferenceCount()
		{
			referenceCount++;
		}

		public int DecrementReferenceCount()
		{
			int num = --referenceCount;
			if (num == 0)
			{
				Dispose();
			}
			return num;
		}
	}

	internal const string CreateToken = "SeCreateTokenPrivilege";

	internal const string AssignPrimaryToken = "SeAssignPrimaryTokenPrivilege";

	internal const string LockMemory = "SeLockMemoryPrivilege";

	internal const string IncreaseQuota = "SeIncreaseQuotaPrivilege";

	internal const string UnsolicitedInput = "SeUnsolicitedInputPrivilege";

	internal const string MachineAccount = "SeMachineAccountPrivilege";

	internal const string TrustedComputingBase = "SeTcbPrivilege";

	internal const string Security = "SeSecurityPrivilege";

	internal const string TakeOwnership = "SeTakeOwnershipPrivilege";

	internal const string LoadDriver = "SeLoadDriverPrivilege";

	internal const string SystemProfile = "SeSystemProfilePrivilege";

	internal const string SystemTime = "SeSystemtimePrivilege";

	internal const string ProfileSingleProcess = "SeProfileSingleProcessPrivilege";

	internal const string IncreaseBasePriority = "SeIncreaseBasePriorityPrivilege";

	internal const string CreatePageFile = "SeCreatePagefilePrivilege";

	internal const string CreatePermanent = "SeCreatePermanentPrivilege";

	internal const string Backup = "SeBackupPrivilege";

	internal const string Restore = "SeRestorePrivilege";

	internal const string Shutdown = "SeShutdownPrivilege";

	internal const string Debug = "SeDebugPrivilege";

	internal const string Audit = "SeAuditPrivilege";

	internal const string SystemEnvironment = "SeSystemEnvironmentPrivilege";

	internal const string ChangeNotify = "SeChangeNotifyPrivilege";

	internal const string RemoteShutdown = "SeRemoteShutdownPrivilege";

	internal const string Undock = "SeUndockPrivilege";

	internal const string SyncAgent = "SeSyncAgentPrivilege";

	internal const string EnableDelegation = "SeEnableDelegationPrivilege";

	internal const string ManageVolume = "SeManageVolumePrivilege";

	internal const string Impersonate = "SeImpersonatePrivilege";

	internal const string CreateGlobal = "SeCreateGlobalPrivilege";

	internal const string TrustedCredentialManagerAccess = "SeTrustedCredManAccessPrivilege";

	internal const string ReserveProcessor = "SeReserveProcessorPrivilege";

	private static LocalDataStoreSlot tlsSlot = Thread.AllocateDataSlot();

	private static HybridDictionary privileges = new HybridDictionary();

	private static HybridDictionary luids = new HybridDictionary();

	private static ReaderWriterLock privilegeLock = new ReaderWriterLock();

	private bool needToRevert;

	private bool initialState;

	private bool stateWasChanged;

	private NativeMethods.LUID luid;

	private readonly Thread currentThread = Thread.CurrentThread;

	private TlsContents tlsContents;

	private bool _disposed;

	public bool NeedToRevert => needToRevert;

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	private static NativeMethods.LUID LuidFromPrivilege(string privilege)
	{
		NativeMethods.LUID Luid = default(NativeMethods.LUID);
		Luid.LowPart = 0u;
		Luid.HighPart = 0u;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			privilegeLock.AcquireReaderLock(-1);
			if (luids.Contains(privilege))
			{
				Luid = (NativeMethods.LUID)luids[privilege];
				privilegeLock.ReleaseReaderLock();
			}
			else
			{
				privilegeLock.ReleaseReaderLock();
				if (!NativeMethods.LookupPrivilegeValue(null, privilege, ref Luid))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					switch (lastWin32Error)
					{
					case 8:
						throw new OutOfMemoryException();
					case 5:
						throw new UnauthorizedAccessException("Caller does not have the rights to look up privilege local unique identifier");
					case 1313:
						throw new ArgumentException($"{privilege} is not a valid privilege name", "privilege");
					default:
						throw new Win32Exception(lastWin32Error);
					}
				}
				privilegeLock.AcquireWriterLock(-1);
			}
		}
		finally
		{
			if (privilegeLock.IsReaderLockHeld)
			{
				privilegeLock.ReleaseReaderLock();
			}
			if (privilegeLock.IsWriterLockHeld)
			{
				if (!luids.Contains(privilege))
				{
					luids[privilege] = Luid;
					privileges[Luid] = privilege;
				}
				privilegeLock.ReleaseWriterLock();
			}
		}
		return Luid;
	}

	public Privilege(string privilegeName)
	{
		if (privilegeName == null)
		{
			throw new ArgumentNullException("privilegeName");
		}
		luid = LuidFromPrivilege(privilegeName);
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	public void Enable()
	{
		ToggleState(enable: true);
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	public void Disable()
	{
		ToggleState(enable: false);
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	public void Revert()
	{
		int num = 0;
		if (!currentThread.Equals(Thread.CurrentThread))
		{
			throw new InvalidOperationException("Operation must take place on the thread that created the object");
		}
		if (!NeedToRevert)
		{
			return;
		}
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
		}
		finally
		{
			bool flag = true;
			try
			{
				if (stateWasChanged && (tlsContents.ReferenceCountValue > 1 || !tlsContents.IsImpersonating))
				{
					NativeMethods.TOKEN_PRIVILEGE NewState = new NativeMethods.TOKEN_PRIVILEGE
					{
						PrivilegeCount = 1u,
						Privilege = 
						{
							Luid = luid,
							Attributes = (initialState ? 2u : 0u)
						}
					};
					NativeMethods.TOKEN_PRIVILEGE PreviousState = default(NativeMethods.TOKEN_PRIVILEGE);
					uint ReturnLength = 0u;
					if (!NativeMethods.AdjustTokenPrivileges(tlsContents.ThreadHandle, DisableAllPrivileges: false, ref NewState, (uint)Marshal.SizeOf((object)PreviousState), ref PreviousState, ref ReturnLength))
					{
						num = Marshal.GetLastWin32Error();
						flag = false;
					}
				}
			}
			finally
			{
				if (flag)
				{
					Reset();
				}
			}
		}
		switch (num)
		{
		case 8:
			throw new OutOfMemoryException();
		case 5:
			throw new UnauthorizedAccessException("Caller does not have the permission to change the privilege");
		default:
			throw new Win32Exception(num);
		case 0:
			break;
		}
	}

	public static void RunWithPrivilege(string privilege, bool enabled, PrivilegedCallback callback, object state)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		Privilege privilege2 = null;
		try
		{
			privilege2 = new Privilege(privilege);
			RuntimeHelpers.PrepareConstrainedRegions();
			if (enabled)
			{
				privilege2.Enable();
			}
			else
			{
				privilege2.Disable();
			}
			callback(state);
		}
		catch
		{
			privilege2?.Revert();
			throw;
		}
		finally
		{
			if (privilege2 != null)
			{
				privilege2.Revert();
				privilege2.Dispose();
			}
		}
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
	private void ToggleState(bool enable)
	{
		int num = 0;
		if (!currentThread.Equals(Thread.CurrentThread))
		{
			throw new InvalidOperationException("Operation must take place on the thread that created the object");
		}
		if (NeedToRevert)
		{
			throw new InvalidOperationException("Must revert the privilege prior to attempting this operation");
		}
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
		}
		finally
		{
			try
			{
				tlsContents = Thread.GetData(tlsSlot) as TlsContents;
				if (tlsContents == null)
				{
					tlsContents = new TlsContents();
					Thread.SetData(tlsSlot, tlsContents);
				}
				else
				{
					tlsContents.IncrementReferenceCount();
				}
				NativeMethods.TOKEN_PRIVILEGE NewState = new NativeMethods.TOKEN_PRIVILEGE
				{
					PrivilegeCount = 1u,
					Privilege = 
					{
						Luid = luid,
						Attributes = (enable ? 2u : 0u)
					}
				};
				NativeMethods.TOKEN_PRIVILEGE PreviousState = default(NativeMethods.TOKEN_PRIVILEGE);
				uint ReturnLength = 0u;
				bool flag = NativeMethods.AdjustTokenPrivileges(tlsContents.ThreadHandle, DisableAllPrivileges: false, ref NewState, (uint)Marshal.SizeOf((object)PreviousState), ref PreviousState, ref ReturnLength);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (!flag)
				{
					num = lastWin32Error;
				}
				else if (lastWin32Error == 1300)
				{
					num = 1300;
				}
				else
				{
					initialState = (PreviousState.Privilege.Attributes & 2) != 0;
					stateWasChanged = initialState != enable;
					needToRevert = tlsContents.IsImpersonating || stateWasChanged;
				}
			}
			finally
			{
				if (!needToRevert)
				{
					Reset();
				}
			}
		}
		switch (num)
		{
		case 1300:
			throw new PrivilegeNotHeldException(privileges[luid] as string);
		case 8:
			throw new OutOfMemoryException();
		case 5:
		case 1347:
			throw new UnauthorizedAccessException("The caller does not have the right to change the privilege");
		default:
			throw new Win32Exception(num);
		case 0:
			break;
		}
	}

	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	private void Reset()
	{
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
		}
		finally
		{
			stateWasChanged = false;
			initialState = false;
			needToRevert = false;
			if (tlsContents != null && tlsContents.DecrementReferenceCount() == 0)
			{
				tlsContents = null;
				Thread.SetData(tlsSlot, null);
			}
		}
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && tlsContents != null)
			{
				tlsContents.Dispose();
				tlsContents = null;
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
