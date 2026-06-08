using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Xslt;

internal class SerializationReader : BinaryReader
{
	public SerializationReader(SerializationInfo info, int signature)
		: base(new MemoryStream((byte[])info.GetValue("B", typeof(byte[]))))
	{
		if (ReadInt32() != signature)
		{
			throw new FormatException("Unrecognized format version.");
		}
	}

	public int ReadInt32Encoded()
	{
		return Read7BitEncodedInt();
	}

	public Guid ReadGuid()
	{
		if (!ReadBoolean())
		{
			return Guid.Empty;
		}
		return new Guid(ReadBytes(16));
	}

	public byte[] ReadByteArray()
	{
		int num = Read7BitEncodedInt();
		if (num > 1)
		{
			return ReadBytes(num - 1);
		}
		if (num != 1)
		{
			return null;
		}
		return new byte[0];
	}

	public string[] ReadStringArray()
	{
		int num = Read7BitEncodedInt();
		if (num == 0)
		{
			return null;
		}
		string[] array = new string[--num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ReadString();
		}
		return array;
	}

	public int ReadTypeToken()
	{
		return Token.CreateToken(TokenType.MemberRef, Read7BitEncodedInt());
	}

	public int[] ReadTypeTokenArray()
	{
		int num = Read7BitEncodedInt();
		if (num == 0)
		{
			return null;
		}
		int[] array = new int[--num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Token.CreateToken(TokenType.MemberRef, Read7BitEncodedInt());
		}
		return array;
	}

	public int[] ReadFixupArray()
	{
		int[] array = new int[Read7BitEncodedInt() << 1];
		int num = 0;
		for (int i = 0; i < array.Length; i += 2)
		{
			num = (array[i] = num + Read7BitEncodedInt());
			array[i + 1] = Token.Decode(Read7BitEncodedInt());
		}
		return array;
	}

	public DeltaStatus[] ReadDeltaStatusArray()
	{
		int num = Read7BitEncodedInt();
		if (num == 0)
		{
			return null;
		}
		DeltaStatus[] array = new DeltaStatus[--num];
		int num2 = 0;
		int num3 = num & -4;
		while (num2 < num3)
		{
			int num4 = ReadByte();
			array[num2++] = (DeltaStatus)((num4 >> 6) & 3);
			array[num2++] = (DeltaStatus)((num4 >> 4) & 3);
			array[num2++] = (DeltaStatus)((num4 >> 2) & 3);
			array[num2++] = (DeltaStatus)(num4 & 3);
		}
		while (num2 < num)
		{
			array[num2++] = (DeltaStatus)ReadByte();
		}
		return array;
	}

	public bool EndOfStream()
	{
		return BaseStream.Position == BaseStream.Length;
	}
}
