using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.Serialization;

namespace Cobalt.FragmentStorage;

public static class DataElementFragmentStorage
{
	private static readonly ArrayGuid XorGuidManifest = new ArrayGuid("{9E6BFC7F-FA08-4FEA-A18F-2A8369F1444A}");

	private static readonly ArrayGuid XorGuidFragments = new ArrayGuid("{DB0ECC25-A628-4AA3-8721-C6DCB2284B0D}");

	public static DataElement Add(BxStore.Update update, IList<DataElementFragmentBase> fragments)
	{
		DataElementFragmentBase first = fragments.FirstOrDefault();
		if (first == null)
		{
			throw new ArgumentException("Must provide one or more fragments");
		}
		if (fragments.Any((DataElementFragmentBase x) => x.FragmentOf != first.FragmentOf))
		{
			throw new ArgumentException("Fragments must all be for the same data element");
		}
		DataElementId fragmentOf = first.FragmentOf;
		using (new LogScope(ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "DataElementFragmentStorage.Add: DataElementId={0}", fragmentOf))
		{
			GetOrCreateManifest(update.Store, update.TransactionContext, fragmentOf, first.GetType(), out var dataElementManifest, out var nextManifestBlobId);
			Log.WriteObject(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Manifest", dataElementManifest);
			foreach (DataElementFragmentBase fragment in fragments)
			{
				Log.WriteObject(ComponentId.DataElementGraphBlobStore, Log.Level.VerboseEx, "Fragments", fragments);
				dataElementManifest.AddFragment(fragment);
			}
			if (dataElementManifest.IsComplete)
			{
				Log.WriteTag(23660309u, ComponentId.DataElementGraphBlobStore, Log.Level.Verbose, "Manifest is now complete. Retrieving full DE");
				return ReadBackInternal(update.Store, update.TransactionContext, fragmentOf, fragments);
			}
			if (!dataElementManifest.IsEmpty)
			{
				foreach (DataElementFragmentBase fragment2 in fragments)
				{
					BxStore.Blob blob = new BxStore.Blob(dataElementManifest.GetNextFragmentBlobId(), update.AllocateBsn(), fragment2.SerializeDataElement(enableLocalIdCompression: true));
					update.PutBlobCollection(GetFragmentsBlobCollectionId(fragmentOf), ImmutableList.Create<BxStore.Blob>(blob), BlobChangeFrequency.Frequent, Atom.Empty, updateExistingCollection: true);
				}
				BxStore.Blob blob2 = new BxStore.Blob(nextManifestBlobId, update.AllocateBsn(), CobaltSerializable.Serialize(dataElementManifest));
				update.PutBlobCollection(GetManifestBlobCollectionId(fragmentOf), ImmutableList.Create<BxStore.Blob>(blob2), BlobChangeFrequency.Frequent, Atom.Empty, updateExistingCollection: true);
			}
			return null;
		}
	}

	public static DataElement Add(BxStore.Update update, params DataElementFragmentBase[] fragments)
	{
		return Add(update, (IList<DataElementFragmentBase>)fragments);
	}

	public static DataElement Get(BxStore bxStore, TransactionContext transactionContext, DataElementId dataElementId, IEnumerable<DataElementFragmentBase> remainingFragments)
	{
		if (dataElementId.IsNil)
		{
			throw new ArgumentOutOfRangeException("dataElementId", "Cannot be nil");
		}
		if (remainingFragments.Any((DataElementFragmentBase x) => x.FragmentOf != dataElementId))
		{
			throw new ArgumentException("Fragments must all be for the dataElementId", "remainingFragmnets");
		}
		DataElementFragmentBase dataElementFragmentBase = remainingFragments.FirstOrDefault();
		if (dataElementFragmentBase == null)
		{
			throw new ArgumentException("Cannot be empty", "remainingFragments");
		}
		GetOrCreateManifest(bxStore, transactionContext, dataElementId, dataElementFragmentBase.GetType(), out var dataElementManifest, out var _);
		foreach (DataElementFragmentBase remainingFragment in remainingFragments)
		{
			dataElementManifest.AddFragment(remainingFragment);
		}
		if (!dataElementManifest.IsComplete)
		{
			return null;
		}
		return ReadBackInternal(bxStore, transactionContext, dataElementId, remainingFragments);
	}

	private static DataElement ReadBackInternal(BxStore bxStore, TransactionContext transactionContext, DataElementId dataElementId, IEnumerable<DataElementFragmentBase> remainingFragments)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
		blobCollectionQuery.BlobCollectionId = GetFragmentsBlobCollectionId(dataElementId);
		BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
		bxStore.Reader.ExecuteQuery(new StoreQuery[1] { blobCollectionQuery2 }, transactionContext);
		FragmentAssemblingDataElementCollectionWithBinarySupport fragmentAssemblingDataElementCollectionWithBinarySupport = new FragmentAssemblingDataElementCollectionWithBinarySupport();
		fragmentAssemblingDataElementCollectionWithBinarySupport.AddDataElements(remainingFragments);
		if (blobCollectionQuery2.QueriedBlobCollection != null)
		{
			Enumerator<BxStore.Blob> enumerator = blobCollectionQuery2.QueriedBlobCollection.Blobs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					BxStore.Blob current = enumerator.Current;
					DataElement dataElement = DataElement.DataElementFromBlob(current.Data, nullIfNotDataElement: false);
					fragmentAssemblingDataElementCollectionWithBinarySupport.Add(dataElement);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		fragmentAssemblingDataElementCollectionWithBinarySupport.AssembleFragments();
		DataElement dataElement2 = fragmentAssemblingDataElementCollectionWithBinarySupport.GetDataElement<DataElement>(dataElementId, nullIfNotFound: true);
		if (dataElement2 == null)
		{
			throw new ErrorExceptionTag(23660310u, ErrorValue.FragmentsIncomplete);
		}
		return dataElement2;
	}

	private static void GetOrCreateManifest(BxStore bxStore, TransactionContext transactionContext, DataElementId dataElementId, Type dataElementFragmentType, out DataElementManifest dataElementManifest, out uint nextManifestBlobId)
	{
		BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
		blobCollectionQuery.BlobCollectionId = GetManifestBlobCollectionId(dataElementId);
		BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
		bxStore.Reader.ExecuteQuery(new StoreQuery[1] { blobCollectionQuery2 }, transactionContext);
		if (blobCollectionQuery2.QueriedBlobCollection != null)
		{
			BxStore.Blob blob = ((IEnumerable<BxStore.Blob>)blobCollectionQuery2.QueriedBlobCollection.Blobs).OrderBy((BxStore.Blob x) => x.BlobId).Last();
			dataElementManifest = CobaltSerializable.Deserialize<DataElementManifest>(blob.Data);
			nextManifestBlobId = checked(blob.BlobId + 1);
		}
		else
		{
			dataElementManifest = DataElementManifest.CreateFor(dataElementFragmentType);
			nextManifestBlobId = 0u;
		}
	}

	private static BinaryId GetManifestBlobCollectionId(DataElementId id)
	{
		return new BinaryId(new ExtendedGuid(ArrayGuid.XorGuid(XorGuidManifest, id.Value.AsExtendedGuid.Guid), id.Value.AsExtendedGuid.Integer));
	}

	private static BinaryId GetFragmentsBlobCollectionId(DataElementId id)
	{
		return new BinaryId(new ExtendedGuid(ArrayGuid.XorGuid(XorGuidFragments, id.Value.AsExtendedGuid.Guid), id.Value.AsExtendedGuid.Integer));
	}
}
