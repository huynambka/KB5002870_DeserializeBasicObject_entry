using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Visio.Server;

[CLSCompliant(false)]
public class VisioWebAccessPage : Page
{
	private static class Constants
	{
		internal const string QueryStringId = "id";

		internal const string QueryStringDocId = "DocId";

		internal const string QueryStringListGuid = "listguid";

		internal const string QueryStringItemId = "itemid";

		internal const string QueryStringFileUrl = "fileurl";

		internal const string QueryStringSource = "Source";

		internal const string QueryStringLegacyService = "LegacyService";

		internal const string ScriptLinkProfileScript = "<script type=\"text/javascript\">logScriptLoadTime(\"Loading: {1}\");</script>\r\n{0}\r\n<script type=\"text/javascript\">logScriptLoadTime(\"Complete:\");</script>\r\n";

		internal const char Slash = '/';

		internal const string Dir = "dir";

		internal const string Rtl = "rtl";

		internal const string Ltr = "ltr";
	}

	private IVwaControl visioWebAccess;

	private string pageTitle;

	private string diagramPath;

	private string fileGuid;

	private string listGuid;

	private string itemId;

	private string fileUrl;

	private bool QueryStringLegacyServiceValue;

	private string fileName;

	protected string PageTitle
	{
		get
		{
			return pageTitle;
		}
		set
		{
			pageTitle = value;
		}
	}

