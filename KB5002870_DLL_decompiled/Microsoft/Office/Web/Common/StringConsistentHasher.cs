using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public sealed class StringConsistentHasher
{
	internal class ListComparer : IComparer<ListEntry>
	{
		public int Compare(ListEntry x, ListEntry y)
		{
			int num = x.Key.CompareTo(y.Key);
			if (num != 0)
			{
				return num;
			}
			num = string.Compare(x.Bucket, y.Bucket, StringComparison.Ordinal);
			if (num != 0)
			{
				Log.TraceTag(4847819u, (LogCategory)385, Log.Level.Warning, "ConsistentHash collision detected.  This is unexpected but not necessarily a problem.  Key: {0}, Buckets: {1}, {2}", x.Key, x.Bucket, y.Bucket);
			}
			return num;
		}
	}

	internal class ListEntry
	{
		public ulong Key;

		public string Bucket;

		public ListEntry(ulong key, string bucket)
		{
			Key = key;
			Bucket = bucket;
		}
	}

	private readonly ReaderWriterLock _readerWriterLock = new ReaderWriterLock();

	private const int s_lockFailsafeTimeout = 10000;

	private readonly ListComparer _comparer = new ListComparer();

	private List<ListEntry> _circle = new List<ListEntry>();

	private readonly int _numNodesPerBucket;

	private volatile bool _initialized;

	private static readonly ICircleSearch _circleSearch = new BinaryCircleSearch();

	public bool HasBuckets => _circle.Count > 0;

	public StringConsistentHasher(int numNodesPerBucket)
	{
		_numNodesPerBucket = numNodesPerBucket;
	}

	public void AddBuckets(IEnumerable<string> buckets)
	{
		List<ListEntry> list = new List<ListEntry>();
		Log.ShipAssertTag(4847817u, (LogCategory)385, !_initialized, "Buckets may be added only once per instance");
		using (HashAlgorithm hashAlgorithm = GetHasher())
		{
			foreach (string bucket in buckets)
			{
				for (int i = 0; i < _numNodesPerBucket; i = checked(i + 1))
				{
					ulong reducedHash = GetReducedHash(hashAlgorithm, GetNodeNameForBucket(bucket, i));
					list.Add(new ListEntry(reducedHash, bucket));
				}
			}
		}
		list.Sort(_comparer);
		_circle = list;
		_initialized = true;
	}

	public void RemoveBucket(string bucket)
	{
		GetLockObject().AcquireWriterLock(10000);
		try
		{
			List<ListEntry> list = new List<ListEntry>(_circle);
			using (HashAlgorithm hashAlgorithm = GetHasher())
			{
				for (int i = 0; i < _numNodesPerBucket; i = checked(i + 1))
				{
					ListEntry item = new ListEntry(GetReducedHash(hashAlgorithm, GetNodeNameForBucket(bucket, i)), bucket);
					int num = list.BinarySearch(item, _comparer);
					if (num >= 0)
					{
						list.RemoveAt(num);
					}
				}
			}
			list.Sort(_comparer);
			_circle = list;
		}
		finally
		{
			GetLockObject().ReleaseWriterLock();
		}
	}

	public void RemoveAllBuckets()
	{
		_circle = new List<ListEntry>();
	}

	public string GetBucketForItem(string item)
	{
		if (string.IsNullOrEmpty(item))
		{
			return null;
		}
		List<ListEntry> circle = _circle;
		if (circle.Count == 0)
		{
			return null;
		}
		using HashAlgorithm hashAlgorithm = GetHasher();
		ulong reducedHash = GetReducedHash(hashAlgorithm, item);
		return _circleSearch.FindClosestCircleNode(circle, reducedHash);
	}

	private HashAlgorithm GetHasher()
	{
		return new SHA1CryptoServiceProvider();
	}

	private ulong GetReducedHash(HashAlgorithm hashAlgorithm, string input)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(input);
		return BitConverter.ToUInt64(hashAlgorithm.ComputeHash(bytes), 0);
	}

	private static string GetNodeNameForBucket(string bucket, int nodeNumber)
	{
		return bucket + nodeNumber.ToString(CultureInfo.InvariantCulture);
	}

	private ReaderWriterLock GetLockObject()
	{
		return _readerWriterLock;
	}
}
