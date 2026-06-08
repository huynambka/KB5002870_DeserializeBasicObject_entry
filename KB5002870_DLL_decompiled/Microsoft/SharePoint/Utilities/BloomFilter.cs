using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class BloomFilter<T> : IFilter<T>
{
	private const int DefaultK = 5;

	private BitArray filter;

	private readonly int k;

	public int M { get; private set; }

	public int N { get; private set; }

	public BloomFilter(int m)
		: this(m, 5)
	{
	}

	public BloomFilter(byte[] blob)
	{
		MemoryStream input = new MemoryStream(blob);
		using BinaryReader binaryReader = new BinaryReader(input);
		M = binaryReader.ReadInt32();
		N = binaryReader.ReadInt32();
		k = binaryReader.ReadInt32();
		filter = new BitArray(binaryReader.ReadBytes(M / 8 + 1));
	}

	public BloomFilter(int m, int k)
	{
		filter = new BitArray(m);
		M = m;
		this.k = k;
	}

	public byte[] ToBlob()
	{
		MemoryStream memoryStream = new MemoryStream(12 + (M / 8 + 1));
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			binaryWriter.Write(M);
			binaryWriter.Write(N);
			binaryWriter.Write(k);
			byte[] array = new byte[M / 8 + 1];
			filter.CopyTo(array, 0);
			binaryWriter.Write(array);
		}
		return memoryStream.GetBuffer();
	}

	public void Shrink(int newM)
	{
		if (newM <= 1 || newM >= M || M % newM != 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "{0} is not a non-trivial divisor of m ({1})", new object[2] { newM, M }), "newM");
		}
		BitArray bitArray = new BitArray(newM);
		for (int i = 0; i < M; i++)
		{
			if (filter[i])
			{
				bitArray.Set(i % newM, value: true);
			}
		}
		filter = bitArray;
		M = newM;
	}

	public void Add(T element)
	{
		int hashCode = element.GetHashCode();
		for (int i = 0; i < k; i++)
		{
			filter.Set(HashToolkit.HashForBloomFilter(hashCode, M, i), value: true);
		}
		N++;
	}

	public bool Query(T element)
	{
		int hashCode = element.GetHashCode();
		for (int i = 0; i < k; i++)
		{
			if (!filter.Get(HashToolkit.HashForBloomFilter(hashCode, M, i)))
			{
				return false;
			}
		}
		return true;
	}

	public void Clear()
	{
		filter.SetAll(value: false);
		N = 0;
	}

	public double FalsePositiveProbability()
	{
		return Math.Pow(1.0 - Math.Pow(1.0 - 1.0 / (double)M, k * N), k);
	}

	public double FalsePositiveProbability(int n)
	{
		return Math.Pow(1.0 - Math.Pow(1.0 - 1.0 / (double)M, k * n), k);
	}
}
