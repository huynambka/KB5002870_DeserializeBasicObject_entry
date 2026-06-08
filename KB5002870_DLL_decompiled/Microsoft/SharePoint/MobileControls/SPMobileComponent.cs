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

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileComponent : MobileControl
{
	private SPMobileComponent m_parentMobileComponent;

	private SPContext m_SPContext;

	private Guid m_ListId = Guid.Empty;

	private SPList m_List;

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

	private bool m_WeightLess;

	private bool m_EllipsisEnabled = true;

	private bool m_Linkable;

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
				ULS.SendTraceTag(963016549u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Web: {0} is null.", web);
				throw new SPException(SPResource.GetString("NoWebException"));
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

	internal Link FileItemNavigation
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

	internal Link FolderItemNavigation
	{
		get
		{
			if (!IsFolderItem())
			{
				return null;
			}
			string name = ListItem.Folder.Name;
			SPFolder currentFolder = MobileContext.CurrentFolder ?? List.RootFolder;
			Link link = SPMobileUtility.CreateFolderNavigation(name, List, View, currentFolder);
			if (link == null)
			{
				ULS.SendTraceTag(942893682u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPMobileComputedField.FolderNavigation: {0} is null.", link);
			}
			return link;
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
					ULS.SendTraceTag(1668036971u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileComponent.Field: Column '{0}' does not exist.", FieldName);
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

	public override int VisibleWeight
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (Weightless)
			{
				return 0;
			}
			return base.VisibleWeight;
		}
	}

	public virtual bool Weightless
	{
		get
		{
			return m_WeightLess;
		}
		set
		{
			m_WeightLess = value;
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
