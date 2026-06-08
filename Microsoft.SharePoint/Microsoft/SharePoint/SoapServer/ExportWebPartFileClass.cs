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

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02002EE2 RID: 12002
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class ExportWebPartFileClass : Page
	{
		// Token: 0x0601D039 RID: 118841 RVA: 0x009EDE4C File Offset: 0x009EC04C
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
				if (value == null || !(value == Path.GetFileName(value)))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ParamsFromUrlError"));
				}
				string text = contextSite.Url + "/_catalogs/wp/" + Path.GetFileName(value);
				string text2 = null;
				try
				{
					text2 = contextWeb.GetFileAsString(text);
				}
				catch
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFoundInDBError"));
				}
				if (Utility.BrowserIsIE(this.Context.Request.Browser))
				{
					string text3 = WebPartPagesWebService.UTF8EncodedFileName(value);
					base.Response.AppendHeader("Content-Disposition", "filename=" + text3);
				}
				else
				{
					base.Response.AppendHeader("Content-disposition", "attachment;filename=" + value);
				}
				byte[] array = new byte[] { 239, 187, 191 };
				base.Response.BinaryWrite(array);
				base.Response.Write(text2);
			}
			catch (Exception ex)
			{
				string text4 = ((ex is WebPartPageUserException) ? ex.Message : WebPartPageResource.GetString("GenericErrorText"));
				throw new SPException(text4);
			}
		}
	}
}
