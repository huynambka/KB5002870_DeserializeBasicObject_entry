using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Controls;

[MdsCompliant(IsCompliant = true)]
public sealed class ProjectPolicyStatusBar : WebControl
{
	private const string ProjectPolicyStatusBarId = "ProjectPolicyStatusBar_{0}";

	protected override void Render(HtmlTextWriter writer)
	{
		SPWeb web = SPContext.Current.Web;
		if (web != null && string.IsNullOrEmpty(Context.Request.QueryString["IsDlg"]))
		{
			string format = "\r\nfunction ShowProjectPolicyStatusBar()\r\n{{\r\nvar ppsb = document.getElementById('{0}');\r\n\r\nif(ppsb == null)\r\n{{\r\nppsb = document.createElement(\"div\");\r\nppsb.id = \"{0}\";\r\nppsb.innerHTML = \"{1}\";\r\nppsb.className += \"ms-status-msg\";\r\nppsb.style.marginBottom = \"0px\";\r\ndocument.body.insertBefore(ppsb, document.body.childNodes[0]);\r\n}}\r\n}}\r\n\r\nShowProjectPolicyStatusBar();\r\n";
			string status = GetStatus(web);
			if (!string.IsNullOrEmpty(status))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), ClientID + "ProjectPolicyStatusBar", string.Format(CultureInfo.CurrentUICulture, format, new object[2]
				{
					string.Format(CultureInfo.InvariantCulture, "ProjectPolicyStatusBar_{0}", new object[1] { ID }),
					status
				}));
			}
		}
	}

	private static string GetStatus(SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder();
		DateTime deleteDate = GetDeleteDate(web);
		if (deleteDate != ProjectPolicy.ProjectDeleteDateNone && ShouldShowStatusBar(deleteDate))
		{
			stringBuilder.Append(Utility.GetResourceString(PolicyResourceManager.Ids.ProjectPolicyStatusBarMessage, SPUtility.FormatDate(web, web.RegionalSettings.TimeZone.LocalTimeToUTC(deleteDate), (SPDateFormat)6)));
		}
		return stringBuilder.ToString();
	}

	private static DateTime GetDeleteDate(SPWeb web)
	{
		DateTime result = ProjectPolicy.ProjectDeleteDateNone;
		DateTime? deleteDate = ProjectPolicyCache.Cache.GetDeleteDate(web);
		if (deleteDate.HasValue)
		{
			result = deleteDate.Value;
		}
		else
		{
			if (web.AllProperties.ContainsKey("DeleteDate"))
			{
				string s = web.AllProperties["DeleteDate"] as string;
				if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
				{
					result = ProjectPolicy.ProjectDeleteDateNone;
				}
			}
			ProjectPolicyCache.Cache.SetDeleteDate(web, result);
		}
		return result;
	}

	private static bool ShouldShowStatusBar(DateTime deleteDate)
	{
		DateTime t = ProjectPolicy.ComputeNextDate(deleteDate, -3, "months");
		return DateTime.Compare(t, DateTime.Now) <= 0;
	}
}
