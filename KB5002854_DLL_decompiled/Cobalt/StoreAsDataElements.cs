using System.Collections.Generic;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class StoreAsDataElements
{
	public static readonly StoreAsDataElements Empty = new StoreAsDataElements(new DataElementCollection(StorageIndex.Empty), StorageIndex.Empty);

	public DataElementCollection DataElements { get; private set; }

	public StorageIndex StorageIndex { get; private set; }

	public StoreAsDataElements(DataElementCollection dataElements, StorageIndex storageIndex)
	{
		DataElements = dataElements;
		StorageIndex = storageIndex;
	}

	public StoreAsDataElements(DataElementCollection dataElements, DataElementId storageIndexId)
	{
		DataElements = dataElements;
		StorageIndex = (storageIndexId.IsNil ? StorageIndex.Empty : dataElements.GetDataElement<StorageIndex>(storageIndexId));
	}

	public StoreAsDataElements(IEnumerable<DataElement> dataElements, StorageIndex storageIndex)
		: this(new DataElementCollection(dataElements), storageIndex)
	{
	}

	public StoreAsDataElements(IEnumerable<DataElement> dataElements, DataElementId storageIndexId)
		: this(new DataElementCollection(dataElements), storageIndexId)
	{
	}

	public StoreAsDataElements(QueryChangesRequest request)
		: this(request.ResponseDataElementCollection, request.ResponseDataElementCollection.GetDataElement<StorageIndex>(request.Output.StorageIndexId))
	{
	}

	public StoreAsDataElements(DataElementGraphStore dataElementGraphStore)
	{
		DataElementGraphNew dataElementGraphNew = new DataElementGraphNew(dataElementGraphStore);
		if (dataElementGraphNew.Root != null)
		{
			dataElementGraphNew.Root.ToDataElementCollection(out var dataElementCollection, out var storageIndexId, isRoot: true);
			DataElements = dataElementCollection;
			StorageIndex = dataElementCollection.GetDataElement<StorageIndex>(storageIndexId);
		}
		else
		{
			DataElements = DataElementCollection.Empty;
			StorageIndex = StorageIndex.Empty;
		}
	}

	public void Upload(CobaltEndpoint dest, Progress progress, ulong bufferSize = 3145728uL)
	{
		using (progress = Progress.Ensure(progress, "Uploading"))
		{
			DataElementFragmentationStack dataElementFragmentationStack = new DataElementFragmentationStack(1048576uL);
			dataElementFragmentationStack.AddRange(DataElements);
			bool flag = false;
			int remaining = dataElementFragmentationStack.Remaining;
			int num = 0;
			IList<DataElement> list = dataElementFragmentationStack.Pop(bufferSize);
			while (list.Count > 0)
			{
				RequestBatch requestBatch = new RequestBatch();
				requestBatch.RequestDataElementCollection.AddDataElements(list);
				num = checked(num + list.Count);
				PutChangesRequest.Type type;
				if (dataElementFragmentationStack.Remaining > 0)
				{
					flag = true;
					type = PutChangesRequest.Type.Partial;
				}
				else
				{
					type = (flag ? PutChangesRequest.Type.LastPartial : PutChangesRequest.Type.Single);
					requestBatch.RequestDataElementCollection.AddDataElement(StorageIndex);
				}
				PutChangesRequest putChangesRequest = requestBatch.PutChanges();
				putChangesRequest.Input = new PutChangesRequest.InputType
				{
					PutChangesType = type,
					StorageIndexId = ((type != PutChangesRequest.Type.Partial) ? StorageIndex.Id : DataElementId.Nil),
					ImplyNullExpectedIfNoMapping = false,
					FullFileReplacePut = true
				};
				dest.ExecuteRequestBatch(requestBatch);
				requestBatch.ThrowIfAnyError();
				progress.WorkDone = new CustomWorkValue(remaining, num);
				list = dataElementFragmentationStack.Pop(bufferSize);
			}
		}
	}
}
