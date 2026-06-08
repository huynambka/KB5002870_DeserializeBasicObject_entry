using System;
using System.IO;

namespace Cobalt.Base.IO;

public static class BytesUtils
{
	public static int ReadFromBytes(Bytes bytes, Range rangeToRead, byte[] buffer, int offset)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		if (offset < 0 || offset >= buffer.Length)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		checked
		{
			if (rangeToRead.Length > (ulong)(buffer.Length - offset))
			{
				throw new ArgumentOutOfRangeException("rangeToRead", "The range to read is larger than the given buffer.");
			}
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(new BytesRange(bytes, rangeToRead));
			return cobaltBinaryReader.Read(buffer, offset, (int)rangeToRead.Length);
		}
	}

	public static bool TryRawAndTextDecoded(Atom data, Func<Atom, bool> func)
	{
		try
		{
			if (func(data))
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		Atom atom = DecodeBinaryTextData(data);
		if (atom != null)
		{
			try
			{
				if (func(atom))
				{
					return true;
				}
			}
			catch (Exception)
			{
			}
		}
		return false;
	}

	public static Atom DecodeBinaryTextData(Bytes data)
	{
		return DecodeBinaryTextData(new StreamReader(new StreamFromBytes(data)));
	}

	public static Atom DecodeBinaryTextData(TextReader reader)
	{
		AtomBuilder atomBuilder = new AtomBuilder();
		CobaltBinaryWriter cobaltBinaryWriter = new CobaltBinaryWriter(atomBuilder);
		checked
		{
			string text;
			while ((text = reader.ReadLine()) != null)
			{
				if (text.StartsWith("0x"))
				{
					int i;
					byte value;
					byte value2;
					for (i = 2; i < unchecked(text.Length / 2) * 2 && HexCharToByte(text[i], out value) && HexCharToByte(text[i + 1], out value2); i += 2)
					{
						cobaltBinaryWriter.Write((byte)((value << 4) | value2));
					}
					if (i < unchecked(text.Length / 2) * 2)
					{
						return null;
					}
				}
				else
				{
					if (!byte.TryParse(text, out var result))
					{
						return null;
					}
					cobaltBinaryWriter.Write(result);
				}
			}
			cobaltBinaryWriter.Flush();
			return atomBuilder.FinishBuild();
		}
	}

	private static bool HexCharToByte(char ch, out byte value)
	{
		switch (ch)
		{
		case '0':
			value = 0;
			break;
		case '1':
			value = 1;
			break;
		case '2':
			value = 2;
			break;
		case '3':
			value = 3;
			break;
		case '4':
			value = 4;
			break;
		case '5':
			value = 5;
			break;
		case '6':
			value = 6;
			break;
		case '7':
			value = 7;
			break;
		case '8':
			value = 8;
			break;
		case '9':
			value = 9;
			break;
		case 'A':
		case 'a':
			value = 10;
			break;
		case 'B':
		case 'b':
			value = 11;
			break;
		case 'C':
		case 'c':
			value = 12;
			break;
		case 'D':
		case 'd':
			value = 13;
			break;
		case 'E':
		case 'e':
			value = 14;
			break;
		case 'F':
		case 'f':
			value = 15;
			break;
		default:
			value = 0;
			return false;
		}
		return true;
	}
}
