using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Web;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.FileHandlerApi;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DocumentPreview;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal static class FileServiceHelper
{
	internal class TenantGeoHostnameInfo
	{
		public HashSet<string> TenantHostnames { get; set; }

		public HashSet<string> GeoHostnames { get; set; }
	}

	private static readonly char[] InvalidItemNameCharacters;

	private static readonly Guid AllowCookieAuthKillSwitch;

	private static readonly Guid VroomXGeoKillSwitch_IsSharingEnabled;

	private static readonly List<string> m_allowedFirstPartyAppsForAppDataCalls;

	private static readonly char[] groupEmailSplitter;

	private static readonly Guid RemoveCatalogsFromUrlKillSwitch;

	private static readonly Guid CalculateScaledDimensionsForMediaTaKillSwitch;

	private static readonly Guid AllowMultiGeoResultsKillSwitch;

	private static readonly Guid UseCommonCodeToCheckPreferenceKillSwitch;

	private static readonly Guid UseWebApplicationConfiguredMaxItemsKillSwitch;

	internal static bool AllowPercentAndPound { get; private set; }

	static FileServiceHelper()
	{
		AllowCookieAuthKillSwitch = Guid.Parse("06995897-92A1-4237-9F0E-E8DA3FD5560F");
		VroomXGeoKillSwitch_IsSharingEnabled = Guid.Parse("F1A2EB5E-F552-42B8-A996-4DE4ADFEDE52");
		m_allowedFirstPartyAppsForAppDataCalls = new List<string> { "8888c7b3-4afa-4740-9c6d-996d3a28b0b6", "21cc9b2a-2fea-4069-bd50-1896df7167de", "2655b0b2-e3d1-4f6b-b092-8e98f999ec11", "b50655cd-b4c8-443a-a4a5-0fe5389655ef", "aa37c646-e2ba-42c8-adc1-65cd6925def8" };
		groupEmailSplitter = new char[1] { '@' };
		RemoveCatalogsFromUrlKillSwitch = Guid.Parse("A1BC1ED2-4C35-4CB9-B539-1BE89D169322");
		CalculateScaledDimensionsForMediaTaKillSwitch = Guid.Parse("5f165ab1-4264-4494-b873-51824a4c02ea");
		AllowMultiGeoResultsKillSwitch = Guid.Parse("C2ACEADA-EE57-4347-BE08-746011566398");
		UseCommonCodeToCheckPreferenceKillSwitch = Guid.Parse("1870f96b-4634-44d6-9a19-93b585251ec5");
		UseWebApplicationConfiguredMaxItemsKillSwitch = Guid.Parse("96bd2da5-4c88-4369-b330-da0629476319");
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		InvalidItemNameCharacters = new char[invalidFileNameChars.Length + 2];
		SPFarm local = SPFarmWrapper.Instance.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			AllowPercentAndPound = local.ServerDebugFlags.Contains(25067) && local.ServerDebugFlags.Contains(25068);
		}
		if (!AllowPercentAndPound)
		{
			InvalidItemNameCharacters[0] = '#';
			InvalidItemNameCharacters[1] = '%';
		}
		invalidFileNameChars.CopyTo(InvalidItemNameCharacters, 2);
	}

	internal static void AssertStreamLength(Stream stream)
	{
		try
		{
			_ = stream.Length;
		}
		catch
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "The size of the provided stream is not known. Make sure the request is not chunked, and the Content-Length header is specified");
		}
	}

	internal static T[] CloneAndAppend<T>(this IEnumerable<T> original, T[] additional)
	{
		T[] originalArray = null;
		if (original != null)
		{
			originalArray = original.ToArray();
		}
		return originalArray.CloneAndAppend(additional);
	}

	internal static T[] CloneAndAppend<T>(this T[] originalArray, T[] additionalArray)
	{
		if (originalArray == null || additionalArray == null)
		{
			return originalArray ?? additionalArray;
		}
		T[] array = new T[originalArray.Length + additionalArray.Length];
		Array.Copy(originalArray, array, originalArray.Length);
		Array.Copy(additionalArray, 0, array, originalArray.Length, additionalArray.Length);
		return array;
	}

	internal static string EnsureConsistentGuidFormat(Guid guid)
	{
		return EnsureConsistentGuidFormat(guid.ToString());
	}

	internal static string EnsureConsistentGuidFormat(string guid)
	{
		if (guid == null)
		{
			return null;
		}
		int length = guid.Length;
		if (length != 38 || guid[0] != '{' || guid[length - 1] != '}')
		{
			return guid;
		}
		return guid.Substring(1, length - 2).ToLowerInvariant();
	}

	internal static string GetEncodedUpn(string upn)
	{
		if (SPContext.Current != null)
		{
			SPPrincipalInfo val = SPUtility.ResolvePrincipal(SPContext.Current.Web, upn, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
			if (val != null)
			{
				return val.LoginName;
			}
		}
		return upn;
	}

	internal static T SelectKillSwitchedObject<T>(Guid id, string lastModifiedDate, string label, T notKilled, T killed)
	{
		if (!FeatureHelper.Instance.IsKilled(id, lastModifiedDate, label))
		{
			return notKilled;
		}
		return killed;
	}

	internal static void EnqueueForDisposalOnRequestEnd(IDisposable disposable, [CallerMemberName] string caller = null)
	{
		if (disposable == null)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(36282525u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Caller {0} provided a null disposable", caller);
			return;
		}
		ClientServiceOperationContext current = ClientServiceOperationContext.Current;
		if (current != null && current.PendingDisposableObjects != null)
		{
			current.PendingDisposableObjects.Add(disposable);
		}
	}

	internal static void EnqueueForDisposalOnRequestEnd(IEnumerable<IDisposable> disposables, [CallerMemberName] string caller = null)
	{
		if (disposables == null)
		{
			throw new ArgumentNullException("disposables");
		}
		foreach (IDisposable disposable in disposables)
		{
			EnqueueForDisposalOnRequestEnd(disposable, caller);
		}
	}

	internal static bool IsPersonalSite(SPWeb web)
	{
		if (web != null)
		{
			return web.WebTemplateId == 21;
		}
		return false;
	}

	internal static bool IsPersonalSite(ISPWebWrapper web)
	{
		if (web != null)
		{
			return web.WebTemplateId == 21;
		}
		return false;
	}

	internal static string GetDriveType(int webTemplateId)
	{
		string text = null;
		switch (webTemplateId)
		{
		case 21:
			text = "business";
			break;
		case 1:
			text = "documentLibrary";
			break;
		default:
			text = "documentLibrary";
			ULS.SendTraceTag(25274526u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)10, "Could not parse web template for value:{0}", new object[1] { webTemplateId });
			break;
		}
		return text;
	}

	internal static string GetDriveType(string webTemplateId)
	{
		int result = 0;
		if (int.TryParse(webTemplateId, out result))
		{
			return GetDriveType(result);
		}
		return null;
	}

	internal static IdentitySet GetOwnerIdentitySet(SPSite site)
	{
		SPUser owner = site.Owner;
		if (owner == null)
		{
			return null;
		}
		return new IdentitySet(new SPUserWrapper(owner));
	}

	private static string GetGroupIdFromEmail(string groupEmail)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		string result = null;
		if (!string.IsNullOrEmpty(groupEmail) && ProfileProxyProvider.IsSpoDeployment)
		{
			try
			{
				string text = groupEmail.Split(groupEmailSplitter, 2)[0];
				if (!string.IsNullOrEmpty(text))
				{
					DirectorySession val = new DirectorySession();
					result = val.GetGroupId(DirectoryObject.BuiltInSchema.Properties.Alias, (object)text).ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23966221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve id for group. email: '{0}', exception: {1}", new object[2] { groupEmail, ex });
			}
		}
		return result;
	}

	internal static bool IsShared(SPListTemplateType listTemplateType, bool hasPrincipals, bool hasSharedWithUsers)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)listTemplateType == 700)
		{
			return hasPrincipals;
		}
		return hasSharedWithUsers;
	}

	internal static bool IsSharingEnabled(ScopeType scope, Guid siteId, Guid webId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
		try
		{
			SPSite val2 = (SPSite)(FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_IsSharingEnabled, "10/20/2017", "VroomXGeoKillSwitch_IsSharingEnabled") ? ((object)new SPSite(siteId)) : ((object)new SPSiteWrapper(siteId).WrappedSite));
			SPSite val3 = val2;
			try
			{
				SPWeb val4 = val2.OpenWeb(webId);
				try
				{
					switch (scope)
					{
					case ScopeType.anonymous:
						if (val2.ShareByLinkEnabled)
						{
							return true;
						}
						return false;
					case ScopeType.organization:
						if (val4.EnableCompanyWideSharingLinks)
						{
							return true;
						}
						return false;
					}
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return false;
	}

	internal static string GetDisplayNameFromOWSUser(string owsUser)
	{
		string result = owsUser;
		if (!string.IsNullOrEmpty(owsUser))
		{
			Identity identityFromOWSUser = GetIdentityFromOWSUser(owsUser);
			if (identityFromOWSUser != null && !string.IsNullOrEmpty(identityFromOWSUser.Name))
			{
				result = identityFromOWSUser.Name;
			}
		}
		return result;
	}

	internal static Identity GetIdentityFromOWSUser(string owsUser)
	{
		Identity identity = null;
		if (!string.IsNullOrEmpty(owsUser))
		{
			string[] array = owsUser.Split(new string[1] { "|" }, StringSplitOptions.None);
			if (array.Length >= 3)
			{
				Identity identity2 = new Identity();
				identity2.Name = array[1];
				identity2.Email = array[0];
				identity = identity2;
				if (!string.IsNullOrEmpty(identity.Name))
				{
					identity.Name = identity.Name.Trim();
				}
			}
		}
		return identity;
	}

	internal static SPUser GetDriveOwner(SPSite site)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPUser owner = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID);
			try
			{
				owner = val.Owner;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return owner;
	}

	internal static bool IsAppOnlyRequest()
	{
		if (SPAppRequestContext.Current != null)
		{
			return SPAppRequestContext.Current.IsAppOnlyRequest;
		}
		return false;
	}

	internal static bool IsVroomScopeAppOnlyRequest()
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null && current.IsAppOnlyRequest && current.AppPrincipalPermission != null)
		{
			return current.AppPrincipalPermission.IndexOf("allfiles", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	internal static bool DoesRequestHaveScopeSubstrings(params string[] scopes)
	{
		SPAppRequestContext current = SPAppRequestContext.Current;
		if (current != null && current.AppPrincipalPermission != null)
		{
			foreach (string value in scopes)
			{
				if (current.AppPrincipalPermission.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static string GetLoggedInUserName()
	{
		string text = null;
		if (SPContext.Current != null || SPContext.Current.Web != null)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null)
			{
				return ((SPPrincipal)currentUser).Name;
			}
			ULS.SendTraceTag(19171523u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "User is null");
			throw new InvalidRequestFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "User identity is null in the request.");
		}
		ULS.SendTraceTag(19171524u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPContext isnt set");
		throw new InvalidRequestFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: false, isExpected: true, null, "The request context isnt set.");
	}

	internal static bool IsGuestUser()
	{
		bool result = false;
		if (SPContext.Current != null || SPContext.Current.Web != null)
		{
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser != null)
			{
				result = currentUser.IsEmailAuthenticationGuestUser || currentUser.IsShareByEmailGuestUser || currentUser.IsShareByLinkGuestUser;
			}
			else
			{
				ULS.SendTraceTag(35775186u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "User is null");
			}
		}
		else
		{
			ULS.SendTraceTag(35775187u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPContext isnt set");
		}
		return result;
	}

	internal static SPUser GetLoggedInUser()
	{
		SPUser val = null;
		if (SPContext.Current != null || SPContext.Current.Web != null)
		{
			val = SPContext.Current.Web.CurrentUser;
			if (val == null)
			{
				ULS.SendTraceTag(22364439u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "User is null");
				throw new InvalidRequestFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: true, isExpected: true, null, "User identity is null in the request.");
			}
			return val;
		}
		ULS.SendTraceTag(22364440u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "SPContext isnt set");
		throw new InvalidRequestFileServiceException(MonitoringDataProvider.RecentMonitoringData, exposeMessageToClient: false, isExpected: true, null, "The request context isnt set.");
	}

	internal static IEnumerable<string> GetPreferHeaderValues()
	{
		if (RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
		{
			restRequestProcessor.Headers.TryGetValue("Prefer", out var value);
			if (value != null)
			{
				return from v in value.Split(',')
					select v.Trim();
			}
		}
		return null;
	}

	internal static string GetServerRelativeUrl(Drive drive, FileSystemItemInformation updateInfo, string originalName, string originalServerRelativeUrl, SPList list)
	{
		if (list != null && (drive == null || drive.List == null))
		{
			ULS.SendTraceTag(22083723u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot use drive for list - {0} is missing", new object[1] { (drive == null) ? "Drive" : "List" });
		}
		string serverRelativeUrl = list.RootFolder.ServerRelativeUrl;
		string text;
		if (updateInfo.ParentInfo != null)
		{
			if (!TryGetFolderFromId(updateInfo.ParentInfo.Id, list, out var folder) && !TryGetFolderFromUrl(SPUrlUtility.CombineUrl(serverRelativeUrl, ServerFileRename(drive, updateInfo.ParentInfo.Path)), list, out folder))
			{
				ULS.SendTraceTag(19171525u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot get target folder url. target folder id:{0}. target folder path:{1}", new object[2]
				{
					updateInfo.ParentInfo.Id,
					updateInfo.ParentInfo.Path
				});
				string message = "One, and only one, of either parent id or parent path is required.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
			}
			text = folder.ServerRelativeUrl;
		}
		else
		{
			text = originalServerRelativeUrl;
		}
		if (!string.IsNullOrWhiteSpace(updateInfo.Name))
		{
			string text2 = ServerFileRename(drive, updateInfo.Name);
			return SPUrlUtility.CombineUrl(text, text2);
		}
		return SPUrlUtility.CombineUrl(text, originalName);
	}

	internal static void ValidateCurrentSiteWebForPermissionsAndXGeo()
	{
		RedirectIfSiteMoved(SPObjectFactory.Instance.CurrentSite);
		ULS.SendTraceTag(25208515u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Checking SPBasePermissions.Open permission");
		SPObjectFactory.Instance.CurrentWeb.CheckPermissions((SPBasePermissions)65536);
	}

	internal static void RedirectIfSiteMoved(ISPSiteWrapper site)
	{
		if (site.RedirectUrl != null)
		{
			ULS.SendTraceTag(25208516u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.RedirectIfSiteMoved: Site has redirect URL");
			try
			{
				Uri redirectedSiteUri = new Uri(site.RedirectUrl);
				ThrowSiteMovedException(redirectedSiteUri);
			}
			catch (UriFormatException innerException)
			{
				ULS.SendTraceTag(25208517u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileServiceHelper.RedirectIfSiteMoved: Site redirect Url is not a valid URI");
				throw new GeneralFileServiceException(null, exposeMessageToClient: false, isExpected: false, innerException);
			}
		}
	}

	internal static void ThrowSiteMovedException(Uri redirectedSiteUri)
	{
		Uri currentRequestUri = new Uri(HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Host + HttpContext.Current.Request.RawUrl);
		Uri redirectUri = GenerateSiteRedirectUri(redirectedSiteUri, currentRequestUri);
		throw new SiteMovedFileServiceException(redirectedSiteUri, redirectUri);
	}

	internal static Uri GenerateSiteRedirectUri(Uri newSiteUri, Uri currentRequestUri)
	{
		string absolutePath = currentRequestUri.AbsolutePath;
		int num = absolutePath.IndexOf("/_api/v2.");
		if (num >= 0)
		{
			string text = absolutePath.Substring(num + 1);
			UriBuilder uriBuilder;
			if (num > 0)
			{
				ULS.SendTraceTag(23942337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GenerateSiteRedirectUri: sitepath specified and will be included in redirected URI");
				uriBuilder = new UriBuilder(newSiteUri);
			}
			else
			{
				ULS.SendTraceTag(23942338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GenerateSiteRedirectUri: sitepath not specified and will be removed from redirected URI");
				UriBuilder uriBuilder2 = new UriBuilder();
				uriBuilder2.Scheme = newSiteUri.Scheme;
				uriBuilder2.Host = newSiteUri.Host;
				uriBuilder = uriBuilder2;
			}
			if (!uriBuilder.Path.EndsWith("/"))
			{
				uriBuilder.Path += '/';
			}
			uriBuilder.Path += text;
			string query = currentRequestUri.Query;
			if (!string.IsNullOrEmpty(query))
			{
				uriBuilder.Query = query.Substring(1);
			}
			return uriBuilder.Uri;
		}
		ULS.SendTraceTag(23942339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GenerateSiteRedirectUri called on non-vroom path");
		throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "GenerateSiteRedirectUri called on non-vroom path");
	}

	internal static string ToLowerCamelCase(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		if (!char.IsUpper(value[0]))
		{
			return value;
		}
		char[] array = value.ToCharArray();
		for (int i = 0; i < array.Length && (i == 0 || i + 1 >= array.Length || char.IsUpper(array[i + 1])); i++)
		{
			array[i] = char.ToLower(array[i], CultureInfo.InvariantCulture);
		}
		return new string(array);
	}

	internal static void TryParseDeltaRequestParameters(out string deltaToken, out int? top)
	{
		top = null;
		deltaToken = null;
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current != null && current.Query != null)
		{
			if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.CapTopInsteadOfFailingKillSwitch, "20180129", "CapTopInsteadOfFailingKillSwitch"))
			{
				top = current.Query.GetRowLimit();
			}
			else
			{
				top = current.Query.QueryableExpression.Take;
			}
			deltaToken = current.Query.QueryableExpression.DeltaToken;
		}
	}

	private static bool TryGetFolderFromId(string id, SPList list, out SPFolder folder)
	{
		Guid guid = DecodeId(id, list.ParentWeb.Site.ID, list.ParentWeb.ID);
		if (string.Equals(guid.ToString(), FileServiceConstants.FileItemRootId, StringComparison.OrdinalIgnoreCase))
		{
			folder = list.RootFolder;
			return true;
		}
		if (guid == Guid.Empty)
		{
			folder = null;
			return false;
		}
		try
		{
			folder = list.ParentWeb.GetFolder(guid);
			if (folder != null && folder.Exists)
			{
				return true;
			}
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(19171526u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.TryGetFolderFromId throw: {0}.", new object[1] { ex });
			throw;
		}
		ULS.SendTraceTag(19171527u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot get folder from Id {0}", new object[1] { id });
		folder = null;
		return false;
	}

	internal static bool TryGetFolderFromUrl(string url, SPList list, out SPFolder folder)
	{
		if (FileServiceConstants.FileItemRootPath.Equals(url, StringComparison.OrdinalIgnoreCase))
		{
			folder = list.RootFolder;
			return true;
		}
		try
		{
			folder = list.ParentWeb.GetFolder(ConvertPathToResourcePath(url));
			if (folder != null && folder.Exists)
			{
				return true;
			}
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(19171528u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.TryGetFolderFromUrl throw: {0}.", new object[1] { ex });
			throw;
		}
		ULS.SendTraceTag(19171529u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot get folder from url {0}", new object[1] { url });
		folder = null;
		return false;
	}

	private static uint ComputeHash(byte[] bytes)
	{
		uint num = 0u;
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(bytes);
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= array[i];
		}
		return num;
	}

	private static byte[] ComputeHashFromSiteIdWebId(Guid siteId, Guid webId)
	{
		byte[] array = new byte[32];
		siteId.ToByteArray().CopyTo(array, 0);
		webId.ToByteArray().CopyTo(array, 16);
		uint value = ComputeHash(array);
		return BitConverter.GetBytes(value);
	}

	internal static string EncodeId(Guid siteId, Guid webId, Guid docId)
	{
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseSharedFileServiceHelperForIdsKillSwitch, "20180423", "UseSharedFileServiceHelperForIdsKillSwitch"))
		{
			return FileServiceHelper.EncodeId(siteId, webId, docId);
		}
		byte[] array = ComputeHashFromSiteIdWebId(siteId, webId);
		byte[] array2 = new byte[20];
		array.CopyTo(array2, 0);
		docId.ToByteArray().CopyTo(array2, 4);
		SPTracer.Instance.SendTraceTag(19171530u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "FileServiceHelper.EncodeId: siteId={0}, webId={1}, docId={2}.", siteId, webId, docId);
		return "01" + Base32Encoding.ConvertToBase32(array2);
	}

	internal static Guid DecodeId(string id, Guid expectedSiteId, Guid expectedWebId)
	{
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.UseSharedFileServiceHelperForIdsKillSwitch, "20180423", "UseSharedFileServiceHelperForIdsKillSwitch"))
		{
			return FileServiceHelper.DecodeId(id, expectedSiteId, expectedWebId);
		}
		try
		{
			if (string.IsNullOrEmpty(id) || id.Length != 34)
			{
				SPTracer.Instance.SendTraceTag(19171531u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.DecodeId has input either is empty or incorrect length: id={0}.", id);
				return Guid.Empty;
			}
			string text = id.Substring(2, 32);
			byte[] source = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray();
			byte[] first = ComputeHashFromSiteIdWebId(expectedSiteId, expectedWebId);
			if (!first.SequenceEqual(source.Take(4).ToArray()))
			{
				SPTracer.Instance.SendTraceTag(19171532u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "FileServiceHelper.DecodeDocId input targetId={0} because either siteId or webIdis not as expected: siteId={1}, webId={2}.", id, expectedSiteId, expectedWebId);
				return Guid.Empty;
			}
			Guid guid = new Guid(source.Skip(4).Take(16).ToArray());
			SPTracer.Instance.SendTraceTag(19171533u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "FileServiceHelper.DecodeId: id={0} : return docId={1}.", id, guid);
			return guid;
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(19171534u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileServiceHelper.DecodeId threw exception on input id={0} : \n{1}", id, ex);
			throw;
		}
	}

	internal static string GetLoginName(SPListItem item, string fieldName)
	{
		try
		{
			string text = ((SPItem)item)[fieldName] as string;
			string result = string.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.IndexOf(";#", StringComparison.Ordinal);
				if (num > 0 && num < text.Length - 2)
				{
					result = text.Substring(num + 2);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			return string.Empty;
		}
	}

	internal static DateTime TruncateToMillisecondGranularity(this DateTime dateTime)
	{
		if (dateTime.Ticks % 10000 != 0)
		{
			return dateTime.AddTicks(-(dateTime.Ticks % 10000));
		}
		return dateTime;
	}

	internal static string GetMimeTypeFromName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		return SPUtility.GetMimeTypeFromExtension(Path.GetExtension(name)) ?? "application/octet-stream";
	}

	internal static string GetUserPermissionId(int id)
	{
		return (id + 2).ToString();
	}

	internal static string GetDirectoryId(Principal principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		try
		{
			return GetDirectoryIdFromLoginName(principal.LoginName);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24776833u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception while resolving directory id for Principal '{0}': {1}", principal.LoginName, ex);
			return null;
		}
	}

	internal static string GetDirectoryId(SPObjectSharingInformationUser objectSharingInformationUser)
	{
		if (objectSharingInformationUser == null)
		{
			throw new ArgumentNullException("objectSharingInformationUser");
		}
		try
		{
			string text = null;
			SPUser val = (SPUser)(((object)objectSharingInformationUser.User) ?? ((object)/*isinst with value type is only supported in some contexts*/));
			return (val == null) ? GetDirectoryIdFromLoginName(objectSharingInformationUser.LoginName) : GetDirectoryId(val);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24776834u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception while resolving directory id for SPObjectSharingInformationUser '{0}': {1}", objectSharingInformationUser.LoginName, ex);
			return null;
		}
	}

	internal static string GetDirectoryId(SPPrincipalInfo principalInfo)
	{
		if (principalInfo == null)
		{
			throw new ArgumentNullException("principalInfo");
		}
		try
		{
			return GetDirectoryIdFromLoginName(principalInfo.LoginName);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24776835u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception while resolving directory id for SPPrincipalInfo '{0}': {1}", principalInfo.LoginName, ex);
			return null;
		}
	}

	internal static string GetDirectoryId(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		try
		{
			string result = null;
			if (user.IsDomainGroup)
			{
				string emailWithFallback = user.EmailWithFallback;
				if (!string.IsNullOrEmpty(emailWithFallback))
				{
					result = GetGroupIdFromEmail(emailWithFallback);
				}
			}
			else
			{
				result = GetDirectoryIdFromLoginName(((SPPrincipal)user).LoginName);
			}
			return result;
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24776836u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception while resolving directory id for SPUser '{0}': {1}", ((SPPrincipal)user).LoginName, ex);
			return null;
		}
	}

	internal static string GetDirectoryId(UserSharingResult userSharingResult)
	{
		if (userSharingResult == null)
		{
			throw new ArgumentNullException("userSharingResult");
		}
		try
		{
			return GetDirectoryIdFromLoginName(userSharingResult.User);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24776837u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Exception while resolving directory id for UserSharingResult '{0}': {1}", userSharingResult.User, ex);
			return null;
		}
	}

	private static string GetDirectoryIdFromLoginName(string loginName)
	{
		if (string.IsNullOrWhiteSpace(loginName))
		{
			ULS.SendTraceTag(19171535u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "user login name is empty");
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(loginName, null);
		LoadLoginNameDirectoryIDMap(dictionary);
		return dictionary[loginName];
	}

	private static IDictionary<string, Guid?> GetUserDirectoryIds(IList<string> userLoginNames)
	{
		ULS.SendTraceTag(19171536u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "FileServiceHelper:GetUserDirectoryIds");
		try
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				if (profileLoader == null)
				{
					ULS.SendTraceTag(19171537u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get the profile loader!");
					throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Cannot get the profile loader!");
				}
				UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
				return userProfileManager.GetUserDirectoryIds(userLoginNames);
			}
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				ULS.SendTraceTag(19171538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "UserProfileManager throws fatal exception: {0}", new object[1] { ex.ToString() });
				throw;
			}
			ULS.SendTraceTag(19171539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UserProfileManager throws exception: {0}", new object[1] { ex.ToString() });
			return null;
		}
	}

	internal static void LoadLoginNameDirectoryIDMap(IDictionary<string, string> loginNameToIdMap)
	{
		if (loginNameToIdMap == null)
		{
			ULS.SendTraceTag(19171540u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "LoadLoginNameDirectoryIDMap takes null Input, exception thrown.");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "loginNameToIdMap was null");
		}
		if (loginNameToIdMap.Count == 0)
		{
			ULS.SendTraceTag(19171541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "LoadLoginNameDirectoryIDMap takes empty Input.");
			return;
		}
		string[] array = loginNameToIdMap.Keys.ToArray();
		IDictionary<string, Guid?> userDirectoryIds = GetUserDirectoryIds(array);
		if (userDirectoryIds != null)
		{
			if (userDirectoryIds.Count != 0)
			{
				foreach (KeyValuePair<string, Guid?> item in userDirectoryIds)
				{
					if (userDirectoryIds[item.Key].HasValue)
					{
						if (item.Value != Guid.Empty)
						{
							loginNameToIdMap[item.Key] = item.Value.ToString();
							ULS.SendTraceTag(19171543u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "User directory ID is found: key={0}, value={1}.", new object[2] { item.Key, item.Value });
						}
						else
						{
							ULS.SendTraceTag(19171544u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "User directory ID is empty in user profile table for: User {0}.", new object[1] { item.Key });
						}
					}
					else
					{
						ULS.SendTraceTag(19171545u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "User directory ID is not found for the given SP User={0}.", new object[1] { item.Key });
					}
				}
				return;
			}
			ULS.SendTraceTag(19171542u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UserProfileManager.GetUserDirectoryId returns empty set for: {0}.", new object[1] { string.Join(",", array) });
		}
		else
		{
			ULS.SendTraceTag(19171546u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "UserProfileManager.GetUserDirectoryId returns null set for: {0}.", new object[1] { string.Join(",", array) });
		}
	}

	internal static string ServerFileRename(Drive drive, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		if (name.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			name = name.Substring(1);
		}
		bool flag = AllowPercentAndPound;
		if (drive == null || drive.Web == null)
		{
			ULS.SendTraceTag(22083724u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, ((drive == null) ? "Drive" : "Web") + " was null, could not use new pound and percent check");
		}
		else
		{
			flag = drive.Web.IsPoundPercentLegalInStorePath;
		}
		if (!flag)
		{
			if (SPUtility.NeedsServerFileRename(name, true))
			{
				name = SPUtility.GetRenamedServerFilename(name, true);
			}
			if (SPUtility.NeedsServerFileRename(name, false))
			{
				name = SPUtility.GetRenamedServerFilename(name, false);
			}
		}
		return name;
	}

	internal static void ValidateItemRelativeName(Drive drive, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			ULS.SendTraceTag(19171547u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileServiceHelper.ValidateFolderRelativeName input is null or empty.");
			string message = "A valid name must be provided.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		bool flag = AllowPercentAndPound;
		if (drive == null || drive.Web == null)
		{
			ULS.SendTraceTag(22083725u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, ((drive == null) ? "Drive" : "Web") + " was null, could not use new pound and percent check");
		}
		else
		{
			flag = drive.Web.IsPoundPercentLegalInStorePath;
		}
		int num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(name, flag);
		if (num < 0 && name.StartsWith("/", StringComparison.Ordinal))
		{
			num = 0;
		}
		if (num >= 0)
		{
			ULS.SendTraceTag(19171548u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "FileServiceHelper.ValidateFolderRelativeName found invalid characters: name={0}.", new object[1] { name });
			string message2 = "The provided name contains invalid character '" + name[num] + "'.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
		}
	}

	internal static void ValidatePath(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			string message = "A valid path must be provided.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
	}

	internal static void ValidateItemName(Drive drive, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			string message = "A valid name must be provided.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (char.IsWhiteSpace(name[0]) || char.IsWhiteSpace(name[name.Length - 1]))
		{
			string message2 = "The provided name cannot contain leading, or trailing, spaces.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		if (drive == null || drive.Web == null)
		{
			if (drive == null || drive.Web == null)
			{
				ULS.SendTraceTag(22083726u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, ((drive == null) ? "Drive" : "Web") + " was null, could not use new illegal character check");
			}
			if (name.IndexOfAny(InvalidItemNameCharacters) >= 0)
			{
				string message3 = "The provided name cannot contain any illegal characters.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message3);
			}
		}
		else if (SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(name, drive.Web.IsPoundPercentLegalInStorePath) >= 0)
		{
			string message4 = "The provided name cannot contain any illegal characters.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message4);
		}
	}

	internal static void ValidateItemUpdateInformation(Drive drive, ref FileSystemItemInformation parameters)
	{
		if (parameters == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "'parameters' cannot be null.");
		}
		if (parameters.Name != null)
		{
			ValidateItemName(drive, parameters.Name);
		}
	}

	internal static T GetValueOrNull<T>(IDictionary<string, IClientValue> values, string key) where T : class
	{
		if (!values.TryGetValue(key, out var value))
		{
			return null;
		}
		return value.ConvertTo<T>();
	}

	internal static T? GetValueOrNullable<T>(IDictionary<string, IClientValue> values, string key) where T : struct
	{
		if (!values.TryGetValue(key, out var value))
		{
			return null;
		}
		return value.ConvertTo<T>();
	}

	internal static T GetValueOrNull<T>(IDictionary<string, object> values, string key) where T : class
	{
		if (!values.TryGetValue(key, out var value))
		{
			return null;
		}
		if (value is IClientValue clientValue)
		{
			return clientValue.ConvertTo<T>();
		}
		return (T)Convert.ChangeType(value, typeof(T));
	}

	internal static T? GetValueOrNullable<T>(IDictionary<string, object> values, string key) where T : struct
	{
		if (!values.TryGetValue(key, out var value))
		{
			return null;
		}
		if (value is IClientValue clientValue)
		{
			return clientValue.ConvertTo<T>();
		}
		return (T)Convert.ChangeType(value, typeof(T));
	}

	internal static string GetParentFolderUrl(string url)
	{
		return url.Substring(0, url.LastIndexOf('/'));
	}

	internal static string GetLeafName(string url)
	{
		return url.Substring(url.LastIndexOf('/') + 1);
	}

	internal static Dictionary<string, object> AddMonitorProperty(Dictionary<string, object> properties, Tuple<string, string> propertyTuple)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, object>();
		}
		properties.Add(propertyTuple.Item1, propertyTuple.Item2);
		return properties;
	}

	internal static Dictionary<string, object> AddMonitorProperties(Dictionary<string, object> properties, params Tuple<string, string>[] propertyTuples)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, object>();
		}
		foreach (Tuple<string, string> propertyTuple in propertyTuples)
		{
			properties = AddMonitorProperty(properties, propertyTuple);
		}
		return properties;
	}

	internal static void ValidateItemCopyInformation(Drive drive, string destFolderId, ref string destFolderPath, string newName)
	{
		if (destFolderId == null && destFolderPath == null && newName == null)
		{
			string message = "At least one of 'parentReference.id', 'parentReference.path', or 'name' must be provided for a copy operation.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (newName != null)
		{
			ValidateItemName(drive, newName);
		}
	}

	internal static string ConvertAbsolutePathToSPPath(string path, out string driveId)
	{
		driveId = null;
		if (path != null)
		{
			string[] array = path.Split('/');
			if (array.Length > 2 && array[1].Equals("drives", StringComparison.OrdinalIgnoreCase))
			{
				driveId = array[2];
			}
		}
		return ConvertAbsolutePathToSPPath(path);
	}

	internal static string ConvertAbsolutePathToSPPath(string path)
	{
		if (path == null)
		{
			path = "/";
		}
		int num = path.IndexOf("root:");
		if (num > 0)
		{
			path = path.Substring(num + "root:".Length);
			if (string.IsNullOrEmpty(path) || path.Equals("root", StringComparison.OrdinalIgnoreCase))
			{
				path = "/";
			}
		}
		return path;
	}

	internal static SPResourcePath ConvertPathToResourcePath(string path)
	{
		return SPResourcePath.FromDecodedUrl(path.TrimEnd('/'));
	}

	internal static string GetUrlForSyncRecord(string itemUrl, string rootFolderUrl)
	{
		if (itemUrl.StartsWith("RootFolder", StringComparison.OrdinalIgnoreCase))
		{
			itemUrl = itemUrl.Substring(10);
		}
		return SPUrlUtility.CombineUrl(rootFolderUrl, itemUrl);
	}

	internal static string ConvertSPUrlToAbsolutePath(Drive drive, string url)
	{
		if (string.IsNullOrWhiteSpace(url))
		{
			return null;
		}
		if (!FeatureHelper.Instance.IsKilled(RemoveCatalogsFromUrlKillSwitch, "01/09/2018", "RemoveCatalogsFromUrlKillSwitch") && url.StartsWith("_catalogs/", StringComparison.OrdinalIgnoreCase))
		{
			url = url.Substring(10);
		}
		string text = string.Empty;
		int num = url.IndexOf(FileServiceConstants.FileItemRootPath);
		if (num > 0)
		{
			text = url.Substring(num);
		}
		return "/" + drive.UrlPath.ToString() + "/root:" + text;
	}

	internal static bool IsReservedFileName(string fileName, out string exceptionMessage)
	{
		exceptionMessage = string.Empty;
		if (!string.IsNullOrEmpty(fileName) && FileServiceConstants.InvalidItemNames.TryGetValue(fileName, out exceptionMessage))
		{
			return true;
		}
		return false;
	}

	internal static SPListItem QueryListItem(SPList list, string queryRootFolderServerRelativeUrl, string id, FileSystemItemIdType idType)
	{
		SPQuery val = CamlQueryBuilder.BuildCamlQuery(list, queryRootFolderServerRelativeUrl, id, idType, FileServiceConstants.FieldQueryType.Eq, 1u);
		SPListItemCollection items = list.GetItems(val);
		if (((SPBaseCollection)items).Count == 0)
		{
			ULS.SendTraceTag(19171550u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The file {0} does not exist in list {1}", new object[2] { id, list.ID });
			throw new ItemNotFoundFileServiceException(null);
		}
		SPListItem val2 = items[0];
		if (idType == FileSystemItemIdType.Path)
		{
			string text = val2.GetValue("FileRef").ToString();
			if (!text.Equals(SPUrlUtility.CombineUrl(queryRootFolderServerRelativeUrl, id), StringComparison.CurrentCultureIgnoreCase))
			{
				ItemNotFoundFileServiceException ex = new ItemNotFoundFileServiceException(MonitoringDataProvider.ItemEntitySetGetByPathMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified item name is incompatible with a similar name on an existing item.");
				ex.NotFoundDueToCollationCollision = true;
				throw ex;
			}
		}
		return val2;
	}

	internal static bool IsLeafItem(string path, string url)
	{
		return path.EndsWith(url, StringComparison.OrdinalIgnoreCase);
	}

	internal static FileSystemItem FileSystemItemFromListItem(Drive drive, SPList list, SPListItem item, string id, bool isRoot, ItemEntitySet parentEntitySet)
	{
		return new FileSystemItem(drive, list, item, id, isRoot, parentEntitySet);
	}

	internal static void ValidateOAuthOnlyCalls()
	{
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.FileServiceV2OAuthOnly, (SPContext)null, (SPWeb)null))
		{
			return;
		}
		ULS.SendTraceTag(19171551u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "OAuth only flow is enabled.");
		HttpContext current = HttpContext.Current;
		if (SPApplicationRequestHelper.IsOAuthRequest(current))
		{
			ULS.SendTraceTag(19173376u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ValidateOAuthOnlyCalls: HttpContext.Current is marked as an OAuth request");
			return;
		}
		if (!FeatureHelper.Instance.IsKilled(AllowCookieAuthKillSwitch, "9/11/2017", "AllowCookieAuthKillSwitch") && SPUtility.IsBrowserRequest(HttpContext.Current.Request) && HttpContext.Current.Request.HttpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(24699729u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ValidateOAuthOnlyCalls: HttpContext.Current is a browser GET request, bypassing OAuth requirement");
			return;
		}
		ULS.SendTraceTag(19173377u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ValidateOAuthOnlyCalls: HttpContext.Current is NOT marked as an OAuth request");
		throw new AccessDeniedFileServiceException(null, exposeMessageToClient: true, isExpected: true, new Exception("OAuth only flow is enabled and the call has not been issued from an app."));
	}

	internal static FileSystemItem GetFileSystemItem(Drive drive, SPList list, string searchedFolderServerRelativeUrl, string itemId, FileSystemItemIdType idType)
	{
		ULS.SendTraceTag(19173378u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetFileSystemItem: listId={0}, searchedFolderServerRelativeUrl={1}, itemId={2}, idType={3}", new object[4] { list.ID, searchedFolderServerRelativeUrl, itemId, idType });
		if (idType == FileSystemItemIdType.Path && FileServiceConstants.FileItemRootPath.Equals(itemId, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(19173379u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetFileSystemItem detect a root path: itemId={0}.", new object[1] { itemId });
			return FileSystemItemFromListItem(drive, list, null, itemId, isRoot: true, null);
		}
		if (idType == FileSystemItemIdType.CompositeId)
		{
			if (string.Equals(itemId, FileServiceConstants.FileItemRoot, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(19173380u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetFileSystemItem detect a root: itemId={0}.", new object[1] { itemId });
				return FileSystemItemFromListItem(drive, list, null, FileServiceConstants.FileItemRootId, isRoot: true, null);
			}
			string a = DecodeId(itemId, list.ParentWeb.Site.ID, list.ParentWeb.ID).ToString();
			if (string.Equals(a, FileServiceConstants.FileItemRootId, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(19173381u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GetFileSystemItem detect a root id: itemId={0}.", new object[1] { itemId });
				return FileSystemItemFromListItem(drive, list, null, FileServiceConstants.FileItemRootId, isRoot: true, null);
			}
			itemId = DecodeId(itemId, list.ParentWeb.Site.ID, list.ParentWeb.ID).ToString();
		}
		SPListItem item = QueryListItem(list, searchedFolderServerRelativeUrl, itemId, idType);
		return FileSystemItemFromListItem(drive, list, item, itemId, isRoot: false, null);
	}

	internal static SPListItem GetAppDataItem(Drive drive, out SPList appFilesCatalog)
	{
		if (!FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2AppData))
		{
			throw new AccessDeniedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "AppData flight is not enabled.");
		}
		if (drive.DriveType != "business")
		{
			throw new InvalidRequestFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "AppData is only available on business drives");
		}
		if (SPAppRequestContext.Current == null)
		{
			throw new AccessDeniedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "AppData is only available for app calls");
		}
		if (!m_allowedFirstPartyAppsForAppDataCalls.Contains(SPAppRequestContext.Current.ClientId))
		{
			throw new AccessDeniedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "AppData is only available to 1st party apps.");
		}
		bool provisionIfMissing = false;
		SPUser loggedInUser = GetLoggedInUser();
		if (IsAppOnlyRequest() || (loggedInUser != null && drive.Owner != null && drive.Owner.User != null && ((SPPrincipal)loggedInUser).Name.Equals(drive.Owner.User.Name, StringComparison.OrdinalIgnoreCase)))
		{
			provisionIfMissing = true;
		}
		appFilesCatalog = null;
		DriveAppDataProvider driveAppDataProvider = new DriveAppDataProvider();
		object cacheStore = driveAppDataProvider.GetCacheStore(provisionIfMissing, drive.Site.Url);
		if (cacheStore is SPList)
		{
			appFilesCatalog = (SPList)((cacheStore is SPList) ? cacheStore : null);
		}
		if (appFilesCatalog == null)
		{
			ULS.SendTraceTag(33907355u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Caller not authorized to trigger provisioning of appFilesCatalog.");
			throw new AccessDeniedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Caller not authorized to trigger provisioning of appFilesCatalog.");
		}
		string clientId = SPAppRequestContext.Current.ClientId;
		SPListItem val = null;
		try
		{
			val = QueryListItem(appFilesCatalog, appFilesCatalog.RootFolder.ServerRelativeUrl, clientId, FileSystemItemIdType.Path);
		}
		catch (ItemNotFoundFileServiceException)
		{
			if (val == null)
			{
				SPFolder val2 = appFilesCatalog.RootFolder.SubFolders.Add(SPResourcePath.FromDecodedUrl(clientId), (SPFolderCreationInformation)null);
				val = val2.Item;
			}
		}
		EnqueueForDisposalOnRequestEnd((IDisposable)val.Web, "GetAppDataItem");
		EnqueueForDisposalOnRequestEnd((IDisposable)val.Web.Site, "GetAppDataItem");
		return val;
	}

	internal static SPListItem GetFolderItemWithProjectedFields(SPFolder folder, FileSystemItemIdType idType)
	{
		SPList val = folder.ParentWeb.Lists[folder.ParentListId];
		string serverRelativeUrl = val.RootFolder.ServerRelativeUrl;
		string serverRelativeUrl2 = folder.ServerRelativeUrl;
		if (idType == FileSystemItemIdType.Path)
		{
			return QueryListItem(val, serverRelativeUrl, serverRelativeUrl2.Substring(serverRelativeUrl.Length + 1), idType);
		}
		return QueryListItem(val, serverRelativeUrl, folder.UniqueId.ToString(), idType);
	}

	internal static bool ParseNameConflictBehavior(string nameConflict, ref bool overwrite, ref bool rename)
	{
		if (nameConflict == null)
		{
			return false;
		}
		switch (nameConflict)
		{
		case "fail":
			overwrite = false;
			rename = false;
			break;
		case "replace":
			overwrite = true;
			rename = false;
			break;
		case "rename":
			rename = true;
			overwrite = false;
			break;
		default:
		{
			string message = "NameConflictBehavior must be fail, replace or rename";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		}
		return true;
	}

	internal static void ValidateCreationInformation(Drive drive, FileSystemItemInformation parameters, out string itemTypeName, bool validateContext = true)
	{
		if (parameters == null)
		{
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "'parameters' cannot be null.");
		}
		if (parameters.Name == null)
		{
			string message = "Item name must be specified on create.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		ValidateItemName(drive, parameters.Name);
		RESTfulCreateOperationContext current = RESTfulCreateOperationContext.Current;
		if (validateContext && current == null)
		{
			ULS.SendTraceTag(19173384u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "There is no RESTfulCreateOperationContext");
			throw new InvalidOperationException();
		}
		bool flag = parameters.Folder != null;
		bool flag2 = parameters.File != null;
		if (flag && flag2)
		{
			string message2 = "Either 'folder' or 'file' must be provided, but not both.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		if (!flag && !flag2)
		{
			string message3 = "Either 'folder' or 'file' must be provided, but not both.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message3);
		}
		if (flag)
		{
			itemTypeName = FileServiceConstants.ItemTypeFolder;
		}
		else
		{
			itemTypeName = FileServiceConstants.ItemTypeFile;
		}
	}

	internal static FileSystemItem CreateFileOrFolder(Drive drive, SPFolder parentFolder, string name, bool overwrite, bool rename, string type, SPList list, string folderUrl, Stream content)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		content = content ?? Stream.Null;
		ValidateItemName(drive, name);
		name = ServerFileRename(drive, name);
		ValidateItemRelativeName(drive, name);
		if (FileServiceConstants.ItemTypeFile.Equals(type, StringComparison.OrdinalIgnoreCase) || FileServiceConstants.ItemODataTypeFile.Equals(type, StringComparison.OrdinalIgnoreCase))
		{
			SPFile file = parentFolder.ParentWeb.GetFile(ConvertPathToResourcePath($"{parentFolder.ParentWeb.Url}/{folderUrl}/{name}"));
			if (file != null && file.Exists)
			{
				if (overwrite)
				{
					if (RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
					}
				}
				else
				{
					if (FeatureHelper.Instance.IsKilled(FileServiceConstants.RenameKillSwitch, "03/21/2018", "RenameKillSwitch") || !rename)
					{
						throw new NameAlreadyExistsFileServiceException(null);
					}
					name = GetNextAvailableName(name, parentFolder);
					CreateFile(drive, parentFolder, name, overwrite, content);
				}
			}
			else
			{
				CreateFile(drive, parentFolder, name, overwrite, content);
			}
		}
		else
		{
			if (!FileServiceConstants.ItemTypeFolder.Equals(type, StringComparison.OrdinalIgnoreCase) && !FileServiceConstants.ItemODataTypeFolder.Equals(type, StringComparison.OrdinalIgnoreCase))
			{
				throw new NotSupportedFileServiceException(null, exposeMessageToClient: false, isExpected: true, null, "invalid type");
			}
			if (!object.ReferenceEquals(content, Stream.Null))
			{
				string message = "Cannot provide binary content for a folder.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
			}
			try
			{
				SPFolderCollection subFolders = parentFolder.SubFolders;
				SPResourcePath obj = ConvertPathToResourcePath(name);
				SPFolderCreationInformation val = new SPFolderCreationInformation();
				val.Overwrite = false;
				subFolders.Add(obj, val);
			}
			catch (Exception)
			{
				SPFolder folder = parentFolder.ParentWeb.GetFolder(ConvertPathToResourcePath($"{parentFolder.ParentWeb.Url}/{folderUrl}/{name}"));
				if (folder == null || !folder.Exists)
				{
					throw;
				}
				if (folder.Item == null)
				{
					throw new BadArgumentFileServiceException(null, exposeMessageToClient: true);
				}
				if (overwrite)
				{
					if (RESTfulOperationContext.Current != null)
					{
						RESTfulOperationContext.Current.StatusCode = HttpStatusCode.OK;
					}
				}
				else
				{
					if (FeatureHelper.Instance.IsKilled(FileServiceConstants.RenameKillSwitch, "03/21/2018", "RenameKillSwitch") || !rename)
					{
						throw new NameAlreadyExistsFileServiceException(null);
					}
					name = GetNextAvailableName(name, parentFolder);
					SPFolderCollection subFolders2 = parentFolder.SubFolders;
					SPResourcePath obj2 = ConvertPathToResourcePath(name);
					SPFolderCreationInformation val2 = new SPFolderCreationInformation();
					val2.Overwrite = false;
					subFolders2.Add(obj2, val2);
				}
			}
		}
		SPListItem item = QueryListItem(list, parentFolder.ServerRelativeUrl, name, FileSystemItemIdType.Path);
		return new FileSystemItem(drive, list, item, name, isRoot: false, null);
	}

	private static void CreateFile(Drive drive, SPFolder parentFolder, string name, bool overwrite, Stream content)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		string text = ((parentFolder != null && parentFolder.CheckPermissions((SPBasePermissions)4)) ? "allsites.fullcontrol" : string.Empty);
		using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
		{
			SPSite val = new SPSite(drive.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(drive.Web.ID);
				try
				{
					SPFolder folder = val2.GetFolder(parentFolder.UniqueId);
					SPFileCollection files = folder.Files;
					SPResourcePath obj = ConvertPathToResourcePath(name);
					SPFileCollectionAddParameters val3 = new SPFileCollectionAddParameters();
					val3.Overwrite = overwrite;
					files.Add(obj, content, val3);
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
		}
	}

	internal static Thumbnail GetThumbnail(int desiredWidth, int desiredHeight, Lazy<Tuple<int, int>> originalDimensions, FileSystemItem item, string size)
	{
		Lazy<Tuple<int, int, PreviewImageResolution>> scaledDimenions = null;
		if (originalDimensions != null)
		{
			scaledDimenions = new Lazy<Tuple<int, int, PreviewImageResolution>>(delegate
			{
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				if (FeatureHelper.Instance.IsKilled(CalculateScaledDimensionsForMediaTaKillSwitch, "20180124", "CalculateScaledDimensionsForMediaTaKillSwitch") || !FeatureHelper.Instance.IsEnabled(ExpFeatureId.MediaTAForThumbnail))
				{
					PreviewImageResolution bestResolution = PreviewStreamConstants.GetBestResolution(desiredWidth, desiredHeight);
					int item2 = default(int);
					int item3 = default(int);
					PreviewGenerationUtils.GetPreviewDimensions(originalDimensions.Value.Item1, originalDimensions.Value.Item2, PreviewStreamConstants.GetPreviewMaxWidthFromResolution(bestResolution), ref item2, ref item3);
					return Tuple.Create<int, int, PreviewImageResolution>(item2, item3, bestResolution);
				}
				int item4 = originalDimensions.Value.Item2;
				int item5 = originalDimensions.Value.Item1;
				double val = Math.Min((double)desiredWidth / (double)item5, (double)desiredHeight / (double)item4);
				val = Math.Min(val, 1.0);
				return Tuple.Create<int, int, PreviewImageResolution>(Math.Max(1, (int)(val * (double)item5 + 0.5)), Math.Max(1, (int)(val * (double)item4 + 0.5)), (PreviewImageResolution)6);
			});
		}
		return new Thumbnail(desiredWidth, desiredHeight, scaledDimenions, item, size);
	}

	internal static bool? GetPreviewImageDimensions(SPFile file, out int width, out int height)
	{
		width = 0;
		height = 0;
		try
		{
			using (Stream stream = PreviewGenerationUtils.OpenPreviewStream(file, (PreviewImageResolution)6))
			{
				if (stream != null)
				{
					string text = default(string);
					PreviewImageSource val = default(PreviewImageSource);
					SPDocumentPreviewData.ParseDocumentPreviewStream(stream, ref text, ref height, ref width, ref val);
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19173385u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "OpenPreviewStream threw an exception. {0}", new object[1] { ex.ToString() });
			return false;
		}
	}

	internal static SPFolder EnsureParentFolder(SPFolder currentFolder, string name, SPList list, out string leafName)
	{
		string parentPath;
		return EnsureParentFolder(currentFolder, name, list, out parentPath, out leafName);
	}

	internal static SPFolder EnsureParentFolder(SPFolder currentFolder, string name, SPList list, out string parentPath, out string leafName)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(name))
		{
			string message = "Parent path must be provided.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		SPFolder val = currentFolder;
		SPFolder val2 = val;
		string text = currentFolder.ServerRelativeUrl;
		if (name.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			name = name.Substring(1);
		}
		string[] array = name.Split('/');
		for (int i = 0; i < array.Length - 1; i++)
		{
			if (string.IsNullOrWhiteSpace(array[i]))
			{
				string message2 = "The provided path contains an empty segment.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
			}
			text = SPUrlUtility.CombineUrl(text, array[i]);
			bool flag = false;
			GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
			try
			{
				val2 = list.ParentWeb.GetFolder(ConvertPathToResourcePath(text));
				flag = val2.Exists;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			if (!flag)
			{
				val2 = val.SubFolders.Add(array[i]);
			}
			val = val2;
		}
		leafName = array[array.Length - 1];
		parentPath = "/" + string.Join("/", array.Take(array.Length - 1));
		return val2;
	}

	internal static DateTime EnsureUtc(DateTime dateTime)
	{
		if (dateTime.Kind == DateTimeKind.Utc)
		{
			return dateTime;
		}
		if (dateTime.Kind == DateTimeKind.Unspecified)
		{
			return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
		}
		return dateTime.ToUniversalTime();
	}

	internal static string GetDecodedLastSegment(string url)
	{
		if (url != null)
		{
			int num = url.LastIndexOf('/') + 1;
			if (num > 0)
			{
				string stringToUnescape = url.Substring(num);
				return Uri.UnescapeDataString(stringToUnescape);
			}
		}
		return string.Empty;
	}

	internal static string GetNextAvailableName(string name, SPFolder parentFolder)
	{
		return parentFolder.GetUniqueFilename(name, " ", string.Empty);
	}

	internal static SPListItemCollection GetListItems(RESTfulQuery query, SPList list, ItemEntitySet parent)
	{
		SPQuery val = CamlQueryBuilder.BuildCamlQuery(query, parent);
		return list.GetItems(val);
	}

	internal static string GetListRelativeUrl(string serverRelativeListItemPath, SPList list)
	{
		string serverRelativeUrl = list.RootFolder.ServerRelativeUrl;
		if (!serverRelativeListItemPath.StartsWith(serverRelativeUrl))
		{
			throw new GeneralFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Relative path for list and list item are not in agreement!");
		}
		return serverRelativeListItemPath.Substring(serverRelativeUrl.Length);
	}

	internal static bool WasIncludeCrossGeoResultsSpecified(int startRow, int rowLimit)
	{
		if (!FeatureHelper.Instance.IsKilled(AllowMultiGeoResultsKillSwitch, "03/20/2018", "AllowMultiGeoResultsKillSwitch") && WasPreferenceSpecified("IncludeCrossGeoResultsWarningMayFailRandomly"))
		{
			if (startRow + rowLimit > 500)
			{
				throw new NotSupportedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Cross geo results are limited to 500.");
			}
			return true;
		}
		return false;
	}

	internal static bool WasPreferenceSpecified(params string[] preferences)
	{
		bool result = false;
		if (preferences != null)
		{
			IRestRequestProcessor currentRestRequestProcessor = SPObjectFactory.Instance.CurrentRestRequestProcessor;
			if (currentRestRequestProcessor != null && currentRestRequestProcessor.Headers != null)
			{
				currentRestRequestProcessor.Headers.TryGetValue("Prefer", out var value);
				if (value != null)
				{
					foreach (string text in preferences)
					{
						int num = value.IndexOf(text, StringComparison.Ordinal);
						if (num >= 0)
						{
							char c = ',';
							if (num > 0)
							{
								c = value[num - 1];
							}
							char c2 = ',';
							if (num + text.Length < value.Length)
							{
								c2 = value[num + text.Length];
							}
							if ((c == ',' || c == ' ') && (c2 == ',' || c2 == ' '))
							{
								result = true;
								break;
							}
						}
					}
				}
			}
		}
		return result;
	}

	internal static bool IsNonIndexedColumnQueryAllowed()
	{
		if (!FeatureHelper.Instance.IsKilled(UseCommonCodeToCheckPreferenceKillSwitch, "20180213", "UseCommonCodeToCheckPreferenceKillSwitch"))
		{
			if (WasPreferenceSpecified("allowthrottleablequeries"))
			{
				SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Client used deprecated 'allowthrottleablequeries' preference");
				return true;
			}
			return WasPreferenceSpecified("HonorNonIndexedQueriesWarningMayFailRandomly");
		}
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current.RequestProcessor is IRestRequestProcessor restRequestProcessor && restRequestProcessor.Headers.ContainsKey("Prefer") && restRequestProcessor.Headers["Prefer"] != null && restRequestProcessor.Headers["Prefer"].IndexOf("HonorNonIndexedQueriesWarningMayFailRandomly", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	internal static void InitalizeLoginNameToIdMap(Dictionary<string, string> loginNameToPuid, SPListItem item, string fieldName)
	{
		string loginName = GetLoginName(item, fieldName);
		if (!string.IsNullOrEmpty(loginName) && !loginNameToPuid.ContainsKey(loginName))
		{
			loginNameToPuid.Add(loginName, null);
		}
	}

	internal static string GetStandardId(SPListItem item, FileSystemItemIdType idType, string folderId)
	{
		if (idType == FileSystemItemIdType.CompositeId)
		{
			return item.UniqueId.ToString();
		}
		string text = item.GetValue("FileLeafRef").ToString();
		return SPUrlUtility.CombineUrl(folderId, text);
	}

	internal static int GetRowLimit(this RESTfulQuery restfulQuery)
	{
		int result = 200;
		if (restfulQuery.QueryableExpression != null)
		{
			int valueOrDefault = restfulQuery.QueryableExpression.Take.GetValueOrDefault();
			if (valueOrDefault > 0)
			{
				int val = 5000;
				if (!FeatureHelper.Instance.IsKilled(UseWebApplicationConfiguredMaxItemsKillSwitch, "20190130", "UseWebApplicationConfiguredMaxItemsKillSwitch"))
				{
					SPContext current = SPContext.Current;
					if (current != null && current.Site != null)
					{
						val = (int)current.Site.WebApplication.MaxItemsPerThrottledOperation;
					}
				}
				result = Math.Min(valueOrDefault, val);
			}
		}
		return result;
	}
}
