using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;

namespace Cobalt.DeltaClient2;

public class StoreDelta
{
	public StoreRootDelta StoreRootDelta { get; private set; }

	public IDictionary<CellId, RevisionDelta> RevisionDeltas { get; private set; }

	private static CellId RevisionPinRootCellId => new CellId(new ExtendedGuid(StaticGuids.RevisionPinRootGuid, 1u), new ExtendedGuid(StaticGuids.RevisionPinRootGuid, 2u));

	public StoreDelta(StoreRootDelta storeRootDelta, IDictionary<CellId, RevisionDelta> revisionDeltas)
	{
		StoreRootDelta = storeRootDelta;
		RevisionDeltas = revisionDeltas;
	}

	public StoreDelta(StoreRootDelta storeRootDelta, params Tuple<CellId, RevisionDelta>[] revisionDeltas)
	{
		StoreRootDelta = storeRootDelta;
		RevisionDeltas = new Dictionary<CellId, RevisionDelta>(revisionDeltas.Count());
		foreach (Tuple<CellId, RevisionDelta> tuple in revisionDeltas)
		{
			RevisionDeltas.Add(tuple.Item1, tuple.Item2);
		}
	}

	public static List<Tuple<Atom, CellId>> GetRevisionPins(CobaltEndpoint endpoint)
	{
		Roundtrip roundtrip = endpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterIndexHierarchy(new IndexNodeId(RevisionPinRootCellId), FilterIndexHierarchy.Depth.SingleLevel)
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		throw new NotImplementedException();
	}

	public static void RemoveRevisionPins(IEnumerable<CellId> pinCellIds)
	{
		throw new NotImplementedException();
	}

