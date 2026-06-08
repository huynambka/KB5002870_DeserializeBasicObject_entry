using System;
using System.IO;
using System.Text;

namespace Microsoft.Office.Server.Search.Query;

internal class RefinementSerializer
{
	private MemoryStream m_stream;

	public string Token => Convert.ToBase64String(m_stream.ToArray());

	public RefinementSerializer()
	{
		m_stream = new MemoryStream();
	}

	public RefinementSerializer(string token)
	{
		m_stream = new MemoryStream(Convert.FromBase64String(token));
	}

	private int ReadByte()
	{
		int num = m_stream.ReadByte();
		if (num == -1)
		{
			throw new FormatException("Token is invalid.");
		}
		return num;
	}

	private byte[] ReadBytes(int count)
	{
		byte[] array = new byte[count];
		int num = m_stream.Read(array, 0, count);
		if (num < count)
		{
			throw new FormatException("Token is invalid.");
		}
		return array;
	}

	public bool IsAtEnd()
	{
		return m_stream.Position == m_stream.Length;
	}

	public void WriteInt(int value)
	{
		bool flag = value < 0;
		if (flag)
		{
			value *= -1;
		}
		int num = 0;
		for (int num2 = value; num2 > 0; num2 >>= 1)
		{
			num++;
		}
		int num3 = (int)Math.Ceiling((double)(num + 4) / 8.0) - 1;
		byte b = (byte)(((byte)num3 << 4) | (flag ? 128 : 0));
		b |= (byte)(value & 0xF);
		m_stream.WriteByte(b);
		value >>= 4;
		while (num3 > 0)
		{
			m_stream.WriteByte((byte)(value & 0xFF));
			value >>= 8;
			num3--;
		}
	}

	public int ReadInt()
	{
		int num = ReadByte();
		bool flag = (num & 0x80) > 0;
		int num2 = (num & 0x70) >> 4;
		int num3 = num & 0xF;
		int num4 = 0;
		while (num2 > 0)
		{
			num = ReadByte();
			num <<= 4 + num4 * 8;
			num3 |= num;
			num2--;
			num4++;
		}
		if (flag)
		{
			num3 *= -1;
		}
		return num3;
	}

	public void WriteString(string value)
	{
		int byteCount = Encoding.UTF8.GetByteCount(value);
		WriteInt(byteCount);
		m_stream.Write(Encoding.UTF8.GetBytes(value), 0, byteCount);
	}

	public string ReadString()
	{
		int count = ReadInt();
		byte[] bytes = ReadBytes(count);
		return new string(Encoding.UTF8.GetChars(bytes));
	}
}
