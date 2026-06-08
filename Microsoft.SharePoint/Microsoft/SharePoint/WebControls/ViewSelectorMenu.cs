using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002371 RID: 9073
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ViewSelectorMenu : ToolBarMenuButton
	{
		// Token: 0x170069EC RID: 27116
		// (get) Token: 0x06016317 RID: 90903 RVA: 0x00880ED8 File Offset: 0x0087F0D8
		public override string Text
		{
			get
			{
				if (base.View == null)
				{
					return "";
				}
				if (base.View.Title.Length > 40)
				{
					return base.View.Title.Substring(0, 40) + "...";
				}
				return base.View.Title;
			}
		}

		// Token: 0x06016318 RID: 90904 RVA: 0x00880F30 File Offset: 0x0087F130
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			string text = "false";
			string text2 = "false";
			string text3 = "false";
			string text4 = "false";
			string text5 = " false";
			if (string.IsNullOrEmpty(base.AccessKey))
			{
				base.AccessKey = SPResource.GetString("ViewSelectorMenuOpenAK", new object[0]);
			}
			string text6 = base.ViewId.ToString("B").ToUpperInvariant();
			string text7 = this.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			if (SPUtility.ViewSelectorMenuCanShowViewOption(this.List, base.View, ViewSelectorMenuOptions.Repair))
			{
				text = "true";
			}
			if (SPUtility.ViewSelectorMenuCanShowViewOption(this.List, base.View, ViewSelectorMenuOptions.Merge))
			{
				text2 = "true";
			}
			if (SPUtility.ViewSelectorMenuCanShowViewOption(this.List, base.View, ViewSelectorMenuOptions.Create))
			{
				text4 = "true";
			}
			if (SPUtility.ViewSelectorMenuCanShowViewOption(this.List, base.View, ViewSelectorMenuOptions.Edit))
			{
				text3 = "true";
			}
			if (SPUtility.ViewSelectorMenuCanShowViewOption(this.List, base.View, ViewSelectorMenuOptions.Approve))
			{
				text5 = "true";
			}
			base.CreateChildControls();
			base.MenuControl.HoverCellActiveCssClass = "ms-viewselectorhover";
			base.MenuControl.HoverCellInActiveCssClass = "ms-viewselector";
			base.MenuTemplateControl.CompactMode = true;
			if (SPContext.Current == null || !SPContext.Current.IsDesignTime)
			{
				string text8 = "{{showRepairView : {0}, showMergeView : {1}, showEditView: {2}, showCreateView: {3}, showApproverView: {4}, listId: {5}, viewId: {6}, viewParameters: {7}}}";
				this.m_strViewSelectorOptions = string.Format(CultureInfo.InvariantCulture, text8, new object[]
				{
					text,
					text2,
					text3,
					text4,
					text5,
					"'" + SPHttpUtility.EcmaScriptStringLiteralEncode(text7) + "'",
					"'" + SPHttpUtility.EcmaScriptStringLiteralEncode(text6) + "'",
					"'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.UrlParametersToKeep) + "'"
				});
				string text9 = string.Concat(new string[]
				{
					"CoreInvoke('showViewSelector',event,document.getElementById('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.Parent.ClientID.ToString()),
					"'),",
					this.m_strViewSelectorOptions,
					");"
				});
				base.MenuControl.ClientAlternativeOnClickScript = text9;
				ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
				SPToolbarRibbonAdapter sptoolbarRibbonAdapter = (SPToolbarRibbonAdapter)base.RenderContext.CurrentPageComponent;
				if (sptoolbarRibbonAdapter != null)
				{
					sptoolbarRibbonAdapter.SetViewMenuOptions(this.m_strViewSelectorOptions);
				}
			}
			if (base.MenuTemplateControl is FeatureMenuTemplate)
			{
				FeatureMenuTemplate featureMenuTemplate = base.MenuTemplateControl as FeatureMenuTemplate;
				featureMenuTemplate.FeatureScope = "Site";
				featureMenuTemplate.Location = "Microsoft.SharePoint.StandardMenu";
				featureMenuTemplate.GroupId = "ViewSelectorMenu";
				featureMenuTemplate.UseShortId = true;
			}
		}

		// Token: 0x06016319 RID: 90905 RVA: 0x008811F0 File Offset: 0x0087F3F0
		protected override void AddMenuItems()
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			string text = base.ViewId.ToString("B").ToUpperInvariant();
			SPContentTypeId spcontentTypeId = SPBuiltInContentTypeId.RootOfList;
			if (this.List.ContentTypesEnabled)
			{
				spcontentTypeId = base.RenderContext.ViewContext.FolderContentTypeId;
			}
			SPContext spcontext = SPContext.Current;
			SPViewCollection spviewCollection;
			if (spcontext != null && spcontext.ForceUpdateViews)
			{
				spviewCollection = this.List.Views;
			}
			else
			{
				spviewCollection = this.List.LightweightViews;
			}
			int num = 100;
			int num2 = 1;
			SPView spview = spviewCollection.DefaultView;
			if (spcontentTypeId != SPBuiltInContentTypeId.RootOfList)
			{
				spview = spviewCollection.GetDefaultViewForContentType(spcontentTypeId);
			}
			if (spview != null)
			{
				this.AddViewMenuItem("DefaultView", num, spview);
			}
			ArrayList arrayList3 = new ArrayList();
			foreach (object obj in spviewCollection)
			{
				SPView spview2 = (SPView)obj;
				arrayList3.Add(spview2);
			}
			try
			{
				StringComparer stringComparer = StringComparer.Create(Thread.CurrentThread.CurrentUICulture, true);
				arrayList3.Sort(new ViewSelectorMenu.ViewComparer(stringComparer));
			}
			catch
			{
			}
			num += 100;
			foreach (object obj2 in arrayList3)
			{
				SPView spview3 = (SPView)obj2;
				if (!spview3.RequiresClientIntegration || this.List.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
				{
					if (spview3.Hidden || (spview != null && spview3.ID == spview.ID))
					{
						bool flag = true;
						if (!spview3.DefaultView && this.List.BaseType == SPBaseType.DocumentLibrary && spview3.BaseViewID == "9" && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
						{
							Guid guid = new Guid("{11851948-B05E-41be-9D9F-BC3BF55D1DE3}");
							if (this.List.Fields.GetFieldById(guid, false) != null)
							{
								flag = false;
							}
						}
						if (!spview3.DefaultView && this.List.BaseType == SPBaseType.DocumentLibrary && spview3.BaseViewID == "7" && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.OpenItems))
						{
							Guid guid2 = new Guid("{086F2B30-460C-4251-B75A-DA88A5B205C1}");
							if (this.List.Fields.GetFieldById(guid2, false) != null)
							{
								flag = false;
							}
						}
						if (!spview3.DefaultView && this.List.BaseTemplate == SPListTemplateType.MeetingUser && spview3.BaseViewID == "2" && this.List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists))
						{
							flag = false;
						}
						if (flag)
						{
							continue;
						}
					}
					if (!this.List.ContentTypesEnabled || !(spview3.ContentTypeId != SPBuiltInContentTypeId.System) || !(spview3.ContentTypeId != spcontentTypeId))
					{
						if (this.List.EnableModeration)
						{
							if (spview3.ModerationType == "Moderator")
							{
								if (this.List.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems))
								{
									arrayList.Add(spview3);
									continue;
								}
								continue;
							}
							else if (spview3.ModerationType == "Contributor")
							{
								arrayList.Add(spview3);
								continue;
							}
						}
						if (!spview3.PersonalView)
						{
							if (!string.IsNullOrEmpty(spview3.Title))
							{
								arrayList2.Add(spview3);
							}
						}
						else
						{
							string text2 = "View" + num2.ToString(CultureInfo.InvariantCulture);
							this.AddViewMenuItem(text2, num, spview3);
							num2++;
						}
					}
				}
			}
			num += 100;
			foreach (object obj3 in arrayList2)
			{
				SPView spview4 = (SPView)obj3;
				string text2 = "View" + num2.ToString(CultureInfo.InvariantCulture);
				this.AddViewMenuItem(text2, num, spview4);
				num2++;
			}
			num += 100;
			if (this.List.EnableModeration)
			{
				foreach (object obj4 in arrayList)
				{
					SPView spview5 = (SPView)obj4;
					string text2 = "View" + num2.ToString(CultureInfo.InvariantCulture);
					this.AddViewMenuItem(text2, num, spview5);
					num2++;
				}
			}
			num += 100;
			string text3 = SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString()));
			if (this.List.BaseType != SPBaseType.Survey && (this.List.BaseType != SPBaseType.DocumentLibrary || base.View == null || !(base.View.BaseViewID == "9")))
			{
				base.MenuTemplateControl.Controls.Add(new MenuSeparatorTemplate());
				string text4;
				string text5;
				MenuItemTemplate menuItemTemplate;
				if (base.View != null && !base.View.ReadOnlyView)
				{
					text4 = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemModifyView", new object[0]));
					text5 = string.Concat(new string[]
					{
						base.WebLayoutsPath,
						"ViewEdit.aspx?List=",
						base.ListIdForUrlKeyValue,
						"&View=",
						SPHttpUtility.UrlKeyValueEncode(text),
						"&Source=",
						text3
					});
					menuItemTemplate = new MenuItemTemplate();
					menuItemTemplate.ID = "ModifyView";
					menuItemTemplate.Sequence = 100;
					menuItemTemplate.MenuGroupId = num;
					menuItemTemplate.Text = text4;
					if (base.View != null && base.View.PersonalView)
					{
						menuItemTemplate.Permissions = SPBasePermissions.ManagePersonalViews | SPBasePermissions.ManageLists;
					}
					else
					{
						menuItemTemplate.Permissions = SPBasePermissions.ManageLists;
					}
					menuItemTemplate.PermissionMode = PermissionMode.Any;
					menuItemTemplate.PermissionContext = PermissionContext.CurrentList;
					menuItemTemplate.UseShortId = true;
					menuItemTemplate.ClientOnClickNavigateUrl = text5;
					menuItemTemplate.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/ModifyThisView16.png");
					base.MenuTemplateControl.Controls.Add(menuItemTemplate);
				}
				text4 = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemAddView", new object[0]));
				text5 = string.Concat(new string[] { base.WebLayoutsPath, "ViewType.aspx?List=", base.ListIdForUrlKeyValue, "&Source=", text3 });
				menuItemTemplate = new MenuItemTemplate();
				menuItemTemplate.ID = "CreateView";
				menuItemTemplate.Sequence = 200;
				menuItemTemplate.MenuGroupId = num;
				menuItemTemplate.Text = text4;
				menuItemTemplate.Permissions = SPBasePermissions.ManagePersonalViews | SPBasePermissions.ManageLists;
				menuItemTemplate.PermissionMode = PermissionMode.Any;
				menuItemTemplate.PermissionContext = PermissionContext.CurrentList;
				menuItemTemplate.UseShortId = true;
				menuItemTemplate.ClientOnClickNavigateUrl = text5;
				menuItemTemplate.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/CreateListViewHS.png");
				base.MenuTemplateControl.Controls.Add(menuItemTemplate);
			}
		}

		// Token: 0x0601631A RID: 90906 RVA: 0x00881960 File Offset: 0x0087FB60
		protected override void SetMenuItemProperties()
		{
			base.SetMenuItemProperties();
			base.MenuControl.ID = "ViewSelectorMenu";
			base.MenuControl.UseShortId = true;
		}

		// Token: 0x0601631B RID: 90907 RVA: 0x00881984 File Offset: 0x0087FB84
		private void AddViewMenuItem(string id, int groupId, SPView view)
		{
			id = view.ID.ToString();
			if (this.List.BaseTemplate == SPListTemplateType.PictureLibrary && this.Web.UIVersion < 15 && base.View != null && view.ID == base.View.ID && !view.BaseViewID.Equals("3") && view.StyleID != null && view.StyleID == "6" && Utility.GetBrowserType(this.Context) == BrowserType.Type1)
			{
				SubMenuTemplate subMenuTemplate = new SubMenuTemplate();
				subMenuTemplate.ID = id + "SubMenu";
				subMenuTemplate.MenuGroupId = groupId;
				subMenuTemplate.Text = view.Title;
				this.AddViewSubMenuItem(subMenuTemplate, id + "SubView1", groupId, SPResource.GetString("PictureLibraryViewDetails", new object[0]), "list");
				this.AddViewSubMenuItem(subMenuTemplate, id + "SubView2", groupId, SPResource.GetString("PictureLibraryViewThumbnails", new object[0]), "thumbnail");
				this.AddViewSubMenuItem(subMenuTemplate, id + "SubView3", groupId, SPResource.GetString("PictureLibraryViewFilmstrip", new object[0]), "filmstrip");
				base.MenuTemplateControl.Controls.Add(subMenuTemplate);
				return;
			}
			MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
			menuItemTemplate.ID = id;
			menuItemTemplate.MenuGroupId = groupId;
			menuItemTemplate.Text = view.Title;
			menuItemTemplate.Permissions = SPBasePermissions.ViewFormPages;
			menuItemTemplate.PermissionContext = PermissionContext.CurrentList;
			menuItemTemplate.UseShortId = true;
			if (this.List.BaseType == SPBaseType.DocumentLibrary && view != null && view.BaseViewID != null && view.BaseViewID.Equals("3", StringComparison.Ordinal) && view.Url.EndsWith("/Forms/WebFldr.aspx", StringComparison.OrdinalIgnoreCase))
			{
				string text = this.Web.Site.MakeFullUrl(base.RenderContext.RootFolderUrl);
				menuItemTemplate.ClientOnClickScript = "CoreInvoke('NavigateHttpFolderIfSupported','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "', '_blank');";
			}
			else
			{
				menuItemTemplate.ClientOnClickNavigateUrl = view.ServerRelativeUrl + this.GetViewUrlParameters(view);
			}
			if (!string.IsNullOrEmpty(view.OpenApplicationExtension))
			{
				menuItemTemplate.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/" + SPUtility.MapToIcon(this.Web, "." + view.OpenApplicationExtension, string.Empty);
			}
			base.MenuTemplateControl.Controls.Add(menuItemTemplate);
		}

		// Token: 0x0601631C RID: 90908 RVA: 0x00881C0C File Offset: 0x0087FE0C
		private void AddViewSubMenuItem(SubMenuTemplate subMenu, string id, int groupId, string title, string viewStyle)
		{
			MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
			menuItemTemplate.ID = id;
			menuItemTemplate.MenuGroupId = groupId;
			menuItemTemplate.Text = title;
			menuItemTemplate.Permissions = SPBasePermissions.ViewFormPages;
			menuItemTemplate.PermissionContext = PermissionContext.CurrentFolder;
			menuItemTemplate.UseShortId = true;
			menuItemTemplate.ClientOnClickScript = "javascript:SwitchViewStyle('" + viewStyle + "')";
			subMenu.Controls.Add(menuItemTemplate);
		}

		// Token: 0x0601631D RID: 90909 RVA: 0x00881C74 File Offset: 0x0087FE74
		private string GetViewUrlParameters(SPView view)
		{
			StringBuilder stringBuilder = new StringBuilder();
			char c = '?';
			if (view.PersonalView)
			{
				stringBuilder.Append("?PageView=Personal&ShowWebPart=");
				stringBuilder.Append(view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
				c = '&';
			}
			string urlParametersToKeep = this.UrlParametersToKeep;
			if (!string.IsNullOrEmpty(urlParametersToKeep))
			{
				stringBuilder.Append(c);
				stringBuilder.Append(this.UrlParametersToKeep);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170069ED RID: 27117
		// (get) Token: 0x0601631E RID: 90910 RVA: 0x00881CF0 File Offset: 0x0087FEF0
		private string UrlParametersToKeep
		{
			get
			{
				if (this.m_urlParametersToKeep == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					SPViewContext viewContext = base.RenderContext.ViewContext;
					if (!string.IsNullOrEmpty(viewContext.RootFolder))
					{
						stringBuilder.Append("RootFolder");
						stringBuilder.Append('=');
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(viewContext.RootFolder));
						if (this.List.ContentTypesEnabled)
						{
							stringBuilder.Append('&');
							stringBuilder.Append("FolderCTID");
							stringBuilder.Append('=');
							stringBuilder.Append(viewContext.FolderContentTypeId.ToString());
						}
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MaintainUserChrome) && SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "MaintainUserChrome"))
						{
							stringBuilder.Append("&MaintainUserChrome=true");
						}
					}
					this.m_urlParametersToKeep = stringBuilder.ToString();
				}
				return this.m_urlParametersToKeep;
			}
		}

		// Token: 0x0400E37B RID: 58235
		private string m_strViewSelectorOptions;

		// Token: 0x0400E37C RID: 58236
		private string m_urlParametersToKeep;

		// Token: 0x02002372 RID: 9074
		private class ViewComparer : Comparer<SPView>
		{
			// Token: 0x06016320 RID: 90912 RVA: 0x00881DE1 File Offset: 0x0087FFE1
			internal ViewComparer(StringComparer strcmp)
			{
				this.m_strcmp = strcmp;
			}

			// Token: 0x06016321 RID: 90913 RVA: 0x00881DF0 File Offset: 0x0087FFF0
			public override int Compare(SPView view1, SPView view2)
			{
				return this.m_strcmp.Compare(view1.Title, view2.Title);
			}

			// Token: 0x0400E37D RID: 58237
			private StringComparer m_strcmp;
		}
	}
}
