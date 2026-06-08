using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class PublicUtilities
{
	public static string GetMarkup(object dataItem, string category, Guid applicationId, bool readOnlyMode)
	{
		string markup = SearchAdminUtils.GetMarkup("", useDescription: true, dataItem, category, applicationId, readOnlyMode);
		if (string.IsNullOrEmpty(markup))
		{
			return markup;
		}
		return "<li class='static'>" + markup + "</li>";
	}

	public static string GetHelpLinkMarkup(object dataItem)
	{
		string markup = SearchAdminUtils.GetMarkup("<tr>\r\n<td style='padding-bottom: 5px' class='ms-vb'>\r\n    <img src='/_layouts/images/square.gif' alt='' />&nbsp;\r\n</td>\r\n<td style='padding-bottom: 5px;padding-left: 5px;' class='ms-vb'>", useDescription: true, dataItem, "Help");
		return markup + "</td></tr>";
	}
}
