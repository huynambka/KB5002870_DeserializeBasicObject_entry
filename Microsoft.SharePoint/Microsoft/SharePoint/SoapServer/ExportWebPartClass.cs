using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02002EE1 RID: 12001
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ExportWebPartClass : WebPartPage
	{
		// Token: 0x0601D037 RID: 118839 RVA: 0x009EDCB4 File Offset: 0x009EBEB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.Context == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb == null)
			{
				return;
			}
			try
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "pageurl");
				string text = null;
				string text2 = SPRequestParameterUtility.TryGetValueCheckType<Guid>(base.Request, "guidstring");
				if (value == null || string.IsNullOrEmpty(text2))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ParamsFromUrlError"));
				}
				base.Response.Charset = "utf-8";
				base.Response.ContentEncoding = Encoding.UTF8;
				WebPartPagesWebService webPartPagesWebService = new WebPartPagesWebService(contextWeb);
				webPartPagesWebService.EnsureUserIsAuthenticated();
				string webPartAndTitle = webPartPagesWebService.GetWebPartAndTitle(value, text2, Storage.None, out text, true, this, SPBehaviorInternal.Version3);
				if (webPartAndTitle == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartNotFoundInDBError"));
				}
				if (Utility.BrowserIsIE(this.Context.Request.Browser))
				{
					string text3 = WebPartPagesWebService.UTF8EncodedFileName(text);
					base.Response.AppendHeader("Content-Disposition", "filename=" + text3);
				}
				else
				{
					base.Response.AppendHeader("Content-disposition", "attachment;filename=" + text);
				}
				byte[] array = new byte[] { 239, 187, 191 };
				base.Response.BinaryWrite(array);
				base.Response.Write(webPartAndTitle);
			}
			catch (Exception ex)
			{
				string text4 = ((ex is WebPartPageUserException) ? ex.Message : WebPartPageResource.GetString("GenericErrorText"));
				throw new SPException(text4);
			}
		}
	}
}
