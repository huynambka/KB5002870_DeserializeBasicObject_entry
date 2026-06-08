using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SpListFilterValuesPickerUI : ListFilterValuesPickerUIBase<SpListFilterValuesPickerContext>
{
	protected override void PopulateListItems()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		base.SortItems = true;
		SPSite site;
		SPList listFromUrl = SpListFilterWebPart.GetListFromUrl(base.Configuration.ListUrl, out site);
		if (listFromUrl == null)
		{
			return;
		}
		SPSite val = site;
		try
		{
			Guid guid = base.Configuration.DescriptionFieldGuid;
			if (guid == Guid.Empty)
			{
				guid = base.Configuration.ValueFieldGuid;
			}
			SPView val2 = SpListFilterWebPart.GetSelectedView(listFromUrl, base.Configuration.ViewGuid);
			try
			{
				SPField val3 = listFromUrl.Fields[base.Configuration.ValueFieldGuid];
				SPField val4 = listFromUrl.Fields[guid];
				if (val2 == null)
				{
					val2 = listFromUrl.DefaultView;
				}
				SPQuery val5 = new SPQuery(val2);
				val5.ViewFields = "<FieldRef Name=\"" + val3.InternalName + "\"/><FieldRef Name=\"" + val4.InternalName + "\"/>";
				val5.Folder = KPIHelper.GetFolderFromURL(base.Configuration.ListUrl);
				val5.DatesInUtc = true;
				val5.RowLimit = 2000u;
				SPListItemCollection val6 = listFromUrl.GetItems(val5);
				foreach (SPListItem item in (SPBaseCollection)val6)
				{
					SPListItem val7 = item;
					string text = val3.GetFieldValueAsText(val7[base.Configuration.ValueFieldGuid]);
					string text2 = val4.GetFieldValueAsText(val7[guid]);
					if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
					{
						SPFieldUrl val8 = (SPFieldUrl)(object)((val3 is SPFieldUrl) ? val3 : null);
						if (val8 != null)
						{
							string[] array = PersonalSpaceGlobal.SplitUrlProperty(text);
							text = array[0];
							if (val3 == val4)
							{
								text2 = text;
							}
							else
							{
								string[] array2 = PersonalSpaceGlobal.SplitUrlProperty(text2);
								text2 = array2[0];
							}
						}
					}
					AddListItem(text, text2);
				}
			}
			catch (ArgumentException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)7131));
			}
			catch (NullReferenceException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)6004));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void PopulateUI()
	{
		if (base.Configuration.ShowEmptyValue)
		{
			AddListItem(null, StringResourceManager.GetString((LocStringId)2169));
		}
		PopulateListItems();
		List<FilterValuePair> list = GetSortedItems();
		string[] array = FilterValues.PairsToValues(PreSelectedItems);
		if (array != null)
		{
			Array.Sort(array);
		}
		int num = 0;
		foreach (FilterValuePair item in list)
		{
			CheckBox checkBox = null;
			if (base.Configuration.MultiValue)
			{
				checkBox = new CheckBox();
			}
			else
			{
				checkBox = new RadioButton();
				((RadioButton)checkBox).GroupName = ClientID + "_grp";
			}
			checkBox.Attributes.Add("onclick", "OnItemClick(this)");
			checkBox.Text = SPHttpUtility.HtmlEncode(item.Description);
			string value = (string.IsNullOrEmpty(item.Value) ? FilterValues.EmptyValue : SPHttpUtility.UrlKeyValueEncode(item.Value));
			checkBox.InputAttributes.Add("filterValue", value);
			checkBox.LabelAttributes.Add("style", "padding-left:4px");
			checkBox.ID = num.ToString(CultureInfo.InvariantCulture);
			num = checked(num + 1);
			checkBox.Checked = array != null && Array.BinarySearch(array, item.Value) >= 0;
			if (string.IsNullOrEmpty(item.Value))
			{
				checkBox.Checked = array != null && Array.BinarySearch(array, null) >= 0;
			}
			if (checkBox.Checked)
			{
				SPPageContentManager.RegisterStartupScript((Page)base.Page, GetType(), "Prepop" + num.ToString(CultureInfo.InvariantCulture), "clickedItems[clickedItems.length]=document.getElementById('" + checkBox.ClientID + "');");
			}
			AddCheckBox(checkBox);
		}
		if (list.Count == 0)
		{
			ShowWarningMessageAfterListItems();
		}
	}
}
