using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002C47 RID: 11335
	internal sealed class X509SubjectAlternativeNameExtension : X509Extension
	{
		// Token: 0x0601B4AA RID: 111786 RVA: 0x0096116E File Offset: 0x0095F36E
		public X509SubjectAlternativeNameExtension(X509Extension extension)
			: base(extension, extension != null && extension.Critical)
		{
		}

		// Token: 0x0601B4AB RID: 111787 RVA: 0x00961183 File Offset: 0x0095F383
		public X509SubjectAlternativeNameExtension(IEnumerable<X509AlternativeName> alternativeNames)
			: base(new Oid("2.5.29.17", "Subject Alternative Name"), X509SubjectAlternativeNameExtension.EncodeExtension(alternativeNames), false)
		{
		}

		// Token: 0x17008A8B RID: 35467
		// (get) Token: 0x0601B4AC RID: 111788 RVA: 0x009611A1 File Offset: 0x0095F3A1
		public IEnumerable<string> DnsNames
		{
			get
			{
				if (!this.m_Decoded)
				{
					this.DecodeExtension();
				}
				return this.m_DnsNames;
			}
		}

		// Token: 0x0601B4AD RID: 111789 RVA: 0x009611B7 File Offset: 0x0095F3B7
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_Decoded = false;
		}

		// Token: 0x0601B4AE RID: 111790 RVA: 0x009611C8 File Offset: 0x0095F3C8
		private static byte[] EncodeExtension(IEnumerable<X509AlternativeName> alternativeNames)
		{
			int num = 0;
			foreach (X509AlternativeName x509AlternativeName in alternativeNames)
			{
				num += x509AlternativeName.RawData.Length;
			}
			List<byte> list = new List<byte>(num + 8);
			list.Add(48);
			X509SubjectAlternativeNameExtension.AppendAsn1DerEncodedLength(list, num);
			foreach (X509AlternativeName x509AlternativeName2 in alternativeNames)
			{
				list.AddRange(x509AlternativeName2.RawData);
			}
			return list.ToArray();
		}

		// Token: 0x0601B4AF RID: 111791 RVA: 0x0096127C File Offset: 0x0095F47C
		private void DecodeExtension()
		{
			int i = 0;
			this.m_DnsNames = new List<string>();
			if (48 != base.RawData[i++])
			{
				throw new InvalidOperationException("Invalid ASN.1 format.");
			}
			int num = X509SubjectAlternativeNameExtension.ReadAsn1DerEncodedLength(base.RawData, ref i);
			if (num != base.RawData.Length - i)
			{
				throw new InvalidOperationException("Invalid ASN.1 format.");
			}
			while (i < base.RawData.Length)
			{
				if (base.RawData[i] == 130)
				{
					i++;
					int num2 = X509SubjectAlternativeNameExtension.ReadAsn1DerEncodedLength(base.RawData, ref i);
					string @string = Encoding.ASCII.GetString(base.RawData, i, num2);
					i += num2;
					this.m_DnsNames.Add(@string);
				}
			}
			if (i != base.RawData.Length)
			{
				throw new InvalidOperationException("Invalid ASN.1 format.");
			}
			this.m_Decoded = true;
		}

		// Token: 0x0601B4B0 RID: 111792 RVA: 0x00961344 File Offset: 0x0095F544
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
				return;
			}
			if (length < 256)
			{
				asn.Add(129);
				asn.Add((byte)length);
				return;
			}
			if (length < 65536)
			{
				asn.Add(130);
				asn.Add((byte)(length >> 8));
				asn.Add((byte)(length & 255));
				return;
			}
			if (length < 16777216)
			{
				asn.Add(131);
				asn.Add((byte)(length >> 16));
				asn.Add((byte)((length >> 8) & 255));
				asn.Add((byte)(length & 255));
				return;
			}
			asn.Add(132);
			asn.Add((byte)(length >> 24));
			asn.Add((byte)((length >> 16) & 255));
			asn.Add((byte)((length >> 8) & 255));
			asn.Add((byte)(length & 255));
		}

		// Token: 0x0601B4B1 RID: 111793 RVA: 0x0096144C File Offset: 0x0095F64C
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
				num = (int)encoded[index++];
			}
			else
			{
				int num2 = (int)(encoded[index] & 127);
				if (num2 > 4)
				{
					throw new ArgumentOutOfRangeException("encoded");
				}
				for (int i = 1; i <= num2; i++)
				{
					num = (num << 8) | (int)encoded[index + i];
				}
				index += num2 + 1;
			}
			return num;
		}

		// Token: 0x04011FA8 RID: 73640
		internal const string OidValue = "2.5.29.17";

		// Token: 0x04011FA9 RID: 73641
		internal const string OidFriendlyName = "Subject Alternative Name";

		// Token: 0x04011FAA RID: 73642
		private bool m_Decoded;

		// Token: 0x04011FAB RID: 73643
		private List<string> m_DnsNames;
	}
}
