using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

public class PlvMenu : ViewSelectorMenu
{
	private static Guid s_guidUseSPResourcePath = new Guid("{3C468840-F525-42EF-B827-359AFDFC725D}");

	protected static MenuItemTemplate CreateConfigureSettingsMenuItem(string settingsUrl)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		MenuItemTemplate val = new MenuItemTemplate();
		((Control)(object)val).ID = "__DlcPlvConfigLink";
		val.Text = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.MetadataNav_ConfigureViewsForThisLocation, CultureInfo.CurrentUICulture);
		val.Description = "PLV_Desc";
		val.MenuGroupId = 599;
		val.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/PLV_fldr.png";
		val.ClientOnClickScript = string.Format(CultureInfo.InvariantCulture, "GoToPage(\"{0}\")", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(settingsUrl) });
		val.Permissions = (SPBasePermissions)2;
		val.PermissionContext = (PermissionContext)4;
		return val;
	}

	protected void FilterViews()
	{
		MetadataNavigationContext current = MetadataNavigationContext.Current;
		foreach (Control control4 in ((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls)
		{
			MenuItemTemplate val = (MenuItemTemplate)(object)((control4 is MenuItemTemplate) ? control4 : null);
			if (val != null)
			{
				string clientOnClickNavigateUrl = val.ClientOnClickNavigateUrl;
				if (!string.IsNullOrEmpty(clientOnClickNavigateUrl))
				{
					clientOnClickNavigateUrl = clientOnClickNavigateUrl.Replace("\\'", "'");
					val.ClientOnClickNavigateUrl = PerLocationViewManager.EnsureMdnLocationQueryParameters(clientOnClickNavigateUrl);
				}
			}
		}
		string plvSettingsUrl = PerLocationViewManager.GetPlvSettingsUrl();
		if (!string.IsNullOrEmpty(plvSettingsUrl))
		{
			((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls.Add((Control)(object)CreateConfigureSettingsMenuItem(plvSettingsUrl));
		}
		NodeViewSettings selectedNodeViewSettings = current.SelectedNodeViewSettings;
		if (selectedNodeViewSettings == null)
		{
			return;
		}
		Guid defaultViewId = selectedNodeViewSettings.DefaultViewId;
		bool isRootLocation = selectedNodeViewSettings.ParentCollection.IsRootLocation;
		List<Control> list = new List<Control>();
		MenuItemTemplate val2 = null;
		foreach (Control control5 in ((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls)
		{
			MenuItemTemplate val3 = (MenuItemTemplate)(object)((control5 is MenuItemTemplate) ? control5 : null);
			if (val3 == null)
			{
				continue;
			}
			bool flag = false;
			string iD = ((Control)(object)val3).ID;
			if (string.IsNullOrEmpty(iD))
			{
				continue;
			}
			string[] array = iD.Split('.');
			string guid = array[array.Length - 1];
			Guid guid2 = StringUtility.ParseGuid(guid);
			if (guid2 != Guid.Empty)
			{
				if (defaultViewId == guid2)
				{
					val2 = val3;
				}
				if (selectedNodeViewSettings.Contains(guid2))
				{
					ConfiguredView configuredView = selectedNodeViewSettings[guid2];
					flag = configuredView.Index < 0;
				}
				else
				{
					flag = !isRootLocation;
				}
				if (flag)
				{
					list.Add((Control)(object)val3);
				}
			}
		}
		foreach (Control item in list)
		{
			((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls.Remove(item);
		}
		if (val2 == null)
		{
			return;
		}
		foreach (Control control6 in ((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls)
		{
			MenuItemTemplate val4 = (MenuItemTemplate)(object)((control6 is MenuItemTemplate) ? control6 : null);
			if (val4 != null && val4.MenuGroupId == 100)
			{
				val4.MenuGroupId = 300;
			}
		}
		val2.MenuGroupId = 100;
		((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls.Remove((Control)(object)val2);
		((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls.AddAt(0, (Control)(object)val2);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((ViewSelectorMenu)this).CreateChildControls();
		if (SPContext.Current.List == null || !PerLocationViewManager.IsPlvSupportedOnList(SPContext.Current.List))
		{
			return;
		}
		try
		{
			string text = HttpContext.Current.Request.QueryString["Source"];
			if (!string.IsNullOrEmpty(text))
			{
				Uri uri = new Uri(text);
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
				string text2 = nameValueCollection["RootFolder"];
				SPResourcePath folderPath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentId.IsLinkCreationKillSwitchId") ? SPResourcePath.FromDecodedUrl(text2) : SPResourcePath.FromLegacyUrl(text2));
				MetadataNavigationContext.Current.SetNewContextLocation(SPContext.Current.Web, SPContext.Current.List, folderPath, nameValueCollection);
				FilterViews();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714893432u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Exception in PLV menu filtering: {0}, stack (debug): {1}", ex.Message, string.Empty);
		}
	}
}
