using System;
using System.Globalization;
using System.IO;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.SpAclParser;

internal class DecodeSpAcl
{
	private const string HEADER_PREFIX = "SAH";

	private const string DENY_ACCESS = "Deny";

	private const string ALLOW_ACCESS = "Grant";

	private const string WINDOWS_CLAIM_PREFIX = "i:0).w|";

	private const string HEXADECIMAL_PREFIX = "0x";

	private const string LENGTH_ERROR = "String length exceeds length of input array";

	private const string INVALID_HEX_ERROR = "Invalid hex representation of binary blob";

	private const string UNKNOWN_ACE_TYPE = "Can't decode input SP ACL, unknown ACE type";

	private const int MinimumSupportedSpAclHeaderVersion = 1;

	private const int MaximumSupportedSpAclHeaderVersion = 2;

	private static readonly byte[] SpAclHeaderPrefix = CreatePrefix("SAH");

	private DecodeSpAcl()
	{
	}

	private static byte[] CreatePrefix(string prefix)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(prefix);
		int num = 4 + bytes.Length;
		num += (4 - num % 4) % 4;
		byte[] array = new byte[num];
		Array.Copy(BitConverter.GetBytes(prefix.Length), array, 4);
		Array.Copy(bytes, 0, array, 4, bytes.Length);
		return array;
	}

	private static string ExtractString(byte[] spAclBytes, ref int offset)
	{
		int num = BitConverter.ToInt32(spAclBytes, offset);
		offset += 4;
		if (num > spAclBytes.Length)
		{
			throw new FormatException("String length exceeds length of input array");
		}
		string result = Encoding.Unicode.GetString(spAclBytes, offset, num * 2);
		offset += num * 2;
		return result;
	}

	private static int HandleAclHeader(byte[] aclBlob)
	{
		int num = 0;
		bool flag = aclBlob != null && aclBlob.Length >= SpAclHeaderPrefix.Length;
		if (flag)
		{
			for (int i = 0; i < SpAclHeaderPrefix.Length; i++)
			{
				if (aclBlob[i] != SpAclHeaderPrefix[i])
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			num = SpAclHeaderPrefix.Length;
			int num2 = BitConverter.ToInt32(aclBlob, num);
			num += 4;
			if (num2 < 1 || num2 > 2)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "SpAcl Blob Header is an unsupported version: [{0}]  MinimumSupportedVersion: [{1}]", new object[2] { num2, 1 });
				throw new ArgumentException(message);
			}
			bool flag2 = BitConverter.ToBoolean(aclBlob, num);
			num += 4;
			bool flag3 = BitConverter.ToBoolean(aclBlob, num);
			num += 4;
			uint num3 = BitConverter.ToUInt32(aclBlob, num);
			num += 4;
			uint num4 = 2u;
			if (num2 > 1)
			{
				num4 = BitConverter.ToUInt32(aclBlob, num);
				num += 4;
			}
			ULS.SendTraceTag(7975881u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "ACL header version={0}, allowShareByEmailAccess={1}, allowShareByLinkAccess={2}, principalCount={3}, shareByEmailEnabled={4}", num2, flag2, flag3, num3, num4));
		}
		return num;
	}

	private static void AddParsedAcl(StringBuilder aclValues, string sdStringFormat)
	{
		if (string.IsNullOrEmpty(sdStringFormat))
		{
			return;
		}
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(sdStringFormat);
		if (securityIdentifier != null)
		{
			IdentityReference identityReference = securityIdentifier.Translate(typeof(NTAccount));
			if (identityReference != null)
			{
				aclValues.Append(string.Format(CultureInfo.InvariantCulture, "String format: {0}, NTAccount: {1}; ", new object[2]
				{
					sdStringFormat,
					((NTAccount)identityReference).Value
				}));
			}
		}
	}

	internal static byte[] ConvertToBinary(string input)
	{
		using MemoryStream memoryStream = new MemoryStream();
		int num = input.IndexOf("0x", StringComparison.Ordinal);
		using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
		{
			num = ((num >= 0) ? (num + "0x".Length) : 0);
			int num2 = input.Length - num;
			bool flag = true;
			if (num2 > 1 && num2 % 2 == 0)
			{
				try
				{
					for (; num + 1 < input.Length; num += 2)
					{
						binaryWriter.Write((byte)Convert.ToInt16(input.Substring(num, 2), 16));
					}
				}
				catch (IOException)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				throw new FormatException("Invalid hex representation of binary blob");
			}
		}
		return memoryStream.ToArray();
	}

	internal static string GetTransformedSpAcl(byte[] spAclBytes)
	{
		int offset = HandleAclHeader(spAclBytes);
		StringBuilder stringBuilder = new StringBuilder();
		while (offset + 2 < spAclBytes.Length)
		{
			byte b = spAclBytes[offset++];
			byte b2 = spAclBytes[offset++];
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Access [{0} ({1}); ", new object[2]
			{
				(b == 1) ? "Deny" : "Grant",
				b
			}));
			switch (b2)
			{
			case 0:
				stringBuilder.Append("Account Type: NT; ");
				AddParsedAcl(stringBuilder, ExtractString(spAclBytes, ref offset));
				break;
			case 1:
			{
				string text = ExtractString(spAclBytes, ref offset);
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Account Type: Claim; value: {0}; ", new object[1] { text }));
				if ((text[0] == 'i' || text[0] == 'c') && text[1] == ':')
				{
					if (text.StartsWith("i:0).w|", StringComparison.OrdinalIgnoreCase))
					{
						AddParsedAcl(stringBuilder, text.Replace("i:0).w|", ""));
					}
					break;
				}
				string text2 = ExtractString(spAclBytes, ref offset);
				string text3 = ExtractString(spAclBytes, ref offset);
				string text4 = ExtractString(spAclBytes, ref offset);
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "claimType: {0}, claimValueType: {1}, claimOriginalIssuer: {2}; ", new object[3] { text2, text3, text4 }));
				break;
			}
			default:
				throw new FormatException("Can't decode input SP ACL, unknown ACE type");
			}
			stringBuilder.Append("]; ");
		}
		return stringBuilder.ToString();
	}
}
