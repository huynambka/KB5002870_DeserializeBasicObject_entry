using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.SoapServer;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ExportWebPartClass : WebPartPage
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Context == null)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb == null)
		{
			return;
		}
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "pageurl");
			string filename = null;
			string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(base.Request, "guidstring");
			if (value != null && !string.IsNullOrEmpty(text))
			{
				base.Response.Charset = "utf-8";
				base.Response.ContentEncoding = Encoding.UTF8;
				WebPartPagesWebService webPartPagesWebService = new WebPartPagesWebService(contextWeb);
				webPartPagesWebService.EnsureUserIsAuthenticated();
				string webPartAndTitle = webPartPagesWebService.GetWebPartAndTitle(value, text, Storage.None, out filename, fulldwp: true, this, SPBehaviorInternal.Version3);
				if (webPartAndTitle == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFoundInDBError"));
				}
				if (Utility.BrowserIsIE(Context.Request.Browser))
				{
					string text2 = WebPartPagesWebService.UTF8EncodedFileName(filename);
					base.Response.AppendHeader("Content-Disposition", "filename=" + text2);
				}
				else
				{
					base.Response.AppendHeader("Content-disposition", "attachment;filename=" + filename);
				}
				byte[] buffer = new byte[3] { 239, 187, 191 };
				base.Response.BinaryWrite(buffer);
				base.Response.Write(webPartAndTitle);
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
