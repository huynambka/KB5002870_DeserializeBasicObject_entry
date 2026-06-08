using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B2 RID: 13490
	internal abstract class ConfirmFields
	{
		// Token: 0x0601F811 RID: 129041 RVA: 0x00AF2EA0 File Offset: 0x00AF10A0
		internal ConfirmFields(SPListItem item)
		{
			this.m_item = item;
		}

		// Token: 0x0601F812 RID: 129042 RVA: 0x00AF2EB0 File Offset: 0x00AF10B0
		protected static List<SPFieldLookupValue> ParseValue(string data)
		{
			List<SPFieldLookupValue> list = new List<SPFieldLookupValue>();
			HashSet<string> hashSet = new HashSet<string>();
			List<string> list2 = SPUtility.ParseMultiColumnValue(data);
			int i = 0;
			while (i < list2.Count)
			{
				string text = list2[i];
				string text2 = ((i < list2.Count - 1) ? list2[i + 1] : string.Empty);
				int num = 0;
				try
				{
					num = int.Parse(text, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					goto IL_0083;
				}
				goto IL_0053;
				IL_0083:
				i += 2;
				continue;
				IL_0053:
				SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(num, text2);
				if (!hashSet.Contains(spfieldLookupValue.LookupValue))
				{
					list.Add(spfieldLookupValue);
					hashSet.Add(spfieldLookupValue.LookupValue);
					goto IL_0083;
				}
				goto IL_0083;
			}
			return list;
		}

		// Token: 0x0601F813 RID: 129043 RVA: 0x00AF2F60 File Offset: 0x00AF1160
		internal void ComputeFields(string value)
		{
			List<string> list = new List<string>();
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (SPFieldLookupValue spfieldLookupValue in ConfirmFields.ParseValue(value))
			{
				if (spfieldLookupValue.LookupId == -1)
				{
					spfieldLookupValueCollection.Add(spfieldLookupValue);
				}
				else
				{
					list.Add(spfieldLookupValue.LookupId.ToString(CultureInfo.InvariantCulture));
				}
			}
			string[] array = GroupBoardUtility.ExpandGroupId(list.ToArray());
			this.UpdateMemberData(array, spfieldLookupValueCollection);
		}

		// Token: 0x0601F814 RID: 129044
		protected abstract void UpdateMemberData(string[] expandedIds, SPFieldLookupValueCollection newUsers);

		// Token: 0x0601F815 RID: 129045 RVA: 0x00AF2FFC File Offset: 0x00AF11FC
		protected static List<string> SplitWithDelimiter(string val)
		{
			List<string> list = new List<string>();
			int num = 0;
			int num2 = 0;
			while ((num2 = val.IndexOf(";#", num2 + 1, StringComparison.Ordinal)) != -1)
			{
				list.Add(val.Substring(num + 2, num2 - num - 2));
				num = num2;
			}
			return list;
		}

		// Token: 0x04019D00 RID: 105728
		protected SPListItem m_item;
	}
}
