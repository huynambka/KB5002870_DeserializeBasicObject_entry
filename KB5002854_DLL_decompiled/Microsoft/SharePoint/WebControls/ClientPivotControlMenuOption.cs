using System;

namespace Microsoft.SharePoint.WebControls;

public class ClientPivotControlMenuOption
{
	public string DisplayText { get; set; }

	public string Description { get; set; }

	public string OnClickAction { get; set; }

	public Uri ImageUrl { get; set; }

	public string ImageAltText { get; set; }

	public bool SelectedOption { get; set; }

	public ClientPivotControlMenuItemType MenuOptionType => ClientPivotControlMenuItemType.MenuOption;
}
