using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B3 RID: 13491
	internal sealed class CalltrackConfirmFields : ConfirmFields
	{
		// Token: 0x0601F816 RID: 129046 RVA: 0x00AF3040 File Offset: 0x00AF1240
		internal CalltrackConfirmFields(SPListItem item)
			: base(item)
		{
			this.InitData();
		}

		// Token: 0x0601F817 RID: 129047 RVA: 0x00AF305C File Offset: 0x00AF125C
		private void InitData()
		{
			object value = this.m_item.GetValue("ExpandedCallTo", false);
			if (value != null)
			{
				foreach (SPFieldLookupValue spfieldLookupValue in new SPFieldLookupValueCollection(value.ToString()))
				{
					if (!this.confirmedTo.Contains(spfieldLookupValue.LookupId))
					{
						this.confirmedTo.Add(spfieldLookupValue.LookupId);
					}
				}
			}
		}

		// Token: 0x0601F818 RID: 129048 RVA: 0x00AF30E8 File Offset: 0x00AF12E8
		internal string GetResolveCommand(int userId)
		{
			if (!this.confirmedTo.Contains(userId) || this.m_item["Resolved"] == null)
			{
				return string.Empty;
			}
			if ((bool)this.m_item["Resolved"])
			{
				return "Unresolve";
			}
			return "Resolve";
		}

		// Token: 0x0601F819 RID: 129049 RVA: 0x00AF3140 File Offset: 0x00AF1340
		protected override void UpdateMemberData(string[] expandedIds, SPFieldLookupValueCollection newUsers)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (string text in expandedIds)
			{
				int num = int.Parse(text, CultureInfo.InvariantCulture);
				if (!hashSet.Contains(num))
				{
					hashSet.Add(num);
				}
			}
			this.confirmedTo = hashSet;
			this.StoreField(newUsers);
		}

		// Token: 0x0601F81A RID: 129050 RVA: 0x00AF3198 File Offset: 0x00AF1398
		private void StoreField(SPFieldLookupValueCollection newUsers)
		{
			StringBuilder stringBuilder = new StringBuilder(";#");
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (int num in this.confirmedTo)
			{
				SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(num, string.Empty);
				spfieldLookupValueCollection.Add(spfieldLookupValue);
				stringBuilder.Append(num).Append(";#");
			}
			if (newUsers != null)
			{
				foreach (SPFieldLookupValue spfieldLookupValue2 in newUsers)
				{
					spfieldLookupValueCollection.Add(spfieldLookupValue2);
				}
			}
			this.m_item["ExpandedCallTo"] = spfieldLookupValueCollection;
			this.m_item["ConfirmedTo"] = stringBuilder.ToString();
		}

		// Token: 0x0601F81B RID: 129051 RVA: 0x00AF3288 File Offset: 0x00AF1488
		internal static Dictionary<string, string> ConvertV3ToV4(string confirmedTo)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (!confirmedTo.StartsWith(";#", StringComparison.Ordinal))
			{
				return dictionary;
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (string text in ConfirmFields.SplitWithDelimiter(confirmedTo))
			{
				try
				{
					int num = int.Parse(text, CultureInfo.InvariantCulture);
					if (num != -1)
					{
						spfieldLookupValueCollection.Add(new SPFieldLookupValue(num, "-"));
					}
				}
				catch (FormatException)
				{
				}
			}
			dictionary["ExpandedCallTo"] = spfieldLookupValueCollection.ToString();
			return dictionary;
		}

		// Token: 0x04019D01 RID: 105729
		private HashSet<int> confirmedTo = new HashSet<int>();
	}
}
