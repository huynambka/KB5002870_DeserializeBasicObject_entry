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

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileComponent : WebControl
{
	private bool m_breakAfter = true;

	private SPMobileComponent m_parentMobileComponent;

	private SPContext m_SPContext;

	private Guid m_ListId = Guid.Empty;

	private SPList m_List;

	private string m_alternateText;

	private string m_alternateUrl;

	private Guid m_ViewId = Guid.Empty;

	private SPView m_View;

	private string m_MobileDefaultViewUrl;

	private int m_ItemId;

	private SPItem m_Item;

	private SPMobileFileItemNavigation m_fileItemNavigation;

	private SPField m_Field;

	private string m_TemplateName;

	private ITemplate m_Template;

	private SPMobileTemplateContainer m_Container;

	private bool m_EllipsisEnabled = true;

	private bool m_Linkable;

	public virtual bool BreakAfter
	{
		get
		{
			return m_breakAfter;
		}
		set
		{
			m_breakAfter = value;
		}
	}

	internal SPMobileComponent ParentMobileComponent
	{
		get
		{
			if (m_parentMobileComponent == null)
			{
				m_parentMobileComponent = GetParentMobileComponent(this);
			}
			return m_parentMobileComponent;
		}
	}

	protected virtual SPContext SharePointContext
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_SPContext == null && parentMobileComponent != null)
			{
				m_SPContext = parentMobileComponent.SharePointContext;
			}
			if (m_SPContext == null)
			{
				m_SPContext = SPContext.GetContext(Context);
				m_SPContext.FormContext.FormMode = ControlMode;
			}
			return m_SPContext;
		}
	}

	protected virtual SPRegionalSettings RegionalSettings
	{
		get
		{
			if (SharePointContext != null)
			{
				return SharePointContext.RegionalSettings;
			}
			return null;
		}
	}

	protected virtual SPMobileContext MobileContext => SharePointContext.MobileContext;

	public virtual SPWeb Web
	{
		get
		{
			SPWeb web = SharePointContext.Web;
			if (web == null)
			{
				ULS.SendTraceTag(603993u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Web: {0} is null.", web);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException"));
			}
			return web;
		}
	}

	public virtual Guid ListId
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_ListId == Guid.Empty && parentMobileComponent != null)
			{
				m_ListId = parentMobileComponent.ListId;
			}
			if (m_ListId == Guid.Empty && MobileContext != null)
			{
				m_ListId = SharePointContext.ListId;
			}
			return m_ListId;
		}
		set
		{
			m_ListId = value;
		}
	}

	public virtual SPList List
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_List == null && parentMobileComponent != null)
			{
				m_List = parentMobileComponent.List;
			}
			if (m_List == null && SharePointContext != null)
			{
				m_List = SharePointContext.List;
			}
			return m_List;
		}
		set
		{
			m_List = value;
			if (m_List != null)
			{
				ListId = m_List.ID;
			}
		}
	}

	internal string AlternateText
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_alternateText == null && parentMobileComponent != null)
			{
				m_alternateText = parentMobileComponent.AlternateText;
			}
			return m_alternateText;
		}
		set
		{
			m_alternateText = value;
		}
	}

	internal string AlternateUrl
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_alternateUrl == null && parentMobileComponent != null)
			{
				m_alternateUrl = parentMobileComponent.AlternateUrl;
			}
			return m_alternateUrl;
		}
		set
		{
			m_alternateUrl = value;
		}
	}

	public virtual Guid ViewId
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_ViewId == Guid.Empty && parentMobileComponent != null)
			{
				m_ViewId = parentMobileComponent.ViewId;
			}
			if (m_ViewId == Guid.Empty && MobileContext != null)
			{
				m_ViewId = MobileContext.ViewId;
			}
			return m_ViewId;
		}
		set
		{
			m_ViewId = value;
		}
	}

	public virtual SPView View
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_View == null && parentMobileComponent != null)
			{
				m_View = parentMobileComponent.View;
			}
			if (m_View == null && MobileContext != null)
			{
				m_View = MobileContext.View;
			}
			return m_View;
		}
		set
		{
			m_View = value;
			if (m_View != null)
			{
				ViewId = m_View.ID;
			}
		}
	}

	public string MobileDefaultViewUrl
	{
		get
		{
			if (AlternateUrl != null)
			{
				return AlternateUrl;
			}
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_MobileDefaultViewUrl == null && parentMobileComponent != null)
			{
				m_MobileDefaultViewUrl = parentMobileComponent.MobileDefaultViewUrl;
			}
			if (m_MobileDefaultViewUrl == null)
			{
				m_MobileDefaultViewUrl = List.MobileDefaultViewUrl;
			}
			return m_MobileDefaultViewUrl;
		}
		set
		{
			m_MobileDefaultViewUrl = value;
		}
	}

	public virtual int ItemId
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_ItemId == 0 && parentMobileComponent != null)
			{
				m_ItemId = parentMobileComponent.ItemId;
			}
			if (m_ItemId == 0 && MobileContext != null)
			{
				m_ItemId = SharePointContext.ItemId;
			}
			return m_ItemId;
		}
		set
		{
			m_ItemId = value;
		}
	}

	public virtual SPItem Item
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_Item == null && parentMobileComponent != null)
			{
				m_Item = parentMobileComponent.Item;
			}
			if (m_Item == null && MobileContext != null)
			{
				m_Item = SharePointContext.Item;
			}
			if (m_Item != null)
			{
				ItemId = m_Item.ID;
			}
			return m_Item;
		}
		set
		{
			m_Item = value;
			if (m_Item != null)
			{
				ItemId = m_Item.ID;
			}
		}
	}

	public virtual SPListItem ListItem
	{
		get
		{
			return Item as SPListItem;
		}
		set
		{
			Item = value;
		}
	}

	internal SPMobileStripLink FileItemNavigation
	{
		get
		{
			if (m_fileItemNavigation == null && IsFileItem())
			{
				m_fileItemNavigation = new SPMobileFileItemNavigation(ListItem.File);
			}
			return m_fileItemNavigation;
		}
	}

	internal SPMobileStripLink FolderItemNavigation
	{
		get
		{
			if (!IsFolderItem())
			{
				return null;
			}
			string name = ListItem.Folder.Name;
			SPFolder currentFolder = MobileContext.CurrentFolder ?? List.RootFolder;
			if (List == null)
			{
				throw new ArgumentException("list");
			}
			if (View == null)
			{
				throw new ArgumentException("view");
			}
			SPMobileStripLink sPMobileStripLink = null;
			SPFolder subFolder = SPMobileUtility.GetSubFolder(name, currentFolder);
			if (subFolder != null)
			{
				sPMobileStripLink = new SPMobileStripLink();
				if (subFolder.ProgID == "OneNote.Notebook")
				{
					sPMobileStripLink.NavigateUrl = "onenote:" + Web.Url + "/" + subFolder.Url;
					sPMobileStripLink.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/mb_onenote.png";
				}
				else
				{
					sPMobileStripLink.NavigateUrl = SPMobileUtility.GetViewUrl(List, View, subFolder);
					sPMobileStripLink.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/mb_folder.png";
				}
				sPMobileStripLink.Text = name;
				sPMobileStripLink.ID = "Field_Name_" + UniqueID.ToString(CultureInfo.InvariantCulture);
			}
			if (sPMobileStripLink == null)
			{
				ULS.SendTraceTag(603994u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPMobileComputedField.FolderNavigation: {0} is null.", sPMobileStripLink);
			}
			return sPMobileStripLink;
		}
	}

	public string FieldName { get; set; }

	public virtual SPField Field
	{
		get
		{
			SPMobileComponent parentMobileComponent = ParentMobileComponent;
			if (m_Field == null && parentMobileComponent != null)
			{
				m_Field = parentMobileComponent.Field;
			}
			if (m_Field == null && !string.IsNullOrEmpty(FieldName) && List != null)
			{
				m_Field = List.Fields.GetFieldByInternalName(FieldName, bThrowException: false);
				if (m_Field == null)
				{
					ULS.SendTraceTag(603995u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Field: Column '{0}' does not exist.", FieldName);
				}
			}
			return m_Field;
		}
		set
		{
			m_Field = value;
		}
	}

	public virtual ArrayList FieldControlCollection => SharePointContext.FormContext.FieldControlCollection;

	public virtual PAGETYPE PageType => MobileContext.PageType;

	public virtual SPControlMode ControlMode => MobileContext.ControlMode;

	public virtual bool IsForm => MobileContext.IsForm;

	public virtual bool IsView => MobileContext.IsView;

	public bool RecycleBinEnabled
	{
		get
		{
			SPWebApplication sPWebApplication = null;
			if (SharePointContext != null && SharePointContext.Site != null)
			{
				sPWebApplication = SharePointContext.Site.WebApplication;
				if (sPWebApplication != null)
				{
					return sPWebApplication.RecycleBinEnabled;
				}
			}
			return false;
		}
	}

	public virtual string DefaultTemplateName => null;

	public virtual string TemplateName
	{
		get
		{
			if (string.IsNullOrEmpty(m_TemplateName))
			{
				m_TemplateName = DefaultTemplateName;
			}
			return m_TemplateName;
		}
		set
		{
			Template = null;
			m_TemplateName = value;
		}
	}

	public virtual ITemplate Template
	{
		get
		{
			if (m_Template == null && !string.IsNullOrEmpty(TemplateName))
			{
				m_Template = SPControlTemplateManager.GetTemplateByName(TemplateName);
			}
			return m_Template;
		}
		set
		{
			m_Template = value;
		}
	}

	internal virtual SPMobileTemplateContainer Container
	{
		get
		{
			if (m_Container == null)
			{
				m_Container = new SPMobileTemplateContainer();
			}
			return m_Container;
		}
	}

	protected virtual string TextLengthLimitKey => "mobile_basetextlengthlimit";

	public virtual int TextLengthLimit => SPMobileUtility.GetMobileConfigValueAsInt(Web, TextLengthLimitKey);

	protected virtual string SubControlNumberLimitKey => null;

	public virtual int SubControlNumberLimit => SPMobileUtility.GetMobileConfigValueAsInt(Web, SubControlNumberLimitKey);

	public virtual bool EllipsisEnabled
	{
		get
		{
			return m_EllipsisEnabled;
		}
		set
		{
			m_EllipsisEnabled = value;
		}
	}

	protected virtual bool NeedEllipsisRendering
	{
		get
		{
			if (EllipsisEnabled && IsEllipsisRenderingText)
			{
				return IsEllipsisRenderingPageType;
			}
			return false;
		}
	}

	protected virtual bool IsEllipsisRenderingText => false;

	protected virtual bool IsEllipsisRenderingPageType
	{
		get
		{
			string mobileConfigValue = SPMobileUtility.GetMobileConfigValue(Web, "mobile_enablelimitationondispform");
			if (string.IsNullOrEmpty(mobileConfigValue))
			{
				return false;
			}
			bool flag = mobileConfigValue.ToUpperInvariant() == "TRUE";
			return (PageType == PAGETYPE.PAGE_DISPLAYFORM && flag) || PageType != PAGETYPE.PAGE_DISPLAYFORM;
		}
	}

	public virtual bool Linkable
	{
		get
		{
			return m_Linkable;
		}
		set
		{
			m_Linkable = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		RenderContents(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}

	protected virtual bool IsRecurrenceItem()
	{
		if ((List != null || ListItem != null) && List.BaseTemplate == SPListTemplateType.Events)
		{
			object obj = ListItem["fRecurrence"];
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string value = Convert.ToString(obj, invariantCulture);
			bool result = false;
			if (bool.TryParse(value, out result))
			{
				return result;
			}
		}
		return false;
	}

	protected virtual bool IsFolderItem()
	{
		bool result = false;
		if (ListItem != null)
		{
			try
			{
				result = ListItem.Folder != null;
			}
			catch (NullReferenceException)
			{
			}
		}
		return result;
	}

	protected virtual bool IsFileItem()
	{
		if (ListItem != null)
		{
			return ListItem.File != null;
		}
		return false;
	}

	protected virtual bool AllowNew(SPList list)
	{
		return list?.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems) ?? false;
	}

	protected virtual bool AllowEdit(SPListItem item)
	{
		if (item != null)
		{
			SPBasePermissions permissionMask = SPBasePermissions.EditListItems;
			return item.DoesUserHavePermissionsForUI(permissionMask);
		}
		return false;
	}

	protected virtual bool AllowDelete(SPListItem item)
	{
		return item?.DoesUserHavePermissionsForUI(SPBasePermissions.DeleteListItems) ?? false;
	}

	protected virtual bool AllowView(SPListItem item)
	{
		return item?.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems) ?? false;
	}

	protected virtual bool AllowApprove(SPList item)
	{
		if (item != null)
		{
			if (item.EnableModeration)
			{
				return item.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems);
			}
			return false;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Template != null)
		{
			Controls.Clear();
			Template.InstantiateIn(Container);
			Controls.Add(Container);
		}
	}

	protected virtual SPMobileComponent GetParentMobileComponent(Control control)
	{
		Control parent = control.Parent;
		while (parent != null && !(parent is Form))
		{
			if (parent is SPMobileComponent result)
			{
				return result;
			}
			parent = parent.Parent;
		}
		return null;
	}

	protected virtual string GetEllipsisString(string source)
	{
		return SPMobileUtility.GetEllipsisString(source, TextLengthLimit);
	}
}
