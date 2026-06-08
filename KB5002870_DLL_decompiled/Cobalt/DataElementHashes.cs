using System;
using System.Collections;
using System.Collections.Generic;
using Cobalt.Base.IO;

namespace Cobalt;

public class DataElementHashes : IEnumerable<DataElementHash>, IEnumerable
{
	private Atom _windowsBranchCacheHash;

	public int Count
	{
		get
		{
			if (_windowsBranchCacheHash == null)
			{
				return 0;
			}
			return 1;
		}
	}

	public void Add(DataElementHash hash)
	{
		if (!hash.IsNil)
		{
			if (hash.Scheme != HashingScheme.WindowsBranchCache)
			{
				throw new NotSupportedException("The implementation currently only supports HashingScheme.WindowsBranchCache");
			}
			if (_windowsBranchCacheHash != null && !Bytes.AreEqualBytes(_windowsBranchCacheHash, hash.HashValue))
			{
				throw new ErrorExceptionTag(24524443u, ErrorValue.InconsistentDataElementHash);
			}
			_windowsBranchCacheHash = hash.HashValue;
		}
	}

	public DataElementHash GetHash(HashingScheme hashingScheme)
	{
		if (hashingScheme != HashingScheme.WindowsBranchCache || _windowsBranchCacheHash == null)
		{
			return default(DataElementHash);
		}
		return new DataElementHash(HashingScheme.WindowsBranchCache, _windowsBranchCacheHash);
	}

	public void Merge(IEnumerable<DataElementHash> hashes)
	{
		if (hashes == null)
		{
			return;
		}
		foreach (DataElementHash hash in hashes)
		{
			Add(hash);
		}
	}

	public bool HasHash(HashingScheme hashingScheme)
	{
		if (hashingScheme == HashingScheme.WindowsBranchCache)
		{
			return _windowsBranchCacheHash != null;
		}
		return false;
	}

	public IEnumerator<DataElementHash> GetEnumerator()
	{
		if (_windowsBranchCacheHash != null)
		{
			yield return new DataElementHash(HashingScheme.WindowsBranchCache, _windowsBranchCacheHash);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
