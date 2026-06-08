using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class CalltrackConfirmFields : ConfirmFields
{
	private HashSet<int> confirmedTo = new HashSet<int>();

	internal CalltrackConfirmFields(SPListItem item)
		: base(item)
	{
		InitData();
	}

	private void InitData()
	{
		object value = m_item.GetValue("ExpandedCallTo", bThrowException: false);
		if (value == null)
		{
			return;
		}
		foreach (SPFieldLookupValue item in new SPFieldLookupValueCollection(value.ToString()))
		{
			if (!confirmedTo.Contains(item.LookupId))
			{
				confirmedTo.Add(item.LookupId);
			}
		}
	}

	internal string GetResolveCommand(int userId)
	{
		if (!confirmedTo.Contains(userId) || m_item["Resolved"] == null)
		{
			return string.Empty;
		}
		if ((bool)m_item["Resolved"])
		{
			return "Unresolve";
		}
		return "Resolve";
	}

	protected override void UpdateMemberData(string[] expandedIds, SPFieldLookupValueCollection newUsers)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string s in expandedIds)
		{
			int item = int.Parse(s, CultureInfo.InvariantCulture);
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
			}
		}
		confirmedTo = hashSet;
		StoreField(newUsers);
	}

	private void StoreField(SPFieldLookupValueCollection newUsers)
	{
		StringBuilder stringBuilder = new StringBuilder(";#");
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
		foreach (int item2 in confirmedTo)
		{
			SPFieldLookupValue item = new SPFieldLookupValue(item2, string.Empty);
			sPFieldLookupValueCollection.Add(item);
			stringBuilder.Append(item2).Append(";#");
		}
		if (newUsers != null)
		{
			foreach (SPFieldLookupValue newUser in newUsers)
			{
				sPFieldLookupValueCollection.Add(newUser);
			}
		}
		m_item["ExpandedCallTo"] = sPFieldLookupValueCollection;
		m_item["ConfirmedTo"] = stringBuilder.ToString();
	}

	internal static Dictionary<string, string> ConvertV3ToV4(string confirmedTo)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!confirmedTo.StartsWith(";#", StringComparison.Ordinal))
		{
			return dictionary;
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
		foreach (string item in ConfirmFields.SplitWithDelimiter(confirmedTo))
		{
			try
			{
				int num = int.Parse(item, CultureInfo.InvariantCulture);
				if (num != -1)
				{
					sPFieldLookupValueCollection.Add(new SPFieldLookupValue(num, "-"));
				}
			}
			catch (FormatException)
			{
			}
		}
		dictionary["ExpandedCallTo"] = sPFieldLookupValueCollection.ToString();
		return dictionary;
	}
}