	internal static SPWeb CurrentWeb()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(909210490u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "Invalid operation - current context is null");
			throw new InvalidOperationException();
		}
		return SPControl.GetContextWeb(current);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		base.ViewStateUserKey = base.User.Identity.Name;
		ScriptManager current = ScriptManager.GetCurrent(Page);
		current.EnableScriptGlobalization = true;
		current.EnableScriptLocalization = true;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ParseQueryStringParameters();
		SPWeb val = null;
		SPList val2 = null;
		SPListItem val3 = null;
		try
		{
			val = CurrentWeb();
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(896493617u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.High, "VisioWebAccess.Page_Load - is loaded not on a sharepoint environment.");
			return;
		}
		visioWebAccess = FindVwaControl();
		if (!string.IsNullOrEmpty(fileGuid))
		{
			if (Guid.TryParse(fileGuid, out var result))
			{
				try
				{
					SPFile file = val.GetFile(result);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(file.Web.Url);
					stringBuilder.Append('/');
					stringBuilder.Append(file.Url);
					diagramPath = stringBuilder.ToString();
				}
				catch
				{
					SPFile file2 = val.GetFile(result);
					if (file2.Exists)
					{
						fileName = (pageTitle = SPHttpUtility.HtmlEncode(Path.GetFileName(file2.Url)));
					}
					visioWebAccess.DiagramPath = diagramPath;
					visioWebAccess.FileGuid = fileGuid;
					return;
				}
			}
			else
			{
				try
				{
					val3 = val.GetListItem(diagramPath);
					val2 = val3.ParentList;
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append(val3.Web.Url);
					stringBuilder2.Append('/');
					stringBuilder2.Append(val3.Url);
					diagramPath = stringBuilder2.ToString();
				}
				catch
				{
					SPFile file3 = val.GetFile(diagramPath);
					if (file3.Exists)
					{
						fileName = (pageTitle = SPHttpUtility.HtmlEncode(Path.GetFileName(diagramPath)));
					}
					visioWebAccess.DiagramPath = diagramPath;
					return;
				}
			}
		}
		else if (!string.IsNullOrEmpty(diagramPath))
		{
			try
			{
				val3 = val.GetListItem(diagramPath);
				val2 = val3.ParentList;
				StringBuilder stringBuilder3 = new StringBuilder();
				stringBuilder3.Append(val3.Web.Url);
				stringBuilder3.Append('/');
				stringBuilder3.Append(val3.Url);
				diagramPath = stringBuilder3.ToString();
			}
			catch
			{
				SPFile file4 = val.GetFile(diagramPath);
				if (file4.Exists)
				{
					fileName = (pageTitle = SPHttpUtility.HtmlEncode(Path.GetFileName(diagramPath)));
				}
				visioWebAccess.DiagramPath = diagramPath;
				return;
			}
		}
		bool flag = true;
		if (string.IsNullOrEmpty(diagramPath) && !string.IsNullOrEmpty(fileUrl))
		{
			diagramPath = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { val.Url, fileUrl });
			SPFile file5 = val.GetFile(diagramPath);
			if (!file5.Exists)
			{
				flag = false;
			}
		}
		if (string.IsNullOrEmpty(diagramPath) && !string.IsNullOrEmpty(listGuid) && !string.IsNullOrEmpty(itemId))
		{
			val2 = val.Lists.GetList(new Guid(listGuid), false);
			val3 = val2.GetItemById(Convert.ToInt32(itemId, CultureInfo.InvariantCulture));
			fileGuid = val3.UniqueId.ToString();
			StringBuilder stringBuilder4 = new StringBuilder();
			stringBuilder4.Append(val3.Web.Url);
			stringBuilder4.Append('/');
			stringBuilder4.Append(val3.Url);
			diagramPath = stringBuilder4.ToString();
		}
		visioWebAccess.DiagramPath = diagramPath;
		visioWebAccess.FileGuid = fileGuid;
		SPFile val4 = null;
		if (!string.IsNullOrEmpty(fileGuid))
		{
			if (Guid.TryParse(fileGuid, out var result2))
			{
				val4 = val.GetFile(result2);
			}
		}
		else if (!string.IsNullOrEmpty(diagramPath))
		{
			val4 = val.GetFile(diagramPath);
		}
		if (val4 != null && val4.Exists)
		{
			if (ShouldRouteToVisioOnline(val4))
			{
				string wOPIFrameUrl = val4.GetWOPIFrameUrl((SPWOPIFrameAction)3);
				if (!string.IsNullOrEmpty(wOPIFrameUrl))
				{
					ULS.SendTraceTag(19011397u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "WOPI Url Path {0}", wOPIFrameUrl);
					SPUtility.Redirect(wOPIFrameUrl, (SPRedirectFlags)2, HttpContext.Current);
				}
				else
				{
					ULS.SendTraceTag(19011398u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "WOPI Url Path is NULL");
				}
			}
			SPFolder val5 = null;
			val5 = val4.ParentFolder;
			if (val5 != null)
			{
				visioWebAccess.ListPath = val5.ServerRelativeUrl;
			}
			else
			{
				visioWebAccess.ListPath = ((val2 != null) ? val2.DefaultViewUrl : string.Empty);
			}
		}
		if (flag)
		{
			fileName = SPHttpUtility.HtmlEncode(Path.GetFileName(diagramPath));
		}
		if (val2 != null)
		{
			string hostName = val2.ParentWeb.Site.HostName;
			string title = val2.Title;
			if (!string.IsNullOrEmpty(title))
			{
				pageTitle = string.Format(CultureInfo.InvariantCulture, "{0} - {1} - {2}", new object[3] { fileName, title, hostName });
			}
			else
			{
				pageTitle = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { fileName, hostName });
			}
		}
		ULS.SendTraceTag(4285475u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "[Telemetry] File Open Request. TenantId = {0} and FileId = {1}", val.Site.HostName, HttpUtility.UrlPathEncode(diagramPath));
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		List<string> list = (List<string>)HttpContext.Current.Items["sp-ScriptLinkValues"];
		if (list != null)
		{
			List<string> list2 = new List<string>(list.Count);
			foreach (string item in list)
			{
				list2.Add(string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">logScriptLoadTime(\"Loading: {1}\");</script>\r\n{0}\r\n<script type=\"text/javascript\">logScriptLoadTime(\"Complete:\");</script>\r\n", new object[2]
				{
					item,
					SPHttpUtility.EcmaScriptStringLiteralEncode(item)
				}));
			}
			HttpContext.Current.Items["sp-ScriptLinkValues"] = list2;
		}
		base.OnLoadComplete(e);
	}

	private IVwaControl FindVwaControl()
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			return (IVwaControl)Page.Master.FindControl("ctl00$PlaceHolderMain$VisioWebAccess");
		}
		return (IVwaControl)Page.FindControl("ctl00_PlaceHolderMain_VisioWebAccess");
	}

	private string ParseQueryStringParameterHelper(string parameterName)
	{
		string result;
		if ((result = Page.Request.QueryString[parameterName]) != null)
		{
			return result;
		}
		return string.Empty;
	}

	private void ParseQueryStringParameters()
	{
		diagramPath = ParseQueryStringParameterHelper("id");
		fileGuid = ParseQueryStringParameterHelper("DocId");
		listGuid = ParseQueryStringParameterHelper("listguid");
		itemId = ParseQueryStringParameterHelper("itemid");
		fileUrl = ParseQueryStringParameterHelper("fileurl");
		bool result = false;
		if (IsFileGuidSetIncorrectly())
		{
			diagramPath = fileGuid;
			fileGuid = "";
		}
		if (bool.TryParse(ParseQueryStringParameterHelper("LegacyService"), out result))
		{
			QueryStringLegacyServiceValue = result;
		}
		else
		{
			QueryStringLegacyServiceValue = false;
		}
		if (!string.IsNullOrEmpty(fileGuid))
		{
			fileGuid = fileGuid.Substring(1, checked(fileGuid.Length - 2));
		}
	}

	private bool IsFileGuidSetIncorrectly()
	{
		if (!string.IsNullOrEmpty(fileGuid))
		{
			return checked(fileGuid.Substring(fileGuid.Length - 5, 5) == ".vsdx" || fileGuid.Substring(fileGuid.Length - 5, 5) == ".vsdm" || fileGuid.Substring(fileGuid.Length - 4, 4) == ".vdw");
		}
		return false;
	}

	private bool ShouldRouteToVisioOnline(SPFile spfile)
	{
		string extension = Path.GetExtension(spfile.Name);
		if (!string.IsNullOrEmpty(extension) && extension.Equals(".VDW", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (QueryStringLegacyServiceValue)
		{
			return false;
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisableVisioOnlineForOptOutTenants))
		{
			return false;
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableVisioOnlineForOptinTenants))
		{
			return true;
		}
		return false;
	}
}
