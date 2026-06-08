using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BusinessDataConnectionInfoBar : FilterInfoBar
{
	protected override void OnPreRender(EventArgs e)
	{
		if (((Control)(object)this).Parent == null)
		{
			throw new InvalidOperationException("WebPartConnectionsInfoBar must be child of a Control");
		}
		if (((FilterInfoBar)this).WebPartManager == null || ((WebPartManager)(object)((FilterInfoBar)this).WebPartManager).DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			return;
		}
		Control parent = ((Control)(object)this).Parent;
		foreach (WebPartConnection connection in ((WebPartManager)(object)((FilterInfoBar)this).WebPartManager).Connections)
		{
			if (connection.Consumer != null && connection.Provider != null)
			{
				if (connection.Provider.Equals(parent))
				{
					string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6307), new object[2]
					{
						connection.ProviderConnectionPoint.DisplayName,
						connection.Consumer.DisplayTitle
					});
					((FilterInfoBar)this).AddMessage(text);
				}
				if (connection.Consumer.Equals(parent))
				{
					string text2 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6308), new object[2]
					{
						connection.ConsumerConnectionPoint.DisplayName,
						connection.Provider.DisplayTitle
					});
					((FilterInfoBar)this).AddMessage(text2);
				}
			}
		}
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "5px");
		((FilterInfoBar)this).RenderContents(writer);
	}
}
