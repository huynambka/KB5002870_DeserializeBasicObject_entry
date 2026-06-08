namespace Microsoft.SharePoint.WebPartPages;

internal struct ToolBarButton
{
	public string Id;

	public string Caption;

	public string OnClick;

	public bool Selected;

	public ToolBarButton(string id, string caption, string onclick, bool selected)
	{
		Id = id;
		Caption = caption;
		OnClick = onclick;
		Selected = selected;
	}
}
