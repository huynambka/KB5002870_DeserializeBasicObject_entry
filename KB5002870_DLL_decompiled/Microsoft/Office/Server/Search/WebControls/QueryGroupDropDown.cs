using System;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public class QueryGroupDropDown : DropDownList
{
	private ScriptApplicationManager appManager;

	private ScriptApplicationManager AppManager
	{
		get
		{
			if (appManager == null && Page != null)
			{
				appManager = ScriptApplicationManager.GetCurrent(Page);
			}
			return appManager;
		}
	}

	public QueryGroupDropDown()
	{
		ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_QueryGroup_Tooltip);
	}

	internal bool FillPageQueryGroups(string currentlySelectedQueryGroup)
	{
		return FillPageQueryGroups(currentlySelectedQueryGroup, string.Empty, null, isAddSelf: false);
	}

	internal bool FillPageQueryGroups(string currentlySelectedQueryGroup, string currentWebPartTitle, DataProviderScriptWebPart dataProvider, bool isAddSelf)
	{
		bool flag = false;
		Items.Clear();
		if (isAddSelf)
		{
			string arg = currentWebPartTitle;
			string text = Guid.Empty.ToString();
			if (dataProvider != null)
			{
				text = dataProvider.QueryGroupName;
				if (!string.IsNullOrEmpty(((Part)(object)dataProvider).Title))
				{
					arg = ((Part)(object)dataProvider).Title;
				}
			}
			string title = string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_QueryGroup_ThisWebPart), arg);
			title = GetDisplayName(title, text);
			ListItem listItem = new ListItem(title, text);
			if (text.Equals(currentlySelectedQueryGroup, StringComparison.OrdinalIgnoreCase))
			{
				listItem.Selected = true;
				flag = true;
			}
			ULS.SendTraceTag(927239u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryGroupDropDown: isAddSelf=true: Adding self provider {0} - {1}", "<PII displayName>", "<PII thisQGName>");
			Items.Add(listItem);
		}
		if (AppManager != null)
		{
			foreach (QueryGroup value in appManager.QueryGroups.Values)
			{
				DataProviderScriptWebPart dataProvider2 = value.DataProvider;
				ULS.SendTraceTag(927240u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "QueryGroupDropDown: loop appManager.QueryGroups.Values: Adding missing provider   [{0}] HasProvider={1}", "<PII qp.Name>", dataProvider2 == null);
				if (dataProvider2 == null)
				{
					continue;
				}
				string text2 = ((Part)(object)dataProvider2).Title;
				if (string.IsNullOrEmpty(text2))
				{
					foreach (DisplayScriptWebPart display in value.Displays)
					{
						if (display is ResultScriptWebPart { UseSharedDataProvider: false } resultScriptWebPart)
						{
							text2 = SPHttpUtility.HtmlDecode(((WebPart)resultScriptWebPart).EffectiveTitle);
							break;
						}
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					ListItem listItem2 = new ListItem(GetDisplayName(text2, value.Name), value.Name);
					if (string.Equals(value.Name, currentlySelectedQueryGroup, StringComparison.OrdinalIgnoreCase))
					{
						listItem2.Selected = true;
						flag = true;
					}
					if (dataProvider == null || !value.Name.Equals(dataProvider.QueryGroupName, StringComparison.OrdinalIgnoreCase))
					{
						Items.Add(listItem2);
					}
				}
			}
		}
		if (!flag)
		{
			string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_QueryGroup_NoTarget);
			ListItem listItem3 = new ListItem(locResourceString, string.Empty);
			ULS.SendTraceTag(927241u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryGroupDropDown: !foundCurrentQueryGroup: Adding missing provider {0}", currentlySelectedQueryGroup);
			Items.Add(listItem3);
			listItem3.Selected = true;
		}
		return flag;
	}

	internal static string GetDisplayName(string title, string queryGroupName)
	{
		string text = title;
		if (queryGroupName.Equals(QueryGroup.DefaultName, StringComparison.OrdinalIgnoreCase))
		{
			text = text + " - " + WebPartPlatform.Current.GetLocResourceString(LocStringId.ResultScriptToolPart_DefaultQueryGroupName);
		}
		return text;
	}
}
