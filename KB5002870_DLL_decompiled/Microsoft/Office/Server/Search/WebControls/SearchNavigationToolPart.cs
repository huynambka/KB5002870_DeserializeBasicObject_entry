using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public class SearchNavigationToolPart : ScriptToolPart
{
	private SearchNavigationWebPart _NavigationWebPart;

	private HtmlGenericControl controlSection;

	private QueryGroupDropDown _QueryGroupDropDown;

	private TextBox _MaxLinksBeforeOverflow;

	public override string ToolPartQualifier => "NavigationToolPart";

	public SearchNavigationToolPart()
	{
		((Part)(object)this).Title = WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_Heading);
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		((Control)(object)this).EnsureChildControls();
		PopulateData();
		((ToolPart)this).RenderToolPart(output);
	}

	public override void ApplyChanges()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).EnsureChildControls();
		base.ApplyChanges();
		if (!string.IsNullOrEmpty(_QueryGroupDropDown.SelectedValue))
		{
			_NavigationWebPart.QueryGroupName = _QueryGroupDropDown.SelectedValue;
		}
		if (int.TryParse(_MaxLinksBeforeOverflow.Text, out var result) && result > 0)
		{
			_NavigationWebPart.MaxLinksBeforeOverflow = result;
			return;
		}
		throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_MaxLinksBeforeOverflow_NonPositiveIntegerError));
	}

	protected override void CreateChildControls()
	{
		_NavigationWebPart = (SearchNavigationWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
		string searchSettingsLinkHtml = ScriptToolPart.GetSearchSettingsLinkHtml(WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_Hyperlink_SearchSettings), WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_Tooltip_Hyperlink_SearchSettings));
		string text = string.Format(SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_Prompt_Prefix_SearchSettings)), searchSettingsLinkHtml);
		((Control)(object)this).Controls.Add(ScriptToolPart.AddToolPaneLabel(text, textAlreadyEncoded: true, appendLineBreak: true));
		if (controlSection == null)
		{
			controlSection = CmsDataFormWebPart.CreateToolPartToggleSwitch((Control)(object)this, WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_ExpandCategory_Control), WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_CollapseCategory_Control), WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_Category_Control), "searchNavigationSettings", "WSSEndUser_ConfigureSearchNavigationWP", true);
			CmsDataFormWebPart.ApplyToolPartToggleSwitchStateField((Control)controlSection, "searchNavigationSettings", true);
			Panel subSectionPanel = ScriptToolPart.GetSubSectionPanel();
			_QueryGroupDropDown = new QueryGroupDropDown();
			_QueryGroupDropDown.ID = ToolPartQualifier + "_QueryGroupDropDown";
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_QueryGroups), null, _QueryGroupDropDown));
			_MaxLinksBeforeOverflow = new TextBox();
			_MaxLinksBeforeOverflow.ID = ToolPartQualifier + "_MaxLinksBeforeOverflow";
			_MaxLinksBeforeOverflow.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_MaxLinksBeforeOverflow_Tooltip);
			subSectionPanel.Controls.Add(ScriptToolPart.AddToolPaneProperty(WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_MaxLinksBeforeOverflow_Label), WebPartPlatform.Current.GetLocResourceString(LocStringId.NavigationToolPart_MaxLinksBeforeOverflow_Tooltip), _MaxLinksBeforeOverflow));
			controlSection.Controls.Add(subSectionPanel);
		}
		base.CreateChildControls();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
	}

	private void PopulateData()
	{
		if (_NavigationWebPart != null)
		{
			if (_QueryGroupDropDown != null)
			{
				_QueryGroupDropDown.FillPageQueryGroups(_NavigationWebPart.QueryGroupName);
			}
			_MaxLinksBeforeOverflow.Text = _NavigationWebPart.MaxLinksBeforeOverflow.ToString();
		}
	}
}
