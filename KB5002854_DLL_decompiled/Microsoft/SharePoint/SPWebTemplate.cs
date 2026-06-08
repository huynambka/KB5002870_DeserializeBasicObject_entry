using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebTemplate", ServerTypeId = "{2be10268-4be1-4b5a-850d-d06b137a9c40}", SampleUrl = "{apiroot}/web/GetAvailableWebTemplates({languageid},{includecrosslanguage})/getbyname({templatename})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
[Upgradable]
public class SPWebTemplate
{
	public enum WebTemplate
	{
		Invalid = -1,
		TeamCollaborationSite = 1,
		Meetings = 2,
		CentralAdmin = 3,
		Wiki = 4,
		Blog = 9,
		TenantAdmin = 16,
		App = 17,
		AppCatalog = 18,
		MySitePersonalWebTemplate = 21,
		MySiteHostWebTemplateID = 54,
		GroupWebTemplateID = 64,
		SitePagePublishing = 68
	}

	public enum TeamCollaborationSiteConfiguration : short
	{
		Default,
		Blank,
		DocumentWorkspace,
		TeamSiteV2
	}

	public const string WebTemplateSTS = "STS";

	public const string WebTemplateMWS = "MPS";

	public const string WebTemplateWIKI = "WIKI";

	public const string WebTemplateBLOG = "BLOG";

	internal const string WebTemplateCentralAdmin = "CENTRALADMIN";

	internal const string WebTemplateGlobal = "GLOBAL";

	internal const string WebTemplateGlobal_ = "GLOBAL#";

	internal const int WebTemplateIdRedirectSite = 301;

	internal const int GlobalWebTemplateId = 0;

	internal const int GlobalWebTemplateAddOnConfigId = 0;

	internal const int GlobalWebTemplateAddOnSolutionGallery = 1;

	internal const int GlobalWebTemplateAddOnThemeGallery = 2;

	internal const int GlobalWebTemplateAddOnStyleLibrary = 3;

	internal const int GlobalWebTemplateMWSAddOnConfigId = 5;

	internal const int GlobalWebTemplateAddOnDesignGallery = 6;

	internal const int GlobalWebTemplateAddOnAppDataCatalog = 7;

	internal const int GlobalWebTemplateAddOnAppFilesCatalog = 8;

	internal const string OnetXmlFileName = "onet.xml";

	private SPUpgradeContext m_UpgradeContext;

	private int m_nID;

	private uint m_LCID;

	private string m_strTitle;

	private string m_strName;

	private string m_strBaseName;

	private int m_iConfiguration;

	private bool m_bUnique;

	private bool m_bHidden;

	private string m_strDescription;

	private string m_strImageUrl;

	private int m_verProduct;

	private string m_strProvisionAssembly;

	private string m_strProvisionClass;

	private string m_strProvisionData;

	private bool m_bRootWebOnly;

	private bool m_bHideInSelfServiceCreation;

	private string m_strDarkDeploymentFeatureId;

	private bool m_bSubWebOnly;

	private string m_strFilterCategories;

	private string m_strFilterCategoryDisplay;

	private string m_strSetupPath;

	private bool m_bUpgradeRootWebs;

	private bool m_bAllowGlobalFeatureAssociations;

	private Guid m_VisibilityFeatureDependencyId;

	private bool m_bSupportsMultilingualUI;

	private string m_strUserLicensingId;

	private static Dictionary<int, int> languageReplacementMapping;

	internal SPUpgradeContext UpgradeContext
	{
		get
		{
			if (m_UpgradeContext == null)
			{
				m_UpgradeContext = new SPUpgradeContext();
			}
			return m_UpgradeContext;
		}
	}

	public virtual bool IsFarmWideTemplate => true;

	internal static Dictionary<int, int> LanguageReplacementMapping => LazyInitializer.EnsureInitialized(ref languageReplacementMapping, () => new Dictionary<int, int>
	{
		{ 2074, 9242 },
		{ 3098, 10266 }
	});

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint Lcid => m_LCID;

	[ClientCallable(Name = "Id")]
	public int ID => m_nID;

	[ClientCallable]
	public string Title => m_strTitle;

	[ClientCallable]
	public string Name => m_strName;

	internal string BaseName => m_strBaseName;

	internal int Configuration => m_iConfiguration;

	[Obsolete("IsUnique has been deprecated.")]
	public bool IsUnique => m_bUnique;

	[ClientCallable]
	public bool IsHidden => m_bHidden;

	[ClientCallable]
	public string Description => m_strDescription;

	[ClientCallable]
	public string ImageUrl => m_strImageUrl;

	public bool IsCustomTemplate
	{
		get
		{
			if (!(this is SPCustomWebTemplate))
			{
				return this is SPFeatureWebTemplate;
			}
			return true;
		}
	}

	public string ProvisionAssembly => m_strProvisionAssembly;

	public string ProvisionClass => m_strProvisionClass;

	public string ProvisionData => m_strProvisionData;

