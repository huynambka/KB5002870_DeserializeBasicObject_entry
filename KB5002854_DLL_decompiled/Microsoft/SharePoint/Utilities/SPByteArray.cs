using System;
using System.Collections;
using System.IO;

namespace Microsoft.SharePoint.Utilities;

internal class SPByteArray : IComparable, IEnumerable
{
	protected byte[] m_bytes;

	protected int m_len;

	protected int m_hashCode;

	public virtual int Length => m_len;

	public virtual byte this[int offset] => ReadByte(offset);

	public SPByteArray(byte[] bytes, int length, bool copy)
	{
		if (bytes == null || length < 0 || bytes.Length < length)
		{
			throw new ArgumentException();
		}
		m_len = length;
		if (copy)
		{
			m_bytes = new byte[m_len];
			for (int i = 0; i < m_len; i++)
			{
				m_bytes[i] = bytes[i];
			}
		}
		else
		{
			m_bytes = bytes;
		}
		for (int j = 0; j < m_len; j++)
		{
			m_hashCode += Convert.ToInt32(m_bytes[j]);
		}
	}

	public override int GetHashCode()
	{
		return m_hashCode;
	}

	public override bool Equals(object id)
	{
		return Equals(id as SPByteArray);
	}

	public virtual bool Equals(SPByteArray id2)
	{
		if ((object)id2 == null || id2.Length != Length)
		{
			return false;
		}
		for (int i = 0; i < Length; i++)
		{
			if (m_bytes[i] != id2.m_bytes[i])
			{
				return false;
			}
		}
		return true;
	}

	public static bool operator <(SPByteArray a, SPByteArray b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.CompareTo(b) < 0;
	}

	public static bool operator ==(SPByteArray a, SPByteArray b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(SPByteArray a, SPByteArray b)
	{
		return !(a == b);
	}

	public static bool operator >(SPByteArray a, SPByteArray b)
	{
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.CompareTo(b) > 0;
	}

	public virtual int CompareTo(object id)
	{
		SPByteArray sPByteArray = id as SPByteArray;
		if (sPByteArray == null)
		{
			return -1;
		}
		if (sPByteArray.Length > Length)
		{
			return -1;
		}
		if (sPByteArray.Length < Length)
		{
			return 1;
		}
		for (int num = Length - 1; num >= 0; num--)
		{
			if (m_bytes[num] < sPByteArray.m_bytes[num])
			{
				return -1;
			}
			if (m_bytes[num] > sPByteArray.m_bytes[num])
			{
				return 1;
			}
		}
		return 0;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		for (int i = 0; i < Length; i++)
		{
			yield return this[i];
		}
	}

	public virtual byte ReadByte(int offset)
	{
		if (offset < 0 || offset >= Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		return m_bytes[offset];
	}

	public virtual void CopyTo(byte[] array, int lenToCopy)
	{
		if (lenToCopy < 0 || lenToCopy > Length)
		{
			throw new ArgumentOutOfRangeException();
		}
		for (int i = 0; i < lenToCopy; i++)
		{
			array[i] = m_bytes[i];
		}
	}

	public virtual void WriteToWriter(BinaryWriter writer)
	{
		writer.Write(m_bytes);
	}

	public virtual void WriteToWriter(BinaryWriter writer, int index, int count)
	{
		writer.Write(m_bytes, index, count);
	}
}
