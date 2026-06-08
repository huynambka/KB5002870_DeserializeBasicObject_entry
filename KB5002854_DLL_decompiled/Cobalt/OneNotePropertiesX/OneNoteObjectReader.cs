using System;
using System.Collections.Generic;
using System.IO;
using Cobalt.Base.IO;

namespace Cobalt.OneNotePropertiesX;

public class OneNoteObjectReader
{
	internal static uint ObjectCountMask = 16777215u;

	internal static uint ObjectSubspacesAbsent = 2147483648u;

	internal static uint ExtendedStreamsPresent = 1073741824u;

	private BinaryReader _binReader;

	private List<uint> _objectIds = new List<uint>();

	private uint _cObjectIds;

	private List<uint> _objectSubspaceIds = new List<uint>();

	private uint _cObjectSubspaceIds;

	private List<uint> _contextIds = new List<uint>();

	private uint _cContextIds;

	public long Position => _binReader.BaseStream.Position;

	public OneNoteObjectReader(Atom data)
		: this(new StreamFromBytes(data))
	{
	}

	public OneNoteObjectReader(Stream stream)
	{
		_binReader = new BinaryReader(stream);
		checked
		{
			try
			{
				uint num = _binReader.ReadUInt32();
				bool flag = (num & ObjectSubspacesAbsent) != ObjectSubspacesAbsent;
				bool flag2 = (num & ExtendedStreamsPresent) == ExtendedStreamsPresent;
				if (flag2 && !flag)
				{
					throw new Exception("Inconsistent ObjectSpace array count definition");
				}
				_cObjectIds = num & ObjectCountMask;
				for (long num2 = 0L; num2 < _cObjectIds; num2++)
				{
					_objectIds.Add(_binReader.ReadUInt32());
				}
				if (flag)
				{
					uint num3 = _binReader.ReadUInt32();
					flag2 = (num3 & ExtendedStreamsPresent) == ExtendedStreamsPresent;
					_cObjectSubspaceIds = num3 & ObjectCountMask;
					for (int i = 0; i < _cObjectSubspaceIds; i++)
					{
						_objectSubspaceIds.Add(_binReader.ReadUInt32());
					}
				}
				if (flag2)
				{
					uint num4 = _binReader.ReadUInt32();
					flag2 = (num4 & ExtendedStreamsPresent) == ExtendedStreamsPresent;
					_cContextIds = num4 & ObjectCountMask;
					for (int j = 0; j < _cContextIds; j++)
					{
						_contextIds.Add(_binReader.ReadUInt32());
					}
				}
				while (flag2)
				{
					uint num5 = _binReader.ReadUInt32();
					flag2 = (num5 & ExtendedStreamsPresent) == ExtendedStreamsPresent;
					num5 &= ObjectCountMask;
					for (int k = 0; k < num5; k++)
					{
						_binReader.ReadUInt32();
					}
				}
			}
			catch (IOException innerException)
			{
				throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
			}
		}
	}

	public OneNoteObjectReader GetContainedBinaryLoader()
	{
		return new OneNoteObjectReader(_binReader.BaseStream);
	}

	public ushort ReadUInt16()
	{
		try
		{
			return _binReader.ReadUInt16();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public uint ReadUInt32()
	{
		try
		{
			return _binReader.ReadUInt32();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public short ReadInt16()
	{
		try
		{
			return _binReader.ReadInt16();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public int ReadInt32()
	{
		try
		{
			return _binReader.ReadInt32();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public long ReadInt64()
	{
		try
		{
			return _binReader.ReadInt64();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public sbyte ReadInt8()
	{
		try
		{
			return _binReader.ReadSByte();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public float ReadFloat()
	{
		try
		{
			return _binReader.ReadSingle();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public double ReadDouble()
	{
		try
		{
			return _binReader.ReadDouble();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public char[] ReadChars(int count)
	{
		try
		{
			return _binReader.ReadChars(count);
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public byte ReadByte()
	{
		try
		{
			return _binReader.ReadByte();
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public byte[] ReadBytes(int count)
	{
		try
		{
			return _binReader.ReadBytes(count);
		}
		catch (IOException innerException)
		{
			throw new Exception("Corrupt object definition: attempted to read past the end of the stream!", innerException);
		}
	}

	public uint[] ReadObjectIds(uint count)
	{
		uint[] array = new uint[count];
		checked
		{
			for (int i = 0; i < count; i++)
			{
				array[i] = _objectIds[0];
				_objectIds.RemoveAt(0);
			}
			_cObjectIds -= count;
			return array;
		}
	}

	public uint[] ReadSubspaceIds(uint count)
	{
		uint[] array = new uint[count];
		checked
		{
			for (int i = 0; i < count; i++)
			{
				array[i] = _objectSubspaceIds[0];
				_objectSubspaceIds.RemoveAt(0);
			}
			_cObjectSubspaceIds -= count;
			return array;
		}
	}

	public uint[] ReadContextIds(uint count)
	{
		uint[] array = new uint[count];
		checked
		{
			for (int i = 0; i < count; i++)
			{
				array[i] = _contextIds[0];
				_contextIds.RemoveAt(0);
			}
			_cContextIds -= count;
			return array;
		}
	}
}
