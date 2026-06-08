using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint;

internal static class SPClaimCompressor
{
	private class ClaimInformationKey
	{
		public string ValueType { get; set; }

		public string Issuer { get; set; }

		public string OriginalIssuer { get; set; }

		public ClaimInformationKey(string claimValueType, string claimIssuer, string claimOriginalIssuer)
		{
			ValueType = claimValueType;
			Issuer = claimIssuer;
			OriginalIssuer = claimOriginalIssuer;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is ClaimInformationKey claimInformationKey))
			{
				return false;
			}
			if (ValueType == claimInformationKey.ValueType && Issuer == claimInformationKey.Issuer)
			{
				return OriginalIssuer == claimInformationKey.OriginalIssuer;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (ValueType + Issuer + OriginalIssuer).GetHashCode();
		}
	}

	internal const string CompressedGroupSidClaimType = "http://schemas.microsoft.com/sharepoint/2009/08/claims/SidCompressed";

	internal const char GroupSidRidSeperator = ';';

	internal const char GroupSidDomainSeperator = '|';

	internal static void CompressGroupSid(this IClaimsIdentity claimsIdentity)
	{
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		ICollection<Claim> collection = claimsIdentity.Claims.FindAll((Predicate<Claim>)((Claim claim) => claim.ClaimType.Equals(SPClaimTypes.GroupSid, StringComparison.Ordinal)));
		if (collection.Count == 0)
		{
			return;
		}
		Dictionary<ClaimInformationKey, Dictionary<string, StringBuilder>> dictionary = new Dictionary<ClaimInformationKey, Dictionary<string, StringBuilder>>();
		foreach (Claim item in collection)
		{
			if (item.Value == null)
			{
				continue;
			}
			int num = item.Value.LastIndexOf('-');
			if (num >= 0 && num != item.Value.Length)
			{
				string text = item.Value.Substring(0, num);
				string value = item.Value.Substring(num + 1);
				ClaimInformationKey key = new ClaimInformationKey(item.ValueType, item.Issuer, item.OriginalIssuer);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new Dictionary<string, StringBuilder>();
				}
				Dictionary<string, StringBuilder> dictionary2 = dictionary[key];
				if (!dictionary2.ContainsKey(text))
				{
					dictionary2[text] = new StringBuilder(text);
				}
				dictionary2[text].Append(';');
				dictionary2[text].Append(value);
				claimsIdentity.Claims.Remove(item);
			}
		}
		foreach (KeyValuePair<ClaimInformationKey, Dictionary<string, StringBuilder>> item2 in dictionary)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, StringBuilder> item3 in item2.Value)
			{
				stringBuilder.Append(item3.Value.ToString());
				stringBuilder.Append('|');
			}
			claimsIdentity.Claims.Add(new Claim("http://schemas.microsoft.com/sharepoint/2009/08/claims/SidCompressed", stringBuilder.ToString(), item2.Key.ValueType, item2.Key.Issuer, item2.Key.OriginalIssuer));
		}
	}

	internal static void DecompressGroupSid(this IClaimsIdentity claimsIdentity)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		ICollection<Claim> collection = claimsIdentity.Claims.FindAll((Predicate<Claim>)((Claim claim) => claim.ClaimType.Equals("http://schemas.microsoft.com/sharepoint/2009/08/claims/SidCompressed", StringComparison.Ordinal)));
		if (collection.Count == 0)
		{
			return;
		}
		char[] separator = new char[1] { '|' };
		char[] separator2 = new char[1] { ';' };
		foreach (Claim item in collection)
		{
			string[] array = item.Value.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			for (int num = 0; num < array.Length; num++)
			{
				string[] array2 = array[num].Split(separator2, StringSplitOptions.RemoveEmptyEntries);
				string text = array2[0] + '-';
				for (int num2 = 1; num2 < array2.Length; num2++)
				{
					Claim val = new Claim(SPClaimTypes.GroupSid, text + array2[num2], item.ValueType, item.Issuer, item.OriginalIssuer);
					claimsIdentity.Claims.Add(val);
				}
			}
			claimsIdentity.Claims.Remove(item);
		}
	}
}
