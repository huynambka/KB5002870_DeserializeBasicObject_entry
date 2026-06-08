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
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EA5 RID: 7845
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPShareByLinkHelper
	{
		// Token: 0x06013693 RID: 79507 RVA: 0x00776C05 File Offset: 0x00774E05
		internal static string GetGuestUserDisplayName(SPWeb web, bool isReadWrite)
		{
			if (isReadWrite)
			{
				return SPResource.GetString(web.LanguageCulture, "ShareByLinkGuestContributor", new object[0]);
			}
			return SPResource.GetString(web.LanguageCulture, "ShareByLinkGuestReader", new object[0]);
		}

		// Token: 0x06013694 RID: 79508 RVA: 0x00776C38 File Offset: 0x00774E38
		internal static string GetGuestUserLogin(bool isReadWrite, Guid uniqueId, SPShareByLinkHelper.SharingType type)
		{
			StringBuilder stringBuilder = new StringBuilder("SHAREPOINT\\");
			stringBuilder.Append(isReadWrite ? "writer_" : "reader_");
			if (type != SPShareByLinkHelper.SharingType.Default)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				int num = (int)type;
				stringBuilder2.Append(num.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append("_");
			}
			stringBuilder.Append(uniqueId.ToString("N"));
			return stringBuilder.ToString();
		}

		// Token: 0x06013695 RID: 79509 RVA: 0x00776CA4 File Offset: 0x00774EA4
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
					if (num2 != -1)
					{
						strQuery = strQuery.Substring(0, num + "?guestaccesstoken=".Length) + strQuery.Substring(num2);
					}
					else
					{
						strQuery = strQuery.Substring(0, num + "?guestaccesstoken=".Length);
					}
				}
			}
			return strQuery;
		}

		// Token: 0x06013696 RID: 79510 RVA: 0x00776D28 File Offset: 0x00774F28
		internal static SPUser GetGuestUser(SPWeb web, bool isReadWrite, Guid uniqueId, SPShareByLinkHelper.SharingType type)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, uniqueId, type);
			return web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
		}

		// Token: 0x06013697 RID: 79511 RVA: 0x00776D5C File Offset: 0x00774F5C
		internal static SPUser GetGuestUserFromRoleAssignments(bool isReadWrite, ISPShareableByLinkObject shareableObject, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SPBasePermissions permissions)
		{
			SPUser spuser = null;
			permissions = SPBasePermissions.EmptyMask;
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, shareableObject.UniqueId, type);
			if (roleAssignments == null)
			{
				roleAssignments = shareableObject.Item.RoleAssignments;
			}
			foreach (object obj in roleAssignments)
			{
				SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
				SPPrincipal member = sproleAssignment.Member;
				if (member.PrincipalType == SPPrincipalType.User)
				{
					SPUser spuser2 = member as SPUser;
					if (spuser2 != null && spuser2.IsShareByLinkGuestUser && guestUserLogin.Equals(spuser2.LoginName, StringComparison.OrdinalIgnoreCase))
					{
						spuser = spuser2;
						permissions = SPSharingPermissionsHelper.GetCombinedPermissionsFromRoleBindings(sproleAssignment.RoleDefinitionBindings);
						break;
					}
				}
			}
			return spuser;
		}

		// Token: 0x06013698 RID: 79512 RVA: 0x00776E20 File Offset: 0x00775020
		internal static SPShareByLinkHelper.SharingType GetLinkType(SPUser user)
		{
			string loginName = user.LoginName;
			int num = loginName.IndexOf('_');
			int num2 = -1;
			if (num == -1)
			{
				ULS.SendTraceTag(20256966U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkType : Unable to parse LoginName");
				return SPShareByLinkHelper.SharingType.Default;
			}
			if (num != -1 && loginName.Length > num + 1)
			{
				num2 = loginName.IndexOf('_', num + 1);
			}
			if (num2 == -1 || num + 1 >= num2)
			{
				return SPShareByLinkHelper.SharingType.Default;
			}
			int num3;
			try
			{
				num3 = int.Parse(loginName.Substring(num + 1, num2 - num - 1), CultureInfo.InvariantCulture);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(20256967U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkType : Unable to parse a valid type in LoginName. Exception: {0}", new object[] { ex });
				return SPShareByLinkHelper.SharingType.Default;
			}
			if (num3 < 0 || num3 >= 3)
			{
				return SPShareByLinkHelper.SharingType.Default;
			}
			return (SPShareByLinkHelper.SharingType)num3;
		}

		// Token: 0x06013699 RID: 79513 RVA: 0x00776EE8 File Offset: 0x007750E8
		internal static bool GetLinkDetailsFromUserName(string username, out Guid sharedObjectId, out Guid shareId, out SharingLinkKind linkKind, out bool isFormsLink)
		{
			sharedObjectId = Guid.Empty;
			shareId = Guid.Empty;
			linkKind = SharingLinkKind.Uninitialized;
			isFormsLink = false;
			bool flag;
			try
			{
				string[] array = username.Split(new char[] { '_' });
				switch (array.Count<string>())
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
					flag = true;
					break;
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
					flag = true;
					break;
				}
				default:
					ULS.SendTraceTag(23208129U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkDetailsFromUserName : Username is not in correct format for extracting Guest Sharing User information.");
					flag = false;
					break;
				}
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(23208130U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.GetLinkDetailsFromUserName : Unable to parse shared object Id or share type from username. Exception: {0}", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601369A RID: 79514 RVA: 0x00777038 File Offset: 0x00775238
		internal static bool IsShareByLinkUser(string username)
		{
			bool flag = false;
			try
			{
				if (!string.IsNullOrEmpty(username) && Regex.IsMatch(username, SPShareByLinkHelper.GuestUserLoginNamePattern, RegexOptions.IgnoreCase))
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256968U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "IsShareByLinkUser : Exception encountered: '{0}'. Username: <name>{1}</name>.", new object[]
				{
					ex.ToString(),
					username
				});
			}
			return flag;
		}

		// Token: 0x0601369B RID: 79515 RVA: 0x007770A0 File Offset: 0x007752A0
		internal static ISPShareableByLinkObject GetISPShareableByLinkObject(SPListItem item)
		{
			ISPShareableByLinkObject ispshareableByLinkObject = item.File;
			if (ispshareableByLinkObject == null)
			{
				ispshareableByLinkObject = item.Folder;
			}
			return ispshareableByLinkObject;
		}

		// Token: 0x0601369C RID: 79516 RVA: 0x007770C0 File Offset: 0x007752C0
		internal static ISPShareableByLinkObject GetISPShareableByLinkObject(SPWeb web, Guid objUniqueId, bool isFolder)
		{
			ISPShareableByLinkObject ispshareableByLinkObject;
			if (isFolder)
			{
				SPFolder folder = web.GetFolder(objUniqueId);
				ispshareableByLinkObject = folder;
			}
			else
			{
				SPFile file = web.GetFile(objUniqueId);
				ispshareableByLinkObject = file;
			}
			return ispshareableByLinkObject;
		}

		// Token: 0x0601369D RID: 79517 RVA: 0x007770EC File Offset: 0x007752EC
		internal static ISPShareableByLinkObject GetISPShareableByLinkObject(SPSecurableObject securableObject)
		{
			ISPShareableByLinkObject ispshareableByLinkObject = null;
			SPListItem splistItem = securableObject as SPListItem;
			if (splistItem != null)
			{
				ispshareableByLinkObject = splistItem.File;
				if (ispshareableByLinkObject == null)
				{
					ispshareableByLinkObject = splistItem.Folder;
				}
			}
			else
			{
				ISPShareableByLinkObject ispshareableByLinkObject2 = securableObject as ISPShareableByLinkObject;
				if (ispshareableByLinkObject2 != null && securableObject.GetType().IsClass)
				{
					ispshareableByLinkObject = ispshareableByLinkObject2;
				}
			}
			return ispshareableByLinkObject;
		}

		// Token: 0x0601369E RID: 79518 RVA: 0x00777134 File Offset: 0x00775334
		internal static ISPShareableObject GetISPShareableObject(SPSecurableObject securableObject)
		{
			ISPShareableObject ispshareableObject = null;
			SPListItem splistItem = securableObject as SPListItem;
			if (splistItem != null)
			{
				ispshareableObject = splistItem.File;
				if (ispshareableObject == null)
				{
					ispshareableObject = splistItem.Folder;
				}
			}
			else
			{
				ISPShareableObject ispshareableObject2 = securableObject as ISPShareableObject;
				if (ispshareableObject2 != null && securableObject.GetType().IsClass)
				{
					ispshareableObject = ispshareableObject2;
				}
			}
			return ispshareableObject;
		}

		// Token: 0x0601369F RID: 79519 RVA: 0x0077717C File Offset: 0x0077537C
		internal static SharingLinkKind DetermineLinkKind(SPShareByLinkHelper.SharingType type, bool isReadWrite)
		{
			SharingLinkKind sharingLinkKind = SharingLinkKind.Uninitialized;
			switch (type)
			{
			case SPShareByLinkHelper.SharingType.Default:
				sharingLinkKind = (isReadWrite ? SharingLinkKind.AnonymousEdit : SharingLinkKind.AnonymousView);
				break;
			case SPShareByLinkHelper.SharingType.Organization:
				sharingLinkKind = (isReadWrite ? SharingLinkKind.OrganizationEdit : SharingLinkKind.OrganizationView);
				break;
			}
			return sharingLinkKind;
		}

		// Token: 0x060136A0 RID: 79520 RVA: 0x007771B4 File Offset: 0x007753B4
		internal static bool DetermineLinkType(SharingLinkKind linkKind, out SPShareByLinkHelper.SharingType sharingType, out bool isReadWrite)
		{
			sharingType = SPShareByLinkHelper.SharingType.Default;
			isReadWrite = false;
			switch (linkKind)
			{
			case SharingLinkKind.OrganizationView:
				sharingType = SPShareByLinkHelper.SharingType.Organization;
				isReadWrite = false;
				return true;
			case SharingLinkKind.OrganizationEdit:
				sharingType = SPShareByLinkHelper.SharingType.Organization;
				isReadWrite = true;
				return true;
			case SharingLinkKind.AnonymousView:
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isReadWrite = false;
				return true;
			case SharingLinkKind.AnonymousEdit:
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isReadWrite = true;
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060136A1 RID: 79521 RVA: 0x00777204 File Offset: 0x00775404
		internal static string FormSharingLink(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, int groupId, DateTime? expiration, SPShareByLinkHelper.SharingType type)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true));
			stringBuilder.Append("guestaccess.aspx");
			stringBuilder.Append(SPShareByLinkHelper.FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, groupId, expiration, type, false, null, false));
			return stringBuilder.ToString();
		}

		// Token: 0x060136A2 RID: 79522 RVA: 0x00777260 File Offset: 0x00775460
		internal static string FormPreAuthUrl(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, DateTime expiration)
		{
			int num = 0;
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true));
			stringBuilder.Append("download.aspx");
			stringBuilder.Append(SPShareByLinkHelper.FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, num, new DateTime?(expiration), SPShareByLinkHelper.SharingType.Default, false, null, true));
			return stringBuilder.ToString();
		}

		// Token: 0x060136A3 RID: 79523 RVA: 0x007772C0 File Offset: 0x007754C0
		internal static Uri FormDownloadLink(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, int groupId, DateTime expiration, SPShareByLinkHelper.SharingType type)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			StringBuilder stringBuilder = new StringBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true));
			stringBuilder.Append("download.aspx");
			stringBuilder.Append(SPShareByLinkHelper.FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, groupId, new DateTime?(expiration), type, false, null, false));
			return new Uri(stringBuilder.ToString());
		}

		// Token: 0x060136A4 RID: 79524 RVA: 0x00777325 File Offset: 0x00775525
		internal static Uri FormWOPILink(SPWeb web, bool isFolder, Guid uniqueId, SPWOPIAction wopiAction, SPShareByLinkHelper.SharingType type)
		{
			return SPShareByLinkHelper.FormWOPILink(web, isFolder, uniqueId, DateTime.MaxValue, wopiAction, type);
		}

		// Token: 0x060136A5 RID: 79525 RVA: 0x00777338 File Offset: 0x00775538
		internal static Uri FormWOPILink(SPWeb web, bool isFolder, Guid uniqueId, DateTime expiration, SPWOPIAction wopiAction, SPShareByLinkHelper.SharingType type)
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
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(true, uniqueId, type);
			bool flag = currentUser.LoginName.Equals(guestUserLogin);
			return SPShareByLinkHelper.FormWOPILink(web, flag, isFolder, uniqueId, currentUser.ID, expiration, wopiAction, type, null);
		}

		// Token: 0x060136A6 RID: 79526 RVA: 0x00777394 File Offset: 0x00775594
		internal static Uri FormWOPILink(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, DateTime expiration, SPWOPIAction wopiAction, SPShareByLinkHelper.SharingType type, NameValueCollection wacDataList)
		{
			int num = 0;
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true));
			stringBuilder.Append("WopiFrame.aspx");
			stringBuilder.Append(SPShareByLinkHelper.FormQueryString(web, isReadWrite, isFolder, uniqueId, userId, num, new DateTime?(expiration), type, false, wacDataList, false));
			return new Uri(SPWOPIHost.AppendWOPIActionToUrl(stringBuilder.ToString(), wopiAction));
		}

		// Token: 0x060136A7 RID: 79527 RVA: 0x0077740C File Offset: 0x0077560C
		private static string FormQueryString(SPWeb web, bool isReadWrite, bool isFolder, Guid uniqueId, int userId, int groupId, DateTime? expiration, SPShareByLinkHelper.SharingType type, bool appendToQueryString = false, NameValueCollection wacDataList = null, bool isPreAuthUrl = false)
		{
			int num = 0;
			if (type < SPShareByLinkHelper.SharingType.Default || type >= SPShareByLinkHelper.SharingType.Max)
			{
				throw new NotSupportedException();
			}
			string text;
			if (type != SPShareByLinkHelper.SharingType.Default)
			{
				int num2 = (int)type;
				text = num2.ToString(CultureInfo.InvariantCulture) + "_";
			}
			else
			{
				text = string.Empty;
			}
			DateTime dateTime = expiration ?? DateTime.MaxValue;
			text = text + (isReadWrite ? "1" : "0") + uniqueId.ToString("N");
			if (type == SPShareByLinkHelper.SharingType.Organization)
			{
				userId = 0;
			}
			if (groupId > 0)
			{
				num = 1;
			}
			string text2 = SPShareByLinkHelper.GenerateGuestAccessToken(web, text, userId, groupId, dateTime, isPreAuthUrl);
			StringBuilder stringBuilder = new StringBuilder();
			if (appendToQueryString)
			{
				stringBuilder.Append("&");
			}
			else
			{
				stringBuilder.Append("?");
			}
			stringBuilder.AppendFormat("{0}={1}", "guestaccesstoken", text2);
			stringBuilder.AppendFormat("&{0}={1}", isFolder ? "folderid" : "docid", text);
			if (num > 0)
			{
				stringBuilder.AppendFormat("&{0}={1}", "rev", num);
			}
			if (dateTime < DateTime.MaxValue)
			{
				string text3 = dateTime.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
				stringBuilder.AppendFormat("&{0}={1}", "expiration", HttpUtility.UrlEncode(text3));
			}
			if (isPreAuthUrl)
			{
				stringBuilder.AppendFormat("&{0}={1}", "userid", userId);
				stringBuilder.AppendFormat("&{0}={1}", "authurl", true);
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EnableNeverAuth, null, null))
				{
					ULS.SendTraceTag(20256973U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPShareByLinkHelper::FormQueryString - EnableNeverAuth feature is enabled. Setting NeverAuthParam to true");
					stringBuilder.AppendFormat("&{0}={1}", "NeverAuth", true);
				}
				else
				{
					ULS.SendTraceTag(20256974U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPShareByLinkHelper::FormQueryString - EnableNeverAuth feature is disabled. Not setting NeverAuthParam for the query");
				}
			}
			if (wacDataList != null)
			{
				foreach (object obj in wacDataList.Keys)
				{
					string text4 = (string)obj;
					stringBuilder.AppendFormat("&{0}={1}", SPHttpUtility.UrlKeyValueEncode(text4), SPHttpUtility.UrlKeyValueEncode(wacDataList[text4]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060136A8 RID: 79528 RVA: 0x00777664 File Offset: 0x00775864
		internal static void EnsureAnonymousLinkExpiration(SPSiteSubscription siteSubscription, ref DateTime? expiration)
		{
			int num = ((siteSubscription != null) ? siteSubscription.SharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription));
			if (num <= 0)
			{
				ULS.SendTraceTag(20256983U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Admin did not enforce anonymous links expiration.");
				SPReliabilityMonitorBase.WriteUsageTag(20256984U, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Admin did not enforce anonymous links expiration.", null, default(Guid), null, null);
				return;
			}
			DateTime dateTime = DateTime.UtcNow.AddDays((double)num);
			if (expiration == null)
			{
				expiration = new DateTime?(dateTime.ToUniversalTime());
				string text = string.Format(CultureInfo.InvariantCulture, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Expiration date is null, setting it to '{0}', according to admin specified required expiration in {1} days.", new object[] { dateTime, num });
				ULS.SendTraceTag(20256985U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
				SPReliabilityMonitorBase.WriteUsageTag(20256986U, text, null, default(Guid), null, null);
				return;
			}
			if (expiration > dateTime)
			{
				expiration = new DateTime?(dateTime.ToUniversalTime());
				string text = string.Format(CultureInfo.InvariantCulture, "SPSharingByLinkHelper::EnsureAnonymousLinkExpiration(): Requested expiration date '{0}' is later than admin required expiration, setting it to '{1}', according to admin specified required expiration in {2} days.", new object[] { expiration, dateTime, num });
				ULS.SendTraceTag(20256987U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, text);
				SPReliabilityMonitorBase.WriteUsageTag(20256988U, text, null, default(Guid), null, null);
			}
		}

		// Token: 0x060136A9 RID: 79529 RVA: 0x007777E4 File Offset: 0x007759E4
		internal static bool IsFolder(SPSecurableObject securable)
		{
			if (securable == null)
			{
				return false;
			}
			SPListItem splistItem = securable as SPListItem;
			return splistItem != null && splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder && !splistItem.ServerRedirected;
		}

		// Token: 0x060136AA RID: 79530 RVA: 0x00777818 File Offset: 0x00775A18
		internal static bool CheckSharingPrincipalSecurableAccess(SPWeb web, SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, Role role)
		{
			if (web == null || securable == null || sharingLinkPrincipal == null)
			{
				ULS.SendTraceTag(36455710U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to check permission to the hidden sharing links principal due to null arguments: web {0} securable {1}, sharingLinkPrincipal {2}", new object[]
				{
					(web != null) ? web.ID.ToString() : "Null",
					(securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null",
					(sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString(CultureInfo.InvariantCulture) : "Null"
				});
				return false;
			}
			bool flag;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPRoleDefinition roleDefinitionFromWeb = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, role);
				flag = SPShareByLinkHelper.CheckSharingPrincipalSecurableAccess(securable, sharingLinkPrincipal, roleDefinitionFromWeb);
			}
			return flag;
		}

		// Token: 0x060136AB RID: 79531 RVA: 0x007778E8 File Offset: 0x00775AE8
		internal static bool CheckSharingPrincipalSecurableAccess(SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, SPRoleDefinition roleDefinition)
		{
			if (securable == null || sharingLinkPrincipal == null || roleDefinition == null)
			{
				ULS.SendTraceTag(36455711U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to check permission to the hidden sharing links principal due to null arguments: securable {0}, sharingLinkPrincipal {1}, roleDefinition {2}", new object[]
				{
					(securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null",
					(sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString(CultureInfo.InvariantCulture) : "Null",
					(roleDefinition != null) ? roleDefinition.Id.ToString(CultureInfo.InvariantCulture) : "Null"
				});
				return false;
			}
			return securable.IsPrincipalAssignedToRole(sharingLinkPrincipal.ID, roleDefinition.Id);
		}

		// Token: 0x060136AC RID: 79532 RVA: 0x007779B8 File Offset: 0x00775BB8
		internal static bool EnsureSharingPrincipalsSecurableAccess(SPWeb web, SPShare share, bool newShare, SPWeb systemWeb = null, bool preventACLPropagation = false)
		{
			if (web == null || share == null)
			{
				ULS.SendTraceTag(22057098U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant permission to the hidden sharing links principal due to null arguments: web {0}, share {1}", new object[]
				{
					(web != null) ? web.ID.ToString() : "Null",
					(share != null) ? share.Id.ToString() : "Null"
				});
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
				ULS.SendTraceTag(22057099U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Detected previous share permission states - hasUniqueRoleAssignments: {0}, AllowsAnonymous: {1}, SharingLinkGuestPrincipalId: {2},  SharingLinkGuestPrincipalRoleDefinitionId: {3},  SharingLinkGuestPrincipalRequiresUpdate: {4}, SharingLinkGroupPrincipalId: {5},  SharingLinkGroupPrincipalRoleDefinitionId: {6}, SharingLinkGroupPrincipalRequiresUpdate: {7}", new object[] { hasUniqueRoleAssignments, flag2, num, num2, flag3, storedSharingGroupIdValue, storedSharingGroupRoleDefinitionIdValue, flag4 });
			}
			ULS.SendTraceTag(22057100U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "New sharing permission states - hasUniqueRoleAssignments: {0}, AllowsAnonymous: {1}, SharingLinkGuestPrincipalId: {2},  SharingLinkGuestPrincipalRoleDefinitionId: {3},  SharingLinkGuestPrincipalReady: {4}, SharingLinkGroupPrincipalId: {5},  SharingLinkGroupPrincipalRoleDefinitionId: {6}, SharingLinkGroupPrincipalReady: {7}", new object[] { hasUniqueRoleAssignments, share.AllowAnonymous, guestPrincipalId, guestPrincipalRoleDefinitionId, flag5, sharingGroupId, sharingGroupRoleDefinitionId, flag6 });
			SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-AfterExistingPrincipalsCheck");
			if (!flag7)
			{
				if (!securable.HasUniqueRoleAssignments)
				{
					SPShareByLinkHelper.LogPerfTimeToULS("Start-BreakRoleInheritance");
					securable.BreakRoleInheritance(true);
					SPShareByLinkHelper.LogPerfTimeToULS("End-BreakRoleInheritance");
				}
				bool flag8 = SPShareByLinkHelper.IsFolder(securable) && (SPKillSwitch.IsActivated(SPShareByLinkHelper.AllowPreventingACLPropagationOnSharePrincipalsKillswitchId, "3/2/2018", "Sharing_AllowPreventingACLPropagationOnSharePrincipals") || !preventACLPropagation);
				List<SPBasePermissions> list = (flag8 ? SPSharingPermissionsHelper.GetRequiredPermissionsToPerformAclPropagation(web) : null);
				if (flag3)
				{
					securable.RoleAssignments.RemoveMembers(new int[] { num }, num2, false);
				}
				if (flag4)
				{
					securable.RoleAssignments.RemoveMembers(new int[] { storedSharingGroupIdValue }, storedSharingGroupRoleDefinitionIdValue, false);
				}
				if (!flag5)
				{
					SPRoleAssignment sproleAssignment = new SPRoleAssignment(sharingLinkGuestPrincipal);
					sproleAssignment.RoleDefinitionBindings.Add(guestPrincipalRoleDefinition);
					securable.RoleAssignments.AddToCurrentScopeAndBelow(sproleAssignment, flag8, list);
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
					SPRoleAssignment sproleAssignment2 = new SPRoleAssignment(sharingGroup);
					sproleAssignment2.RoleDefinitionBindings.Add(sharingGroupRoleDefinition);
					securable.RoleAssignments.AddToCurrentScopeAndBelow(sproleAssignment2, flag8, list);
				}
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-AfterPrincipalsAdded");
				if (!flag5)
				{
					flag5 = securable.IsPrincipalAssignedToRole(sharingLinkGuestPrincipal.ID, guestPrincipalRoleDefinition.Id);
					if (flag5)
					{
						ULS.SendTraceTag(22057101U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully granted {0} permission to sharing links guest principal '{1}'", new object[] { guestPrincipalRoleDefinition.Name, sharingLinkGuestPrincipal.Name });
					}
					else
					{
						ULS.SendTraceTag(22057102U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant {0} permission to the hidden sharing links guest principal '{1}'", new object[] { guestPrincipalRoleDefinition.Name, sharingLinkGuestPrincipal.Name });
					}
				}
				if (!flag6)
				{
					flag6 = securable.IsPrincipalAssignedToRole(sharingGroup.ID, sharingGroupRoleDefinition.Id);
					if (flag6)
					{
						ULS.SendTraceTag(22057103U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully granted {0} permission to sharing links group '{1}'", new object[] { sharingGroupRoleDefinition.Name, sharingGroup.Name });
					}
					else
					{
						ULS.SendTraceTag(22057104U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant {0} permission to the hidden sharing links group '{1}'", new object[] { sharingGroupRoleDefinition.Name, sharingGroup.Name });
					}
				}
				flag7 = flag5 && flag6;
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-AfterPrincipalsVerified");
			}
			return flag7;
		}

		// Token: 0x060136AD RID: 79533 RVA: 0x0077800C File Offset: 0x0077620C
		internal static bool EnsureSharingPrincipalSecurableAccess(SPWeb web, SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, SPRoleDefinition roleDefinition, bool preventACLPropagation = false)
		{
			if (web == null || securable == null || sharingLinkPrincipal == null || roleDefinition == null)
			{
				ULS.SendTraceTag(20256989U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant permission to the hidden sharing links principal due to null arguments: web {0}, securable {1}, sharingLinkPrincipal {2}, roleDefinition {3}", new object[]
				{
					(web != null) ? web.ID.ToString() : "Null",
					(securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null",
					(sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString(CultureInfo.InvariantCulture) : "Null",
					(roleDefinition != null) ? roleDefinition.Id.ToString(CultureInfo.InvariantCulture) : "Null"
				});
				return false;
			}
			bool flag = securable.IsPrincipalAssignedToRole(sharingLinkPrincipal.ID, roleDefinition.Id);
			if (!flag)
			{
				bool flag2 = SPShareByLinkHelper.IsFolder(securable) && (SPKillSwitch.IsActivated(SPShareByLinkHelper.AllowPreventingACLPropagationOnSharePrincipalsKillswitchId, "3/2/2018", "Sharing_AllowPreventingACLPropagationOnSharePrincipals") || !preventACLPropagation);
				SPRoleAssignment sproleAssignment = new SPRoleAssignment(sharingLinkPrincipal);
				sproleAssignment.RoleDefinitionBindings.Add(roleDefinition);
				List<SPBasePermissions> list = (flag2 ? SPSharingPermissionsHelper.GetRequiredPermissionsToPerformAclPropagation(web) : null);
				if (!securable.HasUniqueRoleAssignments)
				{
					securable.BreakRoleInheritance(true);
				}
				if (securable.RoleAssignments.TryGetByPrincipalId(sharingLinkPrincipal.ID) != null)
				{
					securable.RoleAssignments.Remove(sharingLinkPrincipal);
				}
				securable.RoleAssignments.AddToCurrentScopeAndBelow(sproleAssignment, flag2, list);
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
					ULS.SendTraceTag(20256990U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully granted {0} permission to sharing links principal '{1}'", new object[] { roleDefinition.Name, sharingLinkPrincipal.Name });
				}
				else
				{
					ULS.SendTraceTag(20256991U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant {0} permission to the hidden sharing links principal '{1}'", new object[] { roleDefinition.Name, sharingLinkPrincipal.Name });
				}
			}
			return flag;
		}

		// Token: 0x060136AE RID: 79534 RVA: 0x00778268 File Offset: 0x00776468
		internal static bool EnsureSharingPrincipalSecurableAccess(SPWeb web, SPSecurableObject securable, SPPrincipal sharingLinkPrincipal, Role role, bool preventACLPropagation = false)
		{
			if (web == null || securable == null || sharingLinkPrincipal == null)
			{
				ULS.SendTraceTag(20256992U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to grant permission to the hidden sharing links principal due to null arguments: Web {0}, Securable {1}, SharingLinkPrincipal {2}", new object[]
				{
					(web != null) ? web.ID.ToString() : "Null",
					(securable != null) ? securable.SecurableObjectImpl.ObjectId : "Null",
					(sharingLinkPrincipal != null) ? sharingLinkPrincipal.ID.ToString() : "Null"
				});
				return false;
			}
			bool flag;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPRoleDefinition roleDefinitionFromWeb = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, role);
				flag = SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(web, securable, sharingLinkPrincipal, roleDefinitionFromWeb, preventACLPropagation);
			}
			return flag;
		}

		// Token: 0x060136AF RID: 79535 RVA: 0x00778334 File Offset: 0x00776534
		internal static bool GetShareByLinkFailureReason(Exception ex, out ShareByLinkFailureReason r)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			if (ex.Data != null && ex.Data.Contains("ShareByLinkFailureReason") && Enum.TryParse<ShareByLinkFailureReason>(ex.Data["ShareByLinkFailureReason"].ToString(), out shareByLinkFailureReason))
			{
				r = shareByLinkFailureReason;
				return true;
			}
			r = ShareByLinkFailureReason.None;
			return false;
		}

		// Token: 0x060136B0 RID: 79536 RVA: 0x00778384 File Offset: 0x00776584
		internal static void LogPerfTimeToULS(string LocationName)
		{
			ULS.SendTraceTag(22095628U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}: SWTicks '{1}', SWFrequency '{2}'", new object[]
			{
				LocationName,
				Stopwatch.GetTimestamp(),
				Stopwatch.Frequency
			});
		}

		// Token: 0x060136B1 RID: 79537 RVA: 0x007783D0 File Offset: 0x007765D0
		internal static string GenerateClickThroughId()
		{
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			byte[] array = new byte[8];
			rngcryptoServiceProvider.GetBytes(array);
			ulong num = BitConverter.ToUInt64(array, 0);
			StringBuilder stringBuilder = new StringBuilder(6);
			do
			{
				stringBuilder.Append(SPShareByLinkHelper.base62Chars[(int)(checked((IntPtr)(num % 62UL)))]);
				num /= 62UL;
			}
			while (stringBuilder.Length < 6);
			return stringBuilder.ToString();
		}

		// Token: 0x060136B2 RID: 79538 RVA: 0x00778428 File Offset: 0x00776628
		internal static bool GenerateShareTokenURLsFlightEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GenerateShareTokenURLs);
		}

		// Token: 0x060136B3 RID: 79539 RVA: 0x00778442 File Offset: 0x00776642
		internal static bool AnonymousFileLinkUseLinkClaim()
		{
			return SPGlobal.IsSPO;
		}

		// Token: 0x060136B4 RID: 79540 RVA: 0x00778449 File Offset: 0x00776649
		internal static bool LinkClaimAnonymousLinkUseSessionFlightEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LinkClaimAnonymousLinkUseSession);
		}

		// Token: 0x060136B5 RID: 79541 RVA: 0x00778463 File Offset: 0x00776663
		internal static bool CSLSupportsPasswordsFlightEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CSLSupportsPasswords);
		}

		// Token: 0x060136B6 RID: 79542 RVA: 0x0077847D File Offset: 0x0077667D
		internal static bool SharingLinkSupportsDeepLinkFlightEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingLinkSupportsDeepLink) && SPShareByLinkHelper.LinkClaimAnonymousLinkUseSessionFlightEnabled();
		}

		// Token: 0x060136B7 RID: 79543 RVA: 0x007784A0 File Offset: 0x007766A0
		internal static string GenerateGuestAccessToken(SPWeb web, string uniqueIDString, int userId, int groupId, DateTime expiration, bool isPreAuthUrl)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			byte[] hashData = SPShareByLinkHelper.GetHashData(uniqueIDString, userId, groupId, isPreAuthUrl);
			string text = web.GenerateHash(hashData, SPShareByLinkHelper.SharingLinkHashType, expiration);
			return HttpUtility.UrlEncode(text);
		}

		// Token: 0x060136B8 RID: 79544 RVA: 0x007784E0 File Offset: 0x007766E0
		internal static bool ValidateGuestAccessToken(SPWeb web, string guestAccessToken, string uniqueIDString, int userId, int groupId, DateTime expiration, bool isPreAuthUrl)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			byte[] hashData = SPShareByLinkHelper.GetHashData(uniqueIDString, userId, groupId, isPreAuthUrl);
			return web.ValidateHash(guestAccessToken, hashData, SPShareByLinkHelper.SharingLinkHashType, expiration);
		}

		// Token: 0x060136B9 RID: 79545 RVA: 0x00778518 File Offset: 0x00776718
		internal static bool ValidateExpiration(SPSiteSubscription subscription, SharingLinkInfo sharingLinkInfo)
		{
			if (sharingLinkInfo == null)
			{
				throw new ArgumentNullException("sharingLinkInfo");
			}
			DateTime dateTime;
			return (sharingLinkInfo.LinkKind != SharingLinkKind.AnonymousView && sharingLinkInfo.LinkKind != SharingLinkKind.AnonymousEdit) || SPShareByLinkHelper.ValidateAnonymousLinkExpiration(subscription, sharingLinkInfo.ExpirationDateTime, sharingLinkInfo.ExpirationModifiedDate, out dateTime);
		}

		// Token: 0x060136BA RID: 79546 RVA: 0x0077855C File Offset: 0x0077675C
		internal static bool ValidateExpiration(SPSiteSubscription subscription, SPShare share)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			DateTime dateTime;
			return !share.AllowAnonymous || SPShareByLinkHelper.ValidateAnonymousLinkExpiration(subscription, share.ExpirationDateTime, share.ExpirationModifiedDateTime, out dateTime);
		}

		// Token: 0x060136BB RID: 79547 RVA: 0x00778598 File Offset: 0x00776798
		internal static bool ValidateAnonymousLinkExpiration(SPSiteSubscription subscription, DateTime? shareExpirationDateTime, DateTime? shareExpirationModifiedDateTime, out DateTime updatedShareExpirationDateTime)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPShareByLinkHelper.ValidateAnonymousLinkExpiration", TaggingUtilities.ReserveTag(20258816U), TaggingUtilities.ReserveTag(20258817U), TaggingUtilities.ReserveTag(20258818U), SPLogType.Engagement, null))
			{
				DateTime utcNow = DateTime.UtcNow;
				if (shareExpirationDateTime != null && utcNow > shareExpirationDateTime.Value.ToUniversalTime())
				{
					updatedShareExpirationDateTime = shareExpirationDateTime.Value.ToUniversalTime();
					string text = string.Format(CultureInfo.InvariantCulture, "ValidateAnonymousLinkExpiration: anonymous link expired with expiration date on sharing link: '{0}'", new object[] { shareExpirationDateTime.Value.ToUniversalTime() });
					ULS.SendTraceTag(20258819U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20258820U), text, null);
					return false;
				}
				int num = ((subscription != null) ? subscription.SharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(subscription));
				DateTime dateTime = ((subscription != null) ? subscription.SharingSettings.AnonymousLinksExpirationModifiedDate : SPCollaborationTypesHelper.GetAnonymousLinksExpirationModifiedDate(subscription));
				ULS.SendTraceTag(20256995U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHelper.ValidateAnonymousLinkExpiration: adminRequiredExpirationInDays is {0}, date when admin sets the requirement is '{1}'", new object[] { num, dateTime });
				if (num != -1)
				{
					DateTime dateTime2 = DateTime.MaxValue;
					string text;
					uint num2;
					if (shareExpirationModifiedDateTime != null)
					{
						DateTime dateTime3 = shareExpirationModifiedDateTime.Value.ToUniversalTime();
						DateTime dateTime4 = shareExpirationDateTime.GetValueOrDefault(DateTime.MaxValue).ToUniversalTime();
						double totalDays = (dateTime4 - dateTime3).TotalDays;
						text = string.Format(CultureInfo.InvariantCulture, "Anonymous link was created on '{0}', which was {1} the admin set the required expiration on '{2}'.", new object[]
						{
							(dateTime3 >= dateTime) ? "after" : "before",
							dateTime3,
							dateTime
						});
						if ((double)num >= totalDays)
						{
							dateTime2 = dateTime4;
							text += string.Format(CultureInfo.InvariantCulture, "Validate using expiration date '{0}' on the sharing link", new object[] { dateTime4 });
							num2 = TaggingUtilities.ReserveTag(23372037U);
						}
						else
						{
							dateTime2 = dateTime3.AddDays((double)num).ToUniversalTime();
							text += string.Format(CultureInfo.InvariantCulture, "Validate using expiration date calculated from sharing link item modification date '{0}' and admin required expiration days '{1}', results in expiration date '{2}'", new object[] { dateTime3, num, dateTime2 });
							num2 = TaggingUtilities.ReserveTag(23372038U);
						}
					}
					else
					{
						dateTime2 = dateTime.AddDays((double)num).ToUniversalTime();
						text = "Anonymous link was created without sharing link info, or without expiration modification date information.";
						text += string.Format(CultureInfo.InvariantCulture, "Validate using date calculated from the date when admin sets the expiration requirement ({0}) and the number of expiration days({1}), results in '{2}'", new object[] { dateTime, num, dateTime2 });
						num2 = TaggingUtilities.ReserveTag(23372039U);
					}
					updatedShareExpirationDateTime = dateTime2.ToUniversalTime();
					if (utcNow > dateTime2)
					{
						text += string.Format(CultureInfo.InvariantCulture, "SPSharedByLinkHelpers.ValidateAnonymousLinkExpiration(): Failed the admin required anonymous link expiration. CurrentTime '{0}', expirationDate '{1}", new object[] { utcNow, dateTime2 });
						ULS.SendTraceTag(20258824U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
						spreliabilityMonitor.ExpectedFailure(num2, text, null);
						return false;
					}
				}
				else
				{
					updatedShareExpirationDateTime = shareExpirationDateTime.GetValueOrDefault(DateTime.MaxValue).ToUniversalTime();
				}
				spreliabilityMonitor.Success(null);
			}
			return true;
		}

		// Token: 0x060136BC RID: 79548 RVA: 0x00778944 File Offset: 0x00776B44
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
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			byte[] bytes = utf8Encoding.GetBytes(uniqueIDString);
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
				Array.Copy(BitConverter.GetBytes(true), 0, array, num2, 1);
			}
			return array;
		}

		// Token: 0x060136BD RID: 79549 RVA: 0x007789F9 File Offset: 0x00776BF9
		internal static void HandlePasswordRequiredResponse(HttpContext context)
		{
		}

		// Token: 0x0400CA75 RID: 51829
		internal const string DummyGuestUserMembershipProvider = "g";

		// Token: 0x0400CA76 RID: 51830
		internal const string GuestAccessPage = "guestaccess.aspx";

		// Token: 0x0400CA77 RID: 51831
		internal const string DownloadPage = "download.aspx";

		// Token: 0x0400CA78 RID: 51832
		internal const string GuestAccessTokenParam = "guestaccesstoken";

		// Token: 0x0400CA79 RID: 51833
		internal const string GuestAccessTokenParamQ = "?guestaccesstoken=";

		// Token: 0x0400CA7A RID: 51834
		internal const string GuestAccessTokenParamAmp = "&guestaccesstoken=";

		// Token: 0x0400CA7B RID: 51835
		internal const string AuthKeyParam = "authkey";

		// Token: 0x0400CA7C RID: 51836
		internal const string DocIdParam = "docid";

		// Token: 0x0400CA7D RID: 51837
		internal const string FolderIdParam = "folderid";

		// Token: 0x0400CA7E RID: 51838
		internal const string TargetDocIdParam = "tdid";

		// Token: 0x0400CA7F RID: 51839
		internal const string TargetFolderIdParam = "tfid";

		// Token: 0x0400CA80 RID: 51840
		internal const string ForceDownloadParam = "download";

		// Token: 0x0400CA81 RID: 51841
		internal const string ExpirationTimeParam = "expiration";

		// Token: 0x0400CA82 RID: 51842
		internal const string UserIdParam = "userid";

		// Token: 0x0400CA83 RID: 51843
		internal const string IsPreAuthUrlParam = "authurl";

		// Token: 0x0400CA84 RID: 51844
		internal const string DoForceDownloadString = "1";

		// Token: 0x0400CA85 RID: 51845
		internal const string ReadOnlyString = "0";

		// Token: 0x0400CA86 RID: 51846
		internal const string ReadWriteString = "1";

		// Token: 0x0400CA87 RID: 51847
		internal const string NeverAuthParam = "NeverAuth";

		// Token: 0x0400CA88 RID: 51848
		internal const string LinkTokenSchemaRevisionParam = "rev";

		// Token: 0x0400CA89 RID: 51849
		internal const string ShareParam = "share";

		// Token: 0x0400CA8A RID: 51850
		internal const string EmailParam = "email";

		// Token: 0x0400CA8B RID: 51851
		private const string GuestUserLoginNamePrefix = "SHAREPOINT\\";

		// Token: 0x0400CA8C RID: 51852
		private const string GuestReaderLoginNameSuffix = "reader_";

		// Token: 0x0400CA8D RID: 51853
		private const string GuestWriterLoginNameSuffix = "writer_";

		// Token: 0x0400CA8E RID: 51854
		public const string ClickThroughLoggingQueryParam = "e";

		// Token: 0x0400CA8F RID: 51855
		public const string ClickThroughLoggingEngagementName = "DirectUrlEmailQS_Received";

		// Token: 0x0400CA90 RID: 51856
		public const string ClickThroughLoggingPropertyName = "DirectUrlEmailQS_Value";

		// Token: 0x0400CA91 RID: 51857
		public const string DocClickQosAndPerfLoggingQueryParam = "slrid";

		// Token: 0x0400CA92 RID: 51858
		public const string SharedLinkClickPerfAndReliabilityEngagementName = "ShareLinkClickE2E";

		// Token: 0x0400CA93 RID: 51859
		public const string SharedLinkClickPerfAndReliabilityStartTicksPropertyName = "ShareLinkClickE2EStartTicks_Value";

		// Token: 0x0400CA94 RID: 51860
		private static Guid SharingLinkHashType = new Guid("74AB5AED-E0FE-49E6-8226-71F69FCAB257");

		// Token: 0x0400CA95 RID: 51861
		private static string GuestUserLoginNamePattern = string.Format(CultureInfo.InvariantCulture, "{0}({1}|{2})[0-9A-F]{{8}}[-]?([0-9A-F]{{4}}[-]?){{3}}[0-9A-F]{{12}}$", new object[]
		{
			Regex.Escape("SHAREPOINT\\"),
			Regex.Escape("reader_"),
			Regex.Escape("writer_")
		});

		// Token: 0x0400CA96 RID: 51862
		private static readonly Guid AllowPreventingACLPropagationOnSharePrincipalsKillswitchId = new Guid("80A625DC-5A2C-410C-8387-BADC409879FD");

		// Token: 0x0400CA97 RID: 51863
		private static readonly char[] base62Chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz".ToCharArray();

		// Token: 0x02001EA6 RID: 7846
		internal enum SharingType
		{
			// Token: 0x0400CA99 RID: 51865
			Default,
			// Token: 0x0400CA9A RID: 51866
			Forms,
			// Token: 0x0400CA9B RID: 51867
			Organization,
			// Token: 0x0400CA9C RID: 51868
			Max
		}

		// Token: 0x02001EA7 RID: 7847
		internal enum ShareByLinkOptions
		{
			// Token: 0x0400CA9E RID: 51870
			None,
			// Token: 0x0400CA9F RID: 51871
			RemoveSharingLinkGroup
		}
	}
}
