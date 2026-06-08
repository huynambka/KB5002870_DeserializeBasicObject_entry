using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025E4 RID: 9700
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileComponent : MobileControl
	{
		// Token: 0x060179EC RID: 96748 RVA: 0x008FBCC4 File Offset: 0x008F9EC4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
		}

		// Token: 0x1700717D RID: 29053
		// (get) Token: 0x060179ED RID: 96749 RVA: 0x008FBCD3 File Offset: 0x008F9ED3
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

		// Token: 0x1700717E RID: 29054
		// (get) Token: 0x060179EE RID: 96750 RVA: 0x008FBCF0 File Offset: 0x008F9EF0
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

		// Token: 0x1700717F RID: 29055
		// (get) Token: 0x060179EF RID: 96751 RVA: 0x008FBD50 File Offset: 0x008F9F50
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

		// Token: 0x17007180 RID: 29056
		// (get) Token: 0x060179F0 RID: 96752 RVA: 0x008FBD67 File Offset: 0x008F9F67
		protected virtual SPMobileContext MobileContext
		{
			get
			{
				return this.SharePointContext.MobileContext;
			}
		}

		// Token: 0x17007181 RID: 29057
		// (get) Token: 0x060179F1 RID: 96753 RVA: 0x008FBD74 File Offset: 0x008F9F74
		public virtual SPWeb Web
		{
			get
			{
				SPWeb web = this.SharePointContext.Web;
				if (web == null)
				{
					ULS.SendTraceTag(963016549U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Web: {0} is null.", new object[] { web });
					throw new SPException(SPResource.GetString("NoWebException", new object[0]));
				}
				return web;
			}
		}

		// Token: 0x17007182 RID: 29058
		// (get) Token: 0x060179F2 RID: 96754 RVA: 0x008FBDCC File Offset: 0x008F9FCC
		// (set) Token: 0x060179F3 RID: 96755 RVA: 0x008FBE32 File Offset: 0x008FA032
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

		// Token: 0x17007183 RID: 29059
		// (get) Token: 0x060179F4 RID: 96756 RVA: 0x008FBE3C File Offset: 0x008FA03C
		// (set) Token: 0x060179F5 RID: 96757 RVA: 0x008FBE8E File Offset: 0x008FA08E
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

		// Token: 0x17007184 RID: 29060
		// (get) Token: 0x060179F6 RID: 96758 RVA: 0x008FBEB0 File Offset: 0x008FA0B0
		// (set) Token: 0x060179F7 RID: 96759 RVA: 0x008FBF16 File Offset: 0x008FA116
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

		// Token: 0x17007185 RID: 29061
		// (get) Token: 0x060179F8 RID: 96760 RVA: 0x008FBF20 File Offset: 0x008FA120
		// (set) Token: 0x060179F9 RID: 96761 RVA: 0x008FBF72 File Offset: 0x008FA172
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

		// Token: 0x17007186 RID: 29062
		// (get) Token: 0x060179FA RID: 96762 RVA: 0x008FBF94 File Offset: 0x008FA194
		// (set) Token: 0x060179FB RID: 96763 RVA: 0x008FBFDE File Offset: 0x008FA1DE
		public string MobileDefaultViewUrl
		{
			get
			{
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

		// Token: 0x17007187 RID: 29063
		// (get) Token: 0x060179FC RID: 96764 RVA: 0x008FBFE8 File Offset: 0x008FA1E8
		// (set) Token: 0x060179FD RID: 96765 RVA: 0x008FC03A File Offset: 0x008FA23A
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

		// Token: 0x17007188 RID: 29064
		// (get) Token: 0x060179FE RID: 96766 RVA: 0x008FC044 File Offset: 0x008FA244
		// (set) Token: 0x060179FF RID: 96767 RVA: 0x008FC0AF File Offset: 0x008FA2AF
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

		// Token: 0x17007189 RID: 29065
		// (get) Token: 0x06017A00 RID: 96768 RVA: 0x008FC0D1 File Offset: 0x008FA2D1
		// (set) Token: 0x06017A01 RID: 96769 RVA: 0x008FC0DE File Offset: 0x008FA2DE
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

		// Token: 0x06017A02 RID: 96770 RVA: 0x008FC0E8 File Offset: 0x008FA2E8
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

		// Token: 0x06017A03 RID: 96771 RVA: 0x008FC148 File Offset: 0x008FA348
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

		// Token: 0x06017A04 RID: 96772 RVA: 0x008FC188 File Offset: 0x008FA388
		protected virtual bool IsFileItem()
		{
			return this.ListItem != null && this.ListItem.File != null;
		}

		// Token: 0x1700718A RID: 29066
		// (get) Token: 0x06017A05 RID: 96773 RVA: 0x008FC1A5 File Offset: 0x008FA3A5
		internal Link FileItemNavigation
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

		// Token: 0x1700718B RID: 29067
		// (get) Token: 0x06017A06 RID: 96774 RVA: 0x008FC1D4 File Offset: 0x008FA3D4
		internal Link FolderItemNavigation
		{
			get
			{
				if (!this.IsFolderItem())
				{
					return null;
				}
				string name = this.ListItem.Folder.Name;
				SPFolder spfolder = this.MobileContext.CurrentFolder ?? this.List.RootFolder;
				Link link = SPMobileUtility.CreateFolderNavigation(name, this.List, this.View, spfolder);
				if (link == null)
				{
					ULS.SendTraceTag(942893682U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPMobileComputedField.FolderNavigation: {0} is null.", new object[] { link });
				}
				return link;
			}
		}

		// Token: 0x1700718C RID: 29068
		// (get) Token: 0x06017A07 RID: 96775 RVA: 0x008FC251 File Offset: 0x008FA451
		// (set) Token: 0x06017A08 RID: 96776 RVA: 0x008FC259 File Offset: 0x008FA459
		public string FieldName { get; set; }

		// Token: 0x1700718D RID: 29069
		// (get) Token: 0x06017A09 RID: 96777 RVA: 0x008FC264 File Offset: 0x008FA464
		// (set) Token: 0x06017A0A RID: 96778 RVA: 0x008FC2FE File Offset: 0x008FA4FE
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
						ULS.SendTraceTag(1668036971U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Field: Column '{0}' does not exist.", new object[] { this.FieldName });
					}
				}
				return this.m_Field;
			}
			set
			{
				this.m_Field = value;
			}
		}

		// Token: 0x1700718E RID: 29070
		// (get) Token: 0x06017A0B RID: 96779 RVA: 0x008FC307 File Offset: 0x008FA507
		public virtual ArrayList FieldControlCollection
		{
			get
			{
				return this.SharePointContext.FormContext.FieldControlCollection;
			}
		}

		// Token: 0x1700718F RID: 29071
		// (get) Token: 0x06017A0C RID: 96780 RVA: 0x008FC319 File Offset: 0x008FA519
		public virtual PAGETYPE PageType
		{
			get
			{
				return this.MobileContext.PageType;
			}
		}

		// Token: 0x17007190 RID: 29072
		// (get) Token: 0x06017A0D RID: 96781 RVA: 0x008FC326 File Offset: 0x008FA526
		public virtual SPControlMode ControlMode
		{
			get
			{
				return this.MobileContext.ControlMode;
			}
		}

		// Token: 0x17007191 RID: 29073
		// (get) Token: 0x06017A0E RID: 96782 RVA: 0x008FC333 File Offset: 0x008FA533
		public virtual bool IsForm
		{
			get
			{
				return this.MobileContext.IsForm;
			}
		}

		// Token: 0x17007192 RID: 29074
		// (get) Token: 0x06017A0F RID: 96783 RVA: 0x008FC340 File Offset: 0x008FA540
		public virtual bool IsView
		{
			get
			{
				return this.MobileContext.IsView;
			}
		}

		// Token: 0x17007193 RID: 29075
		// (get) Token: 0x06017A10 RID: 96784 RVA: 0x008FC350 File Offset: 0x008FA550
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

		// Token: 0x06017A11 RID: 96785 RVA: 0x008FC396 File Offset: 0x008FA596
		protected virtual bool AllowNew(SPList list)
		{
			return list != null && list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
		}

		// Token: 0x06017A12 RID: 96786 RVA: 0x008FC3A8 File Offset: 0x008FA5A8
		protected virtual bool AllowEdit(SPListItem item)
		{
			if (item != null)
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EditListItems;
				return item.DoesUserHavePermissionsForUI(spbasePermissions);
			}
			return false;
		}

		// Token: 0x06017A13 RID: 96787 RVA: 0x008FC3C4 File Offset: 0x008FA5C4
		protected virtual bool AllowDelete(SPListItem item)
		{
			return item != null && item.DoesUserHavePermissionsForUI(SPBasePermissions.DeleteListItems);
		}

		// Token: 0x06017A14 RID: 96788 RVA: 0x008FC3D3 File Offset: 0x008FA5D3
		protected virtual bool AllowView(SPListItem item)
		{
			return item != null && item.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
		}

		// Token: 0x06017A15 RID: 96789 RVA: 0x008FC3E2 File Offset: 0x008FA5E2
		protected virtual bool AllowApprove(SPList item)
		{
			return item != null && item.EnableModeration && item.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems);
		}

		// Token: 0x17007194 RID: 29076
		// (get) Token: 0x06017A16 RID: 96790 RVA: 0x008FC3FC File Offset: 0x008FA5FC
		public virtual string DefaultTemplateName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17007195 RID: 29077
		// (get) Token: 0x06017A17 RID: 96791 RVA: 0x008FC3FF File Offset: 0x008FA5FF
		// (set) Token: 0x06017A18 RID: 96792 RVA: 0x008FC420 File Offset: 0x008FA620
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

		// Token: 0x17007196 RID: 29078
		// (get) Token: 0x06017A19 RID: 96793 RVA: 0x008FC430 File Offset: 0x008FA630
		// (set) Token: 0x06017A1A RID: 96794 RVA: 0x008FC45E File Offset: 0x008FA65E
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

		// Token: 0x17007197 RID: 29079
		// (get) Token: 0x06017A1B RID: 96795 RVA: 0x008FC467 File Offset: 0x008FA667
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

		// Token: 0x06017A1C RID: 96796 RVA: 0x008FC482 File Offset: 0x008FA682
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

		// Token: 0x06017A1D RID: 96797 RVA: 0x008FC4BC File Offset: 0x008FA6BC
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

		// Token: 0x17007198 RID: 29080
		// (get) Token: 0x06017A1E RID: 96798 RVA: 0x008FC4F1 File Offset: 0x008FA6F1
		public override int VisibleWeight
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.Weightless)
				{
					return 0;
				}
				return base.VisibleWeight;
			}
		}

		// Token: 0x17007199 RID: 29081
		// (get) Token: 0x06017A1F RID: 96799 RVA: 0x008FC503 File Offset: 0x008FA703
		// (set) Token: 0x06017A20 RID: 96800 RVA: 0x008FC50B File Offset: 0x008FA70B
		public virtual bool Weightless
		{
			get
			{
				return this.m_WeightLess;
			}
			set
			{
				this.m_WeightLess = value;
			}
		}

		// Token: 0x1700719A RID: 29082
		// (get) Token: 0x06017A21 RID: 96801 RVA: 0x008FC514 File Offset: 0x008FA714
		protected virtual string TextLengthLimitKey
		{
			get
			{
				return "mobile_basetextlengthlimit";
			}
		}

		// Token: 0x1700719B RID: 29083
		// (get) Token: 0x06017A22 RID: 96802 RVA: 0x008FC51B File Offset: 0x008FA71B
		public virtual int TextLengthLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.TextLengthLimitKey);
			}
		}

		// Token: 0x1700719C RID: 29084
		// (get) Token: 0x06017A23 RID: 96803 RVA: 0x008FC52E File Offset: 0x008FA72E
		protected virtual string SubControlNumberLimitKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700719D RID: 29085
		// (get) Token: 0x06017A24 RID: 96804 RVA: 0x008FC531 File Offset: 0x008FA731
		public virtual int SubControlNumberLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.SubControlNumberLimitKey);
			}
		}

		// Token: 0x1700719E RID: 29086
		// (get) Token: 0x06017A25 RID: 96805 RVA: 0x008FC544 File Offset: 0x008FA744
		// (set) Token: 0x06017A26 RID: 96806 RVA: 0x008FC54C File Offset: 0x008FA74C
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

		// Token: 0x1700719F RID: 29087
		// (get) Token: 0x06017A27 RID: 96807 RVA: 0x008FC555 File Offset: 0x008FA755
		protected virtual bool NeedEllipsisRendering
		{
			get
			{
				return this.EllipsisEnabled && this.IsEllipsisRenderingText && this.IsEllipsisRenderingPageType;
			}
		}

		// Token: 0x170071A0 RID: 29088
		// (get) Token: 0x06017A28 RID: 96808 RVA: 0x008FC56F File Offset: 0x008FA76F
		protected virtual bool IsEllipsisRenderingText
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170071A1 RID: 29089
		// (get) Token: 0x06017A29 RID: 96809 RVA: 0x008FC574 File Offset: 0x008FA774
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

		// Token: 0x06017A2A RID: 96810 RVA: 0x008FC5CA File Offset: 0x008FA7CA
		protected virtual string GetEllipsisString(string source)
		{
			return SPMobileUtility.GetEllipsisString(source, this.TextLengthLimit);
		}

		// Token: 0x170071A2 RID: 29090
		// (get) Token: 0x06017A2B RID: 96811 RVA: 0x008FC5D8 File Offset: 0x008FA7D8
		// (set) Token: 0x06017A2C RID: 96812 RVA: 0x008FC5E0 File Offset: 0x008FA7E0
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

		// Token: 0x0400F272 RID: 62066
		private SPMobileComponent m_parentMobileComponent;

		// Token: 0x0400F273 RID: 62067
		private SPContext m_SPContext;

		// Token: 0x0400F274 RID: 62068
		private Guid m_ListId = Guid.Empty;

		// Token: 0x0400F275 RID: 62069
		private SPList m_List;

		// Token: 0x0400F276 RID: 62070
		private Guid m_ViewId = Guid.Empty;

		// Token: 0x0400F277 RID: 62071
		private SPView m_View;

		// Token: 0x0400F278 RID: 62072
		private string m_MobileDefaultViewUrl;

		// Token: 0x0400F279 RID: 62073
		private int m_ItemId;

		// Token: 0x0400F27A RID: 62074
		private SPItem m_Item;

		// Token: 0x0400F27B RID: 62075
		private SPMobileFileItemNavigation m_fileItemNavigation;

		// Token: 0x0400F27C RID: 62076
		private SPField m_Field;

		// Token: 0x0400F27D RID: 62077
		private string m_TemplateName;

		// Token: 0x0400F27E RID: 62078
		private ITemplate m_Template;

		// Token: 0x0400F27F RID: 62079
		private SPMobileTemplateContainer m_Container;

		// Token: 0x0400F280 RID: 62080
		private bool m_WeightLess;

		// Token: 0x0400F281 RID: 62081
		private bool m_EllipsisEnabled = true;

		// Token: 0x0400F282 RID: 62082
		private bool m_Linkable;
	}
}
