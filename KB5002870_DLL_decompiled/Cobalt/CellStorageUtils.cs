using System;
using System.Linq;
using Cobalt.Base;
using Cobalt.ProgressReporting;

namespace Cobalt;

public static class CellStorageUtils
{
	public static bool IsCellStorageDataElement(DataElementType dataElementType)
	{
		switch (dataElementType)
		{
		case DataElementType.StorageManifest:
		case DataElementType.CellManifest:
		case DataElementType.RevisionManifest:
		case DataElementType.ObjectGroup:
		case DataElementType.ObjectDataBlob:
			return true;
		default:
			return false;
		}
	}

	public static Knowledge CopyCellStorage(CobaltEndpoint source, CobaltEndpoint dest, ulong bufferSize = 0uL, Filter filter = null, bool allowFragments = true, Action<PutChangesRequest> beforeTargetPut = null, Progress progress = null, Knowledge knowledge = null, bool fullFileReplacePut = false, bool nonGenericSchema = false, UserAgent userAgent = null)
	{
		CopyCellStorage copyCellStorage = new CopyCellStorage(source, dest);
		copyCellStorage.BufferSize = bufferSize;
		copyCellStorage.Filter = filter;
		copyCellStorage.AllowFragments = allowFragments;
		copyCellStorage.KnowledgeBefore = knowledge;
		copyCellStorage.FullFileReplacePut = fullFileReplacePut;
		copyCellStorage.NonGenericSchema = nonGenericSchema;
		copyCellStorage.UserAgent = userAgent;
		CopyCellStorage copyCellStorage2 = copyCellStorage;
		copyCellStorage2.Copy(progress, beforeTargetPut);
		return copyCellStorage2.SourceKnowledgeAfter;
	}

	public static void CopyBranch(CobaltEndpoint source, CobaltEndpoint destination, out Knowledge sourceKnowledge, out Knowledge destinationKnowledge)
	{
		Roundtrip roundtrip = source.CreateRoundtrip();
		Roundtrip roundtrip2 = destination.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			Knowledge = Knowledge.Empty
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		PutChangesRequest putChangesRequest = roundtrip2.PutChanges();
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexId = queryChangesRequest.Output.StorageIndexId
		};
		roundtrip2.RequestDataElementCollection.AddDataElements(roundtrip.ResponseDataElementCollection);
		roundtrip2.Execute();
		Knowledge.Builder builder = new Knowledge.Builder();
		builder.MergeKnowledge(putChangesRequest.Output.ResultantKnowledge);
		destinationKnowledge = builder.FinishBuild();
		sourceKnowledge = queryChangesRequest.Output.LearnedKnowledge;
		roundtrip2.ThrowIfAnyError();
	}

	public static Knowledge GetEndpointKnowledge(CobaltEndpoint endpoint)
	{
		Roundtrip roundtrip = endpoint.CreateRoundtrip();
		QueryChangesRequest queryChangesRequest = roundtrip.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterNot(new FilterAll()),
			IncludeFilteredOutInKnowledge = true
		};
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		return queryChangesRequest.Output.LearnedKnowledge;
	}

	public static StorageManifest GetStorageManifest(CobaltEndpoint endpoint)
	{
		RequestBatch requestBatch = new RequestBatch();
		QueryChangesRequest queryChangesRequest = requestBatch.QueryChanges();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterIndexHierarchy(IndexNodeId.Root, FilterIndexHierarchy.Depth.TraverseFirstEdge),
			IncludeFilteredOutInKnowledge = true
		};
		endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		StorageIndex dataElement = requestBatch.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
		dataElement.MapKey<StorageManifest>(IndexNodeId.Root, requestBatch.ResponseDataElementCollection, out var dataElement2);
		return dataElement2;
	}

	public static CellStorageConfig GetCellStorageConfig(RequestBatch requestBatch, FilePartitionId partitionId, ArrayGuid waterlineGuid, CellStorageConfig.AllocateHashesDelegate allocateHashesDelegate = null)
	{
		CellStorageConfig cellStorageConfig = new CellStorageConfig();
		cellStorageConfig.StoreFragmentSize = 1048576uL;
		cellStorageConfig.SafeToReturnUpdatedWaterlinesForPutChanges = requestBatch.Requests.OfType<PutChangesRequest>().All((PutChangesRequest x) => x.Input.PutChangesType != PutChangesRequest.Type.Partial);
		cellStorageConfig.UseWaterlineGuidForSerialNumberKnowledge = partitionId != FilePartitionId.O14EditorsTable && partitionId != FilePartitionId.Content;
		cellStorageConfig.WaterlineGuid = waterlineGuid;
		cellStorageConfig.AllocateHashes = allocateHashesDelegate;
		return cellStorageConfig;
	}
}
