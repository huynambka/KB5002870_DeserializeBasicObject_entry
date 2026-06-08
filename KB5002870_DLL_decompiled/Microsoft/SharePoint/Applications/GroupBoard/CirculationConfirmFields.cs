using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class CirculationConfirmFields : ConfirmFields
{
	private SortedList<int, string> confirmedList = new SortedList<int, string>();

	private HashSet<int> notConfirmedSet = new HashSet<int>();

	internal CirculationConfirmFields(SPListItem item)
		: base(item)
	{
		InitData();
	}

	private void InitData()
	{
		SortedList<int, SPFieldLookupValue> sortedConfirmedUsers = new SortedList<int, SPFieldLookupValue>();
		object value = m_item.GetValue("V4Confirmed", bThrowException: false);
		if (value != null)
		{
			ConsumeConfirmed(ref sortedConfirmedUsers, value.ToString());
		}
		value = m_item.GetValue("V4ConfirmedNote", bThrowException: false);
		if (value != null)
		{
			string[] sortedNotes = GetSortedNotes(value);
			if (CheckIfIdsTrustable(sortedConfirmedUsers, sortedNotes))
			{
				ConsumeConfirmedNote(sortedConfirmedUsers, sortedNotes);
			}
			else
			{
				ConsumeConfirmedNoteWithFixUp(sortedConfirmedUsers, sortedNotes);
			}
		}
		value = m_item.GetValue("V4NotConfirmed", bThrowException: false);
		if (value != null)
		{
			ConsumeNotConfirmed(value.ToString());
		}
	}

	private string[] GetSortedNotes(object confirmedNoteFieldValue)
	{
		string[] array = confirmedNoteFieldValue.ToString().Trim('\n').Split('\n');
		SortedList<int, string> sortedList = new SortedList<int, string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			int num = text.IndexOf(";#", StringComparison.Ordinal);
			if (num != -1)
			{
				int key = int.Parse(text.Substring(0, num), CultureInfo.InvariantCulture);
				if (!sortedList.ContainsKey(key))
				{
					sortedList.Add(key, text);
				}
			}
		}
		return sortedList.Values.ToArray();
	}

	private static bool CheckIfIdsTrustable(SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string[] notes)
	{
		if (notes.Length != sortedConfirmedUsers.Count)
		{
			return false;
		}
		for (int i = 0; i < notes.Length; i++)
		{
			int num = notes[i].IndexOf(";#", StringComparison.Ordinal);
			if (num == -1)
			{
				return false;
			}
			if (sortedConfirmedUsers.Values[i].LookupId != int.Parse(notes[i].Substring(0, num), CultureInfo.InvariantCulture))
			{
				return false;
			}
		}
		return true;
	}

	private void ConsumeNotConfirmed(string value)
	{
		foreach (SPFieldLookupValue item in new SPFieldLookupValueCollection(value))
		{
			if (!notConfirmedSet.Contains(item.LookupId))
			{
				notConfirmedSet.Add(item.LookupId);
			}
		}
	}

	private void ConsumeConfirmed(ref SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string value)
	{
		foreach (SPFieldLookupValue item in new SPFieldLookupValueCollection(value))
		{
			if (!confirmedList.ContainsKey(item.LookupId))
			{
				confirmedList.Add(item.LookupId, string.Empty);
				sortedConfirmedUsers.Add(item.LookupId, item);
			}
		}
	}

	private void ConsumeConfirmedNote(SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string[] notes)
	{
		for (int i = 0; i < notes.Length; i++)
		{
			SPFieldLookupValue sPFieldLookupValue = sortedConfirmedUsers.Values[i];
			string text = notes[i];
			int num = text.LastIndexOf(";#", StringComparison.Ordinal);
			if (num != -1 && !string.IsNullOrEmpty(sPFieldLookupValue.LookupValue))
			{
				text = sortedConfirmedUsers.Values[i].ToString() + text.Substring(num);
			}
			confirmedList[confirmedList.Keys[i]] = text;
		}
	}

	private void ConsumeConfirmedNoteWithFixUp(SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string[] notes)
	{
		foreach (SPFieldLookupValue value in sortedConfirmedUsers.Values)
		{
			for (int i = 0; i < notes.Length; i++)
			{
				int num = notes[i].LastIndexOf(";#", StringComparison.Ordinal);
				if (num != -1)
				{
					SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(notes[i].Substring(0, num));
					if (sPFieldLookupValue.LookupValue == value.LookupValue)
					{
						confirmedList[value.LookupId] = notes[i];
						break;
					}
				}
			}
			if (confirmedList[value.LookupId] == null)
			{
				confirmedList.Remove(value.LookupId);
				notConfirmedSet.Add(value.LookupId);
			}
		}
	}

	internal bool UserConfirmed(int userId)
	{
		return confirmedList.ContainsKey(userId);
	}

	internal void Confirm(SPUser user)
	{
		if (notConfirmedSet.Contains(user.ID))
		{
			notConfirmedSet.Remove(user.ID);
		}
		if (!confirmedList.ContainsKey(user.ID))
		{
			confirmedList.Add(user.ID, user.ID + ";#" + user.LoginName + ";#" + SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.Now));
		}
		StoreField(null);
	}

	internal void Disconfirm(SPUser user)
	{
		if (confirmedList.ContainsKey(user.ID))
		{
			confirmedList.Remove(user.ID);
		}
		if (!notConfirmedSet.Contains(user.ID))
		{
			notConfirmedSet.Add(user.ID);
		}
		StoreField(null);
	}

	internal string GetConfirmedDateStringISO8601(int userId)
	{
		if (confirmedList.ContainsKey(userId))
		{
			string text = confirmedList[userId];
			int num = text.LastIndexOf(";#", StringComparison.Ordinal);
			if (num != -1)
			{
				return text.Substring(num + 2);
			}
		}
		return string.Empty;
	}

	internal string GetConfirmCommand(int userId)
	{
		if (notConfirmedSet.Contains(userId))
		{
			return "Confirm";
		}
		if (confirmedList.ContainsKey(userId))
		{
			return "Disconfirm";
		}
		return string.Empty;
	}

	internal IEnumerable<int> ConfirmedIDs()
	{
		foreach (int key in confirmedList.Keys)
		{
			yield return key;
		}
	}

	internal IEnumerable<int> NotConfirmedIDs()
	{
		foreach (int item in notConfirmedSet)
		{
			yield return item;
		}
	}

	protected override void UpdateMemberData(string[] expandedIds, SPFieldLookupValueCollection newUsers)
	{
		SortedList<int, string> sortedList = new SortedList<int, string>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string s in expandedIds)
		{
			int num = int.Parse(s, CultureInfo.InvariantCulture);
			if (UserConfirmed(num))
			{
				sortedList.Add(num, confirmedList[num]);
			}
			else
			{
				hashSet.Add(num);
			}
		}
		confirmedList = sortedList;
		notConfirmedSet = hashSet;
		StoreField(newUsers);
	}

	private void StoreField(SPFieldLookupValueCollection newUsers)
	{
		StringBuilder stringBuilder = new StringBuilder(";#");
		StringBuilder stringBuilder2 = new StringBuilder(";#");
		StringBuilder stringBuilder3 = new StringBuilder();
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
		foreach (int item3 in ConfirmedIDs())
		{
			SPFieldLookupValue item = new SPFieldLookupValue(item3, string.Empty);
			sPFieldLookupValueCollection.Add(item);
			stringBuilder3.Append(confirmedList[item3]).Append("\n");
			stringBuilder.Append(item3).Append("@" + GetConfirmedDateStringISO8601(item3) + ";#");
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection();
		foreach (int item4 in notConfirmedSet)
		{
			SPFieldLookupValue item2 = new SPFieldLookupValue(item4, string.Empty);
			sPFieldLookupValueCollection2.Add(item2);
			stringBuilder2.Append(item4).Append(";#");
		}
		if (newUsers != null)
		{
			foreach (SPFieldLookupValue newUser in newUsers)
			{
				sPFieldLookupValueCollection2.Add(newUser);
			}
		}
		m_item["V4ConfirmedNote"] = stringBuilder3.ToString();
		m_item["V4Confirmed"] = sPFieldLookupValueCollection;
		m_item["V4NotConfirmed"] = sPFieldLookupValueCollection2;
		m_item["Confirmed"] = stringBuilder.ToString();
		m_item["NotConfirmed"] = stringBuilder2.ToString();
	}

	internal static Dictionary<string, string> ConvertV3ToV4(string confirmed, string notConfirmed)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = ConfirmFields.SplitWithDelimiter(notConfirmed);
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
		foreach (string item in list)
		{
			try
			{
				int lookupId = int.Parse(item, CultureInfo.InvariantCulture);
				sPFieldLookupValueCollection.Add(new SPFieldLookupValue(lookupId, "-"));
			}
			catch (FormatException)
			{
			}
		}
		dictionary["V4NotConfirmed"] = sPFieldLookupValueCollection.ToString();
		List<string> list2 = ConfirmFields.SplitWithDelimiter(confirmed);
		StringBuilder stringBuilder = new StringBuilder();
		SPFieldLookupValueCollection sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection();
		foreach (string item2 in list2)
		{
			try
			{
				int num = item2.IndexOf("@", StringComparison.Ordinal);
				if (num != -1)
				{
					int num2 = int.Parse(item2.Substring(0, num), CultureInfo.InvariantCulture);
					sPFieldLookupValueCollection2.Add(new SPFieldLookupValue(num2, "-"));
					stringBuilder.Append(num2).Append(";#");
					stringBuilder.Append("-").Append(";#");
					stringBuilder.Append(item2.Substring(num + 1)).Append("\n");
				}
			}
			catch (FormatException)
			{
			}
		}
		dictionary["V4ConfirmedNote"] = stringBuilder.ToString();
		dictionary["V4Confirmed"] = sPFieldLookupValueCollection2.ToString();
		return dictionary;
	}
}
