using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025BE RID: 9662
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListPagination : Control
	{
		// Token: 0x0601793F RID: 96575 RVA: 0x008F9120 File Offset: 0x008F7320
		protected override void CreateChildControls()
		{
			SPMobileLink spmobileLink = new SPMobileLink();
			SPMobileLink spmobileLink2 = new SPMobileLink();
			Label label = new Label();
			Literal literal = new Literal();
			Literal literal2 = new Literal();
			Literal literal3 = new Literal();
			Literal literal4 = new Literal();
			int num = SPMobileUtility.GetUrlKeyValueAsInt(this.Context, "PageFirstRow");
			string currentUrl = SPMobileUtility.GetCurrentUrl();
			int listItemCount = SPMobileListItemIterator.GetListItemCount();
			bool flag = string.Compare(SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue", new object[0]), "rtl", StringComparison.OrdinalIgnoreCase) == 0;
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
				spmobileLink.Visible = false;
			}
			else
			{
				spmobileLink.Visible = true;
				int num2 = num - 20;
				if (num2 < 0)
				{
					spmobileLink.NavigateUrl = SPUtility.RemoveUrlKey(currentUrl, "PageFirstRow");
				}
				else
				{
					string text = SPUtility.RemoveUrlKey(currentUrl, "PageFirstRow");
					spmobileLink.NavigateUrl = SPMobileUtility.AppendQueryString(text, "PageFirstRow", num2.ToString(CultureInfo.CurrentCulture));
				}
			}
			int num3 = num + 20;
			if (num3 > listItemCount)
			{
				spmobileLink2.Visible = false;
			}
			else
			{
				spmobileLink2.Visible = true;
				string text2 = SPUtility.RemoveUrlKey(currentUrl, "PageFirstRow");
				spmobileLink2.NavigateUrl = SPMobileUtility.AppendQueryString(text2, "PageFirstRow", num3.ToString(CultureInfo.CurrentCulture));
			}
			spmobileLink.Text = (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Pagination_Prev", CultureInfo.CurrentUICulture);
			spmobileLink.BreakAfter = false;
			spmobileLink.CssClass = "mb-list-page-prev";
			spmobileLink.ID = "mb-list-page-prev-id";
			spmobileLink2.Text = (string)HttpContext.GetGlobalResourceObject("wss", "mobile_SharePoint_Pagination_Next", CultureInfo.CurrentUICulture);
			spmobileLink2.BreakAfter = false;
			spmobileLink2.CssClass = "mb-list-page-next";
			spmobileLink2.ID = "mb-list-page-next-id";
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
			this.Controls.Add(literal);
			this.Controls.Add(spmobileLink);
			this.Controls.Add(literal2);
			this.Controls.Add(label);
			this.Controls.Add(literal3);
			this.Controls.Add(spmobileLink2);
			this.Controls.Add(literal4);
		}
	}
}
