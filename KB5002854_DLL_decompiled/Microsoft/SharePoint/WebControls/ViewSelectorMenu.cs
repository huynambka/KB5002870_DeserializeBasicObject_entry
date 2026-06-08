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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ViewSelectorMenu : ToolBarMenuButton
{
	private class ViewComparer : Comparer<SPView>
	{
		private StringComparer m_strcmp;

		internal ViewComparer(StringComparer strcmp)
		{
			m_strcmp = strcmp;
		}

		public override int Compare(SPView view1, SPView view2)
		{
			return m_strcmp.Compare(view1.Title, view2.Title);
		}
	}

	private string m_strViewSelectorOptions;

	private string m_urlParametersToKeep;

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

	private string UrlParametersToKeep
	{
		get
		{
			if (m_urlParametersToKeep == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				SPViewContext viewContext = base.RenderContext.ViewContext;
				if (!string.IsNullOrEmpty(viewContext.RootFolder))
				{
					stringBuilder.Append("RootFolder");
					stringBuilder.Append('=');
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(viewContext.RootFolder));
					if (List.ContentTypesEnabled)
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
				m_urlParametersToKeep = stringBuilder.ToString();
			}
			return m_urlParametersToKeep;
		}
	}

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
			base.AccessKey = SPResource.GetString("ViewSelectorMenuOpenAK");
		}
		string scriptLiteralToEncode = base.ViewId.ToString("B").ToUpperInvariant();
		string scriptLiteralToEncode2 = List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		if (SPUtility.ViewSelectorMenuCanShowViewOption(List, base.View, ViewSelectorMenuOptions.Repair))
		{
			text = "true";
		}
		if (SPUtility.ViewSelectorMenuCanShowViewOption(List, base.View, ViewSelectorMenuOptions.Merge))
		{
			text2 = "true";
		}
		if (SPUtility.ViewSelectorMenuCanShowViewOption(List, base.View, ViewSelectorMenuOptions.Create))
		{
			text4 = "true";
		}
		if (SPUtility.ViewSelectorMenuCanShowViewOption(List, base.View, ViewSelectorMenuOptions.Edit))
		{
			text3 = "true";
		}
		if (SPUtility.ViewSelectorMenuCanShowViewOption(List, base.View, ViewSelectorMenuOptions.Approve))
		{
			text5 = "true";
		}
		base.CreateChildControls();
		base.MenuControl.HoverCellActiveCssClass = "ms-viewselectorhover";
		base.MenuControl.HoverCellInActiveCssClass = "ms-viewselector";
		base.MenuTemplateControl.CompactMode = true;
		if (SPContext.Current == null || !SPContext.Current.IsDesignTime)
		{
			string format = "{{showRepairView : {0}, showMergeView : {1}, showEditView: {2}, showCreateView: {3}, showApproverView: {4}, listId: {5}, viewId: {6}, viewParameters: {7}}}";
			m_strViewSelectorOptions = string.Format(CultureInfo.InvariantCulture, format, text, text2, text3, text4, text5, "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2) + "'", "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "'", "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(UrlParametersToKeep) + "'");
			string clientAlternativeOnClickScript = "CoreInvoke('showViewSelector',event,document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Parent.ClientID.ToString()) + "')," + m_strViewSelectorOptions + ");";
			base.MenuControl.ClientAlternativeOnClickScript = clientAlternativeOnClickScript;
			ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
			((SPToolbarRibbonAdapter)base.RenderContext.CurrentPageComponent)?.SetViewMenuOptions(m_strViewSelectorOptions);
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

	protected override void AddMenuItems()
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		string keyOrValueToEncode = base.ViewId.ToString("B").ToUpperInvariant();
		SPContentTypeId sPContentTypeId = SPBuiltInContentTypeId.RootOfList;
		if (List.ContentTypesEnabled)
		{
			sPContentTypeId = base.RenderContext.ViewContext.FolderContentTypeId;
		}
		SPContext current = SPContext.Current;
		SPViewCollection sPViewCollection = ((current == null || !current.ForceUpdateViews) ? List.LightweightViews : List.Views);
		int num = 100;
		int num2 = 1;
		SPView sPView = sPViewCollection.DefaultView;
		if (sPContentTypeId != SPBuiltInContentTypeId.RootOfList)
		{
			sPView = sPViewCollection.GetDefaultViewForContentType(sPContentTypeId);
		}
		if (sPView != null)
		{
			AddViewMenuItem("DefaultView", num, sPView);
		}
		ArrayList arrayList3 = new ArrayList();
		foreach (SPView item in sPViewCollection)
		{
			arrayList3.Add(item);
		}
		try
		{
			StringComparer strcmp = StringComparer.Create(Thread.CurrentThread.CurrentUICulture, ignoreCase: true);
			arrayList3.Sort(new ViewComparer(strcmp));
		}
		catch
		{
		}
		num += 100;
		foreach (SPView item2 in arrayList3)
		{
			if (item2.RequiresClientIntegration && !List.DoesUserHavePermissionsForUI(SPBasePermissions.UseClientIntegration))
			{
				continue;
			}
			if (item2.Hidden || (sPView != null && item2.ID == sPView.ID))
			{
				bool flag = true;
				if (!item2.DefaultView && List.BaseType == SPBaseType.DocumentLibrary && item2.BaseViewID == "9" && List.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
				{
					Guid fieldId = new Guid("{11851948-B05E-41be-9D9F-BC3BF55D1DE3}");
					if (List.Fields.GetFieldById(fieldId, bThrowException: false) != null)
					{
						flag = false;
					}
				}
				if (!item2.DefaultView && List.BaseType == SPBaseType.DocumentLibrary && item2.BaseViewID == "7" && List.DoesUserHavePermissionsForUI(SPBasePermissions.OpenItems))
				{
					Guid fieldId2 = new Guid("{086F2B30-460C-4251-B75A-DA88A5B205C1}");
					if (List.Fields.GetFieldById(fieldId2, bThrowException: false) != null)
					{
						flag = false;
					}
				}
				if (!item2.DefaultView && List.BaseTemplate == SPListTemplateType.MeetingUser && item2.BaseViewID == "2" && List.DoesUserHavePermissionsForUI(SPBasePermissions.ManageLists))
				{
					flag = false;
				}
				if (flag)
				{
					continue;
				}
			}
			if (List.ContentTypesEnabled && item2.ContentTypeId != SPBuiltInContentTypeId.System && item2.ContentTypeId != sPContentTypeId)
			{
				continue;
			}
			if (List.EnableModeration)
			{
				if (item2.ModerationType == "Moderator")
				{
					if (List.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems))
					{
						arrayList.Add(item2);
					}
					continue;
				}
				if (item2.ModerationType == "Contributor")
				{
					arrayList.Add(item2);
					continue;
				}
			}
			if (!item2.PersonalView)
			{
				if (!string.IsNullOrEmpty(item2.Title))
				{
					arrayList2.Add(item2);
				}
			}
			else
			{
				string id = "View" + num2.ToString(CultureInfo.InvariantCulture);
				AddViewMenuItem(id, num, item2);
				num2++;
			}
		}
		num += 100;
		foreach (SPView item3 in arrayList2)
		{
			string id = "View" + num2.ToString(CultureInfo.InvariantCulture);
			AddViewMenuItem(id, num, item3);
			num2++;
		}
		num += 100;
		if (List.EnableModeration)
		{
			foreach (SPView item4 in arrayList)
			{
				string id = "View" + num2.ToString(CultureInfo.InvariantCulture);
				AddViewMenuItem(id, num, item4);
				num2++;
			}
		}
		num += 100;
		string text = SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.ToString()));
		if (List.BaseType == SPBaseType.Survey || (List.BaseType == SPBaseType.DocumentLibrary && base.View != null && base.View.BaseViewID == "9"))
		{
			return;
		}
		base.MenuTemplateControl.Controls.Add(new MenuSeparatorTemplate());
		string text2;
		string clientOnClickNavigateUrl;
		MenuItemTemplate menuItemTemplate;
		if (base.View != null && !base.View.ReadOnlyView)
		{
			text2 = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemModifyView"));
			clientOnClickNavigateUrl = base.WebLayoutsPath + "ViewEdit.aspx?List=" + base.ListIdForUrlKeyValue + "&View=" + SPHttpUtility.UrlKeyValueEncode(keyOrValueToEncode) + "&Source=" + text;
			menuItemTemplate = new MenuItemTemplate();
			menuItemTemplate.ID = "ModifyView";
			menuItemTemplate.Sequence = 100;
			menuItemTemplate.MenuGroupId = num;
			menuItemTemplate.Text = text2;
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
			menuItemTemplate.ClientOnClickNavigateUrl = clientOnClickNavigateUrl;
			menuItemTemplate.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/ModifyThisView16.png");
			base.MenuTemplateControl.Controls.Add(menuItemTemplate);
		}
		text2 = SPHttpUtility.NoEncode(SPResource.GetString("ToolBarMenuItemAddView"));
		clientOnClickNavigateUrl = base.WebLayoutsPath + "ViewType.aspx?List=" + base.ListIdForUrlKeyValue + "&Source=" + text;
		menuItemTemplate = new MenuItemTemplate();
		menuItemTemplate.ID = "CreateView";
		menuItemTemplate.Sequence = 200;
		menuItemTemplate.MenuGroupId = num;
		menuItemTemplate.Text = text2;
		menuItemTemplate.Permissions = SPBasePermissions.ManagePersonalViews | SPBasePermissions.ManageLists;
		menuItemTemplate.PermissionMode = PermissionMode.Any;
		menuItemTemplate.PermissionContext = PermissionContext.CurrentList;
		menuItemTemplate.UseShortId = true;
		menuItemTemplate.ClientOnClickNavigateUrl = clientOnClickNavigateUrl;
		menuItemTemplate.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/CreateListViewHS.png");
		base.MenuTemplateControl.Controls.Add(menuItemTemplate);
	}

	protected override void SetMenuItemProperties()
	{
		base.SetMenuItemProperties();
		base.MenuControl.ID = "ViewSelectorMenu";
		base.MenuControl.UseShortId = true;
	}

	private void AddViewMenuItem(string id, int groupId, SPView view)
	{
		id = view.ID.ToString();
		if (List.BaseTemplate == SPListTemplateType.PictureLibrary && Web.UIVersion < 15 && base.View != null && view.ID == base.View.ID && !view.BaseViewID.Equals("3") && view.StyleID != null && view.StyleID == "6" && Utility.GetBrowserType(Context) == BrowserType.Type1)
		{
			SubMenuTemplate subMenuTemplate = new SubMenuTemplate();
			subMenuTemplate.ID = id + "SubMenu";
			subMenuTemplate.MenuGroupId = groupId;
			subMenuTemplate.Text = view.Title;
			AddViewSubMenuItem(subMenuTemplate, id + "SubView1", groupId, SPResource.GetString("PictureLibraryViewDetails"), "list");
			AddViewSubMenuItem(subMenuTemplate, id + "SubView2", groupId, SPResource.GetString("PictureLibraryViewThumbnails"), "thumbnail");
			AddViewSubMenuItem(subMenuTemplate, id + "SubView3", groupId, SPResource.GetString("PictureLibraryViewFilmstrip"), "filmstrip");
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
		if (List.BaseType == SPBaseType.DocumentLibrary && view != null && view.BaseViewID != null && view.BaseViewID.Equals("3", StringComparison.Ordinal) && view.Url.EndsWith("/Forms/WebFldr.aspx", StringComparison.OrdinalIgnoreCase))
		{
			string scriptLiteralToEncode = Web.Site.MakeFullUrl(base.RenderContext.RootFolderUrl);
			menuItemTemplate.ClientOnClickScript = "CoreInvoke('NavigateHttpFolderIfSupported','" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "', '_blank');";
		}
		else
		{
			menuItemTemplate.ClientOnClickNavigateUrl = view.ServerRelativeUrl + GetViewUrlParameters(view);
		}
		if (!string.IsNullOrEmpty(view.OpenApplicationExtension))
		{
			menuItemTemplate.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/" + SPUtility.MapToIcon(Web, "." + view.OpenApplicationExtension, string.Empty);
		}
		base.MenuTemplateControl.Controls.Add(menuItemTemplate);
	}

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

	private string GetViewUrlParameters(SPView view)
	{
		StringBuilder stringBuilder = new StringBuilder();
		char value = '?';
		if (view.PersonalView)
		{
			stringBuilder.Append("?PageView=Personal&ShowWebPart=");
			stringBuilder.Append(view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			value = '&';
		}
		string urlParametersToKeep = UrlParametersToKeep;
		if (!string.IsNullOrEmpty(urlParametersToKeep))
		{
			stringBuilder.Append(value);
			stringBuilder.Append(UrlParametersToKeep);
		}
		return stringBuilder.ToString();
	}
}
