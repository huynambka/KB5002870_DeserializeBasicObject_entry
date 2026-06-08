using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class FilterNameEditor : FilterPropertyEditorControl<SPSlicerBaseWebPart>
{
	private sealed class InternalEditor : TextPropertyEditor<SPSlicerBaseWebPart>
	{
		private bool firstSync = true;

		public InternalEditor()
			: base("FilterName", "GEN_filterName", PropertyValidationType.Required)
		{
		}

		protected override void ApplyChanges(SPSlicerBaseWebPart webPart)
		{
			string text = WCUtil.Text(false, LocStringId.SlicerBase_FilterTitlePrefix_Format, webPart.FilterName);
			string title = WCUtil.Text(false, LocStringId.SlicerBase_FilterTitlePrefix_Format, Value);
			if (string.IsNullOrEmpty(webPart.FilterName) || ((Part)(object)webPart).Title == text)
			{
				((Part)(object)webPart).Title = title;
			}
			base.ApplyChanges(webPart);
		}

		protected override void SyncChanges(SPSlicerBaseWebPart webPart)
		{
			base.SyncChanges(webPart);
			if (firstSync)
			{
				firstSync = false;
				if (string.IsNullOrEmpty(Value))
				{
					Value = ((Part)(object)webPart).Title;
				}
			}
		}
	}

	public FilterNameEditor()
		: base(LocStringId.SlicerBaseToolpart_FilterName_Text, (ComposedPropertyEditor<SPSlicerBaseWebPart>)new InternalEditor())
	{
	}
}
