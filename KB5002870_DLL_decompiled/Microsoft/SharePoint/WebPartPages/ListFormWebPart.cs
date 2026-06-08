using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ListForm")]
public sealed class ListFormWebPart : WebPart, IDesignTimeHtmlProvider, IDesignerEventAccessor, IListWebPart, IRelatedFormWebPart, IWebPartToolPaneCustomProperties
{
	private const string siteToken = "~site/";

	private const string siteCollectionToken = "~siteCollection/";

	private const string layoutsToken = "~layouts/";

	private const string siteLayoutsToken = "~siteLayouts/";

	private const string siteCollectionLayoutsToken = "~siteCollectionLayouts/";

	private const string listToken = "~list/";

	internal const string c_UsePowerAppsQueryParam = "pa";

	private bool needData = true;

	private bool fetchedDataTable;

	private DataTable dataTable;

	private SPList list;

	private SPForm form;

	private string formSchemaXML;

	private string listWeb;

	private string content;

	private SPViewFlags viewFlags;

	private bool hideWebPart;

	private string listName = "";

	private Guid listId = Guid.Empty;

	private int viewId;

	private string listTitle = "";

	private bool hideIfNoPermissions;

	private int listItemId;

	private SPContext itemContext;

	private bool disableInitialFocus;

	private string formPageUrl;

	private bool formPageUrlInitialized;

	private bool showToolbarWithRibbon;

	private string templateName;

	private ITemplate template;

	private string toolbar = "";

	private PAGETYPE pageType = PAGETYPE.PAGE_INVALID;

	private string renderedForm = "";

	private string jslink = "";

	private bool clientRender = true;

	private bool? disableClientRender;

	private CSRRenderMode renderMode;

	private ClientFormManager m_clientManager;

	private int interfacesRegistered;

	private int serverConnections;

	private ArrayList interfaces = new ArrayList();

	private ListFormRowProviderInterface rowProvider;

	private ArrayList trimmedRibbonId = new ArrayList();

	private NameValueCollection toolbarTrimmedRibbonIds;

	private static readonly Guid DipMinimizedKillSwitchId = new Guid("66a8a49f-26c1-41ea-bb9e-eb72d152f765");

