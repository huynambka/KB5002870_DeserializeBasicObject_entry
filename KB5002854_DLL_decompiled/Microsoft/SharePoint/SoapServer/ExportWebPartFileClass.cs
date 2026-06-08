using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.SoapServer;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ExportWebPartFileClass : Page
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (HttpContext.Current == null)
		{
			return;
		}
		SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextSite == null || contextWeb == null)
		{
			return;
		}
		try
		{
			base.Response.Charset = "utf-8";
			base.Response.ContentEncoding = Encoding.UTF8;
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "FileName");
			if (value != null && value == Path.GetFileName(value))
			{
				string url = contextSite.Url + "/_catalogs/wp/" + Path.GetFileName(value);
				string text = null;
				try
				{
					text = contextWeb.GetFileAsString(url);
				}
				catch
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFoundInDBError"));
				}
				if (Utility.BrowserIsIE(Context.Request.Browser))
				{
					string text2 = WebPartPagesWebService.UTF8EncodedFileName(value);
					base.Response.AppendHeader("Content-Disposition", "filename=" + text2);
				}
				else
				{
					base.Response.AppendHeader("Content-disposition", "attachment;filename=" + value);
				}
				byte[] buffer = new byte[3] { 239, 187, 191 };
				base.Response.BinaryWrite(buffer);
				base.Response.Write(text);
				return;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("ParamsFromUrlError"));
		}
		catch (Exception ex)
		{
			string strMessage = ((ex is WebPartPageUserException) ? ex.Message : WebPartPageResource.GetString("GenericErrorText"));
			throw new SPException(strMessage);
		}
	}
}
