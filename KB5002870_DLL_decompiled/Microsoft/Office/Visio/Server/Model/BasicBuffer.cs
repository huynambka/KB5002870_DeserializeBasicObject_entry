using System;
using System.Collections;

namespace Microsoft.Office.Visio.Server.Model;

internal struct BasicBuffer
{
	internal const short DefaultByteCount = 256;

	internal const byte DefaultRefCount = 4;

	private const byte ByteCountOffset = 0;

	private const byte RefCountOffset = 4;

	private byte[] bytes;

	private object[] refs;

	public bool IsEmpty => bytes == null;

	public int ByteCount => ReadInt32(0);

	public int RefCount => ReadUInt16(4);

	public int ByteCapacity => bytes.Length;

	public int RefCapacity => refs.Length;

	public void EnsureByteCount(int count, bool dynamicCapacity = true)
	{
		if (bytes != null)
		{
			if (ByteCapacity < count)
			{
				byte[] bytesToWrite = bytes;
				int num = (dynamicCapacity ? Math.Max(count, checked(ByteCapacity * 2)) : count);
				bytes = new byte[num];
				WriteBytes(bytesToWrite, 0);
			}
		}
		else
		{
			if (count <= 0)
			{
				throw new ArgumentException(null, "count");
			}
			bytes = new byte[dynamicCapacity ? Math.Max(count, 256) : count];
		}
		if (count > ByteCount)
		{
			WriteInt32(count, 0);
		}
	}

	public void EnsureRefCount(int count, bool dynamicCapacity = false)
	{
		checked
		{
			if (refs != null)
			{
				if (RefCapacity < count)
				{
					object[] objects = refs;
					int num = (dynamicCapacity ? Math.Max(count, RefCapacity * 2) : count);
					refs = new object[num];
					WriteObjects(objects, 0);
				}
			}
			else
			{
				if (count <= 0)
				{
					throw new ArgumentException(null, "count");
				}
				refs = new object[dynamicCapacity ? Math.Max(count, RefCapacity) : count];
			}
			if (count > RefCount)
			{
				WriteUInt16((ushort)count, 4);
			}
		}
	}

	public void AdjustBytes(int offset, int count, int delta)
	{
		checked
		{
			if (delta != 0)
			{
				byte[] array = bytes;
				bytes = new byte[array.Length + delta];
				Buffer.BlockCopy(array, 0, bytes, 0, offset);
				offset += count;
				Buffer.BlockCopy(array, offset, bytes, offset + delta, array.Length - offset);
				WriteUInt16((ushort)(ByteCount + delta), 0);
			}
		}
	}

	public void AdjustRefs(int offset, int count, int delta)
	{
		checked
		{
			if (delta != 0)
			{
				object[] array = refs;
				refs = new object[array.Length + delta];
				Array.Copy(array, 0, bytes, 0, offset);
				offset += count;
				Array.Copy(array, offset, refs, offset + delta, array.Length - offset);
				WriteUInt16((ushort)(RefCount + delta), 4);
			}
		}
	}

	public bool ReadBoolean(int offset)
	{
		return bytes[offset] != 0;
	}

	public void WriteBoolean(bool value, int offset)
	{
		if (value)
		{
			bytes[offset] = 1;
		}
		else
		{
			bytes[offset] = 0;
		}
	}

	public sbyte ReadSByte(int offset)
	{
		return (sbyte)bytes[offset];
	}

	public void WriteSByte(sbyte value, int offset)
	{
		bytes[offset] = (byte)value;
	}

	public byte ReadByte(int offset)
	{
		return bytes[offset];
	}

	public void WriteByte(byte value, int offset)
	{
		bytes[offset] = value;
	}

	public short ReadInt16(int offset)
	{
		return BitConverter.ToInt16(bytes, offset);
	}

