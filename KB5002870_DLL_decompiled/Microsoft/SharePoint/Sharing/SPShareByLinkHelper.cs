using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPShareByLinkHelper
{
	internal enum SharingType
	{
		Default,
		Forms,
		Organization,
		Max
	}

	internal enum ShareByLinkOptions
	{
		None,
		RemoveSharingLinkGroup
	}

	internal const string DummyGuestUserMembershipProvider = "g";

	internal const string GuestAccessPage = "guestaccess.aspx";

	internal const string DownloadPage = "download.aspx";

	internal const string GuestAccessTokenParam = "guestaccesstoken";

	internal const string GuestAccessTokenParamQ = "?guestaccesstoken=";

	internal const string GuestAccessTokenParamAmp = "&guestaccesstoken=";

	internal const string AuthKeyParam = "authkey";

	internal const string DocIdParam = "docid";

	internal const string FolderIdParam = "folderid";

	internal const string TargetDocIdParam = "tdid";

	internal const string TargetFolderIdParam = "tfid";

	internal const string ForceDownloadParam = "download";

	internal const string ExpirationTimeParam = "expiration";

	internal const string UserIdParam = "userid";

	internal const string IsPreAuthUrlParam = "authurl";

	internal const string DoForceDownloadString = "1";

	internal const string ReadOnlyString = "0";

	internal const string ReadWriteString = "1";

	internal const string NeverAuthParam = "NeverAuth";

	internal const string LinkTokenSchemaRevisionParam = "rev";

	internal const string ShareParam = "share";

	internal const string EmailParam = "email";

	private const string GuestUserLoginNamePrefix = "SHAREPOINT\\";

	private const string GuestReaderLoginNameSuffix = "reader_";

	private const string GuestWriterLoginNameSuffix = "writer_";

	public const string ClickThroughLoggingQueryParam = "e";

	public const string ClickThroughLoggingEngagementName = "DirectUrlEmailQS_Received";

	public const string ClickThroughLoggingPropertyName = "DirectUrlEmailQS_Value";

	public const string DocClickQosAndPerfLoggingQueryParam = "slrid";

	public const string SharedLinkClickPerfAndReliabilityEngagementName = "ShareLinkClickE2E";

	public const string SharedLinkClickPerfAndReliabilityStartTicksPropertyName = "ShareLinkClickE2EStartTicks_Value";

	private static Guid SharingLinkHashType = new Guid("74AB5AED-E0FE-49E6-8226-71F69FCAB257");

	private static string GuestUserLoginNamePattern = string.Format(CultureInfo.InvariantCulture, "{0}({1}|{2})[0-9A-F]{{8}}[-]?([0-9A-F]{{4}}[-]?){{3}}[0-9A-F]{{12}}$", new object[3]
	{
		Regex.Escape("SHAREPOINT\\"),
		Regex.Escape("reader_"),
		Regex.Escape("writer_")
	});

	private static readonly Guid AllowPreventingACLPropagationOnSharePrincipalsKillswitchId = new Guid("80A625DC-5A2C-410C-8387-BADC409879FD");

	private static readonly char[] base62Chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".ToCharArray();

	internal static string GetGuestUserDisplayName(SPWeb web, bool isReadWrite)
	{
		if (isReadWrite)
		{
			return SPResource.GetString(web.LanguageCulture, "ShareByLinkGuestContributor");
		}
		return SPResource.GetString(web.LanguageCulture, "ShareByLinkGuestReader");
	}

	internal static string GetGuestUserLogin(bool isReadWrite, Guid uniqueId, SharingType type)
	{
		StringBuilder stringBuilder = new StringBuilder("SHAREPOINT\\");
		stringBuilder.Append(isReadWrite ? "writer_" : "reader_");
		if (type != SharingType.Default)
		{
			int num = (int)type;
			stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("_");
		}
		stringBuilder.Append(uniqueId.ToString("N"));
		return stringBuilder.ToString();
	}

	internal static string SanitizeGuestAccessQueryString(string strQuery)
	{
		if (!string.IsNullOrEmpty(strQuery))
		{
			int num = strQuery.IndexOf("?guestaccesstoken=", StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				num = strQuery.IndexOf("&guestaccesstoken=", StringComparison.OrdinalIgnoreCase);
			}
			if (num != -1)
			{
				int num2 = strQuery.IndexOf("&", num + 1, StringComparison.OrdinalIgnoreCase);
				strQuery = ((num2 == -1) ? strQuery.Substring(0, num + "?guestaccesstoken=".Length) : (strQuery.Substring(0, num + "?guestaccesstoken=".Length) + strQuery.Substring(num2)));
			}
		}
		return strQuery;
	}

	internal static SPUser GetGuestUser(SPWeb web, bool isReadWrite, Guid uniqueId, SharingType type)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		string guestUserLogin = GetGuestUserLogin(isReadWrite, uniqueId, type);
		return web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
	}

	internal static SPUser GetGuestUserFromRoleAssignments(bool isReadWrite, ISPShareableByLinkObject shareableObject, SharingType type, SPRoleAssignmentCollection roleAssignments, out SPBasePermissions permissions)
	{
		SPUser result = null;
		permissions = SPBasePermissions.EmptyMask;
		string guestUserLogin = GetGuestUserLogin(isReadWrite, shareableObject.UniqueId, type);
		if (roleAssignments == null)
		{
			roleAssignments = shareableObject.Item.RoleAssignments;
		}
		foreach (SPRoleAssignment roleAssignment in roleAssignments)
		{
			SPPrincipal member = roleAssignment.Member;
			if (member.PrincipalType == SPPrincipalType.User && member is SPUser { IsShareByLinkGuestUser: not false } sPUser && guestUserLogin.Equals(sPUser.LoginName, StringComparison.OrdinalIgnoreCase))
			{
				result = sPUser;
				permissions = SPSharingPermissionsHelper.GetCombinedPermissionsFromRoleBindings(roleAssignment.RoleDefinitionBindings);
				break;
			}
		}
		return result;
	}

	internal static SharingType GetLinkType(SPUser user)
	{
		string loginName = user.LoginName;
		int num = loginName.IndexOf('_');
		int num2 = -1;
		if (num == -1)
		{
			ULS.SendTraceTag(20256966u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkType : Unable to parse LoginName");
			return SharingType.Default;
		}
		if (num != -1 && loginName.Length > num + 1)
		{
			num2 = loginName.IndexOf('_', num + 1);
		}
		if (num2 == -1 || num + 1 >= num2)
		{
			return SharingType.Default;
		}
		int num3;
		try
		{
			num3 = int.Parse(loginName.Substring(num + 1, num2 - num - 1), CultureInfo.InvariantCulture);
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(20256967u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkType : Unable to parse a valid type in LoginName. Exception: {0}", ex);
			return SharingType.Default;
		}
		if (num3 < 0 || num3 >= 3)
		{
			return SharingType.Default;
		}
		return (SharingType)num3;
	}

	internal static bool GetLinkDetailsFromUserName(string username, out Guid sharedObjectId, out Guid shareId, out SharingLinkKind linkKind, out bool isFormsLink)
	{
		sharedObjectId = Guid.Empty;
		shareId = Guid.Empty;
		linkKind = SharingLinkKind.Uninitialized;
		isFormsLink = false;
		try
		{
			string[] array = username.Split('_');
			switch (array.Count())
			{
			case 2:
				if (array[0].ToUpperInvariant() == "READER")
				{
					linkKind = SharingLinkKind.AnonymousView;
				}
				else if (array[0].ToUpperInvariant() == "WRITER")
				{
					linkKind = SharingLinkKind.AnonymousEdit;
				}
				sharedObjectId = Guid.Parse(array[1]);
				return true;
			case 3:
			{
				if (array[0].ToUpperInvariant() == "READER")
				{
					linkKind = SharingLinkKind.AnonymousView;
				}
				else if (array[0].ToUpperInvariant() == "WRITER")
				{
					linkKind = SharingLinkKind.AnonymousEdit;
				}
				int num = int.Parse(array[1], CultureInfo.InvariantCulture);
				isFormsLink = num == 1;
				sharedObjectId = Guid.Parse(array[2]);
				return true;
			}
			default:
				ULS.SendTraceTag(23208129u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkDetailsFromUserName : Username is not in correct format for extracting Guest Sharing User information.");
				return false;
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(23208130u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkDetailsFromUserName : Unable to parse shared object Id or share type from username. Exception: {0}", ex);
			return false;
		}
	}

	internal static bool IsShareByLinkUser(string username)
	{
		bool result = false;
		try
		{
			if (!string.IsNullOrEmpty(username) && Regex.IsMatch(username, GuestUserLoginNamePattern, RegexOptions.IgnoreCase))
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256968u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "IsShareByLinkUser : Exception encountered: '{0}'. Username: <name>{1}</name>.", ex.ToString(), username);
		}
		return result;
	}

	internal static ISPShareableByLinkObject GetISPShareableByLinkObject(SPListItem item)
	{
		ISPShareableByLinkObject iSPShareableByLinkObject = item.File;
		if (iSPShareableByLinkObject == null)
		{
			iSPShareableByLinkObject = item.Folder;
		}
		return iSPShareableByLinkObject;
	}

	internal static ISPShareableByLinkObject GetISPShareableByLinkObject(SPWeb web, Guid objUniqueId, bool isFolder)
	{
		ISPShareableByLinkObject iSPShareableByLinkObject = null;
		if (isFolder)
		{
			return web.GetFolder(objUniqueId);
		}
		return web.GetFile(objUniqueId);
	}

	internal static ISPShareableByLinkObject GetISPShareableByLinkObject(SPSecurableObject securableObject)
	{
		ISPShareableByLinkObject iSPShareableByLinkObject = null;
		if (securableObject is SPListItem sPListItem)
		{
			iSPShareableByLinkObject = sPListItem.File;
			if (iSPShareableByLinkObject == null)
			{
				iSPShareableByLinkObject = sPListItem.Folder;
			}
		}
		else if (securableObject is ISPShareableByLinkObject iSPShareableByLinkObject2 && securableObject.GetType().IsClass)
		{
			iSPShareableByLinkObject = iSPShareableByLinkObject2;
		}
		return iSPShareableByLinkObject;
	}

	internal static ISPShareableObject GetISPShareableObject(SPSecurableObject securableObject)
	{
		ISPShareableObject iSPShareableObject = null;
		if (securableObject is SPListItem sPListItem)
		{
			iSPShareableObject = sPListItem.File;
			if (iSPShareableObject == null)
			{
				iSPShareableObject = sPListItem.Folder;
			}
		}
		else if (securableObject is ISPShareableObject iSPShareableObject2 && securableObject.GetType().IsClass)
		{
			iSPShareableObject = iSPShareableObject2;
		}
		return iSPShareableObject;
	}

	internal static SharingLinkKind DetermineLinkKind(SharingType type, bool isReadWrite)
	{
		SharingLinkKind result = SharingLinkKind.Uninitialized;
		switch (type)
		{
		case SharingType.Default:
			result = (isReadWrite ? SharingLinkKind.AnonymousEdit : SharingLinkKind.AnonymousView);
			break;
		case SharingType.Organization:
			result = (isReadWrite ? SharingLinkKind.OrganizationEdit : SharingLinkKind.OrganizationView);
			break;
		}
		return result;
	}

	internal static bool DetermineLinkType(SharingLinkKind linkKind, out SharingType sharingType, out bool isReadWrite)
	{
		sharingType = SharingType.Default;
		isReadWrite = false;
		switch (linkKind)
		{
		case SharingLinkKind.AnonymousEdit:
			sharingType = SharingType.Default;
			isReadWrite = true;
			return true;
		case SharingLinkKind.AnonymousView:
			sharingType = SharingType.Default;
			isReadWrite = false;
			return true;
		case SharingLinkKind.OrganizationEdit:
			sharingType = SharingType.Organization;
			isReadWrite = true;
			return true;
		case SharingLinkKind.OrganizationView:
			sharingType = SharingType.Organization;
			isReadWrite = false;
			return true;
		default:
			return false;
		}
	}

	internal static string FormSharingLink(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, int groupId, DateTime? expiration, SharingType type)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true));
		stringBuilder.Append("guestaccess.aspx");
		stringBuilder.Append(FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, groupId, expiration, type));
		return stringBuilder.ToString();
	}

	internal static string FormPreAuthUrl(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, DateTime expiration)
	{
		int groupId = 0;
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true));
		stringBuilder.Append("download.aspx");
		stringBuilder.Append(FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, groupId, expiration, SharingType.Default, appendToQueryString: false, null, isPreAuthUrl: true));
		return stringBuilder.ToString();
	}

	internal static Uri FormDownloadLink(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, int groupId, DateTime expiration, SharingType type)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true));
		stringBuilder.Append("download.aspx");
		stringBuilder.Append(FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, groupId, expiration, type));
		return new Uri(stringBuilder.ToString());
	}

	internal static Uri FormWOPILink(SPWeb web, bool isFolder, Guid uniqueId, SPWOPIAction wopiAction, SharingType type)
	{
		return FormWOPILink(web, isFolder, uniqueId, DateTime.MaxValue, wopiAction, type);
	}

	internal static Uri FormWOPILink(SPWeb web, bool isFolder, Guid uniqueId, DateTime expiration, SPWOPIAction wopiAction, SharingType type)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null || !currentUser.IsShareByLinkGuestUser)
		{
			return null;
		}
		string guestUserLogin = GetGuestUserLogin(isReadWrite: true, uniqueId, type);
		bool isReadWrite = currentUser.LoginName.Equals(guestUserLogin);
		return FormWOPILink(web, isReadWrite, isFolder, uniqueId, currentUser.ID, expiration, wopiAction, type, null);
	}

	internal static Uri FormWOPILink(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, DateTime expiration, SPWOPIAction wopiAction, SharingType type, NameValueCollection wacDataList)
	{
		int groupId = 0;
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true));
		stringBuilder.Append("WopiFrame.aspx");
		stringBuilder.Append(FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, groupId, expiration, type, appendToQueryString: false, wacDataList));
		return new Uri(SPWOPIHost.AppendWOPIActionToUrl(stringBuilder.ToString(), wopiAction));
	}

	private static string FormQueryString(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, int groupId, DateTime? expiration, SharingType type, bool appendToQueryString = false, NameValueCollection wacDataList = null, bool isPreAuthUrl = false)
	{
		int num = 0;
		string text;
		switch (type)
		{
		default:
			throw new NotSupportedException();
		case SharingType.Forms:
		case SharingType.Organization:
		{
			int num2 = (int)type;
			text = num2.ToString(CultureInfo.InvariantCulture) + "_";
			break;
		}
		case SharingType.Default:
			text = string.Empty;
			break;
		}
		DateTime dateTime = expiration ?? DateTime.MaxValue;
		text = text + (isReadWrite ? "1" : "0") + uniqueId.ToString("N");
		if (type == SharingType.Organization)
		{
			userId = 0;
		}
		if (groupId > 0)
		{
			num = 1;
		}
		string arg = GenerateGuestAccessToken(web, text, userId, groupId, dateTime, isPreAuthUrl);
		StringBuilder stringBuilder = new StringBuilder();
		if (appendToQueryString)
		{
			stringBuilder.Append("&");
		}
		else
		{
			stringBuilder.Append("?");
		}
		stringBuilder.AppendFormat("{0}={1}", "guestaccesstoken", arg);
		stringBuilder.AppendFormat("&{0}={1}", isFolder ? "folderid" : "docid", text);
		if (num > 0)
		{
			stringBuilder.AppendFormat("&{0}={1}", "rev", num);
		}
		if (dateTime < DateTime.MaxValue)
		{
			string text2 = null;
			text2 = dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
			stringBuilder.AppendFormat("&{0}={1}", "expiration", HttpUtility.UrlEncode(text2));
		}
		if (isPreAuthUrl)
		{
			stringBuilder.AppendFormat("&{0}={1}", "userid", userId);
			stringBuilder.AppendFormat("&{0}={1}", "authurl", true);
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableNeverAuth, null, null))
			{
				ULS.SendTraceTag(20256973u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPShareByLinkHelper::FormQueryString - EnableNeverAuth feature is enabled. Setting NeverAuthParam to true");
				stringBuilder.AppendFormat("&{0}={1}", "NeverAuth", true);
			}
			else
			{
				ULS.SendTraceTag(20256974u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPShareByLinkHelper::FormQueryString - EnableNeverAuth feature is disabled. Not setting NeverAuthParam for the query");
			}
		}
		if (wacDataList != null)
		{
			foreach (string key in wacDataList.Keys)
			{
				stringBuilder.AppendFormat("&{0}={1}", SPHttpUtility.UrlKeyValueEncode(key), SPHttpUtility.UrlKeyValueEncode(wacDataList[key]));
			}
		}
		return stringBuilder.ToString();
	}

	internal static void EnsureAnonymousLinkExpiration(SPSiteSubscription siteSubscription, ref DateTime? expiration)
	{
		int num = siteSubscription?.SharingSettings.AnonymousLinkExpirationInDays ?? SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription);
		if (num <= 0)
		{
			ULS.SendTraceTag(20256983u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Admin did not enforce anonymous links expiration.");
			SPReliabilityMonitorBase.WriteUsageTag(20256984u, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Admin did not enforce anonymous links expiration.");
			return;
		}
		DateTime dateTime = DateTime.UtcNow.AddDays(num);
		if (!expiration.HasValue)
		{
			expiration = dateTime.ToUniversalTime();
			string text = string.Format(CultureInfo.InvariantCulture, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Expiration date is null, setting it to '{0}', according to admin specified required expiration in {1} days.", new object[2] { dateTime, num });
			ULS.SendTraceTag(20256985u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
			SPReliabilityMonitorBase.WriteUsageTag(20256986u, text);
		}
		else if (expiration > dateTime)
		{
			expiration = dateTime.ToUniversalTime();
			string text = string.Format(CultureInfo.InvariantCulture, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Requested expiration date '{0}' is later than admin required expiration, setting it to '{1}', according to admin specified required expiration in {2} days.", new object[3] { expiration, dateTime, num });
			ULS.SendTraceTag(20256987u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
			SPReliabilityMonitorBase.WriteUsageTag(20256988u, text);
		}
	}

	internal static bool IsFolder(SPSecurableObject securable)
	{
		if (securable == null)
		{
			return false;
		}
		if (!(securable is SPListItem sPListItem))
		{
			return false;
		}
		if (sPListItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
		{
			return !sPListItem.ServerRedirected;
		}
		return false;
	}

	internal static bool CheckSharingPrincipalSecurableAccess(SPWeb web, SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, Role role)
	{
		if (web == null || securable == null || sharingLinkPrincipal == null)
		{
			ULS.SendTraceTag(36455710u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to check permission to the hidden sharing links principal due to null arguments: web {0} securable {1}, sharingLinkPrincipal {2}", (web != null) ? web.ID.ToString() : "Null", (securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null", (sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString(CultureInfo.InvariantCulture) : "Null");
			return false;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPRoleDefinition roleDefinitionFromWeb = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, role);
			return CheckSharingPrincipalSecurableAccess(securable, sharingLinkPrincipal, roleDefinitionFromWeb);
		}
	}

	internal static bool CheckSharingPrincipalSecurableAccess(SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, SPRoleDefinition roleDefinition)
	{
		if (securable == null || sharingLinkPrincipal == null || roleDefinition == null)
		{
			ULS.SendTraceTag(36455711u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to check permission to the hidden sharing links principal due to null arguments: securable {0}, sharingLinkPrincipal {1}, roleDefinition {2}", (securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null", (sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString(CultureInfo.InvariantCulture) : "Null", (roleDefinition != null) ? roleDefinition.Id.ToString(CultureInfo.InvariantCulture) : "Null");
			return false;
		}
		return securable.IsPrincipalAssignedToRole(sharingLinkPrincipal.ID, roleDefinition.Id);
	}

	internal static bool EnsureSharingPrincipalsSecurableAccess(SPWeb web, SPShare share, bool newShare, SPWeb systemWeb = null, bool preventACLPropagation = false)
	{
		if (web == null || share == null)
		{
			ULS.SendTraceTag(22057098u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant permission to the hidden sharing links principal due to null arguments: web {0}, share {1}", (web != null) ? web.ID.ToString() : "Null", (share != null) ? share.Id.ToString() : "Null");
			return false;
		}
		SPSecurableObject securable = share.SharedObject.Securable;
		SPPrincipal sharingLinkGuestPrincipal = share.GuestPrincipal;
		SPRoleDefinition guestPrincipalRoleDefinition = share.GuestPrincipalRoleDefinition;
		SPPrincipal sharingGroup = share.SharingGroup;
		SPRoleDefinition sharingGroupRoleDefinition = share.SharingGroupRoleDefinition;
		int guestPrincipalId = share.GuestPrincipalId;
		int guestPrincipalRoleDefinitionId = share.GuestPrincipalRoleDefinitionId;
		int sharingGroupId = share.SharingGroupId;
		int sharingGroupRoleDefinitionId = share.SharingGroupRoleDefinitionId;
		bool flag = share.ShareKind == SharingLinkKind.Flexible;
		bool flag2 = flag && (share.StoredFlagsValue & SPShareFlags.AllowAnonymous) == SPShareFlags.AllowAnonymous;
		int num = (flag2 ? share.StoredSharingGuestPrincipalIdValue : 0);
		int num2 = (flag2 ? share.StoredSharingGuestPrincipalRoleDefinitionIdValue : 0);
		int storedSharingGroupIdValue = share.StoredSharingGroupIdValue;
		int storedSharingGroupRoleDefinitionIdValue = share.StoredSharingGroupRoleDefinitionIdValue;
		bool hasUniqueRoleAssignments = securable.HasUniqueRoleAssignments;
		bool flag3 = hasUniqueRoleAssignments && flag && !newShare && num != 0 && num2 != 0 && (num != guestPrincipalId || num2 != guestPrincipalRoleDefinitionId) && securable.IsPrincipalAssignedToRole(num, num2);
		bool flag4 = hasUniqueRoleAssignments && flag && !newShare && storedSharingGroupIdValue != 0 && storedSharingGroupRoleDefinitionIdValue != 0 && (storedSharingGroupIdValue != sharingGroupId || storedSharingGroupRoleDefinitionIdValue != sharingGroupRoleDefinitionId) && securable.IsPrincipalAssignedToRole(storedSharingGroupIdValue, storedSharingGroupRoleDefinitionIdValue);
		bool flag5 = (!share.AllowAnonymous && sharingLinkGuestPrincipal == null) || (hasUniqueRoleAssignments && share.AllowAnonymous && sharingLinkGuestPrincipal != null && !newShare && securable.IsPrincipalAssignedToRole(guestPrincipalId, guestPrincipalRoleDefinitionId));
		bool flag6 = hasUniqueRoleAssignments && sharingGroup != null && !newShare && securable.IsPrincipalAssignedToRole(sharingGroupId, sharingGroupRoleDefinitionId);
		bool flag7 = flag5 && flag6;
		if (flag)
		{
			ULS.SendTraceTag(22057099u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Detected previous share permission states - hasUniqueRoleAssignments: {0}, AllowsAnonymous: {1}, SharingLinkGuestPrincipalId: {2},  SharingLinkGuestPrincipalRoleDefinitionId: {3},  SharingLinkGuestPrincipalRequiresUpdate: {4}, SharingLinkGroupPrincipalId: {5},  SharingLinkGroupPrincipalRoleDefinitionId: {6}, SharingLinkGroupPrincipalRequiresUpdate: {7}", hasUniqueRoleAssignments, flag2, num, num2, flag3, storedSharingGroupIdValue, storedSharingGroupRoleDefinitionIdValue, flag4);
		}
		ULS.SendTraceTag(22057100u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "New sharing permission states - hasUniqueRoleAssignments: {0}, AllowsAnonymous: {1}, SharingLinkGuestPrincipalId: {2},  SharingLinkGuestPrincipalRoleDefinitionId: {3},  SharingLinkGuestPrincipalReady: {4}, SharingLinkGroupPrincipalId: {5},  SharingLinkGroupPrincipalRoleDefinitionId: {6}, SharingLinkGroupPrincipalReady: {7}", hasUniqueRoleAssignments, share.AllowAnonymous, guestPrincipalId, guestPrincipalRoleDefinitionId, flag5, sharingGroupId, sharingGroupRoleDefinitionId, flag6);
		LogPerfTimeToULS("Checkpoint-AfterExistingPrincipalsCheck");
		if (!flag7)
		{
			if (!securable.HasUniqueRoleAssignments)
			{
				LogPerfTimeToULS("Start-BreakRoleInheritance");
				securable.BreakRoleInheritance(copyRoleAssignments: true);
				LogPerfTimeToULS("End-BreakRoleInheritance");
			}
			bool flag8 = IsFolder(securable) && (SPKillSwitch.IsActivated(AllowPreventingACLPropagationOnSharePrincipalsKillswitchId, "3/2/2018", "Sharing_AllowPreventingACLPropagationOnSharePrincipals") || !preventACLPropagation);
			List<SPBasePermissions> requiredPermsForPropagation = (flag8 ? SPSharingPermissionsHelper.GetRequiredPermissionsToPerformAclPropagation(web) : null);
			if (flag3)
			{
				securable.RoleAssignments.RemoveMembers(new int[1] { num }, num2, removeFromCurrentScopeOnly: false);
			}
			if (flag4)
			{
				securable.RoleAssignments.RemoveMembers(new int[1] { storedSharingGroupIdValue }, storedSharingGroupRoleDefinitionIdValue, removeFromCurrentScopeOnly: false);
			}
			if (!flag5)
			{
				SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sharingLinkGuestPrincipal);
				sPRoleAssignment.RoleDefinitionBindings.Add(guestPrincipalRoleDefinition);
				securable.RoleAssignments.AddToCurrentScopeAndBelow(sPRoleAssignment, flag8, requiredPermsForPropagation);
				if (share.SharedObject.Item != null)
				{
					if (systemWeb != null)
					{
						SPUserUtility.AddToLimitedAccessSystemGroup(systemWeb, share.SharedObject.Item, (SPUser)sharingLinkGuestPrincipal);
					}
					else
					{
						bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
						try
						{
							web.AllowUnsafeUpdates = true;
							SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWebInternal)
							{
								SPUserUtility.AddToLimitedAccessSystemGroup(systemWebInternal, share.SharedObject.Item, (SPUser)sharingLinkGuestPrincipal);
							});
						}
						finally
						{
							web.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				}
			}
			if (!flag6)
			{
				SPRoleAssignment sPRoleAssignment2 = new SPRoleAssignment(sharingGroup);
				sPRoleAssignment2.RoleDefinitionBindings.Add(sharingGroupRoleDefinition);
				securable.RoleAssignments.AddToCurrentScopeAndBelow(sPRoleAssignment2, flag8, requiredPermsForPropagation);
			}
			LogPerfTimeToULS("Checkpoint-AfterPrincipalsAdded");
			if (!flag5)
			{
				flag5 = securable.IsPrincipalAssignedToRole(sharingLinkGuestPrincipal.ID, guestPrincipalRoleDefinition.Id);
				if (flag5)
				{
					ULS.SendTraceTag(22057101u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully granted {0} permission to sharing links guest principal '{1}'", guestPrincipalRoleDefinition.Name, sharingLinkGuestPrincipal.Name);
				}
				else
				{
					ULS.SendTraceTag(22057102u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant {0} permission to the hidden sharing links guest principal '{1}'", guestPrincipalRoleDefinition.Name, sharingLinkGuestPrincipal.Name);
				}
			}
			if (!flag6)
			{
				flag6 = securable.IsPrincipalAssignedToRole(sharingGroup.ID, sharingGroupRoleDefinition.Id);
				if (flag6)
				{
					ULS.SendTraceTag(22057103u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully granted {0} permission to sharing links group '{1}'", sharingGroupRoleDefinition.Name, sharingGroup.Name);
				}
				else
				{
					ULS.SendTraceTag(22057104u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant {0} permission to the hidden sharing links group '{1}'", sharingGroupRoleDefinition.Name, sharingGroup.Name);
				}
			}
			flag7 = flag5 && flag6;
			LogPerfTimeToULS("Checkpoint-AfterPrincipalsVerified");
		}
		return flag7;
	}

	internal static bool EnsureSharingPrincipalSecurableAccess(SPWeb web, SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, SPRoleDefinition roleDefinition, bool preventACLPropagation = false)
	{
		if (web == null || securable == null || sharingLinkPrincipal == null || roleDefinition == null)
		{
			ULS.SendTraceTag(20256989u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant permission to the hidden sharing links principal due to null arguments: web {0}, securable {1}, sharingLinkPrincipal {2}, roleDefinition {3}", (web != null) ? web.ID.ToString() : "Null", (securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null", (sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString(CultureInfo.InvariantCulture) : "Null", (roleDefinition != null) ? roleDefinition.Id.ToString(CultureInfo.InvariantCulture) : "Null");
			return false;
		}
		bool flag = securable.IsPrincipalAssignedToRole(sharingLinkPrincipal.ID, roleDefinition.Id);
		if (!flag)
		{
			bool flag2 = IsFolder(securable) && (SPKillSwitch.IsActivated(AllowPreventingACLPropagationOnSharePrincipalsKillswitchId, "3/2/2018", "Sharing_AllowPreventingACLPropagationOnSharePrincipals") || !preventACLPropagation);
			SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sharingLinkPrincipal);
			sPRoleAssignment.RoleDefinitionBindings.Add(roleDefinition);
			List<SPBasePermissions> requiredPermsForPropagation = (flag2 ? SPSharingPermissionsHelper.GetRequiredPermissionsToPerformAclPropagation(web) : null);
			if (!securable.HasUniqueRoleAssignments)
			{
				securable.BreakRoleInheritance(copyRoleAssignments: true);
			}
			if (securable.RoleAssignments.TryGetByPrincipalId(sharingLinkPrincipal.ID) != null)
			{
				securable.RoleAssignments.Remove(sharingLinkPrincipal);
			}
			securable.RoleAssignments.AddToCurrentScopeAndBelow(sPRoleAssignment, flag2, requiredPermsForPropagation);
			SPListItem item = securable as SPListItem;
			SPUser user = sharingLinkPrincipal as SPUser;
			if (item != null && user != null)
			{
				bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
				try
				{
					web.AllowUnsafeUpdates = true;
					SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite systemSite, SPWeb systemWebInternal)
					{
						SPUserUtility.AddToLimitedAccessSystemGroup(systemWebInternal, item, user);
					});
				}
				finally
				{
					web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			flag = securable.IsPrincipalAssignedToRole(sharingLinkPrincipal.ID, roleDefinition.Id);
			if (flag)
			{
				ULS.SendTraceTag(20256990u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully granted {0} permission to sharing links principal '{1}'", roleDefinition.Name, sharingLinkPrincipal.Name);
			}
			else
			{
				ULS.SendTraceTag(20256991u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant {0} permission to the hidden sharing links principal '{1}'", roleDefinition.Name, sharingLinkPrincipal.Name);
			}
		}
		return flag;
	}

	internal static bool EnsureSharingPrincipalSecurableAccess(SPWeb web, SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, Role role, bool preventACLPropagation = false)
	{
		if (web == null || securable == null || sharingLinkPrincipal == null)
		{
			ULS.SendTraceTag(20256992u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant permission to the hidden sharing links principal due to null arguments: Web {0}, Securable {1}, SharingLinkPrincipal {2}", (web != null) ? web.ID.ToString() : "Null", (securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null", (sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString() : "Null");
			return false;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPRoleDefinition roleDefinitionFromWeb = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, role);
			return EnsureSharingPrincipalSecurableAccess(web, securable, sharingLinkPrincipal, roleDefinitionFromWeb, preventACLPropagation);
		}
	}

	internal static bool GetShareByLinkFailureReason(Exception ex, out ShareByLinkFailureReason r)
	{
		if (ex.Data != null && ex.Data.Contains("ShareByLinkFailureReason") && Enum.TryParse<ShareByLinkFailureReason>(ex.Data["ShareByLinkFailureReason"].ToString(), out var result))
		{
			r = result;
			return true;
		}
		r = ShareByLinkFailureReason.None;
		return false;
	}

	internal static void LogPerfTimeToULS(string LocationName)
	{
		ULS.SendTraceTag(22095628u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}: SWTicks '{1}', SWFrequency '{2}'", LocationName, Stopwatch.GetTimestamp(), Stopwatch.Frequency);
	}

	internal static string GenerateClickThroughId()
	{
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		byte[] array = new byte[8];
		rNGCryptoServiceProvider.GetBytes(array);
		ulong num = BitConverter.ToUInt64(array, 0);
		StringBuilder stringBuilder = new StringBuilder(6);
		do
		{
			stringBuilder.Append(base62Chars[num % 62]);
			num /= 62;
		}
		while (stringBuilder.Length < 6);
		return stringBuilder.ToString();
	}

	internal static bool GenerateShareTokenURLsFlightEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GenerateShareTokenURLs);
		}
		return false;
	}

	internal static bool AnonymousFileLinkUseLinkClaim()
	{
		return SPGlobal.IsSPO;
	}

	internal static bool LinkClaimAnonymousLinkUseSessionFlightEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LinkClaimAnonymousLinkUseSession);
		}
		return false;
	}

	internal static bool CSLSupportsPasswordsFlightEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CSLSupportsPasswords);
		}
		return false;
	}

	internal static bool SharingLinkSupportsDeepLinkFlightEnabled()
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingLinkSupportsDeepLink))
		{
			return LinkClaimAnonymousLinkUseSessionFlightEnabled();
		}
		return false;
	}

	internal static string GenerateGuestAccessToken(SPWeb web, string uniqueIDString, int userId, int groupId, DateTime expiration, bool isPreAuthUrl)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		byte[] hashData = GetHashData(uniqueIDString, userId, groupId, isPreAuthUrl);
		string str = web.GenerateHash(hashData, SharingLinkHashType, expiration);
		return HttpUtility.UrlEncode(str);
	}

	internal static bool ValidateGuestAccessToken(SPWeb web, string guestAccessToken, string uniqueIDString, int userId, int groupId, DateTime expiration, bool isPreAuthUrl)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		byte[] hashData = GetHashData(uniqueIDString, userId, groupId, isPreAuthUrl);
		return web.ValidateHash(guestAccessToken, hashData, SharingLinkHashType, expiration);
	}

	internal static bool ValidateExpiration(SPSiteSubscription subscription, SharingLinkInfo sharingLinkInfo)
	{
		if (sharingLinkInfo == null)
		{
			throw new ArgumentNullException("sharingLinkInfo");
		}
		DateTime updatedShareExpirationDateTime;
		if (sharingLinkInfo.LinkKind == SharingLinkKind.AnonymousView || sharingLinkInfo.LinkKind == SharingLinkKind.AnonymousEdit)
		{
			return ValidateAnonymousLinkExpiration(subscription, sharingLinkInfo.ExpirationDateTime, sharingLinkInfo.ExpirationModifiedDate, out updatedShareExpirationDateTime);
		}
		return true;
	}

	internal static bool ValidateExpiration(SPSiteSubscription subscription, SPShare share)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		DateTime updatedShareExpirationDateTime;
		if (share.AllowAnonymous)
		{
			return ValidateAnonymousLinkExpiration(subscription, share.ExpirationDateTime, share.ExpirationModifiedDateTime, out updatedShareExpirationDateTime);
		}
		return true;
	}

	internal static bool ValidateAnonymousLinkExpiration(SPSiteSubscription subscription, DateTime? shareExpirationDateTime, DateTime? shareExpirationModifiedDateTime, out DateTime updatedShareExpirationDateTime)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPShareByLinkHelper.ValidateAnonymousLinkExpiration", TaggingUtilities.ReserveTag(20258816u), TaggingUtilities.ReserveTag(20258817u), TaggingUtilities.ReserveTag(20258818u)))
		{
			DateTime utcNow = DateTime.UtcNow;
			if (shareExpirationDateTime.HasValue && utcNow > shareExpirationDateTime.Value.ToUniversalTime())
			{
				updatedShareExpirationDateTime = shareExpirationDateTime.Value.ToUniversalTime();
				string text = string.Format(CultureInfo.InvariantCulture, "ValidateAnonymousLinkExpiration: anonymous link expired with expiration date on sharing link: '{0}'", new object[1] { shareExpirationDateTime.Value.ToUniversalTime() });
				ULS.SendTraceTag(20258819u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20258820u), text);
				return false;
			}
			int num = subscription?.SharingSettings.AnonymousLinkExpirationInDays ?? SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(subscription);
			DateTime dateTime = subscription?.SharingSettings.AnonymousLinksExpirationModifiedDate ?? SPCollaborationTypesHelper.GetAnonymousLinksExpirationModifiedDate(subscription);
			ULS.SendTraceTag(20256995u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.ValidateAnonymousLinkExpiration: adminRequiredExpirationInDays is {0}, date when admin sets the requirement is '{1}'", num, dateTime);
			if (num != -1)
			{
				DateTime maxValue = DateTime.MaxValue;
				uint num2 = 0u;
				string text;
				if (shareExpirationModifiedDateTime.HasValue)
				{
					DateTime dateTime2 = shareExpirationModifiedDateTime.Value.ToUniversalTime();
					DateTime dateTime3 = shareExpirationDateTime.GetValueOrDefault(DateTime.MaxValue).ToUniversalTime();
					double totalDays = (dateTime3 - dateTime2).TotalDays;
					text = string.Format(CultureInfo.InvariantCulture, "Anonymous link was created on '{0}', which was {1} the admin set the required expiration on '{2}'.", new object[3]
					{
						(dateTime2 >= dateTime) ? "after" : "before",
						dateTime2,
						dateTime
					});
					if ((double)num >= totalDays)
					{
						maxValue = dateTime3;
						text += string.Format(CultureInfo.InvariantCulture, "Validate using expiration date '{0}' on the sharing link", new object[1] { dateTime3 });
						num2 = TaggingUtilities.ReserveTag(23372037u);
					}
					else
					{
						maxValue = dateTime2.AddDays(num).ToUniversalTime();
						text += string.Format(CultureInfo.InvariantCulture, "Validate using expiration date calculated from sharing link item modification date '{0}' and admin required expiration days '{1}', results in expiration date '{2}'", new object[3] { dateTime2, num, maxValue });
						num2 = TaggingUtilities.ReserveTag(23372038u);
					}
				}
				else
				{
					maxValue = dateTime.AddDays(num).ToUniversalTime();
					text = "Anonymous link was created without sharing link info, or without expiration modification date information.";
					text += string.Format(CultureInfo.InvariantCulture, "Validate using date calculated from the date when admin sets the expiration requirement ({0}) and the number of expiration days({1}), results in '{2}'", new object[3] { dateTime, num, maxValue });
					num2 = TaggingUtilities.ReserveTag(23372039u);
				}
				updatedShareExpirationDateTime = maxValue.ToUniversalTime();
				if (utcNow > maxValue)
				{
					text += string.Format(CultureInfo.InvariantCulture, "SPSharedByLinkHelpers.ValidateAnonymousLinkExpiration(): Failed the admin required anonymous link expiration. CurrentTime '{0}', expirationDate '{1}", new object[2] { utcNow, maxValue });
					ULS.SendTraceTag(20258824u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					sPReliabilityMonitor.ExpectedFailure(num2, text);
					return false;
				}
			}
			else
			{
				updatedShareExpirationDateTime = shareExpirationDateTime.GetValueOrDefault(DateTime.MaxValue).ToUniversalTime();
			}
			sPReliabilityMonitor.Success();
		}
		return true;
	}

	private static byte[] GetHashData(string uniqueIDString, int userId, int groupId, bool isPreAuthUrl)
	{
		if (string.IsNullOrEmpty(uniqueIDString))
		{
			throw SPUtility.GetStandardArgumentNullException("uniqueIDString");
		}
		if (userId < 0)
		{
			throw SPUtility.GetStandardArgumentException("userId");
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(uniqueIDString);
		int num = 4 + bytes.Length;
		if (groupId > 0)
		{
			num += 4;
		}
		if (isPreAuthUrl)
		{
			num++;
		}
		byte[] array = new byte[num];
		int num2 = 0;
		Array.Copy(BitConverter.GetBytes(userId), 0, array, num2, 4);
		num2 += 4;
		if (groupId > 0)
		{
			Array.Copy(BitConverter.GetBytes(groupId), 0, array, num2, 4);
			num2 += 4;
		}
		Array.Copy(bytes, 0, array, num2, bytes.Length);
		num2 += bytes.Length;
		if (isPreAuthUrl)
		{
			Array.Copy(BitConverter.GetBytes(value: true), 0, array, num2, 1);
		}
		return array;
	}

	internal static void HandlePasswordRequiredResponse(HttpContext context)
	{
	}
}
