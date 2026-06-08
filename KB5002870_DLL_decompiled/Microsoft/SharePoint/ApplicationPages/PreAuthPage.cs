using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PreAuthPage : LayoutsPageBase
{
	private const string g_Wopi = "wopi";

	private SPWeb m_web;

	protected SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
			}
			return m_web;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected internal override bool DisableDeltaRedirect => true;

	public PreAuthPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (string.Compare(((Page)this).Request.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) == 0)
		{
			ULS.SendTraceTag(17950021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "http GET to preauth.aspx in web {0}", new object[1] { Web.ID });
			HttpContext.Current.Items[SPRequestModule.AllowFramingFlag] = true;
			return;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Http verb {0} is not supported on this endpoint", new object[1] { ((Page)this).Request.HttpMethod }));
	}
}
