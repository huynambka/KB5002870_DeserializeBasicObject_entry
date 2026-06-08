using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("FFC06EF7-2872-4a6b-B86B-CBF013920DD3")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:searchadmindashboardwebpart")]
public sealed class FarmSystemStatus : SystemStatusBase
{
	protected override void BindContentToTable(int pageNumber, Table contentTable)
	{
		HandleCallBackEvent();
		contentTable.Attributes.Add("summary", WebPartPlatform.Current.GetLocResourceString(LocStringId.FarmSystemStatusWP_Title));
		int num = 0;
		TableRow tableRow = CreateTableRow(num);
		contentTable.Rows.Add(tableRow);
		TableCell tableCell = CreateTableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_ProxyServer);
		tableCell.ID = ((Control)(object)this).ID + "_ProxyServer";
		TableCell tableCell2 = CreateTableCell();
		tableRow.Cells.Add(tableCell2);
		try
		{
			Uri address = SearchService.Service.WebProxy.Address;
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlAnchor.ID = ((Control)(object)this).ID + "_ProxyServerValue";
			string innerText = (htmlAnchor.Title = ((address != null) ? SPHttpUtility.HtmlEncode(address.ToString()) : WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_None)));
			htmlAnchor.InnerText = innerText;
			htmlAnchor.Title = htmlAnchor.InnerText;
			htmlAnchor.HRef = "javascript:" + ((Control)(object)this).ClientID + "_pdialog('/_admin/search/SearchProxy.aspx');";
			tableCell2.Controls.Add(htmlAnchor);
		}
		catch (Exception e)
		{
			SearchAdminDashboardWebPart.LogException(e);
			tableCell2.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_ShowErrorsHeaderText);
		}
		num++;
		TableRow tableRow2 = CreateTableRow(num);
		contentTable.Rows.Add(tableRow2);
		TableCell tableCell3 = CreateTableCell();
		tableRow2.Cells.Add(tableCell3);
		tableCell3.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.FarmAdminWebPart_Timeout);
		tableCell3.ID = ((Control)(object)this).ID + "_Timeouts";
		TableCell tableCell4 = CreateTableCell();
		tableRow2.Cells.Add(tableCell4);
		try
		{
			_ = SearchService.Service.ConnectionTimeout;
			HtmlAnchor htmlAnchor2 = new HtmlAnchor();
			htmlAnchor2.ID = ((Control)(object)this).ID + "_Timeouts";
			htmlAnchor2.InnerText = string.Format(CultureInfo.InvariantCulture, WebPartPlatform.Current.GetLocResourceString(LocStringId.FarmAdminWebPart_TimeoutFormat), new object[2]
			{
				SearchService.Service.ConnectionTimeout.ToString(NumberFormatInfo.CurrentInfo),
				SearchService.Service.AcknowledgementTimeout.ToString(NumberFormatInfo.CurrentInfo)
			});
			htmlAnchor2.Title = htmlAnchor2.InnerText;
			htmlAnchor2.HRef = "javascript:" + ((Control)(object)this).ClientID + "_pdialog('/_admin/search/SearchTimeout.aspx');";
			tableCell4.Controls.Add(htmlAnchor2);
		}
		catch (Exception e2)
		{
			SearchAdminDashboardWebPart.LogException(e2);
			tableCell4.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_ShowErrorsHeaderText);
		}
		num++;
		TableRow tableRow3 = CreateTableRow(num);
		contentTable.Rows.Add(tableRow3);
		TableCell tableCell5 = CreateTableCell();
		tableRow3.Cells.Add(tableCell5);
		tableCell5.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.FarmAdminWebPart_SSLWarnings);
		tableCell5.ID = ((Control)(object)this).ID + "_SSLWarnings";
		TableCell tableCell6 = CreateTableCell();
		tableRow3.Cells.Add(tableCell6);
		try
		{
			bool ignoreSSLWarnings = SearchService.Service.IgnoreSSLWarnings;
			HtmlAnchor htmlAnchor3 = new HtmlAnchor();
			htmlAnchor3.ID = ((Control)(object)this).ID + "_SSLWarnings";
			htmlAnchor3.InnerText = (ignoreSSLWarnings ? WebPartPlatform.Current.GetLocResourceString(LocStringId.FormsAuthProxyPage_YesButtonText) : WebPartPlatform.Current.GetLocResourceString(LocStringId.FormsAuthProxyPage_NoButtonText));
			htmlAnchor3.Title = htmlAnchor3.InnerText;
			htmlAnchor3.HRef = "javascript:" + ((Control)(object)this).ClientID + "_pdialog('/_admin/search/SearchSSL.aspx');";
			tableCell6.Controls.Add(htmlAnchor3);
		}
		catch (Exception e3)
		{
			SearchAdminDashboardWebPart.LogException(e3);
			tableCell6.Text = WebPartPlatform.Current.GetLocResourceString(LocStringId.S2AdminWebPart_ShowErrorsHeaderText);
		}
	}
}
