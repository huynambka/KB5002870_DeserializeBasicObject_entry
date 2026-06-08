using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using BihConsumerInterop;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[ComVisible(true)]
[Guid("0FF1CE16-0016-0000-0000-000000000000")]
[ProgId("OSearch16.CSTS3Helper")]
internal class CSTS3Helper : MarshalByRefObject, ISTS3Helper
{
	internal delegate string UserFieldNormalizerDelegate(string[] userFieldValues);

	private enum ActionType
	{
		GTHR_CA_ADD,
		GTHR_CA_DELETE,
		GTHR_CA_MODIFY,
		GTHR_CA_MOVE_RENAME,
		GTHR_CA_UPDATESECURITY
	}

	private enum Scope
	{
		SCOPE_SHALLOW = 1,
		SCOPE_DEEP
	}

	internal struct ListItemSecurity
	{
		internal int id;

		internal Guid scopeId;

		internal bool isRedirectedUrl;

		internal ListItemSecurity(int id, Guid scopeId, bool isRedirectedUrl)
		{
			this.id = id;
			this.scopeId = scopeId;
			this.isRedirectedUrl = isRedirectedUrl;
		}
	}

	private const string s_AllowedInRoot = "AllowedInRoot";

	private const string s_strWebServiceRelativeUrl = "/_vti_bin/sitedata.asmx";

	private const string s_ows_BaseName = "ows_BaseName";

	private const string s_strSeparator = ";#";

	private const string s_Site = "Site";

	private const string s_ContentDatabase = "ContentDatabase";

	private const string s_URL = "URL";

	private const string s_URLIsHostHeader = "URLIsHostHeader";

	private const string s_Version = "Version";

	private const string s_WebVersion = "UIVersion";

	private const string s_LastModified = "LastModified";

	private const string s_Created = "Created";

	private const string s_Metadata = "Metadata";

	private const string s_Groups = "Groups";

	private const string s_Group = "Group";

	private const string s_GroupId = "GroupId";

	private const string s_Webs = "Webs";

	private const string s_Web = "Web";

	private const string s_PortalURL = "PortalURL";

	private const string s_UserProfileGUID = "UserProfileGUID";

	private const string s_RootWebId = "RootWebId";

	private const string s_Name = "Name";

	private const string s_ID = "ID";

	private const string s_Indexed = "Indexed";

	private const string s_IsRichText = "IsRichText";

	private const string s_IsMultiValued = "IsMultiValued";

	private const string s_SourceId = "SourceId";

	private const string s_Users = "Users";

	private const string s_User = "User";

	private const string s_Lists = "Lists";

	private const string s_List = "List";

	private const string s_ListItem = "ListItem";

	private const string s_ACL = "ACL";

	private const string s_Title = "Title";

	private const string s_DefaultTitle = "DefaultTitle";

	private const string s_Description = "Description";

	private const string s_Author = "Author";

	private const string s_Language = "Language";

	private const string s_CRC = "CRC";

	private const string s_NoIndex = "NoIndex";

	private const string s_CrawlNonDefaultViews = "CrawlNonDefaultViews";

	private const string s_ExternalSecurity = "ExternalSecurity";

	private const string s_ScopeID = "ScopeID";

	private const string s_DefaultHomePage = "DefaultHomePage";

	private const string s_InheritedSecurity = "InheritedSecurity";

	private const string s_AllowAnonymousAccess = "AllowAnonymousAccess";

	private const string s_AnonymousViewListItems = "AnonymousViewListItems";

	private const string s_IsIRMProtected = "IsIRMProtected";

	private const string s_IRMPolicyTitle = "IRMPolicyTitle";

	private const string s_IRMSupportedTypes = "IRMSupportedTypes";

	internal const string s_True = "True";

	internal const string s_False = "False";

	internal const string s_IsDomainGroup = "IsDomainGroup";

	private const string s_Views = "Views";

	private const string s_Schema = "Schema";

	private const string s_ReadSecurity = "ReadSecurity";

	private const string s_BaseType = "BaseType";

	private const string s_BaseTemplate = "BaseTemplate";

	private const string s_DefaultViewUrl = "DefaultViewUrl";

	private const string s_DefaultViewItemUrl = "DefaultViewItemUrl";

	private const string s_RootFolder = "RootFolder";

	private const string s_Type = "Type";

	private const string s_Value = "Value";

	private const string s_z_row = "z:row";

	private const string s_rs_data = "rs:data";

	private const string s_Scope = "scope";

	private const string s_ItemScopeId = "id";

	private const string s_ows_scopeID = "ows_ScopeId";

	private const string s_ows_ServerRedirected = "ows_ServerRedirected";

	private const string s_ows_ServerRedirectedUrl = "ows_ServerRedirectedUrl";

	private const string s_ItemCount = "ItemCount";

	private const string s_ows_ID = "ows_ID";

	private const string s_ows_Modified = "ows_Modified";

	private const string s_ows_FSObjType = "ows_FSObjType";

	private const string s_ows_FileRef = "ows_FileRef";

	private const string s_ows_UniqueId = "ows_UniqueId";

	private const string s_ows_Author = "ows_Author";

	private const string s_ows_AuthorUserId = "ows_AuthorUserId";

	private const string s_ows_AssignedTo = "ows_AssignedTo";

	private const string s_PH_ows_AssignedToId = "PH_ows_AssignedToId";

	private const string s_ows_Editor = "ows_Editor";

	private const string s_ows_EditorUserId = "ows_EditorUserId";

	private const string s_ows_SharedWithUsers = "ows_SharedWithUsers";

	private const string s_ows_SharedWithUsersIds = "ows_SharedWithUsersIds";

	private const string s_Item = "Item";

	private const string s_Count = "Count";

	private const string s_Attachment = "Attachment";

	private const string s_Folder = "Folder";

	private const string s_File = "File";

	private const string s_LoginName = "LoginName";

	private const string s_UserKey = "UserKey";

	private const string s_BinaryIdentifier = "BinaryIdentifier";

	private const string s_LogoURL = "LogoURL";

	private const string s_LogoDescription = "LogoDescription";

	private const string s_Sid = "Sid";

	private const string s_IsSiteAdmin = "IsSiteAdmin";

	private const string s_IsShareByEmailGuest = "IsShareByEmailGuestUser";

	private const string s_IsShareByLinkGuest = "IsShareByLinkGuestUser";

	private const string s_IsSurveyQuestion = "IsSurveyQuestion";

	private const string s_IsAppendOnlyField = "IsAppendOnlyField";

	private const string s_MemberID = "memberid";

	private const string s_Permission = "permission";

	private const string s_Mask = "mask";

	private const string s_ChangeId = "ChangeId";

	private const string s_SiteSubscriptionId = "SiteSubscriptionId";

	private const string s_IndexedProperties = "IndexedProperties";

	private const string s_Property = "Property";

	private const string s_WebTemplate = "WebTemplate";

	private const string s_SiteTemplate = "SiteTemplate";

	private const string s_SiteTemplateId = "SiteTemplateId";

	private const string s_SequenceNumber = "SequenceNumber";

	private const string s_IsPublishingCatalog = "IsPublishingCatalog";

	private const string s_IsPublishingCatalogItem = "IsPublishingCatalogItem";

	private const string s_ows_ContentTypeId = "ows_ContentTypeId";

	private const string s_PointPublishing_StoryPageContent = "d6f4979ac7344045a64c9918d025e40e";

	private const string s_SharedWithMeId = "ef991a83108d44078ee5ccc0c3d836b9";

	internal const string s_taxValuePrefixTaggingTermWithLabel = "L0|";

	internal const string s_taxValuePrefixTaggingGuid = "GP0|";

	internal const string s_taxValuePrefixPathGuid = "GPP|";

	internal const string s_taxValuePrefixTSetGuid = "GTSet|";

	private const string s_taxonomyCatchAll = "ows_TaxCatchAll";

	internal const string s_taxFieldIdExt = "ows_taxId_";

	private const string s_taxFieldIdExtNoOws = "taxId_";

	private const string s_taxFieldHiddenExt = "TaxHTField";

	internal const string s_taxFacetProperty = "MetadataFacetInfo";

	internal const string s_taxAllTagsProperty = "MetadataAllTagsInfo";

	private const string s_SPLocationProperty = "SPLocationInfo";

	private const string s_SiteUrlProperty = "SPLocationSite";

	private const string s_ListIdProperty = "SPLocationList";

	private const string s_AutoFieldQueryableNoOws = "q_";

	private const string s_AutoFieldNoOws = "r_";

	private const string ows_Prefix = "ows_";

	private const string s_RichFieldNoOws = "richtext_";

	private const string s_AllUserInfo = "ows_People";

	private const string s_AllUserInfoNoOws = "People";

	private const string s_ListUserFieldPrefix = "user_";

	private const string s_SiteUserFieldPrefix = "USER";

	private const char TaxonomyBarDelimiter = '|';

	private const string s_CrawlPropDelimiter = "#cr4wldel#";

	private const char TaxonomySemicolonDelimiter = ';';

	private const string TaxonomyCatchAllDelimiter = ";#";

	private const string s_DefaultHomePageListId = "DefaultHomePageListId";

	private const string s_DefaultHomePageItemId = "DefaultHomePageItemId";

	private const string s_DefaultHomePageScopeId = "DefaultHomePageScopeId";

	private const string s_SPSite = "SPSite";

	private const string s_SPContentDatabase = "SPContentDatabase";

	private const string s_SPWeb = "SPWeb";

	private const string s_SPList = "SPList";

	private const string s_SPListItem = "SPListItem";

	private const string s_SPFolder = "SPFolder";

	private const string s_SPFile = "SPFile";

	private const string s_SPView = "SPView";

	private const string s_Change = "Change";

	private const string s_Unchanged = "Unchanged";

	private const string s_Add = "Add";

	private const string s_Delete = "Delete";

	private const string s_RenameMove = "RenameMove";

	private const string s_UpdateDeep = "UpdateDeep";

	private const string s_UpdateShallow = "UpdateShallow";

	private const string s_UpdateSecurity = "UpdateSecurity";

	private const string s_UpdateSecurityScope = "UpdateSecurityScope";

	private const string s_Id = "Id";

	private const string s_ParentId = "ParentId";

	private const string s_ChangeTime = "ChangeTime";

	private const string s_SiteId = "SiteId";

	private const string s_PHInternal = "_PHInternal";

	private const string s_Permissions = "permissions";

	private const string s_InternalUrl = "InternalUrl";

	private const string s_DisplayUrl = "DisplayUrl";

	private const string s_ServerUrl = "ServerUrl";

	private const string s_Messages = "Messages";

	private const string s_Message = "Message";

	private const string s_Policies = "Policies";

	private const string s_PolicyUser = "PolicyUser";

	private const string s_GrantMask = "GrantMask";

	private const string s_DenyMask = "DenyMask";

	private const string s_AnonymousGrantMask = "AnonymousGrantMask";

	private const string s_AnonymousDenyMask = "AnonymousDenyMask";

	private const string s_AnonymousPermMask = "AnonymousPermMask";

	private const string s_AnonymousPermMaskRaw = "AnonymousPermMaskRaw";

	private const string s_Exception = "Exception";

	private const string s_ExMessage = "ExMessage";

	private const string s_Server = "Server";

	private const string s_AlternateDomains = "AlternateDomains";

	private const string s_IncomingURL = "IncomingUrl";

	private const string s_WebApplicationId = "WebApplicationId";

	internal const string s_GetChanges = "GetChanges";

	internal const string s_ObjectType = "ObjectType";

	internal const string s_ContentDatabaseId = "ContentDatabaseId";

	internal const string s_StartChangeId = "StartChangeId";

	internal const string s_EndChangeId = "EndChangeId";

	internal const string s_RequestLoad = "RequestLoad";

	internal const string s_MaxSizeChangesToGet = "MaxSizeChangesToGet";

	internal const string s_GetMetadata = "GetMetadata";

	internal const string s_IgnoreSecurityIfInherit = "IgnoreSecurityIfInherit";

	internal const string s_MaxItemSizeInKB = "MaxItemSizeInKB";

	private const string s_MoreChanges = "MoreChanges";

	internal const string s_GetContent = "GetContent";

	internal const string s_ObjectId = "ObjectId";

	internal const string s_FolderUrl = "FolderUrl";

	internal const string s_ItemId = "ItemId";

	internal const string s_RetrieveChildItems = "RetrieveChildItems";

	internal const string s_SecurityOnly = "SecurityOnly";

	internal const string s_LastItemIdOnPage = "LastItemIdOnPage";

	internal const string s_AllowRichText = "AllowRichText";

	internal const string s_RemoveInvalidXmlChars = "RemoveInvalidXmlChars";

	internal const string s_ShareByEmailEnabled = "ShareByEmailEnabled";

	internal const string s_DomainList = "DomainList";

	internal const string s_RestrictedToRegion = "RestrictedToRegion";

	internal const string s_ComplianceAttribute = "ComplianceAttribute";

	internal const string s_DepartmentId = "DepartmentId";

	internal const string s_GeoLocation = "GeoLocation";

	internal const string s_PointPublishingPage = "PointPublishing.aspx";

	internal const string s_IsDeletedForMigration = "IsDeletedForMigration";

	private const char NormalizedUserFieldValueSeparator = '|';

	private const int SecurityBlobVerifier = 267505153;

	private CProtocolHelper m_ProtocolHelper;

	private SiteDataImpl m_wsSiteData;

	private CSite m_Site = new CSite();

	private CWeb m_Web = new CWeb();

	private CList m_List = new CList();

	private CListItem m_ListItem;

	private bool m_IgnoreTenantization;

	private bool m_ValidateAamMappings;

	private WssVersions m_protocolVersion;

	private static BihConsumerInterop.BihConsumerRetail bihConsumer = new BihConsumerInterop.BihConsumerRetail("", "WSSv3PH");

	private static readonly Lazy<Regex> HtmlTagRegex = new Lazy<Regex>(() => new Regex(">(\\S)", RegexOptions.Compiled));

	private static readonly string[] s_PropertiesThatEmitPrefixes = new string[4] { "ows_Author", "ows_AssignedTo", "ows_Editor", "ows_SharedWithUsers" };

	private static readonly string[] s_PrefixPropertyNames = new string[4] { "ows_AuthorUserId", "PH_ows_AssignedToId", "ows_EditorUserId", "ows_SharedWithUsersIds" };

	private static readonly string[] UserFieldUserValuesDelimiter = new string[1] { ",#" };

	private static readonly string NormalizedUserFieldValueSeparatorPadded = " " + '|' + " ";

	private SiteDataImpl SiteData
	{
		get
		{
			if (m_wsSiteData == null)
			{
				m_wsSiteData = SiteDataManager.CreateSiteData(m_protocolVersion, m_ProtocolHelper);
			}
			return m_wsSiteData;
		}
	}

	public CSTS3Helper()
	{
		ServicePointManager.DefaultConnectionLimit = 256;
		ServicePointManager.Expect100Continue = false;
		m_wsSiteData = null;
		m_ProtocolHelper = new CProtocolHelper();
	}

	~CSTS3Helper()
	{
	}

