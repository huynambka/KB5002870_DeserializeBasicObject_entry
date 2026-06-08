using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public class BlobIdAndStorageToken : Tuple<BlobStore.BlobId, ulong>, IEquatable<BlobIdAndStorageToken>
{
	public BlobStore.BlobId BlobId => base.Item1;

	public ulong StorageToken => base.Item2;

	public BlobIdAndStorageToken(BlobStore.BlobId blobId, ulong storageToken)
		: base(blobId, storageToken)
	{
	}

	public BlobIdAndStorageToken EnsureStorageTokenCorrectForRoot(ulong root)
	{
		return new BlobIdAndStorageToken(storageToken: (StorageToken != 0 && StorageToken != 1) ? StorageToken : root, blobId: BlobId);
	}

	public override string ToString()
	{
		return $"BlobId={BlobId}, StorageToken={StorageToken}";
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(BlobId.GetHashCode(), Hashing.Hash(StorageToken));
	}

	public bool Equals(BlobIdAndStorageToken other)
	{
		if (other == null)
		{
			return false;
		}
		if (BlobId == other.BlobId)
		{
			return StorageToken == other.StorageToken;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((BlobIdAndStorageToken)obj);
	}

	public static bool operator ==(BlobIdAndStorageToken left, BlobIdAndStorageToken right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(BlobIdAndStorageToken left, BlobIdAndStorageToken right)
	{
		return !object.Equals(left, right);
	}

	public static IDictionary<ulong, ISet<BlobStore.BlobId>> GetStorageTokenToDeleteBlobs(IEnumerable<BlobIdAndStorageToken> blobIdAndStorageTokens)
	{
		Dictionary<ulong, ISet<BlobStore.BlobId>> dictionary = new Dictionary<ulong, ISet<BlobStore.BlobId>>();
		foreach (BlobIdAndStorageToken blobIdAndStorageToken in blobIdAndStorageTokens)
		{
			((IDictionary<ulong, ISet<BlobStore.BlobId>>)dictionary).GetAddIfNot(blobIdAndStorageToken.StorageToken, (Func<ISet<BlobStore.BlobId>>)(() => new HashSet<BlobStore.BlobId>())).Add(blobIdAndStorageToken.BlobId);
		}
		return dictionary;
	}
}
