using System;
using System.Reflection;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

internal class PeopleCoreResultsToolPart : CoreResultsToolPart
{
	protected CheckBox _ShowPeopleSortDropdown;

	public PeopleCoreResultsToolPart()
	{
	}

	public PeopleCoreResultsToolPart(bool actionLinks)
		: base(actionLinks)
	{
	}

	protected override void ApplyActionLinkChanges()
	{
		if (_SelectedWebpart is PeopleCoreResultsWebPart peopleCoreResultsWebPart)
		{
			peopleCoreResultsWebPart.ShowPeopleSortDropdown = _ShowPeopleSortDropdown.Checked;
			peopleCoreResultsWebPart.ShowWindowsSearch = _ShowWindowsSearch.Checked;
			if (!base.ISFast)
			{
				peopleCoreResultsWebPart.DisplayAlertMeLink = _ShowAlertMe.Checked;
			}
			peopleCoreResultsWebPart.DisplayRSSLink = _ShowRssLink.Checked;
			peopleCoreResultsWebPart.ShowLangPicker = _ShowLangPicker.Checked;
		}
	}

	protected override void AddActionLinksCheckBoxes()
	{
		if (_SelectedWebpart is PeopleCoreResultsWebPart peopleCoreResultsWebPart)
		{
			_ShowPeopleSortDropdown = SearchResultsBaseToolPart.CreateToolPaneCheckBox(peopleCoreResultsWebPart.ShowPeopleSortDropdown, WebPartPlatform.Current.GetLocResourceString(LocStringId.PeopleSearchResults_ShowSortDropdown), WebPartPlatform.Current.GetLocResourceString(LocStringId.PeopleSearchResults_ShowSortDropdown_ToolTip));
			actionsLinksOnlyControls.Add(AddToolPaneControl(string.Empty, _ShowPeopleSortDropdown, showDottedLine: false));
			_ShowWindowsSearch = SearchResultsBaseToolPart.CreateToolPaneCheckBox(peopleCoreResultsWebPart.ShowWindowsSearch, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDisplaySearchProvider), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDisplaySearchProvider_ToolTip));
			actionsLinksOnlyControls.Add(AddToolPaneControl(string.Empty, _ShowWindowsSearch, showDottedLine: false));
			if (!base.ISFast)
			{
				_ShowAlertMe = SearchResultsBaseToolPart.CreateToolPaneCheckBox(peopleCoreResultsWebPart.DisplayAlertMeLink, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDisplayAlertMe), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDisplayAlertMe_ToolTip));
				actionsLinksOnlyControls.Add(AddToolPaneControl(string.Empty, _ShowAlertMe, showDottedLine: false));
			}
			_ShowRssLink = SearchResultsBaseToolPart.CreateToolPaneCheckBox(peopleCoreResultsWebPart.DisplayRSSLink, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDisplayRSSLink), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDisplayRSSLink_ToolTip));
			actionsLinksOnlyControls.Add(AddToolPaneControl(string.Empty, _ShowRssLink, showDottedLine: false));
			_ShowLangPicker = SearchResultsBaseToolPart.CreateToolPaneCheckBox(peopleCoreResultsWebPart.ShowLangPicker, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ShowLangPicker), WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ShowLangPicker_ToolTip));
			actionsLinksOnlyControls.Add(AddToolPaneControl(string.Empty, _ShowLangPicker, showDottedLine: false));
		}
	}

	protected override void PopulateSortDropDownList()
	{
		PeopleCoreResultsWebPart peopleCoreResultsWebPart = _SelectedWebpart as PeopleCoreResultsWebPart;
		if (_DefaultSortDropDownList == null || peopleCoreResultsWebPart == null)
		{
			return;
		}
		_DefaultSortDropDownList.Items.Clear();
		Type typeFromHandle = typeof(PeopleResultsView);
		FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.Static | BindingFlags.Public);
		if (fields == null)
		{
			return;
		}
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!(fieldInfo != null))
			{
				continue;
			}
			Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(ResourcesAttribute));
			ResourcesAttribute val = (ResourcesAttribute)(object)((customAttribute is ResourcesAttribute) ? customAttribute : null);
			if (val == null)
			{
				continue;
			}
			string description = val.Description;
			if (!string.IsNullOrEmpty(description))
			{
				ListItem listItem = new ListItem(StringResourceManager.GetStringByStringId(description));
				_DefaultSortDropDownList.Items.Add(listItem);
				if (string.Compare(fieldInfo.Name, peopleCoreResultsWebPart.DefaultPeopleView.ToString(), StringComparison.Ordinal) == 0)
				{
					_DefaultSortDropDownList.SelectedValue = listItem.Text;
				}
			}
		}
	}

	protected override void ApplySortDropDownList()
	{
		PeopleCoreResultsWebPart peopleCoreResultsWebPart = _SelectedWebpart as PeopleCoreResultsWebPart;
		if (_DefaultSortDropDownList != null && peopleCoreResultsWebPart != null)
		{
			peopleCoreResultsWebPart.DefaultPeopleView = (PeopleResultsView)_DefaultSortDropDownList.SelectedIndex;
		}
	}
}
