using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class TransportCapabilities
{
	public const int TotalSize = 4;

	private const int numberOptions = 5;

	private BitArray m_Data;

	public bool ContentTypeNegotiated
	{
		get
		{
			return m_Data[0];
		}
		set
		{
			m_Data[0] = value;
		}
	}

	public bool RequestBinary => m_Data[1];

	public bool RequestCompression => m_Data[2];

	public bool ResponseBinary
	{
		set
		{
			m_Data[3] = value;
		}
	}

	public bool ResponseCompression
	{
		set
		{
			m_Data[4] = value;
		}
	}

	public DataType RequestType
	{
		get
		{
			if (!ContentTypeNegotiated)
			{
				return DataType.TextXml;
			}
			if (RequestBinary && RequestCompression)
			{
				return DataType.CompressedBinaryXml;
			}
			if (RequestBinary)
			{
				return DataType.BinaryXml;
			}
			if (RequestCompression)
			{
				return DataType.CompressedXml;
			}
			return DataType.TextXml;
		}
	}

	public TransportCapabilities()
	{
		m_Data = new BitArray(32, defaultValue: false);
	}

	private TransportCapabilities(BitArray bitArray)
	{
		m_Data = new BitArray(bitArray);
	}

	public TransportCapabilities Clone()
	{
		return new TransportCapabilities(m_Data);
	}

	public void FromBytes(byte[] bytes)
	{
		int i = 0;
		int num = 0;
		int num2 = 0;
		for (; i < 32; i++)
		{
			m_Data[i] = 0 != (bytes[num] & (1 << num2));
			if (num2 == 7)
			{
				num++;
				num2 = 0;
			}
			else
			{
				num2++;
			}
		}
	}

	public byte[] GetBytes()
	{
		byte[] array = new byte[4];
		Array.Clear(array, 0, 4);
		int i = 0;
		int num = 0;
		int num2 = 0;
		for (; i < 32; i++)
		{
			array[num] |= (byte)(m_Data[i] ? (1 << num2) : 0);
			if (num2 == 7)
			{
				num++;
				num2 = 0;
			}
			else
			{
				num2++;
			}
		}
		return array;
	}

	public void FromString(string optionsStr)
	{
		if (string.IsNullOrEmpty(optionsStr))
		{
			m_Data.SetAll(value: false);
			return;
		}
		string[] array = optionsStr.Split(',');
		if (array.Length == 0)
		{
			m_Data.SetAll(value: false);
			return;
		}
		if (array.Length < 5)
		{
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "");
		}
		for (int i = 0; i < array.Length; i++)
		{
			int num;
			try
			{
				num = int.Parse(array[i], CultureInfo.InvariantCulture);
			}
			catch (Exception e)
			{
				throw new AdomdUnknownResponseException(e);
			}
			switch (num)
			{
			case 0:
				m_Data[i] = false;
				break;
			case 1:
				m_Data[i] = true;
				break;
			default:
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "");
			}
		}
	}

	public string GetString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(m_Data[0] ? "1" : "0");
		for (int i = 1; i < 5; i++)
		{
			stringBuilder.Append(",");
			stringBuilder.Append(m_Data[i] ? "1" : "0");
		}
		return stringBuilder.ToString();
	}
}
