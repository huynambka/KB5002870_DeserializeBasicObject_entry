using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal abstract class ConfirmFields
{
	protected SPListItem m_item;

	internal ConfirmFields(SPListItem item)
	{
		m_item = item;
	}

	protected static List<SPFieldLookupValue> ParseValue(string data)
	{
		List<SPFieldLookupValue> list = new List<SPFieldLookupValue>();
		HashSet<string> hashSet = new HashSet<string>();
		List<string> list2 = SPUtility.ParseMultiColumnValue(data);
		for (int i = 0; i < list2.Count; i += 2)
		{
			string s = list2[i];
			string lookupValue = ((i < list2.Count - 1) ? list2[i + 1] : string.Empty);
			int num = 0;
			try
			{
				num = int.Parse(s, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				continue;
			}
			SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(num, lookupValue);
			if (!hashSet.Contains(sPFieldLookupValue.LookupValue))
			{
				list.Add(sPFieldLookupValue);
				hashSet.Add(sPFieldLookupValue.LookupValue);
			}
		}
		return list;
	}

	internal void ComputeFields(string value)
	{
		List<string> list = new List<string>();
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
		foreach (SPFieldLookupValue item in ParseValue(value))
		{
			if (item.LookupId == -1)
			{
				sPFieldLookupValueCollection.Add(item);
			}
			else
			{
				list.Add(item.LookupId.ToString(CultureInfo.InvariantCulture));
			}
		}
		string[] expandedIds = GroupBoardUtility.ExpandGroupId(list.ToArray());
		UpdateMemberData(expandedIds, sPFieldLookupValueCollection);
	}

	protected abstract void UpdateMemberData(string[] expandedIds, SPFieldLookupValueCollection newUsers);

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
}
