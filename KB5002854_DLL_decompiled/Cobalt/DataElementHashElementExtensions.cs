using System;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt;

public static class DataElementHashElementExtensions
{
	public static DataElementHash GetHash(this DataElementHashElement element)
	{
		if (element.HashingSchemeValue == 1)
		{
			return new DataElementHash(HashingScheme.WindowsBranchCache, element.HashValue);
		}
		return default(DataElementHash);
	}

	public static void SetHash(this DataElementHashElement element, DataElementHash value)
	{
		if (value.Scheme != HashingScheme.WindowsBranchCache)
		{
			throw new NotSupportedException();
		}
		element.HashingSchemeValue = 1uL;
		element.HashValue = value.HashValue;
	}
}
