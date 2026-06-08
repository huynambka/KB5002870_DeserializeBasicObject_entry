using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034B4 RID: 13492
	internal sealed class CirculationConfirmFields : ConfirmFields
	{
		// Token: 0x0601F81C RID: 129052 RVA: 0x00AF3338 File Offset: 0x00AF1538
		internal CirculationConfirmFields(SPListItem item)
			: base(item)
		{
			this.InitData();
		}

		// Token: 0x0601F81D RID: 129053 RVA: 0x00AF3360 File Offset: 0x00AF1560
		private void InitData()
		{
			SortedList<int, SPFieldLookupValue> sortedList = new SortedList<int, SPFieldLookupValue>();
			object obj = this.m_item.GetValue("V4Confirmed", false);
			if (obj != null)
			{
				this.ConsumeConfirmed(ref sortedList, obj.ToString());
			}
			obj = this.m_item.GetValue("V4ConfirmedNote", false);
			if (obj != null)
			{
				string[] sortedNotes = this.GetSortedNotes(obj);
				if (CirculationConfirmFields.CheckIfIdsTrustable(sortedList, sortedNotes))
				{
					this.ConsumeConfirmedNote(sortedList, sortedNotes);
				}
				else
				{
					this.ConsumeConfirmedNoteWithFixUp(sortedList, sortedNotes);
				}
			}
			obj = this.m_item.GetValue("V4NotConfirmed", false);
			if (obj != null)
			{
				this.ConsumeNotConfirmed(obj.ToString());
			}
		}

		// Token: 0x0601F81E RID: 129054 RVA: 0x00AF33F0 File Offset: 0x00AF15F0
		private string[] GetSortedNotes(object confirmedNoteFieldValue)
		{
			string[] array = confirmedNoteFieldValue.ToString().Trim(new char[] { '\n' }).Split(new char[] { '\n' });
			SortedList<int, string> sortedList = new SortedList<int, string>();
			foreach (string text in array)
			{
				int num = text.IndexOf(";#", StringComparison.Ordinal);
				if (num != -1)
				{
					int num2 = int.Parse(text.Substring(0, num), CultureInfo.InvariantCulture);
					if (!sortedList.ContainsKey(num2))
					{
						sortedList.Add(num2, text);
					}
				}
			}
			return sortedList.Values.ToArray<string>();
		}

		// Token: 0x0601F81F RID: 129055 RVA: 0x00AF3494 File Offset: 0x00AF1694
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

		// Token: 0x0601F820 RID: 129056 RVA: 0x00AF34FC File Offset: 0x00AF16FC
		private void ConsumeNotConfirmed(string value)
		{
			foreach (SPFieldLookupValue spfieldLookupValue in new SPFieldLookupValueCollection(value))
			{
				if (!this.notConfirmedSet.Contains(spfieldLookupValue.LookupId))
				{
					this.notConfirmedSet.Add(spfieldLookupValue.LookupId);
				}
			}
		}

		// Token: 0x0601F821 RID: 129057 RVA: 0x00AF3570 File Offset: 0x00AF1770
		private void ConsumeConfirmed(ref SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string value)
		{
			foreach (SPFieldLookupValue spfieldLookupValue in new SPFieldLookupValueCollection(value))
			{
				if (!this.confirmedList.ContainsKey(spfieldLookupValue.LookupId))
				{
					this.confirmedList.Add(spfieldLookupValue.LookupId, string.Empty);
					sortedConfirmedUsers.Add(spfieldLookupValue.LookupId, spfieldLookupValue);
				}
			}
		}

		// Token: 0x0601F822 RID: 129058 RVA: 0x00AF35F4 File Offset: 0x00AF17F4
		private void ConsumeConfirmedNote(SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string[] notes)
		{
			for (int i = 0; i < notes.Length; i++)
			{
				SPFieldLookupValue spfieldLookupValue = sortedConfirmedUsers.Values[i];
				string text = notes[i];
				int num = text.LastIndexOf(";#", StringComparison.Ordinal);
				if (num != -1 && !string.IsNullOrEmpty(spfieldLookupValue.LookupValue))
				{
					text = sortedConfirmedUsers.Values[i].ToString() + text.Substring(num);
				}
				this.confirmedList[this.confirmedList.Keys[i]] = text;
			}
		}

		// Token: 0x0601F823 RID: 129059 RVA: 0x00AF367C File Offset: 0x00AF187C
		private void ConsumeConfirmedNoteWithFixUp(SortedList<int, SPFieldLookupValue> sortedConfirmedUsers, string[] notes)
		{
			foreach (SPFieldLookupValue spfieldLookupValue in sortedConfirmedUsers.Values)
			{
				for (int i = 0; i < notes.Length; i++)
				{
					int num = notes[i].LastIndexOf(";#", StringComparison.Ordinal);
					if (num != -1)
					{
						SPFieldLookupValue spfieldLookupValue2 = new SPFieldLookupValue(notes[i].Substring(0, num));
						if (spfieldLookupValue2.LookupValue == spfieldLookupValue.LookupValue)
						{
							this.confirmedList[spfieldLookupValue.LookupId] = notes[i];
							break;
						}
					}
				}
				if (this.confirmedList[spfieldLookupValue.LookupId] == null)
				{
					this.confirmedList.Remove(spfieldLookupValue.LookupId);
					this.notConfirmedSet.Add(spfieldLookupValue.LookupId);
				}
			}
		}

		// Token: 0x0601F824 RID: 129060 RVA: 0x00AF3760 File Offset: 0x00AF1960
		internal bool UserConfirmed(int userId)
		{
			return this.confirmedList.ContainsKey(userId);
		}

		// Token: 0x0601F825 RID: 129061 RVA: 0x00AF3770 File Offset: 0x00AF1970
		internal void Confirm(SPUser user)
		{
			if (this.notConfirmedSet.Contains(user.ID))
			{
				this.notConfirmedSet.Remove(user.ID);
			}
			if (!this.confirmedList.ContainsKey(user.ID))
			{
				this.confirmedList.Add(user.ID, string.Concat(new object[]
				{
					user.ID,
					";#",
					user.LoginName,
					";#",
					SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.Now)
				}));
			}
			this.StoreField(null);
		}

		// Token: 0x0601F826 RID: 129062 RVA: 0x00AF3810 File Offset: 0x00AF1A10
		internal void Disconfirm(SPUser user)
		{
			if (this.confirmedList.ContainsKey(user.ID))
			{
				this.confirmedList.Remove(user.ID);
			}
			if (!this.notConfirmedSet.Contains(user.ID))
			{
				this.notConfirmedSet.Add(user.ID);
			}
			this.StoreField(null);
		}

		// Token: 0x0601F827 RID: 129063 RVA: 0x00AF3870 File Offset: 0x00AF1A70
		internal string GetConfirmedDateStringISO8601(int userId)
		{
			if (this.confirmedList.ContainsKey(userId))
			{
				string text = this.confirmedList[userId];
				int num = text.LastIndexOf(";#", StringComparison.Ordinal);
				if (num != -1)
				{
					return text.Substring(num + 2);
				}
			}
			return string.Empty;
		}

		// Token: 0x0601F828 RID: 129064 RVA: 0x00AF38B8 File Offset: 0x00AF1AB8
		internal string GetConfirmCommand(int userId)
		{
			if (this.notConfirmedSet.Contains(userId))
			{
				return "Confirm";
			}
			if (this.confirmedList.ContainsKey(userId))
			{
				return "Disconfirm";
			}
			return string.Empty;
		}

		// Token: 0x0601F829 RID: 129065 RVA: 0x00AF3A7C File Offset: 0x00AF1C7C
		internal IEnumerable<int> ConfirmedIDs()
		{
			foreach (int id in this.confirmedList.Keys)
			{
				yield return id;
			}
			yield break;
		}

		// Token: 0x0601F82A RID: 129066 RVA: 0x00AF3C28 File Offset: 0x00AF1E28
		internal IEnumerable<int> NotConfirmedIDs()
		{
			foreach (int id in this.notConfirmedSet)
			{
				yield return id;
			}
			yield break;
		}

		// Token: 0x0601F82B RID: 129067 RVA: 0x00AF3C48 File Offset: 0x00AF1E48
		protected override void UpdateMemberData(string[] expandedIds, SPFieldLookupValueCollection newUsers)
		{
			SortedList<int, string> sortedList = new SortedList<int, string>();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (string text in expandedIds)
			{
				int num = int.Parse(text, CultureInfo.InvariantCulture);
				if (this.UserConfirmed(num))
				{
					sortedList.Add(num, this.confirmedList[num]);
				}
				else
				{
					hashSet.Add(num);
				}
			}
			this.confirmedList = sortedList;
			this.notConfirmedSet = hashSet;
			this.StoreField(newUsers);
		}

		// Token: 0x0601F82C RID: 129068 RVA: 0x00AF3CC4 File Offset: 0x00AF1EC4
		private void StoreField(SPFieldLookupValueCollection newUsers)
		{
			StringBuilder stringBuilder = new StringBuilder(";#");
			StringBuilder stringBuilder2 = new StringBuilder(";#");
			StringBuilder stringBuilder3 = new StringBuilder();
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (int num in this.ConfirmedIDs())
			{
				SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(num, string.Empty);
				spfieldLookupValueCollection.Add(spfieldLookupValue);
				stringBuilder3.Append(this.confirmedList[num]).Append("\n");
				stringBuilder.Append(num).Append("@" + this.GetConfirmedDateStringISO8601(num) + ";#");
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection2 = new SPFieldLookupValueCollection();
			foreach (int num2 in this.notConfirmedSet)
			{
				SPFieldLookupValue spfieldLookupValue2 = new SPFieldLookupValue(num2, string.Empty);
				spfieldLookupValueCollection2.Add(spfieldLookupValue2);
				stringBuilder2.Append(num2).Append(";#");
			}
			if (newUsers != null)
			{
				foreach (SPFieldLookupValue spfieldLookupValue3 in newUsers)
				{
					spfieldLookupValueCollection2.Add(spfieldLookupValue3);
				}
			}
			this.m_item["V4ConfirmedNote"] = stringBuilder3.ToString();
			this.m_item["V4Confirmed"] = spfieldLookupValueCollection;
			this.m_item["V4NotConfirmed"] = spfieldLookupValueCollection2;
			this.m_item["Confirmed"] = stringBuilder.ToString();
			this.m_item["NotConfirmed"] = stringBuilder2.ToString();
		}

		// Token: 0x0601F82D RID: 129069 RVA: 0x00AF3EA4 File Offset: 0x00AF20A4
		internal static Dictionary<string, string> ConvertV3ToV4(string confirmed, string notConfirmed)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			List<string> list = ConfirmFields.SplitWithDelimiter(notConfirmed);
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
			foreach (string text in list)
			{
				try
				{
					int num = int.Parse(text, CultureInfo.InvariantCulture);
					spfieldLookupValueCollection.Add(new SPFieldLookupValue(num, "-"));
				}
				catch (FormatException)
				{
				}
			}
			dictionary["V4NotConfirmed"] = spfieldLookupValueCollection.ToString();
			List<string> list2 = ConfirmFields.SplitWithDelimiter(confirmed);
			StringBuilder stringBuilder = new StringBuilder();
			SPFieldLookupValueCollection spfieldLookupValueCollection2 = new SPFieldLookupValueCollection();
			foreach (string text2 in list2)
			{
				try
				{
					int num2 = text2.IndexOf("@", StringComparison.Ordinal);
					if (num2 != -1)
					{
						int num3 = int.Parse(text2.Substring(0, num2), CultureInfo.InvariantCulture);
						spfieldLookupValueCollection2.Add(new SPFieldLookupValue(num3, "-"));
						stringBuilder.Append(num3).Append(";#");
						stringBuilder.Append("-").Append(";#");
						stringBuilder.Append(text2.Substring(num2 + 1)).Append("\n");
					}
				}
				catch (FormatException)
				{
				}
			}
			dictionary["V4ConfirmedNote"] = stringBuilder.ToString();
			dictionary["V4Confirmed"] = spfieldLookupValueCollection2.ToString();
			return dictionary;
		}

		// Token: 0x04019D02 RID: 105730
		private SortedList<int, string> confirmedList = new SortedList<int, string>();

		// Token: 0x04019D03 RID: 105731
		private HashSet<int> notConfirmedSet = new HashSet<int>();
	}
}
