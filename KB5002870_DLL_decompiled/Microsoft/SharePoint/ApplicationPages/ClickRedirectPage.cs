using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ClickRedirectPage : LayoutsPageBase
{
	private const string TagParameterName = "Tag";

	private const string TargetParameterName = "Target";

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("ClickRedirect Page_Load", TaggingUtilities.ReserveTag(6923424u), TaggingUtilities.ReserveTag(6923425u), TaggingUtilities.ReserveTag(6923426u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			bool flag = false;
			bool flag2 = false;
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Tag");
			try
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Target");
				Guid.NewGuid();
				if (!string.IsNullOrEmpty(value))
				{
					if (!string.IsNullOrEmpty(value2))
					{
						if (!SPUtility.Redirect(value2, (SPRedirectFlags)64, ((Control)(object)this).Context))
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(6923427u), "Target incorrect.", (Dictionary<string, object>)null);
							flag2 = true;
							SPUtility.TransferToErrorPage(string.Empty);
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(6923456u), "Target null or empty.", (Dictionary<string, object>)null);
						flag2 = true;
						SPUtility.TransferToErrorPage(string.Empty);
					}
				}
				else
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(6923457u), "Alert tag null or empty.", (Dictionary<string, object>)null);
				}
			}
			catch (ThreadAbortException)
			{
				if (!flag2)
				{
					flag = true;
				}
				throw;
			}
			catch (Exception ex2)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(6923458u), ex2, (Dictionary<string, object>)null);
				SPUtility.TransferToErrorPage(string.Empty);
				throw;
			}
			finally
			{
				if (flag)
				{
					((SPReliabilityMonitorBase)val).Success(new Dictionary<string, object> { { "Tag", value } });
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
