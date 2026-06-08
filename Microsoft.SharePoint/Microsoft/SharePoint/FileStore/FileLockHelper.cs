using System;
using System.Collections;
using Cobalt;
using Cobalt.Base;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001131 RID: 4401
	internal class FileLockHelper
	{
		// Token: 0x0600B098 RID: 45208 RVA: 0x0046FFD4 File Offset: 0x0046E1D4
		public FileLockHelper(SPFile file)
		{
			this._file = file;
			this._disposalEscrow = new DisposalEscrow("SPHostFile: FileLockHelper");
			this._sharedLockPartition = new CobaltTransientDataBlobPartition<SharedLockBlob>(this._file, this._disposalEscrow);
			this._sharedLockBlob = this.GetSharedLockBlob();
		}

		// Token: 0x0600B099 RID: 45209 RVA: 0x00470024 File Offset: 0x0046E224
		public FileLock GetFileLock()
		{
			if (!this._file.Exists)
			{
				return null;
			}
			LockType cobaltLockTypeFromSPLockType = CobaltUtils.GetCobaltLockTypeFromSPLockType(this._file.LockType);
			if (cobaltLockTypeFromSPLockType == LockType.None)
			{
				return null;
			}
			string lockId = this._file.LockId;
			string lockedByUserIdentity = this._file.LockedByUserIdentity;
			DateTime lockExpires = this._file.LockExpires;
			FileLock fileLock = new FileLock(new LockId(lockId), cobaltLockTypeFromSPLockType, lockedByUserIdentity, lockExpires);
			return this.PopulateClientsFromSharedLockBlob(fileLock);
		}

		// Token: 0x0600B09A RID: 45210 RVA: 0x00470098 File Offset: 0x0046E298
		public void CommitFileLockUpdate(LockUpdate lockUpdate)
		{
			if (lockUpdate == null)
			{
				return;
			}
			FileLock fileLock = this.GetFileLock();
			FileLockUtils.LockUpdateType lockUpdateType = FileLockUtils.GetLockUpdateType(fileLock, lockUpdate.Lock);
			TimeSpan timeSpan = TimeSpan.Zero;
			if (lockUpdate.Lock != null)
			{
				timeSpan = lockUpdate.Lock.Timeout - DateTime.UtcNow;
				timeSpan = timeSpan.Add(TimeSpan.FromSeconds((double)(60 - timeSpan.Seconds)));
			}
			try
			{
				FileLockUtils.LockUpdateType lockUpdateType2 = lockUpdateType;
				switch (lockUpdateType2)
				{
				case FileLockUtils.LockUpdateType.None:
					break;
				case FileLockUtils.LockUpdateType.TakeSchemaLock:
				case FileLockUtils.LockUpdateType.TakeExclusiveLock:
					this._file.Lock(CobaltUtils.GetSPLockTypeFromCobaltLockType(lockUpdate.Lock.Type), lockUpdate.Lock.LockId.ToString(), timeSpan);
					break;
				case FileLockUtils.LockUpdateType.ReleaseLock:
					this._file.ReleaseLock(fileLock.LockId.ToString());
					if (!SPKillSwitch.IsActivated(FileLockHelper.DoNotDeleteEditorsTableOnLockReleaseKillSwitchId, "02/22/2018", "DoNotDeleteEditorsTableOnLockRelease"))
					{
						this._sharedLockPartition.DeleteCobaltBlob();
					}
					else
					{
						this._sharedLockPartition.DeleteNonDefaultCobaltBlobPartitions();
						HostFileHelper.UpdateCoauthoringStatus(this._file, false);
					}
					break;
				case FileLockUtils.LockUpdateType.ConvertSchemaLockToExclusiveLock:
				case FileLockUtils.LockUpdateType.ConvertExclusiveLockToSchemaLock:
				{
					SPFile.SPLockType splockTypeFromCobaltLockType = CobaltUtils.GetSPLockTypeFromCobaltLockType(fileLock.Type);
					SPFile.SPLockType splockTypeFromCobaltLockType2 = CobaltUtils.GetSPLockTypeFromCobaltLockType(lockUpdate.Lock.Type);
					LockId lockId = fileLock.LockId;
					LockId lockId2 = lockUpdate.Lock.LockId;
					this._file.ConvertLock(splockTypeFromCobaltLockType, splockTypeFromCobaltLockType2, lockId.ToString(), lockId2.ToString(), timeSpan);
					if (splockTypeFromCobaltLockType2 == SPFile.SPLockType.Exclusive)
					{
						if (!SPKillSwitch.IsActivated(FileLockHelper.DoNotDeleteEditorsTableOnLockReleaseKillSwitchId, "02/22/2018", "DoNotDeleteEditorsTableOnLockRelease"))
						{
							this._sharedLockPartition.DeleteCobaltBlob();
						}
						else
						{
							this._sharedLockPartition.DeleteNonDefaultCobaltBlobPartitions();
							HostFileHelper.UpdateCoauthoringStatus(this._file, false);
						}
						return;
					}
					break;
				}
				case FileLockUtils.LockUpdateType.RefreshSchemaLock:
				case FileLockUtils.LockUpdateType.RefreshExclusiveLock:
					this._file.RefreshLock(lockUpdate.Lock.LockId.ToString(), timeSpan);
					break;
				default:
					if (lockUpdateType2 == FileLockUtils.LockUpdateType.Unknown)
					{
						throw new ErrorException(new Error(ErrorValue.LockRequestFail, "Unknown LockUpdateType", 0U), 0U);
					}
					break;
				}
			}
			catch (SPFileLockException ex)
			{
				if (ex.Type == SPFileLockExceptionType.NoLockExists)
				{
					throw new ErrorException(new Error(ErrorValue.FileNotLockedOnServer, ex.Message, 0U), 0U);
				}
				throw new ErrorException(new Error(ErrorValue.LockRequestFail, ex.Message, 0U), 0U);
			}
			catch (SPFileCheckOutException ex2)
			{
				if (ex2.Type == SPFileCheckOutExceptionType.NoCheckOutExists)
				{
					throw new ErrorException(new Error(ErrorValue.DocumentCheckoutRequired, ex2.Message, 0U), 0U);
				}
				throw new ErrorException(new Error(ErrorValue.LockRequestFail, ex2.Message, 0U), 0U);
			}
			catch (SPException ex3)
			{
				throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex3.ErrorCode, ex3.Message, null), 0U);
			}
			catch (Exception ex4)
			{
				throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex4.HResult, ex4.Message, null), 0U);
			}
			this.UpdateSharedLockBlob(lockUpdate);
		}

		// Token: 0x0600B09B RID: 45211 RVA: 0x004703D4 File Offset: 0x0046E5D4
		private SharedLockBlob GetSharedLockBlob()
		{
			if (!this._file.Exists)
			{
				return new SharedLockBlob();
			}
			SharedLockBlob sharedLockBlob;
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "GetSharedLockBlob", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 765))
			{
				using (new SPMonitoredScope("SPHostFile: GetSharedLockBlob", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
					{
						if (this._file.Exists)
						{
							int i = 0;
							while (i < 8)
							{
								i++;
								SharedLockBlob cobaltBlob;
								try
								{
									cobaltBlob = this._sharedLockPartition.GetCobaltBlob(true);
								}
								catch (ErrorException ex)
								{
									if (i == 8)
									{
										throw;
									}
									HostFileHelper.OnFailedStoreOperation(this._file, ex);
									continue;
								}
								catch (SPException ex2)
								{
									throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex2.ErrorCode, ex2.Message, null), 0U);
								}
								catch (Exception ex3)
								{
									throw new ErrorException(CobaltUtils.MapHResultToCobaltError(ex3.HResult, ex3.Message, null), 0U);
								}
								return cobaltBlob;
							}
							throw new ErrorException(new Error(ErrorValue.CoauthRefBlobConcurrencyViolation, 0U), 0U);
						}
						sharedLockBlob = new SharedLockBlob();
					}
				}
			}
			return sharedLockBlob;
		}

		// Token: 0x0600B09C RID: 45212 RVA: 0x00470544 File Offset: 0x0046E744
		private void UpdateSharedLockBlob(LockUpdate lockUpdate)
		{
			using (ComponentTracer.Create(ComponentId.SharePointCobaltRequestProcessing, Log.Level.Verbose, "UpdateSharedLockBlob", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPHostFile.cs", 810))
			{
				using (new SPMonitoredScope("SPHostFile: UpdateSharedLockBlob", 15000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
					{
						using (this._disposalEscrow)
						{
							this.UpdateSharedLockBlobClientTableFromLockClients(lockUpdate.Lock, this._sharedLockBlob._serializableData.ClientTable);
							this._sharedLockPartition.WriteCobaltBlob(this._sharedLockBlob);
						}
					}
				}
			}
		}

		// Token: 0x0600B09D RID: 45213 RVA: 0x00470630 File Offset: 0x0046E830
		private FileLock PopulateClientsFromSharedLockBlob(FileLock filelock)
		{
			if (this._sharedLockBlob.CountOfClients() <= 0)
			{
				return filelock;
			}
			Hashtable clientTable = this._sharedLockBlob._serializableData.ClientTable;
			foreach (object obj in clientTable.Keys)
			{
				Guid guid = Guid.Parse(obj.ToString());
				DateTime dateTime = DateTime.Parse(clientTable[obj].ToString());
				filelock = FileLock.AddClientToSchemaLock(filelock, guid, filelock.LockId, dateTime, filelock.UserName);
			}
			return filelock;
		}

		// Token: 0x0600B09E RID: 45214 RVA: 0x004706E0 File Offset: 0x0046E8E0
		private void UpdateSharedLockBlobClientTableFromLockClients(FileLock fileLock, Hashtable clientTable)
		{
			if (fileLock == null || fileLock.Clients.Count == 0)
			{
				if (clientTable != null)
				{
					clientTable.Clear();
					return;
				}
			}
			else
			{
				foreach (ArrayGuid arrayGuid in fileLock.Clients.Keys)
				{
					string text = arrayGuid.ToString();
					if (clientTable.ContainsKey(text))
					{
						clientTable[text] = fileLock.Clients[arrayGuid];
					}
					else
					{
						clientTable.Add(text, fileLock.Clients[arrayGuid]);
					}
				}
				object[] array = new object[clientTable.Count];
				clientTable.Keys.CopyTo(array, 0);
				foreach (object obj in array)
				{
					if (!fileLock.HasClient(Guid.Parse(obj.ToString())))
					{
						clientTable.Remove(obj.ToString());
					}
				}
			}
		}

		// Token: 0x04006547 RID: 25927
		internal static readonly Guid DoNotDeleteEditorsTableOnLockReleaseKillSwitchId = new Guid("f7015101-2cf5-4a84-81f6-f8f012f98a5c");

		// Token: 0x04006548 RID: 25928
		private readonly DisposalEscrow _disposalEscrow;

		// Token: 0x04006549 RID: 25929
		private readonly CobaltTransientDataBlobPartition<SharedLockBlob> _sharedLockPartition;

		// Token: 0x0400654A RID: 25930
		private readonly SharedLockBlob _sharedLockBlob;

		// Token: 0x0400654B RID: 25931
		private readonly SPFile _file;
	}
}
