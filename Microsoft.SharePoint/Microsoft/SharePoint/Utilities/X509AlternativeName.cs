using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002C48 RID: 11336
	internal sealed class X509AlternativeName : AsnEncodedData
	{
		// Token: 0x0601B4B2 RID: 111794 RVA: 0x0096152E File Offset: 0x0095F72E
		private X509AlternativeName(byte[] rawData)
			: base(rawData)
		{
		}

		// Token: 0x0601B4B3 RID: 111795 RVA: 0x00961538 File Offset: 0x0095F738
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
}
