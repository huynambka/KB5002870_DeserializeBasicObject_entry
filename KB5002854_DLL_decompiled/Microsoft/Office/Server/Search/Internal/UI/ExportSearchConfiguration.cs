using System;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ExportSearchConfiguration : SearchObjectAdminPageBase
{
	protected PageLevelError pageLevelError;

	protected Literal pageTitle;

	protected Literal pageTitleInTitleArea;

	private SearchObjectLevel level;

	private string requestedLevel;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		requestedLevel = ((Control)(object)this).Page.Request["level"];
		SearchObjectAdminPageBase.GetSearchObjectLevel(requestedLevel, out level);
	}

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		WriteConfigToResponse();
	}

	private void WriteConfigToResponse()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((Control)(object)this).Page.Response.ClearHeaders();
			((Control)(object)this).Page.Response.ClearContent();
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				ULS.SendTraceTag(2098147u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SPContext.Current.Web is null");
				throw new SPException(StringResourceManager.GetString(LocStringId.ExportSearchConfiguration_WebDoesNotExist_Error));
			}
			if ((int)web.Site.WebApplication.BrowserFileHandling == 1)
			{
				((Control)(object)this).Page.Response.AppendHeader("X-Content-Type-Options", "nosniff");
				((Control)(object)this).Page.Response.AppendHeader("X-Download-Options", "noopen");
			}
			string arg = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ExportSearchConfiguration_DefaultFileName_Text));
			string arg2 = ".xml";
			((Control)(object)this).Page.Response.AppendHeader("Content-Disposition", "attachment;filename=\"" + SPHttpUtility.UrlEncodeFilenameForHttpHeader($"{arg}{arg2}") + "\"");
			((Control)(object)this).Page.Response.ContentType = "text/xml";
			SearchObjectOwner owningScope = new SearchObjectOwner(level, web);
			SearchConfigurationPortability searchConfigurationPortability = new SearchConfigurationPortability();
			string value = searchConfigurationPortability.ExportSearchConfiguration(owningScope);
			StreamWriter streamWriter = new StreamWriter(((Page)(object)this).Response.OutputStream);
			streamWriter.WriteLine(value);
			streamWriter.Flush();
			ULS.SendTraceTag(2098176u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Contents written to response stream. Sending it back (Response.End)");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2098177u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "WriteConfigToResponse failed: exception {0}", Logs.ExceptionInfo(ex));
			((Control)(object)this).Page.Response.ClearHeaders();
			((Control)(object)this).Page.Response.ClearContent();
			throw;
		}
		try
		{
			((Control)(object)this).Page.Response.End();
		}
		catch (Exception)
		{
		}
	}
}
