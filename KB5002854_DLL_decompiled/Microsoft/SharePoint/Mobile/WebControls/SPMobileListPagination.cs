using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListPagination : Control
{
	protected override void CreateChildControls()
	{
		SPMobileLink sPMobileLink = new SPMobileLink();
		SPMobileLink sPMobileLink2 = new SPMobileLink();
		Label label = new Label();
		Literal literal = new Literal();
		Literal literal2 = new Literal();
		Literal literal3 = new Literal();
		Literal literal4 = new Literal();
		int num = SPMobileUtility.GetUrlKeyValueAsInt(Context, "PageFirstRow");
		string currentUrl = SPMobileUtility.GetCurrentUrl();
		int listItemCount = SPMobileListItemIterator.GetListItemCount();
		bool flag = string.Compare(SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue"), "rtl", StringComparison.OrdinalIgnoreCase) == 0;
		if (num < 1)
		{
			num = 1;
		}
		if (num > listItemCount)
		{
			num = listItemCount;
		}
		if (num <= 1)
		{
			sPMobileLink.Visible = false;
		}
		else
		{
			sPMobileLink.Visible = true;
			int num2 = num - 20;
			if (num2 < 0)
			{
				sPMobileLink.NavigateUrl = SPUtility.RemoveUrlKey(currentUrl, "PageFirstRow");
			}
			else
			{
				string url = SPUtility.RemoveUrlKey(currentUrl, "PageFirstRow");
				sPMobileLink.NavigateUrl = SPMobileUtility.AppendQueryString(url, "PageFirstRow", num2.ToString(CultureInfo.CurrentCulture));
			}
		}
		int num3 = num + 20;
		if (num3 > listItemCount)
		{
			sPMobileLink2.Visible = false;
		}
		else
		{
			sPMobileLink2.Visible = true;
			string url2 = SPUtility.RemoveUrlKey(currentUrl, "PageFirstRow");
			sPMobileLink2.NavigateUrl = SPMobileUtility.AppendQueryString(url2, "PageFirstRow", num3.ToString(CultureInfo.CurrentCulture));
		}
		sPMobileLink.Text = (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Pagination_Prev", CultureInfo.CurrentUICulture);
		sPMobileLink.BreakAfter = false;
		sPMobileLink.CssClass = "mb-list-page-prev";
		sPMobileLink.ID = "mb-list-page-prev-id";
		sPMobileLink2.Text = (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Pagination_Next", CultureInfo.CurrentUICulture);
		sPMobileLink2.BreakAfter = false;
		sPMobileLink2.CssClass = "mb-list-page-next";
		sPMobileLink2.ID = "mb-list-page-next-id";
		if (listItemCount < 1)
		{
			label.Visible = false;
		}
		else
		{
			label.Visible = true;
			if (num + 20 > listItemCount)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (flag)
				{
					stringBuilder.Append(listItemCount.ToString(CultureInfo.CurrentCulture));
					stringBuilder.Append("-");
					stringBuilder.Append(num.ToString(CultureInfo.CurrentCulture));
				}
				else
				{
					stringBuilder.Append(num.ToString(CultureInfo.CurrentCulture));
					stringBuilder.Append("-");
					stringBuilder.Append(listItemCount.ToString(CultureInfo.CurrentCulture));
				}
				label.Text = stringBuilder.ToString();
			}
			else
			{
				int num4 = num + 20 - 1;
				StringBuilder stringBuilder2 = new StringBuilder();
				if (flag)
				{
					stringBuilder2.Append(num4.ToString(CultureInfo.CurrentCulture));
					stringBuilder2.Append("-");
					stringBuilder2.Append(num.ToString(CultureInfo.CurrentCulture));
				}
				else
				{
					stringBuilder2.Append(num.ToString(CultureInfo.CurrentCulture));
					stringBuilder2.Append("-");
					stringBuilder2.Append(num4.ToString(CultureInfo.CurrentCulture));
				}
				label.Text = stringBuilder2.ToString();
			}
		}
		literal.Text = "<table class=\"mb-list-pagination\" id=\"mb-list-pagination-id\"><tr><td>";
		literal2.Text = "</td><td id=\"mb-list-pageNum-id\" class=\"mb-list-pageNum\">";
		literal3.Text = "</td><td>";
		literal4.Text = "</tr></table>";
		Controls.Add(literal);
		Controls.Add(sPMobileLink);
		Controls.Add(literal2);
		Controls.Add(label);
		Controls.Add(literal3);
		Controls.Add(sPMobileLink2);
		Controls.Add(literal4);
	}
}
