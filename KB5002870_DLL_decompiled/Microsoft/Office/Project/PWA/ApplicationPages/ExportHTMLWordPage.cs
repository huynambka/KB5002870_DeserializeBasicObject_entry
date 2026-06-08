using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ExportHTMLWordPage : PJWebPage
{
	protected string IdDivSrMergedInnerHTML { get; set; }

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		IdDivSrMergedInnerHTML = ((Control)(object)this).Context.Request.Form["idDivSrMergedInnerHTML"];
		LogUserEngagement("ExportHTMLWord");
		base.PJWebPage_OnLoad(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		HttpResponse response = ((Control)(object)this).Page.Response;
		if (!string.IsNullOrEmpty(IdDivSrMergedInnerHTML))
		{
			response.Clear();
			response.ContentType = "application/word";
			response.ContentEncoding = Encoding.Unicode;
			string format = "StatusReportResponses-{0}.doc";
			string text = PJUtility.GetCurrentLocalDateTime().Ticks.ToString();
			string text2 = PJUtility.FormatString(format, text);
			response.AddHeader("content-disposition", PJUtility.FormatString("attachment; filename={0}", text2));
			response.Expires = 0;
			WriteDocumentHTML(new StreamWriter(response.OutputStream, response.ContentEncoding));
			response.End();
		}
	}

	protected void WriteDocumentHTML(StreamWriter doc)
	{
		doc.Write("<html");
		if (PJContext.Current.IsLanguageCultureRightToLeft)
		{
			doc.Write("DIR=\"RTL\"");
		}
		doc.WriteLine(">");
		doc.WriteLine("<head>");
		doc.WriteLine("<meta http-equiv='Content-Type' content='text/html; charset=utf-8' />");
		doc.WriteLine("<title></title>");
		doc.WriteLine("<style type='text/css'>");
		doc.WriteLine(File.ReadAllText(string.Format(SPUtility.GetVersionedGenericSetupPath("template\\layouts\\{0}\\styles\\corev15.css", SPUtility.ContextCompatibilityLevel), Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture))));
		doc.WriteLine("</style>");
		doc.WriteLine("</head>");
		doc.WriteLine("<body>");
		doc.WriteLine(IdDivSrMergedInnerHTML);
		doc.WriteLine("</body>");
		doc.WriteLine("</html>");
		doc.Flush();
	}
}
