using System;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt.BranchStorage;

public class CellEndpointSignature : EndpointSignature
{
	public StorageIndex StorageIndex { get; private set; }

	public CellEndpointSignature(StorageIndex storageIndex)
	{
		if (storageIndex == null)
		{
			throw new ArgumentNullException();
		}
		StorageIndex = storageIndex;
	}

	public CellEndpointSignature(CobaltEndpoint endpoint)
	{
		RequestBatch requestBatch = new RequestBatch();
		QueryChangesRequest queryChangesRequest = requestBatch.CreateRequest<QueryChangesRequest>();
		queryChangesRequest.Input = new QueryChangesRequest.InputType
		{
			TheFilter = new FilterIndexEntryIndexNodeType(IndexNodeType.Nil)
		};
		endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
		StorageIndex = queryChangesRequest.ResponseDataElementCollection.GetDataElement<StorageIndex>(queryChangesRequest.Output.StorageIndexId);
	}

	internal CellEndpointSignature(EndpointSignatureElement element)
		: base(element)
	{
		CellEndpointSignatureElement cellEndpointSignatureElement = element.FindChild<CellEndpointSignatureElement>();
		SerializationElement serializationElement = cellEndpointSignatureElement.FindChild(1, fromCurrent: false);
		StorageIndex = (StorageIndex)DataElement.DeserializeDataElement(serializationElement.Cast<DataElementSerializationElement>(), excludedStateOk: false);
	}

	public override string ToString()
	{
		return "";
	}

	public override bool Equals(EndpointSignature other)
	{
		if (other == null)
		{
			return false;
		}
		if (!(other is CellEndpointSignature cellEndpointSignature))
		{
			return false;
		}
		return StorageIndex.RepresentsSameState(cellEndpointSignature.StorageIndex);
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		CellEndpointSignatureElement element = new CellEndpointSignatureElement();
		writer.WriteStart(element);
		StorageIndex.Serialize(writer, enableLocalIdCompression: true, 1);
		writer.WriteEnd(element);
	}
}
