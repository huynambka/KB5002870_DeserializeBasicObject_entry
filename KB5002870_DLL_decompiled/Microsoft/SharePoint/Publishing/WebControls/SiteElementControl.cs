using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SiteElementControlDesigner))]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:SiteElementControl runat=\"server\"></{0}:SiteElementControl>")]
public sealed class SiteElementControl : RichHtmlField
{
	private enum SiteElementState
	{
		None,
		Edit,
		SaveAndStop,
		Save,
		StopEditing
	}

	private const string SiteElementStateFieldName = "SBWSiteElementState";

	private const string RegisterSiteElementStateEnum = "var SiteElementStateEnum = {\r\n                    None :        {value:0, name:'None'},\r\n                    Edit :        {value:1, name:'Edit'},\r\n                    SaveAndStop : {value:2, name:'SaveAndStop'},\r\n                    Save :        {value:3, name:'Save'},\r\n                    StopEditing : {value:4, name:'StopEditing'},\r\n                };";

	private const string IsSiteElementInEditMode = "function IsSiteElementInEditMode(siteElementStateValue) {\r\n                    switch (Number(siteElementStateValue))\r\n                    {\r\n                        case SiteElementStateEnum.Edit.value:\r\n                        case SiteElementStateEnum.Save.value:\r\n                            return true;\r\n                            break;\r\n                        default:\r\n                            return false;                                  \r\n                            break;\r\n                    }                    \r\n                } ";

	private const string SiteElementsListItemsKey = "RootSite-SiteElementsListItemsKey";

	private SPListItem listItem;

	private bool enableInputFieldLabels;

	private SPWeb web;

	private bool stopRendering;

	private bool keepInEditMode;

	[Category("Content")]
	public string FieldName
	{
		get
		{
			return ((FieldMetadata)this).FieldName;
		}
		set
		{
			((FieldMetadata)this).FieldName = value;
		}
	}

	public override SPField Field
	{
		get
		{
			if (((FormComponent)this).ListItem == null)
			{
				return null;
			}
			return ((SPItem)((FormComponent)this).ListItem).Fields[FieldId.SBWSiteElementContents];
		}
	}

	public override object ItemFieldValue
	{
		get
		{
			if (((FormComponent)this).ListItem == null)
			{
				return null;
			}
			return ((FormComponent)this).ListItem[FieldId.SBWSiteElementContents];
		}
		set
		{
			((FormComponent)this).ListItem[FieldId.SBWSiteElementContents] = value;
			((SPItem)((FormComponent)this).ListItem).Update();
		}
	}

	public override SPListItem ListItem
	{
		get
		{
			if (string.IsNullOrEmpty(FieldName))
			{
				return null;
			}
			if (listItem == null)
			{
				object obj = ((Control)(object)this).ViewState[FieldName];
				SPListItem val = (SPListItem)((obj is SPListItem) ? obj : null);
				if (val != null)
				{
					listItem = val;
				}
			}
			return listItem;
		}
	}

	protected override bool IsEditMode => (int)((FormComponent)this).ControlMode == 2;

	protected override bool EnableInputFieldLabels => enableInputFieldLabels;

	internal override string AriaLabel => FieldName;

	public override string InputFieldLabel => FieldDisplayName;

	private string FieldDisplayName
	{
		get
		{
			if (((FormComponent)this).ListItem == null)
			{
				return null;
			}
			return (string)((FormComponent)this).ListItem[FieldId.SBWSiteElementDisplayName];
		}
	}