	public void WriteInt16(short value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public ushort ReadUInt16(int offset)
	{
		return BitConverter.ToUInt16(bytes, offset);
	}

	public void WriteUInt16(ushort value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public int ReadInt32(int offset)
	{
		return BitConverter.ToInt32(bytes, offset);
	}

	public void WriteInt32(int value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public uint ReadUInt32(int offset)
	{
		return BitConverter.ToUInt32(bytes, offset);
	}

	public void WriteUInt32(uint value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public long ReadInt64(int offset)
	{
		return BitConverter.ToInt64(bytes, offset);
	}

	public void WriteInt64(long value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public ulong ReadUInt64(int offset)
	{
		return BitConverter.ToUInt64(bytes, offset);
	}

	public void WriteUInt64(ulong value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public double ReadDouble(int offset)
	{
		return BitConverter.ToDouble(bytes, offset);
	}

	public void WriteDouble(double value, int offset)
	{
		WriteBytes(BitConverter.GetBytes(value), offset);
	}

	public object ReadObject(int offset)
	{
		return refs[offset];
	}

	public void WriteObject(object value, int offset)
	{
		refs[offset] = value;
	}

	public byte[] ReadBytes(int offset, int count)
	{
		byte[] array = new byte[count];
		Buffer.BlockCopy(bytes, offset, array, 0, count);
		return array;
	}

	public void WriteBytes(byte[] bytesToWrite, int offset)
	{
		Buffer.BlockCopy(bytesToWrite, 0, bytes, offset, bytesToWrite.Length);
	}

	public void WriteBytes(BasicBuffer source, int offset, int count)
	{
		Buffer.BlockCopy(source.bytes, offset, bytes, offset, count);
	}

	public void WriteObjects(object[] objects, int offset)
	{
		Array.Copy(objects, 0, refs, offset, objects.Length);
	}

	public void WriteObjects(BasicBuffer source, int offset, int count)
	{
		Array.Copy(source.refs, offset, refs, offset, count);
	}

	public void TrimBytes(int count)
	{
		if (bytes != null)
		{
			if (count == 0)
			{
				bytes = null;
			}
			else if (count < bytes.Length)
			{
				byte[] src = bytes;
				bytes = new byte[count];
				Buffer.BlockCopy(src, 0, bytes, 0, count);
			}
		}
	}

	public void TrimRefs(int count)
	{
		if (refs != null)
		{
			if (count == 0)
			{
				refs = null;
			}
			else if (count < refs.Length)
			{
				object[] sourceArray = refs;
				refs = new object[count];
				Array.Copy(sourceArray, 0, refs, 0, count);
			}
		}
	}

	public void ReleaseRefs(int offset, int count)
	{
		switch (count)
		{
		case 1:
			if (refs != null && RefCapacity > offset)
			{
				refs[offset] = null;
			}
			break;
		default:
			if (refs != null && RefCapacity > offset)
			{
				WriteObjects(new object[count], offset);
			}
			break;
		case 0:
			break;
		}
	}

	public void Clear()
	{
		bytes = null;
		refs = null;
	}

	public BasicBuffer Clone(Func<object, object> cloneFunction)
	{
		BasicBuffer result = default(BasicBuffer);
		if (bytes != null)
		{
			result.bytes = new byte[ByteCapacity];
			result.WriteBytes(bytes, 0);
		}
		if (refs != null)
		{
			result.refs = new object[RefCapacity];
			if (cloneFunction == null)
			{
				result.WriteObjects(refs, 0);
			}
			else
			{
				for (int i = 0; i < result.RefCapacity; i = checked(i + 1))
				{
					object arg = ReadObject(i);
					arg = cloneFunction(arg);
					result.WriteObject(arg, i);
				}
			}
		}
		return result;
	}

	public static bool Equals(BasicBuffer buffer1, BasicBuffer buffer2)
	{
		if (!((IStructuralEquatable)buffer1.bytes).Equals((object)buffer2.bytes, StructuralComparisons.StructuralEqualityComparer))
		{
			return false;
		}
		int refCount = buffer1.RefCount;
		for (int i = 0; i < refCount; i = checked(i + 1))
		{
			if (!object.Equals(buffer1.refs[i], buffer2.refs[i]))
			{
				return false;
			}
		}
		return true;
	}

	public static bool Equals(BasicBuffer buffer1, BasicBuffer buffer2, BufferPosition position)
	{
		int byteCount = buffer1.ByteCount;
		if (byteCount != buffer2.ByteCount)
		{
			return false;
		}
		checked
		{
			for (int i = position.ByteOffset; i < byteCount; i++)
			{
				if (buffer1.bytes[i] != buffer2.bytes[i])
				{
					return false;
				}
			}
			int refCount = buffer1.RefCount;
			if (refCount != buffer2.RefCount)
			{
				return false;
			}
			for (int j = position.RefOffset; j < refCount; j++)
			{
				if (!object.Equals(buffer1.refs[j], buffer2.refs[j]))
				{
					return false;
				}
			}
			return true;
		}
	}
}
