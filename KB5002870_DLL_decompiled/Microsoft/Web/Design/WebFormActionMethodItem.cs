using System;
using System.ComponentModel.Design;

namespace Microsoft.Web.Design;

internal class WebFormActionMethodItem
{
	private DesignerActionMethodItem damiDelegate;

	public WebFormActionMethodItem(DesignerActionMethodItem dami)
	{
		damiDelegate = dami;
	}

	public void Invoke(object sender, EventArgs args)
	{
		damiDelegate.Invoke();
	}
}