	internal static string SiteElementStateFieldValue
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return HttpContext.Current.Request.Form["SBWSiteElementState"];
			}
			return string.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (stopRendering)
		{
			return;
		}
		if (string.IsNullOrEmpty(FieldName))
		{
			ULS.SendTraceTag(1976458u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Error: FieldName not set for SiteElementControl.");
			stopRendering = true;
			return;
		}
		InitWeb();
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
		string url = publishingWeb.PagesList.RootFolder.Url;
		if (((FormComponent)this).ItemContext == null || ((FormComponent)this).ItemContext.List == null || ((FormComponent)this).ItemContext.List.RootFolder == null || ((FormComponent)this).ItemContext.List.RootFolder.Url.IndexOf(url, StringComparison.OrdinalIgnoreCase) < 0)
		{
			ULS.SendTraceTag(4773960u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SiteElementControl should not render for non custom pages. Current Context List Url: {0}. Expected List Url: {1}", ((FormComponent)this).ItemContext.List.RootFolder.Url, url);
			stopRendering = true;
		}
		else
		{
			InitControlState();
			InitListItem(((FormComponent)this).IsEditMode);
			InitItemContext(((FormComponent)this).ListItem);
			base.OnInit(e);
			ULS.SendTraceTag(1976459u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteElementControl '{0}'- OnInit() end.", FieldName);
		}
	}

	private void RegisterScripts()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "function SetSiteElementStateInJavascript(siteElementState) {{\r\n                                    var siteElementStateControl = document.getElementById('{0}');\r\n                                    if (siteElementStateControl != null) \r\n                                        {{ siteElementStateControl.value = siteElementState.value; }}\r\n                                }};", new object[1] { "SBWSiteElementState" });
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "SetSiteElementStateInJavascript"))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "SetSiteElementStateInJavascript", text);
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "function GetSiteElementStateInJavascript() {{\r\n                                    var siteElementStateControl = document.getElementById('{0}');\r\n                                    if (siteElementStateControl != null) \r\n                                        return siteElementStateControl.value;\r\n                                    else \r\n                                        return {1};\r\n                                }};", new object[2] { "SBWSiteElementState", 0 });
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "GetSiteElementStateInJavascript"))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "GetSiteElementStateInJavascript", text2);
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "var SiteElementStateEnum = {\r\n                    None :        {value:0, name:'None'},\r\n                    Edit :        {value:1, name:'Edit'},\r\n                    SaveAndStop : {value:2, name:'SaveAndStop'},\r\n                    Save :        {value:3, name:'Save'},\r\n                    StopEditing : {value:4, name:'StopEditing'},\r\n                };"))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "RegisterSiteElementStateEnum", "var SiteElementStateEnum = {\r\n                    None :        {value:0, name:'None'},\r\n                    Edit :        {value:1, name:'Edit'},\r\n                    SaveAndStop : {value:2, name:'SaveAndStop'},\r\n                    Save :        {value:3, name:'Save'},\r\n                    StopEditing : {value:4, name:'StopEditing'},\r\n                };");
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), "function IsSiteElementInEditMode(siteElementStateValue) {\r\n                    switch (Number(siteElementStateValue))\r\n                    {\r\n                        case SiteElementStateEnum.Edit.value:\r\n                        case SiteElementStateEnum.Save.value:\r\n                            return true;\r\n                            break;\r\n                        default:\r\n                            return false;                                  \r\n                            break;\r\n                    }                    \r\n                } "))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "IsSiteElementInEditMode", "function IsSiteElementInEditMode(siteElementStateValue) {\r\n                    switch (Number(siteElementStateValue))\r\n                    {\r\n                        case SiteElementStateEnum.Edit.value:\r\n                        case SiteElementStateEnum.Save.value:\r\n                            return true;\r\n                            break;\r\n                        default:\r\n                            return false;                                  \r\n                            break;\r\n                    }                    \r\n                } ");
		}
	}

	private void InitControlState()
	{
		((FormComponent)this).ControlMode = (SPControlMode)1;
		if (!string.IsNullOrEmpty(SiteElementStateFieldValue) && TryParse(SiteElementStateFieldValue, out var e))
		{
			switch (e)
			{
			case SiteElementState.Edit:
			case SiteElementState.Save:
				((FormComponent)this).ControlMode = (SPControlMode)2;
				keepInEditMode = true;
				break;
			case SiteElementState.SaveAndStop:
				((FormComponent)this).ControlMode = (SPControlMode)2;
				keepInEditMode = false;
				break;
			case SiteElementState.StopEditing:
				((FormComponent)this).ControlMode = (SPControlMode)1;
				keepInEditMode = false;
				break;
			}
		}
	}

	private static bool TryParse(string stringValue, out SiteElementState e)
	{
		if (int.TryParse(stringValue, out var result))
		{
			switch (result)
			{
			case 0:
				e = SiteElementState.None;
				return true;
			case 1:
				e = SiteElementState.Edit;
				return true;
			case 2:
				e = SiteElementState.SaveAndStop;
				return true;
			case 3:
				e = SiteElementState.Save;
				return true;
			case 4:
				e = SiteElementState.StopEditing;
				return true;
			}
		}
		e = SiteElementState.None;
		return false;
	}

	private void InitWeb()
	{
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			web = SPContext.Current.Site.RootWeb;
		}
	}

	private void InitListItem(bool isEditMode)
	{
		if (TryGetSiteElementsListItems(isEditMode, out var items))
		{
			SPListItem itemByName = GetItemByName(FieldName, items);
			SetListItem(itemByName, items.List);
		}
	}

	private bool TryGetSiteElementsListItems(bool isEditMode, out SPListItemCollection items)
	{
		object obj = HttpContext.Current.Items["RootSite-SiteElementsListItemsKey"];
		SPListItemCollection val = (SPListItemCollection)((obj is SPListItemCollection) ? obj : null);
		if (val != null)
		{
			items = val;
			return true;
		}
		if (CommonUtilities.TryGetListByUrl(web, "Site Elements", out var list))
		{
			SPListItemCollection allSiteElementsListItems = GetAllSiteElementsListItems(isEditMode, list);
			if (allSiteElementsListItems != null)
			{
				HttpContext.Current.Items["RootSite-SiteElementsListItemsKey"] = allSiteElementsListItems;
				items = allSiteElementsListItems;
				return true;
			}
		}
		items = null;
		return false;
	}

	private static SPListItem GetItemByName(string fieldName, SPListItemCollection listItems)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(fieldName) && listItems != null && ((SPBaseCollection)listItems).Count > 0)
		{
			foreach (SPListItem item in (SPBaseCollection)listItems)
			{
				SPListItem val = item;
				if (fieldName.Equals((string)val[SPBuiltInFieldId.Title], StringComparison.OrdinalIgnoreCase))
				{
					return val;
				}
			}
		}
		return null;
	}

	private static SPListItemCollection GetAllSiteElementsListItems(bool isEditMode, SPList list)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = ContentIterator.ItemEnumerationOrderByIDDesc;
		if (!isEditMode)
		{
			val.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef ID='{0}'/><FieldRef ID='{1}'/><FieldRef ID='{2}'/>", new object[3]
			{
				SPBuiltInFieldId.Title,
				FieldId.SBWSiteElementDisplayName,
				FieldId.SBWSiteElementContents
			});
			val.ViewFieldsOnly = true;
		}
		try
		{
			return list.GetItems(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1976462u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "An error has occured while attempting to get cached site elements - {0}", ex.ToString());
			return null;
		}
	}

	private void SetListItem(SPListItem value, SPList list)
	{
		if (value == null && ((FormComponent)this).IsEditMode)
		{
			SPListItem val = CreateNewSiteElementListItem(list);
			if (val != null)
			{
				value = val;
			}
		}
		if (value != null)
		{
			listItem = value;
			((Control)(object)this).ViewState[FieldName] = listItem;
		}
	}

	private SPListItem CreateNewSiteElementListItem(SPList list)
	{
		try
		{
			SPListItem newSiteElement = list.Items.Add();
			CommonUtilities.SetTextFieldValue(newSiteElement, SPBuiltInFieldId.Title, FieldName);
			CommonUtilities.SetTextFieldValue(newSiteElement, FieldId.SBWSiteElementDisplayName, FieldName);
			CommonUtilities.SetTextFieldValue(newSiteElement, FieldId.SBWSiteElementContents, "<p></p>");
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
			{
				((SPItem)newSiteElement).Update();
			});
			ULS.SendTraceTag(1976460u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteElementControl '{0}' successfully created on demand.", FieldName);
			return newSiteElement;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1976461u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "An error has occured while attempting to create new list item for SiteElement control {0}. Exception: {1}", FieldName, ex.ToString());
			return null;
		}
	}

	private void InitItemContext(SPListItem item)
	{
		if (item != null)
		{
			SPList list = item.ListItems.List;
			((FormComponent)this).ItemContext = SPContext.GetContext(HttpContext.Current, list.DefaultView.ID, list.ID, web);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (!stopRendering)
		{
			base.OnLoad(e);
			if ((int)((FormComponent)this).ControlMode == 2)
			{
				enableInputFieldLabels = true;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		if (stopRendering)
		{
			return;
		}
		ULS.SendTraceTag(1976463u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteElementControl '{0}' OnPreRender() start.", FieldName);
		if (keepInEditMode)
		{
			SetRibbonForEdit();
			RegisterEditModeCss();
		}
		else
		{
			SetRibbonForReadOnly();
			if ((int)((BaseFieldControl)this).PreviousControlMode == 2)
			{
				HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(FriendlyUrlUtilities.GetCurrentFriendlyUrl());
				string text = httpUrlBuilder.ToString(HttpUrlEncoding.Uri);
				SPUtility.Redirect(text, (SPRedirectFlags)96, HttpContext.Current);
				ULS.SendTraceTag(1976464u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SiteElementControl '{0}' OnPreRender() - Redirect to original request.", FieldName);
			}
		}
		SPPageContentManager.RegisterHiddenField((Control)(object)this, "SBWSiteElementState", string.IsNullOrEmpty(SiteElementStateFieldValue) ? 0.ToString(CultureInfo.InvariantCulture) : SiteElementStateFieldValue);
		RegisterScripts();
		base.OnPreRender(e);
	}

	private void SetRibbonForReadOnly()
	{
		((Ribbon)(object)SPRibbon.GetCurrent(((Control)(object)this).Page))?.TrimById("Ribbon.DesignTab.Site.SiteElements");
	}

	private void SetRibbonForEdit()
	{
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null && HttpContext.Current.User.Identity.IsAuthenticated)
		{
			((Ribbon)(object)current).TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout.SaveEdit");
			((Ribbon)(object)current).TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout.SaveAndPublish");
			((Ribbon)(object)current).TrimById("Ribbon.WikiPageTab");
		}
	}

	private static void RegisterEditModeCss()
	{
		string text = SPUrlExpressionBuilder.EvaluateUrlExpression("~site/Style Library/~language/Themable/Core Styles/editmode15.css") as string;
		CssRegistration.Register(text);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (!stopRendering)
		{
			if (FieldName.Equals("PageFooter", StringComparison.OrdinalIgnoreCase))
			{
				output.Write("<div id=\"footer\" class=\"noindex\">");
				base.Render(output);
				output.Write("</div>");
			}
			else
			{
				base.Render(output);
			}
		}
	}
}
