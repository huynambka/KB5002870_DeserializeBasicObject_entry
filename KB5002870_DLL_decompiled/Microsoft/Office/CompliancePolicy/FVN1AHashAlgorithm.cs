using System;
using System.Security.Cryptography;

namespace Microsoft.Office.CompliancePolicy;

public sealed class FVN1AHashAlgorithm : HashAlgorithm
{
	private const ulong FnvSeed64 = 14695981039346656037uL;

	private const ulong FnvPrime64 = 1099511628211uL;

	private ulong hash = 14695981039346656037uL;

	public long HashAsLong => (long)hash;

	public override void Initialize()
	{
		hash = 14695981039346656037uL;
	}

	protected override void HashCore(byte[] array, int ibStart, int cbSize)
	{
		for (int i = 0; i < cbSize; i++)
		{
			hash = (hash ^ array[ibStart + i]) * 1099511628211L;
		}
	}

	protected override byte[] HashFinal()
	{
		return BitConverter.GetBytes(hash);
	}
}
