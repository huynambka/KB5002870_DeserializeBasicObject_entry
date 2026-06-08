using System;
using System.ComponentModel.Design;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms.Design;

namespace Microsoft.Web.Design;

internal sealed class AutoFormatActionList : DesignerActionList
{
	private ElementDesigner _parent;

	public AutoFormatActionList(ElementDesigner parent)
		: base(parent.Designer.Component)
	{
		_parent = parent;
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	public void AutoFormat()
	{
		IntPtr parentWindow = IntPtr.Zero;
		if (_parent.Designer.Component.Site.GetService(typeof(IUIService)) is IUIService iUIService)
		{
			parentWindow = iUIService.GetDialogOwnerWindow().Handle;
		}
		_parent.Element.LaunchAutoFormatDialog(parentWindow);
	}

	public override DesignerActionItemCollection GetSortedActionItems()
	{
		DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
		designerActionItemCollection.Add(new DesignerActionMethodItem(this, "AutoFormat", SR.GetString(SR.Ids.BDLAFAutoFormatVerb, CultureInfo.CurrentUICulture), "AutoFormat", SR.GetString(SR.Ids.BDLAFAutoFormatVerbDesc, CultureInfo.CurrentUICulture), includeAsDesignerVerb: true));
		return designerActionItemCollection;
	}
}
