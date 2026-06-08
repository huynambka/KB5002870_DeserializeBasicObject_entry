using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020038DA RID: 14554
	internal static class HashToolkit
	{
		// Token: 0x06021B6B RID: 138091 RVA: 0x00BBF064 File Offset: 0x00BBD264
		public static int HashForBloomFilter(int value, int buckets, int hashFunction)
		{
			if (hashFunction >= HashToolkit.bloomFilterPrimes.Length / 2)
			{
				throw new InvalidOperationException("Requested more hash functions than what is available");
			}
			return HashToolkit.Hash(HashToolkit.bloomFilterPrimes[hashFunction * 2], HashToolkit.bloomFilterPrimes[hashFunction * 2 + 1], value, buckets);
		}

		// Token: 0x06021B6C RID: 138092 RVA: 0x00BBF098 File Offset: 0x00BBD298
		internal static int Hash(long bigPrime1, long bigPrime2, int value, int buckets)
		{
			long num = (long)((int)((long)value + bigPrime1)) * bigPrime1 * bigPrime2;
			num ^= num >> 32;
			return (int)((num & long.MaxValue) % (long)buckets);
		}

		// Token: 0x0401B1B2 RID: 111026
		private static readonly long[] bloomFilterPrimes = new long[]
		{
			2038075121L, 2252945477L, 1569250379L, 1611623773L, 24262049L, 1931045239L, 3058329203L, 3058328729L, 2685457519L, 2576983909L,
			1500450271L, 2147483629L
		};
	}
}
