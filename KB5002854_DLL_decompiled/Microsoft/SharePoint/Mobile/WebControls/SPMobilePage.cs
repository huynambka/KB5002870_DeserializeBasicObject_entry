using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SPMobilePage : LayoutsPageBase
{
	private sealed class StringTable
	{
		private readonly Dictionary<string, string> m_table = new Dictionary<string, string>();

		public void Add(string key, string value)
		{
			lock (this)
			{
				m_table.Add(key.ToUpperInvariant(), value);
			}
		}

		public bool TryGetValue(string key, out string value)
		{
			return m_table.TryGetValue(key.ToUpperInvariant(), out value);
		}
	}

	private const string TAG_Mobile = "MobilePage";

	private const string ATTR_Name = "Name";

	private const string ATTR_FCCNormalPage = "FCCNormalName";

	private const string MobilePageSetting = "mredirection.xml";

	private const string MobileContempCookieName = "mSP_contemp";

	protected HtmlGenericControl defaultHtml;

	private IDictionary m_hiddenVariables;

	private bool m_fAdvancedView = true;

	private bool m_fFuncationCapabilityCheck = true;

	private FCCheckControl m_fccControl;

	private static readonly StringTable s_redirectionTable = LoadRedirectionTable();

	protected SPMobileForm defaultform;

	private bool m_IsScriptOnDemandActive;

	public IDictionary HiddenVariables
	{
		get
		{
			if (m_hiddenVariables == null)
			{
				return m_hiddenVariables = new Hashtable();
			}
			return null;
		}
	}

	public override RequestResources RequestResources => RequestResources.WebProperties | RequestResources.Features | RequestResources.NavigationStructure | RequestResources.List;

	protected override SPBasePermissions RightsRequired => SPBasePermissions.ViewFormPages;

	protected override bool AllowAnonymousAccess => true;

	public SPMobilePage()
	{
		m_fccControl = new FCCheckControl("../msp_fcc.js", "mSP_contemp");
	}

	private static StringTable LoadRedirectionTable()
	{
		StringTable stringTable = new StringTable();
		XmlDocument xmlDocument = SPMobileUtility.LoadMobileDocViewerXml(SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\mredirection.xml");
		foreach (XmlNode item in xmlDocument.DocumentElement)
		{
			if (item.Attributes != null && item.Attributes.Count > 0 && item.Name == "MobilePage")
			{
				string xmlValue = SPMobileUtility.GetXmlValue(item, "Name");
				string xmlValue2 = SPMobileUtility.GetXmlValue(item, "FCCNormalName");
				if (!string.IsNullOrEmpty(xmlValue) && !string.IsNullOrEmpty(xmlValue2))
				{
					stringTable.Add(xmlValue, xmlValue2);
				}
			}
		}
		return stringTable;
	}

	public void ActivateScriptOnDemandSupport()
	{
		if (!m_IsScriptOnDemandActive)
		{
			m_IsScriptOnDemandActive = true;
			CssRegistration.Register("Themable/corev15.css", enableTheming: false);
			base.Header.Controls.Add(new ScriptLink
			{
				Language = "javascript",
				Name = "core.js",
				Localizable = false,
				Defer = true
			});
			base.Header.Controls.Add(new CustomJSUrl());
			base.Header.Controls.Add(new SoapDiscoveryLink());
		}
	}

	private void IncrementSQMContempPage()
	{
		string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(absolutePath);
		if (!string.IsNullOrEmpty(fileNameWithoutExtension))
		{
			switch (fileNameWithoutExtension.ToUpperInvariant())
			{
			case "MBLWPA":
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_MBLWPA);
				break;
			case "MBLWIKIA":
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_MBLWIKIA);
				break;
			case "MBLLISTSA":
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_MBLLISTSA);
				break;
			case "DISPFORMA":
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_DISPFORMA);
				break;
			case "EDITFORMA":
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_EDITFORMA);
				break;
			case "NEWFORMA":
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_NEWFORMA);
				break;
			}
		}
	}

	private void IncrementSQMViewListType(SPContext context)
	{
		if (context != null)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_VIEWA);
			if (context.List.BaseTemplate == SPListTemplateType.DocumentLibrary)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_DOCLIBVIEWS);
			}
		}
	}

	private string GetNormalViewUrl()
	{
		string text = SPAlternateUrl.ContextUri.AbsolutePath;
		int num = text.LastIndexOf('/');
		if (num != -1)
		{
			text = text.Substring(num + 1);
		}
		if (!s_redirectionTable.TryGetValue(text, out var value))
		{
			return SPMobileUtility.GetApplicationPath() + "default.aspx";
		}
		if (base.Request.QueryString.Count != 0)
		{
			return SPMobileUtility.GetApplicationPath() + value + "?" + base.Request.QueryString.ToString();
		}
		return SPMobileUtility.GetApplicationPath() + value;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPContext context = SPContext.GetContext(Context);
		if (context == null || context.MobileContext == null)
		{
			return;
		}
		SPMobileContext mobileContext = context.MobileContext;
		if (string.IsNullOrEmpty(SPMobileUtility.GetErrorMessage(Context)) && (mobileContext.IsView || mobileContext.IsForm))
		{
			if (context.List == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ListGone"));
			}
			SPView sPView = null;
			if (mobileContext.ViewId != Guid.Empty)
			{
				if (mobileContext.View != null && SPMobileUtility.IsValidViewForMobile(mobileContext.View))
				{
					sPView = mobileContext.View;
				}
				else
				{
					base.Server.ClearError();
					Context.ClearError();
					string text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileViewNotSupported");
					SPMobileUtility.SetErrorMessage(Context, text);
					try
					{
						base.Response.Clear();
						base.Server.Transfer("mblnotification.aspx");
					}
					catch (HttpException)
					{
						base.Response.Clear();
						SPHttpUtility.HtmlEncode(text, base.Response.Output);
						Context.ApplicationInstance.CompleteRequest();
					}
				}
			}
			else
			{
				sPView = SPMobileUtility.GetMobileViewFromList(context.List, context);
			}
			if (sPView == null || !sPView.MobileView)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MobileViewNotEnabled_15"));
			}
		}
		UpdateSqmDatapoints(context);
		mobileContext.RefreshCachedLists(context.Web);
		if (RightsRequired != SPBasePermissions.EmptyMask)
		{
			context.Web.CheckPermissions(RightsRequired);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		if (m_fFuncationCapabilityCheck)
		{
			string currentUrl = SPMobileUtility.GetCurrentUrl();
			string normalViewUrl = GetNormalViewUrl();
			PageTypes pageType = ((!m_fAdvancedView) ? PageTypes.NormalViewPage : PageTypes.AdvancedViewPage);
			m_fccControl.DoFCCheck(Context.Request, Context.Response, pageType, normalViewUrl, currentUrl);
			SPMobileUtility.FCCheckResultProcess(m_fccControl, Page, Context);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.SuppressDelta = true;
		base.RequiresMasterInfo = false;
		base.OnPreInit(e);
		if (SPControl.GetContextWeb(Context) == null)
		{
			SPUtilityInternal.Send404(Context);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (m_IsScriptOnDemandActive)
		{
			ScriptManager current = ScriptManager.GetCurrent(Page);
			if (current == null && Page.Form != null)
			{
				Page.Form.Controls.Add(new ScriptManager());
			}
		}
		Page.Controls.AddAt(0, new LiteralControl("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">"));
		if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue") == "rtl" && defaultHtml != null)
		{
			defaultHtml.Attributes.Add("dir", "rtl");
		}
		if (Page.Header != null)
		{
			base.Header.Controls.Add(new CssLink());
			Page.Header.Controls.Add(new LiteralControl("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">"));
			CssRegistration.Register("/" + SPUtility.ContextLayoutsFolder + "/styles/msp_common.css");
			ScriptLink.RegisterScriptAfterUI(this, Page, "msp_common.js", localizable: false, defer: false);
			if (!SPMobileUtility.IsMobileShellNavBarEnabled())
			{
				SPMobileUtility.RegisterV1AppBarFiles(this, Page);
				ScriptLink.RegisterScriptAfterUI(this, Page, "touchappstrings.js", localizable: true, defer: false);
			}
			ScriptLink.SharePointClientJs_Register(Page);
			if (Page.FindControl("ID_Adv_MobilePageMenu_SwitchToPCViewLink") is SPMobileComponent sPMobileComponent)
			{
				sPMobileComponent.Visible = false;
			}
			if (Page.FindControl("ID_Adv_MobilePageMenu_MobileLogoutLink") is SPMobileComponent sPMobileComponent2)
			{
				sPMobileComponent2.Visible = false;
			}
			Page.Header.Controls.Add(new LiteralControl("<style type=\"text/css\">\n<!--\nBody{Font-family:\"Segoe UI\",Helvetica,\"S60 Sans\",\"BBAlpha Sans\",Droid,Tahoma,Arial;}\n-->\n</style>"));
		}
	}

	private void UpdateSqmDatapoints(SPContext context)
	{
		if (context != null && context.MobileContext != null && !base.IsPostBack)
		{
			PAGETYPE pageType = context.MobileContext.PageType;
			if (pageType == PAGETYPE.PAGE_VIEW)
			{
				IncrementSQMViewListType(context);
			}
			else
			{
				IncrementSQMContempPage();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnError(EventArgs e)
	{
		Exception lastError = base.Server.GetLastError();
		if (lastError == null)
		{
			return;
		}
		HandleAccessDenied(lastError);
		base.Server.ClearError();
		Context.ClearError();
		string errorMessage = SPMobileUtility.GetErrorMessage(Context);
		if (string.IsNullOrEmpty(errorMessage))
		{
			string text = lastError.Message;
			if (lastError is FileNotFoundException || lastError is DirectoryNotFoundException)
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound");
			}
			SPMobileUtility.SetErrorMessage(Context, text);
			try
			{
				base.Response.Clear();
				base.Server.Transfer(SPMobileUtility.GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel));
				return;
			}
			catch (HttpException)
			{
				base.Response.Clear();
				SPHttpUtility.HtmlEncode(text, base.Response.Output);
				Context.ApplicationInstance.CompleteRequest();
				return;
			}
		}
		base.Response.Clear();
		SPHttpUtility.HtmlEncode(errorMessage, base.Response.Output);
		Context.ApplicationInstance.CompleteRequest();
	}

	private void HandleAccessDenied(Exception ex)
	{
		if (ex is COMException { ErrorCode: -2147024891 })
		{
			SPUtility.HandleAccessDenied(ex);
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
