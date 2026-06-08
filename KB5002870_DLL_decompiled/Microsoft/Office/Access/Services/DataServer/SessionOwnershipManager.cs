using System;
using System.Globalization;
using System.Security.Principal;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class SessionOwnershipManager
{
	private const string ExcelServerLockNamepace = "xlsrv14:";

	private static readonly TimeSpan LockInterval = new TimeSpan(0, 30, 0);

	internal static void RefreshOwnership(EditSessionId editSessionId, string ownerId, IIdentity identity, out FileLockInfo fileLockInfo)
	{
		ExceptionHelper.VerifyArgumentNonNull(editSessionId, "editSessionId");
		ExceptionHelper.VerifyStringArgumentValid(ownerId, "ownerId");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		ULS.SendTraceTag(78942u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.RefreshOwnership: RefreshOwnership called. session id: {0}, ownerid: {1}, identity: {2}", editSessionId, ownerId, identity.Name);
		try
		{
			AccessServerSettings.Host.GetFileLockerInstance().RefreshLock(editSessionId.Identifier, OwnerIdToLockId(ownerId), LockInterval, identity, out fileLockInfo);
		}
		catch (HostLockException ex)
		{
			ULS.SendTraceTag(78943u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.RefreshOwnership: Failed to refresh the session owner due to a host lock exception. session id: {0}, ownerid: {1}, exception: {2}", editSessionId, ownerId, ex);
			throw NewSessionOwnershipExceptionFromHostLockException(ex);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(78944u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.RefreshOwnership: Failed to refresh the session owner due to an unexpected exception. session id: {0}, ownerid: {1}, exception: {2}", editSessionId, ownerId, ex3);
			throw new SessionOwnershipException(SessionOwnershipException.ExceptionType.UnexpectedFailure, string.Empty, ex3);
		}
	}

	internal static void ReleaseOwnership(EditSessionId editSessionId, string ownerId, IIdentity identity)
	{
		ExceptionHelper.VerifyArgumentNonNull(editSessionId, "editSessionId");
		ExceptionHelper.VerifyStringArgumentValid(ownerId, "ownerId");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		ULS.SendTraceTag(78945u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.ReleaseOwnership: ReleaseOwnership called. session id: {0}, ownerid: {1}, identity: {2}", editSessionId, ownerId, identity.Name);
		try
		{
			ApplicationHost.SessionHost.GetFileLockerInstance().Unlock(editSessionId.Identifier, OwnerIdToLockId(ownerId), identity);
		}
		catch (HostLockException ex)
		{
			ULS.SendTraceTag(78946u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.ReleaseOwneship: Failed to release the session owner due to a host lock exception. session id: {0}, ownerid: {1}, exception: {2}", editSessionId, ownerId, ex);
			throw NewSessionOwnershipExceptionFromHostLockException(ex);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(78947u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.ReleaseOwneship: Failed to release the session owner due to an unexpected exception. session id: {0}, ownerid: {1}, exception: {2}", editSessionId, ownerId, ex3);
			throw new SessionOwnershipException(SessionOwnershipException.ExceptionType.UnexpectedFailure, string.Empty, ex3);
		}
	}

	internal static void VerifySessionOwnership(EditSessionId editSessionId, string ownerId, IIdentity identity)
	{
		ExceptionHelper.VerifyArgumentNonNull(editSessionId, "editSessionId");
		ExceptionHelper.VerifyStringArgumentValid(ownerId, "ownerId");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		ULS.SendTraceTag(78976u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.VerifySessionOwnership: VerifySessionOwnership called. session id: {0}, ownerid: {1}, identity: {2}", editSessionId, ownerId, identity.Name);
		try
		{
			RefreshOwnership(editSessionId, ownerId, identity, out var _);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(78977u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.VerifySessionOwnership: VerifySessionOwnership failed. session id: {0}, ownerid: {1}, exception: {2}", editSessionId, ownerId, ex2);
			throw;
		}
	}

	internal static void SetSessionOwnership(EditSessionId editSessionId, string previousOwnerId, string newOwnerId, IIdentity identity, out FileLockInfo fileLockInfo)
	{
		ExceptionHelper.VerifyArgumentNonNull(editSessionId, "editSessionId");
		ExceptionHelper.VerifyStringArgumentValid(previousOwnerId, "previousOwnerId");
		ExceptionHelper.VerifyStringArgumentValid(newOwnerId, "newOwnerId");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		ULS.SendTraceTag(78978u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.SetSessionOwnership: SetSessionOwnership called. session id: {0}, previousownerid: {1}, newownerid: {2}, identity: {3}", editSessionId, previousOwnerId, newOwnerId, identity.Name);
		bool flag;
		bool flag3;
		do
		{
			flag = false;
			bool flag2 = !string.Equals(previousOwnerId, newOwnerId, StringComparison.Ordinal);
			flag3 = false;
			fileLockInfo = FileLockInfo.None;
			try
			{
				if (!flag2)
				{
					try
					{
						ULS.SendTraceTag(78979u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.SetSessionOwnership: prevowner==newowner try and lock the file, about to invoke Lock(). session id: {0}, previousownerid: {1}, newownerid: {2}", editSessionId, previousOwnerId, newOwnerId);
						ApplicationHost.SessionHost.GetFileLockerInstance().Lock(editSessionId.Identifier, OwnerIdToLockId(newOwnerId), LockInterval, identity, out fileLockInfo);
					}
					catch (HostLockException ex)
					{
						if (ex.ExceptionType != HostLockException.HostLockExceptionType.FileLocked)
						{
							throw;
						}
						ULS.SendTraceTag(78980u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.SetSessionOwnership: File already locked, current lockid: {0}. session id: {1}, previousownerid: {2}, newownerid: {3}", ex.LockId, editSessionId, previousOwnerId, newOwnerId);
						if (!IsExcelServiceLock(ex.LockId))
						{
							SessionOwnershipException ex2 = new SessionOwnershipException(SessionOwnershipException.ExceptionType.LockedToOtherClient, ex.LockedBy);
							throw ex2;
						}
						string text = OwnerIdFromLockId(ex.LockId);
						flag3 = string.Equals(text, newOwnerId, StringComparison.Ordinal);
						if (!flag3)
						{
							SessionOwnershipException ex3 = new SessionOwnershipException(SessionOwnershipException.ExceptionType.WrongEcs);
							ex3.OwnerId = text;
							throw ex3;
						}
					}
					continue;
				}
				try
				{
					ULS.SendTraceTag(78981u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.SetSessionOwnership: prevowner!=newowner try replace the lock id for the file, about to invoke CompareExchangeLock(). session id: {0}, previousownerid: {1}, newownerid: {2}", editSessionId, previousOwnerId, newOwnerId);
					ApplicationHost.SessionHost.GetFileLockerInstance().CompareExchangeLock(editSessionId.Identifier, OwnerIdToLockId(previousOwnerId), OwnerIdToLockId(newOwnerId), LockInterval, identity, out fileLockInfo);
				}
				catch (HostLockException ex4)
				{
					ULS.SendTraceTag(78982u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.SetSessionOwnership: Failed to replace the lock, current lockid: {0}. session id: {1}, previousownerid: {2}, newownerid: {3}", ex4.LockId, editSessionId, previousOwnerId, newOwnerId);
					if (ex4.ExceptionType == HostLockException.HostLockExceptionType.FileLocked)
					{
						ULS.SendTraceTag(78983u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.SetSessionOwnership: Failed to replace the lock, current lockid: {0}. session id: {1}, previousownerid: {2}, newownerid: {3}", ex4.LockId, editSessionId, previousOwnerId, newOwnerId);
						SessionOwnershipException ex5;
						if (!IsExcelServiceLock(ex4.LockId))
						{
							ex5 = new SessionOwnershipException(SessionOwnershipException.ExceptionType.LockedToOtherClient, ex4.LockedBy);
							throw ex5;
						}
						string ownerId = OwnerIdFromLockId(ex4.LockId);
						ex5 = new SessionOwnershipException(SessionOwnershipException.ExceptionType.WrongEcs);
						ex5.OwnerId = ownerId;
						throw ex5;
					}
					if (ex4.ExceptionType == HostLockException.HostLockExceptionType.FileNotLocked)
					{
						ULS.SendTraceTag(78985u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.SetSessionOwnership: Failed to replace the lock because a lock doesn't exists, about to try and lock instead. session id: {0}, previousownerid: {1}, newownerid: {2}", editSessionId, previousOwnerId, newOwnerId);
						flag = true;
						previousOwnerId = newOwnerId;
						continue;
					}
					throw;
				}
			}
			catch (HostLockException ex6)
			{
				ULS.SendTraceTag(78987u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.SetSessionOwnership: Failed to set the session owner due to a host lock exception. session id: {0}, previousownerid: {1}, newownerid: {2}, exception: {3}", editSessionId, previousOwnerId, newOwnerId, ex6);
				throw NewSessionOwnershipExceptionFromHostLockException(ex6);
			}
			catch (SessionOwnershipException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex9)
			{
				ULS.SendTraceTag(78988u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SessionOwnershipManager.SetSessionOwnership: SetSessionOwnership failed with an unexpected exception. session id: {0}, previousownerid: {1}, newownerid: {2}, exception: {3}", editSessionId, previousOwnerId, newOwnerId, ex9);
				throw new SessionOwnershipException(SessionOwnershipException.ExceptionType.UnexpectedFailure, string.Empty, ex9);
			}
		}
		while (flag);
		if (flag3)
		{
			ULS.SendTraceTag(78989u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SessionOwnershipManager.SetSessionOwnership: Force a refresh of the lock. session id: {0}, previousownerid: {1}, newownerid: {2}", editSessionId, previousOwnerId, newOwnerId);
			RefreshOwnership(editSessionId, newOwnerId, identity, out fileLockInfo);
		}
	}

	internal static string OwnerIdToLockId(string ownerId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { "xlsrv14:", ownerId });
	}

	internal static bool IsExcelServiceLock(string lockId)
	{
		return lockId.StartsWith("xlsrv14:", StringComparison.Ordinal);
	}

	private static string OwnerIdFromLockId(string lockId)
	{
		return lockId.Substring("xlsrv14:".Length);
	}

	private static SessionOwnershipException NewSessionOwnershipExceptionFromHostLockException(HostLockException lockException)
	{
		SessionOwnershipException ex;
		switch (lockException.ExceptionType)
		{
		case HostLockException.HostLockExceptionType.FileLocked:
			if (!IsExcelServiceLock(lockException.LockId))
			{
				ex = new SessionOwnershipException(SessionOwnershipException.ExceptionType.LockedToOtherClient, lockException.LockedBy);
				break;
			}
			ex = new SessionOwnershipException(SessionOwnershipException.ExceptionType.WrongEcs);
			ex.OwnerId = OwnerIdFromLockId(lockException.LockId);
			break;
		case HostLockException.HostLockExceptionType.UserUnableToAcquireLock:
			ex = new SessionOwnershipException(SessionOwnershipException.ExceptionType.UserUnableToAcquireLock, lockException.LockedBy);
			break;
		case HostLockException.HostLockExceptionType.FileNotLocked:
			ex = new SessionOwnershipException(SessionOwnershipException.ExceptionType.NoOwner);
			break;
		default:
			ex = new SessionOwnershipException(SessionOwnershipException.ExceptionType.UnexpectedFailure, string.Empty, lockException);
			break;
		}
		return ex;
	}
}
