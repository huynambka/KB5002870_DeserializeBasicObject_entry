using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class SiteDataImpl : SPBaseImpl, ISiteData
{
	private class GroupProcessingState
	{
		public SPGroupInfo GroupInfo { get; set; }

		public bool Processed { get; set; }

		public GroupProcessingState(SPGroupInfo gi)
		{
			GroupInfo = gi;
		}
	}

	protected class ScopeInfo
	{
		public Guid WebId;

		public Guid? ListId;
	}

	protected class ScopeInfo2 : ScopeInfo
	{
		public Guid? ItemId;
	}

	internal delegate void CodeBlock(XmlTextWriter w);

	internal const uint s_MaxItems = 4000u;

	internal const uint s_MaxActiveSPRequests = 50u;

	internal const long s_MaxChangesToFetch = 500L;

	internal const uint s_MaxItemsPerIdQuery = 15u;

	internal const int s_DisconnectionCheckInterval = 500;

	internal const string s_AccessPolicy = "AccessPolicy";

	internal static string s_VirtualServer = "VirtualServer";

	internal static string s_Metadata = "Metadata";

	internal static string s_IndexedProperties = "IndexedProperties";

	internal static string s_Property = "Property";

	internal static string s_ChangeId = "ChangeId";

	internal static string s_ContentDatabases = "ContentDatabases";

	internal static string s_ContentDatabase = "ContentDatabase";

	internal static string s_ContentDatabaseId = "ContentDatabaseId";

	internal static string s_Servers = "Servers";

	internal static string s_Server = "Server";

	internal static string s_Sites = "Sites";

	internal static string s_Site = "Site";

	internal static string s_URL = "URL";

	internal static string s_URLZone = "URLZone";

	internal static string s_URLIsHostHeader = "URLIsHostHeader";

	internal static string s_LastModified = "LastModified";

	internal static string s_Created = "Created";

	internal static string s_PortalURL = "PortalURL";

	internal static string s_UserProfileGUID = "UserProfileGUID";

	internal static string s_RootWebId = "RootWebId";

	internal static string s_Groups = "Groups";

	internal static string s_Group = "Group";

	internal static string s_GroupId = "GroupId";

	internal static string s_Webs = "Webs";

	internal static string s_Web = "Web";

	internal static string s_Item = "Item";

	internal static string s_Users = "Users";

	internal static string s_ID = "ID";

	internal static string s_Version = "Version";

	internal static string s_Title = "Title";

	internal static string s_DefaultTitle = "DefaultTitle";

	internal static string s_Description = "Description";

	internal static string s_LogoURL = "LogoURL";

	internal static string s_LogoDescription = "LogoDescription";

	internal static string s_Author = "Author";

	internal static string s_Language = "Language";

	internal static string s_CRC = "CRC";

	internal static string s_NoIndex = "NoIndex";

	internal static string s_CrawlNonDefaultViews = "CrawlNonDefaultViews";

	internal static string s_UseFormsForDisplay = "UseFormsForDisplay";

	internal static string s_DefaultHomePage = "DefaultHomePage";

	internal static string s_DefaultHomePageListId = "DefaultHomePageListId";

	internal static string s_DefaultHomePageItemId = "DefaultHomePageItemId";

	internal static string s_DefaultHomePageScopeId = "DefaultHomePageScopeId";

	internal static string s_WebTemplate = "WebTemplate";

	internal static string s_SiteTemplate = "SiteTemplate";

	internal static string s_SiteTemplateId = "SiteTemplateId";

	internal static string s_UIVersion = "UIVersion";

	internal static string s_ExternalSecurity = "ExternalSecurity";

	internal static string s_ScopeID = "ScopeID";

	internal static string s_Scope = "Scope";

	internal static string s_InheritedSecurity = "InheritedSecurity";

	internal static string s_AllowAnonymousAccess = "AllowAnonymousAccess";

	internal static string s_AnonymousViewListItems = "AnonymousViewListItems";

	internal static string s_AnonymousPermMask = "AnonymousPermMask";

	internal static string s_AnonymousPermMaskRaw = "AnonymousPermMaskRaw";

	internal static string s_ACL = "ACL";

	internal static string s_Lists = "Lists";

	internal static string s_List = "List";

	internal static string s_BaseType = "BaseType";

	internal static string s_BaseTemplate = "BaseTemplate";

	internal static string s_DefaultViewUrl = "DefaultViewUrl";

	internal static string s_DefaultViewItemUrl = "DefaultViewItemUrl";

	internal static string s_RootFolder = "RootFolder";

	internal static string s_ItemCount = "ItemCount";

	internal static string s_ReadSecurity = "ReadSecurity";

	internal static string s_Schema = "Schema";

	internal static string s_Field = "Field";

	internal static string s_Name = "Name";

	internal static string s_Value = "Value";

	internal static string s_Type = "Type";

	internal static string s_TypeAsString = "TypeAsString";

	internal static string s_SourceId = "SourceId";

	internal static string s_Indexed = "Indexed";

	internal static string s_FPFolder = "FPFolder";

	internal static string s_Folders = "Folders";

	internal static string s_Folder = "Folder";

	internal static string s_Files = "Files";

	internal static string s_File = "File";

	internal static string s_Count = "Count";

	internal static string s_Attachment = "Attachment";

	internal static string s_Views = "Views";

	internal static string s_View = "View";

	internal static string s_SiteSubscriptionId = "SiteSubscriptionId";

	internal static string s_IsSurveyQuestion = "IsSurveyQuestion";

	internal static string s_IsRichText = "IsRichText";

	internal static string s_AllowedInRoot = "AllowedInRoot";

	internal static string s_LastItemIdOnPage = "LastItemIdOnPage";

	internal static string s_IsMultiValued = "IsMultiValued";

	internal static string s_IRMSupportedTypes = "IRMSupportedTypes";

	internal static string s_IsIRMProtected = "IsIRMProtected";

	internal static string s_IRMPolicyTitle = "IRMPolicyTitle";

	internal static string s_WebApplicationId = "WebApplicationId";

	internal static string s_ShareByEmailEnabled = "ShareByEmailEnabled";

	internal static string s_DomainList = "DomainList";

	internal static string s_RestrictedToRegion = "RestrictedToRegion";

	internal static string s_ComplianceAttribute = "ComplianceAttribute";

	internal static string s_DepartmentId = "DepartmentId";

	internal static string s_GeoLocation = "GeoLocation";

	protected bool m_writeLastItemIdOnPageToOutput;

	protected bool m_allowRichText;

	protected bool m_removeInvalidXmlChars;

	protected SchemaVersion m_schemaVersion;

	protected bool m_ThrowOriginalExceptionOnGetSPList;

	private static Guid EmitListItemsInGroupCrawlKillSwitchId = new Guid("05f1bce3-ee3d-4d67-99d0-f9335dcebb59");

	internal SchemaVersion SchemaVersion => m_schemaVersion;

	internal bool GetMetadata { get; set; }

	protected override bool ThrowOriginalExceptionOnGetSPList => m_ThrowOriginalExceptionOnGetSPList;

	public SiteDataImpl(WebService webService)
		: base(webService)
	{
		SPRequestManager.SPRequestsPerThreadWarning = 50u;
	}

	public uint GetSiteAndWeb(string strUrl, out string strSite, out string strWeb)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		strSite = null;
		strWeb = null;
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri.ToString(), strUrl))
		{
			return uint.MaxValue;
		}
		SPSite val = new SPSite(strUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			strSite = val.Url;
			strWeb = val2.Url;
			if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
			{
				string text = "Undefined";
				string value = ((object)(WebTemplate)(-1)).ToString();
				if (base.Web != null)
				{
					text = ((base.Web.CurrentUser != null) ? base.Web.CurrentUser.IsSiteAdmin.ToString() : text);
					value = base.Web.WebTemplateId.ToString();
				}
				SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(25200773u), "Groove GetSiteAndWeb request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
				{
					{ "IsSiteAdmin", text },
					{ "WebTemplateId", value }
				}, (string)null);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return 0u;
	}

	public uint GetSite(out _sSiteMetadata sSiteMetadata, out _sWebWithTime[] vWebs, out SoapString strUsers, out SoapString strGroups, out SoapString[] vGroups)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		vWebs = null;
		strUsers = null;
		strGroups = null;
		vGroups = null;
		GetSiteMetadata(out sSiteMetadata);
		if (sSiteMetadata.SmallSite && sSiteMetadata.ValidSecurityInfo)
		{
			GetAllWebCollection(out vWebs);
		}
		strUsers = null;
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			base.Web.SiteGroups.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		strGroups = new SoapString(val);
		vGroups = (SoapString[])(object)new SoapString[((SPBaseCollection)base.Web.SiteGroups).Count];
		int num = 0;
		foreach (SPGroup item in (SPBaseCollection)base.Web.SiteGroups)
		{
			SPGroup val3 = item;
			SPChunkedStringBuffer val4 = new SPChunkedStringBuffer();
			SPXmlTextWriter val5 = new SPXmlTextWriter(val4);
			try
			{
				val3.Users.GetXml((XmlTextWriter)(object)val5);
				((XmlWriter)(object)val5).Flush();
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
			vGroups[num] = new SoapString(val4);
			num++;
		}
		return 0u;
	}

	private void GetSiteMetadata(out _sSiteMetadata sSiteMetadata)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		sSiteMetadata = default(_sSiteMetadata);
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			sSiteMetadata.SmallSite = false;
			sSiteMetadata.ValidSecurityInfo = true;
			try
			{
				sSiteMetadata.SmallSite = ((SPBaseCollection)base.Site.AllWebs).Count < 1000;
			}
			catch (UnauthorizedAccessException)
			{
				sSiteMetadata.ValidSecurityInfo = false;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		sSiteMetadata.PortalUrl = base.Web.PortalUrl;
		sSiteMetadata.UserProfileGUID = ((StringDictionary)(object)base.Web.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID"];
		sSiteMetadata.LastModified = ((base.Site.LastContentModifiedDate > base.Site.LastSecurityModifiedDate) ? base.Site.LastContentModifiedDate : base.Site.LastSecurityModifiedDate);
		sSiteMetadata.LastModifiedForceRecrawl = base.Site.LastSecurityModifiedDate;
	}

	private void GetAllWebCollection(out _sWebWithTime[] vWebs)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		vWebs = new _sWebWithTime[((SPBaseCollection)base.Site.AllWebs).Count];
		int num = 0;
		foreach (SPWeb item in (SPBaseCollection)base.Site.AllWebs)
		{
			SPWeb val = item;
			try
			{
				vWebs[num].Url = val.Url;
				vWebs[num].LastModified = base.Site.LastContentModifiedDate;
				num++;
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
			}
		}
	}

	public uint GetWeb(out _sWebMetadata sWebMetadata, out _sWebWithTime[] vWebs, out _sListWithTime[] vLists, out _sFPUrl[] vFPUrls, out SoapString strRoles, out SoapString[] vRolesUsers, out SoapString[] vRolesGroups)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		vWebs = null;
		vLists = null;
		vFPUrls = null;
		strRoles = null;
		vRolesUsers = null;
		vRolesGroups = null;
		GetWebMetadata(out sWebMetadata);
		GetWebCollection(out vWebs);
		GetListCollection2(out vLists);
		if (!sWebMetadata.ExternalSecurity && sWebMetadata.ValidSecurityInfo)
		{
			SPRoleCollection roles = base.Web.Roles;
			SPChunkedStringBuffer val = new SPChunkedStringBuffer();
			SPXmlTextWriter val2 = new SPXmlTextWriter(val);
			try
			{
				roles.GetXml((XmlTextWriter)(object)val2);
				((XmlWriter)(object)val2).Flush();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			strRoles = new SoapString(val);
			vRolesUsers = (SoapString[])(object)new SoapString[((SPBaseCollection)roles).Count];
			vRolesGroups = (SoapString[])(object)new SoapString[((SPBaseCollection)roles).Count];
			int num = 0;
			foreach (SPRole item in (SPBaseCollection)roles)
			{
				SPRole val3 = item;
				SPChunkedStringBuffer val4 = new SPChunkedStringBuffer();
				SPChunkedStringBuffer val5 = new SPChunkedStringBuffer();
				SPXmlTextWriter val6 = new SPXmlTextWriter(val4);
				try
				{
					val3.Users.GetXml((XmlTextWriter)(object)val6);
					((XmlWriter)(object)val6).Flush();
				}
				finally
				{
					((IDisposable)val6)?.Dispose();
				}
				SPXmlTextWriter val7 = new SPXmlTextWriter(val5);
				try
				{
					val3.Groups.GetXml((XmlTextWriter)(object)val7);
					((XmlWriter)(object)val7).Flush();
				}
				finally
				{
					((IDisposable)val7)?.Dispose();
				}
				vRolesUsers[num] = new SoapString(val4);
				vRolesGroups[num] = new SoapString(val5);
				num++;
			}
		}
		return 0u;
	}

	private void GetWebMetadata(out _sWebMetadata sWebMetadata)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		sWebMetadata = default(_sWebMetadata);
		sWebMetadata.WebID = base.Web.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		sWebMetadata.Title = base.Web.Title;
		sWebMetadata.Description = base.Web.Description;
		sWebMetadata.Author = GetWebAuthor(base.Web);
		sWebMetadata.Language = base.Web.Language;
		sWebMetadata.NoIndex = ((StringDictionary)(object)base.Web.Properties)["noindex"];
		sWebMetadata.LastModified = base.Site.LastContentModifiedDate;
		sWebMetadata.LastModifiedForceRecrawl = DateTime.MinValue;
		if (!IsExternalSecurityWeb(base.Web))
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				sWebMetadata.InheritedSecurity = !((SPSecurableObject)base.Web).HasUniqueRoleAssignments;
				sWebMetadata.AllowAnonymousAccess = base.Web.AllowAnonymousAccess;
				sWebMetadata.AnonymousViewListItems = true;
				if (((SPSecurableObject)base.Web).HasUniqueRoleAssignments)
				{
					SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
					SPXmlTextWriter val3 = new SPXmlTextWriter(val2);
					try
					{
						base.Web.Permissions.GetXml2((XmlTextWriter)(object)val3);
						((XmlWriter)(object)val3).Flush();
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					sWebMetadata.Permissions = new SoapString(val2);
				}
				else
				{
					sWebMetadata.Permissions = new SoapString(base.Web.ParentWeb.Url);
				}
				sWebMetadata.ValidSecurityInfo = true;
				return;
			}
			catch (UnauthorizedAccessException)
			{
				sWebMetadata.ValidSecurityInfo = false;
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		IExternalSecurityWeb externalSecurityWeb = GetExternalSecurityWeb(base.Web);
		sWebMetadata.InheritedSecurity = false;
		sWebMetadata.AllowAnonymousAccess = externalSecurityWeb.GetAnonymousState();
		sWebMetadata.AnonymousViewListItems = true;
		string permission = externalSecurityWeb.GetPermission();
		if (permission == null)
		{
			sWebMetadata.Permissions = null;
		}
		else
		{
			sWebMetadata.Permissions = new SoapString(permission);
		}
		sWebMetadata.ValidSecurityInfo = !string.IsNullOrEmpty(permission);
		sWebMetadata.LastModifiedForceRecrawl = externalSecurityWeb.GetLastModified();
		if (sWebMetadata.LastModifiedForceRecrawl > sWebMetadata.LastModified)
		{
			sWebMetadata.LastModified = sWebMetadata.LastModifiedForceRecrawl;
		}
		ExternalSecurityWebProperty[] properties = externalSecurityWeb.GetProperties();
		sWebMetadata.CategoryName = GetPropertyByName(properties, "DAV:displayname");
		sWebMetadata.CategoryId = GetPropertyByName(properties, "urn:schemas-microsoft-com:publishing:Category");
		sWebMetadata.CategoryIdPath = GetPropertyByName(properties, "urn:schemas-microsoft-com:sharepoint:portal:IDPath");
		sWebMetadata.UsedInAutocat = GetPropertyByName(properties, "urn:schemas-microsoft-com:publishing:Categories") != null;
		sWebMetadata.CategoryBucketID = GetPropertyByName(properties, "urn:schemas-microsoft-com:publishing:BucketID");
		sWebMetadata.IsBucketWeb = GetPropertyByName(properties, "isbucketweb") != null;
	}

	private void GetWebCollection(out _sWebWithTime[] vWebs)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		vWebs = null;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPWebCollection webs = base.Web.Webs;
			vWebs = new _sWebWithTime[((SPBaseCollection)webs).Count];
			int num = 0;
			foreach (SPWeb item in (SPBaseCollection)webs)
			{
				SPWeb val2 = item;
				try
				{
					vWebs[num].Url = val2.Url;
					vWebs[num].LastModified = base.Site.LastContentModifiedDate;
					num++;
				}
				finally
				{
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			SPWebCollection subwebsForCurrentUser = base.Web.GetSubwebsForCurrentUser();
			vWebs = new _sWebWithTime[((SPBaseCollection)subwebsForCurrentUser).Count];
			int num2 = 0;
			foreach (SPWeb item2 in (SPBaseCollection)subwebsForCurrentUser)
			{
				SPWeb val3 = item2;
				try
				{
					vWebs[num2].Url = val3.Url;
					vWebs[num2].LastModified = base.Site.LastContentModifiedDate;
					num2++;
				}
				finally
				{
					if (val3 != null)
					{
						val3.Close();
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void GetListCollection2(out _sListWithTime[] vLists)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		int num = 0;
		foreach (SPList item in (SPBaseCollection)base.Web.Lists)
		{
			SPList val = item;
			if (!val.Hidden)
			{
				num++;
			}
		}
		vLists = new _sListWithTime[num];
		int num2 = 0;
		foreach (SPList item2 in (SPBaseCollection)base.Web.Lists)
		{
			SPList val2 = item2;
			if (!val2.Hidden)
			{
				vLists[num2].InternalName = val2.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				vLists[num2].LastModified = val2.LastItemModifiedDate;
				vLists[num2].IsEmpty = val2.ItemCount == 0;
				num2++;
			}
		}
	}

	public bool GetURLSegments(string strURL, out string strWebID, out string strBucketID, out string strListID, out string strItemID)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		strWebID = null;
		strBucketID = null;
		strListID = null;
		strItemID = null;
		Uri uri = new Uri(strURL);
		if (SPUtility.StsCompareStrings(strURL, base.Web.Url))
		{
			if (IsExternalSecurityWeb(base.Web))
			{
				strWebID = base.Web.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				IExternalSecurityWeb externalSecurityWeb = GetExternalSecurityWeb(base.Web);
				ExternalSecurityWebProperty[] properties = externalSecurityWeb.GetProperties();
				strBucketID = GetPropertyByName(properties, "urn:schemas-microsoft-com:publishing:BucketID");
			}
			return true;
		}
		string text = "ID=";
		int num = strURL.IndexOf(text);
		if (num != -1)
		{
			num += text.Length;
			int num2 = strURL.IndexOf('&', num);
			strItemID = ((num2 == -1) ? strURL.Substring(num) : strURL.Substring(num, num2 - num));
			string text2 = strURL.Substring(0, strURL.LastIndexOf('/'));
			foreach (SPList item2 in (SPBaseCollection)base.Web.Lists)
			{
				SPList val = item2;
				string text3 = uri.GetLeftPart(UriPartial.Authority) + val.DefaultViewUrl.Substring(0, val.DefaultViewUrl.LastIndexOf('/'));
				if (SPUtility.StsCompareStrings(text2, text3))
				{
					strListID = val.ID.ToString("B").ToUpper();
					return true;
				}
			}
			return false;
		}
		foreach (SPList item3 in (SPBaseCollection)base.Web.Lists)
		{
			SPList val2 = item3;
			string text4 = uri.GetLeftPart(UriPartial.Authority) + val2.DefaultViewUrl;
			if (SPUtility.StsCompareStrings(strURL, text4))
			{
				strListID = val2.ID.ToString("B").ToUpper();
				return true;
			}
		}
		SPFile file = base.Web.GetFile(strURL);
		if (file != null)
		{
			try
			{
				SPListItem item = file.Item;
				if (item != null)
				{
					strListID = item.ParentList.ID.ToString("B").ToUpper();
					strItemID = ((SPItem)item).ID.ToString();
					return true;
				}
			}
			catch (Exception)
			{
			}
		}
		return false;
	}

	public uint GetList(string strListName, out _sListMetadata sListMetadata, out _sProperty[] vProperties)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Invalid comparison between Unknown and I8
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I8
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		sListMetadata = default(_sListMetadata);
		SPList sPList = GetSPList(strListName);
		sListMetadata.Title = sPList.Title;
		sListMetadata.Description = sPList.Description;
		sListMetadata.BaseType = ((object)sPList.BaseType).ToString();
		sListMetadata.BaseTemplate = ((object)sPList.BaseTemplate).ToString();
		sListMetadata.DefaultViewUrl = sPList.DefaultViewUrl;
		sListMetadata.LastModified = sPList.LastItemModifiedDate;
		sListMetadata.LastModifiedForceRecrawl = DateTime.MinValue;
		sListMetadata.Author = GetListAuthor(sPList);
		sListMetadata.ReadSecurity = sPList.ReadSecurity;
		if (!IsExternalSecurityWeb(base.Web))
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				sListMetadata.InheritedSecurity = !((SPSecurableObject)sPList).HasUniqueRoleAssignments;
				sListMetadata.AllowAnonymousAccess = (long)sPList.AnonymousPermMask64 != 0;
				sListMetadata.AnonymousViewListItems = (long)(sPList.AnonymousPermMask64 & 1) != 0;
				if (((SPSecurableObject)sPList).HasUniqueRoleAssignments)
				{
					SPChunkedStringBuffer val2 = new SPChunkedStringBuffer();
					SPXmlTextWriter val3 = new SPXmlTextWriter(val2);
					try
					{
						sPList.Permissions.GetXml((XmlTextWriter)(object)val3);
						((XmlWriter)(object)val3).Flush();
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					sListMetadata.Permissions = new SoapString(val2);
				}
				else
				{
					sListMetadata.Permissions = null;
				}
				sListMetadata.ValidSecurityInfo = true;
			}
			catch (UnauthorizedAccessException)
			{
				sListMetadata.ValidSecurityInfo = false;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			IExternalSecurityWeb externalSecurityWeb = GetExternalSecurityWeb(base.Web);
			sListMetadata.InheritedSecurity = true;
			sListMetadata.AllowAnonymousAccess = externalSecurityWeb.GetAnonymousState();
			sListMetadata.AnonymousViewListItems = true;
			sListMetadata.ValidSecurityInfo = true;
		}
		vProperties = new _sProperty[((SPBaseCollection)sPList.Fields).Count];
		int num = 0;
		foreach (SPField item in (SPBaseCollection)sPList.Fields)
		{
			SPField val4 = item;
			vProperties[num].Name = val4.InternalName;
			vProperties[num].Title = val4.Title;
			vProperties[num].Type = ((object)val4.Type).ToString();
			num++;
		}
		return 0u;
	}

	public SoapString GetListItems(string strListName, string strQuery, string strViewFields, uint uRowLimit)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		SPList val = base.Web.Lists[new Guid(strListName)];
		SPQuery val2 = new SPQuery();
		val2.ViewFields = strViewFields;
		val2.Query = strQuery;
		val2.RowLimit = ComputeRowLimit(val, uRowLimit, 100);
		val2.ViewAttributes = "Scope=\"Recursive\"";
		val2.DatesInUtc = true;
		val2.QueryThrottleMode = (SPQueryThrottleOption)1;
		SPListItemCollection items = val.GetItems(val2);
		items.XMLAppendOnlyHistory = true;
		XmlHelperFlags val3 = (XmlHelperFlags)1088;
		return new SoapString(items.GetXmlInternal((Hashtable)null, val3));
	}

	public uint EnumerateFolder(string strFolderUrl, out _sFPUrl[] vUrls)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		vUrls = null;
		Hashtable listRootsFromWeb = GetListRootsFromWeb(base.Web);
		SPFolderCollection val;
		SPFileCollection files;
		if (strFolderUrl == string.Empty)
		{
			val = base.Web.Folders;
			files = base.Web.Files;
		}
		else
		{
			SPFolder folder = base.Web.GetFolder(strFolderUrl);
			val = folder.SubFolders;
			files = folder.Files;
		}
		int num = 0;
		foreach (SPFolder item in (SPBaseCollection)val)
		{
			SPFolder val2 = item;
			if (!listRootsFromWeb.Contains(val2.Url) && !val2.Url.StartsWith("_") && !val2.Url.StartsWith("images") && !val2.Url.StartsWith("Lists"))
			{
				num++;
			}
		}
		if (num + ((SPBaseCollection)files).Count > 0)
		{
			vUrls = new _sFPUrl[num + ((SPBaseCollection)files).Count];
		}
		int num2 = 0;
		foreach (SPFolder item2 in (SPBaseCollection)val)
		{
			SPFolder val3 = item2;
			if (!listRootsFromWeb.Contains(val3.Url) && !val3.Url.StartsWith("_") && !val3.Url.StartsWith("images") && !val3.Url.StartsWith("Lists"))
			{
				vUrls[num2].Url = val3.Url;
				vUrls[num2].LastModified = base.Site.LastContentModifiedDate;
				vUrls[num2].IsFolder = true;
				num2++;
			}
		}
		foreach (SPFile item3 in (SPBaseCollection)files)
		{
			SPFile val4 = item3;
			vUrls[num2].Url = val4.Url;
			vUrls[num2].LastModified = val4.TimeLastModified;
			vUrls[num2].IsFolder = false;
			num2++;
		}
		return 0u;
	}

	public uint GetAttachments(string strListName, string strItemId, out string[] vAttachments)
	{
		vAttachments = null;
		SPList sPList = GetSPList(strListName);
		SPListItem itemById = sPList.GetItemById(int.Parse(strItemId));
		if (itemById.Attachments.Count > 0)
		{
			vAttachments = new string[itemById.Attachments.Count];
		}
		for (int i = 0; i < itemById.Attachments.Count; i++)
		{
			vAttachments[i] = itemById.Attachments.UrlPrefix + itemById.Attachments[i];
		}
		return 0u;
	}

	public uint GetListCollection(out _sList[] vLists)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Invalid comparison between Unknown and I8
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Invalid comparison between Unknown and I8
		int num = 0;
		foreach (SPList item in (SPBaseCollection)base.Web.Lists)
		{
			SPList val = item;
			if (!val.Hidden)
			{
				num++;
			}
		}
		vLists = new _sList[num];
		int num2 = 0;
		foreach (SPList item2 in (SPBaseCollection)base.Web.Lists)
		{
			SPList val2 = item2;
			if (!val2.Hidden)
			{
				vLists[num2].InternalName = val2.ID.ToString("B").ToUpper();
				vLists[num2].Title = val2.Title;
				vLists[num2].Description = val2.Description;
				vLists[num2].BaseType = ((object)val2.BaseType).ToString();
				vLists[num2].BaseTemplate = ((object)val2.BaseTemplate).ToString();
				vLists[num2].DefaultViewUrl = val2.DefaultViewUrl;
				vLists[num2].LastModified = val2.LastItemModifiedDate.ToLocalTime().ToString("u");
				vLists[num2].InheritedSecurity = !((SPSecurableObject)val2).HasUniqueRoleAssignments;
				vLists[num2].AllowAnonymousAccess = (long)val2.AnonymousPermMask64 != 0;
				vLists[num2].AnonymousViewListItems = (long)(val2.AnonymousPermMask64 & 1) != 0;
				vLists[num2].ReadSecurity = val2.ReadSecurity;
				num2++;
			}
		}
		return 0u;
	}

	private static bool IsExternalSecurityWeb(SPWeb spWeb)
	{
		if (spWeb.ExternalSecurityProviderSetting != null)
		{
			return spWeb.ExternalSecurityProviderSetting.Length > 0;
		}
		return false;
	}

	private static IExternalSecurityWeb GetExternalSecurityWeb(SPWeb spWeb)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		string externalSecurityProviderSetting = spWeb.ExternalSecurityProviderSetting;
		string[] array = externalSecurityProviderSetting.Split(';');
		Assembly assembly = Assembly.Load(array[0]);
		ObjectHandle objectHandle = Activator.CreateInstanceFrom(assembly.Location, array[1]);
		IExternalSecurityWeb val = (IExternalSecurityWeb)objectHandle.Unwrap();
		val.Init(spWeb.Site, spWeb);
		return val;
	}

	private string GetPropertyByName(ExternalSecurityWebProperty[] vProperties, string strPropertyName)
	{
		for (int i = 0; i < vProperties.Length; i++)
		{
			if (vProperties[i].PropertyName == strPropertyName)
			{
				return (string)vProperties[i].PropertyValue;
			}
		}
		return null;
	}

	private void CheckPermissisonAndDatabaseId(Guid databaseId, Uri requestUri, out SPUrlZone urlZone, out SPContentDatabase contentDb)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		urlZone = (SPUrlZone)0;
		contentDb = null;
		SPAlternateUrl val2 = default(SPAlternateUrl);
		ISPSiteLookupInfo val3 = default(ISPSiteLookupInfo);
		bool flag = default(bool);
		SPWebApplication val = SPWebApplication.Lookup(SPFarm.Local, requestUri, true, ref val2, ref val3, ref flag);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && !SPUtility.IsCurrentUserPolicySiteAuditor(val, (SPUrlZone)((val2 != null) ? ((int)val2.UrlZone) : 0)))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex, false);
			throw ex;
		}
		SPPersistedObject obj = SPFarm.Local.GetObject(databaseId);
		contentDb = (SPContentDatabase)(object)((obj is SPContentDatabase) ? obj : null);
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null || (SPPersistedObject)(object)contentDb == (SPPersistedObject)null || ((SPPersistedObject)val).Id != ((SPPersistedObject)contentDb.WebApplication).Id)
		{
			throw new ArgumentOutOfRangeException("databaseId");
		}
		if (val2 != null)
		{
			urlZone = (SPUrlZone)(int)val2.UrlZone;
		}
		else
		{
			urlZone = (SPUrlZone)0;
		}
	}

	public SoapString GetContent(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage)
	{
		return GetContentInternal(objectType, objectId, SPResourcePath.FromNonCanonicalUrl(folderUrl), itemId, retrieveChildItems, securityOnly, ref lastItemIdOnPage, 100);
	}

	protected SoapString GetContentInternal(ObjectType objectType, string objectId, SPResourcePath folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage, int requestLoad)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		SPList spList = null;
		m_ThrowOriginalExceptionOnGetSPList = true;
		ULS.SendTraceTag(1634563638u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)200, "SiteData.GetContentInternal(objectType={0}, objectId={1}, folderUrl={2}, itemId={3}, retrieveChildItems={4}, securityOnly={5}, lastItemOnPage={6})", new object[7]
		{
			Enum.GetName(typeof(ObjectType), objectType),
			objectId,
			folderUrl,
			itemId,
			retrieveChildItems.ToString(),
			securityOnly.ToString(),
			lastItemIdOnPage
		});
		if (objectType != ObjectType.VirtualServer && objectType != ObjectType.ContentDatabase)
		{
			SPUtility.EnsureAuthentication(base.Web);
		}
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			switch (objectType)
			{
			case ObjectType.VirtualServer:
			{
				SPAlternateUrl val4 = default(SPAlternateUrl);
				ISPSiteLookupInfo hostHeaderSiteInfo = default(ISPSiteLookupInfo);
				bool flag = default(bool);
				SPWebApplication val3 = SPWebApplication.Lookup(SPFarm.Local, SPAlternateUrl.ContextUri, true, ref val4, ref hostHeaderSiteInfo, ref flag);
				if ((SPPersistedObject)(object)val3 != (SPPersistedObject)null && !SPUtility.IsCurrentUserPolicySiteAuditor(val3, (SPUrlZone)((val4 != null) ? ((int)val4.UrlZone) : 0)))
				{
					UnauthorizedAccessException ex = new UnauthorizedAccessException();
					SPGlobal.HandleUnauthorizedAccessException(ex, false);
					throw ex;
				}
				GetVirtualServerXml((XmlTextWriter)(object)val2, val3, val4, hostHeaderSiteInfo, retrieveChildItems);
				break;
			}
			case ObjectType.ContentDatabase:
			{
				CheckPermissisonAndDatabaseId(new Guid(objectId), SPAlternateUrl.ContextUri, out var urlZone, out var contentDb);
				GetContentDatabaseXml((XmlTextWriter)(object)val2, contentDb, retrieveChildItems, urlZone, null);
				break;
			}
			case ObjectType.SiteCollection:
				GetSiteXml((XmlTextWriter)(object)val2, base.Site, retrieveChildItems, null, ignoreSecurityIfInherit: false);
				break;
			case ObjectType.Site:
				GetWebXml((XmlTextWriter)(object)val2, base.Web, retrieveChildItems, ignoreSecurityIfInherit: false);
				break;
			case ObjectType.List:
				base.Web.SetMondoProcHint(512);
				spList = GetSPList(base.Web, objectId, bGetMetaData: true);
				GetListXml((XmlTextWriter)(object)val2, base.Web, spList, ignoreSecurityIfInherit: false);
				break;
			case ObjectType.Folder:
				if (objectId != null && objectId.Length > 0)
				{
					base.Web.SetMondoProcHint(64);
					spList = GetSPList(base.Web, objectId, bGetMetaData: true);
				}
				GetFolderXml((XmlTextWriter)(object)val2, base.Web, spList, folderUrl, securityOnly, ignoreSecurityIfInherit: false, ref lastItemIdOnPage, requestLoad);
				break;
			case ObjectType.ListItem:
				base.Web.SetMondoProcHint(64);
				spList = GetSPList(base.Web, objectId, bGetMetaData: true);
				GetItemXml((XmlTextWriter)(object)val2, base.Web, spList, folderUrl, itemId, securityOnly, ignoreSecurityIfInherit: false);
				break;
			case ObjectType.ListItemAttachments:
				spList = GetSPList(base.Web, objectId, bGetMetaData: false, bGetSecurityData: true);
				GetAttachmentsXml((XmlTextWriter)(object)val2, base.Web, spList, folderUrl, itemId);
				break;
			default:
				throw SPUtility.GetStandardArgumentException("objectType");
			}
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return new SoapString(val);
	}

	public SoapString GetContentEx(int version, string xmlInput)
	{
		ULS.SendTraceTag(542625u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)200, "SiteData.GetContentEx({0}, {1})", new object[2] { version, xmlInput });
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreComments = true;
		ObjectType objectType = ObjectType.VirtualServer;
		string objectId = null;
		SPResourcePath folderUrl = null;
		string itemId = null;
		bool retrieveChildItems = false;
		bool securityOnly = false;
		string lastItemIdOnPage = null;
		int num = 100;
		using (StringReader input = new StringReader(xmlInput))
		{
			using XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType != XmlNodeType.Element)
				{
					continue;
				}
				switch (xmlReader.Name)
				{
				case "ObjectType":
					objectType = (ObjectType)int.Parse(xmlReader.ReadString(), CultureInfo.InvariantCulture);
					break;
				case "ObjectId":
					objectId = xmlReader.ReadString();
					break;
				case "FolderUrl":
					folderUrl = SPResourcePath.FromDecodedUrl(xmlReader.ReadString());
					break;
				case "ItemId":
					itemId = xmlReader.ReadString();
					break;
				case "RetrieveChildItems":
					retrieveChildItems = bool.Parse(xmlReader.ReadString());
					break;
				case "SecurityOnly":
					securityOnly = bool.Parse(xmlReader.ReadString());
					break;
				case "LastItemIdOnPage":
					lastItemIdOnPage = xmlReader.ReadString();
					break;
				case "AllowRichText":
					m_allowRichText = bool.Parse(xmlReader.ReadString());
					break;
				case "RequestLoad":
					num = int.Parse(xmlReader.ReadString(), CultureInfo.InvariantCulture);
					if (num < 0)
					{
						throw SPUtility.GetStandardArgumentException("RequestLoad");
					}
					break;
				case "RemoveInvalidXmlChars":
					m_removeInvalidXmlChars = bool.Parse(xmlReader.ReadString());
					break;
				}
			}
		}
		m_writeLastItemIdOnPageToOutput = true;
		m_schemaVersion = SchemaVersion.O15;
		return GetContentInternal(objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, ref lastItemIdOnPage, num);
	}

	public uint GetSiteUrl(string Url, out string siteUrl, out string siteId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		EnsureUserAuthenticationIfAnonymousDisallowed();
		siteUrl = null;
		siteId = null;
		SPSite val = new SPSite(Url);
		try
		{
			siteUrl = val.Url;
			siteId = val.ID.ToString("B");
			return 0u;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void GetVirtualServerXml(XmlTextWriter w, SPWebApplication spWebApplication, SPAlternateUrl alternateUrl, ISPSiteLookupInfo hostHeaderSiteInfo, bool fEnumerate)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		SPUrlZone val = (SPUrlZone)0;
		w.WriteStartElement(s_VirtualServer);
		w.WriteStartElement(s_Metadata);
		w.WriteAttributeString(s_ID, ((SPPersistedObject)spWebApplication).Id.ToString("B"));
		w.WriteAttributeString(s_Version, ((SPPersistedObject)spWebApplication).Farm.BuildVersion.ToString());
		if (hostHeaderSiteInfo != null)
		{
			if (alternateUrl != null)
			{
				val = alternateUrl.UrlZone;
				w.WriteAttributeString(s_URL, alternateUrl.Uri.ToString());
				w.WriteAttributeString(s_URLZone, SPAlternateUrl.GetZoneName(val));
			}
			else
			{
				w.WriteAttributeString(s_URL, spWebApplication.GetResponseUri((SPUrlZone)0).ToString());
				w.WriteAttributeString(s_URLZone, SPAlternateUrl.GetZoneName((SPUrlZone)0));
			}
			w.WriteAttributeString(s_URLIsHostHeader, hostHeaderSiteInfo.HostHeaderIsSiteName.ToString());
		}
		else if (alternateUrl != null)
		{
			val = alternateUrl.UrlZone;
			w.WriteAttributeString(s_URL, alternateUrl.Uri.ToString());
			w.WriteAttributeString(s_URLZone, SPAlternateUrl.GetZoneName(val));
			w.WriteAttributeString(s_URLIsHostHeader, false.ToString());
		}
		else
		{
			w.WriteAttributeString(s_URL, spWebApplication.GetResponseUri((SPUrlZone)0).ToString());
			w.WriteAttributeString(s_URLZone, SPAlternateUrl.GetZoneName((SPUrlZone)0));
			w.WriteAttributeString(s_URLIsHostHeader, false.ToString());
		}
		w.WriteAttributeString(s_IRMSupportedTypes, SPInformationRightsManagementSettings.SupportedExtensions);
		w.WriteEndElement();
		if (fEnumerate)
		{
			w.WriteStartElement(s_ContentDatabases);
			foreach (SPContentDatabase contentDatabase in spWebApplication.ContentDatabases)
			{
				w.WriteStartElement(s_ContentDatabase);
				w.WriteAttributeString(s_ID, ((SPPersistedObject)contentDatabase).Id.ToString("B"));
				w.WriteEndElement();
			}
			w.WriteEndElement();
			spWebApplication.Policies.GetXmlAcrossZones(w);
		}
		w.WriteStartElement(s_Servers);
		List<Uri> value = null;
		if (spWebApplication.SiteDataServers.TryGetValue(val, out value))
		{
			foreach (Uri item in value)
			{
				w.WriteStartElement(s_Server);
				w.WriteAttributeString(s_URL, item.ToString());
				w.WriteEndElement();
			}
		}
		w.WriteEndElement();
		if (SchemaVersion >= SchemaVersion.O15)
		{
			spWebApplication.AlternateUrls.WriteXml(w, true);
		}
		w.WriteEndElement();
	}

	internal static void GetContentDatabaseXml(XmlTextWriter w, SPContentDatabase contentDb, bool fEnumerate, SPUrlZone urlZone, SPChangeToken changeToken)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		w.WriteStartElement(s_ContentDatabase);
		w.WriteStartElement(s_Metadata);
		w.WriteAttributeString(s_ChangeId, (changeToken != (SPChangeToken)null) ? ((object)changeToken).ToString() : ((object)contentDb.CurrentChangeToken).ToString());
		w.WriteAttributeString(s_ID, ((SPPersistedObject)contentDb).Id.ToString("B"));
		w.WriteEndElement();
		if (fEnumerate)
		{
			w.WriteStartElement(s_Sites);
			bool flag = true;
			string databaseInformation = contentDb.GetDatabaseInformation("ThrowDuringSiteEnumeration");
			if (!string.IsNullOrEmpty(databaseInformation) && databaseInformation.Equals("False", StringComparison.CurrentCultureIgnoreCase))
			{
				flag = false;
			}
			SPSiteQuery val = new SPSiteQuery(contentDb);
			SPSiteInfoCollection val2 = val.Execute();
			if (val2 != null)
			{
				foreach (SPSiteInfo item in val2)
				{
					try
					{
						string path = item.Path;
						string value = item.SiteId.ToString("B");
						w.WriteStartElement(s_Site);
						w.WriteAttributeString(s_URL, path);
						w.WriteAttributeString(s_ID, value);
						w.WriteAttributeString(s_SiteSubscriptionId, item.SiteSubscriptionId.ToString());
						w.WriteEndElement();
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1634563639u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception writing XML in GetContentDatabaseXml for ContentDB {0}. {1}", new object[2]
						{
							((SPPersistedObject)contentDb).Name,
							ex2
						});
						if (flag)
						{
							throw;
						}
					}
				}
			}
			else
			{
				ULS.SendTraceTag(6051666u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "No Sites returned from SiteQuery for ContentDB {0}", new object[1] { ((SPPersistedObject)contentDb).Name });
			}
			w.WriteEndElement();
		}
		w.WriteEndElement();
	}

	internal void GetSiteXml(XmlTextWriter w, SPSite spSite, bool fEnumerate, SPChangeToken changeToken, bool ignoreSecurityIfInherit)
	{
		w.WriteStartElement(s_Site);
		w.WriteStartElement(s_Metadata);
		Guid guid = ((spSite.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(spSite.SiteSubscription.Id) : Guid.Empty);
		w.WriteAttributeString(s_SiteSubscriptionId, guid.ToString());
		DateTime dateTime = DateTimeMax(spSite.LastContentModifiedDate, spSite.LastSecurityModifiedDate);
		w.WriteAttributeString(s_URL, spSite.Url);
		w.WriteAttributeString(s_ID, spSite.ID.ToString("B"));
		w.WriteAttributeString(s_LastModified, dateTime.ToString("u"));
		w.WriteAttributeString(s_ContentDatabaseId, ((SPPersistedObject)spSite.ContentDatabase).Id.ToString("B"));
		w.WriteAttributeString(s_WebApplicationId, ((SPPersistedObject)spSite.WebApplication).Id.ToString("B"));
		w.WriteAttributeString(s_ShareByEmailEnabled, spSite.ShareByEmailEnabled.ToString());
		w.WriteAttributeString(s_DomainList, GetDomainList(spSite));
		if (spSite.RestrictedToRegion.HasValue)
		{
			w.WriteAttributeString(s_RestrictedToRegion, spSite.RestrictedToRegion.Value.ToString());
		}
		w.WriteAttributeString(s_ComplianceAttribute, spSite.ComplianceAttribute);
		if (spSite.HubSiteId != Guid.Empty)
		{
			w.WriteAttributeString(s_DepartmentId, spSite.HubSiteId.ToString("B"));
		}
		if (!string.IsNullOrEmpty(spSite.GeoLocation))
		{
			w.WriteAttributeString(s_GeoLocation, spSite.GeoLocation);
		}
		w.WriteAttributeString(s_CRC, spSite.GetCRC().ToString());
		SPWeb rootWeb = spSite.RootWeb;
		w.WriteAttributeString(s_PortalURL, rootWeb.PortalUrl);
		w.WriteAttributeString(s_UserProfileGUID, ((StringDictionary)(object)spSite.RootWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID"]);
		w.WriteAttributeString(s_RootWebId, spSite.RootWeb.ID.ToString("B"));
		w.WriteAttributeString(s_ChangeId, (changeToken != (SPChangeToken)null) ? ((object)changeToken).ToString() : ((object)spSite.CurrentChangeToken).ToString());
		w.WriteAttributeString(s_SiteTemplate, rootWeb.WebTemplate);
		w.WriteAttributeString(s_SiteTemplateId, rootWeb.WebTemplateId.ToString(CultureInfo.InvariantCulture));
		if (rootWeb.AllProperties != null && rootWeb.AllProperties.ContainsKey(s_GroupId))
		{
			string value = (string)rootWeb.AllProperties[s_GroupId];
			w.WriteAttributeString(s_GroupId, value);
		}
		w.WriteEndElement();
		bool flag = true;
		if (!ignoreSecurityIfInherit)
		{
			if (EnablePagedGroupQueries(rootWeb.Site.ContentDatabase))
			{
				flag = GetPagedSiteGroupsXml(w, rootWeb);
			}
			else
			{
				GetSiteGroupsXml(w, rootWeb);
			}
		}
		if (fEnumerate && flag)
		{
			GetWebXml(w, rootWeb, fEnumerate: true, ignoreSecurityIfInherit);
		}
		w.WriteEndElement();
	}

	private static bool IsClientConnected()
	{
		bool flag = true;
		try
		{
			flag = HttpContext.Current.Response.IsClientConnected;
			if (!flag)
			{
				ULS.SendTraceTag(17301639u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Client disconnected, will return early without further processing.");
			}
		}
		catch (Exception)
		{
		}
		return flag;
	}

	private static bool EnablePagedGroupQueries(SPContentDatabase db)
	{
		return db.SupportsPagedGroupQueries;
	}

	private static bool EnableEmitListItemsInGroupCrawl(SPContentDatabase db)
	{
		if (db.SupportsEmitListItemsInGroupCrawl)
		{
			return !SPKillSwitch.IsActivated(EmitListItemsInGroupCrawlKillSwitchId, "06/24/2017", "EmitListItemsInGroupCrawl");
		}
		return false;
	}

	private static void GetSiteGroupsXml(XmlTextWriter writer, SPWeb spWeb)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		if (spWeb == null || !spWeb.UserIsSiteAuditor)
		{
			throw new UnauthorizedAccessException();
		}
		writer.WriteStartElement(s_Groups);
		SPSqlCommand val = SPStoredProceduresContent.proc_SecGetAllGroupsAndMembershipInfo((Guid?)spWeb.Site.ID);
		try
		{
			using SqlDataReader sqlDataReader = spWeb.Site.SqlSession.ExecuteReader(SPSqlCommand.op_Implicit(val));
			Dictionary<int, GroupProcessingState> dictionary = new Dictionary<int, GroupProcessingState>();
			while (sqlDataReader.Read())
			{
				int num = 0;
				SPGroupInfo val2 = new SPGroupInfo();
				val2.Id = sqlDataReader.GetInt32(num++);
				val2.Name = sqlDataReader.GetString(num++);
				val2.Description = (sqlDataReader.IsDBNull(num) ? string.Empty : sqlDataReader.GetString(num));
				num++;
				val2.OwnerId = sqlDataReader.GetInt32(num++);
				val2.OwnerIsUser = sqlDataReader.GetBoolean(num++);
				dictionary[val2.Id] = new GroupProcessingState(val2);
			}
			sqlDataReader.NextResult();
			int num2 = -1;
			while (sqlDataReader.Read())
			{
				int num3 = 0;
				int @int = sqlDataReader.GetInt32(num3++);
				if (@int < 0 || !dictionary.ContainsKey(@int))
				{
					continue;
				}
				if (@int != num2)
				{
					if (num2 != -1)
					{
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
					writer.WriteStartElement(s_Group);
					GroupProcessingState groupProcessingState = dictionary[@int];
					SPGroupInfo groupInfo = groupProcessingState.GroupInfo;
					SPGroup.WriteGroupXml(writer, groupInfo.Id, groupInfo.Name, groupInfo.Description, groupInfo.OwnerId, groupInfo.OwnerIsUser);
					writer.WriteStartElement("Users");
					groupProcessingState.Processed = true;
				}
				int int2 = sqlDataReader.GetInt32(num3++);
				byte[] array = (byte[])sqlDataReader[num3++];
				string text = sqlDataReader.GetString(num3++);
				string text2 = sqlDataReader.GetString(num3++);
				string text3 = sqlDataReader.GetString(num3++);
				string text4 = sqlDataReader.GetString(num3++);
				bool boolean = sqlDataReader.GetBoolean(num3++);
				bool boolean2 = sqlDataReader.GetBoolean(num3++);
				int int3 = sqlDataReader.GetInt32(num3++);
				string stringSidFromRawSid = SPUser.GetStringSidFromRawSid(text2, array);
				SPUser.WriteUserXml(writer, int2, stringSidFromRawSid, array, text, text2, text3, text4, boolean, boolean2, int3);
				num2 = @int;
			}
			if (num2 != -1)
			{
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			foreach (GroupProcessingState value in dictionary.Values)
			{
				if (!value.Processed)
				{
					writer.WriteStartElement(s_Group);
					SPGroupInfo groupInfo2 = value.GroupInfo;
					SPGroup.WriteGroupXml(writer, groupInfo2.Id, groupInfo2.Name, groupInfo2.Description, groupInfo2.OwnerId, groupInfo2.OwnerIsUser);
					writer.WriteStartElement("Users");
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		writer.WriteEndElement();
	}

	private static bool GetPagedSiteGroupsXml(XmlTextWriter writer, SPWeb spWeb)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (spWeb == null || !spWeb.UserIsSiteAuditor)
		{
			throw new UnauthorizedAccessException();
		}
		writer.WriteStartElement(s_Groups);
		Dictionary<int, GroupProcessingState> dictionary = new Dictionary<int, GroupProcessingState>();
		SPGroupQuery val = new SPGroupQuery(spWeb.Site);
		SPGroupInfoCollection val2 = val.Execute();
		int num = 1;
		foreach (SPGroupInfo item in val2)
		{
			dictionary[item.Id] = new GroupProcessingState(item);
			if (num++ % 500 == 0 && !IsClientConnected())
			{
				return false;
			}
		}
		int num2 = -1;
		SPGroupMembershipQuery val3 = new SPGroupMembershipQuery(spWeb.Site);
		SPGroupMembershipInfoCollection val4 = val3.Execute();
		foreach (SPGroupMembershipInfo item2 in val4)
		{
			if (item2.GroupId < 0 || !dictionary.ContainsKey(item2.GroupId))
			{
				continue;
			}
			if (num++ % 500 == 0 && !IsClientConnected())
			{
				return false;
			}
			if (item2.GroupId != num2)
			{
				if (num2 != -1)
				{
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
				writer.WriteStartElement(s_Group);
				GroupProcessingState groupProcessingState = dictionary[item2.GroupId];
				SPGroupInfo groupInfo = groupProcessingState.GroupInfo;
				SPGroup.WriteGroupXml(writer, groupInfo.Id, groupInfo.Name, groupInfo.Description, groupInfo.OwnerId, groupInfo.OwnerIsUser);
				writer.WriteStartElement("Users");
				groupProcessingState.Processed = true;
			}
			SPUser.WriteUserXml(writer, item2.Id, item2.StrSid, item2.Sid, item2.Name, item2.LoginName, item2.Email, item2.Notes, item2.IsSiteAdmin, item2.IsDomainGroup, item2.Flags);
			num2 = item2.GroupId;
		}
		if (num2 != -1)
		{
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
		foreach (GroupProcessingState value in dictionary.Values)
		{
			if (num++ % 500 == 0 && !IsClientConnected())
			{
				return false;
			}
			if (!value.Processed)
			{
				writer.WriteStartElement(s_Group);
				SPGroupInfo groupInfo2 = value.GroupInfo;
				SPGroup.WriteGroupXml(writer, groupInfo2.Id, groupInfo2.Name, groupInfo2.Description, groupInfo2.OwnerId, groupInfo2.OwnerIsUser);
				writer.WriteStartElement("Users");
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
		return true;
	}

	internal void GetWebXml(XmlTextWriter w, SPWeb spWeb, bool fEnumerate, bool ignoreSecurityIfInherit)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Expected O, but got Unknown
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Expected O, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Invalid comparison between Unknown and I8
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		DateTime lastItemModifiedDate = spWeb.LastItemModifiedDate;
		w.WriteStartElement(s_Web);
		w.WriteStartElement(s_Metadata);
		w.WriteAttributeString(s_URL, spWeb.NonHostHeaderUrl);
		w.WriteAttributeString(s_LastModified, lastItemModifiedDate.ToString("u"));
		w.WriteAttributeString(s_Created, spWeb.Created.ToString("u"));
		w.WriteAttributeString(s_ID, spWeb.ID.ToString("B"));
		w.WriteAttributeString(s_Title, spWeb.Title);
		w.WriteAttributeString(s_Description, spWeb.Description);
		w.WriteAttributeString(s_LogoURL, spWeb.SiteLogoUrl);
		w.WriteAttributeString(s_LogoDescription, spWeb.SiteLogoDescription);
		w.WriteAttributeString(s_Author, GetWebAuthor(spWeb));
		w.WriteAttributeString(s_Language, spWeb.Language.ToString());
		w.WriteAttributeString(s_CRC, GetCRC(spWeb).ToString());
		w.WriteAttributeString(s_NoIndex, spWeb.NoCrawl.ToString());
		SPResourcePath welcomePagePath = spWeb.RootFolder.WelcomePagePath;
		string welcomePage = spWeb.RootFolder.WelcomePage;
		w.WriteAttributeString(s_DefaultHomePage, welcomePage);
		try
		{
			SPFile val = new SPFile(spWeb, welcomePagePath, (byte)0);
			if (val != null)
			{
				w.WriteAttributeString(s_DefaultHomePageScopeId, val.ScopeId.ToString("B"));
			}
			Guid guid = default(Guid);
			int num = default(int);
			spWeb.GetListItemIds(SPUrlUtility.CombineUrl(spWeb.Path, welcomePagePath), ref guid, ref num);
			if (guid != Guid.Empty && num != 0)
			{
				w.WriteAttributeString(s_DefaultHomePageListId, guid.ToString("B"));
				w.WriteAttributeString(s_DefaultHomePageItemId, num.ToString(CultureInfo.InvariantCulture));
			}
		}
		catch
		{
		}
		if (SchemaVersion >= SchemaVersion.O15)
		{
			w.WriteAttributeString(s_WebTemplate, spWeb.WebTemplate);
			w.WriteAttributeString(s_UIVersion, spWeb.UIVersion.ToString(CultureInfo.InvariantCulture));
		}
		bool flag = !(spWeb.Site.WebApplication is SPAdministrationWebApplication) && IsAnonymousEnabledOnAnyZone(spWeb.Site.WebApplication) && SPSecurity.WebConfigAllowsAnonymous;
		if (!IsExternalSecurityWeb(spWeb))
		{
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				bool flag2 = (long)(spWeb.AnonymousPermMask64 & 1) != 0;
				w.WriteAttributeString(s_ExternalSecurity, false.ToString());
				w.WriteAttributeString(s_ScopeID, ((SPSecurableObject)spWeb).RoleAssignments.Id.ToString("B"));
				if (flag)
				{
					w.WriteAttributeString(s_AllowAnonymousAccess, spWeb.AllowAnonymousAccess.ToString(CultureInfo.InvariantCulture));
					w.WriteAttributeString(s_AnonymousViewListItems, flag2.ToString(CultureInfo.InvariantCulture));
					w.WriteAttributeString(s_AnonymousPermMask, ((Enum)spWeb.AnonymousPermMask64).ToString("d"));
				}
				else
				{
					w.WriteAttributeString(s_AllowAnonymousAccess, false.ToString());
					w.WriteAttributeString(s_AnonymousViewListItems, false.ToString());
					w.WriteAttributeString(s_AnonymousPermMask, ((Enum)(SPBasePermissions)0).ToString("d"));
				}
				if (SchemaVersion >= SchemaVersion.O15)
				{
					w.WriteAttributeString(s_AnonymousPermMaskRaw, ((Enum)spWeb.AnonymousPermMask64).ToString("d"));
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		else
		{
			SPBasePermissions val3 = (SPBasePermissions)135201;
			IExternalSecurityWeb externalSecurityWeb = GetExternalSecurityWeb(spWeb);
			w.WriteAttributeString(s_ExternalSecurity, true.ToString());
			if (flag)
			{
				w.WriteAttributeString(s_AllowAnonymousAccess, externalSecurityWeb.GetAnonymousState().ToString());
				w.WriteAttributeString(s_AnonymousViewListItems, true.ToString());
				w.WriteAttributeString(s_AnonymousPermMask, ((Enum)val3).ToString("d"));
			}
			else
			{
				w.WriteAttributeString(s_AllowAnonymousAccess, false.ToString());
				w.WriteAttributeString(s_AnonymousViewListItems, false.ToString());
				w.WriteAttributeString(s_AnonymousPermMask, ((Enum)(SPBasePermissions)0).ToString("d"));
			}
		}
		WriteIndexedProperties(w, spWeb.IndexedPropertyKeys, spWeb.AllProperties);
		w.WriteEndElement();
		SuppressAccessDeniedRedirectInScope val4 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (!ignoreSecurityIfInherit || ((SPSecurableObject)spWeb).HasUniqueRoleAssignments)
			{
				WriteWebUsersXml(w, spWeb);
				w.WriteStartElement(s_ACL);
				if (!IsExternalSecurityWeb(spWeb))
				{
					((SPSecurableObject)spWeb).RoleAssignments.GetXml(w, (GetXmlFlags)1);
				}
				else
				{
					IExternalSecurityWeb externalSecurityWeb2 = GetExternalSecurityWeb(spWeb);
					w.WriteRaw(externalSecurityWeb2.GetPermission());
				}
				w.WriteEndElement();
			}
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		w.WriteStartElement(s_Webs);
		if (fEnumerate)
		{
			foreach (SPWeb item in (SPBaseCollection)spWeb.Webs)
			{
				SPWeb val5 = item;
				try
				{
					string nonHostHeaderUrl = val5.NonHostHeaderUrl;
					string value = val5.ID.ToString("B");
					w.WriteStartElement(s_Web);
					w.WriteAttributeString(s_URL, nonHostHeaderUrl);
					w.WriteAttributeString(s_ID, value);
					w.WriteAttributeString(s_LastModified, lastItemModifiedDate.ToString("u"));
					w.WriteEndElement();
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1634563640u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception writing subweb XML in GetWebXml for Web {0}. {1}", new object[2] { spWeb.Url, ex2 });
				}
				finally
				{
					if (val5 != null)
					{
						val5.Close();
					}
				}
			}
		}
		w.WriteEndElement();
		w.WriteStartElement(s_Lists);
		if (fEnumerate)
		{
			foreach (SPList item2 in (SPBaseCollection)spWeb.Lists)
			{
				SPList val6 = item2;
				try
				{
					if (!val6.Hidden)
					{
						string value2 = val6.ID.ToString("B");
						string value3 = val6.LastItemModifiedDate.ToString("u");
						string value4 = ((val6.DefaultViewUrl == null) ? val6.RootFolderUrl : val6.DefaultViewUrl);
						w.WriteStartElement(s_List);
						w.WriteAttributeString(s_ID, value2);
						w.WriteAttributeString(s_LastModified, value3);
						w.WriteAttributeString(s_DefaultViewUrl, value4);
						w.WriteEndElement();
					}
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(1634563641u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception writing list XML in GetWebXml for Web {0}. {1}", new object[2] { spWeb.Url, ex4 });
				}
			}
		}
		w.WriteEndElement();
		if (fEnumerate)
		{
			EnumerateFPFolderXml(w, spWeb, SPResourcePath.EmptyPath);
		}
		w.WriteEndElement();
	}

	private static void WriteWebUsersXml(XmlTextWriter w, SPWeb spWeb)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		w.WriteStartElement(s_Users);
		foreach (SPUser item in (SPBaseCollection)spWeb.SiteAdministrators)
		{
			SPUser val = item;
			val.GetXml(w, true);
		}
		foreach (SPUser item2 in (SPBaseCollection)spWeb.Users)
		{
			SPUser val2 = item2;
			if (!val2.IsSiteAdmin)
			{
				val2.GetXml(w, true);
			}
		}
		w.WriteEndElement();
	}

	internal void GetListXml(XmlTextWriter w, SPWeb spWeb, SPList spList, bool ignoreSecurityIfInherit)
	{
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I8
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I8
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0597: Expected O, but got Unknown
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Invalid comparison between Unknown and I4
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected O, but got Unknown
		w.WriteStartElement(s_List);
		w.WriteStartElement(s_Metadata);
		bool flag = false;
		bool flag2 = true;
		SPBasePermissions val;
		if (!IsExternalSecurityWeb(spWeb))
		{
			flag = (long)spList.AnonymousPermMask64 != 0;
			flag2 = (long)(spList.AnonymousPermMask64 & 1) != 0;
			val = spList.AnonymousPermMask64;
		}
		else
		{
			IExternalSecurityWeb externalSecurityWeb = GetExternalSecurityWeb(spWeb);
			flag = externalSecurityWeb.GetAnonymousState();
			flag2 = true;
			val = (SPBasePermissions)135201;
		}
		w.WriteAttributeString(s_ID, spList.ID.ToString("B"));
		w.WriteAttributeString(s_LastModified, spList.LastItemModifiedDate.ToString("u", CultureInfo.InvariantCulture));
		w.WriteAttributeString(s_Title, spList.Title);
		bool flag3 = !(spWeb.Site.WebApplication is SPAdministrationWebApplication) && IsAnonymousEnabledOnAnyZone(spWeb.Site.WebApplication) && SPSecurity.WebConfigAllowsAnonymous;
		w.WriteAttributeString(s_DefaultTitle, (!spList.HasUpdatedTitle).ToString());
		w.WriteAttributeString(s_Description, spList.Description);
		w.WriteAttributeString(s_BaseType, ((object)spList.BaseType).ToString());
		w.WriteAttributeString(s_BaseTemplate, ((object)spList.BaseTemplate).ToString());
		w.WriteAttributeString(s_DefaultViewUrl, (spList.DefaultViewUrl == null) ? spList.RootFolderUrl : spList.DefaultViewUrl);
		w.WriteAttributeString(s_DefaultViewItemUrl, GetDefaultViewItemUrl(spList));
		w.WriteAttributeString(s_RootFolder, spList.RootFolder.Url);
		w.WriteAttributeString(s_Author, GetListAuthor(spList));
		w.WriteAttributeString(s_ItemCount, spList.ItemCount.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString(s_ReadSecurity, spList.ReadSecurity.ToString(CultureInfo.InvariantCulture));
		if (flag3)
		{
			w.WriteAttributeString(s_AllowAnonymousAccess, flag.ToString());
			w.WriteAttributeString(s_AnonymousViewListItems, flag2.ToString());
			w.WriteAttributeString(s_AnonymousPermMask, ((Enum)val).ToString("d"));
		}
		else
		{
			w.WriteAttributeString(s_AllowAnonymousAccess, false.ToString());
			w.WriteAttributeString(s_AnonymousViewListItems, false.ToString());
			w.WriteAttributeString(s_AnonymousPermMask, ((Enum)(SPBasePermissions)0).ToString("d"));
		}
		if (SchemaVersion >= SchemaVersion.O15)
		{
			w.WriteAttributeString(s_AnonymousPermMaskRaw, ((Enum)spList.AnonymousPermMask64).ToString("d"));
		}
		w.WriteAttributeString(s_CRC, GetCRC(spList).ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString(s_NoIndex, spList.NoCrawl.ToString());
		w.WriteAttributeString(s_UseFormsForDisplay, spList.UseFormsForDisplay.ToString());
		if (spWeb.UIVersion >= 15)
		{
			w.WriteAttributeString(s_CrawlNonDefaultViews, spList.CrawlNonDefaultViews.ToString());
		}
		if (!IsExternalSecurityWeb(spWeb))
		{
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				w.WriteAttributeString(s_ScopeID, ((SPSecurableObject)spList).RoleAssignments.Id.ToString("B"));
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		if (spList.IrmEnabled && !spList.IrmExpire)
		{
			w.WriteAttributeString(s_IsIRMProtected, true.ToString());
			w.WriteAttributeString(s_IRMPolicyTitle, spList.InformationRightsManagementSettings.PolicyTitle);
		}
		WriteIndexedProperties(w, spList.IndexedRootFolderPropertyKeys, spList.RootFolder.Properties);
		w.WriteEndElement();
		if (SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(" ");
		}
		SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (!ignoreSecurityIfInherit || (((SPSecurableObject)spList).HasUniqueRoleAssignments && spList.RootFolder.ParentFolder != null && spList.RootFolder.ParentFolder.ParentListId != spList.ID))
			{
				w.WriteStartElement(s_ACL);
				if (!IsExternalSecurityWeb(spWeb))
				{
					((SPSecurableObject)spList).RoleAssignments.GetXml(w, (GetXmlFlags)1);
				}
				w.WriteEndElement();
				if (SchemaVersion == SchemaVersion.O12)
				{
					w.WriteRaw(" ");
				}
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		w.WriteStartElement(s_Views);
		foreach (SPView item in (SPBaseCollection)spList.Views)
		{
			SPView val4 = item;
			try
			{
				if (!IsViewExcluded(val4))
				{
					string url = val4.Url;
					string value = val4.ID.ToString("B");
					string title = val4.Title;
					bool allowedInRootOfList = val4.AllowedInRootOfList;
					w.WriteStartElement(s_View);
					w.WriteAttributeString(s_URL, url);
					w.WriteAttributeString(s_ID, value);
					w.WriteAttributeString(s_Title, title);
					w.WriteAttributeString(s_AllowedInRoot, allowedInRootOfList.ToString());
					w.WriteEndElement();
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1634563888u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception writing view XML in GetListXml for list ID={0}. {1}", new object[2]
				{
					spList.ID.ToString("B"),
					ex2
				});
			}
		}
		w.WriteEndElement();
		if (SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(" ");
		}
		w.WriteStartElement(s_Schema);
		foreach (SPField item2 in (SPBaseCollection)spList.Fields)
		{
			SPField val5 = item2;
			bool flag4 = (int)spList.BaseType == 4 && !val5.FromBaseType;
			if ((val5.Hidden || val5.NoCrawl) && !(val5.InternalName == "AccessPolicy"))
			{
				continue;
			}
			w.WriteStartElement(s_Field);
			w.WriteAttributeString(s_Name, val5.InternalName);
			w.WriteAttributeString(s_Title, val5.Title);
			w.WriteAttributeString(s_ID, val5.Id.ToString("N"));
			w.WriteAttributeString(s_SourceId, val5.SourceId);
			w.WriteAttributeString(s_Indexed, val5.Indexed.ToString());
			if ((int)val5.Type == 0)
			{
				try
				{
					w.WriteAttributeString(s_Type, val5.FieldTypeDefinition.BaseRenderingTypeName);
					w.WriteAttributeString(s_TypeAsString, val5.TypeAsString);
				}
				catch
				{
					w.WriteAttributeString(s_Type, ((object)val5.Type).ToString());
				}
			}
			else
			{
				w.WriteAttributeString(s_Type, ((object)val5.Type).ToString());
				w.WriteAttributeString(s_IsSurveyQuestion, flag4.ToString());
			}
			if (SchemaVersion >= SchemaVersion.O15)
			{
				SPFieldMultiLineText val6 = (SPFieldMultiLineText)(object)((val5 is SPFieldMultiLineText) ? val5 : null);
				if (val6 != null && val6.RichText)
				{
					w.WriteAttributeString(s_IsRichText, true.ToString());
				}
				w.WriteAttributeString(s_IsMultiValued, val5.IsMultiValued.ToString());
			}
			w.WriteEndElement();
		}
		w.WriteEndElement();
		if (SchemaVersion == SchemaVersion.O12)
		{
			w.WriteRaw(" ");
		}
		w.WriteEndElement();
	}

	internal void GetFolderXml(XmlTextWriter w, SPWeb spWeb, SPList spList, SPResourcePath folderUrl, bool securityOnly, bool ignoreSecurityIfInherit, ref string lastItemIdOnPage, int requestLoad)
	{
		if (spList != null)
		{
			SPFolder spFolder = ((SPResourcePath.EmptyPath == folderUrl) ? spList.RootFolder : spWeb.GetFolder(SPUrlUtility.CombineUrl(spList.RootFolder.Path, folderUrl)));
			EnumerateListFolderXml(w, spList, spFolder, securityOnly, ignoreSecurityIfInherit, ref lastItemIdOnPage, requestLoad);
		}
		else
		{
			EnumerateFPFolderXml(w, spWeb, folderUrl);
		}
	}

	internal void EnumerateListFolderXml(XmlTextWriter w, SPList spList, SPFolder spFolder, bool securityOnly, bool ignoreSecurityIfInherit, ref string lastItemIdOnPage, int requestLoad)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		w.WriteStartElement(s_Folder);
		w.WriteStartElement(s_Metadata);
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (!ignoreSecurityIfInherit || ((SPSecurableObject)spFolder.Item).HasUniqueRoleAssignments)
			{
				w.WriteStartElement(s_Scope.ToLowerInvariant());
				if (!IsExternalSecurityWeb(spList.ParentWeb))
				{
					w.WriteAttributeString(s_ID.ToLowerInvariant(), ((SPSecurableObject)spList).RoleAssignments.Id.ToString("B"));
					((SPSecurableObject)spList).RoleAssignments.GetXml(w, (GetXmlFlags)1);
				}
				w.WriteEndElement();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		w.WriteEndElement();
		int result;
		bool flag = int.TryParse(lastItemIdOnPage, out result);
		StringBuilder stringBuilder = new StringBuilder();
		if (flag)
		{
			if (lastItemIdOnPage != null && lastItemIdOnPage.Length > 0)
			{
				stringBuilder.Append("<Where><Gt><FieldRef Name=\"ID\"/><Value Type=\"Counter\">");
				stringBuilder.Append(lastItemIdOnPage);
				stringBuilder.Append("</Value></Gt></Where>");
			}
			stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>");
		}
		else
		{
			stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"FileLeafRef\" /></OrderBy>");
		}
		uint num = ComputeRowLimit(spList, 4000u, requestLoad);
		SPQuery val2 = new SPQuery();
		val2.ViewFields = string.Empty;
		if (securityOnly)
		{
			val2.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
		}
		val2.Query = stringBuilder.ToString();
		val2.ListItemCollectionPosition = new SPListItemCollectionPosition(lastItemIdOnPage);
		val2.RowLimit = num;
		val2.Folder = spFolder;
		val2.DatesInUtc = true;
		val2.IncludeAllUserPermissions = true;
		val2.QueryThrottleMode = (SPQueryThrottleOption)1;
		val2.QueryOpt = (SPQueryOpt)68;
		if (SPMeeting.IsMeetingWorkspaceWeb(spList.ParentWeb))
		{
			val2.MeetingInstanceId = -1;
		}
		if (SchemaVersion >= SchemaVersion.O15)
		{
			val2.ExpandUserField = true;
		}
		SPListItemCollection items = spList.GetItems(val2);
		XmlHelperFlags val3 = (XmlHelperFlags)3648;
		val3 = XmlHelperFlagsExtensions.SetFlag(val3, (XmlHelperFlags)32, SchemaVersion >= SchemaVersion.O15 || m_allowRichText);
		val3 = XmlHelperFlagsExtensions.SetFlag(val3, (XmlHelperFlags)128, m_removeInvalidXmlChars);
		SPChunkedStringBuffer xmlInternal = items.GetXmlInternal((Hashtable)null, val3);
		try
		{
			xmlInternal.WriteRaw((XmlWriter)w);
		}
		finally
		{
			((IDisposable)xmlInternal)?.Dispose();
		}
		if (((SPBaseCollection)items).Count < num)
		{
			lastItemIdOnPage = null;
		}
		else if (flag)
		{
			lastItemIdOnPage = ((SPItem)items[((SPBaseCollection)items).Count - 1]).ID.ToString(CultureInfo.InvariantCulture);
		}
		else if (items.ListItemCollectionPosition != null)
		{
			lastItemIdOnPage = items.ListItemCollectionPosition.PagingInfo;
		}
		else
		{
			lastItemIdOnPage = null;
		}
		if (m_writeLastItemIdOnPageToOutput)
		{
			w.WriteElementString(s_LastItemIdOnPage, string.IsNullOrEmpty(lastItemIdOnPage) ? "" : lastItemIdOnPage);
		}
		w.WriteEndElement();
	}

	internal static Hashtable GetListRootsFromWeb(SPWeb web)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		Hashtable hashtable = new Hashtable();
		try
		{
			SPListCollection lists = web.Lists;
			lists.IncludeRootFolder = true;
			foreach (SPList item in (SPBaseCollection)lists)
			{
				SPList val = item;
				if (!hashtable.Contains(val.RootFolder.Url))
				{
					hashtable.Add(val.RootFolder.Url, 0);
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

	internal static void EnumerateFPFolderXml(XmlTextWriter w, SPWeb spWeb, SPResourcePath folderUrl)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		w.WriteStartElement(s_FPFolder);
		Hashtable listRootsFromWeb = GetListRootsFromWeb(spWeb);
		SPFolderCollection val;
		SPFileCollection files;
		if (folderUrl == SPResourcePath.EmptyPath)
		{
			val = spWeb.Folders;
			files = spWeb.Files;
		}
		else
		{
			SPFolder folder = spWeb.GetFolder(folderUrl);
			val = folder.SubFolders;
			files = folder.Files;
		}
		DateTime lastItemModifiedDate = spWeb.LastItemModifiedDate;
		w.WriteStartElement(s_Folders);
		foreach (SPFolder item in (SPBaseCollection)val)
		{
			SPFolder val2 = item;
			if (!listRootsFromWeb.Contains(val2.Url) && !IsFolderExcluded(val2))
			{
				w.WriteStartElement(s_Folder);
				w.WriteAttributeString(s_URL, val2.Url);
				w.WriteAttributeString(s_ID, val2.UniqueId.ToString("B"));
				w.WriteAttributeString(s_LastModified, lastItemModifiedDate.ToString("u"));
				w.WriteEndElement();
			}
		}
		w.WriteEndElement();
		w.WriteStartElement(s_Files);
		foreach (SPFile item2 in (SPBaseCollection)files)
		{
			SPFile val3 = item2;
			w.WriteStartElement(s_File);
			w.WriteAttributeString(s_URL, val3.Url);
			w.WriteAttributeString(s_ID, val3.UniqueId.ToString("B"));
			w.WriteAttributeString(s_LastModified, lastItemModifiedDate.ToString("u"));
			w.WriteEndElement();
		}
		w.WriteEndElement();
		w.WriteEndElement();
	}

	internal void GetItemXml(XmlTextWriter w, SPWeb spWeb, SPList spList, SPResourcePath folderUrl, string itemID, bool securityOnly, bool ignoreSecurityIfInherit)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		w.WriteStartElement(s_Item);
		SPFolder folder = ((SPResourcePath.EmptyPath == folderUrl) ? spList.RootFolder : spWeb.GetFolder(SPUrlUtility.CombineUrl(spList.RootFolder.Path, folderUrl)));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Counter\">");
		stringBuilder.Append(itemID);
		stringBuilder.Append("</Value></Eq></Where>");
		SPQuery val = new SPQuery();
		val.ViewFields = string.Empty;
		if (securityOnly)
		{
			val.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
		}
		val.Query = stringBuilder.ToString();
		val.RowLimit = 1u;
		val.Folder = folder;
		val.DatesInUtc = true;
		val.IncludeAllUserPermissions = true;
		val.SingleItemId = int.Parse(itemID, CultureInfo.InvariantCulture);
		val.QueryThrottleMode = (SPQueryThrottleOption)1;
		val.QueryOpt = (SPQueryOpt)66;
		if (SchemaVersion >= SchemaVersion.O15)
		{
			val.ExpandUserField = true;
		}
		SPListItemCollection items = spList.GetItems(val);
		w.WriteStartElement(s_Metadata);
		w.WriteStartElement(s_Scope.ToLower(CultureInfo.InvariantCulture));
		bool flag = false;
		SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (((SPBaseCollection)items).Count > 0 && (!ignoreSecurityIfInherit || ((SPSecurableObject)items[0]).HasUniqueRoleAssignments) && !IsExternalSecurityWeb(spWeb))
			{
				SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)items[0]).RoleAssignments;
				w.WriteAttributeString(s_ID.ToLowerInvariant(), roleAssignments.Id.ToString("B"));
				roleAssignments.GetXml(w, (GetXmlFlags)1);
				flag = true;
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (!flag)
		{
			w.WriteAttributeString(s_ID.ToLower(CultureInfo.InvariantCulture), string.Empty);
		}
		w.WriteEndElement();
		w.WriteEndElement();
		XmlHelperFlags val3 = (XmlHelperFlags)3648;
		val3 = XmlHelperFlagsExtensions.SetFlag(val3, (XmlHelperFlags)32, SchemaVersion >= SchemaVersion.O15 || m_allowRichText);
		val3 = XmlHelperFlagsExtensions.SetFlag(val3, (XmlHelperFlags)128, m_removeInvalidXmlChars);
		SPChunkedStringBuffer xmlInternal = items.GetXmlInternal((Hashtable)null, val3);
		try
		{
			xmlInternal.WriteRaw((XmlWriter)w);
		}
		finally
		{
			((IDisposable)xmlInternal)?.Dispose();
		}
		w.WriteEndElement();
	}

	internal static void GetAttachmentsXml(XmlTextWriter w, SPWeb spWeb, SPList spList, SPResourcePath folderUrl, string itemID)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		w.WriteStartElement("Item");
		SPFolder folder = ((SPResourcePath.EmptyPath == folderUrl) ? spList.RootFolder : spWeb.GetFolder(SPUrlUtility.CombineUrl(spList.RootFolder.Path, folderUrl)));
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq><FieldRef Name=\"ID\"/><Value Type=\"Counter\">");
		stringBuilder.Append(itemID);
		stringBuilder.Append("</Value></Eq></Where>");
		SPQuery val = new SPQuery();
		val.ViewFields = string.Empty;
		val.Query = stringBuilder.ToString();
		val.RowLimit = 1u;
		val.Folder = folder;
		val.DatesInUtc = true;
		val.SingleItemId = int.Parse(itemID);
		val.QueryThrottleMode = (SPQueryThrottleOption)1;
		val.QueryOpt = (SPQueryOpt)66;
		SPListItemCollection items = spList.GetItems(val);
		SPListItem val2 = items[0];
		w.WriteAttributeString(s_Count, val2.Attachments.Count.ToString());
		for (int i = 0; i < val2.Attachments.Count; i++)
		{
			w.WriteStartElement(s_Attachment);
			w.WriteAttributeString(s_URL, val2.Attachments.UrlPrefix + val2.Attachments[i]);
			w.WriteEndElement();
		}
		w.WriteEndElement();
	}

	private static DateTime DateTimeMax(DateTime dt1, DateTime dt2)
	{
		if (!(dt1 > dt2))
		{
			return dt2;
		}
		return dt1;
	}

	private static string GetWebAuthor(SPWeb spWeb)
	{
		try
		{
			return ((SPPrincipal)spWeb.Author).Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string GetListAuthor(SPList spList)
	{
		try
		{
			return ((SPPrincipal)spList.Author).Name;
		}
		catch
		{
			return string.Empty;
		}
	}

	internal static bool IsListExcluded(SPList spList)
	{
		return spList.Hidden;
	}

	internal static bool IsViewExcluded(SPView spView)
	{
		if (!spView.PersonalView)
		{
			return spView.Hidden;
		}
		return true;
	}

	internal static bool IsFolderExcluded(SPFolder folder)
	{
		if (!folder.Name.StartsWith("_", StringComparison.CurrentCulture) && !folder.Name.StartsWith("images", StringComparison.CurrentCulture))
		{
			return 0 == string.Compare(folder.Name, "m", StringComparison.CurrentCulture);
		}
		return true;
	}

	internal static string GetDefaultViewItemUrl(SPList spList)
	{
		string text = spList.DefaultDisplayFormUrl;
		if (string.IsNullOrEmpty(text))
		{
			text = string.Empty;
		}
		return text;
	}

	public SoapString GetChangesEx(int version, string xmlInput)
	{
		ULS.SendTraceTag(1635150128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)200, "SiteData.GetChangesEx({0}, {1})", new object[2] { version, xmlInput });
		m_schemaVersion = SchemaVersion.O14;
		if (version == 2)
		{
			m_schemaVersion = SchemaVersion.O15;
		}
		return HandleChangesEx(xmlInput);
	}

	internal SoapString HandleChangesEx(string xmlInput)
	{
		ObjectType objectType = ObjectType.VirtualServer;
		string contentDatabaseId = null;
		string startChangeId = null;
		string endChangeId = null;
		long num = 500L;
		bool ignoreSecurityIfInherit = false;
		int num2 = -1;
		int num3 = int.MaxValue;
		GetMetadata = true;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreComments = true;
		using (StringReader input = new StringReader(xmlInput))
		{
			using XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType != XmlNodeType.Element)
				{
					continue;
				}
				switch (xmlReader.Name)
				{
				case "IgnoreSecurityIfInherit":
					ignoreSecurityIfInherit = bool.Parse(xmlReader.ReadString());
					break;
				case "ObjectType":
					objectType = (ObjectType)int.Parse(xmlReader.ReadString(), CultureInfo.InvariantCulture);
					break;
				case "ContentDatabaseId":
					contentDatabaseId = xmlReader.ReadString();
					break;
				case "StartChangeId":
					startChangeId = xmlReader.ReadString();
					break;
				case "EndChangeId":
					endChangeId = xmlReader.ReadString();
					break;
				case "GetMetadata":
					GetMetadata = bool.Parse(xmlReader.ReadString());
					break;
				case "RequestLoad":
					num2 = int.Parse(xmlReader.ReadString(), CultureInfo.InvariantCulture);
					if (num2 < 0)
					{
						throw SPUtility.GetStandardArgumentException("RequestLoad");
					}
					num = (int)((double)num * ((double)num2 / 100.0));
					break;
				case "RemoveInvalidXmlChars":
					m_removeInvalidXmlChars = bool.Parse(xmlReader.ReadString());
					break;
				case "MaxItemSizeInKB":
					num3 = int.Parse(xmlReader.ReadString(), CultureInfo.InvariantCulture);
					if (num3 < 0)
					{
						throw SPUtility.GetStandardArgumentException("MaxItemSizeInKB");
					}
					break;
				}
			}
		}
		bool moreChanges;
		SoapString changes = GetChanges(objectType, contentDatabaseId, ref startChangeId, ref endChangeId, num, 50u, ignoreSecurityIfInherit, num3, out moreChanges);
		changes.Insert(0, "<GetChangesResult>");
		changes.Append("<MoreChanges>" + moreChanges + "</MoreChanges>");
		changes.Append("<StartChangeId>" + startChangeId + "</StartChangeId>");
		changes.Append("<EndChangeId>" + endChangeId + "</EndChangeId>");
		changes.Append("</GetChangesResult>");
		return changes;
	}

	public SoapString GetChanges(ObjectType objectType, string contentDatabaseId, ref string startChangeId, ref string endChangeId, int Timeout, out bool moreChanges)
	{
		if (Timeout < 0)
		{
			throw SPUtility.GetStandardArgumentException("Timeout");
		}
		m_schemaVersion = SchemaVersion.O12;
		return GetChanges(objectType, contentDatabaseId, ref startChangeId, ref endChangeId, (int)((double)Timeout / 30000.0 * 500.0), 50u, ignoreSecurityIfInherit: false, int.MaxValue, out moreChanges);
	}

	internal SoapString GetChanges(ObjectType objectType, string contentDatabaseId, ref string startChangeId, ref string endChangeId, long maxChangesToFetch, uint maxSPRequests, bool ignoreSecurityIfInherit, int maxItemSizeInKB, out bool moreChanges)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		moreChanges = true;
		CChange cChange = null;
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		ULS.SendTraceTag(963340853u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "GetChanges: objectType={0}, contentDbId={1}, startChange={2}, endChange={3}; MaxChanges={4}, MaxSPRequests={5}, MaxItemSizeInKB={6}", new object[7]
		{
			objectType.ToString(),
			contentDatabaseId,
			startChangeId,
			endChangeId,
			maxChangesToFetch,
			maxSPRequests,
			maxItemSizeInKB
		});
		try
		{
			if (objectType == ObjectType.ContentDatabase)
			{
				CheckPermissisonAndDatabaseId(new Guid(contentDatabaseId), SPAlternateUrl.ContextUri, out var urlZone, out var contentDb);
				cChange = new CContentDatabaseChange(contentDb, urlZone, this);
			}
			else
			{
				CContentDatabaseChange parentChange = new CContentDatabaseChange(base.Site.ContentDatabase, base.Site.Zone, this);
				cChange = new CSiteChange(parentChange, base.Site.ID.ToString("B"), fDeleteEvent: false, null, base.Site.Zone);
				if ((cChange as CSiteChange).Site == null)
				{
					Send404();
				}
			}
			SPChangeToken spChangeToken_Start = new SPChangeToken(startChangeId);
			SPChangeToken val2 = (SPChangeToken)((endChangeId == null || endChangeId.Trim().Length == 0) ? ((object)cChange.CurrentChangeToken) : ((object)new SPChangeToken(endChangeId)));
			cChange.IgnoreSecurityIfInherit = ignoreSecurityIfInherit;
			if (spChangeToken_Start != val2 && maxChangesToFetch > 0 && maxSPRequests != 0)
			{
				GetChangesInternal(cChange, maxChangesToFetch, maxSPRequests, maxItemSizeInKB, ref spChangeToken_Start, val2);
			}
			moreChanges = spChangeToken_Start != val2;
			startChangeId = ((object)spChangeToken_Start).ToString();
			endChangeId = ((object)val2).ToString();
			SPXmlTextWriter val3 = new SPXmlTextWriter(val);
			try
			{
				cChange.WriteChanges((XmlTextWriter)(object)val3);
				((XmlWriter)(object)val3).Flush();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			if (cChange is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return new SoapString(val);
	}

	private void GetChangesInternal(CChange change, long maxChangesToFetch, uint maxSPRequests, int maxItemSizeInKB, ref SPChangeToken spChangeToken_Start, SPChangeToken spChangeToken_End)
	{
		SPChangeCollection changes = change.GetChanges(spChangeToken_Start, spChangeToken_End, maxChangesToFetch);
		if (((SPBaseCollection)changes).Count > 0)
		{
			ProcessChanges(change, changes, maxSPRequests, maxItemSizeInKB, out spChangeToken_Start);
		}
		else
		{
			spChangeToken_Start = spChangeToken_End;
		}
	}

	private void ProcessChanges(CChange change, SPChangeCollection spChangeCollection, uint maxSPRequests, int maxItemSizeInKB, out SPChangeToken spLastChangeToken)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Invalid comparison between Unknown and I4
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Invalid comparison between Unknown and I4
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Expected O, but got Unknown
		//IL_0713: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Invalid comparison between Unknown and I4
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Expected O, but got Unknown
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Invalid comparison between Unknown and I4
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Invalid comparison between Unknown and I4
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Expected O, but got Unknown
		//IL_0983: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Invalid comparison between Unknown and I4
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Invalid comparison between Unknown and I4
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Expected O, but got Unknown
		//IL_0ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Invalid comparison between Unknown and I4
		//IL_0ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed4: Expected O, but got Unknown
		//IL_0ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Invalid comparison between Unknown and I4
		//IL_1036: Unknown result type (might be due to invalid IL or missing references)
		//IL_103d: Expected O, but got Unknown
		//IL_105a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Invalid comparison between Unknown and I4
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d3: Expected O, but got Unknown
		//IL_11f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7d: Invalid comparison between Unknown and I4
		//IL_08b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Invalid comparison between Unknown and I4
		//IL_0f8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f92: Invalid comparison between Unknown and I4
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Invalid comparison between Unknown and I4
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fb: Invalid comparison between Unknown and I4
		//IL_0fa5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fab: Invalid comparison between Unknown and I4
		//IL_0a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Invalid comparison between Unknown and I4
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_110e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1114: Invalid comparison between Unknown and I4
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Invalid comparison between Unknown and I4
		//IL_1147: Unknown result type (might be due to invalid IL or missing references)
		//IL_114d: Invalid comparison between Unknown and I4
		//IL_1015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe8: Invalid comparison between Unknown and I4
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c36: Invalid comparison between Unknown and I4
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Expected O, but got Unknown
		//IL_11ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Invalid comparison between Unknown and I4
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Invalid comparison between Unknown and I4
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Invalid comparison between Unknown and I4
		//IL_0cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Invalid comparison between Unknown and I4
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Expected O, but got Unknown
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1409: Unknown result type (might be due to invalid IL or missing references)
		//IL_1414: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_141e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1425: Invalid comparison between Unknown and I8
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		spLastChangeToken = null;
		Dictionary<string, Dictionary<int, CChange>> itemIdsForLists = GetItemIdsForLists(spChangeCollection);
		change.RefreshCache(itemIdsForLists);
		Dictionary<string, Tuple<List<ScopeInfo2>, bool>> dictionary = new Dictionary<string, Tuple<List<ScopeInfo2>, bool>>();
		for (int i = 0; i < ((SPBaseCollection)spChangeCollection).Count; i++)
		{
			if (spLastChangeToken != (SPChangeToken)null && SPRequestManager.ActiveSPRequestsInThread > maxSPRequests)
			{
				ULS.SendTraceTag(1667642488u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Reached SPRequest limit {0} at change token {1} after {2} changes.", new object[3] { maxSPRequests, spLastChangeToken, i });
				break;
			}
			SPChange val = spChangeCollection[i];
			CSiteChange cSiteChange = null;
			CContentDatabaseChange cContentDatabaseChange = null;
			try
			{
				cContentDatabaseChange = change as CContentDatabaseChange;
				cSiteChange = ((cContentDatabaseChange == null) ? (change as CSiteChange) : cContentDatabaseChange.GetSite(val.SiteId.ToString("B"), val is SPChangeSite && (int)val.ChangeType == 3));
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(963340856u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception processing Change {0}. Exception: {1}", new object[2]
				{
					((object)val).GetType(),
					ex2
				});
				continue;
			}
			spLastChangeToken = val.ChangeToken;
			SPChangeMessage sPChangeMessage = new SPChangeMessage(val);
			try
			{
				CItemChange item2;
				CFPChange fPChange;
				if (val is SPChangeSite)
				{
					SPChangeSite val2 = (SPChangeSite)val;
					ULS.SendTraceTag(963340857u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Site Change; ChangeType = {0}, ID = {1}", new object[2]
					{
						val.ChangeType,
						((SPChange)val2).SiteId.ToString("B")
					});
					if (cSiteChange.Site != null || (int)val.ChangeType == 3)
					{
						cSiteChange.ProcessChange(val.ChangeType, val.Time, val2.IsDeletedForMigration);
						goto IL_14eb;
					}
				}
				else
				{
					if (val is SPChangeUser)
					{
						SPChangeUser val3 = (SPChangeUser)val;
						ULS.SendTraceTag(963340897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "User Change; ChangeType = {0}, ID = {1}", new object[2]
						{
							val.ChangeType,
							((SPChange)val3).SiteId.ToString("B")
						});
						if (cSiteChange.IgnoreChildren)
						{
							continue;
						}
						if ((int)val.ChangeType == 3)
						{
							if (val3.RequiresSiteLevelSecurityUpdate)
							{
								cSiteChange.ProcessChange((SPChangeType)12, val.Time);
							}
						}
						else if ((int)val.ChangeType == 2 && val3.IsSiteAdminChange)
						{
							cSiteChange.ProcessChange((SPChangeType)12, val.Time);
						}
						goto IL_14eb;
					}
					if (val is SPChangeGroup)
					{
						SPChangeGroup val4 = (SPChangeGroup)val;
						ULS.SendTraceTag(963340898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Group Change; ChangeType = {0}, ID = {1}, GroupId = {2}", new object[3]
						{
							val.ChangeType,
							((SPChange)val4).SiteId.ToString("B"),
							val4.Id
						});
						if (cSiteChange.IgnoreChildren || cSiteChange.Site == null)
						{
							continue;
						}
						if ((int)val.ChangeType == 3)
						{
							if (val4.RequiresSiteLevelSecurityUpdate)
							{
								cSiteChange.ProcessChange((SPChangeType)12, val.Time);
							}
						}
						else if ((int)val.ChangeType == 13 || (int)val.ChangeType == 14)
						{
							bool hasRoleAssignmentAtRootWeb = false;
							if (EnableEmitListItemsInGroupCrawl(cSiteChange.Site.ContentDatabase))
							{
								List<ScopeInfo2> list = null;
								string key = cSiteChange.Site.ID.ToString("B") + val4.Id;
								if (dictionary.ContainsKey(key))
								{
									Tuple<List<ScopeInfo2>, bool> tuple = dictionary[key];
									list = tuple.Item1;
									hasRoleAssignmentAtRootWeb = tuple.Item2;
								}
								else
								{
									list = GetWebListAndItemIdsForPrincipal(cSiteChange.Site, val4.Id, 50L, ref hasRoleAssignmentAtRootWeb);
									Tuple<List<ScopeInfo2>, bool> value = Tuple.Create(list, hasRoleAssignmentAtRootWeb);
									dictionary.Add(key, value);
								}
								if (hasRoleAssignmentAtRootWeb || (long)list.Count >= 50L)
								{
									if ((long)list.Count >= 50L)
									{
										ULS.SendTraceTag(23594752u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "GetWebListAndItemIdsForPrincipal : Received {0} rows for ChangeType = {1}, SiteID = {2}, GroupId = {3}", new object[4]
										{
											list.Count,
											val.ChangeType,
											((SPChange)val4).SiteId.ToString("B"),
											val4.Id
										});
									}
									cSiteChange.ProcessChange(val.ChangeType, val.Time);
								}
								else
								{
									foreach (ScopeInfo2 item5 in list)
									{
										CWebChange web = cSiteChange.GetWeb(item5.WebId.ToString("B"), fDeleteEvent: false);
										if (web == null || web.Web == null || web.Web.NoCrawl)
										{
											continue;
										}
										if (!item5.ListId.HasValue)
										{
											web.ProcessChange(val.ChangeType, val.Time);
											continue;
										}
										CListChange list2 = web.GetList(item5.ListId.Value.ToString("B"), fDeleteEvent: false, itemIdsForLists);
										if (list2 == null || list2.List == null || list2.List.NoCrawl)
										{
											continue;
										}
										if (item5.ItemId.HasValue)
										{
											CItemChange item = list2.GetItem(item5.ItemId.Value.ToString("B"), fDeleteEvent: false, m_removeInvalidXmlChars, fGetListItemFromStoreIfNull: true);
											if (item != null && item.ListItem != null)
											{
												item.ProcessChange(val.ChangeType, val.Time);
											}
										}
										else
										{
											list2.ProcessChange(val.ChangeType, val.Time);
										}
									}
								}
							}
							else
							{
								List<ScopeInfo> webAndListIdsForPrincipal = GetWebAndListIdsForPrincipal(cSiteChange.Site, val4.Id, 50L, ref hasRoleAssignmentAtRootWeb);
								if (hasRoleAssignmentAtRootWeb || (long)webAndListIdsForPrincipal.Count >= 50L)
								{
									cSiteChange.ProcessChange(val.ChangeType, val.Time);
								}
								else
								{
									foreach (ScopeInfo item6 in webAndListIdsForPrincipal)
									{
										CWebChange web2 = cSiteChange.GetWeb(item6.WebId.ToString("B"), fDeleteEvent: false);
										if (web2 == null || web2.Web == null || web2.Web.NoCrawl)
										{
											continue;
										}
										if (!item6.ListId.HasValue)
										{
											web2.ProcessChange(val.ChangeType, val.Time);
											continue;
										}
										CListChange list3 = web2.GetList(item6.ListId.Value.ToString("B"), fDeleteEvent: false, itemIdsForLists);
										if (list3 != null && list3.List != null && !list3.List.NoCrawl)
										{
											list3.ProcessChange(val.ChangeType, val.Time);
										}
									}
								}
							}
						}
						goto IL_14eb;
					}
					if (val is SPChangeWeb)
					{
						SPChangeWeb val5 = (SPChangeWeb)val;
						ULS.SendTraceTag(963340899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Web Change; ChangeType = {0}, ID = {1}", new object[2]
						{
							val.ChangeType,
							val5.Id.ToString("B")
						});
						if (!cSiteChange.IgnoreChildren)
						{
							CWebChange web3 = cSiteChange.GetWeb(val5.Id.ToString("B"), (int)val.ChangeType == 3);
							if (web3.Web != null || (int)val.ChangeType == 3)
							{
								web3.ProcessChange(val.ChangeType, val.Time);
								goto IL_14eb;
							}
						}
					}
					else
					{
						if (val is SPChangeList)
						{
							SPChangeList val6 = (SPChangeList)val;
							ULS.SendTraceTag(963340900u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "List Change; ChangeType = {0}, ID = {1}", new object[2]
							{
								val.ChangeType,
								val6.Id.ToString("B")
							});
							if (cSiteChange.IgnoreChildren)
							{
								continue;
							}
							CWebChange web4 = cSiteChange.GetWeb(val6.WebId.ToString("B"), fDeleteEvent: false);
							if (web4.IgnoreChildren || (web4.Web != null && web4.Web.NoCrawl))
							{
								continue;
							}
							CListChange list4 = web4.GetList(val6.Id.ToString("B"), (int)val.ChangeType == 3, itemIdsForLists);
							if (list4.List == null && (int)val.ChangeType != 3)
							{
								continue;
							}
							list4.ProcessChange(val.ChangeType, val.Time);
							if (list4.IgnoreChildren)
							{
								continue;
							}
							if ((int)val.ChangeType == 2)
							{
								foreach (SPView item7 in (SPBaseCollection)list4.List.Views)
								{
									SPView val7 = item7;
									if (!val7.PersonalView && !val7.Hidden)
									{
										CViewChange view = list4.GetView(val7.ID.ToString("B"), fDeleteEvent: false);
										if (view.View != null)
										{
											view.ProcessChange(val.ChangeType, val.Time);
										}
									}
								}
							}
							goto IL_14eb;
						}
						if (val is SPChangeView)
						{
							SPChangeView val8 = (SPChangeView)val;
							ULS.SendTraceTag(963340901u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "View Change; ChangeType = {0}, ID = {1}", new object[2]
							{
								val.ChangeType,
								val8.Id.ToString("B")
							});
							if (cSiteChange.IgnoreChildren)
							{
								continue;
							}
							CWebChange web5 = cSiteChange.GetWeb(val8.WebId.ToString("B"), fDeleteEvent: false);
							if (web5.IgnoreChildren || (web5.Web != null && web5.Web.NoCrawl))
							{
								continue;
							}
							CListChange list5 = web5.GetList(val8.ListId.ToString("B"), fDeleteEvent: false, itemIdsForLists);
							if (!list5.IgnoreChildren && (list5.List == null || !list5.List.NoCrawl))
							{
								CViewChange view2 = list5.GetView(val8.Id.ToString("B"), (int)val.ChangeType == 3);
								if (view2.View != null || (int)val.ChangeType == 3)
								{
									view2.ProcessChange(val.ChangeType, val.Time);
									goto IL_14eb;
								}
							}
							continue;
						}
						if (val is SPChangeItem)
						{
							SPChangeItem val9 = (SPChangeItem)val;
							ULS.SendTraceTag(963340902u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "List Item Change; ChangeType = {0}, ID = {1}", new object[2]
							{
								val.ChangeType,
								val9.ListId.ToString("B") + "_" + val9.Id.ToString(CultureInfo.InvariantCulture)
							});
							if (cSiteChange.IgnoreChildren)
							{
								continue;
							}
							CWebChange web6 = cSiteChange.GetWeb(val9.WebId.ToString("B"), fDeleteEvent: false);
							if (web6.IgnoreChildren || (web6.Web != null && web6.Web.NoCrawl))
							{
								continue;
							}
							if ((int)val.ChangeType != 6 || val9.BeforeListId == val9.AfterListId)
							{
								CListChange list6 = web6.GetList(val9.ListId.ToString("B"), fDeleteEvent: false, itemIdsForLists);
								if (list6.IgnoreChildren || (list6.List != null && list6.List.NoCrawl))
								{
									continue;
								}
								list6.SetMaxItemSizeInKB(maxItemSizeInKB);
								bool deepChange = val9.DeepChange;
								item2 = list6.GetItem(val9.UniqueId.ToString("B"), (int)val.ChangeType == 3, m_removeInvalidXmlChars, fGetListItemFromStoreIfNull: false, deepChange);
								if (item2.ListItem != null && (int)val.ChangeType == 1 && (int)((SPItem)item2.ListItem)["ID"] % 10 == 1)
								{
									foreach (SPView item8 in (SPBaseCollection)list6.List.Views)
									{
										SPView val10 = item8;
										if (!val10.PersonalView && !val10.Hidden)
										{
											CViewChange view3 = list6.GetView(val10.ID.ToString("B"), fDeleteEvent: false);
											if (view3.View != null)
											{
												view3.ProcessChange((SPChangeType)2, val.Time);
											}
										}
									}
								}
								if (item2.ListItem == null && ((int)val.ChangeType == 15 || (int)val.ChangeType == 2))
								{
									item2.ProcessChange((SPChangeType)3, val.Time);
									if (SPKillSwitch.IsActivated(CItemChange.PreventThrowingForNullItemsKillSwitch, "06/14/2017", "SNAP_SearchCrawl"))
									{
										goto IL_0db7;
									}
								}
								else
								{
									if (item2.ListItem == null && (int)val.ChangeType != 3)
									{
										continue;
									}
									if ((int)val.ChangeType == 2 && item2.ListItem != null && web6.Web != null && web6.Web.WelcomePagePath != (SPResourcePath)null)
									{
										SPResourcePath webRelativeUrlFromUrl = web6.Web.GetWebRelativeUrlFromUrl(web6.Web.WelcomePagePath, true, false);
										if (SPUtility.StsCompareStrings(SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), item2.ListItem.Url))
										{
											web6.ProcessChange((SPChangeType)2, val.Time);
										}
									}
									goto IL_0db7;
								}
								continue;
							}
							CListChange list7 = web6.GetList(val9.BeforeListId.ToString("B"), fDeleteEvent: false, itemIdsForLists);
							if (!list7.IgnoreChildren)
							{
								list7.SetMaxItemSizeInKB(maxItemSizeInKB);
								CItemChange item3 = list7.GetItem(val9.UniqueId.ToString("B"), fDeleteEvent: true, m_removeInvalidXmlChars);
								item3.ProcessChange((SPChangeType)3, val.Time);
							}
							CListChange list8 = web6.GetList(val9.AfterListId.ToString("B"), fDeleteEvent: false, itemIdsForLists);
							if (list8.List == null || !list8.List.NoCrawl)
							{
								if (!list8.IgnoreChildren)
								{
									list8.SetMaxItemSizeInKB(maxItemSizeInKB);
									CItemChange item4 = list8.GetItem(val9.UniqueId.ToString("B"), fDeleteEvent: false, m_removeInvalidXmlChars);
									item4.ProcessChange((SPChangeType)1, val.Time);
								}
								goto IL_14eb;
							}
							continue;
						}
						if (val is SPChangeFolder)
						{
							SPChangeFolder val11 = (SPChangeFolder)val;
							ULS.SendTraceTag(963340903u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Folder Change; ChangeType = {0}, ID = {1}", new object[2]
							{
								val.ChangeType,
								val11.UniqueId.ToString("B")
							});
							if (cSiteChange.IgnoreChildren)
							{
								continue;
							}
							CWebChange web7 = cSiteChange.GetWeb(val11.WebId.ToString("B"), fDeleteEvent: false);
							if (web7.IgnoreChildren || (web7.Web != null && web7.Web.NoCrawl))
							{
								continue;
							}
							fPChange = web7.GetFPChange(val11.UniqueId.ToString("B"), fIsFolder: true, (int)val.ChangeType == 3);
							if ((fPChange.Folder != null || (int)val.ChangeType == 3) && (fPChange.Folder == null || !(fPChange.Folder.ParentListId != Guid.Empty)))
							{
								if (fPChange.Folder == null || (int)val.ChangeType != 4)
								{
									goto IL_1012;
								}
								Hashtable listRootsFromWeb = GetListRootsFromWeb(web7.Web);
								if (!listRootsFromWeb.Contains(fPChange.Folder.Url))
								{
									goto IL_1012;
								}
							}
							continue;
						}
						if (val is SPChangeFile)
						{
							SPChangeFile val12 = (SPChangeFile)val;
							ULS.SendTraceTag(963340904u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "File Change; ChangeType = {0}, ID = {1}", new object[2]
							{
								val.ChangeType,
								val12.UniqueId.ToString("B")
							});
							if (cSiteChange.IgnoreChildren)
							{
								continue;
							}
							CWebChange web8 = cSiteChange.GetWeb(val12.WebId.ToString("B"), fDeleteEvent: false);
							if (web8.IgnoreChildren || (web8.Web != null && web8.Web.NoCrawl))
							{
								continue;
							}
							CFPChange fPChange2 = web8.GetFPChange(val12.UniqueId.ToString("B"), fIsFolder: false, (int)val.ChangeType == 3);
							if ((fPChange2.File != null || (int)val.ChangeType == 3) && (fPChange2.File == null || !(fPChange2.File.ParentFolder.ParentListId != Guid.Empty)))
							{
								if ((int)val.ChangeType == 2 && fPChange2.File != null && web8.Web != null && web8.Web.WelcomePage != null && SPUtility.StsCompareStrings(web8.Web.GetWebRelativeUrlFromUrl(web8.Web.WelcomePage), fPChange2.File.Url))
								{
									web8.ProcessChange((SPChangeType)2, val.Time);
								}
								fPChange2.ProcessChange(val.ChangeType, val.Time);
								goto IL_14eb;
							}
							continue;
						}
						if (val is SPChangeSecurityPolicy)
						{
							SPChangeSecurityPolicy val13 = (SPChangeSecurityPolicy)val;
							ULS.SendTraceTag(963340905u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "SecurityPolicy Change; ChangeType = {0}, SiteId = {1}, WebId = {2}, ListId = {3}", new object[4]
							{
								val.ChangeType,
								val.SiteId.ToString("B"),
								val13.WebId.HasValue ? val13.WebId.Value.ToString("B") : "NULL",
								val13.ListId.HasValue ? val13.ListId.Value.ToString("B") : "NULL"
							});
							if (val13.ListId.HasValue)
							{
								CWebChange web9 = cSiteChange.GetWeb(val13.WebId.Value.ToString("B"), fDeleteEvent: false);
								if (web9 != null && web9.Web != null && !web9.Web.NoCrawl)
								{
									CListChange list9 = web9.GetList(val13.ListId.Value.ToString("B"), fDeleteEvent: false, itemIdsForLists);
									if (list9 != null && list9.List != null && !list9.List.NoCrawl)
									{
										list9.ProcessChange((SPChangeType)12, val.Time);
										goto IL_14eb;
									}
								}
								continue;
							}
							if (!val13.WebId.HasValue)
							{
								if (((SPChange)val13).SiteId != Guid.Empty)
								{
									if (cSiteChange.Site != null && (!val13.PermMaskDiff.HasValue || (long?)((_003F?)val13.PermMaskDiff & 0x80033921u) != 0))
									{
										cSiteChange.ProcessChange((SPChangeType)12, val.Time);
									}
								}
								else
								{
									cContentDatabaseChange.ProcessChange((SPChangeType)12, val.Time);
								}
								goto IL_14eb;
							}
							CWebChange web10 = cSiteChange.GetWeb(val13.WebId.Value.ToString("B"), fDeleteEvent: false);
							if (web10 != null && web10.Web != null && !web10.Web.NoCrawl)
							{
								web10.ProcessChange((SPChangeType)12, val.Time);
								goto IL_14eb;
							}
						}
						else
						{
							ULS.SendTraceTag(963340908u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Unknown Change {0} at {1}", new object[2]
							{
								((object)val).GetType(),
								val.ChangeToken
							});
						}
					}
				}
				goto end_IL_0113;
				IL_1012:
				fPChange.ProcessChange(val.ChangeType, val.Time);
				goto IL_14eb;
				IL_0db7:
				item2.ProcessChange(val.ChangeType, val.Time);
				goto IL_14eb;
				end_IL_0113:;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(963340910u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception processing Change {0}, Token = {1}, Exception = {2}", new object[3]
				{
					((object)val).GetType(),
					val.ChangeToken,
					ex4
				});
				sPChangeMessage.m_ex = ex4;
				try
				{
					LogMinimumChangeInfo(val, sPChangeMessage);
				}
				catch (OutOfMemoryException)
				{
					throw;
				}
				catch
				{
				}
				goto IL_14eb;
			}
			continue;
			IL_14eb:
			cSiteChange.Messages.Add(sPChangeMessage);
		}
	}

	private void LogMinimumChangeInfo(SPChange spChange, SPChangeMessage chgMsg)
	{
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		chgMsg.m_changeInfoAttribValues.Add(spChange.SiteId.ToString("B"));
		chgMsg.m_changeInfoAttribNames.Add("SiteId");
		Type type = ((object)spChange).GetType();
		if (type == typeof(SPChangeAlert))
		{
			SPChangeAlert val = (SPChangeAlert)(object)((spChange is SPChangeAlert) ? spChange : null);
			chgMsg.m_changeInfoAttribValues.Add(val.WebId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			chgMsg.m_changeInfoAttribValues.Add(val.ListId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("ListId");
			chgMsg.m_changeInfoAttribValues.Add(val.Id.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("AlertId");
		}
		else if (type == typeof(SPChangeContentType))
		{
			SPChangeContentType val2 = (SPChangeContentType)(object)((spChange is SPChangeContentType) ? spChange : null);
			chgMsg.m_changeInfoAttribValues.Add(val2.WebId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val2.ListId.ToString("B"));
				chgMsg.m_changeInfoAttribNames.Add("ListId");
			}
			catch (NotSupportedException)
			{
			}
			chgMsg.m_changeInfoAttribValues.Add(((object)val2.Id/*cast due to .constrained prefix*/).ToString());
			chgMsg.m_changeInfoAttribNames.Add("Id");
		}
		else if (type == typeof(SPChangeField))
		{
			SPChangeField val3 = (SPChangeField)(object)((spChange is SPChangeField) ? spChange : null);
			chgMsg.m_changeInfoAttribValues.Add(val3.WebId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val3.ListId.ToString("B"));
				chgMsg.m_changeInfoAttribNames.Add("ListId");
			}
			catch (NotSupportedException)
			{
			}
			chgMsg.m_changeInfoAttribValues.Add(val3.Id.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("FieldId");
		}
		else if (type == typeof(SPChangeFile))
		{
			SPChangeFile val4 = (SPChangeFile)(object)((spChange is SPChangeFile) ? spChange : null);
			chgMsg.m_changeInfoAttribValues.Add(val4.WebId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val4.ListId.ToString("B"));
				chgMsg.m_changeInfoAttribNames.Add("ListId");
			}
			catch (NotSupportedException)
			{
			}
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val4.ServerRelativeUrl);
				chgMsg.m_changeInfoAttribNames.Add("Url");
			}
			catch (NotSupportedException)
			{
			}
			chgMsg.m_changeInfoAttribValues.Add(val4.UniqueId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("DocId");
		}
		else if (type == typeof(SPChangeFolder))
		{
			SPChangeFolder val5 = (SPChangeFolder)(object)((spChange is SPChangeFolder) ? spChange : null);
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			chgMsg.m_changeInfoAttribValues.Add(val5.WebId.ToString("B"));
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val5.ListId.ToString("B"));
				chgMsg.m_changeInfoAttribNames.Add("ListId");
			}
			catch (NotSupportedException)
			{
			}
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val5.ServerRelativeUrl);
				chgMsg.m_changeInfoAttribNames.Add("Url");
			}
			catch (NotSupportedException)
			{
			}
			chgMsg.m_changeInfoAttribNames.Add("DocId");
			chgMsg.m_changeInfoAttribValues.Add(val5.UniqueId.ToString("B"));
		}
		else if (type == typeof(SPChangeGroup))
		{
			SPChangeGroup val6 = (SPChangeGroup)(object)((spChange is SPChangeGroup) ? spChange : null);
			try
			{
				chgMsg.m_changeInfoAttribValues.Add(val6.UserId.ToString(CultureInfo.InvariantCulture));
				chgMsg.m_changeInfoAttribNames.Add("UserId");
			}
			catch (NotSupportedException)
			{
			}
			chgMsg.m_changeInfoAttribNames.Add("Id");
			chgMsg.m_changeInfoAttribValues.Add(val6.Id.ToString(CultureInfo.InvariantCulture));
		}
		else if (type == typeof(SPChangeItem))
		{
			SPChangeItem val7 = (SPChangeItem)(object)((spChange is SPChangeItem) ? spChange : null);
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			chgMsg.m_changeInfoAttribValues.Add(val7.WebId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("ListId");
			chgMsg.m_changeInfoAttribValues.Add(val7.ListId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("Id");
			chgMsg.m_changeInfoAttribValues.Add(val7.Id.ToString(CultureInfo.InvariantCulture));
			chgMsg.m_changeInfoAttribNames.Add("UniqueId");
			chgMsg.m_changeInfoAttribValues.Add(val7.UniqueId.ToString("B"));
		}
		else if (type == typeof(SPChangeList))
		{
			SPChangeList val8 = (SPChangeList)(object)((spChange is SPChangeList) ? spChange : null);
			chgMsg.m_changeInfoAttribNames.Add("WebId");
			chgMsg.m_changeInfoAttribValues.Add(val8.WebId.ToString("B"));
			chgMsg.m_changeInfoAttribNames.Add("Id");
			chgMsg.m_changeInfoAttribValues.Add(val8.Id.ToString("B"));
		}
		else if (!(type == typeof(SPChangeSecurityPolicy)) && !(type == typeof(SPChangeSite)))
		{
			if (type == typeof(SPChangeUser))
			{
				SPChangeUser val9 = (SPChangeUser)(object)((spChange is SPChangeUser) ? spChange : null);
				chgMsg.m_changeInfoAttribNames.Add("Id");
				chgMsg.m_changeInfoAttribValues.Add(val9.Id.ToString(CultureInfo.InvariantCulture));
				chgMsg.m_changeInfoAttribNames.Add("Activate");
				chgMsg.m_changeInfoAttribValues.Add(val9.Activate.ToString(CultureInfo.InvariantCulture));
				chgMsg.m_changeInfoAttribNames.Add("IsSiteAdminChange");
				chgMsg.m_changeInfoAttribValues.Add(val9.IsSiteAdminChange.ToString(CultureInfo.InvariantCulture));
			}
			else if (type == typeof(SPChangeView))
			{
				SPChangeView val10 = (SPChangeView)(object)((spChange is SPChangeView) ? spChange : null);
				chgMsg.m_changeInfoAttribNames.Add("WebId");
				chgMsg.m_changeInfoAttribValues.Add(val10.WebId.ToString("B"));
				chgMsg.m_changeInfoAttribNames.Add("ListId");
				chgMsg.m_changeInfoAttribValues.Add(val10.ListId.ToString("B"));
				chgMsg.m_changeInfoAttribNames.Add("Id");
				chgMsg.m_changeInfoAttribValues.Add(val10.Id.ToString("B"));
			}
			else if (type == typeof(SPChangeWeb))
			{
				SPChangeWeb val11 = (SPChangeWeb)(object)((spChange is SPChangeWeb) ? spChange : null);
				chgMsg.m_changeInfoAttribNames.Add("Id");
				chgMsg.m_changeInfoAttribValues.Add(val11.Id.ToString("B"));
			}
		}
	}

	private List<ScopeInfo> GetWebAndListIdsForPrincipal(SPSite site, int principalId, long maxToReturn, ref bool hasRoleAssignmentAtRootWeb)
	{
		List<ScopeInfo> list = new List<ScopeInfo>();
		using (SqlCommand sqlCommand = SPSqlCommand.op_Implicit(SPStoredProceduresContent.proc_SecGetWebAndListIdsForPrincipal((Guid?)site.ID, (int?)principalId, (long?)maxToReturn)))
		{
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				hasRoleAssignmentAtRootWeb = sqlDataReader.GetBoolean(0);
			}
			if (!hasRoleAssignmentAtRootWeb && sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					ScopeInfo scopeInfo = new ScopeInfo();
					scopeInfo.WebId = sqlDataReader.GetGuid(0);
					if (DBNull.Value != sqlDataReader[1])
					{
						scopeInfo.ListId = sqlDataReader.GetGuid(1);
					}
					list.Add(scopeInfo);
				}
			}
		}
		return list;
	}

	private List<ScopeInfo2> GetWebListAndItemIdsForPrincipal(SPSite site, int principalId, long maxToReturn, ref bool hasRoleAssignmentAtRootWeb)
	{
		List<ScopeInfo2> list = new List<ScopeInfo2>();
		using (SqlCommand sqlCommand = SPSqlCommand.op_Implicit(SPStoredProceduresContent.proc_SecGetWebListAndItemIdsForPrincipal((Guid?)site.ID, (int?)principalId, (long?)maxToReturn)))
		{
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				hasRoleAssignmentAtRootWeb = sqlDataReader.GetBoolean(0);
			}
			if (!hasRoleAssignmentAtRootWeb && sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					ScopeInfo2 scopeInfo = new ScopeInfo2();
					scopeInfo.WebId = sqlDataReader.GetGuid(0);
					if (sqlDataReader[1] != DBNull.Value)
					{
						scopeInfo.ListId = sqlDataReader.GetGuid(1);
					}
					if (sqlDataReader[2] != DBNull.Value)
					{
						scopeInfo.ItemId = sqlDataReader.GetGuid(2);
					}
					list.Add(scopeInfo);
				}
			}
		}
		return list;
	}

	private Dictionary<string, Dictionary<int, CChange>> GetItemIdsForLists(SPChangeCollection spChangeCollection)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		Dictionary<string, Dictionary<int, CChange>> dictionary = new Dictionary<string, Dictionary<int, CChange>>();
		foreach (SPChange item in (SPBaseCollection)spChangeCollection)
		{
			SPChange val = item;
			SPChangeItem val2 = (SPChangeItem)(object)((val is SPChangeItem) ? val : null);
			if (val2 == null)
			{
				continue;
			}
			try
			{
				Dictionary<int, CChange> value = null;
				string key = ((SPChange)val2).SiteId.ToString("B") + val2.ListId.ToString("B");
				if (dictionary.TryGetValue(key, out value))
				{
					if (!value.ContainsKey(val2.Id))
					{
						value.Add(val2.Id, null);
					}
				}
				else
				{
					value = new Dictionary<int, CChange>();
					dictionary.Add(key, value);
					value.Add(val2.Id, null);
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(963340911u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Exception processing change {0}. Token={1}. Exception={2}.", new object[3]
				{
					((object)val).GetType(),
					val.ChangeToken,
					ex2
				});
			}
		}
		return dictionary;
	}

	internal static uint ComputeRowLimit(SPList spList, uint initialRowLimit, int requestLoad)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		uint num = initialRowLimit;
		double num2 = 0.0;
		try
		{
			foreach (SPField item in (SPBaseCollection)spList.Fields)
			{
				SPField val = item;
				if (((int)val.Type == 7 && !val.IsLookupToDocsField) || (int)val.Type == 28)
				{
					num2 += 1.0;
				}
			}
			if (num2 != 0.0)
			{
				num /= (uint)Math.Ceiling(0.4 * num2);
			}
			num = Math.Min(spList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation, num);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch
		{
			num = initialRowLimit;
		}
		num = (uint)(requestLoad * (int)num) / 100u;
		if (num < 1)
		{
			num = 1u;
		}
		return num;
	}

	internal static uint GetCRC(SPWeb spWeb)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(spWeb.NoCrawl.ToString());
		stringBuilder.Append(((object)spWeb.ASPXPageIndexMode).ToString());
		if ((int)spWeb.ASPXPageIndexMode == 0)
		{
			stringBuilder.Append(spWeb.AllowAutomaticASPXPageIndexing.ToString());
		}
		stringBuilder.Append(spWeb.SearchVersion.ToString(CultureInfo.InvariantCulture));
		return (uint)stringBuilder.ToString().GetHashCode();
	}

	internal static uint GetCRC(SPList spList)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(spList.NoCrawl.ToString());
		stringBuilder.Append(spList.ReadSecurity.ToString());
		stringBuilder.Append(GetDefaultViewItemUrl(spList));
		stringBuilder.Append(spList.UseFormsForDisplay.ToString());
		stringBuilder.Append(((object)spList.DraftVersionVisibility).ToString());
		try
		{
			foreach (SPField item in (SPBaseCollection)spList.Fields)
			{
				SPField val = item;
				if (val.NoCrawl)
				{
					stringBuilder.Append(val.Id.ToString("N"));
				}
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch
		{
		}
		stringBuilder.Append(spList.SearchVersion.ToString(CultureInfo.InvariantCulture));
		return (uint)stringBuilder.ToString().GetHashCode();
	}

	private static void WriteIndexedProperties(XmlWriter w, ISet<string> keys, Hashtable properties)
	{
		w.WriteStartElement(s_IndexedProperties);
		foreach (string key in keys)
		{
			w.WriteStartElement(s_Property);
			w.WriteAttributeString(s_Name, key);
			object obj = properties[key];
			string value = "";
			string value2 = "";
			if (obj != null)
			{
				value = obj.GetType().ToString();
				value2 = ((obj is DateTime dateTime) ? dateTime.ToString("u", CultureInfo.InvariantCulture) : ((!(obj is int num)) ? obj.ToString() : num.ToString(CultureInfo.InvariantCulture)));
			}
			w.WriteAttributeString(s_Type, value);
			w.WriteAttributeString(s_Value, value2);
			w.WriteEndElement();
		}
		w.WriteEndElement();
	}

	internal static void ExecuteXmlWriteWithRollback(XmlTextWriter w, CodeBlock codeBlock)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SPXmlTextWriter val = (SPXmlTextWriter)(object)((w is SPXmlTextWriter) ? w : null);
		w.WriteRaw("");
		int length = ((SPChunkedArrayList<char>)(object)val.Buffer).Length;
		try
		{
			SPXmlTextWriter val2 = new SPXmlTextWriter(val.Buffer);
			try
			{
				codeBlock((XmlTextWriter)(object)val2);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception)
		{
			val.Buffer.Truncate(length);
			throw;
		}
	}

	private static bool IsAnonymousEnabledOnAnyZone(SPWebApplication app)
	{
		bool result = false;
		if (app.IisSettings != null)
		{
			foreach (SPIisSettings value in app.IisSettings.Values)
			{
				if (value.AllowAnonymous)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private static string GetDomainList(SPSite spSite)
	{
		if (!spSite.RestrictedDomainEnabled)
		{
			return "domain_allow:ALL";
		}
		if (!string.IsNullOrEmpty(spSite.AllowList))
		{
			return "domain_allow:" + spSite.AllowList;
		}
		if (!string.IsNullOrEmpty(spSite.DenyList))
		{
			return "domain_deny:" + spSite.DenyList;
		}
		return "domain_deny:ALL";
	}
}
