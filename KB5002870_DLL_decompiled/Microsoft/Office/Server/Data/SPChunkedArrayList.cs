using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Data;

internal class SPChunkedArrayList<T> : IEnumerable<T>, IEnumerable where T : new()
{
	private SPChunkedArray<T> m_buf;

	private int m_ichunk;

	private SPArrayChunk<T> m_curchunk;

	private int m_length;

	public int Length
	{
		get
		{
			return m_length;
		}
		protected set
		{
			m_length = value;
		}
	}

	public int Capacity => m_buf.Length;

	public int NumberOfChunks
	{
		get
		{
			checked
			{
				if (m_length != 0)
				{
					return unchecked(checked(m_length - 1) / SPChunkedArray<T>.ChunkSize) + 1;
				}
				return 0;
			}
		}
	}

	public int LastChunkLength
	{
		get
		{
			if (m_length != 0)
			{
				return checked(m_length - (NumberOfChunks - 1) * SPChunkedArray<T>.ChunkSize);
			}
			return 0;
		}
	}

	public static int ChunkSize => SPChunkedArray<T>.ChunkSize;

	public IEnumerable<SPArrayChunk<T>> Chunks
	{
		get
		{
			for (int i = 0; i < NumberOfChunks; i = checked(i + 1))
			{
				yield return GetChunk(i);
			}
		}
	}

