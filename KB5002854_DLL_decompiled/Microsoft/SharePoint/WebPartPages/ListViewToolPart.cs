using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListViewToolPart : BaseListViewToolPart
{
	private ListViewWebPart listWebPart;

	private ListViewWebPart ListWebPart
	{
		get
		{
			if (listWebPart == null)
			{
				listWebPart = (ListViewWebPart)base.ParentToolPane.SelectedAspWebPart;
			}
			return listWebPart;
		}
	}

	public override Guid WebId => ListWebPart.WebId;

	public override string ListName => ListWebPart.ListName;

	public override string ViewGuid
	{
		get
		{
			return ListWebPart.ViewGuid;
		}
		set
		{
			ListWebPart.ViewGuid = value;
		}
	}

	public override string ToolbarType => ListWebPart.ToolbarType;

	public override SPList List => ListWebPart.List;

	public override uint Flags
	{
		set
		{
			((IListWebPart)ListWebPart).ViewFlags = (SPViewFlags)value;
		}
	}

	public override void ReloadWebPartView()
	{
		ListWebPart.SchemaXml = null;
		_ = ListWebPart.SchemaXml.Length;
		((IListWebPart)ListWebPart).ViewId = int.Parse(ListWebPart.View.BaseViewID, CultureInfo.InvariantCulture);
	}
}
