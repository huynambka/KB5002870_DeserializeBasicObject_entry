using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SmtMainPage : BasePublishingPage, ICallbackEventHandler
{
	private const string SetResizeValueScript = "\n\tdocument.forms[0].elements['{0}'].value = '{1}';";

	private const string ToggleViewRelatedScript = "\n\t{0}();";

	private const string ScriptId = "ViewRelatedToggleScriptID";

	private const char IdSeperator = ',';

	private const string SmtHiddenRelatedContextField = "VRMode";

	private const string ParseAndReplaceTreeNodeIdScript = "var SmtGlobalIDArray = new Array();\r\n   function Smt_BuildIdArray() \r\n   {\r\n     var a_tags = document.body.getElementsByTagName(\"a\"); \r\n     for(var i=0; i<a_tags.length; i++) \r\n      {\r\n        var smtId = a_tags[i].getAttribute(\"__smtNodeId\"); \r\n        if(smtId != null && smtId.length > 0)\r\n        { \r\n          if(SmtGlobalIDArray[smtId] == null) SmtGlobalIDArray[smtId] = a_tags[i].id;\r\n        } \r\n     } \r\n   }\r\n    function Smt_GetMenuFromClientId(smtId) \r\n   {\r\n     var clientId =  SmtGlobalIDArray[smtId];\r\n     if(clientId == null){ Smt_BuildIdArray();\r\n      clientId =  SmtGlobalIDArray[smtId];\r\n     }\r\n     return document.getElementById(clientId);\r\n   }\r\n ";

	private const string SmtStyleLinkTagFormat = "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}/styles/SiteManagerCustomStyles.css\" />";

	private const string SmtStyleLinkTagFormatV15 = "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}/styles/corev15.css\" />";

	private const string SmtMuiSelectorScript = "function OnSelectionChange(value)\r\n{\r\n    var today = new Date();\r\n    var oneYear = new Date(today.getTime() + 365 * 24 * 60 * 60 * 1000);\r\n    var url = window.location.href;\r\n    document.cookie = 'lcid=' + value + ';path=/;expires=' + oneYear.toGMTString();\r\n    window.location.href = url;\r\n}\r\n";

	private const string NominateListCallbackFnFormat = "function ReceiveNominationResult(result)\r\n                {{\r\n\t                if(result == '' || result == null)\r\n\t                {{\r\n\t                    alert('{0}');\r\n\t                }}   \r\n\t                else if(result == \"InvalidArgument\")\r\n\t                {{\r\n\t                    alert('{1}')\r\n\t                }}\r\n\t                else if(result.indexOf(\"http\") == 0)\r\n\t                {{\t    \r\n\t                    window.location = result;\r\n\t                }}\r\n\t                else\r\n\t                {{\r\n\t                    alert('{2}');\r\n\t                }}\r\n                }}";

	private DateTime startSmtPageTime = DateTime.Now;

	private SmtContextManager smtContextManager = new SmtContextManager();

	private SMTreeView treeView1;

	private static readonly SPBasePermissions requiredRightsMask = (SPBasePermissions)67108864;

	protected PageError pageErrorControl;

	private SMObjectList objectList1;

	private SMObjectList objectList2;

	protected SPPageStatusSetter pageStatus;

	protected SmtImageButton sourceLink;

	private bool isViewRelatedMode;

	protected Toolbar smtToolbar1;

	protected Toolbar smtToolbar2;

	protected Label headerText1;

	protected Label headerText2;

	private ViewHeader viewheader1;

	private SPGridViewPager pager1;

	private ViewHeader viewheader2;

	private SPGridViewPager pager2;

	private ParameterCollection querysettings;

	protected SmtDropDownList smtDropDown1;

	protected SmtDropDownList smtDropDown2;

	private string operationResult;

	public static SPBasePermissions RequiredRightsMask => requiredRightsMask;

	protected override SPBasePermissions RightsRequired => RequiredRightsMask;

	protected SMObjectList ObjectList1
	{
		get
		{
			return objectList1;
		}
		set
		{
			objectList1 = value;
		}
	}

	protected SMObjectList ObjectList2
	{
		get
		{
			return objectList2;
		}
		set
		{
			objectList2 = value;
		}
	}

	protected SMTreeView TreeView1
	{
		get
		{
			return treeView1;
		}
		set
		{
			treeView1 = value;
		}
	}

	protected string SourceUrl
	{
		get
		{
			return ((Control)(object)this).ViewState["GoBackLink"] as string;
		}
		set
		{
			if (value != null && value.Contains("{WebUrl}"))
			{
				string newValue = CommonUtilities.EnsureEndsWithPathSeparator(SPContext.Current.Web.Url);
				string text = value.Replace("{WebUrl}", newValue);
				value = text;
			}
			((Control)(object)this).ViewState["GoBackLink"] = value;
		}
	}

	protected string SourceWebTitle
	{
		get
		{
			return ((Control)(object)this).ViewState["SourceTitle"] as string;
		}
		set
		{
			((Control)(object)this).ViewState["SourceTitle"] = value;
		}
	}

	public static string CurrentWebContext => SPContext.GetContext(HttpContext.Current).Web.ServerRelativeUrl;

	public static string SmtRegisterCurrentThreadCultureStyle => string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}/styles/SiteManagerCustomStyles.css\" />", new object[1] { SPUtility.GetWebLayoutsFolder(SPContext.GetContext(HttpContext.Current).Web) + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) });

	public static string SmtRegisterCoreV15CultureStyle => string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}/styles/corev15.css\" />", new object[1] { SPUtility.GetWebLayoutsFolder(SPContext.GetContext(HttpContext.Current).Web) + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) });

	public string CurrentSmtObjectContext => smtContextManager.CurrentSmtContext;

	protected static bool IsCurrentUserSiteAdmin => SPContext.Current.Web.UserIsSiteAdmin;

	public string EncodedCurrentContextWebTitle => SPHttpUtility.HtmlEncode(TreeView1.WebTitle);

	internal bool IsViewRelatedMode
	{
		get
		{
			return isViewRelatedMode;
		}
		set
		{
			isViewRelatedMode = value;
		}
	}

	internal Control EcbNamingContainer => ObjectList1.NamingContainer;

	internal Toolbar SmtToolBar1 => smtToolbar1;

	internal Toolbar SmtToolBar2 => smtToolbar2;

	internal Label HeaderText1 => headerText1;

	internal Label HeaderText2 => headerText2;

	internal string ViewRelatedContext
	{
		get
		{
			return objectList2.SmtContext;
		}
		set
		{
			ObjectList2.SmtContext = value;
			if (string.IsNullOrEmpty(ObjectList2.SmtContext))
			{
				HeaderText2.Text = SPHttpUtility.NoEncode(string.Empty);
				return;
			}
			if (!ObjectList2.IsConfigured)
			{
				ObjectList2.Configure();
			}
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(value);
			HeaderText2.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("RelatedViewTitle", objectSerializer.Title));
		}
	}

	public ViewHeader ViewHeader1
	{
		get
		{
			return viewheader1;
		}
		set
		{
			viewheader1 = value;
		}
	}

	protected SPGridViewPager GridViewPager1
	{
		get
		{
			return pager1;
		}
		set
		{
			pager1 = value;
		}
	}

	public ViewHeader ViewHeader2
	{
		get
		{
			return viewheader2;
		}
		set
		{
			viewheader2 = value;
		}
	}

	protected SPGridViewPager GridViewPager2
	{
		get
		{
			return pager2;
		}
		set
		{
			pager2 = value;
		}
	}

	internal ParameterCollection QueryStringSettings
	{
		get
		{
			if (querysettings == null)
			{
				querysettings = new ParameterCollection();
			}
			return querysettings;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		ULS.SendTraceTag(828995897u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMCmsSiteManager.OnInit");
		if (IsWexSiteManagerDeprecationEnabled() && !IsCurrentUserSiteAdmin)
		{
			ULS.SendTraceTag(35992217u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMCmsSiteManager.OnInit - Transfering to error page as SiteManager.aspx access deprecated");
			SPUtility.TransferToErrorPage(Resources.GetString("SiteManagerDeprecationAccessDeniedText"));
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((Control)(object)ViewHeader2).Visible = false;
		registerForEvents();
		initializePageControls();
		QueryStringSettings.Add(new QueryStringParameter("sort", TypeCode.String, "sort"));
		QueryStringSettings.Add(new QueryStringParameter("dir", TypeCode.String, "dir"));
		QueryStringSettings.Add(new QueryStringParameter("pgsz", TypeCode.Int32, "pgsz"));
		QueryStringSettings.Add(new QueryStringParameter("pgidx", TypeCode.Int32, "pgidx"));
		QueryStringSettings.Add(new QueryStringParameter("lvn", TypeCode.String, "lvn"));
		QueryStringSettings.Add(new QueryStringParameter("vr", TypeCode.String, "lvn"));
		QueryStringSettings.Add(new QueryStringParameter("lro", TypeCode.String, "lro"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("sort", ObjectList1.ID, "SortExpression"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("dir", ObjectList1.ID, "SortDirection"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("pgsz", ObjectList1.ID, "PageSize"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("pgidx", ObjectList1.ID, "PageIndex"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("vrmode", ObjectList1.ID, "IsParentPageInRelatedMode"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("vr", ObjectList1.ID, "SmtContext"));
		ObjectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("rptmode", ObjectList1.ID, "CurrentQueryId"));
		objectList1.SmtContextManager.InternalSettings.Add(new SmtControlParameter("lvn", ObjectList1.ID, "ListViewName"));
		ObjectList1.SmtContextManager.InternalSettings.ControlToApply = ObjectList1;
		ObjectList1.SmtContextManager.ContextSensitiveSettings.Add("sort");
		ObjectList1.SmtContextManager.ContextSensitiveSettings.Add("dir");
		ObjectList1.SmtContextManager.ContextSensitiveSettings.Add("pgidx");
		ObjectList1.SmtContextManager.ContextSensitiveSettings.Add("vr");
		ObjectList1.SmtContextManager.ContextSensitiveSettings.Add("lvn");
		ObjectList1.ObjectToolbar = SmtToolBar1;
		ObjectList2.ObjectToolbar = SmtToolBar2;
	}

	internal static bool IsWexSiteManagerDeprecationEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSiteManagerDeprecation);
	}

	protected override void OnInitComplete(EventArgs e)
	{
		((Page)(object)this).OnInitComplete(e);
		foreach (ListItem item in smtDropDown1.ItemCollection)
		{
			int num = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture);
			if (num > SMObjectList.MaxPageSize)
			{
				item.Value = Convert.ToString(SMObjectList.MaxPageSize, CultureInfo.InvariantCulture);
				item.Text = Convert.ToString(SMObjectList.MaxPageSize, CultureInfo.InvariantCulture);
			}
		}
		foreach (ListItem item2 in smtDropDown2.ItemCollection)
		{
			int num2 = Convert.ToInt32(item2.Value, CultureInfo.InvariantCulture);
			if (num2 > SMObjectList.MaxPageSize)
			{
				item2.Value = Convert.ToString(SMObjectList.MaxPageSize, CultureInfo.InvariantCulture);
				item2.Text = Convert.ToString(SMObjectList.MaxPageSize, CultureInfo.InvariantCulture);
			}
		}
		ObjectSerializer.LogElapsedTime("SmtMainPage.OnInitComplete - accumulated", startSmtPageTime);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(828995937u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtMainPage.OnLoad");
		base.OnLoad(e);
		if (!SPKillSwitch.IsActivated(new Guid("{2b4ab6ad-0b1a-49f8-8f71-b530dbb63e71}"), "2/15/2018", "UserEngagement for Site Manager"))
		{
			SPUserEngagement.WriteLog("SiteManager.aspx", (Dictionary<string, object>)null);
		}
		if (IsWexSiteManagerDeprecationEnabled() && pageStatus != null)
		{
			pageStatus.AddStatus("", Resources.GetString("SiteManagerDeprecationAdminText"), (SPPageStatusColor)2);
		}
		if (!((Page)(object)this).IsPostBack)
		{
			ULS.SendTraceTag(3539554u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Site Manager: OnLoad when not PostBack");
			QueryStringSettings.UpdateValues(HttpContext.Current, objectList1);
			IOrderedDictionary values = QueryStringSettings.GetValues(HttpContext.Current, ObjectList1);
			ObjectList1.LROContext = (string)values["lro"];
			if (!string.IsNullOrEmpty(ObjectList1.LROContext))
			{
				ObjectList1.IsErrorReportingState = true;
			}
		}
		else if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		TreeView1.NodeWrap = false;
		loadValues();
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override void OnLoadComplete(EventArgs e)
	{
		ULS.SendTraceTag(828995938u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtMainPage.OnLoadComplete");
		((LayoutsPageBase)this).OnLoadComplete(e);
		objectList1.ShowWebFolders = treeView1.ShowWebFolders;
		objectList1.ShowWebLists = treeView1.ShowWebLists;
		objectList1.ShowHiddenLists = treeView1.ShowHiddenLists;
		objectList1.ShowListFolders = treeView1.ShowListFolders;
		SetupViewHeader1();
		SetupViewHeader2();
		if (ObjectSerializer.IsListContext(CurrentSmtObjectContext))
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(CurrentSmtObjectContext);
			if (objectSerializer.List.IsThrottled && !SPContext.Current.Site.WebApplication.CurrentUserIgnoreThrottle())
			{
				pageErrorControl.Visible = true;
				pageErrorControl.EncodedErrorText = SPHttpUtility.NoEncode(Resources.GetFormattedString("SiteMgrLargeListScopeDetected", SPHttpUtility.UrlPathEncode(SmtUrlGenerator.GetNavLink(objectSerializer), false)));
			}
		}
		ObjectSerializer.LogElapsedTime("SmtMainPage.OnLoadComplete - accumulated", startSmtPageTime);
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		((Page)(object)this).OnPreRenderComplete(e);
		ObjectSerializer.LogElapsedTime("SmtMainPage.OnPreRenderComplete - accumulated", startSmtPageTime);
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)(object)this).OnUnload(e);
		if (ULS.ShouldTrace(ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose))
		{
			object[] data = new object[2]
			{
				ObjectSerializer.CacheCount,
				ObjectSerializer.CacheReport
			};
			ULS.SendTraceTag(913273711u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtMainPage.OnUnload - Cache Report: size={0} {1}", data);
		}
		ObjectSerializer.ClearCache();
		ObjectSerializer.LogElapsedTime("SmtMainPage.OnUnLoad - accumulated", startSmtPageTime);
	}

	internal void SetupViewHeader1()
	{
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(ObjectList1.SmtContext);
		AddDeleteOrRecycleHiddenField(objectSerializer);
		if (ObjectList1.IsReportsViewSelected)
		{
			if (ObjectList1.SmtQueryParameters != null)
			{
				string stringFromResourceFileIfExists = SiteManagerUtils.GetStringFromResourceFileIfExists(ObjectList1.SmtQueryParameters.QueryTitle);
				HeaderText1.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("SmtReportHeader", stringFromResourceFileIfExists, objectSerializer.Title));
			}
		}
		else if ((objectSerializer.Type == "SPList" || objectSerializer.Type == "SPFolder") && !string.IsNullOrEmpty(ObjectList1.ListViewName))
		{
			HeaderText1.Text = SPHttpUtility.HtmlEncode(objectSerializer.Title + " - " + ObjectList1.ListViewName);
		}
		else
		{
			HeaderText1.Text = SPHttpUtility.HtmlEncode(objectSerializer.Title);
		}
		IOrderedDictionary orderedDictionary = null;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			QueryStringSettings.UpdateValues(HttpContext.Current, (Control)(object)this);
			orderedDictionary = QueryStringSettings.GetValues(HttpContext.Current, ObjectList1);
			int num = 0;
			try
			{
				num = Convert.ToInt32(orderedDictionary["pgsz"], CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(943289462u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtMainPage.SetupViewHeader1: Invalid page size in query parm: {0}", num);
				num = -1;
			}
			catch (OverflowException)
			{
				ULS.SendTraceTag(943289463u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtMainPage.SetupViewHeader1: Invalid page size in query parm: {0}", num);
				num = -1;
			}
			if (num > 0)
			{
				ObjectList1.PageSize = num;
				smtDropDown1.SelectedValue = Convert.ToString(num, CultureInfo.InvariantCulture);
				smtDropDown1.Text = Convert.ToString(num, CultureInfo.InvariantCulture);
			}
			else
			{
				ObjectList1.PageSize = Convert.ToInt32(smtDropDown1.SelectedValue, CultureInfo.CurrentCulture);
			}
		}
		GridViewPager1.GridViewId = ((Control)(object)ObjectList1.ObjectGridView).ID;
	}

	internal void AddDeleteOrRecycleHiddenField(ObjectSerializer smo)
	{
		SPSite site = smo.Site;
		string text = Resources.GetString("SmtDeleteMessage");
		if (smo.Type switch
		{
			"SPList" => true, 
			"SPListItem" => true, 
			"SPFolder" => true, 
			"SPFile" => true, 
			_ => false, 
		} && site.WebApplication.RecycleBinEnabled)
		{
			text = SPHttpUtility.HtmlEncode(Resources.GetString("SmtRecycleMessage"));
		}
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "SmtDeleteOrRecycle", text);
	}

	internal void SetupViewHeader2()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			ObjectList2.PageSize = Convert.ToInt32(smtDropDown2.SelectedValue, CultureInfo.CurrentCulture);
		}
		((Control)(object)ViewHeader2).Visible = isViewRelatedMode;
		HeaderText2.Visible = isViewRelatedMode;
		if (isViewRelatedMode)
		{
			GridViewPager2.GridViewId = ((Control)(object)ObjectList2.ObjectGridView).ID;
		}
	}

	private void loadValues()
	{
		//IL_0154: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		CssRegistration.Register("SiteManagerCustomStyles.css");
		if (!((Page)(object)this).IsPostBack && ((Page)(object)this).Request.QueryString != null)
		{
			if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["vrmode"]) && ((Page)(object)this).Request.QueryString["vrmode"] == "True")
			{
				ObjectList2.SmtContext = ((Page)(object)this).Request.QueryString["vr"];
				IsViewRelatedMode = true;
			}
			if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["rptmode"]))
			{
				ObjectList1.CurrentQueryId = ((Page)(object)this).Request.QueryString["rptmode"];
			}
			SourceUrl = ((Page)(object)this).Request.QueryString["Source"];
			if (!string.IsNullOrEmpty(SourceUrl))
			{
				SPWeb val = null;
				SPSite val2 = null;
				string text = SourceUrl;
				try
				{
					if (Uri.IsWellFormedUriString(SourceUrl, UriKind.Relative))
					{
						text = SPContext.Current.Site.MakeFullUrl(SourceUrl);
					}
					val2 = new SPSite(text);
					if (val2 != null && SPSite.Exists(new Uri(val2.Url)))
					{
						val = val2.OpenWeb();
						SourceWebTitle = val.Title;
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(929459257u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtMainPage.loadValues - encountered SPException '{0}' trying to objectify Source '{1}'", ((Exception)(object)ex2).Message, SourceUrl);
				}
				catch (FormatException ex3)
				{
					ULS.SendTraceTag(929459297u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtMainPage.loadValues - encountered exception '{0}' trying to objectify Source '{1}'", ex3.Message, SourceUrl);
				}
				catch (FileNotFoundException ex4)
				{
					ULS.SendTraceTag(929459298u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SmtMainPage.loadValues - encountered exception '{0}' trying to objectify Source '{1}'", ex4.Message, SourceUrl);
				}
				finally
				{
					if (val == null || val.ServerRelativeUrl == null)
					{
						SourceUrl = string.Empty;
					}
					else
					{
						SourceUrl = text;
						val.Close();
					}
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
		}
		else if (((Page)(object)this).IsPostBack && ((Page)(object)this).Request.Form != null && ((Page)(object)this).Request.Form["VRMode"] != null)
		{
			IsViewRelatedMode = getClientFormData();
		}
		else
		{
			IsViewRelatedMode = false;
		}
		ObjectList2.Visible = IsViewRelatedMode;
		ObjectList2.IsParentPageInRelatedMode = IsViewRelatedMode;
		ObjectList1.IsParentPageInRelatedMode = IsViewRelatedMode;
		if (IsViewRelatedMode)
		{
			ObjectList1.SecondaryPurpose = "SmtViewRelatedSource";
		}
		if (string.IsNullOrEmpty(SourceUrl))
		{
			sourceLink.Visible = false;
			SourceUrl = string.Empty;
		}
		else
		{
			sourceLink.Text = Resources.GetFormattedString("SmtPageSourceLink", SourceWebTitle);
			sourceLink.NavigateUrl = SourceUrl;
		}
		string text2 = "";
		string text3 = ((Page)(object)this).Request.Form["BottomHeight"];
		if (!string.IsNullOrEmpty(text3) && long.TryParse(text3, out var result))
		{
			text2 += string.Format(CultureInfo.InvariantCulture, "\n\tdocument.forms[0].elements['{0}'].value = '{1}';", new object[2] { "BottomHeight", text3 });
		}
		string text4 = ((Page)(object)this).Request.Form["TreeWidth"];
		if (!string.IsNullOrEmpty(text4) && long.TryParse(text4, out result))
		{
			text2 += string.Format(CultureInfo.InvariantCulture, "\n\tdocument.forms[0].elements['{0}'].value = '{1}';", new object[2] { "TreeWidth", text4 });
		}
		text2 = (IsViewRelatedMode ? (text2 + string.Format(CultureInfo.InvariantCulture, "\n\t{0}();", new object[1] { "ShowViewRelated" })) : (text2 + string.Format(CultureInfo.InvariantCulture, "\n\t{0}();", new object[1] { "HideViewRelated" })));
		text2 += "var SmtGlobalIDArray = new Array();\r\n   function Smt_BuildIdArray() \r\n   {\r\n     var a_tags = document.body.getElementsByTagName(\"a\"); \r\n     for(var i=0; i<a_tags.length; i++) \r\n      {\r\n        var smtId = a_tags[i].getAttribute(\"__smtNodeId\"); \r\n        if(smtId != null && smtId.length > 0)\r\n        { \r\n          if(SmtGlobalIDArray[smtId] == null) SmtGlobalIDArray[smtId] = a_tags[i].id;\r\n        } \r\n     } \r\n   }\r\n    function Smt_GetMenuFromClientId(smtId) \r\n   {\r\n     var clientId =  SmtGlobalIDArray[smtId];\r\n     if(clientId == null){ Smt_BuildIdArray();\r\n      clientId =  SmtGlobalIDArray[smtId];\r\n     }\r\n     return document.getElementById(clientId);\r\n   }\r\n ";
		text2 += "function OnSelectionChange(value)\r\n{\r\n    var today = new Date();\r\n    var oneYear = new Date(today.getTime() + 365 * 24 * 60 * 60 * 1000);\r\n    var url = window.location.href;\r\n    document.cookie = 'lcid=' + value + ';path=/;expires=' + oneYear.toGMTString();\r\n    window.location.href = url;\r\n}\r\n";
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "id", "ReceiveNominationResult", null, useAsync: false);
		string text5 = "\n\tfunction NominateList(id) {\n" + callbackEventReference + "\n}\n";
		text2 += text5;
		string text6 = string.Format(CultureInfo.InvariantCulture, "function ReceiveNominationResult(result)\r\n                {{\r\n\t                if(result == '' || result == null)\r\n\t                {{\r\n\t                    alert('{0}');\r\n\t                }}   \r\n\t                else if(result == \"InvalidArgument\")\r\n\t                {{\r\n\t                    alert('{1}')\r\n\t                }}\r\n\t                else if(result.indexOf(\"http\") == 0)\r\n\t                {{\t    \r\n\t                    window.location = result;\r\n\t                }}\r\n\t                else\r\n\t                {{\r\n\t                    alert('{2}');\r\n\t                }}\r\n                }}", new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("VariationsListCreateNoTarget")),
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("VariationsListCreateInvalidList")),
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("VariationsListCreateUnknown"))
		});
		text2 = text2 + "\n\t" + text6;
		registerClientScript("ViewRelatedToggleScriptID", text2);
	}

	private void registerForEvents()
	{
		ULS.SendTraceTag(828995939u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtMainPage.registerForEvents");
		smtDropDown1.SelectedIndexChanged += ViewHeader1PageSizeSelectedIndexChanged;
		smtDropDown2.SelectedIndexChanged += ViewHeader2PageSizeSelectedIndexChanged;
		ObjectList1.GoTo += ObjectList_GoTo;
		ObjectList1.RefreshAfterDelete += ObjectList1_RefreshTreeNode;
		ObjectList1.SetNewRelatedContext += ObjectList1_SetNewRelatedContext;
		ObjectList1.ClearRelatedContext += ObjectList1_ClearRelatedContext;
		treeView1.ContextChanged += TreeView_ContextChanged;
		GridViewPager1.ClickNext += ClearRelatedContext;
		GridViewPager1.ClickPrevious += ClearRelatedContext;
	}

	private bool getClientFormData()
	{
		string text = ((Page)(object)this).Request.Form["VRMode"];
		if (text == null)
		{
			return false;
		}
		string[] array = text.Split(',');
		if (array.Length > 2)
		{
			return false;
		}
		if (array.Length == 2 && !string.IsNullOrEmpty(array[1]))
		{
			ViewRelatedContext = array[1];
		}
		return Convert.ToBoolean(array[0], CultureInfo.InvariantCulture);
	}

	private void initializePageControls()
	{
		TreeView1.SmtContextManager = smtContextManager;
		TreeView1.EcbNamingContainer = EcbNamingContainer;
		ObjectList1.SmtContextManager = smtContextManager;
		ObjectList1.relatedViewDetailsControl = ObjectList2;
		ObjectList1.relatedviewMasterControl = ObjectList1;
		ObjectList2.SmtContextManager = smtContextManager;
		ObjectList2.relatedviewMasterControl = ObjectList1;
		SmtEcbMenu.SetupLroMenuItem(TreeView1);
	}

	private void registerClientScript(string id, string script)
	{
		if (!SPPageContentManager.IsStartupScriptRegistered((Page)(object)this, id))
		{
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), id, script);
		}
	}

	private void TreeView_ContextChanged(object sender, SmtContextChangedEventArgs e)
	{
		ObjectList1.SmtContext = e.SmtContext;
		smtContextManager.CurrentSmtContext = e.SmtContext;
		if (TreeView1.SelectedNode.Value.Equals(e.SmtContext))
		{
			TreeView1.ExpandTreeNode(TreeView1.SelectedNode);
		}
		ClearRelatedContext(this, null);
		if (((Page)(object)this).IsPostBack)
		{
			ObjectList1.IsErrorReportingState = false;
			ObjectList1.LROContext = string.Empty;
		}
	}

	private void ClearRelatedContext(object sender, EventArgs e)
	{
		ViewRelatedContext = string.Empty;
	}

	private void ObjectList_GoTo(object sender, SMGoToEventArgs gotoEventArgs)
	{
		TreeNode treeNode = null;
		switch (gotoEventArgs.Hint)
		{
		case SMGoToEventArgs.Direction.Parent:
			treeNode = TreeView1.SelectedNode.Parent;
			break;
		case SMGoToEventArgs.Direction.Ascend:
		{
			TreeNode currentTreeNode2 = TreeView1.Nodes[0];
			treeNode = TreeView1.TraverseToTreeNode(currentTreeNode2, gotoEventArgs.Target);
			if (treeNode != null)
			{
				TreeNode treeNode2 = TreeView1.TraverseToTreeNode(treeNode, TreeView1.SelectedNode.Value);
				if (treeNode2 == null)
				{
					treeNode = null;
				}
			}
			break;
		}
		case SMGoToEventArgs.Direction.Descend:
			treeNode = TreeView1.TraverseToTreeNode(TreeView1.SelectedNode, gotoEventArgs.Target);
			break;
		case SMGoToEventArgs.Direction.Unknown:
		{
			TreeNode currentTreeNode = TreeView1.Nodes[0];
			treeNode = TreeView1.TraverseToTreeNode(currentTreeNode, gotoEventArgs.Target);
			break;
		}
		}
		if (treeNode != null)
		{
			treeView1.selectContext(treeNode);
		}
		else
		{
			treeView1.selectContext(TreeView1.Nodes[0]);
		}
	}

	private void ObjectList1_RefreshTreeNode(object sender, SMRefreshEventArgs e)
	{
		if (!string.IsNullOrEmpty(e.RefreshNodeId))
		{
			treeView1.RefreshTreeNode(e.RefreshNodeId);
		}
	}

	private void ObjectList1_SetNewRelatedContext(object sender, SMContextEventArgs e)
	{
		if (string.IsNullOrEmpty(ViewRelatedContext))
		{
			ViewRelatedContext = e.ViewRelatedContextId;
		}
	}

	private void ObjectList1_ClearRelatedContext(object sender, EventArgs e)
	{
		ClearRelatedContext(sender, e);
	}

	private void ViewHeader1PageSizeSelectedIndexChanged(object sender, EventArgs e)
	{
		SmtDropDownList smtDropDownList = (SmtDropDownList)sender;
		objectList1.PageSize = Convert.ToInt32(smtDropDownList.SelectedValue, CultureInfo.InvariantCulture);
		ObjectList1.PageIndex = 0;
	}

	private void ViewHeader2PageSizeSelectedIndexChanged(object sender, EventArgs e)
	{
		SmtDropDownList smtDropDownList = (SmtDropDownList)sender;
		objectList2.PageSize = Convert.ToInt32(smtDropDownList.SelectedValue, CultureInfo.InvariantCulture);
		ObjectList2.PageIndex = 0;
	}

	public string GetCallbackResult()
	{
		return operationResult;
	}

	public void RaiseCallbackEvent(string eventArgument)
	{
		operationResult = "Unknown";
		if (string.IsNullOrEmpty(eventArgument))
		{
			operationResult = "InvalidArgument";
			return;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(eventArgument);
		if (objectSerializer.Type != "SPList")
		{
			operationResult = "InvalidArgument";
			return;
		}
		PublishingWeb parentArea = PublishingWeb.GetPublishingWeb(objectSerializer.Web);
		if (parentArea == null || !parentArea.IsMarkedAsInVariationSourceHierarchy)
		{
			operationResult = "InvalidArgument";
			return;
		}
		SPList listToNominate = objectSerializer.List;
		if (!MultiLingualResourceList.IsMultiLingualResource(listToNominate))
		{
			MultiLingualResourceList.NominateResource(listToNominate, updateRootFolder: true);
		}
		SPUtility.ValidateFormDigest();
		CommonUtilities.RunWithElevatedSiteAndWebEx(SPContext.Current.Site, objectSerializer.Web, allowUnsafeUpdates: true, isImpersonationStateCheckBypassed: false, delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
		{
			operationResult = null;
			MultiLingualResourceList sourceList = new MultiLingualResourceList(listToNominate);
			if (VariationWorkItemHelper.EnqueueWorkItemsForList(elevatedSite, elevatedWeb, sourceList))
			{
				string text = SiteAdminUrls.GetUrl(SiteAdminPages.SiteManager, parentArea.Web);
				if (!string.IsNullOrEmpty(SourceUrl))
				{
					text = text + "?Source=" + SourceUrl;
				}
				operationResult = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(parentArea.Web), string.Format(CultureInfo.InvariantCulture, SubmitVariationsPage.submitVariationsPageUrl, new object[3]
				{
					SPHttpUtility.UrlKeyValueEncode(text),
					SPHttpUtility.UrlKeyValueEncode(SubmitVariationsPage.submitVariationTypeCreateList),
					SPHttpUtility.UrlKeyValueEncode(listToNominate.Title)
				}));
			}
		});
	}
}
