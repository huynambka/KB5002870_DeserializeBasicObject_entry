using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "55927360-235B-4ace-9DCF-C574D6E517EA", FactoryType = typeof(PublishingClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public sealed class PublishingWeb
{
	public delegate void ProcessPublishingPage(PublishingPage page);

	internal enum PublishingListType
	{
		Pages,
		Documents,
		Images,
		SiteCollectionImages,
		SiteCollectionDocuments,
		PublishedLinks
	}

	private const string TransformerIdParam = "transformerId";

	internal const string PropNameInheritCustomMasterUrl = "__InheritsCustomMasterUrl";

	internal const string PropNameInheritMasterUrl = "__InheritsMasterUrl";

	internal const string PropNameInheritAlternateCssUrl = "__InheritsAlternateCssUrl";

	internal const string PropNameInheritThemedCssFolderUrl = "__InheritsThemedCssFolderUrl";

	internal const string PropNameInSourceHierarchy = "__InSourceHierarchy";

	private const string VarRootObjectKey = "__VariationRootPublishingSite";

	internal const string MultiValueDelimiter = ";";

	internal const string WebTemplateLcidDelimiter = "-";

	private const string PropNameDefaultImageGallery = "__DefaultImageGallery";

	internal const string PropNamePublishingFeatureActivated = "__PublishingFeatureActivated";

	internal const string PropNamePublishingFeatureMdsDisabled = "__PublishingFeatureMdsDisabled";

	internal const string PropNameAllowedPageLayouts = "__PageLayouts";

	internal const string PropNameAvailableWebTemplates = "__WebTemplates";

	internal const string PropNameInheritAvailableWebTemplates = "__InheritWebTemplates";

	internal const string InheritedPropertyValue = "__inherit";

	internal const string DefaultPropValueAllowedPageLayouts = "";

	internal const string PropNameDefaultPageLayout = "__DefaultPageLayout";

	internal const string DefaultPropValueDefaultPageLayout = "";

	internal const string PropNameNewPageUrlToken = "__NewPageUrlToken";

	internal const string DefaultPropValueNewPageUrlToken = "NewPage";

	internal const string PropNameAllowSpacesInNewPageName = "__AllowSpacesInNewPageName";

	private const string PageLayoutsRootXmlNodeName = "pagelayouts";

	private const string PageLayoutXmlNodeGuidAttribute = "guid";

	private const string PageLayoutXmlNodeName = "layout";

	private const string PageLayoutXmlNodeUrlAttribute = "url";

	internal const string LanguageNeutralLcid = "*";

	internal const string PropNameAnonymousPageCacheProfileId = "__AnonymousPageCacheProfileId";

	internal const string PropNameAuthenticatedPageCacheProfileId = "__AuthenticatedPageCacheProfileId";

	private const string PropNameAnonymousPageCacheProfileUrl = "__AnonymousPageCacheProfileUrl";

	private const string PropNameAuthenticatedPageCacheProfileUrl = "__AuthenticatedPageCacheProfileUrl";

	internal const string PropNamePagesListId = "__PagesListId";

	internal const string PropNameImagesListId = "__ImagesListId";

	private const string PropNameDocumentsListId = "__DocumentsListId";

	internal const string PropNameSiteColImagesListId = "__SiteColImagesListId";

	internal const string PropNameSiteColDocumentsListId = "__SiteColDocumentsListId";

	internal const string PropNameVariationsLabelListId = "_VarLabelsListId";

	internal const string PropNameVariationsRelationshipsListId = "_VarRelationshipsListId";

	internal const string PropNameReusableContentListId = "_ReusableContentListId";

	internal const string PropNameReportsListId = "_SmtReportsListId";

	internal const string PropNamePublishedLinksListId = "_PublishedLinksListId";

	internal const string PagesApprovalWorkflowIdProperty = "__PublishingPagesApprovalWorkflowId";

	internal const string ImagesApprovalWorkflowIdProperty = "__PublishingImagesApprovalWorkflowId";

	internal const string DocumentsApprovalWorkflowIdProperty = "__PublishingDocumentsApprovalWorkflowId";

	internal const string SiteImagesApprovalWorkflowIdProperty = "__PublishingSiteImagesApprovalWorkflowId";

	internal const string SiteDocumentsApprovalWorkflowIdProperty = "__PublishingSiteDocumentsApprovalWorkflowId";

	internal const string PropNameDisplayShowHideRibbonAction = "__DisplayShowHideRibbonActionId";

	internal const string PropNameLockDeviceChannels = "__LockDeviceChannels";

	private ParentWebPool parentWebPool;

	private PublishingWeb parentArea;

	private PortalNavigation navigationSettings;

	private StringCollection variationPublishingWebUrls;

	private bool labelEvaluated;

	private VariationLabel label;

	private bool locationLabelEvaluated;

	private VariationLabel locationLabel;

	private bool isInVariationSourceHierarchyInitialized;

	private bool isInVariationSourceHierarchy;

	private bool isInVariationHierarchyInitialized;

	private bool isInVariationHierarchy;

	private bool isVariationHome;

	private Hashtable allWebProperties;

	private SPWeb currentWeb;

	private SPSite ownedSite;

	private bool ownsCurrentWeb;

	private SPFile defaultPage;

	private SPFolder rootFolder;

	private SPFolder pagesFolder;

	internal bool updateWeb;

	private bool updateRootFolder;

	private bool updatePagesFolder;

	private InheritableStringProperty customMasterUrl;

	private InheritableStringProperty masterUrl;

	private InheritableStringProperty alternateCssUrl;

	private InheritableStringProperty themedCssFolderUrl;

	private SPDocumentLibrary imagesLibrary;

	private SPDocumentLibrary documentsLibrary;

	public bool IsAllowingAllWebTemplates => currentWeb.AllWebTemplatesAllowed;

	public bool IsAllowingAllPageLayouts
	{
		get
		{
			string effectiveAvailablePageLayoutsAsString = GetEffectiveAvailablePageLayoutsAsString();
			return IsPropertyAllowingAll(effectiveAvailablePageLayoutsAsString);
		}
	}

	public bool IsInheritingAvailableWebTemplates => GetIsWebInheritingAvailableWebTemplates(currentWeb);

	public bool IsInheritingAvailablePageLayouts
	{
		get
		{
			string explicitAvailablePageLayoutsAsString = GetExplicitAvailablePageLayoutsAsString(currentWeb);
			return IsPropertyInherited(explicitAvailablePageLayoutsAsString);
		}
	}

	public bool IsInheritingDefaultPageLayout
	{
		get
		{
			string explicitDefaultPageLayoutAsString = GetExplicitDefaultPageLayoutAsString(currentWeb);
			return IsPropertyInherited(explicitDefaultPageLayoutAsString);
		}
	}

	public bool IsInheritingNewPageUrlToken
	{
		get
		{
			string explicitNewPageUrlToken = GetExplicitNewPageUrlToken(currentWeb);
			return IsPropertyInherited(explicitNewPageUrlToken);
		}
	}

	public PageLayout DefaultPageLayout
	{
		get
		{
			string effectiveDefaultPageLayoutAsString = GetEffectiveDefaultPageLayoutAsString();
			if (!string.IsNullOrEmpty(effectiveDefaultPageLayoutAsString))
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(effectiveDefaultPageLayoutAsString);
				XmlNode documentElement = xmlDocument.DocumentElement;
				return CreatePageLayoutFromXmlNode(documentElement);
			}
			return null;
		}
	}

	public string NewPageUrlToken
	{
		get
		{
			string text = GetEffectiveNewPageUrlToken();
			if (string.IsNullOrEmpty(text))
			{
				text = "NewPage";
			}
			return text;
		}
	}

	internal string CanonicalId => PublishingClientObjectFactory.GetCanonicalId(this);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPWeb Web => currentWeb;

	public bool IsRoot => currentWeb.IsRootWeb;

	public Uri Uri => new Uri(currentWeb.Site.MakeFullUrl(currentWeb.ServerRelativeUrl));

	public string Url => currentWeb.Url;

	public string Name
	{
		get
		{
			return currentWeb.Name;
		}
		set
		{
			currentWeb.Name = value;
			updateWeb = true;
		}
	}

	public string Title
	{
		get
		{
			return currentWeb.Title;
		}
		set
		{
			currentWeb.Title = value;
			updateWeb = true;
		}
	}

	public string Description
	{
		get
		{
			return currentWeb.Description;
		}
		set
		{
			currentWeb.Description = value;
			updateWeb = true;
		}
	}

	public SPFile DefaultPage
	{
		get
		{
			EnsureRootFolder();
			if (defaultPage == null)
			{
				string defaultPageUrl = DefaultPageUrl;
				try
				{
					defaultPage = Web.GetFile(defaultPageUrl);
					if (defaultPage != null && !defaultPage.Exists)
					{
						defaultPage = null;
					}
				}
				catch (ArgumentException)
				{
					defaultPage = null;
				}
			}
			return defaultPage;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			CommonUtilities.ConfirmNotNull(value.ParentFolder, "value.ParentFolder");
			CommonUtilities.ConfirmNotNull(value.ParentFolder.ParentWeb, "value.ParentFolder.ParentWeb");
			if (value.ParentFolder.ParentWeb.ID != currentWeb.ID)
			{
				throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorInvalidWelcomePageListItem"), "DefaultPage");
			}
			DefaultPageUrl = value.Url;
			defaultPage = value;
		}
	}

	public PublishingWeb ParentPublishingWeb
	{
		get
		{
			if (parentArea == null)
			{
				SPWeb val = null;
				PublishingWeb publishingWeb = null;
				val = ((parentWebPool == null) ? Store.GetParentWeb(currentWeb) : parentWebPool.GetParentWeb(currentWeb));
				if (val != null)
				{
					publishingWeb = GetPublishingWeb(val);
					publishingWeb.ownsCurrentWeb = true;
				}
				parentArea = publishingWeb;
			}
			return parentArea;
		}
		set
		{
			parentArea = value;
		}
	}

	public SPUser CreatedBy => currentWeb.Author;

	public DateTime CreatedDate => currentWeb.Created;

	public DateTime LastModifiedDate => currentWeb.LastItemModifiedDate;

	public string Audience
	{
		get
		{
			SPFile val = DefaultPage;
			if (PublishingPage.IsPublishingPage(val.Item))
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(val.Item);
				return publishingPage.Audience;
			}
			return string.Empty;
		}
		set
		{
			SPFile val = DefaultPage;
			if (PublishingPage.IsPublishingPage(val.Item))
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(val.Item);
				publishingPage.Audience = value;
			}
		}
	}

	public PortalNavigation Navigation
	{
		get
		{
			if (navigationSettings == null)
			{
				navigationSettings = new PortalNavigation(this);
			}
			return navigationSettings;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.InheritGlobal instead.")]
	public bool InheritGlobalNavigation
	{
		get
		{
			return Navigation.InheritGlobal;
		}
		set
		{
			Navigation.InheritGlobal = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.InheritCurrent instead.")]
	public bool InheritCurrentNavigation
	{
		get
		{
			return Navigation.InheritCurrent;
		}
		set
		{
			Navigation.InheritCurrent = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.ShowSiblings instead.")]
	public bool NavigationShowSiblings
	{
		get
		{
			return Navigation.ShowSiblings;
		}
		set
		{
			Navigation.ShowSiblings = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.OrderingMethod instead.")]
	public OrderingMethod NavigationOrderingMethod
	{
		get
		{
			return Navigation.OrderingMethod;
		}
		set
		{
			Navigation.OrderingMethod = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.AutomaticSortingMethod instead.")]
	public AutomaticSortingMethod NavigationAutomaticSortingMethod
	{
		get
		{
			return Navigation.AutomaticSortingMethod;
		}
		set
		{
			Navigation.AutomaticSortingMethod = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.SortAscending instead.")]
	public bool NavigationSortAscending
	{
		get
		{
			return Navigation.SortAscending;
		}
		set
		{
			Navigation.SortAscending = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.GlobalIncludeSubSites/CurrentIncludeSubSites instead.")]
	public bool IncludeSubSitesInNavigation
	{
		get
		{
			if (Navigation.GlobalIncludeSubSites)
			{
				return Navigation.CurrentIncludeSubSites;
			}
			return false;
		}
		set
		{
			Navigation.GlobalIncludeSubSites = value;
			Navigation.CurrentIncludeSubSites = value;
		}
	}

	[Obsolete("Use PublishingWeb.Navigation.GlobalIncludePages/CurrentIncludePages instead.")]
	public bool IncludePagesInNavigation
	{
		get
		{
			if (Navigation.GlobalIncludePages)
			{
				return Navigation.CurrentIncludePages;
			}
			return false;
		}
		set
		{
			Navigation.GlobalIncludePages = value;
			Navigation.CurrentIncludePages = value;
		}
	}

	public bool IncludeInGlobalNavigation
	{
		get
		{
			bool result = true;
			PublishingWeb publishingWeb = null;
			try
			{
				publishingWeb = ParentPublishingWeb;
				if (publishingWeb != null && !IsRoot && publishingWeb.Navigation.GlobalNavigationExcludes.ContainsKey(Web.ID))
				{
					result = !publishingWeb.Navigation.GlobalNavigationExcludes[Web.ID];
				}
			}
			finally
			{
				publishingWeb?.Close();
			}
			return result;
		}
		set
		{
			if (IsRoot || IncludeInGlobalNavigation == value)
			{
				return;
			}
			PublishingWeb publishingWeb = null;
			try
			{
				publishingWeb = ParentPublishingWeb;
				if (publishingWeb != null)
				{
					if (value)
					{
						publishingWeb.Navigation.IncludeInNavigation(useGlobal: true, Web.ID);
					}
					else
					{
						publishingWeb.Navigation.ExcludeFromNavigation(useGlobal: true, Web.ID);
					}
					publishingWeb.Update();
				}
			}
			finally
			{
				publishingWeb?.Close();
			}
		}
	}

	public bool IncludeInCurrentNavigation
	{
		get
		{
			bool result = true;
			PublishingWeb publishingWeb = null;
			try
			{
				publishingWeb = ParentPublishingWeb;
				if (publishingWeb != null && !IsRoot && publishingWeb.Navigation.CurrentNavigationExcludes.ContainsKey(Web.ID))
				{
					result = !publishingWeb.Navigation.CurrentNavigationExcludes[Web.ID];
				}
			}
			finally
			{
				publishingWeb?.Close();
			}
			return result;
		}
		set
		{
			if (IsRoot || IncludeInCurrentNavigation == value)
			{
				return;
			}
			PublishingWeb publishingWeb = null;
			try
			{
				publishingWeb = ParentPublishingWeb;
				if (publishingWeb != null)
				{
					if (value)
					{
						publishingWeb.Navigation.IncludeInNavigation(useGlobal: false, Web.ID);
					}
					else
					{
						publishingWeb.Navigation.ExcludeFromNavigation(useGlobal: false, Web.ID);
					}
					publishingWeb.Update();
				}
			}
			finally
			{
				publishingWeb?.Close();
			}
		}
	}

	public int AnonymousPageCacheProfileId
	{
		get
		{
			string stringProperty = GetStringProperty("__AnonymousPageCacheProfileUrl", null);
			return CacheProfile.GetCacheProfileIdFromUrl(Web.Site, stringProperty);
		}
		set
		{
			SetStringProperty("__AnonymousPageCacheProfileUrl", CacheProfile.GetCacheProfileUrlFromId(Web.Site, value));
		}
	}

	public int AuthenticatedPageCacheProfileId
	{
		get
		{
			string stringProperty = GetStringProperty("__AuthenticatedPageCacheProfileUrl", null);
			return CacheProfile.GetCacheProfileIdFromUrl(Web.Site, stringProperty);
		}
		set
		{
			SetStringProperty("__AuthenticatedPageCacheProfileUrl", CacheProfile.GetCacheProfileUrlFromId(Web.Site, value));
		}
	}

	public SPList PagesList => GetPublishingListWithCleanup(PublishingListType.Pages);

	public SPDocumentLibrary ImagesLibrary
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			if (imagesLibrary == null)
			{
				imagesLibrary = (SPDocumentLibrary)GetPublishingListWithCleanup(PublishingListType.Images);
			}
			return imagesLibrary;
		}
	}

	public SPDocumentLibrary DocumentsLibrary
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			if (documentsLibrary == null)
			{
				documentsLibrary = (SPDocumentLibrary)GetPublishingListWithCleanup(PublishingListType.Documents);
			}
			return documentsLibrary;
		}
	}

	internal bool NeedWebUpdate
	{
		set
		{
			updateWeb = value;
		}
	}

	internal string DefaultPageUrl
	{
		get
		{
			EnsureRootFolder();
			return rootFolder.WelcomePage;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "default page URL");
			EnsureRootFolder();
			EnsurePagesFolder();
			rootFolder.WelcomePage = value;
			if (value.StartsWith(pagesFolder.Url, StringComparison.OrdinalIgnoreCase))
			{
				pagesFolder.WelcomePage = value.Substring(checked(pagesFolder.Url.Length + 1));
				updatePagesFolder = true;
			}
			updateRootFolder = true;
		}
	}

	public Guid PagesListId
	{
		get
		{
			Guid guid = Guid.Empty;
			if (allWebProperties == null)
			{
				ICacheManager manager = CacheManagerFactory.GetManager(Web.Site);
				ICachedArea cachedArea = manager.ObjectFactory.TryGetObject<ICachedArea>(CachedAreaUtils.GetAreaId(Web));
				if (cachedArea != null)
				{
					guid = cachedArea.PagesListId;
				}
			}
			if (guid == Guid.Empty)
			{
				guid = GetGuidProperty("__PagesListId", Guid.Empty);
			}
			return guid;
		}
		set
		{
			SetGuidProperty("__PagesListId", value);
		}
	}

	internal Guid VariationLabelsListId
	{
		get
		{
			Guid guid = Guid.Empty;
			bool flag = true;
			if (allWebProperties == null)
			{
				ICacheManager manager = CacheManagerFactory.GetManager(Web.Site);
				ICachedArea tryGetRootArea = manager.ObjectFactory.TryGetRootArea;
				if (tryGetRootArea != null && tryGetRootArea.Properties.ContainsKey("_VarLabelsListId"))
				{
					flag = false;
					string text = tryGetRootArea.Properties["_VarLabelsListId"].ToString();
					if (!string.IsNullOrEmpty(text))
					{
						guid = new Guid(text);
					}
				}
			}
			if (guid == Guid.Empty && flag)
			{
				guid = GetGuidProperty("_VarLabelsListId", Guid.Empty);
			}
			return guid;
		}
		set
		{
			SetGuidProperty("_VarLabelsListId", value);
		}
	}

	internal Guid VariationRelationshipsListId
	{
		get
		{
			Guid guid = Guid.Empty;
			bool flag = true;
			if (allWebProperties == null)
			{
				ICacheManager manager = CacheManagerFactory.GetManager(Web.Site);
				ICachedArea tryGetRootArea = manager.ObjectFactory.TryGetRootArea;
				if (tryGetRootArea != null && tryGetRootArea.Properties.ContainsKey("_VarRelationshipsListId"))
				{
					flag = false;
					string text = tryGetRootArea.Properties["_VarRelationshipsListId"].ToString();
					if (!string.IsNullOrEmpty(text))
					{
						guid = new Guid(text);
					}
				}
			}
			if (guid == Guid.Empty && flag)
			{
				guid = GetGuidProperty("_VarRelationshipsListId", Guid.Empty);
			}
			return guid;
		}
		set
		{
			SetGuidProperty("_VarRelationshipsListId", value);
		}
	}

	internal Guid SiteCollectionReusableContentListId
	{
		get
		{
			return GetGuidProperty("_ReusableContentListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("_ReusableContentListId", value);
		}
	}

	internal Guid SiteCollectionReportsListId
	{
		get
		{
			return GetGuidProperty("_SmtReportsListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("_SmtReportsListId", value);
		}
	}

	public string PagesListName
	{
		get
		{
			string text = null;
			ICacheManager manager = CacheManagerFactory.GetManager(Web.Site);
			ICachedArea cachedArea = manager.ObjectFactory.TryGetObject<ICachedArea>(CachedAreaUtils.GetAreaId(Web));
			if (cachedArea != null)
			{
				text = cachedArea.PagesListName;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = PageUtility.GetPagesListName(Web);
			}
			return text;
		}
		internal set
		{
			CommonUtilities.ConfirmNotNullOrEmptyString(value, "value");
			PageUtility.SetPagesListName(Web, value);
		}
	}

	public static string DefaultPagesListName => PageUtility.DefaultPagesListName;

	public static string DefaultDefaultPageName => Microsoft.SharePoint.Publishing.Internal.Resources.GetString("AreaDefaultPageName");

	internal Guid DocumentsListId
	{
		get
		{
			return GetGuidProperty("__DocumentsListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("__DocumentsListId", value);
		}
	}

	internal Guid ImagesListId
	{
		get
		{
			return GetGuidProperty("__ImagesListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("__ImagesListId", value);
		}
	}

	internal Guid SiteCollectionDocumentsListId
	{
		get
		{
			return GetGuidProperty("__SiteColDocumentsListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("__SiteColDocumentsListId", value);
		}
	}

	internal Guid SiteCollectionImagesListId
	{
		get
		{
			return GetGuidProperty("__SiteColImagesListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("__SiteColImagesListId", value);
		}
	}

	internal Guid PublishedLinksListId
	{
		get
		{
			return GetGuidProperty("_PublishedLinksListId", Guid.Empty);
		}
		set
		{
			SetGuidProperty("_PublishedLinksListId", value);
		}
	}

	internal string VariationGroupId
	{
		get
		{
			string text = null;
			bool flag = true;
			if (allWebProperties == null)
			{
				ICacheManager manager = CacheManagerFactory.GetManager(Web.Site);
				ICachedArea cachedArea = manager.ObjectFactory.TryGetObject<ICachedArea>(CachedAreaUtils.GetAreaId(Web));
				if (cachedArea != null)
				{
					text = cachedArea.VariationGroupId;
					flag = false;
				}
			}
			if (string.IsNullOrEmpty(text) && flag)
			{
				text = GetStringProperty("Variation Group Id", "");
			}
			return text;
		}
		set
		{
			SetStringProperty("Variation Group Id", value);
		}
	}

	public StringCollection VariationPublishingWebUrls
	{
		get
		{
			if (variationPublishingWebUrls == null)
			{
				SPWeb rootWeb = VariationContext.RootWeb;
				if (rootWeb == null)
				{
					variationPublishingWebUrls = GetGroupedPublishingWebUrls(VariationGroupId);
				}
				else
				{
					variationPublishingWebUrls = GetGroupedPublishingWebUrlsFromVariationContext(VariationGroupId);
				}
			}
			return variationPublishingWebUrls;
		}
	}

	public VariationLabel Label
	{
		get
		{
			if (!labelEvaluated)
			{
				if (!string.IsNullOrEmpty(VariationGroupId))
				{
					label = EvaluateLabelBasedOnLocation();
				}
				labelEvaluated = true;
			}
			return label;
		}
	}

	internal VariationLabel LocationLabel
	{
		get
		{
			if (!locationLabelEvaluated)
			{
				locationLabel = EvaluateLabelBasedOnLocation();
				locationLabelEvaluated = true;
			}
			return locationLabel;
		}
	}

	internal bool IsMarkedAsInVariationSourceHierarchy
	{
		get
		{
			return GetBooleanProperty("__InSourceHierarchy", defaultValue: false);
		}
		set
		{
			SetBooleanProperty("__InSourceHierarchy", value);
		}
	}

	internal bool IsInVariationSourceHierarchy
	{
		get
		{
			if (!isInVariationSourceHierarchyInitialized)
			{
				CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(Web.Site.ID);
				VariationLabel sourceLabel = cachedVariationSettings.SourceLabel;
				string rootPublishingWebUrl = cachedVariationSettings.RootPublishingWebUrl;
				if (sourceLabel != null && !string.IsNullOrEmpty(rootPublishingWebUrl))
				{
					string text = sourceLabel.TopWebUrl;
					if (string.IsNullOrEmpty(text))
					{
						text = CommonUtilities.ConcatUrls(rootPublishingWebUrl, sourceLabel.Title);
					}
					string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(text);
					siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
					string text2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(Web.ServerRelativeUrl);
					isInVariationSourceHierarchy = text2.StartsWith(siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase);
					isInVariationSourceHierarchyInitialized = true;
				}
			}
			return isInVariationSourceHierarchy;
		}
	}

	internal bool IsInVariationHierarchy
	{
		get
		{
			if (!isInVariationHierarchyInitialized && !string.IsNullOrEmpty(VariationGroupId))
			{
				EnsureVariationInfo();
			}
			return isInVariationHierarchy;
		}
	}

	internal bool IsVariationHome
	{
		get
		{
			if (!isInVariationHierarchyInitialized)
			{
				EnsureVariationInfo();
			}
			return isVariationHome;
		}
	}

	public InheritableStringProperty CustomMasterUrl
	{
		get
		{
			if (customMasterUrl == null)
			{
				customMasterUrl = new CustomMasterUrlProperty(this);
			}
			return customMasterUrl;
		}
	}

	public InheritableStringProperty MasterUrl
	{
		get
		{
			if (masterUrl == null)
			{
				masterUrl = new MasterUrlProperty(this);
			}
			return masterUrl;
		}
	}

	public InheritableStringProperty AlternateCssUrl
	{
		get
		{
			if (alternateCssUrl == null)
			{
				alternateCssUrl = new AlternateCssUrlProperty(this);
			}
			return alternateCssUrl;
		}
	}

	public InheritableStringProperty ThemedCssFolderUrl
	{
		get
		{
			if (themedCssFolderUrl == null)
			{
				themedCssFolderUrl = new ThemedCssFolderUrlProperty(this);
			}
			return themedCssFolderUrl;
		}
	}

	internal static PublishingWeb GetPublishingWeb(Uri url, SPSite site)
	{
		return new PublishingWeb(url, site);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static PublishingWeb GetPublishingWeb(SPWeb web)
	{
		return new PublishingWeb(web, null);
	}

	internal static PublishingWeb GetPublishingWeb(SPWeb web, ParentWebPool pool)
	{
		return new PublishingWeb(web, pool);
	}

	internal static void CloseFull(PublishingWeb pubWeb)
	{
		if (pubWeb != null)
		{
			if (pubWeb.Web != null)
			{
				pubWeb.Web.Close();
			}
			pubWeb.Close();
		}
	}

	private PublishingWeb(Uri url, SPSite site)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		ownsCurrentWeb = true;
		CommonUtilities.ConfirmNotNull(url, "url");
		try
		{
			if (site != null)
			{
				string text = HttpUtility.UrlDecode(url.AbsolutePath);
				currentWeb = site.OpenWeb(text, false);
				return;
			}
			string text2 = HttpUtility.UrlDecode(url.AbsoluteUri);
			SPSite val = new SPSite(text2);
			currentWeb = val.OpenWeb();
			ownedSite = val;
		}
		catch (FileNotFoundException innerException)
		{
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorAreaNotFound", url.ToString()), innerException);
		}
	}

	private PublishingWeb(SPWeb web, ParentWebPool pool)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		currentWeb = web;
		parentWebPool = pool;
	}

	public void Close()
	{
		if (ownsCurrentWeb)
		{
			if (currentWeb != null)
			{
				currentWeb.Close();
			}
			if (ownedSite != null)
			{
				ownedSite.Close();
			}
		}
		else
		{
			ULS.SendTraceTag(913799276u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.Close(): currentWeb is owned by caller, so doing nothing.  May indicate SPWeb leak in calling code.");
		}
	}

	public static void DisableScheduling(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		ScheduledItem.DisableSchedulingOnList(list);
	}

	public static void EnableScheduling(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		if (!ScheduledItem.GetCanListPropertiesSupportScheduling(list))
		{
			throw new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorListDoesNotSupportScheduling"));
		}
		ScheduledItem.RegisterSchedulingEventOnList(list);
	}

	public static bool GetIsSchedulingEnabled(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "list");
		return ScheduledItem.GetIsSchedulingEnabledOnList(list);
	}

	public SPWebTemplateCollection GetAvailableWebTemplates(uint lcid)
	{
		return currentWeb.GetAvailableWebTemplates(lcid);
	}

	public SPWebTemplateCollection GetAvailableCrossLanguageWebTemplates()
	{
		return currentWeb.GetAvailableCrossLanguageWebTemplates();
	}

	public PageLayout[] GetAvailablePageLayouts()
	{
		PageLayout[] array = null;
		PublishingSite publishingSite = new PublishingSite(currentWeb.Site);
		string effectiveAvailablePageLayoutsAsString = GetEffectiveAvailablePageLayoutsAsString();
		if (IsPropertyAllowingAll(effectiveAvailablePageLayoutsAsString))
		{
			array = publishingSite.PageLayouts.ToArray();
		}
		else
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(effectiveAvailablePageLayoutsAsString);
			XmlNode documentElement = xmlDocument.DocumentElement;
			ArrayList arrayList = new ArrayList();
			for (XmlNode xmlNode = documentElement.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				PageLayout pageLayout = CreatePageLayoutFromXmlNode(xmlNode);
				if (pageLayout != null)
				{
					arrayList.Add(pageLayout);
				}
			}
			array = (PageLayout[])arrayList.ToArray(typeof(PageLayout));
		}
		SPSite site = currentWeb.Site;
		if (site.IsSmallBusinessWebsite())
		{
			IEnumerable<string> layoutUrls = array.Select((PageLayout layout) => layout.ServerRelativeUrl);
			IEnumerable<string> filteredLayoutUrls = SmallBusinessWebsiteFeature.GetFilteredPageLayouts(site, layoutUrls);
			array = array.Where((PageLayout pageLayout2) => filteredLayoutUrls.Contains(pageLayout2.ServerRelativeUrl)).ToArray();
		}
		Array.Sort(array, new PageLayoutComparerByUIDisplayName());
		return array;
	}

	internal CachedPageLayoutInMasterPageGalleryCache[] GetAvailableCachedPageLayouts()
	{
		CachedPageLayoutInMasterPageGalleryCache[] array = null;
		ArrayList arrayList = new ArrayList();
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		string effectiveAvailablePageLayoutsAsString = GetEffectiveAvailablePageLayoutsAsString();
		SPSite site = currentWeb.Site;
		bool flag = site.IsSmallBusinessWebsite();
		IEnumerable<string> filteredLayoutUrls = null;
		if (IsPropertyAllowingAll(effectiveAvailablePageLayoutsAsString))
		{
			string[] array2 = null;
			object value = null;
			if (managerForContextSite.MasterPageGalleryCache.TryGetValue("pageLayoutUrlList", out value))
			{
				array2 = value as string[];
			}
			else
			{
				PublishingSite publishingSite = new PublishingSite(currentWeb.Site);
				PageLayout[] array3 = publishingSite.PageLayouts.ToArray();
				Array.Sort(array3, new PageLayoutComparerByUIDisplayName());
				array2 = new string[array3.Length];
				for (int i = 0; i < array3.Length; i = checked(i + 1))
				{
					array2[i] = array3[i].ServerRelativeUrl;
				}
				if (flag)
				{
					filteredLayoutUrls = SmallBusinessWebsiteFeature.GetFilteredPageLayouts(site, array2);
					array2 = filteredLayoutUrls.ToArray();
				}
				managerForContextSite.MasterPageGalleryCache["pageLayoutUrlList"] = array2;
			}
			string[] array4 = array2;
			foreach (string layoutUrl in array4)
			{
				CachedPageLayoutInMasterPageGalleryCache pageLayout = CachedPageLayoutInMasterPageGalleryCache.GetPageLayout(layoutUrl);
				if (pageLayout != null)
				{
					arrayList.Add(pageLayout);
				}
			}
		}
		else
		{
			string serverRelativeUrl = SPContext.Current.Site.ServerRelativeUrl;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(effectiveAvailablePageLayoutsAsString);
			XmlNode documentElement = xmlDocument.DocumentElement;
			for (XmlNode xmlNode = documentElement.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				string value2 = xmlNode.Attributes["url"].Value;
				CachedPageLayoutInMasterPageGalleryCache pageLayout2 = CachedPageLayoutInMasterPageGalleryCache.GetPageLayout(CommonUtilities.ConcatUrls(serverRelativeUrl, value2));
				if (pageLayout2 != null)
				{
					arrayList.Add(pageLayout2);
				}
			}
		}
		array = (CachedPageLayoutInMasterPageGalleryCache[])arrayList.ToArray(typeof(CachedPageLayoutInMasterPageGalleryCache));
		if (flag && filteredLayoutUrls == null)
		{
			IEnumerable<string> layoutUrls = array.Select((CachedPageLayoutInMasterPageGalleryCache layout) => layout.Url);
			filteredLayoutUrls = SmallBusinessWebsiteFeature.GetFilteredPageLayouts(site, layoutUrls);
			array = array.Where((CachedPageLayoutInMasterPageGalleryCache cachedPageLayoutInMasterPageGalleryCache) => filteredLayoutUrls.Contains(cachedPageLayoutInMasterPageGalleryCache.Url)).ToArray();
		}
		if (arrayList.Count == 0)
		{
			ULS.SendTraceTag(1701863992u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "List of available cached page layouts is empty.");
		}
		return array;
	}

	public PageLayout[] GetAvailablePageLayouts(SPContentTypeId associatedContentTypeId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ArrayList arrayList = new ArrayList();
		PageLayout[] availablePageLayouts = GetAvailablePageLayouts();
		PageLayout[] array = availablePageLayouts;
		foreach (PageLayout pageLayout in array)
		{
			if (associatedContentTypeId == pageLayout.AssociatedContentTypeId)
			{
				arrayList.Add(pageLayout);
			}
		}
		return (PageLayout[])arrayList.ToArray(typeof(PageLayout));
	}

	public void AllowAllWebTemplates(bool resetAllSubsitesToInherit)
	{
		SetAndPushdownAvailableWebTemplates(string.Empty, resetAllSubsitesToInherit, useSynchronous: true, string.Empty, string.Empty, FinishPushdown, throwExceptionOnFailure: true);
	}

	public void AllowAllPageLayouts(bool resetAllSubsitesToInherit)
	{
		SetAvailablePageLayoutsString("", resetAllSubsitesToInherit);
	}

	public void SetAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid, bool resetAllSubsitesToInherit)
	{
		SetAndPushdownAvailableWebTemplates(webTemplates, lcid, resetAllSubsitesToInherit);
	}

	public void SetAvailableCrossLanguageWebTemplates(Collection<SPWebTemplate> webTemplates, bool resetAllSubsitesToInherit)
	{
		SetAndPushdownAvailableWebTemplates(webTemplates, 0u, resetAllSubsitesToInherit, ignoreLcid: true);
	}

	private static XmlNode CreateXmlNodeFromPageLayout(XmlDocument xmlDocument, PageLayout pageLayout)
	{
		XmlNode xmlNode = xmlDocument.CreateElement("layout");
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("guid");
		xmlAttribute.Value = pageLayout.ListItem.UniqueId.ToString();
		XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("url");
		xmlAttribute2.Value = pageLayout.ListItem.Url;
		xmlNode.Attributes.SetNamedItem(xmlAttribute);
		xmlNode.Attributes.SetNamedItem(xmlAttribute2);
		return xmlNode;
	}

	private PageLayout CreatePageLayoutFromXmlNode(XmlNode pageLayoutNode)
	{
		SPWeb rootWeb = currentWeb.Site.RootWeb;
		PageLayout result = null;
		if (string.Compare(pageLayoutNode.LocalName, "layout", StringComparison.OrdinalIgnoreCase) == 0)
		{
			string value = pageLayoutNode.Attributes["guid"].Value;
			bool flag = false;
			if (!string.IsNullOrEmpty(value))
			{
				SPFile file = rootWeb.GetFile(new Guid(value));
				if (file != null && file.Exists && file.Item != null)
				{
					result = new PageLayout(file.Item);
					flag = true;
				}
			}
			if (!flag)
			{
				string value2 = pageLayoutNode.Attributes["url"].Value;
				SPFile file2 = rootWeb.GetFile(value2);
				if (file2 != null && file2.Exists && file2.Item != null)
				{
					result = new PageLayout(file2.Item);
					flag = true;
				}
			}
			return result;
		}
		throw new XmlException();
	}

	public void SetAvailablePageLayouts(PageLayout[] pageLayouts, bool resetAllSubsitesToInherit)
	{
		CommonUtilities.ConfirmNotNull(pageLayouts, "pageLayouts");
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		foreach (PageLayout pageLayout in pageLayouts)
		{
			CommonUtilities.ConfirmNotNull(pageLayout, "pageLayouts[x]");
			CommonUtilities.ConfirmNotNull(pageLayout.ListItem, "pageLayouts[x].ListItem");
			string serverRelativeUrl = pageLayout.ServerRelativeUrl;
			if (!hashtable.ContainsKey(serverRelativeUrl))
			{
				hashtable.Add(serverRelativeUrl, serverRelativeUrl);
				arrayList.Add(pageLayout);
			}
		}
		PageLayout[] array = (PageLayout[])arrayList.ToArray(typeof(PageLayout));
		Array.Sort(array, new PageLayoutComparerByUIDisplayName());
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateElement("pagelayouts");
		xmlDocument.AppendChild(xmlNode);
		PageLayout[] array2 = array;
		foreach (PageLayout pageLayout2 in array2)
		{
			xmlNode.AppendChild(CreateXmlNodeFromPageLayout(xmlDocument, pageLayout2));
		}
		SetAvailablePageLayoutsString(xmlNode.OuterXml, resetAllSubsitesToInherit);
	}

	public void SetDefaultPageLayout(PageLayout pageLayout, bool resetAllSubsitesToInherit)
	{
		XmlDocument xmlDocument = new XmlDocument();
		SetDefaultPageLayoutString(CreateXmlNodeFromPageLayout(xmlDocument, pageLayout).OuterXml, resetAllSubsitesToInherit);
	}

	public void SetNewPageUrlToken(string urlToken, bool resetAllSubsitesToInherit)
	{
		SetStringProperty("__NewPageUrlToken", urlToken);
		if (resetAllSubsitesToInherit)
		{
			PushdownInheritanceOfNewPageUrlToken(useSynchronous: true, string.Empty, string.Empty, FinishPushdown, throwExceptionOnFailure: true);
		}
	}

	public void InheritAvailableWebTemplates()
	{
		if (currentWeb.IsRootWeb)
		{
			throw new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorRootCannotInherit"));
		}
		InheritAvailableWebTemplates(useSynchronous: true, string.Empty, string.Empty, FinishPushdown, throwExceptionOnFailure: true);
	}

	internal string InheritAvailableWebTemplates(bool useSynchronous, string successUrl, string failureUrl, LroWssAreaPropertyPushdown.OperationFinished finishOperation, bool throwExceptionOnFailure)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorSecurityValidationFailed"));
		}
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = null;
		lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetIsWebInheritingAvailableWebTemplates, MakeInheritanceChangeForAvailableWebTemplates, finishOperation);
		if (useSynchronous)
		{
			lroWssAreaPropertyPushdown.MillisecondsToWaitForFinish = -1;
		}
		lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = successUrl;
		lroWssAreaPropertyPushdown.RetryNavigateUrl = failureUrl;
		lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
		lroWssAreaPropertyPushdown.Title = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("LroAreaWebTemplate");
		lroWssAreaPropertyPushdown.WaitMessage = lroWssAreaPropertyPushdown.Title;
		lroWssAreaPropertyPushdown.ShouldElevate = true;
		SetInheritAvailableWebTemplates(currentWeb, inheritFlag: true);
		MakeInheritanceChangeForAvailableWebTemplates(lroWssAreaPropertyPushdown, currentWeb, currentWeb.ParentWeb);
		ULS.SendTraceTag(913799279u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.InheritAvailableWebTemplates() beginning LRO pushdown below web '{0}'", currentWeb.ServerRelativeUrl);
		lroWssAreaPropertyPushdown.ShouldElevate = true;
		string result = lroWssAreaPropertyPushdown.Start(Web);
		if (useSynchronous && !lroWssAreaPropertyPushdown.OperationSuccessful && throwExceptionOnFailure)
		{
			string formattedString = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorPushingDownAvailableWebTemplates", lroWssAreaPropertyPushdown.ErrorString);
			throw new SPException(formattedString);
		}
		return result;
	}

	public void InheritAvailablePageLayouts()
	{
		if (currentWeb.IsRootWeb)
		{
			throw new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorRootCannotInherit"));
		}
		SetInheritAvailablePageLayouts(currentWeb);
		updateWeb = true;
	}

	public void InheritDefaultPageLayout()
	{
		if (currentWeb.IsRootWeb)
		{
			throw new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorRootCannotInherit"));
		}
		SetInheritDefaultPageLayout(currentWeb);
		updateWeb = true;
	}

	public void InheritNewPageUrlToken()
	{
		if (currentWeb.IsRootWeb)
		{
			throw new InvalidOperationException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorRootCannotInherit"));
		}
		SetInheritNewPageUrlToken(currentWeb);
		updateWeb = true;
	}

	internal static void FinishPushdown(LroWssAreaPropertyPushdown job)
	{
		ULS.SendTraceTag(913275445u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.FinishPushdown() method called by LRO framework.");
		if (!job.OperationSuccessful)
		{
			ULS.SendTraceTag(913799277u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingWeb.FinishPushdown() method indicates a failure. Error string: {0}", job.ErrorString);
			job.StatusDescription = GenerateLroErrorStatusString(job);
			job.RedirectWhenFinished = false;
		}
	}

	internal static string GetExplicitAvailablePageLayoutsAsString(SPWeb web)
	{
		return CommonUtilities.GetStringProperty(web.AllProperties, "__PageLayouts", "");
	}

	internal string GetEffectiveAvailablePageLayoutsAsString()
	{
		ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(currentWeb.Site).ObjectFactory;
		ICachedArea cachedArea = objectFactory.CreateObject(this);
		return cachedArea.GetEffectiveAvailablePageLayoutsString(objectFactory);
	}

	internal static string GetExplicitDefaultPageLayoutAsString(SPWeb web)
	{
		return CommonUtilities.GetStringProperty(web.AllProperties, "__DefaultPageLayout", "");
	}

	internal string GetEffectiveDefaultPageLayoutAsString()
	{
		ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(currentWeb.Site).ObjectFactory;
		ICachedArea cachedArea = objectFactory.CreateObject(this);
		return cachedArea.GetEffectiveDefaultPageLayoutString();
	}

	internal static string GetExplicitNewPageUrlToken(SPWeb web)
	{
		return CommonUtilities.GetStringProperty(web.AllProperties, "__NewPageUrlToken", "NewPage");
	}

	internal string GetEffectiveNewPageUrlToken()
	{
		ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(currentWeb.Site).ObjectFactory;
		ICachedArea cachedArea = objectFactory.CreateObject(this);
		return cachedArea.GetEffectiveNewPageUrlToken();
	}

	internal static bool GetForcedInherit(LroWssAreaPropertyPushdown lro, SPWeb web)
	{
		return true;
	}

	internal static bool GetIsWebInheritingAvailableWebTemplates(LroWssAreaPropertyPushdown lro, SPWeb web)
	{
		ULS.SendTraceTag(913275447u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.GetIsWebInheritingAvailableWebTemplates() method called by LRO framework.");
		return GetIsWebInheritingAvailableWebTemplates(web);
	}

	internal static PageLayout[] GetPageLayoutCollectionFromStringMustCloseFileWeb(string pageLayoutUrls, char[] delimiters, SPSite site)
	{
		ArrayList arrayList = new ArrayList();
		string[] array = pageLayoutUrls.Split(delimiters);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!string.IsNullOrEmpty(text))
			{
				SPFile fileFromUrl = CommonUtilities.GetFileFromUrl(text, site);
				if (fileFromUrl != null && fileFromUrl.Exists && fileFromUrl.Item != null)
				{
					arrayList.Add(new PageLayout(fileFromUrl.Item));
				}
			}
		}
		return (PageLayout[])arrayList.ToArray(typeof(PageLayout));
	}

	internal static bool IsPropertyInherited(string webPropertyValue)
	{
		if (string.IsNullOrWhiteSpace(webPropertyValue))
		{
			return false;
		}
		return string.Compare(webPropertyValue.Trim(), "__inherit", StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal static void MakeInheritanceChangeForAvailableWebTemplates(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		ULS.SendTraceTag(913799280u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.MakeInheritanceChangeForAvailableWebTemplates() method called by LRO framework.Web '{0}'", webToChange.ServerRelativeUrl);
		SetAvailableWebTemplatesString(webToChange, GetAvailableWebTemplatesString(parentWeb));
		ULS.SendWatsonOnExceptionTag(946305140u, ULSCat.msoulscat_CMS_Publishing, "PublishingWeb.MakeInheritanceChangeForAvailableWebTemplates() error occurred while updating inherited values", fRethrowException: false, delegate
		{
			webToChange.Update();
			ULS.SendTraceTag(913799281u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.MakeInheritanceChangeForAvailableWebTemplates() updated inherited values for web '{0}'", webToChange.ServerRelativeUrl);
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(946305141u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingWeb.MakeInheritanceChangeForAvailableWebTemplates() error occurred while updating inherited values for web '{0}'. Exception {1}", webToChange.ServerRelativeUrl, ex.Message);
			lro.OperationSuccessful = false;
			lro.SetError(ex, Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorLroSiteTemplatePushdownFailed", webToChange.ServerRelativeUrl));
		}, null);
	}

	internal string PushdownInheritanceOfAvailablePageLayouts(bool useSynchronous, string successUrl, string failureUrl, LroWssAreaPropertyPushdown.OperationFinished finishOperation, bool throwExceptionOnFailure)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorSecurityValidationFailed"));
		}
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetForcedInherit, ResetAvailablePageLayoutsToInherit, finishOperation);
		if (useSynchronous)
		{
			lroWssAreaPropertyPushdown.MillisecondsToWaitForFinish = -1;
		}
		lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = successUrl;
		lroWssAreaPropertyPushdown.RetryNavigateUrl = failureUrl;
		lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
		lroWssAreaPropertyPushdown.Title = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("LroPushdownPageLayouts");
		lroWssAreaPropertyPushdown.WaitMessage = lroWssAreaPropertyPushdown.Title;
		ULS.SendTraceTag(913799283u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.PushdownInheritanceOfAvailablePageLayouts() beginning LRO pushdown below web '{0}'", currentWeb.ServerRelativeUrl);
		lroWssAreaPropertyPushdown.ShouldElevate = false;
		string result = lroWssAreaPropertyPushdown.Start(Web);
		if (useSynchronous && !lroWssAreaPropertyPushdown.OperationSuccessful && throwExceptionOnFailure)
		{
			string formattedString = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorPushingDownAvailablePageLayouts", lroWssAreaPropertyPushdown.ErrorString);
			throw new SPException(formattedString);
		}
		return result;
	}

	internal string PushdownInheritanceOfDefaultPageLayout(bool useSynchronous, string successUrl, string failureUrl, LroWssAreaPropertyPushdown.OperationFinished finishOperation, bool throwExceptionOnFailure)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetForcedInherit, ResetDefaultPageLayoutToInherit, finishOperation);
		if (useSynchronous)
		{
			lroWssAreaPropertyPushdown.MillisecondsToWaitForFinish = -1;
		}
		lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = successUrl;
		lroWssAreaPropertyPushdown.RetryNavigateUrl = failureUrl;
		lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
		lroWssAreaPropertyPushdown.Title = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("LroPushdownDefaultPageLayout");
		lroWssAreaPropertyPushdown.WaitMessage = lroWssAreaPropertyPushdown.Title;
		ULS.SendTraceTag(942961770u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.PushdownInheritanceOfDefaultPageLayout() beginning LRO pushdown below web '{0}'", currentWeb.ServerRelativeUrl);
		lroWssAreaPropertyPushdown.ShouldElevate = false;
		string result = lroWssAreaPropertyPushdown.Start(Web);
		if (useSynchronous && !lroWssAreaPropertyPushdown.OperationSuccessful && throwExceptionOnFailure)
		{
			string formattedString = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorPushingDownDefaultPageLayout", lroWssAreaPropertyPushdown.ErrorString);
			throw new SPException(formattedString);
		}
		return result;
	}

	internal string PushdownInheritanceOfNewPageUrlToken(bool useSynchronous, string successUrl, string failureUrl, LroWssAreaPropertyPushdown.OperationFinished finishOperation, bool throwExceptionOnFailure)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetForcedInherit, ResetNewPageUrlTokenToInherit, finishOperation);
		if (useSynchronous)
		{
			lroWssAreaPropertyPushdown.MillisecondsToWaitForFinish = -1;
		}
		lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = successUrl;
		lroWssAreaPropertyPushdown.RetryNavigateUrl = failureUrl;
		lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
		lroWssAreaPropertyPushdown.Title = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("LroPushdownNewPageUrlToken");
		lroWssAreaPropertyPushdown.WaitMessage = lroWssAreaPropertyPushdown.Title;
		ULS.SendTraceTag(942961771u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.PushdownInheritanceOfNewPageUrlToken() beginning LRO pushdown below web '{0}'", currentWeb.ServerRelativeUrl);
		lroWssAreaPropertyPushdown.ShouldElevate = false;
		string result = lroWssAreaPropertyPushdown.Start(Web);
		if (useSynchronous && !lroWssAreaPropertyPushdown.OperationSuccessful && throwExceptionOnFailure)
		{
			string formattedString = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorPushingDownNewPageUrlToken", lroWssAreaPropertyPushdown.ErrorString);
			throw new SPException(formattedString);
		}
		return result;
	}

	internal string PushdownRegionalSettings()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorSecurityValidationFailed"));
		}
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetForcedInherit, ResetRegionalSettings, FinishPushdown);
		lroWssAreaPropertyPushdown.WaitMessage = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("LroInProgress", Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ResetRegionalSettings"));
		lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = SPUtility.GetWebLayoutsFolder(Web) + "Settings.aspx";
		lroWssAreaPropertyPushdown.RetryNavigateUrl = SPUtility.GetWebLayoutsFolder(Web) + "Regionalsetng.aspx";
		lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
		lroWssAreaPropertyPushdown.MillisecondsToWaitForFinish = 0;
		lroWssAreaPropertyPushdown.Title = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("LroAreaRegionalSettings");
		lroWssAreaPropertyPushdown.ShouldElevate = false;
		return lroWssAreaPropertyPushdown.Start(Web);
	}

	internal static void ResetAvailableWebTemplatesToInherit(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		ULS.SendTraceTag(913799287u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.ResetAvailableWebTemplatesToInherit() method called by LRO framework.  Web '{0}'", webToChange.ServerRelativeUrl);
		SetAvailableWebTemplatesString(webToChange, GetAvailableWebTemplatesString(parentWeb));
		SetInheritAvailableWebTemplates(webToChange, inheritFlag: true);
		ULS.SendWatsonOnExceptionTag(946305144u, ULSCat.msoulscat_CMS_Publishing, "PublishingWeb.ResetAvailableWebTemplatesToInherit() error occurred while updating web to inherit", fRethrowException: false, delegate
		{
			try
			{
				webToChange.Update();
				ULS.SendTraceTag(913799288u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.ResetAvailableWebTemplatesToInherit() updated web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1647867241u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingWeb.ResetAvailableWebTemplatesToInherit() insufficient privileges to update web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(946305145u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingWeb.ResetAvailableWebTemplatesToInherit() error occurred while updating web '{0}' to inherit. Exception {1}", webToChange.ServerRelativeUrl, ex.Message);
			lro.OperationSuccessful = false;
			lro.SetError(ex, Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorLroSiteTemplateInheritPushdownFailed", webToChange.ServerRelativeUrl));
		}, null);
	}

	internal static void ResetAvailablePageLayoutsToInherit(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		ULS.SendTraceTag(913799284u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.ResetAvailablePageLayoutsToInherit() method called by LRO framework.  Web '{0}'", webToChange.ServerRelativeUrl);
		SetInheritAvailablePageLayouts(webToChange);
		ULS.SendWatsonOnExceptionTag(946305142u, ULSCat.msoulscat_CMS_Publishing, "PublishingWeb.ResetAvailablePageLayoutsToInherit() error occurred while updating web to inherit", fRethrowException: false, delegate
		{
			try
			{
				webToChange.Update();
				ULS.SendTraceTag(913799285u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.ResetAvailablePageLayoutsToInherit() updated web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1647867242u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingWeb.ResetAvailablePageLayoutsToInherit() insufficient privileges to update web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(946305143u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingWeb.ResetAvailablePageLayoutsToInherit() error occurred while updating web '{0}' to inherit. Exception {1}", webToChange.ServerRelativeUrl, ex.Message);
			lro.OperationSuccessful = false;
			lro.SetError(ex, Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorLroPageLayoutInheritPushdownFailed", webToChange.ServerRelativeUrl));
		}, null);
	}

	internal static void ResetDefaultPageLayoutToInherit(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		ULS.SendTraceTag(942961772u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.ResetDefaultPageLayoutToInherit() method called by LRO framework.  Web '{0}'", webToChange.ServerRelativeUrl);
		SetInheritDefaultPageLayout(webToChange);
		ULS.SendWatsonOnExceptionTag(942961773u, ULSCat.msoulscat_CMS_Publishing, "PublishingWeb.ResetDefaultPageLayoutToInherit() error occurred while updating web to inherit", fRethrowException: false, delegate
		{
			try
			{
				webToChange.Update();
				ULS.SendTraceTag(942961774u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.ResetDefaultPageLayoutToInherit() updated web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1647867243u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingWeb.ResetDefaultPageLayoutToInherit() insufficient privileges to update web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(942961775u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingWeb.ResetDefaultPageLayoutToInherit() error occurred while updating web '{0}' to inherit. Exception {1}", webToChange.ServerRelativeUrl, ex.Message);
			lro.OperationSuccessful = false;
			lro.SetError(ex, Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorLroDefaultPageLayoutInheritPushdownFailed", webToChange.ServerRelativeUrl));
		}, null);
	}

	internal static void ResetNewPageUrlTokenToInherit(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		ULS.SendTraceTag(942961776u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.ResetNewPageUrlTokenToInherit() method called by LRO framework.  Web '{0}'", webToChange.ServerRelativeUrl);
		SetInheritNewPageUrlToken(webToChange);
		ULS.SendWatsonOnExceptionTag(942961777u, ULSCat.msoulscat_CMS_Publishing, "PublishingWeb.ResetNewPageUrlTokenToInherit() error occurred while updating web to inherit", fRethrowException: false, delegate
		{
			try
			{
				webToChange.Update();
				ULS.SendTraceTag(942961778u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.ResetNewPageUrlTokenToInherit() updated web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1647867244u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingWeb.ResetNewPageUrlTokenToInherit() insufficient privileges to update web '{0}' to inherit", webToChange.ServerRelativeUrl);
			}
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(942961779u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingWeb.ResetNewPageUrlTokenToInherit() error occurred while updating web '{0}' to inherit. Exception {1}", webToChange.ServerRelativeUrl, ex.Message);
			lro.OperationSuccessful = false;
			lro.SetError(ex, Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorLroNewPageUrlTokenInheritPushdownFailed", webToChange.ServerRelativeUrl));
		}, null);
	}

	internal string SetAndPushdownAvailableWebTemplates(string webTemplatesFromPickerUI, bool resetAllSubsitesToInherit, bool useSynchronous, string successUrl, string failureUrl, LroWssAreaPropertyPushdown.OperationFinished finishOperation, bool throwExceptionOnFailure)
	{
		ULS.SendTraceTag(913799290u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.SetAndPushdownAvailableWebTemplates() set web templates on starting web '{0}'", currentWeb.ServerRelativeUrl);
		SetAvailableWebTemplates(webTemplatesFromPickerUI);
		SetInheritAvailableWebTemplates(currentWeb, inheritFlag: false);
		currentWeb.Update();
		return PushdownAvailableWebTemplates(resetAllSubsitesToInherit, useSynchronous, successUrl, failureUrl, finishOperation, throwExceptionOnFailure);
	}

	internal void SetAndPushdownAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid, bool resetAllSubsitesToInherit)
	{
		SetAndPushdownAvailableWebTemplates(webTemplates, lcid, resetAllSubsitesToInherit, ignoreLcid: false);
	}

	internal void SetAndPushdownAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid, bool resetAllSubsitesToInherit, bool ignoreLcid)
	{
		if (ignoreLcid)
		{
			currentWeb.SetAvailableCrossLanguageWebTemplates(webTemplates);
		}
		else
		{
			currentWeb.SetAvailableWebTemplates(webTemplates, lcid);
		}
		SetInheritAvailableWebTemplates(currentWeb, inheritFlag: false);
		currentWeb.Update();
		ULS.SendTraceTag(913799472u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.SetAndPushdownAvailableWebTemplates() updated main web '{0}'", currentWeb.Url);
		PushdownAvailableWebTemplates(resetAllSubsitesToInherit, useSynchronous: true, string.Empty, string.Empty, FinishPushdown, throwExceptionOnFailure: true);
	}

	private string PushdownAvailableWebTemplates(bool resetAllSubsitesToInherit, bool useSynchronous, string successUrl, string failureUrl, LroWssAreaPropertyPushdown.OperationFinished finishOperation, bool throwExceptionOnFailure)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorSecurityValidationFailed"));
		}
		LroWssAreaPropertyPushdown lroWssAreaPropertyPushdown = null;
		if (resetAllSubsitesToInherit)
		{
			lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetForcedInherit, ResetAvailableWebTemplatesToInherit, finishOperation);
			lroWssAreaPropertyPushdown.ShouldElevate = false;
		}
		else
		{
			lroWssAreaPropertyPushdown = new LroWssAreaPropertyPushdown(this, GetIsWebInheritingAvailableWebTemplates, MakeInheritanceChangeForAvailableWebTemplates, finishOperation);
			lroWssAreaPropertyPushdown.ShouldElevate = true;
		}
		if (useSynchronous)
		{
			lroWssAreaPropertyPushdown.MillisecondsToWaitForFinish = -1;
		}
		lroWssAreaPropertyPushdown.NavigateWhenDoneUrl = successUrl;
		lroWssAreaPropertyPushdown.RetryNavigateUrl = failureUrl;
		lroWssAreaPropertyPushdown.RedirectWhenFinished = true;
		lroWssAreaPropertyPushdown.Title = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("LroAreaWebTemplate");
		lroWssAreaPropertyPushdown.WaitMessage = lroWssAreaPropertyPushdown.Title;
		ULS.SendTraceTag(913799473u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.PushdownAvailableWebTemplates() beginning LRO pushdown below web '{0}'", currentWeb.ServerRelativeUrl);
		string result = lroWssAreaPropertyPushdown.Start(Web);
		if (useSynchronous && !lroWssAreaPropertyPushdown.OperationSuccessful && throwExceptionOnFailure)
		{
			string formattedString = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorPushingDownAvailableWebTemplates", lroWssAreaPropertyPushdown.ErrorString);
			throw new SPException(formattedString);
		}
		return result;
	}

	private static string GenerateLroErrorStatusString(LroWssAreaPropertyPushdown job)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(job.ErrorString)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlNode xmlNode = documentElement.FirstChild;
		StringBuilder stringBuilder = new StringBuilder();
		while (xmlNode != null)
		{
			if (string.Compare(xmlNode.LocalName, "error", StringComparison.OrdinalIgnoreCase) == 0)
			{
				for (XmlNode xmlNode2 = xmlNode.FirstChild; xmlNode2 != null; xmlNode2 = xmlNode2.NextSibling)
				{
					if (string.Compare(xmlNode2.LocalName, "customData", StringComparison.OrdinalIgnoreCase) == 0)
					{
						stringBuilder.Append(xmlNode2.InnerText + "<br>");
					}
				}
			}
			xmlNode = xmlNode.NextSibling;
		}
		return stringBuilder.ToString();
	}

	private static string GetAvailableWebTemplatesString(SPWeb web)
	{
		return CommonUtilities.GetStringProperty(web.AllProperties, "__WebTemplates", "");
	}

	internal static bool GetIsWebInheritingAvailableWebTemplates(SPWeb web)
	{
		return CommonUtilities.GetBooleanProperty(web.AllProperties, "__InheritWebTemplates", defaultValue: false);
	}

	private SPWebTemplate GetWebTemplate(string webTemplateName)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		SPSite site = Web.Site;
		SPWebTemplate webTemplate = CommonUtilities.GetWebTemplate(site, Web.Language, webTemplateName);
		if (webTemplate == null)
		{
			SPLanguageCollection installedLanguages = Web.RegionalSettings.InstalledLanguages;
			foreach (SPLanguage item in (SPBaseCollection)installedLanguages)
			{
				SPLanguage val = item;
				uint lcid = checked((uint)val.LCID);
				webTemplate = CommonUtilities.GetWebTemplate(site, lcid, webTemplateName);
				if (webTemplate != null)
				{
					break;
				}
			}
		}
		return webTemplate;
	}

	internal static bool IsPropertyAllowingAll(string webPropertyValue)
	{
		if (string.IsNullOrWhiteSpace(webPropertyValue))
		{
			return true;
		}
		try
		{
			XDocument xDocument = XDocument.Parse(webPropertyValue);
			XElement root = xDocument.Root;
			return !root.HasElements;
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(3675479u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Malformed Xml set for allowed pagelayouts: '{0}'", webPropertyValue);
		}
		return true;
	}

	internal void SetAvailableWebTemplates(string webTemplatesFromPickerUI)
	{
		webTemplatesFromPickerUI = webTemplatesFromPickerUI.Trim();
		if (string.IsNullOrEmpty(webTemplatesFromPickerUI))
		{
			currentWeb.AllowAllWebTemplates();
			return;
		}
		currentWeb.AllowAllWebTemplates();
		Hashtable hashtable = new Hashtable();
		string[] array = webTemplatesFromPickerUI.Split(";".ToCharArray());
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split("-".ToCharArray(), 2);
			if (array3.Length < 2)
			{
				continue;
			}
			string text2 = array3[0].Trim();
			string webTemplateName = array3[1];
			SPWebTemplate val = null;
			val = ((!GetIsLanguageNeutralLcid(text2)) ? CommonUtilities.GetWebTemplate(Web.Site, Convert.ToUInt32(text2, CultureInfo.InvariantCulture), webTemplateName) : GetWebTemplate(webTemplateName));
			if (val != null)
			{
				if (hashtable.ContainsKey(text2))
				{
					((Collection<SPWebTemplate>)hashtable[text2]).Add(val);
					continue;
				}
				Collection<SPWebTemplate> collection = new Collection<SPWebTemplate>();
				collection.Add(val);
				hashtable.Add(text2, collection);
			}
		}
		IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (GetIsLanguageNeutralLcid(enumerator.Key.ToString()))
			{
				currentWeb.SetAvailableCrossLanguageWebTemplates((Collection<SPWebTemplate>)enumerator.Value);
			}
			else
			{
				currentWeb.SetAvailableWebTemplates((Collection<SPWebTemplate>)enumerator.Value, Convert.ToUInt32(enumerator.Key, CultureInfo.InvariantCulture));
			}
		}
	}

	private static bool GetIsLanguageNeutralLcid(string lcid)
	{
		return string.Compare(lcid, "*", StringComparison.OrdinalIgnoreCase) == 0;
	}

	private static void SetAvailableWebTemplatesString(SPWeb web, string webTemplates)
	{
		CommonUtilities.SetStringProperty(web.AllProperties, "__WebTemplates", webTemplates);
	}

	private void SetAvailablePageLayoutsString(string pageLayouts, bool resetAllSubsitesToInherit)
	{
		SetStringProperty("__PageLayouts", pageLayouts);
		if (resetAllSubsitesToInherit)
		{
			PushdownInheritanceOfAvailablePageLayouts(useSynchronous: true, string.Empty, string.Empty, FinishPushdown, throwExceptionOnFailure: true);
		}
	}

	private void SetDefaultPageLayoutString(string pageLayout, bool resetAllSubsitesToInherit)
	{
		SetStringProperty("__DefaultPageLayout", pageLayout);
		if (resetAllSubsitesToInherit)
		{
			PushdownInheritanceOfDefaultPageLayout(useSynchronous: true, string.Empty, string.Empty, FinishPushdown, throwExceptionOnFailure: true);
		}
	}

	private static void SetInheritAvailableWebTemplates(SPWeb web, bool inheritFlag)
	{
		CommonUtilities.SetBooleanProperty(web.AllProperties, "__InheritWebTemplates", inheritFlag);
	}

	private static void SetInheritAvailablePageLayouts(SPWeb web)
	{
		CommonUtilities.SetStringProperty(web.AllProperties, "__PageLayouts", "__inherit");
	}

	private static void SetInheritDefaultPageLayout(SPWeb web)
	{
		CommonUtilities.SetStringProperty(web.AllProperties, "__DefaultPageLayout", "__inherit");
	}

	private static void SetInheritNewPageUrlToken(SPWeb web)
	{
		CommonUtilities.SetStringProperty(web.AllProperties, "__NewPageUrlToken", "__inherit");
	}

	public void Delete()
	{
		Delete(recursive: false);
	}

	public void Delete(bool recursive)
	{
		if (recursive)
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(currentWeb);
			objectSerializer.Delete();
		}
		else
		{
			currentWeb.Delete();
		}
	}

	public PublishingWebCollection GetPublishingWebs()
	{
		return new PublishingWebCollection(currentWeb.GetSubwebsForCurrentUser(), currentWeb.Language);
	}

	internal PublishingPage GetPublishingPage(Guid guid)
	{
		SPListItem val = null;
		try
		{
			val = PagesList.GetItemByUniqueId(guid);
		}
		catch (ArgumentException)
		{
			return null;
		}
		return new PublishingPage(val);
	}

	public PublishingPage GetPublishingPage(int id)
	{
		SPListItem val = null;
		try
		{
			val = PagesList.GetItemById(id);
		}
		catch (ArgumentException)
		{
			return null;
		}
		return new PublishingPage(val);
	}

	public PublishingPage GetPublishingPage(string strUrl)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(strUrl, "strUrl");
		SPListItem val = CommonUtilities.TryGetItemFromUrl(Web, strUrl, null);
		if (val == null)
		{
			return null;
		}
		return PublishingPage.GetPublishingPage(val);
	}

	public void IterateOverAllPages(ProcessPublishingPage callToProcessPublishingPage)
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(PagesList, delegate(SPListItem item)
		{
			PublishingPage page = new PublishingPage(item);
			callToProcessPublishingPage(page);
		}, null);
	}

	private void deletePublishingPageById(int id)
	{
		SPListItem itemById = PagesList.GetItemById(id);
		if (itemById != null)
		{
			((SPItem)itemById).Delete();
		}
	}

	internal SPContentTypeId AddPageLayoutOnListIfNeeded(PageLayout layout)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SPContentType val = CommonUtilities.FindContentTypeOnList(PagesList.ContentTypes, layout.AssociatedContentTypeId);
		if (val == null)
		{
			SPContentType associatedContentType = layout.AssociatedContentType;
			if (associatedContentType == null)
			{
				SPException ex = new SPException(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorInvalidAssociatedContentTypeId", layout.AssociatedContentTypeId, layout.ServerRelativeUrl));
				throw ex;
			}
			return ForceAddContentTypeToList(associatedContentType);
		}
		return val.Id;
	}

	private SPContentTypeId ForceAddContentTypeToList(SPContentType contentTypeToAdd)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPSite currentSite = Web.Site;
		SPContentType contentTypeOnList = null;
		SPContentTypeId contentTypeIdOnList = default(SPContentTypeId);
		if (((SPSecurableObject)PagesList).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			PagesList.ContentTypes.Add(contentTypeToAdd);
			contentTypeOnList = CommonUtilities.FindContentTypeOnList(PagesList.ContentTypes, contentTypeToAdd.Id);
			contentTypeIdOnList = contentTypeOnList.Id;
		}
		else
		{
			((SPSecurableObject)PagesList).CheckPermissions((SPBasePermissions)2);
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorSecurityValidationFailed"));
			}
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						//IL_006a: Unknown result type (might be due to invalid IL or missing references)
						//IL_0080: Unknown result type (might be due to invalid IL or missing references)
						//IL_0085: Unknown result type (might be due to invalid IL or missing references)
						SPSite val2 = new SPSite(currentSite.Url);
						try
						{
							SPWeb val3 = val2.OpenWeb(currentWeb.ID);
							try
							{
								SPList val4 = val3.Lists[PagesList.ID];
								val3.AllowUnsafeUpdates = true;
								val4.ContentTypes.Add(contentTypeToAdd);
								contentTypeOnList = CommonUtilities.FindContentTypeOnList(val4.ContentTypes, contentTypeToAdd.Id);
								contentTypeIdOnList = contentTypeOnList.Id;
								val3.AllowUnsafeUpdates = false;
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
		}
		return contentTypeIdOnList;
	}

	[ClientCallableMethod(Name = "AddPublishingPage", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal PublishingPage AddPublishingPageCsom(PublishingPageInformationCsom pageInformation)
	{
		CommonUtilities.ConfirmNotNull(pageInformation, "pageInformation");
		if (pageInformation.Folder != null)
		{
			if (!string.IsNullOrEmpty(pageInformation.Name) && pageInformation.PageLayoutListItem != null)
			{
				PageLayout layout = new PageLayout(pageInformation.PageLayoutListItem);
				return AddPublishingPage(pageInformation.Name, layout, pageInformation.Folder);
			}
			if (string.IsNullOrEmpty(pageInformation.Name))
			{
				throw new ArgumentException("pageInformation.Name");
			}
			if (pageInformation.PageLayoutListItem == null)
			{
				throw new ArgumentException("pageInformation.PageLayoutListItem");
			}
		}
		if (pageInformation.Name == null)
		{
			if (pageInformation.PageLayoutListItem == null)
			{
				return AddPublishingPage();
			}
			throw new ArgumentException("pageInformation.Name");
		}
		if (pageInformation.PageLayoutListItem != null)
		{
			PageLayout layout2 = new PageLayout(pageInformation.PageLayoutListItem);
			return AddPublishingPage(pageInformation.Name, layout2);
		}
		throw new ArgumentException("pageInformation.PageLayoutListItem");
	}

	public PublishingPage AddPublishingPage()
	{
		string uniquePageName = PublishingPage.GetUniquePageName(NewPageUrlToken, tryNakedToken: false, this);
		return AddPublishingPage(uniquePageName, DefaultPageLayout, PagesList.RootFolder);
	}

	public PublishingPage AddPublishingPage(string name, PageLayout layout)
	{
		return AddPublishingPage(name, layout, PagesList.RootFolder);
	}

	public PublishingPage AddPublishingPage(string name, PageLayout layout, SPFolder folder)
	{
		if (layout == null)
		{
			PageLayout[] availablePageLayouts = GetAvailablePageLayouts();
			if (availablePageLayouts != null && availablePageLayouts.Length > 0)
			{
				layout = availablePageLayouts[0];
			}
		}
		CommonUtilities.ConfirmNotNull(name, "name");
		CommonUtilities.ConfirmNotNull(layout, "layout");
		CommonUtilities.ConfirmNotNull(layout.ListItem, "layout.ListItem");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		CommonUtilities.ConfirmNotNull(folder.Files, "folder.Files");
		bool isPageInitialized = false;
		SPFile newFile = null;
		PublishingPage newPage = null;
		Exception pageCreateFailedException = null;
		ULS.SendWatsonOnExceptionTag(1630894390u, ULSCat.msoulscat_CMS_Publishing, "A critical error occurred while creating a PublishingPage through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder).", fRethrowException: true, delegate
		{
			//IL_00ec: Expected O, but got Unknown
			//IL_0392: Expected O, but got Unknown
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected O, but got Unknown
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Expected O, but got Unknown
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0312: Expected O, but got Unknown
			name = name.Trim();
			if (name.Length <= 0)
			{
				throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorEmptyStringValue"), "name");
			}
			if (!name.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorInvalidPageNameExtension"), "name");
			}
			SPContentTypeId contentType = AddPageLayoutOnListIfNeeded(layout);
			SPFileCollection files = folder.Files;
			byte[] array = PublishingPage.GeneratePageStreamAsBytes();
			SPFileCollectionAddParameters val = new SPFileCollectionAddParameters();
			val.RequireWebFilePermissions = false;
			try
			{
				newFile = files.Add(name, array, val);
			}
			catch (FileLoadException ex)
			{
				FileLoadException ex2 = (FileLoadException)(pageCreateFailedException = ex);
				ULS.SendTraceTag(1630894391u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, ex2.Message);
			}
			catch (SPException ex3)
			{
				SPException ex4 = (SPException)(object)(pageCreateFailedException = (Exception)ex3);
				ULS.SendTraceTag(1630894392u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, ((Exception)(object)ex4).Message);
			}
			catch (DirectoryNotFoundException ex5)
			{
				DirectoryNotFoundException ex6 = (DirectoryNotFoundException)(pageCreateFailedException = ex5);
				ULS.SendTraceTag(1630894393u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, ex6.Message);
			}
			catch (PathTooLongException ex7)
			{
				PathTooLongException ex8 = (PathTooLongException)(pageCreateFailedException = ex7);
				ULS.SendTraceTag(1630894433u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, ex8.Message);
			}
			catch (COMException ex9)
			{
				if (ex9.ErrorCode != -2130575209)
				{
					throw;
				}
				pageCreateFailedException = ex9;
				ULS.SendTraceTag(1701327928u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, ex9.Message);
			}
			if (pageCreateFailedException == null)
			{
				SPListItem item = newFile.Item;
				string url = item.Url;
				newPage = new PublishingPage(item);
				newPage.SetContentType(contentType);
				foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
				{
					SPField val2 = item2;
					if (!val2.ReadOnlyField && val2.DefaultValueTyped != null)
					{
						item[val2.Id] = val2.DefaultValueTyped;
					}
				}
				newPage.Title = "";
				newPage.Description = "";
				newPage.EndDate = ScheduledItem.NeverEndDate;
				newPage.StartDate = ScheduledItem.ImmediateDate;
				newPage.Contact = Web.CurrentUser;
				SPFieldUrlValue val3 = new SPFieldUrlValue(layout.ServerRelativeUrl);
				val3.Description = layout.Title;
				newPage.LayoutUrl = val3;
				newPage.PageLayoutName = layout.Name;
				newPage.ListItem.SystemUpdate();
				SPWeb rootWeb = Web.Site.RootWeb;
				try
				{
					PublishingPage.CopyAllWebParts(url, Web, layout.ServerRelativeUrl, rootWeb, shouldOverwriteDestinationWebParts: true);
				}
				catch (WebPartPageUserException ex10)
				{
					WebPartPageUserException ex11 = (WebPartPageUserException)(object)(pageCreateFailedException = (Exception)ex10);
					ULS.SendTraceTag(1630894434u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, ((Exception)(object)ex11).Message);
				}
				if (pageCreateFailedException == null)
				{
					isPageInitialized = true;
				}
				ULS.SendTraceTag(1630894435u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder) successfully created PublishingPage '{0}' using layout '{1}'.", newFile.ServerRelativeUrl, layout.ServerRelativeUrl);
			}
		}, delegate(Exception exception)
		{
			ULS.SendTraceTag(1630894436u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "A critical error occurred while creating PublishingPage '{0}' through PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder). Exception {1}", name, exception.Message);
		}, delegate
		{
			ULS.SendWatsonOnExceptionTag(1630894437u, ULSCat.msoulscat_CMS_Publishing, "Failed to subsequently delete the newly created PublishingPage after an initial exception in the page creation.", fRethrowException: false, delegate
			{
				if (!isPageInitialized && newFile != null && newFile.Exists)
				{
					newFile.Delete();
					ULS.SendTraceTag(1630894438u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Deleted newly created PublishingPage '{0}' since a failure occurred during initialization in PublishingWeb.AddPublishingPage(string, PageLayout, SPFolder).", name);
				}
			}, delegate(Exception exception)
			{
				ULS.SendTraceTag(1630894439u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to subsequently delete the newly created PublishingPage '{0}' after an initial exception in the page creation. Exception {1}", name, exception.Message);
			}, null);
			if (pageCreateFailedException != null)
			{
				throw pageCreateFailedException;
			}
		});
		return newPage;
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public PublishingPage AddPublishingPage(string newPageName, SPFile fileToConvert, Guid transformerId, PageConversionPriority priority)
	{
		return AddPublishingPage(newPageName, fileToConvert, transformerId, priority, PagesList.RootFolder);
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public PublishingPage AddPublishingPage(string newPageName, SPFile fileToConvert, Guid transformerId, PageConversionPriority priority, SPFolder folder)
	{
		CommonUtilities.ConfirmNotNull(fileToConvert, "fileToConvert");
		CommonUtilities.ConfirmNotNull(fileToConvert.Item, "fileToConvert.Item");
		CommonUtilities.ConfirmNotNull(fileToConvert.Item.ParentList, "fileToConvert.Item.ParentList");
		CommonUtilities.ConfirmNotNull(fileToConvert.ParentFolder, "fileToConvert.ParentFolder");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		ULS.SendTraceTag(1630894440u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.AddPublishingPage called with pagename {0}, file {1} and transformer {2}", newPageName, fileToConvert.Item.Url, transformerId.ToString());
		SPWeb parentWeb = fileToConvert.Item.ParentList.ParentWeb;
		SPContentType contentTypeTemplateFromFile = RcaUtilities.GetContentTypeTemplateFromFile(fileToConvert, parentWeb);
		RcaContentTypeConvertersEnableState rcaContentTypeConvertersEnableState = new RcaContentTypeConvertersEnableState(contentTypeTemplateFromFile);
		if (!rcaContentTypeConvertersEnableState.IsTransformerEnabled(transformerId))
		{
			ULS.SendTraceTag(1630894441u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "transformer is not allowed on content type", contentTypeTemplateFromFile.Name);
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorConverterDisallowedForContentType"), "transformerId");
		}
		RcaContentTypeProperties effectiveRcaProperties = RcaUtilities.GetEffectiveRcaProperties(contentTypeTemplateFromFile, transformerId);
		if (string.IsNullOrEmpty(effectiveRcaProperties.SelectedPageLayout) || string.IsNullOrEmpty(effectiveRcaProperties.SelectedPageField))
		{
			ULS.SendTraceTag(1630894442u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "content type {0} not setup for pagification with transformer {1}", contentTypeTemplateFromFile.Name, transformerId.ToString());
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorPagificationNotSetup"));
		}
		return InternalRcaAdd(newPageName, fileToConvert, transformerId, effectiveRcaProperties, parentWeb, priority, folder);
	}

	public PublishingPage AddPublishingPage(string newPageName, SPFile fileToConvert, Guid transformerId, string configXml, PageConversionPriority priority)
	{
		return AddPublishingPage(newPageName, fileToConvert, transformerId, configXml, priority, PagesList.RootFolder);
	}

	public PublishingPage AddPublishingPage(string newPageName, SPFile fileToConvert, Guid transformerId, string configXml, PageConversionPriority priority, SPFolder folder)
	{
		CommonUtilities.ConfirmNotNull(fileToConvert, "fileToConvert");
		CommonUtilities.ConfirmNotNull(fileToConvert.Item, "fileToConvert.Item");
		CommonUtilities.ConfirmNotNull(fileToConvert.Item.ParentList, "fileToConvert.Item.ParentList");
		CommonUtilities.ConfirmNotNull(fileToConvert.ParentFolder, "fileToConvert.ParentFolder");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		ULS.SendTraceTag(1630894443u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.AddPublishingPage called with pagename {0}, file {1} and transformer {2} and settings {3}", newPageName, fileToConvert.Item.Url, transformerId.ToString(), configXml);
		SPWeb parentWeb = fileToConvert.Item.ParentList.ParentWeb;
		SPContentType contentTypeTemplateFromFile = RcaUtilities.GetContentTypeTemplateFromFile(fileToConvert, parentWeb);
		RcaContentTypeProperties rcaContentTypeProperties = new RcaContentTypeProperties(contentTypeTemplateFromFile, transformerId.ToString(), configXml);
		if (string.IsNullOrEmpty(rcaContentTypeProperties.SelectedPageLayout) || string.IsNullOrEmpty(rcaContentTypeProperties.SelectedPageField))
		{
			ULS.SendTraceTag(1630894444u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "The argument string doesn't have the required entries for Layout and/or field to inject converted HTML into");
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorPagificationNotSetup"));
		}
		return InternalRcaAdd(newPageName, fileToConvert, transformerId, rcaContentTypeProperties, parentWeb, priority, folder);
	}

	private PublishingPage InternalRcaAdd(string newPageName, SPFile fileToConvert, Guid transformerId, RcaContentTypeProperties rcaProperties, SPWeb fileWeb, PageConversionPriority priority, SPFolder folder)
	{
		//IL_01b4: Expected O, but got Unknown
		//IL_033f: Expected O, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		SPSite site = fileWeb.Site;
		uint layoutId = Convert.ToUInt32(rcaProperties.SelectedPageLayout, CultureInfo.InvariantCulture);
		PageLayout layoutFromWeb = RcaUtilities.GetLayoutFromWeb(fileWeb, layoutId);
		if (layoutFromWeb == null)
		{
			ULS.SendTraceTag(1630894445u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "could not find page layout with name {0}", rcaProperties.SelectedPageLayout);
			ULSEvent.eventCmsRcaLayoutNotFound_s.Send(rcaProperties.SelectedPageLayout);
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorLayoutFileDoesNotExists"));
		}
		SPSite site2 = Web.Site;
		if (!RcaUtilities.IsTransformerInstalled(site2, transformerId))
		{
			ULS.SendTraceTag(1630894447u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "transformer with Guid {0} not found", transformerId.ToString());
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorPageTransformerNotInstalled"), "transformerId");
		}
		long num = Convert.ToInt64(RcaUtilities.GetMaxFileByteLen(site2, transformerId));
		if (num != 0 && fileToConvert.Length > num)
		{
			ULS.SendTraceTag(1630894448u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "attempt to convert document with file length {0} > configured max file length {1}", fileToConvert.Length, num);
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorPagificationFailedFileSizeExceedsLimits"));
		}
		SPFileConversionResult val = (SPFileConversionResult)2;
		string resultString = string.Empty;
		string errorString = string.Empty;
		Guid guid;
		Guid htmlLayoutStylesFieldId;
		try
		{
			guid = new Guid(rcaProperties.SelectedPageField);
			htmlLayoutStylesFieldId = new Guid(rcaProperties.SelectedStylesField);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1630894449u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "malformed Guid for the selected page or styles field: {0}", ex.Message);
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorPagificationNotSetup"));
		}
		PublishingPage publishingPage = null;
		try
		{
			publishingPage = AddPublishingPage(newPageName, layoutFromWeb, folder);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULSEvent.eventCmsRcaErrorAddingPage_sss.Send(newPageName, Url, ((object)ex3).ToString());
			throw;
		}
		bool flag = false;
		try
		{
			object obj = ((SPItem)publishingPage.ListItem).Fields[guid];
			if (obj != null)
			{
				flag = true;
				publishingPage.ListItem[guid] = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("PagificationDocumentDefaultText");
				publishingPage.ListItem.Properties["RcaPostProcessError"] = Microsoft.SharePoint.Publishing.Internal.Resources.GetString("PagificationUnspecifiedError");
				publishingPage.Update();
			}
		}
		catch (ArgumentException)
		{
			flag = false;
		}
		if (!flag)
		{
			ULS.SendTraceTag(1630894451u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "could not find field {0} in page layout {1} - pagification setup incorrectly !!!", rcaProperties.SelectedPageField, rcaProperties.SelectedPageLayout);
			ULSEvent.eventCmsRcaFieldNotFoundInLayout_ss.Send(rcaProperties.SelectedPageField, rcaProperties.SelectedPageLayout);
			deletePublishingPageById(((SPItem)publishingPage.ListItem).ID);
			throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetString("ErrorPagificationNotSetup"));
		}
		CrossSiteIdentifier crossSiteIdentifier = new CrossSiteIdentifier(site.ID, fileWeb.ID, fileToConvert.UniqueId);
		string transformationContext = TransformDoneHandler.PreparePostProcessing(guid, htmlLayoutStylesFieldId, publishingPage.ListItem.Web.Site.ID, publishingPage.ListItem.Web.ID, publishingPage.Url, isUpdate: false);
		string fullConverterSettingsXmlString = RcaUtilities.GetFullConverterSettingsXmlString(fileToConvert.ParentFolder.ServerRelativeUrl, rcaProperties.ConverterSpecificSettings, transformationContext, Web.Site, transformerId);
		RcaUtilities.LogToSqm(transformerId, priority, rcaProperties, isUpdate: false);
		try
		{
			val = RcaUtilities.DoSyncConversionWithAsyncRetry(fileToConvert, transformerId, fullConverterSettingsXmlString, priority);
		}
		catch (SPException ex5)
		{
			SPException ex6 = ex5;
			ULS.SendTraceTag(1630894453u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Sharepoint exception during conversion: {0}\nat\n{1}", ((Exception)(object)ex6).Message, ((Exception)(object)ex6).StackTrace);
			val = (SPFileConversionResult)7;
		}
		catch (DocumentToPublishingPageConversionException)
		{
			deletePublishingPageById(((SPItem)publishingPage.ListItem).ID);
			throw;
		}
		publishingPage = GetPublishingPage(((SPItem)publishingPage.ListItem).ID);
		if ((int)val == 0 && publishingPage.ListItem.Properties["ConversionLog"] != null)
		{
			resultString = publishingPage.ListItem.Properties["ConversionLog"].ToString();
		}
		if (publishingPage.ListItem.Properties["RcaPostProcessError"] != null)
		{
			errorString = publishingPage.ListItem.Properties["RcaPostProcessError"].ToString();
			if ((int)val == 0)
			{
				val = (SPFileConversionResult)7;
			}
		}
		if ((int)val != 0)
		{
			deletePublishingPageById(((SPItem)publishingPage.ListItem).ID);
			RcaUtilities.CheckAndThrowConversionFailureException(val, errorString, null, publishingPage);
		}
		publishingPage.ListItem.Properties.Add("RcaSourceDocId", crossSiteIdentifier.ToString());
		publishingPage.ListItem.Properties.Remove("ConversionLog");
		publishingPage.Update();
		CrossSiteIdentifier pageId = new CrossSiteIdentifier(Web.Site.ID, Web.ID, publishingPage.ListItem.UniqueId);
		SPList obj2 = fileWeb.Lists[fileToConvert.ParentFolder.ContainingDocumentLibrary];
		SPDocumentLibrary val2 = (SPDocumentLibrary)(object)((obj2 is SPDocumentLibrary) ? obj2 : null);
		RcaUtilities.WriteLinkDataToSourceFile(fileToConvert, pageId, ((SPList)val2).EnableVersioning, publishingPage.Uri.AbsoluteUri);
		RcaUtilities.CheckAndThrowConversionFailureException(val, null, resultString, publishingPage);
		ULS.SendTraceTag(1630894454u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingWeb.AddPublishingPage successfully created pagename {0} from file {1} using transformer {2}", newPageName, fileToConvert.Item.Url, transformerId.ToString());
		return publishingPage;
	}

	public PublishingPageCollection GetPublishingPages()
	{
		GetPublishingListWithCleanup(PublishingListType.Pages);
		return GetPublishingPages(0u);
	}

	public PublishingPageCollection GetPublishingPages(SPQuery query)
	{
		CommonUtilities.ConfirmNotNull(query, "query");
		return getPublishingPages(query, throwExceptionOnInvalidWeb: true);
	}

	internal PublishingPageCollection GetPublishingPages(SPQuery query, bool throwExceptionOnInvalidWeb)
	{
		CommonUtilities.ConfirmNotNull(query, "query");
		return getPublishingPages(query, throwExceptionOnInvalidWeb);
	}

	public PublishingPageCollection GetPublishingPages(uint rowLimit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.RowLimit = rowLimit;
		StringBuilder stringBuilder = new StringBuilder("<Where>");
		QueryBuilderHelper.AddExcludeFolderToQuery(stringBuilder);
		stringBuilder.Append("</Where>");
		val.Query = stringBuilder.ToString();
		return getPublishingPages(val, throwExceptionOnInvalidWeb: true);
	}

	public PublishingPageCollection GetPublishingPages(string camlQueryXml)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(camlQueryXml, "camlQueryXml");
		SPQuery val = new SPQuery();
		val.Query = camlQueryXml;
		return getPublishingPages(val, throwExceptionOnInvalidWeb: true);
	}

	public PublishingPageCollection GetPublishingPages(string camlQueryXml, uint rowLimit)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(camlQueryXml, "camlQueryXml");
		SPQuery val = new SPQuery();
		val.Query = camlQueryXml;
		val.RowLimit = rowLimit;
		return getPublishingPages(val, throwExceptionOnInvalidWeb: true);
	}

	public static bool IsPublishingWeb(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
		ICachedArea cachedArea = manager.ObjectFactory.CreateObject(GetPublishingWeb(web));
		return cachedArea.IsArea;
	}

	internal static bool ReturnIsPublishingWebProperty(SPWeb web)
	{
		return CommonUtilities.GetBooleanProperty(web.AllProperties, "__PublishingFeatureActivated", defaultValue: false);
	}

	internal void CloseParentWebIfNotFromParentPool()
	{
		if (parentWebPool == null)
		{
			ParentPublishingWeb.Close();
		}
	}

	internal int GetEffectiveAnonymousPageCacheProfileId()
	{
		return GetEffectivePageCacheProfileId(anonUserProfile: true);
	}

	internal int GetEffectiveAuthenticatedPageCacheProfileId()
	{
		return GetEffectivePageCacheProfileId(anonUserProfile: false);
	}

	private int GetEffectivePageCacheProfileId(bool anonUserProfile)
	{
		SPSite site = Web.Site;
		SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(site);
		if (siteCacheSettings.AllowPublishingWebPageOverrides)
		{
			ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(site).ObjectFactory;
			ICachedArea cachedArea = objectFactory.CreateObject(this);
			int num;
			do
			{
				num = (anonUserProfile ? cachedArea.AnonymousPageCacheProfileId : cachedArea.AuthenticatedPageCacheProfileId);
				if (cachedArea.ParentID == null)
				{
					break;
				}
				cachedArea = cachedArea.Parent as ICachedArea;
			}
			while (num == -1);
			if (num != -1)
			{
				return num;
			}
		}
		if (!anonUserProfile)
		{
			return siteCacheSettings.GetAuthenticatedPageCacheProfileId(Web.Site);
		}
		return siteCacheSettings.GetAnonymousPageCacheProfileId(Web.Site);
	}

	internal SPList GetPublishingListWithCleanup(PublishingListType list)
	{
		return GetPublishingListWithCleanup(list, throwExceptionOnInvalidWeb: true);
	}

	internal SPList GetPublishingListWithCleanup(PublishingListType list, bool throwExceptionOnInvalidWeb)
	{
		//IL_0046: Expected O, but got Unknown
		Guid publishingListId = GetPublishingListId(list);
		bool flag = false;
		try
		{
			if (publishingListId != Guid.Empty)
			{
				return currentWeb.Lists[publishingListId];
			}
			if (!throwExceptionOnInvalidWeb)
			{
				return null;
			}
		}
		catch (ArgumentException)
		{
			CleanupInternalIDs(this);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (-2130575322 == ex3.ErrorCode)
			{
				flag = true;
				CleanupInternalIDs(this);
			}
		}
		if (publishingListId == Guid.Empty)
		{
			CleanupInternalIDs(this);
		}
		Guid guid = publishingListId;
		publishingListId = GetPublishingListId(list);
		if (publishingListId == Guid.Empty || (flag && publishingListId == guid))
		{
			if (throwExceptionOnInvalidWeb)
			{
				throw new InvalidPublishingWebException(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorInvalidAreaMissingDocumentLibrary", GetPublishingListTitle(list)));
			}
			return null;
		}
		return currentWeb.Lists[publishingListId];
	}

	private static string GetPublishingListTitle(PublishingListType list)
	{
		string text = null;
		return list switch
		{
			PublishingListType.Documents => Microsoft.SharePoint.Publishing.Internal.Resources.GetString(Microsoft.SharePoint.Publishing.Internal.ResourceFileType.Templates, "ListNameDocuments"), 
			PublishingListType.Images => Microsoft.SharePoint.Publishing.Internal.Resources.GetString(Microsoft.SharePoint.Publishing.Internal.ResourceFileType.Templates, "ListNameImages"), 
			PublishingListType.Pages => Microsoft.SharePoint.Publishing.Internal.Resources.GetString(Microsoft.SharePoint.Publishing.Internal.ResourceFileType.Templates, "PagesListDisplayName"), 
			PublishingListType.SiteCollectionDocuments => Microsoft.SharePoint.Publishing.Internal.Resources.GetString(Microsoft.SharePoint.Publishing.Internal.ResourceFileType.Templates, "ListNameRootDocuments"), 
			PublishingListType.SiteCollectionImages => Microsoft.SharePoint.Publishing.Internal.Resources.GetString(Microsoft.SharePoint.Publishing.Internal.ResourceFileType.Templates, "ListNameRootImages"), 
			PublishingListType.PublishedLinks => Microsoft.SharePoint.Publishing.Internal.Resources.GetString(Microsoft.SharePoint.Publishing.Internal.ResourceFileType.Templates, "PublishedLinksListName"), 
			_ => throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorInvalidPublishingListType", list.ToString()), "list"), 
		};
	}

	private Guid GetPublishingListId(PublishingListType list)
	{
		Guid empty = Guid.Empty;
		return list switch
		{
			PublishingListType.Documents => DocumentsListId, 
			PublishingListType.Images => ImagesListId, 
			PublishingListType.Pages => PagesListId, 
			PublishingListType.SiteCollectionDocuments => SiteCollectionDocumentsListId, 
			PublishingListType.SiteCollectionImages => SiteCollectionImagesListId, 
			PublishingListType.PublishedLinks => PublishedLinksListId, 
			_ => throw new ArgumentException(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ErrorInvalidPublishingListType", list.ToString()), "list"), 
		};
	}

	public void Update()
	{
		if (updateWeb)
		{
			currentWeb.Update();
			allWebProperties = null;
			updateWeb = false;
		}
		if (rootFolder != null && updateRootFolder)
		{
			rootFolder.Update();
			updateRootFolder = false;
		}
		if (pagesFolder != null && updatePagesFolder)
		{
			pagesFolder.Update();
			updatePagesFolder = false;
		}
	}

	private PublishingPageCollection getPublishingPages(SPQuery query, bool throwExceptionOnInvalidWeb)
	{
		SPList publishingListWithCleanup = GetPublishingListWithCleanup(PublishingListType.Pages, throwExceptionOnInvalidWeb);
		if (publishingListWithCleanup == null)
		{
			return null;
		}
		query.DatesInUtc = true;
		return new PublishingPageCollection(publishingListWithCleanup, query);
	}

	internal bool GetBooleanProperty(string propName, bool defaultValue)
	{
		EnsureWebProperties();
		return CommonUtilities.GetBooleanProperty(allWebProperties, propName, defaultValue);
	}

	internal void SetBooleanProperty(string propName, bool newValue)
	{
		EnsureWebProperties();
		CommonUtilities.SetBooleanProperty(allWebProperties, propName, newValue);
		updateWeb = true;
	}

	internal int GetIntProperty(string propName, int defaultValue)
	{
		EnsureWebProperties();
		return CommonUtilities.GetIntProperty(allWebProperties, propName, defaultValue);
	}

	internal void SetIntProperty(string propName, int newValue)
	{
		EnsureWebProperties();
		CommonUtilities.SetIntProperty(allWebProperties, propName, newValue);
		updateWeb = true;
	}

	internal string GetStringProperty(string propName, string defaultValue)
	{
		EnsureWebProperties();
		return CommonUtilities.GetStringProperty(allWebProperties, propName, defaultValue);
	}

	internal void SetStringProperty(string propName, string newValue)
	{
		EnsureWebProperties();
		ProvisioningHelper.AddOrUpdateWebProperty(currentWeb.Url, allWebProperties, propName, newValue);
		updateWeb = true;
	}

	internal Guid GetGuidProperty(string propName, Guid defaultValue)
	{
		EnsureWebProperties();
		return GetGuidProperty(allWebProperties, propName, defaultValue);
	}

	internal static Guid GetGuidProperty(Hashtable allWebProperties, string propName, Guid defaultValue)
	{
		return CommonUtilities.GetGuidProperty(allWebProperties, propName, defaultValue);
	}

	private void SetGuidProperty(string propName, Guid newValue)
	{
		EnsureWebProperties();
		ProvisioningHelper.AddOrUpdateWebProperty(currentWeb.Url, allWebProperties, propName, newValue);
		updateWeb = true;
	}

	internal static void SetPublishingWebDefaults(PublishingWeb area)
	{
		SPWeb web = area.Web;
		try
		{
			SPFeature val = null;
			try
			{
				val = area.Web.Features[FeatureIds.Publishing];
			}
			catch (ArgumentException)
			{
			}
			if (val == null)
			{
				web.Features.Add(FeatureIds.Publishing);
			}
		}
		catch (DuplicateNameException)
		{
		}
	}

	internal void EnsureWebProperties()
	{
		if (allWebProperties == null)
		{
			allWebProperties = currentWeb.AllProperties;
		}
	}

	private void EnsureRootFolder()
	{
		if (rootFolder == null)
		{
			rootFolder = Web.RootFolder;
		}
	}

	private void EnsurePagesFolder()
	{
		if (pagesFolder == null)
		{
			pagesFolder = PagesList.RootFolder;
		}
	}

	public static Guid GetPagesListId(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		Guid guid = Guid.Empty;
		ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
		ICachedArea cachedArea = manager.ObjectFactory.TryGetObject<ICachedArea>(CachedAreaUtils.GetAreaId(web));
		if (cachedArea != null)
		{
			guid = cachedArea.PagesListId;
		}
		if (guid == Guid.Empty)
		{
			PublishingWeb publishingWeb = GetPublishingWeb(web);
			guid = publishingWeb.PagesListId;
		}
		return guid;
	}

	public static string GetPagesListName(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		string text = null;
		ICacheManager manager = CacheManagerFactory.GetManager(web.Site);
		ICachedArea cachedArea = manager.ObjectFactory.TryGetObject<ICachedArea>(CachedAreaUtils.GetAreaId(web));
		if (cachedArea != null)
		{
			text = cachedArea.PagesListName;
		}
		if (string.IsNullOrEmpty(text))
		{
			PublishingWeb publishingWeb = GetPublishingWeb(web);
			text = publishingWeb.PagesListName;
		}
		return text;
	}

	internal static void RemoveProperty(Hashtable properties, string propertyKey)
	{
		if (properties.ContainsKey(propertyKey))
		{
			properties.Remove(propertyKey);
		}
	}

	internal static void RemovePublishingWebProperties(SPWeb web)
	{
		ULS.SendTraceTag(913799474u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Start AreaProvisioner.RemovePublishingWebProperties().");
		Hashtable allProperties = web.AllProperties;
		RemoveProperty(allProperties, "__PageLayouts");
		RemoveProperty(allProperties, "__AllowSpacesInNewPageName");
		RemoveProperty(allProperties, "__AnonymousPageCacheProfileUrl");
		RemoveProperty(allProperties, "__AuthenticatedPageCacheProfileUrl");
		RemoveProperty(allProperties, "__WebTemplates");
		RemoveProperty(allProperties, "__DefaultImageGallery");
		RemoveProperty(allProperties, "__DocumentsListId");
		RemoveProperty(allProperties, "__ImagesListId");
		RemoveProperty(allProperties, "__InheritsAlternateCssUrl");
		RemoveProperty(allProperties, "__InheritWebTemplates");
		RemoveProperty(allProperties, "__InheritsCustomMasterUrl");
		RemoveProperty(allProperties, "__InheritsMasterUrl");
		RemoveProperty(allProperties, "__InSourceHierarchy");
		RemoveProperty(allProperties, "__PagesListId");
		RemoveProperty(allProperties, PageUtility.PropNamePagesListName);
		RemoveProperty(allProperties, "__PublishingFeatureActivated");
		RemoveProperty(allProperties, "__PublishingPagesApprovalWorkflowId");
		RemoveProperty(allProperties, "__PublishingImagesApprovalWorkflowId");
		RemoveProperty(allProperties, "__PublishingDocumentsApprovalWorkflowId");
		web.Update();
		ULS.SendTraceTag(913799475u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "End AreaProvisioner.RemovePublishingWebProperties().");
	}

	private StringCollection GetGroupedPublishingWebUrls(string groupId)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		StringCollection strCol = new StringCollection();
		if (!string.IsNullOrEmpty(groupId))
		{
			string siteUrl = Web.Site.Url;
			Guid webId = Web.ID;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(siteUrl);
				try
				{
					SPWeb val2 = val.OpenWeb(webId);
					try
					{
						SPList relationshipList = RelationshipListUtility.GetRelationshipList(val.RootWeb);
						GetGroupedPublishingWebUrlsHelper(relationshipList, val2, groupId, ref strCol);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
		}
		return strCol;
	}

	private StringCollection GetGroupedPublishingWebUrlsFromVariationContext(string groupId)
	{
		StringCollection strCol = new StringCollection();
		if (!string.IsNullOrEmpty(groupId))
		{
			SPWeb rootWeb = VariationContext.RootWeb;
			SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
			GetGroupedPublishingWebUrlsHelper(relationshipList, Web, groupId, ref strCol);
		}
		return strCol;
	}

	private void GetGroupedPublishingWebUrlsHelper(SPList relationshipList, SPWeb web, string groupId, ref StringCollection strCol)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		SPListItemCollection relationshipListEntriesWithGroupId = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, groupId);
		string url = Web.Url;
		string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(url);
		siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
		bool flag = false;
		foreach (SPListItem item2 in (SPBaseCollection)relationshipListEntriesWithGroupId)
		{
			SPListItem item = item2;
			string objectUrlProperty = RelationshipListUtility.GetObjectUrlProperty(item);
			if (string.IsNullOrEmpty(objectUrlProperty))
			{
				continue;
			}
			string siteRelativeUrlFromFullUrl2 = CommonUtilities.GetSiteRelativeUrlFromFullUrl(objectUrlProperty);
			siteRelativeUrlFromFullUrl2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl2);
			if (string.Compare(siteRelativeUrlFromFullUrl, siteRelativeUrlFromFullUrl2, StringComparison.OrdinalIgnoreCase) != 0)
			{
				if (!strCol.Contains(objectUrlProperty))
				{
					strCol.Add(objectUrlProperty);
				}
			}
			else
			{
				flag = true;
			}
		}
		if (!flag)
		{
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
			{
				PublishingWeb publishingWeb = GetPublishingWeb(web);
				publishingWeb.VariationGroupId = string.Empty;
				publishingWeb.Web.Update();
			});
		}
	}

	internal VariationLabel EvaluateLabelBasedOnLocation()
	{
		CachedVariationSettings variationSettings = CachedVariationSettings.CreateVariationSettings(Web.Site);
		return EvaluateLabelBasedOnLocation(variationSettings);
	}

	private VariationLabel EvaluateLabelBasedOnLocation(CachedVariationSettings variationSettings)
	{
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(Web.Url);
		siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
		ReadOnlyCollection<VariationLabel> labels = variationSettings.Labels;
		string rootPublishingWebUrl = variationSettings.RootPublishingWebUrl;
		VariationLabel result = null;
		if (labels != null && !string.IsNullOrEmpty(rootPublishingWebUrl))
		{
			foreach (VariationLabel item in labels)
			{
				string text = item.TopWebUrl;
				if (string.IsNullOrEmpty(text))
				{
					text = CommonUtilities.ConcatUrls(rootPublishingWebUrl, item.Title);
				}
				text = CommonUtilities.GetSiteRelativeUrlFromFullUrl(text);
				text = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(text);
				if (siteRelativeUrlFromFullUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	public PublishingWeb GetVariation(VariationLabel varlabel)
	{
		return GetVariation(varlabel, forceRefresh: false);
	}

	public PublishingWeb GetVariation(VariationLabel varlabel, bool forceRefresh)
	{
		CommonUtilities.ConfirmNotNull(varlabel, "varlabel");
		if (!string.IsNullOrEmpty(varlabel.TopWebUrl))
		{
			string serverRelativeUrlFromFullUrl = CommonUtilities.GetServerRelativeUrlFromFullUrl(varlabel.TopWebUrl);
			string value = CommonUtilities.EnsureEndsWithPathSeparator(serverRelativeUrlFromFullUrl);
			if (forceRefresh)
			{
				variationPublishingWebUrls = null;
			}
			StringEnumerator enumerator = VariationPublishingWebUrls.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					string serverRelativeUrlFromFullUrl2 = CommonUtilities.GetServerRelativeUrlFromFullUrl(current);
					string text = CommonUtilities.EnsureEndsWithPathSeparator(serverRelativeUrlFromFullUrl2);
					if (text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
					{
						return GetPublishingWeb(new Uri(current), Web.Site);
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return null;
	}

	public string GetVariationUrlFromSourceUrl(string sourceUrl)
	{
		string result = sourceUrl;
		if (Label != null && !Label.IsSource)
		{
			PublishingWeb publishingWeb = null;
			try
			{
				publishingWeb = getPublishingWebFromServerRelativeUrlWithinSite(sourceUrl);
				if (publishingWeb != null && publishingWeb.Label != null && publishingWeb.Label.IsSource)
				{
					PublishingWeb variation = publishingWeb.GetVariation(Label);
					if (variation != null)
					{
						result = variation.Web.ServerRelativeUrl;
						variation.Close();
					}
				}
			}
			finally
			{
				publishingWeb?.Close();
			}
		}
		return result;
	}

	internal string GetSourceServerRelativeUrl(string siteRelExpr)
	{
		siteRelExpr = "/" + siteRelExpr.Substring("~sitecollection/".Length);
		siteRelExpr = SPUrlUtility.CombineUrl(Web.Site.ServerRelativeUrl, siteRelExpr);
		return siteRelExpr;
	}

	internal string GetTargetSiteRelativeExpression(string serverRelUrl)
	{
		string serverRelativeUrl = Web.Site.ServerRelativeUrl;
		string text = serverRelUrl.Substring(serverRelativeUrl.Length);
		if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(1);
		}
		return "~sitecollection/" + text;
	}

	private PublishingWeb getPublishingWebFromServerRelativeUrlWithinSite(string pubWebUrl)
	{
		string empty = string.Empty;
		SPSite site = Web.Site;
		empty = site.MakeFullUrl(pubWebUrl);
		PublishingWeb publishingWeb = null;
		try
		{
			return GetPublishingWeb(new Uri(empty), site);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(947288176u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWeb.getPublishingWebFromServerRelativeUrlWithinSite: PublishingWeb.GetPublishingWeb() failed with URL: {0}", empty);
			return null;
		}
	}

	private string GetVariationRootPublishingWebUrl()
	{
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(Web.Site.ID);
		return cachedVariationSettings.RootPublishingWebUrl;
	}

	private void EnsureVariationInfo()
	{
		isInVariationHierarchy = false;
		isVariationHome = false;
		string variationRootPublishingWebUrl = GetVariationRootPublishingWebUrl();
		if (!string.IsNullOrEmpty(variationRootPublishingWebUrl))
		{
			string text = CommonUtilities.EnsureEndsWithPathSeparator(Web.ServerRelativeUrl);
			string value = CommonUtilities.EnsureEndsWithPathSeparator(CommonUtilities.GetSiteRelativeUrlFromFullUrl(variationRootPublishingWebUrl));
			isInVariationHierarchy = text.StartsWith(value, StringComparison.OrdinalIgnoreCase) && !text.Equals(value, StringComparison.OrdinalIgnoreCase);
			isVariationHome = text.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		isInVariationHierarchyInitialized = true;
	}

	internal void CreateVariationsDeepForChildWebs(CachedVariationSettings variationSettings, VariationLabel varlabel, bool isCreateHierarchies, List<VariationCreateUpdateError> errors)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		if (!isCreateHierarchies || varlabel.HierarchyCreationMode != VariationLabel.HierarchyCreation.RootSitesOnly)
		{
			string thisWebUrl = CommonUtilities.EnsureEndsWithPathSeparator(Url);
			VariationContext.TimerJobUtility.ProcessSite(VariationContext.RootSite, delegate(SPSite rootSite)
			{
				VariationContext.TimerJobUtility.ProcessSite(rootSite, delegate(SPWeb web)
				{
					string text = CommonUtilities.EnsureEndsWithPathSeparator(web.Url);
					bool flag = IsPublishingWeb(web);
					if (!text.StartsWith(thisWebUrl, StringComparison.OrdinalIgnoreCase) || text.Equals(thisWebUrl, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(74641u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildWebs:Skipping web {0} because it's not in the source hierarchy", text);
					}
					else if (!flag)
					{
						errors.Add(new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnTargetUnsupported, variationSettings.SiteCompatibilityLevel, text, varlabel.Title));
						ULS.SendTraceTag(1159512u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildWebs:Skipping web {0} because it's not a publishing web", text);
					}
					else
					{
						PublishingWeb publishingWeb = GetPublishingWeb(web);
						if (!publishingWeb.IsMarkedAsInVariationSourceHierarchy)
						{
							ULS.SendTraceTag(129169u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildWebs:Skipping web {0} because it does not participate in variations. This could be because it an ancestor of this web is not a publishing web. This can also indicate that this publishing web was not provisioned propertly. ", web.Url);
						}
						else
						{
							ULS.SendTraceTag(1651913593u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildWebs() Begins. sourcePubWeb: {0}, varlabel: {1}", publishingWeb.Url, varlabel.Title);
							try
							{
								List<VariationLabel> list = new List<VariationLabel> { varlabel };
								VariationWorkItemHelper.EnqueueCreateTargetWebWorkItem(rootSite, publishingWeb.Web, VariationJobType.CreateContentOnly, string.Empty, isCreateHierarchies, new ReadOnlyCollection<VariationLabel>(list), variationSettings);
							}
							catch (VariationsOperationException ex)
							{
								ULS.SendTraceTag(1651913594u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildWebs() caught VariationsOperationException at web '{0}' with : {1}", publishingWeb.Url, ex.Message);
								errors.Add(ex.VariationsError);
							}
							ULS.SendTraceTag(1651913776u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildWebs() Ends. sourcePubWeb: {0}, varlabel: {1}", publishingWeb.Url, varlabel.Title);
						}
					}
				}, delegate(SPWeb web, Exception e)
				{
					if (web != null)
					{
						ULS.SendTraceTag(1651913777u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "PublishingWeb::CreateVariationsDeepForChildWebs() caught Exception at web '{0}' with : {1}", web.Url, e.Message);
					}
					else
					{
						ULS.SendTraceTag(1702454320u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "PublishingWeb::CreateVariationsDeepForChildWebs() caught Exception with : {0}", e.Message);
					}
					return true;
				});
			});
		}
		if (!VariationContext.TimerJobUtility.Cancelled && IsVariationTopWeb(variationSettings, checkStandalone: false))
		{
			VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationsDeepForChildWebs_BeforeRelListUpdate", (Exception)new SPException());
			RelationshipListUtility.UpdatePendingRelationshipEntry(VariationContext.RootSite, new Guid(VariationGroupId), varlabel.ItemUniqueId, null, null, RelationshipType.SPWeb, VariationCreationStatus.Completed);
		}
	}

	internal void CreateVariationsDeepForCurrentPages(CachedVariationSettings variationSettings, VariationLabel varlabel, bool isCreateHierarchies, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		List<VariationLabel> varlabels = new List<VariationLabel>();
		varlabels.Add(varlabel);
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessLists(Web.Lists, delegate(SPList list)
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			if (list.ID != PagesListId && MultiLingualResourceList.IsMultiLingualResource(list))
			{
				ULS.SendTraceTag(74642u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "PublishingWeb::CreateVariationsDeepForCurrentPages() Enqueueing work items for resource list: {0} in web {1}.", list.Title, Web.ServerRelativeUrl);
				MultiLingualResourceList resourceList = new MultiLingualResourceList(list);
				VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationsDeepForCurrentPages_BeforeEnqueueListWorkItem", (Exception)new SPException());
				VariationWorkItemHelper.EnqueueCreateListWorkItem(VariationContext.RootSite, Web, resourceList, isCreateHierarchies, new ReadOnlyCollection<VariationLabel>(varlabels));
			}
			else
			{
				ULS.SendTraceTag(74643u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForCurrentPages() Skipping work items for list: {0} in web {1} because it was not nominated as a resource.", list.Title, Web.ServerRelativeUrl);
			}
		}, delegate(SPList list, Exception e)
		{
			ULS.SendTraceTag(74644u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "PublishingWeb::CreateVariationsDeepForCurrentPages() Failed to process list {0} : {1}", list.Title, e.Message);
			errors.Add(new VariationCreateUpdateError(VariationCreateUpdateError.Type.ItemSpawnUnknownException, variationSettings.SiteCompatibilityLevel, list.Title, varlabel.Title));
			return false;
		});
		SPList pagesList = PagesList;
		MultiLingualResourceList.NominateResource(pagesList, updateRootFolder: true);
		ULS.SendTraceTag(74646u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForCurrentPages() Enqueueing work items for pages list: {0} in web {1}.", pagesList.Title, Web.ServerRelativeUrl);
		VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationsDeepForCurrentPages_BeforeEnqueuePagesListWorkItem", (Exception)new SPException());
		VariationWorkItemHelper.EnqueueCreateListWorkItem(VariationContext.RootSite, Web, new MultiLingualResourceList(pagesList), isCreateHierarchies, new ReadOnlyCollection<VariationLabel>(varlabels));
		lroLogger.AddSuccess(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("VariationsSpawnSiteComplete", Url, varlabel.Title));
	}

	internal void CreateVariationsDeepForChildren(CachedVariationSettings variationSettings, PublishingWeb sourceParentPubWeb, VariationLabel varlabel, bool isCreateHierarchies, bool createChildWebs, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		ULS.SendTraceTag(946305146u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildren() Begins. sourceParentPubWeb: {0}, varlabel: {1}", sourceParentPubWeb.Url, varlabel.Title);
		if (!VariationContext.TimerJobUtility.Cancelled && createChildWebs)
		{
			CreateVariationsDeepForChildWebs(variationSettings, varlabel, isCreateHierarchies, errors);
		}
		if (!VariationContext.TimerJobUtility.Cancelled && varlabel.HierarchyCreationMode == VariationLabel.HierarchyCreation.SitesAndPages)
		{
			CreateVariationsDeepForCurrentPages(variationSettings, varlabel, isCreateHierarchies, lroLogger, errors);
		}
		ULS.SendTraceTag(946305332u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeepForChildren() Ends. sourceParentPubWeb: {0}, varlabel: {1}", sourceParentPubWeb.Url, varlabel.Title);
	}

	internal static string GetVariationPageLayoutTableKey(string varLabelName, string pageLayoutName)
	{
		return varLabelName + "_" + pageLayoutName;
	}

	internal static string GetVariationPageLayoutTableCTIdKey(string varLabelName, string contentTypeId)
	{
		return varLabelName + "_" + contentTypeId;
	}

	internal unsafe static Hashtable CreateVariationPageLayoutTable(VariationLabel varLabel)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Hashtable hashtable = null;
		hashtable = new Hashtable(StringComparer.OrdinalIgnoreCase);
		SPSite rootSite = VariationContext.RootSite;
		PublishingSite publishingSite = new PublishingSite(rootSite);
		PageLayoutCollection pageLayouts = publishingSite.GetPageLayouts(excludeObsolete: true);
		string title = varLabel.Title;
		string varLabelName = title.ToLowerInvariant();
		foreach (PageLayout item in pageLayouts)
		{
			string name = item.Name;
			string text = name.ToLowerInvariant();
			SPContentTypeId associatedContentTypeId = item.AssociatedContentTypeId;
			string variationPageLayoutTableKey = GetVariationPageLayoutTableKey(varLabelName, text);
			string variationPageLayoutTableCTIdKey = GetVariationPageLayoutTableCTIdKey(varLabelName, ((object)(*(SPContentTypeId*)(&associatedContentTypeId))/*cast due to .constrained prefix*/).ToString());
			string textFieldValue = CommonUtilities.GetTextFieldValue(item.ListItem, FieldId.AssociatedVariations);
			string[] array = textFieldValue.Split(',');
			hashtable.Add(text, ((object)(*(SPContentTypeId*)(&associatedContentTypeId))/*cast due to .constrained prefix*/).ToString());
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (string.Compare(text2.Trim(), title, StringComparison.OrdinalIgnoreCase) == 0)
				{
					hashtable.Add(variationPageLayoutTableKey, name);
					if (!hashtable.Contains(variationPageLayoutTableCTIdKey))
					{
						hashtable.Add(variationPageLayoutTableCTIdKey, name);
					}
					break;
				}
			}
		}
		return hashtable;
	}

	internal void CreateVariationHierarchies(CachedVariationSettings variationSettings, ReadOnlyCollection<VariationLabel> varLabels, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		ULS.SendTraceTag(946305333u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Begin PublishingWeb::CreateVariationHierarchies(), topweb = '{0}'. ", Url);
		if (!IsMarkedAsInVariationSourceHierarchy)
		{
			ULS.SendTraceTag(946305334u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "End PublishingWeb::CreateVariationHierarchies(), web = '{0}'. Early termination because PublishingWeb is not in SourceHierarchy.", Url);
			return;
		}
		if (!IsVariationTopWeb(variationSettings, checkStandalone: false))
		{
			ULS.SendTraceTag(74647u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "End PublishingWeb::CreateVariationHierarchies(), web = '{0}'. Early termination because PublishingWeb is not the top web in Source Hierarchy.", Url);
			return;
		}
		Guid groupId = (string.IsNullOrEmpty(VariationGroupId) ? Web.ID : new Guid(VariationGroupId));
		foreach (VariationLabel varLabel in varLabels)
		{
			if (!varLabel.IsSource)
			{
				ULS.SendTraceTag(1651913785u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationHierarchies(), web = '{0}'. Begin process varLabel = '{1}'. ", Url, varLabel.Title);
				VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationHierarchies_BeforeAddToRelList", (Exception)new SPException());
				RelationshipListUtility.AddPendingRelationshipListEntry(VariationContext.RootSite, groupId, varLabel.ItemUniqueId, RelationshipType.SPWeb, isCreateHierarchies: true);
				CreateVariationSiteHierarchy(variationSettings, varLabel, createChildWebs: true, isCreateHierarchies: true, lroLogger, errors);
				VariationsEmail.SendEmailForVariationLabelCreationSuccess(variationSettings, varLabel, this);
			}
		}
		ULS.SendTraceTag(946305337u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingWeb::CreateVariationsDeep() web = '{0}'. ", Url);
	}

	internal void CreateVariationSiteHierarchy(CachedVariationSettings variationSettings, VariationLabel varLabel, bool createChildWebs, bool isCreateHierarchies, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		if (!VariationContext.TimerJobUtility.Cancelled)
		{
			try
			{
				CreateVariationWithDefaultTitleUrl(variationSettings, varLabel, isCreateHierarchies, lroLogger);
			}
			catch (VariationsOperationException ex)
			{
				if (ex.VariationsError.ErrorType != VariationCreateUpdateError.Type.SiteSpawnTargetVariationExists)
				{
					throw;
				}
				ULS.SendTraceTag(1950750u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationSiteHierarchy(), web = '{0}', varLabel = '{1}' - top web appears to be created by a previous instance but not yet completed", Url, varLabel.Title);
			}
		}
		if (!VariationContext.TimerJobUtility.Cancelled && (!isCreateHierarchies || varLabel.HierarchyCreationMode != VariationLabel.HierarchyCreation.RootSitesOnly))
		{
			CreateVariationsDeepForChildren(variationSettings, this, varLabel, isCreateHierarchies: true, createChildWebs, lroLogger, errors);
		}
		varLabel.MarkHierarchyAsCreatedIfComplete(Web.Site, Web.Site.RootWeb, lroLogger);
		ULS.SendTraceTag(1651913826u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationsDeep(), web = '{0}'. End process varLabel = '{1}'. ", Url, varLabel.Title);
	}

	internal void CreateVariationWithDefaultTitleUrl(CachedVariationSettings variationSettings, VariationLabel varlabel, bool isCreateHierarchies, IVariationsLog lroLogger)
	{
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		CommonUtilities.ConfirmNotNull(varlabel, "varlabel");
		ULS.SendTraceTag(1651913827u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PublishingWeb::CreateVariationWithDefaultTitleUrl(), web = '{0}' and varLabel = '{1}'. ", Url, varlabel.Title);
		PublishingWeb publishingWeb = null;
		PublishingWeb publishingWeb2 = null;
		try
		{
			SPWeb variationRootWeb = VariationContext.VariationRootWeb;
			publishingWeb = ParentPublishingWeb;
			string variantTitle;
			string variantUrlName;
			if (publishingWeb.IsSameSite(variationRootWeb))
			{
				variantTitle = varlabel.DisplayName;
				variantUrlName = varlabel.Title;
			}
			else
			{
				variantTitle = Title;
				variantUrlName = SPUtility.GetUrlFileName(Web.ServerRelativeUrl);
			}
			publishingWeb2 = CreateVariationWithSpecificTitleUrl(variationSettings, varlabel, variantUrlName, variantTitle, isCreateHierarchies, lroLogger);
		}
		finally
		{
			if (publishingWeb2 != null)
			{
				CloseFull(publishingWeb2);
			}
			if (publishingWeb != null)
			{
				CloseFull(publishingWeb);
			}
		}
		ULS.SendTraceTag(1651913828u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingWeb::CreateVariationWithDefaultTitleUrl(), web = '{0}' and varLabel = '{1}'. ", Url, varlabel.Title);
	}

	internal PublishingWeb CreateVariationWithSpecificTitleUrl(CachedVariationSettings variationSettings, VariationLabel varlabel, string variantUrlName, string variantTitle, bool isCreateHierarchies, IVariationsLog lroLogger)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(variationSettings, "variationSettings");
		CommonUtilities.ConfirmNotNull(varlabel, "varlabel");
		bool operationFailure = false;
		PublishingWeb createdPubWeb = null;
		try
		{
			ULS.SendTraceTag(913275449u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PublishingWeb::CreateVariationWithSpecificTitleUrl(), web = '{0}' and varLabel = '{1}'. ", Url, varlabel.Title);
			PublishingWeb publishingWeb = null;
			try
			{
				publishingWeb = GetVariation(varlabel);
				BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("Area_CreateVariationWithSpecificTitleUrl_TargetAreaAlreadyExists");
				if (val != null && val.IntData.HasValue)
				{
					publishingWeb = new PublishingWeb(Web, null);
				}
				if (publishingWeb != null)
				{
					ULS.SendTraceTag(913275491u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationWithSpecificTitleUrl(), web = '{0}' and varLabel = '{1}'. Early termination because the Variant PublishingWeb already exists.", Url, varlabel.Title);
					operationFailure = true;
					VariationCreateUpdateError error = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnTargetVariationExists, variationSettings.SiteCompatibilityLevel, publishingWeb.Url, Url, varlabel.Title);
					throw new VariationsOperationException(error);
				}
			}
			finally
			{
				if (publishingWeb != null)
				{
					publishingWeb.Web.Close();
				}
			}
			VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationWithSpecificTitleUrl_BeforeCreateVarInner", (Exception)new SPException());
			CreateVariationInner(variationSettings, varlabel, variantUrlName, variantTitle, lroLogger, ref createdPubWeb, ref operationFailure);
			if (variationSettings.SendNotificationEmail && !isCreateHierarchies && createdPubWeb != null)
			{
				VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationWithSpecificTitleUrl_BeforeSuccessEmail", (Exception)new InvalidOperationException());
				VariationsEmail.SendEmailForCreateVariationSiteSuccess(variationSettings, createdPubWeb);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1651913829u, ULSCat.msoulscat_CMS_SiteManagement, ex, "PublishingWeb::CreateVariationWithSpecificTitleUrl(), web = '{0}' and varLabel = '{1}' catches Exception. ", Url, varlabel.Title);
			operationFailure = true;
			if (CommonUtilities.IsFatalException(ex) || ex is VariationsOperationException)
			{
				throw;
			}
			VariationCreateUpdateError variationCreateUpdateError = null;
			if (variationSettings.SiteCompatibilityLevel < 15)
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException);
				string text = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("VariationFailedSiteCreationText", Url, varlabel.Title);
				if (!string.IsNullOrEmpty(ex.Message))
				{
					text += ex.Message;
				}
				variationCreateUpdateError.ErrorMessage = text;
			}
			else
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnJobFailedUnexpected, variationSettings.SiteCompatibilityLevel, Url, varlabel.Title);
			}
			throw new VariationsOperationException(variationCreateUpdateError);
		}
		finally
		{
			ULS.SendTraceTag(1651913830u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingWeb::CreateVariationWithSpecificTitleUrl(), web = '{0}' and varLabel = '{1}'. ", Url, varlabel.Title);
			if (operationFailure && variationSettings.SendNotificationEmail && !isCreateHierarchies)
			{
				PublishingWeb publishingWeb2 = null;
				try
				{
					publishingWeb2 = ParentPublishingWeb.GetVariation(varlabel);
					VariationsEmail.SendEmailForCreateVariationSiteFailure(variationSettings, this, publishingWeb2);
				}
				finally
				{
					publishingWeb2?.Close();
				}
			}
		}
		return createdPubWeb;
	}

	internal void CreateVariationInner(CachedVariationSettings variationSettings, VariationLabel varlabel, string variantUrl, string variantTitle, IVariationsLog lroLogger, ref PublishingWeb createdPubWeb, ref bool operationFailure)
	{
		PublishingWeb parentPubWeb = ParentPublishingWeb;
		SPSite rootSite = VariationContext.RootSite;
		SPWeb rootWeb = VariationContext.RootWeb;
		SPWeb variationRootWeb = VariationContext.VariationRootWeb;
		PublishingWeb variantParentArea = null;
		bool isTopWeb = parentPubWeb.IsSameSite(variationRootWeb);
		try
		{
			if (isTopWeb)
			{
				variantParentArea = parentPubWeb;
			}
			else
			{
				variantParentArea = parentPubWeb.GetVariation(varlabel);
			}
			BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("Area_CreateVariationInner_ParentAreaNull");
			if (val != null && val.IntData.HasValue)
			{
				variantParentArea = null;
				val = null;
			}
			if (variantParentArea == null)
			{
				ULS.SendTraceTag(909259384u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationInner() early termination because variantParentArea cannot be determined.");
				VariationCreateUpdateError error = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnNoVariantParentSite, variationSettings.SiteCompatibilityLevel, varlabel.Title, Url);
				throw new VariationsOperationException(error);
			}
			SPWeb web = variantParentArea.Web;
			string targetWebUrl = CommonUtilities.ConcatUrls(web.Url, variantUrl);
			SPWeb val2 = rootSite.OpenWeb(CommonUtilities.GetSiteRelativeUrlFromFullUrl(targetWebUrl), false);
			try
			{
				int num = string.Compare(val2.Url, targetWebUrl, StringComparison.OrdinalIgnoreCase);
				val = VariationSettings.bihConsumer.BehaveAndGetData("Area_CreateVariationInner_ParentAreaNull");
				if (val != null && val.IntData.HasValue)
				{
					num = val.IntData.Value;
				}
				if (num == 0)
				{
					ULS.SendTraceTag(947155824u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::CreateVariationInner() early termination because target site already exists: {0}", targetWebUrl);
					VariationCreateUpdateError error2 = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnTargetSiteExists, variationSettings.SiteCompatibilityLevel, targetWebUrl, Url, varlabel.DisplayName);
					throw new VariationsOperationException(error2);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (string.IsNullOrEmpty(VariationGroupId))
			{
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(Web, delegate
				{
					//IL_000a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0014: Expected O, but got Unknown
					//IL_005e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0068: Expected O, but got Unknown
					VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationInner_BeforeFixingGroupId", (Exception)new SPException());
					IsMarkedAsInVariationSourceHierarchy = true;
					Guid iD = Web.ID;
					VariationGroupId = iD.ToString();
					Update();
					VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationInner_BeforeAddingToRelList", (Exception)new SPException());
					RelationshipListUtility.AddRelationshipListEntry(RelationshipListUtility.GetRelationshipList(rootWeb), iD, Web.ServerRelativeUrl, parentPubWeb.Web.ServerRelativeUrl, string.Empty, RelationshipType.SPWeb, VariationCreationStatus.Completed, variationSettings.SourceLabel.ItemUniqueId);
				});
			}
			PublishingWeb newArea = null;
			try
			{
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(variantParentArea.Web, delegate
				{
					//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d8: Expected O, but got Unknown
					PublishingWebCollection publishingWebs = variantParentArea.GetPublishingWebs();
					string text = Web.WebTemplate + "#" + Web.Configuration.ToString(CultureInfo.InvariantCulture);
					if (string.Compare(text, "STS#-1", StringComparison.Ordinal) == 0)
					{
						text = "STS#1";
					}
					CultureInfo cultureInfo = new CultureInfo(varlabel.Language);
					newArea = publishingWebs.Add(variantUrl, variantTitle, checked((uint)cultureInfo.LCID), text);
					CmsSecurityUtilities.RunWithAllowUnsafeUpdates(newArea.Web, delegate
					{
						//IL_003b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0045: Expected O, but got Unknown
						//IL_008d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0097: Expected O, but got Unknown
						//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
						//IL_00d8: Expected O, but got Unknown
						newArea.VariationGroupId = VariationGroupId;
						SetDefaultPageUrlOnTargetArea(newArea);
						VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationInner_BeforeUpdatingNewArea", (Exception)new SPException());
						newArea.Update();
						SPWeb web2 = newArea.Web;
						int num2 = Convert.ToInt32(varlabel.Locale, CultureInfo.InvariantCulture);
						web2.Locale = new CultureInfo(num2);
						VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationInner_BeforeReginalSettingsOnNewArea", (Exception)new SPException());
						SetDefaultRegionaSettingsBasedOnLocale(web2, num2);
						EmulateSourcePublishingWeb(newArea, variationSettings.SiteCompatibilityLevel);
						VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationInner_BeforeUpdatingNewAreaWeb", (Exception)new SPException());
						newArea.Web.Update();
						try
						{
							if (!ReuseSourceTaxonomyNavigation(newArea, varlabel, reuseTerms: false))
							{
								EmulateSourceNavigationSettings(newArea.Web);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1364165u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "PublishingWeb::CreateVariationInner() failed to reuse managed navigation for web {0} due to unexpected exception: {1}", targetWebUrl, ex);
							if (CommonUtilities.IsFatalException(ex))
							{
								throw;
							}
							if (lroLogger != null)
							{
								VariationCreateUpdateError variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnFailReuseNavigation, Web.Site.CompatibilityLevel, Title, newArea.Title);
								lroLogger.AddError(variationCreateUpdateError.ErrorMessage);
							}
						}
					});
					VariationSettings.bihConsumer.BehaveAndThrow("Area_CreateVariationInner_BeforeUpdatingPendingRelListEntry", (Exception)new SPException());
					VariationCreationStatus status = VariationCreationStatus.Completed;
					if (isTopWeb && varlabel.HierarchyCreationMode != VariationLabel.HierarchyCreation.RootSitesOnly)
					{
						status = VariationCreationStatus.PendingCreateHierarchies;
					}
					RelationshipListUtility.UpdatePendingRelationshipEntry(rootSite, new Guid(VariationGroupId), varlabel.ItemUniqueId, newArea.Web.ServerRelativeUrl, variantParentArea.Web.ServerRelativeUrl, RelationshipType.SPWeb, status);
				});
				if (lroLogger != null)
				{
					PublishingWeb parentPublishingWeb = newArea.ParentPublishingWeb;
					try
					{
						lroLogger.AddSuccess(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("VariationSuccessfulSiteCreationText", newArea.Title, parentPublishingWeb.Url, varlabel.Title));
						return;
					}
					finally
					{
						parentPublishingWeb.Close();
					}
				}
			}
			finally
			{
				if (isTopWeb && newArea != null)
				{
					varlabel.Update(newArea, rootWeb, markHierarchyAsCreated: false);
				}
				if (newArea != null)
				{
					AttemptPairupProvisionedPagesAsVariants(variationSettings, newArea, lroLogger, ref operationFailure);
				}
				createdPubWeb = newArea;
			}
		}
		finally
		{
			if (variantParentArea != null)
			{
				variantParentArea.Web.Close();
			}
			if (parentPubWeb != null)
			{
				parentPubWeb.Close();
			}
		}
	}

	private void SetDefaultPageUrlOnTargetArea(PublishingWeb targetArea)
	{
		string defaultPageUrl = DefaultPageUrl;
		string text = CommonUtilities.EnsureEndsWithPathSeparator(PagesListName);
		if (defaultPageUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			string secondPart = defaultPageUrl.Substring(text.Length);
			secondPart = CommonUtilities.ConcatUrls(targetArea.PagesListName, secondPart);
			targetArea.DefaultPageUrl = secondPart;
		}
	}

	private void EmulateSourcePublishingWeb(PublishingWeb newPubWeb, int siteCompatibilityLevel)
	{
		Queue<SPFeature> queue = new Queue<SPFeature>();
		foreach (SPFeature item in (IEnumerable<SPFeature>)Web.Features)
		{
			TryActivateFeature(item, newPubWeb.Web, queue);
		}
		int count = queue.Count;
		bool flag = true;
		while (queue.Count > 0 && flag)
		{
			for (int i = 0; i < count; i = checked(i + 1))
			{
				SPFeature feature = queue.Dequeue();
				TryActivateFeature(feature, newPubWeb.Web, queue);
			}
			if (count == queue.Count)
			{
				flag = false;
				string url = newPubWeb.Url;
				string unactivateFeatureListAsString = GetUnactivateFeatureListAsString(queue);
				ULS.SendTraceTag(1668952675u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "PublishingWeb::EmulateSourcePublishingWeb(): fail to activate the following features on target web '{0}': {1}.", url, unactivateFeatureListAsString);
				VariationCreateUpdateError error = new VariationCreateUpdateError(VariationCreateUpdateError.Type.SiteSpawnFailActivateFeatures, siteCompatibilityLevel, url, unactivateFeatureListAsString);
				throw new VariationsOperationException(error);
			}
			count = queue.Count;
		}
		newPubWeb.IncludeInGlobalNavigation = IncludeInGlobalNavigation;
		newPubWeb.IncludeInCurrentNavigation = IncludeInCurrentNavigation;
		newPubWeb.Navigation.GlobalIncludePages = Navigation.GlobalIncludePages;
		newPubWeb.Navigation.GlobalIncludeSubSites = Navigation.GlobalIncludeSubSites;
		newPubWeb.Navigation.CurrentIncludePages = Navigation.CurrentIncludePages;
		newPubWeb.Navigation.CurrentIncludeSubSites = Navigation.CurrentIncludeSubSites;
		newPubWeb.Navigation.InheritGlobal = Navigation.InheritGlobal;
		newPubWeb.Navigation.InheritCurrent = Navigation.InheritCurrent;
		newPubWeb.Navigation.ShowSiblings = Navigation.ShowSiblings;
		newPubWeb.Navigation.OrderingMethod = Navigation.OrderingMethod;
		newPubWeb.Navigation.AutomaticSortingMethod = Navigation.AutomaticSortingMethod;
		newPubWeb.Navigation.SortAscending = Navigation.SortAscending;
		SPWeb web = Web;
		SPWeb web2 = newPubWeb.Web;
		Hashtable allProperties = web.AllProperties;
		Hashtable allProperties2 = web2.AllProperties;
		web2.UIVersion = web.UIVersion;
		bool booleanProperty = CommonUtilities.GetBooleanProperty(allProperties, "__InheritsMasterUrl", defaultValue: true);
		CommonUtilities.SetBooleanProperty(allProperties2, "__InheritsMasterUrl", booleanProperty);
		if (!booleanProperty)
		{
			web2.MasterUrl = web.MasterUrl;
		}
		bool booleanProperty2 = CommonUtilities.GetBooleanProperty(allProperties, "__InheritsCustomMasterUrl", defaultValue: true);
		CommonUtilities.SetBooleanProperty(allProperties2, "__InheritsCustomMasterUrl", booleanProperty2);
		if (!booleanProperty2)
		{
			web2.CustomMasterUrl = web.CustomMasterUrl;
		}
		bool booleanProperty3 = CommonUtilities.GetBooleanProperty(allProperties, "__InheritsThemedCssFolderUrl", defaultValue: true);
		CommonUtilities.SetBooleanProperty(allProperties2, "__InheritsThemedCssFolderUrl", booleanProperty3);
		if (!booleanProperty3)
		{
			web2.ThemedCssFolderUrl = web.ThemedCssFolderUrl;
		}
	}

	private static void TryActivateFeature(SPFeature feature, SPWeb web, Queue<SPFeature> retryList)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (web.Features[feature.DefinitionId] == null)
		{
			try
			{
				web.Features.Add(feature.DefinitionId, false, feature.FeatureDefinitionScope);
			}
			catch (SPFeatureDependencyNotActivatedException)
			{
				retryList.Enqueue(feature);
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(16848532u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Failed to activate feature {0}, skipping.  Error: {1}.", feature.DefinitionId, ex2);
			}
		}
	}

	private static string GetUnactivateFeatureListAsString(Queue<SPFeature> featureList)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (featureList.Count > 0)
		{
			SPFeature val = featureList.Dequeue();
			SPFeatureDefinition definition = val.Definition;
			stringBuilder.Append(((SPPersistedObject)definition).DisplayName);
			stringBuilder.Append(":");
			stringBuilder.Append(definition.Id.ToString());
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	private void CopyVariatedNavigationSettingsTo(WebNavigationSettings targetSettings)
	{
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(Web);
		webNavigationSettings.CopyTo(targetSettings);
		foreach (SiteMapProviderSettingsBase siteMapProviderSettings in targetSettings.SiteMapProviderSettingsList)
		{
			if (siteMapProviderSettings is TaxonomySiteMapProviderSettings taxonomySiteMapProviderSettings)
			{
				taxonomySiteMapProviderSettings.TermStoreId = Guid.Empty;
				taxonomySiteMapProviderSettings.TermSetId = Guid.Empty;
			}
		}
	}

	private void EmulateSourceNavigationSettings(SPWeb targetWeb)
	{
		ULS.SendTraceTag(1673181u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::EmulateSourceNavigationSettings(): Copying navigation settings from web {0} to web {1}.", Web.ServerRelativeUrl, targetWeb.ServerRelativeUrl);
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(targetWeb);
		CopyVariatedNavigationSettingsTo(webNavigationSettings);
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(Web);
		webNavigationSettings.Update(taxonomySession);
	}

	internal bool ReuseSourceTaxonomyNavigation(PublishingWeb newArea, VariationLabel newLabel, bool reuseTerms)
	{
		CommonUtilities.ConfirmNotNull(newArea, "newArea");
		CommonUtilities.ConfirmNotNull(newLabel, "newLabel");
		ULS.SendTraceTag(1673182u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::ReuseSourceTaxonomyNavigation(): Checking if taxonomy navigation should be reused from web {0} on web {1}.", Web.ServerRelativeUrl, newArea.Web.ServerRelativeUrl);
		Dictionary<string, NavigationTermSet> cachedNavigationTermSets = GetCachedNavigationTermSets(includeInheritedSettings: false, updateTaxonomyCache: true);
		if (cachedNavigationTermSets == null || cachedNavigationTermSets.Count == 0)
		{
			ULS.SendTraceTag(1673183u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::ReuseSourceTaxonomyNavigation(): No taxonomy navigation found for source web {0}.", Web.ServerRelativeUrl);
			return false;
		}
		Dictionary<string, NavigationTermSet> cachedNavigationTermSets2 = newArea.GetCachedNavigationTermSets(includeInheritedSettings: false);
		if (cachedNavigationTermSets2 != null && cachedNavigationTermSets2.Count != 0)
		{
			ULS.SendTraceTag(1673184u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::ReuseSourceTaxonomyNavigation(): Target web {0} already has taxonomy navigation.", Web.ServerRelativeUrl);
			return false;
		}
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(newArea.Web);
		CopyVariatedNavigationSettingsTo(webNavigationSettings);
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(Web);
		using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
		{
			using (TaxonomyNavigation.BeginReaderElevationForTermStores(taxonomySession))
			{
				Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
				foreach (KeyValuePair<string, NavigationTermSet> item in cachedNavigationTermSets)
				{
					if (dictionary.ContainsKey(item.Value.Id))
					{
						TaxonomySiteMapProviderSettings orCreateSiteMapProviderSettings = webNavigationSettings.GetOrCreateSiteMapProviderSettings<TaxonomySiteMapProviderSettings>(item.Key);
						orCreateSiteMapProviderSettings.TermSetId = dictionary[item.Value.Id];
						orCreateSiteMapProviderSettings.TermStoreId = item.Value.TermStoreId;
						continue;
					}
					TermSet taxonomyTermSet = item.Value.GetTaxonomyTermSet(taxonomySession);
					Dictionary<int, string> originalNames = new Dictionary<int, string>(taxonomyTermSet.Names);
					string suffix = ((!string.IsNullOrWhiteSpace(newLabel.Title)) ? newLabel.Title : newArea.Name);
					Group siteCollectionGroup = taxonomyTermSet.TermStore.GetSiteCollectionGroup(Web.Site, createIfMissing: true);
					TermSet termSet = CreateTermSet(originalNames, suffix, siteCollectionGroup);
					if (reuseTerms)
					{
						NavigationTermSetView view = item.Value.View;
						NavigationTermSetView navigationTermSetView = new NavigationTermSetView(newArea.Web, view.SiteMapProviderName);
						navigationTermSetView.DisableAllExclusions();
						ReuseSourceTermsForPropagatedItems(taxonomyTermSet, termSet, view, navigationTermSetView, newArea, newLabel);
					}
					termSet.IsAvailableForTagging = taxonomyTermSet.IsAvailableForTagging;
					termSet.CustomSortOrder = taxonomyTermSet.CustomSortOrder;
					termSet.TermStore.CommitAll();
					dictionary.Add(taxonomyTermSet.Id, termSet.Id);
					TaxonomySiteMapProviderSettings orCreateSiteMapProviderSettings2 = webNavigationSettings.GetOrCreateSiteMapProviderSettings<TaxonomySiteMapProviderSettings>(item.Key);
					orCreateSiteMapProviderSettings2.TermSetId = termSet.Id;
					orCreateSiteMapProviderSettings2.TermStoreId = item.Value.TermStoreId;
				}
				webNavigationSettings.Update(taxonomySession);
			}
		}
		ULS.SendTraceTag(1364167u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::ReuseSourceTaxonomyNavigation(): Successfully reused terms from taxonomy navigation term set from web {0} on web {1}.", Web.ServerRelativeUrl, newArea.Web.ServerRelativeUrl);
		return true;
	}

	internal Dictionary<string, NavigationTermSet> GetCachedNavigationTermSets(bool includeInheritedSettings, bool updateTaxonomyCache = false, bool includePersistedData = false)
	{
		WebNavigationSettings webNavigationSettings = TaxonomyNavigation.GetWebNavigationSettings(Web);
		IEnumerable<TaxonomySiteMapProviderSettings> enumerable = VariationsPropagationHelpers.EnumerateEnabledTaxonomySettings(webNavigationSettings);
		Dictionary<string, NavigationTermSet> dictionary = new Dictionary<string, NavigationTermSet>();
		CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(Web);
		foreach (TaxonomySiteMapProviderSettings item in enumerable)
		{
			if (item.UseParentSiteMap && !includeInheritedSettings)
			{
				continue;
			}
			if (updateTaxonomyCache)
			{
				TaxonomyNavigation.ForceCheckForTaxonomyChanges(Web);
				updateTaxonomyCache = false;
			}
			NavigationTermSet navigationTermSet = TaxonomyNavigation.GetTermSetForWeb(cachedAreaLookup, item.Name, includeInheritedSettings: true, errorsAsExceptions: false);
			if (navigationTermSet != null && (!navigationTermSet.LoadedFromPersistedData || includePersistedData))
			{
				if (navigationTermSet.View.HasAnyExclusions())
				{
					NavigationTermSetView copy = navigationTermSet.View.GetCopy();
					copy.DisableAllExclusions();
					navigationTermSet = navigationTermSet.GetWithNewView(copy);
				}
				dictionary[item.Name] = navigationTermSet;
			}
		}
		return dictionary;
	}

	internal Dictionary<string, NavigationTermSet> GetEditableNavigationTermSets(bool includeInheritedSettings, TaxonomySession taxonomySession)
	{
		Dictionary<string, NavigationTermSet> cachedNavigationTermSets = GetCachedNavigationTermSets(includeInheritedSettings);
		Dictionary<Tuple<Guid, Guid>, List<string>> termSetIdProviderTable = VariationsPropagationHelpers.GetTermSetIdProviderTable(cachedNavigationTermSets);
		Dictionary<string, NavigationTermSet> dictionary = new Dictionary<string, NavigationTermSet>();
		foreach (List<string> value in termSetIdProviderTable.Values)
		{
			string key = value[0];
			NavigationTermSet navigationTermSet = cachedNavigationTermSets[key];
			NavigationTermSet asEditable = navigationTermSet.GetAsEditable(taxonomySession);
			if (asEditable != null)
			{
				dictionary[key] = asEditable;
				for (int i = 1; i < value.Count; i = checked(i + 1))
				{
					key = value[i];
					NavigationTermSetView copy = asEditable.View.GetCopy();
					copy.SiteMapProviderName = key;
					dictionary[key] = asEditable.GetWithNewView(copy);
				}
			}
		}
		return dictionary;
	}

	internal void ReuseSourceTaxonomyNavigationDeep(PublishingWeb newArea, VariationLabel newLabel)
	{
		CommonUtilities.ConfirmNotNull(newArea, "newArea");
		CommonUtilities.ConfirmNotNull(newLabel, "newLabel");
		ReuseSourceTaxonomyNavigation(newArea, newLabel, reuseTerms: true);
		PublishingWebCollection publishingWebs = GetPublishingWebs();
		foreach (PublishingWeb item in publishingWebs)
		{
			PublishingWeb publishingWeb2 = null;
			try
			{
				publishingWeb2 = item.GetVariation(newLabel);
				if (publishingWeb2 != null)
				{
					item.ReuseSourceTaxonomyNavigationDeep(publishingWeb2, newLabel);
				}
			}
			finally
			{
				publishingWeb2?.Close();
			}
		}
	}

	private static TermSet CreateTermSet(Dictionary<int, string> originalNames, string suffix, Group group)
	{
		TermSet termSet = null;
		suffix = CommonValidator.StripIllegalCharactersFromName(suffix);
		foreach (int key in originalNames.Keys)
		{
			string name = CommonValidator.StripIllegalCharactersFromName(originalNames[key]);
			string format = "{0} ({1})";
			string text = string.Format(CultureInfo.CurrentUICulture, format, new object[2] { name, suffix });
			string text2 = string.Format(CultureInfo.CurrentUICulture, format, new object[2]
			{
				string.Empty,
				suffix
			});
			if (TrimTermSetName(text, text2.Length, ref name, ref suffix))
			{
				text = string.Format(CultureInfo.CurrentUICulture, format, new object[2] { name, suffix });
			}
			List<string> list = new List<string>();
			foreach (TermSet termSet2 in group.TermSets)
			{
				string effectiveName = termSet2.GetEffectiveName(key);
				list.Add(TaxonomyItem.NormalizeName(effectiveName));
			}
			int num = 1;
			bool flag = true;
			while (flag)
			{
				flag = false;
				text = TaxonomyItem.NormalizeName(text);
				foreach (string item in list)
				{
					if (item.Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					format = "{0} ({1})({2})";
					text = string.Format(CultureInfo.CurrentUICulture, format, new object[3]
					{
						name,
						suffix,
						num.ToString(CultureInfo.InvariantCulture)
					});
					text2 = string.Format(CultureInfo.CurrentUICulture, format, new object[3]
					{
						string.Empty,
						suffix,
						num.ToString(CultureInfo.InvariantCulture)
					});
					if (TrimTermSetName(text, text2.Length, ref name, ref suffix))
					{
						text = string.Format(CultureInfo.CurrentUICulture, format, new object[3]
						{
							name,
							suffix,
							num.ToString(CultureInfo.InvariantCulture)
						});
					}
				}
				num = checked(num + 1);
			}
			if (termSet == null)
			{
				termSet = group.CreateTermSet(text, key);
			}
			else
			{
				termSet.SetName(text, key);
			}
		}
		return termSet;
	}

	private void ReuseSourceTermsForPropagatedItems(TermSet sourceTermSet, TermSet targetTermSet, NavigationTermSetView sourceView, NavigationTermSetView targetView, PublishingWeb targetArea, VariationLabel targetLabel)
	{
		Dictionary<Guid, TermSetItem> dictionary = new Dictionary<Guid, TermSetItem>();
		dictionary[sourceTermSet.Id] = targetTermSet;
		IEnumerable<TermSetItem> enumerable = NavigationHelpers.EnumerateTreeDepthFirst(sourceTermSet, (TermSetItem t) => t.Terms);
		Dictionary<string, string> previousResults = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (TermSetItem item in enumerable)
		{
			if (item is Term term && (!term.IsPinned || term.IsPinnedRoot))
			{
				TermSetItem termSetItem = ((term.Parent == null) ? dictionary[term.TermSet.Id] : dictionary[term.Parent.Id]);
				Term term2 = null;
				if (ShouldReuseTerm(term, sourceView, targetLabel))
				{
					term2 = VariationsPropagationHelpers.ReuseNavigationTerm(term, termSetItem);
				}
				dictionary[term.Id] = ((term2 == null) ? termSetItem : term2);
				if (term2 != null)
				{
					NavigationTerm asResolvedByView = NavigationTerm.GetAsResolvedByView(term, sourceView);
					NavigationTerm asResolvedByView2 = NavigationTerm.GetAsResolvedByView(term2, targetView);
					VariationsPropagationHelpers.FixupNavigationPropertiesForVariation(asResolvedByView, asResolvedByView2, this, targetArea, previousResults);
				}
			}
		}
	}

	private bool ShouldReuseTerm(Term sourceTerm, NavigationTermSetView sourceView, VariationLabel targetLabel)
	{
		bool flag = false;
		HttpUrlBuilder httpUrlBuilder = null;
		NavigationTerm asResolvedByView = NavigationTerm.GetAsResolvedByView(sourceTerm, sourceView);
		switch (asResolvedByView.LinkType)
		{
		case NavigationLinkType.SimpleLink:
			httpUrlBuilder = asResolvedByView.GetResolvedDisplayUrlBuilder();
			break;
		case NavigationLinkType.FriendlyUrl:
			httpUrlBuilder = asResolvedByView.GetResolvedTargetUrlBuilder(null, null);
			break;
		case NavigationLinkType.Root:
			flag = true;
			break;
		}
		if (httpUrlBuilder != null)
		{
			flag = VariationsPropagationHelpers.TryGetResolvedVariationUrl(this, httpUrlBuilder, targetLabel, out var _);
		}
		if (!flag)
		{
			ULS.SendTraceTag(2396485u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ShouldReuseTerm: Could not find item in Label {0} for Term {1} ({2}).  Term will not be propagated.", targetLabel.DisplayName, sourceTerm.Name, sourceTerm.Id);
		}
		return flag;
	}

	private static bool TrimTermSetName(string fullName, int formattedSuffixLength, ref string name, ref string suffix)
	{
		checked
		{
			int num = fullName.Length - 255;
			if (num <= 0)
			{
				return false;
			}
			int num2 = formattedSuffixLength - 127;
			if (num2 > 0)
			{
				num2 = Math.Min(num, num2);
				suffix = suffix.Remove(suffix.Length - num2, num2);
				num -= num2;
			}
			if (num > 0)
			{
				name = name.Remove(name.Length - num, num);
			}
			return true;
		}
	}

	private void AttemptPairupProvisionedPagesAsVariants(CachedVariationSettings variationSettings, PublishingWeb newPubWeb, IVariationsLog lroLogger, ref bool operationFailure)
	{
		try
		{
			string sourcePageUrl = string.Empty;
			string destPageUrl = string.Empty;
			string sourcePageListRootFolderUrl = PagesList.RootFolder.ServerRelativeUrl;
			string destPageListRootFolderUrl = newPubWeb.PagesList.RootFolder.ServerRelativeUrl;
			SPSite rootSite = VariationContext.RootSite;
			DeploymentWrapper deploymentWrapper = new DeploymentWrapper(rootSite);
			List<VariationCreateUpdateError> errors = new List<VariationCreateUpdateError>();
			newPubWeb.IterateOverAllPages(delegate(PublishingPage destPage)
			{
				string folderUrl = destPage.getFolderUrl();
				string name = destPage.Name;
				sourcePageUrl = CommonUtilities.ConcatUrls(sourcePageListRootFolderUrl, folderUrl);
				sourcePageUrl = CommonUtilities.ConcatUrls(sourcePageUrl, name);
				destPageUrl = CommonUtilities.ConcatUrls(destPageListRootFolderUrl, folderUrl);
				destPageUrl = CommonUtilities.ConcatUrls(destPageUrl, name);
				PublishingPage publishingPage = GetPublishingPage(sourcePageUrl);
				if (publishingPage != null)
				{
					ULS.SendTraceTag(947155825u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingWeb::AttemptPairupProvisionedPagesAsVariants(): {0}, {1}", sourcePageUrl, destPageUrl);
					PairUpWithPages(publishingPage, destPage, lroLogger);
					StringCollection urlsOfPagesToUpdate = new StringCollection { destPageUrl };
					deploymentWrapper.SynchronizePeerPages(publishingPage, urlsOfPagesToUpdate, variationSettings, lroLogger, errors, retainSourceDefaultPageLayout: true);
				}
			});
			if (lroLogger != null && errors.Count > 0)
			{
				lroLogger.LogErrors(errors);
			}
		}
		catch (VariationsOperationException)
		{
			operationFailure = true;
		}
	}

	private static void PairUpWithPages(PublishingPage sourcePage, PublishingPage destPage, IVariationsLog lroLogger)
	{
		Guid groupId = sourcePage.EnsureRelationship();
		destPage.RegisterRelationship(groupId);
		lroLogger?.AddSuccess(Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("VariationSuccessfulPairedPages", sourcePage.Uri.ToString(), destPage.Uri.ToString()));
	}

	internal static void SetDefaultRegionaSettingsBasedOnLocale(SPWeb web, int localeLCID)
	{
		ULS.SendTraceTag(929460018u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SetDefaultRegionaSettingsBasedOnLocale({0},{1}) begins.", web.Url, localeLCID);
		checked
		{
			web.RegionalSettings.Collation = (short)web.RegionalSettings.GetDefaultCollation(localeLCID);
			web.RegionalSettings.CalendarType = (short)web.RegionalSettings.GetDefaultCalendarType(localeLCID);
			web.RegionalSettings.AlternateCalendarType = web.RegionalSettings.CalendarType;
			web.RegionalSettings.Time24 = web.RegionalSettings.GetDefaultTime24((uint)localeLCID);
			ULS.SendTraceTag(929460019u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SetDefaultRegionaSettingsBasedOnLocale({0},{1}) finished.", web.Url, localeLCID);
		}
	}

	internal bool IsVariationTopWeb(CachedVariationSettings variationSettings, bool checkStandalone)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexAuthoringKillSwitch5610554))
		{
			if (variationSettings == null)
			{
				ULS.SendTraceWithCallStackTag(8992896u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "IsVariationTopWeb.IsVariationTopWeb(): variationSettings parameter is null");
				throw new ArgumentNullException("variationSettings");
			}
			PublishingWeb publishingWeb = null;
			try
			{
				if (string.IsNullOrEmpty(variationSettings.RootPublishingWebUrl) || ParentPublishingWeb == null)
				{
					return false;
				}
				publishingWeb = ParentPublishingWeb;
				Uri uriToMatch = new Uri(variationSettings.RootPublishingWebUrl);
				if (!publishingWeb.IsSameUrl(uriToMatch))
				{
					return false;
				}
				if (!checkStandalone)
				{
					return true;
				}
			}
			finally
			{
				publishingWeb?.Close();
			}
			if (variationSettings.SpawnedLabels != null)
			{
				string strA = CommonUtilities.EnsureEndsWithPathSeparator(Url);
				foreach (VariationLabel spawnedLabel in variationSettings.SpawnedLabels)
				{
					if (spawnedLabel.TopWebUrl != null)
					{
						if (string.Compare(strA, CommonUtilities.EnsureEndsWithPathSeparator(spawnedLabel.TopWebUrl), StringComparison.OrdinalIgnoreCase) == 0)
						{
							return true;
						}
					}
					else
					{
						ULS.SendTraceTag(8992897u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "IsVariationTopWeb.IsVariationTopWeb(): TopWebUrl is null for label Title={0}, ItemUniqueId={1}", spawnedLabel.Title, spawnedLabel.ItemUniqueId);
					}
				}
			}
		}
		else
		{
			PublishingWeb publishingWeb2 = null;
			try
			{
				if (string.IsNullOrEmpty(variationSettings.RootPublishingWebUrl) || ParentPublishingWeb == null)
				{
					return false;
				}
				publishingWeb2 = ParentPublishingWeb;
				Uri uriToMatch2 = new Uri(variationSettings.RootPublishingWebUrl);
				if (!publishingWeb2.IsSameUrl(uriToMatch2))
				{
					return false;
				}
				if (!checkStandalone)
				{
					return true;
				}
			}
			finally
			{
				publishingWeb2.Close();
			}
			if (variationSettings.SpawnedLabels != null)
			{
				string strA2 = CommonUtilities.EnsureEndsWithPathSeparator(Url);
				foreach (VariationLabel spawnedLabel2 in variationSettings.SpawnedLabels)
				{
					if (string.Compare(strA2, CommonUtilities.EnsureEndsWithPathSeparator(spawnedLabel2.TopWebUrl), StringComparison.OrdinalIgnoreCase) == 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static bool IsVariationTopLabelWeb(PublishingWeb area, VariationLabel label)
	{
		string strA = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(area.Web.ServerRelativeUrl);
		string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(label.TopWebUrl);
		siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
		return string.Compare(strA, siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal bool IsSameUrl(Uri uriToMatch)
	{
		return string.Compare(Uri.AbsolutePath, uriToMatch.AbsolutePath, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal bool IsSameSite(SPWeb webToMatch)
	{
		if (webToMatch != null)
		{
			return Web.ID == webToMatch.ID;
		}
		return false;
	}

	internal static void ResetRegionalSettings(LroWssAreaPropertyPushdown lro, SPWeb webToChange, SPWeb parentWeb)
	{
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(webToChange, delegate
		{
			//IL_01ef: Expected O, but got Unknown
			lro.StatusDescription = Microsoft.SharePoint.Publishing.Internal.Resources.GetFormattedString("ResettingRegionalSettings", webToChange.Title);
			webToChange.CurrencyLocaleID = parentWeb.CurrencyLocaleID;
			webToChange.Locale = parentWeb.Locale;
			webToChange.RegionalSettings.AdjustHijriDays = parentWeb.RegionalSettings.AdjustHijriDays;
			webToChange.RegionalSettings.Collation = parentWeb.RegionalSettings.Collation;
			webToChange.RegionalSettings.CalendarType = parentWeb.RegionalSettings.CalendarType;
			webToChange.RegionalSettings.ShowWeeks = parentWeb.RegionalSettings.ShowWeeks;
			webToChange.RegionalSettings.AlternateCalendarType = parentWeb.RegionalSettings.AlternateCalendarType;
			webToChange.RegionalSettings.WorkDays = parentWeb.RegionalSettings.WorkDays;
			webToChange.RegionalSettings.WorkDayStartHour = parentWeb.RegionalSettings.WorkDayStartHour;
			webToChange.RegionalSettings.WorkDayEndHour = parentWeb.RegionalSettings.WorkDayEndHour;
			webToChange.RegionalSettings.FirstDayOfWeek = parentWeb.RegionalSettings.FirstDayOfWeek;
			webToChange.RegionalSettings.FirstWeekOfYear = parentWeb.RegionalSettings.FirstWeekOfYear;
			webToChange.RegionalSettings.Time24 = parentWeb.RegionalSettings.Time24;
			webToChange.RegionalSettings.TimeZone.ID = parentWeb.RegionalSettings.TimeZone.ID;
			try
			{
				webToChange.Update();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				lro.SetError((Exception)(object)ex2, string.Concat("<type>Web <guid>", webToChange.ID, "</guid><url>", webToChange.ServerRelativeUrl, "</url><name>", webToChange.Name, "</name>"));
				lro.OperationSuccessful = false;
			}
		});
	}

	internal static void CleanupInternalIDs(PublishingWeb pubwebToCleanUp)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		ULS.SendTraceTag(926442360u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updating out of sync properties for Area with URL {0}.", pubwebToCleanUp.Url);
		string siteUrl = pubwebToCleanUp.Web.Site.Url;
		Guid webID = pubwebToCleanUp.Web.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteUrl);
			try
			{
				SPWeb val2 = val.OpenWeb(webID);
				try
				{
					val2.AllowUnsafeUpdates = true;
					PublishingWeb publishingWeb = new PublishingWeb(val2, null);
					if (!string.IsNullOrEmpty(pubwebToCleanUp.PagesListName))
					{
						SPList list = null;
						if (CommonUtilities.TryGetListByUrl(val2, pubwebToCleanUp.PagesListName, out list))
						{
							ULS.SendTraceTag(926442361u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "updated pages in web {0} to use ID {1}.", publishingWeb.Url, list.ID.ToString());
							publishingWeb.SetGuidProperty("__PagesListId", list.ID);
						}
						else
						{
							ULS.SendTraceTag(947549297u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Pages list URL name property in web {0} is empty.", publishingWeb.Url);
						}
					}
					SPList list2 = null;
					if (CommonUtilities.TryGetListByUrl(val2, "Documents", out list2))
					{
						ULS.SendTraceTag(926442546u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "updated documents list in web {0} to use ID {1}.", publishingWeb.Url, list2.ID.ToString());
						publishingWeb.SetGuidProperty("__DocumentsListId", list2.ID);
					}
					else
					{
						ULS.SendTraceTag(926442547u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find documents list {0} in web {1}", "Documents", publishingWeb.Url);
					}
					SPList list3 = null;
					if (CommonUtilities.TryGetListByUrl(val2, "PublishingImages", out list3))
					{
						ULS.SendTraceTag(926442549u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "updated images list in web {0} to use ID {1}.", publishingWeb.Url, list3.ID.ToString());
						publishingWeb.SetGuidProperty("__ImagesListId", list3.ID);
					}
					else
					{
						ULS.SendTraceTag(926442550u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find images list {0} in web {1}", "PublishingImages", publishingWeb.Url);
					}
					SPList list4 = null;
					if (CommonUtilities.TryGetListByUrl(val2.Site.RootWeb, "SiteCollectionDocuments", out list4))
					{
						ULS.SendTraceTag(926442552u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "updated site collection documents list for web {0} to use ID {1}.", publishingWeb.Url, list4.ID.ToString());
						publishingWeb.SetGuidProperty("__SiteColDocumentsListId", list4.ID);
					}
					else
					{
						ULS.SendTraceTag(926442553u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find site collection documents list {0} for web {1}", "SiteCollectionDocuments", publishingWeb.Url);
					}
					SPList list5 = null;
					if (CommonUtilities.TryGetListByUrl(val2.Site.RootWeb, "SiteCollectionImages", out list5))
					{
						ULS.SendTraceTag(926442594u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "updated site collection documents list for web {0} to use ID {1}.", publishingWeb.Url, list5.ID.ToString());
						publishingWeb.SetGuidProperty("__SiteColImagesListId", list5.ID);
					}
					else
					{
						ULS.SendTraceTag(926442595u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find site collection images list {0} for web {1}", "SiteCollectionImages", publishingWeb.Url);
					}
					SPList list6 = null;
					if (CommonUtilities.TryGetListByUrl(val2.Site.RootWeb, "Variation Labels", out list6))
					{
						ULS.SendTraceTag(926442597u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updated variation labels list for web {0} to use ID {1}.", publishingWeb.Url, list6.ID.ToString());
						publishingWeb.SetGuidProperty("_VarLabelsListId", list6.ID);
					}
					else
					{
						ULS.SendTraceTag(926442598u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find variation label list {0} for web {1}", "Variation Labels", publishingWeb.Url);
					}
					SPList list7 = null;
					if (CommonUtilities.TryGetListByUrl(publishingWeb.Web.Site.RootWeb, "Relationships List", out list7))
					{
						ULS.SendTraceTag(926442600u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updated variation labels list for web {0} to use ID {1}.", publishingWeb.Url, list7.ID.ToString());
						publishingWeb.SetGuidProperty("_VarRelationshipsListId", list7.ID);
					}
					else
					{
						ULS.SendTraceTag(926442601u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find variation relationship list {0} for web {1}", "Relationships List", publishingWeb.Url);
					}
					SPList list8 = null;
					if (CommonUtilities.TryGetListByUrl(publishingWeb.Web.Site.RootWeb, "ReusableContent", out list8))
					{
						ULS.SendTraceTag(946759737u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updated reusable content list for web {0} to use ID {1}.", publishingWeb.Url, list8.ID.ToString());
						publishingWeb.SetGuidProperty("_ReusableContentListId", list8.ID);
					}
					else
					{
						ULS.SendTraceTag(946759777u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find reusable content list {0} for web {1}", "ReusableContent", publishingWeb.Url);
					}
					SPList list9 = null;
					if (CommonUtilities.TryGetListByUrl(val2, "Reports List", out list9))
					{
						ULS.SendTraceTag(845707364u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "updated reports list in web {0} to use ID {1}.", publishingWeb.Url, list9.ID.ToString());
						publishingWeb.SiteCollectionReportsListId = list9.ID;
					}
					else
					{
						ULS.SendTraceTag(845707365u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find reports list {0} in web {1}", "Reports List", publishingWeb.Url);
					}
					SPList list10 = null;
					if (CommonUtilities.TryGetListByUrl(publishingWeb.Web.Site.RootWeb, "PublishedLinks", out list10))
					{
						ULS.SendTraceTag(2020568686u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updated published links list for web {0} to use ID {1}.", publishingWeb.Url, list10.ID.ToString());
						publishingWeb.SetGuidProperty("_PublishedLinksListId", list10.ID);
					}
					else
					{
						ULS.SendTraceTag(2020568687u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Could not find published links list {0} for web {1}", "PublishedLinks", publishingWeb.Url);
					}
					ULS.SendTraceTag(926442603u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updating web {0} during CleanUp.", publishingWeb.Url);
					val2.Update();
					ULS.SendTraceTag(926442604u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Updated web {0} during CleanUp.", publishingWeb.Url);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		pubwebToCleanUp.currentWeb = pubwebToCleanUp.Web.Site.OpenWeb(webID);
		pubwebToCleanUp.allWebProperties = null;
		pubwebToCleanUp.rootFolder = null;
	}
}
