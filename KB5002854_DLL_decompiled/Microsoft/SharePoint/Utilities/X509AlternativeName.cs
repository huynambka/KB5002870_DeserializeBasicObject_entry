using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal sealed class X509AlternativeName : AsnEncodedData
{
	private X509AlternativeName(byte[] rawData)
		: base(rawData)
	{
	}

	public static X509AlternativeName CreateDnsName(string dnsName)
	{
		List<byte> list = new List<byte>();
		list.Add(130);
		byte[] bytes = Encoding.ASCII.GetBytes(dnsName);
		X509SubjectAlternativeNameExtension.AppendAsn1DerEncodedLength(list, bytes.Length);
		list.AddRange(bytes);
		return new X509AlternativeName(list.ToArray());
	}
}
