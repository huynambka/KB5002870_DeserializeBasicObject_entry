using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ToolbarAssetPickerActions : ToolbarDropdown
{
	private const string ViewItemMenuItemId = "APDMenuViewItem";

	private const string ViewPropsMenuItemId = "APDMenuViewProps";

	private const string ToolbarDropdownAPDActions = "ApdToolbarDropdownActions";

	private const string ToolbarDropdownAPDMenuTemplateId = "APDListItemMenuTemplate";

	private bool includeItemActions = true;

	public bool IncludeItemActions
	{
		get
		{
			return includeItemActions;
		}
		set
		{
			includeItemActions = value;
		}
	}

	public ToolbarAssetPickerActions(string id, string menuText, string title, string accessKey, string image, string imageAlt, string cssStyle, string width, bool displayState, bool enabledState, string nodeIdentity, string parentIdentity)
		: base(id, menuText, title, accessKey, image, imageAlt, cssStyle, width, displayState, enabledState, nodeIdentity, parentIdentity)
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		base.CreateChildControls();
		dropdownMenu = new Menu(base.Title);
		if (string.IsNullOrEmpty(base.MenuToolTip))
		{
			((WebControl)(object)dropdownMenu).ToolTip = Resources.GetString("AssetPickerDialogOpenActionsToolTip");
		}
		else
		{
			((WebControl)(object)dropdownMenu).ToolTip = base.MenuToolTip;
		}
		((Control)(object)dropdownMenu).ID = "ApdToolbarDropdownActions";
		string uniqueControlId = CommonUtilities.GetUniqueControlId("ApdToolbarDropdownActions");
		dropdownMenu.ClientIdOverride = uniqueControlId;
		dropdownMenu.AlignmentElementOverrideClientId = uniqueControlId + "_t";
		dropdownMenu.TemplateId = "APDListItemMenuTemplate";
		Controls.Add((Control)(object)dropdownMenu);
		dropdownMenu.MenuFormat = (MenuFormat)2;
		dropdownMenu.HoverCellActiveCssClass = "ms-menubuttonactivehover";
		dropdownMenu.HoverCellInActiveCssClass = "ms-menubuttoninactivehover";
		wssObject = ObjectSerializer.GetObjectSerializer(nodeIdentity);
		if (!IncludeItemActions)
		{
			dropdownMenu.HiddenMenuItemIds = "APDMenuViewItem" + Menu.AttributeListDelimiterAsString + "APDMenuViewProps";
		}
		dropdownMenu.InitializeControlIds(NamingContainer);
	}
}
