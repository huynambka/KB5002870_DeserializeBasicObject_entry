using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal sealed class X509SubjectAlternativeNameExtension : X509Extension
{
	internal const string OidValue = "2.5.29.17";

	internal const string OidFriendlyName = "Subject Alternative Name";

	private bool m_Decoded;

	private List<string> m_DnsNames;

	public IEnumerable<string> DnsNames
	{
		get
		{
			if (!m_Decoded)
			{
				DecodeExtension();
			}
			return m_DnsNames;
		}
	}

	public X509SubjectAlternativeNameExtension(X509Extension extension)
		: base(extension, extension?.Critical ?? false)
	{
	}

	public X509SubjectAlternativeNameExtension(IEnumerable<X509AlternativeName> alternativeNames)
		: base(new Oid("2.5.29.17", "Subject Alternative Name"), EncodeExtension(alternativeNames), critical: false)
	{
	}

	public override void CopyFrom(AsnEncodedData asnEncodedData)
	{
		base.CopyFrom(asnEncodedData);
		m_Decoded = false;
	}

	private static byte[] EncodeExtension(IEnumerable<X509AlternativeName> alternativeNames)
	{
		int num = 0;
		foreach (X509AlternativeName alternativeName in alternativeNames)
		{
			num += alternativeName.RawData.Length;
		}
		List<byte> list = new List<byte>(num + 8);
		list.Add(48);
		AppendAsn1DerEncodedLength(list, num);
		foreach (X509AlternativeName alternativeName2 in alternativeNames)
		{
			list.AddRange(alternativeName2.RawData);
		}
		return list.ToArray();
	}

	private void DecodeExtension()
	{
		int index = 0;
		m_DnsNames = new List<string>();
		if (48 != base.RawData[index++])
		{
			throw new InvalidOperationException("Invalid ASN.1 format.");
		}
		int num = ReadAsn1DerEncodedLength(base.RawData, ref index);
		if (num != base.RawData.Length - index)
		{
			throw new InvalidOperationException("Invalid ASN.1 format.");
		}
		while (index < base.RawData.Length)
		{
			if (base.RawData[index] == 130)
			{
				index++;
				int num2 = ReadAsn1DerEncodedLength(base.RawData, ref index);
				string item = Encoding.ASCII.GetString(base.RawData, index, num2);
				index += num2;
				m_DnsNames.Add(item);
			}
		}
		if (index != base.RawData.Length)
		{
			throw new InvalidOperationException("Invalid ASN.1 format.");
		}
		m_Decoded = true;
	}

	internal static void AppendAsn1DerEncodedLength(List<byte> asn, int length)
	{
		if (asn == null)
		{
			throw new ArgumentNullException("asn");
		}
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		if (length < 128)
		{
			asn.Add((byte)length);
		}
		else if (length < 256)
		{
			asn.Add(129);
			asn.Add((byte)length);
		}
		else if (length < 65536)
		{
			asn.Add(130);
			asn.Add((byte)(length >> 8));
			asn.Add((byte)(length & 0xFF));
		}
		else if (length < 16777216)
		{
			asn.Add(131);
			asn.Add((byte)(length >> 16));
			asn.Add((byte)((length >> 8) & 0xFF));
			asn.Add((byte)(length & 0xFF));
		}
		else
		{
			asn.Add(132);
			asn.Add((byte)(length >> 24));
			asn.Add((byte)((length >> 16) & 0xFF));
			asn.Add((byte)((length >> 8) & 0xFF));
			asn.Add((byte)(length & 0xFF));
		}
	}

	internal static int ReadAsn1DerEncodedLength(byte[] encoded, ref int index)
	{
		if (index >= encoded.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (encoded[index] >= 128 && ((encoded[index] == 129 && index > encoded.Length - 2) || (encoded[index] == 130 && index > encoded.Length - 3) || (encoded[index] == 131 && index > encoded.Length - 4) || (encoded[index] == 132 && index >= encoded.Length - 5) || encoded[index] >= 133))
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = 0;
		if (encoded[index] < 128)
		{
			num = encoded[index++];
		}
		else
		{
			int num2 = encoded[index] & 0x7F;
			if (num2 > 4)
			{
				throw new ArgumentOutOfRangeException("encoded");
			}
			for (int i = 1; i <= num2; i++)
			{
				num = (num << 8) | encoded[index + i];
			}
			index += num2 + 1;
		}
		return num;
	}
}
