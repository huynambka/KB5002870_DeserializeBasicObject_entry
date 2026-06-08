using System;
using System.Web;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class WOPIEmbedFrame : WOPIFrame
{
	private WOPIFrameHelper _helper;

	public WOPIEmbedFrame()
	{
		_helper = new WOPIFrameHelper();
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!SPWOPIHost.IsPreAuthWopiEmbedPageFeatureEnabled || !SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			throw new NotImplementedException("wopiembedframe.aspx is currently not enabled in this farm.");
		}
		base.OnLoad(e);
		HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
		_helper.OnLoad(this);
	}
}