	public uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError, bool fIgnoreTenantization, bool fValidateAamMappings)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			m_IgnoreTenantization = fIgnoreTenantization;
			m_ValidateAamMappings = fValidateAamMappings;
			m_ProtocolHelper.Init(iAuthenticationType, strUser, strPassword, strProxyName, fBypassLocal, strBypassList, strProxyUserName, strProxyPassword, strUserAgent, iTimeout, CertData);
			if (fIgnoreCertCNError && ServicePointManager.ServerCertificateValidationCallback == null)
			{
				ServicePointManager.ServerCertificateValidationCallback = (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors SslPolicyErrors) => true;
			}
			m_protocolVersion = WssVersions.STS_VERSION_V3;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint SetClaimsCookies(string claimsCookies)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			m_ProtocolHelper.ClaimsCookies = claimsCookies;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetResponseCookies(out string strCookies)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			strCookies = m_ProtocolHelper.ResponseCookies;
		}
		catch (Exception ex)
		{
			strCookies = null;
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint SetProtocolVersion(int wssVersion)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			if (wssVersion != (int)m_protocolVersion)
			{
				m_protocolVersion = (WssVersions)wssVersion;
				m_wsSiteData = null;
			}
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			m_ProtocolHelper.SetCrawlTarget(strCrawlTarget, fUseSsl, fUseForIntranet);
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	private static WssVersions GetSTSVersion(string strVersion)
	{
		if (string.IsNullOrEmpty(strVersion) || strVersion.StartsWith("12.", StringComparison.OrdinalIgnoreCase))
		{
			return WssVersions.STS_VERSION_V3;
		}
		if (strVersion.StartsWith("14.", StringComparison.OrdinalIgnoreCase))
		{
			return WssVersions.STS_VERSION_V4;
		}
		return WssVersions.STS_VERSION_V5;
	}

	private static bool IsSTSVersionV3(string strVersion)
	{
		if (string.IsNullOrEmpty(strVersion) || strVersion.StartsWith("12.", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public uint GetSiteUrl(string strUrl, string strWSUrl, out string strSite, out string strSiteGuid)
	{
		m_ProtocolHelper.ResetLastError();
		strSite = null;
		strSiteGuid = null;
		try
		{
			SiteData.Url = strWSUrl + "/_vti_bin/sitedata.asmx";
			SiteData.Credentials = m_ProtocolHelper.GetCredentials(SiteData.Url);
			SiteData.GetSiteUrl(strUrl, out strSite, out strSiteGuid);
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072385u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetSiteUrl fails. error {0}, strUrl {1}, strWSUrl {2}", result.ToString(), strUrl, strWSUrl);
			return result;
		}
		return 0u;
	}

	public uint GetContentDBChangeId(string strVirtualServerUrl, string strContentDb, out string strChangeId, out string strId)
	{
		m_ProtocolHelper.ResetLastError();
		strChangeId = null;
		strId = null;
		try
		{
			string lastItemIdOnPage = null;
			ULS.SendTraceTag(4072386u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetContentDBChangeId is about to call WS for content database, strVirtualServerUrl {0}, strContentDb {1}", strVirtualServerUrl, strContentDb);
			bihConsumer.BehaveAndThrow("GetContentDBChangeId_SiteData_GetContent_ContentDatabase", new Exception());
			string wSSContent = SiteData.GetWSSContent(strVirtualServerUrl, ObjectType.ContentDatabase, strContentDb, null, null, retrieveChildItems: false, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072387u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetContentDBChangeId received WS response {0}", wSSContent);
			XmlReader xmlReader = GetXmlReader(wSSContent);
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element == xmlReader.NodeType && "Metadata" == xmlReader.Name)
				{
					strChangeId = xmlReader.GetAttribute("ChangeId");
					strId = xmlReader.GetAttribute("ID");
					break;
				}
			}
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072388u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetContentDBChangeId fails. error {0}, strVirtualServerUrl {1}, strContentDb {2}", result.ToString(), strVirtualServerUrl, strContentDb);
			return result;
		}
		return 0u;
	}

	public uint GetContentDatabases(string strVirtualServerUrl, string strToken, out sContentDatabaseHeader[] vContentDatabases)
	{
		m_ProtocolHelper.ResetLastError();
		vContentDatabases = null;
		try
		{
			ULS.SendTraceTag(4072389u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetContentDatabases is about to call WS for virtual server content, strVirtualServerUrl {0}", strVirtualServerUrl);
			string lastItemIdOnPage = null;
			string wSSContent = SiteData.GetWSSContent(strVirtualServerUrl, ObjectType.VirtualServer, null, null, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072390u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetContentDatabases received WS response {0}", wSSContent);
			ArrayList arrayList = new ArrayList();
			XmlReader xmlReader = GetXmlReader(wSSContent);
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element == xmlReader.NodeType && "ContentDatabase" == xmlReader.Name)
				{
					arrayList.Add(new sContentDatabaseHeader
					{
						ID = xmlReader.GetAttribute("ID")
					});
				}
			}
			vContentDatabases = (sContentDatabaseHeader[])arrayList.ToArray(typeof(sContentDatabaseHeader));
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072391u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetContentDatabases fails. error {0}, strVirtualServerUrl {1}", result.ToString(), strVirtualServerUrl);
			return result;
		}
		return 0u;
	}

	public uint GetSites(string strVirtualServerUrl, string strContentDatabaseId, string strToken, out sSite3Header[] vSites)
	{
		m_ProtocolHelper.ResetLastError();
		vSites = null;
		try
		{
			ULS.SendTraceTag(4072392u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetContentDBChangeId is about to call WS for content database, strVirtualServerUrl {0}, strContentDatabaseId {1}", strVirtualServerUrl, strContentDatabaseId);
			string lastItemIdOnPage = null;
			string wSSContent = SiteData.GetWSSContent(strVirtualServerUrl, ObjectType.ContentDatabase, strContentDatabaseId, null, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072393u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetSites received WS response {0}", wSSContent);
			ArrayList arrayList = new ArrayList();
			XmlReader xmlReader = GetXmlReader(wSSContent);
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element != xmlReader.NodeType || !("Site" == xmlReader.Name))
				{
					continue;
				}
				string attribute = xmlReader.GetAttribute("URL");
				if (attribute == null || !CommonUtilities.IsSiteMaster(attribute))
				{
					sSite3Header sSite3Header2 = new sSite3Header
					{
						Url = attribute,
						ID = xmlReader.GetAttribute("ID"),
						LastModified = DateTime.MinValue.ToString(),
						TenantID = xmlReader.GetAttribute("SiteSubscriptionId")
					};
					if (sSite3Header2.TenantID == null)
					{
						sSite3Header2.TenantID = Guid.Empty.ToString();
					}
					arrayList.Add(sSite3Header2);
				}
			}
			vSites = (sSite3Header[])arrayList.ToArray(typeof(sSite3Header));
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072394u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetSites fails. error {0}, strVirtualServerUrl {1}, strContentDatabaseId {2}", result.ToString(), strVirtualServerUrl, strContentDatabaseId);
			return result;
		}
		return 0u;
	}

	private WssVersions GetVirtualServerPolicyInternal(string strStsUrl, WssVersions serverVersion, out sPolicyUser[] vUsers, out sPolicyUser anonymousUser, out string strVersion, out string[] vServerWFEs, out string[] vIRMSupportedTypes, out bool fIsHostHeader, out bool fIsAllUsersNT, out bool fIncludeSiteIdInCompactURL)
	{
		WssVersions wssVersions = WssVersions.STS_VERSION_V3;
		m_ProtocolHelper.ResetLastError();
		vUsers = null;
		vServerWFEs = null;
		vIRMSupportedTypes = null;
		anonymousUser = default(sPolicyUser);
		fIsHostHeader = false;
		strVersion = null;
		fIsAllUsersNT = true;
		fIncludeSiteIdInCompactURL = false;
		uint num = 0u;
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		ULS.SendTraceTag(4072395u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetVirtualServerPolicy is about to call WS for virtual server, strVirtualServerUrl {0}", strStsUrl);
		string lastItemIdOnPage = null;
		string text = "";
		if (serverVersion < WssVersions.STS_VERSION_V5)
		{
			text = SiteData.GetWSSContent(strStsUrl, ObjectType.VirtualServer, null, null, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage);
		}
		else
		{
			m_wsSiteData = null;
			m_protocolVersion = serverVersion;
			text = SiteData.GetWSSContent(strStsUrl, ObjectType.VirtualServer, null, null, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage);
		}
		ULS.SendTraceTag(4072396u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetVirtualServerPolicy received WS response {0}", text);
		ArrayList arrayList = new ArrayList();
		List<string> list = new List<string>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		XmlReader xmlReader = GetXmlReader(text);
		bool flag2 = false;
		bool flag3 = false;
		while (flag2 || xmlReader.Read())
		{
			flag2 = false;
			if (XmlNodeType.Element != xmlReader.NodeType)
			{
				continue;
			}
			if ("Metadata" == xmlReader.Name)
			{
				fIsHostHeader = xmlReader.GetAttribute("URLIsHostHeader") == "True";
				string attribute = xmlReader.GetAttribute("IRMSupportedTypes");
				if (!string.IsNullOrEmpty(attribute))
				{
					vIRMSupportedTypes = attribute.Split(',');
				}
				strVersion = xmlReader.GetAttribute("Version");
				wssVersions = GetSTSVersion(strVersion);
				if (wssVersions != serverVersion && wssVersions >= WssVersions.STS_VERSION_V5)
				{
					return wssVersions;
				}
				Version result = null;
				if (Version.TryParse(strVersion, out result))
				{
					Version version = new Version(15, 0, 4000);
					if (result >= version)
					{
						fIncludeSiteIdInCompactURL = true;
					}
				}
				flag3 = IsSTSVersionV3(strVersion);
			}
			if ("Policies" == xmlReader.Name)
			{
				string strXmlInput = xmlReader.ReadOuterXml();
				flag2 = true;
				XmlReader xmlReader2 = GetXmlReader(strXmlInput);
				xmlReader2.Read();
				ulong num2 = ulong.Parse(xmlReader2.GetAttribute("AnonymousGrantMask"), NumberStyles.Integer, CultureInfo.InvariantCulture);
				ulong num3 = ulong.Parse(xmlReader2.GetAttribute("AnonymousDenyMask"), NumberStyles.Integer, CultureInfo.InvariantCulture);
				anonymousUser.fViewPages = (num2 & 0x20000) != 0;
				anonymousUser.fDenyViewPages = (num3 & 0x20000) != 0;
				anonymousUser.fViewListItems = (num2 & 1) != 0;
				anonymousUser.fDenyViewListItems = (num3 & 1) != 0;
				anonymousUser.fManageLists = ((m_protocolVersion >= WssVersions.STS_VERSION_V5) ? ((num2 & 0x100) != 0) : ((num2 & 0x800) != 0));
				anonymousUser.fDenyManageLists = ((m_protocolVersion >= WssVersions.STS_VERSION_V5) ? ((num3 & 0x100) != 0) : ((num3 & 0x800) != 0));
				anonymousUser.fOpenListItems = (num2 & 0x20) != 0;
				anonymousUser.fDenyOpenListItems = (num3 & 0x20) != 0;
				anonymousUser.fViewFormPages = (num2 & 0x1000) != 0;
				anonymousUser.fDenyViewFormPages = (num3 & 0x1000) != 0;
				while (xmlReader2.Read())
				{
					if (XmlNodeType.Element == xmlReader2.NodeType && "PolicyUser" == xmlReader2.Name)
					{
						num2 = ulong.Parse(xmlReader2.GetAttribute("GrantMask"), NumberStyles.Integer, CultureInfo.InvariantCulture);
						num3 = ulong.Parse(xmlReader2.GetAttribute("DenyMask"), NumberStyles.Integer, CultureInfo.InvariantCulture);
						sPolicyUser sPolicyUser2 = new sPolicyUser
						{
							strSID = xmlReader2.GetAttribute("Sid")
						};
						bool flag4 = string.IsNullOrEmpty(sPolicyUser2.strSID);
						sPolicyUser2.strLogin = GetUserLogin(xmlReader2, flag4, "BinaryIdentifier");
						if (flag3 && flag4)
						{
							sPolicyUser2.strLogin = ClaimsFormatter.EncodeClaimFromFormsFullName(strStsUrl, sPolicyUser2.strLogin, m_ProtocolHelper);
						}
						sPolicyUser2.fViewPages = (num2 & 0x20000) != 0;
						sPolicyUser2.fDenyViewPages = (num3 & 0x20000) != 0;
						sPolicyUser2.fViewListItems = (num2 & 1) != 0;
						sPolicyUser2.fDenyViewListItems = (num3 & 1) != 0;
						sPolicyUser2.fManageLists = ((m_protocolVersion >= WssVersions.STS_VERSION_V5) ? ((num2 & 0x100) != 0) : ((num2 & 0x800) != 0));
						sPolicyUser2.fDenyManageLists = ((m_protocolVersion >= WssVersions.STS_VERSION_V5) ? ((num3 & 0x100) != 0) : ((num3 & 0x800) != 0));
						sPolicyUser2.fOpenListItems = (num2 & 0x20) != 0;
						sPolicyUser2.fDenyOpenListItems = (num3 & 0x20) != 0;
						sPolicyUser2.fViewFormPages = (num2 & 0x1000) != 0;
						sPolicyUser2.fDenyViewFormPages = (num3 & 0x1000) != 0;
						if (flag4)
						{
							fIsAllUsersNT = false;
						}
						arrayList.Add(sPolicyUser2);
					}
				}
			}
			if ("Server" == xmlReader.Name)
			{
				string attribute2 = xmlReader.GetAttribute("URL");
				if (!string.IsNullOrEmpty(attribute2))
				{
					flag = true;
					string strFailureReason = string.Empty;
					num = IsValidCrawlTarget(strStsUrl, attribute2, fIsHostHeader, out strFailureReason);
					if (num == 0)
					{
						list.Add(attribute2);
					}
					else
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "URL: {0} Reason: {1} Error {2}. ", new object[3] { attribute2, strFailureReason, num }));
						ULS.SendMappedEventTag(4072397u, ULSEvent.eventSearchGathererCrawlTargetUnavailable, attribute2, strFailureReason, num.ToString());
						ULS.SendTraceTag(4072398u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "{0} is not a valid Crawl Target for URL: {1} IsHostHeaderSite {2} FailureReason {3} Error {4}", attribute2, strStsUrl, fIsHostHeader, strFailureReason, num);
					}
				}
			}
			if (!("AlternateDomains" == xmlReader.Name))
			{
				continue;
			}
			string strXmlInput2 = xmlReader.ReadOuterXml();
			XmlReader xmlReader3 = GetXmlReader(strXmlInput2);
			while (xmlReader3.Read())
			{
				if (XmlNodeType.Element == xmlReader3.NodeType && "IncomingUrl" == xmlReader3.Name)
				{
					xmlReader3.Read();
					if (XmlNodeType.Text == xmlReader3.NodeType)
					{
						dictionary.Add(xmlReader3.Value, xmlReader3.Value);
					}
				}
			}
		}
		if (flag && list.Count == 0)
		{
			ULS.SendTraceTag(4072399u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "All Crawl Targets are invalid for URL: {0} the requests will hit the URL {0}", strStsUrl);
			throw new CrawlException(num, stringBuilder.ToString());
		}
		vUsers = (sPolicyUser[])arrayList.ToArray(typeof(sPolicyUser));
		vServerWFEs = list.ToArray();
		if (wssVersions >= WssVersions.STS_VERSION_V5 && m_ValidateAamMappings && !dictionary.ContainsKey(strStsUrl) && !fIsHostHeader)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "URL: {0} does not match any of the AAM Mappings registered for the server", new object[1] { strStsUrl }));
			ULS.SendTraceTag(4072400u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "Host {0} does not match any of the AAM Mappings registered for the server", strStsUrl);
			throw new CrawlException(stringBuilder2.ToString());
		}
		return wssVersions;
	}

	public uint GetVirtualServerPolicy(string strStsUrl, out sPolicyUser[] vUsers, out sPolicyUser anonymousUser, out string strVersion, out string[] vServerWFEs, out string[] vIRMSupportedTypes, out bool fIsHostHeader, out bool fIsAllUsersNT, out bool fIncludeSiteIdInCompactURL)
	{
		vUsers = null;
		vServerWFEs = null;
		vIRMSupportedTypes = null;
		anonymousUser = default(sPolicyUser);
		fIsHostHeader = false;
		strVersion = null;
		fIsAllUsersNT = true;
		fIncludeSiteIdInCompactURL = false;
		WssVersions serverVersion = WssVersions.STS_VERSION_V3;
		try
		{
			WssVersions virtualServerPolicyInternal = GetVirtualServerPolicyInternal(strStsUrl, serverVersion, out vUsers, out anonymousUser, out strVersion, out vServerWFEs, out vIRMSupportedTypes, out fIsHostHeader, out fIsAllUsersNT, out fIncludeSiteIdInCompactURL);
			if (virtualServerPolicyInternal >= WssVersions.STS_VERSION_V5)
			{
				GetVirtualServerPolicyInternal(strStsUrl, virtualServerPolicyInternal, out vUsers, out anonymousUser, out strVersion, out vServerWFEs, out vIRMSupportedTypes, out fIsHostHeader, out fIsAllUsersNT, out fIncludeSiteIdInCompactURL);
			}
		}
		catch (Exception ex)
		{
			uint num = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072401u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetVirtualServerPolicy fail. error {0}, strStsUrl {1}", num, strStsUrl);
			return num;
		}
		return 0u;
	}

	private void InitSite(string strSiteUrl)
	{
		if (!(strSiteUrl != m_Site.m_strUrl))
		{
			return;
		}
		m_Site.Reset();
		string text = null;
		if (text == null)
		{
			ULS.SendTraceTag(4072402u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "InitSite is about to call WS for site collection, strSiteUrl {0}", strSiteUrl);
			string lastItemIdOnPage = null;
			text = SiteData.GetWSSContent(strSiteUrl, ObjectType.SiteCollection, null, null, null, retrieveChildItems: false, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072403u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "InitSite received WS response {0}", text);
		}
		XmlReader xmlReader = GetXmlReader(text);
		bool flag = false;
		while (flag || xmlReader.Read())
		{
			flag = false;
			if (XmlNodeType.Element == xmlReader.NodeType)
			{
				if ("Metadata" == xmlReader.Name)
				{
					m_Site.m_strMetadataXml = xmlReader.ReadOuterXml();
					flag = true;
				}
				if ("Groups" == xmlReader.Name)
				{
					XmlReader xmlReader2 = xmlReader.ReadSubtree();
					ParseGroupCollection(xmlReader2);
					xmlReader2.Close();
				}
			}
		}
		m_Site.m_strUrl = strSiteUrl;
	}

	private void ParseGroupCollection(XmlReader groupReader)
	{
		while (groupReader.Read())
		{
			if (XmlNodeType.Element == groupReader.NodeType && "Group" == groupReader.Name)
			{
				groupReader.Read();
				sSecurityGroup item = new sSecurityGroup
				{
					strName = groupReader.GetAttribute("Name"),
					strId = groupReader.GetAttribute("ID")
				};
				m_Site.m_liGroups.Add(item);
				groupReader.Read();
				XmlReader xmlReader = groupReader.ReadSubtree();
				bool fIsAllUsersNT = true;
				GetUsersFromXml(xmlReader, out var vUsers, out fIsAllUsersNT);
				xmlReader.Close();
				m_Site.IsAllUsersNT = m_Site.IsAllUsersNT && fIsAllUsersNT;
				m_Site.m_htUserInGroups.Add(item.strName, vUsers);
			}
		}
	}

	private void ParseIndexedPropertiesCollections(XmlReader indexedPropertiesReader, List<sPropValue> propValues)
	{
		while (indexedPropertiesReader.Read())
		{
			if (XmlNodeType.Element == indexedPropertiesReader.NodeType && indexedPropertiesReader.Name == "Property")
			{
				string attribute = indexedPropertiesReader.GetAttribute("Name");
				string attribute2 = indexedPropertiesReader.GetAttribute("Value");
				string attribute3 = indexedPropertiesReader.GetAttribute("Type");
				AddPropValue(propValues, attribute, attribute2, attribute3);
			}
		}
	}

	public uint GetSite(string strSiteUrl, out sSite3 site)
	{
		m_ProtocolHelper.ResetLastError();
		site = default(sSite3);
		try
		{
			InitSite(strSiteUrl);
			XmlReader xmlReader = GetXmlReader(m_Site.m_strMetadataXml);
			xmlReader.Read();
			site.ID = xmlReader.GetAttribute("ID");
			site.LastModified = xmlReader.GetAttribute("LastModified");
			site.PortalUrl = xmlReader.GetAttribute("PortalURL");
			site.UserProfileGUID = xmlReader.GetAttribute("UserProfileGUID");
			site.RootWebId = xmlReader.GetAttribute("RootWebId");
			site.ChangeId = xmlReader.GetAttribute("ChangeId");
			site.ContentDatabaseId = xmlReader.GetAttribute("ContentDatabaseId");
			site.AllowedDomainList = xmlReader.GetAttribute("DomainList");
			site.RestrictedToRegion = -1;
			string attribute = xmlReader.GetAttribute("RestrictedToRegion");
			if (!string.IsNullOrEmpty(attribute))
			{
				int result;
				if (attribute == "False" || attribute == "True")
				{
					site.RestrictedToRegion = ((attribute == "True") ? 1 : 0);
				}
				else if (int.TryParse(attribute, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					site.RestrictedToRegion = result;
				}
			}
			string attribute2 = xmlReader.GetAttribute("CRC");
			if (!string.IsNullOrEmpty(attribute2))
			{
				site.CRC = uint.Parse(attribute2, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			else
			{
				site.CRC = 0u;
			}
			string attribute3 = xmlReader.GetAttribute("ComplianceAttribute");
			if (!string.IsNullOrEmpty(attribute3))
			{
				site.ComplianceAttribute = attribute3;
			}
			else
			{
				site.ComplianceAttribute = string.Empty;
			}
			string attribute4 = xmlReader.GetAttribute("DepartmentId");
			if (!string.IsNullOrEmpty(attribute4))
			{
				site.DepartmentId = attribute4;
			}
			else
			{
				site.DepartmentId = string.Empty;
			}
			string attribute5 = xmlReader.GetAttribute("GeoLocation");
			if (!string.IsNullOrEmpty(attribute5))
			{
				site.GeoLocation = attribute5;
			}
			else
			{
				site.GeoLocation = string.Empty;
			}
			site.ShareByEmailEnabled = 2;
			if (site.ContentDatabaseId == null)
			{
				site.ContentDatabaseId = SiteToDatabaseMapper.GetContentDatabase(site.ID, this, strSiteUrl);
			}
			site.WebApplicationId = xmlReader.GetAttribute("WebApplicationId");
			if (site.WebApplicationId == null)
			{
				site.WebApplicationId = string.Empty;
			}
			Guid result2 = Guid.Empty;
			string attribute6 = xmlReader.GetAttribute("SiteSubscriptionId");
			Guid.TryParse(attribute6, out result2);
			if (result2 == Guid.Empty || m_IgnoreTenantization)
			{
				result2 = SPServiceApplicationUtilities.DefaultPartitionId;
			}
			site.PartitionId = result2.ToString();
			site.SiteTemplate = xmlReader.GetAttribute("SiteTemplate");
			if (int.TryParse(xmlReader.GetAttribute("SiteTemplateId"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3))
			{
				site.SiteTemplateId = result3;
			}
			else
			{
				site.SiteTemplateId = -1;
			}
			site.GroupId = xmlReader.GetAttribute("GroupId");
		}
		catch (Exception ex)
		{
			uint result4 = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072404u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetSite fail. error {0}, strSiteUrl {1}", result4.ToString(), strSiteUrl);
			return result4;
		}
		BihConsumerInterop.BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("WssV3PH_GetSite");
		if (behaviorPointData != null && behaviorPointData.IntData.HasValue)
		{
			return (uint)behaviorPointData.IntData.Value;
		}
		return 0u;
	}

	public uint GetGroupCollectionFromSite(string strSiteUrl, out sSecurityGroup[] vGroups, out bool fIsAllUsersNT)
	{
		m_ProtocolHelper.ResetLastError();
		vGroups = null;
		fIsAllUsersNT = true;
		try
		{
			InitSite(strSiteUrl);
			vGroups = m_Site.m_liGroups.ToArray();
			fIsAllUsersNT = m_Site.IsAllUsersNT;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetUserCollectionFromGroup(string strSiteUrl, string strGroup, out sSecurityUser[] vUsers)
	{
		m_ProtocolHelper.ResetLastError();
		vUsers = null;
		try
		{
			vUsers = m_Site.m_htUserInGroups[strGroup];
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	private void InitWeb(string strWebUrl, bool fEnumerate)
	{
		if (!(strWebUrl != m_Web.m_strUrl) && (!fEnumerate || m_Web.m_fEnumerate))
		{
			return;
		}
		m_Web.Reset();
		string text = null;
		if (fEnumerate)
		{
			text = null;
		}
		if (text == null)
		{
			ULS.SendTraceTag(4072405u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "InitWeb is about to call WS for site, strWebUrl {0}", strWebUrl);
			string lastItemIdOnPage = null;
			text = SiteData.GetWSSContent(strWebUrl, ObjectType.Site, null, null, null, fEnumerate, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072406u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "InitWeb received WS response {0}", text);
		}
		XmlReader xmlReader = GetXmlReader(text);
		bool flag = false;
		while (flag || xmlReader.Read())
		{
			flag = false;
			if (XmlNodeType.Element == xmlReader.NodeType)
			{
				if ("Metadata" == xmlReader.Name)
				{
					m_Web.m_strMetadataXml = xmlReader.ReadOuterXml();
					flag = true;
				}
				if ("Users" == xmlReader.Name)
				{
					XmlReader xmlReader2 = xmlReader.ReadSubtree();
					bool fIsAllUsersNT = true;
					GetUsersFromXml(xmlReader2, out m_Web.m_users, out fIsAllUsersNT);
					xmlReader2.Close();
					m_Web.IsAllUsersNT = fIsAllUsersNT;
				}
				if ("ACL" == xmlReader.Name)
				{
					XmlReader xmlReader3 = xmlReader.ReadSubtree();
					GetPermissionsFromXML(xmlReader3, out m_Web.m_Permissions, m_protocolVersion);
					xmlReader3.Close();
				}
				if ("Webs" == xmlReader.Name)
				{
					m_Web.m_strWebsXml = xmlReader.ReadOuterXml();
					flag = true;
				}
				if ("Lists" == xmlReader.Name)
				{
					m_Web.m_strListsXml = xmlReader.ReadOuterXml();
					flag = true;
				}
			}
		}
		m_Web.m_strUrl = strWebUrl;
		m_Web.m_fEnumerate = fEnumerate;
	}

	public uint GetWeb(string strWebUrl, string strServerUrl, bool fEnumerate, out sWeb3 web, out sPropValue[] vIndexablePropValues)
	{
		m_ProtocolHelper.ResetLastError();
		web = default(sWeb3);
		vIndexablePropValues = null;
		List<sPropValue> list = new List<sPropValue>();
		try
		{
			InitWeb(strWebUrl, fEnumerate);
			XmlReader xmlReader = GetXmlReader(m_Web.m_strMetadataXml);
			xmlReader.Read();
			web.LastModified = xmlReader.GetAttribute("LastModified");
			web.ID = xmlReader.GetAttribute("ID");
			web.Title = xmlReader.GetAttribute("Title");
			web.Description = xmlReader.GetAttribute("Description");
			web.Author = xmlReader.GetAttribute("Author");
			web.Language = uint.Parse(xmlReader.GetAttribute("Language"), NumberStyles.Integer, CultureInfo.InvariantCulture);
			web.CRC = uint.Parse(xmlReader.GetAttribute("CRC"), NumberStyles.Integer, CultureInfo.InvariantCulture);
			web.WebVersion = 0u;
			string attribute = xmlReader.GetAttribute("UIVersion");
			if (attribute != null)
			{
				web.WebVersion = uint.Parse(attribute, NumberStyles.Integer, CultureInfo.InvariantCulture);
				if (web.WebVersion == 4)
				{
					web.WebVersion = 14u;
				}
			}
			web.ExternalSecurity = xmlReader.GetAttribute("ExternalSecurity") == "True";
			web.ScopeID = xmlReader.GetAttribute("ScopeID");
			web.InheritedSecurity = xmlReader.GetAttribute("InheritedSecurity") == "True";
			web.AllowAnonymousAccess = xmlReader.GetAttribute("AllowAnonymousAccess") == "True";
			web.AnonymousViewListItems = xmlReader.GetAttribute("AnonymousViewListItems") == "True";
			string attribute2 = xmlReader.GetAttribute("AnonymousPermMask");
			ulong num = 0uL;
			if (attribute2 != null)
			{
				num = ulong.Parse(attribute2, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			web.AnonymousWebLists = num != 0;
			web.AnonymousOpenListItems = (num & 0x20) != 0;
			web.AnonymousViewPages = (num & 0x20000) != 0;
			web.AnonymousViewFormPages = (num & 0x1000) != 0;
			web.NoIndex = xmlReader.GetAttribute("NoIndex") == "True";
			web.DefaultHomePage = xmlReader.GetAttribute("DefaultHomePage");
			string attribute3 = xmlReader.GetAttribute("AnonymousPermMaskRaw");
			ulong num2 = 0uL;
			if (attribute3 != null)
			{
				num2 = ulong.Parse(attribute3, NumberStyles.Integer, CultureInfo.InvariantCulture);
				web.AnonymousWebLists |= (num2 & 0x80000000u) != 0;
			}
			web.Created = xmlReader.GetAttribute("Created");
			web.ListId = xmlReader.GetAttribute("DefaultHomePageListId");
			web.ItemId = xmlReader.GetAttribute("DefaultHomePageItemId");
			web.DefaultHomePageScopeID = xmlReader.GetAttribute("DefaultHomePageScopeId");
			if (web.Created == null)
			{
				web.Created = string.Empty;
			}
			string text = xmlReader.GetAttribute("LogoURL");
			if (!string.IsNullOrEmpty(text) && text[0] == '/')
			{
				text = strServerUrl + text;
			}
			AddPropValue(list, "LogoURL", text, string.Empty);
			string attribute4 = xmlReader.GetAttribute("LogoDescription");
			AddPropValue(list, "LogoDescription", attribute4, string.Empty);
			string attribute5 = xmlReader.GetAttribute("WebTemplate");
			AddPropValue(list, "WebTemplate", attribute5, string.Empty);
			if (XmlNodeType.Element == xmlReader.NodeType && "Metadata" == xmlReader.Name)
			{
				XmlReader xmlReader2 = xmlReader.ReadSubtree();
				ParseIndexedPropertiesCollections(xmlReader2, list);
				xmlReader2.Close();
			}
			vIndexablePropValues = list.ToArray();
			xmlReader.Close();
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072407u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetWeb fail. error {0}, strWebUrl {1}", result.ToString(CultureInfo.InvariantCulture), strWebUrl);
			return result;
		}
		return 0u;
	}

	public uint GetSubWebs(string strWebUrl, out sWeb3Header[] vWebs)
	{
		m_ProtocolHelper.ResetLastError();
		vWebs = null;
		try
		{
			InitWeb(strWebUrl, fEnumerate: true);
			ArrayList arrayList = new ArrayList();
			XmlReader xmlReader = GetXmlReader(m_Web.m_strWebsXml);
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element == xmlReader.NodeType && "Web" == xmlReader.Name)
				{
					arrayList.Add(new sWeb3Header
					{
						Url = xmlReader.GetAttribute("URL"),
						ID = xmlReader.GetAttribute("ID"),
						LastModified = xmlReader.GetAttribute("LastModified")
					});
				}
			}
			vWebs = (sWeb3Header[])arrayList.ToArray(typeof(sWeb3Header));
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetLists(string strWebUrl, out sList3Header[] vLists)
	{
		m_ProtocolHelper.ResetLastError();
		vLists = null;
		try
		{
			InitWeb(strWebUrl, fEnumerate: true);
			ArrayList arrayList = new ArrayList();
			XmlReader xmlReader = GetXmlReader(m_Web.m_strListsXml);
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element == xmlReader.NodeType && "List" == xmlReader.Name)
				{
					sList3Header sList3Header2 = default(sList3Header);
					string attribute = xmlReader.GetAttribute("ID");
					if (attribute == null && xmlReader.Read() && XmlNodeType.Element == xmlReader.NodeType && "Metadata" == xmlReader.Name)
					{
						attribute = xmlReader.GetAttribute("ID");
					}
					sList3Header2.InternalName = attribute;
					sList3Header2.LastModified = xmlReader.GetAttribute("LastModified");
					sList3Header2.DefaultViewUrl = xmlReader.GetAttribute("DefaultViewUrl");
					arrayList.Add(sList3Header2);
				}
			}
			vLists = (sList3Header[])arrayList.ToArray(typeof(sList3Header));
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetUserCollectionFromWeb(string strWebUrl, out sSecurityUser[] vUsers, out bool fIsAllUsersNT)
	{
		m_ProtocolHelper.ResetLastError();
		vUsers = null;
		fIsAllUsersNT = true;
		try
		{
			InitWeb(strWebUrl, fEnumerate: false);
			vUsers = m_Web.m_users;
			fIsAllUsersNT = m_Web.IsAllUsersNT;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetWebPermissions(string strWebUrl, out sPermission3[] vPermissions)
	{
		m_ProtocolHelper.ResetLastError();
		vPermissions = null;
		try
		{
			InitWeb(strWebUrl, fEnumerate: false);
			vPermissions = m_Web.m_Permissions;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetWebDefaultPage(string strWebUrl, out string strDefaultPageUrl)
	{
		m_ProtocolHelper.ResetLastError();
		strDefaultPageUrl = null;
		try
		{
			using (new TimeTracker(SiteData, 3, ObjectType.VirtualServer))
			{
				Uri uri = new Uri(strWebUrl);
				HttpWebRequest httpWebRequest = m_ProtocolHelper.CreateWebRequest(uri);
				httpWebRequest.AllowAutoRedirect = false;
				httpWebRequest.Method = "GET";
				httpWebRequest.Credentials = m_ProtocolHelper.GetCredentials(strWebUrl);
				httpWebRequest.Timeout = m_ProtocolHelper.Timeout;
				if (m_ProtocolHelper.UseCertificate())
				{
					httpWebRequest.ClientCertificates.Clear();
					httpWebRequest.ClientCertificates.Add(m_ProtocolHelper.Certificate);
				}
				using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				m_ProtocolHelper.CorrelationID = httpWebResponse.Headers["SPRequestGuid"];
				string text = httpWebResponse.Headers["Location"];
				if (string.IsNullOrEmpty(text))
				{
					throw new CrawlException("HTTP response header 'Location' is not present in the Home Page of the web.");
				}
				Uri uri2 = new Uri(text);
				if (!uri2.IsAbsoluteUri)
				{
					Uri baseUri = new Uri(uri.Scheme + Uri.SchemeDelimiter + uri.Authority);
					uri2 = new Uri(baseUri, uri2);
				}
				strDefaultPageUrl = uri2.ToString();
			}
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072408u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetWebDefaultPage fail. error {0}, strWebUrl {1}", result.ToString(), strWebUrl);
			return result;
		}
		return 0u;
	}

	private void InitList(string strWebUrl, string strListName)
	{
		if (!(strListName != m_List.m_strName))
		{
			return;
		}
		m_List.Reset();
		string text = null;
		if (text == null)
		{
			ULS.SendTraceTag(4072409u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "InitList is about to call WS for list, strWebUrl {0}, strListName {1}", strWebUrl, strListName);
			string lastItemIdOnPage = null;
			text = SiteData.GetWSSContent(strWebUrl, ObjectType.List, strListName, null, null, retrieveChildItems: false, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072410u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "InitList received WS response {0}", text);
		}
		XmlReader xmlReader = GetXmlReader(text);
		bool flag = false;
		while (flag || xmlReader.Read())
		{
			flag = false;
			if (XmlNodeType.Element == xmlReader.NodeType)
			{
				if ("Metadata" == xmlReader.Name)
				{
					m_List.m_strMetadataXml = xmlReader.ReadOuterXml();
					flag = true;
				}
				if ("ACL" == xmlReader.Name)
				{
					XmlReader xmlReader2 = xmlReader.ReadSubtree();
					GetPermissionsFromXML(xmlReader2, out m_List.m_Permissions, m_protocolVersion);
					xmlReader2.Close();
				}
				if ("Schema" == xmlReader.Name)
				{
					m_List.m_strSchemaXml = xmlReader.ReadOuterXml();
					flag = true;
				}
				if ("Views" == xmlReader.Name)
				{
					m_List.m_strViewsXml = xmlReader.ReadOuterXml();
					flag = true;
				}
			}
		}
		m_List.m_strName = strListName;
	}

	public uint GetList(string strWebUrl, string strListName, out sList3 list, out sProperty[] vProperties, out string strTaxProperties, out sView[] vViews, out sPropValue[] vIndexablePropValues)
	{
		Guid guid = new Guid("64619498-aee4-4d90-abce-cb2d3190453a");
		m_ProtocolHelper.ResetLastError();
		list = default(sList3);
		vProperties = null;
		vViews = null;
		vIndexablePropValues = null;
		strTaxProperties = "";
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		List<sPropValue> list2 = new List<sPropValue>();
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			InitList(strWebUrl, strListName);
			XmlReader xmlReader = GetXmlReader(m_List.m_strMetadataXml);
			xmlReader.Read();
			string attribute = xmlReader.GetAttribute("ID");
			list.LastModified = xmlReader.GetAttribute("LastModified");
			list.Title = xmlReader.GetAttribute("Title");
			list.Description = xmlReader.GetAttribute("Description");
			list.BaseType = xmlReader.GetAttribute("BaseType");
			list.BaseTemplate = xmlReader.GetAttribute("BaseTemplate");
			list.DefaultViewUrl = xmlReader.GetAttribute("DefaultViewUrl");
			list.DefaultViewItemUrl = xmlReader.GetAttribute("DefaultViewItemUrl");
			list.Author = xmlReader.GetAttribute("Author");
			list.RootFolder = xmlReader.GetAttribute("RootFolder");
			list.CRC = Convert.ToUInt32(xmlReader.GetAttribute("CRC"), CultureInfo.InvariantCulture);
			string attribute2 = xmlReader.GetAttribute("ItemCount");
			try
			{
				list.ItemCount = Convert.ToUInt32(attribute2, CultureInfo.InvariantCulture);
			}
			catch (OverflowException ex)
			{
				ULS.SendTraceTag(4072411u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Value \"{0}\" for \"{1}\" attribute is either too large or too small for a UInt32.  Assuming value is 0 instead.  Exception details: {2}", attribute2, "ItemCount", ex);
				list.ItemCount = 0u;
			}
			list.ScopeID = xmlReader.GetAttribute("ScopeID");
			list.InheritedSecurity = xmlReader.GetAttribute("InheritedSecurity") == "True";
			list.AllowAnonymousAccess = xmlReader.GetAttribute("AllowAnonymousAccess") == "True";
			list.AnonymousViewListItems = xmlReader.GetAttribute("AnonymousViewListItems") == "True";
			string attribute3 = xmlReader.GetAttribute("AnonymousPermMask");
			ulong num = 0uL;
			if (attribute3 != null)
			{
				num = ulong.Parse(attribute3, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			list.AnonymousOpenListItems = (num & 0x20) != 0;
			list.AnonymousViewPages = (num & 0x20000) != 0;
			list.AnonymousViewFormPages = (num & 0x1000) != 0;
			list.NoIndex = xmlReader.GetAttribute("NoIndex") == "True";
			string attribute4 = xmlReader.GetAttribute("CrawlNonDefaultViews");
			list.CrawlNonDefaultViews = string.IsNullOrEmpty(attribute4) || attribute4 == "True";
			list.ReadSecurity = Convert.ToInt32(xmlReader.GetAttribute("ReadSecurity"), CultureInfo.InvariantCulture);
			string attribute5 = xmlReader.GetAttribute("AnonymousPermMaskRaw");
			ulong num2 = 0uL;
			if (attribute5 != null)
			{
				num2 = ulong.Parse(attribute5, NumberStyles.Integer, CultureInfo.InvariantCulture);
			}
			if ((num2 & 0x2000) != 0)
			{
				list.AllowAnonymousAccess = true;
				list.AnonymousViewListItems = true;
				list.ReadSecurity = 0;
				list.AnonymousOpenListItems = true;
				list.AnonymousViewPages = false;
				list.AnonymousViewFormPages = true;
			}
			list.DefaultTitle = xmlReader.GetAttribute("DefaultTitle") == "True";
			list.HasAppendOnlyField = false;
			list.IsIRMProtected = xmlReader.GetAttribute("IsIRMProtected") == "True";
			if (list.IsIRMProtected)
			{
				list.IRMPolicyTitle = xmlReader.GetAttribute("IRMPolicyTitle");
			}
			if (XmlNodeType.Element == xmlReader.NodeType && "Metadata" == xmlReader.Name)
			{
				XmlReader xmlReader2 = xmlReader.ReadSubtree();
				ParseIndexedPropertiesCollections(xmlReader2, list2);
				xmlReader2.Close();
				foreach (sPropValue item in list2)
				{
					if (item.strPropertyName == "IsPublishingCatalog" && item.strValue == "True")
					{
						flag2 = true;
						ULS.SendTraceTag(4585440u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Found list to be a publishing catalog");
						break;
					}
				}
			}
			string name = "ListUrl";
			string type = "Text";
			string value = strWebUrl + "/" + list.RootFolder;
			AddPropValue(list2, name, value, type);
			xmlReader.Close();
			bool flag4 = false;
			xmlReader = GetXmlReader(m_List.m_strSchemaXml);
			ArrayList arrayList = new ArrayList();
			string text3 = default(string);
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element != xmlReader.NodeType || !("Field" == xmlReader.Name))
				{
					continue;
				}
				string attribute6 = xmlReader.GetAttribute("Name");
				attribute6 = AutoCreatedPropertyUtils.HexToUnicodeString(attribute6);
				string attribute7 = xmlReader.GetAttribute("Title");
				string attribute8 = xmlReader.GetAttribute("Type");
				string text = xmlReader.GetAttribute("ID");
				string text2 = xmlReader.GetAttribute("TypeAsString");
				if (text == "d6f4979ac7344045a64c9918d025e40e")
				{
					flag4 = true;
				}
				string attribute9 = xmlReader.GetAttribute("SourceId");
				string attribute10 = xmlReader.GetAttribute("Indexed");
				string attribute11 = xmlReader.GetAttribute("IsRichText");
				string attribute12 = xmlReader.GetAttribute("IsMultiValued");
				MultiValueState multiValueState = MultiValueState.Unknown;
				if (!string.IsNullOrEmpty(attribute12))
				{
					multiValueState = ((attribute12 == "True") ? MultiValueState.MultiValued : MultiValueState.SingleValued);
				}
				if (m_protocolVersion >= WssVersions.STS_VERSION_V5 && !string.IsNullOrEmpty(attribute8) && attribute8.StartsWith("User") && !flag3)
				{
					flag3 = true;
					arrayList.Add(new sProperty
					{
						strName = "People",
						strTitle = "People",
						strType = "MultiChoice"
					});
				}
				if (!string.IsNullOrEmpty(text2) && text2.StartsWith("TaxonomyFieldType", StringComparison.Ordinal))
				{
					ULS.SendTraceTag(4072412u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Found taxonomy field with name {0} and title {1}.", attribute6, attribute7);
					stringBuilder.Append("ows_");
					stringBuilder.Append(attribute6);
					stringBuilder.Append('|');
					stringBuilder.Append(attribute7);
					if (!string.IsNullOrEmpty(text))
					{
						if (text[0] >= '0' && text[0] <= '9')
						{
							Regex regex = new Regex(text[0].ToString());
							text = regex.Replace(text, ((char)(text[0] + 55)).ToString(), 1);
						}
						stringBuilder.Append('|');
						stringBuilder.Append("ows_");
						stringBuilder.Append(text);
					}
					stringBuilder.Append("#cr4wldel#");
					arrayList.Add(new sProperty
					{
						strName = "taxId_" + attribute6,
						strTitle = attribute7,
						strType = "MultiChoice"
					});
					if (!flag)
					{
						flag = true;
						arrayList.Add(new sProperty
						{
							strName = "MetadataFacetInfo",
							strTitle = "MetadataFacetInfo",
							strType = "Text"
						});
						arrayList.Add(new sProperty
						{
							strName = "taxId_MetadataAllTagsInfo",
							strTitle = "taxId_MetadataAllTagsInfo",
							strType = "MultiChoice"
						});
					}
				}
				else if ((!string.IsNullOrEmpty(attribute10) && bool.Parse(attribute10)) || (!string.IsNullOrEmpty(attribute9) && !attribute9.Equals(attribute, StringComparison.OrdinalIgnoreCase)) || (!SPKillSwitch.IsActivated(guid, "5/31/2017", "Search_SharedWithMeKillSwitch") && text.Equals("ef991a83108d44078ee5ccc0c3d836b9", StringComparison.OrdinalIgnoreCase)))
				{
					if (m_protocolVersion >= WssVersions.STS_VERSION_V5)
					{
						if (string.IsNullOrEmpty(text2))
						{
							text2 = attribute8;
						}
						bool flag5 = false;
						if (AutoCreatedPropertyUtils.IsAutoDiscoveredField(attribute6, attribute8, text2, ref text3, ref flag5))
						{
							arrayList.Add(new sProperty
							{
								strName = AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName(text3),
								strTitle = attribute7,
								strType = ((multiValueState == MultiValueState.MultiValued) ? "MultiChoice" : "_PHInternal"),
								dwMultiValueState = (uint)multiValueState
							});
							stringBuilder.Append(text3);
							stringBuilder.Append("#cr4wldel#");
						}
					}
				}
				else if (!string.IsNullOrEmpty(attribute8) && attribute8.Equals("User") && m_protocolVersion >= WssVersions.STS_VERSION_V5)
				{
					stringBuilder.Append("user_");
					stringBuilder.Append(attribute6);
					stringBuilder.Append("#cr4wldel#");
				}
				if (m_protocolVersion >= WssVersions.STS_VERSION_V5 && !string.IsNullOrEmpty(attribute11))
				{
					stringBuilder.Append("richtext_");
					stringBuilder.Append(attribute6);
					stringBuilder.Append("#cr4wldel#");
				}
				sProperty sProperty2 = new sProperty
				{
					strName = attribute6,
					strTitle = attribute7,
					strType = attribute8,
					dwMultiValueState = (uint)multiValueState
				};
				arrayList.Add(sProperty2);
				string attribute13 = xmlReader.GetAttribute("IsSurveyQuestion");
				if (string.Compare(attribute13, "True", StringComparison.OrdinalIgnoreCase) == 0)
				{
					AddPropValue(list2, sProperty2.strName, sProperty2.strTitle, string.Empty);
				}
				if (!list.HasAppendOnlyField)
				{
					string attribute14 = xmlReader.GetAttribute("IsAppendOnlyField");
					if (string.Compare(attribute14, "True", StringComparison.OrdinalIgnoreCase) == 0)
					{
						list.HasAppendOnlyField = true;
					}
				}
			}
			arrayList.Add(new sProperty
			{
				strName = "taxId_SPLocationSite",
				strTitle = "SPLocationSite",
				strType = "_PHInternal"
			});
			arrayList.Add(new sProperty
			{
				strName = "taxId_SPLocationList",
				strTitle = "SPLocationList",
				strType = "_PHInternal"
			});
			arrayList.Add(new sProperty
			{
				strName = "taxId_SPLocationInfo",
				strTitle = "SPLocationInfo",
				strType = "_PHInternal"
			});
			if (flag2)
			{
				arrayList.Add(new sProperty
				{
					strName = "IsPublishingCatalogItem",
					strTitle = "IsPublishingCatalogItem",
					strType = "Text"
				});
				stringBuilder.Append("IsPublishingCatalogItem");
				stringBuilder.Append("#cr4wldel#");
				ULS.SendTraceTag(4585441u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Added {0} property for list", "IsPublishingCatalogItem");
			}
			if (flag4)
			{
				Uri uri = new Uri(strWebUrl);
				list.DefaultViewItemUrl = SPUrlUtility.CombineUrl(uri.AbsolutePath, SPUtility.RELATIVE_LAYOUTS_LATESTVERSION + "PointPublishing.aspx");
			}
			strTaxProperties = stringBuilder.ToString();
			ULS.SendTraceTag(4072413u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Taxonomy field properties are {0}.", strTaxProperties);
			vProperties = (sProperty[])arrayList.ToArray(typeof(sProperty));
			xmlReader.Close();
			xmlReader = GetXmlReader(m_List.m_strViewsXml);
			ArrayList arrayList2 = new ArrayList();
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element == xmlReader.NodeType && "View" == xmlReader.Name)
				{
					sView sView2 = new sView
					{
						strId = xmlReader.GetAttribute("ID"),
						strUrl = xmlReader.GetAttribute("URL"),
						strTitle = xmlReader.GetAttribute("Title"),
						NoIndex = false
					};
					string attribute15 = xmlReader.GetAttribute("AllowedInRoot");
					if (string.Compare(attribute15, "False", StringComparison.OrdinalIgnoreCase) == 0)
					{
						sView2.NoIndex = true;
					}
					arrayList2.Add(sView2);
				}
			}
			vIndexablePropValues = list2.ToArray();
			vViews = (sView[])arrayList2.ToArray(typeof(sView));
			xmlReader.Close();
		}
		catch (Exception ex2)
		{
			uint result = m_ProtocolHelper.HandleException(ex2, 2147755542u);
			ULS.SendTraceTag(4072414u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetList fail. error {0}, strWebUrl {1}, strListName {2}", result.ToString(CultureInfo.InvariantCulture), strWebUrl, strListName);
			return result;
		}
		return 0u;
	}

	public uint GetListPermissions(string strWebUrl, string strListName, out sPermission3[] vPermissions)
	{
		m_ProtocolHelper.ResetLastError();
		vPermissions = null;
		try
		{
			InitList(strWebUrl, strListName);
			vPermissions = m_List.m_Permissions;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint EnumerateListFolder(string strWebUrl, string strListName, string strFolder, bool fFetchSecurity, string strToken, bool fSecurityOnly, uint iRequestLoad, out uint iListItemCount, out sListItemWithBlob[] vListItemsWithBlob, out string strNewToken)
	{
		m_ProtocolHelper.ResetLastError();
		iListItemCount = 0u;
		vListItemsWithBlob = null;
		strNewToken = strToken;
		try
		{
			ULS.SendTraceTag(4072415u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "STS3: EnumerateListFolder: Calling SiteData with WebURL {0}, ListName {1}, Folder {2}, RequestLoad {3}", strWebUrl, strListName, strFolder, iRequestLoad);
			string wSSContent = SiteData.GetWSSContent(strWebUrl, ObjectType.Folder, strListName, strFolder, null, retrieveChildItems: true, fSecurityOnly, ref strNewToken, iRequestLoad);
			if ((long)wSSContent.Length > 104857600L)
			{
				ULS.SendTraceTag(4072416u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "STS3: EnumerateListFolder: GetContent XML call is too large to handle. Length: {0}MB RequestLoad: {1}", ((long)wSSContent.Length / 1048576L).ToString(), iRequestLoad);
				wSSContent = null;
				GC.Collect();
				return 2147749316u;
			}
			ULS.SendTraceTag(4072417u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "EnumerateListFolder received WS response {0}", wSSContent);
			XmlReader xmlReader = GetXmlReader(wSSContent);
			int num = 0;
			Hashtable hashtable = new Hashtable();
			string text = string.Empty;
			bool flag = false;
			while (flag || xmlReader.Read())
			{
				flag = false;
				if (XmlNodeType.Element != xmlReader.NodeType)
				{
					continue;
				}
				if ("rs:data" == xmlReader.Name)
				{
					string attribute = xmlReader.GetAttribute("ItemCount");
					try
					{
						iListItemCount = Convert.ToUInt32(attribute, CultureInfo.InvariantCulture);
					}
					catch (OverflowException ex)
					{
						ULS.SendTraceTag(4072418u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Value \"{0}\" for \"{1}\" attribute is either too large or too small for a UInt32.  Assuming value is 0 instead.  Exception details: {2}", attribute, "ItemCount", ex);
						iListItemCount = 0u;
					}
					if (iListItemCount != 0)
					{
						vListItemsWithBlob = new sListItemWithBlob[iListItemCount];
					}
				}
				if ("Metadata" == xmlReader.Name)
				{
					string text2 = xmlReader.ReadInnerXml();
					flag = true;
					XmlReader xmlReader2 = GetXmlReader(text2);
					xmlReader2.Read();
					text = xmlReader2.GetAttribute("id").ToUpper(CultureInfo.InvariantCulture);
					hashtable.Add(text, text2);
				}
				if ("scope" == xmlReader.Name)
				{
					string text3 = xmlReader.ReadOuterXml();
					flag = true;
					XmlReader xmlReader3 = GetXmlReader(text3);
					xmlReader3.Read();
					string text4 = xmlReader3.GetAttribute("id").ToUpper(CultureInfo.InvariantCulture);
					if (string.Compare(text4, text, StringComparison.OrdinalIgnoreCase) != 0)
					{
						hashtable.Add(text4, text3);
					}
				}
				if ("z:row" == xmlReader.Name)
				{
					XmlReader xmlReader4 = xmlReader.ReadSubtree();
					xmlReader4.Read();
					string attribute2 = xmlReader4.GetAttribute("ows_ID");
					string attribute3 = xmlReader4.GetAttribute("ows_Modified");
					string propertyValue = GetPropertyValue(xmlReader4, "ows_FileRef");
					string propertyValue2 = GetPropertyValue(xmlReader4, "ows_UniqueId");
					string propertyValue3 = GetPropertyValue(xmlReader4, "ows_FSObjType");
					string text5 = GetPropertyValue(xmlReader4, "ows_ScopeId");
					string folderURL = null;
					if (string.IsNullOrEmpty(text5))
					{
						text5 = text;
					}
					CListItem cListItem = new CListItem();
					if (!string.IsNullOrEmpty(propertyValue3) && propertyValue3 == "1")
					{
						folderURL = GetPropertyValue(xmlReader4, "ows_FileRef");
					}
					cListItem.m_fRequiresOpenItemPermission = RequiresOpenItemPermission(xmlReader4);
					string strXml = ReadOuterXml(xmlReader4);
					xmlReader4.Close();
					xmlReader4 = null;
					cListItem.m_strScopeId = text5;
					cListItem.m_fSecurityOnly = fSecurityOnly;
					cListItem.m_strXml = strXml;
					if (fFetchSecurity)
					{
						string strAclXml = (string)hashtable[cListItem.m_strScopeId];
						cListItem.m_strAclXml = strAclXml;
					}
					vListItemsWithBlob[num].Init(attribute2, propertyValue2, attribute3, folderURL, propertyValue, cListItem);
					num++;
				}
				if ("LastItemIdOnPage" == xmlReader.Name)
				{
					strNewToken = xmlReader.ReadString();
				}
			}
		}
		catch (Exception ex2)
		{
			uint result = m_ProtocolHelper.HandleException(ex2, 2147755542u);
			ULS.SendTraceTag(4072419u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "EnumerateListFolder fail. error {0}, strWebUrl {1}, strListName {2}, strFolder {3}, RequestLoad {4}", result.ToString(CultureInfo.InvariantCulture), strWebUrl, strListName, strFolder, iRequestLoad);
			return result;
		}
		return 0u;
	}

	public uint EnumerateSecurityForListFolder(string strWeb, string strListName, string strFolder, out byte[] securityBlob)
	{
		m_ProtocolHelper.ResetLastError();
		securityBlob = null;
		string lastItemIdOnPage = "";
		if (m_protocolVersion == WssVersions.STS_VERSION_V3)
		{
			lastItemIdOnPage = "0";
		}
		bool flag = true;
		int timeout = m_ProtocolHelper.Timeout;
		List<ListItemSecurity> list = new List<ListItemSecurity>();
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Guid folderScopeId = Guid.Empty;
		try
		{
			while ((flag || !string.IsNullOrEmpty(lastItemIdOnPage)) && stopwatch.ElapsedMilliseconds < timeout && list.Count < 1500)
			{
				flag = false;
				string text = lastItemIdOnPage;
				string wSSContent = SiteData.GetWSSContent(strWeb, ObjectType.Folder, strListName, strFolder, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage);
				if (!string.IsNullOrEmpty(lastItemIdOnPage) && text == lastItemIdOnPage)
				{
					break;
				}
				XmlReader xmlReader = GetXmlReader(wSSContent);
				while (xmlReader.Read() && list.Count < 1500)
				{
					if (XmlNodeType.Element != xmlReader.NodeType)
					{
						continue;
					}
					if ("scope" == xmlReader.Name)
					{
						XmlReader xmlReader2 = xmlReader.ReadSubtree();
						string attribute = xmlReader.GetAttribute("id");
						xmlReader2.Close();
						if (string.IsNullOrEmpty(attribute))
						{
							continue;
						}
						folderScopeId = new Guid(attribute);
					}
					if ("z:row" == xmlReader.Name)
					{
						XmlReader xmlReader3 = xmlReader.ReadSubtree();
						xmlReader3.Read();
						string attribute2 = xmlReader3.GetAttribute("ows_ID");
						string propertyValue = GetPropertyValue(xmlReader3, "ows_ScopeId");
						string propertyValue2 = GetPropertyValue(xmlReader3, "ows_ServerRedirected");
						xmlReader3.Close();
						if (string.IsNullOrEmpty(propertyValue))
						{
							continue;
						}
						int id = Convert.ToInt32(attribute2, CultureInfo.InvariantCulture);
						Guid scopeId = new Guid(propertyValue);
						bool isRedirectedUrl = propertyValue2 == "1";
						ListItemSecurity item = new ListItemSecurity(id, scopeId, isRedirectedUrl);
						list.Add(item);
					}
					if ("LastItemIdOnPage" == xmlReader.Name)
					{
						lastItemIdOnPage = xmlReader.ReadString();
					}
				}
			}
			securityBlob = WriteSecurityBlob(list, folderScopeId);
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072448u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "EnumerateSecurityForListFolder fail. error {0}, strWebUrl {1}, strListName {2}, strFolder {3}", result.ToString(CultureInfo.InvariantCulture), strWeb, strListName, strFolder);
			return result;
		}
		return 0u;
	}

	private static byte[] WriteSecurityBlob(List<ListItemSecurity> listItemSecurities, Guid folderScopeId)
	{
		if (listItemSecurities.Count == 0)
		{
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(267505153);
		binaryWriter.Write(folderScopeId.ToByteArray());
		foreach (ListItemSecurity listItemSecurity in listItemSecurities)
		{
			if (memoryStream.Length <= 7950)
			{
				byte b = (byte)((folderScopeId == listItemSecurity.scopeId) ? 1u : 0u);
				byte b2 = (byte)(listItemSecurity.isRedirectedUrl ? 1u : 0u);
				byte value = (byte)(b | (b2 << 1));
				binaryWriter.Write(listItemSecurity.id);
				binaryWriter.Write(value);
				if (b == 0)
				{
					Guid scopeId = listItemSecurity.scopeId;
					binaryWriter.Write(scopeId.ToByteArray());
				}
				continue;
			}
			break;
		}
		return memoryStream.ToArray();
	}

	public uint GetListItemScopeId(byte[] securityBlob, uint length, string strItemId, out string strScopeId, out uint ulPHFlags)
	{
		m_ProtocolHelper.ResetLastError();
		strScopeId = null;
		ulPHFlags = 0u;
		if (securityBlob == null || securityBlob.Length <= 20)
		{
			return 0u;
		}
		try
		{
			int num = Convert.ToInt32(strItemId, CultureInfo.InvariantCulture);
			using MemoryStream memoryStream = new MemoryStream(securityBlob);
			using BinaryReader binaryReader = new BinaryReader(memoryStream);
			int num2 = 0;
			num2 = binaryReader.ReadInt32();
			if (num2 != 267505153)
			{
				return 0u;
			}
			byte[] b = binaryReader.ReadBytes(16);
			Guid guid = new Guid(b);
			while (memoryStream.Position < securityBlob.Length)
			{
				Guid guid2 = guid;
				int num3 = binaryReader.ReadInt32();
				byte b2 = binaryReader.ReadByte();
				byte b3 = (byte)(b2 & 1);
				byte b4 = (byte)((b2 & 2) >> 1);
				if (b3 == 0)
				{
					b = binaryReader.ReadBytes(16);
					guid2 = new Guid(b);
				}
				if (num3 == num)
				{
					strScopeId = guid2.ToString("B");
					ulPHFlags = b4;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072449u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetListItemScopeId fail. error {0}", result.ToString(CultureInfo.InvariantCulture));
			return result;
		}
		return 0u;
	}

	private void InitListItem(string strWebUrl, string strListName, string strFolder, string strItemId, bool fFetchSecurity, bool fSecurityOnly, CListItem listItem)
	{
		int num = strItemId.IndexOf("/onenotepageid=");
		if (num > 0)
		{
			strItemId = strItemId.Substring(0, num);
		}
		if (m_ListItem != null)
		{
			return;
		}
		m_ListItem = listItem;
		if (m_ListItem != null && m_ListItem.m_fSecurityOnly && !fSecurityOnly)
		{
			m_ListItem = null;
		}
		if (m_ListItem != null)
		{
			return;
		}
		m_ListItem = new CListItem();
		m_ListItem.m_fSecurityOnly = false;
		ULS.SendTraceTag(4072450u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "InitListItem is about to call WS for list item, strWebUrl {0}, strListName {1}, strFolder {2}, strItemId {3}", strWebUrl, strListName, strFolder, strItemId);
		string lastItemIdOnPage = null;
		string text = SiteData.GetWSSContent(strWebUrl, ObjectType.ListItem, strListName, strFolder, strItemId, retrieveChildItems: false, securityOnly: false, ref lastItemIdOnPage);
		ULS.SendTraceTag(4072451u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "InitListItem received WS response {0}", text);
		Hashtable hashtable = new Hashtable();
		string text2 = null;
		string text3 = null;
		bool flag = false;
		string text4 = null;
		XmlReader xmlReader = GetXmlReader(text);
		bool flag2 = false;
		while (flag2 || xmlReader.Read())
		{
			flag2 = false;
			if (XmlNodeType.Element != xmlReader.NodeType)
			{
				continue;
			}
			if ("Metadata" == xmlReader.Name)
			{
				text2 = xmlReader.ReadInnerXml();
				flag2 = true;
				if (!string.IsNullOrEmpty(text2))
				{
					XmlReader xmlReader2 = GetXmlReader(text2);
					xmlReader2.Read();
					text4 = xmlReader2.GetAttribute("id").ToUpper(CultureInfo.InvariantCulture);
					hashtable.Add(text4, text2);
				}
			}
			if ("scope" == xmlReader.Name)
			{
				text2 = xmlReader.ReadOuterXml();
				flag2 = true;
				XmlReader xmlReader3 = GetXmlReader(text2);
				xmlReader3.Read();
				text3 = xmlReader3.GetAttribute("id").ToUpper(CultureInfo.InvariantCulture);
				if (string.Compare(text3, text4, StringComparison.OrdinalIgnoreCase) != 0)
				{
					hashtable.Add(text3, text2);
				}
			}
			if ("z:row" == xmlReader.Name)
			{
				flag = true;
				text = ReadOuterXml(xmlReader);
				flag2 = true;
				XmlReader xmlReader4 = GetXmlReader(text);
				xmlReader4.Read();
				text3 = GetPropertyValue(xmlReader4, "ows_ScopeId");
				if (string.IsNullOrEmpty(text3))
				{
					text3 = text4;
				}
				text2 = (string)hashtable[text3];
				m_ListItem.m_fRequiresOpenItemPermission = RequiresOpenItemPermission(xmlReader4);
				xmlReader4.Close();
				break;
			}
		}
		if (!flag)
		{
			throw new CrawlException(2147810574u, string.Empty);
		}
		m_ListItem.m_strScopeId = text3;
		m_ListItem.m_strXml = text;
		if (fFetchSecurity)
		{
			m_ListItem.m_strAclXml = text2;
		}
	}

	internal static string DecompressGuid(string guid)
	{
		return "#" + new Guid(Convert.FromBase64String(guid)).ToString();
	}

	internal static string NormalizeGuid(string guid)
	{
		return "#" + guid.Replace("{", "").Replace("}", "");
	}

	public uint GetListItem(string strWebUrl, string strListName, string strFolder, string strItemId, bool fFetchSecurity, bool fUpdateSecurityOnly, string strTaxProperties, byte[] arrListItemXmlBytes, uint length, out string strScopeId, out uint lPHFlags, out sPropValue[] vPropValues)
	{
		m_ProtocolHelper.ResetLastError();
		bool isPublishingCatalogItem = false;
		vPropValues = null;
		strScopeId = null;
		lPHFlags = 0u;
		try
		{
			int num = strItemId.IndexOf("/onenotepageid=");
			CListItem cListItem = CListItem.DeserializeListItem(arrListItemXmlBytes);
			if (cListItem == null && num > 0)
			{
				ULS.SendTraceTag(8791904u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.High, "GetListItem: Empty List Item XML for OneNote Page. strWebUrl {0}, strListName {1}, strFolder {2}, strItemId {3}", strWebUrl, strListName, strFolder, strItemId);
			}
			InitListItem(strWebUrl, strListName, strFolder, strItemId, fFetchSecurity, fUpdateSecurityOnly, cListItem);
			Dictionary<string, string> dictionary = null;
			Dictionary<string, string> dictionary2 = null;
			Dictionary<string, string> dictionary3 = null;
			HashSet<string> hashSet = new HashSet<string>();
			if (!string.IsNullOrEmpty(strTaxProperties))
			{
				dictionary = new Dictionary<string, string>();
				dictionary2 = new Dictionary<string, string>();
				dictionary3 = new Dictionary<string, string>();
				string[] array = strTaxProperties.Split(new string[1] { "#cr4wldel#" }, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = array;
				foreach (string text in array2)
				{
					string[] array3 = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
					if (array3.Length == 1 && array3[0].Contains("_"))
					{
						int num2 = 2;
						if (array3[0].StartsWith("user_"))
						{
							num2 = 1;
						}
						int num3 = -1;
						for (int j = 0; j < num2; j++)
						{
							num3 = array3[0].IndexOf('_', num3 + 1);
						}
						string key = AutoCreatedPropertyUtils.HexToUnicodeString(array3[0].Substring(num3 + 1, array3[0].Length - num3 - 1));
						if (array3[0].StartsWith("user_", StringComparison.OrdinalIgnoreCase) || array3[0].StartsWith("q_USER", StringComparison.OrdinalIgnoreCase) || array3[0].StartsWith("r_USER", StringComparison.OrdinalIgnoreCase))
						{
							dictionary3[key] = array3[0];
						}
						if (array3[0].StartsWith("q_") || array3[0].StartsWith("r_"))
						{
							dictionary2[key] = array3[0];
						}
						if (array3[0].StartsWith("richtext_"))
						{
							hashSet.Add("ows_" + array3[0].Substring("richtext_".Length));
						}
					}
					else if (array3.Length == 1 && array3[0] == "IsPublishingCatalogItem")
					{
						isPublishingCatalogItem = true;
						ULS.SendTraceTag(4585442u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Found that this list item is for a publishing catalog list");
					}
					else if (array3.Length == 2)
					{
						dictionary[array3[0]] = array3[1];
					}
					else if (array3.Length == 3)
					{
						dictionary[array3[0]] = array3[1];
						Dictionary<string, string> dictionary4;
						string key2;
						(dictionary4 = dictionary)[key2 = array3[0]] = dictionary4[key2] + '|' + array3[2];
					}
					else
					{
						ULS.SendTraceTag(4072452u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Decoding taxonomy fields - bad data (0).", strTaxProperties);
					}
				}
			}
			strScopeId = m_ListItem.m_strScopeId;
			lPHFlags = (m_ListItem.m_fRequiresOpenItemPermission ? 1u : 0u);
			ParseListItem(dictionary2, dictionary, dictionary3, hashSet, strWebUrl, strListName, strItemId, isPublishingCatalogItem, out vPropValues);
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072453u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetListItem fail. error {0}, strWebUrl {1}, strListName {2}, strFolder {3}, strItemId {4}", result.ToString(CultureInfo.InvariantCulture), strWebUrl, strListName, strFolder, strItemId);
			return result;
		}
		BihConsumerInterop.BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("WssV3PH_GetListItem");
		if (behaviorPointData != null && behaviorPointData.IntData.HasValue)
		{
			return (uint)behaviorPointData.IntData.Value;
		}
		return 0u;
	}

	private void ParseListItem(Dictionary<string, string> mapSiteFields, Dictionary<string, string> mapTaxFields, Dictionary<string, string> mapUserFields, HashSet<string> richTextFieldNames, string strWebUrl, string strListName, string strItemId, bool isPublishingCatalogItem, out sPropValue[] vPropValues)
	{
		vPropValues = null;
		Dictionary<string, string> dictionary = null;
		Dictionary<string, string> dictionary2 = null;
		if (mapTaxFields != null)
		{
			dictionary = new Dictionary<string, string>();
			dictionary2 = new Dictionary<string, string>();
		}
		Dictionary<string, string> dictionary3 = null;
		Dictionary<string, string> dictionary4 = null;
		if (mapSiteFields != null)
		{
			dictionary3 = new Dictionary<string, string>();
			dictionary4 = new Dictionary<string, string>();
		}
		sPropValue sPropValue = default(sPropValue);
		sPropValue item = new sPropValue
		{
			strPropertyName = "ows_MetadataFacetInfo"
		};
		List<sPropValue> list = new List<sPropValue>();
		XmlReader xmlReader = GetXmlReader(m_ListItem.m_strXml);
		xmlReader.Read();
		if (!xmlReader.HasAttributes)
		{
			return;
		}
		while (xmlReader.MoveToNextAttribute())
		{
			sPropValue item2 = new sPropValue
			{
				strPropertyName = xmlReader.Name
			};
			string text;
			if (item2.strPropertyName == "ows_BaseName")
			{
				text = HttpUtility.HtmlDecode(xmlReader.Value);
			}
			else
			{
				if (item2.strPropertyName == "ows_ScopeId")
				{
					continue;
				}
				text = xmlReader.Value;
			}
			string text2 = item2.strPropertyName;
			if (mapTaxFields != null || mapUserFields != null || mapSiteFields != null)
			{
				text2 = AutoCreatedPropertyUtils.HexToUnicodeString(text2);
			}
			if (mapTaxFields != null)
			{
				ParseTaxonomyField(mapTaxFields, dictionary, dictionary2, item2.strPropertyName, text2, text);
			}
			string text3 = string.Empty;
			if (IsUserField(mapUserFields, text2))
			{
				text3 = text;
				text = ParseUserField(mapUserFields, text2, text, list);
			}
			else if (mapSiteFields != null)
			{
				ParseSiteOrIndexedField(mapSiteFields, dictionary3, dictionary4, text2, GetPropertyValue(text));
			}
			if (IsUserField(mapUserFields, text2))
			{
				text = NormalizeUserField(text3, GetValueForShowFieldFromExpandedUserField);
			}
			if (item2.strPropertyName == "ows_TaxCatchAll")
			{
				sPropValue.strPropertyName = item2.strPropertyName;
				sPropValue.strValue = text;
			}
			if (m_protocolVersion >= WssVersions.STS_VERSION_V5 && richTextFieldNames.Contains(item2.strPropertyName))
			{
				item2.strValue = GetPropertyValueStripped(text);
			}
			else
			{
				item2.strValue = GetPropertyValue(text);
			}
			item2.strPropertyName = AutoCreatedPropertyUtils.HexToUnicodeString(item2.strPropertyName);
			list.Add(item2);
			for (int i = 0; i < s_PropertiesThatEmitPrefixes.Length; i++)
			{
				if (string.Compare(item2.strPropertyName, s_PropertiesThatEmitPrefixes[i], StringComparison.Ordinal) == 0)
				{
					if (string.Compare(item2.strPropertyName, "ows_SharedWithUsers", StringComparison.Ordinal) != 0)
					{
						AddValuePrefixAsProperty(s_PrefixPropertyNames[i], string.IsNullOrEmpty(text3) ? text : text3, list);
					}
					else
					{
						AddValuePrefixAsPropertyMultiUser(s_PrefixPropertyNames[i], string.IsNullOrEmpty(text3) ? text : text3, list);
					}
				}
			}
		}
		if (dictionary3 != null)
		{
			foreach (string key3 in dictionary3.Keys)
			{
				list.Add(new sPropValue
				{
					strPropertyName = "ows_" + AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName(key3),
					strValue = dictionary3[key3]
				});
			}
		}
		if (dictionary4 != null)
		{
			foreach (string key4 in dictionary4.Keys)
			{
				list.Add(new sPropValue
				{
					strPropertyName = "ows_" + AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName(key4),
					strValue = dictionary4[key4]
				});
			}
		}
		list.Add(new sPropValue
		{
			strPropertyName = "ows_ScopeId",
			strValue = m_ListItem.m_strScopeId
		});
		if (!string.IsNullOrEmpty(sPropValue.strValue) && mapTaxFields != null)
		{
			ULS.SendTraceTag(4072454u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Parsing taxonomy list item data.");
			Dictionary<string, string[]> dictionary5 = new Dictionary<string, string[]>();
			string[] separator = new string[1] { ";#" };
			string[] array = sPropValue.strValue.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			char[] separator2 = new char[1] { '|' };
			char[] separator3 = new char[1] { ';' };
			for (int j = 0; j < array.Length; j += 2)
			{
				string key = array[j];
				string[] value = array[j + 1].Split(separator2);
				dictionary5[key] = value;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key5 in mapTaxFields.Keys)
			{
				string value2 = null;
				string value3 = null;
				if (!dictionary.TryGetValue(key5, out value2) || !dictionary2.TryGetValue(key5, out value3))
				{
					continue;
				}
				string[] array2 = value2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				string[] array3 = value3.Split(separator3, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length != array3.Length * 2)
				{
					ULS.SendTraceTag(4072455u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "Mismatch between lookup and hidden text fields for webUrl={0}, listName={1}, itemId={2}.  Field name {3} lookup {4}, hidden value {5}.", strWebUrl, strListName, strItemId, key5, value2, value3);
					continue;
				}
				for (int k = 0; k < array3.Length; k++)
				{
					string text4 = array2[k * 2 + 1];
					string key2 = array2[k * 2];
					if (!dictionary5.ContainsKey(key2))
					{
						continue;
					}
					string[] array4 = array3[k].Split(separator2);
					if (array4.Length < 2)
					{
						ULS.SendTraceTag(4072456u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Taxonomy Hidden Field Value is corrupt. Skipping this term value for webUrl={0}, listName={1}, itemId={2}.  Field name {3} lookup {4}, skipped value {5}.", strWebUrl, strListName, strItemId, key5, value2, array3[k]);
						continue;
					}
					string text5 = NormalizeGuid(array4[1]);
					string strPropertyName = "ows_taxId_" + key5.Substring(4);
					string[] array5 = dictionary5[key2];
					if (array5 == null || array5.Length < 2)
					{
						continue;
					}
					sPropValue item3 = new sPropValue
					{
						strPropertyName = strPropertyName,
						strValue = "GP0|" + text5
					};
					list.Add(item3);
					ULS.SendTraceTag(4072457u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Added tax column tagging guid value {0} for property {1}.", item3.strValue, item3.strPropertyName);
					sPropValue item4 = new sPropValue
					{
						strPropertyName = strPropertyName
					};
					string text6 = (item4.strValue = "L0|#0" + text5.Substring(1) + '|' + text4);
					list.Add(item4);
					ULS.SendTraceTag(4072458u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Added tax column tagging guid and label value {0} for property {1}.", item4.strValue, item4.strPropertyName);
					for (int l = 1; l < array5.Length; l++)
					{
						sPropValue item5 = new sPropValue
						{
							strPropertyName = strPropertyName
						};
						string text7 = "GPP|";
						string text8 = "parent term";
						if (1 == l)
						{
							text7 = "GTSet|";
							text8 = "term set";
						}
						else if (2 == l)
						{
							continue;
						}
						item5.strValue = text7 + DecompressGuid(array5[l]);
						list.Add(item5);
						ULS.SendTraceTag(4072459u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Adding tax column {0} guid ancestor path value {1} for property {2}.", text8, item5.strValue, item5.strPropertyName);
					}
					string value4 = key5.Substring(4).Replace("_", "");
					string[] array6 = mapTaxFields[key5].Split('|');
					string value5 = array6[0];
					stringBuilder.Append(value4);
					stringBuilder.Append("|");
					stringBuilder.Append(value5);
					stringBuilder.Append("|");
					stringBuilder.Append(array5[0]);
					stringBuilder.Append("|");
					stringBuilder.Append(array5[1]);
					stringBuilder.Append("|");
					stringBuilder.Append(text5);
					stringBuilder.Append("|");
					stringBuilder.Append(text4);
					stringBuilder.Append(";#");
					list.Add(new sPropValue
					{
						strPropertyName = "ows_taxId_MetadataAllTagsInfo",
						strValue = text6
					});
					ULS.SendTraceTag(4072460u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Added tax alltags value {0} for property {1}.", text6, key5);
				}
			}
			item.strValue = stringBuilder.ToString();
			list.Add(item);
			ULS.SendTraceTag(4072461u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Creating path info {0} for property {1}.", item.strValue, item.strPropertyName);
		}
		list.Add(new sPropValue
		{
			strPropertyName = "ows_taxId_SPLocationInfo",
			strValue = strWebUrl + "|" + strListName + "|" + strItemId
		});
		list.Add(new sPropValue
		{
			strPropertyName = "ows_taxId_SPLocationSite",
			strValue = strWebUrl
		});
		list.Add(new sPropValue
		{
			strPropertyName = "ows_taxId_SPLocationList",
			strValue = strListName
		});
		if (isPublishingCatalogItem)
		{
			list.Add(new sPropValue
			{
				strPropertyName = "ows_IsPublishingCatalogItem",
				strValue = "True"
			});
			ULS.SendTraceTag(4585443u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Added IsPublishingCatalogItem=True property");
		}
		vPropValues = list.ToArray();
	}

	private static void SplitUserFieldValueIntoPropertyValues(string siteFieldName, string siteFieldValues, ICollection<sPropValue> arrPropValues)
	{
		if (!string.IsNullOrWhiteSpace(siteFieldValues))
		{
			string strPropertyName = "ows_" + AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName(siteFieldName);
			string[] array = siteFieldValues.Split(new char[1] { ';' }, StringSplitOptions.None);
			foreach (string strValue in array)
			{
				arrPropValues.Add(new sPropValue
				{
					strPropertyName = strPropertyName,
					strValue = strValue
				});
			}
		}
	}

	private static void ParseSiteOrIndexedField(Dictionary<string, string> mapSiteFields, Dictionary<string, string> siteFieldsQueryable, Dictionary<string, string> siteFieldsNonQueryable, string strPropertyName, string strValue)
	{
		if (IsSiteOrIndexedField(mapSiteFields, strPropertyName) && !string.IsNullOrEmpty(strValue))
		{
			string key = strPropertyName.Substring("ows_".Length);
			string text = mapSiteFields[key];
			if (text.StartsWith("q_"))
			{
				siteFieldsQueryable[text] = strValue;
			}
			else
			{
				siteFieldsNonQueryable[text] = strValue;
			}
		}
	}

	private static bool IsSiteOrIndexedField(Dictionary<string, string> mapSiteFields, string strPropertyName)
	{
		if (!string.IsNullOrWhiteSpace(strPropertyName) && strPropertyName.StartsWith("ows_"))
		{
			string key = strPropertyName.Substring("ows_".Length);
			return mapSiteFields.ContainsKey(key);
		}
		return false;
	}

	private string ParseUserField(Dictionary<string, string> mapUserFields, string strPropertyName, string strValue, List<sPropValue> arrPropValues)
	{
		string text = strValue;
		if (IsUserField(mapUserFields, strPropertyName) && !string.IsNullOrEmpty(strValue))
		{
			text = ((m_protocolVersion < WssVersions.STS_VERSION_V5) ? strValue : NormalizeUserField(strValue, GetNormalizedValueForUserField));
			SplitUserFieldValueIntoPropertyValues("People", text, arrPropValues);
			string key = strPropertyName.Substring("ows_".Length);
			SplitUserFieldValueIntoPropertyValues(mapUserFields[key], text, arrPropValues);
		}
		return text;
	}

	private static bool IsUserField(Dictionary<string, string> mapUserFields, string strPropertyName)
	{
		if (mapUserFields != null && !string.IsNullOrWhiteSpace(strPropertyName) && strPropertyName.StartsWith("ows_"))
		{
			string key = strPropertyName.Substring("ows_".Length);
			return mapUserFields.ContainsKey(key);
		}
		return false;
	}

	internal static string NormalizeUserField(string userFieldValue, UserFieldNormalizerDelegate userFieldNormalizerDelegate, bool returnSingleValue = false)
	{
		if (string.IsNullOrEmpty(userFieldValue))
		{
			ULS.SendTraceTag(4072462u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "User field value is null or empty. Cannot normalize it.", userFieldValue);
			return userFieldValue;
		}
		if (userFieldValue.Contains(",,"))
		{
			userFieldValue = userFieldValue.Replace(",,", ",");
		}
		if (userFieldValue.Contains(";;"))
		{
			userFieldValue = userFieldValue.Replace(";;", ";");
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = userFieldValue.Split(new string[1] { ";#" }, StringSplitOptions.None);
		if (array.Length % 2 != 0)
		{
			ULS.SendTraceTag(4072463u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "User field value has malformed value '{0}'.  Cannot normalize it due to unexpected number of {1} separators.", userFieldValue, ";#");
			return userFieldValue;
		}
		bool flag = false;
		for (int i = 1; i <= array.Length; i += 2)
		{
			if (returnSingleValue && flag)
			{
				break;
			}
			string[] userFieldValues = array[i].Split(UserFieldUserValuesDelimiter, StringSplitOptions.None);
			string value = userFieldNormalizerDelegate(userFieldValues);
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.Append(value);
				stringBuilder.Append(';');
				flag = true;
			}
		}
		ULS.SendTraceTag(4072464u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "User field with value '{0}' was normalized into '{1}. Single value requested: {2}.", userFieldValue, stringBuilder, returnSingleValue);
		return stringBuilder.ToString().TrimEnd(';');
	}

	internal static string GetNormalizedValueForUserField(string[] userFieldValues)
	{
		int num = userFieldValues.Length;
		if (num == 1)
		{
			return userFieldValues[0];
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((userFieldValues.Length > 2) ? CleanString(userFieldValues[2], ';') : string.Empty);
		stringBuilder.Append(NormalizedUserFieldValueSeparatorPadded);
		stringBuilder.Append((userFieldValues.Length > 4) ? userFieldValues[4] : string.Empty);
		stringBuilder.Append(NormalizedUserFieldValueSeparatorPadded);
		if (userFieldValues.Length > 1)
		{
			stringBuilder.Append(EncodeString(userFieldValues[1]));
			stringBuilder.Append(" ");
			stringBuilder.Append(userFieldValues[1]);
		}
		return stringBuilder.ToString();
	}

	internal static string CleanString(string stringToClean, char charToRemove)
	{
		if (!string.IsNullOrWhiteSpace(stringToClean))
		{
			return Regex.Replace(stringToClean, "[" + charToRemove + "]", "", RegexOptions.Compiled);
		}
		return stringToClean;
	}

	internal static string EncodeString(string phrase)
	{
		if (string.IsNullOrWhiteSpace(phrase))
		{
			return string.Empty;
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(phrase);
		return BitConverter.ToString(bytes).Replace("-", string.Empty);
	}

	internal static string GetValueForShowFieldFromExpandedUserField(string[] userFieldValues)
	{
		int num = userFieldValues.Length;
		if (num < 1)
		{
			return string.Empty;
		}
		return userFieldValues[0];
	}

	private static void ParseTaxonomyField(Dictionary<string, string> mapTaxFields, Dictionary<string, string> mapTaxonomyPropValues, Dictionary<string, string> mapTaxonomyHTPropValues, string strPropertyName, string decodedName, string strValue)
	{
		if (mapTaxFields.ContainsKey(decodedName))
		{
			mapTaxonomyPropValues[decodedName] = strValue;
			return;
		}
		if (Regex.IsMatch(strPropertyName, "ows_[a-pA-F][0-9a-fA-F]{31}"))
		{
			foreach (string key2 in mapTaxFields.Keys)
			{
				if (mapTaxFields[key2].EndsWith(strPropertyName, StringComparison.OrdinalIgnoreCase))
				{
					mapTaxonomyHTPropValues[key2] = strValue;
				}
			}
			return;
		}
		int num = strPropertyName.LastIndexOf("TaxHTField", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			string text = strPropertyName.Substring(num + "TaxHTField".Length);
			if (string.IsNullOrEmpty(text) || short.TryParse(text, out var _))
			{
				string key = AutoCreatedPropertyUtils.HexToUnicodeString(strPropertyName.Substring(0, num));
				mapTaxonomyHTPropValues[key] = strValue;
			}
		}
		else
		{
			if (strPropertyName.Length < 36)
			{
				return;
			}
			string text2 = AutoCreatedPropertyUtils.HexToUnicodeString(strPropertyName.Substring(0, 36));
			foreach (string key3 in mapTaxFields.Keys)
			{
				if ((!key3.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && !text2.StartsWith(key3, StringComparison.OrdinalIgnoreCase)) || mapTaxonomyHTPropValues.ContainsKey(key3))
				{
					continue;
				}
				string[] array = strValue.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
				try
				{
					if (array.Length > 1)
					{
						new Guid(array[1]);
						mapTaxonomyHTPropValues[key3] = strValue;
						break;
					}
				}
				catch (FormatException)
				{
				}
			}
		}
	}

	public uint GetScopeId(string strWebUrl, string strListName, string strFolder, string strItemId, bool fFetchSecurity, out string strScopeId, out uint lPHFlags)
	{
		m_ProtocolHelper.ResetLastError();
		strScopeId = null;
		lPHFlags = 0u;
		try
		{
			InitListItem(strWebUrl, strListName, strFolder, strItemId, fFetchSecurity, fSecurityOnly: false, null);
			strScopeId = m_ListItem.m_strScopeId;
			lPHFlags = (m_ListItem.m_fRequiresOpenItemPermission ? 1u : 0u);
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072465u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetScopeId fail. error {0}, strWebUrl {1}, strListName {2}, strFolder {3}, strItemId {4}", result.ToString(CultureInfo.InvariantCulture), strWebUrl, strListName, strFolder, strItemId);
			return result;
		}
		return 0u;
	}

	public uint GetItemPermissions(string strWebUrl, string strListName, string strFolder, string strItemId, out sPermission3[] vPermissions)
	{
		m_ProtocolHelper.ResetLastError();
		vPermissions = null;
		try
		{
			if (m_ListItem != null && string.IsNullOrEmpty(m_ListItem.m_strAclXml))
			{
				m_ListItem = null;
			}
			InitListItem(strWebUrl, strListName, strFolder, strItemId, fFetchSecurity: true, fSecurityOnly: true, null);
			GetPermissionsFromXML(m_ListItem.m_strAclXml, out vPermissions, m_protocolVersion);
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetAttachments(string strWebUrl, string strListName, string strFolder, string strItemId, out string[] vAttachments)
	{
		m_ProtocolHelper.ResetLastError();
		vAttachments = null;
		try
		{
			ULS.SendTraceTag(4072466u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetAttachments is about to call WS for attachments, strWebUrl {0}, strListName {1}, strFolder {2}, strItemId {3}", strWebUrl, strListName, strFolder, strItemId);
			string lastItemIdOnPage = null;
			string wSSContent = SiteData.GetWSSContent(strWebUrl, ObjectType.ListItemAttachments, strListName, strFolder, strItemId, retrieveChildItems: false, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072467u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetAttachments received WS response {0}", wSSContent);
			XmlReader xmlReader = GetXmlReader(wSSContent);
			int num = 0;
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element != xmlReader.NodeType)
				{
					continue;
				}
				if ("Item" == xmlReader.Name)
				{
					uint num2 = Convert.ToUInt32(xmlReader.GetAttribute("Count"));
					if (num2 != 0)
					{
						vAttachments = new string[num2];
					}
				}
				if ("Attachment" == xmlReader.Name)
				{
					vAttachments[num++] = xmlReader.GetAttribute("URL");
				}
			}
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint EnumerateFPFolder(string strWebUrl, string strFolderUrl, out sFPUrl3[] vUrls)
	{
		m_ProtocolHelper.ResetLastError();
		vUrls = null;
		try
		{
			ULS.SendTraceTag(4072468u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "EnumerateFPFolder is about to call WS for folder, strWebUrl {0}, strFolderUrl {1}", strWebUrl, strFolderUrl);
			string lastItemIdOnPage = null;
			string wSSContent = SiteData.GetWSSContent(strWebUrl, ObjectType.Folder, null, strFolderUrl, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage);
			ULS.SendTraceTag(4072469u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "EnumerateFPFolder received WS response {0}", wSSContent);
			ArrayList arrayList = new ArrayList();
			XmlReader xmlReader = GetXmlReader(wSSContent);
			xmlReader.Read();
			while (xmlReader.Read())
			{
				if (XmlNodeType.Element == xmlReader.NodeType && ("Folder" == xmlReader.Name || "File" == xmlReader.Name))
				{
					arrayList.Add(new sFPUrl3
					{
						strUrl = xmlReader.GetAttribute("URL"),
						ObjectId = xmlReader.GetAttribute("ID"),
						strLastModified = xmlReader.GetAttribute("LastModified"),
						fIsFolder = ("Folder" == xmlReader.Name)
					});
				}
			}
			vUrls = (sFPUrl3[])arrayList.ToArray(typeof(sFPUrl3));
		}
		catch (Exception ex)
		{
			uint result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072470u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "EnumerateFPFolder fails. error {0}, strWeb {1}, strFolder {2}", result.ToString(), strWebUrl, strFolderUrl);
			return result;
		}
		return 0u;
	}

	public uint GetChanges(string strUrl, string strContentDatabaseId, bool fSiteChanges, uint lAmountOfChanges, uint lMaxItemSizeInKB, string strLastChangeId, string strCurrentChangeId, out string strLastChangeIdOut, out string strCurrentChangeIdOut, out sChange[] vChanges, out bool fMoreChanges)
	{
		m_ProtocolHelper.ResetLastError();
		strLastChangeIdOut = strLastChangeId;
		strCurrentChangeIdOut = strCurrentChangeId;
		vChanges = null;
		fMoreChanges = true;
		string text = null;
		try
		{
			ULS.SendTraceTag(4072471u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetChanges(before ws call) URL {0}, Content Database {1}, AmountOfChanges {2}, LastChange {3}, CurrentChange {4}", strUrl, strContentDatabaseId, lAmountOfChanges, strLastChangeId, strCurrentChangeId);
			try
			{
				text = SiteData.GetWSSChanges(strUrl, (!fSiteChanges) ? ObjectType.ContentDatabase : ObjectType.SiteCollection, strContentDatabaseId, ref strLastChangeIdOut, ref strCurrentChangeIdOut, (int)lAmountOfChanges, out fMoreChanges, (int)lMaxItemSizeInKB);
				ULS.SendTraceTag(4072472u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetChanges received WS response {0}", text);
				BihConsumerInterop.BehaviorPointData behaviorPointData = bihConsumer.BehaveAndGetData("WssV3PH_GetChanges");
				if (behaviorPointData != null && behaviorPointData.IntData.HasValue)
				{
					return (uint)behaviorPointData.IntData.Value;
				}
			}
			catch (Exception ex)
			{
				uint num = m_ProtocolHelper.HandleException(ex, 2147755542u);
				if (fSiteChanges && num == 2164392123u)
				{
					ULS.SendTraceTag(4072473u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetChanges(exception ) ChangeId {0} ErrorCode 0x810200BB Site was deleted and recreated with same URL", strLastChangeIdOut);
					Exception ex2 = new Exception("Site was deleted and created with the same URL. Deleting contents of old site");
					return m_ProtocolHelper.HandleException(ex2, 2147810574u);
				}
				throw;
			}
			ULS.SendTraceTag(4072474u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetChanges(after ws call ) URL {0}, Content Database {1}, AmountOfChanges {2}", strUrl, strContentDatabaseId, lAmountOfChanges);
			ProcessChanges(text, out vChanges, ref strLastChangeIdOut, ref strCurrentChangeIdOut, ref fMoreChanges);
			ULS.SendTraceTag(4072475u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetChanges(success       ) URL {0}, Content Database {1} , LastChange {2}, CurrentChange {3}, more changes {4}", strUrl, strContentDatabaseId, strLastChangeIdOut, strCurrentChangeIdOut, fMoreChanges.ToString());
		}
		catch (XmlException ex3)
		{
			ULS.SendTraceTag(4072476u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "GetChanges(XmlException) URL {0}, Content Database {1}, Exception {2} {3} Xml Content ***{4}***", strUrl, strContentDatabaseId, ex3.Message, ex3.ToString(), text);
			return m_ProtocolHelper.HandleException(ex3, 2147755542u);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(4072477u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetChanges(exception) URL {0}, Content Database {1}, Exception {2} {3}", strUrl, strContentDatabaseId, ex4.Message, ex4.ToString());
			return m_ProtocolHelper.HandleException(ex4, 2147755542u);
		}
		return 0u;
	}

	private void ProcessChanges(string strXml, out sChange[] vChanges, ref string strLastChange, ref string strCurrentChange, ref bool moreChanges)
	{
		List<sChange> list = new List<sChange>();
		List<uint> list2 = new List<uint>();
		bool flag = false;
		XmlReader xmlReader = GetXmlReader(strXml);
		string siteId = string.Empty;
		bool flag2 = true;
		while (!flag2 || xmlReader.Read())
		{
			flag2 = true;
			if (XmlNodeType.EndElement == xmlReader.NodeType && "SPSite" == xmlReader.Name)
			{
				siteId = string.Empty;
			}
			if (XmlNodeType.Element != xmlReader.NodeType)
			{
				continue;
			}
			if ("SPSite" == xmlReader.Name)
			{
				siteId = xmlReader.GetAttribute("Id");
			}
			if ("SPContentDatabase" == xmlReader.Name || "SPSite" == xmlReader.Name || "SPWeb" == xmlReader.Name || "SPList" == xmlReader.Name || "SPListItem" == xmlReader.Name || "SPFolder" == xmlReader.Name || "SPFile" == xmlReader.Name || "SPView" == xmlReader.Name)
			{
				string attribute = xmlReader.GetAttribute("Change");
				if (!(attribute != "Unchanged"))
				{
					continue;
				}
				string name = xmlReader.Name;
				sChange change = new sChange
				{
					Scope = 2u,
					PackedContent = null,
					UseSecurityId = false,
					IgnoreHostHopForRootSite = false
				};
				flag = "SPListItem" == xmlReader.Name;
				switch (attribute)
				{
				case "Add":
					change.Action = 0u;
					break;
				case "Delete":
					change.Action = 1u;
					if ("SPSite" == xmlReader.Name)
					{
						change.IsSiteDeletedForMigration = xmlReader.GetAttribute("IsDeletedForMigration") == "True";
					}
					break;
				case "RenameMove":
					change.Action = 3u;
					break;
				case "UpdateDeep":
					change.Action = 2u;
					break;
				case "UpdateShallow":
					change.Action = 2u;
					change.Scope = 1u;
					break;
				case "UpdateSecurity":
					change.Action = 4u;
					break;
				case "UpdateSecurityScope":
					change.Action = 4u;
					change.UseSecurityId = true;
					break;
				}
				change.ObjectId = xmlReader.GetAttribute("Id");
				change.ParentId = xmlReader.GetAttribute("ParentId");
				change.ChangeTime = xmlReader.GetAttribute("ChangeTime");
				change.SiteId = siteId;
				change.ObjectType = (uint)GetSharePointObjectType(name);
				string text = xmlReader.GetAttribute("InternalUrl");
				if (!string.IsNullOrEmpty(text) && !text.EndsWith("/", StringComparison.OrdinalIgnoreCase) && IsContainerObject(name, text))
				{
					text += "/";
				}
				change.AccessUrl = text;
				string text2 = xmlReader.GetAttribute("DisplayUrl");
				if (!string.IsNullOrEmpty(text2) && text2[0] != '/')
				{
					text2 = "/" + text2;
				}
				change.DisplayUrl = text2;
				change.ServerUrl = xmlReader.GetAttribute("ServerUrl");
				change.CRC = Convert.ToUInt32(xmlReader.GetAttribute("CRC"));
				if (flag && text2.EndsWith(".one", StringComparison.OrdinalIgnoreCase))
				{
					change.Scope = 2u;
				}
				uint num = 3 * Convert.ToUInt32(xmlReader.GetAttribute("SequenceNumber"));
				if ("SPSite" == name && (change.Action == 0 || change.Action == 2 || change.Action == 3) && !string.IsNullOrEmpty(change.ServerUrl))
				{
					Uri uri = new Uri(SiteData.Url);
					Uri uri2 = new Uri(change.ServerUrl);
					if (uri.Host != uri2.Host)
					{
						change.IgnoreHostHopForRootSite = true;
					}
				}
				change.TenantID = xmlReader.GetAttribute("SiteSubscriptionId");
				if (change.TenantID == null)
				{
					change.TenantID = Guid.Empty.ToString();
				}
				list.Add(change);
				list2.Add(num);
				TraceChange(ref change);
				bool flag3 = xmlReader.GetAttribute("UpdateSecurity") == "True";
				bool flag4 = xmlReader.GetAttribute("UpdateSecurityScope") == "True";
				if ((flag4 || flag3) && attribute == "UpdateShallow")
				{
					sChange change2 = change;
					change2.Action = 4u;
					change2.Scope = 2u;
					change2.UseSecurityId = !flag3 && flag4;
					list.Add(change2);
					list2.Add(num + 1);
					TraceChange(ref change2);
				}
			}
			else if ("ListItem" == xmlReader.Name)
			{
				CListItem cListItem = new CListItem();
				cListItem.m_fSecurityOnly = false;
				xmlReader.Read();
				cListItem.m_strXml = ReadOuterXml(xmlReader);
				if (string.IsNullOrEmpty(cListItem.m_strXml))
				{
					flag2 = false;
					continue;
				}
				if (XmlNodeType.Whitespace == xmlReader.NodeType)
				{
					xmlReader.Read();
				}
				if ("permissions" == xmlReader.Name)
				{
					cListItem.m_strAclXml = xmlReader.ReadOuterXml();
				}
				else
				{
					cListItem.m_strAclXml = null;
				}
				flag2 = false;
				XmlReader xmlReader2 = GetXmlReader(cListItem.m_strXml);
				xmlReader2.Read();
				xmlReader2.GetAttribute("ows_ID");
				cListItem.m_strScopeId = GetPropertyValue(xmlReader2, "ows_ScopeId");
				cListItem.m_fRequiresOpenItemPermission = RequiresOpenItemPermission(xmlReader2);
				if (flag && list.Count > 0)
				{
					sChange item = list[list.Count - 1];
					list.RemoveAt(list.Count - 1);
					item.PackedContent = cListItem.SerializeListItem();
					list.Add(item);
				}
			}
			else if ("Messages" == xmlReader.Name)
			{
				if (m_protocolVersion == WssVersions.STS_VERSION_V3)
				{
					string text3 = xmlReader.ReadInnerXml();
					if (!string.IsNullOrEmpty(text3))
					{
						ULS.SendTraceTag(4072478u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "{0}", text3);
					}
				}
				else
				{
					try
					{
						string allMessagesXml = xmlReader.ReadOuterXml();
						DisplayErrorMessages(allMessagesXml);
					}
					catch
					{
					}
				}
				flag2 = false;
			}
			else if ("StartChangeId" == xmlReader.Name)
			{
				strLastChange = xmlReader.ReadString();
				ULS.SendTraceTag(4072479u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, " ProcessChanges strLastChange {0}", strLastChange);
			}
			else if ("EndChangeId" == xmlReader.Name)
			{
				strCurrentChange = xmlReader.ReadString();
				ULS.SendTraceTag(4072480u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "ProcessChanges strCurrentChange {0}", strCurrentChange);
			}
			else if ("MoreChanges" == xmlReader.Name)
			{
				moreChanges = xmlReader.ReadString() == "True";
				ULS.SendTraceTag(4072481u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "ProcessChanges moreChanges {0}", moreChanges);
			}
		}
		vChanges = list.ToArray();
		uint[] keys = list2.ToArray();
		Array.Sort(keys, vChanges);
	}

	public uint GetLastError(out string strLastError)
	{
		string lastError = m_ProtocolHelper.GetLastError();
		if (!string.IsNullOrEmpty(lastError))
		{
			strLastError = "Error from SharePoint site: " + lastError;
		}
		else
		{
			strLastError = "Error from SharePoint site";
		}
		return 0u;
	}

	public uint AddHTTPHeader(string strHeaderName, string strHeaderValue)
	{
		try
		{
			m_ProtocolHelper.AddHTTPHeader(strHeaderName, strHeaderValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072482u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "AddHTTPHeader(exception) HeaderName {0}, HeaderValue {1}, Exception {2} {3}", strHeaderName, strHeaderValue, ex.Message, ex.ToString());
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		return 0u;
	}

	public uint GetPostTimes(out uint lPostTime)
	{
		lPostTime = SiteData.GetPostTime();
		return 0u;
	}

	public uint GetNumPostRequests(out uint lNumPostRequests)
	{
		lNumPostRequests = SiteData.GetNumPostRequests();
		return 0u;
	}

	public uint GetHTTPGetTimes(out uint lHTTPGetTime)
	{
		lHTTPGetTime = SiteData.GetHTTPGetTime();
		return 0u;
	}

	public uint GetNumHTTPGetRequests(out uint lNumHTTPGetRequests)
	{
		lNumHTTPGetRequests = SiteData.GetNumGetRequests();
		return 0u;
	}

	private void SetCertificate()
	{
		if (m_ProtocolHelper.UseCertificate())
		{
			SiteData.ClientCertificates.Clear();
			SiteData.ClientCertificates.Add(m_ProtocolHelper.Certificate);
		}
	}

	private static string GetPropertyValue(XmlReader xmlReader, string strProperty)
	{
		string attribute = xmlReader.GetAttribute(strProperty);
		if (attribute == null)
		{
			return null;
		}
		return GetPropertyValue(attribute);
	}

	private static string GetPropertyValue(string strPropertyValue)
	{
		int separator = GetSeparator(strPropertyValue);
		return strPropertyValue.Substring(separator);
	}

	private static string GetPropertyValueStripped(string strPropertyValue)
	{
		strPropertyValue = HtmlTagRegex.Value.Replace(strPropertyValue, "> $1");
		int separator = GetSeparator(strPropertyValue);
		try
		{
			return SPHttpUtility.ConvertSimpleHtmlToText(strPropertyValue.Substring(separator), -1);
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(4072483u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Caught ArgumentOutOfRangeException in GetPropertyValueStripped.  PropertyValue - {0} i-{1}. ", strPropertyValue, separator);
			return strPropertyValue.Substring(separator);
		}
	}

	private static void AddValuePrefixAsProperty(string strPropertyName, string strValue, List<sPropValue> arrPropValues)
	{
		int separator = GetSeparator(strValue);
		if (separator > 2)
		{
			arrPropValues.Add(new sPropValue
			{
				strPropertyName = strPropertyName,
				strValue = strValue.Substring(0, separator - 2)
			});
		}
	}

	internal static void AddValuePrefixAsPropertyMultiUser(string strPropertyName, string strValue, List<sPropValue> arrPropValues)
	{
		if (string.IsNullOrEmpty(strValue))
		{
			ULS.SendTraceTag(17146197u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "User field value is null or empty. Cannot normalize it.", strValue);
			return;
		}
		if (strValue.Contains(",,"))
		{
			strValue = strValue.Replace(",,", ",");
		}
		if (strValue.Contains(";;"))
		{
			strValue = strValue.Replace(";;", ";");
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = strValue.Split(new string[1] { ";#" }, StringSplitOptions.None);
		if (array.Length % 2 != 0)
		{
			ULS.SendTraceTag(17146198u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "AddValuePrefixAsPropertyMultiUser:User field value has malformed value. Cannot normalize it due to unexpected number of {0} separators.", ";#");
			return;
		}
		for (int i = 0; i < array.Length; i += 2)
		{
			if (!string.IsNullOrWhiteSpace(array[i]))
			{
				stringBuilder.Append(array[i]);
				stringBuilder.Append(",");
			}
		}
		string text = stringBuilder.ToString();
		if (text.Length > 0)
		{
			text = text.TrimEnd(',');
		}
		arrPropValues.Add(new sPropValue
		{
			strPropertyName = strPropertyName,
			strValue = text
		});
	}

	private static int GetSeparator(string strPropertyValue)
	{
		int num = strPropertyValue.IndexOf(";#");
		if (num != -1)
		{
			int i = 0;
			if (strPropertyValue[0] == '-')
			{
				i++;
			}
			for (; i < num && char.IsDigit(strPropertyValue[i]); i++)
			{
			}
			return (i == num) ? (num + ";#".Length) : 0;
		}
		return 0;
	}

	private void GetUsersFromXml(XmlReader userReader, out sSecurityUser[] vUsers, out bool fIsAllUsersNT)
	{
		List<sSecurityUser> list = new List<sSecurityUser>();
		fIsAllUsersNT = true;
		while (userReader.Read())
		{
			if (XmlNodeType.Element == userReader.NodeType && "User" == userReader.Name)
			{
				sSecurityUser item = new sSecurityUser
				{
					strName = userReader.GetAttribute("Name"),
					strId = userReader.GetAttribute("ID"),
					strSID = userReader.GetAttribute("Sid")
				};
				bool flag = string.IsNullOrEmpty(item.strSID);
				item.strLogin = GetUserLogin(userReader, flag, "UserKey");
				if (m_protocolVersion == WssVersions.STS_VERSION_V3 && flag)
				{
					bool isUser = userReader.GetAttribute("IsDomainGroup") == "False";
					item.strLogin = ClaimsFormatter.EncodeClaimFromFormsFullName(item.strLogin, isUser);
				}
				item.fIsSiteAdmin = userReader.GetAttribute("IsSiteAdmin") == "True";
				item.fIsShareByEmailGuest = userReader.GetAttribute("IsShareByEmailGuestUser") == "True";
				item.fIsShareByLinkGuest = userReader.GetAttribute("IsShareByLinkGuestUser") == "True";
				if (flag)
				{
					fIsAllUsersNT = false;
				}
				list.Add(item);
			}
		}
		vUsers = list.ToArray();
	}

	private string GetUserLogin(XmlReader xmlReader, bool isClaimsUser, string claimsAttributeName)
	{
		string attribute = xmlReader.GetAttribute(claimsAttributeName);
		string attribute2 = xmlReader.GetAttribute("LoginName");
		if (!isClaimsUser || string.IsNullOrEmpty(attribute))
		{
			return attribute2;
		}
		return attribute;
	}

	private static void GetPermissionsFromXML(string strXml, out sPermission3[] vPermissions, WssVersions protocolVersion)
	{
		XmlReader xmlReader = GetXmlReader(strXml);
		GetPermissionsFromXML(xmlReader, out vPermissions, protocolVersion);
	}

	private static void GetPermissionsFromXML(XmlReader permReader, out sPermission3[] vPermissions, WssVersions protocolVersion)
	{
		vPermissions = null;
		List<sPermission3> list = new List<sPermission3>();
		while (permReader.Read())
		{
			if (XmlNodeType.Element == permReader.NodeType && "permission" == permReader.Name)
			{
				sPermission3 item = new sPermission3
				{
					strMemberId = permReader.GetAttribute("memberid")
				};
				ulong num = ulong.Parse(permReader.GetAttribute("mask"), NumberStyles.Integer, CultureInfo.InvariantCulture);
				item.fViewListItems = (num & 1) != 0;
				item.fManageLists = ((protocolVersion >= WssVersions.STS_VERSION_V5) ? ((num & 0x100) != 0) : ((num & 0x800) != 0));
				item.fOpenItems = (num & 0x20) != 0;
				item.fViewPages = (num & 0x20000) != 0;
				item.fViewFormPages = (num & 0x1000) != 0;
				list.Add(item);
			}
		}
		vPermissions = list.ToArray();
	}

	private static void TraceChange(ref sChange change)
	{
		ActionType action = (ActionType)change.Action;
		Scope scope = (Scope)change.Scope;
		ULS.SendTraceTag(4072512u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "Change: DisplayURL {0}, AccessURL {1}, Action {2}, Scope {3}, CRC {4}", change.DisplayUrl, change.AccessUrl, action.ToString(), scope.ToString(), change.CRC);
	}

	private static string ReadEncodedOuterXml(XmlReader reader)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlReader reader2 = reader.ReadSubtree())
		{
			CustomXmlWriter customXmlWriter = new CustomXmlWriter(stringWriter);
			customXmlWriter.WriteNode(reader2, defattr: false);
			customXmlWriter.Close();
		}
		reader.Read();
		return stringWriter.ToString();
	}

	private static string ReadOuterXml(XmlReader reader)
	{
		try
		{
			return reader.ReadOuterXml();
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(4072513u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "ReadOuterXml ArgumentException error {0} StackTrace {1}", ex.ToString(), ex.StackTrace);
			reader.MoveToElement();
			return ReadEncodedOuterXml(reader);
		}
	}

	private static void AddPropValue(List<sPropValue> propValues, string name, string value, string type)
	{
		if (!string.IsNullOrEmpty(value))
		{
			sPropValue item = new sPropValue
			{
				strPropertyName = name,
				strValue = value
			};
			if (type.Equals("System.Int32"))
			{
				item.dwType = 20u;
			}
			else if (type.Equals("System.DateTime"))
			{
				item.dwType = 64u;
			}
			else
			{
				item.dwType = 31u;
			}
			propValues.Add(item);
		}
	}

	private static bool IsContainerObject(string strWSSObjectType, string accessUrl)
	{
		if ("SPContentDatabase" == strWSSObjectType || "SPSite" == strWSSObjectType || "SPWeb" == strWSSObjectType || "SPList" == strWSSObjectType || "SPFolder" == strWSSObjectType)
		{
			return true;
		}
		if ("SPListItem" == strWSSObjectType)
		{
			return accessUrl.Contains("/?/itemid=");
		}
		return false;
	}

	private static bool ReportToEventViewer()
	{
		return SearchRegistryConfig.Instance.ShouldReportToEventViewer;
	}

	private void DisplayErrorMessages(string allMessagesXml)
	{
		XmlReader xmlReader = GetXmlReader(allMessagesXml);
		while (xmlReader.Read())
		{
			if (XmlNodeType.Element != xmlReader.NodeType || !("Message" == xmlReader.Name))
			{
				continue;
			}
			string attribute = xmlReader.GetAttribute("ChangeToken");
			string attribute2 = xmlReader.GetAttribute("ChangeType");
			bool flag = true;
			if ("NoChange" == attribute2 || "Navigation" == attribute2)
			{
				flag = false;
			}
			string text = null;
			XmlReader xmlReader2 = xmlReader.ReadSubtree();
			while (xmlReader2.Read())
			{
				if (XmlNodeType.Element == xmlReader2.NodeType && "Exception" == xmlReader2.Name)
				{
					text = xmlReader2.ReadInnerXml();
					break;
				}
			}
			xmlReader2.Close();
			if (!flag || string.IsNullOrEmpty(attribute))
			{
				continue;
			}
			string text2 = SiteData.Url;
			if (text2.Length > "/_vti_bin/sitedata.asmx".Length)
			{
				text2 = text2.Substring(0, text2.Length - "/_vti_bin/sitedata.asmx".Length);
			}
			if (ReportToEventViewer())
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					ULS.SendMappedEventTag(4072514u, ULSEvent.eventSearchGathererChangeLogError, text2, attribute, text);
				}
			}
			string output = "Error while retrieving change {0} for {1} . Exception details {2}";
			ULS.SendTraceTag(4072515u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, output, attribute, text2, text);
		}
	}

	private uint IsValidCrawlTarget(string strVirtualServer, string strWebFrontEnd, bool fIsHostHeader, out string strFailureReason)
	{
		strFailureReason = string.Empty;
		try
		{
			Uri uri = null;
			if (Uri.IsWellFormedUriString(strVirtualServer, UriKind.Absolute))
			{
				uri = new Uri(strVirtualServer);
			}
			Uri uri2 = null;
			if (!string.IsNullOrEmpty(strWebFrontEnd) && Uri.IsWellFormedUriString(strWebFrontEnd, UriKind.Absolute))
			{
				strWebFrontEnd = strWebFrontEnd.TrimEnd('/');
				uri2 = new Uri(strWebFrontEnd);
			}
			if (uri == null || uri2 == null || (uri2.AbsolutePath != null && uri2.AbsolutePath.Length > 1))
			{
				strFailureReason = " Crawl target should contain only the URI Authority and should not contian any Path.";
				return 2147810586u;
			}
			m_ProtocolHelper.SetCrawlTarget(uri2.Authority, fUseSsl: false, fUseForIntranet: true);
			string respondedHost = GetRespondedHost(strVirtualServer, fIsHostHeader);
			m_ProtocolHelper.SetCrawlTarget(null, fUseSsl: false, fUseForIntranet: true);
			Uri uri3 = null;
			if (!string.IsNullOrEmpty(respondedHost) && Uri.IsWellFormedUriString(respondedHost, UriKind.Absolute))
			{
				uri3 = new Uri(respondedHost);
			}
			if (uri3 == null)
			{
				strFailureReason = "AAM mapping is incorrect. Invalid Host in Response";
				return 2147810586u;
			}
			if (uri.Authority != uri3.Authority)
			{
				ULS.SendTraceTag(4072516u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "Error occured while validating Crawl Target Virtual Server {0} Web Front End {1} Responded Server {2}  ", strVirtualServer, strWebFrontEnd, respondedHost);
				strFailureReason = "AAM mapping is incorrect. Crawl Target Host do not match with Host in the start address.";
				return 2147810586u;
			}
			return 0u;
		}
		catch (Exception ex)
		{
			strFailureReason = ex.Message;
			return m_ProtocolHelper.HandleException(ex, 2147755542u);
		}
		finally
		{
			m_ProtocolHelper.SetCrawlTarget(null, fUseSsl: false, fUseForIntranet: true);
		}
	}

	private string GetRespondedHost(string strVirtualServerUrl, bool fIsHostHeader)
	{
		SiteData.Url = strVirtualServerUrl + "/_vti_bin/sitedata.asmx";
		SiteData.Credentials = m_ProtocolHelper.GetCredentials(SiteData.Url);
		string lastItemIdOnPage = null;
		string empty = string.Empty;
		empty = (fIsHostHeader ? SiteData.GetWSSContent(strVirtualServerUrl, ObjectType.SiteCollection, null, null, null, retrieveChildItems: false, securityOnly: false, ref lastItemIdOnPage) : SiteData.GetWSSContent(strVirtualServerUrl, ObjectType.VirtualServer, null, null, null, retrieveChildItems: true, securityOnly: false, ref lastItemIdOnPage));
		ULS.SendTraceTag(4072517u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetRespondedHost for VirtualServer {0} and IsHostHeader {1} received WS response {2}", strVirtualServerUrl, fIsHostHeader, empty);
		XmlReader xmlReader = GetXmlReader(empty);
		while (xmlReader.Read())
		{
			if (XmlNodeType.Element == xmlReader.NodeType && "Metadata" == xmlReader.Name)
			{
				return xmlReader.GetAttribute("URL");
			}
		}
		return string.Empty;
	}

	private static XmlReader GetXmlReader(string strXmlInput)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = false;
		return XmlReader.Create(new StringReader(strXmlInput), xmlReaderSettings);
	}

	private static bool RequiresOpenItemPermission(XmlReader xmlItemReader)
	{
		string propertyValue = GetPropertyValue(xmlItemReader, "ows_ServerRedirected");
		string propertyValue2 = GetPropertyValue(xmlItemReader, "ows_ServerRedirectedUrl");
		bool flag = string.Equals(propertyValue, "1", StringComparison.OrdinalIgnoreCase);
		bool flag2 = !string.IsNullOrEmpty(propertyValue2);
		if (flag && !flag2)
		{
			return true;
		}
		return false;
	}

	private static STSUrlType GetSharePointObjectType(string SPObjectName)
	{
		return SPObjectName switch
		{
			"SPContentDatabase" => STSUrlType.STS_CONTENTDATABASE, 
			"SPSite" => STSUrlType.STS_SITE, 
			"SPWeb" => STSUrlType.STS_SUBWEB, 
			"SPList" => STSUrlType.STS_LIST, 
			"SPListItem" => STSUrlType.STS_ITEM, 
			"SPFolder" => STSUrlType.STS_WEC_FOLDER, 
			"SPFile" => STSUrlType.STS_WEC_FILE, 
			"SPView" => STSUrlType.STS_VIEW, 
			_ => throw new CrawlException("Unrecognized ObjectType in change log enumeration " + SPObjectName), 
		};
	}
}
