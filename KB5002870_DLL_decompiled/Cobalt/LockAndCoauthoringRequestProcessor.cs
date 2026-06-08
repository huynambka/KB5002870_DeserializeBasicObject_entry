using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class LockAndCoauthoringRequestProcessor : RequestExecutor
{
	protected abstract class RequestHandler<TRequest> where TRequest : Request
	{
		private HostFileUpdate _update;

		private LockUpdate _lockUpdate;

		private bool _executed;

		private PartitionUpdate _partitionUpdate;

		private FilePropertiesUpdate _filePropertiesUpdate;

		private EditorsTableUpdate _editorsTableUpdate;

		private EditorsTable _existingEditorsTable;

		private bool _existingEditorsTableLoaded;

		public bool CoauthVersionTwoSemantics { get; private set; }

		public CobaltUser CurrentUser
		{
			get
			{
				CobaltUser cobaltUser = ((PushRequestExecutionContext.Current != null) ? PushRequestExecutionContext.Current.User : null);
				return cobaltUser ?? BasicCobaltUser.Anonymous;
			}
		}

		protected FileLock LockForRead
		{
			get
			{
				if (_lockUpdate != null)
				{
					return _lockUpdate.Lock;
				}
				if (HostFile.Lock != null && HostFile.Lock.Expired)
				{
					UpdateLock(null);
					return null;
				}
				return HostFile.Lock;
			}
		}

		protected HostFile HostFile => Processor.HostFile;

		protected virtual bool ForWrite => false;

		protected virtual FilePartitionId WritePartitionId => FilePartitionId.Content;

		protected TRequest Request { get; private set; }

		protected LockAndCoauthoringRequestProcessor Processor { get; private set; }

		protected RequestHandler(TRequest request, LockAndCoauthoringRequestProcessor processor)
		{
			Request = request;
			Processor = processor;
			int num = 2;
			int num2 = 2;
			if (request.RequestBatchOptions.HasOption<GenericRequestBatchOption>())
			{
				num = request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MajorVersion;
				num2 = request.GenericRequestBatchOption.Input.ClientProtocolVersionNumber.MinorVersion;
			}
			CoauthVersionTwoSemantics = num >= 2 && num2 >= 2;
		}

		public void ExecuteRequest()
		{
			if (_executed)
			{
				throw new InvalidOperationException("Already executed");
			}
			try
			{
				if (ForWrite)
				{
					_update = HostFile.CreateUpdate(WritePartitionId);
				}
				HostFile.RefreshCoherentView();
				OnExecute();
			}
			finally
			{
				_executed = true;
			}
		}

		protected void Commit()
		{
			_update.Commit();
			_update = null;
		}

		protected void CommitAndComplete()
		{
			_update.Commit();
			_update = null;
			TRequest request = Request;
			request.SetCompletedSuccessfully();
		}

		protected void UpdateLock(FileLock fileLock)
		{
			if (_lockUpdate == null)
			{
				_lockUpdate = _update.LockUpdate;
			}
			_lockUpdate.Lock = fileLock;
		}

		protected abstract void OnExecute();

		protected void DeleteSecondaryPartitions()
		{
			if (_partitionUpdate == null)
			{
				_partitionUpdate = _update.PartitionUpdate;
			}
			_partitionUpdate.DeleteSecondaryPartitions = true;
		}

		public void SetMetadata(string key, PropertyValue value)
		{
			if (_filePropertiesUpdate == null)
			{
				_filePropertiesUpdate = _update.FilePropertiesUpdate;
			}
			_filePropertiesUpdate.Set(key, value);
		}

		public void RemoveMetadata(string key)
		{
			if (_filePropertiesUpdate == null)
			{
				_filePropertiesUpdate = _update.FilePropertiesUpdate;
			}
			_filePropertiesUpdate.Remove(key);
		}

		public void AddEditor(CobaltUser user, ArrayGuid clientId, DateTime timeout, bool hasEditPermission)
		{
			if (_editorsTableUpdate == null)
			{
				_editorsTableUpdate = _update.EditorsTableUpdate;
			}
			_editorsTableUpdate.AddEditor(user, clientId, timeout, hasEditPermission);
			AddJoinCoauthTimestampIfRequired(clientId);
		}

		public void RemoveEditor(ArrayGuid clientId)
		{
			if (_editorsTableUpdate == null)
			{
				_editorsTableUpdate = _update.EditorsTableUpdate;
			}
			_editorsTableUpdate.RemoveEditor(clientId);
		}

		public void AddProperty(ArrayGuid clientId, string key, Atom value)
		{
			if (_editorsTableUpdate == null)
			{
				_editorsTableUpdate = _update.EditorsTableUpdate;
			}
			_editorsTableUpdate.AddProperty(clientId, key, new BinaryPropertyValue(value));
		}

		public void RemoveProperty(ArrayGuid clientId, string key)
		{
			if (_editorsTableUpdate == null)
			{
				_editorsTableUpdate = _update.EditorsTableUpdate;
			}
			_editorsTableUpdate.RemoveProperty(clientId, key);
		}

		private void AddJoinCoauthTimestampIfRequired(ArrayGuid clientId)
		{
			LoadExistingEditorsTable();
			if (!_existingEditorsTable.ContainsKey(clientId))
			{
				ulong value = checked((ulong)DateTime.UtcNow.ToFileTimeUtc());
				Atom value2 = Atom.CreateFromArray(BitConverter.GetBytes(value));
				AddProperty(clientId, "JoinCoauthTime", value2);
			}
		}

		private void LoadExistingEditorsTable(bool forceRefresh = false)
		{
			if (forceRefresh)
			{
				_existingEditorsTableLoaded = false;
			}
			if (!_existingEditorsTableLoaded)
			{
				QueryEditorsTable queryEditorsTable = new QueryEditorsTable();
				HostFile.ExecuteQuery(queryEditorsTable);
				_existingEditorsTable = ((queryEditorsTable.EditorsTable == null) ? new EditorsTable() : queryEditorsTable.EditorsTable);
				_existingEditorsTableLoaded = true;
			}
		}

		protected void LockFile(LockType lockType, LockId lockId, DateTime timeout, string userName, ArrayGuid? clientId, out LockType returnLockType, out ExclusiveLockReturnReasonType exclusiveLockReturnReasonType, LockId fallbackLockId)
		{
			returnLockType = lockType;
			exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.None;
			if (!HostFile.Exists)
			{
				throw new ErrorExceptionTag(23660451u, ErrorValue.FileNotFound);
			}
			if (LockForRead != null && (LockForRead.Type != lockType || LockForRead.LockId != lockId))
			{
				throw new ErrorExceptionTag(23660480u, FileLock.GetFileAlreadyLockOnServerError(LockForRead));
			}
			if (!KillSwitch.IsActive(CheckedOutExclusiveLockCheckKillSwitchId, "02/20/2018", "CheckedOutExclusiveLockCheckKillSwitch") && HostFile.CheckOutInfo != null && HostFile.CheckOutInfo.CheckOutType != CheckOutType.None && lockType == LockType.ExclusiveLock && HostFile.CheckOutInfo.CheckedOutByUsername != userName)
			{
				throw new ErrorExceptionTag(36275214u, ErrorValue.FileAlreadyCheckedOutOnServer, HostFile.CheckOutInfo.CheckedOutByUsername);
			}
			if (HostFile.CheckOutInfo != null && HostFile.CheckOutInfo.CheckOutType != CheckOutType.None && lockType == LockType.SchemaLock)
			{
				if (HostFile.CheckOutInfo.CheckedOutByUsername != userName)
				{
					throw new ErrorExceptionTag(24380884u, ErrorValue.FileAlreadyCheckedOutOnServer, HostFile.CheckOutInfo.CheckedOutByUsername);
				}
				if (fallbackLockId.IsEmpty())
				{
					if (Request is ConvertExclusiveLockToSchemaLockRequest || Request is ConvertExclusiveLockWithCoauthTransitionRequest)
					{
						throw new ErrorExceptionTag(35726803u, ErrorValue.ConvertToSchemaFailedFileCheckedOutByCurrentUser);
					}
					throw new ErrorExceptionTag(25002767u, ErrorValue.FileAlreadyCheckedOutOnServer, HostFile.CheckOutInfo.CheckedOutByUsername);
				}
				lockId = fallbackLockId;
				lockType = LockType.ExclusiveLock;
				returnLockType = LockType.ExclusiveLock;
				exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CheckedOutByCurrentUser;
			}
			if (lockType == LockType.SchemaLock && HostFile.DisableCoauthoring)
			{
				if (fallbackLockId.IsEmpty())
				{
					throw new ErrorExceptionTag(24380885u, ErrorValue.LockNotConvertedAsCoauthDisabled);
				}
				lockId = fallbackLockId;
				lockType = LockType.ExclusiveLock;
				returnLockType = LockType.ExclusiveLock;
				exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CoauthoringDisabled;
			}
			if (LockForRead == null || LockForRead.Type == LockType.ExclusiveLock)
			{
				UpdateLock(new FileLock(lockId, lockType, userName, timeout));
				if (lockType == LockType.SchemaLock && clientId.HasValue)
				{
					UpdateLock(new FileLock(LockForRead, null, null, clientId, timeout));
				}
				return;
			}
			if (clientId.HasValue)
			{
				AddClientToSchemaLock(clientId.Value, lockId, timeout, userName);
				return;
			}
			Log.WriteTag(23660481u, ComponentId.CobaltRequests, Log.Level.Error, "Lock request failed unexpectedly");
			throw new ErrorExceptionTag(23660482u, ErrorValue.LockRequestFail);
		}

		protected void RefreshLock(LockType lockType, LockId lockId, DateTime timeout, ArrayGuid? clientId, string username)
		{
			if (!HostFile.Exists)
			{
				throw new ErrorExceptionTag(23660483u, ErrorValue.FileNotFound);
			}
			if (LockForRead != null && !LockForRead.Expired && (LockForRead.Type != lockType || LockForRead.LockId != lockId))
			{
				throw new ErrorExceptionTag(23660484u, FileLock.GetFileAlreadyLockOnServerError(LockForRead));
			}
			if (LockForRead == null)
			{
				UpdateLock(new FileLock(lockId, lockType, username, timeout));
				return;
			}
			if (LockForRead.Type == LockType.ExclusiveLock || LockForRead.Refcount == 1)
			{
				UpdateLock(new FileLock(LockForRead, username, timeout, clientId, clientId.HasValue ? new DateTime?(timeout) : ((DateTime?)null)));
				return;
			}
			if (clientId.HasValue)
			{
				AddClientToSchemaLock(clientId.Value, lockId, timeout, username);
				return;
			}
			Log.WriteTag(23660485u, ComponentId.CobaltRequests, Log.Level.Error, "Lock request failed unexpectedly");
			throw new ErrorExceptionTag(23660486u, ErrorValue.LockRequestFail);
		}

		protected void ReleaseLock(LockType lockType, LockId lockId, ArrayGuid? clientId)
		{
			if (!HostFile.Exists)
			{
				throw new ErrorExceptionTag(23660487u, ErrorValue.FileNotFound);
			}
			if (LockForRead == null || LockForRead.Expired)
			{
				return;
			}
			if (LockForRead.Type != lockType || LockForRead.LockId != lockId)
			{
				throw new ErrorExceptionTag(23660488u, FileLock.GetFileAlreadyLockOnServerError(LockForRead));
			}
			if (LockForRead.Type == LockType.ExclusiveLock)
			{
				UpdateLock(null);
			}
			else
			{
				if (LockForRead.Type != LockType.SchemaLock || !clientId.HasValue)
				{
					return;
				}
				if (LockForRead.Refcount == 1 && LockForRead.HasClient(clientId.Value))
				{
					if (KillSwitch.IsActive(DoNotDeleteEditorsTableOnLockReleaseKillSwitchId, "02/22/2018", "DoNotDeleteEditorsTableOnLockRelease"))
					{
						_update.PartitionUpdate.DeleteSecondaryPartitions = true;
					}
					else
					{
						RemoveEditor(clientId.Value);
					}
					UpdateLock(null);
				}
				else
				{
					UpdateLock(new FileLock(LockForRead, null, null, clientId.Value));
				}
			}
		}

		protected void ConvertLock(LockType previousLockType, LockId previousLockId, LockType newLockType, LockId newLockId, DateTime timeout, string username, ArrayGuid clientId)
		{
			if (!HostFile.Exists)
			{
				throw new ErrorExceptionTag(23660489u, ErrorValue.FileNotFound);
			}
			if (LockForRead != null && LockForRead.Expired)
			{
				UpdateLock(null);
			}
			if (!KillSwitch.IsActive(ReturnFileAlreadyLockedInConvertLockKillSwitchId, "02/21/2018", "ReturnFileAlreadyLockedInConvertLockKillSwitch"))
			{
				if (previousLockType != LockType.None)
				{
					if (LockForRead == null)
					{
						throw new ErrorExceptionTag(23660490u, ErrorValue.FileNotLockedOnServer);
					}
					if (LockForRead.Type != previousLockType || LockForRead.LockId != previousLockId)
					{
						throw new ErrorExceptionTag(36292176u, FileLock.GetFileAlreadyLockOnServerError(LockForRead));
					}
				}
			}
			else if (previousLockType != LockType.None && (LockForRead == null || LockForRead.Type != previousLockType || LockForRead.LockId != previousLockId))
			{
				throw new ErrorExceptionTag(36292177u, ErrorValue.FileNotLockedOnServer);
			}
			ReleaseLock(previousLockType, previousLockId, clientId);
			LockFile(newLockType, newLockId, timeout, username, clientId, out var _, out var _, LockId.Empty);
		}

		protected void AddClientToSchemaLock(ArrayGuid clientId, LockId lockId, DateTime timeout, string username)
		{
			if (DateTime.UtcNow > LockForRead.Timeout)
			{
				throw new ErrorExceptionTag(23660491u, ErrorValue.FileNotLockedOnServer);
			}
			if (LockForRead.Type != LockType.SchemaLock || LockForRead.LockId != lockId)
			{
				throw new ErrorExceptionTag(23660492u, FileLock.GetFileAlreadyLockOnServerError(LockForRead));
			}
			if (timeout > LockForRead.Timeout)
			{
				UpdateLock(new FileLock(LockForRead, username, timeout));
			}
			UpdateLock(new FileLock(LockForRead, null, null, clientId, timeout));
		}

		protected CoauthStatusType GetCoauthoringStatus()
		{
			LoadExistingEditorsTable(forceRefresh: true);
			return _existingEditorsTable.GetCoauthoringStatus();
		}

		protected void JoinCoauthoring(ArrayGuid clientId, LockId schemaLockId, DateTime timeout, CobaltUser user, bool doNotAddToEditorsTable, out LockType returnLockType, out ExclusiveLockReturnReasonType exclusiveLockReturnReasonType, LockId fallbackLockId)
		{
			if (!HostFile.Exists)
			{
				throw new ErrorExceptionTag(34627781u, ErrorValue.FileNotFound);
			}
			string text = ((user != null) ? user.DisplayName : BasicCobaltUser.Anonymous.DisplayName);
			if (!KillSwitch.IsActive(CoauthRefreshExclusiveLockKillSwitchId, "01/02/2018", "CoauthRefreshExclusiveLock"))
			{
				LogIfExistingLockExists(text, schemaLockId, fallbackLockId);
				if (LockForRead != null && LockForRead.Type == LockType.ExclusiveLock && !LockForRead.Expired && !fallbackLockId.IsEmpty() && LockForRead.LockId == fallbackLockId && LockForRead.UserName == text)
				{
					returnLockType = LockType.ExclusiveLock;
					if (HostFile.CheckOutInfo != null && HostFile.CheckOutInfo.CheckOutType != CheckOutType.None)
					{
						exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CheckedOutByCurrentUser;
					}
					else
					{
						exclusiveLockReturnReasonType = ExclusiveLockReturnReasonType.CurrentUserHasExclusiveLock;
					}
					RefreshLock(LockType.ExclusiveLock, LockForRead.LockId, timeout, null, LockForRead.UserName);
					Log.WriteTag(34627782u, ComponentId.LocksAndCoauth, Log.Level.Always, "ExclusiveLock was refreshed during a JoinCoauthRequest.");
					return;
				}
			}
			LockFile(LockType.SchemaLock, schemaLockId, timeout, text, clientId, out returnLockType, out exclusiveLockReturnReasonType, fallbackLockId);
			if (CoauthVersionTwoSemantics && !doNotAddToEditorsTable)
			{
				AddEditor(user, clientId, timeout, hasEditPermission: true);
			}
		}

		private void LogIfExistingLockExists(string userName, LockId schemaLockId, LockId exclusiveLockId)
		{
			if (LockForRead == null)
			{
				return;
			}
			if (LockForRead.Type == LockType.ExclusiveLock)
			{
				bool flag = LockForRead.LockId == exclusiveLockId;
				bool flag2 = userName == LockForRead.UserName;
				if (flag && flag2)
				{
					Log.WriteTag(34627783u, ComponentId.LocksAndCoauth, Log.Level.Always, "ExclusiveLockExists: Both ExclusiveLockId and UserName match. LockId: {0}", LockForRead.LockId);
				}
				else if (flag)
				{
					Log.WriteTag(34627784u, ComponentId.LocksAndCoauth, Log.Level.Always, "ExclusiveLockExists: ExclusiveLockId matches but UserName does not match. LockId: {0}", LockForRead.LockId);
				}
				else if (flag2)
				{
					Log.WriteTag(34627785u, ComponentId.LocksAndCoauth, Log.Level.Always, "ExclusiveLockExists: UserName matches but ExclusiveLockId does not match. LockId: {0}", LockForRead.LockId);
				}
			}
			else if (LockForRead.Type == LockType.SchemaLock)
			{
				bool flag3 = LockForRead.LockId == schemaLockId;
				bool flag4 = userName == LockForRead.UserName;
				if (flag3 && flag4)
				{
					Log.WriteTag(34627786u, ComponentId.LocksAndCoauth, Log.Level.Always, "SchemaLockExists: Both SchemaLockId and UserName match. LockId: {0}", LockForRead.LockId);
				}
				else if (flag3)
				{
					Log.WriteTag(34627787u, ComponentId.LocksAndCoauth, Log.Level.Always, "SchemaLockExists: SchemaLockId matches but UserName does not match. LockId: {0}", LockForRead.LockId);
				}
				else if (flag4)
				{
					Log.WriteTag(34627788u, ComponentId.LocksAndCoauth, Log.Level.Always, "SchemaLockExists: UserName matches but SchemaLockId does not match. LockId: {0}", LockForRead.LockId);
				}
			}
		}

		protected void ExitCoauthoring(ArrayGuid clientId, LockId schemaLockId)
		{
			if (LockForRead != null && LockForRead.Type == LockType.SchemaLock && !(LockForRead.LockId != schemaLockId))
			{
				if (CoauthVersionTwoSemantics)
				{
					RemoveEditor(clientId);
				}
				ReleaseLock(LockType.SchemaLock, schemaLockId, clientId);
			}
		}

		protected void RefreshCoauthoring(ArrayGuid clientId, LockId schemaLockId, DateTime timeout, CobaltUser user, bool doNotAddToEditorsTable)
		{
			RefreshLock(LockType.SchemaLock, schemaLockId, timeout, clientId, (user != null) ? user.DisplayName : BasicCobaltUser.Anonymous.DisplayName);
			if (CoauthVersionTwoSemantics && !doNotAddToEditorsTable)
			{
				AddEditor(user, clientId, timeout, hasEditPermission: true);
			}
		}

		protected void ConvertToExclusive(ArrayGuid clientId, LockId schemaLockId, LockId exclusiveLockId, DateTime timeout, string username, bool releaseOnConversionFailure)
		{
			if (LockForRead == null)
			{
				throw new ErrorExceptionTag(25966602u, ErrorValue.FileNotLockedOnServer);
			}
			if (LockForRead.Refcount > 1)
			{
				if (releaseOnConversionFailure)
				{
					RemoveEditor(clientId);
					throw new ErrorExceptionTag(23660494u, ErrorValue.ExitCoauthSessionAsConvertToExclusiveFailed);
				}
				throw new ErrorExceptionTag(23660495u, ErrorValue.MultipleClientsInCoauthSession);
			}
			if (!LockForRead.HasClient(clientId) || LockForRead.Type != LockType.SchemaLock)
			{
				throw new ErrorExceptionTag(23660496u, ErrorValue.InvalidCoauthSession);
			}
			if (!KillSwitch.IsActive(DoNotDeleteEditorsTableOnLockReleaseKillSwitchId, "02/22/2018", "DoNotDeleteEditorsTableOnLockRelease"))
			{
				RemoveEditor(clientId);
			}
			ConvertLock(LockType.SchemaLock, schemaLockId, LockType.ExclusiveLock, exclusiveLockId, timeout, username, clientId);
		}
	}

	protected class HandleWhoAmIRequest : RequestHandler<WhoAmIRequest>
	{
		protected override bool ForWrite => false;

		public HandleWhoAmIRequest(WhoAmIRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			WhoAmIRequest.OutputType outputType = new WhoAmIRequest.OutputType();
			if (base.CurrentUser != null)
			{
				outputType.UserEmailAddress = base.CurrentUser.Email;
				outputType.UserLogin = base.CurrentUser.Login;
				outputType.UserName = base.CurrentUser.DisplayName;
				outputType.UserSipAddress = base.CurrentUser.Email;
			}
			base.Request.Output = outputType;
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleServerTimeRequest : RequestHandler<ServerTimeRequest>
	{
		protected override bool ForWrite => false;

		public HandleServerTimeRequest(ServerTimeRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new ServerTimeRequest.OutputType
			{
				ServerTime = DateTime.UtcNow
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleLockStatusRequest : RequestHandler<LockStatusRequest>
	{
		protected override bool ForWrite => false;

		public HandleLockStatusRequest(LockStatusRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new LockStatusRequest.OutputType
			{
				LockType = ((base.LockForRead != null) ? base.LockForRead.Type : LockType.None),
				LockId = ((base.LockForRead != null) ? base.LockForRead.LockId : LockId.EmptyGuid),
				LockedBy = ((base.LockForRead != null) ? base.LockForRead.UserName : null)
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleGetExclusiveLockRequest : RequestHandler<GetExclusiveLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleGetExclusiveLockRequest(GetExclusiveLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			LockFile(LockType.ExclusiveLock, base.Request.Input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), (base.CurrentUser != null) ? base.CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, null, out var _, out var _, LockId.Empty);
			CommitAndComplete();
		}
	}

	protected class HandleRefreshExclusiveLockRequest : RequestHandler<RefreshExclusiveLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleRefreshExclusiveLockRequest(RefreshExclusiveLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			RefreshLock(LockType.ExclusiveLock, base.Request.Input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), null, (base.CurrentUser != null) ? base.CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName);
			CommitAndComplete();
		}
	}

	protected class HandleReleaseExclusiveLockRequest : RequestHandler<ReleaseExclusiveLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleReleaseExclusiveLockRequest(ReleaseExclusiveLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			ReleaseLock(LockType.ExclusiveLock, base.Request.Input.ExclusiveLockId, null);
			CommitAndComplete();
		}
	}

	protected class HandleCheckExclusiveLockAvailabilityRequest : RequestHandler<CheckExclusiveLockAvailabilityRequest>
	{
		protected override bool ForWrite => false;

		public HandleCheckExclusiveLockAvailabilityRequest(CheckExclusiveLockAvailabilityRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			if (base.LockForRead != null && (base.LockForRead.Type != LockType.ExclusiveLock || !base.LockForRead.LockId.Equals(base.Request.Input.ExclusiveLockId)))
			{
				throw new ErrorExceptionTag(23660497u, FileLock.GetFileAlreadyLockOnServerError(base.LockForRead));
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleConvertExclusiveLockToSchemaLockRequest : RequestHandler<ConvertExclusiveLockToSchemaLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleConvertExclusiveLockToSchemaLockRequest(ConvertExclusiveLockToSchemaLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			DateTime timeout = DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout);
			ConvertLock(LockType.ExclusiveLock, base.Request.Input.ExclusiveLockId, LockType.SchemaLock, base.Request.Input.SchemaLockId, timeout, (base.CurrentUser != null) ? base.CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, base.Request.Input.ClientId);
			if (base.CoauthVersionTwoSemantics && !base.Request.Input.DoNotAddToEditorsTable)
			{
				AddEditor(base.CurrentUser, base.Request.Input.ClientId, timeout, hasEditPermission: true);
			}
			CommitAndComplete();
		}
	}

	protected class HandleConvertExclusiveLockWithCoauthTransitionRequest : RequestHandler<ConvertExclusiveLockWithCoauthTransitionRequest>
	{
		protected override bool ForWrite => true;

		public HandleConvertExclusiveLockWithCoauthTransitionRequest(ConvertExclusiveLockWithCoauthTransitionRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			DateTime timeout = DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout);
			ConvertLock(LockType.ExclusiveLock, base.Request.Input.ExclusiveLockId, LockType.SchemaLock, base.Request.Input.SchemaLockId, timeout, (base.CurrentUser != null) ? base.CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, base.Request.Input.ClientId);
			if (base.CoauthVersionTwoSemantics && !base.Request.Input.DoNotAddToEditorsTable)
			{
				AddEditor(base.CurrentUser, base.Request.Input.ClientId, timeout, hasEditPermission: true);
			}
			Commit();
			base.Request.Output = new ConvertExclusiveLockWithCoauthTransitionRequest.OutputType
			{
				TransitionId = base.HostFile.Id,
				CoauthStatus = GetCoauthoringStatus()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleGetSchemaLockRequest : RequestHandler<GetSchemaLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleGetSchemaLockRequest(GetSchemaLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			JoinCoauthoring(base.Request.Input.ClientId, base.Request.Input.SchemaLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), base.CurrentUser, base.Request.Input.DoNotAddToEditorsTable, out var returnLockType, out var exclusiveLockReturnReasonType, base.Request.Input.AllowFallbackToExclusiveLock ? base.Request.Input.ExclusiveLockId : LockId.Empty);
			base.Request.Output = new GetSchemaLockRequest.OutputType
			{
				ExclusiveLockReturnReason = exclusiveLockReturnReasonType,
				Lock = returnLockType
			};
			CommitAndComplete();
		}
	}

	protected class HandleReleaseSchemaLockRequest : RequestHandler<ReleaseSchemaLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleReleaseSchemaLockRequest(ReleaseSchemaLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			ExitCoauthoring(base.Request.Input.ClientId, base.Request.Input.SchemaLockId);
			CommitAndComplete();
		}
	}

	protected class HandleRefreshSchemaLockRequest : RequestHandler<RefreshSchemaLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleRefreshSchemaLockRequest(RefreshSchemaLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			RefreshCoauthoring(base.Request.Input.ClientId, base.Request.Input.SchemaLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), base.CurrentUser, base.Request.Input.DoNotAddToEditorsTable);
			base.Request.Output = new RefreshSchemaLockRequest.OutputType
			{
				ExclusiveLockReturnReason = ExclusiveLockReturnReasonType.None,
				Lock = LockType.SchemaLock
			};
			CommitAndComplete();
		}
	}

	protected class HandleConvertSchemaLockToExclusiveLockRequest : RequestHandler<ConvertSchemaLockToExclusiveLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleConvertSchemaLockToExclusiveLockRequest(ConvertSchemaLockToExclusiveLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			ConvertToExclusive(base.Request.Input.ClientId, base.Request.Input.SchemaLockId, base.Request.Input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), (base.CurrentUser != null) ? base.CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, base.Request.Input.ReleaseLockOnConversionFailure);
			CommitAndComplete();
		}
	}

	protected class HandleCheckSchemaLockAvailabilityRequest : RequestHandler<CheckSchemaLockAvailabilityRequest>
	{
		protected override bool ForWrite => false;

		public HandleCheckSchemaLockAvailabilityRequest(CheckSchemaLockAvailabilityRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			if (base.LockForRead != null && (base.LockForRead.Type != LockType.SchemaLock || !base.Request.Input.SchemaLockId.Equals(base.LockForRead.LockId)))
			{
				throw new ErrorExceptionTag(23660499u, FileLock.GetFileAlreadyLockOnServerError(base.LockForRead));
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleJoinCoauthoringRequest : RequestHandler<JoinCoauthoringRequest>
	{
		protected override bool ForWrite => true;

		public HandleJoinCoauthoringRequest(JoinCoauthoringRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			JoinCoauthoring(base.Request.Input.ClientId, base.Request.Input.SchemaLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), base.CurrentUser, base.Request.Input.DoNotAddToEditorsTable, out var returnLockType, out var exclusiveLockReturnReasonType, base.Request.Input.AllowFallbackToExclusive ? base.Request.Input.ExclusiveLockId : LockId.Empty);
			Commit();
			base.Request.Output = new JoinCoauthoringRequest.OutputType
			{
				Lock = returnLockType,
				TransitionId = base.HostFile.Id,
				ExclusiveLockReturnReason = exclusiveLockReturnReasonType,
				CoauthStatus = GetCoauthoringStatus()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleExitCoauthoringRequest : RequestHandler<ExitCoauthoringRequest>
	{
		protected override bool ForWrite => true;

		public HandleExitCoauthoringRequest(ExitCoauthoringRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			ExitCoauthoring(base.Request.Input.ClientId, base.Request.Input.SchemaLockId);
			CommitAndComplete();
		}
	}

	protected class HandleRefreshCoauthoringSessionRequest : RequestHandler<RefreshCoauthoringSessionRequest>
	{
		protected override bool ForWrite => true;

		public HandleRefreshCoauthoringSessionRequest(RefreshCoauthoringSessionRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			RefreshCoauthoring(base.Request.Input.ClientId, base.Request.Input.SchemaLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), base.CurrentUser, base.Request.Input.DoNotAddToEditorsTable);
			Commit();
			base.Request.Output = new RefreshCoauthoringSessionRequest.OutputType
			{
				Lock = LockType.SchemaLock,
				ExclusiveLockReturnReason = ExclusiveLockReturnReasonType.None,
				CoauthStatus = GetCoauthoringStatus()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleConvertCoauthLockToExclusiveLockRequest : RequestHandler<ConvertCoauthLockToExclusiveLockRequest>
	{
		protected override bool ForWrite => true;

		public HandleConvertCoauthLockToExclusiveLockRequest(ConvertCoauthLockToExclusiveLockRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			ConvertToExclusive(base.Request.Input.ClientId, base.Request.Input.SchemaLockId, base.Request.Input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), (base.CurrentUser != null) ? base.CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, base.Request.Input.ReleaseLockOnConversionToExclusiveFailure);
			CommitAndComplete();
		}
	}

	protected class HandleCheckCoauthLockAvailabilityRequest : RequestHandler<CheckCoauthLockAvailabilityRequest>
	{
		protected override bool ForWrite => false;

		public HandleCheckCoauthLockAvailabilityRequest(CheckCoauthLockAvailabilityRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			if (base.LockForRead != null && (base.LockForRead.Type != LockType.SchemaLock || !base.LockForRead.LockId.Equals(base.Request.Input.SchemaLockId)))
			{
				throw new ErrorExceptionTag(23660501u, FileLock.GetFileAlreadyLockOnServerError(base.LockForRead));
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleMarkCoauthTransitionCompleteRequest : RequestHandler<MarkCoauthTransitionCompleteRequest>
	{
		protected override bool ForWrite => true;

		public HandleMarkCoauthTransitionCompleteRequest(MarkCoauthTransitionCompleteRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleGetCoauthoringStatusRequest : RequestHandler<GetCoauthoringStatusRequest>
	{
		protected override bool ForWrite => false;

		public HandleGetCoauthoringStatusRequest(GetCoauthoringStatusRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new GetCoauthoringStatusRequest.OutputType
			{
				CoauthStatus = GetCoauthoringStatus()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleAmIAloneRequest : RequestHandler<AmIAloneRequest>
	{
		protected override bool ForWrite => false;

		public HandleAmIAloneRequest(AmIAloneRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new AmIAloneRequest.OutputType
			{
				AmIAlone = (GetCoauthoringStatus() != CoauthStatusType.Coauthoring)
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleJoinEditingSessionRequest : RequestHandler<JoinEditingSessionRequest>
	{
		protected override bool ForWrite => true;

		public HandleJoinEditingSessionRequest(JoinEditingSessionRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			AddEditor(base.CurrentUser, base.Request.Input.ClientId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), base.Request.Input.AsEditor);
			Commit();
			base.Request.Output = new JoinEditingSessionRequest.OutputType
			{
				TransitionId = base.HostFile.Id,
				CoauthStatus = GetCoauthoringStatus()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleRefreshEditingSessionRequest : RequestHandler<RefreshEditingSessionRequest>
	{
		protected override bool ForWrite => true;

		public HandleRefreshEditingSessionRequest(RefreshEditingSessionRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			AddEditor(base.CurrentUser, base.Request.Input.ClientId, DateTime.UtcNow.AddSeconds(base.Request.Input.Timeout), base.Request.Input.AsEditor);
			Commit();
			base.Request.Output = new RefreshEditingSessionRequest.OutputType
			{
				CoauthStatus = GetCoauthoringStatus()
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleLeaveEditingSessionRequest : RequestHandler<LeaveEditingSessionRequest>
	{
		protected override bool ForWrite => true;

		public HandleLeaveEditingSessionRequest(LeaveEditingSessionRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			RemoveEditor(base.Request.Input.ClientId);
			CommitAndComplete();
		}
	}

	protected class HandleUpdateEditorMetadataRequest : RequestHandler<UpdateEditorMetadataRequest>
	{
		protected override bool ForWrite => true;

		public HandleUpdateEditorMetadataRequest(UpdateEditorMetadataRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			AddProperty(base.Request.Input.ClientId, base.Request.Input.Key, base.Request.Input.Value);
			CommitAndComplete();
		}
	}

	protected class HandleRemoveEditorMetadataRequest : RequestHandler<RemoveEditorMetadataRequest>
	{
		protected override bool ForWrite => true;

		public HandleRemoveEditorMetadataRequest(RemoveEditorMetadataRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			RemoveProperty(base.Request.Input.ClientId, base.Request.Input.Key);
			CommitAndComplete();
		}
	}

	protected class HandleEnumerateEditorsRequest : RequestHandler<EnumerateEditorsRequest>
	{
		private static readonly Guid ChangeTokenGuid = new Guid("{D53D7104-640F-4F2C-9A26-78A43FA3C780}");

		protected override bool ForWrite => false;

		public HandleEnumerateEditorsRequest(EnumerateEditorsRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			DateTime timeNow = DateTime.UtcNow;
			QueryEditorsTable queryEditorsTable = new QueryEditorsTable();
			base.HostFile.ExecuteQuery(queryEditorsTable);
			EditorsTable editorsTable = queryEditorsTable.EditorsTable;
			EditorsTable.GetChangeCountFromToken(base.Request.Input.ChangeToken, out var changeCount, out var guid);
			bool flag = changeCount != 0 && changeCount == queryEditorsTable.ChangeWaterline && guid == new ArrayGuid(ChangeTokenGuid);
			base.Request.Output = new EnumerateEditorsRequest.OutputType
			{
				Editors = (flag ? null : editorsTable.Values.Where((EditorsTableEntryNew x) => !x.HasTimedOut(timeNow)).ToList()),
				UpdatedChangeToken = EditorsTable.GetChangeToken(queryEditorsTable.ChangeWaterline, new ArrayGuid(ChangeTokenGuid))
			};
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleEditorsPropertyCheck : RequestHandler<EditorsPropertyCheckRequest>
	{
		protected override bool ForWrite => false;

		public HandleEditorsPropertyCheck(EditorsPropertyCheckRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			QueryEditorsTable queryEditorsTable = new QueryEditorsTable();
			base.HostFile.ExecuteQuery(queryEditorsTable);
			EditorsTable editorsTable = queryEditorsTable.EditorsTable;
			PropertyValue propertyValue = default(PropertyValue);
			foreach (EditorsTableEntryNew value in editorsTable.Values)
			{
				if (base.Request.Input.ExcludeClients != null && base.Request.Input.ExcludeClients.Contains(value.ClientId))
				{
					continue;
				}
				Enumerator<Property> enumerator2 = (base.Request.Input.RequiredProperties ?? ImmutableList<Property>.Empty).GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						Property current2 = enumerator2.Current;
						if (!value.Properties.TryGetValue(current2.Id, ref propertyValue) || !propertyValue.Equals(current2.Value))
						{
							base.Request.SetCompletedWithError(new Error(ErrorValue.OperationNotCompatibleWithAllEditors));
							return;
						}
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleEditorsTableQueryChanges : RequestHandler<QueryChangesRequest>
	{
		protected override bool ForWrite => false;

		public HandleEditorsTableQueryChanges(QueryChangesRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			DataElementCollection responseDataElementCollection = base.Request.CellRequestBatchOption.Output.ResponseDataElementCollection;
			QueryEditorsTable queryEditorsTable = new QueryEditorsTable();
			base.HostFile.ExecuteQuery(queryEditorsTable);
			EditorsTable editorsTable = queryEditorsTable.EditorsTable;
			Knowledge knowledge = base.Request.Input.Knowledge;
			if (knowledge != null)
			{
				ulong value = 0uL;
				knowledge.GetContainedKnowledge<WaterlineKnowledge>().Waterlines.TryGetValue(StaticGuids.EditorsTableWaterlineExtendedGuid, out value);
				if (queryEditorsTable.ChangeWaterline == value)
				{
					base.Request.NoChanges();
					base.Request.SetCompletedSuccessfully();
					return;
				}
			}
			DataElementCollection dataElementCollection = new DataElementCollection();
			EditorsTableUtils.WriteEditorsTableToDataElementCollection(editorsTable, dataElementCollection, out var storageIndexId);
			responseDataElementCollection.AddDataElements(dataElementCollection);
			base.Request.Output = new QueryChangesRequest.OutputType
			{
				StorageIndexId = storageIndexId
			};
			Knowledge.Builder builder = new Knowledge.Builder();
			WaterlineKnowledge.Builder builder2 = new WaterlineKnowledge.Builder();
			builder2.SetWaterline(StaticGuids.EditorsTableWaterlineExtendedGuid, queryEditorsTable.ChangeWaterline);
			builder.AddContainedKnowledge(builder2.FinishBuild());
			base.Request.Output.LearnedKnowledge = builder.FinishBuild();
			base.Request.SetCompletedSuccessfully();
		}
	}

	protected class HandleEditorsTablePutChanges : RequestHandler<PutChangesRequest>
	{
		protected override bool ForWrite => true;

		public HandleEditorsTablePutChanges(PutChangesRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			DataElementCollection requestDataElementCollection = base.Request.CellRequestBatchOption.Input.RequestDataElementCollection;
			EditorsTable editorsTable = EditorsTableUtils.DeserializeEditorsTableFromDataElementCollection(requestDataElementCollection, base.Request.Input.StorageIndexId);
			QueryEditorsTable queryEditorsTable = new QueryEditorsTable();
			base.HostFile.ExecuteQuery(queryEditorsTable);
			EditorsTable editorsTable2 = queryEditorsTable.EditorsTable;
			ArrayGuid clientIdOfUpdatedEditor;
			switch (EditorsTableUtils.InterpretIntendedEditorsTableAction(editorsTable, editorsTable2, out clientIdOfUpdatedEditor))
			{
			case EditorsTableUtils.EditorsTableAction.AddOrRefreshMyself:
			{
				EditorsTableEntryNew editorsTableEntryNew = editorsTable[clientIdOfUpdatedEditor];
				uint num = 3600u;
				double totalSeconds = editorsTableEntryNew.DtTimeout.Subtract(DateTime.UtcNow).TotalSeconds;
				if (totalSeconds > 0.0)
				{
					num = checked((uint)totalSeconds);
				}
				AddEditor(base.CurrentUser, clientIdOfUpdatedEditor, DateTime.UtcNow.AddSeconds(num), editorsTableEntryNew.HasEditPermission);
				break;
			}
			case EditorsTableUtils.EditorsTableAction.RemoveMyself:
				RemoveEditor(clientIdOfUpdatedEditor);
				break;
			default:
				Log.WriteTag(23660502u, ComponentId.CoherencyFailure, Log.Level.Info, "Editors Table is not coherent; returning coherency failure.");
				throw new ErrorExceptionTag(23660503u, ErrorValue.CoherencyFailure);
			case EditorsTableUtils.EditorsTableAction.NoAction:
				break;
			}
			base.Request.Output = new PutChangesRequest.OutputType
			{
				ResultantKnowledge = null
			};
			CommitAndComplete();
		}
	}

	protected class HandlePropertyGet : RequestHandler<PropertyGetRequest>
	{
		public HandlePropertyGet(PropertyGetRequest request, LockAndCoauthoringRequestProcessor processor)
			: base(request, processor)
		{
		}

		protected override void OnExecute()
		{
			base.Request.Output = new PropertyGetRequest.OutputType
			{
				Values = new Dictionary<string, string>()
			};
			List<HostMetadataStore.KeyQuery> list = base.Request.Input.PropertyIds.Select((string prop) => new HostMetadataStore.KeyQuery
			{
				Key = prop
			}).ToList();
			base.HostFile.ExecuteQuery(list);
			foreach (HostMetadataStore.KeyQuery item in list)
			{
				base.Request.Output.Values[item.Key] = ((item.Value != null) ? item.Value.Value.SerializeToXmlText() : null);
			}
			base.Request.SetCompletedSuccessfully();
		}
	}

	internal static readonly Guid CoauthRefreshExclusiveLockKillSwitchId = new Guid("b4deb60f-4f3c-467b-beaa-13fe8fd97d3c");

	internal static readonly Guid CoauthFileNotFoundWrapperKillSwitchId = new Guid("84a92ba3-f5b2-4849-b7e0-cfa5acd45ba9");

	internal static readonly Guid CheckedOutExclusiveLockCheckKillSwitchId = new Guid("d7a85043-0262-404e-baa9-09aec01662dc");

	internal static readonly Guid ReturnFileAlreadyLockedInConvertLockKillSwitchId = new Guid("87402925-0a27-4164-8e7b-3e315bb8ada1");

	internal static readonly Guid DoNotDeleteEditorsTableOnLockReleaseKillSwitchId = new Guid("f7015101-2cf5-4a84-81f6-f8f012f98a5c");

	public HostFile HostFile { get; private set; }

	public LockAndCoauthoringRequestProcessor(HostFile hostFile)
	{
		HostFile = hostFile;
	}

	public override bool HandlesRequest(Request request)
	{
		if (request.PartitionId == FilePartitionId.O14EditorsTable && (request is QueryChangesRequest || request is PutChangesRequest))
		{
			return true;
		}
		if (!(request is WhoAmIRequest) && !(request is ServerTimeRequest) && !(request is LockStatusRequest) && !(request is GetExclusiveLockRequest) && !(request is RefreshExclusiveLockRequest) && !(request is ReleaseExclusiveLockRequest) && !(request is CheckExclusiveLockAvailabilityRequest) && !(request is ConvertExclusiveLockToSchemaLockRequest) && !(request is ConvertExclusiveLockWithCoauthTransitionRequest) && !(request is GetSchemaLockRequest) && !(request is ReleaseSchemaLockRequest) && !(request is RefreshSchemaLockRequest) && !(request is ConvertSchemaLockToExclusiveLockRequest) && !(request is CheckSchemaLockAvailabilityRequest) && !(request is JoinCoauthoringRequest) && !(request is ExitCoauthoringRequest) && !(request is RefreshCoauthoringSessionRequest) && !(request is ConvertCoauthLockToExclusiveLockRequest) && !(request is CheckCoauthLockAvailabilityRequest) && !(request is MarkCoauthTransitionCompleteRequest) && !(request is GetCoauthoringStatusRequest) && !(request is AmIAloneRequest) && !(request is JoinEditingSessionRequest) && !(request is RefreshEditingSessionRequest) && !(request is LeaveEditingSessionRequest) && !(request is UpdateEditorMetadataRequest) && !(request is RemoveEditorMetadataRequest) && !(request is EnumerateEditorsRequest) && !(request is PropertyGetRequest))
		{
			return request is EditorsPropertyCheckRequest;
		}
		return true;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (!KillSwitch.IsActive(CoauthFileNotFoundWrapperKillSwitchId, "02/18/2018", "CoauthFileNotFoundWrapperKillSwitch") && !(request is WhoAmIRequest) && !(request is ServerTimeRequest) && !HostFile.Exists)
		{
			throw new ErrorExceptionTag(36274659u, ErrorValue.FileNotFound);
		}
		if (request is WhoAmIRequest)
		{
			new HandleWhoAmIRequest((WhoAmIRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ServerTimeRequest)
		{
			new HandleServerTimeRequest((ServerTimeRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is LockStatusRequest)
		{
			new HandleLockStatusRequest((LockStatusRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is GetExclusiveLockRequest)
		{
			new HandleGetExclusiveLockRequest((GetExclusiveLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is RefreshExclusiveLockRequest)
		{
			new HandleRefreshExclusiveLockRequest((RefreshExclusiveLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ReleaseExclusiveLockRequest)
		{
			new HandleReleaseExclusiveLockRequest((ReleaseExclusiveLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is CheckExclusiveLockAvailabilityRequest)
		{
			new HandleCheckExclusiveLockAvailabilityRequest((CheckExclusiveLockAvailabilityRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ConvertExclusiveLockToSchemaLockRequest)
		{
			new HandleConvertExclusiveLockToSchemaLockRequest((ConvertExclusiveLockToSchemaLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ConvertExclusiveLockWithCoauthTransitionRequest)
		{
			new HandleConvertExclusiveLockWithCoauthTransitionRequest((ConvertExclusiveLockWithCoauthTransitionRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is GetSchemaLockRequest)
		{
			new HandleGetSchemaLockRequest((GetSchemaLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ReleaseSchemaLockRequest)
		{
			new HandleReleaseSchemaLockRequest((ReleaseSchemaLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is RefreshSchemaLockRequest)
		{
			new HandleRefreshSchemaLockRequest((RefreshSchemaLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ConvertSchemaLockToExclusiveLockRequest)
		{
			new HandleConvertSchemaLockToExclusiveLockRequest((ConvertSchemaLockToExclusiveLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is CheckSchemaLockAvailabilityRequest)
		{
			new HandleCheckSchemaLockAvailabilityRequest((CheckSchemaLockAvailabilityRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is JoinCoauthoringRequest)
		{
			new HandleJoinCoauthoringRequest((JoinCoauthoringRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ExitCoauthoringRequest)
		{
			new HandleExitCoauthoringRequest((ExitCoauthoringRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is RefreshCoauthoringSessionRequest)
		{
			new HandleRefreshCoauthoringSessionRequest((RefreshCoauthoringSessionRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is ConvertCoauthLockToExclusiveLockRequest)
		{
			new HandleConvertCoauthLockToExclusiveLockRequest((ConvertCoauthLockToExclusiveLockRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is CheckCoauthLockAvailabilityRequest)
		{
			new HandleCheckCoauthLockAvailabilityRequest((CheckCoauthLockAvailabilityRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is MarkCoauthTransitionCompleteRequest)
		{
			new HandleMarkCoauthTransitionCompleteRequest((MarkCoauthTransitionCompleteRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is GetCoauthoringStatusRequest)
		{
			new HandleGetCoauthoringStatusRequest((GetCoauthoringStatusRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is AmIAloneRequest)
		{
			new HandleAmIAloneRequest((AmIAloneRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is JoinEditingSessionRequest)
		{
			new HandleJoinEditingSessionRequest((JoinEditingSessionRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is RefreshEditingSessionRequest)
		{
			new HandleRefreshEditingSessionRequest((RefreshEditingSessionRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is LeaveEditingSessionRequest)
		{
			new HandleLeaveEditingSessionRequest((LeaveEditingSessionRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is UpdateEditorMetadataRequest)
		{
			new HandleUpdateEditorMetadataRequest((UpdateEditorMetadataRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is RemoveEditorMetadataRequest)
		{
			new HandleRemoveEditorMetadataRequest((RemoveEditorMetadataRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is EnumerateEditorsRequest)
		{
			new HandleEnumerateEditorsRequest((EnumerateEditorsRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is EditorsPropertyCheckRequest)
		{
			new HandleEditorsPropertyCheck((EditorsPropertyCheckRequest)request, this).ExecuteRequest();
			return;
		}
		if (request.PartitionId == FilePartitionId.O14EditorsTable && request is QueryChangesRequest)
		{
			new HandleEditorsTableQueryChanges((QueryChangesRequest)request, this).ExecuteRequest();
			return;
		}
		if (request.PartitionId == FilePartitionId.O14EditorsTable && request is PutChangesRequest)
		{
			new HandleEditorsTablePutChanges((PutChangesRequest)request, this).ExecuteRequest();
			return;
		}
		if (request is PropertyGetRequest)
		{
			new HandlePropertyGet((PropertyGetRequest)request, this).ExecuteRequest();
			return;
		}
		throw new ErrorExceptionTag(23660450u, ErrorValue.RequestNotSupported);
	}
}
