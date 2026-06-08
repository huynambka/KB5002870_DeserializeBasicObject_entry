using System;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.BinarySerialization.DataElementSerialization;

namespace Cobalt;

internal static class StreamObjectExtensions
{
	public static DataElementHash GetHash(this DataElementHashSO streamObject)
	{
		if (streamObject.HashingSchemeValue == 1)
		{
			return new DataElementHash(HashingScheme.WindowsBranchCache, streamObject.HashValue);
		}
		return default(DataElementHash);
	}

	public static void SetHash(this DataElementHashSO streamObject, DataElementHash value)
	{
		if (value.Scheme != HashingScheme.WindowsBranchCache)
		{
			throw new NotSupportedException();
		}
		streamObject.HashingSchemeValue = 1uL;
		streamObject.HashValue = value.HashValue;
	}

	public static HashingScheme GetHashingScheme(this ResponseDataElementMappingEntrySO streamObject)
	{
		if (streamObject.HashingSchemeValue == 1)
		{
			return HashingScheme.WindowsBranchCache;
		}
		return HashingScheme.Nil;
	}

	public static void SetHashingScheme(this ResponseDataElementMappingEntrySO streamObject, HashingScheme value)
	{
		if (value != HashingScheme.WindowsBranchCache && value != HashingScheme.Nil)
		{
			throw new NotSupportedException();
		}
		streamObject.HashingSchemeValue = 1uL;
	}

	public static HashingScheme GetHashingScheme(this HashingRequestSO streamObject)
	{
		if (streamObject.HashingSchemeValue == 1)
		{
			return HashingScheme.WindowsBranchCache;
		}
		return HashingScheme.Nil;
	}

	public static void SetHashingScheme(this HashingRequestSO streamObject, HashingScheme value)
	{
		if (value != HashingScheme.WindowsBranchCache && value != HashingScheme.Nil)
		{
			throw new NotSupportedException();
		}
		streamObject.HashingSchemeValue = 1uL;
	}
}
