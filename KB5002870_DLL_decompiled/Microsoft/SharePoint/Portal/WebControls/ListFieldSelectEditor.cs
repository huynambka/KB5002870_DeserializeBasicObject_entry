using System;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class ListFieldSelectEditor : GuidSelectPropertyEditor<SpListFilterWebPart>
{
	private ListViewEditor viewEditor;

	public ListFieldSelectEditor(string propertyName, string controlId, ListViewEditor viewEditor, bool required)
		: base(controlId, required)
	{
		base.WebPartProperty = propertyName;
		this.viewEditor = viewEditor;
		ListViewEditor listViewEditor = this.viewEditor;
		EventHandler value = delegate
		{
			Repopulate();
		};
		listViewEditor.ValueChanged += value;
	}

	protected override void AddListItems()
	{
		SPSite site;
		SPList selectedList = viewEditor.ListEditor.GetSelectedList(out site);
		if (selectedList != null)
		{
			SPSite val = site;
			try
			{
				SPView selectedView = SpListFilterWebPart.GetSelectedView(selectedList, viewEditor.SelectedViewId);
				SharePointFilterUtil.AddListItems(selectedList, selectedView, base.List.Items, matchCurrentContentType: false);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}
}
