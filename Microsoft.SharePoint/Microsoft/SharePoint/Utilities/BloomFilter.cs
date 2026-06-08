using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020038D9 RID: 14553
	internal class BloomFilter<T> : IFilter<T>
	{
		// Token: 0x1700A95F RID: 43359
		// (get) Token: 0x06021B5D RID: 138077 RVA: 0x00BBED12 File Offset: 0x00BBCF12
		// (set) Token: 0x06021B5E RID: 138078 RVA: 0x00BBED1A File Offset: 0x00BBCF1A
		public int M { get; private set; }

		// Token: 0x1700A960 RID: 43360
		// (get) Token: 0x06021B5F RID: 138079 RVA: 0x00BBED23 File Offset: 0x00BBCF23
		// (set) Token: 0x06021B60 RID: 138080 RVA: 0x00BBED2B File Offset: 0x00BBCF2B
		public int N { get; private set; }

		// Token: 0x06021B61 RID: 138081 RVA: 0x00BBED34 File Offset: 0x00BBCF34
		public BloomFilter(int m)
			: this(m, 5)
		{
		}

		// Token: 0x06021B62 RID: 138082 RVA: 0x00BBED40 File Offset: 0x00BBCF40
		public BloomFilter(byte[] blob)
		{
			MemoryStream memoryStream = new MemoryStream(blob);
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				this.M = binaryReader.ReadInt32();
				this.N = binaryReader.ReadInt32();
				this.k = binaryReader.ReadInt32();
				this.filter = new BitArray(binaryReader.ReadBytes(this.M / 8 + 1));
			}
		}

		// Token: 0x06021B63 RID: 138083 RVA: 0x00BBEDBC File Offset: 0x00BBCFBC
		public BloomFilter(int m, int k)
		{
			this.filter = new BitArray(m);
			this.M = m;
			this.k = k;
		}

		// Token: 0x06021B64 RID: 138084 RVA: 0x00BBEDE0 File Offset: 0x00BBCFE0
		public byte[] ToBlob()
		{
			MemoryStream memoryStream = new MemoryStream(12 + (this.M / 8 + 1));
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write(this.M);
				binaryWriter.Write(this.N);
				binaryWriter.Write(this.k);
				byte[] array = new byte[this.M / 8 + 1];
				this.filter.CopyTo(array, 0);
				binaryWriter.Write(array);
			}
			return memoryStream.GetBuffer();
		}

		// Token: 0x06021B65 RID: 138085 RVA: 0x00BBEE74 File Offset: 0x00BBD074
		public void Shrink(int newM)
		{
			if (newM <= 1 || newM >= this.M || this.M % newM != 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "{0} is not a non-trivial divisor of m ({1})", new object[] { newM, this.M }), "newM");
			}
			BitArray bitArray = new BitArray(newM);
			for (int i = 0; i < this.M; i++)
			{
				if (this.filter[i])
				{
					bitArray.Set(i % newM, true);
				}
			}
			this.filter = bitArray;
			this.M = newM;
		}

		// Token: 0x06021B66 RID: 138086 RVA: 0x00BBEF10 File Offset: 0x00BBD110
		public void Add(T element)
		{
			int hashCode = element.GetHashCode();
			for (int i = 0; i < this.k; i++)
			{
				this.filter.Set(HashToolkit.HashForBloomFilter(hashCode, this.M, i), true);
			}
			this.N++;
		}

		// Token: 0x06021B67 RID: 138087 RVA: 0x00BBEF64 File Offset: 0x00BBD164
		public bool Query(T element)
		{
			int hashCode = element.GetHashCode();
			for (int i = 0; i < this.k; i++)
			{
				if (!this.filter.Get(HashToolkit.HashForBloomFilter(hashCode, this.M, i)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06021B68 RID: 138088 RVA: 0x00BBEFAD File Offset: 0x00BBD1AD
		public void Clear()
		{
			this.filter.SetAll(false);
			this.N = 0;
		}

		// Token: 0x06021B69 RID: 138089 RVA: 0x00BBEFC4 File Offset: 0x00BBD1C4
		public double FalsePositiveProbability()
		{
			return Math.Pow(1.0 - Math.Pow(1.0 - 1.0 / (double)this.M, (double)(this.k * this.N)), (double)this.k);
		}

		// Token: 0x06021B6A RID: 138090 RVA: 0x00BBF018 File Offset: 0x00BBD218
		public double FalsePositiveProbability(int n)
		{
			return Math.Pow(1.0 - Math.Pow(1.0 - 1.0 / (double)this.M, (double)(this.k * n)), (double)this.k);
		}

		// Token: 0x0401B1AD RID: 111021
		private const int DefaultK = 5;

		// Token: 0x0401B1AE RID: 111022
		private BitArray filter;

		// Token: 0x0401B1AF RID: 111023
		private readonly int k;
	}
}
