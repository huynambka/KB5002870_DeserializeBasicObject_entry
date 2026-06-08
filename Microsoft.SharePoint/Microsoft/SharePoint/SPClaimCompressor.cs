using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B5A RID: 2906
	internal static class SPClaimCompressor
	{
		// Token: 0x06007C13 RID: 31763 RVA: 0x0038F4A0 File Offset: 0x0038D6A0
		internal static void CompressGroupSid(this IClaimsIdentity claimsIdentity)
		{
			ICollection<Claim> collection = claimsIdentity.Claims.FindAll((Claim claim) => claim.ClaimType.Equals(SPClaimTypes.GroupSid, StringComparison.Ordinal));
			if (collection.Count == 0)
			{
				return;
			}
			Dictionary<SPClaimCompressor.ClaimInformationKey, Dictionary<string, StringBuilder>> dictionary = new Dictionary<SPClaimCompressor.ClaimInformationKey, Dictionary<string, StringBuilder>>();
			foreach (Claim claim2 in collection)
			{
				if (claim2.Value != null)
				{
					int num = claim2.Value.LastIndexOf('-');
					if (num >= 0 && num != claim2.Value.Length)
					{
						string text = claim2.Value.Substring(0, num);
						string text2 = claim2.Value.Substring(num + 1);
						SPClaimCompressor.ClaimInformationKey claimInformationKey = new SPClaimCompressor.ClaimInformationKey(claim2.ValueType, claim2.Issuer, claim2.OriginalIssuer);
						if (!dictionary.ContainsKey(claimInformationKey))
						{
							dictionary[claimInformationKey] = new Dictionary<string, StringBuilder>();
						}
						Dictionary<string, StringBuilder> dictionary2 = dictionary[claimInformationKey];
						if (!dictionary2.ContainsKey(text))
						{
							dictionary2[text] = new StringBuilder(text);
						}
						dictionary2[text].Append(';');
						dictionary2[text].Append(text2);
						claimsIdentity.Claims.Remove(claim2);
					}
				}
			}
			foreach (KeyValuePair<SPClaimCompressor.ClaimInformationKey, Dictionary<string, StringBuilder>> keyValuePair in dictionary)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<string, StringBuilder> keyValuePair2 in keyValuePair.Value)
				{
					stringBuilder.Append(keyValuePair2.Value.ToString());
					stringBuilder.Append('|');
				}
				claimsIdentity.Claims.Add(new Claim("http://schemas.microsoft.com/sharepoint/2009/08/claims/SidCompressed", stringBuilder.ToString(), keyValuePair.Key.ValueType, keyValuePair.Key.Issuer, keyValuePair.Key.OriginalIssuer));
			}
		}

		// Token: 0x06007C14 RID: 31764 RVA: 0x0038F6F0 File Offset: 0x0038D8F0
		internal static void DecompressGroupSid(this IClaimsIdentity claimsIdentity)
		{
			ICollection<Claim> collection = claimsIdentity.Claims.FindAll((Claim claim) => claim.ClaimType.Equals("http://schemas.microsoft.com/sharepoint/2009/08/claims/SidCompressed", StringComparison.Ordinal));
			if (collection.Count == 0)
			{
				return;
			}
			char[] array = new char[] { '|' };
			char[] array2 = new char[] { ';' };
			foreach (Claim claim3 in collection)
			{
				string[] array3 = claim3.Value.Split(array, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array3.Length; i++)
				{
					string[] array4 = array3[i].Split(array2, StringSplitOptions.RemoveEmptyEntries);
					string text = array4[0] + '-';
					for (int j = 1; j < array4.Length; j++)
					{
						Claim claim2 = new Claim(SPClaimTypes.GroupSid, text + array4[j], claim3.ValueType, claim3.Issuer, claim3.OriginalIssuer);
						claimsIdentity.Claims.Add(claim2);
					}
				}
				claimsIdentity.Claims.Remove(claim3);
			}
		}

		// Token: 0x040045E8 RID: 17896
		internal const string CompressedGroupSidClaimType = "http://schemas.microsoft.com/sharepoint/2009/08/claims/SidCompressed";

		// Token: 0x040045E9 RID: 17897
		internal const char GroupSidRidSeperator = ';';

		// Token: 0x040045EA RID: 17898
		internal const char GroupSidDomainSeperator = '|';

		// Token: 0x02000B5B RID: 2907
		private class ClaimInformationKey
		{
			// Token: 0x1700241C RID: 9244
			// (get) Token: 0x06007C17 RID: 31767 RVA: 0x0038F82C File Offset: 0x0038DA2C
			// (set) Token: 0x06007C18 RID: 31768 RVA: 0x0038F834 File Offset: 0x0038DA34
			public string ValueType { get; set; }

			// Token: 0x1700241D RID: 9245
			// (get) Token: 0x06007C19 RID: 31769 RVA: 0x0038F83D File Offset: 0x0038DA3D
			// (set) Token: 0x06007C1A RID: 31770 RVA: 0x0038F845 File Offset: 0x0038DA45
			public string Issuer { get; set; }

			// Token: 0x1700241E RID: 9246
			// (get) Token: 0x06007C1B RID: 31771 RVA: 0x0038F84E File Offset: 0x0038DA4E
			// (set) Token: 0x06007C1C RID: 31772 RVA: 0x0038F856 File Offset: 0x0038DA56
			public string OriginalIssuer { get; set; }

			// Token: 0x06007C1D RID: 31773 RVA: 0x0038F85F File Offset: 0x0038DA5F
			public ClaimInformationKey(string claimValueType, string claimIssuer, string claimOriginalIssuer)
			{
				this.ValueType = claimValueType;
				this.Issuer = claimIssuer;
				this.OriginalIssuer = claimOriginalIssuer;
			}

			// Token: 0x06007C1E RID: 31774 RVA: 0x0038F87C File Offset: 0x0038DA7C
			public override bool Equals(object obj)
			{
				SPClaimCompressor.ClaimInformationKey claimInformationKey = obj as SPClaimCompressor.ClaimInformationKey;
				return claimInformationKey != null && (this.ValueType == claimInformationKey.ValueType && this.Issuer == claimInformationKey.Issuer) && this.OriginalIssuer == claimInformationKey.OriginalIssuer;
			}

			// Token: 0x06007C1F RID: 31775 RVA: 0x0038F8CE File Offset: 0x0038DACE
			public override int GetHashCode()
			{
				return (this.ValueType + this.Issuer + this.OriginalIssuer).GetHashCode();
			}
		}
	}
}
