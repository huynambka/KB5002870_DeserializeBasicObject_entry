using System;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Xslt;

internal class SerializationWriter : BinaryWriter
{
	private const int InitialStreamCapacity = 32768;

	public SerializationWriter(int signature)
		: base(new MemoryStream(32768))
	{
		Write(signature);
	}

	public void WriteInt32Encoded(int value)
	{
		Write7BitEncodedInt(value);
	}

	public void WriteGuid(Guid value)
	{
		if (value == Guid.Empty)
		{
			Write(value: false);
			return;
		}
		Write(value: true);
		Write(value.ToByteArray());
	}

	public void WriteByteArray(byte[] array)
	{
		if (array == null)
		{
			Write7BitEncodedInt(0);
			return;
		}
		int num = array.Length;
		Write7BitEncodedInt(num + 1);
		if (num > 0)
		{
			base.Write(array);
		}
	}

	public void WriteStringArray(string[] array)
	{
		if (array == null)
		{
			Write7BitEncodedInt(0);
			return;
		}
		int num = array.Length;
		Write7BitEncodedInt(num + 1);
		foreach (string value in array)
		{
			Write(value);
		}
	}

	public void WriteTypeToken(int token)
	{
		Write7BitEncodedInt(Token.GetNumber(token));
	}

	public void WriteTypeTokenArray(int[] tokens)
	{
		if (tokens == null)
		{
			Write7BitEncodedInt(0);
			return;
		}
		int num = tokens.Length;
		Write7BitEncodedInt(num + 1);
		for (int i = 0; i < num; i++)
		{
			Write7BitEncodedInt(Token.GetNumber(tokens[i]));
		}
	}

	public void WriteFixupArray(int[] fixup)
	{
		Write7BitEncodedInt(fixup.Length >> 1);
		int num = 0;
		for (int i = 0; i < fixup.Length; i += 2)
		{
			Write7BitEncodedInt(fixup[i] - num);
			num = fixup[i];
			Write7BitEncodedInt(Token.Encode(fixup[i + 1]));
		}
	}

	public void WriteDeltaStatusArray(DeltaStatus[] array)
	{
		if (array == null)
		{
			Write7BitEncodedInt(0);
			return;
		}
		int num = array.Length;
		int num2 = 0;
		int num3 = num & -4;
		Write7BitEncodedInt(num + 1);
		while (num2 < num3)
		{
			int num4 = ((int)array[num2++] << 6) | ((int)array[num2++] << 4) | ((int)array[num2++] << 2) | (int)array[num2++];
			Write((byte)num4);
		}
		while (num2 < num)
		{
			Write((byte)array[num2++]);
		}
	}

	public void Flush(SerializationInfo info)
	{
		info.AddValue("B", ((MemoryStream)BaseStream).ToArray(), typeof(byte[]));
	}
}
