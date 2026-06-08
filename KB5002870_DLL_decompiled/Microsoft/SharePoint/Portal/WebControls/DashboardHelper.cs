using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class DashboardHelper
{
	internal static void PopulateFieldDropDown(DropDownList dd, Guid selectedValue, SPList list)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		dd.Items.Clear();
		if (list == null)
		{
			return;
		}
		string text = selectedValue.ToString("D");
		dd.Items.Add(new ListItem(string.Empty, Guid.Empty.ToString("D")));
		SortedDictionary<string, ListItem> sortedDictionary = new SortedDictionary<string, ListItem>(StringComparer.CurrentCulture);
		foreach (SPField item in (SPBaseCollection)list.Fields)
		{
			SPField val = item;
			if (!SharePointFilterUtil.IgnoreField(val) && val.Filterable && !sortedDictionary.ContainsKey(val.Title))
			{
				sortedDictionary.Add(val.Title, new ListItem(val.Title, val.Id.ToString("D")));
			}
		}
		foreach (ListItem value in sortedDictionary.Values)
		{
			dd.Items.Add(value);
		}
		if (!string.IsNullOrEmpty(text) && dd.Items.FindByValue(text) != null)
		{
			dd.SelectedValue = text;
		}
	}

	internal static string FindDataConnectionLibrary()
	{
		SPList val = FindList("0x010100629D00608F814dd6AC8A86903AEE72AA");
		if (val != null)
		{
			return val.DefaultViewUrl;
		}
		return null;
	}

	internal static string FindReportsLibraryUrl()
	{
		SPList val = FindList("0x01010058DDEB47312E4967BFC1576B96E8C3D4");
		if (val != null)
		{
			return val.DefaultViewUrl;
		}
		return null;
	}

	private static SPList FindList(string contentType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = default(SPContentTypeId);
		((SPContentTypeId)(ref contentTypeId))._002Ector(contentType);
		return FindList(contentTypeId);
	}

	private static SPList FindList(SPContentTypeId contentTypeId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		foreach (SPList item in (SPBaseCollection)SPContext.Current.Web.Lists)
		{
			SPList val2 = item;
			foreach (SPContentType item2 in (SPBaseCollection)val2.ContentTypes)
			{
				SPContentType val3 = item2;
				SPContentTypeId id = val3.Id;
				if (((SPContentTypeId)(ref id)).IsChildOf(contentTypeId))
				{
					val = val2;
					break;
				}
			}
			if (val != null)
			{
				break;
			}
		}
		return val;
	}
}