	private static Regex s_LayoutsPageRegex = new Regex("_layouts/(\\d{2}/)?(.+$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static string[] CSRRenderModeStrings = new string[3] { "ListFormCSRStandard", "ListFormCSRServerRender", "ListFormCSRCustom" };

	private static List<CustomWebPartProperty> customLfwpProps = new List<CustomWebPartProperty>
	{
		new CustomWebPartProperty
		{
			PropertyName = "JSLink",
			PropertyDescription = "JSLinkDescription",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = true,
			propertyType = SPClientWebPartElement.ClientWebPartPropertyType.String,
			IsCSROnly = true
		},
		new CustomWebPartProperty
		{
			PropertyName = "CSRRenderMode",
			PropertyDescription = "CSRRenderModeDescription",
			Catetory = "Miscellaneous",
			RequiresDesignerPermission = true,
			propertyType = SPClientWebPartElement.ClientWebPartPropertyType.Enum,
			customEnum = new CustomEnumType(typeof(CSRRenderMode), CSRRenderModeStrings),
			IsCSROnly = false,
			V14Hidden = true
		}
	};

	private string activateSolutionWarning;

	private string upgradeSolutionWarning;

	private string deactivateSolutionWarning;

	private static readonly Guid DipIFrameKillSwitch = new Guid("70152879-9349-4b8d-a816-ec1560ab26da");

	private static readonly Guid JSLinkSwitchtoClassicKillSwitch = new Guid("D4450A9A-CC52-4FA2-858B-97235D0C447D");

	private bool? csrQueryStringOverride;

	private bool? csrDisableForListType;

	private bool? csrDisableForVersionForm;

	private bool? csrDisableForContentType;

	private static SPContentTypeId EventCTId = new SPContentTypeId("0x0102");

	private static string[] s_nativeJSLinks = new string[5] { "clienttemplates.js", "sp.ui.taxonomy.js", "sp.ui.rte.js(d)", "sp.taxonomy.js(d)", "scriptforwebtaggingui.js(d)" };

	internal static readonly Guid QueryStringParamForceModernKillSwitch = new Guid("740b38ee-ae31-4a0d-9acc-e3b9ca855539");

	internal static readonly Guid ForceModernWithPowerAppsAndCookie = new Guid("e85a5404-2072-4b7f-bda9-10d9b9cafed7");

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string ListName
	{
		get
		{
			return Utility.GetMemberString(listName);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				listName = string.Empty;
				listId = Guid.Empty;
				return;
			}
			Guid guid = Guid.Empty;
			if (!SPUtility.TryParseGuid(value, out guid))
			{
				throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat"));
			}
			listId = guid;
			listName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	internal NameValueCollection ToolbarTrimmedRibbonIds
	{
		get
		{
			if (toolbarTrimmedRibbonIds == null)
			{
				toolbarTrimmedRibbonIds = new NameValueCollection();
				int num = FormToolBar.ribbonIdCmds.Length;
				for (int i = 0; i < num; i++)
				{
					toolbarTrimmedRibbonIds.Add(FormToolBar.ribbonIdCmds[i][0], FormToolBar.ribbonIdCmds[i][1]);
				}
			}
			return toolbarTrimmedRibbonIds;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[ReadOnly(false)]
	[Resources("ShowToolbarWithRibbon", "", "ShowToolbarWithRibbon")]
	[WebPartStorage(Storage.Shared)]
	public bool ShowToolbarWithRibbon
	{
		get
		{
			if (ItemContext == null || ItemContext.InSavePostBack || base.Web.UIVersion <= 3)
			{
				return false;
			}
			return showToolbarWithRibbon;
		}
		set
		{
			if (base.Web.UIVersion <= 3)
			{
				showToolbarWithRibbon = false;
			}
			else
			{
				showToolbarWithRibbon = value;
			}
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	public Guid ListId
	{
		get
		{
			return listId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				listId = Guid.Empty;
				listName = string.Empty;
			}
			else
			{
				listId = value;
				listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(PAGETYPE.PAGE_INVALID)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public PAGETYPE PageType
	{
		get
		{
			return pageType;
		}
		set
		{
			pageType = value;
		}
	}

	[Browsable(false)]
	[Obsolete("Use IListWebPart.PageType instead")]
	public int FormType
	{
		get
		{
			return (int)((IListWebPart)this).PageType;
		}
		set
		{
			((IListWebPart)this).PageType = (PAGETYPE)value;
		}
	}

	[Browsable(false)]
	[Obsolete("Use IListWebPart.PageType instead")]
	[WebPartStorage(Storage.Shared)]
	public SPControlMode ControlMode
	{
		get
		{
			return PageTypeToControlMode(pageType);
		}
		set
		{
			pageType = ControlModeToPageType(value);
		}
	}

	[Browsable(false)]
	[Obsolete("Use IListWebPart.ViewFlags instead")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ViewFlag")]
	public string ViewFlag
	{
		get
		{
			return ((int)((IListWebPart)this).ViewFlags).ToString(CultureInfo.InvariantCulture);
		}
		set
		{
			((IListWebPart)this).ViewFlags = (SPViewFlags)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}

	[Browsable(false)]
	[DefaultValue(SPViewFlags.None)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public SPViewFlags ViewFlags
	{
		get
		{
			return viewFlags;
		}
		set
		{
			viewFlags = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(0)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public int ViewId
	{
		get
		{
			return viewId;
		}
		set
		{
			viewId = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string ListTitle
	{
		get
		{
			return Utility.GetMemberString(listTitle);
		}
		set
		{
			Utility.SetMemberString(ref listTitle, value);
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(Storage.Shared)]
	public bool HideIfNoPermissions
	{
		get
		{
			return hideIfNoPermissions;
		}
		set
		{
			hideIfNoPermissions = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(-1)]
	[WebPartStorage(Storage.Shared)]
	public int ListItemId
	{
		get
		{
			return listItemId;
		}
		set
		{
			listItemId = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	public SPContext ItemContext
	{
		get
		{
			if (itemContext == null && Context != null)
			{
				if (string.IsNullOrEmpty(ListName) && !string.IsNullOrEmpty(ListTitle))
				{
					SPList sPList = base.Web.Lists[ListTitle];
					if (sPList == null)
					{
						throw new SPException(SPResource.GetString("ListWithTitleDoesNotExist", ListTitle));
					}
					ListName = sPList.InternalName;
				}
				if (string.IsNullOrEmpty(ListName))
				{
					return null;
				}
				itemContext = SPContext.GetContext(Context, ListItemId, new Guid(ListName), base.Web);
				itemContext.FormContext.FormMode = PageTypeToControlMode(pageType);
				itemContext.FormContext.DisableInitialFocus = DisableInitialFocus;
				itemContext.FormContext.SetFormMode(PageTypeToControlMode(pageType), forceSettingFormMlode: true);
			}
			return itemContext;
		}
		set
		{
			itemContext = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(Storage.Shared)]
	public bool DisableInitialFocus
	{
		get
		{
			return disableInitialFocus;
		}
		set
		{
			disableInitialFocus = value;
		}
	}

	[Browsable(true)]
	[Resources("TemplateName", "Miscellaneous", "TemplateName")]
	[WebPartStorage(Storage.Shared)]
	public string TemplateName
	{
		get
		{
			if (templateName == null)
			{
				EnsureListAndForm();
				if (ItemContext != null)
				{
					SPContentType contentType = ItemContext.ContentType;
					if (contentType != null)
					{
						switch (pageType)
						{
						case PAGETYPE.PAGE_DISPLAYFORM:
							templateName = contentType.DisplayFormTemplateName;
							break;
						case PAGETYPE.PAGE_EDITFORM:
							templateName = contentType.EditFormTemplateName;
							break;
						case PAGETYPE.PAGE_NEWFORM:
							templateName = contentType.NewFormTemplateName;
							break;
						}
						if (!SPKillSwitch.IsActivated(DipMinimizedKillSwitchId, "03/24/2017", "InfoPath_DipReplacement") && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized") && templateName != null)
						{
							templateName = "DocumentLibraryFormMin";
						}
						if (templateName != null && templateName.Length > 0)
						{
							return templateName;
						}
					}
				}
				if (form != null)
				{
					templateName = form.TemplateName;
				}
				else
				{
					templateName = "ListForm";
				}
			}
			return templateName;
		}
		set
		{
			templateName = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(null)]
	[TemplateContainer(typeof(TemplateContainer))]
	[WebPartStorage(Storage.None)]
	public ITemplate Template
	{
		get
		{
			if (template == null && TemplateName != null)
			{
				template = SPControlTemplateManager.GetTemplateByName(TemplateName);
			}
			return template;
		}
		set
		{
			template = value;
		}
	}

	[Browsable(false)]
	[Resources("", "Advanced", "Content")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("Content")]
	public string Content
	{
		get
		{
			return Utility.GetMemberString(content);
		}
		set
		{
			Utility.SetMemberString(ref content, value);
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string Toolbar
	{
		get
		{
			return Utility.GetMemberString(toolbar);
		}
		set
		{
			Utility.SetMemberString(ref toolbar, value);
		}
	}

	protected override bool OverflowAuto
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	public bool SupportsRelatedWebPartConnections => true;

	private string FormPageUrl
	{
		get
		{
			string text = null;
			if (formPageUrlInitialized)
			{
				return formPageUrl;
			}
			EnsureListAndForm();
			if (ItemContext != null)
			{
				SPContentType contentType = ItemContext.ContentType;
				SPList currentList = list;
				text = ComputeServerRelativePageUrl(pageType, contentType, currentList);
			}
			if (string.IsNullOrEmpty(text))
			{
				formPageUrl = null;
			}
			else
			{
				string uriString = list.ParentWeb.Site.MakeFullUrl(text);
				string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
				string absolutePath2 = new Uri(uriString).AbsolutePath;
				absolutePath2 = s_LayoutsPageRegex.Replace(absolutePath2, SPUtility.GetLayoutsFolder(list.ParentWeb.Site) + "/$2");
				if (absolutePath.EndsWith(absolutePath2, StringComparison.OrdinalIgnoreCase))
				{
					formPageUrl = null;
				}
				else
				{
					formPageUrl = uriString;
				}
			}
			formPageUrlInitialized = true;
			return formPageUrl;
		}
	}

	private bool IsEditDatesMode => SPRequestParameterUtility.QueryStringEquals(Context.Request, "EditDates", "1", StringComparison.Ordinal);

	private bool IsMinimizedMode => SPRequestParameterUtility.QueryStringEquals(Context.Request, "Minimized", "1", StringComparison.Ordinal);

	internal new ListFormWebPart WebPartDefault => (ListFormWebPart)base.WebPartDefault;

	internal string SchemaXml
	{
		get
		{
			if (formSchemaXML == null)
			{
				EnsureListAndForm();
				return form.SchemaXml;
			}
			return formSchemaXML;
		}
		set
		{
			formSchemaXML = value;
		}
	}

	internal ClientFormManager ClientFormManager
	{
		get
		{
			if (!ClientRender)
			{
				return null;
			}
			return m_clientManager;
		}
	}

	internal bool ClientRender
	{
		get
		{
			if (!DisableClientRender)
			{
				return clientRender;
			}
			return false;
		}
		set
		{
			clientRender = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string JSLink
	{
		get
		{
			return Utility.GetMemberString(jslink);
		}
		set
		{
			Utility.SetMemberString(ref jslink, value);
		}
	}

	[Browsable(false)]
	[DefaultValue(CSRRenderMode.StandardLayout)]
	[WebPartStorage(Storage.Shared)]
	public CSRRenderMode CSRRenderMode
	{
		get
		{
			return renderMode;
		}
		set
		{
			renderMode = value;
		}
	}

	private string ActivateSolutionWarning
	{
		get
		{
			if (activateSolutionWarning == null)
			{
				activateSolutionWarning = CreateSolutionWarning("ActivateSolutionWarning");
			}
			return activateSolutionWarning;
		}
	}

	private string UpgradeSolutionWarning
	{
		get
		{
			if (upgradeSolutionWarning == null)
			{
				upgradeSolutionWarning = CreateSolutionWarning("UpgradeSolutionWarning");
			}
			return upgradeSolutionWarning;
		}
	}

	private string DeactivateSolutionWarning
	{
		get
		{
			if (deactivateSolutionWarning == null)
			{
				deactivateSolutionWarning = ComposeSolutionWarning("DeactivateSolutionWarning");
			}
			return deactivateSolutionWarning;
		}
	}

	private bool CSRQueryStringOverride
	{
		get
		{
			if (!csrQueryStringOverride.HasValue)
			{
				csrQueryStringOverride = Context == null || Context.Request == null || SPRequestParameterUtility.QueryStringEquals(Context.Request, "ClientRender", "FALSE", StringComparison.Ordinal);
			}
			return csrQueryStringOverride.Value;
		}
	}

	private bool CSRDisableForListType
	{
		get
		{
			if (!csrDisableForListType.HasValue)
			{
				SPListTemplateType sPListTemplateType = ((ItemContext != null) ? ItemContext.ListTemplate : SPListTemplateType.InvalidType);
				csrDisableForListType = sPListTemplateType == SPListTemplateType.InvalidType || sPListTemplateType == SPListTemplateType.Events || sPListTemplateType == SPListTemplateType.Survey;
			}
			return csrDisableForListType.Value;
		}
	}

	private bool CSRDisableForVersionForm
	{
		get
		{
			if (!csrDisableForVersionForm.HasValue)
			{
				csrDisableForVersionForm = ItemContext == null || ItemContext.ItemVersion > 0;
			}
			return csrDisableForVersionForm.Value;
		}
	}

	private bool CSRDisabledForContentType
	{
		get
		{
			if (!csrDisableForContentType.HasValue)
			{
				csrDisableForContentType = ItemContext != null && ItemContext.ContentType != null && ItemContext.ContentType.Id.IsChildOf(EventCTId);
			}
			return csrDisableForContentType.Value;
		}
	}

	private bool DisableClientRender
	{
		get
		{
			if (!disableClientRender.HasValue)
			{
				disableClientRender = CSRRenderMode == CSRRenderMode.ServerRender || Hidden || base.Web == null || base.Web.Site == null || base.Web.Site.CompatibilityLevel < 15 || CSRDisableForVersionForm || CSRDisableForListType || CSRQueryStringOverride || CSRDisabledForContentType;
			}
			return disableClientRender.Value;
		}
	}

	internal static string ComputeServerRelativePageUrl(PAGETYPE pageType, SPContentType ct, SPList currentList)
	{
		string text = null;
		if (ct != null)
		{
			switch (pageType)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				text = ct.DisplayFormUrl;
				break;
			case PAGETYPE.PAGE_EDITFORM:
				text = ct.EditFormUrl;
				break;
			case PAGETYPE.PAGE_NEWFORM:
				text = ct.NewFormUrl;
				break;
			}
		}
		if (currentList == null)
		{
			text = null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (text.StartsWith("~siteCollection/", StringComparison.Ordinal))
			{
				text = SPResourcePath.GetDecodedUrlOrDefault(currentList.ParentWeb.Site.ServerRelativePath) + text.Substring("~siteCollection/".Length);
			}
			else if (text.StartsWith("~site/", StringComparison.Ordinal))
			{
				text = text.Substring("~site/".Length);
			}
			else if (text.StartsWith("~layouts/", StringComparison.Ordinal))
			{
				text = SPUtility.GetLayoutsFolder(currentList.ParentWeb) + text.Substring("~layouts/".Length - 1);
			}
			else if (text.StartsWith("~siteLayouts/", StringComparison.Ordinal))
			{
				text = SPUtility.GetLayoutsFolder(currentList.ParentWeb) + text.Substring("~siteLayouts/".Length - 1);
			}
			else if (text.StartsWith("~siteCollectionLayouts/", StringComparison.Ordinal))
			{
				text = SPResourcePath.GetDecodedUrlOrDefault(SPUrlUtility.CombineUrl(currentList.ParentWeb.Site.ServerRelativePath, SPResourcePath.FromDecodedUrlUnsafe(SPUtility.GetLayoutsFolder(currentList.ParentWeb)))) + text.Substring("~siteCollectionLayouts/".Length - 1);
			}
			else if (text.StartsWith("~list/", StringComparison.Ordinal))
			{
				string rootFolderUrl = currentList.RootFolderUrl;
				int num = (rootFolderUrl.StartsWith("/", StringComparison.Ordinal) ? 1 : 0);
				switch (num + (rootFolderUrl.EndsWith("/", StringComparison.Ordinal) ? 2 : 0))
				{
				case 0:
					text = "/" + rootFolderUrl + text.Substring("~list/".Length - 1);
					break;
				case 1:
					text = rootFolderUrl + text.Substring("~list/".Length - 1);
					break;
				case 2:
					text = "/" + rootFolderUrl + text.Substring("~list/".Length);
					break;
				case 3:
					text = rootFolderUrl + text.Substring("~list/".Length);
					break;
				}
			}
			if (!text.StartsWith("/", StringComparison.Ordinal))
			{
				text = ((!(currentList.ParentWebUrl == "/")) ? (currentList.ParentWebUrl + "/" + text) : ("/" + text));
			}
		}
		return text;
	}

	List<SPEditorPartProperty> IWebPartToolPaneCustomProperties.GetToolPaneCustomProperties(bool excludeSharedProperties)
	{
		CustomWebpartPropertyHelper customWebpartPropertyHelper = new CustomWebpartPropertyHelper(this, customLfwpProps, ClientRender);
		return customWebpartPropertyHelper.GetToolPaneCustomProperties(excludeSharedProperties);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public ListFormWebPart()
	{
		base.UseDefaultStyles = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		OnLoad(e);
		OnDesignerLoadRecursive(Controls, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		OnPreRender(e);
		OnDesignerPreRenderRecursive(Controls, e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	public bool ShouldSerializeViewFlag()
	{
		return true;
	}

	public bool ShouldSerializeListName()
	{
		return true;
	}

	public bool ShouldSerializeContent()
	{
		return content != null;
	}

	public bool ShouldSerializeTemplateName()
	{
		if (templateName == null)
		{
			return false;
		}
		return true;
	}

	public void EnsureFormPostback()
	{
		if (ClientFormManager != null)
		{
			ClientFormManager.FormControlRequiringPostback = true;
		}
	}

	public bool ShouldSerializeToolbar()
	{
		if (toolbar != null)
		{
			return toolbar != "";
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		EnsureChildControls();
		return RenderWebPartForDesign();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void CreateWebPartMenu()
	{
		MenuItem menuItem = base.WebPartMenu.MenuItems.ItemFromID("MSOMenu_Export");
		if (menuItem != null)
		{
			base.WebPartMenu.MenuItems.Remove(menuItem);
		}
	}

	internal override SPWebPartPageComponent CreateWebPartPageComponent()
	{
		return new SPListFormWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (hideWebPart)
		{
			return;
		}
		if (base.PageComponent != null)
		{
			ItemContext.CurrentPageComponent = base.PageComponent;
		}
		if ((SPContext.Current != null && SPContext.Current.IsDesignTime) || UseLegacyForm() || Template == null)
		{
			base.CreateChildControls();
		}
		else
		{
			Controls.Clear();
			TemplateContainer templateContainer = new TemplateContainer();
			templateContainer.ControlMode = PageTypeToControlMode(pageType);
			templateContainer.ItemContext = ItemContext;
			Template.InstantiateIn(templateContainer);
			Controls.Add(templateContainer);
			if (ClientFormManager != null)
			{
				Controls.Add(ClientFormManager);
			}
		}
		XsltListViewWebPart.AddProjectSiteHeader(list, Controls);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (UseLegacyForm())
		{
			if (needData)
			{
				EnsureData(-1);
			}
			output.Write(SPHttpUtility.NoEncode(renderedForm));
			return;
		}
		if (_inDesign)
		{
			string text = "~/" + SPUtility.ContextControlTemplatesFolder + "/";
			switch (pageType)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				text += "DisplayPreview.ascx";
				break;
			case PAGETYPE.PAGE_EDITFORM:
				text += "EditPreview.ascx";
				break;
			case PAGETYPE.PAGE_NEWFORM:
				text += "NewPreview.ascx";
				break;
			}
			Controls.Clear();
			Page page = new Page();
			Control control = page.LoadControl(text);
			SetPageToNull(control);
			Controls.Add(control);
		}
		if (IsSolutionActivatePage())
		{
			RenderSolutionWarning(output);
		}
		needData = false;
		RenderChildren(output);
	}

	private bool IsSolutionActivatePage()
	{
		if (Page == null)
		{
			return false;
		}
		string text = Page.Request.Path.ToLower();
		if (text.Length < "/activate.aspx".Length || !(text.Substring(text.Length - "/activate.aspx".Length) == "/activate.aspx"))
		{
			return false;
		}
		return true;
	}

	private void RenderSolutionWarning(HtmlTextWriter output)
	{
		switch (SPRequestParameterUtility.GetValue<string>(Page.Request, "Op"))
		{
		case "ACT":
			RenderSolutionWarning(output, ActivateSolutionWarning);
			break;
		case "UPG":
			RenderSolutionWarning(output, UpgradeSolutionWarning);
			break;
		case "DEA":
			RenderSolutionWarning(output, DeactivateSolutionWarning);
			break;
		}
	}

	private void RenderSolutionWarning(HtmlTextWriter output, string warning)
	{
		output.Write("<table width='100%' style='border: 1px solid black; margin-top: 2px; margin-bottom: 2px;'><tr><td>" + warning + "</td></tr></table>");
	}

	private string CreateSolutionWarning(string defaultResourceName)
	{
		if (!SPUtility.IsSandboxedCodeActivationCapabilityFlighted())
		{
			return ComposeSolutionWarning(defaultResourceName);
		}
		if (base.Web != null && base.Web.Site != null && ItemContext != null && ItemContext.ListItem != null && ItemContext.ListItem.Properties != null && SPUtility.ParseBoolean(ItemContext.ListItem.Properties["SolutionHasAssemblies"]))
		{
			string value = ItemContext.ListItem["SolutionId"] as string;
			if (!string.IsNullOrEmpty(value) && !SPUserSolutionCollection.IsSandboxedCodeActivationAllowed(base.Web.Site))
			{
				return SPUtility.CreateSandboxCodeActivationCapabilityMessage(asHtml: true);
			}
		}
		return ComposeSolutionWarning(defaultResourceName);
	}

	private static string ComposeSolutionWarning(string warningName)
	{
		string text = WebPartPageResource.GetString("SolutionWarningLabel");
		string text2 = WebPartPageResource.GetString(warningName);
		return "<b>" + text + "</b> " + text2;
	}

	internal static PAGETYPE ControlModeToPageType(SPControlMode mode)
	{
		PAGETYPE result = PAGETYPE.PAGE_INVALID;
		switch (mode)
		{
		case SPControlMode.Display:
			result = PAGETYPE.PAGE_DISPLAYFORM;
			break;
		case SPControlMode.Edit:
			result = PAGETYPE.PAGE_EDITFORM;
			break;
		case SPControlMode.New:
			result = PAGETYPE.PAGE_NEWFORM;
			break;
		case SPControlMode.Invalid:
			result = PAGETYPE.PAGE_INVALID;
			break;
		}
		return result;
	}

	internal static SPControlMode PageTypeToControlMode(PAGETYPE pageType)
	{
		SPControlMode result = SPControlMode.Invalid;
		switch (pageType)
		{
		case PAGETYPE.PAGE_DISPLAYFORM:
			result = SPControlMode.Display;
			break;
		case PAGETYPE.PAGE_EDITFORM:
			result = SPControlMode.Edit;
			break;
		case PAGETYPE.PAGE_NEWFORM:
			result = SPControlMode.New;
			break;
		case PAGETYPE.PAGE_INVALID:
			result = SPControlMode.Invalid;
			break;
		}
		return result;
	}

	private void EnsureWeb()
	{
		if (base.Web != null)
		{
			listWeb = base.Web.Url;
		}
	}

	private void EnsureList()
	{
		if (list != null)
		{
			return;
		}
		EnsureWeb();
		if (base.Web != null)
		{
			if (ItemContext != null)
			{
				list = ItemContext.List;
			}
			else if (!string.IsNullOrEmpty(ListName))
			{
				list = base.Web.Lists.ItemByInternalName(ListName, bThrowException: true);
			}
			else if (!string.IsNullOrEmpty(ListTitle))
			{
				list = base.Web.Lists[ListName];
			}
			else
			{
				string pageUrl = SPGlobal.GetVTIRequestUrl(Context.Request, null).ToString();
				list = base.Web.GetListFromWebPartPageUrl(pageUrl);
				ListName = list.InternalName;
			}
			if (string.IsNullOrEmpty(Title))
			{
				Title = list.Title;
			}
		}
	}

	private void EnsureListAndForm()
	{
		if (form != null)
		{
			return;
		}
		EnsureList();
		bool flag = false;
		if (pageType == PAGETYPE.PAGE_INVALID)
		{
			ULS.SendTraceTag(946615399u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "For ListFormWebPart ID={0}, the value of PageType is -1", ID);
		}
		if (list != null)
		{
			SPFormCollection sPFormCollection = list.LightWeightForms;
			if (sPFormCollection.Count == 0)
			{
				sPFormCollection = list.Forms;
			}
			if (SPViewFlags.Default == (viewFlags & SPViewFlags.Default))
			{
				form = sPFormCollection[pageType];
			}
			else
			{
				form = sPFormCollection.GetFormFrom(viewId, pageType);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void EnsureInterfaces()
	{
		EnsureConnectionInterfaces();
	}

	private void EnsureConnectionInterfaces()
	{
		if (interfacesRegistered != 0)
		{
			return;
		}
		ConnectionRunAt runAtOptions = ConnectionRunAt.Server;
		try
		{
			EnsureListAndForm();
		}
		catch (ArgumentException)
		{
		}
		if (list == null || form == null)
		{
			return;
		}
		try
		{
			rowProvider = new ListFormRowProviderInterface(this);
			interfaces.Add(rowProvider);
			RegisterInterface(rowProvider.InterfaceName, rowProvider.InterfaceType, rowProvider.MaxConnections, runAtOptions, rowProvider, "", rowProvider.MenuName, rowProvider.Description, allowCrossPageConnection: true);
			rowProvider.ItemContext = ItemContext;
			rowProvider.List = list;
			interfacesRegistered++;
		}
		catch (SecurityException)
		{
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			if (@interface.InterfaceName == interfaceName)
			{
				if (runAt == CanRunAt())
				{
					@interface.ConnectionCount++;
					@interface.RunAt = runAt;
					serverConnections++;
					return;
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCannotRunAt"));
			}
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", WebPart.GetEffectiveTitleUnencoded(this), interfaceName));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationInit()
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			@interface.FireInitIfAppropriate();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationMain()
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			@interface.FireMainIfAppropriate();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override InitEventArgs GetInitEventArgs(string interfaceName)
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			if (@interface.InterfaceName == interfaceName)
			{
				return @interface.GetInitEventArgs();
			}
		}
		return null;
	}

	private void EnsureConnectionData()
	{
		if (serverConnections > 0)
		{
			bool flag = true;
			EnsureListAndForm();
			if (!fetchedDataTable)
			{
				dataTable = GetDataTableFromListForm();
				fetchedDataTable = flag;
			}
			if (rowProvider != null && rowProvider.ConnectionCount > 0 && rowProvider.RunAt == ConnectionRunAt.Server)
			{
				rowProvider.SetDataTable(dataTable);
			}
		}
	}

	private DataTable GetDataTableFromListForm()
	{
		if (list == null)
		{
			return null;
		}
		fetchedDataTable = true;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		return dataTable;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!SPKillSwitch.IsActivated(DipIFrameKillSwitch, "2/15/2017", "InfoPath_DipIFrame") && Context != null && !Context.Items.Contains(SPRequestModule.AllowFramingFlag))
		{
			Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
		}
		if (Page.Form != null && SPUtility.StsCompareStrings(Page.Form.Attributes["onsubmit"], "return false;"))
		{
			Page.Form.Attributes["onsubmit"] = "if (typeof(_spFormOnSubmitWrapper) == \"function\") return _spFormOnSubmitWrapper();";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		bool flag = false;
		if (Page == null || Page.IsPostBack)
		{
			flag = true;
		}
		if (ClientRender)
		{
			m_clientManager = new ClientFormManager(ItemContext, base.Qualifier);
		}
		if (ShowRibbon())
		{
			SetWebPartPageComponent();
			Page.PreRenderComplete += TrimFormRibbons;
		}
		SPFormContext formContext = ItemContext.FormContext;
		if (!flag && formContext != null && formContext.Form != null && !string.IsNullOrEmpty(FormPageUrl) && !SPFormsSettings.HasPowerAppsFormActivated(list) && SPContext.Current != null && !SPContext.Current.IsDesignTime && (base.WebPartManager == null || base.WebPartManager.DisplayMode == System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("List", list.ID.ToString()));
			bool flag2 = false;
			foreach (string key in Context.Request.QueryString.Keys)
			{
				if (key == "Web")
				{
					flag2 = true;
				}
				stringBuilder.Append("&");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(key, Context.Request.QueryString[key]));
			}
			if (!flag2)
			{
				stringBuilder.Append("&");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("Web", base.Web.ID.ToString()));
			}
			SPUtility.Redirect(FormPageUrl, SPRedirectFlags.Default, Context, stringBuilder.ToString());
		}
		if (!flag && list != null && list.BaseType == SPBaseType.DocumentLibrary && pageType == PAGETYPE.PAGE_NEWFORM && SPContext.Current != null && !SPContext.Current.IsDesignTime && !SPContext.Current.FormContext.IsFolder)
		{
			string text2 = string.Concat(list.ParentWeb.Site.MakeFullUrl(SPResourcePath.FromDecodedUrlUnsafe(list.ParentWebUrl)), "/", SPUtility.GetLayoutsFolder(list.ParentWeb), "/Upload.aspx?List=", SPHttpUtility.UrlKeyValueEncode(list.ID.ToString()));
			string text3 = SPGlobal.GetVTIRequestUrl(Context.Request, null).ToString();
			int num = text3.IndexOf("?");
			if (num > 0)
			{
				text2 = text2 + "&" + text3.Substring(num + 1);
			}
			SPUtility.Redirect(text2, SPRedirectFlags.Default, Context);
		}
		if (HideIfNoPermissions)
		{
			EnsureList();
			if (list != null)
			{
				if (pageType == PAGETYPE.PAGE_NEWFORM)
				{
					hideWebPart = !list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems);
				}
				else if (pageType == PAGETYPE.PAGE_EDITFORM)
				{
					hideWebPart = !list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems);
				}
				else if (pageType == PAGETYPE.PAGE_DISPLAYFORM)
				{
					hideWebPart = !list.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
				}
			}
			else
			{
				hideWebPart = true;
			}
			if (hideWebPart)
			{
				ChromeType = PartChromeType.None;
				Hidden = true;
			}
		}
		if (!Hidden && list != null && list.BaseType == SPBaseType.Survey && pageType == PAGETYPE.PAGE_NEWFORM && (list.Flags & 0x800) == 0)
		{
			base.Web.Request.IsVotingAllowed();
		}
	}

	private void TrimFormRibbons(object sender, EventArgs e)
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || toolbarTrimmedRibbonIds == null)
		{
			return;
		}
		foreach (string toolbarTrimmedRibbonId in toolbarTrimmedRibbonIds)
		{
			current.TrimById(toolbarTrimmedRibbonId);
		}
	}

	internal bool ShowRibbon()
	{
		if (IsEditDatesMode)
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null)
			{
				current.Visible = false;
			}
			return false;
		}
		if (IsMinimizedMode)
		{
			SPRibbon current2 = SPRibbon.GetCurrent(Page);
			if (current2 != null)
			{
				current2.Visible = false;
				if (!SPKillSwitch.IsActivated(DipMinimizedKillSwitchId, "03/24/2017", "InfoPath_DipReplacement"))
				{
					current2.HideRibbonRow(Page);
				}
			}
			return false;
		}
		if (ItemContext == null || ItemContext.InSavePostBack)
		{
			return false;
		}
		if (base.Web.UIVersion > 3)
		{
			SPFormContext formContext = ItemContext.FormContext;
			SPList sPList = ItemContext.List;
			SPContentType contentType = ItemContext.ContentType;
			if (formContext == null || formContext.Form == null || sPList == null)
			{
				return false;
			}
			if (formContext.IsFolder && sPList.BaseTemplate != SPListTemplateType.DiscussionBoard && (contentType == null || !contentType.Id.IsChildOf(SPBuiltInContentTypeId.SummaryTask)) && (((IListWebPart)this).PageType == PAGETYPE.PAGE_NEWFORM || ((IListWebPart)this).PageType == PAGETYPE.PAGE_NEWFORMDIALOG))
			{
				SPRibbon current3 = SPRibbon.GetCurrent(Page);
				if (current3 != null)
				{
					current3.Visible = false;
				}
				return false;
			}
			if (formContext.Form.TemplateName == "BlogCommentsForm" || TemplateName == "BlogCommentsForm")
			{
				trimmedRibbonId.Add("Ribbon.PostListForm.Edit");
				return false;
			}
			if ((base.WebPartManager != null && base.WebPartManager.DisplayMode != System.Web.UI.WebControls.WebParts.WebPartManager.BrowseDisplayMode) || _inDesign || (SPContext.Current != null && SPContext.Current.IsDesignTime))
			{
				SPRibbon.GetCurrent(Page)?.DisableVisibilityContext("WSSFullPage");
				trimmedRibbonId.Add("Ribbon.DocLibListForm.Edit");
				trimmedRibbonId.Add("Ribbon.ListForm.Edit");
				trimmedRibbonId.Add("Ribbon.PostListForm.Edit");
				trimmedRibbonId.Add("Ribbon.ListForm.Display");
			}
			else if (((IListWebPart)this).PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				trimmedRibbonId.Add("Ribbon.DocLibListForm.Edit");
				trimmedRibbonId.Add("Ribbon.ListForm.Edit");
				trimmedRibbonId.Add("Ribbon.PostListForm.Edit");
			}
			return IsSupportedList(sPList);
		}
		return false;
	}

	private static bool IsSupportedList(SPList list)
	{
		switch (list.BaseType)
		{
		case SPBaseType.GenericList:
		case SPBaseType.DocumentLibrary:
		case SPBaseType.DiscussionBoard:
		case SPBaseType.Issue:
			return true;
		default:
			switch (list.BaseTemplate)
			{
			case SPListTemplateType.GenericList:
			case SPListTemplateType.DocumentLibrary:
			case SPListTemplateType.Announcements:
			case SPListTemplateType.Events:
			case SPListTemplateType.Tasks:
			case SPListTemplateType.DiscussionBoard:
			case SPListTemplateType.Posts:
			case SPListTemplateType.Comments:
			case SPListTemplateType.Facility:
			case SPListTemplateType.Whereabouts:
			case SPListTemplateType.CallTrack:
			case SPListTemplateType.Circulation:
			case SPListTemplateType.Holidays:
			case SPListTemplateType.IMEDic:
			case SPListTemplateType.IssueTracking:
				return true;
			default:
				return false;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPReliabilityMonitorBase.WriteStartTag(23978262u, "Classic UX form render");
		if (UseLegacyForm())
		{
			ScriptLink.Register(this, Page, "bform.js", SPUtility.ContextCompatibilityLevel < 15);
		}
		if (ClientRender)
		{
			ScriptLink.Register(this, Page, "clienttemplates.js", localizable: false, defer: false);
			ScriptLink.Register(this, Page, "clientforms.js", localizable: false, defer: false);
		}
		if (base.WebPartManager == null && needData)
		{
			EnsureData(0);
		}
		SPList sPList = SPContext.Current.List;
		SPRibbon current = SPRibbon.GetCurrent(Page);
		string text = "";
		if (ShowRibbon() && current != null)
		{
			current.CommandUIVisible = true;
			current.EnableVisibilityContext("WSSNonSpecialFormVisibilityContext");
			current.Minimized = false;
			if (((IListWebPart)this).PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				current.MakeTabAvailable("Ribbon.ListForm.Display", "WSSNonSpecialFormVisibilityContext");
				current.InitialTabId = "Ribbon.ListForm.Display";
			}
			else
			{
				SPBaseType baseType = sPList.BaseType;
				if (baseType == SPBaseType.DocumentLibrary)
				{
					current.MakeTabAvailable("Ribbon.DocLibListForm.Edit", "WSSNonSpecialFormVisibilityContext");
					if (string.IsNullOrEmpty(current.ActiveTabId))
					{
						current.InitialTabId = "Ribbon.DocLibListForm.Edit";
					}
				}
				else
				{
					SPListTemplateType baseTemplate = sPList.BaseTemplate;
					if (baseTemplate == SPListTemplateType.Posts)
					{
						if (trimmedRibbonId == null || !trimmedRibbonId.Contains("Ribbon.PostListForm.Edit"))
						{
							current.MakeTabAvailable("Ribbon.PostListForm.Edit", "WSSNonSpecialFormVisibilityContext");
							current.InitialTabId = "Ribbon.PostListForm.Edit";
						}
					}
					else
					{
						current.MakeTabAvailable("Ribbon.ListForm.Edit", "WSSNonSpecialFormVisibilityContext");
						current.InitialTabId = "Ribbon.ListForm.Edit";
					}
				}
			}
			if (trimmedRibbonId != null)
			{
				foreach (string item in trimmedRibbonId)
				{
					current.TrimById(item);
				}
			}
			current.ServerRendered = true;
			current.Minimized = false;
			current.TrimById("Ribbon.FormatText.PageState");
		}
		text = "\r\n                var topBar = document.getElementById(\"listFormToolBarTop\");\r\n                if (topBar != null)\r\n                    topBar.style.display = \"none\";\r\n                ";
		SPPageContentManager.RegisterStartupScript(Page, typeof(ListFormWebPart), "toolbarbuttons", text);
		ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
		ScriptLink.RegisterOnDemand(this, Page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
		ScriptLink.RegisterOnDemand(this, Page, "inplview", "inplview.js", localizable: false);
		Visible = !hideWebPart;
	}

	private void SetPageToNull(Control control)
	{
		control.Page = null;
		foreach (Control control2 in control.Controls)
		{
			SetPageToNull(control2);
		}
	}

	private void OnDesignerPreRenderRecursive(ControlCollection controls, EventArgs e)
	{
		foreach (Control control in controls)
		{
			if (control is IDesignerEventAccessor designerEventAccessor)
			{
				designerEventAccessor.OnDesignerPreRender(e);
			}
			if (control.Controls.Count != 0)
			{
				OnDesignerPreRenderRecursive(control.Controls, e);
			}
		}
	}

	private bool UseLegacyForm()
	{
		string text = SPAlternateUrl.GetOriginalUriFromRequest(Context.Request).ToString();
		if (text.Contains("ChangeApproval=TRUE"))
		{
			return true;
		}
		EnsureListAndForm();
		if (form != null && form.UseLegacyForm)
		{
			return true;
		}
		return false;
	}

	private void OnDesignerLoadRecursive(ControlCollection controls, EventArgs e)
	{
		foreach (Control control in controls)
		{
			if (control is IDesignerEventAccessor designerEventAccessor)
			{
				designerEventAccessor.OnDesignerLoad(e);
			}
			if (control.Controls.Count != 0)
			{
				OnDesignerLoadRecursive(control.Controls, e);
			}
		}
	}

	internal void EnsureData(int token)
	{
		if (!UseLegacyForm())
		{
			return;
		}
		string text = null;
		string bstrMode = "NEW";
		string bstrFormType = "NewForm";
		PAGETYPE pAGETYPE = pageType;
		if (Page != null && Page.Form != null)
		{
			text = Page.Form.ClientID;
		}
		if (_inDesign)
		{
			if (text == null)
			{
				text = "Preview";
			}
			switch (pageType)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				bstrMode = "PREVIEWDISPLAY";
				bstrFormType = "DisplayForm";
				break;
			case PAGETYPE.PAGE_EDITFORM:
				bstrMode = "PREVIEWEDIT";
				bstrFormType = "EditForm";
				break;
			default:
				bstrMode = "PREVIEWNEW";
				bstrFormType = "NewForm";
				break;
			}
			pageType = PAGETYPE.PAGE_INVALID;
		}
		SPControl.SetQueryStringParameters(Context, base.Web);
		if (base.Web != null && text != null)
		{
			if (content != null)
			{
				base.Web.Request.SetVar(SPAlternateUrl.ContextUri.OriginalString, "FormBody", content);
			}
			if (toolbar != null && toolbar != "")
			{
				base.Web.Request.SetVar(SPAlternateUrl.ContextUri.OriginalString, "FormToolbar", toolbar);
			}
			Utility.SetAcceptHeaderVars(base.Web, Context, EnsureWeb);
			SPStringCallback sPStringCallback = new SPStringCallback();
			base.Web.Request.RenderFormAsHtml(SPAlternateUrl.ContextUri.OriginalString, listName, text, (int)pageType, bstrMode, bstrFormType, (ISPDataCallback)(object)sPStringCallback);
			renderedForm = sPStringCallback.StringResult;
			needData = false;
		}
		if (_inDesign)
		{
			pageType = pAGETYPE;
		}
	}

	internal bool ShouldRenderNewExperience(out string clientManifestName, out string clientScenarioName, out SPFile.ListPageRenderType renderType, bool bLogging = true)
	{
		renderType = SPFile.ListPageRenderType.Undefined;
		clientManifestName = "ListItemForm";
		clientScenarioName = null;
		if (SPContext.Current == null || SPContext.Current.FormContext == null)
		{
			return false;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "OnlyIncludeOneField");
		string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "IsDlg");
		bool flag = !SPKillSwitch.IsActivated(new Guid("CF86C812-8D75-48F1-8DB9-4749ED3F00E0"), "5/3/2016", "Block new client form experience in dialog");
		if (!string.IsNullOrEmpty(value) || (flag && !string.IsNullOrEmpty(value2) && value2.StartsWith("1", StringComparison.Ordinal)) || !ClientRender || CSRRenderMode != CSRRenderMode.StandardLayout || !string.IsNullOrEmpty(JSLink))
		{
			renderType = SPFile.ListPageRenderType.CustomizedForm;
			return false;
		}
		EnsureList();
		if (!SPKillSwitch.IsActivated(QueryStringParamForceModernKillSwitch, "08/31/2017", "Allow parameter to be passed to force rendering in Modern"))
		{
			if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "pa") && SPFormsSettings.HasPowerAppsFormActivated(list))
			{
				ULS.SendTraceTag(24510989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - ON because force due to PowerApps query string param");
				return SetRenderParams(out clientScenarioName, out renderType);
			}
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["splnu"];
			if (httpCookie != null && httpCookie.Value == "0")
			{
				if (!SPKillSwitch.IsActivated(ForceModernWithPowerAppsAndCookie, "2/8/2018", "Don't allow user cookie to override forms customization with PowerApps"))
				{
					if (SPFormsSettings.HasPowerAppsFormActivated(list))
					{
						ULS.SendTraceTag(36000609u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - ON even though classic cookie is set, PowerApps are enabled");
						return SetRenderParams(out clientScenarioName, out renderType);
					}
					ULS.SendTraceTag(36000610u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - User OFF");
					return false;
				}
				ULS.SendTraceTag(24510990u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - User OFF");
				return false;
			}
		}
		if (list == null || !list.ShouldRenderNewExperience(out renderType, bLogging))
		{
			return false;
		}
		if (SPContext.Current.FormContext.FormMode == SPControlMode.New && list.BaseType == SPBaseType.DocumentLibrary)
		{
			SPReliabilityMonitorBase.WriteUsageTag(19510997u, "SPListFormNext - OFF because it's doclib New Mode");
			ULS.SendTraceTag(19510998u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListFormNext - OFF because it's doclib New Mode");
			renderType = SPFile.ListPageRenderType.DocLibNewForm;
			return false;
		}
		ClientFormManager clientFormManager = null;
		if (!SPKillSwitch.IsActivated(JSLinkSwitchtoClassicKillSwitch, "2/28/2017", "JSlink switching back to classic") && ClientRender && base.WebPartManager != null)
		{
			clientFormManager = new ClientFormManager(ItemContext, WebPart.ComputeWebPartQualifier(base.WebPartManager));
		}
		SPFieldCollection fields = list.Fields;
		foreach (SPField item in fields)
		{
			CSRListFieldIterator cSRListFieldIterator = new CSRListFieldIterator();
			if (cSRListFieldIterator.FieldEnabledForClientForm(item))
			{
				SPFieldBoolean sPFieldBoolean = item as SPFieldBoolean;
				SPFieldCurrency sPFieldCurrency = item as SPFieldCurrency;
				SPFieldChoice sPFieldChoice = item as SPFieldChoice;
				SPFieldDateTime sPFieldDateTime = item as SPFieldDateTime;
				SPFieldFile sPFieldFile = item as SPFieldFile;
				SPFieldLookup sPFieldLookup = item as SPFieldLookup;
				SPFieldMultiChoice sPFieldMultiChoice = item as SPFieldMultiChoice;
				SPFieldMultiLineText sPFieldMultiLineText = item as SPFieldMultiLineText;
				SPFieldNumber sPFieldNumber = item as SPFieldNumber;
				SPFieldText sPFieldText = item as SPFieldText;
				SPFieldUrl sPFieldUrl = item as SPFieldUrl;
				SPFieldUser sPFieldUser = item as SPFieldUser;
				if (item.Type != SPFieldType.Attachments && !item.IsTaxField && sPFieldBoolean == null && sPFieldChoice == null && sPFieldCurrency == null && sPFieldDateTime == null && sPFieldFile == null && sPFieldLookup == null && sPFieldMultiChoice == null && (sPFieldMultiLineText == null || (sPFieldMultiLineText.AppendOnly && list.EnableVersioning)) && sPFieldNumber == null && sPFieldText == null && sPFieldUser == null && sPFieldUrl == null)
				{
					string text = "ListFormWebPart ID={0}: Skipping redirect. Unsupported field type detected in the list: '{1}'";
					SPReliabilityMonitorBase.WriteUsageTag(19505236u, text, ID);
					ULS.SendTraceTag(19505237u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text, ID, item.SchemaXml);
					renderType = SPFile.ListPageRenderType.UnsupportedFieldTypeInForm;
					return false;
				}
				string output = "ListFormWebPart ID={0}: Supported field type detected in the list: '{1}'";
				ULS.SendTraceTag(19800924u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output, ID, item.SchemaXml);
				clientFormManager?.RegisterFormField(item, SPContext.Current.FormContext.FormMode);
			}
			else if (item.Type == SPFieldType.Invalid && !item.Hidden)
			{
				string text2 = "ListFormWebPart ID={0}: Skipping redirect. Invalid field type detected in the list: '{1}'";
				SPReliabilityMonitorBase.WriteUsageTag(19800925u, text2, ID);
				ULS.SendTraceTag(19800926u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2, ID, item.SchemaXml);
				renderType = SPFile.ListPageRenderType.InvalidFieldTypeInForm;
				return false;
			}
		}
		if (clientFormManager != null && !string.IsNullOrEmpty(clientFormManager.AllJSLinkFiles))
		{
			string[] array = clientFormManager.AllJSLinkFiles.Split('|');
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				string value3 = text3.ToLowerInvariant();
				if (Array.IndexOf(s_nativeJSLinks, value3) == -1)
				{
					renderType = SPFile.ListPageRenderType.CustomizedForm;
					return false;
				}
			}
		}
		return SetRenderParams(out clientScenarioName, out renderType);
	}

	private bool SetRenderParams(out string clientScenarioName, out SPFile.ListPageRenderType renderType)
	{
		switch (SPContext.Current.FormContext.FormMode)
		{
		case SPControlMode.Edit:
			clientScenarioName = "ListItemFormEdit";
			break;
		case SPControlMode.New:
			clientScenarioName = "ListItemFormNew";
			break;
		case SPControlMode.Display:
			clientScenarioName = "ListItemFormDisplay";
			break;
		default:
			clientScenarioName = null;
			renderType = SPFile.ListPageRenderType.InvalidControModeInForm;
			return false;
		}
		renderType = SPFile.ListPageRenderType.Modern;
		return true;
	}
}
