using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class InputValidation
{
	public static void CheckHiddenInputLength(string strValue, int nMaxSize)
	{
		if (strValue == null || strValue.Length <= nMaxSize)
		{
			return;
		}
		FormatException ex = new FormatException(StringResourceManager.GetString((LocStringId)5500));
		ULS.SendTraceTag(930116401u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.High, "Throwing exception because input string is too big. " + ex.ToString());
		throw ex;
	}
}
