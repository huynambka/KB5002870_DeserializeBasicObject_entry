using System;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class GroupRedirectControl : WebControl
{
	protected override void OnInit(EventArgs e)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GroupRedirectControl", TaggingUtilities.ReserveTag(4515083u), TaggingUtilities.ReserveTag(4515084u), TaggingUtilities.ReserveTag(5871317u), (SPLogType)0);
		try
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			HttpRequest request = Context.Request;
			bool flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "closeConnection"));
			bool flag2 = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "loginasanotheruser"));
			if (!flag && !flag2)
			{
				string text = (string)contextWeb.AllProperties["GroupPeopleUrl"];
				if (!string.IsNullOrEmpty(text))
				{
					sPReliabilityMonitor.Success();
					SPUtility.Redirect(text, (SPRedirectFlags)1, Context);
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6050329u), "Access Denied Redirection for Group: no GroupPeopleUrl, show access denied.");
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5014797u), "Access Denied Redirection for Group: did not redirect.");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}
}
