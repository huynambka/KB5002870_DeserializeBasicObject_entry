using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Guid("B7E6AEDD-20D5-4D56-A8F0-3F1D7D83E4ED")]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/GBW/Whereabouts")]
public class WhereaboutsWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const int ALL_USERS_ID = -2;

	private const int MAX_ITEM_COUNT = 10;

	private const string scriptFileNameGBWCommon = "groupboard.js";

	private const string scriptBlockFormat = "<script language=\"{0}\" src=\"{1}{2}\"></script>";

	private const string cssFileNameGBWCommon = "groupboard.css";

	private const string imageEntityDialog = "addressbook.gif";

	private PeopleEditor m_groupPicker;

	private HyperLink m_groupPickerButton;

	private DropDownList m_groupSelector;

	private WhereaboutsListView m_listView;

	private Control m_pageSelector;

	private bool m_bListThrottled;

	private LinkButton m_Prev;

	private DropDownList m_pageSelectorDropDown;

	private LinkButton m_Next;

	private SPWeb web;

	private int maxPageNumber;

	private int selectedEntityId;

	private int currentPageId;

	private Guid? callTrackingListId;

	private Guid? eventListId;

	private int maxItemCount = 10;

	private SPList whereaboutsList;

	private SPListItem whereaboutsListItemMe;

	private List<SPListItem> whereaboutsListItemsFiltered;

	private SPUserCollection siteUsers;

	private SPGroupCollection siteGroups;

	private IDictionary<int, SPPrincipalInfo> principalInfos;

	private ArrayList selectedUsers;

	private int minItemIndex;

	private int maxItemIndex;

	[Browsable(false)]
	[Category("Appearance")]
	[DefaultValue(-2)]
	[WebPartStorage(Storage.Personal)]
	public int SelectedEntityId
	{
		get
		{
			return selectedEntityId;
		}
		set
		{
			selectedEntityId = value;
		}
	}

	[Browsable(false)]
	[Category("Appearance")]
	[DefaultValue(1)]
	[WebPartStorage(Storage.Personal)]
	public int CurrentPageId
	{
		get
		{
			return currentPageId;
		}
		set
		{
			currentPageId = value;
		}
	}

	[WebPartStorage(Storage.Shared)]
	public Guid CallTrackingListId
	{
		get
		{
			if (!callTrackingListId.HasValue)
			{
				SPWeb sPWeb = base.WebPartManager.Web;
				if (sPWeb != null)
				{
					callTrackingListId = GroupBoardUtility.GetListByBaseType(sPWeb, SPListTemplateType.CallTrack)?.ID ?? Guid.Empty;
				}
			}
			return callTrackingListId.Value;
		}
		set
		{
			callTrackingListId = value;
		}
	}

	[WebPartStorage(Storage.Shared)]
	public Guid EventListId
	{
		get
		{
			if (!eventListId.HasValue)
			{
				SPWeb sPWeb = base.WebPartManager.Web;
				if (sPWeb != null)
				{
					eventListId = GroupBoardUtility.GetListByBaseType(sPWeb, SPListTemplateType.Events)?.ID ?? Guid.Empty;
				}
			}
			return eventListId.Value;
		}
		set
		{
			eventListId = value;
		}
	}

	[WebPartStorage(Storage.Shared)]
	public int RowLimit
	{
		get
		{
			return maxItemCount;
		}
		set
		{
			maxItemCount = value;
		}
	}

	internal SPList WhereaboutsList
	{
		get
		{
			return whereaboutsList;
		}
		set
		{
			whereaboutsList = value;
		}
	}

	internal SPList CallTrackingList
	{
		get
		{
			SPList result = null;
			if (CallTrackingListId != Guid.Empty)
			{
				try
				{
					EnsureWeb();
					result = web.Lists[CallTrackingListId];
				}
				catch (ArgumentException)
				{
				}
			}
			return result;
		}
	}

	internal SPList EventList
	{
		get
		{
			SPList result = null;
			if (EventListId != Guid.Empty)
			{
				try
				{
					EnsureWeb();
					result = web.Lists[EventListId];
				}
				catch (ArgumentException)
				{
				}
			}
			return result;
		}
	}

	internal SPListItem WhereaboutsListItemMe
	{
		get
		{
			return whereaboutsListItemMe;
		}
		set
		{
			whereaboutsListItemMe = value;
		}
	}

	internal List<SPListItem> WhereaboutsListItemsFiltered
	{
		get
		{
			return whereaboutsListItemsFiltered;
		}
		set
		{
			whereaboutsListItemsFiltered = value;
		}
	}

	internal SPUserCollection SiteUsers
	{
		get
		{
			if (siteUsers == null)
			{
				siteUsers = base.Web.SiteUsers;
				_ = siteUsers.Count;
			}
			return siteUsers;
		}
	}

	internal SPGroupCollection SiteGroups
	{
		get
		{
			if (siteGroups == null)
			{
				siteGroups = base.Web.SiteGroups;
				_ = siteGroups.Count;
			}
			return siteGroups;
		}
	}

	internal IDictionary<int, SPPrincipalInfo> PrincipalInfos
	{
		get
		{
			if (principalInfos == null)
			{
				IList<int> list = new List<int>();
				if (WhereaboutsListItemMe != null)
				{
					string text = WhereaboutsListItemMe["Name"].ToString();
					list.Add(Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture));
				}
				for (int i = MinItemIndex; i < MaxItemIndex; i++)
				{
					SPListItem sPListItem = WhereaboutsListItemsFiltered[i];
					string text2 = sPListItem["Name"].ToString();
					list.Add(Convert.ToInt32(text2.Substring(0, text2.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture));
				}
				principalInfos = SPUtility.GetPrincipalInfoByIds(base.Web, list);
			}
			return principalInfos;
		}
	}

	internal ArrayList SelectedUsers
	{
		get
		{
			return selectedUsers;
		}
		set
		{
			selectedUsers = value;
		}
	}

	internal int MinItemIndex
	{
		get
		{
			return minItemIndex;
		}
		set
		{
			minItemIndex = value;
		}
	}

	internal int MaxItemIndex
	{
		get
		{
			return maxItemIndex;
		}
		set
		{
			maxItemIndex = value;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public WhereaboutsWebPart()
	{
		selectedEntityId = GroupBoardUtility.AllUsersId;
		currentPageId = 1;
		maxPageNumber = 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		EnsureWeb();
		if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			return;
		}
		m_groupPicker = new PeopleEditor();
		m_groupPicker.ID = "WhereaboutsGroupPicker";
		m_groupPicker.AllowEmpty = true;
		m_groupPicker.MultiSelect = true;
		m_groupPicker.SelectionSet = "User";
		m_groupPicker.Visible = true;
		Controls.Add(m_groupPicker);
		m_groupPickerButton = new HyperLink();
		m_groupPickerButton.ImageUrl = SPUtility.ContextImagesRoot + "addressbook.gif";
		m_groupPickerButton.ToolTip = SPResource.GetString("PickerDialogBrowseButtonToolTip");
		m_groupPickerButton.NavigateUrl = "javascript:__WhereaboutsGroupPickerDialog_" + m_groupPicker.ClientID + "()";
		Controls.Add(m_groupPickerButton);
		m_groupSelector = new DropDownList();
		m_groupSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("WebpartWAGroupPickerAllUsers")), Convert.ToString(-2, CultureInfo.InvariantCulture)));
		int num = ((base.Web.AssociatedOwnerGroup == null) ? (-1) : base.Web.AssociatedOwnerGroup.ID);
		int num2 = ((base.Web.AssociatedVisitorGroup == null) ? (-1) : base.Web.AssociatedVisitorGroup.ID);
		int num3 = ((base.Web.AssociatedMemberGroup == null) ? (-1) : base.Web.AssociatedMemberGroup.ID);
		foreach (SPGroup siteGroup in SiteGroups)
		{
			int iD = siteGroup.ID;
			if (iD != num && iD != num2 && iD != num3 && siteGroup.CanCurrentUserViewMembership)
			{
				m_groupSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(siteGroup.Name), Convert.ToString(iD, CultureInfo.InvariantCulture)));
			}
		}
		m_groupSelector.CssClass = "UserSelect";
		m_groupSelector.AutoPostBack = true;
		Controls.Add(m_groupSelector);
		if (m_groupSelector.Items.FindByValue(Convert.ToString(SelectedEntityId, CultureInfo.InvariantCulture)) == null)
		{
			SelectedEntityId = -2;
		}
		m_groupSelector.SelectedValue = Convert.ToString(SelectedEntityId, CultureInfo.InvariantCulture);
		m_listView = new WhereaboutsListView();
		Controls.Add(m_listView);
		m_pageSelector = PageSelector();
		Controls.Add(m_pageSelector);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void CreateWebPartMenu()
	{
		Microsoft.SharePoint.WebPartPages.MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Connections");
		Microsoft.SharePoint.WebPartPages.MenuItem menuItem2 = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Export");
		if (menuItem != null)
		{
			base.WebPartMenu.MenuItems.Remove(menuItem);
		}
		if (menuItem2 != null)
		{
			base.WebPartMenu.MenuItems.Remove(menuItem2);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			RenderDescription(output, SPResource.GetString("RequestAccessMessage1"));
			return;
		}
		if (WhereaboutsList == null)
		{
			string description = SPHttpUtility.NoEncode(SPResource.GetString("WebpartWANoListMessage"));
			RenderDescription(output, description, fHtmlEncode: false);
			return;
		}
		if (m_bListThrottled)
		{
			string description2 = SPHttpUtility.NoEncode(SPResource.GetString("WebpartWAReachLimit"));
			RenderDescription(output, description2, fHtmlEncode: false);
			return;
		}
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		RenderGroupSelector(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		RenderListView(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gb-right");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		RenderPageSelector(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		WhereaboutsToolpart whereaboutsToolpart = new WhereaboutsToolpart();
		return new ToolPart[2] { whereaboutsToolpart, webPartToolPart };
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureWeb();
		WhereaboutsList = GroupBoardUtility.GetWhereAboutsList(web);
		if (WhereaboutsList != null)
		{
			TitleUrl = WhereaboutsList.DefaultViewUrl;
			Description = WhereaboutsList.Description;
		}
		EnsureChildControls();
		if (m_groupSelector != null)
		{
			m_groupSelector.SelectedIndexChanged += OnSelectGroup;
		}
		if (m_pageSelectorDropDown != null)
		{
			m_pageSelectorDropDown.SelectedIndexChanged += OnSelectPage;
		}
		if (m_Prev != null)
		{
			m_Prev.Click += OnPrevButtonClicked;
		}
		if (m_Next != null)
		{
			m_Next.Click += OnNextButtonClicked;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			return;
		}
		base.OnPreRender(e);
		CssRegistration.Register(this, "groupboard.css");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "WhereaboutClientScript"))
		{
			string empty = string.Empty;
			empty += string.Format(CultureInfo.InvariantCulture, "<script language=\"{0}\" src=\"{1}{2}\"></script>", new object[3]
			{
				"javascript",
				GroupBoardUtility.MakeLayoutsUrl(web, "", relative: true, web.UIVersion <= 4, useThreadCulture: true),
				"bform.js"
			});
			empty += string.Format(CultureInfo.InvariantCulture, "<script language=\"{0}\" src=\"{1}{2}\"></script>", new object[3]
			{
				"javascript",
				GroupBoardUtility.MakeLayoutsUrl(web, "", relative: true, web.UIVersion <= 4, useThreadCulture: true),
				"groupboard.js"
			});
			ScriptManager.RegisterClientScriptBlock(Page, typeof(Page), "WhereaboutClientScript", empty, addScriptTags: false);
		}
		string format = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {0}px; dialogHeight : {1}px;";
		if (!m_groupPicker.IsIE55Plus())
		{
			format = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width={0}px,height={1}px";
		}
		format = string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			m_groupPicker.DialogWidth.ToString(CultureInfo.InvariantCulture),
			m_groupPicker.DialogHeight.ToString(CultureInfo.InvariantCulture)
		});
		string scriptLiteralToEncode = GroupBoardUtility.MakeLayoutsUrl(web, "", relative: false, localizable: false, useThreadCulture: false) + SPHttpUtility.UrlPathEncode(PickerDialog.GetPickerDialogPage(m_groupPicker, typeof(PeoplePickerDialog), m_groupPicker.DialogTitle, "", m_groupPicker.DialogImage), allowHashParameter: false);
		SPPageContentManager.RegisterClientScriptBlock(this, typeof(WhereaboutsWebPart), "__WhereaboutsGroupPickerDialog_" + ClientID, "\r\n                    function __WhereaboutsGroupPickerCallbackWrapper_" + m_groupPicker.ClientID + "(xml)\r\n                    {\r\n                        if(xml==null)\r\n                            return;\r\n\r\n                        var ctx='" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_groupPicker.ClientID) + "';\r\n                        EntityEditorCallback(xml,ctx);\r\n                        schedulePostBack();\r\n                    }\r\n                    function __WhereaboutsGroupPickerDialog_" + m_groupPicker.ClientID + "(defaultSearch)\r\n                    {\r\n                        if(defaultSearch==undefined)\r\n                            defaultSearch='';\r\n                        var sDialogUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "';\r\n                        sDialogUrl = sDialogUrl + '&DefaultSearch=' + escapeProperly(defaultSearch);\r\n                        var sFeatures='" + format + "';\r\n                        var rv=commonShowModalDialog(sDialogUrl, sFeatures, __WhereaboutsGroupPickerCallbackWrapper_" + m_groupPicker.ClientID + ");\r\n                    }\r\n");
		WhereaboutsListItemMe = null;
		WhereaboutsListItemsFiltered = new List<SPListItem>();
		if (WhereaboutsList != null)
		{
			try
			{
				SelectedUsers = (Page.IsPostBack ? m_groupPicker.Accounts : null);
				GetFilteredListItems();
			}
			catch (SPQueryThrottledException)
			{
				m_bListThrottled = true;
			}
		}
		int count = WhereaboutsListItemsFiltered.Count;
		if (count != 0 || WhereaboutsListItemMe != null)
		{
			int num = RowLimit;
			if (WhereaboutsListItemMe != null)
			{
				num--;
			}
			if (count > num)
			{
				maxPageNumber = (count - 1) / num + 1;
			}
			else
			{
				maxPageNumber = 1;
			}
			if (CurrentPageId > maxPageNumber)
			{
				CurrentPageId = maxPageNumber;
			}
			MinItemIndex = num * (CurrentPageId - 1);
			MaxItemIndex = num * CurrentPageId;
			if (MaxItemIndex > count)
			{
				MaxItemIndex = count;
			}
		}
		int num2 = CurrentPageId;
		if (num2 > 1)
		{
			m_Prev.Enabled = true;
			m_Prev.CssClass = "UserToolBarTextArea";
		}
		else
		{
			m_Prev.Enabled = false;
			m_Prev.CssClass = "UserToolbarDisabledLink";
		}
		if (num2 < maxPageNumber)
		{
			m_Next.Enabled = true;
			m_Next.CssClass = "UserToolBarTextArea";
		}
		else
		{
			m_Next.Enabled = false;
			m_Next.CssClass = "UserToolbarDisabledLink";
		}
		m_pageSelectorDropDown.Enabled = maxPageNumber > 1;
		m_pageSelectorDropDown.Items.Clear();
		for (int i = 1; i <= maxPageNumber; i++)
		{
			m_pageSelectorDropDown.Items.Add(new ListItem(i.ToString(CultureInfo.InvariantCulture)));
		}
		m_pageSelectorDropDown.SelectedIndex = num2 - 1;
	}

	protected virtual void OnSelectGroup(object sender, EventArgs e)
	{
		m_groupPicker.UpdateEntities(new ArrayList());
		int num = Convert.ToInt32(m_groupSelector.SelectedValue, CultureInfo.InvariantCulture);
		if (SelectedEntityId != num)
		{
			SelectedEntityId = num;
			CurrentPageId = 1;
		}
		if (web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
		{
			base.SaveProperties = true;
		}
	}

	protected virtual void OnPrevButtonClicked(object sender, EventArgs e)
	{
		m_pageSelectorDropDown.SelectedIndex--;
		CurrentPageId = m_pageSelectorDropDown.SelectedIndex + 1;
		if (web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
		{
			base.SaveProperties = true;
		}
	}

	protected virtual void OnNextButtonClicked(object sender, EventArgs e)
	{
		m_pageSelectorDropDown.SelectedIndex++;
		CurrentPageId = m_pageSelectorDropDown.SelectedIndex + 1;
		if (web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
		{
			base.SaveProperties = true;
		}
	}

	protected virtual void OnSelectPage(object sender, EventArgs e)
	{
		CurrentPageId = m_pageSelectorDropDown.SelectedIndex + 1;
		if (web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
		{
			base.SaveProperties = true;
		}
	}

	private void RenderGroupSelector(HtmlTextWriter output)
	{
		output.Write("<div style=\"display:none;\">");
		m_groupPicker.RenderControl(output);
		output.Write("</div>");
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "5");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Valign, "center");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		m_groupSelector.RenderControl(output);
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		output.AddAttribute(HtmlTextWriterAttribute.Valign, "center");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		m_groupPickerButton.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void RenderListView(HtmlTextWriter output)
	{
		RenderViewHeader();
		RenderViewBody(output);
	}

	private void RenderViewHeader()
	{
		SPList sPList = WhereaboutsList;
		string empty = string.Empty;
		EnsureWeb();
		empty += "var dtop = new DateOptions; ";
		empty = empty + "var " + base.Qualifier + "DateOptions=dtop; ";
		object obj = empty;
		empty = string.Concat(obj, "dtop.webTZOffsetMin = ", web.RegionalSettings.TimeZone.Information.Bias, "; ");
		empty += "ctx = new ContextInfo(); ";
		empty = empty + "ctx.listBaseType = \"" + sPList.BaseType.ToString() + "\"; ";
		empty = empty + "ctx.listTemplate = \"" + Enum.Format(typeof(SPListTemplateType), sPList.BaseTemplate, "d") + "\"; ";
		empty = empty + "ctx.listName = \"" + sPList.ID.ToString() + "\"; ";
		empty = empty + "ctx.HttpRoot = \"" + SPEncode.UrlEncodeAsUrl(web.Url) + "\"; ";
		empty = empty + "ctx.imagesPath = \"" + SPUtility.ContextImagesRoot + "\"; ";
		empty = empty + "ctx.displayFormUrl = \"" + SPEncode.UrlEncodeAsUrl(SPUtility.GetListItemDisplayFormPrefix(web) + "4&ListId=" + sPList.InternalName) + "\"; ";
		empty = empty + "ctx.editFormUrl  =\"" + SPEncode.UrlEncodeAsUrl(SPUtility.GetListItemDisplayFormPrefix(web) + "6&ListId=" + sPList.InternalName) + "\"; ";
		empty += "ctx.isWebEditorPreview = 0;";
		empty += "ctx.rootFolderForDisplay = '';";
		empty = empty + "ctx.ctxId = \"" + base.Qualifier + "\"; ";
		empty = empty + "ctx" + base.Qualifier + " = ctx;";
		SPPageContentManager.RegisterStartupScript(this, typeof(WhereaboutsWebPart), "Start", empty);
	}

	private void RenderViewBody(HtmlTextWriter output)
	{
		if (WhereaboutsListItemMe == null && WhereaboutsListItemsFiltered != null && WhereaboutsListItemsFiltered.Count == 0)
		{
			string valueToEncode = SPResource.GetString("WebpartWANoUserMessage");
			string valueToEncode2 = SPResource.GetString("WebpartWANoUserHere");
			string description = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(valueToEncode), new object[1] { string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				SPEncode.UrlEncodeAsUrl(web.Url + "/" + WhereaboutsList.Forms[PAGETYPE.PAGE_NEWFORM].Url),
				SPHttpUtility.HtmlEncode(valueToEncode2)
			}) });
			RenderDescription(output, description, fHtmlEncode: false);
		}
		else
		{
			m_listView.RenderControl(output);
		}
	}

	private void RenderPageSelector(HtmlTextWriter output)
	{
		if (m_pageSelector != null)
		{
			m_pageSelector.RenderControl(output);
		}
	}

	private static void RenderDescription(HtmlTextWriter output, string description)
	{
		RenderDescription(output, description, fHtmlEncode: true);
	}

	private static void RenderDescription(HtmlTextWriter output, string description, bool fHtmlEncode)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-summarycustombody");
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		output.AddAttribute(HtmlTextWriterAttribute.Style, "padding-bottom:5;");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		if (fHtmlEncode)
		{
			output.WriteLine(SPEncode.HtmlEncode(description));
		}
		else
		{
			output.WriteLine(description);
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private Control PageSelector()
	{
		Control control = new Control();
		m_pageSelectorDropDown = new DropDownList();
		m_pageSelectorDropDown.CssClass = "UserSelect";
		m_pageSelectorDropDown.AutoPostBack = true;
		m_Prev = new LinkButton();
		m_Prev.Text = SPEncode.HtmlEncode(SPResource.GetString("WebpartWAPrevPageCaption"));
		m_Next = new LinkButton();
		m_Next.Text = SPEncode.HtmlEncode(SPResource.GetString("WebpartWANextPageCaption"));
		Table table = new Table();
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		TableCell tableCell2 = new TableCell();
		TableCell tableCell3 = new TableCell();
		tableCell.Controls.Add(m_Prev);
		tableCell2.Controls.Add(m_pageSelectorDropDown);
		tableCell3.Controls.Add(m_Next);
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		tableRow.Cells.Add(tableCell3);
		table.Rows.Add(tableRow);
		control.Controls.Add(table);
		return control;
	}

	private void EnsureWeb()
	{
		if (web == null)
		{
			web = SPControl.GetContextWeb(Context);
		}
	}

	private SPListItemCollection GetListItems()
	{
		SPListItemCollection sPListItemCollection = null;
		SPQuery sPQuery = new SPQuery();
		string empty = string.Empty;
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		if (SelectedUsers != null && SelectedUsers.Count > 0)
		{
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<In>");
			stringBuilder.Append("<FieldRef Name=\"Name\" LookupId=\"TRUE\"/>");
			stringBuilder.Append("<Values>");
			foreach (object selectedUser in SelectedUsers)
			{
				try
				{
					string loginName = (string)selectedUser;
					SPUser sPUser = SiteUsers[loginName];
					stringBuilder.Append("<Value Type=\"Integer\">" + sPUser.ID.ToString(CultureInfo.InvariantCulture) + "</Value>");
				}
				catch (SPException)
				{
				}
			}
			stringBuilder.Append("</Values>");
			stringBuilder.Append("</In>");
			stringBuilder.Append("</Where>");
		}
		else if (SelectedEntityId != -2)
		{
			SPGroup byID = SiteGroups.GetByID(SelectedEntityId);
			stringBuilder.Append("<Where>");
			stringBuilder.Append("<Membership Type=\"SPGroup\" ID=\"" + byID.ID.ToString(CultureInfo.InvariantCulture) + "\">");
			stringBuilder.Append("<FieldRef Name=\"Name\"></FieldRef>");
			stringBuilder.Append("</Membership>");
			stringBuilder.Append("</Where>");
		}
		stringBuilder.Append("<OrderBy>");
		stringBuilder.Append("<FieldRef Name=\"Name\"></FieldRef>");
		stringBuilder.Append("</OrderBy>");
		arrayList.Add("Name");
		arrayList.Add("Whereabout");
		arrayList.Add("From");
		arrayList.Add("Until");
		arrayList.Add("GoFromHome");
		arrayList.Add("GoingHome");
		empty = GetViewFieldsString(arrayList);
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ViewFields = empty;
		return WhereaboutsList.GetItems(sPQuery);
	}

	private static string GetViewFieldsString(ArrayList array)
	{
		string text = string.Empty;
		foreach (string item in array)
		{
			text = text + "<FieldRef Name=\"" + item + "\" />";
		}
		return text;
	}

	private void GetFilteredListItems()
	{
		SPListItemCollection listItems = GetListItems();
		foreach (SPListItem item in listItems)
		{
			if (item == null || item["Name"] == null)
			{
				continue;
			}
			string text = item["Name"].ToString();
			int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
			SPUser sPUser = null;
			try
			{
				sPUser = SiteUsers.GetByID(num);
			}
			catch (SPException)
			{
			}
			if (sPUser != null)
			{
				if (web.CurrentUser.ID == num)
				{
					WhereaboutsListItemMe = item;
				}
				else
				{
					WhereaboutsListItemsFiltered.Add(item);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter output = new HtmlTextWriter(stringWriter);
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		RenderWebPart(output);
		return stringWriter.ToString();
	}
}
