using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RequestContext", ServerTypeId = "{3747ADCD-A3C3-41b9-BFAB-4A64DD2F1E0A}", Internal = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPContext
{
	public delegate bool GetCachedField(string fieldName, out string cachedFieldValue);

	public delegate void SetCachedField(string fieldName, string cachedFieldValue);

	internal const string strRemoteContextEntry = "remoteContextEntry";

	internal const string strDefaultSPContext = "DefaultSPContext";

	private const string strSPWebCacheKey = "SPWebCacheKey";

	private const int intMaxSPWebCacheSize = 10;

	private const string strDisposalQueue = "strDisposalQueue";

	private const string ShouldInitThreadCultureWhenContextWebIsInited = "ShouldInitThreadCultureWhenContextWebIsInited";

	private HttpContext m_context;

	private bool m_forceInvalidItemId;

	private bool m_isGroupRemoteContext;

	private SiteMapNode m_siteMapNode;

	private HashSet<string> m_setFields = new HashSet<string>();

	private bool m_isRemoteAuthoringTime;

	private bool m_isDesignTime;

	private bool m_isInsideDataView;

	private bool m_hasDesignTimeContentType;

	private SPWeb m_web;

	private SPGroup m_delegatedAdmins;

	private SPSiteSubscription m_siteSubscription;

	private bool m_siteSubscriptionInitialized;

	private string accessibleString = string.Empty;

	private bool m_isListTemplateSet;

	private SPListTemplateType m_listTemplate = SPListTemplateType.InvalidType;

	private bool m_isListIdSet;

	private Guid m_listId = Guid.Empty;

	private SPList m_list;

	private bool m_listInited;

	private int? m_itemId;

	private string m_strItemId;

	private int m_pageItemId;

	private bool m_isPageItemIdSet;

	private bool m_bInstanceitem;

	private bool m_bExceptionitem;

	private string m_InstanceitemId;

	private string m_DisplayName;

	private string m_ListItemServerRelativeUrl;

	private bool m_isItemVersionSet;

	private int m_itemVersion;

	private bool m_isCurrentItemVersionSet;

	private bool m_isCurrentItemVersion;

	private bool m_bFileLevelSet;

	private SPFileLevel m_currentFileLevel = SPFileLevel.Published;

	private List<CssRegistrationRecord> m_css;

	private List<CssRegistrationRecord> m_orderedCss;

	private SPPageComponent m_cpc;

	private int m_cpcNumber;

	private bool? m_isListViewOrListFormPage;

	private SPItem m_item;

	private SPListItemVersion m_listItemVersion;

	private SPFile m_file;

	private IList<SPContentType> m_contentTypes;

	private SPContentType m_oldCt;

	private bool m_contentTypeSetInQueryString;

	private SPContentType m_ct;

	private bool m_bLoadContentTypes = true;

	private string m_queryRootFolderUrl;

	private string m_pageUrl;

	private bool m_bInSavePostBack;

	private string m_formTemplate;

	private string m_rootFolderUrl;

	private bool m_rootFolderUrlInitialized;

	private static Guid s_guidUseSPResourcePath = new Guid("{b519c810-7ffd-4af8-b032-2f0c1a70e8a1}");

	private SPViewContext m_viewContext;

	private SPFormContext m_formContext;

	private SPMobileContext m_mobileContext;

	private HashSet<SPDemotedFieldKey> m_ctFieldRefs = new HashSet<SPDemotedFieldKey>();

	private IDictionary<string, SPWeb> m_dictScopeWebs;

	private IDictionary<SPDemotedFieldKey, object> m_dictItemFromPage;

	private bool m_RenderingFromMetainfo;

	private bool currentItemRenderedFromCurrentMetainfo;

	private bool m_GettingItemFromContextItem;

	private GetCachedField m_cachedFieldGet;

	private SetCachedField m_cachedFieldSet;

	private SPSiteMapNode m_currentNode;

	private bool m_bCurrentNodeInited;

	[ClientCallable]
	public static SPContext Current
	{
		get
		{
			SPContext result = null;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(6926747u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Calling SPContext.Current");
				}
				try
				{
					if (SPControl.GetContextWeb(current) == null)
					{
						return null;
					}
				}
				catch (InvalidOperationException)
				{
					return null;
				}
				try
				{
					result = GetContext(current);
				}
				catch (FileNotFoundException)
				{
				}
				catch (InvalidOperationException)
				{
				}
			}
			return result;
		}
	}

	public static bool IsCurrentContextInitialized
	{
		get
		{
			bool result = false;
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				ULS.SendTraceTag(4486045u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "HttpContext is missing.");
				return result;
			}
			if (current.Items == null)
			{
				ULS.SendTraceTag(4486046u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "HttpContext is corrupt.");
				return result;
			}
			try
			{
				if (SPControl.TryGetContextWeb(current) == null)
				{
					return false;
				}
			}
			catch (InvalidOperationException)
			{
				return false;
			}
			object obj = current.Items["DefaultSPContext"];
			if (obj == null)
			{
				ULS.SendTraceTag(4486047u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext is not initialized.");
				return false;
			}
			if (!(obj is SPContext))
			{
				ULS.SendTraceTag(4486048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Non SPContext stored in HttpContext.");
				return false;
			}
			ULS.SendTraceTag(4486049u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext is initialized.");
			return true;
		}
	}

	internal HttpContext HttpRequestContext => m_context;

	public bool HasRemoteContext => GetRemoteContext() != null;

	internal bool IsGroupRemoteContext => m_isGroupRemoteContext;

	internal SiteMapNode SiteMapNode
	{
		get
		{
			return m_siteMapNode;
		}
		set
		{
			m_siteMapNode = value;
		}
	}

	internal HashSet<string> SetFields => m_setFields;

	public bool IsDesignTime => m_isDesignTime;

	public bool IsRemoteAuthoringTime => m_isRemoteAuthoringTime;

	internal bool IsInsideDataView
	{
		get
		{
			return m_isInsideDataView;
		}
		set
		{
			m_isInsideDataView = value;
		}
	}

	public bool HasDesignTimeContentType => m_hasDesignTimeContentType;

	[ClientCallable(Name = "Web")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = SPControl.GetContextWeb(m_context);
			}
			return m_web;
		}
	}

	internal SPGroup DelegatedAdmins
	{
		get
		{
			return m_delegatedAdmins;
		}
		set
		{
			m_delegatedAdmins = value;
		}
	}

	public SPRegionalSettings RegionalSettings
	{
		get
		{
			if (Web.CurrentUser != null && Web.CurrentUser.RegionalSettings != null)
			{
				return Web.CurrentUser.RegionalSettings;
			}
			return Web.RegionalSettings;
		}
	}

	[ClientCallable(Name = "Site")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	public SPSite Site
	{
		get
		{
			if (Web != null)
			{
				return Web.Site;
			}
			return null;
		}
	}

	internal bool IsReadOnly
	{
		get
		{
			if (Site != null)
			{
				return Site.ReadOnly;
			}
			return false;
		}
	}

	public SPSiteSubscription SiteSubscription
	{
		get
		{
			if (!m_siteSubscriptionInitialized)
			{
				m_siteSubscription = Site.SiteSubscription;
				m_siteSubscriptionInitialized = true;
			}
			return m_siteSubscription;
		}
	}

	public SPFeatureCollection WebFeatures => Web.Features;

	public SPFeatureCollection SiteFeatures => Site.Features;

	internal Guid FeatureId => SPRequestParameterUtility.GetValue<Guid>(m_context.Request, "FeatureId");

	public bool IsPopUI => SPRequestParameterUtility.HasParameter(m_context.Request, "IsDlg");

	internal string OpenMenuKeyAccessibleString
	{
		get
		{
			if (string.IsNullOrEmpty(accessibleString))
			{
				accessibleString = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:core,OpenMenuKeyAccessible;", null, (uint)Thread.CurrentThread.CurrentUICulture.LCID));
			}
			return accessibleString;
		}
	}

	internal SPListTemplateType ListTemplate
	{
		get
		{
			if (!m_isListTemplateSet)
			{
				string value = SPRequestParameterUtility.GetValue<string>(m_context.Request, "ListTemplate");
				if (!string.IsNullOrEmpty(value) && int.TryParse(value, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result))
				{
					m_listTemplate = (SPListTemplateType)result;
				}
				else if (List != null)
				{
					m_listTemplate = List.BaseTemplate;
				}
				else
				{
					m_listTemplate = SPListTemplateType.InvalidType;
				}
				m_isListTemplateSet = true;
			}
			return m_listTemplate;
		}
	}

	internal bool IsListIdSet => m_isListIdSet;

	public Guid ListId
	{
		get
		{
			if (!m_isListIdSet)
			{
				m_listId = SPRequestParameterUtility.TryGetValue<Guid>(m_context.Request, "List");
				if (m_listId == Guid.Empty)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							if (!Web.Request.GetPageListId(SPAlternateUrl.ContextUri.ToString(), out m_listId))
							{
								m_listId = Guid.Empty;
							}
						}
						catch
						{
							m_listId = Guid.Empty;
						}
					}
				}
				if (m_listId == Guid.Empty)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						if (Web.WebTemplateId == 21 && !SPUtility.IsUserAnonymous && !SPRequestParameterUtility.TryGetValue<bool>(m_context.Request, "isMySiteQuickLaunchOrTopLinkItem"))
						{
							try
							{
								m_list = Web.DefaultDocumentLibrary();
								m_listId = m_list.ID;
							}
							catch
							{
								ULS.SendTraceTag(24384521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Default document library for MySite is not found or inaccessible.");
							}
						}
					}
				}
				m_isListIdSet = true;
			}
			return m_listId;
		}
	}

	internal string ListIdForUrlKeyValue => List.IdForUrlKeyValue;

	[ClientCallable(Name = "List")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPList List
	{
		get
		{
			if (!m_listInited && m_list == null)
			{
				Guid listId = ListId;
				if (listId != Guid.Empty)
				{
					SPContext current = Current;
					if (current != null && this != current && listId == current.ListId)
					{
						SPList list = current.List;
						if (list != null)
						{
							SPSecurity.ValidateSecurityOnOperation(SPSecurity.SPOperationCode.OpenObject, list);
						}
						m_list = list;
					}
					else
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							try
							{
								m_list = Web.Lists[listId];
							}
							catch (ArgumentException)
							{
							}
							catch (UnauthorizedAccessException)
							{
							}
							catch (SPException)
							{
							}
						}
					}
				}
				m_listInited = true;
				if (m_list != null && m_list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && !m_list.IncludedInMyFilesScope)
				{
					ULS.SendTraceTag(18374733u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContext.List: IncludedInMyFilesScope is false for personal site document library.");
				}
			}
			return m_list;
		}
	}

	[PoundPercentUnsafe(ID = "5c740c12-cd59-4fdd-b520-e3e5f59b6d6a", AlternateNotImplemented = true)]
	internal string PeekRootFolderUrl
	{
		get
		{
			string result = string.Empty;
			if (string.IsNullOrEmpty(m_rootFolderUrl))
			{
				string queryStringRootFolderUrl = QueryStringRootFolderUrl;
				if (m_list != null && m_listInited && !string.IsNullOrEmpty(queryStringRootFolderUrl))
				{
					result = RootFolderUrl;
				}
			}
			else
			{
				result = m_rootFolderUrl;
			}
			return result;
		}
	}

	internal string PeekListTitle
	{
		get
		{
			if (m_list != null)
			{
				return m_list.PeekTitle;
			}
			return null;
		}
	}

	public int ItemId
	{
		get
		{
			if (!m_itemId.HasValue)
			{
				if (m_forceInvalidItemId)
				{
					m_itemId = 0;
				}
				else
				{
					if (FormContext.FormMode == SPControlMode.New)
					{
						ItemId = 0;
					}
					else if (m_strItemId != null)
					{
						if (int.TryParse(m_strItemId, out var result))
						{
							ItemId = result;
						}
						else
						{
							ItemId = 0;
						}
					}
					else if (m_item != null)
					{
						ItemId = m_item.ID;
					}
					else
					{
						string text = SPRequestParameterUtility.GetValue<string>(m_context.Request, "ID");
						if (string.IsNullOrEmpty(text) && List != null)
						{
							string value = SPRequestParameterUtility.GetValue<string>(m_context.Request, "Title");
							if (!string.IsNullOrEmpty(value) && (FormContext.FormMode == SPControlMode.Display || FormContext.FormMode == SPControlMode.Edit))
							{
								SPListItemCollection itemsByTitle = List.GetItemsByTitle(value, 1u, QueryStringRootFolderUrl, cacheRowsetAndId: false);
								if (itemsByTitle.Count >= 1)
								{
									SPListItem sPListItem = itemsByTitle[0];
									text = Convert.ToString(sPListItem.ID, CultureInfo.InvariantCulture);
								}
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							m_bInstanceitem = SPUtility.IsInstanceID(text);
							if (m_bInstanceitem)
							{
								m_InstanceitemId = SPUtility.GetID(text, SPUtility.SPItemIdType.RecurrenceInstanceId);
							}
							m_bExceptionitem = SPUtility.IsExceptionID(text);
							if (m_bExceptionitem)
							{
								m_InstanceitemId = text;
							}
							try
							{
								text = SPUtility.GetID(text);
							}
							catch (ArgumentException)
							{
								ItemId = 0;
							}
							int result2 = 0;
							if (int.TryParse(text, out result2))
							{
								ItemId = result2;
							}
							else
							{
								ItemId = 0;
							}
						}
					}
					if (!m_itemId.HasValue && ListId != Guid.Empty && List is SPDocumentLibrary)
					{
						if (m_isPageItemIdSet)
						{
							ItemId = m_pageItemId;
						}
						else
						{
							try
							{
								m_item = Web.GetItem(SPUtility.GetPageUrlPath(m_context), true, FormContext.FormMode == SPControlMode.Display, false);
							}
							catch (SPException)
							{
								m_item = null;
							}
							int pageItemId = (ItemId = ((m_item != null) ? m_item.ID : 0));
							PageItemId = pageItemId;
						}
					}
					if (!m_itemId.HasValue)
					{
						ItemId = 0;
					}
				}
			}
			return m_itemId.Value;
		}
		set
		{
			if (value <= 0 || FormContext.FormMode == SPControlMode.New)
			{
				m_itemId = 0;
			}
			else
			{
				m_itemId = value;
			}
			m_strItemId = null;
		}
	}

	public string ItemIdAsString
	{
		get
		{
			return m_strItemId;
		}
		set
		{
			m_strItemId = value;
			m_itemId = null;
		}
	}

	internal string PeekDisplayName => m_DisplayName;

	public string ListItemDisplayName
	{
		get
		{
			if (m_DisplayName == null)
			{
				if (Item is SPListItem sPListItem)
				{
					m_DisplayName = sPListItem.DisplayName;
				}
				else
				{
					m_DisplayName = string.Empty;
				}
			}
			return m_DisplayName;
		}
		set
		{
			m_DisplayName = value;
		}
	}

	[PoundPercentUnsafe(ID = "3bc1c7e2-0ef8-448f-a6e4-96a7ff8bc507", AlternateNotImplemented = true)]
	public string ListItemServerRelativeUrl
	{
		get
		{
			if (m_ListItemServerRelativeUrl == null)
			{
				if (ListItem == null)
				{
					return null;
				}
				object value = ListItem.GetValue("FileRef", bThrowException: false);
				if (value == null)
				{
					return null;
				}
				m_ListItemServerRelativeUrl = value.ToString();
			}
			return m_ListItemServerRelativeUrl;
		}
		set
		{
			m_ListItemServerRelativeUrl = value;
		}
	}

	internal int PageItemId
	{
		get
		{
			return m_pageItemId;
		}
		set
		{
			m_pageItemId = value;
			m_isPageItemIdSet = true;
		}
	}

	internal SPBasePermissions? PageBasePermissions
	{
		get
		{
			if (ContextPageInfo == null)
			{
				return null;
			}
			return ContextPageInfo.BasePermissions;
		}
	}

	public SPContextPageInfo ContextPageInfo { get; internal set; }

	internal int ItemVersion
	{
		get
		{
			if (!m_isItemVersionSet)
			{
				if (FormContext.FormMode != SPControlMode.New)
				{
					string value;
					if (FormContext.FormMode != SPControlMode.Invalid)
					{
						value = SPRequestParameterUtility.GetValue<string>(m_context.Request, "VersionNo");
						if (string.IsNullOrEmpty(value))
						{
							value = SPRequestParameterUtility.GetValue<string>(m_context.Request, "PageVersion");
						}
					}
					else
					{
						value = SPRequestParameterUtility.GetValue<string>(m_context.Request, "PageVersion");
					}
					int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out m_itemVersion);
					if (m_itemVersion <= 0)
					{
						m_itemVersion = 0;
					}
				}
				m_isItemVersionSet = true;
			}
			return m_itemVersion;
		}
	}

	internal bool IsCurrentItemVersion
	{
		get
		{
			if (!m_isCurrentItemVersionSet)
			{
				m_isCurrentItemVersion = ListItem == null || ItemVersion == 0 || (int)ListItem["_UIVersion"] == ItemVersion;
				m_isCurrentItemVersionSet = true;
			}
			return m_isCurrentItemVersion;
		}
	}

	public SPFileLevel FileLevel
	{
		get
		{
			if (!m_bFileLevelSet)
			{
				if (IsSPContextCurrent && m_context != null)
				{
					SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(m_context, allowCreate: false);
					if (requestData != null && requestData.RequestedFile != null)
					{
						m_currentFileLevel = requestData.RequestedFile.Level;
					}
				}
				m_bFileLevelSet = true;
			}
			return m_currentFileLevel;
		}
	}

	internal SPPageComponent CurrentPageComponent
	{
		get
		{
			return m_cpc;
		}
		set
		{
			if (m_cpc != null)
			{
				m_cpcNumber++;
			}
			m_cpc = value;
			m_cpc.RenderContext = this;
		}
	}

	internal static bool IsPageDoclibItem
	{
		get
		{
			SPContext current = Current;
			if (current != null)
			{
				return current.PageItemId != 0;
			}
			return false;
		}
	}

	internal static bool IsListViewOrListFormPageApproximately
	{
		get
		{
			SPContext sPContext = null;
			if (Current != null)
			{
				sPContext = (Current.HasRemoteContext ? Current.GetRemoteContext() : Current);
			}
			return sPContext?.IsListViewOrListFormPage ?? false;
		}
	}

	private bool IsListViewOrListFormPage
	{
		get
		{
			if (!m_isListViewOrListFormPage.HasValue)
			{
				bool value = false;
				try
				{
					if (ContextPageInfo != null && ContextPageInfo.ItemId == 0 && ContextPageInfo.ListId != Guid.Empty && (FormContext.FormMode != SPControlMode.Invalid || ViewContext.View != null))
					{
						value = true;
					}
				}
				catch (ArgumentException)
				{
				}
				m_isListViewOrListFormPage = value;
			}
			return m_isListViewOrListFormPage.Value;
		}
	}

	internal ICollection<CssRegistrationRecord> CssReferences
	{
		get
		{
			List<CssRegistrationRecord> list = null;
			if (m_css != null)
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					m_css.Sort(BasicCssComparison);
				}
				if (list == null)
				{
					list = new List<CssRegistrationRecord>(m_css.Count);
				}
				list.AddRange(m_css);
			}
			if (m_orderedCss != null)
			{
				m_orderedCss = SPUtility.OrderCss(m_orderedCss);
				if (list == null)
				{
					list = new List<CssRegistrationRecord>(m_orderedCss.Count);
				}
				list.AddRange(m_orderedCss);
			}
			return list;
		}
	}

	public string RecurrenceID
	{
		get
		{
			if (m_itemId.HasValue || m_bInstanceitem || m_bExceptionitem)
			{
				return m_InstanceitemId;
			}
			_ = ItemId;
			return m_InstanceitemId;
		}
	}

	public SPItem Item
	{
		get
		{
			if (m_item == null && List != null)
			{
				currentItemRenderedFromCurrentMetainfo = false;
				bool flag = FormContext.FormMode == SPControlMode.New || (m_isDesignTime && ItemId == 0) || (FormContext.FormMode != SPControlMode.Invalid && ItemId == 0);
				if (List.HasExternalDataSource)
				{
					string value = SPRequestParameterUtility.GetValue<string>(m_context.Request, "ID");
					if (!string.IsNullOrEmpty(value))
					{
						value = SPHttpUtility.UrlKeyValueDecode(value);
						SPListItemCollection items = List.GetItems(SPQuery.TrivialQueryExternalList);
						SPListItem listItemByBdcIdentity = List.DataSource.GetListItemByBdcIdentity(items, value);
						m_item = listItemByBdcIdentity;
					}
					else if (flag)
					{
						m_item = List.AddItem();
					}
				}
				else if (flag)
				{
					SPListItemCollection items2 = List.GetItems(SPQuery.TrivialQuery);
					SPFileSystemObjectType underlyingObjectType = ((FormContext.IsFolder || FormContext.FormMode != SPControlMode.New) ? SPFileSystemObjectType.Folder : SPFileSystemObjectType.File);
					m_item = items2.Add(SPResourcePath.FromDecodedUrlUnsafe(RootFolderUrl), underlyingObjectType, null);
				}
				else
				{
					if (ItemId == 0)
					{
						return null;
					}
					if (m_item == null)
					{
						if (m_bInstanceitem || m_bExceptionitem)
						{
							m_item = CalendarInstanceQuery.Retrieve(List, m_InstanceitemId);
						}
						else if (m_file == null)
						{
							try
							{
								GettingItemFromContextItem = true;
								m_item = List.GetItemById(ItemId.ToString(CultureInfo.InvariantCulture), ItemId, QueryStringRootFolderUrl, FormContext.FormMode == SPControlMode.Display || FormContext.FormMode == SPControlMode.Edit, RenderingFromMetainfo ? List.Fields.GetViewFieldsForContextualListItem() : null, bDatesInUtc: false, true);
								currentItemRenderedFromCurrentMetainfo = RenderingFromMetainfo;
								if (m_item is SPListItem sPListItem)
								{
									sPListItem.IsItemFromContext = true;
								}
							}
							catch (ArgumentException innerEx)
							{
								if (Current != null && Current.IsDesignTime)
								{
									return null;
								}
								if (List.ID == Web.UserInfoListId)
								{
									throw new SPException(SPResource.GetString("CannotFindUser"), innerEx);
								}
								string text = SPAlternateUrl.ContextUri.ToString();
								throw new SPException(SPResource.GetString("ItemAtUrlDoesNotExist", text), innerEx);
							}
							finally
							{
								GettingItemFromContextItem = false;
							}
						}
					}
				}
			}
			return m_item;
		}
	}

	public SPListItem ListItem
	{
		get
		{
			if (Item is SPListItem result)
			{
				return result;
			}
			return null;
		}
	}

	public SPListItemVersion ListItemVersion
	{
		get
		{
			if (m_listItemVersion == null && List != null && Item is SPListItem && ItemVersion > 0)
			{
				m_listItemVersion = ListItem.Versions.GetVersionFromID(ItemVersion);
			}
			return m_listItemVersion;
		}
	}

	public SPFile File
	{
		get
		{
			if (ListItem != null && m_file == null)
			{
				m_file = ListItem.File;
			}
			return m_file;
		}
	}

	internal IList<SPContentType> ContentTypes
	{
		get
		{
			if (m_contentTypes == null)
			{
				IList<SPContentType> list = new List<SPContentType>();
				SPFolder folder = Web.GetFolder(FormContext.RootFolderUrl);
				if (folder.ParentListId != Guid.Empty)
				{
					IList<SPContentType> contentTypeOrder = folder.ContentTypeOrder;
					if (FormContext.IsFolder)
					{
						foreach (SPContentType item in contentTypeOrder)
						{
							if (item.Id.IsFolder)
							{
								list.Add(item);
							}
						}
						foreach (SPContentType contentType in List.ContentTypes)
						{
							if (contentType.Id.Parent == SPBuiltInContentTypeId.Folder)
							{
								list.Add(contentType);
								break;
							}
						}
					}
					else
					{
						foreach (SPContentType item2 in contentTypeOrder)
						{
							if (!item2.Id.IsFolder)
							{
								list.Add(item2);
							}
						}
					}
				}
				if (OldContentType != null && (FormContext.FormMode == SPControlMode.Edit || FormContext.FormMode == SPControlMode.Display))
				{
					AddContentType(list, OldContentType);
				}
				SPContentType contentTypeThroughQueryString = GetContentTypeThroughQueryString(null);
				if (contentTypeThroughQueryString != null)
				{
					AddContentType(list, contentTypeThroughQueryString);
				}
				m_contentTypes = list;
			}
			return m_contentTypes;
		}
	}

	private SPContentType OldContentType
	{
		get
		{
			if (m_oldCt != null)
			{
				return m_oldCt;
			}
			if (FormContext.FormMode != SPControlMode.Edit && FormContext.FormMode != SPControlMode.Display)
			{
				return null;
			}
			if (Item is SPListItem)
			{
				object obj = null;
				try
				{
					if (IsCurrentItemVersion)
					{
						obj = ListItem.GetValue("ContentTypeId", bThrowException: false);
					}
					else if (ListItemVersion != null)
					{
						obj = ListItemVersion["ContentTypeId"];
					}
				}
				catch (ArgumentException)
				{
				}
				if (obj != null)
				{
					SPContentTypeId id = (SPContentTypeId)obj;
					m_oldCt = List.ContentTypes[id];
				}
			}
			return m_oldCt;
		}
	}

	public bool ContentTypeSetInQueryString
	{
		get
		{
			return m_contentTypeSetInQueryString;
		}
		set
		{
			m_contentTypeSetInQueryString = value;
		}
	}

	internal SPContentType ContentType => ContentTypeInternal(null);

	internal bool IsContentTypeCached => m_ct != null;

	internal bool IsListItemCached
	{
		get
		{
			if (m_item is SPListItem { IsItemDirty: false })
			{
				return true;
			}
			return false;
		}
	}

	public SPFieldCollection Fields
	{
		get
		{
			if (Item != null && !(Item is SPListItem) && !m_isDesignTime && !m_hasDesignTimeContentType)
			{
				return Item.Fields;
			}
			SPContentType sPContentType = null;
			if (m_bLoadContentTypes || (m_isDesignTime && m_hasDesignTimeContentType))
			{
				sPContentType = ContentType;
			}
			if (sPContentType != null)
			{
				return sPContentType.Fields;
			}
			if (Item != null)
			{
				return Item.Fields;
			}
			return null;
		}
	}

	public bool LoadContentTypes
	{
		get
		{
			return m_bLoadContentTypes;
		}
		set
		{
			m_bLoadContentTypes = value;
		}
	}

	internal string QueryStringIdUrl => SPRequestParameterUtility.GetValue<string>(HttpRequestContext.Request, "id");

	[PoundPercentUnsafe(ID = "6c8a13aa-3755-4381-9241-02d009a462dd", AlternateNotImplemented = true)]
	internal string QueryStringRootFolderUrl
	{
		get
		{
			if (m_queryRootFolderUrl == null)
			{
				m_queryRootFolderUrl = GetRootFolderUrlFromContext(HttpRequestContext);
			}
			return m_queryRootFolderUrl;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && (value.StartsWith("/") || SPUtility.IsAbsoluteUrl(value)))
			{
				m_queryRootFolderUrl = value;
			}
			else
			{
				m_queryRootFolderUrl = string.Empty;
			}
		}
	}

	[PoundPercentUnsafe(ID = "1a4ba7ef-e024-42c9-a14b-b687421067c6", AlternateNotImplemented = true)]
	internal string AbsolutePageUrl => m_pageUrl;

	internal bool ForceUpdateViews { get; set; }

	internal bool InSavePostBack
	{
		get
		{
			return m_bInSavePostBack;
		}
		set
		{
			m_bInSavePostBack = value;
		}
	}

	internal string FormTemplate
	{
		get
		{
			return m_formTemplate;
		}
		set
		{
			m_formTemplate = value;
		}
	}

	[PoundPercentUnsafe(ID = "22b2eb0f-e7c2-4cdd-883e-009263f179e6", AlternateNotImplemented = false)]
	public string RootFolderUrl
	{
		get
		{
			if (!m_rootFolderUrlInitialized)
			{
				m_rootFolderUrl = QueryStringRootFolderUrl;
				if (List != null)
				{
					if (string.IsNullOrEmpty(m_rootFolderUrl))
					{
						if (HttpContext.Current != null)
						{
							m_rootFolderUrl = (string)HttpContext.Current.Items["mws-rootfolder-" + List.ID.ToString("D")];
						}
						if (string.IsNullOrEmpty(m_rootFolderUrl))
						{
							m_rootFolderUrl = List.RootFolderUrl;
						}
					}
					else
					{
						string text = m_rootFolderUrl;
						if (SPUtility.IsAbsoluteUrl(m_rootFolderUrl))
						{
							try
							{
								Uri uri = new Uri(m_rootFolderUrl);
								text = SPHttpUtility.UrlPathDecode(uri.AbsolutePath, allowHashParameter: true);
							}
							catch
							{
							}
						}
						if (!text.StartsWith(List.RootFolderUrl, StringComparison.OrdinalIgnoreCase))
						{
							m_rootFolderUrl = List.RootFolderUrl;
						}
						else
						{
							m_rootFolderUrl = text;
						}
					}
				}
				m_rootFolderUrlInitialized = true;
			}
			return m_rootFolderUrl;
		}
	}

	internal SPResourcePath RootFolderPath
	{
		get
		{
			if (SPKillSwitch.IsActivated(s_guidUseSPResourcePath, "09/08/2016", "SPContext.UseSPResourcePath"))
			{
				return SPResourcePath.FromNonCanonicalUrl(RootFolderUrl);
			}
			return SPResourcePath.FromDecodedUrlUnsafe(RootFolderUrl);
		}
	}

	public SPViewContext ViewContext
	{
		get
		{
			if (m_viewContext == null)
			{
				m_viewContext = new SPViewContext(this);
			}
			return m_viewContext;
		}
	}

	public SPFormContext FormContext
	{
		get
		{
			if (m_formContext == null)
			{
				m_formContext = new SPFormContext(this);
			}
			return m_formContext;
		}
	}

	public SPMobileContext MobileContext
	{
		get
		{
			if (m_mobileContext == null)
			{
				m_mobileContext = new SPMobileContext(this);
			}
			return m_mobileContext;
		}
	}

	internal bool IsWebWelcomePage
	{
		get
		{
			if (ContextPageInfo == null)
			{
				return false;
			}
			return ContextPageInfo.IsWebWelcomePage;
		}
	}

	internal HashSet<SPDemotedFieldKey> CTFieldRefs
	{
		get
		{
			return m_ctFieldRefs;
		}
		set
		{
			m_ctFieldRefs = value;
		}
	}

	internal IDictionary<string, SPWeb> ScopeWebs
	{
		get
		{
			if (m_dictScopeWebs == null)
			{
				m_dictScopeWebs = new Dictionary<string, SPWeb>();
			}
			return m_dictScopeWebs;
		}
	}

	internal IDictionary<SPDemotedFieldKey, object> ItemFromPage
	{
		get
		{
			if (m_dictItemFromPage == null)
			{
				m_dictItemFromPage = new Dictionary<SPDemotedFieldKey, object>();
			}
			return m_dictItemFromPage;
		}
	}

	private bool RenderingFromMetainfo
	{
		get
		{
			return m_RenderingFromMetainfo;
		}
		set
		{
			m_RenderingFromMetainfo = value;
		}
	}

	public static bool RenderingFromCurrentMetainfo
	{
		get
		{
			try
			{
				if (SPSecurity.ImpersonatingSelf || SPSecurity.RunAsUserInProgress)
				{
					return false;
				}
				return Current != null && Current.RenderingFromMetainfo;
			}
			catch
			{
				return false;
			}
		}
		set
		{
			try
			{
				if (Current != null)
				{
					Current.RenderingFromMetainfo = value;
				}
			}
			catch
			{
			}
		}
	}

	internal static bool CurrentItemRenderedFromCurrentMetainfo
	{
		get
		{
			if (Current != null)
			{
				if (Current.m_item == null)
				{
					return RenderingFromCurrentMetainfo;
				}
				return Current.currentItemRenderedFromCurrentMetainfo;
			}
			return false;
		}
	}

	private bool GettingItemFromContextItem
	{
		get
		{
			return m_GettingItemFromContextItem;
		}
		set
		{
			m_GettingItemFromContextItem = value;
		}
	}

	internal static bool GettingItemFromCurrentContextItem
	{
		get
		{
			try
			{
				if (SPSecurity.ImpersonatingSelf || SPSecurity.RunAsUserInProgress)
				{
					return false;
				}
				return Current?.GettingItemFromContextItem ?? false;
			}
			catch
			{
				return false;
			}
		}
		set
		{
			try
			{
				SPContext current = Current;
				if (current != null)
				{
					current.GettingItemFromContextItem = value;
				}
			}
			catch
			{
			}
		}
	}

	public GetCachedField FieldControlCacheGetCallback
	{
		get
		{
			return m_cachedFieldGet;
		}
		set
		{
			m_cachedFieldGet = value;
		}
	}

	public SetCachedField FieldControlCacheSetCallback
	{
		get
		{
			return m_cachedFieldSet;
		}
		set
		{
			m_cachedFieldSet = value;
		}
	}

	public bool UseDefaultCachePolicy
	{
		get
		{
			return SPRequestModule.IsUsingDefaultCachePolicy(m_context);
		}
		set
		{
			SPRequestModule.SetUseDefaultCachePolicy(m_context, value);
		}
	}

	private bool IsSPContextCurrent
	{
		get
		{
			if (m_context != null)
			{
				return this == m_context.Items["DefaultSPContext"];
			}
			return false;
		}
	}

	[ClientCallableMethod]
	public SPContext GetRemoteContext()
	{
		SPContext sPContext = null;
		if (HttpContext.Current.Items.Contains("remoteContextEntry"))
		{
			return HttpContext.Current.Items["remoteContextEntry"] as SPContext;
		}
		string groupSiteUrl = null;
		Guid groupId = Guid.Empty;
		SPSite site = null;
		SPWeb web = null;
		bool flag = false;
		bool flag2 = false;
		Exception ex = null;
		Guid remoteSiteId = Guid.Empty;
		Guid remoteWebId = Guid.Empty;
		Guid remoteFolderId = Guid.Empty;
		try
		{
			flag = SPUtility.TryParseMountPointQueryStringParametersCheckSecurity(out remoteSiteId, out remoteWebId, out remoteFolderId, bThrow: true);
			if (!flag)
			{
				flag2 = SPUtility.TryParseGroupDocLibQueryStringParametersCheckSecurity(out groupSiteUrl, out groupId);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		string text = ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query);
		if (flag || flag2 || ex != null)
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPContext.GetRemoteContext", TaggingUtilities.ReserveTag(6046301u), TaggingUtilities.ReserveTag(6046302u), TaggingUtilities.ReserveTag(6046303u)))
			{
				try
				{
					if (ex != null)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046304u), ex);
					}
					else if (flag)
					{
						sPContext = CreateRemoteContextForMountedFolder(remoteSiteId, remoteWebId, remoteFolderId, out site, out web, sPReliabilityMonitor, text);
					}
				}
				catch (Exception ex3)
				{
					string message = string.Format(CultureInfo.InvariantCulture, "SPContext.GetRemoteContext: exception thrown. Parameters:({0}). e:({1})", new object[2] { text, ex3 });
					sPReliabilityMonitor.UnexpectedFailure(message);
				}
			}
			if (sPContext != null)
			{
				RegisterForDisposal(web);
				RegisterForDisposal(site);
			}
			else
			{
				web?.Dispose();
				site?.Dispose();
			}
		}
		HttpContext.Current.Items.Add("remoteContextEntry", sPContext);
		return sPContext;
	}

	private SPContext CreateRemoteContextForMountedFolder(Guid remoteSiteId, Guid remoteWebId, Guid remoteFolderId, out SPSite site, out SPWeb web, SPReliabilityMonitor monitor, string paramsString)
	{
		SPContext result = null;
		site = new SPSite(remoteSiteId);
		web = site.OpenWeb(remoteWebId);
		if (remoteFolderId == Guid.Empty)
		{
			result = new SPContext(HttpContext.Current, 0, Guid.Empty, web);
			monitor.Success();
		}
		else
		{
			SPFolder folder = web.GetFolder(remoteFolderId);
			if (folder != null && folder.Exists)
			{
				result = CreateRemoteContextInFolder(web, folder, monitor, paramsString);
			}
			else
			{
				string message = string.Format(CultureInfo.InvariantCulture, "SPContext.GetRemoteContext: remote folder does not exist. Parameters:({0})", new object[1] { paramsString });
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(6046306u), message);
			}
		}
		return result;
	}

	private SPContext CreateRemoteContextInFolder(SPWeb web, SPFolder folder, SPReliabilityMonitor monitor, string paramsString)
	{
		SPContext sPContext = null;
		SPList documentLibrary = folder.DocumentLibrary;
		if (documentLibrary != null)
		{
			SPContextPageInfo sPContextPageInfo = new SPContextPageInfo();
			sPContextPageInfo.ItemId = 0;
			sPContextPageInfo.ListId = documentLibrary.ID;
			sPContext = new SPContext(HttpContext.Current, folder.Item, web);
			sPContext.m_list = documentLibrary;
			sPContext.ViewContext.View = documentLibrary.DefaultView;
			sPContext.ContextPageInfo = sPContextPageInfo;
			if (folder.Item == null)
			{
				sPContext.m_forceInvalidItemId = true;
			}
			monitor.Success();
		}
		else
		{
			string message = string.Format(CultureInfo.InvariantCulture, "SPContext.GetRemoteContext: remote folder is not in a document library. Parameters:({0})", new object[1] { paramsString });
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046305u), message);
		}
		return sPContext;
	}

	private int BasicCssComparison(CssRegistrationRecord x, CssRegistrationRecord y)
	{
		string text = x.CssReference;
		int num = text.LastIndexOf('/');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		string text2 = y.CssReference;
		num = text2.LastIndexOf('/');
		if (num >= 0)
		{
			text2 = text2.Substring(num + 1);
		}
		return string.Compare(text, text2, StringComparison.InvariantCulture);
	}

	private int OrderedCssComparison(CssRegistrationRecord x, CssRegistrationRecord y)
	{
		if (Array.Exists(x.After, (string afterReference) => string.Compare(afterReference, y.CssReference, StringComparison.InvariantCulture) == 0))
		{
			return 1;
		}
		if (Array.Exists(y.After, (string afterReference) => string.Compare(afterReference, x.CssReference, StringComparison.InvariantCulture) == 0))
		{
			return -1;
		}
		return 0;
	}

	internal void RegisterCssReference(Control ctrl, CssRegistrationRecord cssRef)
	{
		if (string.IsNullOrEmpty(cssRef.CssReference))
		{
			return;
		}
		if (cssRef.CssReference == "default")
		{
			cssRef.EnableTheming = false;
		}
		List<CssRegistrationRecord> list = null;
		if (cssRef.After != null)
		{
			if (m_orderedCss == null)
			{
				m_orderedCss = new List<CssRegistrationRecord>(1);
			}
			list = m_orderedCss;
		}
		else
		{
			if (m_css == null)
			{
				m_css = new List<CssRegistrationRecord>(1);
			}
			list = m_css;
		}
		if (Web.UIVersion == 4 && cssRef.CssReference.ToUpperInvariant() == "CORE.CSS")
		{
			cssRef = new CssRegistrationRecord(ctrl, "corev4.css");
		}
		CssRegistrationRecord cssRegistrationRecord = list.Find((CssRegistrationRecord rec) => rec.Equals(cssRef));
		if (cssRegistrationRecord == null)
		{
			list.Add(cssRef);
		}
		else if (!cssRef.bDelayLoad && cssRegistrationRecord.bDelayLoad)
		{
			cssRegistrationRecord.bDelayLoad = false;
		}
	}

	internal bool IsValidFormPageForRelationships(bool bNewFormIsValid)
	{
		bool result = true;
		if (List == null || (List != null && FormContext == null) || (List != null && FormContext != null && ((!bNewFormIsValid && FormContext.FormMode == SPControlMode.New) || FormContext.FormMode == SPControlMode.Invalid || PageItemId > 0)))
		{
			result = false;
		}
		return result;
	}

	internal bool ShouldRegisterRelationshipsPageComponentOnPage(Page page)
	{
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
		bool flag = IsValidFormPageForRelationships(bNewFormIsValid: false);
		if (Web != null && Web.UIVersion >= 4 && sPWebPartManager != null && sPWebPartManager.InDesignMode && flag)
		{
			return true;
		}
		return false;
	}

	internal bool ShowRibbon(Page page)
	{
		bool flag = true;
		bool flag2 = true;
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
		if (List != null && ((List.BaseTemplate == SPListTemplateType.PictureLibrary && Web.UIVersion < 15) || (List.BaseTemplate == SPListTemplateType.Survey && (sPWebPartManager == null || !sPWebPartManager.InDesignMode))))
		{
			flag2 = false;
		}
		if (Web != null && Web.UIVersion >= 4 && page is WebPartPage && flag && (flag2 || List == null))
		{
			return true;
		}
		return false;
	}

	private static void AddContentType(IList<SPContentType> ctsResult, SPContentType ctToAdd)
	{
		bool flag = false;
		foreach (SPContentType item in ctsResult)
		{
			if (item.Id == ctToAdd.Id)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ctsResult.Add(ctToAdd);
		}
	}

	internal SPContentType GetContentTypeThroughQueryString(string strIdx)
	{
		if (strIdx == null)
		{
			strIdx = SPRequestParameterUtility.GetValue<string>(m_context.Request, "ContentTypeId");
		}
		if (strIdx == null)
		{
			return null;
		}
		try
		{
			if (strIdx.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
			{
				SPContentTypeId sPContentTypeId = new SPContentTypeId(strIdx);
				SPContentType sPContentType = List.ContentTypes[sPContentTypeId];
				if (sPContentType != null)
				{
					return sPContentType;
				}
				return List.ContentTypes[List.ContentTypes.BestMatch(sPContentTypeId)];
			}
			int index = int.Parse(strIdx, SPCodeReader.FormatProvider);
			return List.ContentTypes[index];
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		return null;
	}

	internal SPContentType ContentTypeInternal(string contentTypeId)
	{
		if (m_ct != null)
		{
			return m_ct;
		}
		if (Item is SPListItem)
		{
			if (FormContext.FormMode == SPControlMode.Display)
			{
				m_ct = OldContentType;
			}
			else
			{
				m_ct = GetContentTypeThroughQueryString(contentTypeId);
				if (m_ct != null)
				{
					m_contentTypeSetInQueryString = true;
				}
				else if (FormContext.FormMode == SPControlMode.Edit)
				{
					m_ct = OldContentType;
				}
				else if (FormContext.IsFolder)
				{
					foreach (SPContentType contentType in ContentTypes)
					{
						if (contentType.Id.Parent == SPBuiltInContentTypeId.Folder)
						{
							m_ct = contentType;
							break;
						}
					}
					if (m_ct == null)
					{
						foreach (SPContentType contentType2 in ContentTypes)
						{
							if (contentType2.Id.IsFolder)
							{
								m_ct = contentType2;
								break;
							}
						}
					}
				}
			}
		}
		if (m_ct == null && ContentTypes.Count > 0)
		{
			m_ct = ContentTypes[0];
		}
		return m_ct;
	}

	internal static string GetRootFolderUrlFromContext(HttpContext context)
	{
		string text = null;
		if (context != null)
		{
			text = SPRequestParameterUtility.GetValue<string>(context.Request, "RootFolder");
		}
		if (!string.IsNullOrEmpty(text) && (text.StartsWith("/") || SPUtility.IsAbsoluteUrl(text)))
		{
			return text;
		}
		return string.Empty;
	}

	public bool GetValueFromPageData(string strKey, out object objValue)
	{
		SPDemotedFieldKey sPDemotedFieldKey = new SPDemotedFieldKey(strKey);
		if (CTFieldRefs == null || !CTFieldRefs.Contains(sPDemotedFieldKey))
		{
			objValue = null;
			return false;
		}
		ItemFromPage.TryGetValue(sPDemotedFieldKey, out objValue);
		return true;
	}

	internal SPContext(HttpContext context, int itemId, Guid listId, SPWeb web)
	{
		m_web = web;
		m_context = context;
		if (itemId != 0)
		{
			ItemId = itemId;
		}
		m_listId = listId;
		if (m_listId != Guid.Empty)
		{
			m_isListIdSet = true;
		}
	}

	internal SPContext(HttpContext context, string strItemId, Guid listId, SPWeb web)
	{
		m_web = web;
		m_context = context;
		ItemIdAsString = strItemId;
		m_listId = listId;
		if (m_listId != Guid.Empty)
		{
			m_isListIdSet = true;
		}
	}

	private SPContext(HttpContext context, Guid viewId, Guid listId, SPWeb web)
	{
		m_context = context;
		m_listId = listId;
		if (m_listId != Guid.Empty)
		{
			m_isListIdSet = true;
		}
		m_viewContext = new SPViewContext(this);
		m_viewContext.ViewId = viewId;
		m_web = web;
	}

	private SPContext(HttpContext context, SPItem item, SPWeb web)
	{
		m_context = context;
		m_item = item;
		m_web = web;
	}

	public static SPContext GetContext(HttpContext context)
	{
		if (context == null)
		{
			throw SPUtility.GetStandardArgumentNullException("context");
		}
		SPContext sPContext = (SPContext)context.Items["DefaultSPContext"];
		if (sPContext == null)
		{
			sPContext = new SPContext(context, 0, Guid.Empty, null);
			context.Items["DefaultSPContext"] = sPContext;
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceWithCallStackTag(23967772u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext.GetContext: Creating new SPContext");
			}
			else
			{
				ULS.SendTraceTag(23967773u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPContext.GetContext: Creating new SPContext. Enable Verbose to get callstack");
			}
			string key = DefaultKey(context, null);
			context.Items[key] = sPContext;
		}
		return sPContext;
	}

	public static SPContext GetContext(HttpContext context, int itemId, Guid listId, SPWeb web)
	{
		if (context == null)
		{
			throw SPUtility.GetStandardArgumentNullException("context");
		}
		string text = DefaultKey(context, web);
		string text2 = text;
		if (itemId != 0)
		{
			text2 += itemId.ToString(CultureInfo.InvariantCulture);
		}
		if (listId != Guid.Empty)
		{
			text2 += listId.ToString();
		}
		SPContext sPContext = (SPContext)context.Items[text2];
		if (sPContext != null)
		{
			return sPContext;
		}
		sPContext = GetContext(context);
		if (sPContext != null && sPContext.List != null && (itemId == 0 || itemId == sPContext.ItemId) && (listId == Guid.Empty || listId == sPContext.ListId))
		{
			context.Items[text2] = sPContext;
			return sPContext;
		}
		sPContext = new SPContext(context, itemId, listId, web);
		context.Items[text2] = sPContext;
		return sPContext;
	}

	public static SPContext GetContext(HttpContext context, string itemId, Guid listId, SPWeb web)
	{
		if (context == null)
		{
			throw SPUtility.GetStandardArgumentNullException("context");
		}
		string text = DefaultKey(context, web);
		string text2 = text;
		if (!string.IsNullOrEmpty(itemId))
		{
			text2 += itemId;
		}
		if (listId != Guid.Empty)
		{
			text2 += listId.ToString();
		}
		SPContext sPContext = (SPContext)context.Items[text2];
		if (sPContext != null)
		{
			return sPContext;
		}
		sPContext = GetContext(context);
		if (sPContext != null && sPContext.List != null && (itemId == 0.ToString(CultureInfo.InvariantCulture) || itemId == sPContext.ItemId.ToString(CultureInfo.InvariantCulture) || itemId == sPContext.ItemIdAsString) && (listId == Guid.Empty || listId == sPContext.ListId))
		{
			context.Items[text2] = sPContext;
			return sPContext;
		}
		sPContext = new SPContext(context, itemId, listId, web);
		context.Items[text2] = sPContext;
		return sPContext;
	}

	public static SPContext GetContext(HttpContext context, Guid viewId, Guid listId, SPWeb web)
	{
		if (context == null)
		{
			throw SPUtility.GetStandardArgumentNullException("context");
		}
		string text = DefaultKey(context, web);
		string text2 = text;
		if (viewId != Guid.Empty)
		{
			text2 += viewId.ToString();
		}
		if (listId != Guid.Empty)
		{
			text2 += listId.ToString();
		}
		SPContext sPContext = (SPContext)context.Items[text2];
		if (sPContext != null)
		{
			return sPContext;
		}
		sPContext = new SPContext(context, viewId, listId, web);
		context.Items[text2] = sPContext;
		return sPContext;
	}

	public static SPContext GetContext(HttpContext context, SPItem item, SPWeb web)
	{
		if (context == null || item == null)
		{
			throw SPUtility.GetStandardArgumentNullException("context,item");
		}
		if (item is SPListItem)
		{
			throw new ArgumentException(SPResource.GetString("UsedMethodNotAllowSPListItem"));
		}
		string text = DefaultKey(context, web);
		if (item.ID != 0)
		{
			text += item.ID.ToString(CultureInfo.InvariantCulture);
		}
		if (!(item is SPListItem))
		{
			text += item.GetType().ToString();
			if (item is SPSimpleItem sPSimpleItem)
			{
				text += sPSimpleItem.RequestUniqueId;
			}
		}
		SPContext sPContext = (SPContext)context.Items[text];
		if (sPContext == null)
		{
			sPContext = new SPContext(context, item, web);
			context.Items[text] = sPContext;
		}
		return sPContext;
	}

	public static SPContext GetContext(HttpContext context, int itemId, Type itemType)
	{
		if (context == null)
		{
			throw SPUtility.GetStandardArgumentNullException("context");
		}
		if (itemType == typeof(SPListItem))
		{
			throw new ArgumentException(SPResource.GetString("UsedMethodNotAllowSPListItem"));
		}
		string text = DefaultKey(context, null);
		if (itemId != 0)
		{
			text += itemId.ToString(CultureInfo.InvariantCulture);
		}
		text += itemType.ToString();
		return (SPContext)context.Items[text];
	}

	public static SPContext GetContext(SPWeb web)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		if (web.Context != null)
		{
			return web.Context;
		}
		if (HttpContext.Current != null)
		{
			SPContext context = GetContext(HttpContext.Current);
			if (context.Web != null && context.Web.ID == web.ID && context.Web.CurrentUser != null && context.Web.CurrentUser.ID == web.CurrentUser.ID)
			{
				return context;
			}
			context = null;
		}
		if (web.Context == null)
		{
			SPContext context = new SPContext(null, 0, Guid.Empty, web);
			web.Context = context;
		}
		return web.Context;
	}

	public void CacheWeb(string key, SPWeb web)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		IDictionary<string, SPWeb> dictionary = m_context.Items["SPWebCacheKey"] as IDictionary<string, SPWeb>;
		if (dictionary == null)
		{
			dictionary = (IDictionary<string, SPWeb>)(m_context.Items["SPWebCacheKey"] = new Dictionary<string, SPWeb>());
		}
		if (!dictionary.TryGetValue(key, out var _))
		{
			dictionary[key] = web;
			if (dictionary.Count > 10)
			{
				ULS.SendTraceTag(1708500u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.High, "Tried to cache an excessive number ({0}) of SPWebs on one request.", dictionary.Count);
			}
			return;
		}
		throw new InvalidOperationException("Cannot cache an spweb on a key where there is currently one");
	}

	public bool ClearCachedWeb(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (m_context.Items["SPWebCacheKey"] is IDictionary<string, SPWeb> dictionary)
		{
			return dictionary.Remove(key);
		}
		return false;
	}

	public SPWeb GetCachedWeb(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		if (!(m_context.Items["SPWebCacheKey"] is IDictionary<string, SPWeb> dictionary) || !dictionary.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	internal static bool TryFreeCachedWebs(HttpContext context)
	{
		bool result = false;
		if (context.Items["SPWebCacheKey"] is IDictionary<string, SPWeb> dictionary)
		{
			result = true;
			context.Items.Remove("SPWebCacheKey");
			foreach (KeyValuePair<string, SPWeb> item in dictionary)
			{
				string key = item.Key;
				SPWeb value = item.Value;
				ULS.SendTraceTag(1708501u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Releasing SPRequest with key {0} at the end of the HttpRequest as expected.", key);
				value.Close();
			}
		}
		return result;
	}

	public static bool IsSiteInContextSubscription(string url)
	{
		if (!IsCurrentContextInitialized)
		{
			throw new InvalidOperationException();
		}
		try
		{
			SPSite site = Current.Site;
			bool flag = false;
			if (site != null)
			{
				Guid guid = SPSite.LookupSubscriptionId(url);
				Guid safeSubScriptionId = site.SafeSubScriptionId;
				flag = safeSubScriptionId == guid;
				if (!flag)
				{
					ULS.SendTraceTag(538849555u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, $"Site [Url={url}, Subscription={guid}], Context [Subscription={safeSubScriptionId}]");
				}
			}
			return flag;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(538981443u, ULSCat.msoulscat_WSS_SiteSubscription, ex);
			throw;
		}
	}

	internal void RegisterForDisposal(IDisposable obj)
	{
		IList<IDisposable> list = m_context.Items["strDisposalQueue"] as IList<IDisposable>;
		if (list == null)
		{
			list = (IList<IDisposable>)(m_context.Items["strDisposalQueue"] = new List<IDisposable>());
		}
		list.Add(obj);
	}

	internal static bool DisposeDisposableObjects(HttpContext context)
	{
		IList<IDisposable> list = context.Items["strDisposalQueue"] as IList<IDisposable>;
		bool result = false;
		if (list != null)
		{
			foreach (IDisposable item in list)
			{
				try
				{
					item.Dispose();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6046307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "DisposeDisposableObjects threw an exception disposing of an object: {0}", ex);
				}
				result = true;
			}
			list.Clear();
			context.Items["strDisposalQueue"] = null;
		}
		return result;
	}

	public void SetDesignTimeOnContext()
	{
		SetDesignTimeContext(Web, null, isRemoteAuthoringTime: false);
	}

	public static void UpdateAfterUrlRewrite()
	{
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException(SPResource.GetString("UpdateAfterUrlRewriteNoContext"));
		}
		if (HttpContext.Current.CurrentNotification == RequestNotification.AuthenticateRequest || HttpContext.Current.CurrentNotification == RequestNotification.AuthorizeRequest)
		{
			SPAlternateUrl.ResetContextUri();
			return;
		}
		throw new InvalidOperationException(SPResource.GetString("UpdateAfterUrlRewriteIncorrectStage", HttpContext.Current.CurrentNotification));
	}

	internal void SetDesignTimeContext(SPWeb web, string pageUrl)
	{
		SetDesignTimeContext(web, pageUrl, isRemoteAuthoringTime: false);
	}

	internal void SetDesignTimeContext(SPWeb web, string pageUrl, bool isRemoteAuthoringTime)
	{
		m_isDesignTime = true;
		if (isRemoteAuthoringTime)
		{
			m_isRemoteAuthoringTime = true;
		}
		m_web = web;
		if (!string.IsNullOrEmpty(pageUrl) && !SPUtility.StsCompareStrings(pageUrl, m_pageUrl))
		{
			int typeOfObject = -1;
			int mondoProcHint = 59;
			SPResourcePath path = SPResourcePath.FromNonCanonicalUrl(pageUrl);
			m_web.GetMetadataForUrl(pageUrl, path, mondoProcHint, out m_listId, out var itemId, out typeOfObject, out var _);
			ItemId = itemId;
			m_pageUrl = pageUrl;
			m_item = null;
			m_listInited = false;
			m_list = null;
		}
		SPListItem listItem = ListItem;
		if (listItem == null)
		{
			return;
		}
		object obj = null;
		try
		{
			obj = ListItem.GetValue("PublishingAssociatedContentType", bThrowException: false);
		}
		catch (ArgumentException)
		{
		}
		if (obj == null)
		{
			return;
		}
		string text = obj.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = ";#";
		int num = text.IndexOf(text2);
		int num2 = -1;
		if (num >= 0)
		{
			num2 = text.IndexOf(text2, num + text2.Length);
		}
		string text3 = null;
		if (num2 >= 0)
		{
			text3 = text.Substring(num + text2.Length, num2 - num - text2.Length);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			m_oldCt = Site.RootWeb.ContentTypes[text3];
			if (m_oldCt != null)
			{
				m_hasDesignTimeContentType = true;
			}
		}
	}

	internal void UnSetDesignTimeContext()
	{
		m_isDesignTime = false;
		m_isRemoteAuthoringTime = false;
		m_hasDesignTimeContentType = false;
	}

	internal void UpdateContextFromTarget(SPSecurableObject pageTarget)
	{
		if (pageTarget is SPListItem)
		{
			SPListItem sPListItem = (SPListItem)(m_item = (SPListItem)pageTarget);
			ItemId = m_item.ID;
			m_list = sPListItem.ParentList;
			m_listId = m_list.ID;
			m_isListIdSet = true;
			m_listInited = true;
		}
		else if (pageTarget is SPList)
		{
			m_list = (SPList)pageTarget;
			m_listId = m_list.ID;
			m_isListIdSet = true;
			ItemId = 0;
		}
		else if (pageTarget is SPWeb)
		{
			m_web = (SPWeb)pageTarget;
			ItemId = 0;
			if (!m_isListIdSet)
			{
				m_listId = Guid.Empty;
				m_isListIdSet = true;
			}
		}
	}

	public void ResetItem()
	{
		m_item = null;
		m_file = null;
		m_bFileLevelSet = false;
		m_ct = null;
		m_listItemVersion = null;
		m_DisplayName = null;
		m_isCurrentItemVersion = false;
		m_isCurrentItemVersionSet = false;
		m_isItemVersionSet = false;
		m_oldCt = null;
	}

	private static string DefaultKey(HttpContext context, SPWeb web)
	{
		if (web == null)
		{
			web = SPControl.GetContextWeb(context);
		}
		return "HttpHandlerSPListItem" + SPUtility.GetPageUrlPath(context) + ((web != null) ? web.ID.ToString() : string.Empty);
	}

	internal SPSiteMapNode GetCurrentNode(SiteMapProvider provider, SPWeb navigationWeb)
	{
		if (!m_bCurrentNodeInited)
		{
			m_currentNode = navigationWeb.CachedNavigation.GetCurrentNodeByUrl(provider, HttpRequestContext.Request.RawUrl);
			m_bCurrentNodeInited = true;
		}
		return m_currentNode;
	}

	internal static void SetShouldInitThreadCultureWhenContextWebIsInited(HttpContext context)
	{
		if (context != null)
		{
			context.Items["ShouldInitThreadCultureWhenContextWebIsInited"] = true;
		}
	}

	internal static bool GetShouldInitThreadCultureWhenContextWebIsInited(HttpContext context)
	{
		if (context != null)
		{
			object obj = context.Items["ShouldInitThreadCultureWhenContextWebIsInited"];
			if (obj is bool)
			{
				return (bool)obj;
			}
		}
		return false;
	}
}
