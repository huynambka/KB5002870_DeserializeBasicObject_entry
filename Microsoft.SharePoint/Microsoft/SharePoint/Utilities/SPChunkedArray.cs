using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026F8 RID: 9976
	internal class SPChunkedArray<T> : IEnumerable<T>, IEnumerable where T : new()
	{
		// Token: 0x06018040 RID: 98368 RVA: 0x0091612C File Offset: 0x0091432C
		static SPChunkedArray()
		{
			Type typeFromHandle = typeof(T);
			SPChunkedArray<T>.s_typeSize = 0;
			if (typeFromHandle == typeof(byte))
			{
				SPChunkedArray<T>.s_typeSize = 1;
			}
			else if (typeFromHandle == typeof(char))
			{
				SPChunkedArray<T>.s_typeSize = 2;
			}
			else if (typeFromHandle == typeof(int))
			{
				SPChunkedArray<T>.s_typeSize = 4;
			}
			else if (typeFromHandle == typeof(long))
			{
				SPChunkedArray<T>.s_typeSize = 8;
			}
			else if (typeFromHandle == typeof(uint))
			{
				SPChunkedArray<T>.s_typeSize = 4;
			}
			else if (typeFromHandle == typeof(ulong))
			{
				SPChunkedArray<T>.s_typeSize = 8;
			}
			else if (typeFromHandle == typeof(decimal))
			{
				SPChunkedArray<T>.s_typeSize = 16;
			}
			else if (typeFromHandle == typeof(float))
			{
				SPChunkedArray<T>.s_typeSize = 4;
			}
			else if (typeFromHandle == typeof(double))
			{
				SPChunkedArray<T>.s_typeSize = 8;
			}
			else if (typeFromHandle == typeof(short))
			{
				SPChunkedArray<T>.s_typeSize = 2;
			}
			else if (typeFromHandle == typeof(ushort))
			{
				SPChunkedArray<T>.s_typeSize = 2;
			}
			else if (!typeFromHandle.IsValueType)
			{
				SPChunkedArray<T>.s_typeSize = Marshal.SizeOf(typeof(IntPtr));
			}
			int num = SPChunkedArray<T>.s_typeSize;
			int num2;
			switch (num)
			{
			case 1:
				num2 = 0;
				goto IL_01AB;
			case 2:
				num2 = 1;
				goto IL_01AB;
			case 3:
				break;
			case 4:
				num2 = 2;
				goto IL_01AB;
			default:
				if (num == 8)
				{
					num2 = 3;
					goto IL_01AB;
				}
				if (num == 16)
				{
					num2 = 4;
					goto IL_01AB;
				}
				break;
			}
			throw new ArgumentException("Supported only for built-in types and reference types");
			IL_01AB:
			SPChunkedArray<T>.s_chunkSizeBitShift = 16 - num2;
			SPChunkedArray<T>.s_chunkSize = 1 << SPChunkedArray<T>.s_chunkSizeBitShift;
		}

		// Token: 0x06018041 RID: 98369 RVA: 0x009162FC File Offset: 0x009144FC
		public SPChunkedArray(long length)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
			if (length > 2147483647L)
			{
				throw new ArgumentException("length");
			}
			if (length <= (long)SPChunkedArray<T>.s_chunkSize)
			{
				this.m_chunks = new T[1][];
				this.m_chunks[0] = new T[length];
				this.m_length = (int)length;
			}
			else
			{
				int num = SPChunkingUtililty.GetChunkIndex((int)length, SPChunkedArray<T>.s_chunkSizeBitShift) + 1;
				this.m_chunks = new T[num][];
				for (int i = 0; i < num - 1; i++)
				{
					this.m_chunks[i] = new T[SPChunkedArray<T>.s_chunkSize];
				}
				this.m_chunks[num - 1] = new T[length - (long)((num - 1) * SPChunkedArray<T>.s_chunkSize)];
				this.m_length = (int)length;
			}
			SPCoordinatedStreamBufferFactory.RecordMemoryAllocation((long)(this.m_length * SPChunkedArray<T>.s_typeSize));
		}

		// Token: 0x06018042 RID: 98370 RVA: 0x009163D2 File Offset: 0x009145D2
		public SPChunkedArray(int length)
			: this((long)length)
		{
		}

		// Token: 0x170073F9 RID: 29689
		// (get) Token: 0x06018043 RID: 98371 RVA: 0x009163DC File Offset: 0x009145DC
		public int Length
		{
			get
			{
				return this.m_length;
			}
		}

		// Token: 0x170073FA RID: 29690
		// (get) Token: 0x06018044 RID: 98372 RVA: 0x009163E4 File Offset: 0x009145E4
		public int NumberOfChunks
		{
			get
			{
				if (this.m_length != 0)
				{
					return SPChunkedArray<T>.GetChunkIndex(this.m_length - 1) + 1;
				}
				return 0;
			}
		}

		// Token: 0x170073FB RID: 29691
		public T this[int index]
		{
			get
			{
				if (index >= 0 && index < this.m_length)
				{
					return this.m_chunks[SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<T>.s_chunkSizeBitShift)][SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<T>.s_chunkSize)];
				}
				throw new ArgumentOutOfRangeException();
			}
			set
			{
				if (index >= 0 && index < this.m_length)
				{
					this.m_chunks[SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<T>.s_chunkSizeBitShift)][SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<T>.s_chunkSize)] = value;
					return;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x170073FC RID: 29692
		// (get) Token: 0x06018047 RID: 98375 RVA: 0x00916588 File Offset: 0x00914788
		public IEnumerable<SPArrayChunk<T>> Chunks
		{
			get
			{
				for (int i = 0; i < this.NumberOfChunks; i++)
				{
					yield return new SPArrayChunk<T>(this.m_chunks[i], this.m_chunks[i].Length);
				}
				yield break;
			}
		}

		// Token: 0x06018048 RID: 98376 RVA: 0x009165A8 File Offset: 0x009147A8
		public T[] ToArray()
		{
			if (this.NumberOfChunks == 1)
			{
				return this.m_chunks[0];
			}
			T[] array = new T[this.m_length];
			int num = 0;
			for (int i = 0; i < this.NumberOfChunks; i++)
			{
				Array.Copy(this.m_chunks[i], 0, array, num, this.m_chunks[i].Length);
				num += this.m_chunks[i].Length;
			}
			return array;
		}

		// Token: 0x06018049 RID: 98377 RVA: 0x0091660E File Offset: 0x0091480E
		public SPArrayChunk<T> GetChunk(int index)
		{
			if (index < this.NumberOfChunks)
			{
				return new SPArrayChunk<T>(this.m_chunks[index], this.m_chunks[index].Length);
			}
			return null;
		}

		// Token: 0x0601804A RID: 98378 RVA: 0x00916634 File Offset: 0x00914834
		public virtual void Resize(int size)
		{
			if (size < 0)
			{
				throw new ArgumentException();
			}
			SPCoordinatedStreamBufferFactory.RecordMemoryAllocation((long)((size - this.m_length) * SPChunkedArray<T>.s_typeSize));
			if (size == 0)
			{
				this.m_chunks = new T[1][];
				this.m_length = 0;
				return;
			}
			int i = this.NumberOfChunks;
			int numberOfChunks = SPChunkedArray<T>.GetNumberOfChunks(size);
			if (numberOfChunks < i)
			{
				T[] array = new T[SPChunkedArray<T>.GetLastChunkLength(size)];
				Array.Copy(this.m_chunks[numberOfChunks - 1], array, array.Length);
				this.m_length = size;
				this.m_chunks[numberOfChunks - 1] = array;
				for (int j = numberOfChunks; j < this.m_chunks.Length; j++)
				{
					this.m_chunks[j] = null;
				}
				return;
			}
			if (numberOfChunks == i)
			{
				int lastChunkLength = SPChunkedArray<T>.GetLastChunkLength(size);
				T[] array2 = new T[lastChunkLength];
				Array.Copy(this.m_chunks[i - 1], array2, Math.Min(this.m_chunks[i - 1].Length, lastChunkLength));
				this.m_chunks[numberOfChunks - 1] = array2;
				this.m_length = size;
				return;
			}
			if (this.m_chunks.Length < numberOfChunks)
			{
				T[][] array3 = new T[(this.m_chunks.Length * 2 > numberOfChunks) ? (this.m_chunks.Length * 2) : numberOfChunks][];
				int k;
				for (k = 0; k < this.m_chunks.Length; k++)
				{
					array3[k] = this.m_chunks[k];
				}
				while (k < array3.Length)
				{
					array3[k] = null;
					k++;
				}
				this.m_chunks = array3;
			}
			if (SPChunkingUtililty.GetOffsetInChunk(this.m_length, SPChunkedArray<T>.s_chunkSize) != 0)
			{
				T[] array4 = new T[SPChunkedArray<T>.s_chunkSize];
				Array.Copy(this.m_chunks[i - 1], array4, this.m_chunks[i - 1].Length);
				this.m_chunks[i - 1] = array4;
				this.m_length = SPChunkedArray<T>.s_chunkSize * i;
			}
			while (i < numberOfChunks - 1)
			{
				this.m_chunks[i++] = new T[SPChunkedArray<T>.s_chunkSize];
				this.m_length += SPChunkedArray<T>.s_chunkSize;
			}
			this.m_chunks[i] = new T[size - this.m_length];
			this.m_length = size;
		}

		// Token: 0x0601804B RID: 98379 RVA: 0x009168E0 File Offset: 0x00914AE0
		private IEnumerator<T> Enumerator()
		{
			for (int i = 0; i < this.Length; i++)
			{
				yield return this[i];
			}
			yield break;
		}

		// Token: 0x0601804C RID: 98380 RVA: 0x009168FC File Offset: 0x00914AFC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Enumerator();
		}

		// Token: 0x0601804D RID: 98381 RVA: 0x00916904 File Offset: 0x00914B04
		public IEnumerator<T> GetEnumerator()
		{
			return this.Enumerator();
		}

		// Token: 0x170073FD RID: 29693
		// (get) Token: 0x0601804E RID: 98382 RVA: 0x0091690C File Offset: 0x00914B0C
		public static int ChunkSize
		{
			get
			{
				return SPChunkedArray<T>.s_chunkSize;
			}
		}

		// Token: 0x170073FE RID: 29694
		// (get) Token: 0x0601804F RID: 98383 RVA: 0x00916913 File Offset: 0x00914B13
		public static int ChunkSizeBitShift
		{
			get
			{
				return SPChunkedArray<T>.s_chunkSizeBitShift;
			}
		}

		// Token: 0x06018050 RID: 98384 RVA: 0x0091691C File Offset: 0x00914B1C
		public static void Copy(SPChunkedArray<T> source, int srcIndex, T[] dst, int dstIndex, int count)
		{
			if (dst == null)
			{
				throw new ArgumentNullException("dst");
			}
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (srcIndex < 0 || srcIndex + count > source.Length)
			{
				throw new ArgumentException("srcIndex");
			}
			if (dstIndex < 0 || dstIndex + count > dst.Length)
			{
				throw new ArgumentException("dstIndex");
			}
			int num = SPChunkingUtililty.GetChunkIndex(srcIndex, SPChunkedArray<T>.s_chunkSizeBitShift);
			int num2 = SPChunkingUtililty.GetOffsetInChunk(srcIndex, SPChunkedArray<T>.s_chunkSize);
			T[] array = source.m_chunks[num];
			int num3;
			for (int i = 0; i < count; i += num3)
			{
				num3 = Math.Min(count - i, SPChunkedArray<T>.ChunkSize - num2);
				Array.Copy(array, num2, dst, i + dstIndex, num3);
				num2 += SPChunkedArray<T>.ChunkSize;
				if (num2 >= SPChunkedArray<T>.ChunkSize)
				{
					num2 -= SPChunkedArray<T>.ChunkSize;
					num++;
					if (num < source.m_chunks.Length)
					{
						array = source.m_chunks[num];
					}
				}
			}
		}

		// Token: 0x06018051 RID: 98385 RVA: 0x009169F8 File Offset: 0x00914BF8
		public static void Copy(T[] source, int srcIndex, SPChunkedArray<T> dst, int dstIndex, int count)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (dst == null)
			{
				throw new ArgumentNullException("dst");
			}
			if (srcIndex < 0 || count < 0 || srcIndex + count > source.Length)
			{
				throw new ArgumentException("srcIndex");
			}
			if (dstIndex < 0 || dstIndex + count > dst.Length)
			{
				throw new ArgumentException("dstIndex");
			}
			int num = SPChunkingUtililty.GetChunkIndex(dstIndex, SPChunkedArray<T>.s_chunkSizeBitShift);
			int num2 = SPChunkingUtililty.GetOffsetInChunk(dstIndex, SPChunkedArray<T>.s_chunkSize);
			T[] array = dst.m_chunks[num];
			int num3;
			for (int i = 0; i < count; i += num3)
			{
				num3 = Math.Min(count - i, SPChunkedArray<T>.ChunkSize - num2);
				Array.Copy(source, i + srcIndex, array, num2, num3);
				num2 += SPChunkedArray<T>.ChunkSize;
				if (num2 >= SPChunkedArray<T>.ChunkSize)
				{
					num2 -= SPChunkedArray<T>.ChunkSize;
					num++;
					if (num < dst.m_chunks.Length)
					{
						array = dst.m_chunks[num];
					}
				}
			}
		}

		// Token: 0x06018052 RID: 98386 RVA: 0x00916AD8 File Offset: 0x00914CD8
		public static void FastCopyChunks(SPChunkedArray<T> source, SPChunkedArray<T> dst)
		{
			if (source.Length > dst.Length)
			{
				throw new ArgumentOutOfRangeException("source");
			}
			if (source.NumberOfChunks == 0)
			{
				return;
			}
			int num = source.NumberOfChunks - 1;
			SPArrayChunk<T> chunk = source.GetChunk(num);
			SPArrayChunk<T> chunk2 = dst.GetChunk(num);
			if (chunk.Length != chunk2.Length)
			{
				Array.Copy(source.m_chunks, dst.m_chunks, num);
				Array.Copy(chunk.ArrayChunk, chunk2.ArrayChunk, chunk.Length);
				return;
			}
			Array.Copy(source.m_chunks, dst.m_chunks, source.NumberOfChunks);
		}

		// Token: 0x06018053 RID: 98387 RVA: 0x00916B6F File Offset: 0x00914D6F
		public static int GetNumberOfChunks(int length)
		{
			if (length > 0)
			{
				return SPChunkedArray<T>.GetChunkIndex(length - 1) + 1;
			}
			return 0;
		}

		// Token: 0x06018054 RID: 98388 RVA: 0x00916B81 File Offset: 0x00914D81
		public static int GetLastChunkLength(int length)
		{
			if (length <= 0)
			{
				return 0;
			}
			if (SPChunkedArray<T>.GetOffsetInChunk(length) != 0)
			{
				return SPChunkedArray<T>.GetOffsetInChunk(length);
			}
			return SPChunkedArray<T>.s_chunkSize;
		}

		// Token: 0x06018055 RID: 98389 RVA: 0x00916B9D File Offset: 0x00914D9D
		public static int GetChunkIndex(int index)
		{
			return SPChunkingUtililty.GetChunkIndex(index, SPChunkedArray<T>.s_chunkSizeBitShift);
		}

		// Token: 0x06018056 RID: 98390 RVA: 0x00916BAA File Offset: 0x00914DAA
		public static int GetOffsetInChunk(int index)
		{
			return SPChunkingUtililty.GetOffsetInChunk(index, SPChunkedArray<T>.s_chunkSize);
		}

		// Token: 0x0400F4DD RID: 62685
		private const int LargeObjectBitShift = 16;

		// Token: 0x0400F4DE RID: 62686
		public const int LargeObjChunkSize = 65536;

		// Token: 0x0400F4DF RID: 62687
		public const long MaxLength = 2147483647L;

		// Token: 0x0400F4E0 RID: 62688
		private T[][] m_chunks;

		// Token: 0x0400F4E1 RID: 62689
		private static int s_chunkSize;

		// Token: 0x0400F4E2 RID: 62690
		private static int s_typeSize;

		// Token: 0x0400F4E3 RID: 62691
		private static int s_chunkSizeBitShift;

		// Token: 0x0400F4E4 RID: 62692
		private int m_length;
	}
}
