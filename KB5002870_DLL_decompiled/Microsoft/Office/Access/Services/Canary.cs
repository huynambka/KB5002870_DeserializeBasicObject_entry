using System;
using System.Web;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class Canary
{
	public static void Validate()
	{
		bool flag;
		try
		{
			flag = ApplicationHost.ValidateCanary();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1955863u, ULSCat.msoulscat_ACCSRV_WFE, ULSTraceLevel.Unexpected, "Canary.Validate: Exception during canary validation for user '{0}': {1}", getUserName(), ex);
			throw;
		}
		if (!flag)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV_WFE, ULSTraceLevel.Medium))
			{
				string text = null;
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					text = current.Request.Headers["X-RequestDigest"];
				}
				ULS.SendTraceTag(1955864u, ULSCat.msoulscat_ACCSRV_WFE, ULSTraceLevel.Medium, "Canary.Validate: Validation failed. Canary: {0}", text ?? "<null>");
			}
			throw new CanaryValidationException();
		}
		ULS.SendTraceTag(1955865u, ULSCat.msoulscat_ACCSRV_WFE, ULSTraceLevel.Verbose, "Canary.Validate: Validation succeeded.");
	}

	private static string getUserName()
	{
		string text = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (current.User != null)
			{
				if (current.User.Identity != null)
				{
					return StringUtilities.ToScrubString(current.User.Identity.Name);
				}
				return "No user identity";
			}
			return "No user";
		}
		return "No HttpContext";
	}
}
