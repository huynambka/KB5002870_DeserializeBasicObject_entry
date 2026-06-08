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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x0200359E RID: 13726
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/GBW/Whereabouts")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[SupportsAttributeMarkup(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Guid("B7E6AEDD-20D5-4D56-A8F0-3F1D7D83E4ED")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class WhereaboutsWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x0601FEA6 RID: 130726 RVA: 0x00B0F47E File Offset: 0x00B0D67E
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public WhereaboutsWebPart()
		{
			this.selectedEntityId = GroupBoardUtility.AllUsersId;
			this.currentPageId = 1;
			this.maxPageNumber = 1;
		}

		// Token: 0x1700A3E7 RID: 41959
		// (get) Token: 0x0601FEA7 RID: 130727 RVA: 0x00B0F4A7 File Offset: 0x00B0D6A7
		// (set) Token: 0x0601FEA8 RID: 130728 RVA: 0x00B0F4AF File Offset: 0x00B0D6AF
		[DefaultValue(-2)]
		[WebPartStorage(Storage.Personal)]
		[Browsable(false)]
		[Category("Appearance")]
		public int SelectedEntityId
		{
			get
			{
				return this.selectedEntityId;
			}
			set
			{
				this.selectedEntityId = value;
			}
		}

		// Token: 0x1700A3E8 RID: 41960
		// (get) Token: 0x0601FEA9 RID: 130729 RVA: 0x00B0F4B8 File Offset: 0x00B0D6B8
		// (set) Token: 0x0601FEAA RID: 130730 RVA: 0x00B0F4C0 File Offset: 0x00B0D6C0
		[Category("Appearance")]
		[Browsable(false)]
		[WebPartStorage(Storage.Personal)]
		[DefaultValue(1)]
		public int CurrentPageId
		{
			get
			{
				return this.currentPageId;
			}
			set
			{
				this.currentPageId = value;
			}
		}

		// Token: 0x1700A3E9 RID: 41961
		// (get) Token: 0x0601FEAB RID: 130731 RVA: 0x00B0F4CC File Offset: 0x00B0D6CC
		// (set) Token: 0x0601FEAC RID: 130732 RVA: 0x00B0F527 File Offset: 0x00B0D727
		[WebPartStorage(Storage.Shared)]
		public Guid CallTrackingListId
		{
			get
			{
				if (this.callTrackingListId == null)
				{
					SPWeb spweb = base.WebPartManager.Web;
					if (spweb != null)
					{
						SPList listByBaseType = GroupBoardUtility.GetListByBaseType(spweb, SPListTemplateType.CallTrack);
						this.callTrackingListId = new Guid?((listByBaseType == null) ? Guid.Empty : listByBaseType.ID);
					}
				}
				return this.callTrackingListId.Value;
			}
			set
			{
				this.callTrackingListId = new Guid?(value);
			}
		}

		// Token: 0x1700A3EA RID: 41962
		// (get) Token: 0x0601FEAD RID: 130733 RVA: 0x00B0F538 File Offset: 0x00B0D738
		// (set) Token: 0x0601FEAE RID: 130734 RVA: 0x00B0F590 File Offset: 0x00B0D790
		[WebPartStorage(Storage.Shared)]
		public Guid EventListId
		{
			get
			{
				if (this.eventListId == null)
				{
					SPWeb spweb = base.WebPartManager.Web;
					if (spweb != null)
					{
						SPList listByBaseType = GroupBoardUtility.GetListByBaseType(spweb, SPListTemplateType.Events);
						this.eventListId = new Guid?((listByBaseType == null) ? Guid.Empty : listByBaseType.ID);
					}
				}
				return this.eventListId.Value;
			}
			set
			{
				this.eventListId = new Guid?(value);
			}
		}

		// Token: 0x1700A3EB RID: 41963
		// (get) Token: 0x0601FEAF RID: 130735 RVA: 0x00B0F59E File Offset: 0x00B0D79E
		// (set) Token: 0x0601FEB0 RID: 130736 RVA: 0x00B0F5A6 File Offset: 0x00B0D7A6
		[WebPartStorage(Storage.Shared)]
		public int RowLimit
		{
			get
			{
				return this.maxItemCount;
			}
			set
			{
				this.maxItemCount = value;
			}
		}

		// Token: 0x1700A3EC RID: 41964
		// (get) Token: 0x0601FEB1 RID: 130737 RVA: 0x00B0F5AF File Offset: 0x00B0D7AF
		// (set) Token: 0x0601FEB2 RID: 130738 RVA: 0x00B0F5B7 File Offset: 0x00B0D7B7
		internal SPList WhereaboutsList
		{
			get
			{
				return this.whereaboutsList;
			}
			set
			{
				this.whereaboutsList = value;
			}
		}

		// Token: 0x1700A3ED RID: 41965
		// (get) Token: 0x0601FEB3 RID: 130739 RVA: 0x00B0F5C0 File Offset: 0x00B0D7C0
		internal SPList CallTrackingList
		{
			get
			{
				SPList splist = null;
				if (this.CallTrackingListId != Guid.Empty)
				{
					try
					{
						this.EnsureWeb();
						splist = this.web.Lists[this.CallTrackingListId];
					}
					catch (ArgumentException)
					{
					}
				}
				return splist;
			}
		}

		// Token: 0x1700A3EE RID: 41966
		// (get) Token: 0x0601FEB4 RID: 130740 RVA: 0x00B0F614 File Offset: 0x00B0D814
		internal SPList EventList
		{
			get
			{
				SPList splist = null;
				if (this.EventListId != Guid.Empty)
				{
					try
					{
						this.EnsureWeb();
						splist = this.web.Lists[this.EventListId];
					}
					catch (ArgumentException)
					{
					}
				}
				return splist;
			}
		}

		// Token: 0x1700A3EF RID: 41967
		// (get) Token: 0x0601FEB5 RID: 130741 RVA: 0x00B0F668 File Offset: 0x00B0D868
		// (set) Token: 0x0601FEB6 RID: 130742 RVA: 0x00B0F670 File Offset: 0x00B0D870
		internal SPListItem WhereaboutsListItemMe
		{
			get
			{
				return this.whereaboutsListItemMe;
			}
			set
			{
				this.whereaboutsListItemMe = value;
			}
		}

		// Token: 0x1700A3F0 RID: 41968
		// (get) Token: 0x0601FEB7 RID: 130743 RVA: 0x00B0F679 File Offset: 0x00B0D879
		// (set) Token: 0x0601FEB8 RID: 130744 RVA: 0x00B0F681 File Offset: 0x00B0D881
		internal List<SPListItem> WhereaboutsListItemsFiltered
		{
			get
			{
				return this.whereaboutsListItemsFiltered;
			}
			set
			{
				this.whereaboutsListItemsFiltered = value;
			}
		}

		// Token: 0x1700A3F1 RID: 41969
		// (get) Token: 0x0601FEB9 RID: 130745 RVA: 0x00B0F68A File Offset: 0x00B0D88A
		internal SPUserCollection SiteUsers
		{
			get
			{
				if (this.siteUsers == null)
				{
					this.siteUsers = base.Web.SiteUsers;
					int count = this.siteUsers.Count;
				}
				return this.siteUsers;
			}
		}

		// Token: 0x1700A3F2 RID: 41970
		// (get) Token: 0x0601FEBA RID: 130746 RVA: 0x00B0F6B7 File Offset: 0x00B0D8B7
		internal SPGroupCollection SiteGroups
		{
			get
			{
				if (this.siteGroups == null)
				{
					this.siteGroups = base.Web.SiteGroups;
					int count = this.siteGroups.Count;
				}
				return this.siteGroups;
			}
		}

		// Token: 0x1700A3F3 RID: 41971
		// (get) Token: 0x0601FEBB RID: 130747 RVA: 0x00B0F6E4 File Offset: 0x00B0D8E4
		internal IDictionary<int, SPPrincipalInfo> PrincipalInfos
		{
			get
			{
				if (this.principalInfos == null)
				{
					IList<int> list = new List<int>();
					if (this.WhereaboutsListItemMe != null)
					{
						string text = this.WhereaboutsListItemMe["Name"].ToString();
						list.Add(Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture));
					}
					for (int i = this.MinItemIndex; i < this.MaxItemIndex; i++)
					{
						SPListItem splistItem = this.WhereaboutsListItemsFiltered[i];
						string text2 = splistItem["Name"].ToString();
						list.Add(Convert.ToInt32(text2.Substring(0, text2.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture));
					}
					this.principalInfos = SPUtility.GetPrincipalInfoByIds(base.Web, list);
				}
				return this.principalInfos;
			}
		}

		// Token: 0x1700A3F4 RID: 41972
		// (get) Token: 0x0601FEBC RID: 130748 RVA: 0x00B0F7B5 File Offset: 0x00B0D9B5
		// (set) Token: 0x0601FEBD RID: 130749 RVA: 0x00B0F7BD File Offset: 0x00B0D9BD
		internal ArrayList SelectedUsers
		{
			get
			{
				return this.selectedUsers;
			}
			set
			{
				this.selectedUsers = value;
			}
		}

		// Token: 0x1700A3F5 RID: 41973
		// (get) Token: 0x0601FEBE RID: 130750 RVA: 0x00B0F7C6 File Offset: 0x00B0D9C6
		// (set) Token: 0x0601FEBF RID: 130751 RVA: 0x00B0F7CE File Offset: 0x00B0D9CE
		internal int MinItemIndex
		{
			get
			{
				return this.minItemIndex;
			}
			set
			{
				this.minItemIndex = value;
			}
		}

		// Token: 0x1700A3F6 RID: 41974
		// (get) Token: 0x0601FEC0 RID: 130752 RVA: 0x00B0F7D7 File Offset: 0x00B0D9D7
		// (set) Token: 0x0601FEC1 RID: 130753 RVA: 0x00B0F7DF File Offset: 0x00B0D9DF
		internal int MaxItemIndex
		{
			get
			{
				return this.maxItemIndex;
			}
			set
			{
				this.maxItemIndex = value;
			}
		}

		// Token: 0x0601FEC2 RID: 130754 RVA: 0x00B0F7E8 File Offset: 0x00B0D9E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601FEC3 RID: 130755 RVA: 0x00B0F7EC File Offset: 0x00B0D9EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.EnsureWeb();
			if (!this.web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				return;
			}
			this.m_groupPicker = new PeopleEditor();
			this.m_groupPicker.ID = "WhereaboutsGroupPicker";
			this.m_groupPicker.AllowEmpty = true;
			this.m_groupPicker.MultiSelect = true;
			this.m_groupPicker.SelectionSet = "User";
			this.m_groupPicker.Visible = true;
			this.Controls.Add(this.m_groupPicker);
			this.m_groupPickerButton = new HyperLink();
			this.m_groupPickerButton.ImageUrl = SPUtility.ContextImagesRoot + "addressbook.gif";
			this.m_groupPickerButton.ToolTip = SPResource.GetString("PickerDialogBrowseButtonToolTip", new object[0]);
			this.m_groupPickerButton.NavigateUrl = "javascript:__WhereaboutsGroupPickerDialog_" + this.m_groupPicker.ClientID + "()";
			this.Controls.Add(this.m_groupPickerButton);
			this.m_groupSelector = new DropDownList();
			this.m_groupSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("WebpartWAGroupPickerAllUsers", new object[0])), Convert.ToString(-2, CultureInfo.InvariantCulture)));
			int num = ((base.Web.AssociatedOwnerGroup == null) ? (-1) : base.Web.AssociatedOwnerGroup.ID);
			int num2 = ((base.Web.AssociatedVisitorGroup == null) ? (-1) : base.Web.AssociatedVisitorGroup.ID);
			int num3 = ((base.Web.AssociatedMemberGroup == null) ? (-1) : base.Web.AssociatedMemberGroup.ID);
			foreach (object obj in this.SiteGroups)
			{
				SPGroup spgroup = (SPGroup)obj;
				int id = spgroup.ID;
				if (id != num && id != num2 && id != num3 && spgroup.CanCurrentUserViewMembership)
				{
					this.m_groupSelector.Items.Add(new ListItem(SPHttpUtility.NoEncode(spgroup.Name), Convert.ToString(id, CultureInfo.InvariantCulture)));
				}
			}
			this.m_groupSelector.CssClass = "UserSelect";
			this.m_groupSelector.AutoPostBack = true;
			this.Controls.Add(this.m_groupSelector);
			if (this.m_groupSelector.Items.FindByValue(Convert.ToString(this.SelectedEntityId, CultureInfo.InvariantCulture)) == null)
			{
				this.SelectedEntityId = -2;
			}
			this.m_groupSelector.SelectedValue = Convert.ToString(this.SelectedEntityId, CultureInfo.InvariantCulture);
			this.m_listView = new WhereaboutsListView();
			this.Controls.Add(this.m_listView);
			this.m_pageSelector = this.PageSelector();
			this.Controls.Add(this.m_pageSelector);
		}

		// Token: 0x0601FEC4 RID: 130756 RVA: 0x00B0FAD0 File Offset: 0x00B0DCD0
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

		// Token: 0x0601FEC5 RID: 130757 RVA: 0x00B0FB34 File Offset: 0x00B0DD34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			if (!this.web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				WhereaboutsWebPart.RenderDescription(output, SPResource.GetString("RequestAccessMessage1", new object[0]));
				return;
			}
			if (this.WhereaboutsList == null)
			{
				string text = SPHttpUtility.NoEncode(SPResource.GetString("WebpartWANoListMessage", new object[0]));
				WhereaboutsWebPart.RenderDescription(output, text, false);
				return;
			}
			if (this.m_bListThrottled)
			{
				string text2 = SPHttpUtility.NoEncode(SPResource.GetString("WebpartWAReachLimit", new object[0]));
				WhereaboutsWebPart.RenderDescription(output, text2, false);
				return;
			}
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderGroupSelector(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderListView(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-gb-right");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderPageSelector(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601FEC6 RID: 130758 RVA: 0x00B0FC70 File Offset: 0x00B0DE70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			WhereaboutsToolpart whereaboutsToolpart = new WhereaboutsToolpart();
			return new ToolPart[] { whereaboutsToolpart, webPartToolPart };
		}

		// Token: 0x0601FEC7 RID: 130759 RVA: 0x00B0FC9C File Offset: 0x00B0DE9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureWeb();
			this.WhereaboutsList = GroupBoardUtility.GetWhereAboutsList(this.web);
			if (this.WhereaboutsList != null)
			{
				this.TitleUrl = this.WhereaboutsList.DefaultViewUrl;
				this.Description = this.WhereaboutsList.Description;
			}
			this.EnsureChildControls();
			if (this.m_groupSelector != null)
			{
				this.m_groupSelector.SelectedIndexChanged += this.OnSelectGroup;
			}
			if (this.m_pageSelectorDropDown != null)
			{
				this.m_pageSelectorDropDown.SelectedIndexChanged += this.OnSelectPage;
			}
			if (this.m_Prev != null)
			{
				this.m_Prev.Click += this.OnPrevButtonClicked;
			}
			if (this.m_Next != null)
			{
				this.m_Next.Click += this.OnNextButtonClicked;
			}
		}

		// Token: 0x0601FEC8 RID: 130760 RVA: 0x00B0FD78 File Offset: 0x00B0DF78
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!this.web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				return;
			}
			base.OnPreRender(e);
			CssRegistration.Register(this, "groupboard.css");
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, "WhereaboutClientScript"))
			{
				string text = string.Empty;
				text += string.Format(CultureInfo.InvariantCulture, "<script language=\"{0}\" src=\"{1}{2}\"></script>", new object[]
				{
					"javascript",
					GroupBoardUtility.MakeLayoutsUrl(this.web, "", true, this.web.UIVersion <= 4, true),
					"bform.js"
				});
				text += string.Format(CultureInfo.InvariantCulture, "<script language=\"{0}\" src=\"{1}{2}\"></script>", new object[]
				{
					"javascript",
					GroupBoardUtility.MakeLayoutsUrl(this.web, "", true, this.web.UIVersion <= 4, true),
					"groupboard.js"
				});
				ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "WhereaboutClientScript", text, false);
			}
			string text2 = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {0}px; dialogHeight : {1}px;";
			if (!this.m_groupPicker.IsIE55Plus())
			{
				text2 = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width={0}px,height={1}px";
			}
			text2 = string.Format(CultureInfo.InvariantCulture, text2, new object[]
			{
				this.m_groupPicker.DialogWidth.ToString(CultureInfo.InvariantCulture),
				this.m_groupPicker.DialogHeight.ToString(CultureInfo.InvariantCulture)
			});
			string text3 = GroupBoardUtility.MakeLayoutsUrl(this.web, "", false, false, false) + SPHttpUtility.UrlPathEncode(PickerDialog.GetPickerDialogPage(this.m_groupPicker, typeof(PeoplePickerDialog), this.m_groupPicker.DialogTitle, "", this.m_groupPicker.DialogImage), false);
			SPPageContentManager.RegisterClientScriptBlock(this, typeof(WhereaboutsWebPart), "__WhereaboutsGroupPickerDialog_" + this.ClientID, string.Concat(new string[]
			{
				"\r\n                    function __WhereaboutsGroupPickerCallbackWrapper_",
				this.m_groupPicker.ClientID,
				"(xml)\r\n                    {\r\n                        if(xml==null)\r\n                            return;\r\n\r\n                        var ctx='",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_groupPicker.ClientID),
				"';\r\n                        EntityEditorCallback(xml,ctx);\r\n                        schedulePostBack();\r\n                    }\r\n                    function __WhereaboutsGroupPickerDialog_",
				this.m_groupPicker.ClientID,
				"(defaultSearch)\r\n                    {\r\n                        if(defaultSearch==undefined)\r\n                            defaultSearch='';\r\n                        var sDialogUrl = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
				"';\r\n                        sDialogUrl = sDialogUrl + '&DefaultSearch=' + escapeProperly(defaultSearch);\r\n                        var sFeatures='",
				text2,
				"';\r\n                        var rv=commonShowModalDialog(sDialogUrl, sFeatures, __WhereaboutsGroupPickerCallbackWrapper_",
				this.m_groupPicker.ClientID,
				");\r\n                    }\r\n"
			}));
			this.WhereaboutsListItemMe = null;
			this.WhereaboutsListItemsFiltered = new List<SPListItem>();
			if (this.WhereaboutsList != null)
			{
				try
				{
					this.SelectedUsers = (this.Page.IsPostBack ? this.m_groupPicker.Accounts : null);
					this.GetFilteredListItems();
				}
				catch (SPQueryThrottledException)
				{
					this.m_bListThrottled = true;
				}
			}
			int count = this.WhereaboutsListItemsFiltered.Count;
			if (count != 0 || this.WhereaboutsListItemMe != null)
			{
				int num = this.RowLimit;
				if (this.WhereaboutsListItemMe != null)
				{
					num--;
				}
				if (count > num)
				{
					this.maxPageNumber = (count - 1) / num + 1;
				}
				else
				{
					this.maxPageNumber = 1;
				}
				if (this.CurrentPageId > this.maxPageNumber)
				{
					this.CurrentPageId = this.maxPageNumber;
				}
				this.MinItemIndex = num * (this.CurrentPageId - 1);
				this.MaxItemIndex = num * this.CurrentPageId;
				if (this.MaxItemIndex > count)
				{
					this.MaxItemIndex = count;
				}
			}
			int num2 = this.CurrentPageId;
			if (num2 > 1)
			{
				this.m_Prev.Enabled = true;
				this.m_Prev.CssClass = "UserToolBarTextArea";
			}
			else
			{
				this.m_Prev.Enabled = false;
				this.m_Prev.CssClass = "UserToolbarDisabledLink";
			}
			if (num2 < this.maxPageNumber)
			{
				this.m_Next.Enabled = true;
				this.m_Next.CssClass = "UserToolBarTextArea";
			}
			else
			{
				this.m_Next.Enabled = false;
				this.m_Next.CssClass = "UserToolbarDisabledLink";
			}
			this.m_pageSelectorDropDown.Enabled = this.maxPageNumber > 1;
			this.m_pageSelectorDropDown.Items.Clear();
			for (int i = 1; i <= this.maxPageNumber; i++)
			{
				this.m_pageSelectorDropDown.Items.Add(new ListItem(i.ToString(CultureInfo.InvariantCulture)));
			}
			this.m_pageSelectorDropDown.SelectedIndex = num2 - 1;
		}

		// Token: 0x0601FEC9 RID: 130761 RVA: 0x00B101F8 File Offset: 0x00B0E3F8
		protected virtual void OnSelectGroup(object sender, EventArgs e)
		{
			this.m_groupPicker.UpdateEntities(new ArrayList());
			int num = Convert.ToInt32(this.m_groupSelector.SelectedValue, CultureInfo.InvariantCulture);
			if (this.SelectedEntityId != num)
			{
				this.SelectedEntityId = num;
				this.CurrentPageId = 1;
			}
			if (this.web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
			{
				base.SaveProperties = true;
			}
		}

		// Token: 0x0601FECA RID: 130762 RVA: 0x00B1025C File Offset: 0x00B0E45C
		protected virtual void OnPrevButtonClicked(object sender, EventArgs e)
		{
			this.m_pageSelectorDropDown.SelectedIndex--;
			this.CurrentPageId = this.m_pageSelectorDropDown.SelectedIndex + 1;
			if (this.web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
			{
				base.SaveProperties = true;
			}
		}

		// Token: 0x0601FECB RID: 130763 RVA: 0x00B102AC File Offset: 0x00B0E4AC
		protected virtual void OnNextButtonClicked(object sender, EventArgs e)
		{
			this.m_pageSelectorDropDown.SelectedIndex++;
			this.CurrentPageId = this.m_pageSelectorDropDown.SelectedIndex + 1;
			if (this.web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
			{
				base.SaveProperties = true;
			}
		}

		// Token: 0x0601FECC RID: 130764 RVA: 0x00B102F9 File Offset: 0x00B0E4F9
		protected virtual void OnSelectPage(object sender, EventArgs e)
		{
			this.CurrentPageId = this.m_pageSelectorDropDown.SelectedIndex + 1;
			if (this.web.DoesUserHavePermissions(SPBasePermissions.UpdatePersonalWebParts))
			{
				base.SaveProperties = true;
			}
		}

		// Token: 0x0601FECD RID: 130765 RVA: 0x00B10328 File Offset: 0x00B0E528
		private void RenderGroupSelector(HtmlTextWriter output)
		{
			output.Write("<div style=\"display:none;\">");
			this.m_groupPicker.RenderControl(output);
			output.Write("</div>");
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "5");
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "center");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.m_groupSelector.RenderControl(output);
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Valign, "center");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.m_groupPickerButton.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0601FECE RID: 130766 RVA: 0x00B103FF File Offset: 0x00B0E5FF
		private void RenderListView(HtmlTextWriter output)
		{
			this.RenderViewHeader();
			this.RenderViewBody(output);
		}

		// Token: 0x0601FECF RID: 130767 RVA: 0x00B10410 File Offset: 0x00B0E610
		private void RenderViewHeader()
		{
			SPList splist = this.WhereaboutsList;
			string text = string.Empty;
			this.EnsureWeb();
			text += "var dtop = new DateOptions; ";
			text = text + "var " + base.Qualifier + "DateOptions=dtop; ";
			object obj = text;
			text = string.Concat(new object[]
			{
				obj,
				"dtop.webTZOffsetMin = ",
				this.web.RegionalSettings.TimeZone.Information.Bias,
				"; "
			});
			text += "ctx = new ContextInfo(); ";
			text = text + "ctx.listBaseType = \"" + splist.BaseType.ToString() + "\"; ";
			text = text + "ctx.listTemplate = \"" + Enum.Format(typeof(SPListTemplateType), splist.BaseTemplate, "d") + "\"; ";
			text = text + "ctx.listName = \"" + splist.ID.ToString() + "\"; ";
			text = text + "ctx.HttpRoot = \"" + SPEncode.UrlEncodeAsUrl(this.web.Url) + "\"; ";
			text = text + "ctx.imagesPath = \"" + SPUtility.ContextImagesRoot + "\"; ";
			text = text + "ctx.displayFormUrl = \"" + SPEncode.UrlEncodeAsUrl(SPUtility.GetListItemDisplayFormPrefix(this.web) + "4&ListId=" + splist.InternalName) + "\"; ";
			text = text + "ctx.editFormUrl  =\"" + SPEncode.UrlEncodeAsUrl(SPUtility.GetListItemDisplayFormPrefix(this.web) + "6&ListId=" + splist.InternalName) + "\"; ";
			text += "ctx.isWebEditorPreview = 0;";
			text += "ctx.rootFolderForDisplay = '';";
			text = text + "ctx.ctxId = \"" + base.Qualifier + "\"; ";
			text = text + "ctx" + base.Qualifier + " = ctx;";
			SPPageContentManager.RegisterStartupScript(this, typeof(WhereaboutsWebPart), "Start", text);
		}

		// Token: 0x0601FED0 RID: 130768 RVA: 0x00B10618 File Offset: 0x00B0E818
		private void RenderViewBody(HtmlTextWriter output)
		{
			if (this.WhereaboutsListItemMe == null && this.WhereaboutsListItemsFiltered != null && this.WhereaboutsListItemsFiltered.Count == 0)
			{
				string @string = SPResource.GetString("WebpartWANoUserMessage", new object[0]);
				string string2 = SPResource.GetString("WebpartWANoUserHere", new object[0]);
				string text = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(@string), new object[] { string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					SPEncode.UrlEncodeAsUrl(this.web.Url + "/" + this.WhereaboutsList.Forms[PAGETYPE.PAGE_NEWFORM].Url),
					SPHttpUtility.HtmlEncode(string2)
				}) });
				WhereaboutsWebPart.RenderDescription(output, text, false);
				return;
			}
			this.m_listView.RenderControl(output);
		}

		// Token: 0x0601FED1 RID: 130769 RVA: 0x00B106F5 File Offset: 0x00B0E8F5
		private void RenderPageSelector(HtmlTextWriter output)
		{
			if (this.m_pageSelector != null)
			{
				this.m_pageSelector.RenderControl(output);
			}
		}

		// Token: 0x0601FED2 RID: 130770 RVA: 0x00B1070B File Offset: 0x00B0E90B
		private static void RenderDescription(HtmlTextWriter output, string description)
		{
			WhereaboutsWebPart.RenderDescription(output, description, true);
		}

		// Token: 0x0601FED3 RID: 130771 RVA: 0x00B10718 File Offset: 0x00B0E918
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

		// Token: 0x0601FED4 RID: 130772 RVA: 0x00B107B4 File Offset: 0x00B0E9B4
		private Control PageSelector()
		{
			Control control = new Control();
			this.m_pageSelectorDropDown = new DropDownList();
			this.m_pageSelectorDropDown.CssClass = "UserSelect";
			this.m_pageSelectorDropDown.AutoPostBack = true;
			this.m_Prev = new LinkButton();
			this.m_Prev.Text = SPEncode.HtmlEncode(SPResource.GetString("WebpartWAPrevPageCaption", new object[0]));
			this.m_Next = new LinkButton();
			this.m_Next.Text = SPEncode.HtmlEncode(SPResource.GetString("WebpartWANextPageCaption", new object[0]));
			Table table = new Table();
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			TableCell tableCell2 = new TableCell();
			TableCell tableCell3 = new TableCell();
			tableCell.Controls.Add(this.m_Prev);
			tableCell2.Controls.Add(this.m_pageSelectorDropDown);
			tableCell3.Controls.Add(this.m_Next);
			tableRow.Cells.Add(tableCell);
			tableRow.Cells.Add(tableCell2);
			tableRow.Cells.Add(tableCell3);
			table.Rows.Add(tableRow);
			control.Controls.Add(table);
			return control;
		}

		// Token: 0x0601FED5 RID: 130773 RVA: 0x00B108DC File Offset: 0x00B0EADC
		private void EnsureWeb()
		{
			if (this.web != null)
			{
				return;
			}
			this.web = SPControl.GetContextWeb(this.Context);
		}

		// Token: 0x0601FED6 RID: 130774 RVA: 0x00B108F8 File Offset: 0x00B0EAF8
		private SPListItemCollection GetListItems()
		{
			SPQuery spquery = new SPQuery();
			string text = string.Empty;
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			if (this.SelectedUsers != null && this.SelectedUsers.Count > 0)
			{
				stringBuilder.Append("<Where>");
				stringBuilder.Append("<In>");
				stringBuilder.Append("<FieldRef Name=\"Name\" LookupId=\"TRUE\"/>");
				stringBuilder.Append("<Values>");
				foreach (object obj in this.SelectedUsers)
				{
					try
					{
						string text2 = (string)obj;
						SPUser spuser = this.SiteUsers[text2];
						stringBuilder.Append("<Value Type=\"Integer\">" + spuser.ID.ToString(CultureInfo.InvariantCulture) + "</Value>");
					}
					catch (SPException)
					{
					}
				}
				stringBuilder.Append("</Values>");
				stringBuilder.Append("</In>");
				stringBuilder.Append("</Where>");
			}
			else if (this.SelectedEntityId != -2)
			{
				SPGroup byID = this.SiteGroups.GetByID(this.SelectedEntityId);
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
			text = WhereaboutsWebPart.GetViewFieldsString(arrayList);
			spquery.Query = stringBuilder.ToString();
			spquery.ViewFields = text;
			return this.WhereaboutsList.GetItems(spquery);
		}

		// Token: 0x0601FED7 RID: 130775 RVA: 0x00B10B4C File Offset: 0x00B0ED4C
		private static string GetViewFieldsString(ArrayList array)
		{
			string text = string.Empty;
			foreach (object obj in array)
			{
				string text2 = (string)obj;
				text = text + "<FieldRef Name=\"" + text2 + "\" />";
			}
			return text;
		}

		// Token: 0x0601FED8 RID: 130776 RVA: 0x00B10BB4 File Offset: 0x00B0EDB4
		private void GetFilteredListItems()
		{
			SPListItemCollection listItems = this.GetListItems();
			foreach (object obj in listItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (splistItem != null && splistItem["Name"] != null)
				{
					string text = splistItem["Name"].ToString();
					int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), CultureInfo.InvariantCulture);
					SPUser spuser = null;
					try
					{
						spuser = this.SiteUsers.GetByID(num);
					}
					catch (SPException)
					{
					}
					if (spuser != null)
					{
						if (this.web.CurrentUser.ID == num)
						{
							this.WhereaboutsListItemMe = splistItem;
						}
						else
						{
							this.WhereaboutsListItemsFiltered.Add(splistItem);
						}
					}
				}
			}
		}

		// Token: 0x0601FED9 RID: 130777 RVA: 0x00B10CA4 File Offset: 0x00B0EEA4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			EventArgs e = new EventArgs();
			this.OnInit(e);
			this.OnLoad(e);
			this.RenderWebPart(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x0401A018 RID: 106520
		private const int ALL_USERS_ID = -2;

		// Token: 0x0401A019 RID: 106521
		private const int MAX_ITEM_COUNT = 10;

		// Token: 0x0401A01A RID: 106522
		private const string scriptFileNameGBWCommon = "groupboard.js";

		// Token: 0x0401A01B RID: 106523
		private const string scriptBlockFormat = "<script language=\"{0}\" src=\"{1}{2}\"></script>";

		// Token: 0x0401A01C RID: 106524
		private const string cssFileNameGBWCommon = "groupboard.css";

		// Token: 0x0401A01D RID: 106525
		private const string imageEntityDialog = "addressbook.gif";

		// Token: 0x0401A01E RID: 106526
		private PeopleEditor m_groupPicker;

		// Token: 0x0401A01F RID: 106527
		private HyperLink m_groupPickerButton;

		// Token: 0x0401A020 RID: 106528
		private DropDownList m_groupSelector;

		// Token: 0x0401A021 RID: 106529
		private WhereaboutsListView m_listView;

		// Token: 0x0401A022 RID: 106530
		private Control m_pageSelector;

		// Token: 0x0401A023 RID: 106531
		private bool m_bListThrottled;

		// Token: 0x0401A024 RID: 106532
		private LinkButton m_Prev;

		// Token: 0x0401A025 RID: 106533
		private DropDownList m_pageSelectorDropDown;

		// Token: 0x0401A026 RID: 106534
		private LinkButton m_Next;

		// Token: 0x0401A027 RID: 106535
		private SPWeb web;

		// Token: 0x0401A028 RID: 106536
		private int maxPageNumber;

		// Token: 0x0401A029 RID: 106537
		private int selectedEntityId;

		// Token: 0x0401A02A RID: 106538
		private int currentPageId;

		// Token: 0x0401A02B RID: 106539
		private Guid? callTrackingListId;

		// Token: 0x0401A02C RID: 106540
		private Guid? eventListId;

		// Token: 0x0401A02D RID: 106541
		private int maxItemCount = 10;

		// Token: 0x0401A02E RID: 106542
		private SPList whereaboutsList;

		// Token: 0x0401A02F RID: 106543
		private SPListItem whereaboutsListItemMe;

		// Token: 0x0401A030 RID: 106544
		private List<SPListItem> whereaboutsListItemsFiltered;

		// Token: 0x0401A031 RID: 106545
		private SPUserCollection siteUsers;

		// Token: 0x0401A032 RID: 106546
		private SPGroupCollection siteGroups;

		// Token: 0x0401A033 RID: 106547
		private IDictionary<int, SPPrincipalInfo> principalInfos;

		// Token: 0x0401A034 RID: 106548
		private ArrayList selectedUsers;

		// Token: 0x0401A035 RID: 106549
		private int minItemIndex;

		// Token: 0x0401A036 RID: 106550
		private int maxItemIndex;
	}
}
