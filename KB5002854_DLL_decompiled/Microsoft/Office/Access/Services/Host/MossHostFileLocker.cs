using System;
using System.IO;
using System.Security.Principal;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Host;

internal sealed class MossHostFileLocker : IExcelServerFileLockerHost
{
	private delegate void MethodToExecuteOnSite(SPFile file);

	public void Lock(string fileLocation, string lockId, TimeSpan lockInterval, IIdentity identity, out FileLockInfo fileLockInfo)
	{
		ExceptionHelper.VerifyStringArgumentValid(fileLocation, "fileLocation");
		ExceptionHelper.VerifyStringArgumentValid(lockId, "lockId");
		ExceptionHelper.VerifyArgumentNonNull(lockInterval, "lockInterval");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		ULS.SendTraceTag(405637u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.Lock: Lock called. fileLocation: {0}, lockId: {1}, username: {2}", fileLocation, lockId, identity.Name);
		FileLockInfo fileLockInfoOut = FileLockInfo.None;
		MethodToExecuteOnSite method = delegate(SPFile file)
		{
			LockInternal(file, lockId, lockInterval, out fileLockInfoOut);
		};
		ExecuteOnSiteWithUserContext(fileLocation, method, identity);
		ULS.SendTraceTag(405638u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.Lock: Successfully acquired a new lock. fileLocation: {0}, lockId: {1}, username: {2}", fileLocation, lockId, identity.Name);
		fileLockInfo = fileLockInfoOut;
	}

	public void Unlock(string fileLocation, string lockId, IIdentity identity)
	{
		ExceptionHelper.VerifyStringArgumentValid(fileLocation, "fileLocation");
		ExceptionHelper.VerifyStringArgumentValid(lockId, "lockId");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		ULS.SendTraceTag(405639u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.Unlock: Unlock called. fileLocation: {0}, lockId: {1}, username: {2}", fileLocation, lockId, identity.Name);
		MethodToExecuteOnSite method = delegate(SPFile file)
		{
			ReleaseLockInternal(file, lockId);
		};
		ExecuteOnSiteWithUserContext(fileLocation, method, identity);
		ULS.SendTraceTag(405640u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.Unlock: Successfully released the lock. fileLocation: {0}, lockId: {1}, username: {2}", fileLocation, lockId, identity.Name);
	}

	public void RefreshLock(string fileLocation, string lockId, TimeSpan lockInterval, IIdentity identity, out FileLockInfo fileLockInfo)
	{
		ExceptionHelper.VerifyStringArgumentValid(fileLocation, "fileLocation");
		ExceptionHelper.VerifyStringArgumentValid(lockId, "lockId");
		ExceptionHelper.VerifyArgumentNonNull(lockInterval, "lockInterval");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		FileLockInfo fileLockInfoOut = FileLockInfo.None;
		ULS.SendTraceTag(405641u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.RefreshLock: RefreshLock called. fileLocation: {0}, lockId: {1}, username: {2}", fileLocation, lockId, identity.Name);
		MethodToExecuteOnSite method = delegate(SPFile file)
		{
			//IL_004b: Expected O, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Invalid comparison between Unknown and I4
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Invalid comparison between Unknown and I4
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Invalid comparison between Unknown and I4
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			string url = file.Url;
			SafeSPWeb safeSPWeb = new SafeSPWeb(file);
			string loginName = ((SPPrincipal)safeSPWeb.CurrentUser).LoginName;
			try
			{
				file.RefreshLock(lockId, lockInterval);
				fileLockInfoOut |= (((int)file.LockType == 0) ? FileLockInfo.Exclusive : FileLockInfo.None);
			}
			catch (SPFileLockException ex)
			{
				SPFileLockException ex2 = ex;
				ULS.SendTraceTag(405642u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.RefreshLock: Caught an SPLockException, this is expected in some cases. file Url: {0}, Exception.Type: {1}, exception: {2}", url, ex2.Type, ex2);
				if ((int)ex2.Type == 3)
				{
					if ((int)file.CheckOutType != 2 && !SharePointHelperMethods.IsEqualSPUser(file.CheckedOutByUser, file.Web.CurrentUser))
					{
						ULS.SendTraceTag(405643u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.RefreshLock: File is checked out to a different user.");
						throw NewLockExceptionFromCheckedOutState(file.CheckOutType, ((SPPrincipal)file.CheckedOutBy).LoginName, loginName, safeSPWeb);
					}
					throw new HostLockException(HostLockException.HostLockExceptionType.FileNotLocked);
				}
				if ((int)ex2.Type == 0)
				{
					if ((int)ex2.LockType == 1)
					{
						throw HostLockException.NewFileLockedException(ex2.LockId, SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex2.LockedBy));
					}
					if ((int)ex2.LockType == 0 && ShouldTryToLockExclusive(file))
					{
						throw NewLockExceptionFromExclusiveLockState(ex2.LockType, ex2.LockId, ex2.LockedBy, loginName, safeSPWeb);
					}
				}
				else if ((int)ex2.LockType == 0)
				{
					throw NewLockExceptionFromExclusiveLockState(ex2.LockType, ex2.LockId, ex2.LockedBy, loginName, safeSPWeb);
				}
				ULS.SendTraceTag(405644u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostFileLocker.RefreshLock: The type {0} of SPFileLockException isn't expected in this context. exception: {1}", ex2.Type, ex2);
				throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
			}
		};
		ExecuteOnSiteWithUserContext(fileLocation, method, identity);
		ULS.SendTraceTag(405645u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.RefreshLock: Successfully refreshed the lock. fileLocation: {0}, lockId: {1}, username: {2}", fileLocation, lockId, identity.Name);
		fileLockInfo = fileLockInfoOut;
	}

	public void CompareExchangeLock(string fileLocation, string lockId, string newLockId, TimeSpan lockInterval, IIdentity identity, out FileLockInfo fileLockInfo)
	{
		ExceptionHelper.VerifyStringArgumentValid(fileLocation, "fileLocation");
		ExceptionHelper.VerifyStringArgumentValid(lockId, "lockId");
		ExceptionHelper.VerifyStringArgumentValid(newLockId, "newLockId");
		ExceptionHelper.VerifyArgumentNonNull(lockInterval, "lockInterval");
		ExceptionHelper.VerifyArgumentNonNull(identity, "identity");
		FileLockInfo fileLockInfoOut = FileLockInfo.None;
		ULS.SendTraceTag(405646u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.CompareExchangeLock: CompareExchangeLock called. fileLocation: {0}, lockId: {1}, newLockId: {2}, username: {3}", fileLocation, lockId, newLockId, identity.Name);
		MethodToExecuteOnSite method = delegate(SPFile file)
		{
			//IL_00ee: Expected O, but got Unknown
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Invalid comparison between Unknown and I4
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Invalid comparison between Unknown and I4
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Invalid comparison between Unknown and I4
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Invalid comparison between Unknown and I4
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Invalid comparison between Unknown and I4
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			string url = file.Url;
			SafeSPWeb safeSPWeb = new SafeSPWeb(file);
			string loginName = ((SPPrincipal)safeSPWeb.CurrentUser).LoginName;
			try
			{
				SPLockType lockType = file.LockType;
				ULS.SendTraceTag(405648u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.CompareExchangeLock: About to call ConvertLock to change the lockid. file Url: {0}, LockType: {1}", url, lockType);
				if ((int)lockType != 0 && (int)lockType != 1)
				{
					ULS.SendTraceTag(405650u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.CompareExchangeLock: The file isn't locked. file Url: {0}, File.CheckOutType: {1}", url, file.CheckOutType);
					throw new HostLockException(HostLockException.HostLockExceptionType.FileNotLocked);
				}
				file.ConvertLock(lockType, lockType, lockId, newLockId, lockInterval);
				ULS.SendTraceTag(405651u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.CompareExchangeLock: Succeeded converting the lock id. file Url: {0}", url);
				fileLockInfoOut |= (((int)lockType == 0) ? FileLockInfo.Exclusive : FileLockInfo.None);
			}
			catch (SPFileLockException ex)
			{
				SPFileLockException ex2 = ex;
				ULS.SendTraceTag(405652u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.CompareExchangeLock: Caught an SPFileLockException while trying to convert the lock id, this is expected in some cases. file Url: {0}, Exception.Type: {1}, File.LockType: {2}, exception: {3}", url, ex2.Type, ex2.LockType, ex2);
				if ((int)ex2.Type == 2 || (int)ex2.Type == 1)
				{
					throw HostLockException.NewFileLockedException(ex2.LockId, SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex2.LockedBy));
				}
				if ((int)ex2.Type == 0)
				{
					if ((int)ex2.LockType == 1)
					{
						throw HostLockException.NewFileLockedException(ex2.LockId, SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex2.LockedBy));
					}
					if ((int)ex2.LockType == 0 && ShouldTryToLockExclusive(file))
					{
						throw NewLockExceptionFromExclusiveLockState(ex2.LockType, ex2.LockId, ex2.LockedBy, loginName, safeSPWeb);
					}
				}
				else if ((int)ex2.Type == 3)
				{
					ULS.SendTraceTag(405654u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.CompareExchangeLock: The file isn't locked. file Url: {0}, File.CheckOutType: {1}", url, file.CheckOutType);
					throw new HostLockException(HostLockException.HostLockExceptionType.FileNotLocked);
				}
				throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
			}
		};
		ExecuteOnSiteWithUserContext(fileLocation, method, identity);
		ULS.SendTraceTag(405655u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.CompareExchangeLock: Successfully changed the lockid of the lock. fileLocation: {0}, lockId: {1}, newLockId: {2}, username: {3}", fileLocation, lockId, newLockId, identity.Name);
		fileLockInfo = fileLockInfoOut;
	}

	private static void ExecuteOnSiteWithUserContext(string fileLocation, MethodToExecuteOnSite method, IIdentity identity)
	{
		bool catchAccessDeniedExceptionState = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		Action<IClaimsIdentity> method2 = delegate(IClaimsIdentity claimsIdentity)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Invalid comparison between Unknown and I4
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				SPUrlZone userZone = MossHostHelperMethods.GetUserZone(claimsIdentity);
				string originalString = MossHostHelperMethods.RebaseUriToUserZone(new Uri(fileLocation), userZone).OriginalString;
				using SafeSPSite safeSPSite = SharePointHelperMethods.GetSite(originalString, claimsIdentity);
				MossHostHelperMethods.VerifySiteZone(safeSPSite, userZone);
				using SafeSPWeb safeSPWeb = safeSPSite.OpenWeb();
				safeSPWeb.AllowUnsafeUpdates = true;
				SPFile file = safeSPWeb.GetFile(originalString);
				if (!file.Exists)
				{
					ULS.SendTraceTag(405656u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.ExecuteOnSiteWithUserContext: The file wasn't found or user doesn't have permissions to see the file. fileLocation: {0}, user: {1}", originalString, identity.Name);
					throw HostLockException.NewUserUnableToAcquireLockException();
				}
				ULS.SendTraceTag(405657u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.ExecuteOnSiteWithUserContext: About to operate SPFile object that has the following state: docid: {0}, etag: {1}, lockType: {2}, checkOutType: {3}, fileLocation: {4}, user: {5}", file.UniqueId, file.ETag, file.LockType, file.CheckOutType, originalString, identity.Name);
				if ((int)file.LockType != 2)
				{
					ULS.SendTraceTag(405658u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostFileLocker.ExecuteOnSiteWithUserContext: About to operate SPFile object that has the following lock state: docid: {0}, etag: {1}, lockType: {2}, checkOutType: {3}, lockId: {4}, lockedBy: {5}, lockedDate: {6}, lockExpires: {7}, fileLocation: {8}, user: {9}", file.UniqueId, file.ETag, file.LockType, file.CheckOutType, file.LockId, file.LockedByUser, file.LockedDate, file.LockExpires, originalString, identity.Name);
				}
				method(file);
			}
			catch (HostLockException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(405659u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.ExecuteOnSiteWithUserContext: An FileNotFoundException occured; this is mostly unexpected, but can happen if we lost the lock and then the file. fileLocation: {0}, user: {1}, exception: {2}", fileLocation, identity.Name, ex3);
				throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure, ex3);
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				ULS.SendTraceTag(405660u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.ExecuteOnSiteWithUserContext: An unexpected spexception occured. fileLocation: {0}, user: {1}, exception: {2}", fileLocation, identity.Name, ex5);
				throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure, (Exception)(object)ex5);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(405661u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostFileLocker.ExecuteOnSiteWithUserContext: An unexpected exception occured. fileLocation: {0}, user: {1}, exception: {2}", fileLocation, identity.Name, ex6);
				throw;
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedExceptionState;
			}
		};
		if (!MossHostHelperMethods.TryExecuteWithUserContext(identity, method2))
		{
			throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure, "Failed to impersonate user:" + identity.Name);
		}
	}

	private static void ReleaseLockInternal(SPFile file, string lockId)
	{
		//IL_0027: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		string url = file.Url;
		SafeSPWeb safeSPWeb = new SafeSPWeb(file);
		string loginName = ((SPPrincipal)safeSPWeb.CurrentUser).LoginName;
		try
		{
			file.ReleaseLock(lockId);
		}
		catch (SPFileLockException ex)
		{
			SPFileLockException ex2 = ex;
			ULS.SendTraceTag(405662u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.ReleaseLockInternal: Caught an SPLockException, this is expected in some cases. file Url: {0}, Exception.Type: {1}, exception: {2}", url, ex2.Type, ex2);
			if ((int)ex2.Type == 3)
			{
				throw new HostLockException(HostLockException.HostLockExceptionType.FileNotLocked);
			}
			if ((int)ex2.Type == 0)
			{
				if ((int)ex2.LockType == 1)
				{
					throw HostLockException.NewFileLockedException(ex2.LockId, SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex2.LockedBy));
				}
				if ((int)ex2.LockType == 0 && ShouldTryToLockExclusive(file))
				{
					throw NewLockExceptionFromExclusiveLockState(ex2.LockType, ex2.LockId, ex2.LockedBy, loginName, safeSPWeb);
				}
			}
			throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
		}
	}

	private static void LockInternal(SPFile file, string lockId, TimeSpan lockInterval, out FileLockInfo fileLockInfo)
	{
		//IL_0093: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_00fb: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Invalid comparison between Unknown and I4
		//IL_01b0: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Invalid comparison between Unknown and I4
		//IL_021e: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Invalid comparison between Unknown and I4
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Invalid comparison between Unknown and I4
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Invalid comparison between Unknown and I4
		fileLockInfo = FileLockInfo.None;
		string url = file.Url;
		SafeSPWeb safeSPWeb = new SafeSPWeb(file);
		string loginName = ((SPPrincipal)safeSPWeb.CurrentUser).LoginName;
		if (ShouldTryToLockExclusive(file))
		{
			try
			{
				ULS.SendTraceTag(405663u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: Trying to acquire a exclusive lock. file Url: {0}", url);
				file.Lock((SPLockType)0, lockId, lockInterval);
				ULS.SendTraceTag(405664u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: acquired an exclusive lock. file Url: {0}, LockType: {1}", url, file.LockType);
				fileLockInfo = FileLockInfo.Exclusive;
				return;
			}
			catch (SPFileCheckOutException ex)
			{
				SPFileCheckOutException ex2 = ex;
				ULS.SendTraceTag(405665u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: Caught an SPFileCheckedOutException while trying to acquire an exclusive lock, this is expected when the file is checked out to a different user. file Url: {0}, CheckOutType: {1}, exception: {2}", url, ex2.CheckOutType, ex2);
				if ((int)ex2.Type == 2 || (int)ex2.Type == 1)
				{
					throw NewLockExceptionFromCheckedOutState(ex2.CheckOutType, ex2.CheckedOutBy, loginName, safeSPWeb);
				}
				throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
			}
			catch (SPFileLockException ex3)
			{
				SPFileLockException ex4 = ex3;
				ULS.SendTraceTag(405667u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: Caught an SPFileLockException while trying to acquire an exclusive lock, this is expected in some cases. file Url: {0}, Exception.Type: {1}, File.LockType: {2}, exception: {3}", url, ex4.Type, ex4.LockType, ex4);
				if ((int)ex4.Type == 2 || (int)ex4.Type == 1)
				{
					throw HostLockException.NewFileLockedException(ex4.LockId, SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex4.LockedBy));
				}
				throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
			}
		}
		try
		{
			ULS.SendTraceTag(405697u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: Trying to acquire a shared lock. file Url: {0}", url);
			file.Lock((SPLockType)1, lockId, lockInterval);
		}
		catch (SPFileCheckOutException ex5)
		{
			SPFileCheckOutException ex6 = ex5;
			ULS.SendTraceTag(405698u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: Caught an SPFileCheckedOutException while trying to acquire a shared lock, this is almost never expected and caused by timing issue. file Url: {0}, CheckOutType: {1}, exception: {2}", url, ex6.CheckOutType, ex6);
			if ((int)ex6.Type == 2 || (int)ex6.Type == 1)
			{
				throw NewLockExceptionFromCheckedOutState(ex6.CheckOutType, ex6.CheckedOutBy, loginName, safeSPWeb);
			}
			throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
		}
		catch (SPFileLockException ex7)
		{
			SPFileLockException ex8 = ex7;
			ULS.SendTraceTag(405700u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostFileLocker.LockInternal: Caught an SPFileLockException while trying to acquire a shared lock, this is expected in some cases. file Url: {0}, Exception.Type: {1}, File.LockType: {2}, exception: {3}", url, ex8.Type, ex8.LockType, ex8);
			if ((int)ex8.Type == 2)
			{
				throw HostLockException.NewUserUnableToAcquireLockException(SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex8.LockedBy));
			}
			if ((int)ex8.Type == 1)
			{
				throw HostLockException.NewFileLockedException(ex8.LockId, SharePointHelperMethods.GetUserDisplayName(safeSPWeb, ex8.LockedBy));
			}
			throw new HostLockException(HostLockException.HostLockExceptionType.UnexpectedFailure);
		}
	}

	private static HostLockException NewLockExceptionFromCheckedOutState(SPCheckOutType checkOutType, string checkedOutBy, string currentUser, SafeSPWeb web)
	{
		return HostLockException.NewUserUnableToAcquireLockException(SharePointHelperMethods.GetUserDisplayName(web, checkedOutBy));
	}

	private static HostLockException NewLockExceptionFromExclusiveLockState(SPLockType lockType, string lockId, string lockedBy, string currentUser, SafeSPWeb web)
	{
		if (string.Equals(currentUser, lockedBy, StringComparison.Ordinal))
		{
			return HostLockException.NewFileLockedException(lockId, SharePointHelperMethods.GetUserDisplayName(web, lockedBy));
		}
		return HostLockException.NewUserUnableToAcquireLockException(SharePointHelperMethods.GetUserDisplayName(web, lockedBy));
	}

	private static bool ShouldTryToLockExclusive(SPFile file)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)file.CheckOutType == 0;
	}
}
