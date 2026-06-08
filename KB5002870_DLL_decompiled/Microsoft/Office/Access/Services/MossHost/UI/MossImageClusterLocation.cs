using System;
using System.Web.UI;
using Microsoft.Office.Access.Services.UI;

namespace Microsoft.Office.Access.Services.MossHost.UI;

public sealed class MossImageClusterLocation : ImageClusterLocationBase
{
	protected override void Render(HtmlTextWriter writer)
	{
		ImageClusterLocationBase.RenderImageClusterLocation(writer, (Func<string, string, string>)MossApplicationHost.CreateThemedImageClusterUrl);
		((LiteralControl)this).Render(writer);
	}
}
