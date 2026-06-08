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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020021FE RID: 8702
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class AccessRequestsDialog : UserControl
	{
		// Token: 0x17006561 RID: 25953
		// (get) Token: 0x06015585 RID: 87429 RVA: 0x00837026 File Offset: 0x00835226
		// (set) Token: 0x06015586 RID: 87430 RVA: 0x0083702E File Offset: 0x0083522E
		protected bool newRequest
		{
			get
			{
				return this.p_newRequest;
			}
			set
			{
				this.p_newRequest = value;
			}
		}

		// Token: 0x17006562 RID: 25954
		// (get) Token: 0x06015587 RID: 87431 RVA: 0x00837038 File Offset: 0x00835238
		// (set) Token: 0x06015588 RID: 87432 RVA: 0x0083706D File Offset: 0x0083526D
		public bool ShowTitle
		{
			get
			{
				object obj = this.ViewState["ShowTitle"];
				bool flag;
				return obj != null && bool.TryParse(obj.ToString(), out flag) && flag;
			}
			set
			{
				this.ViewState["ShowTitle"] = value;
			}
		}

		// Token: 0x17006563 RID: 25955
		// (get) Token: 0x06015589 RID: 87433 RVA: 0x00837088 File Offset: 0x00835288
		// (set) Token: 0x0601558A RID: 87434 RVA: 0x008370BD File Offset: 0x008352BD
		public bool RedirectToHostPageOnPostback
		{
			get
			{
				object obj = this.ViewState["RedirectToHostPageOnPostback"];
				bool flag;
				return obj == null || !bool.TryParse(obj.ToString(), out flag) || flag;
			}
			set
			{
				this.ViewState["RedirectToHostPageOnPostback"] = value;
			}
		}

		// Token: 0x0601558B RID: 87435 RVA: 0x008370D8 File Offset: 0x008352D8
		private void LogFileEvent(SPListItem listItem, SharePointAuditOperation theEvent)
		{
			if (listItem != null && listItem.FileSystemObjectType == SPFileSystemObjectType.File)
			{
				SPFile file = listItem.File;
				if (file != null)
				{
					SPFile.WriteFileActivityLog(file, theEvent, SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath), null, null, default(Guid), default(Guid), false, null, null, 0L);
				}
			}
		}

		// Token: 0x0601558C RID: 87436 RVA: 0x008373E4 File Offset: 0x008355E4
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.accessRequestSettingsEnabled = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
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
				Guid guid;
				int num;
				if (!string.IsNullOrWhiteSpace(webUrl) && SPAccessRequestsUtility.IsRequestForListOrItem(base.Request, webUrl, out requestedType, out guid, out num))
				{
					requestedListId = guid;
					listItemId = num;
				}
			}
			Dictionary<string, object> props = new Dictionary<string, object>();
			props["Type"] = requestedType.ToString();
			SPReliabilityMonitorBase.WriteStartTag(6604610U, "AccessDenied page was rendered", null, default(Guid), SPLogType.Engagement, props, null);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupAccessDenied))
			{
				this.groupAccessDeniedFlightEnabled = true;
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						this.groupId = SPContext.GetContext(HttpContext.Current).Site.GroupId;
					}
					if (this.groupId != Guid.Empty && this.Page.IsPostBack)
					{
						SPReliabilityMonitorBase.WriteUsageTag(8915083U, "AccessRequest postback was conducted in a group", null, default(Guid), props, null);
						if (this.IsGroupMemberField != null && this.IsGroupMemberField.Value != "1")
						{
							if (requestedType == SPObjectType.Item)
							{
								if (this.reqTargetJoinGroupRadio != null && this.reqTargetJoinGroupRadio.Checked)
								{
									this.AddToGroupAndRedirect();
								}
							}
							else if (requestedType == SPObjectType.Web || requestedType == SPObjectType.List)
							{
								this.AddToGroupAndRedirect();
							}
						}
					}
				}
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPWeb web2 = SPContext.GetContext(HttpContext.Current).Web;
				using (SPSite spsite = new SPSite(web2.Url))
				{
					using (SPWeb spweb = spsite.OpenWeb())
					{
						SPList splist = null;
						SPListItem splistItem = null;
						SPAccessRequestsUtility.GetListAndItemRequested(requestedListId, listItemId, requestedType, spweb, out splist, out splistItem);
						bool flag = SPAccessRequestsUtility.ShouldInitAccessRequestsCtrl(ref requestedType, spweb, splist, splistItem);
						if (this.accessRequestSettingsEnabled)
						{
							this.accessRequestDescription = spweb.AccessRequestSiteDescription;
						}
						if (flag)
						{
							if (SPContext.Current != null)
							{
								if (this.Page.IsPostBack)
								{
									SPReliabilityMonitorBase.WriteUsageTag(8915082U, "AccessRequest postback was conducted", null, default(Guid), props, null);
									if (this.groupId == Guid.Empty)
									{
										SPReliabilityMonitorBase.WriteUsageTag(8915084U, "AccessRequest postback was conducted not in a group", null, default(Guid), props, null);
									}
									if (this.RedirectToHostPageOnPostback)
									{
										this.AddRequestOrUpdateConv(spweb, splist, splistItem, requestedType);
										SPUtility.Redirect(this.Request.RawUrl, SPRedirectFlags.Default, HttpContext.Current);
									}
								}
							}
							else if (this.Page.IsPostBack && this.RedirectToHostPageOnPostback)
							{
								this.AddRequestOrUpdateConv(spweb, splist, splistItem, requestedType);
								SPUtility.Redirect(this.Request.RawUrl, SPRedirectFlags.Default, HttpContext.Current);
							}
							if (!this.Page.IsPostBack)
							{
								SPReliabilityMonitorBase.WriteStartTag(8271116U, "AccessRequest control was rendered", null, default(Guid), SPLogType.Engagement, props, null);
							}
							this.InitControls(spweb, splist, splistItem, requestedType);
							this.txtareaMessage.Attributes.Add("title", this.txtareaMessage.Value);
							this.InitializeScriptAndStyleRegistration();
						}
						else
						{
							this.Visible = false;
						}
						this.SetTitle(requestedType, web2, flag);
					}
				}
			});
		}

		// Token: 0x0601558D RID: 87437 RVA: 0x00837644 File Offset: 0x00835844
		private void SetTitle(SPObjectType requestedType, SPWeb curWeb, bool shouldAllow)
		{
			if (this.ShowTitle)
			{
				if (this.groupAccessDeniedFlightEnabled)
				{
					if (this.groupId == Guid.Empty && curWeb.DoesUserHavePermissions(SPBasePermissions.ViewFormPages))
					{
						this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SomeSiteAccess", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared", new object[0]));
						return;
					}
					if (requestedType == SPObjectType.Item)
					{
						this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccItem", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ItemNotShared", new object[0]));
						return;
					}
					if (requestedType == SPObjectType.List)
					{
						string text = ((this.groupId != Guid.Empty) ? "AccessDeniedPage_ReqAccGroup" : "AccessDeniedPage_ReqAccList");
						this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, text, new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ListNotShared", new object[0]));
						return;
					}
					string text2 = ((this.groupId != Guid.Empty) ? "AccessDeniedPage_ReqAccGroup" : "AccessDeniedPage_ReqAccSite");
					this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, text2, new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared", new object[0]));
					return;
				}
				else
				{
					if (curWeb.DoesUserHavePermissions(SPBasePermissions.ViewFormPages))
					{
						this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SomeSiteAccess", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared", new object[0]));
						return;
					}
					if (requestedType == SPObjectType.Item)
					{
						this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccItem", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ItemNotShared", new object[0]));
						return;
					}
					if (requestedType == SPObjectType.List)
					{
						this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccList", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ListNotShared", new object[0]));
						return;
					}
					this.SetPageTitleInTitleArea(shouldAllow, SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_ReqAccSite", new object[0]), SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_SiteNotShared", new object[0]));
				}
			}
		}

		// Token: 0x0601558E RID: 87438 RVA: 0x0083786C File Offset: 0x00835A6C
		private Control FindControlOnPage(string id, ControlCollection collection)
		{
			Control control = null;
			foreach (object obj in collection)
			{
				Control control2 = (Control)obj;
				if (control2.ID == id)
				{
					control = control2;
				}
				else
				{
					control = this.FindControlOnPage(id, control2.Controls);
				}
				if (control != null)
				{
					break;
				}
			}
			return control;
		}

		// Token: 0x0601558F RID: 87439 RVA: 0x008378E0 File Offset: 0x00835AE0
		private void SetPageTitleInTitleArea(bool shouldAllow, string allowTitle, string disallowTitle)
		{
			Literal literal = this.FindControlOnPage("LiteralPageTitle", this.Page.Form.Controls) as Literal;
			if (literal != null)
			{
				if (shouldAllow)
				{
					literal.Text = allowTitle;
					this.SetPageDescription();
					return;
				}
				literal.Text = disallowTitle;
				HtmlGenericControl htmlGenericControl = this.Parent.FindControl("AccessRequestsDialogHr") as HtmlGenericControl;
				if (htmlGenericControl != null)
				{
					htmlGenericControl.Visible = false;
				}
			}
		}

		// Token: 0x06015590 RID: 87440 RVA: 0x00837949 File Offset: 0x00835B49
		private void SetPageDescription()
		{
			if (this.accessRequestSettingsEnabled)
			{
				this.PageDescription.Text = SPHttpUtility.HtmlEncode(this.accessRequestDescription);
			}
		}

		// Token: 0x06015591 RID: 87441 RVA: 0x0083796C File Offset: 0x00835B6C
		private void InitializeScriptAndStyleRegistration()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_defaultTextOnAccRqTxtBxId='{0}';", new object[] { this.txtareaMessage.ClientID });
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeniedPageImprovements) && this.newRequest)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "newReqText='{0}';", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.txtareaMessage.Value) });
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_defaultTextOnAccRqTxtBx='{0}';", new object[] { SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg3", new object[0])) });
			}
			else
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_defaultTextOnAccRqTxtBx='{0}';", new object[] { this.txtareaMessage.Value });
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accRqMsgBtnSubmit='{0}';", new object[] { this.btnSendRequest3.ClientID.ToString() });
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRibbon), "clientIdsForAccessRequestsControl", stringBuilder.ToString());
			ScriptLink.RegisterOnDemand(this.Page, "accessrequestscontrol.js", false);
			CssRegistration.Register("accessRequestsControl.css");
		}

		// Token: 0x06015592 RID: 87442 RVA: 0x00837AB8 File Offset: 0x00835CB8
		private void InitControls(SPWeb webAsSystem, SPList listAsSystem, SPListItem itemAsSystem, SPObjectType requestType)
		{
			SPWeb firstUniqueAncestorWeb = webAsSystem.FirstUniqueAncestorWeb;
			SPUser currentSPUser = this.GetCurrentSPUser(webAsSystem);
			if (currentSPUser == null)
			{
				this.SetNewRequestText(requestType);
				return;
			}
			SPList splist = null;
			SPListItem splistItem = null;
			if (requestType == SPObjectType.Item)
			{
				splist = listAsSystem;
				splistItem = itemAsSystem;
			}
			else if (requestType == SPObjectType.List)
			{
				splist = listAsSystem;
			}
			SPListItem splistItem2 = null;
			bool flag = SPAccessRequestsUtility.TryGetExistingAccessRequest(firstUniqueAncestorWeb, webAsSystem, splist, splistItem, currentSPUser.ID, currentSPUser.ID, string.Empty, false, out splistItem2);
			if (flag)
			{
				this.SetRequestTextBasedOnStatus(splistItem2, requestType);
				this.CreateConversationView(webAsSystem, splistItem2);
				return;
			}
			this.SetNewRequestText(requestType);
		}

		// Token: 0x06015593 RID: 87443 RVA: 0x00837B44 File Offset: 0x00835D44
		private void SetRequestTextBasedOnStatus(SPListItem retItem, SPObjectType requestedType)
		{
			int num = 0;
			try
			{
				num = (int)retItem[SPAccessRequestsUtility.FieldIds.Status];
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(292096U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An error occured while reading status of the item." + ex.Message);
			}
			SPAccessRequestsUtility.StatusToInt statusToInt = (SPAccessRequestsUtility.StatusToInt)num;
			SPAccessRequestsUtility.StatusToInt statusToInt2 = statusToInt;
			if (statusToInt2 == SPAccessRequestsUtility.StatusToInt.Pending)
			{
				this.txtareaMessage.Value = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg1", new object[0]));
				this.RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle2", new object[0]);
				this.RequestTitle2.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle3", new object[0]);
				this.btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle2", new object[0]);
				this.statusTextPanel.Visible = true;
				return;
			}
			if (statusToInt2 != SPAccessRequestsUtility.StatusToInt.Denied)
			{
				this.SetNewRequestText(requestedType);
				return;
			}
			this.txtareaMessage.Value = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg2", new object[0]));
			this.RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle1", new object[0]);
			this.RequestTitle2.Text = string.Empty;
			this.btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle2", new object[0]);
			this.statusTextPanel.Visible = true;
		}

		// Token: 0x06015594 RID: 87444 RVA: 0x00837CCC File Offset: 0x00835ECC
		private void CreateConversationView(SPWeb webAsSystem, SPListItem retItem)
		{
			try
			{
				bool flag = false;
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
						flag = false;
						this.AddRequiredMessagesToConversationView(webAsSystem, retItem, dataTable, 50);
					}
					else
					{
						flag = this.AddRequiredMessagesToConversationView(webAsSystem, retItem, dataTable, 3);
					}
					this.repeaterConvTemplate.DataSource = dataTable;
					this.repeaterConvTemplate.DataBind();
				}
				this.showMoreConv.Visible = flag;
			}
			catch (SPException ex)
			{
				this.repeaterConvTemplate.Visible = false;
				ULS.SendTraceTag(292097U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An error occured while reading conversation of the item." + ex.Message);
			}
		}

		// Token: 0x06015595 RID: 87445 RVA: 0x00837DE8 File Offset: 0x00835FE8
		private bool AddRequiredMessagesToConversationView(SPWeb webAsSystem, SPListItem reqItem, DataTable dtable, int maxToShow)
		{
			bool flag = false;
			SPListItemVersionCollection versions = reqItem.Versions;
			foreach (object obj in versions)
			{
				SPListItemVersion splistItemVersion = (SPListItemVersion)obj;
				if (dtable.Rows.Count > maxToShow)
				{
					break;
				}
				try
				{
					if (dtable.Rows.Count >= maxToShow)
					{
						if (maxToShow == 3)
						{
							flag = true;
						}
						break;
					}
					this.AddConversationFromItem(webAsSystem, dtable, splistItemVersion, reqItem);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(292098U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, ex.Message);
					break;
				}
			}
			return flag;
		}

		// Token: 0x06015596 RID: 87446 RVA: 0x00837EA4 File Offset: 0x008360A4
		private void SetNewRequestText(SPObjectType requestedType)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeniedPageImprovements))
			{
				this.newRequest = true;
				this.txtareaMessage.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg4", new object[0]);
				this.btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle3", new object[0]);
				this.btnSendRequest3.Disabled = false;
			}
			else
			{
				this.txtareaMessage.Value = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlTextAreaMsg3", new object[0]));
				this.btnSendRequest3.Value = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestBtnTitle1", new object[0]);
			}
			this.showMoreConv.Visible = false;
			this.statusTextPanel.Visible = false;
			if (this.groupAccessDeniedFlightEnabled && this.groupId != Guid.Empty)
			{
				this.SetGroupRequestText(requestedType);
			}
		}

		// Token: 0x06015597 RID: 87447 RVA: 0x00837F98 File Offset: 0x00836198
		private void SetGroupRequestText(SPObjectType requestedType)
		{
			ULS.SendTraceTag(8915085U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Groups new access request page rendering");
			SPGroupsUtility.AddToGroupResult? addToGroupResult = SPRequestParameterUtility.TryGetValue<SPGroupsUtility.AddToGroupResult?>(base.Request, "GroupReqStatus");
			if (addToGroupResult == SPGroupsUtility.AddToGroupResult.SUCCESS)
			{
				this.RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_GroupReqSent", new object[0]);
				this.RequestTitle2.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessReqControlRequestTitle3", new object[0]);
				this.statusTextPanel.Visible = true;
				this.btnSendRequest3.Visible = false;
				this.txtareaMessage.Visible = false;
			}
			else if (addToGroupResult == SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER)
			{
				this.RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_AlreadyGroupMember", new object[0]);
				this.RequestTitle2.Visible = false;
				this.statusTextPanel.Visible = true;
				this.btnSendRequest3.Visible = false;
				this.txtareaMessage.Visible = false;
			}
			else
			{
				if (this.groupSeparatorPanel != null)
				{
					this.groupSeparatorPanel.Visible = true;
				}
				if (!this.IsCurrentUserGroupMember())
				{
					if (addToGroupResult == SPGroupsUtility.AddToGroupResult.FAILURE)
					{
						this.RequestTitle1.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_GroupReqError", new object[0]);
						this.RequestTitle2.Visible = false;
						this.statusTextPanel.Visible = true;
					}
					if (requestedType == SPObjectType.Item)
					{
						if (this.reqTargetPanel != null && this.reqTargetAccReqRadio != null && this.reqTargetJoinGroupRadio != null)
						{
							this.reqTargetPanel.Visible = true;
							this.txtareaMessage.Visible = false;
							this.reqTargetAccReqRadio.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_AccReqRadioButton", new object[0]);
							this.reqTargetJoinGroupRadio.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccessDeniedPage_JoinGroupRadioButton", new object[0]);
						}
					}
					else
					{
						this.txtareaMessage.Visible = false;
					}
				}
				else if (this.IsGroupMemberField != null)
				{
					this.IsGroupMemberField.Value = "1";
				}
			}
			if (this.groupProfileLinkText != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebClientFlight0))
			{
				string mySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
				if (!string.IsNullOrWhiteSpace(mySiteHostUrl))
				{
					string text = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUtility.ContextLayoutsFolder);
					string text2 = SPUrlUtility.CombineUrl(text, "me.aspx");
					text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "g", this.groupId.ToString());
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqGroupProfilePageLink", new object[0]);
					string text3 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[] { SPHttpUtility.HtmlEncode(text2) });
					string text4 = "</a>";
					this.groupProfileLinkText.Text = string.Format(CultureInfo.InvariantCulture, @string, new object[] { text3, text4 });
					this.groupProfileLinkText.Visible = true;
				}
			}
		}

		// Token: 0x06015598 RID: 87448 RVA: 0x008382B4 File Offset: 0x008364B4
		private void AddConversationFromItem(SPWeb webAsSystem, DataTable dtable, SPListItemVersion vItem, SPListItem reqItem)
		{
			string text = SPAccessRequestsUtility.FindAppropriateDisplayNameForMessage(vItem, reqItem, SPResource.GetString(CultureInfo.CurrentCulture, "AccessReqControlAdminName", new object[0]));
			text = SPHttpUtility.HtmlEncode(text);
			if (vItem["Conversation"] != null && text != null)
			{
				string text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting((string)vItem["Conversation"]);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					DateTime dateTime = DateTime.SpecifyKind(vItem.Created, DateTimeKind.Utc);
					string relativeDateString = SPRelativeDateTime.GetRelativeDateString(webAsSystem, DateTime.UtcNow, dateTime);
					dtable.Rows.Add(new object[] { text, text2, relativeDateString });
				}
			}
		}

		// Token: 0x06015599 RID: 87449 RVA: 0x00838354 File Offset: 0x00836554
		private void AddRequestOrUpdateConv(SPWeb webAsSystem, SPList listAsSystem, SPListItem itemAsSystem, SPObjectType requestType)
		{
			bool allowUnsafeUpdates = webAsSystem.FirstUniqueAncestorWeb.AllowUnsafeUpdates;
			webAsSystem.FirstUniqueAncestorWeb.AllowUnsafeUpdates = true;
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FixAccessRequestList);
			SPAccessRequestList spaccessRequestList = new SPAccessRequestList(webAsSystem.FirstUniqueAncestorWeb, true, flag);
			SPUser currentSPUser = this.GetCurrentSPUser(webAsSystem);
			if (currentSPUser != null)
			{
				if (requestType == SPObjectType.Item)
				{
					this.AddOrUpdate(webAsSystem, listAsSystem, itemAsSystem, spaccessRequestList, currentSPUser);
				}
				else if (requestType == SPObjectType.List)
				{
					this.AddOrUpdate(webAsSystem, listAsSystem, null, spaccessRequestList, currentSPUser);
				}
				else
				{
					this.AddOrUpdate(webAsSystem, null, null, spaccessRequestList, currentSPUser);
				}
			}
			webAsSystem.FirstUniqueAncestorWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}

		// Token: 0x0601559A RID: 87450 RVA: 0x008383E0 File Offset: 0x008365E0
		private string GetMessageFromTextArea()
		{
			string text = string.Empty;
			try
			{
				text = this.txtareaMessage.Value;
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(292103U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An exception occured while encoding the text area message." + ex.Message);
			}
			return text;
		}

		// Token: 0x0601559B RID: 87451 RVA: 0x00838438 File Offset: 0x00836638
		private SPUser GetCurrentSPUser(SPWeb webAsSystem)
		{
			SPUser spuser = null;
			try
			{
				spuser = SPContext.Current.Web.CurrentUser;
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(644578U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An exception occured while adding an access request." + ex.Message);
			}
			if (spuser == null && base.IsPostBack)
			{
				bool allowUnsafeUpdates = webAsSystem.AllowUnsafeUpdates;
				webAsSystem.AllowUnsafeUpdates = true;
				spuser = SPMembersCanShareUtility.EnsureUser(webAsSystem);
				webAsSystem.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return spuser;
		}

		// Token: 0x0601559C RID: 87452 RVA: 0x008384B8 File Offset: 0x008366B8
		private void AddOrUpdate(SPWeb webAsSystem, SPList listAsSystem, SPListItem itemAsSystem, SPAccessRequestList arl, SPUser spUsrReqBy)
		{
			string messageFromTextArea = this.GetMessageFromTextArea();
			try
			{
				if (spUsrReqBy != null)
				{
					ULS.SendTraceTag(3549337U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AccessRequestsDialog::AddOrUpdate - Add or update an Access Request through request dialog start.");
					bool flag = arl.AddPendingRequest(webAsSystem, listAsSystem, itemAsSystem, spUsrReqBy, messageFromTextArea, false, null, null);
					if (flag)
					{
						ULS.SendTraceTag(3549338U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "AccessRequestsDialog::AddOrUpdate - Add or update an Access Request through request dialog success.");
					}
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(292105U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occured while adding or updating an access request." + ex.Message);
			}
		}

		// Token: 0x0601559D RID: 87453 RVA: 0x00838548 File Offset: 0x00836748
		private void AddToGroupAndRedirect()
		{
			SPGroupsUtility.AddToGroupResult addToGroupResult = this.TryAddToGroup(SPContext.GetContext(HttpContext.Current).Web);
			if (addToGroupResult != SPGroupsUtility.AddToGroupResult.FAILURE)
			{
				string rawUrl = base.Request.RawUrl;
				string text = "GroupReqStatus";
				int num = (int)addToGroupResult;
				string text2 = SPUrlUtility.UpdateQueryStringParemeter(rawUrl, text, num.ToString());
				SPUtility.Redirect(text2, SPRedirectFlags.Default, HttpContext.Current);
			}
		}

		// Token: 0x0601559E RID: 87454 RVA: 0x0083859C File Offset: 0x0083679C
		private SPGroupsUtility.AddToGroupResult TryAddToGroup(SPWeb web)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AccessRequestJoinGroup", TaggingUtilities.ReserveTag(8915086U), TaggingUtilities.ReserveTag(8915087U), TaggingUtilities.ReserveTag(8915088U), SPLogType.Engagement, null))
			{
				try
				{
					SPUser currentUser = SPContext.Current.Web.CurrentUser;
					if (currentUser != null)
					{
						SPGroupsUtility.AddToGroupResult addToGroupResult = SPGroupsUtility.TryAddToGroup(currentUser.LoginName, this.groupId);
						if (addToGroupResult == SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8915089U), "AccessRequestJoinGroup:Already member", null);
							return SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER;
						}
						if (addToGroupResult == SPGroupsUtility.AddToGroupResult.SUCCESS)
						{
							spreliabilityMonitor.Success(null);
							return SPGroupsUtility.AddToGroupResult.SUCCESS;
						}
						if (addToGroupResult == SPGroupsUtility.AddToGroupResult.FAILURE_NO_MAILBOX)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17838798U), "AccessRequestJoinGroup:TryAddToGroup failed due to missing mailbox", null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915090U), "AccessRequestJoinGroup:TryAddToGroup failed", null);
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915092U), "AccessRequestJoinGroup:Current user null", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915093U), ex, null);
				}
			}
			return SPGroupsUtility.AddToGroupResult.FAILURE;
		}

		// Token: 0x0601559F RID: 87455 RVA: 0x008386B4 File Offset: 0x008368B4
		private bool IsCurrentUserGroupMember()
		{
			bool flag;
			bool flag2;
			return SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPGroupsUtility.GetMembershipStatus(SPContext.Current.Web.CurrentUser.LoginName, this.groupId, out flag, out flag2) && (flag || flag2);
		}

		// Token: 0x0400DDAB RID: 56747
		private const int _MAX_CONV_INITIAL_DEFAULT = 3;

		// Token: 0x0400DDAC RID: 56748
		private const int _MAX_CONV_MORE_DEFAULT = 50;

		// Token: 0x0400DDAD RID: 56749
		private const string REQUEST_STATUS_QUERY_PARAMETER = "GroupReqStatus";

		// Token: 0x0400DDAE RID: 56750
		protected Label RequestTitle1;

		// Token: 0x0400DDAF RID: 56751
		protected Label RequestTitle2;

		// Token: 0x0400DDB0 RID: 56752
		protected Label PageDescription;

		// Token: 0x0400DDB1 RID: 56753
		protected Panel statusTextPanel;

		// Token: 0x0400DDB2 RID: 56754
		protected Panel mainControlPanel;

		// Token: 0x0400DDB3 RID: 56755
		protected HtmlTextArea txtareaMessage;

		// Token: 0x0400DDB4 RID: 56756
		protected HtmlInputButton btnSendRequest3;

		// Token: 0x0400DDB5 RID: 56757
		protected Repeater repeaterConvTemplate;

		// Token: 0x0400DDB6 RID: 56758
		protected HyperLink showMoreConv;

		// Token: 0x0400DDB7 RID: 56759
		protected Panel groupSeparatorPanel;

		// Token: 0x0400DDB8 RID: 56760
		protected Panel reqTargetPanel;

		// Token: 0x0400DDB9 RID: 56761
		protected Label groupProfileLinkText;

		// Token: 0x0400DDBA RID: 56762
		protected RadioButton reqTargetJoinGroupRadio;

		// Token: 0x0400DDBB RID: 56763
		protected RadioButton reqTargetAccReqRadio;

		// Token: 0x0400DDBC RID: 56764
		protected HiddenField IsGroupMemberField;

		// Token: 0x0400DDBD RID: 56765
		private bool p_newRequest;

		// Token: 0x0400DDBE RID: 56766
		private bool accessRequestSettingsEnabled;

		// Token: 0x0400DDBF RID: 56767
		private string accessRequestDescription;

		// Token: 0x0400DDC0 RID: 56768
		private Guid groupId = Guid.Empty;

		// Token: 0x0400DDC1 RID: 56769
		private bool groupAccessDeniedFlightEnabled;
	}
}
