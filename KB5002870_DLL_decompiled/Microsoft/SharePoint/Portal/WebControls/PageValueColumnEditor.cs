using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class PageValueColumnEditor : FilterPropertyEditorControl<PageContextFilterWebPart>
{
	private sealed class InternalEditor : GuidSelectPropertyEditor<PageContextFilterWebPart>
	{
		public InternalEditor()
			: base("PF_value", required: true)
		{
			base.Sorted = true;
			base.WebPartProperty = "PageFieldGuid";
		}

		protected override void AddListItems()
		{
			SharePointFilterUtil.AddListItems(SPContext.Current.List, null, base.List.Items, matchCurrentContentType: true);
		}
	}

	public PageValueColumnEditor()
		: base(LocStringId.PageContextFilter_SelectColumn, (ComposedPropertyEditor<PageContextFilterWebPart>)new InternalEditor())
	{
		base.DisableWhenConnected = true;
	}
}
