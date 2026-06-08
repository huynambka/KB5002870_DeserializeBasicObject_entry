using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MyLinksRibbon : WebControl, ICallbackEventHandler
{
	protected const string s_callbackArgAdd = "Add";

	protected const string s_callbackArgDel = "Del";

	protected const string s_callbackArgManage = "Manage";

	protected string m_callbackEventArgument;

	protected string m_callbackScriptFunction;

	protected QuickLinkManager m_qlManager;

	private string m_mySitePortalUrl = string.Empty;

	private string m_mySitePersonalUrl = string.Empty;

	private string m_mySiteName = string.Empty;

	private bool m_initializedMySiteUrls;

	internal bool PortalAvailable
	{
		get
		{
			if (SPServiceContext.Current == (SPServiceContext)null)
			{
				return false;
			}
			if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
			{
				ULS.SendTraceTag(1668101751u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Template Discovery/InitScriptData: cannot get user profile, no UserProfileApplicationProxy exists in the current context");
				return false;
			}
			return true;
		}
	}

	internal bool PortalMySiteUrlAvailable
	{
		get
		{
			EnsureMySiteUrls();
			if (PortalAvailable)
			{
				return !string.IsNullOrEmpty(m_mySitePortalUrl);
			}
			return false;
		}
	}

	protected string RibbonInitScript => string.Format(CultureInfo.InvariantCulture, "function _myLinksRibbonLoad2()\r\n{{\r\n    var fnd = function () {{\r\n        try {{\r\n            mylinks_init.MyLinksInit('{1}'); \r\n        }} \r\n        catch (Ex)\r\n        {{ }}\r\n    }};\r\n    RegisterSod('mylinks_init', '{0}');\r\n    LoadSodByKey('mylinks_init', fnd);\r\n}}\r\n\r\nfunction _myLinksRibbonLoad1()\r\n{{\r\n    ExecuteOrDelayUntilScriptLoaded(_myLinksRibbonLoad2, 'SP.Ribbon.js');\r\n}}\r\n\r\n_spBodyOnLoadFunctionNames.push('_myLinksRibbonLoad1');\r\n", new object[2]
	{
		ScriptLink.GetScriptUrl(Page, "SP.UI.MyLinksRibbon.js", false),
		m_callbackScriptFunction
	});

	protected QuickLinkManager QlManager
	{
		get
		{
			if (m_qlManager != null)
			{
				return m_qlManager;
			}
			UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			if (userProfile == null)
			{
				return null;
			}
			return m_qlManager = userProfile.QuickLinks;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter writer)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter writer)
	{
	}

	internal void EnsureMySiteUrls()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (m_initializedMySiteUrls)
		{
			return;
		}
		try
		{
			if (!PortalAvailable)
			{
				m_initializedMySiteUrls = true;
				return;
			}
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			m_mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, SPServiceContext.Current);
			m_mySiteName = (string)HttpContext.GetGlobalResourceObject("dlcdm", "MyLinksRibbon_MySite", CultureInfo.CurrentUICulture);
			m_initializedMySiteUrls = true;
		}
		catch (UserProfileException ex)
		{
			ULS.SendTraceTag(1731491437u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Template Discovery/InitScriptData: Cannot get MySite portal URL - UserProfileException: {0}", ex.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2421128u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "Template Discovery/InitScriptData: Cannot get MySite portal URL - Unknown Exception: {0}", ex2.ToString());
		}
	}

	internal void InitJsonMsg(out JsonMsg jsonMsg)
	{
		jsonMsg = new JsonMsg();
		try
		{
			EnsureMySiteUrls();
			if (PortalMySiteUrlAvailable)
			{
				UserProfile userProfile = ProfileLoader.GetProfileLoader(SPServiceContext.Current).GetUserProfile();
				m_mySitePersonalUrl = userProfile.MakePersonalSiteUrl();
				jsonMsg.PortalUrl = HttpEncodingUtility.UrlPathEncode(m_mySitePortalUrl ?? string.Empty);
				jsonMsg.MySiteUrl = HttpEncodingUtility.UrlPathEncode(m_mySitePersonalUrl ?? string.Empty);
				jsonMsg.MySiteName = m_mySiteName;
			}
		}
		catch (UserProfileException ex)
		{
			ULS.SendTraceTag(1630890869u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Template Discovery/InitScriptData: cannot get user profile personal site URL, exception {0}, stack: {1}", ex.Message, ex.StackTrace);
		}
	}

	internal string GetJsonMsg(string notification)
	{
		InitJsonMsg(out var jsonMsg);
		jsonMsg.Notification = notification;
		return CommonUtilities.ToJson<JsonMsg>(jsonMsg);
	}

	protected void RegisterCallbackScript()
	{
		if (Visible)
		{
			string text = GetType().GetHashCode().ToString("_#;_m#", CultureInfo.InvariantCulture);
			string clientCallback = "SP.UI.MyLinksRibbon.MyLinksRibbonPageComponent.ribbonActionCallback";
			string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "arg", clientCallback, "context");
			string text2 = "CallServer" + text;
			string text3 = "function " + text2 + "(arg, context) {" + callbackEventReference + "; }";
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CallServer", text3);
			m_callbackScriptFunction = text2;
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "RibbonInit", RibbonInitScript);
		}
	}

	protected bool NeedScriptOnPage()
	{
		SPList list = SPContext.Current.List;
		if (list == null)
		{
			return false;
		}
		if (!(list is SPDocumentLibrary))
		{
			return false;
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || !((Control)(object)current).Visible)
		{
			return false;
		}
		return true;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (SPContext.Current.Web.UIVersion >= 4 && NeedScriptOnPage() && PortalMySiteUrlAvailable)
		{
			RegisterCallbackScript();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	protected static string GetFullListUrl(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPWeb parentWeb = list.ParentWeb;
		string url = ((!parentWeb.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase)) ? (parentWeb.Url + "/" + list.RootFolder.Url) : (parentWeb.Url + list.RootFolder.Url));
		return ServerApplication.GetMappedUrl(ServerApplication.GetCanonicalUrl(url));
	}

	protected void AddLink()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		if (QlManager == null)
		{
			return;
		}
		SPList list = SPContext.Current.List;
		string fullListUrl = GetFullListUrl(list);
		string title = list.Title;
		string title2 = list.ParentWeb.Title;
		QuickLinkGroupType groupType = QuickLinkGroupType.DocumentLibrary;
		if ((int)list.BaseTemplate == 851)
		{
			groupType = QuickLinkGroupType.AssetLibrary;
		}
		else if ((int)list.BaseTemplate == 505 || (int)list.BaseTemplate == 506)
		{
			groupType = QuickLinkGroupType.ProcessRepository;
		}
		int num = 100;
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = string.Format(CultureInfo.CurrentCulture, (i == 0) ? "{0} - {1}" : "{0} - {1} ({2})", new object[3] { title2, title, i });
		}
		QuickLink[] items = QlManager.GetItems();
		foreach (QuickLink quickLink in items)
		{
			string title3 = quickLink.Title;
			if (fullListUrl.Equals(quickLink.Url, StringComparison.OrdinalIgnoreCase))
			{
				throw new PrivacyItemExistsException();
			}
			for (int k = 0; k < num; k++)
			{
				if (array[k].Equals(title3, StringComparison.OrdinalIgnoreCase))
				{
					array[k] = string.Empty;
				}
			}
		}
		for (int l = 0; l < num; l++)
		{
			if (!string.IsNullOrEmpty(array[l]))
			{
				QlManager.Create(array[l], fullListUrl, groupType, string.Empty, Privacy.Public);
				return;
			}
		}
		ULS.SendTraceTag(1664711216u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Template Discovery/AddLink: All {0} possible duplicate slots were used; not creating new link!", num);
		throw new TooManyDuplicateLinksException();
	}

	internal bool DeleteLink()
	{
		if (QlManager == null)
		{
			return false;
		}
		SPList list = SPContext.Current.List;
		string fullListUrl = GetFullListUrl(list);
		bool result = false;
		QuickLink[] items = QlManager.GetItems();
		foreach (QuickLink quickLink in items)
		{
			if (fullListUrl.Equals(quickLink.Url, StringComparison.OrdinalIgnoreCase) && (quickLink.GroupType == QuickLinkGroupType.AssetLibrary || quickLink.GroupType == QuickLinkGroupType.DocumentLibrary || quickLink.GroupType == QuickLinkGroupType.ProcessRepository))
			{
				quickLink.Delete();
				result = true;
			}
		}
		return result;
	}

	public string GetCallbackResult()
	{
		string notification = string.Empty;
		switch (m_callbackEventArgument)
		{
		case "Add":
			notification = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MyLinks_Notification_Added, CultureInfo.CurrentUICulture);
			try
			{
				AddLink();
			}
			catch (PrivacyItemExistsException)
			{
				notification = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MyLinks_Notification_AlreadyAdded, CultureInfo.CurrentUICulture);
			}
			catch (PrivacyItemException ex2)
			{
				notification = ex2.Message;
			}
			catch (TooManyDuplicateLinksException)
			{
				notification = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MyLinks_Notification_TooManyDupes, CultureInfo.CurrentUICulture);
			}
			break;
		case "Del":
			notification = DocumentManagementResourceManager.GetString(DeleteLink() ? DocumentManagementResourceManager.Ids.MyLinks_Notification_Removed : DocumentManagementResourceManager.Ids.MyLinks_Notification_AlreadyRemoved, CultureInfo.CurrentUICulture);
			break;
		case "Manage":
			notification = string.Empty;
			break;
		}
		return GetJsonMsg(notification);
	}

	public void RaiseCallbackEvent(string strEventArgument)
	{
		if (string.IsNullOrEmpty(strEventArgument))
		{
			strEventArgument = string.Empty;
		}
		m_callbackEventArgument = strEventArgument;
	}
}
