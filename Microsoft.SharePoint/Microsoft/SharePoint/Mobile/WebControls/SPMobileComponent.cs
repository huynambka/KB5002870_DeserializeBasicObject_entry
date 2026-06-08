using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200252E RID: 9518
	[PersistChildren(false)]
	[ParseChildren(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileComponent : WebControl
	{
		// Token: 0x17006FB0 RID: 28592
		// (get) Token: 0x060175C7 RID: 95687 RVA: 0x008EB8FF File Offset: 0x008E9AFF
		// (set) Token: 0x060175C6 RID: 95686 RVA: 0x008EB8F6 File Offset: 0x008E9AF6
		public virtual bool BreakAfter
		{
			get
			{
				return this.m_breakAfter;
			}
			set
			{
				this.m_breakAfter = value;
			}
		}

		// Token: 0x060175C8 RID: 95688 RVA: 0x008EB907 File Offset: 0x008E9B07
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x060175C9 RID: 95689 RVA: 0x008EB910 File Offset: 0x008E9B10
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
		}

		// Token: 0x17006FB1 RID: 28593
		// (get) Token: 0x060175CA RID: 95690 RVA: 0x008EB91F File Offset: 0x008E9B1F
		internal SPMobileComponent ParentMobileComponent
		{
			get
			{
				if (this.m_parentMobileComponent == null)
				{
					this.m_parentMobileComponent = this.GetParentMobileComponent(this);
				}
				return this.m_parentMobileComponent;
			}
		}

		// Token: 0x17006FB2 RID: 28594
		// (get) Token: 0x060175CB RID: 95691 RVA: 0x008EB93C File Offset: 0x008E9B3C
		protected virtual SPContext SharePointContext
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_SPContext == null && parentMobileComponent != null)
				{
					this.m_SPContext = parentMobileComponent.SharePointContext;
				}
				if (this.m_SPContext == null)
				{
					this.m_SPContext = SPContext.GetContext(this.Context);
					this.m_SPContext.FormContext.FormMode = this.ControlMode;
				}
				return this.m_SPContext;
			}
		}

		// Token: 0x17006FB3 RID: 28595
		// (get) Token: 0x060175CC RID: 95692 RVA: 0x008EB99C File Offset: 0x008E9B9C
		protected virtual SPRegionalSettings RegionalSettings
		{
			get
			{
				if (this.SharePointContext != null)
				{
					return this.SharePointContext.RegionalSettings;
				}
				return null;
			}
		}

		// Token: 0x17006FB4 RID: 28596
		// (get) Token: 0x060175CD RID: 95693 RVA: 0x008EB9B3 File Offset: 0x008E9BB3
		protected virtual SPMobileContext MobileContext
		{
			get
			{
				return this.SharePointContext.MobileContext;
			}
		}

		// Token: 0x17006FB5 RID: 28597
		// (get) Token: 0x060175CE RID: 95694 RVA: 0x008EB9C0 File Offset: 0x008E9BC0
		public virtual SPWeb Web
		{
			get
			{
				SPWeb web = this.SharePointContext.Web;
				if (web == null)
				{
					ULS.SendTraceTag(603993U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Web: {0} is null.", new object[] { web });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
				}
				return web;
			}
		}

		// Token: 0x17006FB6 RID: 28598
		// (get) Token: 0x060175CF RID: 95695 RVA: 0x008EBA1C File Offset: 0x008E9C1C
		// (set) Token: 0x060175D0 RID: 95696 RVA: 0x008EBA82 File Offset: 0x008E9C82
		public virtual Guid ListId
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_ListId == Guid.Empty && parentMobileComponent != null)
				{
					this.m_ListId = parentMobileComponent.ListId;
				}
				if (this.m_ListId == Guid.Empty && this.MobileContext != null)
				{
					this.m_ListId = this.SharePointContext.ListId;
				}
				return this.m_ListId;
			}
			set
			{
				this.m_ListId = value;
			}
		}

		// Token: 0x17006FB7 RID: 28599
		// (get) Token: 0x060175D1 RID: 95697 RVA: 0x008EBA8C File Offset: 0x008E9C8C
		// (set) Token: 0x060175D2 RID: 95698 RVA: 0x008EBADE File Offset: 0x008E9CDE
		public virtual SPList List
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_List == null && parentMobileComponent != null)
				{
					this.m_List = parentMobileComponent.List;
				}
				if (this.m_List == null && this.SharePointContext != null)
				{
					this.m_List = this.SharePointContext.List;
				}
				return this.m_List;
			}
			set
			{
				this.m_List = value;
				if (this.m_List != null)
				{
					this.ListId = this.m_List.ID;
				}
			}
		}

		// Token: 0x17006FB8 RID: 28600
		// (get) Token: 0x060175D3 RID: 95699 RVA: 0x008EBB00 File Offset: 0x008E9D00
		// (set) Token: 0x060175D4 RID: 95700 RVA: 0x008EBB31 File Offset: 0x008E9D31
		internal string AlternateText
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_alternateText == null && parentMobileComponent != null)
				{
					this.m_alternateText = parentMobileComponent.AlternateText;
				}
				return this.m_alternateText;
			}
			set
			{
				this.m_alternateText = value;
			}
		}

		// Token: 0x17006FB9 RID: 28601
		// (get) Token: 0x060175D5 RID: 95701 RVA: 0x008EBB3C File Offset: 0x008E9D3C
		// (set) Token: 0x060175D6 RID: 95702 RVA: 0x008EBB6D File Offset: 0x008E9D6D
		internal string AlternateUrl
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_alternateUrl == null && parentMobileComponent != null)
				{
					this.m_alternateUrl = parentMobileComponent.AlternateUrl;
				}
				return this.m_alternateUrl;
			}
			set
			{
				this.m_alternateUrl = value;
			}
		}

		// Token: 0x17006FBA RID: 28602
		// (get) Token: 0x060175D7 RID: 95703 RVA: 0x008EBB78 File Offset: 0x008E9D78
		// (set) Token: 0x060175D8 RID: 95704 RVA: 0x008EBBDE File Offset: 0x008E9DDE
		public virtual Guid ViewId
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_ViewId == Guid.Empty && parentMobileComponent != null)
				{
					this.m_ViewId = parentMobileComponent.ViewId;
				}
				if (this.m_ViewId == Guid.Empty && this.MobileContext != null)
				{
					this.m_ViewId = this.MobileContext.ViewId;
				}
				return this.m_ViewId;
			}
			set
			{
				this.m_ViewId = value;
			}
		}

		// Token: 0x17006FBB RID: 28603
		// (get) Token: 0x060175D9 RID: 95705 RVA: 0x008EBBE8 File Offset: 0x008E9DE8
		// (set) Token: 0x060175DA RID: 95706 RVA: 0x008EBC3A File Offset: 0x008E9E3A
		public virtual SPView View
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_View == null && parentMobileComponent != null)
				{
					this.m_View = parentMobileComponent.View;
				}
				if (this.m_View == null && this.MobileContext != null)
				{
					this.m_View = this.MobileContext.View;
				}
				return this.m_View;
			}
			set
			{
				this.m_View = value;
				if (this.m_View != null)
				{
					this.ViewId = this.m_View.ID;
				}
			}
		}

		// Token: 0x17006FBC RID: 28604
		// (get) Token: 0x060175DB RID: 95707 RVA: 0x008EBC5C File Offset: 0x008E9E5C
		// (set) Token: 0x060175DC RID: 95708 RVA: 0x008EBCB5 File Offset: 0x008E9EB5
		public string MobileDefaultViewUrl
		{
			get
			{
				if (this.AlternateUrl != null)
				{
					return this.AlternateUrl;
				}
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_MobileDefaultViewUrl == null && parentMobileComponent != null)
				{
					this.m_MobileDefaultViewUrl = parentMobileComponent.MobileDefaultViewUrl;
				}
				if (this.m_MobileDefaultViewUrl == null)
				{
					this.m_MobileDefaultViewUrl = this.List.MobileDefaultViewUrl;
				}
				return this.m_MobileDefaultViewUrl;
			}
			set
			{
				this.m_MobileDefaultViewUrl = value;
			}
		}

		// Token: 0x17006FBD RID: 28605
		// (get) Token: 0x060175DD RID: 95709 RVA: 0x008EBCC0 File Offset: 0x008E9EC0
		// (set) Token: 0x060175DE RID: 95710 RVA: 0x008EBD12 File Offset: 0x008E9F12
		public virtual int ItemId
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_ItemId == 0 && parentMobileComponent != null)
				{
					this.m_ItemId = parentMobileComponent.ItemId;
				}
				if (this.m_ItemId == 0 && this.MobileContext != null)
				{
					this.m_ItemId = this.SharePointContext.ItemId;
				}
				return this.m_ItemId;
			}
			set
			{
				this.m_ItemId = value;
			}
		}

		// Token: 0x17006FBE RID: 28606
		// (get) Token: 0x060175DF RID: 95711 RVA: 0x008EBD1C File Offset: 0x008E9F1C
		// (set) Token: 0x060175E0 RID: 95712 RVA: 0x008EBD87 File Offset: 0x008E9F87
		public virtual SPItem Item
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_Item == null && parentMobileComponent != null)
				{
					this.m_Item = parentMobileComponent.Item;
				}
				if (this.m_Item == null && this.MobileContext != null)
				{
					this.m_Item = this.SharePointContext.Item;
				}
				if (this.m_Item != null)
				{
					this.ItemId = this.m_Item.ID;
				}
				return this.m_Item;
			}
			set
			{
				this.m_Item = value;
				if (this.m_Item != null)
				{
					this.ItemId = this.m_Item.ID;
				}
			}
		}

		// Token: 0x17006FBF RID: 28607
		// (get) Token: 0x060175E1 RID: 95713 RVA: 0x008EBDA9 File Offset: 0x008E9FA9
		// (set) Token: 0x060175E2 RID: 95714 RVA: 0x008EBDB6 File Offset: 0x008E9FB6
		public virtual SPListItem ListItem
		{
			get
			{
				return this.Item as SPListItem;
			}
			set
			{
				this.Item = value;
			}
		}

		// Token: 0x060175E3 RID: 95715 RVA: 0x008EBDC0 File Offset: 0x008E9FC0
		protected virtual bool IsRecurrenceItem()
		{
			if ((this.List != null || this.ListItem != null) && this.List.BaseTemplate == SPListTemplateType.Events)
			{
				object obj = this.ListItem["fRecurrence"];
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = Convert.ToString(obj, invariantCulture);
				bool flag = false;
				bool flag2 = bool.TryParse(text, out flag);
				if (flag2)
				{
					return flag;
				}
			}
			return false;
		}

		// Token: 0x060175E4 RID: 95716 RVA: 0x008EBE20 File Offset: 0x008EA020
		protected virtual bool IsFolderItem()
		{
			bool flag = false;
			if (this.ListItem != null)
			{
				try
				{
					flag = this.ListItem.Folder != null;
				}
				catch (NullReferenceException)
				{
				}
			}
			return flag;
		}

		// Token: 0x060175E5 RID: 95717 RVA: 0x008EBE60 File Offset: 0x008EA060
		protected virtual bool IsFileItem()
		{
			return this.ListItem != null && this.ListItem.File != null;
		}

		// Token: 0x17006FC0 RID: 28608
		// (get) Token: 0x060175E6 RID: 95718 RVA: 0x008EBE7D File Offset: 0x008EA07D
		internal SPMobileStripLink FileItemNavigation
		{
			get
			{
				if (this.m_fileItemNavigation == null && this.IsFileItem())
				{
					this.m_fileItemNavigation = new SPMobileFileItemNavigation(this.ListItem.File);
				}
				return this.m_fileItemNavigation;
			}
		}

		// Token: 0x17006FC1 RID: 28609
		// (get) Token: 0x060175E7 RID: 95719 RVA: 0x008EBEAC File Offset: 0x008EA0AC
		internal SPMobileStripLink FolderItemNavigation
		{
			get
			{
				if (!this.IsFolderItem())
				{
					return null;
				}
				string name = this.ListItem.Folder.Name;
				SPFolder spfolder = this.MobileContext.CurrentFolder ?? this.List.RootFolder;
				if (this.List == null)
				{
					throw new ArgumentException("list");
				}
				if (this.View == null)
				{
					throw new ArgumentException("view");
				}
				SPMobileStripLink spmobileStripLink = null;
				SPFolder subFolder = SPMobileUtility.GetSubFolder(name, spfolder);
				if (subFolder != null)
				{
					spmobileStripLink = new SPMobileStripLink();
					if (subFolder.ProgID == "OneNote.Notebook")
					{
						spmobileStripLink.NavigateUrl = "onenote:" + this.Web.Url + "/" + subFolder.Url;
						spmobileStripLink.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/mb_onenote.png";
					}
					else
					{
						spmobileStripLink.NavigateUrl = SPMobileUtility.GetViewUrl(this.List, this.View, subFolder);
						spmobileStripLink.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/mb_folder.png";
					}
					spmobileStripLink.Text = name;
					spmobileStripLink.ID = "Field_Name_" + this.UniqueID.ToString(CultureInfo.InvariantCulture);
				}
				if (spmobileStripLink == null)
				{
					ULS.SendTraceTag(603994U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPMobileComputedField.FolderNavigation: {0} is null.", new object[] { spmobileStripLink });
				}
				return spmobileStripLink;
			}
		}

		// Token: 0x17006FC2 RID: 28610
		// (get) Token: 0x060175E8 RID: 95720 RVA: 0x008EC001 File Offset: 0x008EA201
		// (set) Token: 0x060175E9 RID: 95721 RVA: 0x008EC009 File Offset: 0x008EA209
		public string FieldName { get; set; }

		// Token: 0x17006FC3 RID: 28611
		// (get) Token: 0x060175EA RID: 95722 RVA: 0x008EC014 File Offset: 0x008EA214
		// (set) Token: 0x060175EB RID: 95723 RVA: 0x008EC0AE File Offset: 0x008EA2AE
		public virtual SPField Field
		{
			get
			{
				SPMobileComponent parentMobileComponent = this.ParentMobileComponent;
				if (this.m_Field == null && parentMobileComponent != null)
				{
					this.m_Field = parentMobileComponent.Field;
				}
				if (this.m_Field == null && !string.IsNullOrEmpty(this.FieldName) && this.List != null)
				{
					this.m_Field = this.List.Fields.GetFieldByInternalName(this.FieldName, false);
					if (this.m_Field == null)
					{
						ULS.SendTraceTag(603995U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Field: Column '{0}' does not exist.", new object[] { this.FieldName });
					}
				}
				return this.m_Field;
			}
			set
			{
				this.m_Field = value;
			}
		}

		// Token: 0x17006FC4 RID: 28612
		// (get) Token: 0x060175EC RID: 95724 RVA: 0x008EC0B7 File Offset: 0x008EA2B7
		public virtual ArrayList FieldControlCollection
		{
			get
			{
				return this.SharePointContext.FormContext.FieldControlCollection;
			}
		}

		// Token: 0x17006FC5 RID: 28613
		// (get) Token: 0x060175ED RID: 95725 RVA: 0x008EC0C9 File Offset: 0x008EA2C9
		public virtual PAGETYPE PageType
		{
			get
			{
				return this.MobileContext.PageType;
			}
		}

		// Token: 0x17006FC6 RID: 28614
		// (get) Token: 0x060175EE RID: 95726 RVA: 0x008EC0D6 File Offset: 0x008EA2D6
		public virtual SPControlMode ControlMode
		{
			get
			{
				return this.MobileContext.ControlMode;
			}
		}

		// Token: 0x17006FC7 RID: 28615
		// (get) Token: 0x060175EF RID: 95727 RVA: 0x008EC0E3 File Offset: 0x008EA2E3
		public virtual bool IsForm
		{
			get
			{
				return this.MobileContext.IsForm;
			}
		}

		// Token: 0x17006FC8 RID: 28616
		// (get) Token: 0x060175F0 RID: 95728 RVA: 0x008EC0F0 File Offset: 0x008EA2F0
		public virtual bool IsView
		{
			get
			{
				return this.MobileContext.IsView;
			}
		}

		// Token: 0x17006FC9 RID: 28617
		// (get) Token: 0x060175F1 RID: 95729 RVA: 0x008EC100 File Offset: 0x008EA300
		public bool RecycleBinEnabled
		{
			get
			{
				if (this.SharePointContext != null && this.SharePointContext.Site != null)
				{
					SPWebApplication webApplication = this.SharePointContext.Site.WebApplication;
					if (webApplication != null)
					{
						return webApplication.RecycleBinEnabled;
					}
				}
				return false;
			}
		}

		// Token: 0x060175F2 RID: 95730 RVA: 0x008EC146 File Offset: 0x008EA346
		protected virtual bool AllowNew(SPList list)
		{
			return list != null && list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
		}

		// Token: 0x060175F3 RID: 95731 RVA: 0x008EC158 File Offset: 0x008EA358
		protected virtual bool AllowEdit(SPListItem item)
		{
			if (item != null)
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EditListItems;
				return item.DoesUserHavePermissionsForUI(spbasePermissions);
			}
			return false;
		}

		// Token: 0x060175F4 RID: 95732 RVA: 0x008EC174 File Offset: 0x008EA374
		protected virtual bool AllowDelete(SPListItem item)
		{
			return item != null && item.DoesUserHavePermissionsForUI(SPBasePermissions.DeleteListItems);
		}

		// Token: 0x060175F5 RID: 95733 RVA: 0x008EC183 File Offset: 0x008EA383
		protected virtual bool AllowView(SPListItem item)
		{
			return item != null && item.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
		}

		// Token: 0x060175F6 RID: 95734 RVA: 0x008EC192 File Offset: 0x008EA392
		protected virtual bool AllowApprove(SPList item)
		{
			return item != null && item.EnableModeration && item.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems);
		}

		// Token: 0x17006FCA RID: 28618
		// (get) Token: 0x060175F7 RID: 95735 RVA: 0x008EC1AC File Offset: 0x008EA3AC
		public virtual string DefaultTemplateName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006FCB RID: 28619
		// (get) Token: 0x060175F8 RID: 95736 RVA: 0x008EC1AF File Offset: 0x008EA3AF
		// (set) Token: 0x060175F9 RID: 95737 RVA: 0x008EC1D0 File Offset: 0x008EA3D0
		public virtual string TemplateName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_TemplateName))
				{
					this.m_TemplateName = this.DefaultTemplateName;
				}
				return this.m_TemplateName;
			}
			set
			{
				this.Template = null;
				this.m_TemplateName = value;
			}
		}

		// Token: 0x17006FCC RID: 28620
		// (get) Token: 0x060175FA RID: 95738 RVA: 0x008EC1E0 File Offset: 0x008EA3E0
		// (set) Token: 0x060175FB RID: 95739 RVA: 0x008EC20E File Offset: 0x008EA40E
		public virtual ITemplate Template
		{
			get
			{
				if (this.m_Template == null && !string.IsNullOrEmpty(this.TemplateName))
				{
					this.m_Template = SPControlTemplateManager.GetTemplateByName(this.TemplateName);
				}
				return this.m_Template;
			}
			set
			{
				this.m_Template = value;
			}
		}

		// Token: 0x17006FCD RID: 28621
		// (get) Token: 0x060175FC RID: 95740 RVA: 0x008EC217 File Offset: 0x008EA417
		internal virtual SPMobileTemplateContainer Container
		{
			get
			{
				if (this.m_Container == null)
				{
					this.m_Container = new SPMobileTemplateContainer();
				}
				return this.m_Container;
			}
		}

		// Token: 0x060175FD RID: 95741 RVA: 0x008EC232 File Offset: 0x008EA432
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Template == null)
			{
				return;
			}
			this.Controls.Clear();
			this.Template.InstantiateIn(this.Container);
			this.Controls.Add(this.Container);
		}

		// Token: 0x060175FE RID: 95742 RVA: 0x008EC26C File Offset: 0x008EA46C
		protected virtual SPMobileComponent GetParentMobileComponent(Control control)
		{
			Control control2 = control.Parent;
			while (control2 != null && !(control2 is Form))
			{
				SPMobileComponent spmobileComponent = control2 as SPMobileComponent;
				if (spmobileComponent != null)
				{
					return spmobileComponent;
				}
				control2 = control2.Parent;
			}
			return null;
		}

		// Token: 0x17006FCE RID: 28622
		// (get) Token: 0x060175FF RID: 95743 RVA: 0x008EC2A1 File Offset: 0x008EA4A1
		protected virtual string TextLengthLimitKey
		{
			get
			{
				return "mobile_basetextlengthlimit";
			}
		}

		// Token: 0x17006FCF RID: 28623
		// (get) Token: 0x06017600 RID: 95744 RVA: 0x008EC2A8 File Offset: 0x008EA4A8
		public virtual int TextLengthLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.TextLengthLimitKey);
			}
		}

		// Token: 0x17006FD0 RID: 28624
		// (get) Token: 0x06017601 RID: 95745 RVA: 0x008EC2BB File Offset: 0x008EA4BB
		protected virtual string SubControlNumberLimitKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17006FD1 RID: 28625
		// (get) Token: 0x06017602 RID: 95746 RVA: 0x008EC2BE File Offset: 0x008EA4BE
		public virtual int SubControlNumberLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.SubControlNumberLimitKey);
			}
		}

		// Token: 0x17006FD2 RID: 28626
		// (get) Token: 0x06017603 RID: 95747 RVA: 0x008EC2D1 File Offset: 0x008EA4D1
		// (set) Token: 0x06017604 RID: 95748 RVA: 0x008EC2D9 File Offset: 0x008EA4D9
		public virtual bool EllipsisEnabled
		{
			get
			{
				return this.m_EllipsisEnabled;
			}
			set
			{
				this.m_EllipsisEnabled = value;
			}
		}

		// Token: 0x17006FD3 RID: 28627
		// (get) Token: 0x06017605 RID: 95749 RVA: 0x008EC2E2 File Offset: 0x008EA4E2
		protected virtual bool NeedEllipsisRendering
		{
			get
			{
				return this.EllipsisEnabled && this.IsEllipsisRenderingText && this.IsEllipsisRenderingPageType;
			}
		}

		// Token: 0x17006FD4 RID: 28628
		// (get) Token: 0x06017606 RID: 95750 RVA: 0x008EC2FC File Offset: 0x008EA4FC
		protected virtual bool IsEllipsisRenderingText
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006FD5 RID: 28629
		// (get) Token: 0x06017607 RID: 95751 RVA: 0x008EC300 File Offset: 0x008EA500
		protected virtual bool IsEllipsisRenderingPageType
		{
			get
			{
				string mobileConfigValue = SPMobileUtility.GetMobileConfigValue(this.Web, "mobile_enablelimitationondispform");
				if (string.IsNullOrEmpty(mobileConfigValue))
				{
					return false;
				}
				bool flag = mobileConfigValue.ToUpperInvariant() == "TRUE";
				return (this.PageType == PAGETYPE.PAGE_DISPLAYFORM && flag) || this.PageType != PAGETYPE.PAGE_DISPLAYFORM;
			}
		}

		// Token: 0x06017608 RID: 95752 RVA: 0x008EC356 File Offset: 0x008EA556
		protected virtual string GetEllipsisString(string source)
		{
			return SPMobileUtility.GetEllipsisString(source, this.TextLengthLimit);
		}

		// Token: 0x17006FD6 RID: 28630
		// (get) Token: 0x06017609 RID: 95753 RVA: 0x008EC364 File Offset: 0x008EA564
		// (set) Token: 0x0601760A RID: 95754 RVA: 0x008EC36C File Offset: 0x008EA56C
		public virtual bool Linkable
		{
			get
			{
				return this.m_Linkable;
			}
			set
			{
				this.m_Linkable = value;
			}
		}

		// Token: 0x0400F17C RID: 61820
		private bool m_breakAfter = true;

		// Token: 0x0400F17D RID: 61821
		private SPMobileComponent m_parentMobileComponent;

		// Token: 0x0400F17E RID: 61822
		private SPContext m_SPContext;

		// Token: 0x0400F17F RID: 61823
		private Guid m_ListId = Guid.Empty;

		// Token: 0x0400F180 RID: 61824
		private SPList m_List;

		// Token: 0x0400F181 RID: 61825
		private string m_alternateText;

		// Token: 0x0400F182 RID: 61826
		private string m_alternateUrl;

		// Token: 0x0400F183 RID: 61827
		private Guid m_ViewId = Guid.Empty;

		// Token: 0x0400F184 RID: 61828
		private SPView m_View;

		// Token: 0x0400F185 RID: 61829
		private string m_MobileDefaultViewUrl;

		// Token: 0x0400F186 RID: 61830
		private int m_ItemId;

		// Token: 0x0400F187 RID: 61831
		private SPItem m_Item;

		// Token: 0x0400F188 RID: 61832
		private SPMobileFileItemNavigation m_fileItemNavigation;

		// Token: 0x0400F189 RID: 61833
		private SPField m_Field;

		// Token: 0x0400F18A RID: 61834
		private string m_TemplateName;

		// Token: 0x0400F18B RID: 61835
		private ITemplate m_Template;

		// Token: 0x0400F18C RID: 61836
		private SPMobileTemplateContainer m_Container;

		// Token: 0x0400F18D RID: 61837
		private bool m_EllipsisEnabled = true;

		// Token: 0x0400F18E RID: 61838
		private bool m_Linkable;
	}
}
