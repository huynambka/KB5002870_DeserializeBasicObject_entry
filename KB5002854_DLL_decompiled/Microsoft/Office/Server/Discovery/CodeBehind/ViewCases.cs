using System;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ViewCases : LayoutsPageBase
{
	protected static string GetAnchorString(string beginAnchor, string endAnchor)
	{
		return Utility.GetFormatedResxResourceString(SPContext.Current.Web, "$Resources:dlccore,EDiscoveryCreateNewCaseLink;", beginAnchor, endAnchor);
	}

	protected static string GetModifiedDate(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return Utility.GetFormatedResxResourceString(web, "$Resources:dlccore,EDiscoveryCreateNewCaseLastModified;", SPUtility.FormatDate(web, web.LastItemModifiedDate, (SPDateFormat)0));
	}
}
