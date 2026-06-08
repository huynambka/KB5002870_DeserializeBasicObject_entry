using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:CaseContentWebPart")]
public sealed class CaseContentWebPart : WebPart
{
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsHideCannotHold { get; set; }

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsSourceStatistics { get; set; }

	private void WriteTableRow(HtmlTextWriter writer, int count, string label, string listAddress)
	{
		writer.Write("<tr>");
		writer.Write("<td class=\"ms-comm-statsNumber\">");
		if (count > 0)
		{
			writer.Write("<a href='");
			writer.Write(listAddress);
			writer.Write("?FilterField1=");
			if (IsSourceStatistics)
			{
				writer.Write(SPHttpUtility.UrlKeyValueEncode(DlcFieldInternalNames.EDiscoveryPreservationStatus));
			}
			else
			{
				writer.Write(SPHttpUtility.UrlKeyValueEncode(DlcFieldInternalNames.EDiscoveryExportStatus));
			}
			writer.Write("&FilterValue1=");
			writer.Write(SPHttpUtility.UrlKeyValueEncode(label));
			writer.Write("'>");
		}
		writer.Write(count.ToString(SPContext.Current.Web.UICulture));
		if (count > 0)
		{
			writer.Write("</a>");
		}
		writer.Write("</td>");
		writer.Write("<td>");
		writer.Write(label);
		writer.Write("</td>");
		writer.Write("</tr>");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((WebPart)this).Render(writer);
		Case obj = null;
		try
		{
			obj = Case.Current;
		}
		catch (ArgumentException)
		{
			writer.Write(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCaseContentNoCase;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
			return;
		}
		string url;
		string localizedString;
		if (IsSourceStatistics)
		{
			url = EcmCommonUrls.GetUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoverySourcesList);
			localizedString = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySourceStatus;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		else
		{
			url = EcmCommonUrls.GetUrl(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoveryExportsList);
			localizedString = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportStatus;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		writer.Write("<h2 class='ns-textLarge ms-webpart-titleText'><a href=\"");
		writer.Write(url);
		writer.Write("\"><span class='ms-accentText2'>");
		writer.Write(localizedString);
		writer.Write("</span></a></h2><table>");
		if (IsSourceStatistics)
		{
			if (!IsHideCannotHold)
			{
				WriteTableRow(writer, obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)0), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryCannotPreserve;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			}
			WriteTableRow(writer, obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)1), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNotPreserved;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)3) + obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)2), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryInProgress;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)4), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFilteredPreserved;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)6) + obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)5), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryPreserved;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetSourceStatusCount((DiscoveryStatus)7), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedPreserve;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
		}
		else
		{
			WriteTableRow(writer, obj.CaseStatistics.GetExportStatusCount(ExportStatus.NotStarted), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadNotStarted;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetExportStatusCount(ExportStatus.Started), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadStarted;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetExportStatusCount(ExportStatus.Complete), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadComplete;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
			WriteTableRow(writer, obj.CaseStatistics.GetExportStatusCount(ExportStatus.Failed), SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryDownloadFailed;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), url);
		}
		writer.WriteLine("</table>");
	}
}
