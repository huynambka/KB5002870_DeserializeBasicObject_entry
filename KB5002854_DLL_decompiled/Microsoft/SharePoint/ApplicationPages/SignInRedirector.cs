using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SignInRedirector : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPUtility.EnsureAuthentication();
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "RedirectUrl", (SPRequestParameterSource)0);
		if (SPContext.Current != null && SPContext.Current.Web != null && !string.IsNullOrEmpty(value))
		{
			SPReliabilityMonitorBase.WriteStartTag(5306457u, "GuestAccess: [SignInFromAnonLink] Not signed-in user tries to sign-in.", (string)null, default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null);
			if (SPUtility.GetServerRelativeUrlFromUrlNoQueryDecode(SPContext.Current.Web, ref value))
			{
				SPUtility.Redirect(value, (SPRedirectFlags)0, ((Control)(object)this).Context);
			}
		}
	}
}
