using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;

namespace Microsoft.SharePoint.WebPartPages;

public sealed class AllowFraming : System.Web.UI.WebControls.WebParts.WebPart
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (Context != null && !Context.Items.Contains(SPRequestModule.AllowFramingFlag))
		{
			Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
		}
		if (Visible)
		{
			Visible = false;
		}
	}
}
