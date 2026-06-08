using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Controls.WebUI;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class BrowserFormConnectionConsumerAttribute : ConnectionConsumerAttribute
{
	public BrowserFormConnectionConsumerAttribute(InfoPathResourceManager.Ids displayName, string id)
		: base(InfoPathResourceManager.GetString(displayName, InfoPathResourceManager.Conversion.None), id)
	{
	}
}
