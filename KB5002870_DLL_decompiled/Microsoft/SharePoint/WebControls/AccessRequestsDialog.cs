using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AccessRequestsDialog : UserControl
{
	private const int _MAX_CONV_INITIAL_DEFAULT = 3;

	private const int _MAX_CONV_MORE_DEFAULT = 50;

	private const string REQUEST_STATUS_QUERY_PARAMETER = "GroupReqStatus";

	protected Label RequestTitle1;

	protected Label RequestTitle2;

	protected Label PageDescription;

	protected Panel statusTextPanel;

	protected Panel mainControlPanel;

	protected HtmlTextArea txtareaMessage;

	protected HtmlInputButton btnSendRequest3;

	protected Repeater repeaterConvTemplate;

	protected HyperLink showMoreConv;

	protected Panel groupSeparatorPanel;

	protected Panel reqTargetPanel;

	protected Label groupProfileLinkText;

	protected RadioButton reqTargetJoinGroupRadio;

	protected RadioButton reqTargetAccReqRadio;

	protected HiddenField IsGroupMemberField;

	private bool p_newRequest;

	private bool accessRequestSettingsEnabled;

	private string accessRequestDescription;

	private Guid groupId = Guid.Empty;

	private bool groupAccessDeniedFlightEnabled;

	protected bool newRequest
	{
		get
		{
			return p_newRequest;
		}
		set
		{
			p_newRequest = value;
		}
	}

	public bool ShowTitle
	{
		get
		{
			object obj = ViewState["ShowTitle"];
			if (obj == null)
			{
				return false;
			}
			if (bool.TryParse(obj.ToString(), out var result))
			{
				return result;
			}
			return false;
		}
		set
		{
			ViewState["ShowTitle"] = value;
		}
	}

	public bool RedirectToHostPageOnPostback
	{
		get
		{
			object obj = ViewState["RedirectToHostPageOnPostback"];
			if (obj == null)
			{
				return true;
			}
			if (bool.TryParse(obj.ToString(), out var result))
			{
				return result;
			}
			return true;
		}
		set
		{
			ViewState["RedirectToHostPageOnPostback"] = value;
		}
	}

	private void LogFileEvent(SPListItem listItem, SharePointAuditOperation theEvent)
	{
		if (listItem != null && listItem.FileSystemObjectType == SPFileSystemObjectType.File)
		{
			SPFile file = listItem.File;
			if (file != null)
			{
				SPFile.WriteFileActivityLog(file, theEvent, SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath), null, null, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		accessRequestSettingsEnabled = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
		Guid requestedListId = Guid.Empty;
		int listItemId = -1;
		SPObjectType requestedType = SPAccessRequestsUtility.DetermineSPObjectTypeRequested(base.Request, out requestedListId, out listItemId);
		if (requestedType == SPObjectType.Web)
		{
			string webUrl = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
				if (web != null)
				{
					webUrl = web.Url;
				}
			});
			if (!string.IsNullOrWhiteSpace(webUrl) && SPAccessRequestsUtility.IsRequestForListOrItem(base.Request, webUrl, out requestedType, out var listId, out var listItemId2))
			{
				requestedListId = listId;
				listItemId = listItemId2;
			}
		}
		Dictionary<string, object> props = new Dictionary<string, object>();
		props["Type"] = requestedType.ToString();
		SPReliabilityMonitorBase.WriteStartTag(6604610u, "AccessDenied page was rendered", null, default(Guid), SPLogType.Engagement, props);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupAccessDenied))
		{
			groupAccessDeniedFlightEnabled = true;
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					groupId = SPContext.GetContext(HttpContext.Current).Site.GroupId;
				}
				if (groupId != Guid.Empty && Page.IsPostBack)
				{
					SPReliabilityMonitorBase.WriteUsageTag(8915083u, "AccessRequest postback was conducted in a group", null, default(Guid), props);
					if (IsGroupMemberField != null && IsGroupMemberField.Value != "1")
					{
						if (requestedType == SPObjectType.Item)
						{
							if (reqTargetJoinGroupRadio != null && reqTargetJoinGroupRadio.Checked)
							{
								AddToGroupAndRedirect();
							}
						}
						else if (requestedType == SPObjectType.Web || requestedType == SPObjectType.List)
						{
							AddToGroupAndRedirect();
						}
					}
				}
			}
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
			using SPSite sPSite = new SPSite(web.Url);
			using SPWeb sPWeb = sPSite.OpenWeb();
			SPList requestedListAsSystem = null;
			SPListItem requestedListItemAsSystem = null;
			SPAccessRequestsUtility.GetListAndItemRequested(requestedListId, listItemId, requestedType, sPWeb, out requestedListAsSystem, out requestedListItemAsSystem);
			bool flag = SPAccessRequestsUtility.ShouldInitAccessRequestsCtrl(ref requestedType, sPWeb, requestedListAsSystem, requestedListItemAsSystem);
			if (accessRequestSettingsEnabled)
			{
				accessRequestDescription = sPWeb.AccessRequestSiteDescription;
			}
			if (flag)
			{
				if (SPContext.Current != null)
				{
					if (Page.IsPostBack)
					{
						SPReliabilityMonitorBase.WriteUsageTag(8915082u, "AccessRequest postback was conducted", null, default(Guid), props);
						if (groupId == Guid.Empty)
						{
							SPReliabilityMonitorBase.WriteUsageTag(8915084u, "AccessRequest postback was conducted not in a group", null, default(Guid), props);
						}
						if (RedirectToHostPageOnPostback)
						{
							AddRequestOrUpdateConv(sPWeb, requestedListAsSystem, requestedListItemAsSystem, requestedType);
							SPUtility.Redirect(base.Request.RawUrl, SPRedirectFlags.Default, HttpContext.Current);
						}
					}
				}
				else if (Page.IsPostBack && RedirectToHostPageOnPostback)
				{
					AddRequestOrUpdateConv(sPWeb, requestedListAsSystem, requestedListItemAsSystem, requestedType);
					SPUtility.Redirect(base.Request.RawUrl, SPRedirectFlags.Default, HttpContext.Current);
				}
				if (!Page.IsPostBack)
				{
					SPReliabilityMonitorBase.WriteStartTag(8271116u, "AccessRequest control was rendered", null, default(Guid), SPLogType.Engagement, props);
				}
				InitControls(sPWeb, requestedListAsSystem, requestedListItemAsSystem, requestedType);
				txtareaMessage.Attributes.Add("title", txtareaMessage.Value);
				InitializeScriptAndStyleRegistration();
			}
			else
			{
				Visible = false;
			}
			SetTitle(requestedType, web, flag);
		});
	}

	private void SetTitle(SPObjectType requestedType, SPWeb curWeb, bool shouldAllow)
	{
		if (!ShowTitle)
		{
			return;
		}
		if (groupAccessDeniedFlightEnabled)
		{
			if (groupId == Guid.Empty && curWeb.DoesUserHavePermissions(SPBasePermissions.ViewFormPages))
			{
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SomeSiteAccess"), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared"));
				return;
			}
			switch (requestedType)
			{
			case SPObjectType.Item:
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccItem"), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ItemNotShared"));
				break;
			case SPObjectType.List:
			{
				string name2 = ((groupId != Guid.Empty) ? "AccessDeniedPage_ReqAccGroup" : "AccessDeniedPage_ReqAccList");
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, name2), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ListNotShared"));
				break;
			}
			default:
			{
				string name = ((groupId != Guid.Empty) ? "AccessDeniedPage_ReqAccGroup" : "AccessDeniedPage_ReqAccSite");
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, name), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared"));
				break;
			}
			}
		}
		else if (curWeb.DoesUserHavePermissions(SPBasePermissions.ViewFormPages))
		{
			SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SomeSiteAccess"), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared"));
		}
		else
		{
			switch (requestedType)
			{
			case SPObjectType.Item:
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccItem"), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ItemNotShared"));
				break;
			case SPObjectType.List:
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccList"), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ListNotShared"));
				break;
			default:
				SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccSite"), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared"));
				break;
			}
		}
	}

	private Control FindControlOnPage(string id, ControlCollection collection)
	{
		Control control = null;
		foreach (Control item in collection)
		{
			control = ((!(item.ID == id)) ? FindControlOnPage(id, item.Controls) : item);
			if (control != null)
			{
				break;
			}
		}
		return control;
	}

	private void SetPageTitleInTitleArea(bool shouldAllow, string allowTitle, string disallowTitle)
	{
		if (!(FindControlOnPage("LiteralPageTitle", Page.Form.Controls) is Literal literal))
		{
			return;
		}
		if (shouldAllow)
		{
			literal.Text = allowTitle;
			SetPageDescription();
			return;
		}
		literal.Text = disallowTitle;
		if (Parent.FindControl("AccessRequestsDialogHr") is HtmlGenericControl htmlGenericControl)
		{
			htmlGenericControl.Visible = false;
		}
	}

	private void SetPageDescription()
	{
		if (accessRequestSettingsEnabled)
		{
			PageDescription.Text = SPHttpUtility.HtmlEncode(accessRequestDescription);
		}
	}

	private void InitializeScriptAndStyleRegistration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_defaultTextOnAccRqTxtBxId='{0}';", new object[1] { txtareaMessage.ClientID });
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeniedPageImprovements) && newRequest)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "newReqText='{0}';", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(txtareaMessage.Value) });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_defaultTextOnAccRqTxtBx='{0}';", new object[1] { SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg3")) });
		}
		else
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_defaultTextOnAccRqTxtBx='{0}';", new object[1] { txtareaMessage.Value });
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accRqMsgBtnSubmit='{0}';", new object[1] { btnSendRequest3.ClientID.ToString() });
		SPPageContentManager.RegisterStartupScript(Page, typeof(SPRibbon), "clientIdsForAccessRequestsControl", stringBuilder.ToString());
		ScriptLink.RegisterOnDemand(Page, "accessrequestscontrol.js", localizable: false);
		CssRegistration.Register("accessRequestsControl.css");
	}

	private void InitControls(SPWeb webAsSystem, SPList listAsSystem, SPListItem itemAsSystem, SPObjectType requestType)
	{
		bool flag = false;
		SPWeb firstUniqueAncestorWeb = webAsSystem.FirstUniqueAncestorWeb;
		SPUser currentSPUser = GetCurrentSPUser(webAsSystem);
		if (currentSPUser != null)
		{
			SPList reqList = null;
			SPListItem reqItem = null;
			switch (requestType)
			{
			case SPObjectType.Item:
				reqList = listAsSystem;
				reqItem = itemAsSystem;
				break;
			case SPObjectType.List:
				reqList = listAsSystem;
				break;
			}
			SPListItem retItem = null;
			if (SPAccessRequestsUtility.TryGetExistingAccessRequest(firstUniqueAncestorWeb, webAsSystem, reqList, reqItem, currentSPUser.ID, currentSPUser.ID, string.Empty, isInvitation: false, out retItem))
			{
				SetRequestTextBasedOnStatus(retItem, requestType);
				CreateConversationView(webAsSystem, retItem);
			}
			else
			{
				SetNewRequestText(requestType);
			}
		}
		else
		{
			SetNewRequestText(requestType);
		}
	}

	private void SetRequestTextBasedOnStatus(SPListItem retItem, SPObjectType requestedType)
	{
		int num = 0;
		try
		{
			num = (int)retItem[SPAccessRequestsUtility.FieldIds.Status];
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(292096u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An error occured while reading status of the item." + ex.Message);
		}
		switch ((SPAccessRequestsUtility.StatusToInt)num)
		{
		case SPAccessRequestsUtility.StatusToInt.Pending:
			txtareaMessage.Value = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg1"));
			RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle2");
			RequestTitle2.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle3");
			btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle2");
			statusTextPanel.Visible = true;
			break;
		case SPAccessRequestsUtility.StatusToInt.Denied:
			txtareaMessage.Value = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg2"));
			RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle1");
			RequestTitle2.Text = string.Empty;
			btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle2");
			statusTextPanel.Visible = true;
			break;
		default:
			SetNewRequestText(requestedType);
			break;
		}
	}

	private void CreateConversationView(SPWeb webAsSystem, SPListItem retItem)
	{
		try
		{
			bool visible = false;
			int num = (int)retItem[SPAccessRequestsUtility.FieldIds.Status];
			if (num != 1)
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.CurrentUICulture;
				dataTable.Columns.Add("name", typeof(string));
				dataTable.Columns.Add("message", typeof(string));
				dataTable.Columns.Add("date", typeof(string));
				if (SPRequestParameterUtility.TryGetValue<bool>(base.Request, "showAll"))
				{
					visible = false;
					AddRequiredMessagesToConversationView(webAsSystem, retItem, dataTable, 50);
				}
				else
				{
					visible = AddRequiredMessagesToConversationView(webAsSystem, retItem, dataTable, 3);
				}
				repeaterConvTemplate.DataSource = dataTable;
				repeaterConvTemplate.DataBind();
			}
			showMoreConv.Visible = visible;
		}
		catch (SPException ex)
		{
			repeaterConvTemplate.Visible = false;
			ULS.SendTraceTag(292097u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An error occured while reading conversation of the item." + ex.Message);
		}
	}

	private bool AddRequiredMessagesToConversationView(SPWeb webAsSystem, SPListItem reqItem, DataTable dtable, int maxToShow)
	{
		bool result = false;
		SPListItemVersionCollection versions = reqItem.Versions;
		foreach (SPListItemVersion item in versions)
		{
			if (dtable.Rows.Count > maxToShow)
			{
				break;
			}
			try
			{
				if (dtable.Rows.Count < maxToShow)
				{
					AddConversationFromItem(webAsSystem, dtable, item, reqItem);
					continue;
				}
				if (maxToShow == 3)
				{
					result = true;
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(292098u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, ex.Message);
			}
			break;
		}
		return result;
	}

	private void SetNewRequestText(SPObjectType requestedType)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeniedPageImprovements))
		{
			newRequest = true;
			txtareaMessage.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg4");
			btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle3");
			btnSendRequest3.Disabled = false;
		}
		else
		{
			txtareaMessage.Value = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg3"));
			btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle1");
		}
		showMoreConv.Visible = false;
		statusTextPanel.Visible = false;
		if (groupAccessDeniedFlightEnabled && groupId != Guid.Empty)
		{
			SetGroupRequestText(requestedType);
		}
	}

	private void SetGroupRequestText(SPObjectType requestedType)
	{
		ULS.SendTraceTag(8915085u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Groups new access request page rendering");
		SPGroupsUtility.AddToGroupResult? addToGroupResult = SPRequestParameterUtility.TryGetValue<SPGroupsUtility.AddToGroupResult?>(base.Request, "GroupReqStatus");
		SPGroupsUtility.AddToGroupResult? addToGroupResult2 = addToGroupResult;
		if (addToGroupResult2.GetValueOrDefault() == SPGroupsUtility.AddToGroupResult.SUCCESS && addToGroupResult2.HasValue)
		{
			RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_GroupReqSent");
			RequestTitle2.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle3");
			statusTextPanel.Visible = true;
			btnSendRequest3.Visible = false;
			txtareaMessage.Visible = false;
		}
		else if (addToGroupResult == SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER)
		{
			RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_AlreadyGroupMember");
			RequestTitle2.Visible = false;
			statusTextPanel.Visible = true;
			btnSendRequest3.Visible = false;
			txtareaMessage.Visible = false;
		}
		else
		{
			if (groupSeparatorPanel != null)
			{
				groupSeparatorPanel.Visible = true;
			}
			if (!IsCurrentUserGroupMember())
			{
				if (addToGroupResult == SPGroupsUtility.AddToGroupResult.FAILURE)
				{
					RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_GroupReqError");
					RequestTitle2.Visible = false;
					statusTextPanel.Visible = true;
				}
				if (requestedType == SPObjectType.Item)
				{
					if (reqTargetPanel != null && reqTargetAccReqRadio != null && reqTargetJoinGroupRadio != null)
					{
						reqTargetPanel.Visible = true;
						txtareaMessage.Visible = false;
						reqTargetAccReqRadio.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_AccReqRadioButton");
						reqTargetJoinGroupRadio.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_JoinGroupRadioButton");
					}
				}
				else
				{
					txtareaMessage.Visible = false;
				}
			}
			else if (IsGroupMemberField != null)
			{
				IsGroupMemberField.Value = "1";
			}
		}
		if (groupProfileLinkText != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebClientFlight0))
		{
			string mySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
			if (!string.IsNullOrWhiteSpace(mySiteHostUrl))
			{
				string baseUrlPath = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUtility.ContextLayoutsFolder);
				string strUrl = SPUrlUtility.CombineUrl(baseUrlPath, "me.aspx");
				strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "g", groupId.ToString());
				string format = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqGroupProfilePageLink");
				string text = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[1] { SPHttpUtility.HtmlEncode(strUrl) });
				string text2 = "</a>";
				groupProfileLinkText.Text = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text, text2 });
				groupProfileLinkText.Visible = true;
			}
		}
	}

	private void AddConversationFromItem(SPWeb webAsSystem, DataTable dtable, SPListItemVersion vItem, SPListItem reqItem)
	{
		string valueToEncode = SPAccessRequestsUtility.FindAppropriateDisplayNameForMessage(vItem, reqItem, SPResource.GetString(CultureInfo.CurrentCulture, "AccessReqControlAdminName"));
		valueToEncode = SPHttpUtility.HtmlEncode(valueToEncode);
		if (vItem["Conversation"] != null && valueToEncode != null)
		{
			string text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting((string)vItem["Conversation"]);
			if (!string.IsNullOrWhiteSpace(text))
			{
				DateTime then = DateTime.SpecifyKind(vItem.Created, DateTimeKind.Utc);
				string relativeDateString = SPRelativeDateTime.GetRelativeDateString(webAsSystem, DateTime.UtcNow, then);
				dtable.Rows.Add(valueToEncode, text, relativeDateString);
			}
		}
	}

	private void AddRequestOrUpdateConv(SPWeb webAsSystem, SPList listAsSystem, SPListItem itemAsSystem, SPObjectType requestType)
	{
		bool allowUnsafeUpdates = webAsSystem.FirstUniqueAncestorWeb.AllowUnsafeUpdates;
		webAsSystem.FirstUniqueAncestorWeb.AllowUnsafeUpdates = true;
		bool fixAccessRequestListIfNeeded = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FixAccessRequestList);
		SPAccessRequestList arl = new SPAccessRequestList(webAsSystem.FirstUniqueAncestorWeb, createIfAbsent: true, fixAccessRequestListIfNeeded);
		SPUser currentSPUser = GetCurrentSPUser(webAsSystem);
		if (currentSPUser != null)
		{
			switch (requestType)
			{
			case SPObjectType.Item:
				AddOrUpdate(webAsSystem, listAsSystem, itemAsSystem, arl, currentSPUser);
				break;
			case SPObjectType.List:
				AddOrUpdate(webAsSystem, listAsSystem, null, arl, currentSPUser);
				break;
			default:
				AddOrUpdate(webAsSystem, null, null, arl, currentSPUser);
				break;
			}
		}
		webAsSystem.FirstUniqueAncestorWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
	}

	private string GetMessageFromTextArea()
	{
		string result = string.Empty;
		try
		{
			result = txtareaMessage.Value;
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(292103u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An exception occured while encoding the text area message." + ex.Message);
		}
		return result;
	}

	private SPUser GetCurrentSPUser(SPWeb webAsSystem)
	{
		SPUser sPUser = null;
		try
		{
			sPUser = SPContext.Current.Web.CurrentUser;
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(644578u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An exception occured while adding an access request." + ex.Message);
		}
		if (sPUser == null && base.IsPostBack)
		{
			bool allowUnsafeUpdates = webAsSystem.AllowUnsafeUpdates;
			webAsSystem.AllowUnsafeUpdates = true;
			sPUser = SPMembersCanShareUtility.EnsureUser(webAsSystem);
			webAsSystem.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return sPUser;
	}

	private void AddOrUpdate(SPWeb webAsSystem, SPList listAsSystem, SPListItem itemAsSystem, SPAccessRequestList arl, SPUser spUsrReqBy)
	{
		string messageFromTextArea = GetMessageFromTextArea();
		try
		{
			if (spUsrReqBy != null)
			{
				ULS.SendTraceTag(3549337u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AccessRequestsDialog::AddOrUpdate - Add or update an Access Request through request dialog start.");
				if (arl.AddPendingRequest(webAsSystem, listAsSystem, itemAsSystem, spUsrReqBy, messageFromTextArea, sendWelcomeEmail: false, null, null))
				{
					ULS.SendTraceTag(3549338u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AccessRequestsDialog::AddOrUpdate - Add or update an Access Request through request dialog success.");
				}
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(292105u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occured while adding or updating an access request." + ex.Message);
		}
	}

	private void AddToGroupAndRedirect()
	{
		SPGroupsUtility.AddToGroupResult addToGroupResult = TryAddToGroup(SPContext.GetContext(HttpContext.Current).Web);
		if (addToGroupResult != SPGroupsUtility.AddToGroupResult.FAILURE)
		{
			string rawUrl = base.Request.RawUrl;
			int num = (int)addToGroupResult;
			string url = SPUrlUtility.UpdateQueryStringParemeter(rawUrl, "GroupReqStatus", num.ToString());
			SPUtility.Redirect(url, SPRedirectFlags.Default, HttpContext.Current);
		}
	}

	private SPGroupsUtility.AddToGroupResult TryAddToGroup(SPWeb web)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AccessRequestJoinGroup", TaggingUtilities.ReserveTag(8915086u), TaggingUtilities.ReserveTag(8915087u), TaggingUtilities.ReserveTag(8915088u)))
		{
			try
			{
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				if (currentUser != null)
				{
					switch (SPGroupsUtility.TryAddToGroup(currentUser.LoginName, groupId))
					{
					case SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8915089u), "AccessRequestJoinGroup:Already member");
						return SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER;
					case SPGroupsUtility.AddToGroupResult.SUCCESS:
						sPReliabilityMonitor.Success();
						return SPGroupsUtility.AddToGroupResult.SUCCESS;
					case SPGroupsUtility.AddToGroupResult.FAILURE_NO_MAILBOX:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17838798u), "AccessRequestJoinGroup:TryAddToGroup failed due to missing mailbox");
						break;
					default:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915090u), "AccessRequestJoinGroup:TryAddToGroup failed");
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915092u), "AccessRequestJoinGroup:Current user null");
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915093u), ex);
			}
		}
		return SPGroupsUtility.AddToGroupResult.FAILURE;
	}

	private bool IsCurrentUserGroupMember()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPGroupsUtility.GetMembershipStatus(SPContext.Current.Web.CurrentUser.LoginName, groupId, out var isMember, out var isOwner))
		{
			if (!isMember)
			{
				return isOwner;
			}
			return true;
		}
		return false;
	}
}
