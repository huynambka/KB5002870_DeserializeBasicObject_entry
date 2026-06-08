using System;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Web.Common;

public class KomodoBridge : Panel
{
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		base.Attributes.Remove("DataProcessors");
	}
}