	public static void GetLatestChanges(CobaltEndpoint endpoint, ClientState clientState, out StoreDelta storeDelta, out ClientState clientStateAfterGet)
	{
		try
		{
			Roundtrip roundtrip = endpoint.CreateRoundtrip();
			QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
			queryChangesRequest.Input = new QueryChangesRequest.InputType
			{
				Knowledge = clientState.Knowledge
			};
			roundtrip.Execute();
			roundtrip.ThrowIfAnyError();
			GetLatestChangesInternal(roundtrip.ResponseDataElementCollection, roundtrip.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId), queryChangesRequest.Output.LearnedKnowledge, clientState, out storeDelta, out clientStateAfterGet);
		}
		catch (ClientOutOfSyncNeedResync)
		{
			try
			{
				Roundtrip roundtrip2 = endpoint.CreateRoundtrip();
				QueryChangesRequest queryChangesRequest2 = roundtrip2.QueryChanges();
				queryChangesRequest2.Input = new QueryChangesRequest.InputType
				{
					Knowledge = Knowledge.Empty
				};
				roundtrip2.Execute();
				roundtrip2.ThrowIfAnyError();
				GetLatestChangesInternal(roundtrip2.ResponseDataElementCollection, roundtrip2.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest2.Output.StorageIndexId), queryChangesRequest2.Output.LearnedKnowledge, clientState, out storeDelta, out clientStateAfterGet);
			}
			catch (ClientOutOfSyncNeedResync)
			{
				throw new ErrorExceptionTag(19277272u, ErrorValue.UnexpectedEndpointBehavior1, "We asked for full data, yet received partial");
			}
		}
	}

	private static void GetLatestChangesInternal(DataElementCollection dataElements, StorageIndex storageIndex, Knowledge learnedKnowledge, ClientState clientState, out StoreDelta storeDelta, out ClientState clientStateAfterGet)
	{
		StoreRoot storeRoot = clientState.StoreRoot;
		Dictionary<CellId, RevisionId> dictionary = new Dictionary<CellId, RevisionId>(clientState.CellStates);
		StoreRootDelta storeRootDelta = null;
		if (storageIndex.RootEdge.HasValue)
		{
			if (!dataElements.TryGetDataElement<StorageManifest>(storageIndex.RootEdge.Value.TargetNodeId, out var dataElement, falseIfWrongType: false))
			{
				throw new ClientOutOfSyncNeedResync("StorageManifest is already known by client, but is no longer available to DeltaAccess");
			}
			storeRootDelta = new StoreRootDelta(new StoreRoot(dataElement.SchemaId, dataElement.RootCells), clientState.StoreRoot);
			storeRoot = storeRootDelta.Update;
		}
		Dictionary<CellId, RevisionDelta> dictionary2 = new Dictionary<CellId, RevisionDelta>();
		foreach (IndexEntry item in storageIndex.IndexEntries.Where((IndexEntry entry) => entry.IndexNodeType == IndexNodeType.CellId))
		{
			CellId key = item.IndexNodeId.AsCellId();
			DataElementId asDataElementId = item.Edge.TargetNodeId.AsDataElementId;
			if (!dataElements.TryGetDataElement<CellManifest>(asDataElementId, out var dataElement2, falseIfWrongType: false))
			{
				throw new ClientOutOfSyncNeedResync("CellManifest is already known by client, but is no longer available to DeltaAccess");
			}
			if (!storageIndex.MapKey<RevisionManifest>(new IndexNodeId(dataElement2.CurrentRevisionId), dataElements, out var dataElement3))
			{
				throw new ClientOutOfSyncNeedResync("CellManifest is already known by client, but is no longer available to DeltaAccess");
			}
			if (!clientState.CellStates.TryGetValue(key, out var value))
			{
				value = RevisionId.Nil;
			}
			dictionary2.Add(key, new RevisionDelta(dataElement3, value, storageIndex, dataElements));
			dictionary[key] = dataElement3.RevisionId;
		}
		storeDelta = new StoreDelta(storeRootDelta, dictionary2.AsReadOnly());
		clientStateAfterGet = new ClientState(learnedKnowledge, storeRoot, dictionary);
	}

	public static StoreDelta GetCurrentClientState(CobaltEndpoint endpoint, ClientState clientState)
	{
		Filter theFilter = FilterOr.Create(((IEnumerable<RevisionId>)clientState.CellStates.Values).Select((Func<RevisionId, Filter>)((RevisionId revisionId) => new FilterIndexHierarchy(new IndexNodeId(revisionId), FilterIndexHierarchy.Depth.Deep))).ToArray());
		Roundtrip roundtrip = endpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = theFilter
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		return GetCurrentClientStateInternal(roundtrip.ResponseDataElementCollection, roundtrip.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId), clientState);
	}

	private static StoreDelta GetCurrentClientStateInternal(DataElementCollection dataElements, StorageIndex storageIndex, ClientState clientState)
	{
		Dictionary<CellId, RevisionDelta> dictionary = new Dictionary<CellId, RevisionDelta>();
		foreach (KeyValuePair<CellId, RevisionId> cellState in clientState.CellStates)
		{
			CellId key = cellState.Key;
			RevisionId value = cellState.Value;
			if (!storageIndex.MapKey<RevisionManifest>(new IndexNodeId(value), dataElements, throwIfKeyNotFound: false, throwIfDataElementNotFound: false, out var dataElement))
			{
				throw new ClientOutOfSyncNeedResync();
			}
			dictionary.Add(key, new RevisionDelta(dataElement, RevisionId.Nil, storageIndex, dataElements, requireAllData: true));
		}
		return new StoreDelta(new StoreRootDelta(null, clientState.StoreRoot), dictionary);
	}

	public static void GetCurrentClientStateAndLatestChanges(CobaltEndpoint endpoint, ClientState clientState, out StoreDelta storeDeltaLatestServer, out StoreDelta storeDeltaCurrentClient, out ClientState clientStateAfterGet)
	{
		Roundtrip roundtrip = endpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			Knowledge = Knowledge.Empty
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		DataElementCollection responseDataElementCollection = roundtrip.ResponseDataElementCollection;
		StorageIndex dataElement = roundtrip.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
		storeDeltaCurrentClient = GetCurrentClientStateInternal(responseDataElementCollection, dataElement, clientState);
		GetLatestChangesInternal(responseDataElementCollection, dataElement, queryChangesRequest.Output.LearnedKnowledge, clientState, out storeDeltaLatestServer, out clientStateAfterGet);
	}

	public ClientState PutChanges(CobaltEndpoint endpoint, ClientState clientState, bool pinRevisions = false, Atom pinData = null)
	{
		if (endpoint == null)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (clientState == null)
		{
			throw new ArgumentNullException("clientState");
		}
		CellStorageUpdate cellStorageUpdate = new CellStorageUpdate(endpoint);
		Dictionary<CellId, RevisionId> dictionary = new Dictionary<CellId, RevisionId>(clientState.CellStates);
		foreach (KeyValuePair<CellId, RevisionDelta> revisionDelta2 in RevisionDeltas)
		{
			CellId key = revisionDelta2.Key;
			RevisionDelta value = revisionDelta2.Value;
			value.GetAsDataElementsForPut(key, cellStorageUpdate);
			dictionary[key] = value.RevisionId;
		}
		StoreRoot storeRoot;
		if (StoreRootDelta != null)
		{
			StoreRootDelta.GetAsDataElementsForPut(cellStorageUpdate);
			storeRoot = StoreRootDelta.Update;
		}
		else
		{
			storeRoot = clientState.StoreRoot;
		}
		if (pinRevisions)
		{
			if (!clientState.CellStates.TryGetValue(RevisionPinRootCellId, out var value2))
			{
				value2 = RevisionId.Nil;
			}
			List<RevisionObject> list = new List<RevisionObject>();
			foreach (KeyValuePair<CellId, RevisionDelta> revisionDelta3 in RevisionDeltas)
			{
				RevisionId revisionId = revisionDelta3.Value.RevisionId;
				CellId cellId = CellId.New();
				cellStorageUpdate.SetCell(cellId, revisionId, RevisionId.Nil);
				RevisionObject item = new RevisionObject(ObjectId.New(), pinData, null, ImmutableList.Create<CellId>(cellId));
				list.Add(item);
			}
			RevisionDelta revisionDelta = new RevisionDelta(RevisionId.New(), value2, list.Select((RevisionObject revisionObject) => new RootAndObjectId(RootId.New(), revisionObject.Id)), list);
			revisionDelta.GetAsDataElementsForPut(RevisionPinRootCellId, cellStorageUpdate);
			dictionary[RevisionPinRootCellId] = revisionDelta.RevisionId;
		}
		PutChangesRequest.OutputType outputType = cellStorageUpdate.Execute();
		Knowledge.Builder builder = new Knowledge.Builder();
		builder.MergeKnowledge(clientState.Knowledge);
		builder.MergeKnowledge(outputType.ResultantKnowledge);
		Knowledge knowledge = builder.FinishBuild();
		return new ClientState(knowledge, storeRoot, dictionary);
	}
}
