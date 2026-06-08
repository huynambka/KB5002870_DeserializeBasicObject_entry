using System;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public class MyDocsMoveControl : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			base.OnPreRender(e);
			ScriptLink.RegisterOnDemand(Page, "mydocs.js", false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680982u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:MyDocsMoveControl.OnPreRender:Exception", ex.ToString());
			throw;
		}
	}
}
