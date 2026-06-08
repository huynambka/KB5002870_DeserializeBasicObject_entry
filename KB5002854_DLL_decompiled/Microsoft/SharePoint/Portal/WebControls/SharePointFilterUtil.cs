using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class SharePointFilterUtil
{
	private sealed class FieldComparer : IComparer<SPField>
	{
		public static readonly FieldComparer Instance = new FieldComparer();

		private FieldComparer()
		{
		}

		int IComparer<SPField>.Compare(SPField a, SPField b)
		{
			int num = string.Compare(a.Title, b.Title, StringComparison.Ordinal);
			if (num == 0)
			{
				num = string.Compare(a.AuthoringInfo, b.AuthoringInfo, StringComparison.Ordinal);
			}
			return num;
		}
	}

	private static readonly SPFieldType[] IgnoredFieldTypes = (SPFieldType[])(object)new SPFieldType[17]
	{
		default(SPFieldType),
		(SPFieldType)3,
		(SPFieldType)17,
		(SPFieldType)13,
		(SPFieldType)16,
		(SPFieldType)21,
		(SPFieldType)23,
		(SPFieldType)18,
		(SPFieldType)22,
		(SPFieldType)24,
		(SPFieldType)19,
		(SPFieldType)26,
		(SPFieldType)25,
		(SPFieldType)14,
		(SPFieldType)26,
		(SPFieldType)33,
		(SPFieldType)12
	};

	internal static void AddListItems(SPList list, SPView view, ListItemCollection items, bool matchCurrentContentType)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (list == null || (matchCurrentContentType && (SPContext.Current == null || SPContext.Current.ListItem == null)))
		{
			return;
		}
		SPContentType ctype = (matchCurrentContentType ? SPContext.Current.ListItem.ContentType : null);
		checked
		{
			List<SPField> list2;
			if (view == null)
			{
				list2 = new List<SPField>(((SPBaseCollection)list.Fields).Count);
				foreach (SPField item in (SPBaseCollection)list.Fields)
				{
					SPField val = item;
					if (!IgnoreField(val, ctype))
					{
						list2.Add(val);
					}
				}
			}
			else
			{
				list2 = new List<SPField>(((SPBaseCollection)view.ViewFields).Count);
				for (int i = 0; i < ((SPBaseCollection)view.ViewFields).Count; i++)
				{
					SPField val2 = new SPField(list.Fields, view.ViewFields[i]);
					if (!IgnoreField(val2, ctype))
					{
						list2.Add(val2);
					}
				}
			}
			list2.Sort(FieldComparer.Instance);
			items.Add(new ListItem());
			string text = null;
			bool flag = false;
			for (int j = 0; j < list2.Count; j++)
			{
				SPField val3 = list2[j];
				if (!string.Equals(text, val3.Title, StringComparison.Ordinal))
				{
					text = val3.Title;
					flag = j < list2.Count - 1 && string.Equals(list2[j + 1].Title, text, StringComparison.Ordinal);
				}
				string text2 = text;
				if (flag && !string.IsNullOrEmpty(val3.AuthoringInfo))
				{
					text2 = text2 + " " + val3.AuthoringInfo;
				}
				items.Add(new ListItem(text2, val3.Id.ToString("D")));
			}
		}
	}

	internal static bool IgnoreField(SPField field)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!field.Hidden && !string.IsNullOrEmpty(field.Title))
		{
			return Array.IndexOf(IgnoredFieldTypes, field.Type) != -1;
		}
		return true;
	}

	internal static bool IgnoreField(SPField field, SPContentType ctype)
	{
		if (!IgnoreField(field))
		{
			if (ctype != null)
			{
				return ctype.FieldLinks[field.Id] == null;
			}
			return false;
		}
		return true;
	}
}
