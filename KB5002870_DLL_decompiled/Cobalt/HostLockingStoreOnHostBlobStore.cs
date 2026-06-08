using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.HostLockingStoreOnHostBlobStore;

namespace Cobalt;

public class HostLockingStoreOnHostBlobStore : HostLockingStoreSimple
{
	public static FilePartitionId HostLockingStoreDataPartitionId = new FilePartitionId(ArrayGuid.Parse("{2C547C51-BFD9-4048-A8F2-EEC4BA3F4F7B}"));

	public List<FilePartitionId> SupportedPartitions = new List<FilePartitionId>
	{
		FilePartitionId.Content,
		FilePartitionId.CoauthMetadata,
		FilePartitionId.O14EditorsTable,
		HostLockingStoreDataPartitionId
	};

	private readonly EndpointUtils.CreateHostBlobStoreForPartition _getHostBlobStore;

	private readonly ArrayGuid _docId;

	private CobaltFileLock _fileLock;

	private bool _inTransition;

	private readonly CobaltEndpoint _endpoint;

	private WaterlineKnowledge _editorsWaterline = new WaterlineKnowledge();

	internal static readonly IdNamespace HostLockingStoreNamespace = new IdNamespace
	{
		{
			typeof(FileElement),
			1
		},
		{
			typeof(FileLockElement),
			2
		},
		{
			typeof(ClientTimeoutElement),
			3
		}
	};

	public EndpointUtils.CreateHostBlobStoreForPartition GetHostBlobStore => _getHostBlobStore;

	public override CobaltUser CurrentUser => BasicCobaltUser.Anonymous;

	public override CobaltFileLock FileLock
	{
		get
		{
			return _fileLock;
		}
		protected set
		{
			_fileLock = value;
		}
	}

	public override ArrayGuid DocId => _docId;

	public HostLockingStoreOnHostBlobStore(EndpointUtils.CreateHostBlobStoreForPartition getHostBlobStore, ArrayGuid docId, HostMetadataStore metadataStore, DisposalEscrow disposal)
		: base(metadataStore)
	{
		_getHostBlobStore = getHostBlobStore;
		_docId = docId;
		_endpoint = EndpointUtils.CreateCobaltEndpoint(disposal, getHostBlobStore, SupportedPartitions);
		LoadDataFromHostBlobStore();
	}

