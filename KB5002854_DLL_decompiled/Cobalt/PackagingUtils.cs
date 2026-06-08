using System.Collections.Generic;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.CellStorage;

namespace Cobalt;

public static class PackagingUtils
{
	public static PackageMetadata PutStream(ByteData data, CobaltEndpoint endpoint)
	{
		PackageReader packageReader = new PackageReader(data, okIfNotPackage: false);
		IEnumerator<DataElement> enumerator = packageReader.ReadDataElements().GetEnumerator();
		ulong num = 8388608uL;
		StorageIndex storageIndex = null;
		bool flag = false;
		bool flag2 = false;
		do
		{
			flag2 = false;
			ulong num2 = 0uL;
			RequestBatch requestBatch = new RequestBatch();
			PutChangesRequest putChangesRequest = requestBatch.CreateRequest<PutChangesRequest>();
			while (enumerator.MoveNext())
			{
				DataElement current = enumerator.Current;
				if (current is StorageIndex storageIndex2)
				{
					if (storageIndex2.Id == packageReader.Metadata.StorageIndexId)
					{
						storageIndex = storageIndex2;
					}
				}
				else
				{
					requestBatch.RequestDataElementCollection.AddDataElement(current);
					num2 = checked(num2 + current.SerializedSize);
				}
				if (num2 >= num)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				if (storageIndex == null)
				{
					throw new ErrorExceptionTag(24478620u, ErrorValue.PackagingFdaFormatInvalid);
				}
				requestBatch.RequestDataElementCollection.Add(storageIndex);
			}
			if (flag2 && !flag)
			{
				SeedEmptyStore(endpoint);
			}
			putChangesRequest.Input = new PutChangesRequest.InputType
			{
				FullFileReplacePut = (!flag2 && !flag),
				StorageIndexId = (flag2 ? DataElementId.Nil : storageIndex.Id),
				PutChangesType = (flag2 ? PutChangesRequest.Type.Partial : (flag ? PutChangesRequest.Type.LastPartial : PutChangesRequest.Type.Single)),
				ImplyNullExpectedIfNoMapping = false
			};
			endpoint.ExecuteRequestBatch(requestBatch);
			requestBatch.ThrowIfAnyError();
			flag = flag || flag2;
		}
		while (flag2);
		enumerator.Dispose();
		return packageReader.Metadata;
	}

	public static Atom PackageFromStore(StoreAsDataElements storeAsDataElements)
	{
		PackageMetadata metadata = new PackageMetadata(ArrayGuid.NewGuid(), ArrayGuid.NewGuid(), ArrayGuid.Empty, storeAsDataElements.StorageIndex.Id);
		PackagingFdaNew.Package package = new PackagingFdaNew.Package(metadata, ImmutableList.ToImmutableList<DataElement>((IEnumerable<DataElement>)storeAsDataElements.DataElements));
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter writer = new CobaltBinaryWriter(atomBuilder);
		package.Write(writer, null);
		return atomBuilder.FinishBuild();
	}

	private static void SeedEmptyStore(CobaltEndpoint endpoint)
	{
		StorageManifestNode storageManifestNode = new StorageManifestNode().WithSchemaId(ArrayGuid.NewGuid());
		storageManifestNode.ToDataElementCollection(out var dataElementCollection, out var storageIndexId, isRoot: true);
		RequestBatch requestBatch = new RequestBatch();
		PutChangesRequest putChangesRequest = requestBatch.CreateRequest<PutChangesRequest>();
		putChangesRequest.Input = new PutChangesRequest.InputType
		{
			StorageIndexId = storageIndexId,
			FullFileReplacePut = true,
			ImplyNullExpectedIfNoMapping = false
		};
		requestBatch.RequestDataElementCollection.AddDataElements(dataElementCollection);
		endpoint.ExecuteRequestBatch(requestBatch);
		requestBatch.ThrowIfAnyError();
	}
}
