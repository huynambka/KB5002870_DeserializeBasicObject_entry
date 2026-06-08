using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Web", ServerTypeId = "{A489ADD2-5D3A-4de8-9445-49259462DCEB}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/web")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
[Upgradable]
public class SPWeb : SPSecurableObject, IDisposable
{
	private class SPWebCollectionProvider : SPWebCollection.ISPWebCollectionProvider
	{
		private SPWeb m_Web;

		private SPBasePermissions m_permissionMaskFilterForUnique;

		private SPBasePermissions m_permissionMaskFilterForInherited;

		private int m_nWebTemplateFilter = -1;

		private short m_nProvisionConfigFilter = -1;

		private SPMeeting.MeetingCountFilter m_meetingCountFilter = SPMeeting.MeetingCountFilter.None;

		private bool m_bFilteredExtendedList;

		public Guid SiteId => m_Web.Site.ID;

		public uint DefaultLanguage => m_Web.Language;

		public string DefaultWebTemplate => m_Web.WebTemplate;

		public string ParentServerRelativeUrl => m_Web.ServerRelativeUrl;

		internal SPWebCollectionProvider(SPWeb web)
		{
			m_Web = web;
		}

		internal SPWebCollectionProvider(SPWeb web, SPBasePermissions permissionMaskFilterForUnique, SPBasePermissions permissionMaskFilterForInherited, int nWebTemplateFilter, short nConfigurationFilter, SPMeeting.MeetingCountFilter meetingCountFilter)
		{
			m_Web = web;
			m_permissionMaskFilterForUnique = permissionMaskFilterForUnique;
			m_permissionMaskFilterForInherited = permissionMaskFilterForInherited;
			m_nWebTemplateFilter = nWebTemplateFilter;
			m_nProvisionConfigFilter = nConfigurationFilter;
			m_meetingCountFilter = meetingCountFilter;
			m_bFilteredExtendedList = true;
		}

		public void GetWebsData(out string[] strNames, out string[] strServiceRelUrls, out Guid[] guidWebIds, out int[] nLanguages, out string[] strTitles, out string[] strDescriptions, out string[] strCreationTimes, out string[] strModifiedTimes, out string[] strUserModifiedTimes, out bool[] bUserIsWebAdmins, out int[] nWebTemplates, out short[] nProvisionConfigs, out short[] nMeetingCounts, out int[] nUIVersions, out int[] nFlags, out string[] strMasterUrls, out string[] strCustomMasterUrls, out Guid[] appInstanceIds)
		{
			nUIVersions = null;
			nFlags = null;
			strMasterUrls = null;
			strCustomMasterUrls = null;
			object pvarSubwebs;
			object pvarSubwebIds;
			object pvarLangs;
			object pvarTitles;
			object pvarAppInstanceIds;
			if (m_bFilteredExtendedList)
			{
				m_Web.Request.GetSubwebsFiltered(m_Web.Url, (uint)m_permissionMaskFilterForUnique, (uint)m_permissionMaskFilterForInherited, m_nWebTemplateFilter, m_nProvisionConfigFilter, (int)m_meetingCountFilter, out pvarSubwebs, out pvarSubwebIds, out pvarLangs, out pvarTitles, out var pvarDescriptions, out var pvarCreationTimes, out var pvarModifiedTimes, out var pvarUserModifiedTimes, out var pvarUserIsWebAdmins, out var pvarWebTemplates, out var pvarProvisionConfigs, out var pvarMeetingCounts, out pvarAppInstanceIds);
				strNames = (string[])pvarSubwebs;
				strServiceRelUrls = (string[])pvarSubwebs;
				guidWebIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarSubwebIds);
				nLanguages = (int[])pvarLangs;
				strTitles = (string[])pvarTitles;
				strDescriptions = (string[])pvarDescriptions;
				strCreationTimes = (string[])pvarCreationTimes;
				strModifiedTimes = (string[])pvarModifiedTimes;
				strUserModifiedTimes = (string[])pvarUserModifiedTimes;
				bUserIsWebAdmins = (bool[])pvarUserIsWebAdmins;
				appInstanceIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarAppInstanceIds);
				nWebTemplates = ((pvarWebTemplates == null) ? null : ((int[])pvarWebTemplates));
				nProvisionConfigs = ((pvarProvisionConfigs == null) ? null : ((short[])pvarProvisionConfigs));
				nMeetingCounts = ((pvarMeetingCounts == null) ? null : ((short[])pvarMeetingCounts));
			}
			else
			{
				m_Web.Request.GetSubwebs(m_Web.Url, out pvarSubwebs, out pvarSubwebIds, out pvarLangs, out pvarTitles, out pvarAppInstanceIds);
				strNames = (string[])pvarSubwebs;
				strServiceRelUrls = (string[])pvarSubwebs;
				guidWebIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarSubwebIds);
				nLanguages = (int[])pvarLangs;
				strTitles = (string[])pvarTitles;
				appInstanceIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(pvarAppInstanceIds);
				strDescriptions = null;
				strCreationTimes = null;
				strModifiedTimes = null;
				strUserModifiedTimes = null;
				bUserIsWebAdmins = null;
				nWebTemplates = null;
				nProvisionConfigs = null;
				nMeetingCounts = null;
			}
		}

		public string GetSubWebTemplateName(int templateID, uint language)
		{
			string result = null;
			if (!string.IsNullOrWhiteSpace(m_Web.Url))
			{
				result = m_Web.Request.WebTemplateNameFromWebTemplateID(m_Web.Url, templateID, language);
			}
			return result;
		}

		public SPWeb OpenWeb(string name)
		{
			return m_Web.OpenWeb(name);
		}

		public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere)
		{
			return m_Web.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, Guid.Empty);
		}

		public SPWeb CreateWeb(string strWebUrl)
		{
			return m_Web.CreateWeb(strWebUrl);
		}

		public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId)
		{
			return m_Web.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, appInstanceId);
		}
	}

	private enum UriScheme
	{
		Unknown,
		ServerRelative,
		Http,
		Https
	}

	public class SerializableNavigationNode
	{
		private SPSiteMapNode m_siteMapNode;

		public int Id => m_siteMapNode.Id;

		public string Title => m_siteMapNode.Title;

		public string Url => m_siteMapNode.Url;

		public bool IsDocLib => m_siteMapNode.IsDocLib;

		public bool IsExternal => false;

		public int ParentId => m_siteMapNode.ParentId;

		public SPListTemplateType ListTemplateType => m_siteMapNode.ListTemplateType;

		public List<SerializableNavigationNode> Children { get; private set; }

		internal SerializableNavigationNode(SPSiteMapNode siteMapNode)
		{
			m_siteMapNode = siteMapNode;
			Children = new List<SerializableNavigationNode>();
		}
	}

	internal enum AncestorColumn
	{
		Id,
		Nav,
		Url,
		Title
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public enum WebAnonymousState
	{
		Disabled,
		Enabled,
		On
	}

	internal const string CustomizedCssFilesSeparator = ";#";

	internal const string DefaultRequestAccessEmail = "someone@example.com";

	private const int GuidByteCount = 32;

	private const string ExportedLanguageResourceName = "ExportedLanguage";

	private const string ElementData = "data";

	private const string AttributeName = "name";

	private const string ElementValue = "value";

	private const string ElementComment = "comment";

	private const string CommentSingleLineOfText = "Single line of text";

	private const string CommentMultipleLinesOfText = "Multiple lines of text";

	private const string ResourceFileHeader = "<!--\r\n    Microsoft ResX Schema\r\n\r\n    Version 2.0\r\n\r\n    The primary goals of this format is to allow a simple XML format\r\n    that is mostly human readable. The generation and parsing of the\r\n    various data types are done through the TypeConverter classes\r\n    associated with the data types.\r\n\r\n    Example:\r\n\r\n    ... ado.net/XML headers & schema ...\r\n    <resheader name=\"resmimetype\">text/microsoft-resx</resheader>\r\n    <resheader name=\"version\">2.0</resheader>\r\n    <resheader name=\"reader\">System.Resources.ResXResourceReader, System.Windows.Forms, ...</resheader>\r\n    <resheader name=\"writer\">System.Resources.ResXResourceWriter, System.Windows.Forms, ...</resheader>\r\n    <data name=\"Name1\"><value>this is my long string</value><comment>this is a comment</comment></data>\r\n    <data name=\"Color1\" type=\"System.Drawing.Color, System.Drawing\">Blue</data>\r\n    <data name=\"Bitmap1\" mimetype=\"application/x-microsoft.net.object.binary.base64\">\r\n        <value>[base64 mime encoded serialized .NET Framework object]</value>\r\n    </data>\r\n    <data name=\"Icon1\" type=\"System.Drawing.Icon, System.Drawing\" mimetype=\"application/x-microsoft.net.object.bytearray.base64\">\r\n        <value>[base64 mime encoded string representing a byte array form of the .NET Framework object]</value>\r\n        <comment>This is a comment</comment>\r\n    </data>\r\n\r\n    There are any number of \"resheader\" rows that contain simple\r\n    name/value pairs.\r\n\r\n    Each data row contains a name, and value. The row also contains a\r\n    type or mimetype. Type corresponds to a .NET class that support\r\n    text/value conversion through the TypeConverter architecture.\r\n    Classes that don't support this are serialized and stored with the\r\n    mimetype set.\r\n\r\n    The mimetype is used for serialized objects, and tells the\r\n    ResXResourceReader how to depersist the object. This is currently not\r\n    extensible. For a given mimetype the value must be set accordingly:\r\n\r\n    Note - application/x-microsoft.net.object.binary.base64 is the format\r\n    that the ResXResourceWriter will generate, however the reader can\r\n    read any of the formats listed below.\r\n\r\n    mimetype: application/x-microsoft.net.object.binary.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Binary.BinaryFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.soap.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Soap.SoapFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.bytearray.base64\r\n    value   : The object must be serialized into a byte array\r\n            : using a System.ComponentModel.TypeConverter\r\n            : and then encoded with base64 encoding.\r\n    -->\r\n  <xsd:schema id=\"root\" xmlns=\"\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:msdata=\"urn:schemas-microsoft-com:xml-msdata\">\r\n    <xsd:import namespace=\"http://www.w3.org/XML/1998/namespace\" />\r\n    <xsd:element name=\"root\" msdata:IsDataSet=\"true\">\r\n      <xsd:complexType>\r\n        <xsd:choice maxOccurs=\"unbounded\">\r\n          <xsd:element name=\"metadata\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" use=\"required\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"assembly\">\r\n            <xsd:complexType>\r\n              <xsd:attribute name=\"alias\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"data\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n                <xsd:element name=\"comment\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"2\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" msdata:Ordinal=\"1\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" msdata:Ordinal=\"3\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" msdata:Ordinal=\"4\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"resheader\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n        </xsd:choice>\r\n      </xsd:complexType>\r\n    </xsd:element>\r\n  </xsd:schema>\r\n  <resheader name=\"resmimetype\">\r\n    <value>text/microsoft-resx</value>\r\n  </resheader>\r\n  <resheader name=\"version\">\r\n    <value>2.0</value>\r\n  </resheader>\r\n  <resheader name=\"reader\">\r\n    <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>\r\n  <resheader name=\"writer\">\r\n    <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>";

	private const string OldRequestAccessEmailKey = "OldRequestAccessEmail";

	private const string AccessRequestSiteDescriptionKey = "AccessRequestSiteDescription";

	private const string NotificationsODBPropertyName = "SendNotificationsODB";

	private const string NotificationsSharePointPropertyName = "SendNotificationsSharepoint";

	private const string propertyKeyAvailableWebTemplates = "__WebTemplates";

	private const string rootWebTemplatesNodeName = "webtemplates";

	private const string lcidNodeName = "lcid";

	private const string lcidNodeIdAttribute = "id";

	private const string webTemplateNodeName = "webtemplate";

	private const string webTemplateNodeNameAttribute = "name";

	private const string crossLanguageLcidNodeId = "all";

	private const string OfficeClientUserAgentSubstring = "Microsoft Office/16.";

	private const string OfficeOutlookUserAgentSubstring = "Microsoft Outlook";

	private const string OfficeOutlookMAPIUserAgentSubstring = "MAPI";

	private const string cssFileCacheKey = "vti_mastercssfilecache";

	private const int PortalAncestorIndex = -2;

	private const string PortalNodeId = "Portal";

	private bool m_bRarePropsInited;

	private SPSite m_Site;

	private SPWeb m_ParentWeb;

	private bool m_bParentWebInited;

	private SPListCollection m_Lists;

	private SPAppTileCollection m_AppTiles;

	private string m_strTitle;

	private string m_strDescription;

	private string m_strTitleResourceId;

	private string m_strDescriptionResourceId;

	private string m_strRequestAccessEmail;

	private bool m_defaultEmail;

	private Guid m_guidId;

	private uint m_AuthorID;

	private string m_strTheme;

	private string m_strThemeCSSUrl;

	private SPResourcePath m_themedCssFolderPath;

	private string m_strAlternateCSSUrl;

	private string m_strCustomizedCssFileList;

	private string m_strCustomJSUrl;

	private string m_strAlternateHeaderUrl;

	private SPResourcePath m_masterPath;

	private bool m_masterUrlChanged;

	private SPResourcePath m_customMasterPath;

	private string m_strSiteLogoUrl;

	private string m_strSiteLogoDescription;

	private SPResourcePath m_welcomePagePath;

	private string m_strWelcomePageParameters;

	private int m_uiVersion = -1;

	private short m_clientTag;

	private uint m_nLanguage;

	private CultureInfo m_LanguageCulture;

	private CultureInfo m_Locale;

	private int m_lcid;

	private int m_CurrencyLocaleID;

	private SPRegionalSettings m_spRegionalSettings;

	private short m_nMeetingCount = -2;

	private SPMeeting m_MeetingInformation;

	private int m_lFlags = -1;

	private long m_lFlags2 = -1L;

	private int m_lDontIgnoreFlagsMask;

	private bool m_bPortalMember;

	private TriState m_tHasExternalSecurityProvider = TriState.NA;

	private string m_strExternalSecurityProviderSetting;

	private string m_strWebTemplate;

	private int m_nWebTemplateId = -1;

	private short? m_nProvisionConfig;

	private short? m_siteClientTag;

	private string m_siteClientTagStr;

	private bool m_HasUniquePerm;

	private bool m_UserIsSiteAdmin;

	private bool m_UserIsSiteAuditor;

	private TriState m_tUserIsWebAdmin = TriState.NA;

	private string m_strDefaultUrl;

	private SPResourcePath m_strDefaultPath;

	private bool m_bExactWebUrl;

	private SPResourcePath m_path;

	private SPResourcePath m_appWebPath;

	private SPResourcePath m_nonAppHostHeaderPath;

	private SPResourcePath m_strServerRelativeUrl;

	private bool m_bSvrUrlChanged;

	private string m_strName;

	private bool m_bNameChanged;

	private bool m_bInited;

	private bool m_bPublicPropertiesInited;

	private bool m_bSetThreadCultureAfterInit;

	private SPRequest m_Request;

	private bool m_RequestOwnedByThisWeb;

	private SPContext m_Context;

	private bool m_closed;

	private Guid m_RequestId;

	private object m_PropertyArray;

	private Hashtable m_htProperties;

	private ISet<string> m_indexedPropertyKeys;

	private SPPropertyBag m_PropertyBag;

	private SPModuleCollection m_modules;

	private object[,] m_LocaleInfoObj;

	private Guid m_guidScopeId = Guid.Empty;

	private SPAlertCollection m_Alerts;

	private SPListTemplateCollection m_ListTemplates;

	private SPUser m_CurrentUser;

	private uint m_webVersion;

	private SPWebPartManager _webPartManager;

	private bool m_bPortalSettingsInited;

	private string m_strPortalUrl;

	private string m_strPortalName;

	private bool m_bPortalSubInited;

	private string m_strPortalSubUrl;

	private SPWebCollection m_Webs;

	private SPWebInformationCollection m_webInformations;

	private SPFeatureCollection m_Features;

	private SPUserCustomActionCollection m_UserCustomActions;

	private SPWorkflowTemplateCollection m_workflowTemplates;

	private SPWorkflowAssociationCollection m_workflowAssociations;

	private SPWorkflowCollection m_workflows;

	private SPClientWebPartWrapperCollection m_clientWebParts;

	private bool m_bIgnoreLock;

	private WebPartConfiguration m_vsWPInfo;

	private static object s_InternalSyncObject;

	private ListDocsFlags m_ListDocsFlags;

	private SPNavigation m_Navigation;

	private SPCachedNavigation m_CachedNavigation;

	private Guid m_guidUserInfoListId;

	private SPFieldCollection m_flds;

	private SPFieldCollection m_fldsAll;

	private SPFieldTypeDefinitionCollection m_fldTypeCollection;

	private SPFieldTypeDefinitionCollection m_fldTypeCollectionInternal;

	private Dictionary<string, string> m_minFldTypeCollection;

	private bool m_bExtendedProperties;

	private DateTime m_TimeCreated;

	private DateTime m_TimeLastModified;

	private DateTime m_TimeLastUserModified;

	private SPListCollection m_catalogs;

	private bool m_bUpdateTimeCreated;

	private bool m_bUpdateTimeLastModified;

	private Guid m_guidParentWebId = Guid.Empty;

	private Guid m_guidNavParentWebId = Guid.Empty;

	private HybridDictionary m_hdPinned;

	private SPAudit m_Audit;

	private SPLocalizationCollection m_locsFlds;

	private string m_strCtoFolderUrl;

	private string m_strContentTypeOrder;

	private SPList m_listWiki;

	private static string s_true = "true";

	private static string s_false = "false";

	private static string s_NoCrawl = "NoCrawl";

	private static string s_SaveSiteAsTemplateEnabled = "SaveSiteAsTemplateEnabled";

	private SPUserResourceCollection m_resources;

	private SPUserResourceCollection m_navParentResources;

	private SPUserResource m_TitleResource;

	private SPUserResource m_DescriptionResource;

	private bool m_bIsDirty;

	private bool m_bThemedCSSFolderUrlChanged;

	private bool m_bOverwriteMUICultures;

	private bool m_bMUIEnabled;

	private string m_strAlternateMUICultures;

	private Guid? m_appInstanceId;

	private Uri m_remoteAppUrl;

	private string m_remoteAppUrlString;

	private string m_oauthAppId;

	private string m_appDatabaseName;

	private Guid m_appDatabaseServerReferenceId;

	private string m_appDatabaseTargetApplicationId;

	private string m_appDatabaseLastAccessedDate;

	private SPAppDatabaseStorageState m_appDatabaseStorageState;

	private string m_appWebDomainId;

	private SPSiteSubscriptionCache m_SubscriptionCache;

	private Dictionary<int, CultureInfo> m_lcidCIMap;

	private SPWebFeatureDefinitionProvider m_WebFeatureDefinitionProvider;

	private SPUserSolutionCollection m_WebSolutions;

	private Guid m_designPackageId;

	private SPActivityLogger m_activityLogger;

	private static readonly Guid FilterOutlookFromOfficeClient2016KillSwitchID = new Guid("3D3DDF64-D83B-41F5-BB7C-2E87E0888467");

	private static readonly Guid DipMasterPageKillSwitch = new Guid("7a020445-6054-4c35-aa0f-1c79ad9aa02e");

	private static readonly Guid WebInformationLastUserModifiedDateKillSwitchId = new Guid("DCFC0E1F-C0FC-4341-8503-62B0A17C8D41");

	private static readonly Guid GroupMsFormsCanBeEnabledKillSwitch = new Guid("5BD24631-A528-4119-B7FA-C3A3730B0BFA");

	private static readonly Guid ThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

	private static readonly Guid ApplyRefreshActions_QuotaCheckKillSwitchID = new Guid("6c0452a6-7263-4894-9c78-fd662534c563");

	private static readonly Guid SendDoNotCrawlForNoIndexableContent = new Guid("6a4a68f2-7c72-4bbc-90f9-49d601bdbc3a");

	private static readonly Guid DefaultDocumenLibraryAPIKillSwitch = new Guid("11185A7D-29C2-4F2A-873E-676BFEBBAE83");

	private static readonly Guid SiteCollectionAppCatalogALMKillSwitchId = new Guid("68198AEA-8BC0-40B5-BA7A-7414E834A161");

	private static readonly Guid UseTemplateCheckKillSwitchId = new Guid("0CC6DA8C-AEAC-4DD4-B05C-1E487E40DA61");

	private bool m_bReleasingPinnedResources;

	private SPList m_newsList;

	private ExternalSubscriptionStore externalSubscriptions;

	private TriState m_triThemedCssFolderUrlAllowed = TriState.NA;

	private static readonly Guid ReturnWelcomepagefromRootFoldersKillswitchId = new Guid("1EDBC5CC-CBA7-4BE7-A312-242F611B4314");

	private static string[] allowedViewAsWelPageTemplate = new string[2] { "BLANKINTERNET", "CMSPUBLISHING" };

	private SPPropertyValues m_allProps;

	private bool membersCanShareChanged;

	private bool? membersCanShareOldValue = null;

	private static readonly Guid RemoveMCSFromEnableCompanyWideSharingLinksChecksKillswitchId = new Guid("62FE43DC-055B-481E-B648-D042D5DE2D0C");

	internal static readonly Guid HasPendingWebTemplateExtensionKillSwitchId = new Guid("b02286e1-f1d2-43d9-bba4-89348a3f1f9e");

	internal static readonly Guid HasAutogenerateWebLogoKillSwitchId = new Guid("7384889e-1969-49eb-a369-c3712f4afcbe");

	internal static readonly Guid HeaderEmphasisFlagKillSwitchId = new Guid("46766447-7cb3-4363-8bfe-aaa867de2b21");

	private Dictionary<string, object> m_webData;

	internal static string[] StringPropertyCopyToInheritWeb = new string[4] { "vti_associategroups", "vti_associatemembergroup", "vti_associateownergroup", "vti_associatevisitorgroup" };

	private static readonly HashSet<SPListTemplateType> s_mediaLibraryTemplates = new HashSet<SPListTemplateType>
	{
		SPListTemplateType.DocumentLibrary,
		SPListTemplateType.PictureLibrary,
		(SPListTemplateType)851
	};

	private static readonly HashSet<SPListTemplateType> s_pageLibraryTemplates = new HashSet<SPListTemplateType>
	{
		SPListTemplateType.WebPageLibrary,
		(SPListTemplateType)850
	};

	private static readonly HashSet<SPListTemplateType> s_mediaAndPageLibraryTemplates = new HashSet<SPListTemplateType>
	{
		SPListTemplateType.DocumentLibrary,
		SPListTemplateType.PictureLibrary,
		(SPListTemplateType)851,
		SPListTemplateType.WebPageLibrary,
		(SPListTemplateType)850
	};

	private static readonly Guid ImproveSharingLinkHandlerErrorHandlingKillswitchId = new Guid("FE43453C-5E3E-4D33-808F-CCBFA731A855");

	private static Guid RemoveQueryParameterCheckInCanonicalUrlKillswitch = new Guid("67AAC687-169D-47D4-9248-ED612985BC75");

	private static Guid gWOPIFrameRequestKillSwitch = new Guid("BB0C0AEF-E14C-4DED-88F1-AD0394CFA673");

	private SPEventReceiverDefinitionCollection m_eventReceivers;

	private SPContentTypeCollection m_cts;

	private SPContentTypeCollection m_ctsAll;

	private static readonly string ClientSideComponentManifestReaderClassName = "SPClientSideComponentManifestReader";

	private static readonly Guid SharedByMeGetDefaultDocLibKillSwitchId = new Guid("44E3CAE3-9308-4476-B2FD-56537C33DE75");

	private string m_masterCssFile;

	private bool m_masterCssUrlInited;

	private SPThemeInfo m_ThemeInfo;

	private static readonly Guid SecurityTrimOnQuickLaunch = new Guid("F2F16F3F-20CA-42F8-B27B-B7CC62871348");

	private object[,] m_rgAncestors;

	private bool m_bAncestorsInit;

	private int m_ixCachedAncestor = -1;

	private string m_strCachedAncestorId;

	private string m_strWebId;

	private static readonly Guid KillSwitch_RequireSiteAuditorPermissionsInGetWebsAndListsWithUniquePermissions = new Guid("1C35B9DA-3C8D-434E-8B4C-0BAFAFC27657");

	private SPUserCollection m_AllUsers;

	private SPUserCollection m_SiteUsers;

	private SPGroupCollection m_SiteGroups;

	private SPUserCollection m_SiteAdmins;

	private SPRoleDefinitionCollection m_RoleDefs;

	private SPSecurableObjectImpl m_SecurableObjectImpl;

	private SPBasePermissions m_AnonymousMask;

	private SPWeb m_FirstUniqueAncestorWeb;

	private bool m_bFirstUniqueAncestorWebInited;

	private SPReusableAcl m_acl;

	internal static int UserInfoListLargeLimit = 1000;

	private SPListCollection m_userInfoLists;

	private string m_siteUserAccountDirectoryPath;

	private bool m_bFetchedEffectivePermMask;

	private SPBasePermissions m_EffectivePermMask;

	private List<SPGroup> m_associatedGroupList;

	private SPGroup m_ownerGroup;

	private SPGroup m_memberGroup;

	private SPGroup m_visitorGroup;

	private bool m_associatedGroupInited;

	internal bool IsGhosted { get; set; }

	internal SPTemplateFileType FileType { get; set; }

	[Obsolete("DataRetrievalServicesSettings is obsolete.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPDataRetrievalServicesSettings DataRetrievalServicesSettings => new SPDataRetrievalServicesSettings(this);

	public SPListCollection Lists
	{
		get
		{
			if (m_Lists == null)
			{
				m_Lists = new SPListCollection(this);
			}
			return m_Lists;
		}
	}

	[ClientCallable(Name = "Lists")]
	internal SPListCollection Lists_Client
	{
		get
		{
			if (m_Lists == null)
			{
				m_Lists = new SPListCollection(this);
				m_Lists.IncludeRootFolder = true;
			}
			return m_Lists;
		}
	}

	[ClientCallableProperty(Name = "AppTiles")]
	internal SPAppTileCollection AppTiles
	{
		get
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppTeamSiteMode))
			{
				if (m_AppTiles == null)
				{
					m_AppTiles = new SPAppTileCollection(this);
				}
				return m_AppTiles;
			}
			ULS.SendTraceTag(5269151u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The TouchAppTeamSiteMode flight is not enabled - throwing exception accordingly.");
			throw new NotImplementedException();
		}
	}

	[ClientCallable]
	public SPFolder RootFolder => new SPFolder(this, SPResourcePath.EmptyPath, bServerRel: false, Guid.Empty);

	public bool Exists
	{
		get
		{
			bool flag = false;
			try
			{
				InitWebPublic();
				return true;
			}
			catch (FileNotFoundException)
			{
				return false;
			}
		}
	}

	public SPFileCollection Files => RootFolder.Files;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFolderCollection Folders => RootFolder.SubFolders;

	public SPModuleCollection Modules
	{
		get
		{
			if (m_modules != null)
			{
				return m_modules;
			}
			try
			{
				Request.GetModules(Url, out var pvarNames, out var pvarUrls, out var pvarEnabled);
				string[] array = (string[])pvarNames;
				string[] array2 = (string[])pvarUrls;
				bool[] array3 = (bool[])pvarEnabled;
				int num = array.Length;
				SPModule[] array4 = new SPModule[num];
				for (int i = 0; i < num; i++)
				{
					array4[i] = new SPModule(this, array[i], array2[i], array3[i]);
				}
				return m_modules = new SPModuleCollection(this, array4);
			}
			catch (Exception)
			{
				return m_modules = new SPModuleCollection(this, null);
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SPWebCollection Webs
	{
		get
		{
			if (m_Webs == null)
			{
				m_Webs = new SPWebCollection(new SPWebCollectionProvider(this), m_guidId);
			}
			return m_Webs;
		}
	}

	[ClientCallable(Name = "WebInfos", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPWebInformationCollection Webs_Client
	{
		get
		{
			if (m_webInformations == null)
			{
				SPWebCollection subwebsForCurrentUser = GetSubwebsForCurrentUser();
				m_webInformations = new SPWebInformationCollection(subwebsForCurrentUser);
				foreach (SPWeb item in subwebsForCurrentUser)
				{
					using (item)
					{
						SPWebInformation wi = new SPWebInformation(item.Created, item.Description, item.ID, item.Language, item.LastItemModifiedDate, item.Title, item.WebTemplateId, item.ServerRelativeUrl, item.WebTemplate, item.Configuration);
						m_webInformations.Add(wi);
					}
				}
			}
			return m_webInformations;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFeatureCollection Features
	{
		get
		{
			if (m_Features == null)
			{
				SPFeatureCollection features = new SPFeatureCollection(this);
				m_Features = features;
			}
			return m_Features;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPFeatureDefinitionCollection FeatureDefinitions
	{
		get
		{
			if (null == m_WebFeatureDefinitionProvider)
			{
				m_WebFeatureDefinitionProvider = new SPWebFeatureDefinitionProvider(this);
			}
			return m_WebFeatureDefinitionProvider.FeatureDefinitions;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPUserSolutionCollection Solutions
	{
		get
		{
			if (m_WebSolutions == null)
			{
				m_WebSolutions = new SPUserSolutionCollection(this);
			}
			return m_WebSolutions;
		}
	}

	[ClientCallable]
	public SPWorkflowTemplateCollection WorkflowTemplates
	{
		get
		{
			if (m_workflowTemplates == null)
			{
				m_workflowTemplates = new SPWorkflowTemplateCollection(this);
				SPWorkflowManager.RegisterFeatureTemplates(m_workflowTemplates, this);
				SPWorkflowManager.RegisterNoCodeTemplates(m_workflowTemplates, this);
			}
			return m_workflowTemplates;
		}
	}

	[ClientCallable]
	public SPWorkflowAssociationCollection WorkflowAssociations
	{
		get
		{
			if (m_workflowAssociations == null)
			{
				EnsureWorkflowInformation();
			}
			return m_workflowAssociations;
		}
	}

	public SPWorkflowCollection Workflows
	{
		get
		{
			if (m_workflows == null)
			{
				EnsureWorkflowInformation();
			}
			return m_workflows;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPClientWebPartWrapperCollection ClientWebParts
	{
		get
		{
			if (m_clientWebParts == null)
			{
				m_clientWebParts = new SPClientWebPartWrapperCollection(this);
			}
			return m_clientWebParts;
		}
	}

	[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
	public string PublicFolderRootUrl => string.Empty;

	[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
	public bool EmailInsertsEnabled => false;

	[Obsolete("Use V3 style events")]
	public bool EventHandlersEnabled => Site.WebApplication.EventHandlersEnabled;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public SPAlertCollection Alerts
	{
		get
		{
			if (m_Alerts == null)
			{
				m_Alerts = new SPAlertCollection(m_Site, this, null);
			}
			return m_Alerts;
		}
	}

	internal SPAlertCollection AlertsForCurrentUser => new SPAlertCollection(Site, this, CurrentUser);

	[ClientCallable]
	public SPListTemplateCollection ListTemplates
	{
		get
		{
			if (m_ListTemplates == null)
			{
				m_ListTemplates = new SPListTemplateCollection(this);
			}
			return m_ListTemplates;
		}
	}

	public SPViewStyleCollection ViewStyles
	{
		get
		{
			InitWeb();
			return new SPViewStyleCollection(this);
		}
	}

	public SPDocTemplateCollection DocTemplates => new SPDocTemplateCollection(this);

	public bool IncludeSupportingFolders
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			return (m_ListDocsFlags & 0x2000) != 0;
		}
		set
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (value)
			{
				m_ListDocsFlags = (ListDocsFlags)(m_ListDocsFlags | 0x2000);
			}
			else
			{
				m_ListDocsFlags = (ListDocsFlags)(m_ListDocsFlags & -8193);
			}
		}
	}

	internal bool ReadCtResourceFolder
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			return (m_ListDocsFlags & 0x20000) != 0;
		}
		set
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (value)
			{
				m_ListDocsFlags = (ListDocsFlags)(m_ListDocsFlags | 0x20000);
			}
			else
			{
				m_ListDocsFlags = (ListDocsFlags)(m_ListDocsFlags & -131073);
			}
		}
	}

	public bool IncludeStorageMetrics
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			return (m_ListDocsFlags & 0x80000) != 0;
		}
		set
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (value)
			{
				m_ListDocsFlags = (ListDocsFlags)(m_ListDocsFlags | 0x80000);
			}
			else
			{
				m_ListDocsFlags = (ListDocsFlags)(m_ListDocsFlags & -524289);
			}
		}
	}

	[ClientCallable]
	public bool NoCrawl
	{
		get
		{
			if (!(AllProperties[s_NoCrawl] is string text) || !(text.ToLower(CultureInfo.InvariantCulture) == s_true))
			{
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				AllProperties[s_NoCrawl] = s_true;
			}
			else
			{
				AllProperties[s_NoCrawl] = s_false;
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool SaveSiteAsTemplateEnabled
	{
		get
		{
			if (AllProperties[s_SaveSiteAsTemplateEnabled] is string text)
			{
				if (text.ToLower(CultureInfo.InvariantCulture) == s_true)
				{
					return true;
				}
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				AllProperties[s_SaveSiteAsTemplateEnabled] = s_true;
			}
			else
			{
				AllProperties[s_SaveSiteAsTemplateEnabled] = s_false;
			}
		}
	}

	internal int SearchVersion
	{
		get
		{
			object obj = AllProperties["vti_searchversion"];
			return (obj is int) ? ((int)obj) : 0;
		}
		set
		{
			string text = Guid.Empty.ToString();
			if (Site != null && Site.SiteSubscription != null)
			{
				text = Site.SiteSubscription.Id.Id.ToString();
			}
			AllProperties["vti_searchversion"] = value;
			ULS.SendTraceTag(8155218u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Re-index of Site {0} requested, TenantId: {1}.", Url, text);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPUser CurrentUser
	{
		get
		{
			InitWebPublic();
			return m_CurrentUser;
		}
	}

	internal int CurrentSiteAppPrincipalId
	{
		get
		{
			InitWebPublic();
			if (Site.AppPrincipalToken != null && Site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary.TryGetValue(Site.ID, out var value))
			{
				return value;
			}
			return 0;
		}
	}

	internal uint WebVersion => m_webVersion;

	public string Name
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			if (m_strName != null)
			{
				return m_strName;
			}
			InitWeb();
			string strPath = Request.GetParentWebUrl(SPResourcePath.ToStorePath(Path)).strPath;
			if (strPath == null)
			{
				m_strName = "";
			}
			else
			{
				m_strName = Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(ServerRelativeUrl, strPath);
			}
			return m_strName;
		}
		set
		{
			InitWeb();
			string text = value;
			SPGlobal.ValidateWebName(text, bAcceptLeadingTrailingSlash: false, bCreate: true);
			if ((text = text.Trim()) == string.Empty)
			{
				throw new SPException(SPResource.GetString("CannotRenameWebToEmpty"));
			}
			if (!SPUtilityInternal.StsEndsWith(ServerRelativeUrl, "/" + text))
			{
				m_strName = text;
				m_bNameChanged = true;
			}
		}
	}

	internal SPWebPartManager WebPartManager
	{
		get
		{
			return _webPartManager;
		}
		set
		{
			_webPartManager = value;
		}
	}

	internal bool AllowP2P => Site.WebApplication.AllowPartToPartCommunication;

	[SubsetCallableIncludeInternalMember]
	internal bool AllowContributorsToEditScriptableParts => Site.WebApplication.AllowContributorsToEditScriptableParts;

	internal bool AllowGlobalCatalog => Site.WebApplication.AllowAccessToWebPartCatalog;

	internal bool HasRequest => m_Request != null;

	internal SPRequest Request
	{
		get
		{
			Site.CheckImpersonationState();
			EnsureSPRequest();
			return m_Request;
		}
	}

	internal SPContext Context
	{
		get
		{
			return m_Context;
		}
		set
		{
			m_Context = value;
		}
	}

	internal bool IsClosed => m_closed;

	internal bool IsOwnedByWebPartManager { get; set; }

	internal SPLocalizationCollection FieldLocalizations
	{
		get
		{
			if (m_locsFlds == null)
			{
				m_locsFlds = GetFieldLocalizations(LanguageCulture);
			}
			return m_locsFlds;
		}
	}

	[ClientCallable]
	public SPUserResource TitleResource
	{
		get
		{
			if (m_TitleResource == null)
			{
				InitWeb();
				bool isDataFetched = false;
				if (CultureInfo.CurrentUICulture.LCID != UICulture.LCID && !m_strTitleResourceId.StartsWith("$Resources", StringComparison.Ordinal))
				{
					m_TitleResource = UserResources["_WebTitle"];
					isDataFetched = true;
				}
				if (m_TitleResource == null)
				{
					m_TitleResource = new SPUserResource("_WebTitle", m_strTitle, SPResourceType.SingleLine, this, m_strTitleResourceId, UICulture, isDataFetched);
				}
				m_TitleResource.Class = SPResourceCategory.WebTitle;
			}
			return m_TitleResource;
		}
	}

	[ClientCallable]
	public SPUserResource DescriptionResource
	{
		get
		{
			if (m_DescriptionResource == null)
			{
				InitWeb();
				bool isDataFetched = false;
				if (CultureInfo.CurrentUICulture.LCID != UICulture.LCID && !m_strDescriptionResourceId.StartsWith("$Resources", StringComparison.Ordinal))
				{
					m_DescriptionResource = UserResources["_WebDescription"];
					isDataFetched = true;
				}
				if (m_DescriptionResource == null)
				{
					m_DescriptionResource = new SPUserResource("_WebDescription", m_strDescription, SPResourceType.MultiLine, this, m_strDescriptionResourceId, UICulture, isDataFetched);
				}
				m_DescriptionResource.Class = SPResourceCategory.WebDescription;
			}
			return m_DescriptionResource;
		}
	}

	public SPUserResourceCollection UserResources
	{
		get
		{
			if (m_resources == null)
			{
				m_resources = new SPUserResourceCollection(this);
			}
			return m_resources;
		}
	}

	internal SPUserResourceCollection NavParentUserResources
	{
		get
		{
			if (m_navParentResources == null)
			{
				m_navParentResources = new SPUserResourceCollection(NavParentWebId);
			}
			return m_navParentResources;
		}
	}

	[ClientCallableProperty]
	public bool IsMultilingual
	{
		get
		{
			InitWebPublic();
			return m_bMUIEnabled;
		}
		set
		{
			InitWeb();
			if (value)
			{
				if (!string.IsNullOrEmpty(m_strCustomizedCssFileList))
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1719039543u, ULSCat.msoulscat_WSS_General, "MUIIncompatibleWithCustomCss");
				}
				if (!Site.GetWebTemplates(Language)[WebTemplate].SupportsMultilingualUI)
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1714893162u, ULSCat.msoulscat_WSS_General, "WebBasedOnTemplateThatDoesNotSupportMUI");
				}
			}
			m_bMUIEnabled = value;
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty]
	public bool OverwriteTranslationsOnChange
	{
		get
		{
			InitWebPublic();
			return m_bOverwriteMUICultures;
		}
		set
		{
			InitWeb();
			m_bOverwriteMUICultures = value;
			m_bIsDirty = true;
		}
	}

	internal string AlternateUICultures
	{
		get
		{
			InitWebPublic();
			return m_strAlternateMUICultures;
		}
		set
		{
			SetAlternateUICultures(value, fClearLcidMap: true);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	internal IEnumerable<int> SupportedUILanguageIds
	{
		get
		{
			InitLcidCIMap();
			List<int> list = new List<int>(m_lcidCIMap.Count);
			foreach (CultureInfo value in m_lcidCIMap.Values)
			{
				list.Add(value.LCID);
			}
			return list;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	public IEnumerable<CultureInfo> SupportedUICultures
	{
		get
		{
			InitLcidCIMap();
			return m_lcidCIMap.Values;
		}
	}

	internal Collection<int> AlternateUILcids
	{
		get
		{
			Collection<int> collection = new Collection<int>();
			if (!string.IsNullOrEmpty(AlternateUICultures))
			{
				string[] array = AlternateUICultures.Split(';');
				for (int i = 0; i < array.Length; i++)
				{
					int item = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
					if (!collection.Contains(item))
					{
						collection.Add(item);
					}
				}
			}
			return collection;
		}
	}

	internal ExternalSubscriptionStore ExternalSubscriptions
	{
		get
		{
			if (externalSubscriptions == null)
			{
				externalSubscriptions = new ExternalSubscriptionStore(this);
			}
			return externalSubscriptions;
		}
	}

	internal bool HasLanguageSupport
	{
		get
		{
			bool result = false;
			try
			{
				string text = Request.LocalizeText("$Resources:core,Language", Language, null, fIsXml: false);
				result = text == Language.ToString(CultureInfo.InvariantCulture);
			}
			catch
			{
			}
			return result;
		}
	}

	public SPSite Site => m_Site;

	[ClientCallableProperty(Name = "ParentWeb", ExcludeFromDefaultRetrieve = true)]
	internal SPWebInformation ParentWeb_Client
	{
		get
		{
			if (ParentWeb == null)
			{
				return null;
			}
			return new SPWebInformation(ParentWeb.Created, ParentWeb.Description, ParentWeb.ID, ParentWeb.Language, ParentWeb.LastItemModifiedDate, ParentWeb.Title, ParentWeb.WebTemplateId, ParentWeb.ServerRelativeUrl, ParentWeb.WebTemplate, ParentWeb.Configuration);
		}
	}

	public SPWeb ParentWeb
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			InitWeb();
			if (!m_bParentWebInited)
			{
				string strPath = Request.GetParentWebUrl(SPResourcePath.ToStorePath(Path)).strPath;
				if (strPath == null)
				{
					m_ParentWeb = null;
				}
				else
				{
					m_ParentWeb = Site.OpenWeb(strPath);
				}
				m_bParentWebInited = true;
			}
			return m_ParentWeb;
		}
	}

	internal string ParentWebUrl
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			InitWeb();
			string strPath = Request.GetParentWebUrl(SPResourcePath.ToStorePath(Path)).strPath;
			if (strPath != null)
			{
				return GetFullUrlFromUrl(strPath).ToString();
			}
			return null;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "DepartmentData", RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[Obsolete("Use HubSiteData instead.")]
	internal string DepartmentData => HubSiteData(forceRefresh: false);

	[Obsolete("This property applies to SharePoint 2007 theming and is no longer functional", false)]
	[SubsetCallableIncludeObsoleteMember]
	public string Theme => null;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "ThemeData", RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal string ThemeData
	{
		get
		{
			string result = null;
			SPBasePermissions permsAdded = SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
			{
				SPTheme sPTheme = SPTheme.OpenRequestTheme(this, alreadyElevated: true);
				result = ((sPTheme == null) ? SPThemeInfo.DefaultTheme.ToJson(this) : sPTheme.ToJson(this));
			}
			return result;
		}
	}

	[Obsolete("This property applies to SharePoint 2007 theming and is no longer functional", false)]
	[SubsetCallableIncludeObsoleteMember]
	public string ThemeCssUrl => null;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string ThemedCssFolderUrl
	{
		get
		{
			if (m_themedCssFolderPath == null)
			{
				InitWebPublic();
			}
			if (m_triThemedCssFolderUrlAllowed == TriState.NA)
			{
				m_triThemedCssFolderUrlAllowed = (ThemedFilesAvailableForCurrentLocale(m_themedCssFolderPath) ? TriState.True : TriState.False);
			}
			if (m_triThemedCssFolderUrlAllowed == TriState.False)
			{
				return null;
			}
			return SPResourcePath.ToDecodedUrl(m_themedCssFolderPath);
		}
		set
		{
			InitWeb();
			if (!string.IsNullOrEmpty(value))
			{
				SPUtilityInternal.ValidateServerRelativeUrl(value);
			}
			m_themedCssFolderPath = SPResourcePath.FromDecodedUrl(value);
			m_bIsDirty = true;
			m_bThemedCSSFolderUrlChanged = true;
			if (!string.IsNullOrEmpty(value))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_THEMEAPPLIED);
			}
		}
	}

	internal string ThemeToken => string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", ServerRelativeUrl, ThemedCssFolderUrl, ClientTag, Microsoft.SharePoint.Utilities.SPUtility.SideBySideToken);

	[ClientCallable]
	public string AlternateCssUrl
	{
		get
		{
			InitWebPublic();
			if (string.IsNullOrEmpty(m_strAlternateCSSUrl))
			{
				return m_strAlternateCSSUrl;
			}
			return Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(m_strAlternateCSSUrl, "core", (uint)CultureInfo.CurrentUICulture.LCID);
		}
		set
		{
			InitWeb();
			string text = value;
			if (text != null && string.Empty != text.Trim())
			{
				try
				{
					text = GetServerRelativeUrlFromUrl(text, includeQueryString: true, canonicalizeUrl: true);
				}
				catch
				{
				}
			}
			m_strAlternateCSSUrl = text;
			m_bIsDirty = true;
		}
	}

	internal string CustomizedCssFiles
	{
		get
		{
			InitWebPublic();
			return m_strCustomizedCssFileList;
		}
	}

	internal string CustomJSUrl
	{
		get
		{
			InitWebPublic();
			if (string.IsNullOrEmpty(m_strCustomJSUrl))
			{
				return m_strCustomJSUrl;
			}
			return Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(m_strCustomJSUrl, "core", (uint)CultureInfo.CurrentUICulture.LCID);
		}
		set
		{
			InitWeb();
			m_strCustomJSUrl = value;
			m_bIsDirty = true;
		}
	}

	public string CustomJavaScriptFileUrl
	{
		get
		{
			return CustomJSUrl;
		}
		set
		{
			CustomJSUrl = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string AlternateHeader
	{
		get
		{
			InitWebPublic();
			return m_strAlternateHeaderUrl;
		}
		set
		{
			InitWeb();
			m_strAlternateHeaderUrl = value;
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty]
	public string MasterUrl
	{
		get
		{
			if (m_masterPath == null)
			{
				InitWebPublic();
			}
			if (!SPKillSwitch.IsActivated(DipMasterPageKillSwitch, "4/12/2017", "OEP_InfoPathDipReplacement") && DefaultUrl.IndexOf("/EditForm.aspx", StringComparison.OrdinalIgnoreCase) >= 0 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
			{
				string path = "/seattle.master";
				SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)GetCatalog(SPListTemplateType.MasterPageCatalog);
				SPFile file = GetFile(SPResourcePath.Concat(sPDocumentLibrary.RootFolder.ServerRelativePath, SPResourcePath.FromDecodedUrl(path)));
				if (file != null && file.Exists)
				{
					return file.ServerRelativeUrl;
				}
			}
			return SPResourcePath.ToDecodedUrl(m_masterPath);
		}
		set
		{
			InitWeb();
			if (SPFarm.CheckFlag((ServerDebugFlags)112))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				string text = stackTrace.ToString();
				ULS.SendTraceTag(6821329u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Callstack of SPWeb.set_MasterUrl: Url:{0} webTemplateStr:{1} webTemplateId:{2} oldvalue:{3} newvalue:{4} callstack:{5}", Url, (m_strWebTemplate == null) ? "null" : m_strWebTemplate, m_nWebTemplateId, (MasterUrl == null) ? "null" : MasterUrl, (value == null) ? "null" : value, (text == null) ? "null" : text);
			}
			ULS.SendTraceTag(1667641459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching the master page of web url '{0}' from '{1}' to '{2}'", Url, MasterUrl, value);
			SPUtilityInternal.ValidateServerRelativeUrl(value);
			m_masterPath = SPResourcePath.FromDecodedUrl(value);
			m_masterUrlChanged = true;
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty]
	public string CustomMasterUrl
	{
		get
		{
			if (m_customMasterPath == null)
			{
				InitWebPublic();
			}
			return SPResourcePath.ToDecodedUrl(m_customMasterPath);
		}
		set
		{
			InitWeb();
			if (SPFarm.CheckFlag((ServerDebugFlags)112))
			{
				StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
				string text = stackTrace.ToString();
				ULS.SendTraceTag(6821330u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Callstack of SPWeb.set_CustomMasterUrl: Url:{0} webTemplateStr:{1} webTemplateId:{2} oldvalue:{3} newvalue:{4} callstack:{5}", Url, (m_strWebTemplate == null) ? "null" : m_strWebTemplate, m_nWebTemplateId, (CustomMasterUrl == null) ? "null" : CustomMasterUrl, (value == null) ? "null" : value, (text == null) ? "null" : text);
			}
			ULS.SendTraceTag(1667641460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching the custom master page of web url '{0}' from '{1}' to '{2}'", Url, CustomMasterUrl, value);
			SPUtilityInternal.ValidateServerRelativeUrl(value);
			m_customMasterPath = SPResourcePath.FromDecodedUrl(value);
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public Guid DesignPackageId
	{
		get
		{
			InitWebPublic();
			return m_designPackageId;
		}
		set
		{
			InitWeb();
			ULS.SendTraceTag(21504349u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching the design package ID of web with url'{0}' from '{1}' to '{2}'", Url, DesignPackageId, value);
			m_designPackageId = value;
			m_bIsDirty = true;
		}
	}

	[ClientCallable]
	public string SiteLogoUrl
	{
		get
		{
			InitWebPublic();
			return m_strSiteLogoUrl;
		}
		set
		{
			InitWeb();
			m_strSiteLogoUrl = ((value == null) ? "" : value);
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string SiteLogoDescription
	{
		get
		{
			InitWebPublic();
			if (m_strSiteLogoDescription == null)
			{
				return "";
			}
			return m_strSiteLogoDescription;
		}
		set
		{
			InitWeb();
			m_strSiteLogoDescription = ((value == null) ? "" : value);
			m_bIsDirty = true;
		}
	}

	[ClientCallable]
	public string Description
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == UICulture.LCID)
			{
				if (m_strDescription != null)
				{
					return m_strDescription;
				}
				InitWeb();
				return m_strDescription;
			}
			return DescriptionResource.Value;
		}
		set
		{
			InitWeb();
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Description, value))
			{
				DescriptionResource.Value = value;
			}
			if (CultureInfo.CurrentUICulture.LCID == UICulture.LCID)
			{
				m_strDescription = ((value == null) ? "" : value);
				m_bIsDirty = true;
			}
		}
	}

	internal string DescriptionNoResource
	{
		get
		{
			if (m_strDescription != null)
			{
				return m_strDescription;
			}
			InitWeb();
			return m_strDescription;
		}
	}

	[ClientCallable]
	internal string WelcomePage
	{
		get
		{
			InitWeb();
			string text = SPResourcePath.GetDecodedUrlOrDefault(m_welcomePagePath) + m_strWelcomePageParameters;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.BrowseDirectories))
			{
				return RootFolder.WelcomePage;
			}
		}
	}

	internal string WelcomePageForSPD
	{
		get
		{
			InitWeb();
			string text = SPResourcePath.GetDecodedUrlOrDefault(m_welcomePagePath) + m_strWelcomePageParameters;
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.BrowseDirectories))
			{
				string text2 = RootFolder.WelcomePage;
				if (string.IsNullOrWhiteSpace(text2) || Array.IndexOf(allowedViewAsWelPageTemplate, WebTemplate) > -1 || (m_Site != null && m_Site.RootWeb != null && Array.IndexOf(allowedViewAsWelPageTemplate, m_Site.RootWeb.WebTemplate) > -1))
				{
					foreach (SPList list in Lists)
					{
						if (list.BaseTemplate == SPListTemplateType.DocumentLibrary && !list.IsSystemList && list.DefaultView != null && !string.IsNullOrWhiteSpace(list.DefaultView.Url))
						{
							text2 = list.DefaultView.Url;
							break;
						}
					}
				}
				return text2;
			}
		}
	}

	internal SPResourcePath WelcomePagePath
	{
		get
		{
			InitWeb();
			return m_welcomePagePath;
		}
	}

	internal string WelcomePageParameters
	{
		get
		{
			InitWeb();
			return m_strWelcomePageParameters;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string RequestAccessEmail
	{
		get
		{
			CheckPermissions(SPBasePermissions.EnumeratePermissions);
			return GetRequestAccessEmail();
		}
		set
		{
			if (!Site.WebApplication.RequestAccessEnabled)
			{
				throw new NotSupportedException(SPResource.GetString("EmailServiceNotConfigured"));
			}
			if (SPWebService.ContentService.CreateActiveDirectoryAccounts)
			{
				throw new NotSupportedException(SPResource.GetString("RequestAccessNotAllowedOnVirtualServer"));
			}
			if (!HasUniqueRoleAssignments)
			{
				throw new SPException(SPResource.GetString("RequestAccessUniqueWebs"));
			}
			string requestAccessEmail = GetRequestAccessEmail();
			SPGlobal.FilterNullSize(value, 255, "RequestAccessEmail");
			Request.SetRequestAccessInfo(Url, null, 0u, bGrantRequestAccess: true, value.Trim());
			if (string.Compare(requestAccessEmail, value.Trim(), StringComparison.OrdinalIgnoreCase) != 0 && SPAuditLog.Enabled)
			{
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				ModifiedProperty modifiedProperty = new ModifiedProperty();
				modifiedProperty.Name = "RequestAccessEnabled";
				modifiedProperty.OldValue = (!string.IsNullOrWhiteSpace(requestAccessEmail)).ToString();
				modifiedProperty.NewValue = (!string.IsNullOrWhiteSpace(value)).ToString();
				list.Add(modifiedProperty);
				modifiedProperty = new ModifiedProperty();
				modifiedProperty.Name = "RequestAccessEmail";
				modifiedProperty.OldValue = requestAccessEmail;
				modifiedProperty.NewValue = value.Trim();
				list.Add(modifiedProperty);
				WriteAuditLog(SharePointAuditOperation.WebRequestAccessModified, list);
			}
		}
	}

	internal string OldRequestAccessEmail
	{
		get
		{
			if (Properties.ContainsKey("OldRequestAccessEmail"))
			{
				return Properties["OldRequestAccessEmail"];
			}
			return string.Empty;
		}
		set
		{
			Properties["OldRequestAccessEmail"] = value;
			try
			{
				Properties.Update();
				ULS.SendTraceTag(9057695u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated property bag with new value of SPWeb.OldRequestAccessEmail.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9057696u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update value of OldRequestAccessEmail. Exception: {0}", ex);
				throw;
			}
		}
	}

	internal string AccessRequestSiteDescription
	{
		get
		{
			if (Properties.ContainsKey("AccessRequestSiteDescription"))
			{
				return Properties["AccessRequestSiteDescription"];
			}
			return string.Empty;
		}
		set
		{
			Properties["AccessRequestSiteDescription"] = value;
			try
			{
				Properties.Update();
				ULS.SendTraceTag(35456195u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated property bag with new value of SPWeb.AccessRequestSiteDescription.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35456196u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update value of AccessRequestSiteDescription. Exception: {0}", ex);
				throw;
			}
		}
	}

	internal bool UseAccessRequestDefault
	{
		get
		{
			if (m_lFlags == -1)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						InitWeb();
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(36229462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UseAccessRequestDefault_get() UnAuthorizedException while performing InitWeb().");
						return false;
					}
				}
			}
			bool flag = 0 != (m_lFlags & 0x40000000);
			if (string.IsNullOrEmpty(GetRequestAccessEmail()) && m_defaultEmail)
			{
				flag = true;
			}
			ULS.SendTraceTag(36229463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::UseAccessRequestDefault_get(): Return value for UseAccessRequestDefault was {0}.", flag);
			return flag;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 1073741824;
			}
			else
			{
				m_lFlags &= -1073741825;
			}
			ULS.SendTraceTag(36229464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::UseAccessRequestDefault_set(): Setting UseAccessRequestDefault value to {0}.", value);
			m_bIsDirty = true;
		}
	}

	public bool RequestAccessEnabled
	{
		get
		{
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
			SharingState sharingState = SharingState.Unspecified;
			if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && 21 == WebTemplateId)
			{
				sharingState = Site.SiteSubscription.SharingSettings.GetODBAccessRequests(this);
				ULS.SendTraceTag(20316559u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPWeb:RequestAccessEnabled(): ODBAccessRequests from TenantStore is {0}.", sharingState.ToString());
			}
			if (sharingState == SharingState.Off)
			{
				ULS.SendTraceTag(20316560u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPWeb:RequestAccessEnabled: Returning AccessRequests as false for this ODB based on Tenant Admin Setting.");
				return false;
			}
			if (string.IsNullOrEmpty(GetRequestAccessEmail()))
			{
				if (flag)
				{
					return UseAccessRequestDefault;
				}
				return false;
			}
			return true;
		}
	}

	public string SiteClientTag
	{
		get
		{
			EnsureSiteClientTag();
			if (string.IsNullOrEmpty(m_siteClientTagStr))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(m_siteClientTag);
				stringBuilder.Append("$$");
				stringBuilder.Append(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion);
				m_siteClientTagStr = stringBuilder.ToString();
			}
			return m_siteClientTagStr;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(SetProperty = false)]
	public DateTime Created
	{
		get
		{
			if (m_TimeCreated == default(DateTime))
			{
				InitWebPublic();
			}
			return m_TimeCreated;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_TimeCreated = value;
			m_bUpdateTimeCreated = true;
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public DateTime LastItemModifiedDate
	{
		get
		{
			if (!m_bExtendedProperties)
			{
				FetchExtendedProperties();
			}
			return m_TimeLastModified;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_TimeLastModified = value;
			m_bUpdateTimeLastModified = true;
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public DateTime LastItemUserModifiedDate
	{
		get
		{
			if (!m_bExtendedProperties)
			{
				FetchExtendedProperties();
			}
			return m_TimeLastUserModified;
		}
	}

	[ClientCallable]
	public bool DocumentLibraryCalloutOfficeWebAppPreviewersDisabled => Site.WebApplication.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;

	[ClientCallable]
	public bool RecycleBinEnabled => Site.WebApplication.RecycleBinEnabled;

	public bool RequireDynamicCanary
	{
		get
		{
			if (Site != null)
			{
				SPWebApplication webApplication = Site.WebApplication;
				if (webApplication != null)
				{
					return webApplication.RequireDynamicCanary(Site.Zone);
				}
			}
			return false;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
	[ClientCallable]
	public string Title
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == UICulture.LCID)
			{
				if (m_strTitle != null)
				{
					return m_strTitle;
				}
				InitWeb();
				return m_strTitle;
			}
			string value = TitleResource.Value;
			if (!string.IsNullOrEmpty(m_strTitleResourceId) && Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(m_strTitleResourceId, "core", (uint)CultureInfo.CurrentUICulture.LCID) == value)
			{
				return m_strTitle;
			}
			return value;
		}
		set
		{
			InitWeb();
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(Title, value))
			{
				TitleResource.Value = value;
			}
			if (CultureInfo.CurrentUICulture.LCID == UICulture.LCID)
			{
				m_strTitle = ((value == null) ? "" : value);
				m_bIsDirty = true;
			}
		}
	}

	internal string TitleNoResource
	{
		get
		{
			if (m_strTitle != null)
			{
				return m_strTitle;
			}
			InitWeb();
			return m_strTitle;
		}
		set
		{
			InitWeb();
			m_strTitle = ((value == null) ? "" : value);
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public SPUser Author
	{
		get
		{
			InitWeb();
			return SiteUsers.GetByID((int)m_AuthorID);
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			SetAuthor(value);
		}
	}

	[ClientCallable]
	public string Url => SPResourcePath.GetDecodedUrlOrDefault(Path);

	[ClientCallable(Name = "ResourcePath")]
	public SPResourcePath Path
	{
		get
		{
			if (IsAppWeb)
			{
				if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(m_appWebPath)))
				{
					m_appWebPath = Site.BuildFullAppWebUrl(AppWebDomainId, ServerRelativePath);
				}
				return m_appWebPath;
			}
			if (m_path == null)
			{
				m_path = Site.MakeFullUrl(ServerRelativePath);
			}
			return m_path;
		}
	}

	public string NonHostHeaderUrl => SPResourcePath.GetDecodedUrlOrDefault(NonHostHeaderPath);

	internal SPResourcePath NonHostHeaderPath
	{
		get
		{
			if (m_nonAppHostHeaderPath == null)
			{
				m_nonAppHostHeaderPath = Site.MakeNonAppHostHeaderUrl(ServerRelativePath);
			}
			return m_nonAppHostHeaderPath;
		}
	}

	[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain any of the following characters: ([~\"#%&\\*:<>?\\\\{|}\\x7F])|(\\.\\.)|(//)|(^\\.)|(\\.$)|(^_)")]
	[ClientCallableConstraint(FixedId = "urlReserved", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain any of the reserved Urls.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string ServerRelativeUrl
	{
		get
		{
			return SPResourcePath.GetDecodedUrlOrDefault(ServerRelativePath);
		}
		set
		{
			InitWeb();
			string text = value;
			SPGlobal.ValidateWebName(text, bAcceptLeadingTrailingSlash: true, bCreate: true);
			if ((text = text.Trim()) == string.Empty)
			{
				throw new SPException(SPResource.GetString("CannotRenameWebToEmpty"));
			}
			if (!SPUtilityInternal.StsCompareStrings(SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl), text))
			{
				if (!Site.IsValidWebUrl(text))
				{
					throw new ArgumentException(SPResource.GetString("InvalidUrl", text));
				}
				m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(text);
				m_bSvrUrlChanged = true;
			}
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public SPResourcePath ServerRelativePath
	{
		get
		{
			if (m_strServerRelativeUrl != null)
			{
				return m_strServerRelativeUrl;
			}
			InitWebPublic();
			return m_strServerRelativeUrl;
		}
	}

	internal string DefaultUrl => m_strDefaultUrl;

	internal SPResourcePath DefaultPath => m_strDefaultPath;

	public bool IsRootWeb => Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(ServerRelativeUrl, Site.ServerRelativeUrl);

	[ClientCallable(Name = "Id")]
	public Guid ID
	{
		get
		{
			if (m_guidId != Guid.Empty)
			{
				return m_guidId;
			}
			InitWebPublic();
			return m_guidId;
		}
	}

	internal string CanonicalId => SPObjectFactory.GetWebCanonicalId(this);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPPropertyBag Properties
	{
		get
		{
			if (m_PropertyBag == null)
			{
				m_PropertyBag = new SPPropertyBag(GetProperties, UpdateProperties);
			}
			return m_PropertyBag;
		}
	}

	public Hashtable AllProperties
	{
		get
		{
			if (m_htProperties == null)
			{
				if (m_PropertyArray == null)
				{
					m_PropertyArray = Request.GetWebMetainfo(Url);
				}
				m_htProperties = Microsoft.SharePoint.Utilities.SPUtility.HashtableFromArray(m_PropertyArray);
			}
			return m_htProperties;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public ISet<string> IndexedPropertyKeys
	{
		get
		{
			if (m_indexedPropertyKeys == null)
			{
				m_indexedPropertyKeys = SPUtilityInternal.GetIndexedPropertyKeys(AllProperties);
			}
			return m_indexedPropertyKeys;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "AllProperties")]
	internal SPPropertyValues AllProperties_Client
	{
		get
		{
			if (m_allProps == null)
			{
				m_allProps = new SPWebPropertyValues(this);
			}
			return m_allProps;
		}
	}

	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AppInstanceId
	{
		get
		{
			if (!m_appInstanceId.HasValue)
			{
				InitWebPublic();
			}
			return m_appInstanceId.Value;
		}
	}

	internal Uri RemoteAppUrl
	{
		get
		{
			InitWebPublic();
			if (null == m_remoteAppUrl && !string.IsNullOrEmpty(m_remoteAppUrlString))
			{
				m_remoteAppUrl = new Uri(m_remoteAppUrlString);
			}
			return m_remoteAppUrl;
		}
	}

	internal string OAuthAppId
	{
		get
		{
			InitWebPublic();
			return m_oauthAppId;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string AppDatabaseName
	{
		get
		{
			InitWebPublic();
			return m_appDatabaseName;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid AppDatabaseServerReferenceId
	{
		get
		{
			InitWebPublic();
			return m_appDatabaseServerReferenceId;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public string AppDatabaseTargetApplicationId
	{
		get
		{
			InitWebPublic();
			return m_appDatabaseTargetApplicationId;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public DateTime? AppDatabaseLastAccessedDate
	{
		get
		{
			InitWebPublic();
			if (!string.IsNullOrEmpty(m_appDatabaseLastAccessedDate))
			{
				return DateTime.Parse(m_appDatabaseLastAccessedDate, DateTimeFormatInfo.InvariantInfo);
			}
			return null;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAppDatabaseStorageState AppDatabaseStorageState
	{
		get
		{
			InitWebPublic();
			return m_appDatabaseStorageState;
		}
	}

	[Obsolete("this property always returns System.Web.Configuration.AuthenticationMode.Windows")]
	public AuthenticationMode AuthenticationMode => AuthenticationMode.Windows;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsADAccountCreationMode
	{
		get
		{
			if (Site.WebApplication is SPAdministrationWebApplication)
			{
				return false;
			}
			return Site.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool IsADEmailEnabled => Site.WebApplication.SendLoginCredentialsByEmail;

	public bool MasterPageReferenceEnabled => Site.WebApplication.MasterPageReferenceEnabled;

	public bool PresenceEnabled
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 1) == 1;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 1;
			}
			else
			{
				m_lFlags &= -2;
			}
			m_bIsDirty = true;
		}
	}

	internal bool EffectiveExcludeFromOfflineClient
	{
		get
		{
			if (SiteSubscriptionSettingsCache.ExcludeOfflineClient)
			{
				return true;
			}
			return ExcludeFromOfflineClient;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ExcludeFromOfflineClient
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x80000) != 0;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 524288;
			}
			else
			{
				m_lFlags &= -524289;
			}
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ThirdPartyMdmEnabled => SiteSubscriptionSettingsCache.ThirdPartyMdmEnabled;

	internal bool TenantHoldEnabled => SiteSubscriptionSettingsCache.TenantHoldEnabled;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	internal bool TenantTagPolicyEnabled => SiteSubscriptionSettingsCache.TenantTagPolicyEnabled;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ContainsConfidentialInfo
	{
		get
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(5566789u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::ContainsConfidentialInfo_get() Tried to access this property in 14 mode. Returning false.");
				return false;
			}
			if (m_lFlags == -1)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						InitWeb();
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(5566790u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::ContainsConfidentialInfo_get() UnAuthorizedException while performing InitWeb().");
						return false;
					}
				}
			}
			bool flag = 0 != (m_lFlags & 0x4000000);
			if (flag)
			{
				bool allowSiteConfidentialitySetting = false;
				flag = flag && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, this) && SPSelfServiceCreateHelper.GetAllowSiteConfidentialityFromTenant(Site.SiteSubscription, out allowSiteConfidentialitySetting) && allowSiteConfidentialitySetting;
			}
			ULS.SendTraceTag(5566791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::ContainsConfidentialInfo_get(): Return value for ContainsConfidentialInfo was {0}.", flag);
			return flag;
		}
		set
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(5566792u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::ContainsConfidentialInfo_set() Tried to set this property in 14 mode. Throwing invalid operation exception.");
				throw new InvalidOperationException();
			}
			bool allowSiteConfidentialitySetting = false;
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, this) || !SPSelfServiceCreateHelper.GetAllowSiteConfidentialityFromTenant(Site.SiteSubscription, out allowSiteConfidentialitySetting) || !allowSiteConfidentialitySetting)
			{
				ULS.SendTraceTag(5566793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::ContainsConfidentialInfo_set(): Since the DLPLite flight is off, or tenant setting does not allow changing this property, this value will not be set for ContainsConfidentialInfo to {0}.", value);
				return;
			}
			InitWeb();
			if (value)
			{
				SPReliabilityMonitorBase.WriteStartTag(5566794u, "DLPLite: [SPWeb::ContainsConfidentialInfo_set()] Site is being marked as having confidential information.");
				m_lFlags |= 67108864;
			}
			else
			{
				m_lFlags &= -67108865;
			}
			ULS.SendTraceTag(5566795u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::ContainsConfidentialInfo_set(): Setting value for ContainsConfidentialInfo to {0}.", value);
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPDataLeakagePreventionStatusInfo DataLeakagePreventionStatusInfo
	{
		get
		{
			SPReliabilityMonitorBase.WriteStartTag(8271113u, "DataLeakagePreventionStatusInfo invoked");
			SPDataLeakagePreventionStatusInfo sPDataLeakagePreventionStatusInfo = new SPDataLeakagePreventionStatusInfo();
			sPDataLeakagePreventionStatusInfo.ExternalSharingTipsEnabled = Site.ExternalSharingTipsEnabled;
			sPDataLeakagePreventionStatusInfo.ContainsConfidentialInfo = ContainsConfidentialInfo;
			if (sPDataLeakagePreventionStatusInfo.ExternalSharingTipsEnabled)
			{
				SPReliabilityMonitorBase.WriteStartTag(8271114u, "DataLeakagePreventionStatusInfo ExternalSharingTipsEnabled is true.");
			}
			if (sPDataLeakagePreventionStatusInfo.ContainsConfidentialInfo)
			{
				SPReliabilityMonitorBase.WriteStartTag(8271115u, "DataLeakagePreventionStatusInfo ContainsConfidentialInfo is true.");
			}
			sPDataLeakagePreventionStatusInfo.ExternalSharingTipsLearnMoreUrl = (sPDataLeakagePreventionStatusInfo.ExternalSharingTipsEnabled ? SPCollaborationTypesHelper.GetExternalSharingHelpLinkUrlWithDefault(Site.SiteSubscription) : string.Empty);
			sPDataLeakagePreventionStatusInfo.ContainsConfidentialInfoLearnMoreUrl = (sPDataLeakagePreventionStatusInfo.ContainsConfidentialInfo ? SPSelfServiceCreateHelper.GetAllowSiteConfidentialityHelpLinkUrlWithDefault(Site.SiteSubscription) : string.Empty);
			return sPDataLeakagePreventionStatusInfo;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool MembersCanShare
	{
		get
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(3237023u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::MembersCanShare_get() Tried to access this property in 14 mode. Returning false.");
				return false;
			}
			if (!HasUniqueRoleAssignments)
			{
				ULS.SendTraceTag(3237024u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get() Returning MembersCanShare value from parent web since current web doesn't have UniqueRoleAssignments.");
				return FirstUniqueAncestorWeb.MembersCanShare;
			}
			if (m_lFlags == -1)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						InitWeb();
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(3237025u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::MembersCanShare_get() UnAuthorizedException while performing InitWeb().");
						return false;
					}
				}
			}
			SharingState sharingState = SharingState.Unspecified;
			if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && WebTemplateId == 21)
			{
				sharingState = Site.SiteSubscription.SharingSettings.GetODBMembersCanShare(this);
				ULS.SendTraceTag(20050639u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): MCSODBPolicy from TenantStore is {0}.", sharingState.ToString());
			}
			switch (sharingState)
			{
			case SharingState.Off:
				ULS.SendTraceTag(20050640u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): Returning MCS as false for this ODB based on Tenant Admin Setting.");
				return false;
			case SharingState.On:
				ULS.SendTraceTag(20050641u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): Returning MCS as true for this ODB based on Tenant Admin Setting.");
				return true;
			case SharingState.Unspecified:
				ULS.SendTraceTag(20050642u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): Tenant Admin has not specified ODB MCS policy.");
				break;
			}
			bool flag = 0 != (m_lFlags & 0x1000000);
			ULS.SendTraceTag(3237026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::MembersCanShare_get(): Return value for MembersCanShare was {0}.", flag);
			return flag;
		}
		set
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(3237027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::MembersCanShare_set() Tried to set this property in 14 mode. Throwing invalid operation exception.");
				throw new InvalidOperationException();
			}
			SharingState sharingState = SharingState.Unspecified;
			if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && WebTemplateId == 21)
			{
				sharingState = Site.SiteSubscription.SharingSettings.GetODBMembersCanShare(this);
				ULS.SendTraceTag(20050643u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_set(): MCSODBPolicy from TenantStore is {0}.", sharingState.ToString());
				if (sharingState != SharingState.Unspecified)
				{
					ULS.SendTraceTag(20050644u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_set(): TenantAdmin does not allow MembersCanShare for ODB to be set.");
					throw new SPException(SPResource.GetString("OrganizationManagingSettingsMessage"));
				}
			}
			InitWeb();
			if (!membersCanShareOldValue.HasValue)
			{
				membersCanShareOldValue = (m_lFlags & 0x1000000) != 0;
			}
			if (value)
			{
				m_lFlags |= 16777216;
			}
			else
			{
				m_lFlags &= -16777217;
			}
			ULS.SendTraceTag(3237056u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::MembersCanShare_set(): Setting value for MembersCanShare to {0}.", value);
			m_bIsDirty = true;
			membersCanShareChanged = membersCanShareOldValue.Value != value;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public bool PreviewFeaturesEnabled
	{
		get
		{
			bool flag = false;
			return SiteSubscriptionSettingsCache.PreviewFeaturesEnabled;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool NotificationsInOneDriveForBusinessEnabled
	{
		get
		{
			bool result = true;
			SPSiteSubscription siteSubscription = Site.SiteSubscription;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings != null && settings.TryGetProperty("SendNotificationsODB", out bool value))
				{
					result = value;
				}
			}
			return result;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool NotificationsInSharePointEnabled
	{
		get
		{
			bool result = true;
			SPSiteSubscription siteSubscription = Site.SiteSubscription;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings != null && settings.TryGetProperty("SendNotificationsSharepoint", out bool value))
				{
					result = value;
				}
			}
			return result;
		}
	}

	internal bool EnableCompanyWideSharingLinks
	{
		get
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(17081025u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::EnableCompanyWideSharingLinks_get() Tried to access this property in 14 mode. Returning false.");
				return false;
			}
			bool flag = false;
			bool disableCompanyWideSharingLinks = Site.DisableCompanyWideSharingLinks;
			flag = ((!SPKillSwitch.IsActivated(RemoveMCSFromEnableCompanyWideSharingLinksChecksKillswitchId, "2/27/2018", "Sharing_RemoveMCSFromEnableCompanyWideSharingLinksChecks")) ? (!disableCompanyWideSharingLinks) : (!disableCompanyWideSharingLinks && (WebTemplateId == 21 || MembersCanShare)));
			ULS.SendTraceTag(17081026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::EnableCompanyWideSharingLinks_get(): Return value for EnableCompanyWideSharingLinks was {0}.", flag);
			return flag;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool DisableAppViews
	{
		get
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(19771481u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::DisableAppViews_get() Tried to access this property in 14 mode. Returning false.");
				return false;
			}
			bool flag = false;
			if (Site.DisableAppViews)
			{
				flag = true;
			}
			else
			{
				if (m_lFlags == -1)
				{
					InitWeb();
				}
				flag = 0 != (m_lFlags & 0x8000000);
			}
			ULS.SendTraceTag(19771482u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableAppViews_get(): Return value for DisableAppViews was {0}.", flag);
			return flag;
		}
		set
		{
			InitWeb();
			ULS.SendTraceTag(19771483u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableAppViews_set(): Setting DisableAppViews value to {0}.", value);
			if (value)
			{
				m_lFlags |= 134217728;
			}
			else
			{
				m_lFlags &= -134217729;
			}
			m_bIsDirty = true;
		}
	}

	internal bool InternalDisableAppViews
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			bool flag = 0 != (m_lFlags & 0x8000000);
			ULS.SendTraceTag(19771484u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::InternalDisableAppViews_get(): Return value for InternalDisableAppViews was {0}.", flag);
			return flag;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool DisableFlows
	{
		get
		{
			if (UIVersion < 15)
			{
				ULS.SendTraceTag(19771485u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::DisableFlows_get() Tried to access this property in 14 mode. Returning false.");
				return false;
			}
			bool flag = false;
			if (Site.DisableFlows)
			{
				flag = true;
			}
			else
			{
				if (m_lFlags == -1)
				{
					InitWeb();
				}
				flag = 0 != (m_lFlags & 0x10000000);
			}
			ULS.SendTraceTag(19771486u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableFlows_get(): Return value for DisableFlows was {0}.", flag);
			return flag;
		}
		set
		{
			InitWeb();
			ULS.SendTraceTag(19771487u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableFlows_set(): Setting DisableFlows value to {0}.", value);
			if (value)
			{
				m_lFlags |= 268435456;
			}
			else
			{
				m_lFlags &= -268435457;
			}
			m_bIsDirty = true;
		}
	}

	internal bool InternalDisableFlows
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			bool flag = 0 != (m_lFlags & 0x10000000);
			ULS.SendTraceTag(19771488u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::InternalDisableFlows_get(): Return value for InternalDisableFlows was {0}.", flag);
			return flag;
		}
	}

	[ClientCallable]
	public bool EnableMinimalDownload
	{
		get
		{
			if (m_lFlags == -1)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						InitWeb();
					}
					catch (UnauthorizedAccessException)
					{
						return false;
					}
				}
			}
			return 0 != (m_lFlags & 0x100000);
		}
		set
		{
			InitWeb();
			if (value)
			{
				if (UIVersion < 15)
				{
					throw new InvalidOperationException();
				}
				m_lFlags |= 1048576;
			}
			else
			{
				m_lFlags &= -1048577;
			}
			m_bIsDirty = true;
		}
	}

	internal bool HasListScopedUserCustomActions
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return 0 != (m_lFlags & 0x20000);
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 131072;
			}
			else
			{
				m_lFlags &= -131073;
			}
			m_bIsDirty = true;
		}
	}

	internal bool HasWebScopedUserCustomActions
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return 0 != (m_lFlags & 0x10000);
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 65536;
			}
			else
			{
				m_lFlags &= -65537;
			}
			m_bIsDirty = true;
		}
	}

	public bool EffectivePresenceEnabled
	{
		get
		{
			if (PresenceEnabled)
			{
				return Site.WebApplication.PresenceEnabled;
			}
			return false;
		}
	}

	[ClientCallable]
	public bool SyndicationEnabled
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 8) == 0;
		}
		set
		{
			InitWeb();
			if (!value)
			{
				m_lFlags |= 8;
			}
			else
			{
				m_lFlags &= -9;
			}
			m_bIsDirty = true;
		}
	}

	[ClientCallable]
	public bool AllowRssFeeds
	{
		get
		{
			if (Site.AllowRssFeeds)
			{
				return SyndicationEnabled;
			}
			return false;
		}
	}

	[ClientCallable]
	public bool QuickLaunchEnabled
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x20) != 0;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 32;
			}
			else
			{
				m_lFlags &= -33;
			}
			m_bIsDirty = true;
		}
	}

	[ClientCallable]
	public bool HorizontalQuickLaunch
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				return (m_lFlags2 & 1) != 0;
			}
			return false;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				if (value)
				{
					m_lFlags2 |= 1L;
				}
				else
				{
					m_lFlags2 &= -2L;
				}
				m_bIsDirty = true;
			}
		}
	}

	internal bool HasPendingWebTemplateExtension
	{
		get
		{
			if (!SPKillSwitch.IsActivated(HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				return (m_lFlags2 & 8) != 0;
			}
			return false;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				if (value)
				{
					m_lFlags2 |= 8L;
				}
				else
				{
					m_lFlags2 &= -9L;
				}
				m_bIsDirty = true;
			}
		}
	}

	public bool HasAutogeneratedWebLogo
	{
		get
		{
			if (!SPKillSwitch.IsActivated(HasAutogenerateWebLogoKillSwitchId, "1/12/2018", "HasAutogeneratedWebLogo"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				return (m_lFlags2 & 0xF) != 0;
			}
			return false;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(HasAutogenerateWebLogoKillSwitchId, "1/12/2018", "HasAutogeneratedWebLogo"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				if (value)
				{
					m_lFlags2 |= 15L;
				}
				else
				{
					m_lFlags2 &= -16L;
				}
				m_bIsDirty = true;
			}
		}
	}

	[ClientCallable(IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPVariantThemeType HeaderEmphasis
	{
		get
		{
			if (!SPKillSwitch.IsActivated(HeaderEmphasisFlagKillSwitchId, "3/27/2018", "HeaderEmphasisFlag"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				int num = 0;
				if ((m_lFlags2 & 0x10) == 16)
				{
					num++;
				}
				if ((m_lFlags2 & 0x20) == 32)
				{
					num += 2;
				}
				return num switch
				{
					2 => SPVariantThemeType.Soft, 
					3 => SPVariantThemeType.Strong, 
					_ => SPVariantThemeType.None, 
				};
			}
			return SPVariantThemeType.None;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(HeaderEmphasisFlagKillSwitchId, "3/27/2018", "HeaderEmphasisFlag"))
			{
				if (m_lFlags2 == -1)
				{
					InitWeb();
				}
				if ((SPVariantThemeType.Soft & value) == SPVariantThemeType.Soft)
				{
					m_lFlags2 |= 32L;
				}
				else
				{
					m_lFlags2 &= -33L;
				}
				if (((SPVariantThemeType)1 & value) == (SPVariantThemeType)1)
				{
					m_lFlags2 |= 16L;
				}
				else
				{
					m_lFlags2 &= -17L;
				}
				m_bIsDirty = true;
			}
		}
	}

	public bool HideSiteContentsLink
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x400000) != 0;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 4194304;
			}
			else
			{
				m_lFlags &= -4194305;
			}
			m_bIsDirty = true;
		}
	}

	[ClientCallable]
	public bool TreeViewEnabled
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x40) != 0;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 64;
				SPReliabilityMonitorBase.WriteStartTag(5251466u, "Navigation_TreeViewEnabled");
			}
			else
			{
				m_lFlags &= -65;
			}
			m_bIsDirty = true;
		}
	}

	public bool ParserEnabled
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x80) == 0;
		}
		set
		{
			InitWeb();
			if (!value)
			{
				m_lFlags |= 128;
			}
			else
			{
				m_lFlags &= -129;
			}
			m_bIsDirty = true;
		}
	}

	public bool CacheAllSchema
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x200) != 0;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 512;
			}
			else
			{
				m_lFlags &= -513;
			}
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public bool CommentsOnSitePagesDisabled
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return 0 != (m_lFlags & 0x20000000);
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 536870912;
			}
			else
			{
				m_lFlags &= -536870913;
			}
			m_bIsDirty = true;
		}
	}

	internal bool EffectiveCommentsOnSitePagesDisabled
	{
		get
		{
			if (!CommentsOnSitePagesDisabled)
			{
				return Site.EffectiveCommentsOnSitePagesDisabled;
			}
			return true;
		}
	}

	internal SPCommentsDisabledScope CommentsOnSitePagesDisabledScope
	{
		get
		{
			SPCommentsDisabledScope sPCommentsDisabledScope = Site.CommentsOnSitePagesDisabledScope;
			if (sPCommentsDisabledScope == SPCommentsDisabledScope.None && CommentsOnSitePagesDisabled)
			{
				sPCommentsDisabledScope = SPCommentsDisabledScope.Web;
			}
			return sPCommentsDisabledScope;
		}
	}

	public bool PortalMember
	{
		get
		{
			InitWeb();
			return m_bPortalMember;
		}
	}

	[Obsolete("External Security Provider is obsolete.")]
	public bool HasExternalSecurityProvider
	{
		get
		{
			if (m_tHasExternalSecurityProvider == TriState.NA)
			{
				Request.GetExternalSecurityProviderConfiguration(Url, out var pbHasExternalSecurityProvider, out m_strExternalSecurityProviderSetting);
				m_tHasExternalSecurityProvider = (pbHasExternalSecurityProvider ? TriState.True : TriState.False);
			}
			return m_tHasExternalSecurityProvider == TriState.True;
		}
	}

	[Obsolete("External Security Provider is obsolete.")]
	public string ExternalSecurityProviderSetting
	{
		get
		{
			if (HasExternalSecurityProvider)
			{
				return m_strExternalSecurityProviderSetting;
			}
			return null;
		}
	}

	[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
	public uint Language
	{
		get
		{
			if (m_nLanguage == 0)
			{
				InitWebPublic();
			}
			return m_nLanguage;
		}
	}

	public CultureInfo UICulture => LanguageCulture;

	internal CultureInfo LanguageCulture
	{
		get
		{
			if (m_LanguageCulture == null)
			{
				int language = (int)Language;
				try
				{
					m_LanguageCulture = new CultureInfo(language, useUserOverride: false);
				}
				catch (Exception)
				{
				}
			}
			return m_LanguageCulture;
		}
	}

	[ClientCallable]
	public string WebTemplate
	{
		get
		{
			if (m_strWebTemplate != null)
			{
				return m_strWebTemplate;
			}
			InitWeb();
			m_strWebTemplate = Request.WebTemplateName(Url);
			return m_strWebTemplate;
		}
	}

	public int WebTemplateId
	{
		get
		{
			if (m_nWebTemplateId != -1)
			{
				return m_nWebTemplateId;
			}
			InitWeb();
			return m_nWebTemplateId;
		}
	}

	[ClientCallable]
	public short Configuration
	{
		get
		{
			if (m_nProvisionConfig.HasValue)
			{
				return m_nProvisionConfig.Value;
			}
			InitWeb();
			return m_nProvisionConfig.Value;
		}
	}

	internal string WebTemplateConfiguration => WebTemplate + "#" + Configuration.ToString(CultureInfo.InvariantCulture);

	public bool UserIsSiteAdmin
	{
		get
		{
			InitWeb();
			return m_UserIsSiteAdmin;
		}
	}

	internal bool UserIsSiteAuditor
	{
		get
		{
			InitWeb();
			if (!m_UserIsSiteAdmin)
			{
				return m_UserIsSiteAuditor;
			}
			return true;
		}
	}

	public bool UserIsWebAdmin
	{
		get
		{
			if (m_tUserIsWebAdmin != TriState.NA)
			{
				return m_tUserIsWebAdmin == TriState.True;
			}
			InitWeb();
			m_tUserIsWebAdmin = (DoesUserHavePermissions(SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.ManageWeb) ? TriState.True : TriState.False);
			return m_tUserIsWebAdmin == TriState.True;
		}
	}

	public CultureInfo Locale
	{
		get
		{
			if (m_Locale == null)
			{
				InitWebPublic();
				try
				{
					m_Locale = new CultureInfo(m_lcid, useUserOverride: false);
				}
				catch (Exception)
				{
					m_Locale = null;
				}
			}
			return m_Locale;
		}
		set
		{
			InitWeb();
			if (value != null)
			{
				m_Locale = value;
				if (RegionalSettings != null)
				{
					RegionalSettings.LocaleId = (uint)m_Locale.LCID;
				}
				m_bIsDirty = true;
			}
		}
	}

	public int CurrencyLocaleID
	{
		get
		{
			InitRareProps();
			return m_CurrencyLocaleID;
		}
		set
		{
			InitRareProps();
			m_CurrencyLocaleID = value;
		}
	}

	public bool Provisioned
	{
		get
		{
			try
			{
				if (m_lFlags == -1)
				{
					InitWeb();
				}
				return (m_lFlags & 0x100) == 0;
			}
			catch (DirectoryNotFoundException)
			{
				return false;
			}
		}
		internal set
		{
			InitWeb();
			if (!value)
			{
				m_lFlags |= 256;
			}
			else
			{
				m_lFlags &= -257;
			}
			m_lDontIgnoreFlagsMask |= 256;
			m_bIsDirty = true;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public SPRegionalSettings RegionalSettings
	{
		get
		{
			InitWeb();
			return m_spRegionalSettings;
		}
		set
		{
			m_spRegionalSettings = value;
			m_bIsDirty = true;
		}
	}

	internal SPRegionalSettings InternalRegionalSettingsAccess => m_spRegionalSettings;

	internal short MeetingCount
	{
		get
		{
			if (m_nMeetingCount != -2)
			{
				return m_nMeetingCount;
			}
			InitWeb();
			return m_nMeetingCount;
		}
	}

	internal SPMeeting MeetingInformation
	{
		get
		{
			if (m_MeetingInformation == null)
			{
				m_MeetingInformation = new SPMeeting(this);
			}
			return m_MeetingInformation;
		}
	}

	public bool AllowUnsafeUpdates
	{
		get
		{
			return Request.GetIgnoreCanary();
		}
		set
		{
			SetAllowUnsafeUpdates(value);
		}
	}

	internal bool IgnoreCheckOutLock
	{
		get
		{
			return m_bIgnoreLock;
		}
		set
		{
			SetIgnoreCheckOutLock(value);
		}
	}

	[ClientCallable]
	public SPNavigation Navigation
	{
		get
		{
			if (m_Navigation == null)
			{
				InitWeb();
				m_Navigation = new SPNavigation(this);
			}
			return m_Navigation;
		}
	}

	internal SPCachedNavigation CachedNavigation
	{
		get
		{
			if (m_CachedNavigation == null)
			{
				m_CachedNavigation = new SPCachedNavigation(this);
			}
			return m_CachedNavigation;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAudit Audit
	{
		get
		{
			if (m_Audit == null)
			{
				m_Audit = new SPAudit(this, ServerRelativeUrl, SPAuditItemType.Web, this);
			}
			return m_Audit;
		}
	}

	internal SPSiteSubscriptionCache SiteSubscriptionSettingsCache
	{
		get
		{
			if (m_SubscriptionCache == null)
			{
				InitWebPublic();
			}
			return m_SubscriptionCache;
		}
	}

	internal bool NeedToRunFirstBrowseUpgradeActions
	{
		get
		{
			if (m_lFlags == -1)
			{
				InitWeb();
			}
			return (m_lFlags & 0x40000) == 262144;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags |= 262144;
			}
			else
			{
				m_lFlags &= -262145;
			}
			m_bIsDirty = true;
		}
	}

	public virtual Dictionary<string, object> ClientFormWebData
	{
		get
		{
			if (m_webData == null)
			{
				m_webData = new Dictionary<string, object>();
				m_webData["WebUrl"] = ServerRelativeUrl;
				m_webData["EffectivePresenceEnabled"] = EffectivePresenceEnabled;
				m_webData["AllowScriptableWebParts"] = AllowContributorsToEditScriptableParts;
				m_webData["PermissionCustomizePages"] = DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
				m_webData["LCID"] = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
				m_webData["CurrentUserId"] = ((CurrentUser != null) ? CurrentUser.ID : (-1));
			}
			return m_webData;
		}
	}

	internal SPRbsCollectionId RbsCollectionId => new SPRbsCollectionId(Request.GetRbsCollectionId(Url));

	internal bool PublicPropertiesInited
	{
		get
		{
			if (!m_bInited)
			{
				return m_bPublicPropertiesInited;
			}
			return true;
		}
	}

	internal bool PropertiesInited => m_bInited;

	internal bool MsFormsCanBeEnabled => false;

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	internal SPList SitePagesLibrary
	{
		get
		{
			if (m_listWiki == null)
			{
				try
				{
					string serverRelativeUrl = ServerRelativeUrl;
					serverRelativeUrl = ((!(serverRelativeUrl == "/")) ? (serverRelativeUrl + "/SitePages") : "/SitePages");
					m_listWiki = GetList(serverRelativeUrl);
				}
				catch
				{
					m_listWiki = null;
				}
				if (m_listWiki != null && m_listWiki.BaseTemplate != SPListTemplateType.WebPageLibrary)
				{
					m_listWiki = null;
				}
			}
			return m_listWiki;
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	internal SPList SiteAssetsLibrary
	{
		get
		{
			SPList sPList = null;
			try
			{
				return GetList(SiteAssetsLibraryUrl);
			}
			catch
			{
				return null;
			}
		}
	}

	internal string SiteAssetsLibraryUrl
	{
		get
		{
			string serverRelativeUrl = ServerRelativeUrl;
			if (serverRelativeUrl == "/")
			{
				return "/SiteAssets";
			}
			return serverRelativeUrl + "/SiteAssets";
		}
	}

	internal string AppWebDomainId
	{
		get
		{
			InitWebPublic();
			return m_appWebDomainId;
		}
	}

	internal bool IsWOPIFrameRequest { get; set; }

	public bool AllWebTemplatesAllowed
	{
		get
		{
			bool result = true;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					result = !AllProperties.ContainsKey("__WebTemplates") || string.IsNullOrEmpty(((string)AllProperties["__WebTemplates"]).Trim());
				}
				catch (UnauthorizedAccessException)
				{
					result = true;
				}
			}
			return result;
		}
	}

	public string ExecuteUrl
	{
		get
		{
			string text = null;
			return Request.GetExecuteUrl(Url);
		}
	}

	public string PortalUrl
	{
		get
		{
			InitPortalServerSettings();
			return m_strPortalUrl;
		}
	}

	public string PortalName
	{
		get
		{
			InitPortalServerSettings();
			return m_strPortalName;
		}
	}

	public string PortalSubscriptionUrl
	{
		get
		{
			if (!m_bPortalSubInited)
			{
				Request.GetPortalSubscriptionUrl(Url, out m_strPortalSubUrl);
				m_bPortalSubInited = true;
			}
			return m_strPortalSubUrl;
		}
	}

	private static object InternalSyncObject
	{
		get
		{
			if (s_InternalSyncObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref s_InternalSyncObject, value, null);
			}
			return s_InternalSyncObject;
		}
	}

	internal WebPartConfiguration VSWPInfo
	{
		get
		{
			if (m_vsWPInfo == null)
			{
				m_vsWPInfo = WebPartConfiguration.GetWPInfo(Site.WebApplication, Site.Zone);
			}
			return m_vsWPInfo;
		}
	}

	internal SafeControls SafeControls => VSWPInfo.SafeControls;

	internal TypeCache TypeCache => VSWPInfo.TypeCache;

	internal DateTime ServerNow => Request.GetDbNow(Url);

	[ClientCallable]
	public SPRecycleBinItemCollection RecycleBin => new SPRecycleBinItemCollection(this);

	[ClientCallable]
	public SPEventReceiverDefinitionCollection EventReceivers
	{
		get
		{
			if (m_eventReceivers == null)
			{
				m_eventReceivers = new SPEventReceiverDefinitionCollection(this);
			}
			return m_eventReceivers;
		}
	}

	[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPActivityEntitySet Activities
	{
		get
		{
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetWebActivities))
			{
				return null;
			}
			Dictionary<string, object> properties = new Dictionary<string, object>();
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.Activities", TaggingUtilities.ReserveTag(21780170u), TaggingUtilities.ReserveTag(21780171u), TaggingUtilities.ReserveTag(21780172u), SPLogType.Engagement, properties);
			SPActivityEntitySet sPActivityEntitySet = null;
			try
			{
				CheckPermissions(SPBasePermissions.ViewListItems);
				sPActivityEntitySet = new SPActivityEntitySet(this);
				sPReliabilityMonitor.Success(properties);
			}
			catch (UnauthorizedAccessException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780173u), ex);
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21780174u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPWeb.Activities: Exception while getting SPWeb Activities. Exception: [{0}]", ex2);
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
			return sPActivityEntitySet;
		}
	}

	[ClientCallable]
	public SPChangeToken CurrentChangeToken => new SPChangeToken(this);

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPContentTypeCollection ContentTypes
	{
		get
		{
			if (m_cts == null)
			{
				m_cts = new SPContentTypeCollection(this, bAll: false);
			}
			return m_cts;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPContentTypeCollection AvailableContentTypes
	{
		get
		{
			if (m_ctsAll == null)
			{
				m_ctsAll = new SPContentTypeCollection(this, bAll: true);
			}
			return m_ctsAll;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFieldCollection Fields
	{
		get
		{
			if (m_flds == null)
			{
				m_flds = new SPFieldCollection(this, bAll: false);
			}
			return m_flds;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPFieldCollection AvailableFields
	{
		get
		{
			if (m_fldsAll == null)
			{
				m_fldsAll = new SPFieldCollection(this, bAll: true);
			}
			return m_fldsAll;
		}
	}

	internal Dictionary<string, string> MinimalFieldTypeDefinitionCollection
	{
		get
		{
			if (m_minFldTypeCollection == null)
			{
				Request.GetMinFieldTypeInfo(Url, out var pvarTypeNames, out var pvarFieldTypeClasses);
				string[] array = (string[])pvarTypeNames;
				string[] array2 = (string[])pvarFieldTypeClasses;
				int num = array.Length;
				m_minFldTypeCollection = new Dictionary<string, string>(num);
				for (int i = 0; i < num; i++)
				{
					m_minFldTypeCollection.Add(array[i], array2[i]);
				}
			}
			return m_minFldTypeCollection;
		}
	}

	public SPFieldTypeDefinitionCollection FieldTypeDefinitionCollection
	{
		get
		{
			if (m_fldTypeCollection == null)
			{
				m_fldTypeCollection = new SPFieldTypeDefinitionCollection(this);
			}
			return m_fldTypeCollection;
		}
	}

	internal SPFieldTypeDefinitionCollection FieldTypeDefinitionCollectionInternal
	{
		get
		{
			if (m_fldTypeCollectionInternal == null)
			{
				m_fldTypeCollectionInternal = new SPFieldTypeDefinitionCollection(this, internalCall: true);
			}
			return m_fldTypeCollectionInternal;
		}
	}

	internal Guid NavParentWebId
	{
		get
		{
			return m_guidNavParentWebId;
		}
		set
		{
			m_guidNavParentWebId = value;
		}
	}

	internal string ContentTypeOrder => m_strContentTypeOrder;

	internal string StoreRelativeUrl => ServerRelativeUrl.Substring(1);

	[ClientCallable]
	public SPUserCustomActionCollection UserCustomActions
	{
		get
		{
			if (m_UserCustomActions == null)
			{
				SPUserCustomActionCollection userCustomActions = new SPUserCustomActionCollection(this);
				m_UserCustomActions = userCustomActions;
			}
			else
			{
				m_UserCustomActions.UnDirty(rebuildCollection: true);
			}
			return m_UserCustomActions;
		}
	}

	[ClientCallableProperty(Name = "TenantAppCatalog", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	internal SPTenantCorporateCatalogAccessor TenantAppCatalog
	{
		get
		{
			if (((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatAlmForSolutions)) || VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.SppplatAlmForSolutions, Site.SiteSubscription)) && SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(this))
			{
				return new SPTenantCorporateCatalogAccessor(this);
			}
			return null;
		}
	}

	[ClientCallableProperty(Name = "SiteCollectionAppCatalog", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	internal SPSiteCollectionCorporateCatalogAccessor SiteCollectionAppCatalog
	{
		get
		{
			if (!SPKillSwitch.IsActivated(SiteCollectionAppCatalogALMKillSwitchId, "11/28/2017", "ALM for Site Collection App Catalog") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatAlmForSolutions) && SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(this))
			{
				return new SPSiteCollectionCorporateCatalogAccessor(this);
			}
			return null;
		}
	}

	[ClientCallableProperty(Name = "OneDriveSharedItems", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	internal SharedDocInfoSet OneDriveSharedItems
	{
		get
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.OneDriveSharedItems", TaggingUtilities.ReserveTag(22688586u), TaggingUtilities.ReserveTag(22688587u), TaggingUtilities.ReserveTag(22688588u));
			SPList sPList = null;
			if (CurrentUser == null || !CurrentUser.IsSiteAdmin)
			{
				ULS.SendTraceTag(22688589u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: only site admin can get access to this API on {0}", Url);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22688590u), "Only site admins can get access to this API");
				throw new UnauthorizedAccessException("Only site admins can get access to this API");
			}
			if (WebTemplateId != 21)
			{
				ULS.SendTraceTag(22688591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: This API only supports OneDrive, but {0} is not OneDrive", Url);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22688592u), "This API only supports OneDrive");
				throw new UnauthorizedAccessException("This API only supports OneDrive");
			}
			if (!SPKillSwitch.IsActivated(SharedByMeGetDefaultDocLibKillSwitchId, "03/12/2018", "SharedByMeGetDefaultDocLib"))
			{
				try
				{
					sPList = DefaultDocumentLibrary();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36512657u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: Exception while getting default docment library via DefaultDocumentLibrary() for {0}. Exception: {1}", Url, ex);
				}
			}
			else
			{
				SPListCollection listsOfTemplate = GetListsOfTemplate(SPListTemplateType.MySiteDocumentLibrary);
				foreach (SPList item in listsOfTemplate)
				{
					if (item.IncludedInMyFilesScope)
					{
						sPList = item;
						break;
					}
				}
			}
			if (sPList == null)
			{
				ULS.SendTraceTag(22688593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: There is no default DocLib found for {0}", Url);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22688594u), "This API only supports MySite default document library");
				throw new NotSupportedException("There is no default document library in this OneDrive");
			}
			try
			{
				SharedDocInfoSet result = new SharedDocInfoSet(sPList);
				sPReliabilityMonitor.Success();
				return result;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22688595u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPWeb.OneDriveSharedItems: Exception while getting OneDrive shared items for {0}. Exception: {1}", Url, ex2);
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				throw;
			}
		}
	}

	internal bool IsDirty => m_bIsDirty;

	[ClientCallableConstraint(FixedId = "validvalue", Type = ClientCallableConstraintType.Custom, Value = "The value MUST be a defined SPValidUIVersion value. ")]
	[ClientCallable]
	public int UIVersion
	{
		get
		{
			if (m_uiVersion == -1)
			{
				try
				{
					InitWebPublic();
				}
				catch
				{
				}
			}
			int num = Site?.CompatibilityLevel ?? 15;
			if (num < 15)
			{
				return 4;
			}
			return num;
		}
		set
		{
		}
	}

	[ClientCallable]
	[Obsolete("Deferred site upgrade removes the need for this.")]
	[SubsetCallableIncludeObsoleteMember]
	public bool UIVersionConfigurationEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public short ClientTag
	{
		get
		{
			InitWebPublic();
			return m_clientTag;
		}
		set
		{
			InitWeb();
			m_clientTag = value;
			m_bIsDirty = true;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid FileDialogPostProcessorId
	{
		get
		{
			if (AllProperties.ContainsKey("vti_filedialogpostprocessorid"))
			{
				return new Guid(AllProperties["vti_filedialogpostprocessorid"] as string);
			}
			return Guid.Empty;
		}
		set
		{
			if (value != Guid.Empty)
			{
				AllProperties["vti_filedialogpostprocessorid"] = value.ToString("B");
			}
			else
			{
				AllProperties.Remove("vti_filedialogpostprocessorid");
			}
		}
	}

	public string CustomUploadPage
	{
		get
		{
			if (AllProperties.ContainsKey("vti_customuploadpage"))
			{
				return AllProperties["vti_customuploadpage"] as string;
			}
			return string.Empty;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				AllProperties["vti_customuploadpage"] = value;
			}
			else
			{
				AllProperties.Remove("vti_customuploadpage");
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowDesignerForCurrentUser
	{
		get
		{
			bool bSiteAllowsDesigner = true;
			SPWeb sPWeb = null;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				bool flag = false;
				try
				{
					sPWeb = Site.RootWeb;
					if (sPWeb.DoesUserHavePermissions(SPBasePermissions.Open))
					{
						bSiteAllowsDesigner = Site.AllowDesigner;
					}
					else
					{
						flag = true;
					}
				}
				catch (UnauthorizedAccessException)
				{
					flag = true;
				}
				if (flag)
				{
					sPWeb = null;
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(Site.ID);
						bSiteAllowsDesigner = sPSite.AllowDesigner;
					});
				}
			}
			if (Site.WebApplication.AllowDesigner)
			{
				if (!bSiteAllowsDesigner)
				{
					if (CurrentUser != null && CurrentUser.IsSiteAdmin)
					{
						return DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowRevertFromTemplateForCurrentUser
	{
		get
		{
			bool bSiteAllowsRevertFromTemplateForCurrentUser = true;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					bSiteAllowsRevertFromTemplateForCurrentUser = Site.AllowRevertFromTemplate;
				}
				catch (UnauthorizedAccessException)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(Site.ID);
						bSiteAllowsRevertFromTemplateForCurrentUser = sPSite.AllowRevertFromTemplate;
					});
				}
			}
			if (Site.WebApplication.AllowRevertFromTemplate)
			{
				if (!bSiteAllowsRevertFromTemplateForCurrentUser)
				{
					if (CurrentUser != null)
					{
						return CurrentUser.IsSiteAdmin;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowMasterPageEditingForCurrentUser
	{
		get
		{
			bool bSiteAllowsMasterPageEditingForCurrentUser = true;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					bSiteAllowsMasterPageEditingForCurrentUser = Site.AllowMasterPageEditing;
				}
				catch (UnauthorizedAccessException)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(Site.ID);
						bSiteAllowsMasterPageEditingForCurrentUser = sPSite.AllowMasterPageEditing;
					});
				}
			}
			if (Site.WebApplication.AllowMasterPageEditing)
			{
				if (!bSiteAllowsMasterPageEditingForCurrentUser)
				{
					if (CurrentUser != null && CurrentUser.IsSiteAdmin)
					{
						return DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool ShowUrlStructureForCurrentUser
	{
		get
		{
			bool bSiteShowsUrlStructureForCurrentUser = true;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					bSiteShowsUrlStructureForCurrentUser = Site.ShowURLStructure;
				}
				catch (UnauthorizedAccessException)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(Site.ID);
						bSiteShowsUrlStructureForCurrentUser = sPSite.ShowURLStructure;
					});
				}
			}
			if (Site.WebApplication.ShowURLStructure)
			{
				if (!bSiteShowsUrlStructureForCurrentUser)
				{
					if (CurrentUser != null)
					{
						return CurrentUser.IsSiteAdmin;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public string DesignerDownloadUrlForCurrentUser
	{
		get
		{
			string designerDownloadUrlForCurrentUser = string.Empty;
			string language = string.Format(CultureInfo.InvariantCulture, "0x{0:x}", new object[1] { Language });
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					designerDownloadUrlForCurrentUser = Site.WebApplication.DesignerDownloadUrl + "&clcid=" + language;
				}
				catch (UnauthorizedAccessException)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(Site.ID);
						designerDownloadUrlForCurrentUser = sPSite.WebApplication.DesignerDownloadUrl + "&clcid=" + language;
					});
				}
			}
			return designerDownloadUrlForCurrentUser;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowCreateDeclarativeWorkflowForCurrentUser
	{
		get
		{
			if (!Site.WebApplication.AllowCreateDeclarativeWorkflow)
			{
				return false;
			}
			return CheckDesignerSettingFromSite((SPSite x) => x.AllowCreateDeclarativeWorkflow);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowSavePublishDeclarativeWorkflowForCurrentUser
	{
		get
		{
			if (!Site.WebApplication.AllowSavePublishDeclarativeWorkflow)
			{
				return false;
			}
			return CheckDesignerSettingFromSite((SPSite x) => x.AllowSavePublishDeclarativeWorkflow);
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser
	{
		get
		{
			if (!Site.WebApplication.AllowSaveDeclarativeWorkflowAsTemplate)
			{
				return false;
			}
			return CheckDesignerSettingFromSite((SPSite x) => x.AllowSaveDeclarativeWorkflowAsTemplate);
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPPushNotificationSubscriberCollection PushNotificationSubscribers
	{
		get
		{
			SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			return sPPushNotificationSubscriberProvider.QuerySubscribers();
		}
	}

	internal bool IsPoundPercentLegalInStorePath
	{
		get
		{
			if (Site.SiteSubscription == null)
			{
				return Site.WebApplication.AllowSpecialCharactersInFileFolderNames;
			}
			SPSiteSubscriptionCache sPSiteSubscriptionCache = null;
			if ((sPSiteSubscriptionCache = SiteSubscriptionSettingsCache) != null)
			{
				return sPSiteSubscriptionCache.PoundPercentEnabled;
			}
			return false;
		}
	}

	internal string MasterCssUrl => ConstructCorrectCssFileLink(MasterDefaultCss);

	internal string MasterDefaultCss
	{
		get
		{
			if (!m_masterCssUrlInited)
			{
				SPPropertyBag properties = Properties;
				string text = "corev15app.css";
				string text2 = properties["vti_mastercssfilecache"];
				if (text2 != null)
				{
					text = text2;
				}
				else
				{
					string masterUrl = MasterUrl;
					if (!string.IsNullOrEmpty(masterUrl))
					{
						SPWeb sPWeb = this;
						SPSite sPSite = null;
						if (masterUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
						{
							sPSite = new SPSite(m_Site.MakeFullUrl(masterUrl));
							sPWeb = sPSite.OpenWeb();
						}
						SPFile file = sPWeb.GetFile(masterUrl);
						if (file.Exists)
						{
							string text3 = (string)file.Item["DefaultCssFile"];
							if (!string.IsNullOrEmpty(text3))
							{
								text = text3;
							}
						}
						if (sPWeb != this)
						{
							sPWeb.Close();
						}
						sPSite?.Close();
						MasterDefaultCss = text;
					}
				}
				m_masterCssFile = text;
				m_masterCssUrlInited = true;
			}
			return m_masterCssFile;
		}
		private set
		{
			SPPropertyBag properties = Properties;
			bool allowUnsafeUpdates = AllowUnsafeUpdates;
			AllowUnsafeUpdates = true;
			properties["vti_mastercssfilecache"] = value;
			properties.Update();
			AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	public bool IsAppWeb => AppInstanceId != Guid.Empty;

	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPThemeInfo ThemeInfo
	{
		get
		{
			if (m_ThemeInfo == null)
			{
				m_ThemeInfo = new SPThemeInfo(this);
			}
			return m_ThemeInfo;
		}
	}

	internal bool UseEditRole
	{
		get
		{
			if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up && (WebTemplateId == 64 || WebTemplateId == 68 || (WebTemplateId == 1 && (Configuration == 0 || Configuration == 3))))
			{
				return true;
			}
			return false;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SPBingMapsInformation BingMapsInformation
	{
		get
		{
			SPBingMapsInformation sPBingMapsInformation = new SPBingMapsInformation();
			sPBingMapsInformation.IsBlockedInCurrentRegion = SPFieldGeolocation.IsBingMapBlockedInCurrentRegion();
			sPBingMapsInformation.Key = SPFieldGeolocation.GetBingMapsKey(this);
			return sPBingMapsInformation;
		}
	}

	[ClientCallable(Name = "ActivityLogger", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPActivityLogger ActivityLogger
	{
		get
		{
			if (m_activityLogger == null)
			{
				m_activityLogger = new SPActivityLogger();
			}
			return m_activityLogger;
		}
	}

	public Guid ParentWebId
	{
		get
		{
			if (m_guidParentWebId == Guid.Empty)
			{
				EnsureWebAncestry();
				if (m_rgAncestors != null)
				{
					int length = m_rgAncestors.GetLength(1);
					if (length > 0)
					{
						object obj = m_rgAncestors[0, length - 1];
						if (obj != null)
						{
							m_guidParentWebId = new Guid(obj.ToString());
						}
					}
				}
			}
			return m_guidParentWebId;
		}
	}

	internal override SPSecurableObjectImpl SecurableObjectImpl
	{
		get
		{
			if (m_SecurableObjectImpl == null)
			{
				InitWeb();
				m_SecurableObjectImpl = new SPSecurableObjectImpl(this, this, m_guidScopeId, null, m_HasUniquePerm, SPObjectType.Web, null);
			}
			return m_SecurableObjectImpl;
		}
	}

	public SPUserCollection Users => RoleAssignments.Users;

	public SPUserCollection AllUsers
	{
		get
		{
			if (m_AllUsers == null)
			{
				m_AllUsers = new SPUserCollection(this, null, this, null, SPUserCollectionType.UCT_WebUsers);
			}
			return m_AllUsers;
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPUserCollection SiteUsers
	{
		get
		{
			if (m_SiteUsers == null)
			{
				m_SiteUsers = new SPUserCollection(this, null, null, null, SPUserCollectionType.UCT_SiteUsers);
			}
			return m_SiteUsers;
		}
	}

	public SPUserCollection SiteAdministrators
	{
		get
		{
			if (!UserIsSiteAuditor)
			{
				ULS.SendTraceTag(20739793u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The user is not a site auditor so they cannot look at the site admin user collection. Setting access denied.");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
			if (m_SiteAdmins == null)
			{
				m_SiteAdmins = new SPUserCollection(this, null, null, null, SPUserCollectionType.UCT_SiteAdmins);
			}
			return m_SiteAdmins;
		}
	}

	internal Guid UserInfoListId
	{
		get
		{
			InitWeb();
			return m_guidUserInfoListId;
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPList SiteUserInfoList
	{
		get
		{
			if (m_userInfoLists == null)
			{
				m_userInfoLists = new SPListCollection(this);
			}
			return m_userInfoLists.GetList(UserInfoListId, fetchMetadata: true);
		}
	}

	public SPGroupCollection Groups => RoleAssignments.Groups;

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPGroupCollection SiteGroups
	{
		get
		{
			if (m_SiteGroups == null)
			{
				m_SiteGroups = new SPGroupCollection(this, null, null, null, ownedGroups: false, SPGroupCollectionType.GRCT_SiteWeb);
			}
			return m_SiteGroups;
		}
	}

	internal string SiteUserAccountDirectoryPath
	{
		get
		{
			if (m_siteUserAccountDirectoryPath == null && (Site.Flags & SPSite.BitField.userAccountRestriction) != 0)
			{
				m_siteUserAccountDirectoryPath = Request.GetUserAccountDirectoryPath(Url, bCheckGlobalAdminPermission: false);
			}
			return m_siteUserAccountDirectoryPath;
		}
	}

	public bool AllowAnonymousAccess => AnonymousState == WebAnonymousState.On;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public WebAnonymousState AnonymousState
	{
		get
		{
			SPBasePermissions anonymousPermMask = AnonymousPermMask64;
			if (SPBasePermissions.EmptyMask == anonymousPermMask)
			{
				return WebAnonymousState.Disabled;
			}
			if (SPBasePermissions.Open == anonymousPermMask)
			{
				return WebAnonymousState.Enabled;
			}
			return WebAnonymousState.On;
		}
		set
		{
			SPBasePermissions anonymousPermMask = SPBasePermissions.EmptyMask;
			if (WebAnonymousState.Enabled == value)
			{
				anonymousPermMask = SPBasePermissions.Open;
			}
			else if (WebAnonymousState.On == value)
			{
				anonymousPermMask = (SPBasePermissions)(0x30041 | (0xFFFFFFDFF7FFFFFFuL & (ulong)RoleDefinitions.GetByType(SPRoleType.Guest).BasePermissions));
			}
			AnonymousPermMask64 = anonymousPermMask;
		}
	}

	public bool HasUniqueRoleDefinitions => RoleDefinitions.WebId == ID;

	public SPWeb FirstUniqueRoleDefinitionWeb => GetFirstUniqueRoleDefinitionWeb(bFetchMetaInfo: false);

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPRoleDefinitionCollection RoleDefinitions
	{
		get
		{
			if (m_RoleDefs == null)
			{
				m_RoleDefs = new SPRoleDefinitionCollection(this);
			}
			return m_RoleDefs;
		}
	}

	public SPWeb FirstUniqueAncestorWeb => (SPWeb)FirstUniqueAncestorSecurableObject;

	public override SPBasePermissions EffectiveBasePermissions
	{
		get
		{
			if (!m_bFetchedEffectivePermMask)
			{
				m_EffectivePermMask = (SPBasePermissions)Request.GetWebListPermMask(Url, null);
				m_bFetchedEffectivePermMask = true;
			}
			return m_EffectivePermMask | SPSecurity.PermissionsAdded.Permissions;
		}
	}

	internal SPBasePermissions PermissionsRemovedBySiteDenyMask => (SPBasePermissions)Request.GetPermsRemovedByDenyPerm(Url);

	internal bool IsLockedForAppUpgrade
	{
		get
		{
			InitWeb();
			return (m_lFlags & 0x2000000) == 33554432;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "EffectiveBasePermissions", ExcludeFromDefaultRetrieve = true)]
	internal SPBasePermissions_Client EffectiveBasePermissions_Client => new SPBasePermissions_Client(EffectiveBasePermissions);

	public SPBasePermissions AnonymousPermMask64
	{
		get
		{
			InitWeb();
			return m_AnonymousMask;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			InitWeb();
			if (!HasUniqueRoleAssignments)
			{
				throw new SPException(SPResource.GetString("InheritedWeb"));
			}
			Request.SetAnonymousAccessMask(Url, null, (ulong)value);
			m_AnonymousMask = value;
		}
	}

	public override SPSecurableObject FirstUniqueAncestorSecurableObject => GetFirstUniqueAncestorWebSecurableObject(bFetchMetaInfo: false);

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPReusableAcl ReusableAcl => GetReusableAcl(requirePermissionCheck: true, useCache: false);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
	public bool AllowAutomaticASPXPageIndexing
	{
		get
		{
			InitWeb();
			return (m_lFlags & 0x400) == 0;
		}
		set
		{
			InitWeb();
			if (value)
			{
				m_lFlags &= -1025;
			}
			else
			{
				m_lFlags |= 1024;
			}
			m_bIsDirty = true;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public WebASPXPageIndexMode ASPXPageIndexMode
	{
		get
		{
			InitWeb();
			if ((m_lFlags & 0x800) != 0)
			{
				return WebASPXPageIndexMode.Always;
			}
			if ((m_lFlags & 0x1000) != 0)
			{
				return WebASPXPageIndexMode.Never;
			}
			return WebASPXPageIndexMode.Automatic;
		}
		set
		{
			InitWeb();
			switch (value)
			{
			case WebASPXPageIndexMode.Always:
				m_lFlags |= 2048;
				m_lFlags &= -4097;
				break;
			case WebASPXPageIndexMode.Never:
				m_lFlags |= 4096;
				m_lFlags &= -2049;
				break;
			default:
				m_lFlags &= -4097;
				m_lFlags &= -2049;
				break;
			}
			m_bIsDirty = true;
		}
	}

	public bool ASPXPageIndexed
	{
		get
		{
			if (ASPXPageIndexMode == WebASPXPageIndexMode.Automatic)
			{
				return AllowAutomaticASPXPageIndexing;
			}
			return ASPXPageIndexMode == WebASPXPageIndexMode.Always;
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPGroup AssociatedOwnerGroup
	{
		get
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				return m_ownerGroup;
			}
			return FirstUniqueAncestorWeb.AssociatedOwnerGroup;
		}
		set
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				m_ownerGroup = value;
				AddToAssociatedGroupList(m_ownerGroup, addAtBegin: false);
				return;
			}
			throw new InvalidOperationException(SPResource.GetString("AssociatedGroupsSetterNoUniquePerms"));
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPGroup AssociatedMemberGroup
	{
		get
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				return m_memberGroup;
			}
			return FirstUniqueAncestorWeb.AssociatedMemberGroup;
		}
		set
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				m_memberGroup = value;
				AddToAssociatedGroupList(m_memberGroup, addAtBegin: true);
				return;
			}
			throw new InvalidOperationException(SPResource.GetString("AssociatedGroupsSetterNoUniquePerms"));
		}
	}

	[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	public SPGroup AssociatedVisitorGroup
	{
		get
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				return m_visitorGroup;
			}
			return FirstUniqueAncestorWeb.AssociatedVisitorGroup;
		}
		set
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				m_visitorGroup = value;
				AddToAssociatedGroupList(m_visitorGroup, addAtBegin: false);
				return;
			}
			throw new InvalidOperationException(SPResource.GetString("AssociatedGroupsSetterNoUniquePerms"));
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	public IList<SPGroup> AssociatedGroups
	{
		get
		{
			if (HasUniqueRoleAssignments)
			{
				EnsureAssociatedGroupInited();
				return m_associatedGroupList;
			}
			return FirstUniqueAncestorWeb.AssociatedGroups;
		}
	}

	[Obsolete("Use the HasUniqueRoleAssignments property or BreakRoleInheritance() and ResetRoleInheritance() methods instead")]
	public bool HasUniquePerm
	{
		get
		{
			return HasUniqueRoleAssignments;
		}
		set
		{
			if (value)
			{
				SecurableObjectImpl.BreakRoleInheritance(copyRoleAssignments: true, clearSubscopes: false, dontCopyLimitedPerms: false);
			}
			else
			{
				SecurableObjectImpl.ResetRoleInheritance();
			}
		}
	}

	[Obsolete("Use the RoleDefinitions property instead")]
	public SPRoleCollection Roles => new SPRoleCollection(this);

	[Obsolete("Use the RoleAssignments property instead")]
	public SPPermissionCollection Permissions => new SPPermissionCollection(this, this);

	internal SPWeb(SPSite site, string url)
	{
		SPWebConstructor(site, url, bExactWebUrl: false, null);
	}

	internal SPWeb(SPSite site, SPResourcePath path)
	{
		SPWebConstructor(site, path.DecodedUrl, path, bExactWebUrl: false, null);
	}

	internal SPWeb(SPSite site, string url, bool bExactWebUrl)
	{
		SPWebConstructor(site, url, bExactWebUrl, null);
	}

	internal SPWeb(SPSite site, SPResourcePath path, bool bExactWebUrl)
	{
		SPWebConstructor(site, SPHttpUtility.UrlPathEncode(path.DecodedUrl, allowHashParameter: false), path, bExactWebUrl, null);
	}

	internal SPWeb(SPSite site, string url, bool bExactWebUrl, bool bInit)
	{
		SPWebConstructor(site, url, bExactWebUrl, null);
		if (bInit)
		{
			InitWeb();
		}
	}

	internal SPWeb(SPSite site, SPResourcePath path, bool bExactWebUrl, bool bInit)
	{
		SPWebConstructor(site, SPHttpUtility.UrlPathEncode(path.DecodedUrl, allowHashParameter: false), path, bExactWebUrl, null);
		if (bInit)
		{
			InitWeb();
		}
	}

	internal SPWeb(SPSite site, string url, bool bExactWebUrl, SPRequest request)
	{
		SPWebConstructor(site, url, bExactWebUrl, request);
	}

	internal SPWeb(SPSite site, SPResourcePath path, bool bExactWebUrl, SPRequest request)
	{
		SPWebConstructor(site, path.DecodedUrl, path, bExactWebUrl, request);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void SPWebConstructor(SPSite site, string url, bool bExactWebUrl, SPRequest request)
	{
		string text = url;
		if (text != null)
		{
			string urlToDecode = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(url, includeQueryString: false);
			text = SPHttpUtility.UrlPathDecode(urlToDecode, allowHashParameter: true);
		}
		SPResourcePath path = SPResourcePath.FromDecodedUrl(text);
		SPWebConstructor(site, url, path, bExactWebUrl, request);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	private void SPWebConstructor(SPSite site, string url, SPResourcePath path, bool bExactWebUrl, SPRequest request)
	{
		m_Site = site;
		m_strDefaultUrl = url;
		m_strDefaultPath = path;
		m_Request = request;
		m_bExactWebUrl = bExactWebUrl;
		site.AddToOpenedWebs(this);
		m_RequestOwnedByThisWeb = request == null;
		if (m_Request != null)
		{
			m_RequestId = request.m_AllocationId;
		}
	}

	public void Close()
	{
		if (m_closed)
		{
			return;
		}
		if (m_bFirstUniqueAncestorWebInited && m_FirstUniqueAncestorWeb != null && !object.ReferenceEquals(m_FirstUniqueAncestorWeb, this))
		{
			m_FirstUniqueAncestorWeb.Dispose();
			m_bFirstUniqueAncestorWebInited = false;
			m_FirstUniqueAncestorWeb = null;
		}
		if (m_Site != null && this == m_Site.m_rootWeb)
		{
			m_Site.ResetRootWebOnDispose();
		}
		if (m_ctsAll != null)
		{
			foreach (SPContentType item in m_ctsAll)
			{
				item.CloseWebAsNecessary();
			}
		}
		Invalidate(SPContentTypeClass.Field);
		Invalidate(SPContentTypeClass.Type);
		if (m_Site != null)
		{
			m_Site.RemoveFromOpenedWebs(this);
		}
		if (m_AppTiles != null)
		{
			((IDisposable)m_AppTiles).Dispose();
			m_AppTiles = null;
		}
		Invalidate();
		m_closed = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Close();
	}

	internal void ClearFeatures()
	{
		ClearFeatureSessionCache(SPFeatureScope.Web);
		m_Features = null;
	}

	internal void ClearFeatureSessionCache(SPFeatureScope scope)
	{
		Request.ClearFeatureSessionCache(Url, (int)scope);
	}

	internal SPFeatureQueryResultCollection QueryFeatures(bool needsUpgrade)
	{
		SPFeatureScope featureScope = SPFeatureScope.Web;
		GetFeaturesState state = new GetFeaturesState(featureScope, SPSolutionLevel.Active, needsUpgrade);
		IEnumerator<SPFeature> enumerator = new SPWebFeatureEnumerator(state, this);
		return new SPFeatureQueryResultCollection(enumerator);
	}

	internal void FlushFeatureDefinitions()
	{
		m_WebFeatureDefinitionProvider = null;
	}

	internal void EnsureWorkflowInformation()
	{
		EnsureWorkflowInformation(retrieveAssociations: true, retrieveWorkflows: true);
	}

	internal void EnsureWorkflowInformation(bool retrieveAssociations, bool retrieveWorkflows)
	{
		SPListItem.GWFDI gWFDI = SPListItem.GWFDI.None;
		if (retrieveAssociations && (m_workflowAssociations == null || m_workflowAssociations.IsDirty))
		{
			gWFDI |= SPListItem.GWFDI.WebAssoc;
		}
		if (retrieveWorkflows && (m_workflows == null || m_workflows.IsDirty))
		{
			gWFDI |= SPListItem.GWFDI.Workflows;
		}
		if (gWFDI == SPListItem.GWFDI.None)
		{
			return;
		}
		uint pdwColCountSiteAssoc = 0u;
		uint pdwRowCountSiteAssoc = 0u;
		object pvarDataSetSiteAssoc = null;
		uint pdwColCountWorkflows = 0u;
		uint pdwRowCountWorkflows = 0u;
		object pvarDataSetWorkflows = null;
		Request.GetWorkflowDataForSiteAsSafeArrays(Url, (int)gWFDI, 4095, 0, out pdwColCountSiteAssoc, out pdwRowCountSiteAssoc, out pvarDataSetSiteAssoc, out pdwColCountWorkflows, out pdwRowCountWorkflows, out pvarDataSetWorkflows);
		if ((gWFDI & SPListItem.GWFDI.WebAssoc) != SPListItem.GWFDI.None)
		{
			if (m_workflowAssociations == null)
			{
				m_workflowAssociations = new SPWebWorkflowAssociationCollection(this);
			}
			m_workflowAssociations.InitFromArrData(pdwColCountSiteAssoc, pdwRowCountSiteAssoc, pvarDataSetSiteAssoc);
		}
		if ((gWFDI & SPListItem.GWFDI.Workflows) != SPListItem.GWFDI.None)
		{
			if (m_workflows == null)
			{
				m_workflows = new SPWorkflowCollection(this);
			}
			m_workflows.InitFromArrData(pdwColCountWorkflows, pdwRowCountWorkflows, pvarDataSetWorkflows);
		}
	}

	internal void InvalidateWorkflowTemplates()
	{
		m_workflowTemplates = null;
	}

	internal void InvalidateListTemplates()
	{
		m_ListTemplates = null;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SPList GetNewsList(bool allowCreate)
	{
		if (m_newsList == null)
		{
			m_newsList = SPNewsUtility.EnsureList(this, allowCreate);
		}
		return m_newsList;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPLocalizationCollection GetFieldLocalizations(CultureInfo cultureInfo)
	{
		if (cultureInfo == null)
		{
			throw new ArgumentNullException("cultureInfo");
		}
		if (cultureInfo.LCID == Language && m_locsFlds != null)
		{
			return m_locsFlds;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				SPFile file = Site.RootWeb.GetFile(SPResourcePath.FromDecodedUrl("_fields/resources/_fields." + cultureInfo.Name + ".resx"));
				SPLocalizationCollection sPLocalizationCollection = new SPLocalizationCollection(file);
				if (file.Exists)
				{
					sPLocalizationCollection.Load(file);
				}
				if (cultureInfo == Locale)
				{
					m_locsFlds = sPLocalizationCollection;
				}
				return sPLocalizationCollection;
			}
			catch (UnauthorizedAccessException)
			{
				return null;
			}
		}
	}

	private void SetAlternateUICultures(string strAlternateMUICultures, bool fClearLcidMap)
	{
		InitWeb();
		m_strAlternateMUICultures = strAlternateMUICultures;
		m_bIsDirty = true;
		if (fClearLcidMap)
		{
			m_lcidCIMap = null;
		}
	}

	[ClientCallable(Name = "AddSupportedUILanguage")]
	internal void AddSupportedUILanguage_Client(int lcid)
	{
		CultureInfo cultureInfo = new CultureInfo(lcid);
		AddSupportedUICulture(cultureInfo);
	}

	[ClientCallable(Name = "RemoveSupportedUILanguage")]
	internal void RemoveSupportedUILanguage_Client(int lcid)
	{
		CultureInfo cultureInfo = new CultureInfo(lcid);
		RemoveSupportedUICulture(cultureInfo);
	}

	public void AddSupportedUICulture(CultureInfo cultureInfo)
	{
		InitLcidCIMap();
		if (!m_lcidCIMap.ContainsKey(cultureInfo.LCID))
		{
			m_lcidCIMap.Add(cultureInfo.LCID, cultureInfo);
			SetAlternateUICultures(IntArrayToMUICulturesString(m_lcidCIMap.Keys), fClearLcidMap: false);
		}
	}

	public void RemoveSupportedUICulture(CultureInfo cultureInfo)
	{
		if (cultureInfo.LCID != (int)Language)
		{
			InitLcidCIMap();
			if (m_lcidCIMap.ContainsKey(cultureInfo.LCID))
			{
				m_lcidCIMap.Remove(cultureInfo.LCID);
				SetAlternateUICultures(IntArrayToMUICulturesString(m_lcidCIMap.Keys), fClearLcidMap: false);
			}
		}
	}

	private void InitLcidCIMap()
	{
		if (m_lcidCIMap != null)
		{
			return;
		}
		m_lcidCIMap = new Dictionary<int, CultureInfo>();
		m_lcidCIMap.Add((int)Language, LanguageCulture);
		if (string.IsNullOrEmpty(AlternateUICultures))
		{
			return;
		}
		string[] array = AlternateUICultures.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
			if (!m_lcidCIMap.ContainsKey(num))
			{
				m_lcidCIMap.Add(num, new CultureInfo(num, useUserOverride: false));
			}
		}
	}

	private string IntArrayToMUICulturesString(IEnumerable<int> array)
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder(500);
		foreach (int item in array)
		{
			if (item != (int)Language)
			{
				if (!flag)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(item.ToString(CultureInfo.InvariantCulture));
				flag = false;
			}
		}
		return stringBuilder.ToString();
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(UnauthorizedAccessException), Condition = "Access is denied. User does not have permission to send notifications.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	internal string ProcessExternalNotification(Stream stream)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(1454492u, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Verbose, "ExternalSubscription feature is not activated in web ");
			throw new InvalidOperationException(SPResource.GetString("ProcessExternalNotificationContext"));
		}
		ULS.SendTraceTag(2111638u, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Medium, "Inside SPWeb.ProcessExternalNotification");
		ExternalNotification externalNotification = new ExternalNotification(this, SPAlternateUrl.ContextUri, stream);
		return externalNotification.Process();
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	internal Stream ExecuteRemoteLOB(Stream inputStream)
	{
		return HybridService.ExecuteRemoteLOB(inputStream);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void ExportUserResources(CultureInfo language, bool allResources, Stream outputFile)
	{
		if (language == null)
		{
			throw new ArgumentNullException("language");
		}
		if (outputFile == null)
		{
			throw new ArgumentNullException("outputFile");
		}
		ValidateForExportImport(language, isExport: true);
		using SPChunkedStream sPChunkedStream = ExportUserResources(language.LCID, !allResources);
		byte[] buffer = new byte[sPChunkedStream.ChunkSize];
		int num = 0;
		do
		{
			num = sPChunkedStream.Read(buffer, 0, sPChunkedStream.ChunkSize);
			outputFile.Write(buffer, 0, num);
		}
		while (num > 0);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public void ImportUserResources(CultureInfo language, Stream inputFile)
	{
		if (language == null)
		{
			throw new ArgumentNullException("language");
		}
		if (inputFile == null)
		{
			throw new ArgumentNullException("inputFile");
		}
		ValidateForExportImport(language, isExport: false);
		ImportUserResources(language.LCID, inputFile);
	}

	private void ValidateForExportImport(CultureInfo language, bool isExport)
	{
		if (!IsMultilingual)
		{
			throw new InvalidOperationException(SPResource.GetString("TranslationsNonMultilingual"));
		}
		SPRegionalSettings regionalSettings = RegionalSettings;
		if (CurrentUser != null && CurrentUser.RegionalSettings != null)
		{
			regionalSettings = CurrentUser.RegionalSettings;
		}
		SPLanguageCollection installedLanguages = regionalSettings.InstalledLanguages;
		if (installedLanguages.Count <= 1)
		{
			throw new InvalidOperationException(SPResource.GetString("TranslationsNonMultilingual"));
		}
		bool flag = false;
		foreach (SPLanguage item in installedLanguages)
		{
			if (item.LCID == language.LCID)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException(SPResource.GetString("TranslationsNonInstalledLanguage"));
		}
		bool flag2 = false;
		foreach (int alternateUILcid in AlternateUILcids)
		{
			if (language.LCID == alternateUILcid)
			{
				flag2 = true;
				break;
			}
		}
		if (!((!isExport) ? flag2 : (flag2 || language.LCID == Language)))
		{
			throw new InvalidOperationException(SPResource.GetString("TranslationsInvalidLanguage"));
		}
	}

	internal SPChunkedStream ExportUserResources(int selectedLcid, bool onlyUntranslated)
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ExportWebUserResources, this))
		{
			SqlSession sqlSession = Site.SqlSession;
			XmlTextWriter xmlTextWriter = null;
			SPChunkedStream sPChunkedStream = new SPChunkedStream();
			xmlTextWriter = new XmlTextWriter(sPChunkedStream, Encoding.UTF8);
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteStartElement("root");
			xmlTextWriter.WriteRaw("<!--\r\n    Microsoft ResX Schema\r\n\r\n    Version 2.0\r\n\r\n    The primary goals of this format is to allow a simple XML format\r\n    that is mostly human readable. The generation and parsing of the\r\n    various data types are done through the TypeConverter classes\r\n    associated with the data types.\r\n\r\n    Example:\r\n\r\n    ... ado.net/XML headers & schema ...\r\n    <resheader name=\"resmimetype\">text/microsoft-resx</resheader>\r\n    <resheader name=\"version\">2.0</resheader>\r\n    <resheader name=\"reader\">System.Resources.ResXResourceReader, System.Windows.Forms, ...</resheader>\r\n    <resheader name=\"writer\">System.Resources.ResXResourceWriter, System.Windows.Forms, ...</resheader>\r\n    <data name=\"Name1\"><value>this is my long string</value><comment>this is a comment</comment></data>\r\n    <data name=\"Color1\" type=\"System.Drawing.Color, System.Drawing\">Blue</data>\r\n    <data name=\"Bitmap1\" mimetype=\"application/x-microsoft.net.object.binary.base64\">\r\n        <value>[base64 mime encoded serialized .NET Framework object]</value>\r\n    </data>\r\n    <data name=\"Icon1\" type=\"System.Drawing.Icon, System.Drawing\" mimetype=\"application/x-microsoft.net.object.bytearray.base64\">\r\n        <value>[base64 mime encoded string representing a byte array form of the .NET Framework object]</value>\r\n        <comment>This is a comment</comment>\r\n    </data>\r\n\r\n    There are any number of \"resheader\" rows that contain simple\r\n    name/value pairs.\r\n\r\n    Each data row contains a name, and value. The row also contains a\r\n    type or mimetype. Type corresponds to a .NET class that support\r\n    text/value conversion through the TypeConverter architecture.\r\n    Classes that don't support this are serialized and stored with the\r\n    mimetype set.\r\n\r\n    The mimetype is used for serialized objects, and tells the\r\n    ResXResourceReader how to depersist the object. This is currently not\r\n    extensible. For a given mimetype the value must be set accordingly:\r\n\r\n    Note - application/x-microsoft.net.object.binary.base64 is the format\r\n    that the ResXResourceWriter will generate, however the reader can\r\n    read any of the formats listed below.\r\n\r\n    mimetype: application/x-microsoft.net.object.binary.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Binary.BinaryFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.soap.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Soap.SoapFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.bytearray.base64\r\n    value   : The object must be serialized into a byte array\r\n            : using a System.ComponentModel.TypeConverter\r\n            : and then encoded with base64 encoding.\r\n    -->\r\n  <xsd:schema id=\"root\" xmlns=\"\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:msdata=\"urn:schemas-microsoft-com:xml-msdata\">\r\n    <xsd:import namespace=\"http://www.w3.org/XML/1998/namespace\" />\r\n    <xsd:element name=\"root\" msdata:IsDataSet=\"true\">\r\n      <xsd:complexType>\r\n        <xsd:choice maxOccurs=\"unbounded\">\r\n          <xsd:element name=\"metadata\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" use=\"required\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"assembly\">\r\n            <xsd:complexType>\r\n              <xsd:attribute name=\"alias\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"data\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n                <xsd:element name=\"comment\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"2\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" msdata:Ordinal=\"1\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" msdata:Ordinal=\"3\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" msdata:Ordinal=\"4\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"resheader\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n        </xsd:choice>\r\n      </xsd:complexType>\r\n    </xsd:element>\r\n  </xsd:schema>\r\n  <resheader name=\"resmimetype\">\r\n    <value>text/microsoft-resx</value>\r\n  </resheader>\r\n  <resheader name=\"version\">\r\n    <value>2.0</value>\r\n  </resheader>\r\n  <resheader name=\"reader\">\r\n    <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>\r\n  <resheader name=\"writer\">\r\n    <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>");
			WriteDataElement(xmlTextWriter, "ExportedLanguage", selectedLcid.ToString(CultureInfo.InvariantCulture), null);
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetResourcesAtScope(Site.ID, ID, selectedLcid, onlyUntranslated ? true : false))
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					Guid guid = sqlDataReader.GetGuid(0);
					string text = sqlDataReader.GetString(1);
					bool boolean = sqlDataReader.GetBoolean(2);
					string text2 = sqlDataReader.GetString(3);
					string name = guid.ToString("N") + text;
					string value = text2;
					string comment = (boolean ? "Multiple lines of text" : "Single line of text");
					WriteDataElement(xmlTextWriter, name, value, comment);
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Flush();
			sPChunkedStream.Position = 0L;
			return sPChunkedStream;
		}
	}

	internal void ImportUserResources(int lcid, Stream inputFile)
	{
		if (inputFile == null)
		{
			throw new ArgumentNullException("inputFile");
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpdateWebUserResources, this))
		{
			XmlTextReader xmlTextReader = null;
			try
			{
				xmlTextReader = new XmlTextReader(inputFile);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				TransactionalSqlSession transactionalSqlSession = null;
				try
				{
					transactionalSqlSession = Site.CreateTransactionalSession();
					transactionalSqlSession.MinimumCommandTimeout = 30;
					int num = 0;
					int num2 = 50;
					string text = null;
					string text2 = null;
					string text3 = null;
					bool flag = false;
					using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
					{
						while (xmlTextReader.Read())
						{
							if (xmlTextReader.LocalName.Equals("data", StringComparison.OrdinalIgnoreCase))
							{
								text = null;
								if (xmlTextReader.MoveToAttribute("name"))
								{
									text = xmlTextReader.Value;
								}
								xmlTextReader.MoveToElement();
							}
							else if (xmlTextReader.LocalName.Equals("value", StringComparison.OrdinalIgnoreCase))
							{
								text2 = xmlTextReader.ReadString();
								if (IsDataLanguage(text))
								{
									ValidateImportLanguage(text2, lcid);
									flag = true;
								}
							}
							else if (xmlTextReader.LocalName.Equals("comment", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text) && !IsDataLanguage(text))
							{
								if (!flag)
								{
									throw new InvalidOperationException(SPResource.GetString("TranslationsMissingLanguage"));
								}
								text3 = xmlTextReader.ReadString();
								ProcessImportResourceData(text, text3, out var listId, out var resourceName, out var bitType);
								sPSqlCommand.AppendExecCommand("proc_SetSecondaryResourceAtScope", Site.ID, ID, listId, resourceName, bitType ? 1 : 0, lcid, bitType ? "NULL" : text2, bitType ? text2 : "NULL");
								num++;
								if (num > num2)
								{
									transactionalSqlSession.ExecuteNonQuery(sPSqlCommand);
									sPSqlCommand.SetQuery(string.Empty);
									num = 0;
								}
								text = null;
								text2 = null;
								text3 = null;
							}
						}
						if (num > 0)
						{
							transactionalSqlSession.ExecuteNonQuery(sPSqlCommand);
						}
					}
					transactionalSqlSession.Commit();
					transactionalSqlSession.Dispose();
					transactionalSqlSession = null;
				}
				finally
				{
					if (transactionalSqlSession != null)
					{
						transactionalSqlSession.Rollback();
						transactionalSqlSession.Dispose();
						transactionalSqlSession = null;
					}
				}
			}
			finally
			{
				xmlTextReader?.Close();
			}
		}
	}

	private static void WriteDataElement(XmlTextWriter writer, string name, string value, string comment)
	{
		writer.WriteStartElement("data");
		writer.WriteAttributeString("name", name);
		writer.WriteElementString("value", value);
		writer.WriteElementString("comment", comment);
		writer.WriteEndElement();
	}

	private static bool IsDataLanguage(string dataName)
	{
		return string.Compare(dataName, "ExportedLanguage", StringComparison.OrdinalIgnoreCase) == 0;
	}

	private static void ValidateImportLanguage(string languageString, int selectedLcid)
	{
		int num = int.Parse(languageString, CultureInfo.InvariantCulture);
		if (num != selectedLcid)
		{
			throw new InvalidOperationException(SPResource.GetString("TranslationsMismatchLanguage"));
		}
	}

	private static void ProcessImportResourceData(string name, string comment, out Guid listId, out string resourceName, out bool bitType)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentOutOfRangeException("name");
		}
		if (string.IsNullOrEmpty(comment))
		{
			throw new ArgumentOutOfRangeException("comment");
		}
		bool flag = false;
		listId = Guid.Empty;
		resourceName = null;
		bitType = false;
		string text = comment.Trim();
		if (text.Equals("Multiple lines of text", StringComparison.OrdinalIgnoreCase))
		{
			bitType = true;
		}
		else if (text.Equals("Single line of text", StringComparison.OrdinalIgnoreCase))
		{
			bitType = false;
		}
		else
		{
			flag = true;
		}
		if (name.Length <= 32)
		{
			flag = true;
		}
		if (!flag)
		{
			try
			{
				listId = new Guid(name.Substring(0, 32));
			}
			catch (FormatException)
			{
				flag = true;
			}
			catch (ArgumentException)
			{
				flag = true;
			}
			catch (OverflowException)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			resourceName = name.Substring(32);
			if (string.IsNullOrEmpty(resourceName))
			{
				flag = true;
			}
		}
		if (flag)
		{
			throw new InvalidOperationException(SPResource.GetString("TranslationsInvalidFormat"));
		}
	}

	private void EnsureSPRequest()
	{
		if (m_Request == null)
		{
			if (m_closed)
			{
				ULS.SendTraceTag(959473782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", ("Detected use of SPRequest for previously closed SPWeb object.  Please close SPWeb objects when you are done with all objects obtained from them, but not before.  SPRequest ID: " + m_RequestId == null) ? "(null)" : (m_RequestId.ToString() + " Stack trace: " + Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(2)));
			}
			using (ComponentTracer.Create(ComponentId.InitializeSPRequest, "EnsureSPRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spweb.cs", 3620))
			{
				InitializeSPRequest();
			}
		}
	}

	internal void Invalidate()
	{
		ReleasePinnedResource();
		InvalidateRequest();
		m_bInited = false;
		m_bPublicPropertiesInited = false;
		m_path = null;
		m_appWebPath = null;
		m_nonAppHostHeaderPath = null;
	}

	private void InvalidateRequest()
	{
		if (m_Request != null)
		{
			if (m_RequestOwnedByThisWeb)
			{
				m_Request.Dispose();
			}
			m_Request = null;
		}
	}

	public SPUser AddApplicationPrincipal(string logonName, bool allowBrowseUserInfo, bool requireRequestToken)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected I4, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentUser == null || !CurrentUser.IsSiteAdmin)
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		SPPrincipalInfo sPPrincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipal(this, logonName, SPPrincipalType.User, SPPrincipalSource.Windows | SPPrincipalSource.MembershipProvider | SPPrincipalSource.RoleProvider, null, inputIsEmailOnly: false);
		if (sPPrincipalInfo == null)
		{
			throw new ArgumentOutOfRangeException("logonName");
		}
		SPUser byLoginNoThrow = SiteUsers.GetByLoginNoThrow(sPPrincipalInfo.LoginName);
		if (byLoginNoThrow != null)
		{
			if (byLoginNoThrow.IsApplicationPrincipal)
			{
				return byLoginNoThrow;
			}
			throw new SPException(SPResource.GetString("ApplicationPrincipalUserExistsWithSameLogOnName"));
		}
		USERINFOFLAGS val = (USERINFOFLAGS)1;
		if (!allowBrowseUserInfo)
		{
			val = (USERINFOFLAGS)(val | 4);
		}
		if (requireRequestToken)
		{
			val = (USERINFOFLAGS)(val | 2);
		}
		byte[] ppsaSystemId = null;
		Request.EnsureUserExists(Url, sPPrincipalInfo.LoginName, sPPrincipalInfo.Email, sPPrincipalInfo.DisplayName, string.Empty, sPPrincipalInfo.Mobile, (int)val, bIsRole: false, bSendEmail: false, bForceAdd: false, ref ppsaSystemId, bImportDeleted: false, out var _);
		SiteUsers.ClearAllVars();
		return SiteUsers[sPPrincipalInfo.LoginName];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPUserToken GetUserToken(string userName)
	{
		CheckPermissions(SPBasePermissions.EnumeratePermissions);
		return new SPUserToken(Request.GetUserToken(Url, userName, bRefresh: false));
	}

	[ClientCallableMethod(Name = "EnsureUser", CacheReturnValue = false)]
	public SPUser EnsureUser(string logonName)
	{
		try
		{
			SPUser byLoginNoThrow = SiteUsers.GetByLoginNoThrow(logonName);
			if (byLoginNoThrow != null)
			{
				return byLoginNoThrow;
			}
		}
		catch
		{
		}
		if (!DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		SPPrincipalInfo sPPrincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipalInternal(this, null, null, logonName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, inputIsEmailOnly: false, alwaysAddWindowsResolver: true);
		if (sPPrincipalInfo == null)
		{
			ULS.SendTraceTag(34203200u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not resolve value and therefore could not ensure user exists so throwing. Value: '<name>{0}</name>'.", logonName);
			throw new SPException(SPResource.GetString("UserCouldNotBeFound", logonName));
		}
		if (sPPrincipalInfo.PrincipalId < 0)
		{
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(sPPrincipalInfo.LoginName);
			SiteUsers.Add(sPPrincipalInfo.LoginName, sPPrincipalInfo.Email, sPPrincipalInfo.DisplayName, string.Empty);
			SPDomainGroupCacheThrottle.ChargeQuota(sPPrincipalInfo.LoginName);
		}
		return SiteUsers[sPPrincipalInfo.LoginName];
	}

	private void InitializeSPRequest()
	{
		m_Request = SPGlobal.CreateSPRequestAndSetIdentity(Site, string.Format(CultureInfo.InvariantCulture, "SPWeb: {0}", new object[1] { m_strDefaultUrl }), !Site.AdministratorOperationMode, m_strDefaultUrl, Site.AdministratorOperationMode, Site.ImpersonatedUserToken, Site.AppPrincipalToken, Site.UserFullLoginName, Site.IgnoreTokenTimeout, Site.AsAnonymous);
		Site.PreinitializeServer(m_Request);
		if (m_bExactWebUrl)
		{
			m_Request.SetExactWebUrlFlag(m_bExactWebUrl);
		}
		m_RequestId = m_Request.m_AllocationId;
	}

	[ClientCallableMethod(Name = "HubSiteData", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
	internal string HubSiteData(bool forceRefresh)
	{
		if (SPHubSiteData.IsAPIEnabled(this))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.HubSiteData", TaggingUtilities.ReserveTag(23475339u), TaggingUtilities.ReserveTag(23475340u), TaggingUtilities.ReserveTag(23475341u)))
			{
				InitWeb();
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs))
				{
					string result = SPHubSiteData.ToJson(this, forceRefresh);
					sPReliabilityMonitor.Success();
					return result;
				}
			}
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(Name = "SyncHubSiteTheme", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void SyncHubSiteTheme()
	{
		if (SPHubSiteData.IsAPIEnabled(this))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.SyncHubSiteTheme", TaggingUtilities.ReserveTag(25002769u), TaggingUtilities.ReserveTag(25002770u), TaggingUtilities.ReserveTag(25002771u)))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs))
				{
					bool alreadyElevated = false;
					Guid hubSiteId = Site.HubSiteId;
					if (hubSiteId == Guid.Empty)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25002772u), "This site is not connected to a HubSite.");
					}
					else
					{
						SPHubSiteCollection sPHubSiteCollection = new SPHubSiteCollection();
						SPHubSite sPHubSite = sPHubSiteCollection[hubSiteId];
						if (sPHubSite != null)
						{
							using (SPSite sPSite = new SPSite(sPHubSite.SiteId))
							{
								SPWeb rootWeb = sPSite.RootWeb;
								if (rootWeb == null)
								{
									sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25002774u), "Invalid hubSiteWeb");
								}
								else
								{
									SPHubSiteData.SyncHubSiteTheme(rootWeb, this, alreadyElevated);
									sPReliabilityMonitor.Success();
								}
								return;
							}
						}
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25002773u), "Hub Site not found.");
					}
					return;
				}
			}
		}
		throw new SPExperimentalFeatureException();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetContextWebThemeData", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	internal static string GetContextWebThemeData()
	{
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException();
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return null;
		}
		return SPContext.Current.Web.ThemeData;
	}

	[Obsolete("This method applies to SharePoint 2007 theming and is no longer functional", false)]
	[SubsetCallableIncludeObsoleteMember]
	public void ApplyTheme(string strNewTheme)
	{
	}

	[ClientCallableMethod]
	public void ApplyTheme([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)] string colorPaletteUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)] string fontSchemeUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)] string backgroundImageUrl, bool shareGenerated)
	{
		if (string.IsNullOrEmpty(colorPaletteUrl))
		{
			throw new ArgumentNullException("colorPaletteUrl");
		}
		SPFile fileFromThisOrRootWeb = GetFileFromThisOrRootWeb(SPResourcePath.FromLegacyUrl(colorPaletteUrl));
		if (fileFromThisOrRootWeb == null || !fileFromThisOrRootWeb.Exists)
		{
			throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "ThemeFileNotFound", "colorPaletteUrl"), colorPaletteUrl);
		}
		SPFile sPFile = null;
		if (!string.IsNullOrEmpty(fontSchemeUrl))
		{
			sPFile = GetFileFromThisOrRootWeb(SPResourcePath.FromLegacyUrl(fontSchemeUrl));
			if (sPFile == null || !sPFile.Exists)
			{
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "ThemeFileNotFound", "fontSchemeUrl"), fontSchemeUrl);
			}
		}
		Uri result = null;
		if (!string.IsNullOrEmpty(backgroundImageUrl))
		{
			if (backgroundImageUrl.IndexOf('?') != -1)
			{
				backgroundImageUrl = backgroundImageUrl.Split('?')[0];
				ULS.SendTraceTag(537665997u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Path Traversal detected when saving the theme backgound image url.");
			}
			if (!Uri.TryCreate(backgroundImageUrl, UriKind.RelativeOrAbsolute, out result))
			{
				throw new UriFormatException("backgroundImageUrl");
			}
		}
		SPTheme sPTheme = SPTheme.Open(null, fileFromThisOrRootWeb, sPFile, result);
		sPTheme.ApplyTo(this, shareGenerated);
	}

	private bool ThemedFilesAvailableForCurrentLocale(SPResourcePath themedStylesFolderUrl)
	{
		bool result = true;
		if (!SPResourcePath.IsNullOrEmpty(themedStylesFolderUrl) && ThemingUtils.DetectMissingThemedCss(this))
		{
			SPResourcePath path = SPResourcePath.FromDecodedUrl(SPResourcePath.ToDecodedUrl(themedStylesFolderUrl) + "/" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + ".themedlcid");
			SPBasePermissions permsAdded = SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
			{
				result = GetFileFromThisOrRootWeb(path)?.Exists ?? false;
			}
		}
		return result;
	}

	internal string BuildCustomizedCssFileListForExport()
	{
		string customizedCssFiles = CustomizedCssFiles;
		if (string.IsNullOrEmpty(customizedCssFiles))
		{
			return null;
		}
		string[] separator = new string[1] { ";#" };
		string[] array = null;
		array = customizedCssFiles.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(";#");
		string[] array2 = array;
		foreach (string text in array2)
		{
			stringBuilder.Append(text);
			if (!text.EndsWith(".css", StringComparison.Ordinal))
			{
				stringBuilder.Append(".css");
			}
			stringBuilder.Append(";#");
		}
		return stringBuilder.ToString();
	}

	internal string GetRequestAccessEmail()
	{
		InitWebPublic();
		if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings))
		{
			if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && WebTemplateId == 21 && string.IsNullOrEmpty(m_strRequestAccessEmail) && SharingState.On == Site.SiteSubscription.SharingSettings.GetODBAccessRequests(this))
			{
				ULS.SendTraceTag(20316558u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPWeb:GetRequestAccessEmail(): ODBAccessRequests from TenantStore is On and no owner email is set.");
				return SPResource.GetString("SomeoneExampleCom");
			}
		}
		else if (string.Equals(m_strRequestAccessEmail, SPResource.GetString("SomeoneExampleCom"), StringComparison.OrdinalIgnoreCase))
		{
			m_strRequestAccessEmail = string.Empty;
			m_defaultEmail = true;
		}
		return m_strRequestAccessEmail;
	}

	internal void SetRequestAccessEmailOnImport(string value)
	{
		SPGlobal.FilterNullSize(value, 255, "RequestAccessEmail");
		Request.SetRequestAccessInfo(Url, null, 0u, bGrantRequestAccess: true, value.Trim());
	}

	private void EnsureSiteClientTag()
	{
		if (!((int?)m_siteClientTag).HasValue)
		{
			m_siteClientTag = Request.GetSiteClientTag(m_strDefaultUrl);
		}
	}

	[ClientCallableMethod(Name = "IncrementSiteClientTag")]
	internal void IncrementSiteClientTag()
	{
		if (UserIsSiteAdmin)
		{
			try
			{
				EnsureSiteClientTag();
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_IncrementSiteClientTag(Site.ID))
				{
					Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
				}
				if (((int?)m_siteClientTag).HasValue)
				{
					m_siteClientTag++;
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(7694339u, ULSCat.msoulscat_WSS_General, ex, "IncrementSiteClientTag failed for site: {0} via web: {1}", Site.ID, ID);
				throw;
			}
		}
		SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
	}

	internal void SetAuthor(SPUser author)
	{
		InitWeb();
		if (author != null)
		{
			SPUser sPUser = SiteUsers[author.LoginName];
			if (sPUser != null && sPUser.Sid == author.Sid)
			{
				m_AuthorID = (uint)sPUser.ID;
				m_bIsDirty = true;
			}
		}
	}

	public void AddProperty(object key, object value)
	{
		AllProperties.Add(key, value);
	}

	public void DeleteProperty(object key)
	{
		AllProperties.Remove(key);
	}

	public void SetProperty(object key, object value)
	{
		AllProperties[key] = value;
	}

	public object GetProperty(object key)
	{
		return AllProperties[key];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool TrySetAppDatabaseStorageState(SPAppDatabaseStorageState expectedState, SPAppDatabaseStorageState newState)
	{
		ULS.SendTraceTag(4257614u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseStorageState: Setting StorageState(expected:'{0}', new:'{1}') for app (id:'{2}', db:'{3}').", expectedState, newState, AppInstanceId, AppDatabaseName);
		EnsureValidDatabaseApp();
		bool flag = Request.CheckSetAppDatabaseStorageState(Url, (int)expectedState, (int)newState);
		ULS.SendTraceTag(4257615u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseStorageState: isSuccess = '{0}'.", flag);
		if (flag)
		{
			m_appDatabaseStorageState = newState;
		}
		return flag;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool TrySetAppDatabaseAsAccessed()
	{
		string text = DateTime.UtcNow.ToString("d", DateTimeFormatInfo.InvariantInfo);
		ULS.SendTraceTag(4257616u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseAsAccessed: Setting LastAccessedDate = '{0}' for app (id:'{1}', db:'{2}').", text, AppInstanceId, AppDatabaseName);
		EnsureValidDatabaseApp();
		bool flag = Request.SetAppDatabaseLastAccessedDate(Url, text);
		ULS.SendTraceTag(4257617u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseAsAccessed: isSuccess = '{0}'.", flag);
		if (flag)
		{
			m_appDatabaseLastAccessedDate = text;
		}
		return flag;
	}

	private void EnsureValidDatabaseApp()
	{
		if (string.IsNullOrWhiteSpace(AppInstanceId.ToString()) || string.IsNullOrWhiteSpace(AppDatabaseName))
		{
			throw new NotSupportedException(SPResource.GetString("UpdatesToThisFieldNotAllowed"));
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAppInstance GetAppInstanceById(Guid appInstanceId)
	{
		return SPAppCatalog.GetAppInstance(this, appInstanceId);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public IList<SPAppInstance> GetAppInstancesByProductId(Guid productId)
	{
		return SPAppCatalog.GetAppInstancesByProductId(this, productId);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true)]
	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAppInstance LoadAndInstallAppInSpecifiedLocale(Stream appPackageStream, int installationLocaleLCID)
	{
		if (appPackageStream == null)
		{
			throw new ArgumentNullException("appPackageStream");
		}
		return LoadApp(appPackageStream, doInstall: true, installationLocaleLCID);
	}

	[ClientCallableMethod(ReturnObjectIdentity = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAppInstance LoadApp(Stream appPackageStream, int installationLocaleLCID)
	{
		if (appPackageStream == null)
		{
			throw new ArgumentNullException("appPackageStream");
		}
		SPAppInstance sPAppInstance = LoadApp(appPackageStream, doInstall: false, installationLocaleLCID);
		sPAppInstance.EnsureOAuthAppId(this);
		return sPAppInstance;
	}

	private SPAppInstance LoadApp(Stream appPackageStream, bool doInstall, int installationLocaleLCID)
	{
		CultureInfo installationLocale;
		try
		{
			installationLocale = new CultureInfo(installationLocaleLCID);
		}
		catch (CultureNotFoundException ex)
		{
			throw new ArgumentException(ex.Message, "installationLocaleLCID");
		}
		SPApp sPApp = SPApp.LoadAppWithRemoteChecks(this, appPackageStream);
		Guid appInstanceId = sPApp.CreateAppInstance(this, installationLocale);
		SPAppInstance appInstance = SPAppCatalog.GetAppInstance(this, appInstanceId);
		if (doInstall)
		{
			appInstance.Install();
		}
		return appInstance;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true)]
	[ClientCallable]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAppInstance LoadAndInstallApp(Stream appPackageStream)
	{
		return LoadAndInstallAppInSpecifiedLocale(appPackageStream, CultureInfo.InvariantCulture.LCID);
	}

	internal bool HasListsWithUniquePermissions()
	{
		SPListCollection sPListCollection = new SPListCollection(this, getFGPLists: true);
		foreach (SPList item in sPListCollection)
		{
			if (item.BaseTemplate != SPListTemplateType.WebTemplateCatalog && item.BaseTemplate != SPListTemplateType.WebPartCatalog && item.BaseTemplate != SPListTemplateType.ListTemplateCatalog && item.BaseTemplate != SPListTemplateType.SolutionCatalog && item.BaseTemplate != SPListTemplateType.UserInformation && item.BaseTemplate != SPListTemplateType.MasterPageCatalog && !item.Hidden && (item.HasUniqueRoleAssignments || item.HasUniqueScopes))
			{
				return true;
			}
		}
		return false;
	}

	[Obsolete("External Security Provider is obsolete.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void RemoveExternalSecurityProvider()
	{
		if (HasExternalSecurityProvider)
		{
			m_tHasExternalSecurityProvider = TriState.False;
			m_strExternalSecurityProviderSetting = null;
			Request.RemoveExternalSecurityProvider(Url);
			m_webVersion++;
		}
	}

	private void InitLocaleAndLanguageCulture()
	{
		if (!m_bInited && !m_bPublicPropertiesInited)
		{
			return;
		}
		try
		{
			if (m_LanguageCulture == null)
			{
				m_LanguageCulture = new CultureInfo((int)m_nLanguage, useUserOverride: false);
			}
			if (m_Locale == null)
			{
				m_Locale = new CultureInfo(m_lcid, useUserOverride: false);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void SetWebLocaleId(int lcid)
	{
		if (lcid != m_lcid)
		{
			m_Locale = null;
		}
		m_lcid = lcid;
		m_bIsDirty = true;
	}

	private string GetLocaleInfoForWeb(ushort LCType)
	{
		if (m_LocaleInfoObj == null)
		{
			m_LocaleInfoObj = SPRegionalSettings.GetLocaleInfo(this);
		}
		int length = m_LocaleInfoObj.GetLength(1);
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			if ((ushort)m_LocaleInfoObj[0, i] == LCType)
			{
				num = i;
				break;
			}
		}
		return (string)m_LocaleInfoObj[1, num];
	}

	[ClientCallableMethod(Name = "GetRegionalDateTimeSchema", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal string DateTimeSchema()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		SPRegionalSettings regionalSettings = RegionalSettings;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		SPFieldDateTime.PopulateSchema(regionalSettings, dictionary);
		return javaScriptSerializer.Serialize(dictionary);
	}

	[ClientCallableMethod(Name = "ParseDateTime", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal string ParseDateTime(string value, int displayFormat, int calendarType)
	{
		if (value == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("value");
		}
		if (!Enum.IsDefined(typeof(SPCalendarType), calendarType))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("calendarType");
		}
		if (!Enum.IsDefined(typeof(SPDateTimeFieldFormatType), displayFormat))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("displayFormat");
		}
		DateOptions dateOptions = RegionalSettings.DateOptions;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		DateTime dateTime = SPFieldDateTime.ParseDateTimeValue(this, value, dateOptions, (SPDateTimeFieldFormatType)displayFormat, (SPCalendarType)calendarType, bDefaultDateToday: false, bDatesInUtc: false);
		string text = dateOptions.ShortDatePattern;
		if (displayFormat == 1)
		{
			text = ((!RegionalSettings.Time24) ? (text + " " + dateOptions.TimePattern12Hour) : (text + " " + dateOptions.TimePattern24Hour));
		}
		return javaScriptSerializer.Serialize(dateTime.ToString(text));
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SetAllowUnsafeUpdates(bool allowUnsafeUpdates)
	{
		Request.SetIgnoreCanary(allowUnsafeUpdates);
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SetIgnoreCheckOutLock(bool bIgnoreCheckoutLock)
	{
		Request.SetIgnoreCheckoutLock(bIgnoreCheckoutLock);
		m_bIgnoreLock = bIgnoreCheckoutLock;
	}

	private string ValidateAndCanonicalizeCssFileName(string cssFile)
	{
		if (string.IsNullOrEmpty(cssFile))
		{
			throw new SPException(SPResource.GetString("InvalidCssReference"));
		}
		string text = cssFile.ToLower(CultureInfo.InvariantCulture);
		int num = text.IndexOf(".css");
		if (num < 0)
		{
			throw new SPException(SPResource.GetString("InvalidCssReference"));
		}
		return cssFile.Substring(0, num);
	}

	internal bool CustomizedCss(string cssFile)
	{
		InitWebPublic();
		if (m_strCustomizedCssFileList != null)
		{
			string text = ValidateAndCanonicalizeCssFileName(cssFile);
			string text2 = ";#";
			text2 += text;
			text2 += ";#";
			return m_strCustomizedCssFileList.IndexOf(text2) >= 0;
		}
		return false;
	}

	public void CustomizeCss(string cssFile)
	{
		AddCustomizedCssFileToList(cssFile, unghostCssFile: true);
	}

	internal void AddCustomizedCssFileToList(string cssFile, bool unghostCssFile)
	{
		InitWeb();
		if (m_bMUIEnabled)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1719039544u, ULSCat.msoulscat_WSS_General, "CustomCssIncompatibleWithMUI");
		}
		string text = ValidateAndCanonicalizeCssFileName(cssFile);
		bool flag = CustomizedCss(cssFile);
		if (unghostCssFile)
		{
			Request.CustomizeCssFile(Url, cssFile);
		}
		SQM.DpIncrementOne(SQMDP.DATAID_CSSCUSTOMIZED);
		if (!flag)
		{
			string text2 = m_strCustomizedCssFileList;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = ";#";
			}
			text2 += text;
			text2 += ";#";
			m_strCustomizedCssFileList = text2;
			m_bIsDirty = true;
		}
	}

	public void RevertCss(string cssFile)
	{
		InitWeb();
		if (!string.IsNullOrEmpty(m_strCustomizedCssFileList))
		{
			string text = ValidateAndCanonicalizeCssFileName(cssFile);
			string text2 = ";#";
			text2 += text;
			string text3 = m_strCustomizedCssFileList.Replace(text2, "");
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text3, ";#"))
			{
				text3 = null;
			}
			m_strCustomizedCssFileList = text3;
			m_bIsDirty = true;
			SQM.DpIncrementOne(SQMDP.DATAID_CSSREVERTED);
		}
	}

	public bool ValidateFormDigest()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return true;
		}
		if (HttpContext.Current.Items["FormDigestValidated"] != null)
		{
			return true;
		}
		if (Request.ValidateFormDigest(Url, null))
		{
			current.Items["FormDigestValidated"] = true;
			return true;
		}
		return false;
	}

	internal void SetSomeProperties(string strParentServerRelativeUrl, string strName, string strServiceRelUrl, Guid guidWebId, uint nLanguage, string strTitle, string strDescription, string strCreated, string strLastModified, string strLastUserModified, TriState tUserIsWebAdmin, int nWebTemplate, string strWebTemplateName, short nProvisionConfig, short nMeetingCount, Guid guidParentWebId, int nUIVersion, int nFlags, string strMasterUrl, string strCustomMasterUrl, Guid? appInstanceId)
	{
		if (strParentServerRelativeUrl == "/")
		{
			m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe("/" + strServiceRelUrl);
		}
		else if (strServiceRelUrl.Length == 0)
		{
			m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(strParentServerRelativeUrl);
		}
		else
		{
			m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(strParentServerRelativeUrl + "/" + strServiceRelUrl);
		}
		m_strName = strName;
		m_guidId = guidWebId;
		m_guidParentWebId = guidParentWebId;
		m_nLanguage = nLanguage;
		m_strTitle = strTitle;
		m_strDescription = strDescription;
		if (strCreated != null && strLastModified != null)
		{
			m_TimeCreated = DateTime.SpecifyKind(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromSqlString(strCreated), DateTimeKind.Utc);
			m_TimeLastModified = DateTime.SpecifyKind(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromSqlString(strLastModified), DateTimeKind.Utc);
			if (strLastUserModified != null)
			{
				m_TimeLastUserModified = DateTime.SpecifyKind(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromSqlString(strLastUserModified), DateTimeKind.Utc);
			}
			else
			{
				m_TimeLastUserModified = m_TimeLastModified;
			}
			m_bExtendedProperties = true;
		}
		m_tUserIsWebAdmin = tUserIsWebAdmin;
		m_nWebTemplateId = nWebTemplate;
		m_strWebTemplate = strWebTemplateName;
		m_nProvisionConfig = nProvisionConfig;
		m_nMeetingCount = nMeetingCount;
		m_uiVersion = nUIVersion;
		m_lFlags = nFlags;
		m_masterPath = SPResourcePath.FromDecodedUrl(strMasterUrl);
		m_customMasterPath = SPResourcePath.FromDecodedUrl(strCustomMasterUrl);
		m_appInstanceId = appInstanceId;
		m_bIsDirty = true;
	}

	private void FetchExtendedProperties()
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.GetWebExtendedProperties, this))
		{
			SqlSession sqlSession = Site.ContentDatabase.SqlSession;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWebExtendedMetaData(Site.ID, ID);
			SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				m_TimeCreated = (DateTime)sqlDataReader[0];
				m_TimeCreated = DateTime.SpecifyKind(m_TimeCreated, DateTimeKind.Utc);
				if (!sqlDataReader.IsDBNull(1))
				{
					m_TimeLastModified = (DateTime)sqlDataReader[1];
				}
				else
				{
					m_TimeLastModified = m_TimeCreated;
				}
				if (sqlDataReader.FieldCount > 2 && !sqlDataReader.IsDBNull(2))
				{
					m_TimeLastUserModified = (DateTime)sqlDataReader[2];
				}
				else
				{
					m_TimeLastUserModified = m_TimeLastModified;
				}
				m_TimeLastModified = DateTime.SpecifyKind(m_TimeLastModified, DateTimeKind.Utc);
				m_TimeLastUserModified = DateTime.SpecifyKind(m_TimeLastUserModified, DateTimeKind.Utc);
				m_bExtendedProperties = true;
			}
			sqlDataReader.Close();
		}
	}

	internal void SetMondoProcHint(int hint)
	{
		Request.SetMondoProcHint(hint);
	}

	internal void SetRequestLCID(uint lcid)
	{
		Request.SetRequestLCID(lcid);
	}

	private void InitWeb()
	{
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (!m_bInited)
		{
			uint pnLocale = 0u;
			ulong ppermMask = 0uL;
			ushort pnTimeZone = 0;
			bool bTime = false;
			short pnCalendarType = 0;
			short pnAdjustHijriDays = 0;
			short pnCollation = 0;
			uint pnCollationLCID = 0u;
			short pnAltCalendarType = 0;
			bool pbShowWeeks = false;
			short pnFirstWeekOfYear = 0;
			uint pnFirstDayOfWeek = 0u;
			short pnWorkDays = 0;
			short pnWorkDayStartHour = 0;
			short pnWorkDayEndHour = 0;
			object pvarUser = null;
			int plSiteSchemaMajorVersion = 0;
			int plSiteSchemaMinorVersion = 0;
			int plSiteSchemaBuildVersion = 0;
			int plSiteSchemaRevisionVersion = 0;
			bool pfIsEvalSite = false;
			Guid pgSourceSiteId = Guid.Empty;
			Guid pgEvalSiteId = Guid.Empty;
			DateTime pdtExpirationDate = DateTime.MaxValue;
			DateTime pdtReminderDate = DateTime.MinValue;
			Guid pguidAppProductId = Guid.Empty;
			long pllDiskQuota = -1L;
			long pllDiskUsed = -1L;
			long pllDiskWarning = -1L;
			ulong pulCacheFlags = 0uL;
			int pminCacheAge = -1;
			int plRootWebTemplateId = -1;
			long pllSiteFlags = -1L;
			StorePath pspServerRelativeUrl = new StorePath
			{
				strPath = SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl)
			};
			StorePath pspWelcomePagePath = new StorePath
			{
				strPath = SPResourcePath.GetDecodedUrlOrDefault(m_welcomePagePath)
			};
			StorePath pspThemedCssFolderUrl = new StorePath
			{
				strPath = SPResourcePath.ToDecodedUrl(m_themedCssFolderPath)
			};
			StorePath pspMasterUrl = new StorePath
			{
				strPath = SPResourcePath.ToDecodedUrl(m_masterPath)
			};
			StorePath pspCustomMasterUrl = new StorePath
			{
				strPath = SPResourcePath.ToDecodedUrl(m_customMasterPath)
			};
			int plRefreshActionAge = -1;
			string pbstrComplianceAttribute = null;
			bool pfIsSiteKeyEnabled = false;
			string pbstrSharingProperties = null;
			short pnProvisionConfig;
			int plSiteFlags;
			DateTime pdtLastContentChange;
			DateTime pdtLastSecurityChange;
			int pnAppDatabaseStorageState;
			int plUpgradeFlags;
			ulong pmaskDeny;
			uint pulminutesSinceDenyMaskUpdate;
			string pbstrDenyMaskGroupId;
			Guid pgGroupId;
			string pbstrSiteClassification;
			Guid pgSubscriptionIdDB;
			Guid pgDepartmentId;
			try
			{
				Request.OpenWeb(m_strDefaultUrl, SPResourcePath.ToStorePath(m_strDefaultPath), out pspServerRelativeUrl, out m_strTitle, out m_strDescription, out m_strTitleResourceId, out m_strDescriptionResourceId, out m_guidId, out m_TimeCreated, out m_strRequestAccessEmail, out m_webVersion, out m_guidScopeId, out m_AuthorID, out m_nLanguage, out pnLocale, out pnTimeZone, out bTime, out pnCollation, out pnCollationLCID, out pnCalendarType, out pnAdjustHijriDays, out pnAltCalendarType, out pbShowWeeks, out pnFirstWeekOfYear, out pnFirstDayOfWeek, out pnWorkDays, out pnWorkDayStartHour, out pnWorkDayEndHour, out m_nMeetingCount, out m_lFlags, out m_bPortalMember, out m_strPortalUrl, out m_strPortalName, out m_nWebTemplateId, out pnProvisionConfig, out m_strTheme, out m_strThemeCSSUrl, out pspThemedCssFolderUrl, out m_strAlternateCSSUrl, out m_strCustomizedCssFileList, out m_strCustomJSUrl, out m_strAlternateHeaderUrl, out pspMasterUrl, out pspCustomMasterUrl, out m_strSiteLogoUrl, out m_strSiteLogoDescription, out pvarUser, out m_UserIsSiteAuditor, out ppermMask, out m_UserIsSiteAdmin, out m_HasUniquePerm, out m_guidUserInfoListId, out m_guidNavParentWebId, out plSiteFlags, out pdtLastContentChange, out pdtLastSecurityChange, out pspWelcomePagePath, out m_strWelcomePageParameters, out m_bOverwriteMUICultures, out m_bMUIEnabled, out m_strAlternateMUICultures, out plSiteSchemaMajorVersion, out plSiteSchemaMinorVersion, out plSiteSchemaBuildVersion, out plSiteSchemaRevisionVersion, out m_uiVersion, out m_clientTag, out pfIsEvalSite, out pgSourceSiteId, out pdtExpirationDate, out pgEvalSiteId, out pguidAppProductId, out m_remoteAppUrlString, out m_oauthAppId, out m_appDatabaseName, out m_appDatabaseServerReferenceId, out m_appDatabaseTargetApplicationId, out m_appDatabaseLastAccessedDate, out pnAppDatabaseStorageState, out m_appWebDomainId, out plUpgradeFlags, out pdtReminderDate, out pmaskDeny, out pllDiskQuota, out pllDiskUsed, out pllDiskWarning, out pulminutesSinceDenyMaskUpdate, out pbstrDenyMaskGroupId, out pulCacheFlags, out pminCacheAge, out plRootWebTemplateId, out pllSiteFlags, out plRefreshActionAge, out pgGroupId, out pbstrSiteClassification, out pgSubscriptionIdDB, out m_designPackageId, out pbstrComplianceAttribute, out m_lFlags2, out pgDepartmentId, out pfIsSiteKeyEnabled, out pbstrSharingProperties);
			}
			finally
			{
				m_strServerRelativeUrl = SPResourcePath.FromStorePath(pspServerRelativeUrl);
				m_welcomePagePath = SPResourcePath.FromStorePath(pspWelcomePagePath);
				m_themedCssFolderPath = SPResourcePath.FromStorePath(pspThemedCssFolderUrl);
				m_masterPath = SPResourcePath.FromStorePath(pspMasterUrl);
				m_customMasterPath = SPResourcePath.FromStorePath(pspCustomMasterUrl);
			}
			m_Site.VerifySiteSubscriptionId(pgSubscriptionIdDB);
			m_appInstanceId = pguidAppProductId;
			m_nProvisionConfig = pnProvisionConfig;
			m_appDatabaseStorageState = (SPAppDatabaseStorageState)pnAppDatabaseStorageState;
			InitCurrentUser(pvarUser, m_UserIsSiteAuditor);
			if (m_Site.ServerRelativeUrl == pspServerRelativeUrl.strPath && m_Site.m_rootWeb == null)
			{
				m_Site.m_rootWeb = this;
			}
			m_Site.SetLastContentModifiedDate(pdtLastContentChange);
			m_Site.SetLastSecurityModifiedDate(pdtLastSecurityChange);
			m_Site.InitSiteUpgradeProperties(plUpgradeFlags, pfIsEvalSite, pgSourceSiteId, pdtExpirationDate, pgEvalSiteId, plSiteSchemaMajorVersion, plSiteSchemaMinorVersion, plSiteSchemaBuildVersion, plSiteSchemaRevisionVersion, pdtReminderDate);
			m_bPortalSettingsInited = true;
			m_Site.InitPortalServerSettings(m_strPortalUrl, m_strPortalName);
			m_lcid = (int)pnLocale;
			m_spRegionalSettings = new SPRegionalSettings(this, m_lcid, pnTimeZone, bTime, pnCalendarType, pnAdjustHijriDays, pnCollation, pnCollationLCID, pnAltCalendarType, pbShowWeeks, pnFirstWeekOfYear, pnFirstDayOfWeek, pnWorkDays, pnWorkDayStartHour, pnWorkDayEndHour, bIsUserRegionalSetting: false);
			m_AnonymousMask = (SPBasePermissions)ppermMask;
			m_bInited = true;
			m_closed = false;
			m_Site.Flags = (SPSite.BitField)plSiteFlags;
			m_Site.Flags2 = (SPSite.SiteFlags2Field)pllSiteFlags;
			m_Site.SetQuota(pllDiskQuota, pllDiskWarning, pllDiskUsed, pulCacheFlags, plRootWebTemplateId);
			m_Site.InitGroupId(pgGroupId);
			m_Site.InitClassification(pbstrSiteClassification);
			m_Site.InitComplianceAttribute(pbstrComplianceAttribute);
			m_Site.InitDepartmentId(pgDepartmentId);
			m_Site.InitSharingProperties(pbstrSharingProperties);
			m_Site.IsSiteKeyEnabled = pfIsSiteKeyEnabled;
			if (m_bSetThreadCultureAfterInit)
			{
				InitLocaleAndLanguageCulture();
				Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
			}
			SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(m_Site, Request, m_strDefaultUrl);
			ReloadAppSiteDomainPrefixFromLookupSiteInfo();
			if (m_nWebTemplateId == -1)
			{
				ULS.SendTraceTag(5601094u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid WebTemplateId for {0} after initialization.", m_strDefaultUrl);
			}
			bool isTenantStore = m_nWebTemplateId == 10043;
			m_SubscriptionCache = new SPSiteSubscriptionCache(this, pulCacheFlags, pminCacheAge, isTenantStore);
			m_SubscriptionCache.EnsureCache();
			ApplyRefreshActions(plRootWebTemplateId, plRefreshActionAge);
			m_Site.CacheDenyMask((SPBasePermissions)pmaskDeny, pulminutesSinceDenyMaskUpdate, pbstrDenyMaskGroupId, isTenantStore);
		}
	}

	private void InitWebPublic()
	{
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		if (!m_bInited && !m_bPublicPropertiesInited)
		{
			int plSiteSchemaMajorVersion = 0;
			int plSiteSchemaMinorVersion = 0;
			int plSiteSchemaBuildVersion = 0;
			int plSiteSchemaRevisionVersion = 0;
			object pvarUser = null;
			bool pfIsEvalSite = false;
			Guid pgSourceSiteId = Guid.Empty;
			Guid pgEvalSiteId = Guid.Empty;
			DateTime pdtExpirationDate = DateTime.MaxValue;
			DateTime pdtReminderDate = DateTime.MinValue;
			Guid pguidAppInstanceId = Guid.Empty;
			long pllDiskQuota = -1L;
			long pllDiskUsed = -1L;
			long pllDiskWarning = -1L;
			ulong pulCacheFlags = 0uL;
			int pminCacheAge = -1;
			int plRootWebTemplateId = -1;
			long pllSiteFlags = -1L;
			StorePath pspServerRelativeUrl = new StorePath
			{
				strPath = SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl)
			};
			StorePath pspThemedCssFolderUrl = new StorePath
			{
				strPath = SPResourcePath.ToDecodedUrl(m_themedCssFolderPath)
			};
			StorePath pspMasterUrl = new StorePath
			{
				strPath = SPResourcePath.ToDecodedUrl(m_masterPath)
			};
			StorePath pspCustomMasterUrl = new StorePath
			{
				strPath = SPResourcePath.ToDecodedUrl(m_customMasterPath)
			};
			int plRefreshActionAge = -1;
			string pbstrComplianceAttribute = null;
			bool pfIsSiteKeyEnabled = false;
			string pbstrSharingProperties = null;
			uint pnLocale;
			int plSiteFlags;
			int pnAppDatabaseStorageState;
			int plUpgradeFlags;
			DateTime pdtLastContentChange;
			DateTime pdtLastSecurityChange;
			ulong pmaskDeny;
			uint pulminutesSinceDenyMaskUpdate;
			string pbstrDenyMaskGroupId;
			Guid pgGroupId;
			string pbstrSiteClassification;
			Guid pgSubscriptionIdDB;
			Guid pgDepartmentId;
			try
			{
				using (ComponentTracer.Create(ComponentId.OpenWebInternal, "InitWebPublic", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spweb.cs", 9384))
				{
					Request.OpenWebInternal(m_strDefaultUrl, SPResourcePath.ToStorePath(m_strDefaultPath), out m_guidId, out m_TimeCreated, out m_strRequestAccessEmail, out m_webVersion, out pspServerRelativeUrl, out m_nLanguage, out pnLocale, out m_strTheme, out m_strThemeCSSUrl, out pspThemedCssFolderUrl, out m_strAlternateCSSUrl, out m_strCustomizedCssFileList, out m_strCustomJSUrl, out m_strAlternateHeaderUrl, out pspMasterUrl, out pspCustomMasterUrl, out m_strSiteLogoUrl, out m_strSiteLogoDescription, out pvarUser, out m_UserIsSiteAuditor, out plSiteFlags, out m_bOverwriteMUICultures, out m_bMUIEnabled, out m_strAlternateMUICultures, out plSiteSchemaMajorVersion, out plSiteSchemaMinorVersion, out plSiteSchemaBuildVersion, out plSiteSchemaRevisionVersion, out m_uiVersion, out m_clientTag, out pfIsEvalSite, out pgSourceSiteId, out pdtExpirationDate, out pgEvalSiteId, out pguidAppInstanceId, out m_remoteAppUrlString, out m_oauthAppId, out m_appDatabaseName, out m_appDatabaseServerReferenceId, out m_appDatabaseTargetApplicationId, out m_appDatabaseLastAccessedDate, out pnAppDatabaseStorageState, out m_appWebDomainId, out plUpgradeFlags, out pdtReminderDate, out pdtLastContentChange, out pdtLastSecurityChange, out pmaskDeny, out pllDiskQuota, out pllDiskUsed, out pllDiskWarning, out pulminutesSinceDenyMaskUpdate, out pbstrDenyMaskGroupId, out pulCacheFlags, out pminCacheAge, out m_nWebTemplateId, out plRootWebTemplateId, out pllSiteFlags, out plRefreshActionAge, out pgGroupId, out pbstrSiteClassification, out pgSubscriptionIdDB, out m_designPackageId, out pbstrComplianceAttribute, out pgDepartmentId, out pfIsSiteKeyEnabled, out pbstrSharingProperties);
				}
			}
			finally
			{
				m_strServerRelativeUrl = SPResourcePath.FromStorePath(pspServerRelativeUrl);
				m_themedCssFolderPath = SPResourcePath.FromStorePath(pspThemedCssFolderUrl);
				m_masterPath = SPResourcePath.FromStorePath(pspMasterUrl);
				m_customMasterPath = SPResourcePath.FromStorePath(pspCustomMasterUrl);
			}
			m_Site.VerifySiteSubscriptionId(pgSubscriptionIdDB);
			m_appInstanceId = pguidAppInstanceId;
			m_appDatabaseStorageState = (SPAppDatabaseStorageState)pnAppDatabaseStorageState;
			InitCurrentUser(pvarUser, m_UserIsSiteAuditor);
			if (m_Site.ServerRelativeUrl == pspServerRelativeUrl.strPath && m_Site.m_rootWeb == null)
			{
				m_Site.m_rootWeb = this;
			}
			m_Site.SetLastContentModifiedDate(pdtLastContentChange);
			m_Site.SetLastSecurityModifiedDate(pdtLastSecurityChange);
			m_Site.InitSiteUpgradeProperties(plUpgradeFlags, pfIsEvalSite, pgSourceSiteId, pdtExpirationDate, pgEvalSiteId, plSiteSchemaMajorVersion, plSiteSchemaMinorVersion, plSiteSchemaBuildVersion, plSiteSchemaRevisionVersion, pdtReminderDate);
			m_Site.Flags = (SPSite.BitField)plSiteFlags;
			m_Site.Flags2 = (SPSite.SiteFlags2Field)pllSiteFlags;
			m_Site.SetQuota(pllDiskQuota, pllDiskWarning, pllDiskUsed, pulCacheFlags, plRootWebTemplateId);
			m_Site.InitGroupId(pgGroupId);
			m_Site.InitClassification(pbstrSiteClassification);
			m_Site.InitComplianceAttribute(pbstrComplianceAttribute);
			m_Site.InitDepartmentId(pgDepartmentId);
			m_Site.InitSharingProperties(pbstrSharingProperties);
			m_Site.IsSiteKeyEnabled = pfIsSiteKeyEnabled;
			m_lcid = (int)pnLocale;
			m_bPublicPropertiesInited = true;
			m_closed = false;
			if (m_bSetThreadCultureAfterInit)
			{
				InitLocaleAndLanguageCulture();
				Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
			}
			SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(m_Site, Request, m_strDefaultUrl);
			ReloadAppSiteDomainPrefixFromLookupSiteInfo();
			if (m_nWebTemplateId == -1)
			{
				ULS.SendTraceTag(5601095u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid WebTemplateId for {0} after initialization.", m_strDefaultUrl);
			}
			bool isTenantStore = m_nWebTemplateId == 10043;
			m_SubscriptionCache = new SPSiteSubscriptionCache(this, pulCacheFlags, pminCacheAge, isTenantStore);
			m_SubscriptionCache.EnsureCache();
			ApplyRefreshActions(plRootWebTemplateId, plRefreshActionAge);
			m_Site.CacheDenyMask((SPBasePermissions)pmaskDeny, pulminutesSinceDenyMaskUpdate, pbstrDenyMaskGroupId, isTenantStore);
		}
		m_bPublicPropertiesInited = true;
	}

	internal void SetThreadCultureAfterInit()
	{
		m_bSetThreadCultureAfterInit = true;
		if (m_bInited || m_bPublicPropertiesInited)
		{
			InitLocaleAndLanguageCulture();
			Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
		}
	}

	private void InitCurrentUser(object user, bool isSiteAuditor)
	{
		if (m_CurrentUser == null && user != null)
		{
			object[,] arrUsersData = (object[,])user;
			m_CurrentUser = new SPUser(this, this, null, arrUsersData, 0u, 0, string.Empty, null, SPUserCollectionType.UCT_SiteUsers, SPUserCollectionFlags.UCF_Nil, isSiteAuditor);
			Site.UpdateTokenForSystemAccount(m_CurrentUser);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Title;
	}

	internal string UpgradeString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} Url={1}", new object[2]
		{
			GetType().Name,
			Url
		});
	}

	public void ApplyWebTemplate(SPWebTemplate webTemplate)
	{
		ApplyWebTemplate(webTemplate, null, SPFeatureDependencyErrorBehavior.ThrowOnFirstError, out var _);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	internal void ApplyWebTemplate(SPWebTemplate webTemplate, Page page, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
	{
		if (webTemplate == null)
		{
			throw new ArgumentNullException("webTemplate");
		}
		if (webTemplate.CompatibilityLevel != Site.CompatibilityLevel)
		{
			ULS.SendTraceTag(2446336u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UI incompatibility! Template('{0}').CompatibilityLevel='{1}', Web('{2}').Site.CompatibilityLevel='{3}'", webTemplate.Name, webTemplate.CompatibilityLevel, Url, Site.CompatibilityLevel);
			string userFriendlyProductVersion = Microsoft.SharePoint.Utilities.SPUtility.GetUserFriendlyProductVersion(webTemplate.CompatibilityLevel);
			string userFriendlyProductVersion2 = Microsoft.SharePoint.Utilities.SPUtility.GetUserFriendlyProductVersion(Site.CompatibilityLevel);
			string strMessage = SPResource.GetString("WebTemplate_IncompatibleUI", userFriendlyProductVersion, userFriendlyProductVersion2);
			throw new SPException(strMessage);
		}
		SPFeatureWebTemplate sPFeatureWebTemplate = webTemplate as SPFeatureWebTemplate;
		string text = null;
		bool bCreateFromSTP = sPFeatureWebTemplate?.IsGeneratedBySaveAsTemplate ?? false;
		text = ((sPFeatureWebTemplate != null) ? sPFeatureWebTemplate.WebTemplateName : webTemplate.Name);
		ULS.SendTraceTag(943025463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Actual web template to apply to Url '{0}' is '{1}'", Url, text);
		if (IsMultilingual)
		{
			SPWebTemplate sPWebTemplate = ((sPFeatureWebTemplate != null) ? Site.GetWebTemplates(Language)[text] : webTemplate);
			if (!sPWebTemplate.SupportsMultilingualUI)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1714893163u, ULSCat.msoulscat_WSS_General, "TemplateDoesNotSupportMUI");
			}
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			ProvisionWebTemplate(webTemplate, text, sPFeatureWebTemplate, page, featureDependencyErrorBehavior, out featureDependencyErrors);
			m_Lists = null;
			SyncNewLists(bCreateFromSTP);
			SPList sitePagesLibrary = SitePagesLibrary;
			bool flag = sitePagesLibrary != null && 0 == sitePagesLibrary.ItemCount;
			if (Features.Count == 0)
			{
				ClearFeatures();
			}
			Guid featureId = new Guid("15A572C6-E545-4D32-897A-BAB6F5846E18");
			bool flag2 = Features[featureId] != null && Microsoft.SharePoint.Utilities.SPUtility.ShouldUpdateHomePageWithSiteFeed(this);
			if (sPFeatureWebTemplate == null && !webTemplate.IsCustomTemplate)
			{
				if (flag2)
				{
					SPFile file = GetFile(SPResourcePath.FromDecodedUrl("newsfeed.aspx"));
					if (file != null && file.Exists)
					{
						file.Delete();
					}
					Features.Add(featureId, force: true);
				}
				else if (sitePagesLibrary != null && Features[new Guid("00BFEA71-D8FE-4FEC-8DAD-01C19A6E4053")] != null)
				{
					string localizedString = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;", "core", Language);
					string path = sitePagesLibrary.RootFolder.ServerRelativeUrl + '/' + localizedString + ".aspx";
					SPFile file2 = GetFile(SPResourcePath.FromDecodedUrl(path));
					if (file2.Exists)
					{
						Microsoft.SharePoint.Utilities.SPUtility.ProvisionWikiPageHomePage(file2);
					}
				}
			}
			if (flag)
			{
				Microsoft.SharePoint.Utilities.SPUtility.AddDefaultWikiContent(sitePagesLibrary);
			}
			m_strWebTemplate = text;
			if (IsRootWeb)
			{
				SPList sPList = null;
				sPList = GetCatalog(SPListTemplateType.SolutionCatalog);
				if (sPList != null)
				{
					sPList.EventReceivers.Add(SPEventReceiverType.ItemDeleting, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
					sPList.EventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
				}
				else
				{
					ULS.SendTraceTag(963012458u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "solution gallery does not exist in the root web");
				}
				sPList = GetCatalog(SPListTemplateType.MasterPageCatalog);
				if (sPList != null)
				{
					sPList.NeedUpdateSiteClientTag = true;
					sPList.Update();
				}
				else
				{
					ULS.SendTraceTag(919184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "master page gallery does not exist in the root web");
				}
			}
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up)
		{
			EnableAccessRequestsIfNeeded();
		}
	}

	private void EnableAccessRequestsIfNeeded()
	{
		if (string.IsNullOrWhiteSpace(RequestAccessEmail) && HasUniqueRoleAssignments && WebTemplateId != 3 && WebTemplateId != 16 && WebTemplateId != 17 && WebTemplateId != 18 && Site.WebApplication.RequestAccessEnabled)
		{
			RequestAccessEmail = "someone@example.com";
		}
	}

	private void ProvisionWebTemplate(SPWebTemplate webTemplate, string webTemplateToUse, SPFeatureWebTemplate featureWebTemplate, Page page, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
	{
		featureDependencyErrors = null;
		if (!string.IsNullOrEmpty(webTemplate.ProvisionAssembly) && !string.IsNullOrEmpty(webTemplate.ProvisionClass))
		{
			using (new SPMonitoredScope("Applying Custom Web Template: " + webTemplateToUse, 30000u, new SPSqlQueryCounter(), new SPRequestUsageCounter(3)))
			{
				EnsureLongOperation(page);
				DoProvisioningCallback(webTemplate.ProvisionAssembly, webTemplate.ProvisionClass, webTemplate.ProvisionData);
				return;
			}
		}
		using (new SPMonitoredScope("Applying Named Web Template: " + webTemplateToUse, 30000u, new SPSqlQueryCounter(), new SPRequestUsageCounter(3)))
		{
			if (featureWebTemplate != null)
			{
				bool flag = false;
				bool flag2 = false;
				string text = null;
				SPWebTemplateElement sPWebTemplateElement = null;
				text = LoadFeatureWebTemplateContent(featureWebTemplate, featureDependencyErrorBehavior, out featureDependencyErrors);
				if (featureDependencyErrorBehavior != SPFeatureDependencyErrorBehavior.CollectAllErrorsAndWarn || featureDependencyErrors == null)
				{
					EnsureLongOperation(page);
					sPWebTemplateElement = featureWebTemplate.FeatureWebTemplateElement;
					if (sPWebTemplateElement.ContainsDefaultLists.HasValue)
					{
						flag = sPWebTemplateElement.ContainsDefaultLists.Value;
					}
					if (sPWebTemplateElement.Subweb.HasValue)
					{
						flag2 = sPWebTemplateElement.Subweb.Value;
					}
					Request.ApplyWebTemplate(Url, text, flag2 ? 1 : 0, flag ? 1 : 0, (featureDependencyErrorBehavior == SPFeatureDependencyErrorBehavior.IgnoreAllErrors) ? 1 : 0, ref webTemplateToUse, out m_nWebTemplateId);
				}
			}
			else
			{
				EnsureLongOperation(page);
				Request.ApplyWebTemplate(Url, null, 0, 0, 0, ref webTemplateToUse, out m_nWebTemplateId);
			}
		}
	}

	private void EnsureLongOperation(Page page)
	{
		if (page != null)
		{
			SPLongOperation currentLongOperation = SPLongOperation.CurrentLongOperation;
			if (currentLongOperation == null)
			{
				currentLongOperation = new SPLongOperation();
				currentLongOperation.Begin();
			}
		}
	}

	[ClientCallableMethod(Name = "ApplyWebTemplate")]
	public void ApplyWebTemplate([ClientCallableParameter(Name = "webTemplate")] string strWebTemplate)
	{
		ApplyWebTemplate(strWebTemplate, null, SPFeatureDependencyErrorBehavior.ThrowOnFirstError, out var _);
	}

	internal void ApplyWebTemplate(string strWebTemplate, Page page, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
	{
		if (Site.WriteLocked || Site.ReadOnly)
		{
			throw new SPException(SPResource.GetString("FailedToApplyWebTemplateSinceSiteWriteLocked"));
		}
		SPWebTemplateCollection webTemplates = Site.GetWebTemplates(Language);
		SPWebTemplate sPWebTemplate = null;
		ULS.SendTraceTag(943025462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Applying web template '{0}' on web url '{1}'", strWebTemplate, Url);
		sPWebTemplate = webTemplates[strWebTemplate];
		ApplyWebTemplate(sPWebTemplate, page, featureDependencyErrorBehavior, out featureDependencyErrors);
	}

	private string LoadFeatureWebTemplateContent(SPFeatureWebTemplate featureWebTemplate, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
	{
		string text = null;
		SPWebTemplateElement sPWebTemplateElement = null;
		SPFeatureDefinition sPFeatureDefinition = null;
		SPFeatureDefinitionContext sPFeatureDefinitionContext = null;
		string text2 = null;
		XmlDocument xmlDocument = null;
		if (featureWebTemplate == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(943025464u, ULSCat.msoulscat_WSS_General, "templates", typeof(ArgumentNullException));
		}
		sPWebTemplateElement = featureWebTemplate.FeatureWebTemplateElement;
		if (sPWebTemplateElement == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(943025465u, ULSCat.msoulscat_WSS_General, "element", typeof(ArgumentNullException));
		}
		sPWebTemplateElement.VerifyFeaturesInWebTemplate(this, featureDependencyErrorBehavior, out featureDependencyErrors);
		sPFeatureDefinition = sPWebTemplateElement.FeatureDefinition;
		if (null == sPFeatureDefinition)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(943025505u, ULSCat.msoulscat_WSS_General, "definition", typeof(ArgumentNullException));
		}
		sPFeatureDefinitionContext = sPFeatureDefinition.SPFeatureDefinitionContext;
		text = sPWebTemplateElement.Name + System.IO.Path.DirectorySeparatorChar + "onet.xml";
		xmlDocument = sPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(sPFeatureDefinition, text, LanguageCulture);
		text2 = xmlDocument.OuterXml;
		if (string.IsNullOrEmpty(text2))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(943025508u, ULSCat.msoulscat_WSS_General, "CannotFindFeatureWebTemplateXml", text, sPFeatureDefinition.Id.ToString("B"));
		}
		UpdateWebWithFeatureWebTemplateProperties(sPWebTemplateElement);
		return text2;
	}

	private void UpdateWebWithFeatureWebTemplateProperties(SPWebTemplateElement element)
	{
		if (string.IsNullOrEmpty(Title) && !string.IsNullOrEmpty(element.Title))
		{
			Title = element.Title;
		}
		if (string.IsNullOrEmpty(Description) && !string.IsNullOrEmpty(element.Description))
		{
			Description = element.Description;
		}
		if (element.PresenceEnabled.HasValue)
		{
			PresenceEnabled = element.PresenceEnabled.Value;
		}
		if (element.SyndicationEnabled.HasValue)
		{
			SyndicationEnabled = element.SyndicationEnabled.Value;
		}
		if (element.QuickLaunchEnabled.HasValue)
		{
			QuickLaunchEnabled = element.QuickLaunchEnabled.Value;
		}
		if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2") && element.HorizontalQuickLaunch.HasValue)
		{
			HorizontalQuickLaunch = element.HorizontalQuickLaunch.Value;
		}
		if (!SPKillSwitch.IsActivated(HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension") && element.HasPendingWebTemplateExtension.HasValue)
		{
			HasPendingWebTemplateExtension = element.HasPendingWebTemplateExtension.Value;
		}
		if (!SPKillSwitch.IsActivated(HasAutogenerateWebLogoKillSwitchId, "1/12/2018", "HasAutogeneratedWebLogo") && element.HasAutogeneratedWebLogo.HasValue)
		{
			HasPendingWebTemplateExtension = element.HasAutogeneratedWebLogo.Value;
		}
		if (element.HideSiteContentsLink.HasValue)
		{
			HideSiteContentsLink = element.HideSiteContentsLink.Value;
		}
		if (element.TreeViewEnabled.HasValue)
		{
			TreeViewEnabled = element.TreeViewEnabled.Value;
		}
		if (element.EnableMinimalDownload.HasValue)
		{
			EnableMinimalDownload = element.EnableMinimalDownload.Value;
		}
		if (element.DisableAppViews.HasValue)
		{
			DisableAppViews = element.DisableAppViews.Value;
		}
		if (element.DisableFlows.HasValue)
		{
			DisableFlows = element.DisableFlows.Value;
		}
		if (element.ParserEnabled.HasValue)
		{
			ParserEnabled = element.ParserEnabled.Value;
		}
		if (element.ExcludeFromOfflineClient.HasValue)
		{
			ExcludeFromOfflineClient = element.ExcludeFromOfflineClient.Value;
		}
		SPRegionalSettings sPRegionalSettings = new SPRegionalSettings(this);
		if (element.LocaleId.HasValue)
		{
			sPRegionalSettings.LocaleId = (uint)element.LocaleId.Value;
		}
		if (element.TimeZone.HasValue)
		{
			SPTimeZone timeZone = sPRegionalSettings.TimeZone;
			timeZone.ID = (ushort)element.TimeZone.Value;
		}
		if (element.CalendarType.HasValue)
		{
			sPRegionalSettings.CalendarType = (short)element.CalendarType.Value;
		}
		if (element.AdjustHijriDays.HasValue)
		{
			sPRegionalSettings.AdjustHijriDays = (short)element.AdjustHijriDays.Value;
		}
		if (element.Time24.HasValue)
		{
			sPRegionalSettings.Time24 = element.Time24.Value;
		}
		if (element.Collation.HasValue)
		{
			sPRegionalSettings.Collation = (short)element.Collation.Value;
		}
		if (!string.IsNullOrEmpty(element.AlternateCssUrl))
		{
			AlternateCssUrl = Microsoft.SharePoint.Utilities.SPUtility.UrlFromPrefixedUrlCore(element.AlternateCssUrl, ServerRelativeUrl, Site.ServerRelativeUrl);
		}
		string[] customizedCssFiles = element.CustomizedCssFiles;
		if (customizedCssFiles != null && customizedCssFiles.Length != 0)
		{
			string[] array = customizedCssFiles;
			foreach (string cssFile in array)
			{
				AddCustomizedCssFileToList(cssFile, unghostCssFile: false);
			}
		}
		if (!string.IsNullOrEmpty(element.CustomJSUrl))
		{
			CustomJSUrl = Microsoft.SharePoint.Utilities.SPUtility.UrlFromPrefixedUrlCore(element.CustomJSUrl, ServerRelativeUrl, Site.ServerRelativeUrl);
		}
		if (!string.IsNullOrEmpty(element.AlternateHeader))
		{
			AlternateHeader = element.AlternateHeader;
		}
		if (element.DesignPackageId.HasValue)
		{
			DesignPackageId = element.DesignPackageId.Value;
		}
		if (element.CommentsOnSitePagesDisabled.HasValue)
		{
			CommentsOnSitePagesDisabled = element.CommentsOnSitePagesDisabled.Value;
		}
		if (IsRootWeb && !string.IsNullOrEmpty(element.PortalName) && !string.IsNullOrEmpty(element.PortalUrl))
		{
			Site.PortalUrl = element.PortalUrl;
			Site.PortalName = element.PortalName;
		}
		Update();
	}

	private SPWeb CreateWeb(string strWebUrl)
	{
		InitWeb();
		return CreateWeb(strWebUrl, null, null, Language, WebTemplate, bCreateUniqueSubweb: true, bConvertIfThere: false, Guid.Empty);
	}

	private SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId)
	{
		using (new SPMonitoredScope("Creating SPWeb " + ((strTitle == null) ? "(NULL)" : strTitle), TraceSeverity.Medium, new SPSqlQueryCounter(0)))
		{
			SPGlobal.ValidateWebName(strWebUrl, bAcceptLeadingTrailingSlash: false, bCreate: true);
			string strPrefix = ((ServerRelativeUrl.Length != 1) ? (ServerRelativeUrl + '/' + strWebUrl) : (ServerRelativeUrl + strWebUrl));
			if (Site.WebApplication.Prefixes.Contains(strPrefix) || Site.WebApplication.WebService.HostHeaderPrefixes.Contains(strPrefix))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContainsReservedName", strWebUrl));
			}
			string text = Url + "/" + strWebUrl;
			if (text.EndsWith("/", StringComparison.Ordinal))
			{
				text = text.Substring(0, text.Length - 1);
			}
			SPRequest sPRequest = SPGlobal.CreateSPRequestAndSetIdentity(Site, string.Format(CultureInfo.InvariantCulture, "SPWeb Creation: {0}", new object[1] { text }), !Site.AdministratorOperationMode, null, Site.AdministratorOperationMode, Site.ImpersonatedUserToken, Site.AppPrincipalToken, Site.UserFullLoginName, Site.IgnoreTokenTimeout, Site.AsAnonymous);
			try
			{
				if (AllowUnsafeUpdates)
				{
					sPRequest.SetIgnoreCanary(AllowUnsafeUpdates);
				}
				Guid pgWebId = Guid.Empty;
				Guid pgRootFolderId = Guid.Empty;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					sPRequest.CreateWeb(text, strTitle, strDescription, nLCID, bCreateUniqueSubweb, ref appInstanceId, null, bConvertIfThere, ref pgWebId, ref pgRootFolderId, bCreateSystemCatalogs: true);
				}
				if (!string.IsNullOrEmpty(strWebTemplate))
				{
					SPWeb sPWeb = new SPWeb(Site, text, bExactWebUrl: true, sPRequest);
					Site.RemoveDuplicateOpenedWebs(sPWeb);
					try
					{
						sPWeb.ApplyWebTemplate(strWebTemplate);
					}
					catch (Exception e)
					{
						HandleWebCreationException(text, sPWeb, e);
						throw;
					}
					finally
					{
						sPWeb.Close();
					}
				}
			}
			finally
			{
				sPRequest.Dispose();
				sPRequest = null;
			}
			SPWeb sPWeb2 = new SPWeb(Site, text, bExactWebUrl: true);
			try
			{
				if (AllowUnsafeUpdates)
				{
					sPWeb2.AllowUnsafeUpdates = AllowUnsafeUpdates;
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					CopyPropertiesFromParentWebToWeb(this, sPWeb2, bCreateUniqueSubweb);
				}
				if (sPWeb2.Site.CompatibilityLevel < 15)
				{
					SPManager.Instance.NeedsUpgradeFalsePreviousVersion(sPWeb2);
				}
				else
				{
					SPManager.Instance.NeedsUpgradeFalse(sPWeb2);
				}
			}
			catch (Exception e2)
			{
				HandleWebCreationException(text, sPWeb2, e2);
				throw;
			}
			finally
			{
				Site.RemoveDuplicateOpenedWebs(sPWeb2);
			}
			return sPWeb2;
		}
	}

	internal static void HandleWebCreationException(string strFullUrl, SPWeb webForApply, Exception e)
	{
		ULS.SendTraceTag(1664694073u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception attempting to ApplyWebTemplate to SPWeb {0}:\n{1}\nAttempting to delete the site.", strFullUrl, e.ToString());
		try
		{
			webForApply.Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1664694113u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception attempting to delete SPWeb {0} after ApplyWebTemplate failure:\n{1}\n", strFullUrl, ex.ToString());
		}
	}

	private static void MergeWebProperty(SPWeb webFrom, SPWeb webTo, string key)
	{
		string text = webFrom.AllProperties[key] as string;
		string text2 = webTo.AllProperties[key] as string;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (!string.IsNullOrEmpty(text2) && string.Compare(key, "vti_associategroups", StringComparison.Ordinal) == 0)
		{
			List<int> list = new List<int>();
			string[] array = text.Split(';');
			foreach (string s in array)
			{
				if (int.TryParse(s, out var result) && result > 0 && !list.Contains(result))
				{
					list.Add(result);
				}
			}
			string[] array2 = text2.Split(';');
			foreach (string s2 in array2)
			{
				if (int.TryParse(s2, out var result2) && result2 > 0 && !list.Contains(result2))
				{
					list.Add(result2);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (int item in list)
			{
				stringBuilder.Append(item.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(";");
			}
			webTo.AllProperties[key] = stringBuilder.ToString();
		}
		else
		{
			webTo.AllProperties[key] = text;
		}
	}

	internal static void CopyPropertiesFromParentWebToWeb(SPWeb parentWeb, SPWeb web, bool bCreateUniqueSubweb)
	{
		if (!bCreateUniqueSubweb)
		{
			for (int i = 0; i < StringPropertyCopyToInheritWeb.Length; i++)
			{
				MergeWebProperty(parentWeb, web, StringPropertyCopyToInheritWeb[i]);
			}
		}
		web.Update();
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		Delete(forceAppWeb: false, checkComplianceFlags: true);
	}

	internal void Delete(bool forceAppWeb)
	{
		Delete(forceAppWeb, checkComplianceFlags: true);
	}

	internal void Delete(bool forceAppWeb, bool checkComplianceFlags)
	{
		if (IsRootWeb)
		{
			throw new SPException(SPResource.GetString("CannotDeleteRootweb", Url));
		}
		if (IsAppWeb)
		{
			if (!forceAppWeb)
			{
				throw new SPException(SPResource.GetString("CannotDeleteAppWeb", Url));
			}
			ULS.SendTraceTag(2155972u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Forcing the deletion of the app web at {0} .", Url);
		}
		if (!checkComplianceFlags)
		{
			ULS.SendTraceTag(18643026u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Deleting of the app web at {0} without check compliance settings .", Url);
		}
		ULS.SendTraceTag(946155876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Deleting the web at {0} .", Url);
		Request.DeleteWeb(Url, bRecycle: false, checkComplianceFlags);
		Close();
	}

	public void Recycle()
	{
		Recycle(forceAppWeb: false, checkComplianceFlags: true);
	}

	internal void Recycle(bool forceAppWeb)
	{
		Recycle(forceAppWeb, checkComplianceFlags: true);
	}

	internal void Recycle(bool forceAppWeb, bool checkComplianceFlags)
	{
		if (IsRootWeb)
		{
			throw new SPException(SPResource.GetString("CannotRecycleRootweb", Url));
		}
		if (IsAppWeb)
		{
			if (!forceAppWeb)
			{
				throw new SPException(SPResource.GetString("CannotRecycleAppWeb", Url));
			}
			ULS.SendTraceTag(5018337u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Forcing the recycling of the app web at {0} .", Url);
		}
		if (!checkComplianceFlags)
		{
			ULS.SendTraceTag(18643027u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Recycling of the app web at {0} without check compliance settings .", Url);
		}
		if (!Site.ContentDatabase.IsSiteRestoreCapable || !RecycleBinEnabled)
		{
			throw new NotSupportedException();
		}
		ULS.SendTraceTag(1832347767u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Recycling the web at {0} .", Url);
		Request.DeleteWeb(Url, bRecycle: true, checkComplianceFlags);
		Close();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void SaveAsTemplate(string strTemplateName, string strTemplateTitle, string strTemplateDescription, bool fSaveData)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.StsEndsWith(strTemplateName, ".wsp"))
		{
			strTemplateName += ".wsp";
		}
		InitWeb();
		SPSolutionExporter.ExportWebToGallery(this, strTemplateName, strTemplateTitle, strTemplateDescription, SPSolutionExporter.ExportMode.FullReuse, fSaveData);
	}

	private SPWeb OpenWeb(string strWebUrl)
	{
		SPGlobal.ValidateWebName(strWebUrl, bAcceptLeadingTrailingSlash: false, bCreate: false);
		string url = Url + "/" + strWebUrl;
		return new SPWeb(Site, url, bExactWebUrl: true);
	}

	private void TraceWebOperation(string operation, bool recordStack)
	{
		ULSTraceLevel level = ULSTraceLevel.Verbose;
		ULSCat msoulscat_WSS_Database = ULSCat.msoulscat_WSS_Database;
		if (ULS.ShouldTrace(msoulscat_WSS_Database, level))
		{
			string text = string.Empty;
			if (recordStack)
			{
				text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1);
			}
			ULS.SendTraceTag(926246520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Executing operation ({0}) on web url {1}, version@{2} :\n{3}", operation, Url, m_webVersion, text);
		}
	}

	[ClientCallable]
	public void Update()
	{
		Update(new SPWebUpdateParameters());
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Update(SPWebUpdateParameters parameters)
	{
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		if (parameters == null)
		{
			parameters = new SPWebUpdateParameters();
		}
		bool flag = m_bIsDirty || (m_spRegionalSettings != null && m_spRegionalSettings.IsDirty);
		if (m_bNameChanged || m_bSvrUrlChanged)
		{
			string text = ((!m_bNameChanged) ? SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl) : m_strName);
			if (Site.WebApplication.Prefixes.Contains(text) || Site.WebApplication.WebService.HostHeaderPrefixes.Contains(text))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContainsReservedName", text));
			}
		}
		if (m_htProperties != null)
		{
			if (flag || m_bNameChanged || m_bSvrUrlChanged)
			{
				CheckPermissions(SPBasePermissions.ManageWeb);
			}
			if (m_indexedPropertyKeys != null)
			{
				SPUtilityInternal.SetIndexedPropertyKeys(m_htProperties, m_indexedPropertyKeys);
			}
			SetAssociatedGroupsToPropertyBag();
			Microsoft.SharePoint.Utilities.SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
			Request.SetWebMetainfo(Url, (WebPropertyBagUpdateFlags)parameters.PropertyBagUpdateFlags, m_PropertyArray);
		}
		if (flag)
		{
			uint num = 0u;
			InitWeb();
			num = (uint)m_lcid;
			TraceWebOperation("Update", recordStack: true);
			if (m_masterUrlChanged)
			{
				ClientTag++;
			}
			Request.SetWebProps(Url, m_strTitle, m_strDescription, num, m_spRegionalSettings.TimeZone.ID, m_spRegionalSettings.Time24, m_spRegionalSettings.CalendarType, m_spRegionalSettings.AdjustHijriDays, m_spRegionalSettings.AlternateCalendarType, m_spRegionalSettings.ShowWeeks, m_spRegionalSettings.FirstWeekOfYear, (short)m_spRegionalSettings.FirstDayOfWeek, m_spRegionalSettings.WorkDays, m_spRegionalSettings.WorkDayStartHour, m_spRegionalSettings.WorkDayEndHour, m_lFlags, m_lDontIgnoreFlagsMask, m_spRegionalSettings.Collation, m_AuthorID, SPResourcePath.ToStorePath(m_themedCssFolderPath), m_strCustomizedCssFileList, m_strAlternateCSSUrl, m_strAlternateHeaderUrl, SPResourcePath.ToStorePath(m_masterPath), SPResourcePath.ToStorePath(m_customMasterPath), m_strCustomJSUrl, m_strSiteLogoUrl, m_strSiteLogoDescription, m_bUpdateTimeCreated, m_TimeCreated, m_bUpdateTimeLastModified, m_TimeLastModified, m_bOverwriteMUICultures, m_bMUIEnabled, m_strAlternateMUICultures, m_uiVersion, m_clientTag, m_designPackageId, m_lFlags2, out var nCollationLCID);
			m_webVersion++;
			RegionalSettings.SetCollationLCID(nCollationLCID);
			RegionalSettings.IsDirty = false;
			m_bIsDirty = false;
			if (m_bThemedCSSFolderUrlChanged)
			{
				PushDownThemedCSSFolderUrlToAppWebs();
				m_bThemedCSSFolderUrlChanged = false;
			}
			if (m_masterUrlChanged)
			{
				m_masterUrlChanged = false;
				ClearMasterCssUrlCache();
				ClearMasterCssCaches();
			}
			WriteAuditLogsForUpdate();
			membersCanShareChanged = false;
			membersCanShareOldValue = null;
		}
		if (m_bNameChanged || m_bSvrUrlChanged)
		{
			StorePath val = SPResourcePath.ToStorePath(m_strServerRelativeUrl);
			try
			{
				val = ((!m_bNameChanged) ? Request.RenameWeb(SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(m_strServerRelativeUrl)) : Request.RenameWeb(SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(m_strName))));
			}
			finally
			{
				m_strServerRelativeUrl = SPResourcePath.FromDecodedUrl(val.strPath);
			}
			m_strDefaultUrl = Site.Protocol + "//" + Site.HostName + ":" + Site.Port + SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl);
			m_bNameChanged = false;
			m_bSvrUrlChanged = false;
			Invalidate();
		}
		if (m_TitleResource != null)
		{
			m_TitleResource.UpdateInternal();
		}
		if (m_DescriptionResource != null)
		{
			m_DescriptionResource.UpdateInternal();
		}
	}

	private void WriteAuditLogsForUpdate()
	{
		if (membersCanShareChanged && SPAuditLog.Enabled)
		{
			List<ModifiedProperty> list = new List<ModifiedProperty>();
			ModifiedProperty modifiedProperty = new ModifiedProperty();
			modifiedProperty.Name = "MembersCanShare";
			modifiedProperty.OldValue = membersCanShareOldValue.Value.ToString();
			modifiedProperty.NewValue = (!membersCanShareOldValue.Value).ToString();
			list.Add(modifiedProperty);
			WriteAuditLog(SharePointAuditOperation.WebMembersCanShareModified, list);
		}
	}

	private void WriteAuditLog(SharePointAuditOperation auditOperation, List<ModifiedProperty> modifiedProperties)
	{
		SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
		sharePointAuditRecord.Operation = auditOperation.ToString();
		sharePointAuditRecord.ItemType = ItemType.Web.ToString();
		sharePointAuditRecord.ObjectId = Url.ToString();
		if (Site != null)
		{
			sharePointAuditRecord.Site = Site.SiteId;
		}
		sharePointAuditRecord.SetUserProperties(this);
		sharePointAuditRecord.ModifiedProperties = modifiedProperties;
		Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
		if (Site != null)
		{
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, Site.ContentDatabaseId.ToString()));
		}
		SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
	}

	internal void UpdatePropertiesOnImport()
	{
		if (m_htProperties != null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
			Request.SetWebMetainfo(Url, (WebPropertyBagUpdateFlags)0, m_PropertyArray);
		}
	}

	private StringDictionary GetProperties()
	{
		StringDictionary stringDictionary = new StringDictionary();
		if (m_PropertyArray == null)
		{
			m_PropertyArray = Request.GetWebMetainfo(Url);
		}
		object[,] array = (object[,])m_PropertyArray;
		int upperBound = array.GetUpperBound(1);
		for (int i = 0; i <= upperBound; i++)
		{
			string text = (string)array[0, i];
			object obj = array[1, i];
			int num = (int)array[2, i];
			if ((num == 1 || (num == 0 && obj != null && obj.GetType() == typeof(string))) && text.ToLower(CultureInfo.InvariantCulture) == text)
			{
				stringDictionary.Add(text, (string)obj);
			}
		}
		return stringDictionary;
	}

	private void UpdateProperties(StringDictionary data)
	{
		object[,] array = new object[3, data.Count];
		int num = 0;
		IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)data.GetEnumerator();
		while (dictionaryEnumerator.MoveNext())
		{
			array[0, num] = dictionaryEnumerator.Key;
			array[1, num] = dictionaryEnumerator.Value;
			array[2, num] = 1;
			num++;
		}
		Request.SetWebMetainfo(Url, (WebPropertyBagUpdateFlags)0, array);
		m_PropertyArray = null;
		m_htProperties = null;
	}

	public string GetFileAsString(string url)
	{
		string pbstrContent = null;
		string serverRelativeUrlFromUrl = GetServerRelativeUrlFromUrl(url);
		Request.GetFile(serverRelativeUrlFromUrl, out pbstrContent, out var _, out var _);
		return pbstrContent;
	}

	internal void GetFileAndModifiedDateLevelAsString(string url, out string strFile, out DateTime modifiedTime, out byte level)
	{
		Request.GetFile(url, out strFile, out modifiedTime, out level);
	}

	internal void GetFileAndFpMetaInfoAsString(string webRelativeUrl, out string strFile, out string strMetaInfo)
	{
		strFile = null;
		strMetaInfo = null;
		try
		{
			Request.GetFileAndFpMetaInfo(Url, webRelativeUrl, out strFile, out strMetaInfo);
		}
		catch (FileNotFoundException inner)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("FileUnavailable"), inner);
		}
	}

	internal Uri GetFullUrlFromUrl(string fullOrRelativeUrl)
	{
		return GetFullUrlFromUrl(fullOrRelativeUrl, includeQueryString: true, canonicalizeUrl: true);
	}

	internal Uri GetFullUrlFromUrl(string fullOrRelativeUrl, bool includeQueryString, bool canonicalizeUrl)
	{
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString, canonicalizeUrl);
		StringBuilder stringBuilder = new StringBuilder(Url, 200);
		if (webRelativeUrlFromUrl.Length > 0)
		{
			stringBuilder.Append("/");
			stringBuilder.Append(webRelativeUrlFromUrl);
		}
		return new Uri(stringBuilder.ToString());
	}

	internal Uri GetFullUrlFromUrl(SPResourcePath fullOrRelativeUrl, bool includeQueryString, bool canonicalize)
	{
		SPResourcePath webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString, canonicalize);
		StringBuilder stringBuilder = new StringBuilder(Url, 200);
		if (webRelativeUrlFromUrl.DecodedUrl.Length > 0)
		{
			stringBuilder.Append("/");
			stringBuilder.Append(webRelativeUrlFromUrl.DecodedUrl);
		}
		SPResourcePath path = SPResourcePath.FromDecodedUrl(stringBuilder.ToString());
		return SPResourcePath.ToUri(path);
	}

	public string GetServerRelativeUrlFromUrl(string fullOrRelativeUrl)
	{
		return GetServerRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString: true, canonicalizeUrl: true);
	}

	internal string GetServerRelativeUrlFromUrl(Uri fullUrl, bool includeQueryString)
	{
		if (null == fullUrl)
		{
			throw new ArgumentNullException("fullUrl");
		}
		if (!includeQueryString)
		{
			fullUrl = Microsoft.SharePoint.WebPartPages.Utility.StripQueryString(fullUrl);
		}
		return GetServerRelativeUrlFromUrl(fullUrl.ToString(), includeQueryString: true, canonicalizeUrl: false);
	}

	internal SPResourcePath GetServerRelativeUrlFromUrl(SPResourcePath fullOrRelativePath)
	{
		return GetServerRelativeUrlFromUrl(fullOrRelativePath, includeQueryString: true, canonicalizeUrl: true);
	}

	public SPResourcePath GetServerRelativePathFromPath(SPResourcePath fullOrRelativePath)
	{
		return GetServerRelativeUrlFromUrl(fullOrRelativePath, includeQueryString: true, canonicalizeUrl: false);
	}

	internal SPResourcePath GetServerRelativeUrlFromUrl(SPResourcePath fullOrRelativePath, bool includeQueryString, bool canonicalizeUrl)
	{
		if (null == fullOrRelativePath)
		{
			throw new ArgumentNullException("fullOrRelativePath");
		}
		CheckResourcePathCanonicalizationSettings(includeQueryString, canonicalizeUrl);
		return SPResourcePath.FromDecodedUrl(GetServerRelativeUrlFromUrl(fullOrRelativePath.DecodedUrl, includeQueryString, canonicalizeUrl));
	}

	[SubsetCallableIncludeInternalMember]
	internal string GetServerRelativeUrlFromUrl(string fullOrRelativeUrl, bool includeQueryString, bool canonicalizeUrl)
	{
		ULS.SendTraceTag(1731424613u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetServerRelativeUrlFromUrl(" + fullOrRelativeUrl + "," + includeQueryString + "," + canonicalizeUrl + ")");
		if (fullOrRelativeUrl == null)
		{
			throw new ArgumentNullException();
		}
		if (canonicalizeUrl || !includeQueryString)
		{
			fullOrRelativeUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(fullOrRelativeUrl, includeQueryString);
			canonicalizeUrl = false;
			includeQueryString = true;
		}
		if (fullOrRelativeUrl.StartsWith("/") && ServerRelativeUrl.Length > 0)
		{
			return fullOrRelativeUrl;
		}
		UriScheme uriScheme = GetUriScheme(fullOrRelativeUrl);
		if (uriScheme == UriScheme.Http || uriScheme == UriScheme.Https)
		{
			ULS.SendTraceTag(1731424614u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Url starts with http or https");
			if (uriScheme == UriScheme.Http && fullOrRelativeUrl.Contains(":80/"))
			{
				fullOrRelativeUrl = fullOrRelativeUrl.Remove(fullOrRelativeUrl.IndexOf(":80/"), ":80/".Length - 1);
			}
			else if (uriScheme == UriScheme.Https && fullOrRelativeUrl.Contains(":443/"))
			{
				fullOrRelativeUrl = fullOrRelativeUrl.Remove(fullOrRelativeUrl.IndexOf(":443/"), ":443/".Length - 1);
			}
			ULS.SendTraceTag(1731424615u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "fullOrRelativeUrl = " + fullOrRelativeUrl);
			ULS.SendTraceTag(1731424616u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site.Url = {0}. SPWeb.Url = {1}", Site.Url, Url);
			bool flag = false;
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(fullOrRelativeUrl, Site.Url) || (fullOrRelativeUrl.Length > Site.Url.Length && '/' != fullOrRelativeUrl[Site.Url.Length]))
			{
				ULS.SendTraceTag(19162697u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Checking for alternate urls for normalization");
				using (SPSite sPSite = new SPSite(fullOrRelativeUrl))
				{
					if (sPSite.ID != Site.ID)
					{
						throw new ArgumentException();
					}
					UriBuilder uriBuilder = new UriBuilder(new Uri(fullOrRelativeUrl));
					uriBuilder.Scheme = sPSite.Protocol.TrimEnd(':');
					uriBuilder.Host = sPSite.HostName;
					uriBuilder.Port = sPSite.Port;
					fullOrRelativeUrl = uriBuilder.Uri.ToString();
				}
				flag = Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(fullOrRelativeUrl, Site.Url);
			}
			else
			{
				ULS.SendTraceTag(1731424618u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "url is in site");
				flag = true;
			}
			if (!flag && IsAppWeb && Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(fullOrRelativeUrl, Url))
			{
				ULS.SendTraceTag(1713178u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "This SPWeb is an app web and the fullOrRelativeUrl and SPWeb.Url have equivalency");
				flag = true;
			}
			if (flag)
			{
				return SPUtilityInternal.GetServerRelUrlFromFullUrl(fullOrRelativeUrl);
			}
			throw new ArgumentException();
		}
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString, canonicalizeUrl);
		string serverRelativeUrl = ServerRelativeUrl;
		StringBuilder stringBuilder = new StringBuilder(serverRelativeUrl, 200);
		if (webRelativeUrlFromUrl.Length > 0)
		{
			if (!serverRelativeUrl.EndsWith("/"))
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append(webRelativeUrlFromUrl);
		}
		ULS.SendTraceTag(1731424619u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "RelativeUrl = " + stringBuilder.ToString());
		return stringBuilder.ToString();
	}

	internal string GetWebRelativeUrlFromUrl(string strUrl)
	{
		return GetWebRelativeUrlFromUrl(strUrl, includeQueryString: true, canonicalizeUrl: true);
	}

	private static UriScheme GetUriScheme(string strUrl)
	{
		ULS.SendTraceTag(1731424620u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetUriScheme(" + strUrl + ")");
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, "/"))
		{
			return UriScheme.ServerRelative;
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, "http:"))
		{
			return UriScheme.Http;
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, "https:"))
		{
			return UriScheme.Https;
		}
		return UriScheme.Unknown;
	}

	internal SPResourcePath GetWebRelativeUrlFromUrl(SPResourcePath url, bool includeQueryString, bool canonicalizeUrl)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		CheckResourcePathCanonicalizationSettings(includeQueryString, canonicalizeUrl);
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(url.DecodedUrl, includeQueryString, canonicalizeUrl);
		return SPResourcePath.FromDecodedUrl(webRelativeUrlFromUrl);
	}

	internal string GetWebRelativeUrlFromUrl(string strUrl, bool includeQueryString, bool canonicalizeUrl)
	{
		bool isFullUrl = false;
		if (strUrl == null)
		{
			throw new ArgumentNullException("strUrl");
		}
		if (strUrl.Length == 0)
		{
			return strUrl;
		}
		if (canonicalizeUrl || !includeQueryString)
		{
			strUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString, out isFullUrl);
			canonicalizeUrl = false;
			includeQueryString = true;
		}
		UriScheme uriScheme = GetUriScheme(strUrl);
		string text;
		switch (uriScheme)
		{
		case UriScheme.ServerRelative:
		{
			string serverRelativeUrl = ServerRelativeUrl;
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, serverRelativeUrl))
			{
				throw new ArgumentException("Server relative urls must start with SPWeb.ServerRelativeUrl");
			}
			text = strUrl.Substring(serverRelativeUrl.Length);
			if (text.Length > 0 && text[0] == '/')
			{
				text = text.Substring(1);
			}
			break;
		}
		case UriScheme.Http:
		case UriScheme.Https:
		{
			if (uriScheme == UriScheme.Http && strUrl.Contains(":80/"))
			{
				strUrl = strUrl.Remove(strUrl.IndexOf(":80/"), ":80/".Length - 1);
			}
			else if (uriScheme == UriScheme.Https && strUrl.Contains(":443/"))
			{
				strUrl = strUrl.Remove(strUrl.IndexOf(":443/"), ":443/".Length - 1);
			}
			bool flag2 = false;
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, Url))
			{
				using (SPSite sPSite = new SPSite(strUrl))
				{
					if (sPSite.ID != Site.ID)
					{
						throw new ArgumentException("SiteId mismatch");
					}
					UriBuilder uriBuilder = new UriBuilder(new Uri(strUrl));
					uriBuilder.Scheme = sPSite.Protocol.TrimEnd(':');
					uriBuilder.Host = sPSite.HostName;
					uriBuilder.Port = sPSite.Port;
					strUrl = uriBuilder.Uri.ToString();
				}
				flag2 = Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, Url);
			}
			else
			{
				flag2 = true;
			}
			if (flag2)
			{
				text = strUrl.Substring(Url.Length);
				if (text.Length > 0 && text[0] == '/')
				{
					text = text.Substring(1);
				}
				break;
			}
			throw new ArgumentException("URL is not for this web");
		}
		default:
			if (!strUrl.StartsWith("_"))
			{
				bool flag = true;
				try
				{
					if (isFullUrl || (-1 != strUrl.IndexOf(':') && null != new Uri(strUrl)))
					{
						flag = false;
					}
				}
				catch
				{
				}
				if (!flag)
				{
					throw new ArgumentException("URL is not web relative");
				}
			}
			text = strUrl;
			break;
		}
		return text;
	}

	[PoundPercentUnsafe(ID = "e98e120e-ae73-409c-a83a-c47fb88f273a", AlternateNotImplemented = false)]
	internal string GetWebRelativeUrl(string strUrl, SPFolder folder, bool includeQueryString, bool canonicalizeUrl)
	{
		if (strUrl == null)
		{
			throw new ArgumentException();
		}
		if (strUrl.Length == 0)
		{
			return strUrl;
		}
		int num = strUrl.IndexOf('/');
		if (num >= 0)
		{
			return GetWebRelativeUrlFromUrl(strUrl, includeQueryString, canonicalizeUrl);
		}
		if (canonicalizeUrl || !includeQueryString)
		{
			strUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString);
		}
		if (folder.Url != "")
		{
			StringBuilder stringBuilder = new StringBuilder(folder.Url);
			stringBuilder.Append("/");
			stringBuilder.Append(strUrl);
			return stringBuilder.ToString();
		}
		return strUrl;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "e98e120e-ae73-409c-a83a-c47fb88f273a" })]
	internal SPResourcePath GetWebRelativeUrl(SPResourcePath path, SPFolder folder, bool includeQueryString, bool canonicalizeUrl)
	{
		CheckResourcePathCanonicalizationSettings(includeQueryString, canonicalizeUrl);
		return SPResourcePath.FromDecodedUrl(GetWebRelativeUrl(SPResourcePath.GetDecodedUrlOrDefault(path), folder, includeQueryString, canonicalizeUrl));
	}

	private void CheckResourcePathCanonicalizationSettings(bool includeQueryString, bool canonicalizeUrl)
	{
		if ((!includeQueryString || canonicalizeUrl) && SPFarm.CheckFlag((ServerDebugFlags)25070))
		{
			ULS.SendTraceTag(19666201u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Incorrect canonicalization of SPResourcePath [CallStack:{0}]", Environment.StackTrace);
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[PoundPercentUnsafe(Message = "Use GetViewFromPath(SPResourcePath) instead", ID = "59f531af-e4e2-42eb-88c3-7abb7da53f8d")]
	public SPView GetViewFromUrl(string listUrl)
	{
		SPResourcePath listPath = SPResourcePath.FromLegacyUrl(listUrl);
		return GetViewFromPath(listPath);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	public SPView GetViewFromPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath listPath)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath serverRelativeUrlFromUrl = GetServerRelativeUrlFromUrl(listPath, includeQueryString: true, canonicalizeUrl: false);
		Request.MapUrlToListAndView(SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(serverRelativeUrlFromUrl), out var pgListId, out var pgViewId);
		SPList sPList = Lists[pgListId];
		return sPList.GetView(pgViewId);
	}

	[PoundPercentUnsafe(Message = "Use GetListFromWebPartPagePath(SPResourcePath) instead", AlternateNotImplemented = true, ID = "dcea1e5e-09b1-4a73-9abe-c1872042a1cf")]
	public SPList GetListFromUrl(string pageUrl)
	{
		return GetListFromWebPartPageUrl(pageUrl);
	}

	[PoundPercentUnsafe(Message = "Use GetListFromWebPartPagePath(SPResourcePath) instead", AlternateNotImplemented = true, ID = "1f1dff2c-93e3-4a1d-b4fa-085fb0fbc3cb")]
	public SPList GetListFromWebPartPageUrl(string pageUrl)
	{
		SPResourcePath pagePath = SPResourcePath.FromLegacyUrl(pageUrl);
		return GetListFromWebPartPagePath(pagePath);
	}

	public SPList GetListFromWebPartPagePath(SPResourcePath pagePath)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		SPResourcePath serverRelativeUrlFromUrl = GetServerRelativeUrlFromUrl(pagePath, includeQueryString: true, canonicalizeUrl: false);
		Request.MapUrlToListAndView(SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(serverRelativeUrlFromUrl), out var pgListId, out var _);
		return Lists[pgListId];
	}

	[ClientCallableMethod(Name = "GetFileByServerRelativeUrl", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read, ReturnObjectIdentity = true)]
	[PoundPercentUnsafe(Message = "Use GetFileByServerRelativePath(SPResourcePath path) instead", ID = "ee14edf0-feaf-4f22-b2ad-b9648e61a08c")]
	internal SPFile GetFileByServerRelativeUrl_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serverRelativeUrl)
	{
		if (serverRelativeUrl == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("serverRelativeUrl");
		}
		if (!serverRelativeUrl.StartsWith("/", StringComparison.Ordinal))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("serverRelativeUrl");
		}
		SPFile file = GetFile(serverRelativeUrl);
		if (RESTfulOperationContext.Current != null && file != null && !file.Exists)
		{
			throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", serverRelativeUrl), -2130575338);
		}
		return file;
	}

	[ClientCallableMethod(Name = "GetFileByServerRelativePath", IsBeta = true, OperationType = OperationType.Read)]
	internal SPFile GetFileByServerRelativePath_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath serverRelativePath)
	{
		if (serverRelativePath == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("serverRelativePath");
		}
		if (serverRelativePath.DecodedUrl == null || !serverRelativePath.DecodedUrl.StartsWith("/", StringComparison.Ordinal))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("serverRelativePath");
		}
		SPFile file = GetFile(serverRelativePath);
		if (RESTfulOperationContext.Current != null && file != null && !file.Exists)
		{
			throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", serverRelativePath.DecodedUrl), -2130575338);
		}
		return file;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FileNotFoundException), Condition = "Web cannot be found in the given URL", ErrorCode = 0)]
	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static List<SPDocumentLibraryInformation> GetDocumentLibraries([ClientCallableConstraint(FixedId = "protocoltype", Type = ClientCallableConstraintType.Custom, Value = "It MUST start with \"http://\" or \"https://\"")][ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)] string webFullUrl)
	{
		return GetDocumentLibraries(webFullUrl, includeMediaLibraries: false, includePageLibraries: false);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FileNotFoundException), Condition = "Web cannot be found in the given URL", ErrorCode = 0)]
	[ClientCallableMethod(OperationType = OperationType.Read)]
	internal static List<SPDocumentLibraryInformation> GetDocumentAndMediaLibraries([ClientCallableConstraint(FixedId = "protocoltype", Type = ClientCallableConstraintType.Custom, Value = "It MUST start with \"http://\" or \"https://\"")][ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)] string webFullUrl, bool includePageLibraries)
	{
		return GetDocumentLibraries(webFullUrl, includeMediaLibraries: true, includePageLibraries);
	}

	private static List<SPDocumentLibraryInformation> GetDocumentLibraries(string webFullUrl, bool includeMediaLibraries, bool includePageLibraries)
	{
		if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(4257367u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There is no context site");
			throw new InvalidOperationException();
		}
		List<SPDocumentLibraryInformation> list = new List<SPDocumentLibraryInformation>();
		using (SPSite sPSite = new SPSite(new Uri(webFullUrl, UriKind.Absolute).OriginalString))
		{
			if ((SPContext.Current.Site.SiteSubscription != null || sPSite.SiteSubscription != null) && !SPAppContextSite.InSameSubscription(SPContext.Current.Site, sPSite))
			{
				ULS.SendTraceTag(4257368u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The site for \"{0}\" is not in same subscription as context site", webFullUrl);
				throw new UnauthorizedAccessException();
			}
			using SPWeb sPWeb = sPSite.OpenWeb(SPUtilityInternal.GetServerRelUrlFromFullUrl(webFullUrl));
			string text = sPWeb.ServerRelativeUrl;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			SPListCollection sPListCollection = new SPListCollection(sPWeb, SPBaseType.DocumentLibrary);
			sPListCollection.IncludeRootFolder = true;
			foreach (SPList item2 in sPListCollection)
			{
				if (item2 is SPDocumentLibrary && ShouldIncludeListInGetDocumentLibrariesByTemplate(item2, text, includeMediaLibraries, includePageLibraries) && !item2.IsPrivate && !item2.IsCatalog_Client && !item2.RootFolderUrl.Equals(text + "FormServerTemplates", StringComparison.OrdinalIgnoreCase))
				{
					string fullUrl = Microsoft.SharePoint.Utilities.SPUtility.GetFullUrl(sPSite, item2.RootFolderUrl);
					SPDocumentLibraryInformation item = new SPDocumentLibraryInformation(item2.Title, fullUrl, item2.RootFolderUrl, item2.InternalName, item2.LastItemModifiedDate, SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(sPWeb, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(item2.LastItemModifiedDate), bIncludeTime: true));
					list.Add(item);
				}
			}
		}
		ULS.SendTraceTag(4257369u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPWeb.GetDocumentLibraries returned {0} libraries.", list.Count);
		return list;
	}

	private static bool ShouldIncludeListInGetDocumentLibrariesByTemplate(SPList list, string strWebSvrRelUrl, bool includeMediaLibraries, bool includePageLibraries)
	{
		if (!includeMediaLibraries && !includePageLibraries)
		{
			if (list.BaseTemplate == SPListTemplateType.DocumentLibrary && !(list is SPPictureLibrary) && !IsSiteAssetsLibrary(strWebSvrRelUrl, list))
			{
				return !list.IsApplicationList;
			}
			return false;
		}
		HashSet<SPListTemplateType> hashSet = null;
		hashSet = ((includeMediaLibraries && includePageLibraries) ? s_mediaAndPageLibraryTemplates : ((!includeMediaLibraries) ? s_pageLibraryTemplates : s_mediaLibraryTemplates));
		return hashSet.Contains(list.BaseTemplate);
	}

	private static bool IsSiteAssetsLibrary(string strWebSvrRelUrl, SPList list)
	{
		return list.RootFolderUrl.Equals(strWebSvrRelUrl + "SiteAssets", StringComparison.OrdinalIgnoreCase);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal static SPDocumentLibraryInformation DefaultDocumentLibraryUrl(string webUrl)
	{
		if (SPKillSwitch.IsActivated(DefaultDocumenLibraryAPIKillSwitch, "11/26/2017", "Default Document Library Url API"))
		{
			return null;
		}
		_ = DateTime.UtcNow;
		try
		{
			ULS.SendTraceTag(25778249u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.DefaultDocumentLibraryUrl: Getting default doclib Url for: {0}", webUrl);
			if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
			{
				ULS.SendTraceTag(25778250u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There is no context site");
				throw new InvalidOperationException();
			}
			string key = SPRemoteWeb.GenerateCacheKey(webUrl);
			SPWeb sPWeb = SPContext.Current.GetCachedWeb(key);
			if (sPWeb == null)
			{
				SPSite sPSite = new SPSite(webUrl);
				if (SPContext.Current.Site != null)
				{
					SPSiteSubscription.AreSubscriptionsCompatible(SPContext.Current.Site, sPSite, bThrowIfNotCompatible: true);
				}
				sPWeb = sPSite.OpenWeb();
				SPContext.Current.CacheWeb(key, sPWeb);
				SPContext.Current.RegisterForDisposal(sPSite);
			}
			SPList sPList = sPWeb.DefaultDocumentLibrary();
			if (sPList != null)
			{
				return new SPDocumentLibraryInformation(sPList.Title, null, sPList.RootFolder.ServerRelativeUrl, null, sPList.LastItemModifiedDate, null);
			}
			return null;
		}
		catch (Exception arg)
		{
			string output = $"SPWeb.DefaultDocumentLibraryUrl: Unhandled exception: {arg}";
			ULS.SendTraceTag(25778251u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPList DefaultDocumentLibrary()
	{
		if (WebTemplateId == 21)
		{
			SPListCollection listsOfType = GetListsOfType(SPBaseType.DocumentLibrary);
			foreach (SPList item in listsOfType)
			{
				if (item.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					return item;
				}
			}
			ULS.SendTraceTag(7741855u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Default document library for MySite {0} is not found.", Name);
			throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", -2130575340));
		}
		return TryGetDefaultDocumentLibrary();
	}

	private SPList TryGetDefaultDocumentLibrary()
	{
		try
		{
			return GetDefaultDocumentLibraryByUrl(this, "shareddocuments_Folder");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7741856u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Default Document Library, {0}, not found, fall back to {1}.; Exception: {2}", "shareddocuments_Folder", "documents_Folder", ex.ToString());
			try
			{
				return GetDefaultDocumentLibraryByUrl(this, "documents_Folder");
			}
			catch (Exception ex2)
			{
				bool flag = false;
				if ((!SPKillSwitch.IsActivated(UseTemplateCheckKillSwitchId, "01/05/2018", "Use template check instead of group id")) ? (Site.GroupId != Guid.Empty) : (WebTemplateId == 64 || WebTemplateId == 68))
				{
					ULS.SendTraceTag(7741857u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No default Document Library found, falling back to federated directory; exception: {0}", ex2.ToString());
					return GetGroupsDefaultLibraryFromFederatedDirectory();
				}
				ULS.SendTraceTag(7935819u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No default Document Library found. Exception : {0}", ex2.ToString());
				SPException ex3 = new SPException(SPResource.GetString("FileNotFoundExceptionMessage"));
				ex3.Data.Add("SPResourceString", "FileNotFound");
				throw ex3;
			}
		}
	}

	private SPList GetGroupsDefaultLibraryFromFederatedDirectory()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		try
		{
			Guid groupId = Site.GroupId;
			if (groupId != Guid.Empty)
			{
				DirectorySession val = new DirectorySession();
				GroupRequestSchema val2 = new GroupRequestSchema();
				((RequestSchema)val2).Resources.Add(Group.BuiltInSchema.Resources.DocumentsUrl);
				Group val3 = val.GetGroup(groupId, val2);
				return GetList(val3.DocumentsUrl);
			}
			ULS.SendTraceTag(7935818u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GroupId property is null");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8226327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Federated directory call to get group documents failed; exception: {0}", ex.ToString());
		}
		throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage"));
	}

	[PoundPercentUnsafe(ID = "241c7c75-a8f6-4047-8e58-3a3ec502a599", AlternateNotImplemented = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
	private static SPList GetDefaultDocumentLibraryByUrl(SPWeb web, string urlResId)
	{
		string localizedString = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:core," + urlResId, "core", web.Language);
		SPList list = web.GetList(GetServerRelativeUrlForDefaultDocumentLibrary(web, localizedString));
		if (list.BaseType != SPBaseType.DocumentLibrary)
		{
			ULS.SendTraceTag(7741858u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Default Document Library with url={0} should be a document library, but it is not: {1}.", localizedString, list);
			throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound"), localizedString);
		}
		return list;
	}

	private static string GetServerRelativeUrlForDefaultDocumentLibrary(SPWeb web, string docLibUrl)
	{
		if (web.ServerRelativeUrl == "/")
		{
			return "/" + docLibUrl;
		}
		return SPUrlUtility.CombineUrl(web.ServerRelativeUrl, docLibUrl);
	}

	[PoundPercentUnsafe("Use GetFile(SPResourcePath path) instead", "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", ID = "7d5fd35b-7c0d-4121-9d09-2cd1edf40089")]
	public SPFile GetFile(string strUrl)
	{
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(strUrl);
		if (strUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		return new SPFile(this, webRelativeUrlFromUrl);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPFile GetFile(SPResourcePath path)
	{
		SPResourcePath webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(path, includeQueryString: true, canonicalizeUrl: false);
		if (webRelativeUrlFromUrl.DecodedUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		return new SPFile(this, webRelativeUrlFromUrl);
	}

	private SPFile GetFileFromThisOrRootWeb(SPResourcePath path)
	{
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			return null;
		}
		SPFile result = null;
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(SPResourcePath.ToDecodedUrl(path), ServerRelativeUrl))
		{
			try
			{
				result = GetFile(path);
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		else if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(SPResourcePath.ToDecodedUrl(path), Site.ServerRelativeUrl))
		{
			try
			{
				result = Site.RootWeb.GetFile(path);
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		return result;
	}

	[PoundPercentUnsafe(ID = "e8274c37-3af1-417d-b58b-6361ee6652e9", Message = "Use GetFileFromWeb(SPResourcePath) instead")]
	internal SPFile GetFileFromWeb(string strUrl)
	{
		if (string.IsNullOrEmpty(strUrl))
		{
			return null;
		}
		SPFile result = null;
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, ServerRelativeUrl))
		{
			try
			{
				result = GetFile(strUrl);
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		else
		{
			try
			{
				SPWeb sPWeb = Site.OpenWeb(strUrl, requireExactUrl: false);
				if (sPWeb.Exists)
				{
					result = sPWeb.GetFile(strUrl);
				}
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		return result;
	}

	internal SPFile GetFileFromWeb(SPResourcePath path)
	{
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			return null;
		}
		SPFile result = null;
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(path.DecodedUrl, ServerRelativePath.DecodedUrl))
		{
			try
			{
				result = GetFile(path);
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		else
		{
			try
			{
				SPWeb sPWeb = Site.OpenWeb(path, requireExactUrl: false);
				if (sPWeb.Exists)
				{
					result = sPWeb.GetFile(path);
				}
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		return result;
	}

	[PoundPercentUnsafe(Message = "Use GetFile(SPResourcePath strUrl, byte iLevel) instead", ID = "ae63933e-4d98-4537-848c-0a143392dcf6")]
	internal SPFile GetFile(string strUrl, byte iLevel)
	{
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(strUrl);
		if (webRelativeUrlFromUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		return new SPFile(this, webRelativeUrlFromUrl, iLevel);
	}

	internal SPFile GetFile(SPResourcePath strUrl, byte iLevel)
	{
		SPResourcePath webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(strUrl, includeQueryString: true, canonicalizeUrl: false);
		if (webRelativeUrlFromUrl == null || webRelativeUrlFromUrl.DecodedUrl.Length == 0)
		{
			throw new ArgumentException();
		}
		return new SPFile(this, webRelativeUrlFromUrl, iLevel);
	}

	[ClientCallableMethod(Name = "GetFileById", OperationType = OperationType.Read)]
	public SPFile GetFile([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid uniqueId)
	{
		return new SPFile(this, uniqueId);
	}

	[ClientCallableMethod(Name = "GetFolderById", OperationType = OperationType.Read)]
	public SPFolder GetFolder([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid uniqueId)
	{
		return new SPFolder(this, uniqueId);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPFile GetFileByLinkingUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string linkingUrl)
	{
		if (linkingUrl == null)
		{
			throw new ArgumentNullException("linkingUrl");
		}
		Guid uniqueIdFromLinkingUrl = Microsoft.SharePoint.Utilities.SPUtility.GetUniqueIdFromLinkingUrl(linkingUrl);
		if (uniqueIdFromLinkingUrl == Guid.Empty)
		{
			throw new FormatException();
		}
		return GetFile(uniqueIdFromLinkingUrl);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public SPFile GetFileByGuestUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl)
	{
		return GetFileByGuestUrl(guestUrl, ensureAccess: false);
	}

	[ClientCallableMethod(Name = "GetFileByGuestUrlEnsureAccess", IsBeta = true, OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public SPFile GetFileByGuestUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, bool ensureAccess)
	{
		SharingLinkAccessRequest sharingLinkAccessRequest = new SharingLinkAccessRequest();
		sharingLinkAccessRequest.EnsureAccess = ensureAccess;
		sharingLinkAccessRequest.Password = null;
		SharingLinkAccessRequest requestSettings = sharingLinkAccessRequest;
		return GetFileByGuestUrlExtended(guestUrl, requestSettings);
	}

	[ClientCallableMethod(Name = "GetFileByGuestUrlExtended", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
	internal SPFile GetFileByGuestUrlExtended([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, SharingLinkAccessRequest requestSettings)
	{
		if (guestUrl == null)
		{
			throw new ArgumentNullException("guestUrl");
		}
		bool flag = requestSettings?.EnsureAccess ?? false;
		string password = requestSettings?.Password;
		ULS.SendTraceTag(20820125u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetFileByGuestUrl: Looking up file for Url: {0}", guestUrl);
		Uri url = new Uri(SPHttpUtility.UrlPathEncode(guestUrl, allowHashParameter: false));
		Uri uri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(url);
		guestUrl = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
		Guid guid = Guid.Empty;
		using (SPSharingLinkHandler sPSharingLinkHandler = SPSharingLinkHandler.Create(new Uri(guestUrl), this))
		{
			if (!sPSharingLinkHandler.IsShareByLinkRequest)
			{
				throw new FormatException(SPResource.GetString("ShareByLink_WrongLinkType"));
			}
			guid = sPSharingLinkHandler.LinkTargetParam.UniqueId;
			if (guid == Guid.Empty)
			{
				throw new FormatException(SPResource.GetString("ShareByLink_ParseError"));
			}
			if (SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobABTestFlightEnabled())
			{
				try
				{
					SPSharingRemindEmailHelper.ProcessRemindSharingEmailIfNecessary(new Uri(guestUrl), sPSharingLinkHandler.ShareId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36234388u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Exeception happened in ProcessRemindSharingEmailIfNecessary. Exception: {0}", ex.ToString());
				}
			}
			if (flag)
			{
				SPShareByLinkHandlerExtendedParameters sPShareByLinkHandlerExtendedParameters = new SPShareByLinkHandlerExtendedParameters();
				sPShareByLinkHandlerExtendedParameters.Password = password;
				SPShareByLinkHandlerExtendedParameters extendedParameters = sPShareByLinkHandlerExtendedParameters;
				if (!sPSharingLinkHandler.ValidateForRedirect(extendedParameters))
				{
					if (SPKillSwitch.IsActivated(ImproveSharingLinkHandlerErrorHandlingKillswitchId, "2/2/2018", "Sharing_ImproveSharingLinkHandlerErrorHandling"))
					{
						if (sPSharingLinkHandler.Error == SPSharingLinkHandler.ErrorReason.InvalidPassword)
						{
							ULS.SendTraceTag(23634272u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFileByGuestUrl: Invalid password supplied for guest access.");
							throw new SPException(SPResource.GetString("ShareByLink_InvalidPassword"), -2130575130);
						}
						ULS.SendTraceTag(17408856u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFileByGuestUrl: Invalid URL for guest access, file doesn't exist or it was unshared.");
						throw new FormatException(SPResource.GetString("ShareByLink_InvalidToken"));
					}
					HandleSharingLinkHandlerErrorCodes(sPSharingLinkHandler);
				}
				if (sPSharingLinkHandler.LinkTargetParam.IsFolder)
				{
					ULS.SendTraceTag(17408857u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFileByGuestUrl: URL is for a folder.");
					throw new FormatException(SPResource.GetString("ShareByLink_WrongObjectType"));
				}
				if (!sPSharingLinkHandler.EnsureCurrentUserAccessToItem(out var userAddedToLinkGroup))
				{
					ULS.SendTraceTag(17408858u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPWeb.GetFileByGuestUrl: Cannot give permissions to current user.");
				}
				else if (userAddedToLinkGroup)
				{
					Invalidate();
				}
			}
		}
		return GetFile(guid);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	public SPFile GetFileByWOPIFrameUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string wopiFrameUrl)
	{
		if (wopiFrameUrl == null)
		{
			throw new ArgumentNullException("wopiFrameUrl");
		}
		NameValueCollection paramsFromUrlString = Microsoft.SharePoint.Utilities.SPUtility.GetParamsFromUrlString(wopiFrameUrl);
		if (paramsFromUrlString == null)
		{
			throw new FormatException();
		}
		string text = paramsFromUrlString["sourcedoc"];
		if (string.IsNullOrEmpty(text))
		{
			throw new FormatException();
		}
		SPResourcePath path = SPWOPIHost.ProcessItemUrl(this, text, SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash));
		return GetFile(path);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
	public SPFile GetFileByUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string fileUrl)
	{
		if (fileUrl == null)
		{
			throw new ArgumentNullException("fileUrl");
		}
		if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var _))
		{
			Uri url = new Uri(SPHttpUtility.UrlPathEncode(fileUrl, allowHashParameter: false));
			Uri uri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(url);
			if (SPKillSwitch.IsActivated(RemoveQueryParameterCheckInCanonicalUrlKillswitch, "01/02/2017", "Do not check query paramter count in canonical url."))
			{
				uri = Microsoft.SharePoint.Utilities.SPUtility.RemoveQueryParameter(uri, "csf");
			}
			fileUrl = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
		}
		switch (SPFile.GetFileUrlType(fileUrl))
		{
		case SPFileUrlType.Linking2:
		{
			SPFile fileByLinkingUrl = GetFileByLinkingUrl(fileUrl);
			if (fileByLinkingUrl != null && !fileByLinkingUrl.Exists)
			{
				int length = fileUrl.IndexOf('?');
				fileUrl = fileUrl.Substring(0, length);
				return GetFileByUrl(fileUrl);
			}
			return fileByLinkingUrl;
		}
		case SPFileUrlType.Guest:
			return GetFileByGuestUrl(fileUrl);
		case SPFileUrlType.WOPIFrame:
		case SPFileUrlType.UnifiedApp:
			return GetFileByWOPIFrameUrl(fileUrl);
		case SPFileUrlType.Canonical:
		case SPFileUrlType.Linking:
		{
			int num = -1;
			num = fileUrl.IndexOf("?Web=1", StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				fileUrl = fileUrl.Substring(0, num);
			}
			if (string.IsNullOrEmpty(fileUrl))
			{
				ULS.SendTraceTag(17131615u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetFileByUrl: Processed URL is null or empty.");
				throw new FormatException();
			}
			if (SPKillSwitch.IsActivated(RemoveQueryParameterCheckInCanonicalUrlKillswitch, "01/02/2017", "Do not check query paramter count in canonical url."))
			{
				NameValueCollection paramsFromUrlString2 = Microsoft.SharePoint.Utilities.SPUtility.GetParamsFromUrlString(fileUrl);
				if (paramsFromUrlString2 != null && paramsFromUrlString2.Count != 0)
				{
					ULS.SendTraceTag(17131616u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetFileByUrl: Processed URL is of unknown type.");
					throw new FormatException();
				}
			}
			try
			{
				SPFile file = GetFile(SPResourcePath.FromNonCanonicalUrl(fileUrl));
				if (file != null && file.InDocumentLibrary && file.ListItemAllFields == null)
				{
					throw new ArgumentException("URL is not for this web");
				}
				return file;
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException || ex is SPException)
				{
					using (SPSite sPSite = new SPSite(fileUrl))
					{
						using SPWeb sPWeb = sPSite.OpenWeb();
						return sPWeb.GetFile(fileUrl);
					}
				}
				throw ex;
			}
		}
		case SPFileUrlType.Download:
		{
			NameValueCollection paramsFromUrlString = Microsoft.SharePoint.Utilities.SPUtility.GetParamsFromUrlString(fileUrl);
			if (paramsFromUrlString == null || string.IsNullOrWhiteSpace(paramsFromUrlString["UniqueId"]))
			{
				ULS.SendTraceTag(18957770u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetFileByUrl: File.DownloadUrl doesn't have the UniqueId parameter.");
				throw new FormatException();
			}
			Guid uniqueId = new Guid(paramsFromUrlString["UniqueId"]);
			return GetFile(uniqueId);
		}
		default:
			throw new FormatException();
		}
	}

	[PoundPercentUnsafe(Message = "Use SPResourcePath GetServerRelativePathFromUniqueId(Guid) instead", ID = "397e7b4f-7fb7-498e-8724-b1786f69b254")]
	internal string GetServerRelativeUrlFromUniqueId(Guid uniqueId)
	{
		return SPResourcePath.GetDecodedUrlOrDefault(GetServerRelativePathFromUniqueId(uniqueId));
	}

	internal SPResourcePath GetServerRelativePathFromUniqueId(Guid uniqueId)
	{
		Guid listId;
		int itemId;
		return GetServerRelativePathFromUniqueIdCore(uniqueId, out listId, out itemId);
	}

	internal SPResourcePath GetServerRelativePathFromUniqueId(Guid uniqueId, out Guid listId, out int itemId)
	{
		return GetServerRelativePathFromUniqueIdCore(uniqueId, out listId, out itemId);
	}

	private SPResourcePath GetServerRelativePathFromUniqueIdCore(Guid uniqueId, out Guid listId, out int itemId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		string path = null;
		listId = Guid.Empty;
		itemId = 0;
		if (!SPFarm.CheckFlag((ServerDebugFlags)2026) && Site.ContentDatabase.SupportsGetSecureUrlForDocId)
		{
			try
			{
				StorePath pathByUniqueId = Request.GetPathByUniqueId(SPResourcePath.ToStorePath(Path), ref uniqueId, out listId, out itemId);
				if (pathByUniqueId.strPath != null)
				{
					path = "/" + pathByUniqueId.strPath;
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Ignoring FileNotFoundException.");
			}
		}
		else
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetUrlDocId(Site.ID, ID, uniqueId);
				using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
				if (sqlDataReader.Read())
				{
					string text = sqlDataReader.GetString(0);
					string text2 = sqlDataReader.GetString(1);
					if (sqlDataReader.FieldCount >= 4)
					{
						listId = (sqlDataReader.IsDBNull(2) ? Guid.Empty : sqlDataReader.GetGuid(2));
						itemId = ((!sqlDataReader.IsDBNull(3)) ? sqlDataReader.GetInt32(3) : 0);
					}
					path = ((text.Length != 0) ? ("/" + text + "/" + text2) : ("/" + text2));
				}
			}
		}
		return SPResourcePath.FromDecodedUrl(path);
	}

	[ClientCallableExceptionConstraint(FixedId = "ServerRelativeUrlDoesntCorrespondToFolder", Condition = "serverRelativeUrl doesn't correspond to a folder", ErrorType = typeof(FileNotFoundException), ErrorCode = -2147024894)]
	[ClientCallableMethod(Name = "GetFolderByServerRelativeUrl", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read, ReturnObjectIdentity = true)]
	[PoundPercentUnsafe(Message = "Use GetFolderByServerRelativePath(SPResourcePath path) instead", ID = "9838dd2c-a871-4bc6-be63-3c51e988465e")]
	internal SPFolder GetFolderByServerRelativeUrl_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serverRelativeUrl)
	{
		return GetFolder(serverRelativeUrl);
	}

	[ClientCallableExceptionConstraint(FixedId = "ServerRelativePathDoesntCorrespondToFolder", Condition = "serverRelativePath doesn't correspond to a folder", ErrorType = typeof(FileNotFoundException), ErrorCode = -2147024894)]
	[ClientCallableMethod(Name = "GetFolderByServerRelativePath", IsBeta = true, OperationType = OperationType.Read)]
	internal SPFolder GetFolderByServerRelativePath_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath serverRelativePath)
	{
		return GetFolder(serverRelativePath);
	}

	[PoundPercentUnsafe(Message = "Use GetFolder(SPResourcePath path) instead", ID = "1cb8dc53-eb83-4633-9407-6403ec8b74a7")]
	public SPFolder GetFolder(string strUrl)
	{
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(strUrl);
		return new SPFolder(this, webRelativeUrlFromUrl);
	}

	public SPFolder GetFolder(SPResourcePath path)
	{
		SPResourcePath webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(path, includeQueryString: true, canonicalizeUrl: false);
		return new SPFolder(this, webRelativeUrlFromUrl, bServerRel: false, Guid.Empty);
	}

	[ClientCallableMethod(Name = "GetFolderByGuestUrl", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
	internal SPFolder GetFolderByGuestUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, bool ensureAccess)
	{
		SharingLinkAccessRequest sharingLinkAccessRequest = new SharingLinkAccessRequest();
		sharingLinkAccessRequest.EnsureAccess = ensureAccess;
		sharingLinkAccessRequest.Password = null;
		SharingLinkAccessRequest requestSettings = sharingLinkAccessRequest;
		return GetFolderByGuestUrlExtended(guestUrl, requestSettings);
	}

	[ClientCallableMethod(Name = "GetFolderByGuestUrlExtended", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
	internal SPFolder GetFolderByGuestUrlExtended([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, SharingLinkAccessRequest requestSettings)
	{
		if (guestUrl == null)
		{
			throw new ArgumentNullException("guestUrl");
		}
		bool flag = requestSettings?.EnsureAccess ?? false;
		string password = requestSettings?.Password;
		ULS.SendTraceTag(20820126u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetFolderByGuestUrl: Looking up folder for Url: {0}", guestUrl);
		Uri url = new Uri(SPHttpUtility.UrlPathEncode(guestUrl, allowHashParameter: false));
		Uri uri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(url);
		guestUrl = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
		Guid guid = Guid.Empty;
		using (SPSharingLinkHandler sPSharingLinkHandler = SPSharingLinkHandler.Create(new Uri(guestUrl), this))
		{
			if (!sPSharingLinkHandler.IsShareByLinkRequest)
			{
				throw new FormatException(SPResource.GetString("ShareByLink_WrongLinkType"));
			}
			guid = sPSharingLinkHandler.LinkTargetParam.UniqueId;
			if (guid == Guid.Empty)
			{
				throw new FormatException(SPResource.GetString("ShareByLink_ParseError"));
			}
			if (SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobABTestFlightEnabled())
			{
				try
				{
					SPSharingRemindEmailHelper.ProcessRemindSharingEmailIfNecessary(new Uri(guestUrl), sPSharingLinkHandler.ShareId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36234389u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Exeception happened in ProcessRemindSharingEmailIfNecessary. Exception: {0}", ex.ToString());
				}
			}
			if (flag)
			{
				SPShareByLinkHandlerExtendedParameters sPShareByLinkHandlerExtendedParameters = new SPShareByLinkHandlerExtendedParameters();
				sPShareByLinkHandlerExtendedParameters.Password = password;
				SPShareByLinkHandlerExtendedParameters extendedParameters = sPShareByLinkHandlerExtendedParameters;
				if (!sPSharingLinkHandler.ValidateForRedirect(extendedParameters))
				{
					if (SPKillSwitch.IsActivated(ImproveSharingLinkHandlerErrorHandlingKillswitchId, "2/2/2018", "Sharing_ImproveSharingLinkHandlerErrorHandling"))
					{
						if (sPSharingLinkHandler.Error == SPSharingLinkHandler.ErrorReason.InvalidPassword)
						{
							ULS.SendTraceTag(23634273u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Invalid password supplied for guest access.");
							throw new SPException(SPResource.GetString("ShareByLink_InvalidPassword"), -2130575130);
						}
						ULS.SendTraceTag(20820127u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Invalid URL for guest access, folder doesn't exist or it was unshared.");
						throw new FormatException(SPResource.GetString("ShareByLink_InvalidToken"));
					}
					HandleSharingLinkHandlerErrorCodes(sPSharingLinkHandler);
				}
				if (!sPSharingLinkHandler.LinkTargetParam.IsFolder)
				{
					ULS.SendTraceTag(20820128u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: URL is not for a folder.");
					throw new FormatException(SPResource.GetString("ShareByLink_WrongObjectType"));
				}
				if (!sPSharingLinkHandler.EnsureCurrentUserAccessToItem(out var userAddedToLinkGroup))
				{
					ULS.SendTraceTag(20820129u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPWeb.GetFolderByGuestUrl: Cannot give permissions to current user.");
				}
				else if (userAddedToLinkGroup)
				{
					Invalidate();
				}
			}
		}
		return GetFolder(guid);
	}

	private void HandleSharingLinkHandlerErrorCodes(SPSharingLinkHandler shareByLinkHandler)
	{
		Exception errorException = shareByLinkHandler.ErrorException;
		if (errorException != null)
		{
			ULS.SendTraceTag(35688907u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception thrown for handler error code {0}: {1}", shareByLinkHandler.Error, errorException);
			throw errorException;
		}
	}

	internal string GenerateHash(byte[] data, Guid type)
	{
		return GenerateHash(data, type, null);
	}

	internal string GenerateHash(byte[] data, Guid type, DateTime expirationUtc)
	{
		byte[] hashKey = GetHashKey();
		long value = expirationUtc.ToBinary();
		int num = data.Length + type.ToByteArray().Length + 8;
		byte[] array = new byte[num];
		int num2 = 0;
		Array.Copy(data, 0, array, num2, data.Length);
		num2 += data.Length;
		Array.Copy(type.ToByteArray(), 0, array, num2, type.ToByteArray().Length);
		num2 += type.ToByteArray().Length;
		Array.Copy(BitConverter.GetBytes(value), 0, array, num2, 8);
		num2 += 8;
		byte[] inArray;
		using (HMACSHA256 hMACSHA = new HMACSHA256(hashKey))
		{
			inArray = hMACSHA.ComputeHash(array);
		}
		return Convert.ToBase64String(inArray);
	}

	internal byte[] GenerateHashByteArray(byte[] data, Guid type, DateTime? expiryDateTimeUtc)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GenerateHashByteArray(GetHashKey(), data, type, expiryDateTimeUtc);
	}

	private byte[] GetHashKey()
	{
		return (byte[])Request.GetHashKey(Url);
	}

	private string GenerateHash(byte[] data, Guid type, DateTime? expiryDateTimeUtc)
	{
		byte[] hashKey = GetHashKey();
		int num = data.Length + type.ToByteArray().Length;
		if (expiryDateTimeUtc.HasValue)
		{
			num += 8;
		}
		byte[] array = new byte[num];
		int num2 = 0;
		Array.Copy(data, 0, array, num2, data.Length);
		num2 += data.Length;
		Array.Copy(type.ToByteArray(), 0, array, num2, type.ToByteArray().Length);
		num2 += type.ToByteArray().Length;
		long value = (expiryDateTimeUtc ?? DateTime.UtcNow).ToBinary();
		if (expiryDateTimeUtc.HasValue)
		{
			Array.Copy(BitConverter.GetBytes(value), 0, array, num2, 8);
			num2 += 8;
		}
		byte[] inArray;
		using (HMACSHA256 hMACSHA = new HMACSHA256(hashKey))
		{
			inArray = hMACSHA.ComputeHash(array);
		}
		return SPHttpUtility.Base64UrlEncode(Convert.ToBase64String(inArray));
	}

	internal bool ValidateHash(string hash, byte[] data, Guid type)
	{
		if (Microsoft.SharePoint.Utilities.SPUtility.CryptSafeEquals(hash, GenerateHash(data, type)))
		{
			return true;
		}
		return false;
	}

	internal bool ValidateHash(string hash, byte[] data, Guid type, DateTime expirationUtc)
	{
		if (DateTime.UtcNow > expirationUtc)
		{
			ULS.SendTraceTag(7738827u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Validation fail because hash is expired.");
			return false;
		}
		if (Microsoft.SharePoint.Utilities.SPUtility.CryptSafeEquals(hash, GenerateHash(data, type, expirationUtc)))
		{
			return true;
		}
		return false;
	}

	public void RevertAllDocumentContentStreams()
	{
		string text = null;
		Guid guid = Guid.Empty;
		SQM.DpIncrementOne(SQMDP.DATAID_REGHOSTWEB);
		while (true)
		{
			uint pdwColCount = 0u;
			uint pdwRowCount = 0u;
			object pvarDataSet = null;
			Request.GetCustomizedDocumentsInWeb(Url, guid, out pdwColCount, out pdwRowCount, out pvarDataSet);
			if (pdwRowCount == 0)
			{
				break;
			}
			object[,] array = (object[,])pvarDataSet;
			for (int i = 0; i < pdwRowCount; i++)
			{
				guid = new Guid((byte[])array[0, i]);
				SPFile sPFile = new SPFile(this, guid);
				try
				{
					sPFile.RevertContentStreamInternal();
				}
				catch (Exception ex)
				{
					text = ex.Message;
				}
			}
		}
		if (text != null)
		{
			throw new SPException(SPResource.GetString("WebRevertCustomizedPagesError", text));
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
	public void GetFilePersonalizationInformation(string url, out bool hasPersonalizedWebParts, out SPFileLevel fileLevel)
	{
		hasPersonalizedWebParts = false;
		fileLevel = SPFileLevel.Published;
		byte piLevel = 1;
		string bstrUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(url, includeQueryString: true);
		Request.MiniSproc(bstrUrl, out hasPersonalizedWebParts, out piLevel);
		fileLevel = (SPFileLevel)piLevel;
		InitWeb();
	}

	[PoundPercentUnsafe(Message = "Use GetObjectForUrl(SPResourcePath, bool, out Guid) instead", ID = "3d1b7105-e250-46f3-92e5-4f6ccb374e44", AlternateNotImplemented = false)]
	internal object GetObjectForUrl(string strUrl, out Guid listId)
	{
		return GetObjectForUrl(strUrl, bExpandQuery: false, out listId);
	}

	[PoundPercentUnsafe(Message = "Use GetObjectForUrl(SPResourcePath, bool, out Guid) instead", ID = "625e4c1e-5914-4c57-b55e-09422a39aa0f")]
	internal object GetObjectForUrl(string strUrl, bool bExpandQuery, out Guid listId)
	{
		SPResourcePath sPResourcePath = null;
		if (strUrl == null)
		{
			throw new ArgumentNullException("strUrl");
		}
		sPResourcePath = SPResourcePath.FromNonCanonicalUrl(strUrl);
		return GetObjectForUrl(strUrl, sPResourcePath, bExpandQuery, out listId);
	}

	internal object GetObjectForUrl(SPResourcePath path, bool bExpandQuery, out Guid listId)
	{
		if (path == null || path == SPResourcePath.EmptyPath)
		{
			throw new ArgumentNullException("path");
		}
		return GetObjectForUrl(null, path, bExpandQuery, out listId);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	private object GetObjectForUrl(string strUrl, SPResourcePath path, bool bExpandQuery, out Guid listId)
	{
		int itemId = 0;
		int typeOfObject = -1;
		listId = Guid.Empty;
		string relUrl = ((strUrl != null) ? Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString: true) : null);
		int mondoProcHint = 59;
		GetMetadataForUrl(relUrl, path, mondoProcHint, out listId, out itemId, out typeOfObject, out var fileOrFolder);
		if (itemId != 0)
		{
			SPList sPList = Lists[listId];
			return sPList.GetItemById(itemId);
		}
		SPBasePermissions permMask = SPBasePermissions.EmptyMask;
		object[,] array = (object[,])fileOrFolder;
		if (array[2, 0] != null)
		{
			permMask = (SPBasePermissions)array[2, 0];
		}
		if (typeOfObject == 0)
		{
			SPFile file = GetFile(path);
			file.InitializeProperties(array[1, 0], permMask);
			return file;
		}
		SPFolder folder = GetFolder(path);
		folder.InitializeProperties(array[1, 0], permMask);
		return folder;
	}

	[PoundPercentUnsafe(Message = "Use GetObject(SPResourcePath) instead", ID = "71818ac8-7627-49ab-acc1-2bc7b0e02f0f")]
	public object GetObject(string strUrl)
	{
		Guid listId;
		return GetObjectForUrl(strUrl, out listId);
	}

	public object GetObject(SPResourcePath path)
	{
		Guid listId;
		return GetObjectForUrl(path, bExpandQuery: false, out listId);
	}

	[PoundPercentUnsafe(Message = "Use GetFileOrFolderObject(SPResourcePath) instead", ID = "ad119401-ea09-425d-91ce-aa07a593098b")]
	public object GetFileOrFolderObject(string strUrl)
	{
		Guid listId = Guid.Empty;
		int itemId = 0;
		return GetFileOrFolderObjectEx(strUrl, out listId, out itemId);
	}

	public object GetFileOrFolderObject(SPResourcePath path)
	{
		Guid listId = Guid.Empty;
		int itemId = 0;
		return GetFileOrFolderObjectEx(path, out listId, out itemId);
	}

	[PoundPercentUnsafe(Message = "Use GetFileOrFolderObjectEx(SPResourcePath, out Guid, out int) instead", ID = "7d72d570-f89e-4319-bfab-5935be8ba871")]
	internal object GetFileOrFolderObjectEx(string strUrl, out Guid listId, out int itemId)
	{
		SPResourcePath sPResourcePath = null;
		if (strUrl == null)
		{
			throw new ArgumentNullException("strUrl");
		}
		sPResourcePath = SPResourcePath.FromNonCanonicalUrl(strUrl);
		return GetFileOrFolderObjectEx(strUrl, sPResourcePath, out listId, out itemId);
	}

	internal object GetFileOrFolderObjectEx(SPResourcePath path, out Guid listId, out int itemId)
	{
		if (path == null || path == SPResourcePath.EmptyPath)
		{
			throw new ArgumentNullException("path");
		}
		return GetFileOrFolderObjectEx(null, path, out listId, out itemId);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
	private object GetFileOrFolderObjectEx(string strUrl, SPResourcePath path, out Guid listId, out int itemId)
	{
		int typeOfObject = -1;
		string relUrl = ((strUrl != null) ? Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString: true) : null);
		int num = 14392;
		if (!SPKillSwitch.IsActivated(gWOPIFrameRequestKillSwitch, "03/17/2017", "IsWOPIFrameRequest") && IsWOPIFrameRequest)
		{
			num |= 0x200;
			num &= -2049;
		}
		GetMetadataForUrl(relUrl, path, num, out listId, out itemId, out typeOfObject, out var fileOrFolder);
		SPBasePermissions permMask = SPBasePermissions.EmptyMask;
		object[,] array = (object[,])fileOrFolder;
		if (array[2, 0] != null)
		{
			permMask = (SPBasePermissions)array[2, 0];
		}
		if (typeOfObject == 0)
		{
			SPFile file = GetFile(path);
			file.InitializeProperties(array[1, 0], permMask);
			return file;
		}
		SPFolder folder = GetFolder(path);
		folder.InitializeProperties(array[1, 0], permMask);
		return folder;
	}

	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
	[PoundPercentUnsafe(Message = "Use GetList(SPResourcePath) instead", ID = "9ce3745c-a049-4e2f-86ca-14ed4cfedc03")]
	public SPList GetList(string strUrl)
	{
		if (HttpContext.Current != null && HttpContext.Current.Items["CSOMMondoSprocList"] is SPList sPList && string.Compare(sPList.RootFolderUrl, strUrl, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return sPList;
		}
		if (string.IsNullOrEmpty(strUrl))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1714971444u, ULSCat.msoulscat_WSS_General, "strUrl", typeof(ArgumentNullException));
		}
		string relUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString: true);
		SPResourcePath path = SPResourcePath.FromNonCanonicalUrl(strUrl);
		return GetList(relUrl, path);
	}

	[ClientCallableMethod(Name = "GetListUsingPath", OperationType = OperationType.Read, IsBeta = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
	public SPList GetList([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path)
	{
		if (SPResourcePath.IsNullOrEmpty(path))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(20244373u, ULSCat.msoulscat_WSS_General, "path", typeof(ArgumentNullException));
		}
		if (HttpContext.Current != null && HttpContext.Current.Items["CSOMMondoSprocList"] is SPList sPList && string.Compare(sPList.RootFolderUrl, path.DecodedUrl, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return sPList;
		}
		return GetList(null, path);
	}

	private SPList GetList(string relUrl, SPResourcePath path)
	{
		Guid listId = Guid.Empty;
		int itemId = 0;
		int typeOfObject = -1;
		int mondoProcHint = 59;
		GetMetadataForUrl(relUrl, path, mondoProcHint, out listId, out itemId, out typeOfObject, out var _);
		if (listId != Guid.Empty)
		{
			return Lists[listId];
		}
		return null;
	}

	[PoundPercentUnsafe(Message = "Use TryGetListByPath(SPResourcePath) instead", ID = "ea36bc90-a098-4982-b7c2-aec58ec30e1a")]
	internal SPList TryGetListByUrl(string url)
	{
		SPList sPList = null;
		try
		{
			return GetList(url);
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (SPException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	internal SPList TryGetListByPath(SPResourcePath path)
	{
		SPList sPList = null;
		try
		{
			return GetList(path);
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (SPException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	[ClientCallableMethod(Name = "GetListItem", OperationType = OperationType.Read)]
	[PoundPercentUnsafe(Message = "Use GetListItem(SPResourcePath) instead", ID = "7f123b55-8d4a-4710-a343-cddca8102b1c")]
	public SPListItem GetListItem(string strUrl)
	{
		return GetListItem(strUrl, false);
	}

	[ClientCallableMethod(Name = "GetListItemUsingPath", OperationType = OperationType.Read, IsBeta = true)]
	public SPListItem GetListItem([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path)
	{
		return GetListItem(path, false);
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public SPListItem GetListItemByResourceId(string resourceId)
	{
		Guid uniqueId;
		try
		{
			uniqueId = SyncUtils.UniqueIdFromResourceId(resourceId);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(22640400u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetListItemByResourceId : ResourceId {0} caused a format exception.", resourceId);
			throw;
		}
		Guid listId = Guid.Empty;
		int itemId = 0;
		SPResourcePath serverRelativePathFromUniqueId = GetServerRelativePathFromUniqueId(uniqueId, out listId, out itemId);
		if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
		{
			ULS.SendTraceTag(22640401u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetListItemByResourceId : ResourceId {0} cannot be located in the site collection {1}.", resourceId, Site.ID);
			throw new FileNotFoundException();
		}
		if (listId != Guid.Empty && itemId != 0)
		{
			GetListItem(listId, itemId, false);
		}
		return GetListItem(serverRelativePathFromUniqueId, false);
	}

	[PoundPercentUnsafe(Message = "Use TryGetListItemByPath(SPResourcePath) instead", ID = "c164f27e-e025-4827-bf39-0de7db4f2b55")]
	internal SPListItem TryGetListItemByUrl(string url)
	{
		SPListItem sPListItem = null;
		try
		{
			return GetListItem(url);
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (SPException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	internal SPListItem TryGetListItemByPath(SPResourcePath path)
	{
		SPListItem sPListItem = null;
		try
		{
			return GetListItem(path);
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (SPException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	[PoundPercentUnsafe(Message = "Use GetListItemFields(SPResourcePath path, params string[] fields) instead", ID = "95cb3927-1158-4015-8de6-c4ffd1ee26db")]
	public SPListItem GetListItemFields(string strUrl, params string[] fields)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		return GetListItem(strUrl, bFields: true, fields);
	}

	public SPListItem GetListItemFields(SPResourcePath path, params string[] fields)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		return GetListItem(path, bFields: true, fields);
	}

	[PoundPercentUnsafe(Message = "Use GetListItemIds(SPResourcePath path, out Guid listId, out int itemId) instead", ID = "7638dffa-2c7e-4a7b-b8f7-b6ded4df6247")]
	internal void GetListItemIds(string strUrl, out Guid listId, out int itemId)
	{
		int typeOfObject = -1;
		string relUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString: true);
		SPResourcePath path = SPResourcePath.FromNonCanonicalUrl(strUrl);
		int mondoProcHint = 59;
		GetMetadataForUrl(relUrl, path, mondoProcHint, out listId, out itemId, out typeOfObject, out var _);
	}

	internal void GetListItemIds(SPResourcePath path, out Guid listId, out int itemId)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		int typeOfObject = -1;
		int mondoProcHint = 59;
		GetMetadataForUrl(null, path, mondoProcHint, out listId, out itemId, out typeOfObject, out var _);
	}

	[PoundPercentUnsafe(Message = "Use GetListItem(SPResourcePath path, bool bFields, params string[] fields) instead", ID = "cdac9908-aaa8-4d8f-982c-1360ba6413f3")]
	private SPListItem GetListItem(string strUrl, bool bFields, params string[] fields)
	{
		Guid listId = Guid.Empty;
		int itemId = 0;
		GetListItemIds(strUrl, out listId, out itemId);
		return GetListItem(listId, itemId, bFields, fields);
	}

	private SPListItem GetListItem(SPResourcePath path, bool bFields, params string[] fields)
	{
		Guid listId = Guid.Empty;
		int itemId = 0;
		GetListItemIds(path, out listId, out itemId);
		return GetListItem(listId, itemId, bFields, fields);
	}

	private SPListItem GetListItem(Guid listId, int itemId, bool bFields, params string[] fields)
	{
		if (itemId != 0)
		{
			SPList sPList = Lists[listId];
			if (bFields)
			{
				return sPList.GetItemByIdSelectedFields(itemId, fields);
			}
			return sPList.GetItemById(itemId);
		}
		return null;
	}

	[PoundPercentUnsafe(Message = "Use GetItem(SPResourcePath strUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields) instead", ID = "048e464b-691f-4f51-9b05-809ce40d6a7f")]
	internal SPListItem GetItem(string strUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields)
	{
		string webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(strUrl);
		return GetItemCore(SPResourcePath.FromDecodedUrlUnsafe(webRelativeUrlFromUrl), bFile, cacheRowsetAndId, bDatesInUtc, fields);
	}

	internal SPListItem GetItem(SPResourcePath strUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields)
	{
		SPResourcePath webRelativeUrlFromUrl = GetWebRelativeUrlFromUrl(strUrl, includeQueryString: true, canonicalizeUrl: false);
		return GetItemCore(webRelativeUrlFromUrl, bFile, cacheRowsetAndId, bDatesInUtc, fields);
	}

	internal SPListItem GetItemCore(SPResourcePath strWebRelativeUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string viewFields = null;
		string containingList = Request.GetContainingList(Url, SPResourcePath.ToStorePath(strWebRelativeUrl), bFile, bIsDocLib: false);
		if (string.IsNullOrEmpty(containingList))
		{
			throw new SPException(SPResource.GetString("NotInList"));
		}
		Guid uniqueID = new Guid(containingList);
		SPList sPList = Lists[uniqueID];
		if (sPList.HasExternalDataSource)
		{
			return null;
		}
		if (fields != null && fields.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in fields)
			{
				if (text != null)
				{
					stringBuilder.Append("<FieldRef Name=\"" + text + "\"/>");
				}
			}
			foreach (SPField field in sPList.Fields)
			{
				bool flag = false;
				foreach (string text2 in fields)
				{
					if (text2 == field.InternalName)
					{
						flag = true;
						break;
					}
				}
				if (!flag && field.MustFetchByDefault)
				{
					stringBuilder.Append("<FieldRef Name=\"");
					stringBuilder.Append(field.InternalName);
					stringBuilder.Append("\"/>");
				}
			}
			viewFields = stringBuilder.ToString();
		}
		Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(GetServerRelativeUrlFromUrl(strWebRelativeUrl, includeQueryString: true, canonicalizeUrl: false), out var dirName, out var leafName);
		string text3 = HttpUtility.HtmlEncode(SPResourcePath.GetDecodedUrlOrDefault(dirName));
		string text4 = HttpUtility.HtmlEncode(SPResourcePath.GetDecodedUrlOrDefault(leafName));
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><And><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">" + text4 + "</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">" + text3 + "</Value></Eq></And></Where>";
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		sPQuery.MeetingInstanceId = -2;
		sPQuery.CacheRowsetAndId = cacheRowsetAndId;
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.FileRef;
		sPQuery.RowLimit = 1u;
		sPQuery.ViewFields = viewFields;
		sPQuery.DatesInUtc = bDatesInUtc;
		SPListItemCollection items = sPList.GetItems(sPQuery);
		if (items.Count == 0)
		{
			return null;
		}
		return items[0];
	}

	internal void GetFileAndFolderProperties(SPResourcePath startUrl, ref object[,] files, ref object[,] folders, ref uint dwNumberOfFiles, ref uint dwNumberOfFolders)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		object pvarFiles = null;
		object pvarDirs = null;
		int phrStatus = 0;
		Request.GetFileAndFolderProperties(SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(startUrl), m_ListDocsFlags, bThrowException: false, out phrStatus, out pvarFiles, out pvarDirs, out dwNumberOfFiles, out dwNumberOfFolders);
		files = (object[,])pvarFiles;
		folders = (object[,])pvarDirs;
	}

	internal object GetFileOrFolderProperties(SPResourcePath path, ListDocsFlags listDocsFlags, bool throwException, out SPBasePermissions permMask)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Request.GetFileAndFolderProperties(SPResourcePath.ToStorePath(Path), SPResourcePath.ToStorePath(path), (ListDocsFlags)(listDocsFlags | m_ListDocsFlags | 0x4000), throwException, out var phrStatus, out var pvarFiles, out var pvarDirs, out var _, out var pdwNumberOfDirs);
		if (!throwException && phrStatus < 0)
		{
			permMask = SPBasePermissions.EmptyMask;
			return null;
		}
		object obj = ((pdwNumberOfDirs == 0) ? pvarFiles : pvarDirs);
		object[,] array = (object[,])obj;
		if (array[2, 0] != null)
		{
			permMask = (SPBasePermissions)array[2, 0];
		}
		else
		{
			permMask = SPBasePermissions.EmptyMask;
		}
		return array[1, 0];
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null")]
	[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Entity with the given parameters cannot be found")]
	[ClientCallableMethod(Name = "GetEntity")]
	internal Entity GetEntity_Client(string @namespace, string name)
	{
		IMetadataCatalog val = null;
		IEntity val2 = null;
		try
		{
			val = BdcClientUtil.GetMetadataCatalog(Site);
			if (val == null)
			{
				ULS.SendTraceTag(83461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrieve the metadata catalog for the site collection at Url \"{0}\"", Site.Url);
				throw new InvalidOperationException(SPResource.GetString("NoBdc"));
			}
			val2 = BdcClientUtil.GetEntity(val, @namespace, name);
		}
		catch (Exception ex)
		{
			BdcClientUtil.LogBcsErrorToUsageProvider(this, ex.Message);
			throw;
		}
		return new Entity(val2);
	}

	[ClientCallableExceptionConstraint(FixedId = "invalidoperationexception", ErrorType = typeof(InvalidOperationException), Condition = "App with given id is not installed on the web or the app does not have an app web.")]
	[ClientCallableMethod]
	internal SPAppBdcCatalog GetAppBdcCatalogForAppInstance([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] Guid appInstanceId)
	{
		if (appInstanceId == Guid.Empty)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1581888u, ULSCat.msoulscat_WSS_General, "appInstanceId", typeof(ArgumentException));
		}
		return new SPAppBdcCatalog(this, appInstanceId);
	}

	[ClientCallableMethod]
	internal SPAppBdcCatalog GetAppBdcCatalog()
	{
		return new SPAppBdcCatalog(this);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal SPWebCollection GetSubwebsForCurrentUser(SPSubwebQuery query)
	{
		int nWebTemplateFilter = -1;
		short nConfigurationFilter = -1;
		if (query != null)
		{
			nWebTemplateFilter = query.WebTemplateFilter;
			nConfigurationFilter = (short)query.ConfigurationFilter;
		}
		return GetSubwebsForCurrentUser(nWebTemplateFilter, nConfigurationFilter);
	}

	public SPWebCollection GetSubwebsForCurrentUser()
	{
		return GetSubwebsForCurrentUser(-1, -1);
	}

	public SPWebCollection GetSubwebsForCurrentUser(int nWebTemplateFilter)
	{
		return GetSubwebsForCurrentUser(nWebTemplateFilter, -1);
	}

	public SPWebCollection GetSubwebsForCurrentUser(int nWebTemplateFilter, short nConfigurationFilter)
	{
		return GetSubwebsFiltered(SPBasePermissions.ViewPages, SPBasePermissions.ViewPages, nWebTemplateFilter, nConfigurationFilter, SPMeeting.MeetingCountFilter.None);
	}

	[ClientCallableMethod(Name = "GetSubwebsFilteredForCurrentUser", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPWebInformationCollection GetSubwebsForCurrentUser_Rest(int nWebTemplateFilter, short nConfigurationFilter)
	{
		SPWebCollection subwebsForCurrentUser = GetSubwebsForCurrentUser(nWebTemplateFilter, nConfigurationFilter);
		SPWebInformationCollection sPWebInformationCollection = new SPWebInformationCollection(subwebsForCurrentUser);
		foreach (SPWeb item in subwebsForCurrentUser)
		{
			using (item)
			{
				DateTime? lastItemUserModifiedDate = null;
				if (!SPKillSwitch.IsActivated(WebInformationLastUserModifiedDateKillSwitchId, "5/11/2017", "Include last item user modified date with GetSubwebsFilteredForCurrentUser"))
				{
					lastItemUserModifiedDate = item.LastItemUserModifiedDate;
				}
				SPWebInformation wi = new SPWebInformation(item.Created, item.Description, item.ID, item.Language, item.LastItemModifiedDate, item.Title, item.WebTemplateId, item.ServerRelativeUrl, item.WebTemplate, item.Configuration, lastItemUserModifiedDate);
				sPWebInformationCollection.Add(wi);
			}
		}
		return sPWebInformationCollection;
	}

	internal SPWebCollection GetSubwebsFiltered(SPBasePermissions permissionMaskFilterForUnique, SPBasePermissions permissionMaskFilterForInherited, int nWebTemplateFilter, short nConfigurationFilter, SPMeeting.MeetingCountFilter meetingCountFilter)
	{
		return new SPWebCollection(new SPWebCollectionProvider(this, permissionMaskFilterForUnique, permissionMaskFilterForInherited, nWebTemplateFilter, nConfigurationFilter, meetingCountFilter), ID);
	}

	[ClientCallable]
	internal Stream GetOnePageContextAsStream()
	{
		return ModuleLink.GetOnePageContextAsStream();
	}

	internal SPWebPartCollectionInitialState GetWebPartManagerInternalInitialState(Uri pageUrl, int pageVersion, PageView requestedView, bool forRender, bool includeHidden, out long bytes)
	{
		bytes = 0L;
		SPWebPartCollectionInitialState initialState = null;
		SPResourcePath redirectPath = null;
		string redirectParams = null;
		byte level = 1;
		bool ghostedPage;
		SPResourcePath siteRoot;
		Guid siteId;
		Guid docId;
		uint docVersion;
		string timeLastModified;
		object buildDependencySetData;
		uint dependencyCount;
		object buildDependencies;
		object oMultipleMeetingDoclibRootFolders;
		bool ObjectIsList;
		Guid listId;
		bool isSafeForBuildProvider;
		string webPartPageContent = GetWebPartPageContent(pageUrl, pageVersion, requestedView, null, forRender, includeHidden, mainFileRequest: false, fetchDependencyInformation: false, out ghostedPage, out siteRoot, out siteId, out bytes, out docId, out docVersion, out timeLastModified, out level, out buildDependencySetData, out dependencyCount, out buildDependencies, out initialState, out oMultipleMeetingDoclibRootFolders, out redirectPath, out redirectParams, out ObjectIsList, out listId, out isSafeForBuildProvider);
		if (webPartPageContent != null && initialState != null)
		{
			if (oMultipleMeetingDoclibRootFolders != null)
			{
				string strPageOwningListId = null;
				if (ObjectIsList)
				{
					strPageOwningListId = listId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
				MeetingInformation.SetMultipleMeetingDoclibRootFolders((object[,])oMultipleMeetingDoclibRootFolders, strPageOwningListId);
			}
			m_Site.ServerRelativeUrlInternal = siteRoot;
			m_Site.SiteId = siteId;
			if (HttpContext.Current != null)
			{
				Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
			}
		}
		else
		{
			initialState = null;
		}
		return initialState;
	}

	internal SPWebPartManager GetWebPartManagerInternal(Uri pageUrl, int pageVersion, PageView requestedView, bool forRender, bool includeHidden, out long bytes)
	{
		SPWebPartManager sPWebPartManager = null;
		SPWebPartCollectionInitialState webPartManagerInternalInitialState = GetWebPartManagerInternalInitialState(pageUrl, pageVersion, requestedView, forRender, includeHidden, out bytes);
		if (webPartManagerInternalInitialState != null)
		{
			sPWebPartManager = new SPWebPartManager(webPartManagerInternalInitialState);
		}
		if (sPWebPartManager == null)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", pageUrl.ToString());
			throw new FileNotFoundException(message);
		}
		return sPWebPartManager;
	}

	private string GetCurrentFolderUrlFromContext(HttpContext context)
	{
		string result = null;
		if (context != null)
		{
			result = SPContext.GetRootFolderUrlFromContext(context);
			result = ((result == null || !result.StartsWith("/")) ? string.Empty : SPHttpUtility.UrlPathDecode(result.Substring(1), allowHashParameter: false));
		}
		return result;
	}

	internal void ExecuteVisualUpgrade()
	{
		bool allowUnsafeUpdates = AllowUnsafeUpdates;
		AllowUnsafeUpdates = true;
		SetUIVersion(15, setMasterPage: true);
		Update();
		AllowUnsafeUpdates = allowUnsafeUpdates;
	}

	internal string GetWebPartPageContent(Uri pageUrl, int pageVersion, PageView requestedView, HttpContext context, bool forRender, bool includeHidden, bool mainFileRequest, bool fetchDependencyInformation, out bool ghostedPage, out SPResourcePath siteRoot, out Guid siteId, out long bytes, out Guid docId, out uint docVersion, out string timeLastModified, out byte level, out object buildDependencySetData, out uint dependencyCount, out object buildDependencies, out SPWebPartCollectionInitialState initialState, out object oMultipleMeetingDoclibRootFolders, out SPResourcePath redirectPath, out string redirectParams, out bool ObjectIsList, out Guid listId, out bool isSafeForBuildProvider, bool allowCompleteRequest = false)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		using (new SPMonitoredScope("GetWebPartPageContent", 250u, new SPSqlQueryCounter(1)))
		{
			Guid pgDocScopeId = Guid.Empty;
			bool pbNoExecute = false;
			ghostedPage = false;
			siteRoot = null;
			StorePath pbstrSiteRoot = default(StorePath);
			siteId = Guid.Empty;
			bytes = 0L;
			initialState = null;
			docId = Guid.Empty;
			docVersion = 0u;
			timeLastModified = null;
			oMultipleMeetingDoclibRootFolders = null;
			redirectPath = null;
			StorePath pspRedirectPath = default(StorePath);
			redirectParams = null;
			ObjectIsList = false;
			listId = Guid.Empty;
			long pllListFlags = 0L;
			level = 1;
			buildDependencySetData = null;
			dependencyCount = 0u;
			buildDependencies = null;
			isSafeForBuildProvider = true;
			if (mainFileRequest && pageVersion == 0 && context != null)
			{
				int? value = SPRequestParameterUtility.GetValue<int?>(context.Request, "PageVersion");
				if (value.HasValue)
				{
					pageVersion = value.Value;
				}
			}
			OpenBinaryFlags val = (OpenBinaryFlags)0;
			if (context != null && context.Request != null)
			{
				string text = context.Request.Headers["x-minimizeprocessing"];
				if (!string.IsNullOrEmpty(text) && text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
				{
					val = (OpenBinaryFlags)(val | 1);
				}
			}
			PageView pageView = requestedView;
			if (pageView == PageView.Default)
			{
				pageView = PageViewFromUri(pageUrl, context);
			}
			string text2 = pageUrl.ToString();
			string pageLocalPath = text2;
			try
			{
				pageLocalPath = pageUrl.LocalPath;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9175053u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Unable to get Uri.LocalPath from \"{0}\". (Exception: {1})", text2, ex.ToString());
			}
			SPResourcePath sPResourcePath = null;
			string urlToDecode = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text2, includeQueryString: false);
			string path = SPHttpUtility.UrlPathDecode(urlToDecode, allowHashParameter: true);
			sPResourcePath = SPResourcePath.FromDecodedUrl(path);
			bool pbCanCustomizePages;
			bool pbCanPersonalizeWebParts;
			bool pbCanAddDeleteWebParts;
			bool pbDefaultToPersonal;
			bool pbIsWebWelcomePage;
			string pbstrContent;
			uint pdwPartCount;
			object pvarMetaData;
			uint pdwItemId;
			ulong ppermMask;
			string pbstrFolderUrl;
			string pbstrContentTypeOrder;
			try
			{
				bool pbAccessDenied;
				using (SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("GetFileAndMetaInfo", 100u, new SPSqlQueryCounter(1)))
				{
					Request.GetFileAndMetaInfo(text2, SPResourcePath.ToStorePath(sPResourcePath), (byte)((pageView == PageView.Default) ? PageView.Personal : pageView), 0, (byte)(fetchDependencyInformation ? 1u : 0u), GetCurrentFolderUrlFromContext(context), pageVersion, (byte)(mainFileRequest ? 1u : 0u), val, out pbCanCustomizePages, out pbCanPersonalizeWebParts, out pbCanAddDeleteWebParts, out ghostedPage, out pbDefaultToPersonal, out pbIsWebWelcomePage, out pbstrSiteRoot, out siteId, out docVersion, out timeLastModified, out pbstrContent, out pdwPartCount, out pvarMetaData, out oMultipleMeetingDoclibRootFolders, out pspRedirectPath, out redirectParams, out ObjectIsList, out listId, out pdwItemId, out pllListFlags, out pbAccessDenied, out docId, out level, out ppermMask, out buildDependencySetData, out dependencyCount, out buildDependencies, out pbstrFolderUrl, out pbstrContentTypeOrder, out pgDocScopeId, out pbNoExecute);
					if (mainFileRequest)
					{
						SPFileLevelMonitor monitorRecursive = sPMonitoredScope.GetMonitorRecursive<SPFileLevelMonitor>();
						if (monitorRecursive != null)
						{
							monitorRecursive.Level = (SPFileLevel)level;
						}
					}
				}
				if (pbAccessDenied)
				{
					if (ObjectIsList)
					{
						SPSecurity.SetListInHttpContext(context, listId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
					}
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), allowCompleteRequest);
					return null;
				}
			}
			catch (FileNotFoundException)
			{
				return null;
			}
			finally
			{
				siteRoot = SPResourcePath.FromDecodedUrl(pbstrSiteRoot.strPath);
				redirectPath = SPResourcePath.FromDecodedUrl(pspRedirectPath.strPath);
			}
			isSafeForBuildProvider = IsSafeForBuildProvider(pageLocalPath, pbNoExecute);
			if (pbstrFolderUrl != null && pbstrFolderUrl.Length > 0)
			{
				m_strCtoFolderUrl = "/" + pbstrFolderUrl;
				m_strContentTypeOrder = pbstrContentTypeOrder;
			}
			if (null != redirectPath)
			{
				return null;
			}
			bytes = pbstrContent.Length;
			if (context != null)
			{
				if (!m_bInited && !m_bPublicPropertiesInited && (listId == Guid.Empty || (pllListFlags & 0x2000000) == 0))
				{
					InitWeb();
				}
				if (mainFileRequest)
				{
					SPContext current = SPContext.Current;
					if (current != null)
					{
						SPContextPageInfo sPContextPageInfo = new SPContextPageInfo();
						sPContextPageInfo.ItemId = (int)pdwItemId;
						if (pdwItemId != 0)
						{
							sPContextPageInfo.BasePermissions = (SPBasePermissions)ppermMask;
						}
						sPContextPageInfo.ListId = listId;
						sPContextPageInfo.IsWebWelcomePage = pbIsWebWelcomePage;
						sPContextPageInfo.GhostedPage = ghostedPage;
						sPContextPageInfo.ListFlags = pllListFlags;
						sPContextPageInfo.DocScopeId = pgDocScopeId;
						sPContextPageInfo.DocId = docId;
						current.PageItemId = (int)pdwItemId;
						current.ContextPageInfo = sPContextPageInfo;
						if ((pllListFlags & 0x80000000u) != 0)
						{
							current.ForceUpdateViews = true;
						}
						if (Site.WebApplication.RenderingFromMetainfoEnabled && ParsePageContentForFieldValues(pbstrContent))
						{
							AddAdditionalPageItem("FSObjType", "0");
							AddAdditionalPageItem("ID", pdwItemId.ToString(CultureInfo.InvariantCulture));
							AddAdditionalPageItem("FileRef", context.Request.Url.LocalPath);
							AddAdditionalPageItem("PermMask", "0x" + ppermMask.ToString("x", CultureInfo.InvariantCulture));
							SPDemotedFieldKey key = new SPDemotedFieldKey("ContentTypeId");
							if (current.ItemFromPage.ContainsKey(key))
							{
								AddAdditionalPageItem("ContentType", current.ContentTypeInternal(((SPContentTypeId)current.ItemFromPage[key]/*cast due to .constrained prefix*/).ToString()).Name);
							}
							try
							{
								Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(context.Request.Url, out var _, out var leafName);
								AddAdditionalPageItem("FileLeafRef", leafName);
							}
							catch
							{
								ULS.SendTraceTag(1702179950u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Error populating FileLeafRef field: pageContent = \"{0}\"", pbstrContent);
							}
							try
							{
								string objValue = ((!VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.WexPageTitleCalculationFromDecodedUrl)) ? System.IO.Path.GetFileNameWithoutExtension(context.Request.Url.ToString()) : System.IO.Path.GetFileNameWithoutExtension(SPHttpUtility.UrlPathDecode(context.Request.Url.GetLeftPart(UriPartial.Path), allowHashParameter: true)));
								AddAdditionalPageItem("BaseName", objValue);
							}
							catch
							{
								ULS.SendTraceTag(1702179951u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Error populating BaseName field: pageContent = \"{0}\"", pbstrContent);
							}
						}
					}
				}
				SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(m_Site, Request, text2);
			}
			DefaultViewOptions defaultView = (pbDefaultToPersonal ? DefaultViewOptions.Personal : DefaultViewOptions.Shared);
			initialState = new SPWebPartCollectionInitialState(this, pageUrl, requestedView, defaultView, pbCanCustomizePages, pbCanPersonalizeWebParts, pbCanAddDeleteWebParts, (int)pdwPartCount, (object[,])pvarMetaData, includeHidden, forRender, context);
			return pbstrContent;
		}
	}

	internal bool IsSafeForBuildProvider(string pageLocalPath, bool noExecute)
	{
		bool flag = true;
		string extension = System.IO.Path.GetExtension(pageLocalPath);
		SPWebApplication webApplication = Site.WebApplication;
		SPFileExtensionsCollection internalBlockedAspNetExtensions = webApplication.InternalBlockedAspNetExtensions;
		if (internalBlockedAspNetExtensions.ContainExtension(extension))
		{
			flag = false;
		}
		if (webApplication.InternalWebFileExtensions.ContainExtension(extension))
		{
			if (noExecute)
			{
				ULS.SendTraceTag(17831111u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Identified poisoned web file download. [Extension:{0}]", extension);
			}
			flag = flag && !noExecute;
		}
		return flag;
	}

	private static void AddAdditionalPageItem(string strKey, object objValue)
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			SPDemotedFieldKey sPDemotedFieldKey = new SPDemotedFieldKey(strKey);
			AddToItemFromPage(string.Empty, sPDemotedFieldKey, objValue, overwrite: true);
			if (!current.CTFieldRefs.Contains(sPDemotedFieldKey))
			{
				current.CTFieldRefs.Add(sPDemotedFieldKey);
			}
			ULS.SendTraceTag(1731359350u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "Append Additional field [{0}] with value {1}:", strKey, objValue);
		}
	}

	private static void AddToItemFromPage(string pageContent, SPDemotedFieldKey key, object objValue)
	{
		AddToItemFromPage(pageContent, key, objValue, overwrite: false);
	}

	private static void AddToItemFromPage(string pageContent, SPDemotedFieldKey decodedKey, object objValue, bool overwrite)
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return;
		}
		if (current.ItemFromPage.ContainsKey(decodedKey))
		{
			if (overwrite)
			{
				current.ItemFromPage[decodedKey] = objValue;
			}
			else if (objValue is string)
			{
				if (current.ItemFromPage[decodedKey] != objValue)
				{
					ULS.SendTraceTag(1702179952u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Duplicate field [{0}] with different values: old=[{1}], new=[{2}], pageContent = \"{3}\"", decodedKey.ToString(), current.ItemFromPage[decodedKey], objValue, pageContent);
				}
			}
			else
			{
				ULS.SendTraceTag(1702179953u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Duplicate field [{0}]: pageContent = \"{1}\"", decodedKey.ToString(), pageContent);
			}
		}
		else
		{
			current.ItemFromPage.Add(decodedKey, objValue);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPLimitedWebPartManager GetLimitedWebPartManager(string fullOrRelativeUrl, PersonalizationScope scope)
	{
		if (string.IsNullOrEmpty(fullOrRelativeUrl))
		{
			if (fullOrRelativeUrl == null)
			{
				throw new ArgumentNullException("fullOrRelativeUrl");
			}
			throw new ArgumentException("fullOrRelativeUrl");
		}
		if (PersonalizationScope.Shared != scope && scope != PersonalizationScope.User)
		{
			throw new ArgumentException("scope");
		}
		Uri fullUrlFromUrl = GetFullUrlFromUrl(fullOrRelativeUrl);
		return GetLimitedWebPartManagerInternal(fullUrlFromUrl, (scope == PersonalizationScope.User) ? PageView.Personal : PageView.Shared, forRender: false, includeHidden: true);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public SPLimitedWebPartManager GetLimitedWebPartManager(SPResourcePath fullOrRelativePath, PersonalizationScope scope)
	{
		if (SPResourcePath.IsNullOrEmpty(fullOrRelativePath))
		{
			if (null == fullOrRelativePath)
			{
				throw new ArgumentNullException("fullOrRelativePath");
			}
			throw new ArgumentException("fullOrRelativePath");
		}
		if (PersonalizationScope.Shared != scope && scope != PersonalizationScope.User)
		{
			throw new ArgumentException("scope");
		}
		Uri fullUrlFromUrl = GetFullUrlFromUrl(fullOrRelativePath, includeQueryString: true, canonicalize: false);
		return GetLimitedWebPartManagerInternal(fullUrlFromUrl, (scope == PersonalizationScope.User) ? PageView.Personal : PageView.Shared, forRender: false, includeHidden: true);
	}

	internal SPLimitedWebPartManager GetLimitedWebPartManagerInternal(Uri pageUrl, PersonalizationScope scope, object[,] webPartData, object[,] connectionData, IServerDocumentDesigner documentDesigner, IntPtr pWebPartUpdater)
	{
		if (null == pageUrl)
		{
			throw new ArgumentNullException("pageUrl");
		}
		if (!pageUrl.IsAbsoluteUri)
		{
			throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "pageUrl");
		}
		string strUrl = pageUrl.ToString();
		EnsureAspx(GetWebRelativeUrlFromUrl(strUrl, includeQueryString: false, canonicalizeUrl: true));
		SPWebPartCollectionInitialState initialState = new SPWebPartCollectionInitialState(this, pageUrl, (scope != PersonalizationScope.Shared) ? PageView.Personal : PageView.Shared, webPartData, connectionData, documentDesigner, pWebPartUpdater, forRender: false, HttpContext.Current);
		SPWebPartManager sPWebPartManager = new SPWebPartManager(initialState);
		return sPWebPartManager.LimitedWebPartManager;
	}

	internal SPLimitedWebPartManager GetLimitedWebPartManagerInternal(Uri pageUrl, PageView requestedView, bool forRender, bool includeHidden)
	{
		return GetLimitedWebPartManagerInternal(pageUrl, 0, requestedView, forRender, includeHidden);
	}

	internal SPLimitedWebPartManager GetLimitedWebPartManagerInternal(Uri pageUrl, int pageVersion, PageView requestedView, bool forRender, bool includeHidden)
	{
		if (null == pageUrl)
		{
			throw new ArgumentNullException("pageUrl");
		}
		if (!pageUrl.IsAbsoluteUri)
		{
			throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "pageUrl");
		}
		EnsureAspx(GetWebRelativeUrlFromUrl(pageUrl.ToString(), includeQueryString: false, canonicalizeUrl: true));
		SPWeb sPWeb = Site.OpenWeb();
		sPWeb.IsOwnedByWebPartManager = true;
		SPWebPartManager sPWebPartManager = null;
		try
		{
			if (AllowUnsafeUpdates)
			{
				sPWeb.AllowUnsafeUpdates = AllowUnsafeUpdates;
			}
			sPWebPartManager = sPWeb.GetWebPartManagerInternal(pageUrl, pageVersion, requestedView, forRender, includeHidden, out var _);
		}
		catch
		{
			sPWeb.Dispose();
			throw;
		}
		return sPWebPartManager?.LimitedWebPartManager;
	}

	[Obsolete("Use SPWeb.GetLimitedWebPartManager instead.")]
	public SPWebPartCollection GetWebPartCollection(string fullOrRelativeUrl, Storage storage)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(926246709u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Obsolete API SPWeb.GetWebPartCollection is being called by {0}.\nUse of this API should be eliminated over time to ensure a smooth upgrade to future versions of  Microsoft SharePoint Foundation that no longer support this API.", new object[1] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1) }));
		}
		SPWebPartCollection sPWebPartCollection = null;
		if (Storage.Personal != storage && Storage.Shared != storage)
		{
			throw new ArgumentException(WebPartPageResource.GetString("InvalidStorage"));
		}
		Uri fullUrlFromUrl = GetFullUrlFromUrl(fullOrRelativeUrl);
		try
		{
			SPLimitedWebPartManager limitedWebPartManagerInternal = GetLimitedWebPartManagerInternal(fullUrlFromUrl, (Storage.Shared != storage) ? PageView.Personal : PageView.Shared, forRender: false, includeHidden: true);
			return limitedWebPartManagerInternal.WebPartManager.SPWebParts;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	internal void EnsureAspx(string relativeUrl)
	{
		EnsureAspx(relativeUrl, allowMasterPage: false);
	}

	internal void EnsureAspx(string relativeUrl, bool allowMasterPage)
	{
		if (relativeUrl == null)
		{
			throw new ArgumentNullException();
		}
		string text = System.IO.Path.GetExtension(relativeUrl);
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Substring(1);
		}
		if (text == null || text.Length == 0 || (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "aspx") && (!allowMasterPage || (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "master") && !Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "ascx")))))
		{
			throw new SPException(WebPartPageResource.GetString("InvalidUrlArgument"));
		}
	}

	internal static PageView PageViewFromUri(Uri uri, HttpContext context)
	{
		PageView pageView = PageView.Default;
		if (uri != null)
		{
			string query = uri.Query;
			int num = query.ToUpper(CultureInfo.InvariantCulture).IndexOf("?PAGEVIEW=");
			if (num == -1)
			{
				num = query.ToUpper(CultureInfo.InvariantCulture).IndexOf("&PAGEVIEW=");
			}
			if (num != -1)
			{
				num += 10;
				int num2 = query.IndexOf('&', num);
				string text = ((num2 == -1) ? query.Substring(num) : query.Substring(num, num2 - num));
				if (text.ToUpper(CultureInfo.InvariantCulture) == "PERSONAL")
				{
					pageView = PageView.Personal;
				}
				else if (text.ToUpper(CultureInfo.InvariantCulture) == "SHARED")
				{
					pageView = PageView.Shared;
				}
			}
			if (pageView == PageView.Default && context != null && SPRequestParameterUtility.HasParameter(context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form))
			{
				if (SPRequestParameterUtility.GetValue<string>(context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form) == "true")
				{
					pageView = PageView.Shared;
				}
				else if (SPRequestParameterUtility.GetValue<string>(context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form) == "false")
				{
					pageView = PageView.Personal;
				}
			}
		}
		return pageView;
	}

	public string ProcessBatchData(string strBatchData)
	{
		using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
		{
			ProcessBatchData(sPXmlTextWriter, strBatchData);
			sPXmlTextWriter.Flush();
		}
		return sPChunkedStringBuffer.ToString();
	}

	internal void ProcessBatchData(XmlTextWriter w, string strBatchData)
	{
		if (SPMeeting.IsMeetingWorkspaceWeb(this))
		{
			MeetingInformation.InitInstanceInfo();
		}
		SPXmlStringCallback pResultCallback = new SPXmlStringCallback(w);
		Request.ProcessBatchData(Url, strBatchData, (ISPDataCallback)(object)pResultCallback);
	}

	public SPListCollection GetListsOfType(SPBaseType baseType)
	{
		return new SPListCollection(this, baseType);
	}

	internal SPListCollection GetListsOfType(SPBaseType baseType, SPBaseType baseTypeAlt, bool bGetRecycleBinCount)
	{
		return new SPListCollection(this, baseType, baseTypeAlt, bGetRecycleBinCount);
	}

	public SPListCollection GetListsOfTemplate(SPListTemplateType templateType)
	{
		return new SPListCollection(this, templateType);
	}

	public SPWebTemplateCollection GetAvailableCrossLanguageWebTemplates()
	{
		ArrayList webTemplatesArray = new ArrayList();
		if (!AllWebTemplatesAllowed)
		{
			XmlNode availableWebTemplateRootXmlNode = GetAvailableWebTemplateRootXmlNode();
			XmlNode lcidXmlNode = GetLcidXmlNode(availableWebTemplateRootXmlNode, "all");
			if (lcidXmlNode != null)
			{
				Hashtable webTemplateUniqueIdHash = new Hashtable();
				uint language = Language;
				bool flag = false;
				try
				{
					SPWebTemplateCollection webTemplates = Site.GetWebTemplates(language);
					flag = FindAvailableWebTemplates(lcidXmlNode, "all", webTemplates, webTemplateUniqueIdHash, webTemplatesArray);
				}
				catch (SPException)
				{
				}
				if (!flag)
				{
					SPLanguageCollection installedLanguages = RegionalSettings.InstalledLanguages;
					foreach (SPLanguage item in installedLanguages)
					{
						language = (uint)item.LCID;
						SPWebTemplateCollection webTemplates2 = Site.GetWebTemplates(language);
						if (FindAvailableWebTemplates(lcidXmlNode, "all", webTemplates2, webTemplateUniqueIdHash, webTemplatesArray))
						{
							break;
						}
					}
				}
			}
		}
		return new SPWebTemplateCollection(webTemplatesArray);
	}

	public SPWebTemplateCollection GetAvailableWebTemplates(uint lcid)
	{
		return GetAvailableWebTemplates(lcid, doIncludeCrossLanguage: true);
	}

	[ClientCallableMethod(Name = "GetAvailableWebTemplates", OperationType = OperationType.Read)]
	public SPWebTemplateCollection GetAvailableWebTemplates(uint lcid, bool doIncludeCrossLanguage)
	{
		SPWebTemplateCollection webTemplates = Site.GetWebTemplates(lcid);
		SPWebTemplateCollection sPWebTemplateCollection = null;
		if (AllWebTemplatesAllowed)
		{
			return webTemplates;
		}
		XmlNode availableWebTemplateRootXmlNode = GetAvailableWebTemplateRootXmlNode();
		Hashtable webTemplateUniqueIdHash = new Hashtable();
		ArrayList webTemplatesArray = new ArrayList();
		XmlNode lcidXmlNode = GetLcidXmlNode(availableWebTemplateRootXmlNode, lcid.ToString(CultureInfo.InvariantCulture));
		if (lcidXmlNode != null)
		{
			FindAvailableWebTemplates(lcidXmlNode, lcid.ToString(CultureInfo.InvariantCulture), webTemplates, webTemplateUniqueIdHash, webTemplatesArray);
		}
		if (doIncludeCrossLanguage)
		{
			XmlNode lcidXmlNode2 = GetLcidXmlNode(availableWebTemplateRootXmlNode, "all");
			if (lcidXmlNode2 != null)
			{
				FindAvailableWebTemplates(lcidXmlNode2, lcid.ToString(CultureInfo.InvariantCulture), webTemplates, webTemplateUniqueIdHash, webTemplatesArray);
			}
		}
		return new SPWebTemplateCollection(webTemplatesArray);
	}

	private bool FindAvailableWebTemplates(XmlNode lcidNode, string lcidDisplayValue, SPWebTemplateCollection allWebTemplates, Hashtable webTemplateUniqueIdHash, ArrayList webTemplatesArray)
	{
		bool result = true;
		XmlNode xmlNode = lcidNode.FirstChild;
		while (xmlNode != null)
		{
			if (string.Compare(xmlNode.LocalName, "webtemplate", StringComparison.OrdinalIgnoreCase) == 0)
			{
				string value = xmlNode.Attributes["name"].Value;
				if (!string.IsNullOrEmpty(value) && !webTemplateUniqueIdHash.ContainsKey(value))
				{
					SPWebTemplate sPWebTemplate = null;
					try
					{
						sPWebTemplate = allWebTemplates[value];
					}
					catch (ArgumentException)
					{
					}
					if (sPWebTemplate != null)
					{
						webTemplateUniqueIdHash.Add(value, value);
						webTemplatesArray.Add(sPWebTemplate);
					}
					else
					{
						result = false;
						ULS.SendTraceTag(926246712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetAvailableWebTemplates(uint) invalid web template ignored: LCID ({0}), WebTemplateId ({1})", lcidDisplayValue, value);
					}
				}
				xmlNode = xmlNode.NextSibling;
				continue;
			}
			throw new XmlException();
		}
		return result;
	}

	private XmlNode GetAvailableWebTemplateRootXmlNode()
	{
		string s = (string)AllProperties["__WebTemplates"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return xmlDocument.DocumentElement;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesParameter)]
	public void SetAvailableCrossLanguageWebTemplates(Collection<SPWebTemplate> webTemplates)
	{
		SetAvailableWebTemplates(webTemplates, 0u, useLcid: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesParameter)]
	public void SetAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid)
	{
		SetAvailableWebTemplates(webTemplates, lcid, useLcid: true);
	}

	private void SetAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid, bool useLcid)
	{
		if (webTemplates == null)
		{
			throw new ArgumentNullException("webTemplates");
		}
		string empty = string.Empty;
		empty = ((!useLcid) ? "all" : lcid.ToString(CultureInfo.InvariantCulture));
		Collection<string> collection = new Collection<string>();
		foreach (SPWebTemplate webTemplate in webTemplates)
		{
			string name = webTemplate.Name;
			if (!collection.Contains(name))
			{
				collection.Add(name);
			}
		}
		string text = (string)AllProperties["__WebTemplates"];
		XmlDocument xmlDocument = null;
		XmlNode xmlNode = null;
		XmlNode xmlNode2 = null;
		if (!string.IsNullOrEmpty(text))
		{
			xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			xmlNode = xmlDocument.DocumentElement;
			xmlNode2 = GetLcidXmlNode(xmlNode, empty);
		}
		else
		{
			xmlDocument = new XmlDocument();
			xmlNode = SPGlobal.CreateNodeAndSetInnerXml(xmlDocument, "webtemplates", string.Empty);
			xmlDocument.AppendChild(xmlNode);
		}
		if (xmlNode2 == null)
		{
			xmlNode2 = SPGlobal.CreateNodeAndSetAttrib(xmlDocument, "lcid", "id", empty);
			xmlNode.AppendChild(xmlNode2);
		}
		else
		{
			xmlNode2.RemoveAll();
			SPGlobal.SetNamedStringItem(xmlDocument, xmlNode2, "id", empty);
		}
		foreach (string item in collection)
		{
			XmlNode newChild = SPGlobal.CreateNodeAndSetAttrib(xmlDocument, "webtemplate", "name", item);
			xmlNode2.AppendChild(newChild);
		}
		AllProperties["__WebTemplates"] = xmlNode.OuterXml;
	}

	private static XmlNode GetLcidXmlNode(XmlNode parentNode, string lcid)
	{
		XmlNode xmlNode = parentNode.FirstChild;
		XmlNode xmlNode2 = null;
		while (xmlNode != null && xmlNode2 == null)
		{
			if (string.Compare(xmlNode.LocalName, "lcid", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(xmlNode.Attributes["id"].Value, lcid, StringComparison.OrdinalIgnoreCase) == 0)
			{
				xmlNode2 = xmlNode;
			}
			xmlNode = xmlNode.NextSibling;
		}
		return xmlNode2;
	}

	public void AllowAllWebTemplates()
	{
		if (AllProperties.ContainsKey("__WebTemplates"))
		{
			AllProperties["__WebTemplates"] = "";
		}
	}

	internal SPWebTemplateCollection GetWebSolutionSpecifiedWebTemplates(uint lcid)
	{
		return new SPWebTemplateCollection(this, lcid);
	}

	[ClientCallableMethod(Name = "GetCatalog", CacheReturnValue = true, OperationType = OperationType.Read)]
	internal SPList GetCatalog_Client(int typeCatalog)
	{
		return GetCatalog((SPListTemplateType)typeCatalog);
	}

	public SPList GetCatalog(SPListTemplateType typeCatalog)
	{
		SPList result = null;
		if (m_catalogs == null)
		{
			m_catalogs = new SPListCollection(this, SPListPropertyFlags.IsCatalog);
			m_catalogs.IncludeRootFolder = Lists.IncludeRootFolder;
			m_catalogs.ListsForCurrentUser = SPUtilityInternal.IsUserAuthenticated;
		}
		foreach (SPList catalog in m_catalogs)
		{
			if (catalog.BaseTemplate == typeCatalog)
			{
				result = catalog;
				break;
			}
		}
		return result;
	}

	internal void InvalidateCatalogsCache()
	{
		m_catalogs = null;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static string OriginalBaseUrl(HttpRequest r)
	{
		string text = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority).ToString() + Microsoft.SharePoint.Utilities.SPUtility.OriginalServerRelativeRequestUrl;
		int num = text.IndexOf("?");
		if (-1 != num)
		{
			return text.Substring(0, num);
		}
		return text;
	}

	public SPSearchResultCollection SearchListItems(string strSearchTerm)
	{
		return SearchListItems(strSearchTerm, 0u, null);
	}

	public SPSearchResultCollection SearchListItems(string strSearchTerm, uint nRowLimit, SPSearchResultCollectionPosition pagePos)
	{
		return new SPSearchResultCollection(this, strSearchTerm, SPSiteSearchScope.ListItems, nRowLimit, pagePos);
	}

	public SPSearchResultCollection SearchDocuments(string strSearchTerm)
	{
		return SearchDocuments(strSearchTerm, 0u, null);
	}

	public SPSearchResultCollection SearchDocuments(string strSearchTerm, uint nRowLimit, SPSearchResultCollectionPosition pagePos)
	{
		return new SPSearchResultCollection(this, strSearchTerm, SPSiteSearchScope.Documents, nRowLimit, pagePos);
	}

	public DataTable GetSiteData(SPSiteDataQuery query)
	{
		uint num = 0u;
		uint num2 = 0u;
		object[,] array = null;
		object pvarColumns = null;
		SP2DSafeArrayWriter sP2DSafeArrayWriter = null;
		DataTable dataTable = null;
		if (query == null)
		{
			throw new ArgumentNullException();
		}
		using (new SPMonitoredScope("GetSiteData", 1000u, new SPSqlQueryCounter(10)))
		{
			sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
			if (query.QueryThrottleMode != SPQueryThrottleOption.Default)
			{
				Request.SetVar(Url, "ThrottleMode", ((uint)query.QueryThrottleMode).ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				Request.SetVar(Url, "ThrottleMode", null);
			}
			Request.CrossListQuery(Url, query.Webs, query.Lists, query.ViewXml, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, out pvarColumns);
			array = sP2DSafeArrayWriter.DataArray;
			num = Math.Min((uint)sP2DSafeArrayWriter.RowCount, query.RowLimit);
			num2 = (uint)sP2DSafeArrayWriter.ColumnCount;
			num = Math.Min(num, query.RowLimit);
			dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			if (array != null)
			{
				object[] array2 = (object[])pvarColumns;
				for (uint num3 = 0u; num3 < num2; num3++)
				{
					string text = Convert.ToString(array2[num3], CultureInfo.InvariantCulture);
					if (text == "ListProperty.ListId")
					{
						text = "ListId";
					}
					else if (text == "ProjectProperty.WebId")
					{
						text = "WebId";
					}
					if (!dataTable.Columns.Contains(text))
					{
						dataTable.Columns.Add(new DataColumn(text, typeof(string)));
					}
				}
				for (uint num4 = 0u; num4 < num; num4++)
				{
					DataRow dataRow = dataTable.NewRow();
					for (uint num5 = 0u; num5 < num2; num5++)
					{
						string text2 = Convert.ToString(array2[num5], CultureInfo.InvariantCulture);
						if (text2 == "ListProperty.ListId")
						{
							text2 = "ListId";
						}
						else if (text2 == "ProjectProperty.WebId")
						{
							text2 = "WebId";
						}
						dataRow[text2] = Convert.ToString(array[num5, num4], CultureInfo.InvariantCulture);
					}
					dataTable.Rows.Add(dataRow);
				}
			}
		}
		return dataTable;
	}

	private void InitPortalServerSettings()
	{
		if (!m_bPortalSettingsInited)
		{
			Request.GetPortalServerSettings(m_strDefaultUrl, bGetParentWebInfo: false, out m_strPortalUrl, out m_strPortalName);
			m_bPortalSettingsInited = true;
		}
	}

	private void InitRareProps()
	{
		if (!m_bRarePropsInited)
		{
			Request.GetRarelyUsedWebProps(m_strDefaultUrl, out m_CurrencyLocaleID);
			m_bRarePropsInited = true;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public DataTable GetUsageData(SPUsageReportType itemType, SPUsagePeriodType periodType)
	{
		return GetUsageData(itemType, periodType, 0, DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0)));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public DataTable GetUsageData(SPUsageReportType itemType, SPUsagePeriodType periodType, int numColsToDisplay, DateTime lastDayToDisplay)
	{
		SPUsage.UsageDetailsInfo usageDetailsInfo = new SPUsage.UsageDetailsInfo(this, itemType, periodType, numColsToDisplay, lastDayToDisplay);
		return usageDetailsInfo.Dt;
	}

	internal object GetWebContentIndexingTimestamps()
	{
		Request.GetWebsWithTimestamps(Url, out var pvarSubwebs);
		return pvarSubwebs;
	}

	internal static SPRecycleBinQuery CreateRecycleBinQuery(string pagingInfo, int rowLimit, bool isAscending, SPRecycleBinOrderBy orderBy, SPRecycleBinItemState itemState)
	{
		SPRecycleBinQuery sPRecycleBinQuery = new SPRecycleBinQuery();
		if (string.IsNullOrEmpty(pagingInfo))
		{
			sPRecycleBinQuery.ItemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
		}
		else
		{
			sPRecycleBinQuery.ItemCollectionPosition = new SPRecycleBinItemCollectionPosition(pagingInfo);
		}
		sPRecycleBinQuery.OrderBy = orderBy;
		sPRecycleBinQuery.RowLimit = rowLimit;
		sPRecycleBinQuery.ItemState = itemState;
		sPRecycleBinQuery.IsAscending = isAscending;
		return sPRecycleBinQuery;
	}

	[ClientCallableMethod(Name = "GetRecycleBinItems", OperationType = OperationType.Read)]
	internal SPRecycleBinItemCollection GetRecycleBinItems_Client(string pagingInfo, int rowLimit, bool isAscending, SPRecycleBinOrderBy orderBy, SPRecycleBinItemState itemState)
	{
		SPRecycleBinQuery query = CreateRecycleBinQuery(pagingInfo, rowLimit, isAscending, orderBy, itemState);
		return GetRecycleBinItems(query);
	}

	[ClientCallableMethod(Name = "GetRecycleBinItemsByQueryInfo", OperationType = OperationType.Read)]
	internal SPRecycleBinItemCollection GetRecycleBinItemsByQueryInfo_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRecycleBinQueryInformation queryInfo)
	{
		SPRecycleBinQuery query = SPRecycleBinQuery.FromRecycleBinQueryInformation(queryInfo);
		return GetRecycleBinItems(query);
	}

	public SPRecycleBinItemCollection GetRecycleBinItems(SPRecycleBinQuery query)
	{
		return SPRecycleBinUtility.GetRecycleBinItems(null, this, query);
	}

	internal SPRecycleBinItemCollection GetRecycleBinItems(bool showOnlyMyItems)
	{
		return new SPRecycleBinItemCollection(this, showOnlyMyItems);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public void InsertAlertEvent(Guid key, string eventData, int eventType, SPReusableAcl reusableAcl)
	{
		if (reusableAcl == null)
		{
			throw new ArgumentNullException("reusableAcl");
		}
		InsertAlertEvent(key, eventData, eventType, reusableAcl.Buffer);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void InsertAlertEvent(Guid key, string eventData, int eventType, byte[] acl)
	{
		eventType &= 0xFFF;
		Request.InsertAlertEvent(Url, eventType, Site.ID, ID, key, 0u, "itemName", CurrentUser.Name, eventData, acl, CurrentUser.ID);
	}

	private void WriteWebUsersXml(XmlTextWriter w)
	{
		w.WriteStartElement("Users");
		foreach (SPUser siteAdministrator in SiteAdministrators)
		{
			siteAdministrator.GetXml(w, writeUserKey: true);
		}
		foreach (SPUser user in Users)
		{
			if (!user.IsSiteAdmin)
			{
				user.GetXml(w, writeUserKey: true);
			}
		}
		w.WriteEndElement();
	}

	internal Hashtable GetListRootsFromWeb()
	{
		Hashtable hashtable = new Hashtable();
		try
		{
			SPListCollection lists = Lists;
			lists.IncludeRootFolder = true;
			foreach (SPList item in lists)
			{
				if (!hashtable.Contains(item.RootFolder.Url))
				{
					hashtable.Add(item.RootFolder.Url, 0);
				}
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception)
		{
		}
		return hashtable;
	}

	internal bool IsFolderExcluded(SPFolder folder)
	{
		if (!folder.Name.StartsWith("_", StringComparison.CurrentCulture) && !folder.Name.StartsWith("images", StringComparison.CurrentCulture))
		{
			return 0 == string.Compare(folder.Name, "m", StringComparison.CurrentCulture);
		}
		return true;
	}

	private string GetWebAuthor()
	{
		try
		{
			return Author.Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	internal uint GetCRC()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(NoCrawl.ToString());
		stringBuilder.Append(ASPXPageIndexMode.ToString());
		if (ASPXPageIndexMode == WebASPXPageIndexMode.Automatic)
		{
			stringBuilder.Append(AllowAutomaticASPXPageIndexing.ToString());
		}
		stringBuilder.Append(SearchVersion.ToString(CultureInfo.InvariantCulture));
		return (uint)stringBuilder.ToString().GetHashCode();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void Search_GetXml(XmlTextWriter w, bool fEnumerate)
	{
		if (!SPKillSwitch.IsActivated(ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") && NoCrawl)
		{
			ULS.SendTraceTag(24949850u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The web with ID {0} is set with NoCrawl = true. Send empty XML.", ID.ToString("B"));
			if (!SPKillSwitch.IsActivated(SendDoNotCrawlForNoIndexableContent, "10/19/2017", "CPS - send do not crawl for non-indexable content"))
			{
				w.WriteStartElement("DoNotCrawl");
				w.WriteEndElement();
				return;
			}
			throw new SPException("The web is set with NoCrawl = true, should not be crawled.", -2130575225);
		}
		Guid id = new Guid("17ce30d6-5be7-4b66-8ca8-a2b0b0683cc5");
		DateTime lastItemModifiedDate = LastItemModifiedDate;
		w.WriteStartElement("Web");
		w.WriteStartElement("Metadata");
		w.WriteAttributeString("URL", NonHostHeaderUrl);
		w.WriteAttributeString("LastModified", lastItemModifiedDate.ToString("u"));
		w.WriteAttributeString("Created", Created.ToString("u"));
		w.WriteAttributeString("ID", ID.ToString("B"));
		w.WriteAttributeString("Title", TitleNoResource);
		if (!SPKillSwitch.IsActivated(id, "02/05/2018", "CPS - Send title and description with LCID check "))
		{
			w.WriteAttributeString("Description", DescriptionNoResource);
		}
		else
		{
			w.WriteAttributeString("Description", Description);
		}
		w.WriteAttributeString("LogoURL", SiteLogoUrl);
		w.WriteAttributeString("LogoDescription", SiteLogoDescription);
		w.WriteAttributeString("Author", GetWebAuthor());
		w.WriteAttributeString("Language", Language.ToString());
		w.WriteAttributeString("CRC", GetCRC().ToString());
		w.WriteAttributeString("NoIndex", NoCrawl.ToString());
		string welcomePage = RootFolder.WelcomePage;
		w.WriteAttributeString("DefaultHomePage", welcomePage);
		try
		{
			SPFile sPFile = new SPFile(this, welcomePage);
			if (sPFile != null)
			{
				w.WriteAttributeString("DefaultHomePageScopeId", sPFile.ScopeId.ToString("B"));
			}
			SPFile file = GetFile(Url + "/" + welcomePage);
			Guid documentLibraryId = file.DocumentLibraryId;
			Guid uniqueId = file.UniqueId;
			if (documentLibraryId != Guid.Empty && uniqueId != Guid.Empty)
			{
				w.WriteAttributeString("DefaultHomePageListId", documentLibraryId.ToString("B"));
				w.WriteAttributeString("DefaultHomePageItemId", uniqueId.ToString("B"));
			}
		}
		catch
		{
		}
		w.WriteAttributeString("WebTemplate", WebTemplate);
		w.WriteAttributeString("UIVersion", UIVersion.ToString(CultureInfo.InvariantCulture));
		bool flag = !(Site.WebApplication is SPAdministrationWebApplication) && Site.WebApplication.IsAnonymousEnabledOnAnyZone() && SPSecurity.WebConfigAllowsAnonymous;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			bool flag2 = (AnonymousPermMask64 & SPBasePermissions.ViewListItems) != 0;
			w.WriteAttributeString("ExternalSecurity", false.ToString());
			w.WriteAttributeString("ScopeID", RoleAssignments.Id.ToString("B"));
			if (flag)
			{
				w.WriteAttributeString("AllowAnonymousAccess", AllowAnonymousAccess.ToString(CultureInfo.InvariantCulture));
				w.WriteAttributeString("AnonymousViewListItems", flag2.ToString(CultureInfo.InvariantCulture));
				w.WriteAttributeString("AnonymousPermMask", AnonymousPermMask64.ToString("d"));
			}
			else
			{
				w.WriteAttributeString("AllowAnonymousAccess", false.ToString());
				w.WriteAttributeString("AnonymousViewListItems", false.ToString());
				w.WriteAttributeString("AnonymousPermMask", SPBasePermissions.EmptyMask.ToString("d"));
			}
			w.WriteAttributeString("AnonymousPermMaskRaw", AnonymousPermMask64.ToString("d"));
		}
		SPGlobal.SearchXMLHelper.WriteIndexedProperties(w, IndexedPropertyKeys, AllProperties);
		w.WriteEndElement();
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			WriteWebUsersXml(w);
			w.WriteStartElement("ACL");
			RoleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
			w.WriteEndElement();
		}
		w.WriteStartElement("Webs");
		if (fEnumerate)
		{
			foreach (SPWeb web in Webs)
			{
				try
				{
					if (SPKillSwitch.IsActivated(ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") || !web.NoCrawl)
					{
						string nonHostHeaderUrl = web.NonHostHeaderUrl;
						string value = web.ID.ToString("B");
						w.WriteStartElement("Web");
						w.WriteAttributeString("URL", nonHostHeaderUrl);
						w.WriteAttributeString("ID", value);
						w.WriteAttributeString("LastModified", lastItemModifiedDate.ToString("u"));
						w.WriteEndElement();
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(18216961u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing subweb XML in GetWebXml for Web {0}. {1}", Url, ex2);
				}
				finally
				{
					web?.Close();
				}
			}
		}
		w.WriteEndElement();
		w.WriteStartElement("Lists");
		if (fEnumerate)
		{
			foreach (SPList list in Lists)
			{
				try
				{
					if ((SPKillSwitch.IsActivated(ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") || !list.NoCrawl) && !list.Hidden)
					{
						string value2 = list.ID.ToString("B");
						string value3 = list.LastItemModifiedDate.ToString("u");
						string value4 = ((list.DefaultViewUrl == null) ? list.RootFolderUrl : list.DefaultViewUrl);
						w.WriteStartElement("List");
						w.WriteAttributeString("ID", value2);
						w.WriteAttributeString("LastModified", value3);
						w.WriteAttributeString("DefaultViewUrl", value4);
						w.WriteEndElement();
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(18216962u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing list XML in GetWebXml for Web {0}. {1}", Url, ex4);
				}
			}
		}
		w.WriteEndElement();
		w.WriteEndElement();
	}

	internal void UpgradeWebNavigationListTemplateType()
	{
		try
		{
			if (Site.ContentDatabase.SupportsNavNodeListTemplateTypeUpgrade)
			{
				int num = 0;
				SqlParameter UpdatedNavLinkCount;
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateListTemplateTypeForNavNodes(Site.ID, ID, out UpdatedNavLinkCount);
				sPSqlCommand.CommandTimeout = 0;
				Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
				if (sPSqlCommand.ReturnValue == 0)
				{
					num = (int)UpdatedNavLinkCount.Value;
					ULS.SendTraceTag(24479625u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "UpgradeWebNavigationListTemplateType is done for web: {0}, updated nav link count: {1}", ID, num);
				}
				else
				{
					ULS.SendTraceTag(24479626u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "UpgradeWebNavigationListTemplateType encounted error, return value: {0}", sPSqlCommand.ReturnValue);
				}
				return;
			}
			ULS.SendTraceTag(24479627u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "ContentDB does not support NavNodeListTemplateTypeUpgrade");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24479628u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "UpgradeWebNavigationListTemplateType, exception: {0}", ex);
		}
	}

	public SPChangeCollection GetChanges()
	{
		return GetChanges(new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true));
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit)
	{
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: true, AllChangeTypes: true);
		sPChangeQuery.ChangeTokenStart = changeToken;
		sPChangeQuery.ChangeTokenEnd = changeTokenEnd;
		sPChangeQuery.IgnoreStartTokenNotFoundError = ignoreStartNotFoundError;
		sPChangeQuery.FetchLimit = fetchLimit;
		return new SPChangeCollection(this, sPChangeQuery);
	}

	public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
	{
		return GetChanges(changeToken, changeTokenEnd, ignoreStartNotFoundError: false, 1000L);
	}

	[ClientCallable]
	public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
	{
		uint startTag;
		uint successTag;
		uint unexpectedFailureTag;
		if (RESTfulOperationContext.Current != null)
		{
			startTag = TaggingUtilities.ReserveTag(19232971u);
			successTag = TaggingUtilities.ReserveTag(19232972u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(19232973u);
		}
		else
		{
			startTag = TaggingUtilities.ReserveTag(19232974u);
			successTag = TaggingUtilities.ReserveTag(19232975u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(19232976u);
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebGetChanges", startTag, successTag, unexpectedFailureTag);
		try
		{
			SPChangeCollection result = new SPChangeCollection(this, query);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	internal void Invalidate(SPContentTypeClass @class)
	{
		if (@class == SPContentTypeClass.Field)
		{
			m_flds = null;
			m_fldsAll = null;
		}
		else
		{
			m_cts = null;
			m_ctsAll = null;
		}
	}

	internal void InvalidateReadonlyPart(SPContentTypeClass @class)
	{
		if (@class == SPContentTypeClass.Field)
		{
			m_fldsAll = null;
		}
		else
		{
			m_ctsAll = null;
		}
	}

	internal void PinResource(object obj)
	{
		if (m_hdPinned == null)
		{
			m_hdPinned = new HybridDictionary();
		}
		m_hdPinned[obj] = true;
	}

	internal void UnpinResource(object obj)
	{
		if (!m_bReleasingPinnedResources && m_hdPinned != null && m_hdPinned.Contains(obj))
		{
			m_hdPinned.Remove(obj);
		}
	}

	internal void ReleasePinnedResource()
	{
		if (m_hdPinned != null)
		{
			try
			{
				m_bReleasingPinnedResources = true;
				foreach (IReleaseResource key in m_hdPinned.Keys)
				{
					key.Release();
				}
			}
			finally
			{
				m_bReleasingPinnedResources = false;
			}
			m_hdPinned = null;
		}
		object obj = SPThreadContext.Get("TotalCoordinatedStreamBufferDiskAllocs");
		if (obj != null)
		{
			long num = (long)obj;
			ULS.SendTraceTag(2229890u, ULSCat.msoulscat_WSS_Files, (num > 100) ? ULSTraceLevel.Medium : ULSTraceLevel.VerboseEx, "Disk allocations made for file operations: {0}.", num);
		}
	}

	private static SPWebProvisioningProvider GetProvisioningProvider(string sProvisionAssembly, string sProvisionClass)
	{
		Assembly assembly = null;
		Type type = null;
		try
		{
			assembly = Assembly.Load(sProvisionAssembly);
			type = assembly.GetType(sProvisionClass, throwOnError: true, ignoreCase: false);
			object obj = Activator.CreateInstance(type);
			return (SPWebProvisioningProvider)obj;
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException(SPResource.GetString("ProvisionFailLoadAssembly", sProvisionClass, sProvisionAssembly) + ": " + ex.Message);
		}
	}

	private void DoProvisioningCallback(string sProvisionAssembly, string sProvisionClass, string sProvisionData)
	{
		SPWebProvisioningProvider provisioningProvider = GetProvisioningProvider(sProvisionAssembly, sProvisionClass);
		SPWebProvisioningProperties sPWebProvisioningProperties = new SPWebProvisioningProperties();
		sPWebProvisioningProperties.Web = this;
		sPWebProvisioningProperties.Data = sProvisionData;
		provisioningProvider.Provision(sPWebProvisioningProperties);
	}

	private void SyncNewLists(bool bCreateFromSTP)
	{
		IDictionary<Guid, bool> dictionary = ListIdsToFixup();
		foreach (SPList list in Lists)
		{
			if (!dictionary.ContainsKey(list.ID))
			{
				dictionary[list.ID] = false;
			}
		}
		foreach (KeyValuePair<Guid, bool> item in dictionary)
		{
			SPList sPList2 = Lists[item.Key];
			if (sPList2.Version > 0)
			{
				Request.ClearListCache();
			}
			if (item.Value)
			{
				sPList2.FixFieldsFromColumnTemplate();
				SPContentType.SyncNewList(sPList2, bCreateFromSTP);
				Lists.FixEventReceivers(sPList2.ID);
			}
			else
			{
				if (sPList2.ContentTypes.Count <= 0)
				{
					continue;
				}
				foreach (SPContentType contentType in sPList2.ContentTypes)
				{
					AvailableContentTypes[contentType.Id.Parent]?.CopyWorkflowAssociationsTo(contentType);
				}
			}
		}
	}

	internal void ResetContentTypeOrderCache()
	{
		m_strCtoFolderUrl = null;
		m_strContentTypeOrder = null;
	}

	internal void SetCtoFolderUrl(string url)
	{
		m_strCtoFolderUrl = url;
	}

	internal string GetContentTypeOrder(string serverRelativeUrl)
	{
		if (m_strCtoFolderUrl != null && serverRelativeUrl == m_strCtoFolderUrl)
		{
			if (m_strContentTypeOrder == null)
			{
				return string.Empty;
			}
			return m_strContentTypeOrder;
		}
		return null;
	}

	private IDictionary<Guid, bool> ListIdsToFixup()
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetListIdsToSync(Site.ID, ID);
		using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			dictionary[(Guid)sqlDataReader[0]] = true;
		}
		return dictionary;
	}

	internal Guid GetWebIdOfList(Guid lid)
	{
		SqlSession sqlSession = Site.SqlSession;
		Guid result = Guid.Empty;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWebIdOfListId(Site.ID, lid);
		using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand))
		{
			while (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					result = sqlDataReader.GetGuid(0);
					break;
				}
			}
		}
		return result;
	}

	internal SP2DSafeArrayWriter FetchActiveFeaturesFromRequest(SPFeatureScope scope)
	{
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		Request.FetchActiveFeaturesFromSessionCache(Url, (int)scope, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
		return sP2DSafeArrayWriter;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentsById(Guid[] componentIds)
	{
		if (!SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
		IClientSideComponentManifestReader clientSideComponentManifestReader = null;
		clientSideComponentManifestReader = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestReader() : RacerUtility.Instantiate<IClientSideComponentManifestReader>(ClientSideComponentManifestReaderClassName, "SPWeb.GetClientSideComponentsById"));
		if (!SPKillSwitch.IsActivated(new Guid("{1CE45860-9D47-4F98-822A-BC9D9C5AFCC6}"), "2017/6/28", "Reduce amount of API on the manifest reader"))
		{
			return clientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(componentIds, this).Items;
		}
		return clientSideComponentManifestReader.GetClientSideComponentQueryResultCollectionItems(componentIds, this);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponents(SPClientSideComponentIdentifier[] components)
	{
		if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
		{
			foreach (SPClientSideComponentIdentifier sPClientSideComponentIdentifier in components)
			{
				if (!Guid.TryParse(sPClientSideComponentIdentifier.Id, out var _))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Component id is not a valid Guid: Id: {0}", new object[1] { sPClientSideComponentIdentifier.Id }));
				}
				if (!string.IsNullOrEmpty(sPClientSideComponentIdentifier.Version) && !Version.TryParse(sPClientSideComponentIdentifier.Version, out var _))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Component version is not a valid version: Id: {0}, version: {1}", new object[2] { sPClientSideComponentIdentifier.Id, sPClientSideComponentIdentifier.Version }));
				}
			}
			SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = SPClientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(components, this);
			return clientSideComponentQueryResultCollection.Items;
		}
		Guid[] componentIds;
		try
		{
			componentIds = components.Select((SPClientSideComponentIdentifier c) => new Guid(c.Id)).ToArray();
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("Component ids are not GUIDs", "components", innerException);
		}
		return GetClientSideComponentsById(componentIds);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public IList<SPClientSideComponentQueryResult> GetClientSideWebParts(bool includeErrors = false)
	{
		if (!SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
		IClientSideComponentManifestReader clientSideComponentManifestReader = null;
		clientSideComponentManifestReader = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestReader() : RacerUtility.Instantiate<IClientSideComponentManifestReader>(ClientSideComponentManifestReaderClassName, "SPWeb.GetClientSideWebParts"));
		return new ReadOnlyCollection<SPClientSideComponentQueryResult>(clientSideComponentManifestReader.GetClientSideWebParts(this, includeErrors));
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.All, OperationType = OperationType.Read, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal StorageEntity GetStorageEntity(string key)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage))
		{
			StorageEntityManager storageEntityManager = new StorageEntityManager(this);
			return storageEntityManager.GetStorageEntity(key);
		}
		return null;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void SetStorageEntity(string key, string value, string description, string comments)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage))
		{
			StorageEntityManager storageEntityManager = new StorageEntityManager(this);
			storageEntityManager.SetStorageEntity(key, value, description, comments);
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal void RemoveStorageEntity(string key)
	{
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage))
		{
			StorageEntityManager storageEntityManager = new StorageEntityManager(this);
			storageEntityManager.RemoveStorageEntity(key);
		}
	}

	internal SPUserCustomActionCollection GetUserCustomActionsIfExists()
	{
		if (m_UserCustomActions == null && !HasWebScopedUserCustomActions)
		{
			return null;
		}
		return UserCustomActions;
	}

	internal SP2DSafeArrayWriter GetUserCustomActionsFromSessionCache(Guid scopeId, SPUserCustomActionScope scope)
	{
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		Request.GetUserCustomActionsFromSessionCache(Url, scopeId, (int)scope, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter);
		return sP2DSafeArrayWriter;
	}

	internal void GetMetadataForUrl(string relUrl, SPResourcePath path, int mondoProcHint, out Guid listId, out int itemId, out int typeOfObject, out object fileOrFolder)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Request.GetMetadataForUrl(relUrl, SPResourcePath.ToStorePath(path), mondoProcHint, out listId, out itemId, out typeOfObject, out fileOrFolder);
	}

	internal void ForceDeleteList(string url)
	{
		string serverRelativeUrlFromUrl = GetServerRelativeUrlFromUrl(url);
		Request.ForceDeleteList(ServerRelativeUrl, serverRelativeUrlFromUrl);
	}

	internal void SetUIVersion(int value, bool setMasterPage)
	{
		InitWeb();
		if (!Enum.IsDefined(typeof(SPValidUIVersion), value) || value > 255)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		if (setMasterPage)
		{
			ULS.SendTraceTag(1667641461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting UIVersion '{0}' on web url '{1}'", value.ToString(CultureInfo.InvariantCulture), Url);
			m_bIsDirty = true;
			if (setMasterPage)
			{
				if (value == 4)
				{
					if (WebTemplateId == 2)
					{
						SwitchMasterPages("v15master", "v15customMaster", "v4master", "v4customMaster", "mwsdefaultv4.master");
					}
					else
					{
						SwitchMasterPages("v15master", "v15customMaster", "v4master", "v4customMaster", "v4.master");
					}
				}
				else if (WebTemplateId == 2)
				{
					SwitchMasterPages("v4master", "v4customMaster", "v15master", "v15customMaster", "mwsdefaultv15.master");
				}
				else
				{
					SwitchMasterPages("v4master", "v4customMaster", "v15master", "v15customMaster", "seattle.master");
				}
			}
		}
		m_uiVersion = value;
	}

	internal void SwitchMasterPages(string strOldMaster, string strOldCustom, string strNewMaster, string strNewCustom, string strDefault)
	{
		InitWeb();
		string value;
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(MasterUrl, ServerRelativeUrl))
		{
			try
			{
				value = GetWebRelativeUrlFromUrl(MasterUrl);
			}
			catch (ArgumentException)
			{
				value = MasterUrl;
			}
		}
		else
		{
			value = MasterUrl;
		}
		string value2;
		if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(CustomMasterUrl, ServerRelativeUrl))
		{
			try
			{
				value2 = GetWebRelativeUrlFromUrl(CustomMasterUrl);
			}
			catch (ArgumentException)
			{
				value2 = CustomMasterUrl;
			}
		}
		else
		{
			value2 = CustomMasterUrl;
		}
		AllProperties[strOldMaster] = value;
		AllProperties[strOldCustom] = value2;
		if (string.IsNullOrEmpty(Properties[strNewMaster]))
		{
			SPList sPList = null;
			sPList = GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (sPList == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string serverRelativeUrl = ServerRelativeUrl;
				stringBuilder.Append(serverRelativeUrl);
				if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
				{
					stringBuilder.Append("/");
				}
				stringBuilder.Append("_catalogs/masterpage");
				throw new SPException(SPResource.GetString("MasterPageGalleryNotFoundError", stringBuilder.ToString()));
			}
			string text = sPList.RootFolder.ServerRelativeUrl + "/" + strDefault;
			SPFile file = GetFile(text);
			if (file == null || !file.Exists)
			{
				throw new SPException(SPResource.GetString("DefaultMasterPageNotFoundError", text));
			}
			MasterUrl = text;
		}
		else
		{
			MasterUrl = GetServerRelativeUrlFromUrl(AllProperties[strNewMaster] as string);
		}
		if (!string.IsNullOrEmpty(AllProperties[strNewCustom] as string))
		{
			CustomMasterUrl = GetServerRelativeUrlFromUrl(AllProperties[strNewCustom] as string);
		}
		else
		{
			CustomMasterUrl = MasterUrl;
		}
	}

	internal void ClearMasterCssCaches()
	{
		Microsoft.SharePoint.Utilities.SPUtility.ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(Site.ID);
			SPWeb sPWeb = sPSite.OpenWeb(ID);
			SPWebCollection subwebsForCurrentUser = sPWeb.GetSubwebsForCurrentUser();
			foreach (SPWeb item in subwebsForCurrentUser)
			{
				if (!item.IsAppWeb)
				{
					item.Close();
				}
				else
				{
					item.ClientTag++;
					item.Update();
					item.Close();
				}
			}
			sPWeb.Close();
		});
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareObject", ID = "3291621c-f15c-4a9d-ab1e-179fc1f4b8a6")]
	internal static SharingResult ShareObject(string url, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles)
	{
		return UnsafeShareObject(url, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody, useSimplifiedRoles, bypassNoScriptCheck: false);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.UnshareObject", ID = "971e0ccb-7370-43fe-a3df-06a84f450d28")]
	internal static SharingResult UnsafeShareObject(string url, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles, bool bypassNoScriptCheck)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Role", roleValue);
		dictionary.Add("propagateAcl", propagateAcl);
		dictionary.Add("sendEmail", sendEmail);
		dictionary.Add("includeAnonymousLinkInEmail", includeAnonymousLinkInEmail);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.ShareObject", TaggingUtilities.ReserveTag(6907906u), TaggingUtilities.ReserveTag(6907907u), TaggingUtilities.ReserveTag(6907908u), SPLogType.Engagement, properties);
		SharingResult sharingResult = null;
		try
		{
			try
			{
				ULS.SendTraceTag(16843279u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Calling SPWeb.GetObjectSharingContext with Url = {0} and bypassNoScriptCheck = {1}", url, bypassNoScriptCheck);
				ObjectSharingContext objectSharingContext = UnsafeGetObjectSharingContext(url, groupId, useSimplifiedRoles, bypassNoScriptCheck, retrieveSharingInformation: false);
				SPContext.Current.RegisterForDisposal(objectSharingContext);
				if (!SPSharingUtility.IsLegacySharingUrl(url))
				{
					if (objectSharingContext.IsPersonalSiteDocLib)
					{
						ULS.SendTraceTag(19922977u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.UnsafeShareObject: UnsafeShareObject called to share ODB DocLib");
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19922978u), "Sharing ODB DocLib is not allowed.");
						throw new NotSupportedException();
					}
					if (objectSharingContext.IsPersonalSiteWeb)
					{
						ULS.SendTraceTag(19922979u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.UnsafeShareObject: UnsafeShareObject called to share ODB web");
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19923008u), "Sharing ODB web is not allowed.");
						throw new NotSupportedException();
					}
				}
				sharingResult = ShareObjectInternal(objectSharingContext, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody);
				if (objectSharingContext.IsPersonalSiteDocLib)
				{
					ULS.SendTraceTag(18096129u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.UnsafeShareObject: Personal site doc lib was shared.");
					SPReliabilityMonitorBase.WriteUsageTag(18356312u, "Personal site doc lib shared");
				}
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("shareMode", sharingResult.ShareMode);
				dictionary2.Add("objectType", objectSharingContext.UIMode);
				dictionary2.Add("numberOfExternalUsers", sharingResult.NumberOfExternalUsers);
				dictionary2.Add("numberOfGroups", sharingResult.NumberOfGroups);
				dictionary2.Add("numberOfUsers", sharingResult.NumberOfUsers);
				dictionary2.Add("webTemplate", (objectSharingContext.Web != null) ? objectSharingContext.Web.WebTemplateId : (-1));
				dictionary2.Add("isCrossSiteRequest", objectSharingContext.Web != null && objectSharingContext.Web.ID != SPContext.Current.Web.ID);
				Dictionary<string, object> properties2 = dictionary2;
				sPReliabilityMonitor.Success(properties2);
			}
			catch (SPQueryThrottledException ex)
			{
				sharingResult = new SharingResult(ex.Message, SharingOperationStatusCode.UnknowError);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755107u), ex);
			}
			catch (SPException ex2)
			{
				if (sharingResult == null)
				{
					sharingResult = new SharingResult();
				}
				sharingResult.ErrorMessage = ex2.Message;
				switch (ex2.ErrorCode)
				{
				case -2130575136:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6940750u), "SPWeb.ShareObject: No resolved users");
					sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
					break;
				case -2130575276:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957709u), "SPWeb.ShareObject: User does not exist");
					sharingResult.StatusCode = SharingOperationStatusCode.UserDoesNotExist;
					break;
				case -2130575139:
				case -2130575138:
					sharingResult.StatusCode = SharingOperationStatusCode.CrossSiteRequestNotSupported;
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6940751u), "SPWeb.ShareObject: Unable to use SPRemoteWeb.");
					break;
				case -2130575137:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6940752u), "SPWeb.ShareObject: Insufficient permissions.");
					sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
					break;
				case -2130575133:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18384913u), "SPWeb.ShareObject: Email body too long.");
					sharingResult.StatusCode = SharingOperationStatusCode.EmailBodyTooLong;
					break;
				case -2147023556:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202646u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.ListUniqueScopesExceeded;
					break;
				case -2130575132:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19277659u), ex2, properties);
					sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
					break;
				case -2146232832:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755136u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.NestedGroupsNotSupported;
					break;
				case -2130575252:
				case -2130575251:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20205982u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					break;
				case -2147024684:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992845u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
					break;
				case -2147023080:
				case -2130575282:
				case -2130575260:
				case -2130245277:
				case -2130239147:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24164577u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.QuotaExceeded;
					break;
				case -2130575336:
				case -2130575335:
				case -2130575334:
				case -2130575333:
				case -2130575332:
				case -2130575331:
				case -2130575330:
				case -2130575329:
				case -2130575328:
				case -2130575327:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24164578u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.InvalidValue;
					break;
				case -2147352566:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798664u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.TooManyChildItemsWithUniqueScopes;
					sharingResult.ErrorMessage = SPSharingUtility.GetResourceString("aclinv_ErrorMsg_TooManySubscopes");
					break;
				default:
					ULS.SendTraceTag(20288723u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected SPException while sharing object. Exception: {0}", ex2);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6940753u), ex2);
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					break;
				}
			}
			catch (NotSupportedException ex3)
			{
				sharingResult = new SharingResult(ex3.Message, SharingOperationStatusCode.ObjectNotSupported);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755137u), ex3);
			}
			catch (InvalidOperationException ex4)
			{
				if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex4, out var r))
				{
					switch (r)
					{
					case ShareByLinkFailureReason.ForceCheckoutEditLink:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738056u), "ForceCheckoutEditLink");
						break;
					case ShareByLinkFailureReason.Disabled:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738057u), "ShareByLink Disabled");
						break;
					case ShareByLinkFailureReason.NotSupportedByWOPI:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738058u), "NotSupportedByWOPI");
						break;
					case ShareByLinkFailureReason.ListItemNotFound:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738059u), ex4);
						break;
					case ShareByLinkFailureReason.ListItemNotShareableByLink:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738060u), ex4);
						break;
					case ShareByLinkFailureReason.ParentListIsPrivate:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738061u), "ParentListIsPrivate");
						break;
					case ShareByLinkFailureReason.DocLibIsCatalog:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738062u), "DocLibIsCatalog");
						break;
					case ShareByLinkFailureReason.IRMIsEnabled:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738063u), "IRMIsEnabled");
						break;
					case ShareByLinkFailureReason.NonClaimsWebapp:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738064u), "NonClaimsWebapp");
						break;
					case ShareByLinkFailureReason.ParentListIsNull:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738065u), ex4);
						break;
					case ShareByLinkFailureReason.RoledefinitionNotFound:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738066u), ex4);
						break;
					case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738067u), "AnonymousEditLinkNotAllowedByTenant");
						break;
					case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738068u), "UserBlockedByWhoCanShareSettings");
						break;
					case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738069u), "DocumentIsProtectedByDLP");
						break;
					default:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738070u), ex4);
						break;
					}
				}
				else if (ex4.Data != null && ex4.Data.Contains(ObjectSharingContext.ShareFailureKey))
				{
					switch (ex4.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?)
					{
					case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780175u), ex4);
						break;
					case ObjectSharingContext.ShareFailure.SharingAnonymousLink:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22902609u), ex4);
						break;
					case ObjectSharingContext.ShareFailure.InvitationNotSent:
						if (ex4.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex4.Data[ObjectSharingContext.ExpectedShareFailureKey])
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20514013u), ex4);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755138u), ex4);
						}
						break;
					case ObjectSharingContext.ShareFailure.SharingToBlockedDomain:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508169u), ex4, properties);
						break;
					case ObjectSharingContext.ShareFailure.SharingToInvalidEmail:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508170u), ex4, properties);
						break;
					case ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508171u), ex4, properties);
						break;
					case ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508172u), ex4, properties);
						break;
					case ObjectSharingContext.ShareFailure.InvalidPermissionLevel:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508173u), ex4, properties);
						break;
					default:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755139u), ex4);
						break;
					}
				}
				else
				{
					ULS.SendTraceTag(20288724u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected InvalidOperationException while sharing object. Exception: {0}", ex4);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755140u), ex4);
				}
				sharingResult = new SharingResult(ex4.Message, SharingOperationStatusCode.UnknowError);
			}
			catch (UnauthorizedAccessException ex5)
			{
				sharingResult = new SharingResult(ex5.Message, SharingOperationStatusCode.AccessDenied);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755141u), ex5);
			}
			catch (Exception ex6)
			{
				if (sharingResult == null)
				{
					sharingResult = new SharingResult();
				}
				sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
				sharingResult.ErrorMessage = ex6.Message;
				sPReliabilityMonitor.UnexpectedFailure(ex6);
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(20288725u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while sharing object. Exception: {0}", ex7);
		}
		return sharingResult;
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ForwardObjectLink", AlternateNotImplemented = true, ID = "f9c5df38-4ea4-4ac7-b4d9-c91a524799e5")]
	internal static SharingResult ForwardObjectLink(string url, string peoplePickerInput, string emailSubject, string emailBody)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.ForwardObjectLink", TaggingUtilities.ReserveTag(7639577u), TaggingUtilities.ReserveTag(7639578u), TaggingUtilities.ReserveTag(7639579u));
		SharingResult sharingResult = null;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			ObjectSharingContext objectSharingContext = GetObjectSharingContext(url, 0, useSimplifiedRoles: false, retrieveSharingInformation: false);
			SPContext.Current.RegisterForDisposal(objectSharingContext);
			dictionary.Add("WebId", objectSharingContext.Web.ID);
			dictionary.Add("SiteId", objectSharingContext.Web.Site.ID);
			sharingResult = ForwardObjectLinkInternal(objectSharingContext, peoplePickerInput, emailSubject, emailBody);
			sPReliabilityMonitor.Success(dictionary);
		}
		catch (SPException ex)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.ErrorMessage = ex.Message;
			switch (ex.ErrorCode)
			{
			case -2130575136:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7639580u), "SPWeb.ForwardObjectLink: No resolved users", dictionary);
				sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
				break;
			case -2130575139:
			case -2130575138:
				sharingResult.StatusCode = SharingOperationStatusCode.CrossSiteRequestNotSupported;
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7639581u), "SPWeb.ForwardObjectLink: Unable to use SPRemoteWeb.", dictionary);
				break;
			case -2130575137:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7639582u), "SPWeb.ForwardObjectLink: Insufficient permissions.", dictionary);
				sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7639583u), ex, dictionary);
				sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
				break;
			}
		}
		catch (InvalidOperationException ex2)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
			sharingResult.ErrorMessage = ex2.Message;
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16814356u), "SPWeb.ForwardObjectLink: Invalid operation exception.", dictionary);
		}
		catch (Exception ex3)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
			sharingResult.ErrorMessage = ex3.Message;
			sPReliabilityMonitor.UnexpectedFailure(ex3, dictionary);
		}
		return sharingResult;
	}

	internal static SharingResult ShareObjectInternal(ObjectSharingContext context, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody)
	{
		ArrayList pickerEntities = SPSharingUtility.GetPickerEntities(context.PickerSettings, peoplePickerInput);
		if (pickerEntities.Count == 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SPWeb.ShareObjectInternal: no resolved users. ShareByEmailEnabled: {0}, CanPickerAcceptAnyEmail: {1} PickerInput: {2}", new object[3]
			{
				context.Settings.ShareByEmailEnabled,
				context.PickerSettings.AcceptAnyEmailAddresses,
				peoplePickerInput
			});
			ULS.SendTraceTag(6890643u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			SPReliabilityMonitorBase.WriteFailureTag(6890644u, text);
			throw new SPException(text, -2130575136);
		}
		return context.Share(pickerEntities, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody, roleValue, propagateAcl);
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.UnshareObject", ID = "a83b36f4-237a-4362-9443-3d3a576b430c")]
	internal static SharingResult UnshareObject(string url)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.UnshareObject", TaggingUtilities.ReserveTag(7443343u), TaggingUtilities.ReserveTag(7443344u), TaggingUtilities.ReserveTag(7443345u));
		SharingResult sharingResult = null;
		Exception ex = null;
		try
		{
			ObjectSharingContext objectSharingContext = GetObjectSharingContext(url, 0, useSimplifiedRoles: false, retrieveSharingInformation: false);
			SPContext.Current.RegisterForDisposal(objectSharingContext);
			sharingResult = objectSharingContext.Unshare();
		}
		catch (Exception ex2)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
			sharingResult.ErrorMessage = ex2.Message;
			ex = ex2;
		}
		switch (sharingResult.StatusCode)
		{
		case SharingOperationStatusCode.CompletedSuccessfully:
			sPReliabilityMonitor.Success();
			break;
		case SharingOperationStatusCode.AccessDenied:
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7443346u), "SPWeb.UnshareObject: Insufficient permissions.");
			break;
		default:
			sPReliabilityMonitor.UnexpectedFailure(ex);
			break;
		}
		return sharingResult;
	}

	internal static SharingResult ForwardObjectLinkInternal(ObjectSharingContext context, string peoplePickerInput, string emailSubject, string emailBody)
	{
		ArrayList pickerEntities = SPSharingUtility.GetPickerEntities(context.PickerSettings, peoplePickerInput);
		if (pickerEntities.Count == 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SPWeb.ForwardObjectLinkInternal: no resolved users. ShareByEmailEnabled: {0}, CanPickerAcceptAnyEmail: {1} PickerInput: {2}", new object[3]
			{
				context.Settings.ShareByEmailEnabled,
				context.PickerSettings.AcceptAnyEmailAddresses,
				peoplePickerInput
			});
			ULS.SendTraceTag(7639584u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			SPReliabilityMonitorBase.WriteFailureTag(7639585u, text);
			throw new SPException(text, -2130575136);
		}
		return context.ShareNoAcl(pickerEntities, emailSubject, emailBody);
	}

	[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "948c346c-d1e3-406a-b87e-ea1a2ba2e8ad")]
	internal static ObjectSharingContext GetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles)
	{
		return GetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles, retrieveSharingInformation: true);
	}

	[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "fa4ed20d-05a4-4436-a167-341aa0eec39d")]
	internal static ObjectSharingContext GetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles, bool retrieveSharingInformation)
	{
		return UnsafeGetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles, bypassNoScriptCheck: false, retrieveSharingInformation);
	}

	[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "340a3bb9-3bc8-42ee-917c-475878d5f169")]
	internal static ObjectSharingContext UnsafeGetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles, bool bypassNoScriptCheck)
	{
		return UnsafeGetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles, bypassNoScriptCheck: false, retrieveSharingInformation: true);
	}

	[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "7447d023-530f-43d1-89ed-d650c5d9b33d")]
	internal static ObjectSharingContext UnsafeGetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles, bool bypassNoScriptCheck, bool retrieveSharingInformation)
	{
		objectUrl = SPHttpUtility.UrlPathDecode(objectUrl, allowHashParameter: true);
		SharingInput sharingInput = SharingInput.CreateSharingInputFromPath(SPContext.Current.HttpRequestContext, objectUrl, groupId, useSimplifiedRoles);
		if (SPSharingUtility.IsCrossSiteRequest(sharingInput.Web, SPContext.Current.Web))
		{
			SPReliabilityMonitorBase.WriteUsageTag(6890645u, string.Format(CultureInfo.InvariantCulture, "SPWeb.GetObjectSharingContext: Attempting to retrieve contex cross-site for url: {0}", new object[1] { objectUrl }));
			string key = SPRemoteWeb.GenerateCacheKey(objectUrl);
			if (SPContext.Current.GetCachedWeb(key) == null)
			{
				SPContext.Current.CacheWeb(key, sharingInput.Web);
			}
			try
			{
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowUnSafeRemoteWebs);
				if (bypassNoScriptCheck && !flag)
				{
					throw new NotImplementedException("AllowUnSafeRemoteWebs flight is disabled and bypassNoScriptCheck is set to true");
				}
				if (flag)
				{
					SPRemoteWeb sPRemoteWeb = (bypassNoScriptCheck ? SPRemoteWeb.CreateUnsafeRemoteWeb(objectUrl) : new SPRemoteWeb(objectUrl));
					return sPRemoteWeb.GetObjectSharingContext(sharingInput, retrieveSharingInformation);
				}
				SPRemoteWeb sPRemoteWeb2 = new SPRemoteWeb(objectUrl);
				return sPRemoteWeb2.GetObjectSharingContext(sharingInput, retrieveSharingInformation);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(6670481u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPWeb.GetObjectSharingContext: Failed to create SPRemoteWeb at {0} Exception: {1}", objectUrl, ex);
				SPReliabilityMonitorBase.WriteFailureTag(6670482u, string.Format(CultureInfo.InvariantCulture, "SPWeb.GetObjectSharingContext: Failed to create SPRemoteWeb at {0} Exception: {1}", new object[2] { objectUrl, ex }));
				throw;
			}
		}
		SPReliabilityMonitorBase.WriteUsageTag(6890646u, string.Format(CultureInfo.InvariantCulture, "SPWeb.GetObjectSharingContext: Fetching site contex for url: {0}", new object[1] { objectUrl }));
		return GetObjectSharingContextInternal(sharingInput, retrieveSharingInformation);
	}

	internal static ObjectSharingContext GetObjectSharingContextInternal(SharingInput input, bool retrieveSharingInformation)
	{
		ObjectSharingContext objectSharingContext = new ObjectSharingContext(input, retrieveSharingInformation);
		objectSharingContext.ProcessOnLoad();
		objectSharingContext.Initialize();
		return objectSharingContext;
	}

	internal static bool IsOfficeClient2016Request()
	{
		bool flag = HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.UserAgent) && HttpContext.Current.Request.UserAgent.IndexOf("Microsoft Office/16.", StringComparison.OrdinalIgnoreCase) > -1;
		if (SPKillSwitch.IsActivated(FilterOutlookFromOfficeClient2016KillSwitchID, "01/10/2018", "FilterOutlookFromOfficeClient2016"))
		{
			return flag;
		}
		if (flag && HttpContext.Current.Request.UserAgent.IndexOf("Microsoft Outlook", StringComparison.OrdinalIgnoreCase) == -1)
		{
			return HttpContext.Current.Request.UserAgent.IndexOf("MAPI", StringComparison.OrdinalIgnoreCase) == -1;
		}
		return false;
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.GetObjectSharingSettings instead", ID = "4bcbe76a-35bb-4faa-b586-f2e518db2349")]
	internal static ObjectSharingSettings GetObjectSharingSettings(string objectUrl, int groupId, bool useSimplifiedRoles)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("objectUrl", objectUrl);
		dictionary.Add("groupId", groupId);
		dictionary.Add("useSimplifiedRoles", useSimplifiedRoles);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWeb.GetObjectSharingSettings", TaggingUtilities.ReserveTag(7133184u), TaggingUtilities.ReserveTag(7133185u), TaggingUtilities.ReserveTag(7133186u), SPLogType.Engagement, properties);
		try
		{
			try
			{
				ObjectSharingContext objectSharingContext = GetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles);
				SPContext.Current.RegisterForDisposal(objectSharingContext);
				if (objectSharingContext.IsPersonalSiteDocLib)
				{
					ULS.SendTraceTag(18096132u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetObjectSharingSettings: Retrieved object sharing settings for personal site DocLib.");
					SPReliabilityMonitorBase.WriteUsageTag(18356313u, "Retrieved object sharing settings for personal site DocLib.");
				}
				if (IsOfficeClient2016Request())
				{
					SharingLinkKind defaultShareLinkType = objectSharingContext.Settings.DefaultShareLinkType;
					switch (defaultShareLinkType)
					{
					case SharingLinkKind.Direct:
						objectSharingContext.Settings.CanCurrentUserManageReadonlyLink = false;
						objectSharingContext.Settings.CanCurrentUserManageReadWriteLink = false;
						objectSharingContext.Settings.CanCurrentUserRetrieveReadonlyLink = false;
						objectSharingContext.Settings.CanCurrentUserRetrieveReadWriteLink = false;
						objectSharingContext.Settings.CanCurrentUserManageOrganizationReadonlyLink = false;
						objectSharingContext.Settings.CanCurrentUserManageOrganizationReadWriteLink = false;
						objectSharingContext.Settings.CanCurrentUserRetrieveOrganizationReadonlyLink = false;
						objectSharingContext.Settings.CanCurrentUserRetrieveOrganizationReadWriteLink = false;
						break;
					case SharingLinkKind.OrganizationView:
					case SharingLinkKind.OrganizationEdit:
						objectSharingContext.Settings.CanCurrentUserManageReadonlyLink = false;
						objectSharingContext.Settings.CanCurrentUserManageReadWriteLink = false;
						objectSharingContext.Settings.CanCurrentUserRetrieveReadonlyLink = false;
						objectSharingContext.Settings.CanCurrentUserRetrieveReadWriteLink = false;
						break;
					}
					ULS.SendTraceTag(25215640u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetObjectSharingSettings: Change ObjectSharingSettings to apply DefaultLinkType tenant policy {0} in request via Office 2016 client for document {1}.", defaultShareLinkType.ToString(), objectUrl);
				}
				sPReliabilityMonitor.Success();
				return objectSharingContext.Settings;
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(20288726u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected UnauthorizedAccessException while getting ObjectSharingSettings. Exception: {0}", ex);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20022337u), ex);
				throw;
			}
			catch (SPException ex2)
			{
				switch (ex2.ErrorCode)
				{
				case -2130575139:
				case -2130575138:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20022338u), ex2);
					break;
				default:
					ULS.SendTraceTag(20288727u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected SPException while getting ObjectSharingSettings. Exception: {0}", ex2);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20022339u), ex2);
					break;
				}
				throw;
			}
			catch (Exception ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex3);
				throw;
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20288728u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while getting ObjectSharingSettings. Exception: {0}", ex4);
			throw;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "9e679bb2-f32c-4039-96ee-1e9cfe457c2b")]
	internal static string CreateAnonymousLink(string url, bool isEditLink)
	{
		return CreateAnonymousLink(url, isEditLink, null);
	}

	[ClientCallable(Name = "CreateAnonymousLinkWithExpiration")]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "ed870ebd-ab7e-4e49-a972-febaed13fd88")]
	internal static string CreateAnonymousLink(string url, bool isEditLink, string expirationString)
	{
		return UnsafeCreateAnonymousLink(url, isEditLink, expirationString, bypassNoScriptCheck: false);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "d6c74391-b633-4636-97fc-11087d421bf2")]
	internal static string UnsafeCreateAnonymousLink(string url, bool isEditLink, string expirationString, bool bypassNoScriptCheck)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Creating anonymous link", TaggingUtilities.ReserveTag(6907909u), TaggingUtilities.ReserveTag(6907910u), TaggingUtilities.ReserveTag(6907911u), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } });
		DateTime? expiration = null;
		if (expirationString != null)
		{
			string[] formats = new string[2] { "yyyy-MM-ddTHH:mm:ssK", "yyyyMMddTHHmmssK" };
			try
			{
				expiration = DateTime.ParseExact(expirationString, formats, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToUniversalTime();
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(7451851u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while parsing date/time string for link expiration. An incorrect format was provided in the string: {0} Exception: {1}", expirationString, ex.Message);
				throw new FormatException(ex.Message);
			}
		}
		try
		{
			try
			{
				using ObjectSharingContext objectSharingContext = UnsafeGetObjectSharingContext(url, 0, useSimplifiedRoles: true, bypassNoScriptCheck, retrieveSharingInformation: false);
				SPWeb web = objectSharingContext.Web;
				if (web.Site.CompatibilityLevel >= 15)
				{
					string result = objectSharingContext.CreateOrDestroyLink(bCreate: true, isEditLink, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, expiration);
					sPReliabilityMonitor.Success();
					return result;
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7616155u), "Create link called in 14 mode");
				throw new NotImplementedException();
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(20763465u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Invalid Operation Exception - url: {0}", url);
				if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex2, out var r))
				{
					switch (r)
					{
					case ShareByLinkFailureReason.ForceCheckoutEditLink:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709965u), "ForceCheckoutEditLink");
						break;
					case ShareByLinkFailureReason.Disabled:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709966u), "ShareByLink Disabled");
						break;
					case ShareByLinkFailureReason.NotSupportedByWOPI:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709967u), "NotSupportedByWOPI");
						break;
					case ShareByLinkFailureReason.ListItemNotFound:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709968u), ex2);
						break;
					case ShareByLinkFailureReason.ListItemNotShareableByLink:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931870u), ex2);
						break;
					case ShareByLinkFailureReason.ParentListIsPrivate:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709969u), "ParentListIsPrivate");
						break;
					case ShareByLinkFailureReason.DocLibIsCatalog:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709970u), "DocLibIsCatalog");
						break;
					case ShareByLinkFailureReason.IRMIsEnabled:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709971u), "IRMIsEnabled");
						break;
					case ShareByLinkFailureReason.NonClaimsWebapp:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709972u), "NonClaimsWebapp");
						break;
					case ShareByLinkFailureReason.ParentListIsNull:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709973u), ex2);
						break;
					case ShareByLinkFailureReason.RoledefinitionNotFound:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709974u), ex2);
						break;
					case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19961364u), "AnonymousEditLinkNotAllowedByTenant");
						break;
					case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19961365u), "UserBlockedByWhoCanShareSettings");
						break;
					case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19972827u), "DocumentIsProtectedByDLP");
						break;
					default:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709975u), ex2);
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709976u), ex2);
				}
				throw;
			}
			catch (FileNotFoundException ex3)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18739657u), ex3);
				throw;
			}
			catch (DirectoryNotFoundException ex4)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273167u), ex4);
				throw;
			}
			catch (UnauthorizedAccessException ex5)
			{
				if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex5, out var r2))
				{
					switch (r2)
					{
					case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931871u), "Access Denied : User is Anonymous Guest");
						break;
					case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931872u), "Access Denied : User does not have enough permissions");
						break;
					default:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931873u), ex5);
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273168u), ex5);
				}
				throw;
			}
			catch (SPException ex6)
			{
				switch (ex6.ErrorCode)
				{
				case -2130575132:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273169u), ex6);
					break;
				case -2147023080:
				case -2130575282:
				case -2130245277:
				case -2130239147:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273170u), ex6);
					break;
				case -2130575306:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273171u), ex6);
					break;
				case -2130575131:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20013511u), ex6);
					break;
				case -2146232060:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20763466u), ex6);
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18739658u), ex6);
					break;
				}
				throw;
			}
			catch (NotImplementedException ex7)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067095u), ex7);
				throw;
			}
			catch (Exception ex8)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex8);
				throw;
			}
		}
		catch (Exception ex9)
		{
			ULS.SendTraceTag(20288729u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while creating anonymous link. Exception: {0}", ex9);
			throw;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "0a11f1fa-f3c7-4504-b4bc-e1927b50cdf9")]
	internal static void DeleteAllAnonymousLinksForObject(string url)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Deleting anonymous links", TaggingUtilities.ReserveTag(7616156u), TaggingUtilities.ReserveTag(7616157u), TaggingUtilities.ReserveTag(7616158u));
		using ObjectSharingContext objectSharingContext = GetObjectSharingContext(url, 0, useSimplifiedRoles: true, retrieveSharingInformation: false);
		SPWeb web = objectSharingContext.Web;
		if (web.Site.CompatibilityLevel >= 15)
		{
			objectSharingContext.RemoveAllGuestLinksIfExists();
			sPReliabilityMonitor.Success();
			return;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7616159u), "Delete all links called in 14 mode");
		throw new NotImplementedException();
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "fedc7b4f-1326-4815-bf49-79dc272665e2")]
	internal static void DeleteAnonymousLinkForObject(string url, bool isEditLink, bool removeAssociatedSharingLinkGroup)
	{
		UnsafeDeleteAnonymousLinkForObject(url, isEditLink, bypassNoScriptCheck: false, removeAssociatedSharingLinkGroup);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink", AlternateNotImplemented = true, ID = "382d4ca7-0eff-4673-908f-aa9bcc9b0444")]
	internal static void UnsafeDeleteAnonymousLinkForObject(string url, bool isEditLink, bool bypassNoScriptCheck)
	{
		UnsafeDeleteAnonymousLinkForObject(url, isEditLink, bypassNoScriptCheck, removeAssociatedSharingLinkGroup: true);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "c176d238-ee88-4899-b690-36a7e78dc204")]
	internal static void UnsafeDeleteAnonymousLinkForObject(string url, bool isEditLink, bool bypassNoScriptCheck, bool removeAssociatedSharingLinkGroup)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Deleting anonymous link", TaggingUtilities.ReserveTag(6907912u), TaggingUtilities.ReserveTag(6907913u), TaggingUtilities.ReserveTag(6907914u), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } });
		try
		{
			using ObjectSharingContext objectSharingContext = UnsafeGetObjectSharingContext(url, 0, useSimplifiedRoles: true, bypassNoScriptCheck, retrieveSharingInformation: false);
			SPWeb web = objectSharingContext.Web;
			if (web.Site.CompatibilityLevel >= 15)
			{
				if (removeAssociatedSharingLinkGroup)
				{
					objectSharingContext.CreateOrDestroyLink(bCreate: false, isEditLink, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
				}
				else
				{
					objectSharingContext.CreateOrDestroyLink(bCreate: false, isEditLink);
				}
				sPReliabilityMonitor.Success();
				return;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7616160u), "Destroy link called in 14 mode");
			throw new NotImplementedException();
		}
		catch (InvalidOperationException ex)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out var r))
			{
				switch (r)
				{
				case ShareByLinkFailureReason.ForceCheckoutEditLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709977u), "ForceCheckoutEditLink");
					break;
				case ShareByLinkFailureReason.Disabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709978u), "ShareByLink Disabled");
					break;
				case ShareByLinkFailureReason.NotSupportedByWOPI:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709979u), "NotSupportedByWOPI");
					break;
				case ShareByLinkFailureReason.ListItemNotFound:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709980u), ex);
					break;
				case ShareByLinkFailureReason.ListItemNotShareableByLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931874u), ex);
					break;
				case ShareByLinkFailureReason.ParentListIsPrivate:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709981u), "ParentListIsPrivate");
					break;
				case ShareByLinkFailureReason.DocLibIsCatalog:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709982u), "DocLibIsCatalog");
					break;
				case ShareByLinkFailureReason.IRMIsEnabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709983u), "IRMIsEnabled");
					break;
				case ShareByLinkFailureReason.NonClaimsWebapp:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709984u), "NonClaimsWebapp");
					break;
				case ShareByLinkFailureReason.ParentListIsNull:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709985u), ex);
					break;
				case ShareByLinkFailureReason.RoledefinitionNotFound:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709986u), ex);
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709987u), ex);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19710016u), ex);
			}
			throw;
		}
		catch (FileNotFoundException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19710017u), ex2);
			throw;
		}
		catch (UnauthorizedAccessException ex3)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex3, out var r2))
			{
				switch (r2)
				{
				case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931875u), "Access Denied : User is Anonymous Guest");
					break;
				case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931904u), "Access Denied : User does not have enough permissions");
					break;
				default:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931905u), ex3);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931906u), ex3);
			}
			throw;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "8a5870e1-3ffc-4b3b-bbfe-5b926d3a4509")]
	internal static string CreateOrganizationSharingLink(string url, bool isEditLink)
	{
		return UnsafeCreateOrganizationSharingLink(url, isEditLink, bypassNoScriptCheck: false);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "951cedce-b42f-4ee3-96bf-6df4c79438b3")]
	internal static string UnsafeCreateOrganizationSharingLink(string url, bool isEditLink, bool bypassNoScriptCheck)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Creating organization sharing link", TaggingUtilities.ReserveTag(8201733u), TaggingUtilities.ReserveTag(8201734u), TaggingUtilities.ReserveTag(8201735u), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } });
		try
		{
			try
			{
				using ObjectSharingContext objectSharingContext = UnsafeGetObjectSharingContext(url, 0, useSimplifiedRoles: true, bypassNoScriptCheck, retrieveSharingInformation: false);
				SPWeb web = objectSharingContext.Web;
				if (!web.EnableCompanyWideSharingLinks)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20288730u), "EnableCompanyWideSharingLinks is false for the web");
					return null;
				}
				if (web.Site.CompatibilityLevel >= 15)
				{
					string result = objectSharingContext.CreateOrDestroyLink(bCreate: true, isEditLink, SPShareByLinkHelper.SharingType.Organization, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
					sPReliabilityMonitor.Success();
					return result;
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8201736u), "CreateOrganizationSharingLink called in 14 mode");
				throw new NotImplementedException();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(20763467u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Invalid Operation Exception - url: {0}", url);
				if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out var r))
				{
					switch (r)
					{
					case ShareByLinkFailureReason.ForceCheckoutEditLink:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067096u), "ForceCheckoutEditLink");
						break;
					case ShareByLinkFailureReason.Disabled:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067097u), "ShareByLink Disabled");
						break;
					case ShareByLinkFailureReason.NotSupportedByWOPI:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067098u), "NotSupportedByWOPI");
						break;
					case ShareByLinkFailureReason.ListItemNotFound:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067099u), ex);
						break;
					case ShareByLinkFailureReason.ListItemNotShareableByLink:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067100u), ex);
						break;
					case ShareByLinkFailureReason.ParentListIsPrivate:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067101u), "ParentListIsPrivate");
						break;
					case ShareByLinkFailureReason.DocLibIsCatalog:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067102u), "DocLibIsCatalog");
						break;
					case ShareByLinkFailureReason.IRMIsEnabled:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067103u), "IRMIsEnabled");
						break;
					case ShareByLinkFailureReason.ParentListIsNull:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067104u), ex);
						break;
					case ShareByLinkFailureReason.RoledefinitionNotFound:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067105u), ex);
						break;
					case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067106u), "UserBlockedByWhoCanShareSettings");
						break;
					case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067107u), "DocumentIsProtectedByDLP");
						break;
					default:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067136u), ex);
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067137u), ex);
				}
				throw;
			}
			catch (FileNotFoundException ex2)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067138u), ex2);
				throw;
			}
			catch (DirectoryNotFoundException ex3)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067139u), ex3);
				throw;
			}
			catch (UnauthorizedAccessException ex4)
			{
				if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex4, out var r2))
				{
					switch (r2)
					{
					case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067140u), "Access Denied : User is Anonymous Guest");
						break;
					case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067141u), "Access Denied : User does not have enough permissions");
						break;
					default:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067142u), ex4);
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067143u), ex4);
				}
				throw;
			}
			catch (SPException ex5)
			{
				switch (ex5.ErrorCode)
				{
				case -2130575132:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067144u), ex5);
					break;
				case -2147023080:
				case -2130575282:
				case -2130245277:
				case -2130239147:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067145u), ex5);
					break;
				case -2130575306:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067146u), ex5);
					break;
				case -2130575131:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067147u), ex5);
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067148u), ex5);
					break;
				}
				throw;
			}
			catch (NotImplementedException ex6)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067149u), ex6);
				throw;
			}
			catch (Exception ex7)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex7);
				throw;
			}
		}
		catch (Exception ex8)
		{
			ULS.SendTraceTag(20288731u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while creating organization sharing link. Exception: {0}", ex8);
			throw;
		}
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "a90af5a8-8319-4f15-9670-c8c8537f00b2")]
	internal static void DestroyOrganizationSharingLink(string url, bool isEditLink, bool removeAssociatedSharingLinkGroup)
	{
		UnsafeDestroyOrganizationSharingLink(url, isEditLink, bypassNoScriptCheck: false, removeAssociatedSharingLinkGroup);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "53041a25-8a89-4f71-b491-3f51870991bc")]
	internal static void UnsafeDestroyOrganizationSharingLink(string url, bool isEditLink, bool bypassNoScriptCheck)
	{
		UnsafeDestroyOrganizationSharingLink(url, isEditLink, bypassNoScriptCheck, removeAssociatedSharingLinkGroup: true);
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "4adf8470-26b4-4ab0-b8ed-42a1ba938d35")]
	internal static void UnsafeDestroyOrganizationSharingLink(string url, bool isEditLink, bool bypassNoScriptCheck, bool removeAssociatedSharingLinkGroup)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Destroying organization sharing link", TaggingUtilities.ReserveTag(8201737u), TaggingUtilities.ReserveTag(8201738u), TaggingUtilities.ReserveTag(8201739u), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } });
		try
		{
			using ObjectSharingContext objectSharingContext = UnsafeGetObjectSharingContext(url, 0, useSimplifiedRoles: true, bypassNoScriptCheck, retrieveSharingInformation: false);
			SPWeb web = objectSharingContext.Web;
			if (web.Site.CompatibilityLevel >= 15)
			{
				if (removeAssociatedSharingLinkGroup)
				{
					objectSharingContext.CreateOrDestroyLink(bCreate: false, isEditLink, SPShareByLinkHelper.SharingType.Organization, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
				}
				else
				{
					objectSharingContext.CreateOrDestroyLink(bCreate: false, isEditLink, SPShareByLinkHelper.SharingType.Organization);
				}
				sPReliabilityMonitor.Success();
				return;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8201740u), "DestroyOrganizationSharingLink called in 14 mode");
			throw new NotImplementedException();
		}
		catch (InvalidOperationException ex)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out var r))
			{
				switch (r)
				{
				case ShareByLinkFailureReason.ForceCheckoutEditLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067150u), "ForceCheckoutEditLink");
					break;
				case ShareByLinkFailureReason.Disabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067151u), "ShareByLink Disabled");
					break;
				case ShareByLinkFailureReason.NotSupportedByWOPI:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067152u), "NotSupportedByWOPI");
					break;
				case ShareByLinkFailureReason.ListItemNotFound:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067153u), ex);
					break;
				case ShareByLinkFailureReason.ListItemNotShareableByLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067154u), ex);
					break;
				case ShareByLinkFailureReason.ParentListIsPrivate:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067155u), "ParentListIsPrivate");
					break;
				case ShareByLinkFailureReason.DocLibIsCatalog:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067156u), "DocLibIsCatalog");
					break;
				case ShareByLinkFailureReason.IRMIsEnabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067157u), "IRMIsEnabled");
					break;
				case ShareByLinkFailureReason.NonClaimsWebapp:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067158u), "NonClaimsWebapp");
					break;
				case ShareByLinkFailureReason.ParentListIsNull:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067159u), ex);
					break;
				case ShareByLinkFailureReason.RoledefinitionNotFound:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067160u), ex);
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067161u), ex);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067162u), ex);
			}
			throw;
		}
		catch (FileNotFoundException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067163u), ex2);
			throw;
		}
		catch (UnauthorizedAccessException ex3)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex3, out var r2))
			{
				switch (r2)
				{
				case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067164u), "Access Denied : User is Anonymous Guest");
					break;
				case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067165u), "Access Denied : User does not have enough permissions");
					break;
				default:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067166u), ex3);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067167u), ex3);
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal static SharingLinkKind GetSharingLinkKind([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string fileUrl)
	{
		if (string.IsNullOrWhiteSpace(fileUrl))
		{
			throw new ArgumentNullException(fileUrl);
		}
		ULS.SendTraceTag(20820130u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetSharingLinkKind: Looking up data for Url: {0}", fileUrl);
		if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var _))
		{
			Uri url = new Uri(SPHttpUtility.UrlPathEncode(fileUrl, allowHashParameter: false));
			Uri uri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(url);
			fileUrl = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
		}
		SPFileUrlType fileUrlType = SPFile.GetFileUrlType(fileUrl);
		switch (fileUrlType)
		{
		case SPFileUrlType.Canonical:
		case SPFileUrlType.Linking:
		case SPFileUrlType.Linking2:
		case SPFileUrlType.Download:
			return SharingLinkKind.Direct;
		case SPFileUrlType.Guest:
		case SPFileUrlType.WOPIFrame:
		case SPFileUrlType.UnifiedApp:
		{
			using (SPSharingLinkHandler sPSharingLinkHandler = SPSharingLinkHandler.Create(new Uri(fileUrl), null))
			{
				if (sPSharingLinkHandler.IsShareByLinkRequest)
				{
					return SPShareByLinkHelper.DetermineLinkKind(sPSharingLinkHandler.NotValidatedSharingType, sPSharingLinkHandler.IsReadWriteRequest);
				}
				if (fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.UnifiedApp)
				{
					return SharingLinkKind.Direct;
				}
			}
			break;
		}
		}
		throw new FormatException();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal SharingLinkData GetSharingLinkData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string linkUrl)
	{
		if (string.IsNullOrWhiteSpace(linkUrl))
		{
			throw new ArgumentNullException(linkUrl);
		}
		ULS.SendTraceTag(20820131u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetSharingLinkData: Looking up data for Url: {0}", linkUrl);
		if (Uri.TryCreate(linkUrl, UriKind.Absolute, out var _))
		{
			Uri url = new Uri(SPHttpUtility.UrlPathEncode(linkUrl, allowHashParameter: false));
			Uri uri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(url);
			linkUrl = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
		}
		bool isOriginatedFromSharingFlow = false;
		SharingLinkData result2 = null;
		Guid result3 = Guid.Empty;
		SPSharedObjectType objectType = SPSharedObjectType.Unknown;
		SPFileUrlType fileUrlType = SPFile.GetFileUrlType(linkUrl);
		switch (fileUrlType)
		{
		case SPFileUrlType.Canonical:
		case SPFileUrlType.Linking:
		case SPFileUrlType.Linking2:
		{
			if (fileUrlType == SPFileUrlType.Linking2)
			{
				SPFile fileByLinkingUrl = GetFileByLinkingUrl(linkUrl);
				if (fileByLinkingUrl != null)
				{
					objectType = ((fileByLinkingUrl.Item == null || !SPSharingEmailHelper.IsOneNoteFile(fileByLinkingUrl.Item)) ? SPSharedObjectType.File : SPSharedObjectType.Folder);
					result3 = fileByLinkingUrl.UniqueId;
				}
			}
			else
			{
				SPResourcePath path = SPResourcePath.FromNonCanonicalUrl(linkUrl);
				object obj = GetObject(path);
				if (obj != null)
				{
					SPFile sPFile2 = obj as SPFile;
					SPFolder sPFolder2 = obj as SPFolder;
					if (sPFile2 != null)
					{
						if (sPFile2.InDocumentLibrary)
						{
							SPListItem listItem = GetListItem(path);
							if (listItem != null)
							{
								objectType = SPSharedObjectType.Item;
								result3 = listItem.UniqueId;
							}
							else
							{
								objectType = SPSharedObjectType.File;
								result3 = sPFile2.UniqueId;
							}
						}
						else
						{
							objectType = SPSharedObjectType.File;
							result3 = sPFile2.UniqueId;
						}
					}
					else if (sPFolder2 != null)
					{
						if (sPFolder2.ParentWeb.RootFolder.UniqueId == sPFolder2.UniqueId)
						{
							objectType = SPSharedObjectType.Web;
							result3 = sPFolder2.ParentWeb.ID;
						}
						else
						{
							SPList parentListNoThrow = sPFolder2.ParentListNoThrow;
							if (parentListNoThrow != null && parentListNoThrow.RootFolderUniqueId == sPFolder2.UniqueId)
							{
								objectType = SPSharedObjectType.List;
								result3 = parentListNoThrow.ID;
							}
							else
							{
								objectType = SPSharedObjectType.Folder;
								result3 = sPFolder2.UniqueId;
							}
						}
					}
					else if (obj is SPListItem sPListItem)
					{
						objectType = ((sPListItem.FileSystemObjectType == SPFileSystemObjectType.File) ? SPSharedObjectType.File : ((sPListItem.FileSystemObjectType != SPFileSystemObjectType.Folder) ? SPSharedObjectType.Item : SPSharedObjectType.Folder));
						result3 = sPListItem.UniqueId;
					}
				}
			}
			if (string.Equals("1", Microsoft.SharePoint.Utilities.SPUtility.GetQueryParamValueIfExist(linkUrl, "csf"), StringComparison.OrdinalIgnoreCase))
			{
				isOriginatedFromSharingFlow = true;
			}
			SharingLinkData sharingLinkData3 = new SharingLinkData(result3, objectType, SharingLinkKind.Direct);
			sharingLinkData3.ExpirationDateTime = null;
			sharingLinkData3.IsAnonymous = false;
			sharingLinkData3.IsFormsLink = false;
			sharingLinkData3.IsWritable = false;
			sharingLinkData3.IsReviewLink = false;
			sharingLinkData3.IsSharingLink = false;
			sharingLinkData3.RequiresPassword = false;
			sharingLinkData3.RestrictedShareMembership = true;
			sharingLinkData3.HasExternalGuestInvitees = false;
			sharingLinkData3.IsOriginatedFromSharingFlow = isOriginatedFromSharingFlow;
			result2 = sharingLinkData3;
			break;
		}
		case SPFileUrlType.Guest:
		case SPFileUrlType.WOPIFrame:
		case SPFileUrlType.Download:
		case SPFileUrlType.UnifiedApp:
		{
			Uri uri2 = new Uri(linkUrl);
			using (SPSharingLinkHandler sPSharingLinkHandler = SPSharingLinkHandler.Create(uri2, this))
			{
				if (sPSharingLinkHandler.IsShareByLinkRequest)
				{
					SharingLinkData sharingLinkData = new SharingLinkData(sPSharingLinkHandler.SharedObjectParam.UniqueId, sPSharingLinkHandler.SharedObjectParam.Type, sPSharingLinkHandler.LinkKind);
					sharingLinkData.ExpirationDateTime = sPSharingLinkHandler.Expiration;
					sharingLinkData.IsAnonymous = sPSharingLinkHandler.IsAnonymousLink;
					sharingLinkData.IsFormsLink = sPSharingLinkHandler.IsFormsEnabledLink;
					sharingLinkData.IsWritable = sPSharingLinkHandler.IsReadWriteRequest;
					sharingLinkData.IsReviewLink = sPSharingLinkHandler.IsReviewLink;
					sharingLinkData.IsSharingLink = sPSharingLinkHandler.IsShareByLinkRequest;
					sharingLinkData.RequiresPassword = sPSharingLinkHandler.RequiresPassword;
					sharingLinkData.RestrictedShareMembership = sPSharingLinkHandler.RestrictShareMembership;
					sharingLinkData.HasExternalGuestInvitees = sPSharingLinkHandler.HasExternalGuestInvitees;
					sharingLinkData.ShareId = sPSharingLinkHandler.ShareId;
					sharingLinkData.IsOriginatedFromSharingFlow = sPSharingLinkHandler.IsShareByLinkRequest;
					result2 = sharingLinkData;
				}
				else
				{
					if (fileUrlType != SPFileUrlType.WOPIFrame && fileUrlType != SPFileUrlType.Download && fileUrlType != SPFileUrlType.UnifiedApp)
					{
						break;
					}
					SPFile sPFile = null;
					NameValueCollection nameValueCollection = ((!string.IsNullOrEmpty(uri2.Query)) ? HttpUtility.ParseQueryString(uri2.Query) : new NameValueCollection());
					string text = nameValueCollection["sourcedoc"];
					string text2 = nameValueCollection["sourceurl"];
					string text3 = nameValueCollection["uniqueid"];
					string value = nameValueCollection["resourcelcid"];
					if ((fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.UnifiedApp) && !string.IsNullOrWhiteSpace(text))
					{
						if (!Guid.TryParse(text, out result3))
						{
							result3 = Guid.Empty;
						}
					}
					else if (fileUrlType == SPFileUrlType.Download)
					{
						if (!string.IsNullOrWhiteSpace(text2))
						{
							sPFile = GetFile(text2);
						}
						else if (!string.IsNullOrWhiteSpace(text3))
						{
							if (!Guid.TryParse(text3, out result3))
							{
								result3 = Guid.Empty;
							}
						}
						else
						{
							string.IsNullOrWhiteSpace(value);
						}
					}
					if (sPFile == null)
					{
						sPFile = ((result3 != Guid.Empty) ? GetFile(result3) : null);
					}
					else
					{
						result3 = sPFile.UniqueId;
					}
					if (sPFile != null)
					{
						objectType = SPSharedObjectType.File;
					}
					else
					{
						SPFolder sPFolder = ((result3 != Guid.Empty) ? GetFolder(result3) : null);
						if (sPFolder != null)
						{
							objectType = SPSharedObjectType.Folder;
						}
					}
					SharingLinkData sharingLinkData2 = new SharingLinkData(result3, objectType, SharingLinkKind.Direct);
					sharingLinkData2.ExpirationDateTime = null;
					sharingLinkData2.IsAnonymous = false;
					sharingLinkData2.IsFormsLink = false;
					sharingLinkData2.IsWritable = false;
					sharingLinkData2.IsReviewLink = false;
					sharingLinkData2.IsSharingLink = false;
					sharingLinkData2.RequiresPassword = false;
					sharingLinkData2.RestrictedShareMembership = true;
					sharingLinkData2.HasExternalGuestInvitees = false;
					result2 = sharingLinkData2;
					break;
				}
			}
			break;
		}
		default:
			throw new FormatException(SPResource.GetString("ShareByLink_UnknownLinkType"));
		}
		return result2;
	}

	[ClientCallableMethod(Name = "MapToIcon", OperationType = OperationType.Read)]
	internal string MapToIcon(string fileName, string progId, IconSize size)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.MapToIcon(this, fileName, progId, size);
	}

	[ClientCallableMethod(Name = "GetCustomListTemplates", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPListTemplateCollection GetCustomListTemplates()
	{
		return Site.GetCustomListTemplates(this);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FileNotFoundException), Condition = "Web cannot be found in the given URL", ErrorCode = 0)]
	[ClientCallableMethod(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.RESTful), OperationType = OperationType.Read)]
	internal static string GetWebUrlFromPageUrl([ClientCallableConstraint(FixedId = "protocoltype", Type = ClientCallableConstraintType.Custom, Value = "It MUST start with \"http://\" or \"https://\"")][ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)] string pageFullUrl)
	{
		string text = null;
		using SPSite sPSite = new SPSite(new Uri(pageFullUrl).ToString());
		using SPWeb sPWeb = sPSite.OpenWeb();
		return Microsoft.SharePoint.Utilities.SPUtility.GetFullUrl(sPSite, sPWeb.ServerRelativeUrl);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None)]
	internal static SPContextWebInformation GetContextWebInformation()
	{
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException();
		}
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return null;
		}
		SPStringCallback sPStringCallback = new SPStringCallback();
		SPContext.Current.Web.Request.RenderFormDigest(SPContext.Current.Web.Url, (ISPDataCallback)(object)sPStringCallback);
		string stringResult = sPStringCallback.StringResult;
		int formDigestTimeoutSeconds = (int)SPContext.Current.Site.WebApplication.FormDigestSettings.Timeout.TotalSeconds;
		SPContextWebInformation sPContextWebInformation = new SPContextWebInformation();
		sPContextWebInformation.WebFullUrl = SPContext.Current.Web.Url;
		sPContextWebInformation.SiteFullUrl = SPContext.Current.Site.Url;
		sPContextWebInformation.FormDigestValue = stringResult;
		sPContextWebInformation.FormDigestTimeoutSeconds = formDigestTimeoutSeconds;
		sPContextWebInformation.LibraryVersion = SPVersion.FullBuildVersion;
		sPContextWebInformation.SupportedSchemaVersions = new string[SchemaVersions.SupportedRequestSchemaVersions.Count];
		for (int i = 0; i < SchemaVersions.SupportedRequestSchemaVersions.Count; i++)
		{
			sPContextWebInformation.SupportedSchemaVersions[i] = SchemaVersions.SupportedRequestSchemaVersions[i].ToString();
		}
		return sPContextWebInformation;
	}

	private bool ParsePageContentForFieldValues(string pageContent)
	{
		string text = null;
		string text2 = null;
		if (HttpContext.Current != null)
		{
			text2 = HttpContext.Current.Request.HttpMethod;
			if (string.Compare(text2, "GET", StringComparison.Ordinal) != 0)
			{
				return false;
			}
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return false;
		}
		try
		{
			int num = pageContent.IndexOf("<mso:ClientSideApplicationId", StringComparison.Ordinal);
			if (num >= 0)
			{
				return false;
			}
			num = pageContent.IndexOf("<SharePoint:CTFieldRefs", StringComparison.Ordinal);
			if (num < 0)
			{
				return false;
			}
			int num2 = pageContent.IndexOf("</SharePoint:CTFieldRefs>", StringComparison.Ordinal) + 25;
			int num3 = pageContent.IndexOf("FieldList=\"", num, StringComparison.Ordinal) + 11;
			if (num3 <= 0 || num3 >= num2)
			{
				return false;
			}
			int num4 = pageContent.IndexOf('"', num3 + 1);
			string text3 = pageContent.Substring(num3, num4 - num3);
			string[] array = text3.Split(',');
			foreach (string key in array)
			{
				current.CTFieldRefs.Add(new SPDemotedFieldKey(key));
			}
			int num5 = pageContent.IndexOf("Prefix=\"", num, StringComparison.Ordinal) + 8;
			if (num5 <= 0 || num5 >= num2)
			{
				return false;
			}
			int num6 = pageContent.IndexOf('"', num5 + 1);
			text = pageContent.Substring(num5, num6 - num5).TrimEnd(':');
			num = pageContent.IndexOf("<title>", StringComparison.Ordinal);
			if (num >= 0)
			{
				num2 = pageContent.IndexOf("</title>", num, StringComparison.Ordinal);
				if (num2 >= 0)
				{
					string valueToDecode = pageContent.Substring(num + 7, num2 - num - 7);
					AddAdditionalPageItem("Title", SPHttpUtility.HtmlDecode(valueToDecode));
				}
			}
			num = pageContent.IndexOf("<html", StringComparison.Ordinal);
			if (num < 0)
			{
				return false;
			}
			num2 = pageContent.IndexOf(">", num, StringComparison.Ordinal);
			if (num2 < 0)
			{
				return false;
			}
			string text4 = "<xml" + pageContent.Substring(num + 5, num2 - num - 4);
			num = pageContent.IndexOf("<xml>", StringComparison.Ordinal);
			num2 = pageContent.IndexOf("</xml>", StringComparison.Ordinal);
			if (num < 0)
			{
				return false;
			}
			string xmlBlob = text4 + pageContent.Substring(num + 5, num2 - num + 1);
			ProcessPageContentXml(pageContent, current, xmlBlob, text);
			SPContext.RenderingFromCurrentMetainfo = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1651799856u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Unable to parse page for field values: {0}, pageContent = \"{1}\"", ex.Message, pageContent);
			current.ItemFromPage.Clear();
			current.CTFieldRefs = null;
		}
		return SPContext.RenderingFromCurrentMetainfo;
	}

	private static void ProcessPageContentXml(string pageContent, SPContext spctx, string xmlBlob, string prefix)
	{
		using StringReader input = new StringReader(xmlBlob);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		StringBuilder stringBuilder = new StringBuilder(1024);
		StringBuilder stringBuilder2 = new StringBuilder(128);
		while (xmlTextReader.Read())
		{
			if (!xmlTextReader.IsStartElement())
			{
				continue;
			}
			string text = xmlTextReader.Name.Substring(xmlTextReader.Name.StartsWith(prefix, StringComparison.Ordinal) ? (prefix.Length + 1) : 0);
			if (text.Length == 0)
			{
				continue;
			}
			SPDemotedFieldKey sPDemotedFieldKey = new SPDemotedFieldKey(text);
			if (!spctx.CTFieldRefs.Contains(sPDemotedFieldKey))
			{
				continue;
			}
			stringBuilder.Length = 0;
			xmlTextReader.Read();
			while (xmlTextReader.NodeType == XmlNodeType.Text || xmlTextReader.NodeType == XmlNodeType.EntityReference || xmlTextReader.NodeType == XmlNodeType.Whitespace)
			{
				switch (xmlTextReader.NodeType)
				{
				case XmlNodeType.Text:
				case XmlNodeType.Whitespace:
					stringBuilder.Append(xmlTextReader.Value);
					break;
				case XmlNodeType.EntityReference:
					stringBuilder2.Length = 0;
					stringBuilder2.AppendFormat("&{0};", xmlTextReader.Name);
					stringBuilder.Append(SPHttpUtility.HtmlDecode(stringBuilder2.ToString()));
					break;
				}
				xmlTextReader.Read();
			}
			string text2 = stringBuilder.ToString();
			if (text == "PublishingPageLayout" && !Microsoft.SharePoint.Utilities.SPUtility.IsAbsoluteUrl(text2))
			{
				Uri baseUri = new Uri(spctx.Site.Url);
				Uri uri = new Uri(baseUri, text2);
				text2 = uri.ToString();
			}
			string text3;
			if ((text3 = text) != null && text3 == "ContentTypeId")
			{
				AddToItemFromPage(pageContent, sPDemotedFieldKey, new SPContentTypeId(text2));
			}
			else
			{
				AddToItemFromPage(pageContent, sPDemotedFieldKey, text2);
			}
		}
	}

	private void PushDownThemedCSSFolderUrlToAppWebs()
	{
		SPWebCollection webs = Webs;
		for (int i = 0; i < webs.Count; i++)
		{
			using SPWeb sPWeb = webs[i];
			if (sPWeb.IsAppWeb)
			{
				sPWeb.ThemedCssFolderUrl = SPResourcePath.ToDecodedUrl(m_themedCssFolderPath);
				sPWeb.Update();
			}
		}
	}

	private bool CheckDesignerSettingFromSite(Func<SPSite, bool> sink)
	{
		bool enabled = true;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				enabled = sink(Site);
			}
			catch (UnauthorizedAccessException)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					enabled = sink(new SPSite(Site.ID));
				});
			}
		}
		return enabled;
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the site.")]
	[ClientCallableMethod]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPPushNotificationSubscriber RegisterPushNotificationSubscriber(Guid deviceAppInstanceId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serviceToken)
	{
		if (deviceAppInstanceId == Guid.Empty)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800419u, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
		}
		if (string.IsNullOrEmpty(serviceToken))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800448u, ULSCat.msoulscat_WSS_General, "serviceToken", typeof(ArgumentNullException));
		}
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
		sPPushNotificationSubscriberProvider.CreateSubscriber(deviceAppInstanceId, serviceToken, CurrentUser);
		SQM.DpIncrementOne(SQMDP.DATAID_NOTIFICATIONREGISTERCOUNT);
		return sPPushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, CurrentUser);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the site.")]
	[ClientCallableMethod]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void UnregisterPushNotificationSubscriber(Guid deviceAppInstanceId)
	{
		if (deviceAppInstanceId == Guid.Empty)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800450u, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
		}
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
		sPPushNotificationSubscriberProvider.DeleteSubscriber(deviceAppInstanceId, CurrentUser);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByArgs(string customArgs)
	{
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
		return sPPushNotificationSubscriberProvider.QuerySubscribers(null, skipCustomArgsFilter: false, customArgs);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByUser([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string userName)
	{
		if (string.IsNullOrEmpty(userName))
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1345302u, ULSCat.msoulscat_WSS_General, "userName", typeof(ArgumentNullException));
		}
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
		return sPPushNotificationSubscriberProvider.QuerySubscribers(userName);
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public bool DoesPushNotificationSubscriberExist(Guid deviceAppInstanceId)
	{
		if (deviceAppInstanceId == Guid.Empty)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800455u, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
		}
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
		SPPushNotificationSubscriber sPPushNotificationSubscriber = sPPushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, CurrentUser, throwIfNotExists: false);
		if (sPPushNotificationSubscriber != null)
		{
			return true;
		}
		return false;
	}

	[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
	[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
	[ClientCallableMethod(OperationType = OperationType.Read)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPPushNotificationSubscriber GetPushNotificationSubscriber(Guid deviceAppInstanceId)
	{
		if (deviceAppInstanceId == Guid.Empty)
		{
			Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800457u, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
		}
		SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
		return sPPushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, CurrentUser);
	}

	internal string GetMasterCssUrl(bool clientThemed)
	{
		return ConstructCorrectCssFileLink(MasterDefaultCss, clientThemed);
	}

	private string ConstructCorrectCssFileLink(string fileName, bool clientThemed = false)
	{
		string canonicalCssReference = CssLink.MakeCssUrl(this, fileName, bInDesign: false);
		bool value = (!clientThemed || !ThemingUtils.UseClientSideTheming(this)) && !ThemingUtils.UseClientSideThemingWithoutProcessingFiles(this);
		return ThmxTheme.GetThemedCssReference(canonicalCssReference, value);
	}

	internal void ClearMasterCssUrlCache()
	{
		Properties["vti_mastercssfilecache"] = null;
		Properties.Update();
	}

	internal bool NeedsFeatureUpgradeByType(SPSiteUpgradeType upgradeType)
	{
		return Features.NeedsFeatureUpgradeByType(upgradeType, Site.UpgradeManager, Site.CompatibilityLevel);
	}

	private void ReloadAppSiteDomainPrefixFromLookupSiteInfo()
	{
		if (!m_bInited && !m_bPublicPropertiesInited)
		{
			ULS.SendTraceTag(1713179u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The SPWeb has not been initialized yet so cannot attempt to reload the web's SPSite app site domain prefix.");
			throw new InvalidOperationException();
		}
		if (!string.IsNullOrEmpty(m_appWebDomainId) && string.IsNullOrEmpty(Site.AppSiteDomainPrefix))
		{
			Site.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
		}
	}

	internal void RenderNavigation(int nodeId, int maxLevel, TextWriter writer)
	{
		RenderNavigationUsingSerializer(nodeId, maxLevel, writer);
	}

	internal SerializableNavigationNode GetSerializableNavigationNodeStructure(int nodeId, int maxLevel = -1)
	{
		SerializableNavigationNode result = null;
		if (DoesUserHavePermissions(SPBasePermissions.ViewPages))
		{
			SPSiteMapProvider provider = new SPSiteMapProvider();
			SPSiteMapNode node = CachedNavigation.GetNode(provider, nodeId);
			if (node != null)
			{
				result = IterateSerializableNavigationNodeStructure(node, provider, CachedNavigation, maxLevel);
			}
		}
		return result;
	}

	private static SerializableNavigationNode IterateSerializableNavigationNodeStructure(SPSiteMapNode siteMapNode, SPSiteMapProvider provider, SPCachedNavigation navigation, int levelToExpand)
	{
		if (siteMapNode == null || provider == null || navigation == null)
		{
			return null;
		}
		SerializableNavigationNode serializableNavigationNode = new SerializableNavigationNode(siteMapNode);
		if (levelToExpand != 0)
		{
			for (int i = 0; i < siteMapNode.NumberOfChildren; i++)
			{
				SPSiteMapNode sPSiteMapNode = null;
				try
				{
					sPSiteMapNode = navigation.GetChildNode(provider, siteMapNode.Id, i);
				}
				catch (SPException)
				{
					break;
				}
				if (sPSiteMapNode != null)
				{
					SerializableNavigationNode item = IterateSerializableNavigationNodeStructure(sPSiteMapNode, provider, navigation, levelToExpand - 1);
					if (!SPNavigationProvider.IsNewsNode(sPSiteMapNode.Url) || SPNavigationProvider.ShouldNewsNodeBeAdded())
					{
						serializableNavigationNode.Children.Add(item);
					}
				}
			}
		}
		return serializableNavigationNode;
	}

	private void RenderNavigationUsingSerializer(int nodeId, int maxLevel, TextWriter writer)
	{
		writer.Write("{\"Nodes\": ");
		SerializableNavigationNode serializableNavigationNodeStructure = GetSerializableNavigationNodeStructure(nodeId, maxLevel);
		if (serializableNavigationNodeStructure != null)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string value = javaScriptSerializer.Serialize(serializableNavigationNodeStructure.Children);
			writer.Write(value);
		}
		else
		{
			writer.Write("[]");
		}
		writer.Write("}");
	}

	private void ApplyRefreshActions(int webTemplateId, int minutesSinceLastUpdate)
	{
		if (webTemplateId != 21 || !((double)minutesSinceLastUpdate > Site.WebApplication.WebService.PersonalSiteQuotaRefreshInterval.TotalMinutes) || HttpContext.Current == null || Microsoft.SharePoint.Utilities.SPUtility.IsSearchRequest(HttpContext.Current.Request))
		{
			return;
		}
		bool flag = Site.SiteSubscription != null;
		bool flag2 = (Site.Flags & SPSite.BitField.readOnlyLock) != 0;
		if (!flag || flag2 || Site.SiteSubscription.Id.Id.Equals(SPSiteMaster.SiteMasterSubscriptionId))
		{
			return;
		}
		try
		{
			Guid gWorkItemId = Guid.NewGuid();
			Guid guid = new Guid("3830b4c6-6e7a-481b-917d-b43128e88d0c");
			bool flag3 = false;
			bool flag4 = SPKillSwitch.IsActivated(ApplyRefreshActions_QuotaCheckKillSwitchID, "9/28/2017", "ApplyRefreshActions_QuotaCheckKillSwitch");
			int num = -1;
			if (!flag4)
			{
				try
				{
					num = ((CurrentUser != null) ? CurrentUser.ID : 0);
					flag3 = SPWorkItemCollection.DoesUserHaveWorkItems(num, Site.ID, Site.ContentDatabase, guid);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(24967389u, ULSCat.msoulscat_WSS_General, ex, "EnsureODBQuotaIsCurrent - existing work items check failed for site: {0} via web: {1} for userId: {2}, reverting to default behavior", Site.ID, ID, num);
					flag3 = false;
					num = 0;
				}
			}
			if (!flag3)
			{
				Site.AddWorkItem(gWorkItemId, DateTime.UtcNow, guid, Guid.Empty, Guid.Empty, Site.ID, -1, fSetWebId: false, Guid.Empty, Guid.Empty, num, null, null, Guid.Empty, useExponentialRetryBackOff: false, noAdminCheck: true);
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateRefreshActionTime(Site.ID);
				Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
				return;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(18658313u, ULSCat.msoulscat_WSS_General, ex2, "EnsureODBQuotaIsCurrent failed for site: {0} via web: {1}", Site.ID, ID);
		}
	}

	internal SPSiteMapNode GetWebAncestorParent(SiteMapProvider provider, SiteMapNode node, ref bool bInContextWeb)
	{
		SPSiteMapNode result = null;
		bInContextWeb = false;
		EnsureWebAncestry();
		if (m_strWebId == null)
		{
			m_strWebId = ID.ToString();
		}
		string key = node.Key;
		bool flag = key == m_strWebId;
		int num = ((!flag) ? GetWebAncestorIndex(key, AncestorColumn.Id) : ((m_rgAncestors != null) ? m_rgAncestors.GetLength(1) : 0));
		SPSiteMapNodeType type = ((SPSiteMapNode)node).Type;
		bool flag2 = type != SPSiteMapNodeType.WebAncestor;
		if (num > 0)
		{
			if (!flag2 || (flag ? (NavParentWebId != Guid.Empty) : (!IsUniqueNavAncestor(num))))
			{
				result = CreateWebAncestorNode(provider, NextParent(num, !flag2), type);
			}
		}
		else if (!flag2 && num == 0)
		{
			result = CreatePortalNode(provider, node.Url);
		}
		if (num >= 0 || num == -2)
		{
			bInContextWeb = true;
		}
		return result;
	}

	internal SiteMapNode GetFirstUniqueNavWebNode(SPSiteMapProvider provider)
	{
		SiteMapNode siteMapNode = null;
		if (NavParentWebId != Guid.Empty)
		{
			EnsureWebAncestry();
			int ixAncestor = ((m_rgAncestors != null) ? m_rgAncestors.GetLength(1) : 0);
			ixAncestor = NextParent(ixAncestor, bUniqueNav: true);
			if (ixAncestor >= 0)
			{
				siteMapNode = CreateWebAncestorNode(provider, ixAncestor, SPSiteMapNodeType.WebAncestor);
			}
		}
		if (siteMapNode == null)
		{
			siteMapNode = SPContentMapProvider.CreateWebNode(provider, this, SPSiteMapNodeType.WebAncestor);
		}
		return siteMapNode;
	}

	internal SPSiteMapNode GetWebAncestorById(SiteMapProvider provider, string strId)
	{
		return GetWebAncestorCore(provider, strId, AncestorColumn.Id);
	}

	internal SPSiteMapNode GetWebAncestorByUrl(SiteMapProvider provider, string url)
	{
		return GetWebAncestorCore(provider, url, AncestorColumn.Url);
	}

	private SPSiteMapNode GetWebAncestorCore(SiteMapProvider provider, string strProp, AncestorColumn byColumn)
	{
		EnsureWebAncestry();
		if (m_rgAncestors == null)
		{
			return null;
		}
		SPSiteMapNode result = null;
		int webAncestorIndex = GetWebAncestorIndex(strProp, byColumn);
		if (webAncestorIndex >= 0)
		{
			result = CreateWebAncestorNode(provider, webAncestorIndex, SPSiteMapNodeType.WebAncestor);
		}
		return result;
	}

	private int GetWebAncestorIndex(string strProperty, AncestorColumn byColumn)
	{
		int num = -1;
		if (byColumn == AncestorColumn.Id && strProperty == m_strCachedAncestorId)
		{
			num = m_ixCachedAncestor;
		}
		else if (m_rgAncestors != null)
		{
			num = m_rgAncestors.GetLength(1);
			while (num-- > 0)
			{
				string text = Convert.ToString(m_rgAncestors[(int)byColumn, num], CultureInfo.InvariantCulture);
				if (strProperty == text)
				{
					break;
				}
			}
			if (num < 0)
			{
				ClearAncestorCache();
			}
		}
		return num;
	}

	private SPSiteMapNode CreateWebAncestorNode(SiteMapProvider provider, int ixAncestor, SPSiteMapNodeType type)
	{
		string strId = Convert.ToString(m_rgAncestors[0, ixAncestor], CultureInfo.InvariantCulture);
		string urlNode = Convert.ToString(m_rgAncestors[2, ixAncestor], CultureInfo.InvariantCulture);
		string strTitle = Convert.ToString(m_rgAncestors[3, ixAncestor], CultureInfo.InvariantCulture);
		CacheAncestor(ixAncestor, strId);
		return SPContentMapProvider.CreateSPNodeCore(provider, strId, urlNode, strTitle, type);
	}

	private SPSiteMapNode CreatePortalNode(SiteMapProvider provider, string urlNode)
	{
		SPSiteMapNode result = null;
		if (PortalMember && !string.IsNullOrEmpty(PortalName) && !string.IsNullOrEmpty(PortalUrl) && PortalUrl != urlNode && !PortalUrl.StartsWith(urlNode + "/"))
		{
			CacheAncestor(-2, "Portal");
			result = SPContentMapProvider.CreateSPNodeCore(provider, "Portal", PortalUrl, PortalName, SPSiteMapNodeType.WebAncestor);
		}
		return result;
	}

	private int NextParent(int ixAncestor, bool bUniqueNav)
	{
		if (!bUniqueNav)
		{
			return ixAncestor - 1;
		}
		int num = ixAncestor;
		while (--num > 0 && !IsUniqueNavAncestor(num))
		{
		}
		return num;
	}

	private bool IsUniqueNavAncestor(int ixAncestor)
	{
		return Convert.ToBoolean(m_rgAncestors[1, ixAncestor], CultureInfo.InvariantCulture);
	}

	private void CacheAncestor(int ix, string strId)
	{
		m_ixCachedAncestor = ix;
		m_strCachedAncestorId = strId;
	}

	private void ClearAncestorCache()
	{
		CacheAncestor(-1, null);
	}

	private void EnsureWebAncestry()
	{
		if (!m_bAncestorsInit)
		{
			m_rgAncestors = (object[,])Request.GetWebAncestry(Url);
			m_bAncestorsInit = true;
		}
	}

	internal void InvalidatePermsCollections()
	{
		m_SiteUsers = null;
		m_SiteGroups = null;
		m_SiteAdmins = null;
		m_RoleDefs = null;
	}

	internal void BreakRoleDefinitionsInheritance(bool CopyRoleDefinitions, bool KeepRoleAssignments)
	{
		SecurableObjectImpl.BreakRoleDefinitionsInheritance(CopyRoleDefinitions, KeepRoleAssignments);
		m_RoleDefs = null;
	}

	[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.SPException$-2146232832", ErrorType = typeof(SPException), Condition = "User cannot be found.", ErrorCode = -2146232832)]
	[ClientCallableExceptionConstraint(FixedId = "System.UnauthorizedAccessException$-2147024891", ErrorType = typeof(UnauthorizedAccessException), Condition = "Access is denied.")]
	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read, RequiredRight = ResourceRight.DefaultExceptAnonymous)]
	internal SPUser GetUserById(int userId)
	{
		return SiteUsers.GetByID(userId);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public IEnumerable<SPSiteAppPrincipalInfo> GetSiteAppPrincipals()
	{
		CheckPermissions(SPBasePermissions.BrowseUserInfo);
		List<SPSiteAppPrincipalInfo> list = new List<SPSiteAppPrincipalInfo>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipals(Site.ID);
		using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			int num = 0;
			int @int = sqlDataReader.GetInt32(num++);
			string identityClaim = sqlDataReader.GetString(num++);
			string displayName = sqlDataReader.GetString(num++);
			list.Add(new SPSiteAppPrincipalInfo(@int, identityClaim, displayName));
		}
		return list;
	}

	internal string GetSiteUserAccountDirectoryPath()
	{
		string value = null;
		if (Site.SiteSubscription != null)
		{
			SPServiceContext context = SPServiceContext.GetContext(Site);
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
			settings.TryGetAdminProperty("UserAccountDirectoryPath", out value);
		}
		if (string.IsNullOrEmpty(value))
		{
			value = SiteUserAccountDirectoryPath;
		}
		return value;
	}

	internal SPWeb GetFirstUniqueRoleDefinitionWeb(bool bFetchMetaInfo)
	{
		string webUrl = Request.GetWebUrl(Site.ID, RoleDefinitions.WebId, Site.DefaultPageUrl);
		if (webUrl == ServerRelativeUrl)
		{
			return this;
		}
		return Site.OpenWeb(webUrl, bFetchMetaInfo ? 256 : 0);
	}

	internal SPWeb GetFirstUniqueAncestorWeb(bool bFetchMetaInfo)
	{
		return (SPWeb)GetFirstUniqueAncestorWebSecurableObject(bFetchMetaInfo);
	}

	internal int[] GetAllGroupIdsForCurrentUser()
	{
		object pvarGroupData = null;
		uint pdwRowCount = 0u;
		int[] array = null;
		Request.GetAllGroupsForCurrentUser(Url, out pdwRowCount, out pvarGroupData);
		return (int[])pvarGroupData;
	}

	internal SPRoleDefinitionBindingCollection GetAllRolesForCurrentUserAtScope(Guid scopeId)
	{
		object pvarRoleData = null;
		uint pdwRowCount = 0u;
		object[,] array = null;
		Request.GetAllRolesForCurrentUser(Url, scopeId, out pdwRowCount, out pvarRoleData);
		array = (object[,])pvarRoleData;
		SPRoleDefinitionBindingCollection sPRoleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
		SPRoleDefinitionCollection roleDefinitions = RoleDefinitions;
		for (int i = 0; i < pdwRowCount; i++)
		{
			sPRoleDefinitionBindingCollection.AddInternal(roleDefinitions.GetById((int)array[0, i]));
		}
		return sPRoleDefinitionBindingCollection;
	}

	internal SPSecurableObject GetFirstUniqueAncestorWebSecurableObject(bool bFetchMetaInfo)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		InitWebPublic();
		if (!m_bFirstUniqueAncestorWebInited)
		{
			StorePath firstUniqueAncestorWebUrl = Request.GetFirstUniqueAncestorWebUrl(SPResourcePath.ToStorePath(Path));
			if (firstUniqueAncestorWebUrl.strPath == null)
			{
				m_FirstUniqueAncestorWeb = null;
			}
			else if (firstUniqueAncestorWebUrl.strPath == SPResourcePath.GetDecodedUrlOrDefault(m_strServerRelativeUrl))
			{
				m_FirstUniqueAncestorWeb = this;
			}
			else
			{
				m_FirstUniqueAncestorWeb = Site.OpenWeb(firstUniqueAncestorWebUrl.strPath, bFetchMetaInfo ? 256 : 0);
			}
			m_bFirstUniqueAncestorWebInited = true;
		}
		return m_FirstUniqueAncestorWeb;
	}

	internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
	{
		if (useCache && !requirePermissionCheck)
		{
			if (m_acl == null)
			{
				m_acl = new SPReusableAcl(this, requirePermissionCheck);
			}
			return m_acl;
		}
		return new SPReusableAcl(this, requirePermissionCheck);
	}

	public void RecalculateWebFineGrainedPermissions()
	{
		Request.ReCalculateWebFGP(Url);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void BypassUseRemoteApis()
	{
		Request.BypassUseRemoteApis(bBypassUseRemoteApis: true);
	}

	public bool IsCurrentUserMemberOfGroup(int groupId)
	{
		return Request.IsCurrentUserMemberOfGroup(groupId);
	}

	[ClientCallableMethod(Name = "DoesUserHavePermissions", OperationType = OperationType.Read)]
	internal bool DoesUserHavePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPBasePermissions_Client permissionMask)
	{
		if (permissionMask == null)
		{
			throw new ArgumentNullException("permissionMask");
		}
		return DoesUserHavePermissions(permissionMask.BasePermissions);
	}

	internal void CheckAccessContentTypesPermission(bool update)
	{
		if (update)
		{
			CheckPermissions(SPBasePermissions.ManageLists);
		}
		else
		{
			CheckPermissions(SPBasePermissions.Open);
		}
	}

	public override SPBasePermissions GetUserEffectivePermissions(string userName)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetPermissions(userName, this, this, useCache: false);
	}

	[ClientCallableMethod(Name = "GetUserEffectivePermissions", OperationType = OperationType.Read)]
	internal SPBasePermissions_Client GetUserEffectivePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string userName)
	{
		if (string.IsNullOrEmpty(userName))
		{
			throw new ArgumentNullException("userName");
		}
		return new SPBasePermissions_Client(GetUserEffectivePermissions(userName));
	}

	internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionsOptimized(user, this, this);
	}

	public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
	{
		return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionInfo(userName, this, this);
	}

	public bool DoesUserHavePermissions(string login, SPBasePermissions permissionMask)
	{
		SPBasePermissions userEffectivePermissions = GetUserEffectivePermissions(login);
		return (userEffectivePermissions & permissionMask) == permissionMask;
	}

	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(InvalidOperationException), Condition = "There are uncommitted changes on the site", ErrorCode = -1)]
	[ClientCallable]
	public override void ResetRoleInheritance()
	{
		if (IsRootWeb)
		{
			throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", Url));
		}
		base.ResetRoleInheritance();
		m_RoleDefs = null;
	}

	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(InvalidOperationException), Condition = "There are uncommitted changes on the site", ErrorCode = -1)]
	[ClientCallable]
	public override void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
	{
		if (IsRootWeb)
		{
			throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", Url));
		}
		base.BreakRoleInheritance(copyRoleAssignments, clearSubscopes);
	}

	internal void CheckCurrentUserIsSiteAdmin()
	{
		if (CurrentUser == null)
		{
			ULS.SendTraceTag(20739794u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is no current user so they cannot check the site admin status. Setting access denied.");
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		else if (!CurrentUser.IsSiteAdmin)
		{
			ULS.SendTraceTag(20739795u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current user is not a site admin. Setting access denied.");
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
	}

	internal void CheckCurrentUserIsSiteAuditor()
	{
		if (CurrentUser == null || !CurrentUser.IsSiteAuditor)
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
	public Collection<SPWebListInfo> GetWebsAndListsWithUniquePermissions()
	{
		return GetWebsAndListsWithUniquePermissions(excludeUnbrokenWebs: false);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
	public Collection<SPWebListInfo> GetWebsAndListsWithUniquePermissions(bool excludeUnbrokenWebs)
	{
		if (!SPKillSwitch.IsActivated(KillSwitch_RequireSiteAuditorPermissionsInGetWebsAndListsWithUniquePermissions, "11/11/2016", "ICM25813021_CannotCheckSiteAdminInReadOnlyDRFarms"))
		{
			CheckCurrentUserIsSiteAuditor();
		}
		else
		{
			CheckCurrentUserIsSiteAdmin();
		}
		Collection<Guid> webIds = new Collection<Guid>();
		Collection<SPWebListInfo> collection = new Collection<SPWebListInfo>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetWebsAndListsWithUniquePermissions(Site.ID, ID, StoreRelativeUrl))
		{
			using SqlDataReader sqlDataReader = Site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ProcessWebListInfo(sqlDataReader, collection, webIds, includeListInfo: false, excludeWebInfo: false);
				}
			}
			if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ProcessWebListInfo(sqlDataReader, collection, webIds, includeListInfo: false, excludeWebInfo: false);
				}
			}
			if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ProcessWebListInfo(sqlDataReader, collection, webIds, includeListInfo: true, excludeUnbrokenWebs);
				}
			}
			if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ProcessWebListInfo(sqlDataReader, collection, webIds, includeListInfo: true, excludeUnbrokenWebs);
				}
			}
		}
		return collection;
	}

	private void ProcessWebListInfo(SqlDataReader dr, Collection<SPWebListInfo> webListInfos, Collection<Guid> webIds, bool includeListInfo, bool excludeWebInfo)
	{
		string url = dr.GetString(0);
		Guid guid = dr.GetGuid(1);
		string title = dr.GetString(2);
		if (!excludeWebInfo && !webIds.Contains(guid))
		{
			webIds.Add(guid);
			SPWebListInfo item = new SPWebListInfo(url, guid, title, SPObjectType.Web, Guid.Empty, !includeListInfo);
			webListInfos.Add(item);
		}
		if (includeListInfo)
		{
			string url2 = dr.GetString(3);
			Guid guid2 = dr.GetGuid(4);
			string title2 = dr.GetString(5);
			bool boolean = dr.GetBoolean(6);
			SPWebListInfo item2 = new SPWebListInfo(url2, guid, title2, SPObjectType.List, guid2, boolean);
			webListInfos.Add(item2);
		}
	}

	private void EnsureAssociatedGroupInited()
	{
		if (m_associatedGroupInited)
		{
			return;
		}
		int key = 0;
		int key2 = 0;
		int key3 = 0;
		List<int> list = new List<int>();
		string text = AllProperties["vti_associateownergroup"] as string;
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out var result) && result > 0)
		{
			key = result;
			list.Add(result);
		}
		text = AllProperties["vti_associatemembergroup"] as string;
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out result) && result > 0)
		{
			key2 = result;
			list.Add(result);
		}
		text = AllProperties["vti_associatevisitorgroup"] as string;
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out result) && result > 0)
		{
			key3 = result;
			list.Add(result);
		}
		List<int> list2 = new List<int>();
		text = AllProperties["vti_associategroups"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			foreach (string s in array)
			{
				if (int.TryParse(s, out result) && result > 0)
				{
					list.Add(result);
					list2.Add(result);
				}
			}
		}
		SPGroupCollection collection = SiteGroups.GetCollection(list.ToArray());
		Dictionary<int, SPGroup> dictionary = new Dictionary<int, SPGroup>();
		foreach (SPGroup item in collection)
		{
			dictionary[item.ID] = item;
		}
		SPGroup value = null;
		if (dictionary.TryGetValue(key, out value))
		{
			m_ownerGroup = value;
		}
		if (dictionary.TryGetValue(key2, out value))
		{
			m_memberGroup = value;
		}
		if (dictionary.TryGetValue(key3, out value))
		{
			m_visitorGroup = value;
		}
		m_associatedGroupList = new List<SPGroup>();
		foreach (int item2 in list2)
		{
			if (dictionary.TryGetValue(item2, out value) && value != null)
			{
				m_associatedGroupList.Add(value);
			}
		}
		m_associatedGroupInited = true;
	}

	private void SetAssociatedGroupsToPropertyBag()
	{
		if (!m_associatedGroupInited)
		{
			return;
		}
		if (m_ownerGroup == null)
		{
			AllProperties.Remove("vti_associateownergroup");
		}
		else
		{
			AllProperties["vti_associateownergroup"] = m_ownerGroup.ID.ToString(CultureInfo.InvariantCulture);
		}
		if (m_memberGroup == null)
		{
			AllProperties.Remove("vti_associatemembergroup");
		}
		else
		{
			AllProperties["vti_associatemembergroup"] = m_memberGroup.ID.ToString(CultureInfo.InvariantCulture);
		}
		if (m_visitorGroup == null)
		{
			AllProperties.Remove("vti_associatevisitorgroup");
		}
		else
		{
			AllProperties["vti_associatevisitorgroup"] = m_visitorGroup.ID.ToString(CultureInfo.InvariantCulture);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPGroup associatedGroup in m_associatedGroupList)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(associatedGroup.ID.ToString(CultureInfo.InvariantCulture));
		}
		AllProperties["vti_associategroups"] = stringBuilder.ToString();
	}

	private void AddToAssociatedGroupList(SPGroup group, bool addAtBegin)
	{
		if (m_associatedGroupList == null || group == null)
		{
			return;
		}
		for (int i = 0; i < m_associatedGroupList.Count; i++)
		{
			if (m_associatedGroupList[i].ID == group.ID)
			{
				if (addAtBegin)
				{
					m_associatedGroupList.RemoveAt(i);
					m_associatedGroupList.Insert(0, group);
				}
				return;
			}
		}
		if (addAtBegin)
		{
			m_associatedGroupList.Insert(0, group);
		}
		else
		{
			m_associatedGroupList.Add(group);
		}
	}

	[ClientCallableMethod]
	public void CreateDefaultAssociatedGroups(string userLogin, string userLogin2, string groupNameSeed)
	{
		SPUtilityInternal.CreateDefaultSharePointGroups(this, userLogin, userLogin2, groupNameSeed, currentUserIsBackupOwner: true);
	}

	internal void CreateDefaultAssociatedGroups(string userLogin, string userLogin2, string groupNameSeed, bool currentUserIsBackupOwner)
	{
		SPUtilityInternal.CreateDefaultSharePointGroups(this, userLogin, userLogin2, groupNameSeed, currentUserIsBackupOwner);
	}

	public void RenameDefaultAssociatedGroups(string groupNameSeed)
	{
		SPUtilityInternal.RenameDefaultSharePointGroups(this, groupNameSeed);
	}
}