	private void WriteDataToHostBlobStore()
	{
		using (new PushIdNamespace(HostLockingStoreNamespace))
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(atomBuilder);
			FileElement fileElement = new FileElement();
			fileElement.InTransition = _inTransition;
			FileElement element = fileElement;
			binarySerializationWriter.WriteStart(element);
			if (_fileLock != null)
			{
				FileLockElement fileLockElement = new FileLockElement();
				fileLockElement.LockId = _fileLock.LockId;
				fileLockElement.Type = (uint)_fileLock.Type;
				checked
				{
					fileLockElement.Timeout = (ulong)_fileLock.Timeout.Ticks;
					fileLockElement.UserName = _fileLock.UserName;
					FileLockElement element2 = fileLockElement;
					binarySerializationWriter.WriteStart(element2);
					foreach (KeyValuePair<ArrayGuid, DateTime> client in _fileLock.Clients)
					{
						binarySerializationWriter.Write(new ClientTimeoutElement
						{
							ClientId = client.Key,
							Timeout = (ulong)client.Value.Ticks
						});
					}
					binarySerializationWriter.WriteEnd(element2);
				}
			}
			binarySerializationWriter.WriteEnd(element);
			binarySerializationWriter.Flush();
			Atom data = atomBuilder.FinishBuild();
			GenericFdaSingleStream genericFdaSingleStream = new GenericFdaSingleStream(_endpoint, HostLockingStoreDataPartitionId);
			genericFdaSingleStream.CopyInto(data);
			genericFdaSingleStream.CommitChanges();
		}
	}

	private void LoadDataFromHostBlobStore()
	{
		using (new PushIdNamespace(HostLockingStoreNamespace))
		{
			GenericFda genericFda = new GenericFda(_endpoint, HostLockingStoreDataPartitionId);
			StreamFromBytes stream = new StreamFromBytes(genericFda.GetContentStream());
			Atom atom = Atom.CreateFromStream(stream);
			if (atom.Length == 0)
			{
				return;
			}
			FileElement fileElement = FileElement.Read(atom, 0uL);
			_inTransition = fileElement.InTransition;
			SerializationElement nextChild = fileElement.GetNextChild();
			if (nextChild == null || !(nextChild is FileLockElement fileLockElement))
			{
				return;
			}
			_fileLock = new CobaltFileLock(fileLockElement.LockId, (LockType)fileLockElement.Type, fileLockElement.UserName, new DateTime(checked((long)fileLockElement.Timeout)));
			foreach (SerializationElement child in fileLockElement.Children)
			{
				if (child is ClientTimeoutElement clientTimeoutElement)
				{
					_fileLock.Clients.Add(clientTimeoutElement.ClientId, new DateTime(checked((long)clientTimeoutElement.Timeout)));
				}
			}
		}
	}

	public override EditorsTable QueryEditorsTable()
	{
		using DisposalEscrow disposal = new DisposalEscrow();
		HostBlobStore hostBlobStore = _getHostBlobStore(FilePartitionId.O14EditorsTable);
		CobaltEndpoint cobaltEndpoint = EndpointUtils.CreateCobaltEndpoint(disposal, hostBlobStore);
		Roundtrip roundtrip = cobaltEndpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType();
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		return EditorsTableUtils.DeserializeEditorsTableFromDataElementCollection(roundtrip.ResponseDataElementCollection, queryChangesRequest.Output.StorageIndexId);
	}

	protected override void SaveEditorsTable(EditorsTable table)
	{
		using DisposalEscrow disposal = new DisposalEscrow();
		HostBlobStore hostBlobStore = _getHostBlobStore(FilePartitionId.O14EditorsTable);
		CobaltEndpoint cobaltEndpoint = EndpointUtils.CreateCobaltEndpoint(disposal, hostBlobStore);
		Roundtrip roundtrip = cobaltEndpoint.CreateRoundtrip();
		PutChangesRequest putChangesRequest = roundtrip.PutChanges();
		putChangesRequest.Input = new PutChangesRequest.InputType();
		EditorsTableUtils.WriteEditorsTableToDataElementCollection(table, roundtrip.RequestDataElementCollection, out var storageIndexId);
		putChangesRequest.Input.StorageIndexId = storageIndexId;
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		_editorsWaterline = putChangesRequest.Output.ResultantKnowledge.GetContainedKnowledge<WaterlineKnowledge>();
	}

	public override EditorsPropertyCheckRequest.OutputType HandleEditorsPropertyCheck(EditorsPropertyCheckRequest.InputType input)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		EditorsTable editorsTable = QueryEditorsTable();
		PropertyValue propertyValue = default(PropertyValue);
		foreach (EditorsTableEntryNew value in editorsTable.Values)
		{
			if (input.ExcludeClients != null && input.ExcludeClients.Contains(value.ClientId))
			{
				continue;
			}
			Enumerator<Property> enumerator2 = (input.RequiredProperties ?? ImmutableList<Property>.Empty).GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					Property current2 = enumerator2.Current;
					if (!value.Properties.TryGetValue(current2.Id, ref propertyValue) || !propertyValue.Equals(current2.Value))
					{
						throw new ErrorExceptionTag(36455427u, new Error(ErrorValue.OperationNotCompatibleWithAllEditors));
					}
				}
			}
			finally
			{
				((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
			}
		}
		return new EditorsPropertyCheckRequest.OutputType();
	}

	public override ulong GetEditorsTableWaterline()
	{
		return _editorsWaterline.GetWaterline(new ExtendedGuid(ArrayGuid.Empty, 1u));
	}

	public override bool FileExists()
	{
		HostBlobStore hostBlobStore = _getHostBlobStore(FilePartitionId.Content);
		if (hostBlobStore != null)
		{
			return hostBlobStore.CurrentStoreBsn != 0;
		}
		return false;
	}

	protected override void WriteLockToStore()
	{
		WriteDataToHostBlobStore();
	}

	protected override void DeleteLockFromStore()
	{
		WriteDataToHostBlobStore();
	}

	protected override void UpdateTimeoutOnLockInStore(DateTime timeout, string username)
	{
		WriteDataToHostBlobStore();
	}

	protected override void AddClientToSchemaLockClientListInStore(ArrayGuid clientId, DateTime timeout)
	{
		WriteDataToHostBlobStore();
	}

	protected override void UpdateClientTimeoutInSchemaLockClientListInStore(ArrayGuid clientId, DateTime timeout)
	{
		WriteDataToHostBlobStore();
	}

	protected override void RemoveClientFromSchemaLockClientListInStore(ArrayGuid clientId)
	{
		WriteDataToHostBlobStore();
	}

	protected override void DeleteSecondaryPartitions()
	{
		HostBlobStore hostBlobStore = _getHostBlobStore(FilePartitionId.O14EditorsTable);
		HostBlobStore.Update update = hostBlobStore.CreateUpdate();
		update.DeleteAllExistingState();
		update.Commit();
		HostBlobStore hostBlobStore2 = _getHostBlobStore(FilePartitionId.CoauthMetadata);
		HostBlobStore.Update update2 = hostBlobStore2.CreateUpdate();
		update2.DeleteAllExistingState();
		update2.Commit();
	}

	protected override void AddToTransitionTable()
	{
		_inTransition = true;
		WriteDataToHostBlobStore();
	}

	protected override bool IsInTransitionTable()
	{
		return _inTransition;
	}

	protected override void RemoveFromTransitionTable()
	{
		_inTransition = false;
		WriteDataToHostBlobStore();
	}
}
