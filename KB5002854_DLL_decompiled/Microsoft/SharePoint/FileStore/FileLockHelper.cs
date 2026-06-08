using System;
using System.Collections;
using Cobalt;
using Cobalt.Base;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class FileLockHelper
{
	internal static readonly Guid DoNotDeleteEditorsTableOnLockReleaseKillSwitchId = new Guid("f7015101-2cf5-4a84-81f6-f8f012f98a5c");

	private readonly DisposalEscrow _disposalEscrow;

	private readonly CobaltTransientDataBlobPartition<SharedLockBlob> _sharedLockPartition;

	private readonly SharedLockBlob _sharedLockBlob;

	private readonly SPFile _file;

	public FileLockHelper(SPFile file)
	{
		_file = file;
		_disposalEscrow = new DisposalEscrow("SPHostFile: FileLockHelper");
		_sharedLockPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(_file, _disposalEscrow);
		_sharedLockBlob = GetSharedLockBlob();
	}

	public FileLock GetFileLock()
	{
		if (!_file.Exists)
		{
			return null;
		}
		LockType cobaltLockTypeFromSPLockType = CobaltUtils.GetCobaltLockTypeFromSPLockType(_file.LockType);
		if (cobaltLockTypeFromSPLockType == LockType.None)
		{
			return null;
		}
		string lockId = _file.LockId;
		string lockedByUserIdentity = _file.LockedByUserIdentity;
		DateTime lockExpires = _file.LockExpires;
		FileLock filelock = new FileLock(new LockId(lockId), cobaltLockTypeFromSPLockType, lockedByUserIdentity, lockExpires);
		return PopulateClientsFromSharedLockBlob(filelock);
	}

	public void CommitFileLockUpdate(LockUpdate lockUpdate)
	{
		if (lockUpdate == null)
		{
			return;
		}
		FileLock fileLock = GetFileLock();
		FileLockUtils.LockUpdateType lockUpdateType = FileLockUtils.GetLockUpdateType(fileLock, lockUpdate.Lock);
		TimeSpan timeSpan = TimeSpan.Zero;
		if (lockUpdate.Lock != null)
		{
			timeSpan = lockUpdate.Lock.Timeout - DateTime.UtcNow;
			timeSpan = timeSpan.Add(TimeSpan.FromSeconds(60 - timeSpan.Seconds));
		}
		try
		{
			switch (lockUpdateType)
			{
			case FileLockUtils.LockUpdateType.TakeSchemaLock:
			case FileLockUtils.LockUpdateType.TakeExclusiveLock:
				_file.Lock(CobaltUtils.GetSPLockTypeFromCobaltLockType(lockUpdate.Lock.Type), lockUpdate.Lock.LockId.ToString(), timeSpan);
				break;
			case FileLockUtils.LockUpdateType.ReleaseLock:
				_file.ReleaseLock(fileLock.LockId.ToString());
				if (!SPKillSwitch.IsActivated(DoNotDeleteEditorsTableOnLockReleaseKillSwitchId, "02/22/2018", "DoNotDeleteEditorsTableOnLockRelease"))
				{
					_sharedLockPartition.DeleteCobaltBlob();
					break;
				}
				_sharedLockPartition.DeleteNonDefaultCobaltBlobPartitions();
				HostFileHelper.UpdateCoauthoringStatus(_file, isCoauthoring: false);
				break;
			case FileLockUtils.LockUpdateType.ConvertSchemaLockToExclusiveLock:
			case FileLockUtils.LockUpdateType.ConvertExclusiveLockToSchemaLock:
			{
				SPFile.SPLockType sPLockTypeFromCobaltLockType = CobaltUtils.GetSPLockTypeFromCobaltLockType(fileLock.Type);
				SPFile.SPLockType sPLockTypeFromCobaltLockType2 = CobaltUtils.GetSPLockTypeFromCobaltLockType(lockUpdate.Lock.Type);
				LockId lockId = fileLock.LockId;
				LockId lockId2 = lockUpdate.Lock.LockId;
				_file.ConvertLock(sPLockTypeFromCobaltLockType, sPLockTypeFromCobaltLockType2, lockId.ToString(), lockId2.ToString(), timeSpan);
				if (sPLockTypeFromCobaltLockType2 == SPFile.SPLockType.Exclusive)
				{
					if (!SPKillSwitch.IsActivated(DoNotDeleteEditorsTableOnLockReleaseKillSwitchId, "02/22/2018", "DoNotDeleteEditorsTableOnLockRelease"))
					{
						_sharedLockPartition.DeleteCobaltBlob();
						return;
					}
					_sharedLockPartition.DeleteNonDefaultCobaltBlobPartitions();
					HostFileHelper.UpdateCoauthoringStatus(_file, isCoauthoring: false);
					return;
				}
				break;
			}
			case FileLockUtils.LockUpdateType.RefreshSchemaLock:
			case FileLockUtils.LockUpdateType.RefreshExclusiveLock:
				_file.RefreshLock(lockUpdate.Lock.LockId.ToString(), timeSpan);
				break;
			case FileLockUtils.LockUpdateType.Unknown:
				throw new ErrorException(new Error(ErrorValue.LockRequestFail, "Unknown LockUpdateType"));
			}
		}
		catch (SPFileLockException ex)
		{
			if (ex.Type == SPFileLockExceptionType.NoLockExists)
			{
				throw new ErrorException(new Error(ErrorValue.FileNotLockedOnServer, ex.Message));
			}
			throw new ErrorException(new Error(ErrorValue.LockRequestFail, ex.Message));
		}
		catch (SPFileCheckOutException ex2)
		{
			if (ex2.Type == SPFileCheckOutExceptionType.NoCheckOutExists)
			{
				throw new ErrorException(new Error(ErrorValue.DocumentCheckoutRequired, ex2.Message));
			}
			throw new ErrorException(new Error(ErrorValue.LockRequestFail, ex2.Message));
		}
		catch (SPException ex3)
		{
			throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex3.ErrorCode, ex3.Message));
		}
		catch (Exception ex4)
		{
			throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex4.HResult, ex4.Message));
		}
		UpdateSharedLockBlob(lockUpdate);
	}

	private SharedLockBlob GetSharedLockBlob()
	{
		if (!_file.Exists)
		{
			return new SharedLockBlob();
		}
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetSharedLockBlob", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 765))
		{
			using (new SPMonitoredScope("SPHostFile: GetSharedLockBlob", 15000u, new SPSqlQueryCounter()))
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					if (!_file.Exists)
					{
						return new SharedLockBlob();
					}
					int num = 0;
					while (num < 8)
					{
						num++;
						SharedLockBlob cobaltBlob;
						try
						{
							cobaltBlob = _sharedLockPartition.GetCobaltBlob(fCreateIfNotExists: true);
						}
						catch (ErrorException e)
						{
							if (num == 8)
							{
								throw;
							}
							HostFileHelper.OnFailedStoreOperation(_file, e);
							continue;
						}
						catch (SPException ex)
						{
							throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex.ErrorCode, ex.Message));
						}
						catch (Exception ex2)
						{
							throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex2.HResult, ex2.Message));
						}
						return cobaltBlob;
					}
					throw new ErrorException(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation));
				}
			}
		}
	}

	private void UpdateSharedLockBlob(LockUpdate lockUpdate)
	{
		using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "UpdateSharedLockBlob", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 810))
		{
			using (new SPMonitoredScope("SPHostFile: UpdateSharedLockBlob", 15000u, new SPSqlQueryCounter()))
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					using (_disposalEscrow)
					{
						UpdateSharedLockBlobClientTableFromLockClients(lockUpdate.Lock, _sharedLockBlob._serializableData.ClientTable);
						_sharedLockPartition.WriteCobaltBlob(_sharedLockBlob);
					}
				}
			}
		}
	}

	private FileLock PopulateClientsFromSharedLockBlob(FileLock filelock)
	{
		if (_sharedLockBlob.CountOfClients() <= 0)
		{
			return filelock;
		}
		Hashtable clientTable = _sharedLockBlob._serializableData.ClientTable;
		foreach (object key in clientTable.Keys)
		{
			Guid guid = Guid.Parse(key.ToString());
			DateTime timeout = DateTime.Parse(clientTable[key].ToString());
			filelock = FileLock.AddClientToSchemaLock(filelock, guid, filelock.LockId, timeout, filelock.UserName);
		}
		return filelock;
	}

	private void UpdateSharedLockBlobClientTableFromLockClients(FileLock fileLock, Hashtable clientTable)
	{
		if (fileLock == null || fileLock.Clients.Count == 0)
		{
			clientTable?.Clear();
			return;
		}
		foreach (ArrayGuid key2 in fileLock.Clients.Keys)
		{
			string key = key2.ToString();
			if (clientTable.ContainsKey(key))
			{
				clientTable[key] = fileLock.Clients[key2];
			}
			else
			{
				clientTable.Add(key, fileLock.Clients[key2]);
			}
		}
		object[] array = new object[clientTable.Count];
		clientTable.Keys.CopyTo(array, 0);
		object[] array2 = array;
		foreach (object obj in array2)
		{
			if (!fileLock.HasClient(Guid.Parse(obj.ToString())))
			{
				clientTable.Remove(obj.ToString());
			}
		}
	}
}
