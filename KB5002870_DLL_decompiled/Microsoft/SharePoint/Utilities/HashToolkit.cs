using System;

namespace Microsoft.SharePoint.Utilities;

internal static class HashToolkit
{
	private static readonly long[] bloomFilterPrimes = new long[12]
	{
		2038075121L, 2252945477L, 1569250379L, 1611623773L, 24262049L, 1931045239L, 3058329203L, 3058328729L, 2685457519L, 2576983909L,
		1500450271L, 2147483629L
	};

	public static int HashForBloomFilter(int value, int buckets, int hashFunction)
	{
		if (hashFunction >= bloomFilterPrimes.Length / 2)
		{
			throw new InvalidOperationException("Requested more hash functions than what is available");
		}
		return Hash(bloomFilterPrimes[hashFunction * 2], bloomFilterPrimes[hashFunction * 2 + 1], value, buckets);
	}

	internal static int Hash(long bigPrime1, long bigPrime2, int value, int buckets)
	{
		long num = (int)(value + bigPrime1) * bigPrime1 * bigPrime2;
		num ^= num >> 32;
		return (int)((num & 0x7FFFFFFFFFFFFFFFL) % buckets);
	}
}