	[ClientCallable]
	public bool IsRootWebOnly => m_bRootWebOnly;

	internal bool IsHideInSelfServiceCreation => m_bHideInSelfServiceCreation;

	internal string DarkDeploymentFeatureId => m_strDarkDeploymentFeatureId;

	[ClientCallable]
	public bool IsSubWebOnly => m_bSubWebOnly;

	public string FilterCategories => m_strFilterCategories;

	[ClientCallable]
	public string DisplayCategory => m_strFilterCategoryDisplay;

	public bool AllowGlobalFeatureAssociations => m_bAllowGlobalFeatureAssociations;

	public Guid VisibilityFeatureDependencyId => m_VisibilityFeatureDependencyId;

	public bool SupportsMultilingualUI => m_bSupportsMultilingualUI;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string UserLicensingId => m_strUserLicensingId;

	public virtual int CompatibilityLevel => Microsoft.SharePoint.Utilities.SPUtility.GetNormalizedProductVersion(m_verProduct);

	internal int ProductVersion => m_verProduct;

	internal string SetupPath => m_strSetupPath;

	internal bool UpgradeRootWebs
	{
		get
		{
			return m_bUpgradeRootWebs;
		}
		set
		{
			m_bUpgradeRootWebs = value;
		}
	}

	internal bool IsWebTemplateFromFeature => this is SPFeatureWebTemplate;

	internal SPWebTemplate(int nID, string strName, string strTitle, string strDescription, string strImageUrl, int verProduct, bool bUnique, bool bHidden, uint LCID, string strProvisionAssembly, string strProvisionClass, string strProvisionData, bool bRootWebOnly, bool bSubWebOnly, string strFilterCategories, string strDisplayCategory, string strSetupPath, bool bAllowGlobalFeatureAssociations, Guid visibilityFeatureDependencyId, bool bSupportsMultilingualUI, string strUserLicensingId)
		: this(nID, strName, strTitle, strDescription, strImageUrl, verProduct, bUnique, bHidden, LCID, strProvisionAssembly, strProvisionClass, strProvisionData, bRootWebOnly, bSubWebOnly, strFilterCategories, strDisplayCategory, strSetupPath, bAllowGlobalFeatureAssociations, visibilityFeatureDependencyId, bSupportsMultilingualUI, bHideInSelfServiceCreation: false, strUserLicensingId, string.Empty)
	{
	}

	internal SPWebTemplate(int nID, string strName, string strTitle, string strDescription, string strImageUrl, int verProduct, bool bUnique, bool bHidden, uint LCID, string strProvisionAssembly, string strProvisionClass, string strProvisionData, bool bRootWebOnly, bool bSubWebOnly, string strFilterCategories, string strDisplayCategory, string strSetupPath, bool bAllowGlobalFeatureAssociations, Guid visibilityFeatureDependencyId, bool bSupportsMultilingualUI, bool bHideInSelfServiceCreation, string strUserLicensingId, string strDarkDeploymentFeatureId)
	{
		m_nID = nID;
		m_strTitle = strTitle;
		m_strName = strName;
		InitBaseNameAndConfig();
		m_strDescription = strDescription;
		m_strImageUrl = strImageUrl;
		m_verProduct = verProduct;
		m_bUnique = bUnique;
		m_bHidden = bHidden;
		m_LCID = LCID;
		m_strProvisionAssembly = strProvisionAssembly;
		m_strProvisionClass = strProvisionClass;
		m_strProvisionData = strProvisionData;
		m_bRootWebOnly = bRootWebOnly;
		m_bSubWebOnly = bSubWebOnly;
		m_strFilterCategories = strFilterCategories;
		m_strFilterCategoryDisplay = strDisplayCategory;
		m_strSetupPath = strSetupPath;
		m_bAllowGlobalFeatureAssociations = bAllowGlobalFeatureAssociations;
		m_VisibilityFeatureDependencyId = visibilityFeatureDependencyId;
		m_bSupportsMultilingualUI = bSupportsMultilingualUI;
		m_bHideInSelfServiceCreation = bHideInSelfServiceCreation;
		m_strUserLicensingId = strUserLicensingId;
		m_strDarkDeploymentFeatureId = strDarkDeploymentFeatureId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} - %LCID%{1} - %GTID%_GLOBAL_#{2} - %TMPLID%{3}", Title, Lcid, ID, Name);
		if (Description.Length > 0)
		{
			text += string.Format(CultureInfo.InvariantCulture, "\r\n     {0}", new object[1] { Description });
		}
		return text + string.Format(CultureInfo.InvariantCulture, "\r\n\r\n");
	}

	private void InitBaseNameAndConfig()
	{
		string[] array = m_strName.Split('#');
		m_strBaseName = array[0];
		if (array.Length > 1)
		{
			try
			{
				m_iConfiguration = Convert.ToInt32(array[1], CultureInfo.InvariantCulture);
				return;
			}
			catch
			{
				m_iConfiguration = 0;
				return;
			}
		}
		m_iConfiguration = 0;
	}
}