	public T this[int index]
	{
		get
		{
			if (index < m_length)
			{
				return m_buf[index];
			}
			throw new ArgumentOutOfRangeException("index");
		}
		set
		{
			if (index < m_length)
			{
				m_buf[index] = value;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}
	}

	protected SPArrayChunk<T> CurrentChunk => m_curchunk;

	public SPChunkedArrayList(int size)
	{
		m_buf = new SPChunkedArray<T>(size);
		m_ichunk = 0;
		m_curchunk = m_buf.GetChunk(m_ichunk);
	}

	public SPArrayChunk<T> GetChunk(int index)
	{
		checked
		{
			if (index < NumberOfChunks - 1)
			{
				return m_buf.GetChunk(index);
			}
			if (index == NumberOfChunks - 1)
			{
				return new SPArrayChunk<T>(m_buf.GetChunk(index).ArrayChunk, LastChunkLength);
			}
			return null;
		}
	}

	private IEnumerator<T> Enumerator()
	{
		int cLength = Length;
		for (int i = 0; i < cLength; i = checked(i + 1))
		{
			if (cLength != Length)
			{
				throw new InvalidOperationException("The collection was modified during enumeration");
			}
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

	protected void EnsureSize(int size)
	{
		checked
		{
			if (m_buf.Length < size)
			{
				int size2 = (unchecked(checked(size - 1) / SPChunkedArray<T>.ChunkSize) + 1) * SPChunkedArray<T>.ChunkSize;
				m_buf.Resize(size2);
				m_curchunk = m_buf.GetChunk(m_ichunk);
			}
		}
	}

	protected void MoveNext()
	{
		checked
		{
			m_ichunk++;
			m_curchunk = m_buf.GetChunk(m_ichunk);
		}
	}

	protected int GetIndexAndUpdateCurrentChunk(int position)
	{
		int chunkIndex = SPChunkingUtililty.GetChunkIndex(position, SPChunkedArray<T>.ChunkSizeBitShift);
		if (m_ichunk != chunkIndex)
		{
			m_ichunk = chunkIndex;
			m_curchunk = m_buf.GetChunk(m_ichunk);
		}
		return SPChunkingUtililty.GetOffsetInChunk(position, SPChunkedArray<T>.ChunkSize);
	}

	public int Append(T[] buffer)
	{
		return Append(buffer, 0, buffer.Length);
	}

	public int Append(T[] buffer, int index, int count)
	{
		return Write(buffer, index, m_length, count);
	}

	public void Append(T value)
	{
		Write(value, Length);
	}

	public void Write(T value, int position)
	{
		checked
		{
			EnsureSize(position + 1);
			int indexAndUpdateCurrentChunk = GetIndexAndUpdateCurrentChunk(position);
			m_curchunk.ArrayChunk[indexAndUpdateCurrentChunk] = value;
			if (m_length < position + 1)
			{
				m_length = position + 1;
			}
		}
	}

	public int Write(T[] buffer, int index, int position, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (index < 0 || count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			EnsureSize(position + count);
			int indexAndUpdateCurrentChunk = GetIndexAndUpdateCurrentChunk(position);
			int num = WriteCore(buffer, index, count, ref m_curchunk, ref m_ichunk, indexAndUpdateCurrentChunk);
			if (m_length < position + num)
			{
				m_length = position + num;
			}
			return num;
		}
	}

	internal int WritePrivateChunk(T[] buffer, int index, int position, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (index < 0 || count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			if (m_length < position + count)
			{
				throw new ArgumentException();
			}
			int ichunk = SPChunkingUtililty.GetChunkIndex(position, SPChunkedArray<T>.ChunkSizeBitShift);
			SPArrayChunk<T> curchunk = m_buf.GetChunk(ichunk);
			int offsetInChunk = SPChunkingUtililty.GetOffsetInChunk(position, SPChunkedArray<T>.ChunkSize);
			return WriteCore(buffer, index, count, ref curchunk, ref ichunk, offsetInChunk);
		}
	}

	private int WriteCore(T[] buffer, int index, int count, ref SPArrayChunk<T> curchunk, ref int ichunk, int iichunk)
	{
		checked
		{
			int i;
			int num;
			for (i = 0; i < count; i += num)
			{
				num = Math.Min(curchunk.ArrayChunk.Length - iichunk, count - i);
				if (num < 0)
				{
					throw new ArgumentException();
				}
				Array.Copy(buffer, i + index, curchunk.ArrayChunk, iichunk, num);
				iichunk += num;
				if (iichunk >= SPChunkedArray<T>.ChunkSize)
				{
					iichunk -= SPChunkedArray<T>.ChunkSize;
					ichunk++;
					curchunk = m_buf.GetChunk(ichunk);
				}
			}
			return i;
		}
	}

	public void FastCopyChunks(SPChunkedArray<T> srcChunkedArr)
	{
		if (srcChunkedArr == null)
		{
			throw new ArgumentNullException("srcChunkedArr");
		}
		if (m_buf.Length < srcChunkedArr.Length)
		{
			m_buf = srcChunkedArr;
		}
		else
		{
			SPChunkedArray<T>.FastCopyChunks(srcChunkedArr, m_buf);
		}
		if (m_length < srcChunkedArr.Length)
		{
			m_length = srcChunkedArr.Length;
		}
		m_curchunk = m_buf.GetChunk(m_ichunk);
		GetIndexAndUpdateCurrentChunk(srcChunkedArr.Length);
	}

	public int Read(T[] buffer, int index, int position, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException();
		}
		checked
		{
			if (index < 0 || count < 0 || index + count > buffer.Length)
			{
				throw new ArgumentException();
			}
			if (position < 0)
			{
				throw new ArgumentException();
			}
			if (position >= m_length)
			{
				return 0;
			}
			count = Math.Min(count, m_length - position);
			int num = GetIndexAndUpdateCurrentChunk(position);
			int i;
			int num2;
			for (i = 0; i < count; i += num2)
			{
				num2 = Math.Min(m_curchunk.ArrayChunk.Length - num, count - i);
				Array.Copy(m_curchunk.ArrayChunk, num, buffer, i + index, num2);
				num += num2;
				if (num >= SPChunkedArray<T>.ChunkSize)
				{
					num -= SPChunkedArray<T>.ChunkSize;
					m_ichunk++;
					m_curchunk = m_buf.GetChunk(m_ichunk);
				}
			}
			return i;
		}
	}

	public bool Read(int position, ref T value)
	{
		if (position >= m_length)
		{
			return false;
		}
		int indexAndUpdateCurrentChunk = GetIndexAndUpdateCurrentChunk(position);
		value = m_curchunk.ArrayChunk[indexAndUpdateCurrentChunk];
		return true;
	}

	public void SetLength(int length)
	{
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length > m_length)
		{
			EnsureSize(length);
		}
		else if (length < m_length)
		{
			Shrink(length);
		}
		m_length = length;
	}

	private void Shrink(int length)
	{
		m_buf.Resize(length);
		m_curchunk = m_buf.GetChunk(m_ichunk);
	}
}
