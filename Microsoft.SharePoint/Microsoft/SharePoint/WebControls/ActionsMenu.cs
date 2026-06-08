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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002368 RID: 9064
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ActionsMenu : ToolBarMenuButton
	{
		// Token: 0x170069E2 RID: 27106
		// (get) Token: 0x060162F9 RID: 90873 RVA: 0x0087F1C2 File Offset: 0x0087D3C2
		public override string Text
		{
			get
			{
				return SPHttpUtility.NoEncode(SPResource.GetString("ToolBarActionsMenu", new object[0]));
			}
		}

		// Token: 0x170069E3 RID: 27107
		// (get) Token: 0x060162FA RID: 90874 RVA: 0x0087F1DC File Offset: 0x0087D3DC
		protected override string DefaultTemplateName
		{
			get
			{
				SPBaseType baseType = this.List.BaseType;
				if (baseType == SPBaseType.Survey)
				{
					return "ToolbarActionsMenuForSurvey";
				}
				return "ToolbarActionsMenu";
			}
		}

		// Token: 0x060162FB RID: 90875 RVA: 0x0087F204 File Offset: 0x0087D404
		protected override void AddMenuItems()
		{
			base.AddMenuItems();
			if (SPMeeting.IsMeetingWorkspaceWeb(this.Web) && (SPMeeting.GetMeetingInformation(this.Web).MeetingCount == -1 || SPMeeting.GetMeetingInformation(this.Web).MeetingCount > 1))
			{
				this.Web.MeetingInformation.InitInstanceInfo();
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InstanceID", SPRequestParameterSource.QueryStringValues);
				if (value != null)
				{
					this.m_fAllMeetings = SPUtility.StsCompareStrings(value, "ALL");
				}
				string text = (this.m_fAllMeetings ? "AllMtgs.gif" : "");
				string text2 = (this.m_fAllMeetings ? "" : "ALL");
				string text3 = base.ViewId.ToString("B").ToUpperInvariant();
				string text4 = string.Concat(new string[]
				{
					SPHttpUtility.UrlPathEncodeEx(SPRibbon.OriginalServerRelativeRequestPath, true),
					"?InstanceID=",
					text2,
					"&View=",
					SPHttpUtility.UrlKeyValueEncode(text3)
				});
				string text5 = "javaScript:SubmitFormPost('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "')";
				string text6 = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemAllMeetings", new object[0]));
				string text7 = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemAllMeetingsDescription", new object[0]));
				MenuItemTemplate menuItemTemplate = this.AddMenuItem("AllMeetings", text6, text, text7, text4, text5);
				menuItemTemplate.RibbonCommand = "AllMeetings";
				menuItemTemplate.UseShortId = true;
				if (menuItemTemplate != null)
				{
					menuItemTemplate.MenuGroupId = 600;
				}
			}
		}

		// Token: 0x060162FC RID: 90876 RVA: 0x0087F390 File Offset: 0x0087D590
		private void RegisterScriptBlock(string strKey, string strScript)
		{
			Control control = this.Context.Items["WikiField"] as Control;
			Type type = typeof(FormField);
			if (control == null)
			{
				control = this;
				type = typeof(ActionsMenu);
			}
			SPPageContentManager.RegisterStartupScript(control, type, strKey, strScript);
		}

		// Token: 0x060162FD RID: 90877 RVA: 0x0087F3DC File Offset: 0x0087D5DC
		protected override void SetMenuItemProperties()
		{
			base.MenuTemplateControl.LargeIconMode = true;
			string text = base.ViewId.ToString("B").ToUpperInvariant();
			ViewType viewType = base.RenderContext.ViewContext.ViewType;
			string qualifier = base.RenderContext.ViewContext.Qualifier;
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncodeEx(SPRibbon.OriginalServerRelativeRequestPath, true));
			string text3 = SPHttpUtility.UrlKeyValueEncode(base.RenderContext.RootFolderUrl);
			MenuItemTemplate menuItemTemplate = base.GetMenuItem("EditInGridButton");
			if (menuItemTemplate != null)
			{
				if (SPUtility.ContextCompatibilityLevel > 14)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					Control control = this.Parent;
					while (control != null && !(control is HtmlForm) && !(control is ListViewWebPart) && !(control is XsltListViewWebPart))
					{
						control = control.Parent;
					}
					WebPart webPart = control as WebPart;
					if (base.View == null || string.IsNullOrEmpty(base.View.Title) || viewType == ViewType.Grid || viewType == ViewType.Calendar || (webPart == null && !SPRibbon.ToolbarRibbonAdapterDataRenderingOnly) || (webPart != null && webPart.IsStandalone) || this.List.DisableGridEditing)
					{
						menuItemTemplate.Visible = false;
					}
					else if (base.DoclibExplorerView)
					{
						menuItemTemplate.Visible = false;
					}
					else if (base.RenderContext.IsInsideDataView)
					{
						menuItemTemplate.Visible = false;
					}
					else if (this.List.HasExternalDataSource)
					{
						menuItemTemplate.Visible = false;
					}
					else if (this.m_fAllMeetings)
					{
						menuItemTemplate.Visible = false;
					}
					else if (this.List.BaseType == SPBaseType.GenericList && this.List.BaseTemplate == SPListTemplateType.DiscussionBoard)
					{
						menuItemTemplate.Visible = false;
					}
					else if (!this.List.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems, true))
					{
						menuItemTemplate.Text = SPResource.GetString("ToolBarMenuItemViewInDatasheet", new object[0]);
						menuItemTemplate.Description = SPResource.GetString("ToolBarMenuItemViewInDatasheetDescription", new object[0]);
						menuItemTemplate.Visible = true;
					}
					else if (!this.Web.DoesUserHavePermissions(SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs))
					{
						menuItemTemplate.Visible = false;
					}
					else
					{
						menuItemTemplate.Text = SPResource.GetString("ToolBarMenuItemEditInDatasheet", new object[0]);
						menuItemTemplate.Description = SPResource.GetString("ToolBarMenuItemEditInDatasheetDescription", new object[0]);
						menuItemTemplate.Visible = true;
					}
					menuItemTemplate.HiddenScript = "(!(browseris.ie) || (browseris.win64bit))";
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javascript:CoreInvoke('EditInGrid','",
						text2,
						"', '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						"')"
					});
				}
			}
			if (viewType != ViewType.Grid || SPUtility.ContextCompatibilityLevel > 14)
			{
				base.HideMenuItemGroup(300);
			}
			else
			{
				base.ShowMenuItemGroup(300);
				menuItemTemplate = base.GetMenuItem("ShowInStdViewButton");
				if (menuItemTemplate != null)
				{
					if (string.IsNullOrEmpty(base.View.Title))
					{
						menuItemTemplate.Visible = false;
					}
					else
					{
						menuItemTemplate.ClientOnClickScript = "javascript:CoreInvoke('ExitGrid','" + text2 + "')";
					}
				}
				menuItemTemplate = base.GetMenuItem("TaskPaneButton");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.ClientOnClickScript = "javascript:" + qualifier + "ShowHideTaskPane(); return false;";
				}
				menuItemTemplate = base.GetMenuItem("TotalsButton");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.ClientOnClickScript = "javascript:" + qualifier + "ShowHideTotalsRow(); return false";
				}
				menuItemTemplate = base.GetMenuItem("RefreshDataButton");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.ClientOnClickScript = "javascript:" + qualifier + "Refresh(); return false;";
				}
				menuItemTemplate = base.GetMenuItem("NewRowButton");
				if (menuItemTemplate != null)
				{
					if (this.List.BaseType == SPBaseType.DocumentLibrary)
					{
						menuItemTemplate.Visible = false;
					}
					else
					{
						menuItemTemplate.ClientOnClickScript = "javascript:" + qualifier + "GridNewRow(); return false;";
					}
				}
			}
			menuItemTemplate = base.GetMenuItem("OpenInExplorer");
			if (menuItemTemplate != null)
			{
				if (this.List.BaseType != SPBaseType.DocumentLibrary || this.List.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					string text4 = base.RenderContext.RootFolderUrl;
					text4 = SPHttpUtility.UrlPathEncodeEx(text4, false);
					text4 = this.Web.Site.MakeFullUrl(text4);
					menuItemTemplate.HiddenScript = "!(SupportsNavigateHttpFolder())";
					menuItemTemplate.ClientOnClickScript = "CoreInvoke('NavigateHttpFolder','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "', '_blank');";
				}
			}
			menuItemTemplate = base.GetMenuItem("DiagramButton");
			if (menuItemTemplate != null)
			{
				if (SPUtility.ContextCompatibilityLevel < 15 && (this.List.BaseTemplate == SPListTemplateType.Tasks || this.List.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy || this.List.BaseTemplate == SPListTemplateType.IssueTracking) && viewType != ViewType.Calendar)
				{
					string text5 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(this.Web.Site.MakeFullUrl(this.List.ParentWebUrl), false));
					string text6 = SPHttpUtility.EcmaScriptStringLiteralEncode("{" + this.List.ID + "}");
					string text7 = ((int)this.List.BaseTemplate).ToString(CultureInfo.InvariantCulture);
					string text8 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.Title);
					string text9 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(base.View.Title));
					string text10 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode("{" + base.View.ID + "}"));
					this.RegisterScriptBlock("diagram_button_js", string.Concat(new string[]
					{
						"var diagramButtonAppName = GetDiagramLaunchInstalled();\nvar diagramBtnText = '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemDiagramTextPrefix", new object[0])),
						"' + diagramButtonAppName + '",
						SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemDiagramTextSuffix", new object[0])),
						"';\n"
					}));
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javaScript:CoreInvoke('ExportDiagram', '", text5, "','", text6, "','", text7, "','", text8, "','", text9,
						"','", text10, "');"
					});
					menuItemTemplate.Visible = true;
					menuItemTemplate.TextScript = "javascript:diagramBtnText";
					menuItemTemplate.HiddenScript = "!diagramButtonAppName";
				}
				else
				{
					menuItemTemplate.Visible = false;
				}
			}
			menuItemTemplate = base.GetMenuItem("ProjectTaskButton");
			if (menuItemTemplate != null)
			{
				if ((this.List.BaseTemplate == SPListTemplateType.Tasks || this.List.BaseTemplate == SPListTemplateType.GanttTasks) && viewType != ViewType.Calendar)
				{
					string text11 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(this.Web.Site.MakeFullUrl(this.List.ParentWebUrl), false));
					string text12 = SPHttpUtility.EcmaScriptStringLiteralEncode("{" + this.List.ID + "}");
					string text13 = ((int)this.List.BaseTemplate).ToString(CultureInfo.InvariantCulture);
					string text14 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.Title);
					string text15 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode(base.View.Title));
					string text16 = ((base.View == null) ? string.Empty : SPHttpUtility.EcmaScriptStringLiteralEncode("{" + base.View.ID + "}"));
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ActionsMenu), "project_task_js", "var projectTaskButtonAppName = 'Microsoft Project';\nvar projectTaskBtnText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemProjectTaskTextPrefix", new object[0])) + "' + projectTaskButtonAppName;\n");
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javaScript:CoreInvoke('OpenTasks', '", text11, "','", text12, "','", text13, "','", text14, "','", text15,
						"','", text16, "');"
					});
					menuItemTemplate.Visible = true;
					menuItemTemplate.TextScript = "javascript:projectTaskBtnText";
					menuItemTemplate.HiddenScript = "!projectTaskButtonAppName";
				}
				else if (this.List.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(this.Web.Site.MakeFullUrl(this.List.ParentWebUrl), false));
					string text17 = SPHttpUtility.EcmaScriptStringLiteralEncode("{" + this.List.ID + "}");
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(ActionsMenu), "project_task_js", "var projectTaskButtonAppName = 'Microsoft Project';\nvar projectTaskBtnText = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemProjectTaskTextPrefix", new object[0])) + "' + projectTaskButtonAppName;\n");
					menuItemTemplate.ClientOnClickScript = "SP.Ribbon.HierarchyTaskList.OpenSchedule(SP.ClientContext.get_current().get_web(), new SP.Guid('" + text17 + "'));";
					menuItemTemplate.Visible = true;
					menuItemTemplate.TextScript = "javascript:projectTaskBtnText";
					menuItemTemplate.HiddenScript = "!projectTaskButtonAppName";
				}
				else
				{
					menuItemTemplate.Visible = false;
				}
			}
			menuItemTemplate = base.GetMenuItem("OfflineButton");
			if (menuItemTemplate != null)
			{
				string syncType = this.List.SyncType;
				if (!string.IsNullOrEmpty(syncType) && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
				{
					string text18;
					if (SPUtility.ContextCompatibilityLevel < 15)
					{
						text18 = string.Concat(new string[]
						{
							"var objStsSync = GetStssyncData('",
							syncType,
							"','",
							SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemOfflineDefaultText", new object[0])),
							"', '', '/",
							SPUtility.ContextLayoutsFolder,
							"/images/menu');\nvar offlineBtnText = '';var offlineBtnImg = '';if(objStsSync){ offlineBtnText = objStsSync.BtnText;\nofflineBtnImg = objStsSync.BtnImagePath;\n}"
						});
					}
					else
					{
						text18 = string.Concat(new string[]
						{
							"var offlineBtnText = '';var offlineBtnImg = '';ExecuteOrDelayUntilScriptLoaded(function() {var objStsSync = GetStssyncData('",
							syncType,
							"','",
							SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ToolBarMenuItemOfflineDefaultText", new object[0])),
							"', '', '/",
							SPUtility.ContextLayoutsFolder,
							"/images/menu');\nif(objStsSync){ offlineBtnText = objStsSync.BtnText;\nofflineBtnImg = objStsSync.BtnImagePath;\n}}, 'strings.js');"
						});
					}
					if (this.List.BaseTemplate == SPListTemplateType.Events && this.List.EnablePeopleSelector)
					{
						SPUser currentUser = this.Web.CurrentUser;
						if (currentUser != null)
						{
							object obj = text18;
							text18 = string.Concat(new object[] { obj, "var offlineBtnUser = ", currentUser.ID, ";\n" });
						}
					}
					this.RegisterScriptBlock("offline_button_js", text18);
					string text19 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(this.Web.Site.MakeFullUrl(this.List.ParentWebUrl), false));
					string text20 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.Web.Title);
					string text21 = SPHttpUtility.EcmaScriptStringLiteralEncode("{" + this.List.ID + "}");
					string text22 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.Title);
					string text23 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(this.List.RootFolderUrl, false));
					string text24 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.RootFolderUrl);
					string text25 = (SPUtility.StsCompareStrings(base.RenderContext.RootFolderUrl, this.List.RootFolderUrl) ? string.Empty : string.Concat(new object[]
					{
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.RenderContext.RootFolderUrl),
						"','",
						this.List.CurrentFolderId
					}));
					if (this.List.BaseTemplate == SPListTemplateType.Events && this.List.EnablePeopleSelector)
					{
						SPUser currentUser2 = this.Web.CurrentUser;
						if (currentUser2 != null)
						{
							text22 = SPHttpUtility.EcmaScriptStringLiteralEncode(currentUser2.Name);
						}
					}
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javaScript:ExportHailStorm('", syncType, "','", text19, "','", text21, "','", text20, "','", text22,
						"','", text23, "','','", text24, text25, "');"
					});
					menuItemTemplate.Visible = true;
					menuItemTemplate.ImageScript = "javascript:offlineBtnImg";
					menuItemTemplate.TextScript = "javascript:offlineBtnText";
					menuItemTemplate.HiddenScript = "!offlineBtnText";
				}
				else
				{
					menuItemTemplate.Visible = false;
				}
			}
			menuItemTemplate = base.GetMenuItem("ExportToSpreadsheet");
			if (menuItemTemplate != null)
			{
				if (this.List.BaseTemplate == SPListTemplateType.DiscussionBoard && this.List.BaseType == SPBaseType.GenericList && base.View != null && base.View.IncludeRootFolder)
				{
					menuItemTemplate.Visible = false;
				}
				else if (this.List.BaseType == SPBaseType.Survey && (base.View == null || !base.View.DefaultView))
				{
					menuItemTemplate.Visible = false;
				}
				else if (this.List.HasExternalDataSource && (this.Web.UIVersion < 15 || this.List.DataSource.UsesFileBackedMetadataCatalog))
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					string text26 = text;
					string text27 = string.Concat(new string[]
					{
						SPHttpUtility.UrlPathEncodeEx(this.List.ParentWebUrl, true),
						(this.List.ParentWebUrl == "/") ? "" : "/",
						"_vti_bin/owssvr.dll?CS=65001&Using=",
						SPUtility.ContextLayoutsFolder,
						"/query.iqy&List=",
						base.ListIdForUrlKeyValue,
						"&View=",
						SPHttpUtility.UrlKeyValueEncode(text26),
						"&RootFolder=",
						text3,
						"&CacheControl=1"
					});
					menuItemTemplate.ClientOnClickScript = "javaScript:ExportList('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text27) + "')";
				}
			}
			menuItemTemplate = base.GetMenuItem("ExportToDatabase");
			if (menuItemTemplate != null)
			{
				if (this.List.BaseType == SPBaseType.DocumentLibrary || this.List.HasExternalDataSource)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					string text28 = SPHttpUtility.UrlPathEncode(this.List.ParentWebUrl, true) + ((this.List.ParentWebUrl == "/") ? "" : "/") + "_vti_bin/owssvr.dll?CS=65001";
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javaScript:ExportToDatabase('",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text28),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.InternalName),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						"', false)"
					});
					this.RegisterScriptBlock("database_button_js", "var databaseBtnText = '';var databaseBtnDesc = '';var fDBInstalled = false;var ExpDatabase = GetDataBaseInstalled();\ntry{ \ndatabaseBtnText = ExpDatabase.MenuTitle;databaseBtnDesc = ExpDatabase.MenuDescription;fDBInstalled = true;\n} catch(e){}");
					menuItemTemplate.TextScript = "javascript:databaseBtnText";
					menuItemTemplate.DescriptionScript = "javascript:databaseBtnDesc";
					menuItemTemplate.HiddenScript = "!fDBInstalled";
				}
			}
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				menuItemTemplate = base.GetMenuItem("TakeOfflineToClient");
				if (menuItemTemplate != null)
				{
					if (this.Web.EffectiveExcludeFromOfflineClient || this.List.EffectiveExcludeFromOfflineClient)
					{
						menuItemTemplate.Visible = false;
					}
					else
					{
						string text29;
						string text30;
						TakeOfflineCommandHelpers.GetScriptCode(this.Web, this.List, base.RenderContext, out text29, out text30);
						menuItemTemplate.ClientOnClickScript = text29;
						menuItemTemplate.HiddenScript = text30;
					}
				}
			}
			menuItemTemplate = base.GetMenuItem("ViewSlideShow");
			if (menuItemTemplate != null)
			{
				int num = 640;
				int num2 = 480;
				if (this.List is SPPictureLibrary)
				{
					SPPictureLibrary sppictureLibrary = (SPPictureLibrary)this.List;
					num = sppictureLibrary.WebImageWidth;
					num2 = sppictureLibrary.WebImageHeight;
				}
				menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
				{
					"ViewSlideShow('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.RootFolderUrl + "/Forms/"),
					"',",
					num.ToString(CultureInfo.InvariantCulture),
					",",
					num2.ToString(CultureInfo.InvariantCulture),
					");"
				});
			}
			menuItemTemplate = base.GetMenuItem("EditPictures");
			if (menuItemTemplate != null)
			{
				if (base.DoclibExplorerView)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					this.RegisterScriptBlock("piclib_check_js", "var hasPicLibCtrl = false;\ntry\n{\n  if (new ActiveXObject(\"OISCTRL.OISClientLauncher\"))\n  {\n     hasPicLibCtrl = true;\n  }\n}\ncatch (e){}\n");
					menuItemTemplate.ClientOnClickScript = "CoreInvoke('EditSelectedImages');";
					menuItemTemplate.HiddenScript = "!hasPicLibCtrl";
				}
			}
			menuItemTemplate = base.GetMenuItem("DeletePictures");
			if (menuItemTemplate != null)
			{
				if (base.DoclibExplorerView)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					menuItemTemplate.ClientOnClickScript = "CoreInvoke('DeleteImages');";
				}
			}
			menuItemTemplate = base.GetMenuItem("DownloadPictures");
			if (menuItemTemplate != null)
			{
				if (base.DoclibExplorerView)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					menuItemTemplate.ClientOnClickScript = "CoreInvoke('DownloadImages');";
					menuItemTemplate.HiddenScript = "!hasPicLibCtrl";
				}
			}
			menuItemTemplate = base.GetMenuItem("SendPictures");
			if (menuItemTemplate != null)
			{
				if (base.DoclibExplorerView)
				{
					menuItemTemplate.Visible = false;
				}
				else
				{
					menuItemTemplate.ClientOnClickScript = "CoreInvoke('SendImages');";
					menuItemTemplate.HiddenScript = "!hasPicLibCtrl";
				}
			}
			string text31 = "&Source=" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncode(SPUtility.GetFullUrl(this.Web.Site, SPRibbon.ToolbarRibbonAdapterDataRenderingOnly ? SPRibbon.OriginalServerRelativeRequestUrl : base.RenderContext.ViewContext.RedirectUrl), true));
			menuItemTemplate = base.GetMenuItem("ChangeOrder");
			if (menuItemTemplate != null)
			{
				if (base.View != null && base.View.OrderedView)
				{
					string text32 = base.WebLayoutsPath + "Reorder.aspx?List=" + base.ListIdForUrlKeyValue + text31;
					text32 = SPHttpUtility.EcmaScriptStringLiteralEncode(text32);
					if (this.Web.UIVersion > 3)
					{
						menuItemTemplate.ClientOnClickScript = string.Concat(new string[] { "javascript:if(typeof(ctx) != 'undefined') CoreInvoke('ShowInPopUI', event, ctx, '", text32, "'); else CoreInvoke('ShowInPopUI', event, null, '", text32, "');" });
					}
					else
					{
						menuItemTemplate.ClientOnClickNavigateUrl = text32;
					}
				}
				else
				{
					menuItemTemplate.Visible = false;
				}
			}
			menuItemTemplate = base.GetMenuItem("ViewRSS");
			if (menuItemTemplate != null)
			{
				if (this.List.AllowRssFeeds)
				{
					string text33 = base.WebLayoutsPath + "listfeed.aspx?List=" + base.ListIdForUrlKeyValue + text31;
					text33 = SPHttpUtility.EcmaScriptStringLiteralEncode(text33);
					menuItemTemplate.ClientOnClickNavigateUrl = text33;
				}
				else
				{
					menuItemTemplate.Visible = false;
				}
			}
			menuItemTemplate = base.GetMenuItem("SubscribeButton");
			if (menuItemTemplate != null)
			{
				if (this.Web.UIVersion < 15 && this.List.HasExternalDataSource)
				{
					menuItemTemplate.Visible = false;
				}
				string text34 = base.WebLayoutsPath + "SubNew.aspx?List=" + base.ListIdForUrlKeyValue + text31;
				text34 = SPHttpUtility.EcmaScriptStringLiteralEncode(text34);
				if (this.Web.UIVersion > 3)
				{
					if (this.List.BaseType == SPBaseType.DocumentLibrary && base.View.BaseViewID != null && base.View.BaseViewID.Equals("3", StringComparison.Ordinal))
					{
						menuItemTemplate.ClientOnClickNavigateUrl = text34;
					}
					else
					{
						menuItemTemplate.ClientOnClickScript = string.Concat(new string[] { "javascript:if(typeof(ctx) != 'undefined') CoreInvoke('ShowInPopUI', event, ctx, '", text34, "'); else CoreInvoke('ShowInPopUI', event, null, '", text34, "');" });
					}
				}
				else
				{
					menuItemTemplate.ClientOnClickNavigateUrl = text34;
				}
			}
			menuItemTemplate = base.GetMenuItem("AddToMyLinksButton");
			if (menuItemTemplate != null)
			{
				if (this.Web.PortalMember)
				{
					string text35 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.Web.PortalUrl);
					string text36 = this.Web.MeetingInformation.InstanceId.ToString(CultureInfo.InvariantCulture);
					string text37 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.Title);
					string text38 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.List.Description);
					string text39 = ((int)this.List.BaseType).ToString(CultureInfo.InvariantCulture);
					string text40 = ((int)this.List.BaseTemplate).ToString(CultureInfo.InvariantCulture);
					menuItemTemplate.ClientOnClickScript = string.Concat(new string[]
					{
						"javaScript:PortalPinToMyPage(document.forms[MSOWebPartPageFormName],'", text35, "','", text36, "','", text37, "','", text38, "','", text2,
						"','", text39, "','", text40, "');"
					});
					menuItemTemplate.Visible = true;
					menuItemTemplate.Description = SPUtility.FormatStringWithListType(SPResource.GetString("ToolBarMenuItemMyLinksDescription", new object[0]), this.List, true);
				}
				else
				{
					menuItemTemplate.Visible = false;
				}
			}
			base.MenuControl.ID = "ListActionsMenu";
			base.MenuControl.UseShortId = true;
		}

		// Token: 0x0400E374 RID: 58228
		private bool m_fAllMeetings;
	}
}
