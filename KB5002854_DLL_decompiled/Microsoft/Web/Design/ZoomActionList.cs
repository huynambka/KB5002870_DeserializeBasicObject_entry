using System.ComponentModel.Design;
using System.Globalization;
using System.Reflection;

namespace Microsoft.Web.Design;

internal sealed class ZoomActionList : DesignerActionList
{
	private ElementDesigner _parent;

	public ZoomActionList(ElementDesigner parent)
		: base(parent.Designer.Component)
	{
		_parent = parent;
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	public void ToggleZoom()
	{
		_parent.Element.ZoomOnElement(zoomIn: true);
	}

	public override DesignerActionItemCollection GetSortedActionItems()
	{
		DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
		string text = SR.GetString(_parent.Element.IsZoomed() ? SR.Ids.UnzoomDesignerAction : SR.Ids.ZoomDesignerAction, CultureInfo.CurrentUICulture);
		designerActionItemCollection.Add(new DesignerActionMethodItem(this, "ToggleZoom", text, "ToggleZoom", text, includeAsDesignerVerb: true));
		return designerActionItemCollection;
	}
}
