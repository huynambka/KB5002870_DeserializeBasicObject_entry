using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Data;

internal class SPChunkedArray<T> : IEnumerable<T>, IEnumerable where T : new()
{
	private const int LargeObjectBitShift = 16;

	public const int LargeObjChunkSize = 65536;

	public const long MaxLength = 2147483647L;

	private T[][] m_chunks;

	private static int s_chunkSize;

	private static int s_typeSize;

	private static int s_chunkSizeBitShift;

	private int m_length;

	public int Length => m_length;

	public int NumberOfChunks
	{
		get
		{
			if (m_length != 0)
			{
				return checked(GetChunkIndex(m_length - 1) + 1);
			}
			return 0;
		}
	}

	public T this[int index]
	{
		get
		{
			if (index >= 0 && index < m_length)
			{
				return m_chunks[SPChunkingUtililty.GetChunkIndex(index, s_chunkSizeBitShift)][SPChunkingUtililty.GetOffsetInChunk(index, s_chunkSize)];
			}
			throw new ArgumentOutOfRangeException();
		}
		set
		{
			if (index >= 0 && index < m_length)
			{
				m_chunks[SPChunkingUtililty.GetChunkIndex(index, s_chunkSizeBitShift)][SPChunkingUtililty.GetOffsetInChunk(index, s_chunkSize)] = value;
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public IEnumerable<SPArrayChunk<T>> Chunks
	{
		get
		{
			for (int i = 0; i < NumberOfChunks; i = checked(i + 1))
			{
				yield return new SPArrayChunk<T>(m_chunks[i], m_chunks[i].Length);
			}
		}
	}

	public static int ChunkSize => s_chunkSize;

	public static int ChunkSizeBitShift => s_chunkSizeBitShift;

	static SPChunkedArray()
	{
		Type typeFromHandle = typeof(T);
		int num = 0;
		s_typeSize = 0;
		if (typeFromHandle == typeof(byte))
		{
			s_typeSize = 1;
		}
		else if (typeFromHandle == typeof(char))
		{
			s_typeSize = 2;
		}
		else if (typeFromHandle == typeof(int))
		{
			s_typeSize = 4;
		}
		else if (typeFromHandle == typeof(long))
		{
			s_typeSize = 8;
		}
		else if (typeFromHandle == typeof(uint))
		{
			s_typeSize = 4;
		}
		else if (typeFromHandle == typeof(ulong))
		{
			s_typeSize = 8;
		}
		else if (typeFromHandle == typeof(decimal))
		{
			s_typeSize = 16;
		}
		else if (typeFromHandle == typeof(float))
		{
			s_typeSize = 4;
		}
		else if (typeFromHandle == typeof(double))
		{
			s_typeSize = 8;
		}
		else if (typeFromHandle == typeof(short))
		{
			s_typeSize = 2;
		}
		else if (typeFromHandle == typeof(ushort))
		{
			s_typeSize = 2;
		}
		else if (!typeFromHandle.IsValueType)
		{
			s_typeSize = Marshal.SizeOf(typeof(IntPtr));
		}
		s_chunkSizeBitShift = checked(16 - s_typeSize switch
		{
			1 => 0, 
			2 => 1, 
			4 => 2, 
			8 => 3, 
			16 => 4, 
			_ => throw new ArgumentException("Supported only for built-in types and reference types"), 
		});
		s_chunkSize = 1 << s_chunkSizeBitShift;
	}

	public SPChunkedArray(long length)
	{
		if (length < 0)
		{
			throw new ArgumentException("length");
		}
		if (length > int.MaxValue)
		{
			throw new ArgumentException("length");
		}
		checked
		{
			if (length <= s_chunkSize)
			{
				m_chunks = new T[1][];
				m_chunks[0] = new T[length];
				m_length = (int)length;
				return;
			}
			int num = SPChunkingUtililty.GetChunkIndex((int)length, s_chunkSizeBitShift) + 1;
			m_chunks = new T[num][];
			for (int i = 0; i < num - 1; i++)
			{
				m_chunks[i] = new T[s_chunkSize];
			}
			m_chunks[num - 1] = new T[length - (num - 1) * s_chunkSize];
			m_length = (int)length;
		}
	}

	public SPChunkedArray(int length)
		: this((long)length)
	{
	}

	public T[] ToArray()
	{
		if (NumberOfChunks == 1)
		{
			return m_chunks[0];
		}
		T[] array = new T[m_length];
		int num = 0;
		checked
		{
			for (int i = 0; i < NumberOfChunks; i++)
			{
				Array.Copy(m_chunks[i], 0, array, num, m_chunks[i].Length);
				num += m_chunks[i].Length;
			}
			return array;
		}
	}

	public SPArrayChunk<T> GetChunk(int index)
	{
		if (index < NumberOfChunks)
		{
			return new SPArrayChunk<T>(m_chunks[index], m_chunks[index].Length);
		}
		return null;
	}

	public virtual void Resize(int size)
	{
		if (size < 0)
		{
			throw new ArgumentException();
		}
		if (size == 0)
		{
			m_chunks = new T[1][];
			m_length = 0;
			return;
		}
		int numberOfChunks = NumberOfChunks;
		int numberOfChunks2 = GetNumberOfChunks(size);
		checked
		{
			if (numberOfChunks2 < numberOfChunks)
			{
				T[] array = new T[GetLastChunkLength(size)];
				Array.Copy(m_chunks[numberOfChunks2 - 1], array, array.Length);
				m_length = size;
				m_chunks[numberOfChunks2 - 1] = array;
				for (int i = numberOfChunks2; i < m_chunks.Length; i++)
				{
					m_chunks[i] = null;
				}
				return;
			}
			if (numberOfChunks2 == numberOfChunks)
			{
				int lastChunkLength = GetLastChunkLength(size);
				T[] array2 = new T[lastChunkLength];
				Array.Copy(m_chunks[numberOfChunks - 1], array2, Math.Min(m_chunks[numberOfChunks - 1].Length, lastChunkLength));
				m_chunks[numberOfChunks2 - 1] = array2;
				m_length = size;
				return;
			}
			if (m_chunks.Length < numberOfChunks2)
			{
				T[][] array3 = new T[(m_chunks.Length * 2 > numberOfChunks2) ? (m_chunks.Length * 2) : numberOfChunks2][];
				int j;
				for (j = 0; j < m_chunks.Length; j++)
				{
					array3[j] = m_chunks[j];
				}
				for (; j < array3.Length; j++)
				{
					array3[j] = null;
				}
				m_chunks = array3;
			}
			if (SPChunkingUtililty.GetOffsetInChunk(m_length, s_chunkSize) != 0)
			{
				T[] array4 = new T[s_chunkSize];
				Array.Copy(m_chunks[numberOfChunks - 1], array4, m_chunks[numberOfChunks - 1].Length);
				m_chunks[numberOfChunks - 1] = array4;
				m_length = s_chunkSize * numberOfChunks;
			}
			while (numberOfChunks < numberOfChunks2 - 1)
			{
				m_chunks[numberOfChunks++] = new T[s_chunkSize];
				m_length += s_chunkSize;
			}
			m_chunks[numberOfChunks] = new T[size - m_length];
			m_length = size;
		}
	}

	private IEnumerator<T> Enumerator()
	{
		for (int i = 0; i < Length; i = checked(i + 1))
		{
			yield return this[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerator();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return Enumerator();
	}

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
		checked
		{
			if (srcIndex < 0 || srcIndex + count > source.Length)
			{
				throw new ArgumentException("srcIndex");
			}
			if (dstIndex < 0 || dstIndex + count > dst.Length)
			{
				throw new ArgumentException("dstIndex");
			}
			int num = SPChunkingUtililty.GetChunkIndex(srcIndex, s_chunkSizeBitShift);
			int num2 = SPChunkingUtililty.GetOffsetInChunk(srcIndex, s_chunkSize);
			T[] sourceArray = source.m_chunks[num];
			int num3;
			for (int i = 0; i < count; i += num3)
			{
				num3 = Math.Min(count - i, ChunkSize - num2);
				Array.Copy(sourceArray, num2, dst, i + dstIndex, num3);
				num2 += ChunkSize;
				if (num2 >= ChunkSize)
				{
					num2 -= ChunkSize;
					num++;
					if (num < source.m_chunks.Length)
					{
						sourceArray = source.m_chunks[num];
					}
				}
			}
		}
	}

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
		checked
		{
			if (srcIndex < 0 || count < 0 || srcIndex + count > source.Length)
			{
				throw new ArgumentException("srcIndex");
			}
			if (dstIndex < 0 || dstIndex + count > dst.Length)
			{
				throw new ArgumentException("dstIndex");
			}
			int num = SPChunkingUtililty.GetChunkIndex(dstIndex, s_chunkSizeBitShift);
			int num2 = SPChunkingUtililty.GetOffsetInChunk(dstIndex, s_chunkSize);
			T[] destinationArray = dst.m_chunks[num];
			int num3;
			for (int i = 0; i < count; i += num3)
			{
				num3 = Math.Min(count - i, ChunkSize - num2);
				Array.Copy(source, i + srcIndex, destinationArray, num2, num3);
				num2 += ChunkSize;
				if (num2 >= ChunkSize)
				{
					num2 -= ChunkSize;
					num++;
					if (num < dst.m_chunks.Length)
					{
						destinationArray = dst.m_chunks[num];
					}
				}
			}
		}
	}

	public static void FastCopyChunks(SPChunkedArray<T> source, SPChunkedArray<T> dst)
	{
		if (source.Length > dst.Length)
		{
			throw new ArgumentOutOfRangeException("source");
		}
		if (source.NumberOfChunks != 0)
		{
			int num = checked(source.NumberOfChunks - 1);
			SPArrayChunk<T> chunk = source.GetChunk(num);
			SPArrayChunk<T> chunk2 = dst.GetChunk(num);
			if (chunk.Length != chunk2.Length)
			{
				Array.Copy(source.m_chunks, dst.m_chunks, num);
				Array.Copy(chunk.ArrayChunk, chunk2.ArrayChunk, chunk.Length);
			}
			else
			{
				Array.Copy(source.m_chunks, dst.m_chunks, source.NumberOfChunks);
			}
		}
	}

	public static int GetNumberOfChunks(int length)
	{
		if (length > 0)
		{
			return checked(GetChunkIndex(length - 1) + 1);
		}
		return 0;
	}

	public static int GetLastChunkLength(int length)
	{
		if (length > 0)
		{
			if (GetOffsetInChunk(length) != 0)
			{
				return GetOffsetInChunk(length);
			}
			return s_chunkSize;
		}
		return 0;
	}

	public static int GetChunkIndex(int index)
	{
		return SPChunkingUtililty.GetChunkIndex(index, s_chunkSizeBitShift);
	}

	public static int GetOffsetInChunk(int index)
	{
		return SPChunkingUtililty.GetOffsetInChunk(index, s_chunkSize);
	}
}
