using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ActionsMenu : ToolBarMenuButton
{
	private bool m_fAllMeetings;

	public override string Text => SPHttpUtility.NoEncode(SPResource.GetString("ToolBarActionsMenu"));

	protected override string DefaultTemplateName
	{
		get
		{
			SPBaseType baseType = List.BaseType;
			if (baseType == SPBaseType.Survey)
			{
				return "ToolbarActionsMenuForSurvey";
			}
			return "ToolbarActionsMenu";
		}
	}

	protected override void AddMenuItems()
	{
		base.AddMenuItems();
		if (SPMeeting.IsMeetingWorkspaceWeb(Web) && (SPMeeting.GetMeetingInformation(Web).MeetingCount == -1 || SPMeeting.GetMeetingInformation(Web).MeetingCount > 1))
		{
			Web.MeetingInformation.InitInstanceInfo();
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "InstanceID", SPRequestParameterSource.QueryStringValues);
			if (value != null)
			{
				m_fAllMeetings = SPUtility.StsCompareStrings(value, "ALL");
			}
			string imageUrl = (m_fAllMeetings ? "AllMtgs.gif" : "");
			string text = (m_fAllMeetings ? "" : "ALL");
			string keyOrValueToEncode = base.ViewId.ToString("B").ToUpperInvariant();
			string text2 = SPHttpUtility.UrlPathEncodeEx(SPRibbon.OriginalServerRelativeRequestPath, allowHashParameter: true) + "?InstanceID=" + text + "&View=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode);
			string onClickScript = "javaScript:SubmitFormPost('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "')";
			string displayName = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemAllMeetings"));
			string description = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemAllMeetingsDescription"));
			MenuItemTemplate menuItemTemplate = AddMenuItem("AllMeetings", displayName, imageUrl, description, text2, onClickScript);
			menuItemTemplate.RibbonCommand = "AllMeetings";
			menuItemTemplate.UseShortId = true;
			if (menuItemTemplate != null)
			{
				menuItemTemplate.MenuGroupId = 600;
			}
		}
	}

	private void RegisterScriptBlock(string strKey, string strScript)
	{
		Control control = Context.Items["WikiField"] as Control;
		Type typeFromHandle = typeof(FormField);
		if (control == null)
		{
			control = this;
			typeFromHandle = typeof(ActionsMenu);
		}
		SPPageContentManager.RegisterStartupScript(control, typeFromHandle, strKey, strScript);
	}

	protected override void SetMenuItemProperties()
	{
		base.MenuTemplateControl.LargeIconMode = true;
		string text = base.ViewId.ToString("B").ToUpperInvariant();
		ViewType viewType = base.RenderContext.ViewContext.ViewType;
		string qualifier = base.RenderContext.ViewContext.Qualifier;
		string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(SPRibbon.OriginalServerRelativeRequestPath, allowHashParameter: true));
		string text3 = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
		MenuItemTemplate menuItem = GetMenuItem("EditInGridButton");
		if (menuItem != null)
		{
			if (SPUtility.ContextCompatibilityLevel > 14)
			{
				menuItem.Visible = false;
			}
			else
			{
				Control parent = Parent;
				while (parent != null && !(parent is HtmlForm) && !(parent is ListViewWebPart) && !(parent is XsltListViewWebPart))
				{
					parent = parent.Parent;
				}
				WebPart webPart = parent as WebPart;
				if (base.View == null || string.IsNullOrEmpty(base.View.Title) || viewType == ViewType.Grid || viewType == ViewType.Calendar || (webPart == null && !SPRibbon.ToolbarRibbonAdapterDataRenderingOnly) || (webPart != null && webPart.IsStandalone) || List.DisableGridEditing)
				{
					menuItem.Visible = false;
				}
				else if (base.DoclibExplorerView)
				{
					menuItem.Visible = false;
				}
				else if (base.RenderContext.IsInsideDataView)
				{
					menuItem.Visible = false;
				}
				else if (List.HasExternalDataSource)
				{
					menuItem.Visible = false;
				}
				else if (m_fAllMeetings)
				{
					menuItem.Visible = false;
				}
				else if (List.BaseType == SPBaseType.GenericList && List.BaseTemplate == SPListTemplateType.DiscussionBoard)
				{
					menuItem.Visible = false;
				}
				else if (!List.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems, checkFolder: true))
				{
					menuItem.Text = SPResource.GetString("ToolBarMenuItemViewInDatasheet");
					menuItem.Description = SPResource.GetString("ToolBarMenuItemViewInDatasheetDescription");
					menuItem.Visible = true;
				}
				else if (!Web.DoesUserHavePermissions(SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs))
				{
					menuItem.Visible = false;
				}
				else
				{
					menuItem.Text = SPResource.GetString("ToolBarMenuItemEditInDatasheet");
					menuItem.Description = SPResource.GetString("ToolBarMenuItemEditInDatasheetDescription");
					menuItem.Visible = true;
				}
				menuItem.HiddenScript = "(!(browseris.ie) || (browseris.win64bit))";
				menuItem.ClientOnClickScript = "javascript:CoreInvoke('EditInGrid','" + text2 + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
			}
		}
		if (viewType != ViewType.Grid || SPUtility.ContextCompatibilityLevel > 14)
		{
			HideMenuItemGroup(300);
		}
		else
		{
			ShowMenuItemGroup(300);
			menuItem = GetMenuItem("ShowInStdViewButton");
			if (menuItem != null)
			{
				if (string.IsNullOrEmpty(base.View.Title))
				{
					menuItem.Visible = false;
				}
				else
				{
					menuItem.ClientOnClickScript = "javascript:CoreInvoke('ExitGrid','" + text2 + "')";
				}
			}
			menuItem = GetMenuItem("TaskPaneButton");
			if (menuItem != null)
			{
				menuItem.ClientOnClickScript = "javascript:" + qualifier + "ShowHideTaskPane(); return false;";
			}
			menuItem = GetMenuItem("TotalsButton");
			if (menuItem != null)
			{
				menuItem.ClientOnClickScript = "javascript:" + qualifier + "ShowHideTotalsRow(); return false";
			}
			menuItem = GetMenuItem("RefreshDataButton");
			if (menuItem != null)
			{
				menuItem.ClientOnClickScript = "javascript:" + qualifier + "Refresh(); return false;";
			}
			menuItem = GetMenuItem("NewRowButton");
			if (menuItem != null)
			{
				if (List.BaseType == SPBaseType.DocumentLibrary)
				{
					menuItem.Visible = false;
				}
				else
				{
					menuItem.ClientOnClickScript = "javascript:" + qualifier + "GridNewRow(); return false;";
				}
			}
		}
		menuItem = GetMenuItem("OpenInExplorer");
		if (menuItem != null)
		{
			if (List.BaseType != SPBaseType.DocumentLibrary || List.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				menuItem.Visible = false;
			}
			else
			{
				string rootFolderUrl = base.RenderContext.RootFolderUrl;
				rootFolderUrl = SPHttpUtility.UrlPathEncodeEx(rootFolderUrl, allowHashParameter: false);
				rootFolderUrl = Web.Site.MakeFullUrl(rootFolderUrl);
				menuItem.HiddenScript = "!(SupportsNavigateHttpFolder())";
				menuItem.ClientOnClickScript = "CoreInvoke('NavigateHttpFolder','" + SPHttpUtility.EcmaScriptStringLiteralEncode(rootFolderUrl) + "', '_blank');";
			}
		}
		menuItem = GetMenuItem("DiagramButton");
		if (menuItem != null)
		{
			if (SPUtility.ContextCompatibilityLevel < 15 && (List.BaseTemplate == SPListTemplateType.Tasks || List.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy || List.BaseTemplate == SPListTemplateType.IssueTracking) && viewType != ViewType.Calendar)
			{
				string text4 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(Web.Site.MakeFullUrl(List.ParentWebUrl), allowHashParameter: false));
				string text5 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Concat("{", List.ID, "}"));
				string text6 = ((int)List.BaseTemplate).ToString(CultureInfo.InvariantCulture);
				string text7 = SPHttpUtility.EcmaScriptStringLiteralEncode(List.Title);
				string text8 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(base.View.Title));
				string text9 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(string.Concat("{", base.View.ID, "}")));
				RegisterScriptBlock("diagram_button_js", "var diagramButtonAppName = GetDiagramLaunchInstalled();\nvar diagramBtnText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemDiagramTextPrefix")) + "' + diagramButtonAppName + '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemDiagramTextSuffix")) + "';\n");
				menuItem.ClientOnClickScript = "javaScript:CoreInvoke('ExportDiagram', '" + text4 + "','" + text5 + "','" + text6 + "','" + text7 + "','" + text8 + "','" + text9 + "');";
				menuItem.Visible = true;
				menuItem.TextScript = "javascript:diagramBtnText";
				menuItem.HiddenScript = "!diagramButtonAppName";
			}
			else
			{
				menuItem.Visible = false;
			}
		}
		menuItem = GetMenuItem("ProjectTaskButton");
		if (menuItem != null)
		{
			if ((List.BaseTemplate == SPListTemplateType.Tasks || List.BaseTemplate == SPListTemplateType.GanttTasks) && viewType != ViewType.Calendar)
			{
				string text10 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(Web.Site.MakeFullUrl(List.ParentWebUrl), allowHashParameter: false));
				string text11 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Concat("{", List.ID, "}"));
				string text12 = ((int)List.BaseTemplate).ToString(CultureInfo.InvariantCulture);
				string text13 = SPHttpUtility.EcmaScriptStringLiteralEncode(List.Title);
				string text14 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(base.View.Title));
				string text15 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(string.Concat("{", base.View.ID, "}")));
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ActionsMenu), "project_task_js", "var projectTaskButtonAppName = 'Microsoft Project';\nvar projectTaskBtnText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemProjectTaskTextPrefix")) + "' + projectTaskButtonAppName;\n");
				menuItem.ClientOnClickScript = "javaScript:CoreInvoke('OpenTasks', '" + text10 + "','" + text11 + "','" + text12 + "','" + text13 + "','" + text14 + "','" + text15 + "');";
				menuItem.Visible = true;
				menuItem.TextScript = "javascript:projectTaskBtnText";
				menuItem.HiddenScript = "!projectTaskButtonAppName";
			}
			else if (List.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(Web.Site.MakeFullUrl(List.ParentWebUrl), allowHashParameter: false));
				string text16 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Concat("{", List.ID, "}"));
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ActionsMenu), "project_task_js", "var projectTaskButtonAppName = 'Microsoft Project';\nvar projectTaskBtnText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemProjectTaskTextPrefix")) + "' + projectTaskButtonAppName;\n");
				menuItem.ClientOnClickScript = "SP.Ribbon.HierarchyTaskList.OpenSchedule(SP.ClientContext.get_current().get_web(), new SP.Guid('" + text16 + "'));";
				menuItem.Visible = true;
				menuItem.TextScript = "javascript:projectTaskBtnText";
				menuItem.HiddenScript = "!projectTaskButtonAppName";
			}
			else
			{
				menuItem.Visible = false;
			}
		}
		menuItem = GetMenuItem("OfflineButton");
		if (menuItem != null)
		{
			string syncType = List.SyncType;
			if (!string.IsNullOrEmpty(syncType) && List.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
			{
				string text17 = null;
				text17 = ((SPUtility.ContextCompatibilityLevel >= 15) ? ("var offlineBtnText = '';var offlineBtnImg = '';ExecuteOrDelayUntilScriptLoaded(function() {var objStsSync = GetStssyncData('" + syncType + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemOfflineDefaultText")) + "', '', '/" + SPUtility.ContextLayoutsFolder + "/images/menu');\nif(objStsSync){ offlineBtnText = objStsSync.BtnText;\nofflineBtnImg = objStsSync.BtnImagePath;\n}}, 'strings.js');") : ("var objStsSync = GetStssyncData('" + syncType + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemOfflineDefaultText")) + "', '', '/" + SPUtility.ContextLayoutsFolder + "/images/menu');\nvar offlineBtnText = '';var offlineBtnImg = '';if(objStsSync){ offlineBtnText = objStsSync.BtnText;\nofflineBtnImg = objStsSync.BtnImagePath;\n}"));
				if (List.BaseTemplate == SPListTemplateType.Events && List.EnablePeopleSelector)
				{
					SPUser currentUser = Web.CurrentUser;
					if (currentUser != null)
					{
						object obj = text17;
						text17 = string.Concat(obj, "var offlineBtnUser = ", currentUser.ID, ";\n");
					}
				}
				RegisterScriptBlock("offline_button_js", text17);
				string text18 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(Web.Site.MakeFullUrl(List.ParentWebUrl), allowHashParameter: false));
				string text19 = SPHttpUtility.EcmaScriptStringLiteralEncode(Web.Title);
				string text20 = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Concat("{", List.ID, "}"));
				string text21 = SPHttpUtility.EcmaScriptStringLiteralEncode(List.Title);
				string text22 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(List.RootFolderUrl, allowHashParameter: false));
				string text23 = SPHttpUtility.EcmaScriptStringLiteralEncode(List.RootFolderUrl);
				string text24 = (SPUtility.StsCompareStrings(base.RenderContext.RootFolderUrl, List.RootFolderUrl) ? string.Empty : ("','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.RenderContext.RootFolderUrl) + "','" + List.CurrentFolderId));
				if (List.BaseTemplate == SPListTemplateType.Events && List.EnablePeopleSelector)
				{
					SPUser currentUser2 = Web.CurrentUser;
					if (currentUser2 != null)
					{
						text21 = SPHttpUtility.EcmaScriptStringLiteralEncode(currentUser2.Name);
					}
				}
				menuItem.ClientOnClickScript = "javaScript:ExportHailStorm('" + syncType + "','" + text18 + "','" + text20 + "','" + text19 + "','" + text21 + "','" + text22 + "','','" + text23 + text24 + "');";
				menuItem.Visible = true;
				menuItem.ImageScript = "javascript:offlineBtnImg";
				menuItem.TextScript = "javascript:offlineBtnText";
				menuItem.HiddenScript = "!offlineBtnText";
			}
			else
			{
				menuItem.Visible = false;
			}
		}
		menuItem = GetMenuItem("ExportToSpreadsheet");
		if (menuItem != null)
		{
			if (List.BaseTemplate == SPListTemplateType.DiscussionBoard && List.BaseType == SPBaseType.GenericList && base.View != null && base.View.IncludeRootFolder)
			{
				menuItem.Visible = false;
			}
			else if (List.BaseType == SPBaseType.Survey && (base.View == null || !base.View.DefaultView))
			{
				menuItem.Visible = false;
			}
			else if (List.HasExternalDataSource && (Web.UIVersion < 15 || List.DataSource.UsesFileBackedMetadataCatalog))
			{
				menuItem.Visible = false;
			}
			else
			{
				string keyOrValueToEncode = text;
				string scriptLiteralToEncode = SPHttpUtility.UrlPathEncodeEx(List.ParentWebUrl, allowHashParameter: true) + ((List.ParentWebUrl == "/") ? "" : "/") + "_vti_bin/owssvr.dll?CS=65001&Using=" + SPUtility.ContextLayoutsFolder + "/query.iqy&List=" + base.ListIdForUrlKeyValue + "&View=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&RootFolder=" + text3 + "&CacheControl=1";
				menuItem.ClientOnClickScript = "javaScript:ExportList('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "')";
			}
		}
		menuItem = GetMenuItem("ExportToDatabase");
		if (menuItem != null)
		{
			if (List.BaseType == SPBaseType.DocumentLibrary || List.HasExternalDataSource)
			{
				menuItem.Visible = false;
			}
			else
			{
				string scriptLiteralToEncode2 = SPHttpUtility.UrlPathEncode(List.ParentWebUrl, allowHashParameter: true) + ((List.ParentWebUrl == "/") ? "" : "/") + "_vti_bin/owssvr.dll?CS=65001";
				menuItem.ClientOnClickScript = "javaScript:ExportToDatabase('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(List.InternalName) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', false)";
				RegisterScriptBlock("database_button_js", "var databaseBtnText = '';var databaseBtnDesc = '';var fDBInstalled = false;var ExpDatabase = GetDataBaseInstalled();\ntry{ \ndatabaseBtnText = ExpDatabase.MenuTitle;databaseBtnDesc = ExpDatabase.MenuDescription;fDBInstalled = true;\n} catch(e){}");
				menuItem.TextScript = "javascript:databaseBtnText";
				menuItem.DescriptionScript = "javascript:databaseBtnDesc";
				menuItem.HiddenScript = "!fDBInstalled";
			}
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			menuItem = GetMenuItem("TakeOfflineToClient");
			if (menuItem != null)
			{
				if (Web.EffectiveExcludeFromOfflineClient || List.EffectiveExcludeFromOfflineClient)
				{
					menuItem.Visible = false;
				}
				else
				{
					TakeOfflineCommandHelpers.GetScriptCode(Web, List, base.RenderContext, out var takeOfflineToClient, out var takeOfflineDisabledScriptBooleanExpression);
					menuItem.ClientOnClickScript = takeOfflineToClient;
					menuItem.HiddenScript = takeOfflineDisabledScriptBooleanExpression;
				}
			}
		}
		menuItem = GetMenuItem("ViewSlideShow");
		if (menuItem != null)
		{
			int num = 640;
			int num2 = 480;
			if (List is SPPictureLibrary)
			{
				SPPictureLibrary sPPictureLibrary = (SPPictureLibrary)List;
				num = sPPictureLibrary.WebImageWidth;
				num2 = sPPictureLibrary.WebImageHeight;
			}
			menuItem.ClientOnClickScript = "ViewSlideShow('" + SPHttpUtility.EcmaScriptStringLiteralEncode(List.RootFolderUrl + "/Forms/") + "'," + num.ToString(CultureInfo.InvariantCulture) + "," + num2.ToString(CultureInfo.InvariantCulture) + ");";
		}
		menuItem = GetMenuItem("EditPictures");
		if (menuItem != null)
		{
			if (base.DoclibExplorerView)
			{
				menuItem.Visible = false;
			}
			else
			{
				RegisterScriptBlock("piclib_check_js", "var hasPicLibCtrl = false;\ntry\n{\n  if (new ActiveXObject(\"OISCTRL.OISClientLauncher\"))\n  {\n     hasPicLibCtrl = true;\n  }\n}\ncatch (e){}\n");
				menuItem.ClientOnClickScript = "CoreInvoke('EditSelectedImages');";
				menuItem.HiddenScript = "!hasPicLibCtrl";
			}
		}
		menuItem = GetMenuItem("DeletePictures");
		if (menuItem != null)
		{
			if (base.DoclibExplorerView)
			{
				menuItem.Visible = false;
			}
			else
			{
				menuItem.ClientOnClickScript = "CoreInvoke('DeleteImages');";
			}
		}
		menuItem = GetMenuItem("DownloadPictures");
		if (menuItem != null)
		{
			if (base.DoclibExplorerView)
			{
				menuItem.Visible = false;
			}
			else
			{
				menuItem.ClientOnClickScript = "CoreInvoke('DownloadImages');";
				menuItem.HiddenScript = "!hasPicLibCtrl";
			}
		}
		menuItem = GetMenuItem("SendPictures");
		if (menuItem != null)
		{
			if (base.DoclibExplorerView)
			{
				menuItem.Visible = false;
			}
			else
			{
				menuItem.ClientOnClickScript = "CoreInvoke('SendImages');";
				menuItem.HiddenScript = "!hasPicLibCtrl";
			}
		}
		string text25 = "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(SPUtility.GetFullUrl(Web.Site, SPRibbon.ToolbarRibbonAdapterDataRenderingOnly ? SPRibbon.OriginalServerRelativeRequestUrl : base.RenderContext.ViewContext.RedirectUrl), allowHashParameter: true));
		menuItem = GetMenuItem("ChangeOrder");
		if (menuItem != null)
		{
			if (base.View != null && base.View.OrderedView)
			{
				string scriptLiteralToEncode3 = base.WebLayoutsPath + "Reorder.aspx?List=" + base.ListIdForUrlKeyValue + text25;
				scriptLiteralToEncode3 = SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode3);
				if (Web.UIVersion > 3)
				{
					menuItem.ClientOnClickScript = "javascript:if(typeof(ctx) != 'undefined') CoreInvoke('ShowInPopUI', event, ctx, '" + scriptLiteralToEncode3 + "'); else CoreInvoke('ShowInPopUI', event, null, '" + scriptLiteralToEncode3 + "');";
				}
				else
				{
					menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode3;
				}
			}
			else
			{
				menuItem.Visible = false;
			}
		}
		menuItem = GetMenuItem("ViewRSS");
		if (menuItem != null)
		{
			if (List.AllowRssFeeds)
			{
				string scriptLiteralToEncode4 = base.WebLayoutsPath + "listfeed.aspx?List=" + base.ListIdForUrlKeyValue + text25;
				scriptLiteralToEncode4 = SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode4);
				menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode4;
			}
			else
			{
				menuItem.Visible = false;
			}
		}
		menuItem = GetMenuItem("SubscribeButton");
		if (menuItem != null)
		{
			if (Web.UIVersion < 15 && List.HasExternalDataSource)
			{
				menuItem.Visible = false;
			}
			string scriptLiteralToEncode5 = base.WebLayoutsPath + "SubNew.aspx?List=" + base.ListIdForUrlKeyValue + text25;
			scriptLiteralToEncode5 = SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode5);
			if (Web.UIVersion > 3)
			{
				if (List.BaseType == SPBaseType.DocumentLibrary && base.View.BaseViewID != null && base.View.BaseViewID.Equals("3", StringComparison.Ordinal))
				{
					menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode5;
				}
				else
				{
					menuItem.ClientOnClickScript = "javascript:if(typeof(ctx) != 'undefined') CoreInvoke('ShowInPopUI', event, ctx, '" + scriptLiteralToEncode5 + "'); else CoreInvoke('ShowInPopUI', event, null, '" + scriptLiteralToEncode5 + "');";
				}
			}
			else
			{
				menuItem.ClientOnClickNavigateUrl = scriptLiteralToEncode5;
			}
		}
		menuItem = GetMenuItem("AddToMyLinksButton");
		if (menuItem != null)
		{
			if (Web.PortalMember)
			{
				string text26 = SPHttpUtility.EcmaScriptStringLiteralEncode(Web.PortalUrl);
				string text27 = Web.MeetingInformation.InstanceId.ToString(CultureInfo.InvariantCulture);
				string text28 = SPHttpUtility.EcmaScriptStringLiteralEncode(List.Title);
				string text29 = SPHttpUtility.EcmaScriptStringLiteralEncode(List.Description);
				string text30 = ((int)List.BaseType).ToString(CultureInfo.InvariantCulture);
				string text31 = ((int)List.BaseTemplate).ToString(CultureInfo.InvariantCulture);
				menuItem.ClientOnClickScript = "javaScript:PortalPinToMyPage(document.forms[MSOWebPartPageFormName],'" + text26 + "','" + text27 + "','" + text28 + "','" + text29 + "','" + text2 + "','" + text30 + "','" + text31 + "');";
				menuItem.Visible = true;
				menuItem.Description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemMyLinksDescription"), List, bInLowerCase: true);
			}
			else
			{
				menuItem.Visible = false;
			}
		}
		base.MenuControl.ID = "ListActionsMenu";
		base.MenuControl.UseShortId = true;
	}
}
