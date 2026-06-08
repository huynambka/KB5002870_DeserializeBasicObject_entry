using System;

namespace Cobalt.DeltaClient2;

public class CellStorageUpdate
{
	private CobaltEndpoint _endpoint;

	private readonly StorageIndex.Builder _storageIndexBuilder;

	private readonly StorageIndex.Builder _storageIndexExpectedBuilder;

	private readonly DataElementCollection _dataElements;

	public StorageIndex.Builder StorageIndexBuilder => _storageIndexBuilder;

	public StorageIndex.Builder StorageIndexBuilderExpected => _storageIndexExpectedBuilder;

	public DataElementCollection DataElements => _dataElements;

	public CellStorageUpdate(CobaltEndpoint endpoint)
	{
		_endpoint = endpoint;
		_storageIndexBuilder = new StorageIndex.Builder();
		_storageIndexExpectedBuilder = new StorageIndex.Builder();
		_dataElements = new DataElementCollection();
	}

	public void SetCell(CellId cellId, RevisionId revisionId, RevisionId expectedRevisionId)
	{
		CellManifest.Builder builder = new CellManifest.Builder();
		builder.CurrrentRevisionId = revisionId;
		CellManifest.Builder builder2 = builder;
		CellManifest cellManifest = builder2.FinishBuild();
		CellManifest.Builder builder3 = new CellManifest.Builder();
		builder3.CurrrentRevisionId = expectedRevisionId;
		CellManifest.Builder builder4 = builder3;
		CellManifest cellManifest2 = builder4.FinishBuild();
		_dataElements.AddDataElements(cellManifest, cellManifest2);
		_storageIndexBuilder.AddEntry(IndexEntry.ForCell(cellId, cellManifest.Id));
		_storageIndexExpectedBuilder.AddEntry(IndexEntry.ForCell(cellId, cellManifest2.Id));
	}

	public PutChangesRequest.OutputType Execute()
	{
		if (_endpoint == null)
		{
			throw new InvalidOperationException("Execute has already been called");
		}
		StorageIndex storageIndex = _storageIndexBuilder.FinishBuild();
		StorageIndex storageIndex2 = _storageIndexExpectedBuilder.FinishBuild();
		_dataElements.AddDataElements(storageIndex, storageIndex2);
		Roundtrip roundtrip = _endpoint.CreateRoundtrip();
		_endpoint = null;
		PutChangesRequest putChangesRequest = roundtrip.PutChanges();
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexId = storageIndex.Id,
			StorageIndexIdExpected = storageIndex2.Id
		};
		putChangesRequest.RequestDataElementCollection.AddDataElements(_dataElements);
		roundtrip.Execute();
		roundtrip.ThrowIfAnyError();
		return putChangesRequest.Output;
	}
}
