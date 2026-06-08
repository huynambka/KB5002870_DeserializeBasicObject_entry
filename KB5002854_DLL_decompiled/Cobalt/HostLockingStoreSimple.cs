using System;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class HostLockingStoreSimple : HostLockingStore
{
	private const uint MaxNumberOfKeyPairsPerEditor = 12u;

	private const uint MaxLengthOfMetadataKey = 64u;

	private const uint MaxSizeOfMetadataValue = 1024u;

	protected HostMetadataStore MetadataStore;

	private readonly ReaderWriterLock _FileLockLock = new ReaderWriterLock("FileEntry.FileLockLock");

	private readonly ReaderWriterLock _editorsTableLock = new ReaderWriterLock("FileEntry.editorsTableLock");

	private static readonly Guid ChangeTokenGuid = new Guid("{D53D7104-640F-4F2C-9A26-78A43FA3C780}");

	public abstract CobaltUser CurrentUser { get; }

	public abstract CobaltFileLock FileLock { get; protected set; }

	public abstract ArrayGuid DocId { get; }

	protected HostLockingStoreSimple(HostMetadataStore metadataStore)
	{
		MetadataStore = metadataStore;
	}

	protected abstract void WriteLockToStore();

	protected abstract void DeleteLockFromStore();

	protected abstract void UpdateTimeoutOnLockInStore(DateTime timeout, string username);

	protected abstract void AddClientToSchemaLockClientListInStore(ArrayGuid clientId, DateTime timeout);

	protected abstract void UpdateClientTimeoutInSchemaLockClientListInStore(ArrayGuid clientId, DateTime timeout);

	protected abstract void RemoveClientFromSchemaLockClientListInStore(ArrayGuid clientId);

	protected abstract void DeleteSecondaryPartitions();

	protected abstract void AddToTransitionTable();

	protected abstract bool IsInTransitionTable();

	protected abstract void RemoveFromTransitionTable();

	protected abstract void SaveEditorsTable(EditorsTable table);

	public void LockFile(LockType lockType, LockId lockId, DateTime timeout, string userName, ArrayGuid? clientId)
	{
		if (!FileExists())
		{
			throw new ErrorExceptionTag(18994070u, ErrorValue.FileNotFound);
		}
		using (_FileLockLock.AcquireWriterLock())
		{
			if (FileLock != null && FileLock.Expired)
			{
				FileLock = null;
				DeleteLockFromStore();
			}
			if (FileLock != null && (FileLock.Type != lockType || FileLock.LockId != lockId))
			{
				throw new ErrorExceptionTag(18994071u, ErrorValue.FileAlreadyLockedOnServer);
			}
			if (FileLock == null || FileLock.Type == LockType.ExclusiveLock)
			{
				FileLock = new CobaltFileLock(lockId, lockType, userName, timeout);
				WriteLockToStore();
				if (FileLock.Type == LockType.SchemaLock && clientId.HasValue)
				{
					FileLock.Clients.Add(clientId.Value, timeout);
					AddClientToSchemaLockClientListInStore(clientId.Value, timeout);
					if (MetadataStore != null)
					{
						HostMetadataStore.Update update = MetadataStore.CreateUpdate();
						update.Set(MetadataStore.CurrentUserNewInSessionKey, new BoolPropertyValue(value: true));
						update.Commit();
					}
				}
			}
			else
			{
				if (!clientId.HasValue)
				{
					Log.WriteTag(7438786u, ComponentId.CobaltRequests, Log.Level.Error, "Lock request failed unexpectedly");
					throw new ErrorExceptionTag(18998689u, ErrorValue.LockRequestFail);
				}
				AddClientToSchemaLock(clientId.Value, lockId, timeout, userName);
			}
		}
	}

	private void RefreshLock(LockType lockType, LockId lockId, DateTime timeout, ArrayGuid? clientId, string username)
	{
		if (!FileExists())
		{
			throw new ErrorExceptionTag(18994073u, ErrorValue.FileNotFound);
		}
		using (_FileLockLock.AcquireWriterLock())
		{
			if (FileLock != null && FileLock.Expired)
			{
				FileLock = null;
				DeleteLockFromStore();
			}
			if (FileLock == null)
			{
				throw new ErrorExceptionTag(18994074u, ErrorValue.FileNotLockedOnServer);
			}
			if (FileLock.Type != lockType || FileLock.LockId != lockId)
			{
				throw new ErrorExceptionTag(18994075u, ErrorValue.FileAlreadyLockedOnServer);
			}
			if (FileLock.Type == LockType.ExclusiveLock || FileLock.Refcount == 1)
			{
				FileLock.UserName = username;
				FileLock.Timeout = timeout;
				UpdateTimeoutOnLockInStore(timeout, username);
				if (clientId.HasValue)
				{
					FileLock.Clients[clientId.Value] = timeout;
					UpdateClientTimeoutInSchemaLockClientListInStore(clientId.Value, timeout);
				}
			}
			else
			{
				if (!clientId.HasValue)
				{
					Log.WriteTag(7438787u, ComponentId.CobaltRequests, Log.Level.Error, "Lock request failed unexpectedly");
					throw new ErrorExceptionTag(18998690u, ErrorValue.LockRequestFail);
				}
				AddClientToSchemaLock(clientId.Value, lockId, timeout, username);
			}
		}
	}

	public void ReleaseLock(LockType lockType, LockId lockId, ArrayGuid? clientId)
	{
		if (!FileExists())
		{
			throw new ErrorExceptionTag(18994077u, ErrorValue.FileNotFound);
		}
		using (_FileLockLock.AcquireWriterLock())
		{
			if (FileLock != null && FileLock.Expired)
			{
				FileLock = null;
				DeleteLockFromStore();
			}
			if (FileLock == null)
			{
				return;
			}
			if (FileLock.Type != lockType || FileLock.LockId != lockId)
			{
				throw new ErrorExceptionTag(18994078u, ErrorValue.LockRequestFail);
			}
			if (FileLock.Type == LockType.ExclusiveLock || FileLock.Refcount == 1)
			{
				if (FileLock.Type == LockType.SchemaLock)
				{
					DeleteSecondaryPartitions();
				}
				FileLock = null;
				DeleteLockFromStore();
			}
			else if (clientId.HasValue)
			{
				FileLock.Clients.Remove(clientId.Value);
				RemoveClientFromSchemaLockClientListInStore(clientId.Value);
			}
		}
	}

	private void ConvertLock(LockType previousLockType, LockId previousLockId, LockType newLockType, LockId newLockId, DateTime timeout, string username, ArrayGuid clientId)
	{
		if (!FileExists())
		{
			throw new ErrorExceptionTag(18994079u, ErrorValue.FileNotFound);
		}
		using (_FileLockLock.AcquireWriterLock())
		{
			if (FileLock != null && FileLock.Expired)
			{
				FileLock = null;
				DeleteLockFromStore();
			}
		}
		ReleaseLock(previousLockType, previousLockId, clientId);
		LockFile(newLockType, newLockId, timeout, username, clientId);
	}

	private void AddClientToSchemaLock(ArrayGuid clientId, LockId lockId, DateTime timeout, string username)
	{
		if (DateTime.UtcNow > FileLock.Timeout)
		{
			throw new ErrorExceptionTag(18994080u, ErrorValue.FileNotLockedOnServer);
		}
		if (FileLock.Type != LockType.SchemaLock || FileLock.LockId != lockId)
		{
			throw new ErrorExceptionTag(18994081u, ErrorValue.FileAlreadyLockedOnServer);
		}
		if (timeout > FileLock.Timeout)
		{
			FileLock.Timeout = timeout;
			FileLock.UserName = username;
			UpdateTimeoutOnLockInStore(FileLock.Timeout, username);
		}
		if (MetadataStore != null)
		{
			HostMetadataStore.Update update = MetadataStore.CreateUpdate();
			update.Set(MetadataStore.CurrentUserNewInSessionKey, new BoolPropertyValue(value: true));
			update.Commit();
		}
		FileLock.Clients[clientId] = timeout;
		AddClientToSchemaLockClientListInStore(clientId, timeout);
	}

	private void JoinCoauthoring(ArrayGuid clientId, LockId schemaLockId, DateTime timeout, bool doTransition, CobaltUser user, int protocolMajorVersion, int protocolMinorVersion)
	{
		if (FileLock != null && (FileLock.Type != LockType.SchemaLock || FileLock.LockId != schemaLockId))
		{
			throw new ErrorExceptionTag(18994082u, ErrorValue.FileAlreadyLockedOnServer);
		}
		LockFile(LockType.SchemaLock, schemaLockId, timeout, (user != null) ? user.DisplayName : BasicCobaltUser.Anonymous.DisplayName, clientId);
		if (protocolMajorVersion >= 2 && protocolMinorVersion >= 2)
		{
			AddEditorToEditorsTable(user, clientId, timeout, hasEditPermission: true);
		}
		if (doTransition && FileLock.Refcount == 2)
		{
			AddToTransitionTable();
		}
	}

	private void ExitCoauthoring(ArrayGuid clientId, LockId schemaLockId, int protocolMajorVersion, int protocolMinorVersion)
	{
		if (protocolMajorVersion >= 2 && protocolMinorVersion >= 2)
		{
			RemoveEditorFromEditorsTable(clientId);
		}
		ReleaseLock(LockType.SchemaLock, schemaLockId, clientId);
	}

	private void RefreshCoauthoring(ArrayGuid clientId, LockId schemaLockId, DateTime timeout, CobaltUser user, int protocolMajorVersion, int protocolMinorVersion)
	{
		RefreshLock(LockType.SchemaLock, schemaLockId, timeout, clientId, (user != null) ? user.DisplayName : BasicCobaltUser.Anonymous.DisplayName);
		if (protocolMajorVersion >= 2 && protocolMinorVersion >= 2)
		{
			AddEditorToEditorsTable(user, clientId, timeout, hasEditPermission: true);
		}
	}

	private void ConvertToExclusive(ArrayGuid clientId, LockId schemaLockId, LockId exclusiveLockId, DateTime timeout, string username, bool releaseOnConversionFailure)
	{
		if (FileLock.Refcount > 1)
		{
			if (releaseOnConversionFailure)
			{
				RemoveEditorFromEditorsTable(clientId);
				throw new ErrorExceptionTag(18994083u, ErrorValue.ExitCoauthSessionAsConvertToExclusiveFailed);
			}
			throw new ErrorExceptionTag(18994112u, ErrorValue.MultipleClientsInCoauthSession);
		}
		if (!FileLock.HasClient(clientId))
		{
			throw new ErrorExceptionTag(18994113u, ErrorValue.InvalidCoauthSession);
		}
		ConvertLock(LockType.SchemaLock, schemaLockId, LockType.ExclusiveLock, exclusiveLockId, timeout, username, clientId);
	}

	private void AddEditorToEditorsTable(CobaltUser user, ArrayGuid clientId, DateTime timeout, bool hasEditPermission)
	{
		using (_editorsTableLock.AcquireWriterLock())
		{
			EditorsTable editorsTable = QueryEditorsTable();
			if (editorsTable == null)
			{
				editorsTable = new EditorsTable();
			}
			ImmutableDictionary<string, PropertyValue> properties = null;
			if (editorsTable.ContainsKey(clientId))
			{
				properties = editorsTable[clientId].Properties;
			}
			editorsTable[clientId] = new EditorsTableEntryNew(timeout, clientId, emailAddress: (user != null) ? user.Email : "", hasEditPermission: hasEditPermission, sipAddress: (user != null) ? user.Email : "", userLogin: (user != null) ? user.Login : "", userName: (user != null) ? user.DisplayName : BasicCobaltUser.Anonymous.DisplayName, properties: properties);
			SaveEditorsTable(editorsTable);
		}
	}

	private void RemoveEditorFromEditorsTable(ArrayGuid clientId)
	{
		using (_editorsTableLock.AcquireWriterLock())
		{
			EditorsTable editorsTable = QueryEditorsTable();
			editorsTable.Remove(clientId);
			SaveEditorsTable(editorsTable);
		}
	}

	private void AddPropertyToEditorsTable(ArrayGuid clientId, string key, Atom value)
	{
		using (_editorsTableLock.AcquireWriterLock())
		{
			EditorsTable editorsTable = QueryEditorsTable();
			if (editorsTable == null || !editorsTable.ContainsKey(clientId))
			{
				throw new ErrorExceptionTag(18994114u, ErrorValue.EditorClientIdNotFound);
			}
			EditorsTableEntryNew editorsTableEntryNew = editorsTable[clientId];
			Builder<string, PropertyValue> val = editorsTableEntryNew.Properties.ToBuilder() ?? ImmutableDictionary.CreateBuilder<string, PropertyValue>();
			if ((long)val.Count == 12 && !val.ContainsKey(key))
			{
				throw new ErrorExceptionTag(18994115u, ErrorValue.EditorMetadataQuotaReached);
			}
			if ((long)key.Length > 64L)
			{
				throw new ErrorExceptionTag(18994116u, ErrorValue.EditorMetadataStringExceedsLengthLimit);
			}
			if (value.Length > 1024)
			{
				throw new ErrorExceptionTag(18994117u, ErrorValue.EditorMetadataStringExceedsLengthLimit);
			}
			val[key] = new BinaryPropertyValue(value);
			editorsTable[clientId] = EditorsTableEntryNew.CreateFromCopy(editorsTableEntryNew, null, null, null, null, null, null, null, val.ToImmutable());
			SaveEditorsTable(editorsTable);
		}
	}

	private void RemovePropertyFromEditorsTable(ArrayGuid clientId, string key)
	{
		using (_editorsTableLock.AcquireWriterLock())
		{
			EditorsTable editorsTable = QueryEditorsTable();
			if (editorsTable == null || !editorsTable.ContainsKey(clientId))
			{
				throw new ErrorExceptionTag(18994118u, ErrorValue.EditorClientIdNotFound);
			}
			EditorsTableEntryNew editorsTableEntryNew = editorsTable[clientId];
			ImmutableDictionary<string, PropertyValue> properties = editorsTableEntryNew.Properties;
			if (properties != null && properties.ContainsKey(key))
			{
				editorsTable[clientId] = EditorsTableEntryNew.CreateFromCopy(editorsTableEntryNew, null, null, null, null, null, null, null, properties.Remove(key));
				SaveEditorsTable(editorsTable);
			}
		}
	}

	public override WhoAmIRequest.OutputType HandleWhoAmI(WhoAmIRequest.InputType input)
	{
		WhoAmIRequest.OutputType outputType = new WhoAmIRequest.OutputType();
		if (CurrentUser != null)
		{
			outputType.UserEmailAddress = CurrentUser.Email;
			outputType.UserLogin = CurrentUser.Login;
			outputType.UserName = CurrentUser.DisplayName;
			outputType.UserSipAddress = CurrentUser.Email;
		}
		return outputType;
	}

	public override ServerTimeRequest.OutputType HandleServerTime(ServerTimeRequest.InputType input)
	{
		ServerTimeRequest.OutputType outputType = new ServerTimeRequest.OutputType();
		outputType.ServerTime = DateTime.UtcNow;
		return outputType;
	}

	public override LockStatusRequest.OutputType HandleLockStatus(LockStatusRequest.InputType input)
	{
		LockStatusRequest.OutputType outputType = new LockStatusRequest.OutputType();
		outputType.LockedBy = ((FileLock != null) ? FileLock.UserName : null);
		outputType.LockType = ((FileLock != null) ? FileLock.Type : LockType.None);
		outputType.LockId = ((FileLock != null) ? FileLock.LockId : LockId.Empty);
		return outputType;
	}

	public override GetExclusiveLockRequest.OutputType HandleGetExclusiveLock(GetExclusiveLockRequest.InputType input)
	{
		LockFile(LockType.ExclusiveLock, input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(input.Timeout), (CurrentUser != null) ? CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, null);
		return new GetExclusiveLockRequest.OutputType();
	}

	public override RefreshExclusiveLockRequest.OutputType HandleRefreshExclusiveLock(RefreshExclusiveLockRequest.InputType input)
	{
		RefreshLock(LockType.ExclusiveLock, input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(input.Timeout), null, (CurrentUser != null) ? CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName);
		return new RefreshExclusiveLockRequest.OutputType();
	}

	public override ReleaseExclusiveLockRequest.OutputType HandleReleaseExclusiveLock(ReleaseExclusiveLockRequest.InputType input)
	{
		ReleaseLock(LockType.ExclusiveLock, input.ExclusiveLockId, null);
		return new ReleaseExclusiveLockRequest.OutputType();
	}

	public override CheckExclusiveLockAvailabilityRequest.OutputType HandleCheckExclusiveLockAvailability(CheckExclusiveLockAvailabilityRequest.InputType input)
	{
		if (FileLock != null && (FileLock.Type != LockType.ExclusiveLock || !input.ExclusiveLockId.Equals(FileLock.LockId)))
		{
			throw new ErrorExceptionTag(18994119u, ErrorValue.FileAlreadyLockedOnServer);
		}
		return new CheckExclusiveLockAvailabilityRequest.OutputType();
	}

	public override ConvertExclusiveLockToSchemaLockRequest.OutputType HandleConvertExclusiveLockToSchemaLock(ConvertExclusiveLockToSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		DateTime timeout = DateTime.UtcNow.AddSeconds(input.Timeout);
		ConvertLock(LockType.ExclusiveLock, input.ExclusiveLockId, LockType.SchemaLock, input.SchemaLockId, timeout, (CurrentUser != null) ? CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, input.ClientId);
		if (protocolMajorVersion >= 2 && protocolMinorVersion >= 2)
		{
			AddEditorToEditorsTable(CurrentUser, input.ClientId, timeout, hasEditPermission: true);
		}
		return new ConvertExclusiveLockToSchemaLockRequest.OutputType();
	}

	public override ConvertExclusiveLockWithCoauthTransitionRequest.OutputType HandleConvertExclusiveLockWithCoauthTransition(ConvertExclusiveLockWithCoauthTransitionRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		DateTime timeout = DateTime.UtcNow.AddSeconds(input.Timeout);
		ConvertLock(LockType.ExclusiveLock, input.ExclusiveLockId, LockType.SchemaLock, input.SchemaLockId, timeout, (CurrentUser != null) ? CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, input.ClientId);
		if (protocolMajorVersion >= 2 && protocolMinorVersion >= 2)
		{
			AddEditorToEditorsTable(CurrentUser, input.ClientId, timeout, hasEditPermission: true);
		}
		if (FileLock.Refcount == 2)
		{
			AddToTransitionTable();
		}
		ConvertExclusiveLockWithCoauthTransitionRequest.OutputType outputType = new ConvertExclusiveLockWithCoauthTransitionRequest.OutputType();
		outputType.TransitionId = DocId;
		outputType.CoauthStatus = ((FileLock.Refcount <= 1) ? CoauthStatusType.Alone : CoauthStatusType.Coauthoring);
		return outputType;
	}

	public override GetSchemaLockRequest.OutputType HandleGetSchemaLock(GetSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		JoinCoauthoring(input.ClientId, input.SchemaLockId, DateTime.UtcNow.AddSeconds(input.Timeout), doTransition: false, CurrentUser, protocolMajorVersion, protocolMinorVersion);
		GetSchemaLockRequest.OutputType outputType = new GetSchemaLockRequest.OutputType();
		outputType.ExclusiveLockReturnReason = ExclusiveLockReturnReasonType.None;
		outputType.Lock = LockType.SchemaLock;
		return outputType;
	}

	public override ReleaseSchemaLockRequest.OutputType HandleReleaseSchemaLock(ReleaseSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		ExitCoauthoring(input.ClientId, input.SchemaLockId, protocolMajorVersion, protocolMinorVersion);
		return new ReleaseSchemaLockRequest.OutputType();
	}

	public override RefreshSchemaLockRequest.OutputType HandleRefreshSchemaLock(RefreshSchemaLockRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		RefreshCoauthoring(input.ClientId, input.SchemaLockId, DateTime.UtcNow.AddSeconds(input.Timeout), CurrentUser, protocolMajorVersion, protocolMinorVersion);
		RefreshSchemaLockRequest.OutputType outputType = new RefreshSchemaLockRequest.OutputType();
		outputType.ExclusiveLockReturnReason = ExclusiveLockReturnReasonType.None;
		outputType.Lock = LockType.SchemaLock;
		return outputType;
	}

	public override ConvertSchemaLockToExclusiveLockRequest.OutputType HandleConvertSchemaLockToExclusiveLock(ConvertSchemaLockToExclusiveLockRequest.InputType input)
	{
		ConvertToExclusive(input.ClientId, input.SchemaLockId, input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(input.Timeout), (CurrentUser != null) ? CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, input.ReleaseLockOnConversionFailure);
		return new ConvertSchemaLockToExclusiveLockRequest.OutputType();
	}

	public override CheckSchemaLockAvailabilityRequest.OutputType HandleCheckSchemaLockAvailability(CheckSchemaLockAvailabilityRequest.InputType input)
	{
		if (FileLock != null && (FileLock.Type != LockType.SchemaLock || !(input.SchemaLockId == FileLock.LockId)))
		{
			throw new ErrorExceptionTag(18994120u, ErrorValue.FileAlreadyLockedOnServer);
		}
		return new CheckSchemaLockAvailabilityRequest.OutputType();
	}

	public override JoinCoauthoringRequest.OutputType HandleJoinCoauthoring(JoinCoauthoringRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		JoinCoauthoring(input.ClientId, input.SchemaLockId, DateTime.UtcNow.AddSeconds(input.Timeout), doTransition: true, CurrentUser, protocolMajorVersion, protocolMinorVersion);
		JoinCoauthoringRequest.OutputType outputType = new JoinCoauthoringRequest.OutputType();
		outputType.Lock = LockType.SchemaLock;
		outputType.TransitionId = DocId;
		outputType.ExclusiveLockReturnReason = ExclusiveLockReturnReasonType.None;
		outputType.CoauthStatus = ((FileLock.Refcount <= 1) ? CoauthStatusType.Alone : CoauthStatusType.Coauthoring);
		return outputType;
	}

	public override ExitCoauthoringRequest.OutputType HandleExitCoauthoring(ExitCoauthoringRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		ExitCoauthoring(input.ClientId, input.SchemaLockId, protocolMajorVersion, protocolMinorVersion);
		return new ExitCoauthoringRequest.OutputType();
	}

	public override RefreshCoauthoringSessionRequest.OutputType HandleRefreshCoauthoring(RefreshCoauthoringSessionRequest.InputType input, int protocolMajorVersion, int protocolMinorVersion)
	{
		RefreshCoauthoring(input.ClientId, input.SchemaLockId, DateTime.UtcNow.AddSeconds(input.Timeout), CurrentUser, protocolMajorVersion, protocolMinorVersion);
		RefreshCoauthoringSessionRequest.OutputType outputType = new RefreshCoauthoringSessionRequest.OutputType();
		outputType.Lock = LockType.SchemaLock;
		outputType.ExclusiveLockReturnReason = ExclusiveLockReturnReasonType.None;
		outputType.CoauthStatus = ((FileLock.Refcount <= 1) ? CoauthStatusType.Alone : CoauthStatusType.Coauthoring);
		return outputType;
	}

	public override ConvertCoauthLockToExclusiveLockRequest.OutputType HandleConvertCoauthLockToExclusiveLock(ConvertCoauthLockToExclusiveLockRequest.InputType input)
	{
		ConvertToExclusive(input.ClientId, input.SchemaLockId, input.ExclusiveLockId, DateTime.UtcNow.AddSeconds(input.Timeout), (CurrentUser != null) ? CurrentUser.DisplayName : BasicCobaltUser.Anonymous.DisplayName, input.ReleaseLockOnConversionToExclusiveFailure);
		return new ConvertCoauthLockToExclusiveLockRequest.OutputType();
	}

	public override CheckCoauthLockAvailabilityRequest.OutputType HandleCheckCoauthLockAvailability(CheckCoauthLockAvailabilityRequest.InputType input)
	{
		if (FileLock != null && (FileLock.Type != LockType.SchemaLock || !(FileLock.LockId == input.SchemaLockId)))
		{
			throw new ErrorExceptionTag(18994121u, ErrorValue.FileAlreadyLockedOnServer);
		}
		return new CheckCoauthLockAvailabilityRequest.OutputType();
	}

	public override MarkCoauthTransitionCompleteRequest.OutputType HandleMarkCoauthTransitionComplete(MarkCoauthTransitionCompleteRequest.InputType input)
	{
		if (IsInTransitionTable())
		{
			RemoveFromTransitionTable();
		}
		return new MarkCoauthTransitionCompleteRequest.OutputType();
	}

	public override GetCoauthoringStatusRequest.OutputType HandleGetCoauthoringStatus(GetCoauthoringStatusRequest.InputType input)
	{
		GetCoauthoringStatusRequest.OutputType outputType = new GetCoauthoringStatusRequest.OutputType();
		outputType.CoauthStatus = ((FileLock == null || FileLock.Refcount <= 1) ? CoauthStatusType.Alone : CoauthStatusType.Coauthoring);
		return outputType;
	}

	public override EnumerateEditorsRequest.OutputType HandleEnumerateEditors(EnumerateEditorsRequest.InputType input)
	{
		DateTime timeNow = DateTime.UtcNow;
		EditorsTable editorsTable = QueryEditorsTable();
		EditorsTable.GetChangeCountFromToken(input.ChangeToken, out var changeCount, out var guid);
		checked
		{
			bool flag = changeCount != 0 && changeCount == (ulong)editorsTable.Count && guid == new ArrayGuid(ChangeTokenGuid);
			EnumerateEditorsRequest.OutputType outputType = new EnumerateEditorsRequest.OutputType();
			outputType.Editors = (flag ? null : editorsTable.Values.Where((EditorsTableEntryNew x) => !x.HasTimedOut(timeNow)).ToList());
			outputType.UpdatedChangeToken = EditorsTable.GetChangeToken((ulong)editorsTable.Count, new ArrayGuid(ChangeTokenGuid));
			return outputType;
		}
	}

	public override JoinEditingSessionRequest.OutputType HandleJoinEditingSession(JoinEditingSessionRequest.InputType input)
	{
		AddEditorToEditorsTable(CurrentUser, input.ClientId, DateTime.UtcNow.AddSeconds(input.Timeout), input.AsEditor);
		return new JoinEditingSessionRequest.OutputType();
	}

	public override RefreshEditingSessionRequest.OutputType HandleRefreshEditingSession(RefreshEditingSessionRequest.InputType input)
	{
		AddEditorToEditorsTable(CurrentUser, input.ClientId, DateTime.UtcNow.AddSeconds(input.Timeout), input.AsEditor);
		return new RefreshEditingSessionRequest.OutputType();
	}

	public override LeaveEditingSessionRequest.OutputType HandleLeaveEditingSession(LeaveEditingSessionRequest.InputType input)
	{
		RemoveEditorFromEditorsTable(input.ClientId);
		return new LeaveEditingSessionRequest.OutputType();
	}

	public override UpdateEditorMetadataRequest.OutputType HandleUpdateEditorMetadata(UpdateEditorMetadataRequest.InputType input)
	{
		AddPropertyToEditorsTable(input.ClientId, input.Key, input.Value);
		return new UpdateEditorMetadataRequest.OutputType();
	}

	public override RemoveEditorMetadataRequest.OutputType HandleRemoveEditorMetadata(RemoveEditorMetadataRequest.InputType input)
	{
		RemovePropertyFromEditorsTable(input.ClientId, input.Key);
		return new RemoveEditorMetadataRequest.OutputType();
	}

	public override AmIAloneRequest.OutputType HandleAmIAlone(AmIAloneRequest.InputType input)
	{
		AmIAloneRequest.OutputType outputType = new AmIAloneRequest.OutputType();
		outputType.AmIAlone = !IsInTransitionTable();
		return outputType;
	}

	public override DocMetaInfoRequest.OutputType HandleDocMetaInfo(DocMetaInfoRequest.InputType input)
	{
		throw new ErrorExceptionTag(18994122u, ErrorValue.RequestNotSupported);
	}

	public override VersionsRequest.OutputType HandleVersions(VersionsRequest.InputType input)
	{
		throw new ErrorExceptionTag(18994123u, ErrorValue.RequestNotSupported);
	}

	public override RenameFileRequest.OutputType HandleRename(RenameFileRequest.InputType input)
	{
		throw new ErrorExceptionTag(18994124u, ErrorValue.RequestNotSupported);
	}

	public override DeleteFileRequest.OutputType HandleDelete(DeleteFileRequest.InputType input)
	{
		throw new ErrorExceptionTag(34436619u, ErrorValue.RequestNotSupported);
	}

	public override GetVersionListRequest.OutputType HandleGetVersionList(GetVersionListRequest.InputType input)
	{
		throw new ErrorExceptionTag(18994125u, ErrorValue.RequestNotSupported);
	}

	public override RestoreVersionRequest.OutputType HandleRestoreVersion(RestoreVersionRequest.InputType input)
	{
		throw new ErrorExceptionTag(18994126u, ErrorValue.RequestNotSupported);
	}
}
