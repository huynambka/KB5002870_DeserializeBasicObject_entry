using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.SoapServer;

public class Wopi : IHttpHandler
{
	private const string WopiPath = "/_vti_bin/wopi.ashx/";

	private const string WopiFileSubpath = "files/";

	private const string WopiFolderSubpath = "folders/";

	private const string HostName = "SharePoint";

	private const int _lockTimeoutMinutes = 30;

	private const int LongRequestTimeMs = 180000;

	private const int ProofExpiry = 20;

	private const int RsaKeySize = 2048;

	private const string _wopiFormValue = "FORMS";

	private const string DownloadPage = "download.aspx";

	private const string DownloadPageSourceUrlQueryPara = "sourceUrl";

	private const string DownloadPageUniqueIdQueryPara = "UniqueId";

	private const string pmoQueryString = "pmo!";

	private static string _wopiPrefix = "/wopi.ashx/";

	private static string _filesSubpath = "files/";

	private static string _foldersSubpath = "folders/";

	private static bool _secureStoreAvailable = false;

	private static bool _secureStoreAvailablityDetermined = false;

	private static object _secureStoreAvailabilityLock = new object();

	private static Guid KillSwitchDecodeUrl = new Guid("F770DA75-84DE-43E2-B5CF-AACC9CD25299");

	private static Guid KillSwitchDecodeUrl2 = new Guid("4D0C546A-32B9-47B2-87D6-EF8C1C71692B");

	private static Guid KillSwitchCheckInputFileName = new Guid("60A5C528-686C-4994-B921-B58D310058D5");

	private static Guid KillSwitchUseBufferStream = new Guid("2E349FCE-2389-4B78-855A-4402057DE73D");

	private static Guid KillSwitchRemoveUPASyncError = new Guid("3D658843-AC73-4FAC-8919-1014559CD6D0");

	private static Guid KillSwitchSetSaveFlag = new Guid("23FC0B1B-64F2-4688-B84D-9DC08025B082");

	private static Guid KillSwitchSetMultiAuthEditorsFlag = new Guid("80F9AFBC-88E9-4842-B1F0-10858D8A244F");

	private static Guid KillSwitchUriProtection = new Guid("1691289C-8F3E-43C9-AEF3-3FA01079BF5F");

	private static readonly Guid KillSwitchId_AddCheckFolderResponse = new Guid("93E7DA2D-2C4D-4C3B-8641-862507DB807E");

	private static readonly Guid KillSwitchVisioDrawingCreation = new Guid("43014B1D-5EDC-4845-B636-786793327613");

	private static readonly Guid KillSwitchVisioEditFakeLicense = new Guid("BDE14C63-89F3-40C1-80AA-136EF1076BE6");

	private static readonly Guid KillSwitchVisioEditPreviewFlagCheck = new Guid("C7286855-7EA9-4A40-9BB5-5EA4BFAB8CC2");

	private static readonly Guid KillSwitchVisioEditWebEditingDisabled = new Guid("B28FB493-7269-4D2C-AB34-99482E64759F");

	private static readonly Guid KillSwitchVisioEditLicense = new Guid("75D2F2A7-BAAA-4FE4-A315-D9C10A9F33AE");

	private static readonly Guid KillSwitchVisioEditPreviewBanner = new Guid("6D45593D-DE05-468F-AC31-41DDD0A7DF1B");

	private static readonly Guid KillSwitchEnforceVisioEditLicense = new Guid("aec820b0-20a9-4be2-abf8-106d4b42db09");

	private static readonly Guid KillSwitchReturnRealOwnerId = new Guid("327D360C-0AAD-4BD6-BF82-F812404EC340");

	private static readonly Guid KillSwitchReturnFirstRelease = new Guid("327D360C-0AAD-4BD6-BF82-F812404EC340");

	private static readonly Guid KillSwitchUseWebMsFormsCanBeEnabled = new Guid("F78E2BDA-D32D-430E-B42F-E96742BF4CBA");

	private static readonly Guid KillSwitchReturnAADObjectId = new Guid("11246372-B3D8-45B8-AF01-0580203ABE49");

	private static readonly Guid KillSwitchReturnPrecenseInfoId = new Guid("4EF4ED31-6C83-436E-B1F8-A77C9E494BA7");

	private static readonly Guid KillSwitchReturnAADObjectIdForFolder = new Guid("6e712e05-5b5b-4fee-be82-ca13302edb0b");

	private static readonly Guid KillSwitchEnableHostBiEnabledLicenseAsNonPreviewFeature = new Guid("CB60A5E8-7D00-4CAA-9DD5-E912B991483B");

	private static readonly Guid KillSwitchLastModifiedTime = new Guid("56EAB481-B537-4350-8880-571857EDDA97");

	private static readonly Guid KillSwitchReviewPermission = new Guid("663954DC-8864-4C67-BAB6-B52813074A0D");

	private static readonly Guid KillSwitchToaaUserCanNotUseClient = new Guid("39D2C28F-9AD6-49DC-92F2-64B72ED3A826");

	private static readonly string[] _knownHostUrls = new string[4] { "https://teams.skype.com", "https://ppespaces.skype.com", "https://devspaces.skype.com", "https://teams.microsoft.com" };

	private static readonly string[] g_licences = new string[1] { "SPO_Education" };

	private static readonly Guid ReturnNewErrorCodeKillSwitch = new Guid("45389797-B869-485B-A03A-F88536862B9A");

	private static readonly Guid FixDocsetUrlKillSwitch = new Guid("016B4C85-27E6-4D20-B824-4B97C85096F4");

	private static readonly Guid ReturnWorkflowKillSwitch = new Guid("A8692D2B-E236-4E9F-9B88-98741078C30D");

	private static readonly Guid ReturnFolderNameKillSwitch = new Guid("3E321703-26AE-439A-BEEA-7CA398A9684F");

	private static readonly Guid SignInUrlForAnonymousKillSwitch = new Guid("6DFA1597-9625-4E1B-B9AB-F92C3A4416D0");

	private static bool SupportPoundHash => SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(KillSwitchDecodeUrl2, "2/26/2017", "Support PoundPercent for ASP.net action", (FlightId)1);

	public bool IsReusable => false;

	private static void MarkUPAOutOfSync(HttpContext context, CommonRequestData data)
	{
		ULS.SendTraceTag(2359762u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI ({0}) - UPA Appears to be out of sync: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
		{
			data.Request,
			SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
			data.MachineName,
			data.ClientVersion,
			data.CorrelationID
		});
		context.Response.Headers["X-WOPI-Misc"] = "SyncUPA";
	}

	private static SPUserToken GetCachedSpUserToken(SPWeb contextWeb, string loginName)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		Stopwatch stopwatch = Stopwatch.StartNew();
		SPUserToken userToken = null;
		SPSecurity.RunWithElevatedSiteAndWeb(contextWeb, (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			userToken = new SPUserToken(elevatedWeb.Request.GetUserToken(elevatedWeb.Url, loginName, false));
		});
		stopwatch.Stop();
		if (userToken != null)
		{
			ULS.SendTraceTag(2466508u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "GetCachedSpUserToken - Success! [{0} ms]", new object[1] { stopwatch.ElapsedMilliseconds });
		}
		else
		{
			ULS.SendTraceTag(2466509u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "GetCachedSpUserToken - Failed to get the userToken! [{0} ms]", new object[1] { stopwatch.ElapsedMilliseconds });
		}
		return userToken;
	}

	private static WopiObjectHolder ObjectsFromWopiContext(HttpContext context, CommonRequestData data, CommonResponseData responseData, bool isFolderNotFile)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		Stopwatch sw = Stopwatch.StartNew();
		Guid guid;
		try
		{
			guid = new Guid(data.Id);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(918047u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - SPFileFromWopiId - Bad Id: {0}", new object[1] { data.Id });
			UpdatePerfTraceHeader(context, data, responseData, "ObjectsFromWopiContext", sw);
			SetResponseStatus(context.Response, 404, "Bad guid: " + data.Id);
			return null;
		}
		WopiTokenContext val = SPWOPIHost.ParseApplicationContext(data.AppContext);
		SPSite contextSite = SPControl.GetContextSite(context);
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		SPSite val2 = null;
		SPWeb val3 = null;
		bool flag = false;
		try
		{
			if (contextSite.Zone != val.Zone || data.InUseSPUserTokenFallback)
			{
				flag = true;
				SPUrlZone zone = val.Zone;
				if (data.InUseSPUserTokenFallback)
				{
					string loginName = ((SPPrincipal)contextWeb.CurrentUser).LoginName;
					SPUserToken cachedSpUserToken = GetCachedSpUserToken(contextWeb, loginName);
					val2 = new SPSite(contextSite.ID, zone, cachedSpUserToken);
				}
				else
				{
					val2 = new SPSite(contextSite.ID, zone);
				}
				val3 = val2.OpenWeb(contextWeb.ID);
			}
			else
			{
				val2 = contextSite;
				val3 = contextWeb;
			}
			val3.SetMondoProcHint(784);
			val3.AllowUnsafeUpdates = true;
			if (isFolderNotFile)
			{
				SPFolder folder = val3.GetFolder(guid);
				if (folder != null)
				{
					WopiPermissions wopiPermissions = GetWopiPermissions(folder, val2, val);
					if (!SPWOPIHost.FPermsMatchTokenContext(folder.EffectiveRawPermissions, val, val2))
					{
						if (!data.InUseSPUserTokenFallback)
						{
							MarkUPAOutOfSync(context, data);
							if (SPKillSwitch.IsActivated(KillSwitchRemoveUPASyncError, "07/12/2017", "Remove UPA out of sync error.") && FailOnPermissionMismatch(data.Request))
							{
								throw new WopiAuthenticationFailureException("permission mismatch from access_token");
							}
						}
						else
						{
							ULS.SendTraceTag(2466510u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - ObjectsFromWopiContext - Permissions mismatch during SPUserToken retry attempt");
						}
					}
					WopiObjectHolder result = new WopiObjectHolder(val2, val3, folder, wopiPermissions, val, flag);
					flag = false;
					return result;
				}
				ULS.SendTraceTag(1708833u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - ObjectsFromWopiContext - Failed to find folder object from guid {0}", new object[1] { guid });
			}
			else
			{
				SPFile file = val3.GetFile(guid);
				if (file != null)
				{
					WopiPermissions wopiPermissions2 = GetWopiPermissions(file, val2, val);
					if (!SPWOPIHost.FPermsMatchTokenContext(file.EffectiveRawPermissions, val, val2))
					{
						if (!data.InUseSPUserTokenFallback)
						{
							MarkUPAOutOfSync(context, data);
							if (SPKillSwitch.IsActivated(KillSwitchRemoveUPASyncError, "07/12/2017", "Remove UPA out of sync error.") && FailOnPermissionMismatch(data.Request))
							{
								throw new WopiAuthenticationFailureException("permission mismatch from access_token");
							}
						}
						else
						{
							ULS.SendTraceTag(2466511u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - ObjectsFromWopiContext - Permissions mismatch during SPUserToken retry attempt");
						}
					}
					WopiObjectHolder result2 = new WopiObjectHolder(val2, val3, file, wopiPermissions2, val, flag);
					flag = false;
					return result2;
				}
				ULS.SendTraceTag(1708834u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - ObjectsFromWopiContext - Failed to find file object from guid {0}", new object[1] { guid });
			}
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(2359763u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - UnauthorizedAccessException in ObjectsFromWopiContext: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}, e: {5}]", new object[6]
			{
				data.Request,
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				data.MachineName,
				data.ClientVersion,
				data.CorrelationID,
				ex2
			});
			if (data.InUseSPUserTokenFallback)
			{
				UpdatePerfTraceHeader(context, data, responseData, "ObjectsFromWopiContext InUseSPUserTokenFallback", sw);
				throw;
			}
			if (val.CanRead)
			{
				MarkUPAOutOfSync(context, data);
			}
			UpdatePerfTraceHeader(context, data, responseData, "ObjectsFromWopiContext WopiAuthenticationFailure", sw);
			throw new WopiAuthenticationFailureException("UnauthorizedAccessException thrown in ObjectsFromWopiContext", ex2);
		}
		finally
		{
			if (flag)
			{
				if (val3 != null)
				{
					val3.Dispose();
				}
				if (val2 != null)
				{
					val2.Dispose();
				}
			}
		}
		SetResponseStatus(context.Response, 404, "Getting SharePoint objects from WOPI context failed.");
		UpdatePerfTraceHeader(context, data, responseData, "ObjectsFromWopiContext Failed", sw);
		return null;
	}

	private static string WopiVersionFromFile(SPFile file)
	{
		return SPHttpUtility.UrlKeyValueEncode(file.ETag);
	}

	public static string SPTimeZoneInformationToString(SPTimeZoneInformation timeZoneInformation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		return TimeZoneInformation.ConvertToString(((SPTimeZoneInformation)(ref timeZoneInformation)).Bias, SPSystemTimeToString(((SPTimeZoneInformation)(ref timeZoneInformation)).StandardDate), ((SPTimeZoneInformation)(ref timeZoneInformation)).StandardBias, SPSystemTimeToString(((SPTimeZoneInformation)(ref timeZoneInformation)).DaylightDate), ((SPTimeZoneInformation)(ref timeZoneInformation)).DaylightBias);
	}

	public static string SPSystemTimeToString(SPSystemTime systemTime)
	{
		return SystemTime.ConvertToString(((SPSystemTime)(ref systemTime)).Year, ((SPSystemTime)(ref systemTime)).Month, ((SPSystemTime)(ref systemTime)).DayOfWeek, ((SPSystemTime)(ref systemTime)).Day, ((SPSystemTime)(ref systemTime)).Hour, ((SPSystemTime)(ref systemTime)).Minute, ((SPSystemTime)(ref systemTime)).Second, ((SPSystemTime)(ref systemTime)).Milliseconds);
	}

	private static bool PermsRequireRestrictedWebUse(SPBasePermissions perms)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (SPWOPIHost.HasViewListItems(perms))
		{
			return !SPWOPIHost.HasOpenItems(perms);
		}
		return false;
	}

	private static bool PermsValidForDownload(SPBasePermissions perms)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SPWOPIHost.HasOpenItems(perms);
	}

	private static bool PermsValidForClientIntegration(SPBasePermissions perms)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I8
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if ((perms & 0x1000000000L) == 68719476736L)
		{
			return SPWOPIHost.HasOpenItems(perms);
		}
		return false;
	}

	private static WopiPermissions GetCoreWopiPermissions(SPBasePermissions perms, SPUser user, bool isFolder)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		WopiPermissions wopiPermissions = new WopiPermissions();
		bool flag = user != null && user.IsShareByLinkGuestUser;
		wopiPermissions.CanRead = SPWOPIHost.PermsValidForRead(perms);
		wopiPermissions.CanReview = SPWOPIHost.PermsValidForReview(perms);
		wopiPermissions.RestrictedWebUse = PermsRequireRestrictedWebUse(perms);
		wopiPermissions.CanWrite = SPWOPIHost.PermsValidForWrite(perms);
		if (SPKillSwitch.IsActivated(KillSwitchToaaUserCanNotUseClient, "1/25/2018", "ToaaUserCanNotUseClient"))
		{
			wopiPermissions.CanUseClient = !flag && PermsValidForClientIntegration(perms);
		}
		else
		{
			wopiPermissions.CanUseClient = !flag && user != null && !user.IsEmailAuthenticationGuestUser && PermsValidForClientIntegration(perms);
		}
		bool flag2 = user != null && flag && !SPGuestSharingHelper.IsAnonymousGuestUsername(((SPPrincipal)user).LoginName);
		wopiPermissions.CanDownload = !isFolder && !flag2 && PermsValidForDownload(perms);
		return wopiPermissions;
	}

	private static WopiPermissions GetWopiPermissions(SPFile file, SPSite site, WopiTokenContext tokenContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions perms = SPWOPIHostUtility.ApplyPolicyToEffectiveRawPermissions(tokenContext, file.EffectiveRawPermissions, site);
		WopiPermissions coreWopiPermissions = GetCoreWopiPermissions(perms, file.Web.CurrentUser, isFolder: false);
		SPEffectiveInformationRightsManagementSettings irmSettings = SPWOPIHost.GetIrmSettings(file);
		if (irmSettings != null && irmSettings.EnableDocumentBrowserPublishingView)
		{
			coreWopiPermissions.CanUseClient = false;
			coreWopiPermissions.CanDownload = false;
		}
		if (SPUtility.IsAuthenticatedWopiRequest())
		{
			coreWopiPermissions.HasEditLicense = tokenContext.HasEditLicense;
			coreWopiPermissions.CanWrite = tokenContext.HasEditLicense;
		}
		else
		{
			coreWopiPermissions.HasEditLicense = true;
			if (coreWopiPermissions.CanWrite && !tokenContext.HasEditLicense)
			{
				WopiZone wOPIZone = SPFileUrlRedirectManager.Local.WOPIZone;
				ActionEntry val = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(string.Empty, wOPIZone, (WopiAction)2, Path.GetExtension(file.ServerRelativeUrl), string.Empty, (WopiCapability)0));
				if (val != null && val.ShouldCheckLicense)
				{
					coreWopiPermissions.HasEditLicense = false;
					coreWopiPermissions.CanWrite = false;
				}
			}
		}
		coreWopiPermissions.Licenses = GetLicenses(site, file.Web);
		return coreWopiPermissions;
	}

	private static WopiPermissions GetWopiPermissions(SPFolder folder, SPSite site, WopiTokenContext tokenContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions perms = SPWOPIHostUtility.ApplyPolicyToEffectiveRawPermissions(tokenContext, folder.EffectiveRawPermissions, site);
		WopiPermissions coreWopiPermissions = GetCoreWopiPermissions(perms, folder.ParentWeb.CurrentUser, isFolder: true);
		SPInformationRightsManagementSettings irmSettings = SPWOPIHost.GetIrmSettings((SPList)(object)folder.DocumentLibrary);
		if (irmSettings != null && irmSettings.EnableDocumentBrowserPublishingView)
		{
			coreWopiPermissions.CanUseClient = false;
			coreWopiPermissions.CanDownload = false;
		}
		coreWopiPermissions.HasEditLicense = true;
		if (coreWopiPermissions.CanWrite && !tokenContext.HasEditLicense)
		{
			string text = folder.ProgID;
			if (string.IsNullOrEmpty(text))
			{
				text = ((!(tokenContext.Restriction == "LEGACYWEBSERVICE")) ? "OneNote.Notebook" : "Excel.LegacyWebService");
			}
			WopiZone wOPIZone = SPFileUrlRedirectManager.Local.WOPIZone;
			ActionEntry val = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(string.Empty, wOPIZone, (WopiAction)2, string.Empty, text, (WopiCapability)0));
			if (val != null && val.ShouldCheckLicense)
			{
				coreWopiPermissions.HasEditLicense = false;
				coreWopiPermissions.CanWrite = false;
			}
		}
		coreWopiPermissions.Licenses = GetLicenses(site, folder.ParentWeb);
		return coreWopiPermissions;
	}

	private static string GetLicenses(SPSite site, SPWeb web)
	{
		string text = ((SPPersistedObject)SPFarm.Local).Properties["WopiLicensing"] as string;
		List<string> list = new List<string>();
		if (text != null)
		{
			string[] array = text.Split(',');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (site.CompatibilityLevel < 15 || site.WebApplication.IsUserLicensedForEntity(text2))
				{
					if (!SPKillSwitch.IsActivated(KillSwitchEnableHostBiEnabledLicenseAsNonPreviewFeature, "6/12/2017", "KillSwitchEnableHostBiEnabledLicenseAsNonPreviewFeature"))
					{
						ULS.SendTraceTag(23414105u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "KillSwitchEnableHostBiEnabledLicenseAsNonPreviewFeature not active, adding license {0}", new object[1] { text2 });
						list.Add(text2);
					}
					else if (!text2.Equals("HostBIEnabled") || site.SiteSubscription == null || SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription))
					{
						list.Add(text2);
					}
					else
					{
						list.Add(string.Format(CultureInfo.InvariantCulture, "_Removed_{0}_", new object[1] { text2 }));
						ULS.SendTraceTag(6125643u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - GetLicenses: Removing license '{0}' due to compliance (Tenant 'Preview Features' disabled)", new object[1] { text2 });
					}
				}
			}
		}
		if (site.WebApplication.IsUserLicensedForEntity("VisioServices"))
		{
			list.Add("VisioServices");
		}
		if (!SPKillSwitch.IsActivated(KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
		{
			if (!SPKillSwitch.IsActivated(KillSwitchEnforceVisioEditLicense, "12/28/2017", "KillSwitchEnforceVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceVisioEditLicenseCheck))
			{
				bool flag = site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit");
				list.Add(flag ? "VisioDrawingCreationEnabled" : "VisioDrawingCreationDisabled");
			}
			else if (!SPKillSwitch.IsActivated(KillSwitchVisioEditPreviewBanner, "09/17/2017", "KillSwitchVisioEditPreviewBanner"))
			{
				bool flag2 = web != null && web.SiteSubscriptionSettingsCache != null && web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled;
				bool flag3 = site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit");
				bool flag4 = ((SPContext.Current != null) ? VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation) : VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]).GetExpFeature<IExpFeatureToggle>(ExpFeatureId.VisioDrawingCreation, new KeyValuePair<string, string>[0]).Enabled);
				list.Add((flag3 || flag2 || flag4) ? "VisioDrawingCreationEnabled" : "VisioDrawingCreationDisabled");
				if (!flag3 && (flag2 || flag4))
				{
					list.Add("VisioDrawingCreationPreview");
				}
			}
			else
			{
				bool flag5 = false || (web != null && web.SiteSubscriptionSettingsCache != null && web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled) || ((SPContext.Current != null) ? VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation) : VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]).GetExpFeature<IExpFeatureToggle>(ExpFeatureId.VisioDrawingCreation, new KeyValuePair<string, string>[0]).Enabled) || site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit");
				list.Add(flag5 ? "VisioDrawingCreationEnabled" : "VisioDrawingCreationDisabled");
			}
		}
		else if (!SPKillSwitch.IsActivated(KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
		{
			bool flag6 = false;
			try
			{
				VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
				bool flag7 = false;
				bool flag8 = false;
				if (!SPKillSwitch.IsActivated(KillSwitchVisioEditPreviewFlagCheck, "06/29/2017", "KillSwitchVisioEditPreviewFlagCheck"))
				{
					flag8 = ((web != null && web.SiteSubscriptionSettingsCache != null) ? web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled : SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription));
					flag7 = ((SPContext.Current != null) ? VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation) : newSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.VisioDrawingCreation, new KeyValuePair<string, string>[0]).Enabled);
				}
				else
				{
					flag8 = SPTenantAdmin.CheckTenantPreviewFeaturesEnabled(site.SiteSubscription);
					flag7 = newSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.VisioDrawingCreation, new KeyValuePair<string, string>[0]).Enabled;
				}
				if (flag7 || flag8)
				{
					flag6 = true;
					ULS.SendTraceTag(23474828u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - Visio Creation OptIn check succeeded.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23474829u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI - Visio Creation OptIn check failed with exception: {0}.", new object[1] { ex });
			}
			list.Add(flag6 ? "VisioDrawingCreationEnabled" : "VisioDrawingCreationDisabled");
		}
		if (!SPKillSwitch.IsActivated(KillSwitchUseWebMsFormsCanBeEnabled, "06/21/2017", "KillSwitchUseWebMsFormsCanBeEnabled"))
		{
			if (web != null && web.MsFormsCanBeEnabled)
			{
				list.Add("HostMsFormEnabled");
			}
		}
		else if (site.MsFormsCanBeEnabled)
		{
			list.Add("HostMsFormEnabled");
		}
		string text3 = string.Join(",", list);
		ULS.SendTraceTag(2990618u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - GetLicenses: Got licensesBlob = '{0}', found selectedLicenseStrings = '{1}'", new object[2] { text, text3 });
		return text3;
	}

	public static string UserIdHashFromAccessToken(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			return "1";
		}
		using HashAlgorithm hashAlgorithm = new SHA256Managed();
		byte[] array = hashAlgorithm.ComputeHash(Encoding.ASCII.GetBytes(token));
		StringBuilder stringBuilder = new StringBuilder();
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			stringBuilder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	private static bool IsSecureStoreAvailable()
	{
		if (_secureStoreAvailablityDetermined)
		{
			return _secureStoreAvailable;
		}
		lock (_secureStoreAvailabilityLock)
		{
			if (_secureStoreAvailablityDetermined)
			{
				return _secureStoreAvailable;
			}
			try
			{
				SecureStoreHelper.GetSecureStoreProvider();
				_secureStoreAvailable = true;
			}
			catch (ArgumentNullException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			catch (FileLoadException)
			{
			}
			catch (BadImageFormatException)
			{
			}
			catch (Exception ex5)
			{
				if (SPUtility.FIsProcessCriticalException(ex5))
				{
					throw;
				}
				ULS.SendTraceTag(1622753u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI SecureStoreLoad - Unexpected Exception trying to load secure store [e: {0}]", new object[1] { ex5 });
			}
			finally
			{
				_secureStoreAvailablityDetermined = true;
			}
		}
		return _secureStoreAvailable;
	}

	private static CommonRequestData ParseRequest(HttpContext context, CommonResponseData responseData, bool isAuthenticatedWopiRequest)
	{
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		Stopwatch sw = Stopwatch.StartNew();
		HttpRequest request = context.Request;
		CommonRequestData commonRequestData = new CommonRequestData();
		int num = request.Path.IndexOf(_wopiPrefix, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return commonRequestData;
		}
		bool.TryParse(request.Headers["X-WOPI-PerfTraceRequested"] ?? string.Empty, out var result);
		commonRequestData.PerfTraceRequested = result;
		int num2 = (int)Math.Round(DateTime.Now.Subtract(HttpContext.Current.Timestamp).TotalMilliseconds, 0);
		UpdatePerfTraceHeader(context, commonRequestData, responseData, "PreWopi", num2);
		commonRequestData.AccessToken = SPRequestParameterUtility.GetValue<string>(request, "access_token") ?? string.Empty;
		commonRequestData.SessionContext = WopiOM.DecodeBase64String(request.Headers["X-WOPI-SessionContext"]);
		commonRequestData.ClientVersion = request.Headers["X-WOPI-ClientVersion"] ?? string.Empty;
		commonRequestData.MachineName = request.Headers["X-WOPI-MachineName"] ?? string.Empty;
		commonRequestData.CorrelationID = request.Headers["X-WOPI-CorrelationID"] ?? string.Empty;
		commonRequestData.RestrictedUseScenario = string.Empty;
		SPIncomingApplicationContext withoutCreating = SPThreadContext.GetWithoutCreating<SPIncomingApplicationContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(6099914u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ParseRequest - SPIncomingApplicationContext is null. url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, AccessToken: {4}]", new object[5]
			{
				SPAlternateUrl.ContextUri.AbsoluteUri,
				commonRequestData.MachineName,
				commonRequestData.ClientVersion,
				commonRequestData.CorrelationID,
				commonRequestData.AccessToken
			});
		}
		else if (SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			if (SPWOPIHost.IsAppPlusUserWopiRequest || SPWOPIHost.IsAppOnlyWopiRequest)
			{
				SPSharedRequestContext withoutCreating2 = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				if (withoutCreating2 == null)
				{
					ULS.SendTraceTag(16783451u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "No SPSharedRequestContext has been set so a noauth request cannot be processed.");
					throw new SPException("No SPSharedRequestContext has been set.");
				}
				commonRequestData.AppContext = withoutCreating2.AppCtxClaim;
			}
			else
			{
				commonRequestData.AppContext = withoutCreating.Context;
			}
		}
		else
		{
			commonRequestData.AppContext = withoutCreating.Context;
		}
		if (!string.IsNullOrEmpty(request.Headers["X-WOPI-UsingRestrictedScenario"]))
		{
			commonRequestData.RestrictedUseScenario = request.Headers["X-WOPI-UsingRestrictedScenario"];
		}
		else if (!string.IsNullOrEmpty(request.Headers["X-WOPI-UsingRestrictedSecnario"]))
		{
			commonRequestData.RestrictedUseScenario = request.Headers["X-WOPI-UsingRestrictedSecnario"];
		}
		commonRequestData.RelativeTarget = WopiOM.DecodeUtf7(request.Headers["X-WOPI-RelativeTarget"]);
		string text = request.Path.Substring(num + _wopiPrefix.Length);
		if (text.StartsWith(_filesSubpath, StringComparison.OrdinalIgnoreCase))
		{
			commonRequestData.Type = WopiType.File;
			int num3 = text.IndexOf('/', _filesSubpath.Length);
			if (num3 == 0 || num3 == text.Length)
			{
				return commonRequestData;
			}
			if (num3 < 0)
			{
				if (isAuthenticatedWopiRequest)
				{
					ULS.SendTraceTag(6584275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ParseRequest -  Cannot process request for WOPI metadata");
					return commonRequestData;
				}
				if (SPFarm.Local.ServerDebugFlags.Contains(53512))
				{
					ULS.SendTraceTag(503959940u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ParseRequest - WOPI Src extraction by ignoring WOPI tag is disabled");
					commonRequestData.Id = text.Substring(_filesSubpath.Length);
				}
				else
				{
					commonRequestData.Id = ExtractWopiSrcId(text.Substring(_filesSubpath.Length));
				}
				if (request.HttpMethod == "GET")
				{
					commonRequestData.Request = WopiRequest.CheckFile;
				}
				else if (request.HttpMethod == "POST")
				{
					switch (request.Headers["X-WOPI-Override"])
					{
					case "UNLOCK":
						commonRequestData.Request = WopiRequest.Unlock;
						break;
					case "REFRESH_LOCK":
						commonRequestData.Request = WopiRequest.RefreshLock;
						break;
					case "LOCK":
						if (string.IsNullOrEmpty(request.Headers["X-WOPI-OldLock"]))
						{
							commonRequestData.Request = WopiRequest.Lock;
						}
						else
						{
							commonRequestData.Request = WopiRequest.UnlockAndRelock;
						}
						break;
					case "GET_RESTRICTED_LINK":
						commonRequestData.Request = WopiRequest.GetRestrictedLink;
						break;
					case "REVOKE_RESTRICTED_LINK":
						commonRequestData.Request = WopiRequest.RevokeRestrictedLink;
						break;
					case "COBALT":
						commonRequestData.Request = WopiRequest.Cobalt;
						break;
					case "DELETE":
						commonRequestData.Request = WopiRequest.DeleteFile;
						break;
					case "PUT_RELATIVE":
						commonRequestData.Request = WopiRequest.PutRelativeFile;
						break;
					case "READ_SECURE_STORE":
						commonRequestData.Request = WopiRequest.ReadSecureStore;
						break;
					case "RENAME_FILE":
						commonRequestData.Request = WopiRequest.RenameFile;
						break;
					case "GET_MORE_INFO":
						commonRequestData.Request = WopiRequest.GetMoreInfo;
						break;
					case "ADD_ACTIVITIES":
						commonRequestData.Request = WopiRequest.AddActivities;
						break;
					case "CHECK_USER_ACCESS":
						commonRequestData.Request = WopiRequest.CheckUserAccess;
						break;
					default:
						ULS.SendTraceTag(5252641u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ParseRequest - Unknown WopiHeaders.Override value: {0}", new object[1] { request.Headers["X-WOPI-Override"] });
						break;
					}
				}
				return commonRequestData;
			}
			if (SPFarm.Local.ServerDebugFlags.Contains(53512))
			{
				ULS.SendTraceTag(503959939u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ParseRequest - WOPI Src extraction by ignoring WOPI tag is disabled");
				commonRequestData.Id = text.Substring(_filesSubpath.Length, num3 - _filesSubpath.Length);
			}
			else
			{
				commonRequestData.Id = ExtractWopiSrcId(text.Substring(_filesSubpath.Length, num3 - _filesSubpath.Length));
			}
			string text2 = text.Substring(num3 + 1);
			if (text2.Equals("contents", StringComparison.OrdinalIgnoreCase))
			{
				if (request.HttpMethod == "GET")
				{
					commonRequestData.Request = WopiRequest.GetFile;
				}
				else if (request.HttpMethod == "POST")
				{
					if (request.Headers["X-WOPI-Override"] == "PUT")
					{
						commonRequestData.Request = WopiRequest.PutFile;
					}
					else if (isAuthenticatedWopiRequest)
					{
						commonRequestData.Request = WopiRequest.PutFile;
					}
				}
			}
			string entryName = string.Format(CultureInfo.InvariantCulture, "Parse{0}", new object[1] { commonRequestData.Request });
			UpdatePerfTraceHeader(context, commonRequestData, responseData, entryName, sw);
			return commonRequestData;
		}
		if (text.StartsWith(_foldersSubpath, StringComparison.OrdinalIgnoreCase))
		{
			bool flag = false;
			commonRequestData.Type = WopiType.Folder;
			if (request.HttpMethod == "POST" && request.Headers["X-WOPI-Override"] == "COBALT")
			{
				commonRequestData.Request = WopiRequest.Cobalt;
				flag = true;
			}
			else if (request.HttpMethod != "GET")
			{
				return commonRequestData;
			}
			int num4 = text.IndexOf('/', _foldersSubpath.Length);
			if (num4 == 0 || num4 == text.Length)
			{
				return commonRequestData;
			}
			if (num4 < 0)
			{
				if (SPFarm.Local.ServerDebugFlags.Contains(53512))
				{
					ULS.SendTraceTag(503959938u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ParseRequest - WOPI Src extraction by ignoring WOPI tag is disabled");
					commonRequestData.Id = text.Substring(_foldersSubpath.Length);
				}
				else
				{
					commonRequestData.Id = ExtractWopiSrcId(text.Substring(_foldersSubpath.Length));
				}
				if (!flag)
				{
					commonRequestData.Request = WopiRequest.CheckFolder;
				}
			}
			else
			{
				if (SPFarm.Local.ServerDebugFlags.Contains(53512))
				{
					ULS.SendTraceTag(503959937u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ParseRequest - WOPI Src extraction by ignoring WOPI tag is disabled");
					commonRequestData.Id = text.Substring(_foldersSubpath.Length, num4 - _foldersSubpath.Length);
				}
				else
				{
					commonRequestData.Id = ExtractWopiSrcId(text.Substring(_foldersSubpath.Length, num4 - _foldersSubpath.Length));
				}
				string text3 = text.Substring(num4 + 1);
				if (!flag && text3.Equals("children", StringComparison.OrdinalIgnoreCase))
				{
					commonRequestData.Request = WopiRequest.GetFolderChildren;
				}
			}
			return commonRequestData;
		}
		return commonRequestData;
	}

	internal static string ExtractWopiSrcId(string id)
	{
		ULS.SendTraceTag(503959936u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)200, "WOPI ExtractWopiSrcId - id: {0}", new object[1] { id });
		int num = id.LastIndexOf('_');
		if (num > 0)
		{
			id = id.Substring(0, num);
			ULS.SendTraceTag(503959907u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)200, "WOPI ExtractWopiSrcId - extracted guid: {0}", new object[1] { id });
			return id;
		}
		return id;
	}

	private static bool WopiRequestSupportsSpUserTokenAuth(WopiRequest requestVerb)
	{
		if (requestVerb == WopiRequest.ReadSecureStore)
		{
			return false;
		}
		return true;
	}

	private static bool FailOnPermissionMismatch(WopiRequest requestVerb)
	{
		if (requestVerb == WopiRequest.CheckFile || requestVerb == WopiRequest.CheckFolder)
		{
			return true;
		}
		return false;
	}

	private static string NormalizedUrl()
	{
		string rawUrl = HttpContext.Current.Request.RawUrl;
		string text = SPAlternateUrl.ContextUri.AbsoluteUri.ToUpperInvariant();
		string text2 = SPHttpUtility.UrlPathDecode(text, false);
		string text3 = SPHttpUtility.UrlPathEncode(text2, false, true, true);
		if (!SPKillSwitch.IsActivated(KillSwitchUriProtection, "2/10/2017", "make sure we return the right query string."))
		{
			int num = 0;
			if (text3 != null && rawUrl != null && text3.IndexOf('?') == -1 && (num = rawUrl.IndexOf('?')) > 0)
			{
				ULS.SendTraceTag(21525898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI URL chopped off:  Request url {0} became {1} after NormalizedUrl.", new object[2] { rawUrl, text3 });
				text3 += rawUrl.Substring(num).ToUpperInvariant();
			}
		}
		return text3;
	}

	private static byte[] EncodeNumber(int number)
	{
		return BitConverter.GetBytes(IPAddress.HostToNetworkOrder(number));
	}

	private static byte[] EncodeNumber(long number)
	{
		return BitConverter.GetBytes(IPAddress.HostToNetworkOrder(number));
	}

	private static bool TryParseTimeStampHeader(HttpRequest request, out long ticks, out string errorMsg)
	{
		ticks = 0L;
		errorMsg = "";
		string text = request.Headers["X-WOPI-TimeStamp"];
		if (string.IsNullOrEmpty(text))
		{
			errorMsg = "WOPI Proof: Missing header X-WOPI-TimeStamp";
			return false;
		}
		if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out ticks))
		{
			errorMsg = "WOPI Proof: Invalid headerX-WOPI-TimeStamp";
			return false;
		}
		return true;
	}

	private static bool VerifySignature(HttpRequest request, CommonRequestData requestData, SPPersistedProofKeySet publicKeys)
	{
		if (SPWOPIHost.IsWopiAppOverrideEnabled())
		{
			return true;
		}
		if ((SPPersistedObject)(object)publicKeys == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1708999u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI Proof:  No public keys found to verify the signature.  url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPAlternateUrl.ContextUri.AbsoluteUri,
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			return false;
		}
		if (!TryGetSignedProof(request, requestData, out var signedProof))
		{
			ULS.SendTraceTag(1668067u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI Proof:  Request is missing Proof Signature!  \nurl: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPAlternateUrl.ContextUri.AbsoluteUri,
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			return false;
		}
		TryGetSignedProof(request, requestData, out var signedProof2, old: true);
		if (!TryParseTimeStampHeader(request, out var ticks, out var errorMsg))
		{
			ULS.SendTraceTag(1353698u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, errorMsg + "  \nurl: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPAlternateUrl.ContextUri.AbsoluteUri,
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			return false;
		}
		DateTime value = new DateTime(ticks, DateTimeKind.Utc);
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(requestData.AccessToken);
		string text = NormalizedUrl();
		byte[] bytes2 = uTF8Encoding.GetBytes(text);
		byte[] array = EncodeNumber(ticks);
		ULS.SendTraceTag(1353699u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI ({0}) Proof Data: AccessToken Hash '{1}' [{2} bytes], URL '{3}' [{4} bytes], TimeStamp '{5}' [{6} bytes]  CALLER-[machine: {7}, version: {8}, CorrelationId: {9}]", new object[10]
		{
			requestData.Request,
			requestData.AccessToken.GetHashCode(),
			bytes.Length,
			text,
			bytes2.Length,
			ticks,
			array.Length,
			requestData.MachineName,
			requestData.ClientVersion,
			requestData.CorrelationID
		});
		List<byte> list = new List<byte>(4 + bytes.Length + 4 + bytes2.Length + 4 + array.Length);
		list.AddRange(EncodeNumber(bytes.Length));
		list.AddRange(bytes);
		list.AddRange(EncodeNumber(bytes2.Length));
		list.AddRange(bytes2);
		list.AddRange(EncodeNumber(array.Length));
		list.AddRange(array);
		byte[] array2 = list.ToArray();
		bool flag = TryVerification(array2, signedProof, publicKeys.Current) || TryVerification(array2, signedProof2, publicKeys.Current) || TryVerification(array2, signedProof, publicKeys.Old);
		if (!flag)
		{
			ULS.SendTraceTag(1848921u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI Proof: All WOPI Signature verification attempts failed. ExpectedProofArray= {0}, signedProofCurrent={1}, signedProofOld={2}, publicKeyCurrenty={3}, publicKeyOld={4}", new object[5]
			{
				Encoding.Default.GetString(array2),
				Encoding.Default.GetString(signedProof),
				Encoding.Default.GetString(signedProof2),
				publicKeys.Current,
				publicKeys.Old
			});
			SPUserEngagement.WriteLog("Wopi ProofKey Verification Failure", new Dictionary<string, object>
			{
				{
					"expectedProofArray",
					Encoding.Default.GetString(array2)
				},
				{
					"signedProofCurrent",
					Encoding.Default.GetString(signedProof)
				},
				{
					"signedProofOld",
					Encoding.Default.GetString(signedProof2)
				},
				{ "publicKeysCurrent", publicKeys.Current },
				{ "publicKeysOld", publicKeys.Old }
			});
		}
		bool flag2 = DateTime.UtcNow.Subtract(value).TotalMinutes < 20.0;
		if (!flag2)
		{
			ULS.SendTraceTag(1668096u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI Proof: WOPI Signature has expired");
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	private static bool TryGetSignedProof(HttpRequest request, CommonRequestData logData, out byte[] signedProof, bool old = false)
	{
		signedProof = new byte[0];
		string text = (old ? "X-WOPI-ProofOld" : "X-WOPI-Proof");
		string text2 = request.Headers[text];
		try
		{
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(1353696u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI Proof: Missing header [{0}] for url: {1} \nCALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					text,
					SPAlternateUrl.ContextUri.AbsoluteUri,
					logData.MachineName,
					logData.ClientVersion,
					logData.CorrelationID
				});
				return false;
			}
			signedProof = Convert.FromBase64String(text2);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1353697u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI Proof: Invalid header [{0}] {1} for url: {2} \nCALLER-[machine: {3}, version: {4}, CorrelationId: {5}]", new object[6]
			{
				text,
				text2,
				SPAlternateUrl.ContextUri.AbsoluteUri,
				logData.MachineName,
				logData.ClientVersion,
				logData.CorrelationID
			});
			return false;
		}
		return true;
	}

	private static bool TryVerification(byte[] expectedProof, byte[] signedProof, string publicKeyToTry)
	{
		if (string.IsNullOrEmpty(publicKeyToTry))
		{
			ULS.SendTraceTag(1668097u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Signature verification attempt failed - no public key");
			return false;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048);
		try
		{
			rSACryptoServiceProvider.ImportCspBlob(Convert.FromBase64String(publicKeyToTry));
			bool flag = rSACryptoServiceProvider.VerifyData(expectedProof, "SHA256", signedProof);
			ULS.SendTraceTag(1668098u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Signature verification attempt {0} with public key {1} [{2} ms]", new object[3]
			{
				flag ? "succeeded" : "failed",
				publicKeyToTry,
				stopwatch.Elapsed.Milliseconds
			});
			return flag;
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(1668099u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Unable to verify WOPI Signature - Malformed WOPI proof key data: {0}  Exception ({1} ms elapsed): {2}", new object[3]
			{
				publicKeyToTry,
				stopwatch.Elapsed.Milliseconds,
				ex
			});
			return false;
		}
	}

	private static void SetCommonResponseHeaders(HttpResponse response)
	{
		response.Headers["X-WOPI-ServerVersion"] = SPVersion.FullBuildVersion;
		response.Headers["X-WOPI-MachineName"] = MachineNameHolder.Name;
		if (SPMonitoredScope.Current != null)
		{
			response.Headers["X-WOPI-CorrelationID"] = SPMonitoredScope.Current.Id.ToString();
		}
	}

	private static void UpdatePerfTraceHeader(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, string entryName, Stopwatch sw)
	{
		UpdatePerfTraceHeader(context, requestData, responseData, entryName, sw.ElapsedMilliseconds);
	}

	private static void UpdatePerfTraceHeader(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, string entryName, long elapsedMilliseconds)
	{
		try
		{
			responseData.PerfTrace.Append(GetPerfTraceEntry(entryName, elapsedMilliseconds));
			if (!responseData.WroteToResponse && requestData.PerfTraceRequested)
			{
				context.Response.Headers["X-WOPI-PerfTrace"] = responseData.PerfTrace.ToString();
			}
		}
		catch (HttpException ex)
		{
			ULS.SendTraceTag(2475848u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Exception while trying to UpdatePerfTraceHeaders with: [EntryName: {0}] [Exception: {1}]", new object[2] { entryName, ex });
			responseData.SetWroteToResponse();
		}
	}

	private static string GetPerfTraceEntry(string entryName, long elapsedMilliseconds)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "<{0} {1}=\"{2}\" {3}=\"{4}\" />", "o", "n", entryName, "d", elapsedMilliseconds);
		ULS.SendTraceTag(2217989u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - Got a perf trace entry: {0}", new object[1] { text });
		return text;
	}

	private static string WriteJsonBody<T>(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, T o)
	{
		Stopwatch sw = Stopwatch.StartNew();
		HttpResponse response = context.Response;
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, o);
		int count = (int)memoryStream.Position;
		memoryStream.Seek(0L, SeekOrigin.Begin);
		byte[] buffer = memoryStream.GetBuffer();
		response.Headers.Add("Content-Length", count.ToString("D", CultureInfo.InvariantCulture));
		response.StatusCode = 200;
		responseData.SetWroteToResponse();
		response.OutputStream.Write(buffer, 0, count);
		string result = Encoding.ASCII.GetString(buffer);
		UpdatePerfTraceHeader(context, requestData, responseData, "WriteJsonBody", sw);
		return result;
	}

	private static string WriteJObjectBody(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, JObject o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		Stopwatch sw = Stopwatch.StartNew();
		HttpResponse response = context.Response;
		MemoryStream memoryStream = new MemoryStream();
		using (StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8, 1024, leaveOpen: true))
		{
			JsonTextWriter val = new JsonTextWriter((TextWriter)streamWriter);
			try
			{
				JsonSerializer val2 = new JsonSerializer();
				val2.Serialize((JsonWriter)(object)val, (object)o);
				((JsonWriter)val).Flush();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		int count = (int)memoryStream.Position;
		memoryStream.Seek(0L, SeekOrigin.Begin);
		byte[] buffer = memoryStream.GetBuffer();
		memoryStream.Close();
		response.Headers.Add("Content-Length", count.ToString("D", CultureInfo.InvariantCulture));
		response.StatusCode = 200;
		responseData.SetWroteToResponse();
		response.OutputStream.Write(buffer, 0, count);
		string result = Encoding.ASCII.GetString(buffer);
		UpdatePerfTraceHeader(context, requestData, responseData, "WriteJsonBody", sw);
		return result;
	}

	private static string SubscriberIdFromFile(SPFile file)
	{
		SPSite site = file.Web.Site;
		if (site.SiteSubscription != null)
		{
			return site.SiteSubscription.Id.Id.ToString("N");
		}
		return site.ID.ToString("N");
	}

	private static string SubscriberIdFromFolder(SPFolder folder)
	{
		return folder.ParentListId.ToString("N");
	}

	private static int StagedStreamCopy(Stream source, Stream dest)
	{
		int num = 0;
		int num2 = 0;
		byte[] array = null;
		byte[] array2 = null;
		byte[] array3 = null;
		IAsyncResult asyncResult = null;
		bool flag = true;
		while (flag)
		{
			if (num > 0)
			{
				array3 = array2;
			}
			array2 = ((array == null) ? new byte[64320] : array);
			asyncResult = source.BeginRead(array2, 0, 64320, null, null);
			if (num > 0)
			{
				dest.Write(array3, 0, num);
				array = array3;
			}
			num = source.EndRead(asyncResult);
			if (num <= 0)
			{
				flag = false;
			}
			num2 += num;
		}
		return num2;
	}

	private Stream CopyRequestBodyToStream(HttpContext context, bool useBufferStream = false)
	{
		Stream stream = null;
		try
		{
			int contentLength = context.Request.ContentLength;
			stream = SPUtility.CreateCoordinatedStreamBuffer((long)contentLength);
			if (SPKillSwitch.IsActivated(KillSwitchUseBufferStream, "02/28/2017", "Use BufferStream"))
			{
				useBufferStream = false;
			}
			if (useBufferStream)
			{
				stream = context.Request.GetBufferlessInputStream(disableMaxRequestLength: true);
			}
			else
			{
				context.Request.InputStream.CopyTo(stream, 60000);
			}
			if (stream.Length != contentLength)
			{
				ULS.SendTraceTag(1708835u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - CopyRequestBodyToStream - Failed to read all advertised bytes from caller [read: {0}, expected: {1}]", new object[2] { stream.Length, contentLength });
				stream.Dispose();
				SetResponseStatus(context.Response, 500, "Failed to read all the bytes advertised in Content-Length");
				return null;
			}
			if (!useBufferStream)
			{
				stream.Seek(0L, SeekOrigin.Begin);
			}
			return stream;
		}
		catch (Exception ex)
		{
			stream?.Dispose();
			ULS.SendTraceTag(2360896u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI - CopyRequestBodyToStream throw exception [exception {0}]", new object[1] { ex });
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			SetResponseStatus(context.Response, 500, "CopyRequestBodyToStream throw exception " + ex.Message);
			return null;
		}
	}

	private static void SetResponseStatus(HttpResponse response, int statusCode, string failureReason, int? errorCode = null)
	{
		response.StatusCode = statusCode;
		if (!string.IsNullOrEmpty(failureReason))
		{
			string text = response.Headers["X-WOPI-ServerError"];
			response.Headers["X-WOPI-ServerError"] = (string.IsNullOrEmpty(text) ? failureReason : text);
			if (errorCode.HasValue)
			{
				response.Headers["X-WOPI-ServerErrorCode"] = Convert.ToString(errorCode, CultureInfo.InvariantCulture);
			}
		}
	}

	private static WopiObjectHolder InitAndValidateForFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Invalid comparison between Unknown and I4
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI InitAndValidateForFile", TaggingUtilities.ReserveTag(5633750u), TaggingUtilities.ReserveTag(5633751u), TaggingUtilities.ReserveTag(5633752u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Stopwatch sw = Stopwatch.StartNew();
			if ((SPPersistedObject)(object)SPFileUrlRedirectManager.Local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1709000u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "SPFileUrlRedirectManager not initialized before processing request to URL {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "SPFileUrlRedirectManager is not instantiated.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633753u), "InitAndValidateForFile: SPFileUrlRedirectManage is not instanticated.", (Dictionary<string, object>)null);
				return null;
			}
			WopiObjectHolder wopiObjectHolder = ObjectsFromWopiContext(context, requestData, responseData, isFolderNotFile: false);
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(918050u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - Failed SPFileFromWopiId: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					requestData.Request,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633754u), "InitAndValidateForFile: SPFileFromWopiId failed.", (Dictionary<string, object>)null);
				return null;
			}
			SPFile file = wopiObjectHolder.File;
			if (!SPUtility.IsAuthenticatedWopiRequest())
			{
				if (!SPWOPIHost.IsWOPIEnabled(file))
				{
					ULS.SendTraceTag(2369408u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - WOPI is not enabled for this file (filename: {1})", new object[2] { requestData.Request, file.Name });
					SetResponseStatus(context.Response, 404, "WOPI is not enabled for the requested file's parent list");
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633755u), "InitAndValidateForFile: Containint list is not wopi enabled.", (Dictionary<string, object>)null);
					return null;
				}
			}
			else
			{
				ULS.SendTraceTag(6624849u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Skipping IsWOPIEnabled check because this is an authenticated WOPI request.");
			}
			if (file.Web.CurrentUser != null && file.Web.CurrentUser.IsShareByLinkGuestUser && (int)SPShareByLinkHelper.GetLinkType(file.Web.CurrentUser) == 1 && !string.Equals(requestData.RestrictedUseScenario, "FORMS", StringComparison.Ordinal))
			{
				wopiObjectHolder.Dispose();
				SetResponseStatus(context.Response, 404, "Restricted scenario was not declared by caller.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633756u), "InitAndValidateForFile: Restricted scenario was not declared by caller.", (Dictionary<string, object>)null);
				return null;
			}
			if (!CheckTokenRestriction(wopiObjectHolder, requestData))
			{
				wopiObjectHolder.Dispose();
				SetResponseStatus(context.Response, 404, "Restricted scenario was not declared by caller.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633757u), "InitAndValidateForFile: Restricted scenario was not declared by caller.", (Dictionary<string, object>)null);
				return null;
			}
			if (!wopiObjectHolder.Permissions.CanRead)
			{
				ULS.SendTraceTag(918051u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - Token lacks 'CanRead' permission, url: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					requestData.Request,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "User does not have read permission.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633758u), "InitAndValidateForFile: Token lacks 'canRead' permissions.", (Dictionary<string, object>)null);
				return null;
			}
			if (SPWOPIHost.IsFileBlocked(context, file))
			{
				SetResponseStatus(context.Response, 404, "File is blocked.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633759u), "InitAndValidateForFile: File is blocked.", (Dictionary<string, object>)null);
				return null;
			}
			if (wopiObjectHolder.TokenContext.ItemUniqueId != file.UniqueId.ToString("N"))
			{
				ULS.SendTraceTag(1967364u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ({0}) - Access Token / file ({1}) item ID mismatch\n {2} / {3} \nurl: {4} CALLER-[machine: {5}, version: {6}, CorrelationId: {7}]", new object[8]
				{
					requestData.Request,
					file.Name,
					wopiObjectHolder.TokenContext.ItemUniqueId,
					file.UniqueId.ToString("N"),
					SPAlternateUrl.ContextUri.AbsoluteUri,
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "Item id in the access token does not match that from the requested file.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633760u), "InitAndValidateForFile: item id in the access token does not match that from the requested file.", (Dictionary<string, object>)null);
				return null;
			}
			SPPersistedProofKeySet publicKeys = SPFileUrlRedirectManager.Local.LookupProofKeysById(wopiObjectHolder.TokenContext.ProofKeyId);
			if (!SPUtility.IsAuthenticatedWopiRequest())
			{
				if (!VerifySignature(context.Request, requestData, publicKeys))
				{
					ULS.SendTraceTag(1709001u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ({0}) - Invalid Proof Signature for file {1} \nurl: {2} CALLER-[machine: {3}, version: {4}, CorrelationId: {5}]", new object[6]
					{
						requestData.Request,
						file.Name,
						SPAlternateUrl.ContextUri.AbsoluteUri,
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					SetResponseStatus(context.Response, 404, "Verifying signature failed");
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633761u), "InitAndValidateForFile: invalid proof signature for file.", (Dictionary<string, object>)null);
					return null;
				}
			}
			else
			{
				ULS.SendTraceTag(6624850u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Skipping signature verification because this is an authenticated WOPI request.");
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "InitAndValidateForFile", sw);
			SetCommonResponseHeaders(context.Response);
			ULS.SendTraceTag(1708864u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - InitAndValidateForFile Success [web: {0}, file: {1}]", new object[2]
			{
				wopiObjectHolder.File.Web.Url,
				wopiObjectHolder.File.Url
			});
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return wopiObjectHolder;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private WopiObjectHolder InitAndValidateForFolder(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, bool verifySignature = true)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI InitAndValidateForFolder", TaggingUtilities.ReserveTag(5633762u), TaggingUtilities.ReserveTag(5633763u), TaggingUtilities.ReserveTag(5633792u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			Stopwatch sw = Stopwatch.StartNew();
			if ((SPPersistedObject)(object)SPFileUrlRedirectManager.Local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1709002u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "SPFileUrlRedirectManager not initialized before processing request to URL {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633793u), "InitAndValidateForFolder: SPFileUrlRedirectManager is not instanticated.", (Dictionary<string, object>)null);
				return null;
			}
			WopiObjectHolder wopiObjectHolder = ObjectsFromWopiContext(context, requestData, responseData, isFolderNotFile: true);
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(918080u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - Failed SPFolderFromWopiId: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					requestData.Request,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633794u), "InitAndValidateForFolder: SPFileFromWopiId failed.", (Dictionary<string, object>)null);
				return null;
			}
			SPFolder folder = wopiObjectHolder.Folder;
			if (!CheckTokenRestriction(wopiObjectHolder, requestData))
			{
				wopiObjectHolder.Dispose();
				SetResponseStatus(context.Response, 404, "Restricted scenario was not declared by caller.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633795u), "InitAndValidateForFolder: Restricted scenario was not declared by caller", (Dictionary<string, object>)null);
				return null;
			}
			if (!wopiObjectHolder.Permissions.CanRead)
			{
				ULS.SendTraceTag(918081u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - Token lacks 'CanRead' permission, url: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					requestData.Request,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "User does not have read permission.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633796u), "InitAndValidateForFolder: Token lacks 'canRead' permissions.", (Dictionary<string, object>)null);
				return null;
			}
			if (wopiObjectHolder.TokenContext.ItemUniqueId != folder.UniqueId.ToString("N"))
			{
				ULS.SendTraceTag(1967365u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ({0}) - Access Token / folder ({1}) item ID mismatch!\n {2} / {3} \nurl: {4} CALLER-[machine: {5}, version: {6}, CorrelationId: {7}]", new object[8]
				{
					requestData.Request,
					folder.Name,
					wopiObjectHolder.TokenContext.ItemUniqueId,
					folder.UniqueId.ToString("N"),
					SPAlternateUrl.ContextUri.AbsoluteUri,
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "Item id in the access token does not match that from the request folder.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633797u), "InitAndValidateForFolder: item id in the access token does not match that from the requested folder.", (Dictionary<string, object>)null);
				return null;
			}
			SPPersistedProofKeySet publicKeys = SPFileUrlRedirectManager.Local.LookupProofKeysById(wopiObjectHolder.TokenContext.ProofKeyId);
			if (!SPUtility.IsAuthenticatedWopiRequest())
			{
				if (!verifySignature)
				{
					ULS.SendTraceTag(19976707u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "InitAndValidateForFolder: Skipping VerifySignature for internally-generated Request");
				}
				else if (!VerifySignature(context.Request, requestData, publicKeys))
				{
					ULS.SendTraceTag(1709003u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI ({0}) - Invalid Proof Signature for folder {1} \nurl: {2} CALLER-[machine: {3}, version: {4}, CorrelationId: {5}]", new object[6]
					{
						requestData.Request,
						folder.Name,
						SPAlternateUrl.ContextUri.AbsoluteUri,
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					SetResponseStatus(context.Response, 404, "Verifying signature failed.");
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633798u), "InitAndValidateForFolder: invalid proof signature for folder.", (Dictionary<string, object>)null);
					return null;
				}
			}
			else
			{
				ULS.SendTraceTag(6624851u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Skipping signature verification because this is an authenticated WOPI request.");
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "InitAndValidateForFolder", sw);
			SetCommonResponseHeaders(context.Response);
			ULS.SendTraceTag(1708865u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - InitAndValidateFolder Success [web: {0}, file: {1}]", new object[2]
			{
				wopiObjectHolder.Folder.ParentWeb.Url,
				wopiObjectHolder.Folder.Url
			});
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return wopiObjectHolder;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool CheckTokenRestriction(WopiObjectHolder holder, CommonRequestData requestData)
	{
		if (!string.IsNullOrEmpty(holder.TokenContext.Restriction) && !string.Equals(requestData.RestrictedUseScenario, holder.TokenContext.Restriction, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(2990619u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ({0}) - Restricted Scenario not specified. token scenario: {1}, caller scenario {2} url: {3} CALLER-[machine: {4}, version: {5}, CorrelationId: {6}]", new object[7]
			{
				requestData.Request,
				holder.TokenContext.Restriction,
				requestData.RestrictedUseScenario,
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			return false;
		}
		return true;
	}

	private static string GetServerUrlFromUrl(string url)
	{
		string result = string.Empty;
		int num = 0;
		int num2 = -1;
		do
		{
			num2 = url.IndexOf('/', num2 + 1);
			if (num2 > 0)
			{
				num++;
			}
		}
		while (num < 3 && num2 > 0);
		if (num == 3 && num2 > 0)
		{
			result = url.Substring(0, num2);
		}
		else if (num == 2)
		{
			result = url;
		}
		return result;
	}

	private void SplitFileName(string name, out string baseName, out string extension)
	{
		int num = name.LastIndexOf('.');
		if (num < 1)
		{
			baseName = string.Empty;
			extension = name;
		}
		else
		{
			baseName = name.Substring(0, num);
			extension = name.Substring(num);
		}
	}

	private string GenerateValidRelativeName(WopiObjectHolder holder, string suggestion)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		string baseName = string.Empty;
		string extension = string.Empty;
		if (suggestion.StartsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			SplitFileName(holder.File.Name, out baseName, out extension);
			extension = suggestion;
		}
		else
		{
			SplitFileName(suggestion, out baseName, out extension);
			if (string.IsNullOrEmpty(baseName))
			{
				return string.Empty;
			}
		}
		SPFolder parentFolder = holder.File.ParentFolder;
		List<string> list = new List<string>();
		foreach (SPFile item in (SPBaseCollection)parentFolder.Files)
		{
			SPFile val = item;
			list.Add(val.Name);
		}
		string newName = baseName + extension;
		if (list.Any((string name) => name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,PutRelativeSuggestionPattern;", "core", holder.File.Web.Language);
			int num = 1;
			do
			{
				newName = string.Format(CultureInfo.InvariantCulture, localizedString, new object[2]
				{
					baseName,
					num.ToString(CultureInfo.InvariantCulture)
				});
				newName += extension;
				num++;
			}
			while (list.Any((string name) => name.Equals(newName, StringComparison.OrdinalIgnoreCase)) && num < 100);
			if (num >= 100)
			{
				return string.Empty;
			}
		}
		return newName;
	}

	private bool ContainsSlash(string s)
	{
		return s.Contains("/");
	}

	private SPFile GetSuggestedTarget(HttpContext context, WopiObjectHolder holder, string suggestion)
	{
		if (ContainsSlash(suggestion))
		{
			context.Response.StatusCode = 400;
			return null;
		}
		string text = GenerateValidRelativeName(holder, suggestion);
		if (string.IsNullOrEmpty(text))
		{
			SetResponseStatus(context.Response, 404, "File name " + suggestion + " is Invalid");
			return null;
		}
		SPFolder parentFolder = holder.File.ParentFolder;
		string text2 = parentFolder.ServerRelativeUrl + "/" + text;
		if (SupportPoundHash)
		{
			return parentFolder.ParentWeb.GetFile(SPResourcePath.FromDecodedUrl(text2));
		}
		return parentFolder.ParentWeb.GetFile(text2);
	}

	private SPFile GetRelativeTarget(HttpContext context, WopiObjectHolder holder, string targetName, bool overwrite)
	{
		if (ContainsSlash(targetName))
		{
			context.Response.StatusCode = 400;
			return null;
		}
		SPFolder parentFolder = holder.File.ParentFolder;
		string text = parentFolder.ServerRelativeUrl + "/" + targetName;
		SPFile val = ((!SupportPoundHash) ? parentFolder.ParentWeb.GetFile(text) : parentFolder.ParentWeb.GetFile(SPResourcePath.FromDecodedUrl(text)));
		if (val.Exists && !overwrite)
		{
			string value = GenerateValidRelativeName(holder, targetName);
			if (string.IsNullOrEmpty(value))
			{
				SetResponseStatus(context.Response, 400, "File name " + targetName + " is invalid.");
				return null;
			}
			context.Response.Headers["X-WOPI-ValidRelativeTarget"] = value;
			SetResponseStatus(context.Response, 409, "File existed already");
			return null;
		}
		return val;
	}

	private static void GetPresenceInfoFromSPUser(SPUser spUser, out string presenceUserId, out string presenceProvider)
	{
		try
		{
			byte[] binaryId = spUser.GetBinaryId();
			string text = new UTF8Encoding().GetString(binaryId);
			presenceUserId = SPClaimProviderManager.Local.DecodeClaim(text).Value.ToUpperInvariant();
			if (!string.IsNullOrEmpty(presenceUserId))
			{
				presenceProvider = "AD";
			}
			else
			{
				presenceProvider = string.Empty;
			}
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(2360897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Fail to get user presence info.  Exception: {0}", new object[1] { ex });
			presenceUserId = string.Empty;
			presenceProvider = string.Empty;
		}
	}

	private static bool IsValidCloseUrl(string closeUrlCandidate, SPWeb web)
	{
		if (string.IsNullOrEmpty(closeUrlCandidate))
		{
			ULS.SendTraceTag(2483738u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI IsValidCloseUrl - URL candidate is null or empty");
			return false;
		}
		try
		{
			if (!SPSite.ValidateDomainCompatibility(closeUrlCandidate, web.Url))
			{
				ULS.SendTraceTag(2483739u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI IsValidCloseUrl - URL candidate domain is not compatible with current web");
				return false;
			}
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(2483740u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI IsValidCloseUrl - URL candidate is not a valid URL");
			return false;
		}
		return true;
	}

	private static bool IsFlighted(HttpContext context, ExpFeatureId featureId)
	{
		SPContext context2 = SPContext.GetContext(context);
		bool flag = false;
		if (context2 != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(context2, featureId);
		}
		VariantConfigurationSnapshot newSnapshot = VariantConfiguration.GetNewSnapshot(new KeyValuePair<string, string>[0]);
		IExpFeatureToggle expFeature = newSnapshot.GetExpFeature<IExpFeatureToggle>(featureId, new KeyValuePair<string, string>[0]);
		return expFeature.Enabled;
	}

	private static bool IsWOPIRenameSupported(SPFile file)
	{
		bool result = false;
		switch (Path.GetExtension(file.Name).ToLower())
		{
		case ".doc":
		case ".docx":
		case ".xls":
		case ".xlsx":
		case ".xlsb":
		case ".xlsm":
		case ".ods":
		case ".ppt":
		case ".pptx":
		case ".vsdx":
			result = true;
			break;
		}
		return result;
	}

	private static bool IsEditingOpted(HttpContext context, SPFile file)
	{
		bool result = true;
		try
		{
			string text = Path.GetExtension(file.Name).ToLower();
			string text2;
			if ((text2 = text) != null && text2 == ".vsdx")
			{
				result = IsFlighted(context, ExpFeatureId.VisioDrawingCreation);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22623497u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - Visio Creation OptIn check failed with exception: {0}.", new object[1] { ex });
		}
		return result;
	}

	private static bool FIsOwaView(string sessionContext)
	{
		return string.Compare(sessionContext, "OwaView", StringComparison.OrdinalIgnoreCase) == 0;
	}

	private static bool FIsOwaEdit(string sessionContext)
	{
		return string.Compare(sessionContext, "OwaEdit", StringComparison.OrdinalIgnoreCase) == 0;
	}

	private static string getPostMessageOrigin(string rawSessionContext)
	{
		string text = HttpUtility.UrlDecode(rawSessionContext);
		int num = text.ToLower().IndexOf("pmo!");
		if (num != -1)
		{
			string text2 = text.Substring(num + 4);
			int num2 = text2.IndexOf("!");
			if (num2 != -1)
			{
				text2 = text2.Substring(0, num2);
			}
			int num3 = _knownHostUrls.Length;
			for (int i = 0; i < num3 && !string.IsNullOrEmpty(_knownHostUrls[i]); i++)
			{
				if (string.Compare(text2, _knownHostUrls[i], StringComparison.OrdinalIgnoreCase) == 0)
				{
					return text2;
				}
			}
		}
		return null;
	}

	private static bool IsYammerEnabled(string sessionContext)
	{
		return false;
	}

	private static string EmbeddingPageOrigin(string sessionContext)
	{
		return SPWOPIHostUtility.GetValueFromSessionContext(sessionContext, "EmbeddingPageOrigin");
	}

	private static string IsTurnInEnabled(string sessionContext)
	{
		return SPWOPIHostUtility.GetValueFromSessionContext(sessionContext, "TurnIn");
	}

	private static string EmbeddingPageSessionInfo(string sessionContext)
	{
		return SPWOPIHostUtility.GetValueFromSessionContext(sessionContext, "EmbeddingPageSessionInfo");
	}

	private static string DetermineLayoutsUrl(SPWeb web, HttpContext context)
	{
		return SPUtility.DetermineLayoutsUrl(web, context, false, true);
	}

	private static string SerializeHostNotes(string licenses, string layoutsFolder, string clientUrl)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		HostNotesParameters val = new HostNotesParameters();
		val.Licenses = licenses;
		val.LayoutsFolder = layoutsFolder;
		val.ClientUrl = clientUrl;
		HostNotesParameters graph = val;
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(HostNotesParameters));
		using MemoryStream memoryStream = new MemoryStream();
		using StreamReader streamReader = new StreamReader(memoryStream);
		dataContractJsonSerializer.WriteObject(memoryStream, graph);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return streamReader.ReadToEnd();
	}

	private void RunCheckFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		string responseMessage = string.Empty;
		RunCheckFileInternal(context, requestData, responseData, out responseMessage);
	}

	private static string GetOfficeCollaborationServiceUrl(SPFile file)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		string extension = Path.GetExtension(file.Name);
		WopiAction wopiAction = SPWOPIHost.GetWopiAction(extension, string.Empty, (SPWOPIAction)17, (WopiAction)1);
		if ((int)wopiAction == 1)
		{
			return string.Empty;
		}
		ActionEntry val = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindUniqueActionEntry(SPWOPIHost.GetWOPIZone(), wopiAction, extension, ""));
		if (val == null)
		{
			return string.Empty;
		}
		return val.UrlSrc;
	}

	internal static void RunCheckFileInternal(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, out string responseMessage)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Invalid comparison between Unknown and I8
		//IL_0a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected O, but got Unknown
		//IL_0e33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Expected O, but got Unknown
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Expected O, but got Unknown
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI Check File", TaggingUtilities.ReserveTag(5252642u), TaggingUtilities.ReserveTag(5252672u), TaggingUtilities.ReserveTag(5769030u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			responseMessage = string.Empty;
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(918082u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFile - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				responseMessage = "WOPI CheckFile - Failed InitAndValidate for url:" + SPAlternateUrl.ContextUri.ToString();
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5252643u), responseMessage, (Dictionary<string, object>)null);
				SetResponseStatus(context.Response, 500, responseMessage);
				return;
			}
			bool flag = FIsOwaView(requestData.SessionContext);
			bool flag2 = FIsOwaEdit(requestData.SessionContext);
			if (flag && flag2)
			{
				ULS.SendTraceTag(6575827u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI CheckFile - unexpect both OwaView and OwaEdit are on for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
			}
			StringBuilder stringBuilder = new StringBuilder("CheckFileInfoBodyProgress ");
			try
			{
				SPFile file = wopiObjectHolder.File;
				string serverUrlFromUrl = GetServerUrlFromUrl(file.Web.Url);
				stringBuilder.Append("serverUrl ");
				string text = SPUrlUtility.CombineUrl(file.Web.Url, file.Url);
				string text2 = DetermineLayoutsUrl(file.Web, context);
				string downloadUrl = ((!(file.UniqueId != Guid.Empty)) ? SPUtilityInternal.AppendQueryParametersToUrl(SPUrlUtility.CombineUrl(text2, "download.aspx"), (IEnumerable<string>)new List<string> { "sourceUrl" }, new NameValueCollection { { "sourceUrl", text } }) : SPUtilityInternal.AppendQueryParametersToUrl(SPUrlUtility.CombineUrl(text2, "download.aspx"), (IEnumerable<string>)new List<string> { "UniqueId" }, new NameValueCollection { 
				{
					"UniqueId",
					file.UniqueId.ToString("B")
				} }));
				int num = text.LastIndexOf('/');
				string text3 = text.Substring(num + 1);
				SPUser currentUser = file.Web.CurrentUser;
				bool flag3 = currentUser != null && currentUser.IsShareByLinkGuestUser;
				Microsoft.Office.OpenWebApplication.WopiCheckFileResponse wopiCheckFileResponse = new Microsoft.Office.OpenWebApplication.WopiCheckFileResponse();
				wopiCheckFileResponse.Version = WopiVersionFromFile(file);
				stringBuilder.Append("Version ");
				wopiCheckFileResponse.BaseFileName = text3;
				if (!SPKillSwitch.IsActivated(KillSwitchLastModifiedTime, "9/29/2017", "Respond to last modified time"))
				{
					wopiCheckFileResponse.LastModifiedTime = file.TimeLastModified.ToString("o");
				}
				if (!SPKillSwitch.IsActivated(KillSwitchReturnFirstRelease, "7/18/2017", "Return First Release info for WAC CheckFileInfo.") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WACFirstReleaseTracking))
				{
					wopiCheckFileResponse.AllowEarlyFeatures = true;
				}
				if (!SPKillSwitch.IsActivated(KillSwitchReturnRealOwnerId, "5/18/2017", "Return Real OwnerId for WAC CheckFileInfo."))
				{
					try
					{
						if (!SPKillSwitch.IsActivated(KillSwitchReturnAADObjectId, "10/10/2017", "Return AADObjectID."))
						{
							SPMonitoredScope val2 = new SPMonitoredScope("CheckFileInfo AADObjectId");
							try
							{
								if (SPIdentityContext.Current != null)
								{
									wopiCheckFileResponse.AADUserObjectId = SPIdentityContext.Current.ObjectId;
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						}
						if (string.IsNullOrEmpty(wopiCheckFileResponse.AADUserObjectId))
						{
							wopiCheckFileResponse.AADUserObjectId = currentUser.UserId.NameId;
						}
						if (file.Author != null && file.Author.UserId != null)
						{
							wopiCheckFileResponse.OwnerId = file.Author.UserId.NameId;
						}
						if (SPTenantAdmin.CheckTenantLicenses(file.Web.Site.SiteSubscription, true, g_licences))
						{
							wopiCheckFileResponse.IsEduUser = true;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23132383u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI CheckFile - File Author is null for file {0} with exception {1}", new object[2] { file.Name, ex });
					}
				}
				if (string.IsNullOrEmpty(wopiCheckFileResponse.OwnerId))
				{
					wopiCheckFileResponse.OwnerId = SubscriberIdFromFile(file);
				}
				stringBuilder.Append("OwnerId ");
				wopiCheckFileResponse.Size = (int)file.Length;
				stringBuilder.Append("Length ");
				wopiCheckFileResponse.UserCanWrite = wopiObjectHolder.Permissions.CanWrite && !flag;
				if (!SPKillSwitch.IsActivated(KillSwitchReviewPermission, "10/12/2017", "KillSwitchReviewPermission") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ReviewPermission))
				{
					wopiCheckFileResponse.UserCanReview = wopiObjectHolder.Permissions.CanReview && !flag;
					wopiCheckFileResponse.SupportsReviewing = true;
				}
				if (!SPKillSwitch.IsActivated(KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
				{
					wopiCheckFileResponse.WebEditingDisabled = !wopiObjectHolder.Permissions.HasEditLicense || flag;
				}
				else if (!SPKillSwitch.IsActivated(KillSwitchVisioEditWebEditingDisabled, "06/18/2017", "KillSwitchVisioEditWebEditingDisabled"))
				{
					wopiCheckFileResponse.WebEditingDisabled = !wopiObjectHolder.Permissions.HasEditLicense || flag || !IsEditingOpted(context, file);
				}
				else
				{
					wopiCheckFileResponse.WebEditingDisabled = !wopiObjectHolder.Permissions.HasEditLicense || flag;
				}
				wopiCheckFileResponse.RestrictedWebViewOnly = wopiObjectHolder.Permissions.RestrictedWebUse;
				wopiCheckFileResponse.HostNotes = SerializeHostNotes(wopiObjectHolder.Permissions.Licenses, text2, text);
				wopiCheckFileResponse.OfficeCollaborationServiceEndpointUrl = GetOfficeCollaborationServiceUrl(file);
				wopiCheckFileResponse.SupportsAddActivities = (wopiCheckFileResponse.UserCanWrite || wopiCheckFileResponse.UserCanReview) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableWOPIActivity);
				wopiCheckFileResponse.SupportsGetActivities = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileGetClientActivities) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesStorage);
				string postMessageOrigin = getPostMessageOrigin(requestData.SessionContext);
				if (!string.IsNullOrEmpty(postMessageOrigin))
				{
					wopiCheckFileResponse.PostMessageOrigin = postMessageOrigin;
				}
				else if (SPWOPIHostUtility.IsWOPIMessagingEnabled())
				{
					wopiCheckFileResponse.PostMessageOrigin = serverUrlFromUrl;
					wopiCheckFileResponse.FileSharingPostMessage = !flag3;
				}
				if (flag || flag2 || wopiObjectHolder.IsAttachment)
				{
					wopiCheckFileResponse.FileSharingPostMessage = false;
				}
				wopiCheckFileResponse.PermissionsPostMessage = wopiCheckFileResponse.FileSharingPostMessage;
				string empty = string.Empty;
				if (!SPKillSwitch.IsActivated(ReturnWorkflowKillSwitch, "05/21/2017", "Return workflow for TurnIn") && !string.IsNullOrEmpty(empty = IsTurnInEnabled(requestData.SessionContext)))
				{
					wopiCheckFileResponse.WorkflowType = new string[1] { "Submit" };
					wopiCheckFileResponse.WorkflowUrl = empty;
					wopiCheckFileResponse.WorkflowPostMessage = true;
				}
				wopiCheckFileResponse.EmbeddingPageOrigin = EmbeddingPageOrigin(requestData.SessionContext);
				wopiCheckFileResponse.EmbeddingPageSessionInfo = EmbeddingPageSessionInfo(requestData.SessionContext);
				wopiCheckFileResponse.SupportsUpdate = true;
				wopiCheckFileResponse.SupportsLocks = true;
				wopiCheckFileResponse.SupportsFolders = true;
				wopiCheckFileResponse.SupportsCobalt = true;
				wopiCheckFileResponse.IsAnonymousUser = flag3;
				wopiCheckFileResponse.SupportsCheckUserAccess = true;
				wopiCheckFileResponse.SupportsGrantUserAccess = false;
				bool flag4 = file.Web.CurrentUser != null && SPGuestSharingHelper.IsAnonymousGuestUsername(((SPPrincipal)file.Web.CurrentUser).LoginName);
				bool flag5 = false;
				if (file.Web.CurrentUser != null)
				{
					flag5 = file.Web.CurrentUser.IsShareByLinkGuestUser && !flag4;
					ULS.SendTraceTag(19693859u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "Wopi.RunCheckFileInternal: currentUser.IsShareByLinkGuestUser: '{0}', isLegacyShareByLinkGuestUser: '{1}'.", new object[2]
					{
						file.Web.CurrentUser.IsShareByLinkGuestUser,
						flag5
					});
				}
				else
				{
					flag5 = false;
					ULS.SendTraceTag(19693888u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "Wopi.RunCheckFileInternal: currentUser: '{0}',  isLegacyShareByLinkGuestUser: '{1}'.", new object[2]
					{
						file.Web.CurrentUser,
						flag5
					});
				}
				bool flag6 = !SPKillSwitch.IsActivated(SignInUrlForAnonymousKillSwitch, "01/25/2018", "SignInUrl For Anonymous User.") && flag4;
				if (flag6)
				{
					Uri uri = default(Uri);
					if (SPWOPIHost.TryGetDocAspxUri(file.Item, (SPWOPIAction)3, ref uri))
					{
						wopiCheckFileResponse.SignInUrl = SPWOPIHost.GetWOPISignInUrl(file.Web.Url, uri.AbsoluteUri, true);
						stringBuilder.Append("SignInFromAnonLink ");
					}
					else
					{
						ULS.SendTraceTag(35136260u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Wopi.RunCheckFileInternal: could not get Doc.Aspx url for file.");
					}
				}
				if (flag5 && file != null)
				{
					GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)4611686018427387904L);
					try
					{
						SharingLinkInfo val4 = null;
						string sharingLink = ((ISPShareableByLinkObject)file).GetSharingLink(wopiObjectHolder.Permissions.CanWrite, (SharingType)0, (SPRoleAssignmentCollection)null, ref val4);
						if (!string.IsNullOrEmpty(sharingLink))
						{
							wopiCheckFileResponse.SignInUrl = SPWOPIHost.GetWOPISignInUrl(file.Web.Url, sharingLink, false);
						}
						stringBuilder.Append("SignInFromAnonLink ");
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				wopiCheckFileResponse.HostName = "SharePoint";
				if (wopiObjectHolder.Permissions.CanUseClient)
				{
					wopiCheckFileResponse.ClientUrl = text;
				}
				if (wopiObjectHolder.Permissions.CanDownload)
				{
					wopiCheckFileResponse.DownloadUrl = downloadUrl;
				}
				wopiCheckFileResponse.SupportsRename = IsWOPIRenameSupported(file);
				if (wopiCheckFileResponse.SupportsRename)
				{
					wopiCheckFileResponse.FileNameMaxLength = Math.Min(SPGlobal.MAX_FULL_URL_LENGTH - file.Web.Url.Length - file.ParentFolder.Url.Length - 2, SPGlobal.MAX_LEAFNAME_LENGTH) - 5;
					wopiCheckFileResponse.UserCanRename = wopiObjectHolder.Permissions.CanWrite;
				}
				wopiCheckFileResponse.SupportsFileCreation = file.Web.Site.WebApplication.IsUserLicensedForEntity("MySites");
				stringBuilder.Append("rights-check ");
				if (file != null && (wopiObjectHolder.Permissions.CanWrite || wopiObjectHolder.Permissions.CanReview))
				{
					ULS.SendTraceTag(2478343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - Granting additional permissions to check if the current user can manage share links for forms");
					GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)4611686018460942336L);
					try
					{
						wopiCheckFileResponse.SupportsScenarioLinks = ((ISPShareableByLinkObject)file).CanManageSharingLink(true);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				if (wopiObjectHolder.IsAttachment)
				{
					wopiCheckFileResponse.UserCanNotWriteRelative = true;
				}
				else
				{
					SPBasePermissions val5;
					if (wopiObjectHolder.Web.CurrentUser != null && wopiObjectHolder.Web.CurrentUser.IsShareByLinkGuestUser)
					{
						val5 = (SPBasePermissions)0;
					}
					else
					{
						try
						{
							val5 = file.CachedParentFolder.EffectiveRawPermissions;
						}
						catch (UnauthorizedAccessException ex2)
						{
							val5 = (SPBasePermissions)0;
							ULS.SendTraceTag(2450208u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - CheckFile: parent folder permission is not accessible. [Exception: {0}]", new object[1] { ex2.ToString() });
						}
					}
					if ((long)(val5 & 2) != 2)
					{
						wopiCheckFileResponse.UserCanNotWriteRelative = true;
					}
					SPBasePermissions val6 = (SPBasePermissions)42;
					if ((SPBasePermissions)(val5 & val6) != val6)
					{
						wopiCheckFileResponse.UserCanRename = false;
					}
				}
				stringBuilder.Append("Perms ");
				if (file.Web.Site.SiteSubscription != null)
				{
					stringBuilder.Append("Checking Subscription ");
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(file.Web.Site.SiteSubscription);
					bool disableTranslation = default(bool);
					if (settings.TryGetProperty("ExternServicesOff", ref disableTranslation))
					{
						wopiCheckFileResponse.DisableTranslation = disableTranslation;
					}
				}
				stringBuilder.Append("Past Subscription ");
				if (file.IsIRMed)
				{
					ULS.SendTraceTag(2117663u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - CheckFile file has IRM");
					ULS.ShipAssertTag(2394009u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, file.DocumentLibrary != null, "DocumentLibrary for IRMed file should not be null. [URL: {0}]", new object[1] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
					stringBuilder.Append("Checking IRM ");
					SPEffectiveInformationRightsManagementSettings irmSettings = SPWOPIHost.GetIrmSettings(file);
					if (irmSettings != null)
					{
						wopiCheckFileResponse.IrmPolicyTitle = irmSettings.PolicyTitle;
						wopiCheckFileResponse.IrmPolicyDescription = irmSettings.PolicyDescription;
					}
					wopiCheckFileResponse.ProtectInClient = true;
					if (currentUser == null || currentUser.IsShareByLinkGuestUser)
					{
						wopiCheckFileResponse.ClientUrl = string.Empty;
						wopiCheckFileResponse.DownloadUrl = string.Empty;
					}
				}
				stringBuilder.Append("Past IRM ");
				wopiCheckFileResponse.HostViewUrl = SPWOPIHost.GetFrameUrl(file, (SPWOPIAction)0);
				if (wopiObjectHolder.Permissions.CanWrite || wopiObjectHolder.Permissions.CanReview)
				{
					wopiCheckFileResponse.HostEditUrl = SPWOPIHost.GetFrameUrl(file, (SPWOPIAction)1);
				}
				if (!flag3)
				{
					wopiCheckFileResponse.HostEmbeddedViewUrl = SPWOPIHost.GetFrameUrl(file, (SPWOPIAction)5);
				}
				wopiCheckFileResponse.HostRestUrl = SPWOPIHost.GetHostRestUrl(file);
				stringBuilder.Append("Past URLs ");
				string presenceUserId = string.Empty;
				string presenceProvider = string.Empty;
				if (currentUser == null)
				{
					stringBuilder.Append("NoCurrentUser ");
					ULS.SendTraceTag(2117664u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - CheckFile currentUser is unknown");
					wopiCheckFileResponse.UserId = UserIdHashFromAccessToken(requestData.AccessToken);
					wopiCheckFileResponse.UserCanNotWriteRelative = true;
				}
				else
				{
					stringBuilder.Append("CurrentUser ");
					if (flag3)
					{
						stringBuilder.Append("ShareByLinkUser ");
						wopiCheckFileResponse.UserId = UserIdHashFromAccessToken(requestData.AccessToken);
					}
					else
					{
						wopiCheckFileResponse.UserId = ((SPPrincipal)currentUser).LoginName;
					}
					wopiCheckFileResponse.UserFriendlyName = ((flag5 || flag6) ? string.Empty : ((SPPrincipal)currentUser).Name);
					GetPresenceInfoFromSPUser(currentUser, out presenceUserId, out presenceProvider);
					stringBuilder.Append("Presence ");
					SPUserIdInfo userId = currentUser.UserId;
					if (userId == null)
					{
						ULS.SendTraceTag(2168665u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - SPUserIdInfo is null for user: id {0}, friendly name {1}", new object[2] { wopiCheckFileResponse.UserId, wopiCheckFileResponse.UserFriendlyName });
					}
					else
					{
						wopiCheckFileResponse.HostAuthenticationId = userId.NameId;
					}
					SPServiceContext context2 = SPServiceContext.GetContext(wopiObjectHolder.Site);
					stringBuilder.Append("ServiceContext ");
					if (context2 == (SPServiceContext)null)
					{
						ULS.SendTraceTag(2168666u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - SPServiceContext is null for site {0}", new object[1] { wopiObjectHolder.Site.ServerRelativeUrl });
					}
					else
					{
						wopiCheckFileResponse.TenantId = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(context2);
						stringBuilder.Append("TenantId ");
					}
				}
				if (true)
				{
					wopiCheckFileResponse.PresenceUserId = presenceUserId;
					wopiCheckFileResponse.PresenceProvider = presenceProvider;
				}
				SPRegionalSettings val7 = ((currentUser != null) ? (currentUser.RegionalSettings ?? wopiObjectHolder.Web.RegionalSettings) : wopiObjectHolder.Web.RegionalSettings);
				if (val7 != null)
				{
					stringBuilder.Append("LookingRegionalSettings ");
					SPTimeZoneInformation information = val7.TimeZone.Information;
					wopiCheckFileResponse.TimeZone = SPTimeZoneInformationToString(information);
					stringBuilder.Append("GotRegionalSettings ");
				}
				SPList val8 = (SPList)(((object)file.DocumentLibrary) ?? ((object)file.GetContainingList()));
				if (val8 == null)
				{
					ULS.SendTraceTag(2394010u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFile - No containing SPList for file {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
				}
				else
				{
					SPEffectiveInformationRightsManagementSettings irmSettings2 = SPWOPIHost.GetIrmSettings(file);
					bool flag7 = irmSettings2 != null && irmSettings2.EnableDocumentBrowserPublishingView;
					bool flag8 = flag3 && file.ParentFolder != null && file.ParentFolder.Item != null && file.ParentFolder.Item.DoesUserHavePermissions(currentUser, (SPBasePermissions)1);
					if (!flag7 && !flag && !flag2 && (!flag3 || flag8))
					{
						stringBuilder.Append("StartBreadcrumb ");
						bool flag9 = !SPKillSwitch.IsActivated(ReturnFolderNameKillSwitch, "07/20/2017", "Return BreadcrumbFolderName.");
						string text4 = ((flag9 && val8 != null) ? val8.Title : file.Web.Title);
						wopiCheckFileResponse.BreadcrumbFolderName = ((flag9 && file.ParentFolder != null && file.ParentFolder.Url.IndexOf("/Attachments/", StringComparison.Ordinal) == -1) ? file.ParentFolder.Name : text4);
						if (flag9)
						{
							wopiCheckFileResponse.BreadcrumbBrandName = file.Web.Title;
							wopiCheckFileResponse.BreadcrumbBrandUrl = file.Web.Url;
						}
						if (!string.IsNullOrEmpty(serverUrlFromUrl))
						{
							string homeUrlForFile = SPWOPIHost.GetHomeUrlForFile(file, wopiObjectHolder.IsAttachment);
							if (!string.IsNullOrEmpty(homeUrlForFile))
							{
								wopiCheckFileResponse.BreadcrumbFolderUrl = ((!SPKillSwitch.IsActivated(FixDocsetUrlKillSwitch, "10/20/2016", "FixDocsetUrl") && SPUtility.IsAbsoluteUrl(homeUrlForFile)) ? homeUrlForFile : (serverUrlFromUrl + homeUrlForFile));
							}
						}
						else
						{
							ULS.SendTraceTag(918083u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFile - server url (i.e. site url) should not be empty for file {0}", new object[1] { file.Name });
						}
						stringBuilder.Append("DoneBreadcrumb ");
						if (!flag3 && !wopiObjectHolder.IsAttachment)
						{
							stringBuilder.Append("StartFileSharingUrl ");
							wopiCheckFileResponse.FileSharingUrl = SPUtilityInternal.GetSharingUrl(wopiObjectHolder.Web, val8, file.Item);
							stringBuilder.Append("DoneFileSharingUrl ");
						}
					}
					else
					{
						wopiCheckFileResponse.BreadcrumbDocName = text3;
					}
				}
				if (flag || flag2)
				{
					wopiCheckFileResponse.CloseUrl = "about:blank";
				}
				wopiCheckFileResponse.SupportsSecureStore = IsSecureStoreAvailable();
				stringBuilder.Append("SecureStore ");
				wopiCheckFileResponse.AllowExternalMarketplace = OfficeExtensionSettingsBase.GetOfficeStoreSetting(wopiObjectHolder.Web).AllowOfficeExtensionsFromMarketplace;
				stringBuilder.Append("AllowExternalMarketplace ");
				ApplyPolicyBehaviorForCheckFile(wopiCheckFileResponse, wopiObjectHolder.Permissions);
				try
				{
					SPIdentityContext current = SPIdentityContext.Current;
					if (current != null)
					{
						IEnumerable<Claim> upnClaims = current.GetUpnClaims();
						Claim val9 = upnClaims.FirstOrDefault();
						wopiCheckFileResponse.UserPrincipalName = ((val9 != null) ? val9.Value : string.Empty);
					}
					else
					{
						ULS.SendTraceTag(6423842u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFile - SPIdentityContext is null for user {0} file {1}", new object[2] { wopiCheckFileResponse.UserFriendlyName, file.Name });
					}
					stringBuilder.Append("SetUPN ");
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(6423843u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI CheckFile - SPIdentityContext.Current.GetUpnClaims exception for user {0} file {1} exception {2}", new object[3] { wopiCheckFileResponse.UserFriendlyName, file.Name, ex3 });
				}
				stringBuilder.Append("WritingJsonBody ");
				UpdatePerfTraceHeader(context, requestData, responseData, "RunCheckFile", sw);
				string text5 = WriteJsonBody(context, requestData, responseData, wopiCheckFileResponse);
				ULS.SendTraceTag(1708866u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - CheckFile Completed [Response:{0}]", new object[1] { text5 });
				responseMessage = "SupportsFileCreation:" + wopiCheckFileResponse.SupportsFileCreation;
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				SetResponseStatus(context.Response, 200, responseMessage);
			}
			catch (Exception ex4)
			{
				string text6 = stringBuilder.ToString();
				responseMessage = "Metadata Collection Failure " + text6 + "Exception: " + ex4.Message;
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5252673u), responseMessage, (Dictionary<string, object>)null);
				if (SPUtility.FIsFatalException(ex4))
				{
					throw;
				}
				ULS.SendTraceTag(2359764u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI CheckFile - Exception filling out response: {0} CALLER-[machine: {1}, CorrelationId: {2}, p: {3}, e: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.CorrelationID,
					text6,
					ex4
				});
				SetResponseStatus(context.Response, 404, responseMessage);
			}
		}
		catch (Exception ex5)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex5, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RunCheckFolder(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI CheckFolder", TaggingUtilities.ReserveTag(5633799u), TaggingUtilities.ReserveTag(5633800u), TaggingUtilities.ReserveTag(5633801u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFolder(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(1643985u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFolder - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633802u), "WOPI CheckFolder: InitAndValidate for url:" + SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri), (Dictionary<string, object>)null);
				return;
			}
			bool flag = FIsOwaView(requestData.SessionContext);
			bool flag2 = FIsOwaEdit(requestData.SessionContext);
			StringBuilder stringBuilder = new StringBuilder("CheckFolderInfoBodyProgress ");
			try
			{
				SPFolder folder = wopiObjectHolder.Folder;
				string clientUrl = SPUrlUtility.CombineUrl(folder.ParentWeb.Url, folder.Url);
				SPUser currentUser = folder.ParentWeb.CurrentUser;
				bool flag3 = currentUser != null && currentUser.IsShareByLinkGuestUser;
				string serverUrlFromUrl = GetServerUrlFromUrl(folder.ParentWeb.Url);
				stringBuilder.Append("urls1 ");
				Microsoft.Office.OpenWebApplication.WopiCheckFolderResponse wopiCheckFolderResponse = new Microsoft.Office.OpenWebApplication.WopiCheckFolderResponse();
				wopiCheckFolderResponse.IsAnonymousUser = flag3;
				wopiCheckFolderResponse.FolderName = folder.Name;
				wopiCheckFolderResponse.OwnerId = SubscriberIdFromFolder(folder);
				stringBuilder.Append("subscriberId ");
				wopiCheckFolderResponse.UserCanWrite = wopiObjectHolder.Permissions.CanWrite && !flag;
				wopiCheckFolderResponse.UserCanReview = wopiObjectHolder.Permissions.CanReview && !flag;
				wopiCheckFolderResponse.HostName = "SharePoint";
				wopiCheckFolderResponse.WebEditingDisabled = !wopiObjectHolder.Permissions.HasEditLicense || flag;
				wopiCheckFolderResponse.HostNotes = SerializeHostNotes(wopiObjectHolder.Permissions.Licenses, DetermineLayoutsUrl(folder.ParentWeb, context), clientUrl);
				if (SPWOPIHostUtility.IsWOPIMessagingEnabled())
				{
					wopiCheckFolderResponse.PostMessageOrigin = serverUrlFromUrl;
					wopiCheckFolderResponse.FileSharingPostMessage = !flag3;
				}
				if (!SPKillSwitch.IsActivated(KillSwitchReturnFirstRelease, "7/18/2017", "Return First Release info for WAC CheckFileInfo.") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WACFirstReleaseTracking))
				{
					wopiCheckFolderResponse.AllowEarlyFeatures = true;
				}
				if (flag || flag2)
				{
					wopiCheckFolderResponse.FileSharingPostMessage = false;
				}
				if (!SPKillSwitch.IsActivated(KillSwitchId_AddCheckFolderResponse, "6/15/2017", "AddCheckFolderResponse") && ((SPList)folder.DocumentLibrary).IrmEnabled)
				{
					wopiCheckFolderResponse.ProtectInClient = true;
				}
				if (wopiObjectHolder.Permissions.CanUseClient)
				{
					wopiCheckFolderResponse.ClientUrl = clientUrl;
				}
				stringBuilder.Append("perms ");
				string presenceUserId = string.Empty;
				string presenceProvider = string.Empty;
				if (currentUser == null)
				{
					stringBuilder.Append("NoCurrentUser ");
					ULS.SendTraceTag(2117665u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - CheckFolder currentUser is unknown");
					wopiCheckFolderResponse.UserId = string.Empty;
					wopiCheckFolderResponse.UserFriendlyName = "Unknown User";
				}
				else
				{
					stringBuilder.Append("FoundCurrentUser ");
					if (flag3)
					{
						stringBuilder.Append("ShareByLinkUser ");
						wopiCheckFolderResponse.UserId = UserIdHashFromAccessToken(requestData.AccessToken);
					}
					else
					{
						wopiCheckFolderResponse.UserId = ((SPPrincipal)currentUser).LoginName;
					}
					wopiCheckFolderResponse.UserFriendlyName = ((SPPrincipal)currentUser).Name;
					GetPresenceInfoFromSPUser(currentUser, out presenceUserId, out presenceProvider);
					stringBuilder.Append("PresenceInfo ");
					SPUserIdInfo userId = currentUser.UserId;
					if (userId == null)
					{
						ULS.SendTraceTag(2168667u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - SPUserIdInfo is null for user: id {0}, friendly name {1}", new object[2] { wopiCheckFolderResponse.UserId, wopiCheckFolderResponse.UserFriendlyName });
					}
					else
					{
						wopiCheckFolderResponse.HostAuthenticationId = userId.NameId;
					}
					SPServiceContext context2 = SPServiceContext.GetContext(wopiObjectHolder.Site);
					if (context2 == (SPServiceContext)null)
					{
						stringBuilder.Append("No ServiceContext ");
						ULS.SendTraceTag(2168668u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI - SPServiceContext is null for site {0}", new object[1] { wopiObjectHolder.Site.ServerRelativeUrl });
					}
					else
					{
						stringBuilder.Append("ServiceContext ");
						wopiCheckFolderResponse.TenantId = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(context2);
						stringBuilder.Append("TentantId ");
					}
				}
				wopiCheckFolderResponse.PresenceUserId = presenceUserId;
				wopiCheckFolderResponse.PresenceProvider = presenceProvider;
				if (!string.IsNullOrEmpty(folder.ProgID))
				{
					stringBuilder.Append("NoProgId ");
					ULS.SendTraceTag(2117666u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - CheckFolder has ProgId: {0}", new object[1] { folder.ProgID });
					wopiCheckFolderResponse.HostViewUrl = SPWOPIHost.GetFrameUrl(folder, (SPWOPIAction)0);
					if (wopiObjectHolder.Permissions.CanWrite || wopiObjectHolder.Permissions.CanReview)
					{
						wopiCheckFolderResponse.HostEditUrl = SPWOPIHost.GetFrameUrl(folder, (SPWOPIAction)1);
					}
				}
				else
				{
					stringBuilder.Append("ProgId ");
					ULS.SendTraceTag(2117667u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - CheckFolder no ProgId");
					if (string.Equals(requestData.RestrictedUseScenario, "LEGACYWEBSERVICE", StringComparison.Ordinal))
					{
						ULS.SendTraceTag(2990620u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - CheckFolder for SOAP new workbook - executing in excel new workbook mode, so no view or edit links");
						string hostViewUrl = (wopiCheckFolderResponse.HostEditUrl = string.Empty);
						wopiCheckFolderResponse.HostViewUrl = hostViewUrl;
					}
					else
					{
						string text = SPUrlUtility.CombineUrl(folder.ParentWeb.ServerRelativeUrl, folder.Url);
						if (SPWOPIHost.IsWOPIEnabled(string.Empty, "OneNote.Notebook", (SPWOPIAction)0, false))
						{
							wopiCheckFolderResponse.HostViewUrl = SPWOPIHost.GetFrameUrl(folder.ParentWeb.Url, text, (SPWOPIAction)0, (string)null, (string)null);
						}
						if (wopiObjectHolder.Permissions.CanWrite && SPWOPIHost.IsWOPIEnabled(string.Empty, "OneNote.Notebook", (SPWOPIAction)1, false))
						{
							wopiCheckFolderResponse.HostEditUrl = SPWOPIHost.GetFrameUrl(folder.ParentWeb.Url, text, (SPWOPIAction)1, (string)null, (string)null);
						}
					}
				}
				stringBuilder.Append("PastProgId ");
				ULS.SendTraceTag(2117696u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI - CheckFolder [canWrite:{0}, canReview:{1}, HostViewUrl:{2}, HostEditUrl:{3}", new object[4]
				{
					wopiObjectHolder.Permissions.CanWrite,
					wopiObjectHolder.Permissions.CanReview,
					string.IsNullOrEmpty(wopiCheckFolderResponse.HostViewUrl) ? "absent" : "exists",
					string.IsNullOrEmpty(wopiCheckFolderResponse.HostEditUrl) ? "absent" : "exists"
				});
				try
				{
					SPIdentityContext current = SPIdentityContext.Current;
					if (current != null)
					{
						if (!SPKillSwitch.IsActivated(KillSwitchReturnAADObjectIdForFolder, "03/27/2018", "Return AADObjectID for folder."))
						{
							wopiCheckFolderResponse.AADUserObjectId = current.ObjectId;
						}
						IEnumerable<Claim> upnClaims = current.GetUpnClaims();
						Claim val2 = upnClaims.FirstOrDefault();
						wopiCheckFolderResponse.UserPrincipalName = ((val2 != null) ? val2.Value : string.Empty);
					}
					else
					{
						ULS.SendTraceTag(6423872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFolder - SPIdentityContext is null for user {0} folder {1}", new object[2] { wopiCheckFolderResponse.UserFriendlyName, folder.Name });
					}
					stringBuilder.Append("SetUPN ");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6423873u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI CheckFolder - SPIdentityContext.Current.GetUpnClaims exception for user {0} folder {1} exception {2}", new object[3] { wopiCheckFolderResponse.UserFriendlyName, folder.Name, ex });
				}
				if (!SPKillSwitch.IsActivated(KillSwitchReturnAADObjectIdForFolder, "03/27/2018", "Return AADObjectID for folder.") && string.IsNullOrEmpty(wopiCheckFolderResponse.AADUserObjectId) && currentUser != null && currentUser.UserId != null)
				{
					wopiCheckFolderResponse.AADUserObjectId = currentUser.UserId.NameId;
				}
				if (folder.DocumentLibrary == null)
				{
					ULS.SendTraceTag(2394011u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI CheckFolder - No DocumentLibrary for folder {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
				}
				else
				{
					SPInformationRightsManagementSettings irmSettings = SPWOPIHost.GetIrmSettings((SPList)(object)folder.DocumentLibrary);
					if ((irmSettings == null || !irmSettings.EnableDocumentBrowserPublishingView) && !flag3 && !flag && !flag2)
					{
						stringBuilder.Append("DocLibRealUser ");
						bool flag4 = !SPKillSwitch.IsActivated(ReturnFolderNameKillSwitch, "07/20/2017", "Return BreadcrumbFolderName.");
						wopiCheckFolderResponse.BreadcrumbFolderName = ((flag4 && folder.Url.IndexOf("/Attachments/", StringComparison.Ordinal) == -1) ? folder.Name : folder.ParentWeb.Title);
						if (flag4)
						{
							wopiCheckFolderResponse.BreadcrumbBrandName = folder.ParentWeb.Title;
							wopiCheckFolderResponse.BreadcrumbBrandUrl = folder.ParentWeb.Url;
						}
						if (!string.IsNullOrEmpty(serverUrlFromUrl))
						{
							stringBuilder.Append("ServerUrl ");
							string homeUrlForFolder = SPWOPIHost.GetHomeUrlForFolder(folder, false);
							if (!string.IsNullOrEmpty(homeUrlForFolder))
							{
								wopiCheckFolderResponse.BreadcrumbFolderUrl = serverUrlFromUrl + homeUrlForFolder;
							}
						}
						else
						{
							ULS.SendTraceTag(1643986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI CheckFolder - server url (i.e. site url) should not be empty for folder {0}", new object[1] { folder.Name });
						}
						stringBuilder.Append("StartFolderSharingUrl ");
						wopiCheckFolderResponse.FileSharingUrl = ((folder.Item != null) ? SPUtilityInternal.GetSharingUrl(wopiObjectHolder.Web, (SPList)(object)folder.DocumentLibrary, folder.Item) : string.Empty);
						stringBuilder.Append("DoneFolderSharingUrl ");
					}
					if (flag || flag2)
					{
						wopiCheckFolderResponse.CloseUrl = "about:blank";
					}
				}
				UpdatePerfTraceHeader(context, requestData, responseData, "RunCheckFolder", sw);
				stringBuilder.Append("WritingBody ");
				string text2 = WriteJsonBody(context, requestData, responseData, wopiCheckFolderResponse);
				ULS.SendTraceTag(1708867u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - CheckFolder Completed [Response:{0}]", new object[1] { text2 });
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex2)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
				if (SPUtility.FIsFatalException(ex2))
				{
					throw;
				}
				string text3 = stringBuilder.ToString();
				ULS.SendTraceTag(2359765u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI CheckFolder - Exception filling out response: {0} CALLER-[machine: {1}, CorrelationId: {2}, p: {3}, e: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.CorrelationID,
					text3,
					ex2
				});
				SetResponseStatus(context.Response, 404, "Metadata Collection Failure " + text3);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private int GetFileCore(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, SPFile file)
	{
		int result = 0;
		context.Response.Headers["X-WOPI-ItemVersion"] = WopiVersionFromFile(file);
		context.Response.StatusCode = 200;
		context.Response.BufferOutput = false;
		context.Response.ContentType = "application/octet-stream";
		Stopwatch stopwatch = Stopwatch.StartNew();
		using Stream stream = file.OpenBinaryStream((SPOpenBinaryOptions)(file.IsIRMed ? 2 : 0));
		UpdatePerfTraceHeader(context, requestData, responseData, "OpenBinaryStream", stopwatch);
		stopwatch.Restart();
		context.Response.Headers.Add("Content-Length", stream.Length.ToString("D", CultureInfo.InvariantCulture));
		try
		{
			responseData.SetWroteToResponse();
			result = StagedStreamCopy(stream, context.Response.OutputStream);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2426694u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI GetFile - Exception in StagedStreamCopy {0}", new object[1] { ex });
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			context.Response.Close();
		}
		UpdatePerfTraceHeader(context, requestData, responseData, "WriteResponseStream", stopwatch);
		return result;
	}

	private void RunGetFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI GetFile", TaggingUtilities.ReserveTag(5633803u), TaggingUtilities.ReserveTag(5633804u), TaggingUtilities.ReserveTag(5633805u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			int num = 0;
			bool flag = false;
			using (WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData))
			{
				if (wopiObjectHolder == null)
				{
					ULS.SendTraceTag(918084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetFile - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633806u), "WOPI GetFile InitAndValidate Failed for url: " + SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri), (Dictionary<string, object>)null);
					return;
				}
				SuppressActivityLoggingScope val2 = ((!SPUtility.IsAuthenticatedWopiRequest()) ? SuppressActivityLoggingScope.CreateTargetedSuppression(wopiObjectHolder.File.FullUrl) : null);
				SuppressActivityLoggingScope val3 = val2;
				try
				{
					if (wopiObjectHolder.File.IsIRMed)
					{
						ULS.SendTraceTag(2117697u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - GetFile file has IRM");
						if (!wopiObjectHolder.Permissions.RestrictedWebUse)
						{
							using Stream stream = wopiObjectHolder.File.OpenBinaryStream();
							stream.ReadByte();
						}
					}
					if (wopiObjectHolder.Permissions.RestrictedWebUse || wopiObjectHolder.File.IsIRMed)
					{
						flag = true;
						try
						{
							SPBasePermissions val4 = (SPBasePermissions)(wopiObjectHolder.Permissions.RestrictedWebUse ? 32 : 0);
							if (wopiObjectHolder.File.IsIRMed)
							{
								val4 = (SPBasePermissions)(val4 | 0x2000000);
							}
							GrantAdditionalPermissionsInScope val5 = new GrantAdditionalPermissionsInScope(val4);
							try
							{
								num = GetFileCore(context, requestData, responseData, wopiObjectHolder.File);
								flag = false;
							}
							finally
							{
								((IDisposable)val5)?.Dispose();
							}
						}
						catch (Exception ex)
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
							if (SPUtility.FIsFatalException(ex))
							{
								throw;
							}
							ULS.SendTraceTag(1708868u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetFile -  Exception trying to Elevate {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, e: {4}]", new object[5]
							{
								SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
								requestData.MachineName,
								requestData.ClientVersion,
								requestData.CorrelationID,
								ex
							});
						}
					}
					else
					{
						num = GetFileCore(context, requestData, responseData, wopiObjectHolder.File);
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			if (flag)
			{
				SetResponseStatus(context.Response, 404, "Failed to elevate during GetFile");
				ULS.SendTraceTag(2204872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetFile -  Elevation Failed {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
			}
			else
			{
				ULS.SendTraceTag(2204873u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetFile -  Completed {0} CALLER-[byes:{1}, machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					num,
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
		}
		catch (Exception ex2)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void ApplyPolicyBehaviorForCheckFile(Microsoft.Office.OpenWebApplication.WopiCheckFileResponse response, WopiPermissions wopiPerms)
	{
		if (response == null)
		{
			ULS.SendTraceTag(19785225u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Wopi.ApplyPolicyBehaviorForCheckFile: Response is null. Throwing.");
			throw new ArgumentNullException("response");
		}
		if (wopiPerms == null)
		{
			ULS.SendTraceTag(19785226u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "Wopi.ApplyPolicyBehaviorForCheckFile: Wopi permissions are null. Skipping logic.");
		}
	}

	private void RunGetFolderChildren(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI GetFolderChildren", TaggingUtilities.ReserveTag(19976709u), TaggingUtilities.ReserveTag(19976710u), TaggingUtilities.ReserveTag(19976711u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFolder(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(19976712u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetFolderChildren - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19976713u), "WOPI GetFolderChildren InitAndValidateForFolder failed for url: " + SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri), (Dictionary<string, object>)null);
				return;
			}
			List<Microsoft.Office.OpenWebApplication.WopiFolderChild> list = new List<Microsoft.Office.OpenWebApplication.WopiFolderChild>();
			if (!string.IsNullOrEmpty(requestData.RelativeTarget))
			{
				Microsoft.Office.OpenWebApplication.WopiFolderChild targetedFolderChild = GetTargetedFolderChild(context, requestData, wopiObjectHolder);
				if (targetedFolderChild != null)
				{
					list.Add(targetedFolderChild);
				}
				ULS.SendTraceTag(19976714u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - GetFolderChildren Searched for child at {0} [found {1} children]", new object[2] { requestData.RelativeTarget, list.Count });
			}
			else
			{
				list.AddRange(GetAllFolderChildren(wopiObjectHolder));
				ULS.SendTraceTag(19976715u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - GetFolderChildren Completed [found {0} children]", new object[1] { list.Count });
			}
			Microsoft.Office.OpenWebApplication.WopiFolderChild[] array = new Microsoft.Office.OpenWebApplication.WopiFolderChild[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list[i];
			}
			Microsoft.Office.OpenWebApplication.WopiFolderChildren wopiFolderChildren = new Microsoft.Office.OpenWebApplication.WopiFolderChildren();
			wopiFolderChildren.Children = array;
			UpdatePerfTraceHeader(context, requestData, responseData, "RunGetFolderChildren", sw);
			WriteJsonBody(context, requestData, responseData, wopiFolderChildren);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Microsoft.Office.OpenWebApplication.WopiFolderChild GetTargetedFolderChild(HttpContext context, CommonRequestData requestData, WopiObjectHolder holder)
	{
		List<string> list = new List<string>();
		string targetFileName = string.Empty;
		string relativeTarget = requestData.RelativeTarget;
		if (!string.IsNullOrEmpty(relativeTarget))
		{
			string[] array = relativeTarget.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length - 1; i++)
			{
				list.Add(array[i]);
			}
			targetFileName = array[array.Length - 1];
		}
		WopiObjectHolder wopiObjectHolder = holder;
		List<WopiObjectHolder> list2 = new List<WopiObjectHolder>();
		foreach (string item in list)
		{
			List<Microsoft.Office.OpenWebApplication.WopiFolderChild> folderChildrenFolders = GetFolderChildrenFolders(wopiObjectHolder, item);
			if (folderChildrenFolders.Count != 1)
			{
				return null;
			}
			wopiObjectHolder = InitAndValidateForSubfolder(context, requestData, folderChildrenFolders[0]);
			list2.Add(wopiObjectHolder);
		}
		List<Microsoft.Office.OpenWebApplication.WopiFolderChild> folderChildrenFiles = GetFolderChildrenFiles(wopiObjectHolder, targetFileName);
		list2.ForEach(delegate(WopiObjectHolder wopiObjectHolder2)
		{
			wopiObjectHolder2.Dispose();
		});
		if (folderChildrenFiles.Count != 1)
		{
			return null;
		}
		return folderChildrenFiles.First();
	}

	private WopiObjectHolder InitAndValidateForSubfolder(HttpContext context, CommonRequestData parentRequestData, Microsoft.Office.OpenWebApplication.WopiFolderChild subFolder)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		string url = subFolder.Url;
		ULS.SendTraceTag(19976716u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "InitAndValidateForSubfolder - url: {0}", new object[1] { url });
		Uri uri = new Uri(url);
		string absolutePath = uri.AbsolutePath;
		string text = absolutePath.Substring(absolutePath.LastIndexOf("/", StringComparison.Ordinal) + 1);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(19976717u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Failed to extract a folder id from url: {0}", new object[1] { url });
			return null;
		}
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		string text2 = nameValueCollection["access_token"];
		if (string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(19976718u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Failed to extract an AccessToken from url: {0}", new object[1] { url });
			return null;
		}
		string text3 = HttpUtility.UrlDecode(text2);
		string empty = string.Empty;
		try
		{
			JwtSecurityToken val = new JwtSecurityToken(text3);
			empty = (string)((Dictionary<string, object>)(object)val.Payload)["appctx"];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(19976719u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Failed to decode the SecurityToken for url: {0}, error: {1}", new object[2] { url, ex });
			return null;
		}
		if (string.IsNullOrEmpty(empty))
		{
			ULS.SendTraceTag(19976720u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "Failed to extract an AppContext from an AccessToken.  url: {0}", new object[1] { url });
			return null;
		}
		CommonRequestData commonRequestData = new CommonRequestData();
		commonRequestData.Request = parentRequestData.Request;
		commonRequestData.AccessToken = text3;
		commonRequestData.SessionContext = parentRequestData.SessionContext;
		commonRequestData.Id = text;
		commonRequestData.ClientVersion = parentRequestData.ClientVersion;
		commonRequestData.MachineName = parentRequestData.MachineName;
		commonRequestData.CorrelationID = parentRequestData.CorrelationID;
		commonRequestData.RelativeTarget = string.Empty;
		commonRequestData.AppContext = empty;
		commonRequestData.Type = WopiType.Folder;
		commonRequestData.RestrictedUseScenario = parentRequestData.RestrictedUseScenario;
		commonRequestData.PerfTraceRequested = parentRequestData.PerfTraceRequested;
		commonRequestData.InUseSPUserTokenFallback = parentRequestData.InUseSPUserTokenFallback;
		CommonRequestData requestData = commonRequestData;
		ULS.SendTraceTag(19976721u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "Creating a modified duplicate of requestData for InitAndValidateForFolder.");
		CommonResponseData responseData = new CommonResponseData();
		return InitAndValidateForFolder(context, requestData, responseData, verifySignature: false);
	}

	private List<Microsoft.Office.OpenWebApplication.WopiFolderChild> GetAllFolderChildren(WopiObjectHolder holder)
	{
		List<Microsoft.Office.OpenWebApplication.WopiFolderChild> list = new List<Microsoft.Office.OpenWebApplication.WopiFolderChild>();
		list.AddRange(GetFolderChildrenFiles(holder));
		list.AddRange(GetFolderChildrenFolders(holder));
		return list;
	}

	private List<Microsoft.Office.OpenWebApplication.WopiFolderChild> GetFolderChildrenFiles(WopiObjectHolder holder)
	{
		return GetFolderChildrenFiles(holder, null);
	}

	private List<Microsoft.Office.OpenWebApplication.WopiFolderChild> GetFolderChildrenFiles(WopiObjectHolder holder, string targetFileName)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPFolder folder = holder.Folder;
		List<Microsoft.Office.OpenWebApplication.WopiFolderChild> list = new List<Microsoft.Office.OpenWebApplication.WopiFolderChild>();
		long num = 0L;
		foreach (SPFile item in (SPBaseCollection)folder.Files)
		{
			SPFile val = item;
			if (val.Item != null && (string.IsNullOrEmpty(targetFileName) || val.Name.Equals(targetFileName, StringComparison.OrdinalIgnoreCase)))
			{
				string accessToken = SPWOPIHost.GetAccessToken(val, holder.TokenContext, ref num);
				Microsoft.Office.OpenWebApplication.WopiFolderChild wopiFolderChild = new Microsoft.Office.OpenWebApplication.WopiFolderChild();
				wopiFolderChild.Url = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}", SPWOPIHost.GetWOPISrc(val), "access_token", SPHttpUtility.UrlKeyValueEncode(accessToken), "access_token_ttl", num);
				wopiFolderChild.Name = val.Name;
				wopiFolderChild.Version = WopiVersionFromFile(val);
				list.Add(wopiFolderChild);
			}
		}
		return list;
	}

	private List<Microsoft.Office.OpenWebApplication.WopiFolderChild> GetFolderChildrenFolders(WopiObjectHolder holder)
	{
		return GetFolderChildrenFolders(holder, null);
	}

	private List<Microsoft.Office.OpenWebApplication.WopiFolderChild> GetFolderChildrenFolders(WopiObjectHolder holder, string targetFolderName)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPFolder folder = holder.Folder;
		List<Microsoft.Office.OpenWebApplication.WopiFolderChild> list = new List<Microsoft.Office.OpenWebApplication.WopiFolderChild>();
		long num = 0L;
		foreach (SPFolder item in (SPBaseCollection)folder.SubFolders)
		{
			SPFolder val = item;
			if (val.Item != null && (string.IsNullOrEmpty(targetFolderName) || val.Name.Equals(targetFolderName, StringComparison.OrdinalIgnoreCase)))
			{
				string accessToken = SPWOPIHost.GetAccessToken(val, holder.TokenContext, ref num);
				Microsoft.Office.OpenWebApplication.WopiFolderChild wopiFolderChild = new Microsoft.Office.OpenWebApplication.WopiFolderChild();
				wopiFolderChild.Url = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}", SPWOPIHost.GetWOPISrc(val), "access_token", SPHttpUtility.UrlKeyValueEncode(accessToken), "access_token_ttl", num);
				wopiFolderChild.Name = val.Name;
				wopiFolderChild.Version = "1";
				list.Add(wopiFolderChild);
			}
		}
		return list;
	}

	private void RunPutFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0320: Expected O, but got Unknown
		//IL_03a3: Expected O, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI PutFile", TaggingUtilities.ReserveTag(5633811u), TaggingUtilities.ReserveTag(5633812u), TaggingUtilities.ReserveTag(5633813u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(918086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutFile - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633814u), "WOPI PutFile InitAndValidateForFile failed for url:" + SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri), (Dictionary<string, object>)null);
				return;
			}
			if (!wopiObjectHolder.Permissions.CanWrite && !wopiObjectHolder.Permissions.CanReview)
			{
				ULS.SendTraceTag(918087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutFile - Token lacks Write or Review permission. url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "User does not have permission to do this action");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633815u), "WOPI PutFile permission cannotWrite", (Dictionary<string, object>)null);
				return;
			}
			string lockIdMatch = context.Request.Headers["X-WOPI-Lock"] ?? string.Empty;
			Stopwatch stopwatch = Stopwatch.StartNew();
			using Stream stream = CopyRequestBodyToStream(context);
			UpdatePerfTraceHeader(context, requestData, responseData, "CopyRequestBody", stopwatch);
			if (stream == null)
			{
				ULS.SendTraceTag(918088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutFile - Failed to read entire request body, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "CopyRequestBodyToStream failed.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633816u), "WOPI PutFile CopyRequestBodyToStream failed for url:" + SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri), (Dictionary<string, object>)null);
				return;
			}
			SPFileSaveBinaryParameters val2 = new SPFileSaveBinaryParameters();
			val2.CheckRequiredFields = false;
			val2.LockIdMatch = lockIdMatch;
			val2.CellStoragePartitionsToDelete = new List<string>();
			val2.PartitionsToDelete = new HashSet<string>();
			if (!SPKillSwitch.IsActivated(KillSwitchSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from WOPI header") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MultiAuthEditActivityAttribution))
			{
				val2.MultiAuthEditActivityUserIds = null;
				if (!string.IsNullOrEmpty(context.Request.Headers["X-WOPI-Editors"]))
				{
					val2.MultiAuthEditActivityUserIds = context.Request.Headers["X-WOPI-Editors"];
				}
			}
			try
			{
				stopwatch.Restart();
				wopiObjectHolder.File.SaveBinary(stream, val2);
				UpdatePerfTraceHeader(context, requestData, responseData, "PutFile", stopwatch);
				context.Response.StatusCode = 200;
				ULS.SendTraceTag(1708870u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - PutFile Completed");
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			}
			catch (SPFileLockException ex)
			{
				SPFileLockException ex2 = ex;
				((SPReliabilityMonitorBase)val).UnexpectedFailure((Exception)(object)ex2, (Dictionary<string, object>)null);
				ULS.SendTraceTag(2360898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI PutFile - Failed to save target file, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, Exception: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID,
					ex2
				});
				SetResponseStatus(context.Response, 409, ((Exception)(object)ex2).Message);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				((SPReliabilityMonitorBase)val).UnexpectedFailure((Exception)(object)ex4, (Dictionary<string, object>)null);
				ULS.SendTraceTag(24481950u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutFile - Failed to save target file, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, Exception: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID,
					ex4
				});
				SetResponseStatus(context.Response, 404, ((Exception)(object)ex4).Message, ex4.ErrorCode);
			}
			catch (Exception ex5)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex5, (Dictionary<string, object>)null);
				ULS.SendTraceTag(2360899u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutFile - Failed to save target file, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, Exception: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID,
					ex5
				});
				if (SPUtility.FIsFatalException(ex5))
				{
					ULS.SendTraceTag(2360900u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI PutFile - Failed to save target file and throw fatal error.");
					throw;
				}
				SetResponseStatus(context.Response, 404, ex5.Message);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool ValidateFileName(string targetName, SPWeb web, HttpContext context, SPReliabilityMonitor monitor)
	{
		if (SPKillSwitch.IsActivated(KillSwitchCheckInputFileName, "02/28/2017", "Check File Name"))
		{
			return true;
		}
		if (web == null || context == null)
		{
			return true;
		}
		if (!web.IsPoundPercentLegalInStorePath && (targetName.IndexOf('#') >= 0 || targetName.IndexOf('%') >= 0))
		{
			context.Response.StatusCode = 400;
			((SPReliabilityMonitorBase)monitor).ExpectedFailure(TaggingUtilities.ReserveTag(22062280u), "Wopi PutRelativeFile call contains unsupported char", (Dictionary<string, object>)null);
			return false;
		}
		return true;
	}

	private void RunPutRelativeFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0415: Expected O, but got Unknown
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI PutRelativeFile", TaggingUtilities.ReserveTag(5633817u), TaggingUtilities.ReserveTag(5633818u), TaggingUtilities.ReserveTag(5633819u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(1622750u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutRelativeFile - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633820u), "Wopi PutRelativeFile InitAndValidateForFile failed", (Dictionary<string, object>)null);
				return;
			}
			if ((!wopiObjectHolder.Permissions.CanWrite && !wopiObjectHolder.Permissions.CanReview) || wopiObjectHolder.IsAttachment)
			{
				ULS.SendTraceTag(1622751u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutRelativeFile - Token lacks Write or Review Permission. url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				if (!wopiObjectHolder.Permissions.CanWrite)
				{
					SetResponseStatus(context.Response, 404, "User does not have permission.");
				}
				else
				{
					SetResponseStatus(context.Response, 404, "Cannot process PutRelativeFile for attachment.");
				}
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633821u), "Wopi PutRelativeFile lack of permissions", (Dictionary<string, object>)null);
				return;
			}
			string text = WopiOM.DecodeUtf7(context.Request.Headers["X-WOPI-SuggestedTarget"]);
			string text2 = WopiOM.DecodeUtf7(context.Request.Headers["X-WOPI-RelativeTarget"]);
			string value = context.Request.Headers["X-WOPI-OverwriteRelativeTarget"] ?? string.Empty;
			if (!bool.TryParse(value, out var result))
			{
				result = false;
			}
			SPFile val2 = null;
			if (!string.IsNullOrEmpty(text))
			{
				if (!ValidateFileName(text, wopiObjectHolder.Web, context, val))
				{
					return;
				}
				ULS.SendTraceTag(2117699u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI PutRelativeFile - suggestedTarget={0}", new object[1] { text });
				val2 = GetSuggestedTarget(context, wopiObjectHolder, text);
			}
			else
			{
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(1622752u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutRelativeFile - No target specified: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					context.Response.StatusCode = 501;
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633822u), "Wopi PutRelativeFile call not supported", (Dictionary<string, object>)null);
					return;
				}
				if (!ValidateFileName(text2, wopiObjectHolder.Web, context, val))
				{
					return;
				}
				ULS.SendTraceTag(2117700u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI PutRelativeFile - relativeTarget={0}", new object[1] { text2 });
				val2 = GetRelativeTarget(context, wopiObjectHolder, text2, result);
			}
			if (val2 == null)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5846606u), "targetFile variable is set to null. Returning out of PutRelativeFile.", (Dictionary<string, object>)null);
				return;
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			using (Stream stream = CopyRequestBodyToStream(context, useBufferStream: true))
			{
				UpdatePerfTraceHeader(context, requestData, responseData, "CopyRequestBody", stopwatch);
				if (stream == null)
				{
					ULS.SendTraceTag(1917088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutRelativeFile - Failed to read entire request body, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					SetResponseStatus(context.Response, 404, "Copying request body to memory stream failed.");
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633823u), "Wopi PutRelativeFile CopyRequestBodyToStream failed", (Dictionary<string, object>)null);
					return;
				}
				SPFileSaveBinaryParameters val3 = new SPFileSaveBinaryParameters();
				val3.CheckRequiredFields = false;
				val3.CellStoragePartitionsToDelete = new List<string>();
				val3.PartitionsToDelete = new HashSet<string>();
				try
				{
					stopwatch.Restart();
					val2.SaveBinary(stream, val3);
					UpdatePerfTraceHeader(context, requestData, responseData, "PutRelativeFile", stopwatch);
				}
				catch (SPFileLockException ex)
				{
					SPFileLockException ex2 = ex;
					((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5846607u), "Failed to save target file because a SPFileLockException was thrown. [Exception: " + ((object)ex2).ToString() + "]", (Dictionary<string, object>)null);
					ULS.SendTraceTag(2228568u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutRelativeFile - Failed to save target file, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, Exception: {4}]", new object[5]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID,
						ex2
					});
					SetResponseStatus(context.Response, 409, ((Exception)(object)ex2).Message);
					return;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(2228569u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PutRelativeFile - Failed to save target file, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}, Exception: {4}]", new object[5]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID,
						ex3
					});
					if (SPUtility.FIsFatalException(ex3))
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5846608u), "Failed to save target file due to a fatal exception. [Exception: " + ex3.ToString() + "]", (Dictionary<string, object>)null);
						ULS.SendTraceTag(2228570u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI PutRelativeFile - Failed to save target file and throw fatal error.");
						throw;
					}
					((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5846609u), "Failed to save target file due to a non-fatal, non-SPFileLockException exception. [Exception: " + ex3.ToString() + "]", (Dictionary<string, object>)null);
					SetResponseStatus(context.Response, 404, ex3.Message);
					return;
				}
			}
			long num = default(long);
			string accessToken = SPWOPIHost.GetAccessToken(val2, wopiObjectHolder.TokenContext, ref num);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPWOPIHost.GetWOPISrc(val2));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "?{0}={1}&{2}={3}", "access_token", SPHttpUtility.UrlKeyValueEncode(accessToken), "access_token_ttl", num));
			Microsoft.Office.OpenWebApplication.WopiPutRelativeFileResponse wopiPutRelativeFileResponse = new Microsoft.Office.OpenWebApplication.WopiPutRelativeFileResponse();
			wopiPutRelativeFileResponse.Name = val2.Name;
			wopiPutRelativeFileResponse.Url = stringBuilder.ToString();
			wopiPutRelativeFileResponse.HostViewUrl = SPWOPIHost.GetFrameUrl(val2, (SPWOPIAction)0);
			wopiPutRelativeFileResponse.HostEditUrl = SPWOPIHost.GetFrameUrl(val2, (SPWOPIAction)1);
			WriteJsonBody(context, requestData, responseData, wopiPutRelativeFileResponse);
			context.Response.StatusCode = 200;
			ULS.SendTraceTag(1708871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - PutRelativeFile Completed");
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex4)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex4, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool LockSPFile(HttpResponse response, SPFile file, string newLock, out string oldLock)
	{
		//IL_0135: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Invalid comparison between Unknown and I4
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Invalid comparison between Unknown and I4
		oldLock = string.Empty;
		TimeSpan timeSpan = new TimeSpan(0, 30, 0);
		if ((file.RequiresCheckout && (int)file.CheckOutType == 2) || (int)file.CheckOutType == 1)
		{
			response.Headers.Add("X-WOPI-LockedByOtherInterface", "true");
			if ((int)file.CheckOutType == 1 && file.CheckedOutByUser != null && file.CheckedOutByUser.UserToken != null && file.CheckedOutByUser.UserToken.CompareUser(file.Web.Site.UserToken))
			{
				ULS.SendTraceTag(1708872u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Failed with OfflineCheckout");
				response.Headers.Add("X-WOPI-LockFailureReason", "OfflineCheckout");
			}
			else
			{
				ULS.SendTraceTag(1708873u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Failed with RequiredCheckout");
				response.Headers.Add("X-WOPI-LockFailureReason", "RequiresCheckout");
			}
			return false;
		}
		try
		{
			if ((int)file.CheckOutType == 2)
			{
				file.Lock((SPLockType)1, newLock, timeSpan);
				ULS.SendTraceTag(1708874u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Completed with Shared Lock");
				return true;
			}
			file.Lock((SPLockType)0, newLock, timeSpan);
			ULS.SendTraceTag(1708875u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Completed with Exclusive Lock");
			return true;
		}
		catch (SPFileLockException ex)
		{
			SPFileLockException ex2 = ex;
			if ((int)ex2.Type == 3)
			{
				response.Headers.Add("X-WOPI-Lock", string.Empty);
				ULS.SendTraceTag(1708876u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Failed with No Lock");
				return false;
			}
			if ((int)ex2.Type == 1 || (int)ex2.Type == 2)
			{
				if (string.Equals(file.LockId, newLock))
				{
					RefreshLockSPFile(response, file, newLock);
					oldLock = newLock;
					ULS.SendTraceTag(1708877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Refresh Lock Completed");
					return true;
				}
				if ((int)ex2.Type == 1)
				{
					response.Headers.Add("X-WOPI-Lock", file.LockId);
					ULS.SendTraceTag(1708878u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Failed with different existing Shared Lock");
					return false;
				}
				ULS.SendTraceTag(1708879u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Failed with existing exclusive lock");
				response.Headers.Add("X-WOPI-LockFailureReason", "ExistingExclusiveLock");
			}
		}
		catch (SPFileCheckOutException)
		{
			response.Headers.Add("X-WOPI-LockFailureReason", "ExistingCheckout");
		}
		ULS.SendTraceTag(1708880u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Lock Generically Failed");
		response.Headers.Add("X-WOPI-LockedByOtherInterface", "true");
		return false;
	}

	private bool UnlockSPFile(HttpResponse response, SPFile file, string expectedLock)
	{
		//IL_0025: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		try
		{
			file.ReleaseLock(expectedLock);
			ULS.SendTraceTag(1708881u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Unlock Success");
			return true;
		}
		catch (SPFileLockException ex)
		{
			SPFileLockException ex2 = ex;
			if ((int)ex2.Type == 3)
			{
				ULS.SendTraceTag(1708882u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Unlock Failed, no lock exists");
				response.Headers.Add("X-WOPI-Lock", string.Empty);
				return false;
			}
			if ((int)ex2.Type == 1)
			{
				ULS.SendTraceTag(1708883u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Unlock Failed, different shared lock exists");
				response.Headers.Add("X-WOPI-Lock", file.LockId);
				return false;
			}
		}
		ULS.SendTraceTag(1708884u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Unlock Failed, generically");
		response.Headers.Add("X-WOPI-LockedByOtherInterface", "true");
		return false;
	}

	private bool RefreshLockSPFile(HttpResponse response, SPFile file, string expectedLock)
	{
		//IL_0031: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		TimeSpan timeSpan = new TimeSpan(0, 30, 0);
		try
		{
			file.RefreshLock(expectedLock, timeSpan);
			ULS.SendTraceTag(1708885u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Refresh Lock Success");
			return true;
		}
		catch (SPFileLockException ex)
		{
			SPFileLockException ex2 = ex;
			if ((int)ex2.Type == 3)
			{
				ULS.SendTraceTag(1708886u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Refresh Lock Failed, no lock exists");
				response.Headers.Add("X-WOPI-Lock", string.Empty);
				return false;
			}
			if ((int)ex2.Type == 1)
			{
				ULS.SendTraceTag(1708887u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Refresh Lock Failed, other shared lock exists");
				response.Headers.Add("X-WOPI-Lock", file.LockId);
				return false;
			}
		}
		ULS.SendTraceTag(1708888u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Refresh Lock Failed, generically");
		response.Headers.Add("X-WOPI-LockedByOtherInterface", "true");
		return false;
	}

	private void RunGetRestrictedLink(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		string text = context.Request.Headers["X-WOPI-RestrictedLink"] ?? string.Empty;
		if (!string.Equals(text, "FORMS", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1435596u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetRestrictedLink - Unsupported scenario ({0}) for url: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
			{
				text,
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			SetResponseStatus(context.Response, 404, string.Format(CultureInfo.InvariantCulture, "Restricted link scenario {0} is not supported.", new object[1] { text }));
			return;
		}
		using (WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData))
		{
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(1954259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetRestrictedLink - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				return;
			}
			SPFile file = wopiObjectHolder.File;
			if (!wopiObjectHolder.Permissions.CanWrite)
			{
				ULS.SendTraceTag(1954260u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetRestrictedLink - Failed Permission check for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "User does not have edit permission.");
				return;
			}
			ULS.SendTraceTag(2478344u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetRestrictedLink - elevating permissions to create a restricted link");
			Stopwatch sw = Stopwatch.StartNew();
			string value = string.Empty;
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)4611686018460942336L);
			try
			{
				value = SPWOPIHost.GetFormsLink(file);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "GetFormsLink", sw);
			context.Response.Headers["X-WOPI-RestrictedUseLink"] = value;
			context.Response.StatusCode = 200;
		}
		ULS.SendTraceTag(2117701u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetRestrictedLink - Completed");
	}

	private void RunRevokeRestrictedLink(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		string text = context.Request.Headers["X-WOPI-RestrictedLink"] ?? string.Empty;
		if (!string.Equals(text, "FORMS", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1954261u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RevokeRestrictedLink - Unsupported scenario ({0}) for url: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
			{
				text,
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			SetResponseStatus(context.Response, 404, string.Format(CultureInfo.InvariantCulture, "Restricted link scenario {0} is not supported.", new object[1] { text }));
			return;
		}
		using (WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData))
		{
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(1954262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RevokeRestrictedLink - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				return;
			}
			SPFile file = wopiObjectHolder.File;
			if (!wopiObjectHolder.Permissions.CanWrite)
			{
				ULS.SendTraceTag(1954263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RevokeRestrictedLink - Failed Permission check for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "User does not have edit permission.");
				return;
			}
			ULS.SendTraceTag(2478345u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI GetRestrictedLink - elevating permissions to revoke a restricted link");
			Stopwatch sw = Stopwatch.StartNew();
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)4611686018460942336L);
			try
			{
				SPWOPIHost.RevokeFormsLink(file);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "RevokeFormsLink", sw);
			context.Response.StatusCode = 200;
		}
		ULS.SendTraceTag(2117702u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RevokeRestrictedLink - Completed");
	}

	private void RunLock(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
		if (wopiObjectHolder == null)
		{
			ULS.SendTraceTag(1954264u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Lock Op - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			return;
		}
		SPFile file = wopiObjectHolder.File;
		if (!wopiObjectHolder.Permissions.CanWrite && !wopiObjectHolder.Permissions.CanReview)
		{
			SetResponseStatus(context.Response, 404, "User does not have edit or review permission.");
			return;
		}
		string text = context.Request.Headers["X-WOPI-Lock"];
		string text2 = context.Request.Headers["X-WOPI-OldLock"];
		string oldLock = string.Empty;
		Stopwatch sw = Stopwatch.StartNew();
		switch (requestData.Request)
		{
		case WopiRequest.Lock:
			if (LockSPFile(context.Response, file, text, out oldLock))
			{
				context.Response.Headers["X-WOPI-OldLock"] = oldLock;
				context.Response.StatusCode = 200;
			}
			else
			{
				context.Response.StatusCode = 409;
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "Lock", sw);
			break;
		case WopiRequest.Unlock:
			if (UnlockSPFile(context.Response, file, text))
			{
				context.Response.StatusCode = 200;
			}
			else
			{
				context.Response.StatusCode = 409;
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "Unlock", sw);
			break;
		case WopiRequest.RefreshLock:
			if (RefreshLockSPFile(context.Response, file, text))
			{
				context.Response.StatusCode = 200;
			}
			else
			{
				context.Response.StatusCode = 409;
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "RefreshLock", sw);
			break;
		case WopiRequest.UnlockAndRelock:
			if (UnlockSPFile(context.Response, file, text2) && LockSPFile(context.Response, file, text, out oldLock))
			{
				context.Response.Headers["X-WOPI-OldLock"] = oldLock;
				context.Response.StatusCode = 200;
			}
			else
			{
				context.Response.StatusCode = 409;
			}
			UpdatePerfTraceHeader(context, requestData, responseData, "UnlockAndRelock", sw);
			break;
		default:
			context.Response.StatusCode = 501;
			break;
		}
		ULS.SendTraceTag(2117703u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Lock Op - Completed [currentLock:'{0}', oldLock:'{1}', newLock:'{2}']", new object[3] { oldLock, text2, text });
	}

	private void RunCobalt(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		Guid guid = new Guid("9517056D-B7DE-4F66-81F1-D6BE5B40AEE3");
		if (!SPKillSwitch.IsActivated(guid, "12/27/2017", "WacCobaltImprovements"))
		{
			RunCobaltNew(context, requestData, responseData);
		}
		else
		{
			RunCobaltOld(context, requestData, responseData);
		}
	}

	private void RunCobaltOld(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI RunCobalt", TaggingUtilities.ReserveTag(5633824u), TaggingUtilities.ReserveTag(5633825u), TaggingUtilities.ReserveTag(5633826u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			WopiObjectHolder wopiObjectHolder;
			SPFile val2;
			if (requestData.Type == WopiType.Folder)
			{
				ULS.SendTraceTag(2117704u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Cobalt - Wopi Folder]");
				if (string.IsNullOrEmpty(requestData.RelativeTarget))
				{
					SetResponseStatus(context.Response, 404, "Relative target is missing.");
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633827u), "WOPI RunCobalt failed to get target", (Dictionary<string, object>)null);
					return;
				}
				wopiObjectHolder = InitAndValidateForFolder(context, requestData, responseData);
				if (wopiObjectHolder == null)
				{
					ULS.SendTraceTag(2359766u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Cobalt - Failed InitAndValidateForFolder for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633856u), "WOPI RunCobalt InitAndValidateForFolder failed", (Dictionary<string, object>)null);
					return;
				}
				SPFolder folder = wopiObjectHolder.Folder;
				val2 = ((!SupportPoundHash) ? folder.ParentWeb.GetFile(folder.ServerRelativeUrl + "/" + requestData.RelativeTarget) : folder.ParentWeb.GetFile(SPResourcePath.FromDecodedUrl(folder.ServerRelativeUrl + "/" + requestData.RelativeTarget)));
			}
			else
			{
				wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
				if (wopiObjectHolder == null)
				{
					ULS.SendTraceTag(1435597u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Cobalt - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633857u), "WOPI RunCobalt InitAndValidateForFile failed", (Dictionary<string, object>)null);
					return;
				}
				SPFile file = wopiObjectHolder.File;
				if (string.IsNullOrEmpty(requestData.RelativeTarget))
				{
					val2 = file;
				}
				else
				{
					if (wopiObjectHolder.IsAttachment)
					{
						SetResponseStatus(context.Response, 404, "Cannot process Cobalt request with RelativeTarget for attachment");
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633858u), "WOPI RunCobalt Cannot process cobalt for attachment", (Dictionary<string, object>)null);
						return;
					}
					val2 = ((!SupportPoundHash) ? file.Web.GetFile(file.ParentFolder.ServerRelativeUrl + "/" + requestData.RelativeTarget) : file.Web.GetFile(SPResourcePath.FromDecodedUrl(file.ParentFolder.ServerRelativeUrl + "/" + requestData.RelativeTarget)));
				}
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			using Stream stream = CopyRequestBodyToStream(context);
			UpdatePerfTraceHeader(context, requestData, responseData, "CopyRequestBody", stopwatch);
			if (stream == null)
			{
				wopiObjectHolder.Dispose();
				ULS.SendTraceTag(2360901u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI cobalt - Failed to read entire request body, url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				SetResponseStatus(context.Response, 404, "CopyRequestBodyToStream failed.");
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633859u), "WOPI RunCobalt Cannot CopyRequestBodyToStream", (Dictionary<string, object>)null);
				return;
			}
			ULS.SendTraceTag(1708889u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Cobalt, input stream succesfully read");
			SPBasePermissions val3 = (SPBasePermissions)((wopiObjectHolder.Permissions != null && wopiObjectHolder.Permissions.RestrictedWebUse) ? 32 : 0);
			if (!SPKillSwitch.IsActivated(KillSwitchReviewPermission, "10/12/2017", "KillSwitchReviewPermission") && wopiObjectHolder.Permissions != null && !wopiObjectHolder.Permissions.CanWrite && wopiObjectHolder.Permissions.CanReview)
			{
				val3 = (SPBasePermissions)(val3 | 4);
			}
			GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope(val3);
			try
			{
				stopwatch.Restart();
				SPFileSaveBinaryParameters val5 = null;
				if (!SPKillSwitch.IsActivated(KillSwitchSetSaveFlag, "09/15/2017", "Set WOPI save Flag to ignore requried property"))
				{
					SPFileSaveBinaryParameters val6 = new SPFileSaveBinaryParameters();
					val6.AutoCheckoutOnInvalidData = false;
					val6.CheckRequiredFields = false;
					val5 = val6;
				}
				if (!SPKillSwitch.IsActivated(KillSwitchSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from Wopi headers") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MultiAuthEditActivityAttribution))
				{
					if (val5 == null)
					{
						val5 = new SPFileSaveBinaryParameters();
					}
					val5.MultiAuthEditActivityUserIds = null;
					if (!string.IsNullOrEmpty(context.Request.Headers["X-WOPI-Editors"]))
					{
						val5.MultiAuthEditActivityUserIds = context.Request.Headers["X-WOPI-Editors"];
					}
				}
				using Stream stream2 = SPUtility.ExecuteCobaltRequest(stream, val5, val2, (QuotaLimits)null);
				UpdatePerfTraceHeader(context, requestData, responseData, "ExecuteCobaltRequest", stopwatch);
				long num = default(long);
				string accessToken = SPWOPIHost.GetAccessToken(val2, wopiObjectHolder.TokenContext, ref num);
				string value = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}", SPWOPIHost.GetWOPISrc(val2), "access_token", SPHttpUtility.UrlKeyValueEncode(accessToken), "access_token_ttl", num);
				context.Response.Headers.Add("X-WOPI-RelativeUrl", value);
				context.Response.BufferOutput = false;
				context.Response.StatusCode = 200;
				if (stream2.Length > 0)
				{
					context.Response.Headers.Add("Content-Length", stream2.Length.ToString("D", CultureInfo.InvariantCulture));
				}
				stopwatch.Restart();
				responseData.SetWroteToResponse();
				stream2.CopyTo(context.Response.OutputStream);
				UpdatePerfTraceHeader(context, requestData, responseData, "WriteResponseStream", stopwatch);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			wopiObjectHolder.Dispose();
			ULS.SendTraceTag(1708890u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Cobalt Completed");
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RunCobaltNew(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected O, but got Unknown
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI RunCobalt", TaggingUtilities.ReserveTag(34412513u), TaggingUtilities.ReserveTag(34412514u), TaggingUtilities.ReserveTag(34412515u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			WopiObjectHolder wopiObjectHolder;
			SPFile val2;
			if (requestData.Type == WopiType.Folder)
			{
				ULS.SendTraceTag(34412544u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Cobalt - Wopi Folder]");
				if (string.IsNullOrEmpty(requestData.RelativeTarget))
				{
					SetResponseStatus(context.Response, 404, "Relative target is missing.");
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(34412545u), "WOPI RunCobalt failed to get target", (Dictionary<string, object>)null);
					return;
				}
				wopiObjectHolder = InitAndValidateForFolder(context, requestData, responseData);
				if (wopiObjectHolder == null)
				{
					ULS.SendTraceTag(34412546u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Cobalt - Failed InitAndValidateForFolder for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(34412547u), "WOPI RunCobalt InitAndValidateForFolder failed", (Dictionary<string, object>)null);
					return;
				}
				SPFolder folder = wopiObjectHolder.Folder;
				val2 = ((!SupportPoundHash) ? folder.ParentWeb.GetFile(folder.ServerRelativeUrl + "/" + requestData.RelativeTarget) : folder.ParentWeb.GetFile(SPResourcePath.FromDecodedUrl(folder.ServerRelativeUrl + "/" + requestData.RelativeTarget)));
			}
			else
			{
				wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
				if (wopiObjectHolder == null)
				{
					ULS.SendTraceTag(34412548u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI Cobalt - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(34412549u), "WOPI RunCobalt InitAndValidateForFile failed", (Dictionary<string, object>)null);
					return;
				}
				SPFile file = wopiObjectHolder.File;
				if (string.IsNullOrEmpty(requestData.RelativeTarget))
				{
					val2 = file;
				}
				else
				{
					if (wopiObjectHolder.IsAttachment)
					{
						SetResponseStatus(context.Response, 404, "Cannot process Cobalt request with RelativeTarget for attachment");
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(34412550u), "WOPI RunCobalt Cannot process cobalt for attachment", (Dictionary<string, object>)null);
						return;
					}
					val2 = ((!SupportPoundHash) ? file.Web.GetFile(file.ParentFolder.ServerRelativeUrl + "/" + requestData.RelativeTarget) : file.Web.GetFile(SPResourcePath.FromDecodedUrl(file.ParentFolder.ServerRelativeUrl + "/" + requestData.RelativeTarget)));
				}
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			UpdatePerfTraceHeader(context, requestData, responseData, "CopyRequestBody", stopwatch);
			SPBasePermissions val3 = (SPBasePermissions)((wopiObjectHolder.Permissions != null && wopiObjectHolder.Permissions.RestrictedWebUse) ? 32 : 0);
			if (!SPKillSwitch.IsActivated(KillSwitchReviewPermission, "10/12/2017", "KillSwitchReviewPermission") && wopiObjectHolder.Permissions != null && !wopiObjectHolder.Permissions.CanWrite && wopiObjectHolder.Permissions.CanReview)
			{
				val3 = (SPBasePermissions)(val3 | 4);
			}
			GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope(val3);
			try
			{
				stopwatch.Restart();
				SPFileSaveBinaryParameters val5 = null;
				if (!SPKillSwitch.IsActivated(KillSwitchSetSaveFlag, "09/15/2017", "Set WOPI save Flag to ignore requried property"))
				{
					SPFileSaveBinaryParameters val6 = new SPFileSaveBinaryParameters();
					val6.AutoCheckoutOnInvalidData = false;
					val6.CheckRequiredFields = false;
					val5 = val6;
				}
				if (!SPKillSwitch.IsActivated(KillSwitchSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from Wopi headers") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MultiAuthEditActivityAttribution))
				{
					if (val5 == null)
					{
						val5 = new SPFileSaveBinaryParameters();
					}
					val5.MultiAuthEditActivityUserIds = null;
					if (!string.IsNullOrEmpty(context.Request.Headers["X-WOPI-Editors"]))
					{
						val5.MultiAuthEditActivityUserIds = context.Request.Headers["X-WOPI-Editors"];
					}
				}
				UpdatePerfTraceHeader(context, requestData, responseData, "ExecuteCobaltRequest", stopwatch);
				long num = default(long);
				string accessToken = SPWOPIHost.GetAccessToken(val2, wopiObjectHolder.TokenContext, ref num);
				string value = string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}&{3}={4}", SPWOPIHost.GetWOPISrc(val2), "access_token", SPHttpUtility.UrlKeyValueEncode(accessToken), "access_token_ttl", num);
				context.Response.Headers.Add("X-WOPI-RelativeUrl", value);
				context.Response.StatusCode = 200;
				SPProtocolRequestBatchExecutor.Execute((SPContext.Current != null) ? SPContext.Current.Web : null, context.Request.InputStream, context.Response.OutputStream, val2, val5, (QuotaLimits)null);
				stopwatch.Restart();
				responseData.SetWroteToResponse();
				UpdatePerfTraceHeader(context, requestData, responseData, "WriteResponseStream", stopwatch);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			wopiObjectHolder.Dispose();
			ULS.SendTraceTag(34412551u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - Cobalt Completed");
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RunDeleteFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
		if (wopiObjectHolder == null)
		{
			ULS.SendTraceTag(1435598u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI DeleteFile - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
		}
		else if (!wopiObjectHolder.Permissions.CanWrite)
		{
			ULS.SendTraceTag(2204874u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI DeleteFile - User doesn't have delete perms for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			context.Response.StatusCode = 404;
		}
		else
		{
			Stopwatch sw = Stopwatch.StartNew();
			wopiObjectHolder.File.Delete();
			UpdatePerfTraceHeader(context, requestData, responseData, "DeleteFile", sw);
			context.Response.StatusCode = 200;
			ULS.SendTraceTag(1708891u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - DeleteFile Completed");
		}
	}

	private void RunReadSecureStore(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		if (!IsSecureStoreAvailable())
		{
			ULS.SendTraceTag(1917089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ReadSecureStore - No Store: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			context.Response.StatusCode = 501;
			return;
		}
		string text = context.Request.Headers["X-WOPI-ApplicationId"];
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1917090u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ReadSecureStore - No application id: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			SetResponseStatus(context.Response, 404, "Application id is missing.");
			return;
		}
		using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
		if (wopiObjectHolder == null)
		{
			ULS.SendTraceTag(1917091u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ReadSecureStore - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
			{
				SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
				requestData.MachineName,
				requestData.ClientVersion,
				requestData.CorrelationID
			});
			return;
		}
		string empty = string.Empty;
		Stopwatch sw = Stopwatch.StartNew();
		SecureString secureString = default(SecureString);
		SecureString secureString2 = default(SecureString);
		bool isGroup = default(bool);
		bool isWindowsCredentials = default(bool);
		if (SPWOPIHost.ReadSecureStore(wopiObjectHolder._site, text, ref secureString, ref secureString2, ref isGroup, ref isWindowsCredentials, ref empty))
		{
			UpdatePerfTraceHeader(context, requestData, responseData, "ReadSecureStore", sw);
			Microsoft.Office.OpenWebApplication.WopiReadSecureStoreResponse wopiReadSecureStoreResponse = new Microsoft.Office.OpenWebApplication.WopiReadSecureStoreResponse();
			wopiReadSecureStoreResponse.IsGroup = isGroup;
			wopiReadSecureStoreResponse.IsWindowsCredentials = isWindowsCredentials;
			wopiReadSecureStoreResponse.UserName = SPSecureString.ToString(secureString);
			wopiReadSecureStoreResponse.Password = SPSecureString.ToString(secureString2);
			WriteJsonBody(context, requestData, responseData, wopiReadSecureStoreResponse);
			ULS.SendTraceTag(1917120u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - ReadSecureStore Completed");
		}
		else
		{
			ULS.SendTraceTag(1917121u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - ReadSecureStore Failing due to lack of successful read [Reason: {0}]", new object[1] { empty });
			SetResponseStatus(context.Response, 404, empty ?? "Reading secure store failed.");
		}
	}

	private void RunRenameFile(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		string responseMessage = string.Empty;
		int num = RunRenameFileInternal(context, requestData, responseData, out responseMessage);
		SetResponseStatus(context.Response, num, responseMessage);
		if (num == 400)
		{
			context.Response.Headers["X-WOPI-InvalidFileNameError"] = responseMessage;
		}
	}

	internal static int RunRenameFileInternal(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, out string responseMessage)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_05a5: Expected O, but got Unknown
		//IL_06d9: Expected O, but got Unknown
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Invalid comparison between Unknown and I4
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPIRename File", TaggingUtilities.ReserveTag(5633860u), TaggingUtilities.ReserveTag(5633861u), TaggingUtilities.ReserveTag(5633862u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			responseMessage = string.Empty;
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			ULS.SendTraceTag(4532421u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI - RenameFile Started");
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(4059169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633863u), "WopiRename: failed InitAndValidate", (Dictionary<string, object>)null);
				return 404;
			}
			if (!wopiObjectHolder.Permissions.CanWrite)
			{
				ULS.SendTraceTag(4059170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - User doesn't have 'CanWrite' permission for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				responseMessage = "User doesn't have 'CanWrite' permission";
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633864u), responseMessage, (Dictionary<string, object>)null);
				return 403;
			}
			SPFile file = wopiObjectHolder.File;
			if (!IsWOPIRenameSupported(file))
			{
				ULS.SendTraceTag(4059171u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Requested file type is not supported for rename: {0}, {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					file.Name,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				responseMessage = "File type for \"" + file.Name + "\" is not supported for rename";
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633865u), responseMessage, (Dictionary<string, object>)null);
				return 501;
			}
			string text = context.Request.Headers["X-WOPI-RequestedName"];
			string text2 = ((!string.IsNullOrEmpty(text)) ? WopiOM.DecodeUtf7(text) : string.Empty);
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(4059200u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Requested filename is empty: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				responseMessage = "Requested filename is empty";
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633866u), responseMessage, (Dictionary<string, object>)null);
				return 400;
			}
			if (!SPUrlUtility.IsLegalFileNameForContextWeb(text2))
			{
				ULS.SendTraceTag(4059201u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Requested filename is invalid: {0}, {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
				{
					text2,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				responseMessage = "Requested filename \"" + text2 + "\" contains invalid characters";
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633867u), responseMessage, (Dictionary<string, object>)null);
				return 400;
			}
			Stopwatch sw = Stopwatch.StartNew();
			string text3 = text2 + Path.GetExtension(file.Name);
			try
			{
				if (text3.Equals(file.Name, StringComparison.CurrentCulture))
				{
					ULS.SendTraceTag(4059202u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Requested filename is same as current: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID
					});
					responseMessage = file.Name;
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633868u), "WOPIRename: Requested filename is the same as current", (Dictionary<string, object>)null);
					return 200;
				}
				if (!text3.Equals(file.Name, StringComparison.CurrentCultureIgnoreCase))
				{
					try
					{
						text3 = file.ParentFolder.GetUniqueFilename(text3, string.Empty, string.Empty);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4059203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI RenameFile - Error generating unique filename: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}] {4} : {5}", new object[6]
						{
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
							requestData.MachineName,
							requestData.ClientVersion,
							requestData.CorrelationID,
							text3,
							ex.ToString()
						});
						responseMessage = "Error generating unique filename for " + text3 + ":" + ex.ToString();
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5633869u), responseMessage, (Dictionary<string, object>)null);
						return 400;
					}
				}
				string text4 = SPUrlUtility.CombineUrl(file.ParentFolder.ServerRelativeUrl, text3);
				string text5 = file.LockId ?? "WOPIRenameLock";
				DateTime dateTime = DateTime.UtcNow;
				SPUser currentUser = file.Web.CurrentUser;
				SPUser checkedOutByUser = file.CheckedOutByUser;
				SPUser lockedByUser = file.LockedByUser;
				TimeSpan timeSpan = new TimeSpan(0, 30, 0);
				bool flag = false;
				bool flag2 = false;
				if ((int)file.LockType == 0)
				{
					if (lockedByUser == null || ((SPMember)lockedByUser).ID != ((SPMember)currentUser).ID)
					{
						ULS.SendTraceTag(4059204u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - File exclusively locked by another user: {0}, {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
						{
							((SPPrincipal)lockedByUser).Name,
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
							requestData.MachineName,
							requestData.ClientVersion,
							requestData.CorrelationID
						});
						responseMessage = "File exclusively locked by another user: " + ((SPPrincipal)lockedByUser).Name;
						((SPReliabilityMonitorBase)val).UnexpectedFailure(responseMessage, (Dictionary<string, object>)null);
						return 500;
					}
				}
				else if ((int)file.LockType == 1)
				{
					try
					{
						dateTime = file.LockExpires;
						file.ConvertLock((SPLockType)1, (SPLockType)0, text5, text5, timeSpan);
					}
					catch (SPFileLockException ex2)
					{
						SPFileLockException ex3 = ex2;
						ULS.SendTraceTag(4059205u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Exception converting to exclusive lock: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}] {4}", new object[5]
						{
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
							requestData.MachineName,
							requestData.ClientVersion,
							requestData.CorrelationID,
							((object)ex3).ToString()
						});
						responseMessage = "Exception converting to exclusive lock: " + ((object)ex3).ToString();
						((SPReliabilityMonitorBase)val).UnexpectedFailure(((object)ex3).ToString(), (Dictionary<string, object>)null);
						return 500;
					}
					flag = true;
				}
				else
				{
					if (checkedOutByUser == null)
					{
						ULS.SendTraceTag(4059208u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Expecting a lock or check-out on file: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
						{
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
							requestData.MachineName,
							requestData.ClientVersion,
							requestData.CorrelationID
						});
						responseMessage = "No lock or check-out present on the file.";
						((SPReliabilityMonitorBase)val).UnexpectedFailure(responseMessage, (Dictionary<string, object>)null);
						return 500;
					}
					if (((SPMember)checkedOutByUser).ID != ((SPMember)currentUser).ID)
					{
						ULS.SendTraceTag(4059206u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - File checked out by another user: {0}, {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
						{
							((SPPrincipal)checkedOutByUser).Name,
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
							requestData.MachineName,
							requestData.ClientVersion,
							requestData.CorrelationID
						});
						responseMessage = "File checked out by another user: " + ((SPPrincipal)checkedOutByUser).Name;
						((SPReliabilityMonitorBase)val).UnexpectedFailure(responseMessage, (Dictionary<string, object>)null);
						return 500;
					}
					try
					{
						file.Lock((SPLockType)0, text5, timeSpan);
					}
					catch (SPFileLockException ex4)
					{
						SPFileLockException ex5 = ex4;
						ULS.SendTraceTag(4059207u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI RenameFile - Exception acquiring exclusive lock: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}] {4}", new object[5]
						{
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
							requestData.MachineName,
							requestData.ClientVersion,
							requestData.CorrelationID,
							((object)ex5).ToString()
						});
						responseMessage = "Exception acquiring exclusive lock: " + ((object)ex5).ToString();
						((SPReliabilityMonitorBase)val).UnexpectedFailure((Exception)(object)ex5, (Dictionary<string, object>)null);
						return 500;
					}
					flag2 = true;
				}
				try
				{
					if (!SPKillSwitch.IsActivated(KillSwitchDecodeUrl, "10/15/2016", "DeocdeUrl to Call MoveTo") && IsFlighted(context, ExpFeatureId.SupportPoundHash))
					{
						file.MoveTo(SPResourcePath.FromDecodedUrl(text4), (SPMoveOperations)0);
					}
					else
					{
						file.MoveTo(text4);
					}
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(4059209u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI RenameFile - File rename threw an exception for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}] {4}", new object[5]
					{
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
						requestData.MachineName,
						requestData.ClientVersion,
						requestData.CorrelationID,
						ex6.ToString()
					});
					responseMessage = "Rename file failed due to error: " + ex6.ToString();
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex6, (Dictionary<string, object>)null);
					return 500;
				}
				finally
				{
					if ((int)file.LockType == 0)
					{
						if (flag)
						{
							file.ConvertLock((SPLockType)0, (SPLockType)1, text5, text5, dateTime.Subtract(DateTime.UtcNow));
						}
						else if (flag2)
						{
							file.ReleaseLock(text5);
						}
					}
				}
			}
			finally
			{
				UpdatePerfTraceHeader(context, requestData, responseData, "RenameFile", sw);
			}
			ULS.SendTraceTag(4059210u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI - RenameFile Completed");
			Microsoft.Office.OpenWebApplication.WopiRenameFileResponse wopiRenameFileResponse = new Microsoft.Office.OpenWebApplication.WopiRenameFileResponse();
			wopiRenameFileResponse.Name = Path.GetFileNameWithoutExtension(text3);
			WriteJsonBody(context, requestData, responseData, wopiRenameFileResponse);
			responseMessage = text3;
			return 200;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void RunGetMoreInfo(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		string responseMessage = string.Empty;
		RunGetMoreInfoInternal(context, requestData, responseData, out responseMessage);
	}

	internal static void RunGetMoreInfoInternal(HttpContext context, CommonRequestData requestData, CommonResponseData responseData, out string responseMessage)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI Get More Info", TaggingUtilities.ReserveTag(5252674u), TaggingUtilities.ReserveTag(5252677u), TaggingUtilities.ReserveTag(5769031u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(5252675u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI GetMoreInfo - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				responseMessage = "WOPI GetMoreInfo Failed InitAndValidate for url:" + SPAlternateUrl.ContextUri;
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(5252676u), responseMessage, (Dictionary<string, object>)null);
				SetResponseStatus(context.Response, 500, responseMessage);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder("GetMoreInfoProgress ");
			try
			{
				string[] array = new string[3];
				stringBuilder.Append("PersonalFileStorageUrl and ServiceDisplayName ");
				DelegateControl val2 = new DelegateControl();
				val2.ControlId = "WopiMySiteInfoNode";
				val2.CreateChildControlsInternal();
				val2.CallFormSaveForChildren((object)array);
				Microsoft.Office.OpenWebApplication.WopiGetMoreInfoResponse wopiGetMoreInfoResponse = new Microsoft.Office.OpenWebApplication.WopiGetMoreInfoResponse();
				wopiGetMoreInfoResponse.PersonalFileStorageUrl = array[2];
				wopiGetMoreInfoResponse.StorageServiceDisplayName = array[0];
				stringBuilder.Append("WritingJsonBody ");
				UpdatePerfTraceHeader(context, requestData, responseData, "RunGetMoreInfo", sw);
				WriteJsonBody(context, requestData, responseData, wopiGetMoreInfoResponse);
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				responseMessage = $"PersonalFileStorageUrl: {wopiGetMoreInfoResponse.PersonalFileStorageUrl}. ServiceDisplayName: {wopiGetMoreInfoResponse.StorageServiceDisplayName}";
				SetResponseStatus(context.Response, 200, responseMessage);
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(5252678u), "WOPI GetMoreInfo Exception" + ex.Message, (Dictionary<string, object>)null);
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				string text = stringBuilder.ToString();
				ULS.SendTraceTag(5252679u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI GetMoreInfo - Exception filling out response: {0} CALLER-[machine: {1}, CorrelationId: {2}, p: {3}, e: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.CorrelationID,
					text,
					ex
				});
				responseMessage = "Metadata GetMoreInfo Failure " + text + ex.Message;
				SetResponseStatus(context.Response, 500, responseMessage);
			}
		}
		catch (Exception ex2)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void RunAddActivities(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		string empty = string.Empty;
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI Add Activities", TaggingUtilities.ReserveTag(22688649u), TaggingUtilities.ReserveTag(22688650u), TaggingUtilities.ReserveTag(22688651u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(22688652u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI AddActivities - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				empty = "WOPI AddActivities Failed InitAndValidate for url:" + SPAlternateUrl.ContextUri;
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22688653u), empty, (Dictionary<string, object>)null);
				SetResponseStatus(context.Response, 500, empty);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder("AddActivitiesProgress ");
			SPFile file = wopiObjectHolder.File;
			stringBuilder.Append("Check permissions ");
			SPListItem item = file.Item;
			if (((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)4) || ((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)16384))
			{
				stringBuilder.Append("Get_JSON_body ");
				Stream inputStream = context.Request.InputStream;
				inputStream.Seek(0L, SeekOrigin.Begin);
				StreamReader streamReader = new StreamReader(inputStream);
				string body = streamReader.ReadToEnd();
				stringBuilder.Append("Parse_JSON_body ");
				if (TryRunAddActivitiesInternal(file, body, out var wopiAddActivitiesResponse))
				{
					UpdatePerfTraceHeader(context, requestData, responseData, "RunAddActivities", sw);
					WriteJsonBody(context, requestData, responseData, wopiAddActivitiesResponse);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					SetResponseStatus(context.Response, 200, string.Empty);
				}
				else
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22688654u), "Invalid activity JSON.", (Dictionary<string, object>)null);
					empty = "Invalid activity JSON " + stringBuilder;
					SetResponseStatus(context.Response, 500, empty);
				}
				return;
			}
			throw new UnauthorizedAccessException("User does not have EditListItems or ReviewListItems to perform WOPI AddActivities");
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(22688655u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - UnauthorizedAccessException in RunAddActivities: {0}", new object[1] { ex });
			empty = "User is not authorized to add activities.";
			SetResponseStatus(context.Response, 403, empty);
			((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22688656u), empty, (Dictionary<string, object>)null);
			throw;
		}
		catch (Exception ex2)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool TryRunAddActivitiesInternal(SPFile file, string body, out Microsoft.Office.OpenWebApplication.WopiAddActivitiesResponse wopiAddActivitiesResponse)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		wopiAddActivitiesResponse = new Microsoft.Office.OpenWebApplication.WopiAddActivitiesResponse();
		JObject val = null;
		SPReliabilityMonitor val2 = new SPReliabilityMonitor("WOPI pares JSON body", TaggingUtilities.ReserveTag(22688657u), TaggingUtilities.ReserveTag(22688658u), TaggingUtilities.ReserveTag(22688659u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			val = JObject.Parse(body);
			((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(22688660u), "Failed to parse JSON body due to " + ex.ToString(), (Dictionary<string, object>)null);
			return false;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (val != null && val.Properties().Count() > 0 && val["Activities"] != null && val["Activities"] is JArray)
		{
			List<Microsoft.Office.OpenWebApplication.WopiActivityResponse> list = new List<Microsoft.Office.OpenWebApplication.WopiActivityResponse>();
			IEnumerable<SPActivityResponse> enumerable = SPActivityController.ProcessActivities(val["Activities"], file.Item);
			foreach (SPActivityResponse item in enumerable)
			{
				list.Add(ConvertToWopiActivityResponse(item));
			}
			wopiAddActivitiesResponse.ActivityResponses = list.ToArray();
			return true;
		}
		return false;
	}

	private static Microsoft.Office.OpenWebApplication.WopiActivityResponse ConvertToWopiActivityResponse(SPActivityResponse response)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		Microsoft.Office.OpenWebApplication.WopiActivityResponse wopiActivityResponse = new Microsoft.Office.OpenWebApplication.WopiActivityResponse();
		SPActivityResponseStatus status = response.Status;
		switch ((int)status)
		{
		case 0:
			wopiActivityResponse.Status = 0;
			break;
		case 4:
			wopiActivityResponse.Status = 3;
			wopiActivityResponse.Message = "Type not understood";
			break;
		case 1:
		case 2:
		case 6:
		case 7:
			wopiActivityResponse.Status = 2;
			break;
		}
		wopiActivityResponse.Id = response.Id.ToString();
		return wopiActivityResponse;
	}

	internal static void RunGetActivities(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		string empty = string.Empty;
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI Get Activities", TaggingUtilities.ReserveTag(35727041u), TaggingUtilities.ReserveTag(35727042u), TaggingUtilities.ReserveTag(35727043u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(35727044u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI GetActivities - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				empty = "WOPI GetActivities Failed InitAndValidate for url:" + SPAlternateUrl.ContextUri;
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(35727045u), empty, (Dictionary<string, object>)null);
				SetResponseStatus(context.Response, 500, empty);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder("GetActivitiesProgress ");
			SPFile file = wopiObjectHolder.File;
			stringBuilder.Append("Check permissions ");
			SPListItem item = file.Item;
			if (((SPSecurableObject)item).DoesUserHavePermissions((SPBasePermissions)16388))
			{
				stringBuilder.Append("Get_JSON_body ");
				Stream inputStream = context.Request.InputStream;
				inputStream.Seek(0L, SeekOrigin.Begin);
				stringBuilder.Append("Get_JSON_body ");
				if (TryRunGetActivitiesInternal(file, inputStream, out var wopiGetActivitiesResponse))
				{
					UpdatePerfTraceHeader(context, requestData, responseData, "RunGetActivities", sw);
					WriteJObjectBody(context, requestData, responseData, wopiGetActivitiesResponse);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					SetResponseStatus(context.Response, 200, string.Empty);
				}
				else
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(35727046u), "Invalid activity JSON.", (Dictionary<string, object>)null);
					empty = "Invalid activity JSON " + stringBuilder;
					SetResponseStatus(context.Response, 500, empty);
				}
				return;
			}
			throw new UnauthorizedAccessException("User does not have EditListItems or ReviewListItems to perform WOPI GetActivities");
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(35727047u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - UnauthorizedAccessException in RunGetActivities: {0}", new object[1] { ex });
			empty = "User is not authorized to get activities.";
			SetResponseStatus(context.Response, 403, empty);
			((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(35727048u), empty, (Dictionary<string, object>)null);
			throw;
		}
		catch (Exception ex2)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex2, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool TryRunGetActivitiesInternal(SPFile file, Stream stream, out JObject wopiGetActivitiesResponse)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		wopiGetActivitiesResponse = null;
		JObject val = null;
		SPReliabilityMonitor val2 = new SPReliabilityMonitor("WOPI parses JSON body", TaggingUtilities.ReserveTag(35727049u), TaggingUtilities.ReserveTag(35727050u), TaggingUtilities.ReserveTag(35727051u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			val = ActivityUtils.DeserializeFromStream<JObject>(stream);
			((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(35727052u), "Failed to parse JSON body due to " + ex.ToString(), (Dictionary<string, object>)null);
			return false;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (val != null && val.Properties().Count() > 0)
		{
			DateTime invalidActivityTime = ClientActivityAccessor.InvalidActivityTime;
			DateTime invalidActivityTime2 = ClientActivityAccessor.InvalidActivityTime;
			bool flag = false;
			ActivityToken val3 = null;
			int num = 0;
			ActivityRestUtils.GetQueryParamsFromWopiRequest(val, ref invalidActivityTime, ref invalidActivityTime2, ref num, ref flag, ref val3);
			wopiGetActivitiesResponse = SPActivityController.GetClientActivities(file, invalidActivityTime, invalidActivityTime2, num, flag, val3);
			return true;
		}
		return false;
	}

	internal static void RunCheckUserAccess(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		string empty = string.Empty;
		SPReliabilityMonitor val = new SPReliabilityMonitor("WOPI Check User Access", TaggingUtilities.ReserveTag(22929559u), TaggingUtilities.ReserveTag(22929560u), TaggingUtilities.ReserveTag(22929561u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			using WopiObjectHolder wopiObjectHolder = InitAndValidateForFile(context, requestData, responseData);
			Stopwatch sw = Stopwatch.StartNew();
			if (wopiObjectHolder == null)
			{
				ULS.SendTraceTag(22929562u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)10, "WOPI CheckUserAccess - Failed InitAndValidate for url: {0} CALLER-[machine: {1}, version: {2}, CorrelationId: {3}]", new object[4]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.ClientVersion,
					requestData.CorrelationID
				});
				empty = "WOPI CheckUserAccess Failed InitAndValidate for url:" + SPAlternateUrl.ContextUri;
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22929563u), empty, (Dictionary<string, object>)null);
				SetResponseStatus(context.Response, 500, empty);
				return;
			}
			SPFile file = wopiObjectHolder.File;
			StringBuilder stringBuilder = new StringBuilder("CheckUserAccessProgress ");
			try
			{
				stringBuilder.Append("Check permissions ");
				SPListItem item = file.Item;
				((SPSecurableObject)item).CheckPermissions((SPBasePermissions)4);
				stringBuilder.Append("Get_JSON_body ");
				Stream inputStream = context.Request.InputStream;
				inputStream.Seek(0L, SeekOrigin.Begin);
				StreamReader streamReader = new StreamReader(inputStream);
				string body = streamReader.ReadToEnd();
				stringBuilder.Append("Parse_JSON_body ");
				if (RunCheckUserAccessInternal(item, body, out var wopiCheckUserAccessResponse))
				{
					if (wopiCheckUserAccessResponse != null && wopiCheckUserAccessResponse.CheckUserAccessResponses.Length > 0)
					{
						UpdatePerfTraceHeader(context, requestData, responseData, "RunCheckUserAccess", sw);
						WriteJsonBody(context, requestData, responseData, wopiCheckUserAccessResponse);
						((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
						SetResponseStatus(context.Response, 200, string.Empty);
					}
					else
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22929564u), "CheckPermissions failed to return result.", (Dictionary<string, object>)null);
						empty = "CheckPermissions failed to return result " + stringBuilder;
						SetResponseStatus(context.Response, 500, empty);
					}
				}
				else
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22929565u), "Invalid user JSON.", (Dictionary<string, object>)null);
					empty = "Invalid user JSON " + stringBuilder;
					SetResponseStatus(context.Response, 400, empty);
				}
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(22929566u), "WOPI CheckUserAccess Exception" + ex.Message, (Dictionary<string, object>)null);
				string text = stringBuilder.ToString();
				ULS.SendTraceTag(22929567u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI CheckUserAccess - Exception filling out response: {0} CALLER-[machine: {1}, CorrelationId: {2}, p: {3}, e: {4}]", new object[5]
				{
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
					requestData.MachineName,
					requestData.CorrelationID,
					text,
					ex
				});
				empty = "CheckUserAccess Failure " + text + ex.Message;
				SetResponseStatus(context.Response, 400, empty);
			}
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(22929568u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI - UnauthorizedAccessException in RunCheckUserAccess: {0}", new object[1] { ex2 });
			empty = "User is not authorized to check user access.";
			SetResponseStatus(context.Response, 403, empty);
			((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(22929569u), (Exception)ex2, (Dictionary<string, object>)null);
			throw;
		}
		catch (Exception ex3)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex3, (Dictionary<string, object>)null);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool RunCheckUserAccessInternal(SPListItem item, string body, out Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponse wopiCheckUserAccessResponse)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		JObject val = null;
		wopiCheckUserAccessResponse = null;
		SPReliabilityMonitor val2 = new SPReliabilityMonitor("WOPI check user access parses JSON body", TaggingUtilities.ReserveTag(22929570u), TaggingUtilities.ReserveTag(22929571u), TaggingUtilities.ReserveTag(22929600u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			try
			{
				val = JObject.Parse(body);
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(22929601u), "Failed to parse JSON body for check user access due to " + ex.ToString(), (Dictionary<string, object>)null);
				return false;
			}
			if (val != null && val.Properties().Count() > 0 && val["Users"] != null && val["Users"] is JArray)
			{
				List<RecipientInternal> list = ConvertUsersToRecipients(val["Users"]);
				List<SPUserPermissionResult> list2 = SPSecurableObjectExtensions.CheckPermissionsInternal(item, list.ToArray());
				if (list2 != null)
				{
					wopiCheckUserAccessResponse = ConvertToWopiCheckUserAccessResponse(list2);
				}
				((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
				return true;
			}
			((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(22929602u), "Invalide JSON body for check user access", (Dictionary<string, object>)null);
			return false;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	internal static List<RecipientInternal> ConvertUsersToRecipients(JToken jsonUsers)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		List<RecipientInternal> list = new List<RecipientInternal>();
		if (jsonUsers == null)
		{
			throw new ArgumentNullException("jsonUsers is null");
		}
		foreach (JToken item in (IEnumerable<JToken>)jsonUsers)
		{
			Dictionary<string, object> dictionary = item.ToObject<Dictionary<string, object>>();
			RecipientInternal val = new RecipientInternal();
			foreach (KeyValuePair<string, object> item2 in dictionary)
			{
				string text = item2.Value as string;
				switch (item2.Key)
				{
				case "Id":
					val.Email = ((text != null) ? text : string.Empty);
					break;
				case "Provider":
					val.Provider = ((text != null) ? text : string.Empty);
					break;
				}
			}
			list.Add(val);
		}
		return list;
	}

	internal static Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponse ConvertToWopiCheckUserAccessResponse(List<SPUserPermissionResult> results)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected I4, but got Unknown
		Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponse wopiCheckUserAccessResponse = new Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponse();
		List<Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponseItem> list = new List<Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponseItem>();
		foreach (SPUserPermissionResult result in results)
		{
			Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponseItem wopiCheckUserAccessResponseItem = new Microsoft.Office.OpenWebApplication.WopiCheckUserAccessResponseItem();
			wopiCheckUserAccessResponseItem.Id = result.InputEntity;
			wopiCheckUserAccessResponseItem.Provider = result.Provider;
			if (string.IsNullOrEmpty(result.ResolvedEntity))
			{
				wopiCheckUserAccessResponseItem.Status = 1;
				wopiCheckUserAccessResponseItem.Message = "User does not exist";
			}
			Role role = result.Role;
			switch (role - 1)
			{
			case 0:
				wopiCheckUserAccessResponseItem.UserCanRead = true;
				break;
			case 5:
				wopiCheckUserAccessResponseItem.UserCanRead = true;
				wopiCheckUserAccessResponseItem.UserCanReview = true;
				break;
			case 1:
			case 2:
				wopiCheckUserAccessResponseItem.UserCanRead = true;
				wopiCheckUserAccessResponseItem.UserCanWrite = true;
				wopiCheckUserAccessResponseItem.UserCanReview = true;
				break;
			}
			list.Add(wopiCheckUserAccessResponseItem);
		}
		wopiCheckUserAccessResponse.CheckUserAccessResponses = list.ToArray();
		return wopiCheckUserAccessResponse;
	}

	public void ProcessRequest(HttpContext context)
	{
		//IL_0246: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		using (ComponentTracer.Create(ComponentId.SharePointRequestModule, "ProcessRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stssoap\\wopi\\WOPIHandler.cs", 6817))
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			CommonResponseData commonResponseData = new CommonResponseData();
			try
			{
				SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
				try
				{
					string text = "WOPI Handler";
					SPReliabilityMonitor val2 = null;
					if (SPUtility.IsAuthenticatedWopiRequest())
					{
						text = "AuthenticatedWopi-Wopi";
						val2 = new SPReliabilityMonitor(text, TaggingUtilities.ReserveTag(8704227u), TaggingUtilities.ReserveTag(8704256u), TaggingUtilities.ReserveTag(8704257u), (SPLogType)0, (Dictionary<string, object>)null);
					}
					try
					{
						SPMonitoredScope val3 = new SPMonitoredScope(text);
						try
						{
							CommonRequestData commonRequestData = ParseRequest(context, commonResponseData, SPUtility.IsAuthenticatedWopiRequest());
							ULS.SendTraceTag(918089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI new request ({0}), url: {1} CALLER-[machine: {2}, version: {3}, CorrelationId: {4}]", new object[5]
							{
								commonRequestData.Request,
								SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri),
								commonRequestData.MachineName,
								commonRequestData.ClientVersion,
								commonRequestData.CorrelationID
							});
							if (!SPUtility.DisableRequestUsageWopiRequestLog)
							{
								context.Items["WopiRequest"] = commonRequestData.Request.ToString();
							}
							ProcessRequestCore(context, commonRequestData, commonResponseData);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
						if (val2 != null)
						{
							((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
						}
					}
					finally
					{
						if (val2 != null)
						{
							((SPReliabilityMonitorBase)val2).Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (WopiAuthenticationFailureException ex)
			{
				ULS.SendTraceTag(2466512u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI ProcessRequest - WopiAuthenticationFailureException in WOPI.ashx \n[e: {0}]", new object[1] { ex });
				SetResponseStatus(context.Response, 403, "Unauthorized Access to SharePoint objects from WOPI context. Message:" + ex.Message + " innerException:" + ex.InnerException);
			}
			catch (UnauthorizedAccessException ex2)
			{
				ULS.SendTraceTag(2466513u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WOPI ProcessRequest - UnauthorizedAccessException in WOPI.ashx \n[e: {0}]", new object[1] { ex2 });
				SetResponseStatus(context.Response, 403, "Unauthorized Access to SharePoint objects from WOPI context. Message:" + ex2.Message + " innerException:" + ex2.InnerException);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				SPException ex5 = ex4;
				bool flag = false;
				if (ex5 != null && !SPKillSwitch.IsActivated(ReturnNewErrorCodeKillSwitch, "05/15/2016", "WOPI Return 503 for Server Error"))
				{
					int errorCode = DeploymentLogger.GetErrorCode((Exception)(object)ex5, 0);
					if (errorCode == -2146232060)
					{
						flag = true;
						SetResponseStatus(context.Response, 503, "SQL Server Temporary unavailable: " + ((Exception)(object)ex4).Message);
					}
				}
				if (!flag)
				{
					SetResponseStatus(context.Response, 404, "Unhandled exception in WOPI Handler: " + ((Exception)(object)ex4).Message);
				}
			}
			catch (Exception ex6)
			{
				if (SPUtility.FIsFatalException(ex6))
				{
					throw;
				}
				ULS.SendTraceTag(1622754u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "Exception in WOPI.ashx ProcessRequest [e:{0}]", new object[1] { ex6 });
				SetResponseStatus(context.Response, 404, "Unhandled exception in WOPI Handler: " + ex6.Message);
			}
			finally
			{
				ULS.SendTraceTag(2475849u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI PerfTrace: {0}", new object[1] { commonResponseData.PerfTrace.ToString() });
			}
			int num = (int)Math.Round(DateTime.Now.Subtract(HttpContext.Current.Timestamp).TotalMilliseconds, 0);
			ULS.SendTraceTag(2117709u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)((num >= 180000) ? 15 : 50), "WOPI new request End [Elapsed Time WOPI (ms): {0}] [Elapsed Time HttpContext (ms): {1}]", new object[2] { stopwatch.ElapsedMilliseconds, num });
		}
	}

	private void ProcessRequestCore(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		ULS.SendTraceTag(2466514u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "WOPI ProcessRequestCore");
		Exception ex = null;
		try
		{
			DispatchRequestForProcessing(context, requestData, responseData);
			return;
		}
		catch (WopiAuthenticationFailureException ex2)
		{
			ULS.SendTraceTag(2466515u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI ProcessRequest - WOPI app layer threw WopiAuthenticationFailureException \n[e: {0}]", new object[1] { ex2 });
			ex = ex2;
		}
		catch (Exception ex3)
		{
			if (SPUtility.FIsFatalException(ex3))
			{
				throw;
			}
			ULS.SendTraceTag(2466516u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)20, "WOPI ProcessRequest - Unhandled Exception in WOPI app layer \n[e: {0}]", new object[1] { ex3 });
			ex = ex3;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		bool flag = false;
		if (!WopiRequestSupportsSpUserTokenAuth(requestData.Request))
		{
			ULS.SendTraceTag(2466517u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ProcessRequest - Skipping retry (SPUserToken auth not supported for WOPI request verb {0})", new object[1] { requestData.Request });
		}
		else if (contextWeb.CurrentUser == null || contextWeb.CurrentUser.IsShareByLinkGuestUser)
		{
			ULS.SendTraceTag(2466518u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ProcessRequest - Skipping retry (non-normal user case)");
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(2466519u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "WOPI ProcessRequest - Retrying with SPUserToken auth");
			requestData.InUseSPUserTokenFallback = true;
			DispatchRequestForProcessing(context, requestData, responseData);
			return;
		}
		throw ex;
	}

	private void DispatchRequestForProcessing(HttpContext context, CommonRequestData requestData, CommonResponseData responseData)
	{
		switch (requestData.Request)
		{
		case WopiRequest.None:
			SetResponseStatus(context.Response, 404, "WOPI request type is none.");
			break;
		case WopiRequest.CheckFile:
			RunCheckFile(context, requestData, responseData);
			break;
		case WopiRequest.CheckFolder:
			RunCheckFolder(context, requestData, responseData);
			break;
		case WopiRequest.GetFile:
			RunGetFile(context, requestData, responseData);
			break;
		case WopiRequest.GetFolderChildren:
			RunGetFolderChildren(context, requestData, responseData);
			break;
		case WopiRequest.PutFile:
			RunPutFile(context, requestData, responseData);
			break;
		case WopiRequest.PutRelativeFile:
			RunPutRelativeFile(context, requestData, responseData);
			break;
		case WopiRequest.GetRestrictedLink:
			RunGetRestrictedLink(context, requestData, responseData);
			break;
		case WopiRequest.RevokeRestrictedLink:
			RunRevokeRestrictedLink(context, requestData, responseData);
			break;
		case WopiRequest.Lock:
		case WopiRequest.Unlock:
		case WopiRequest.RefreshLock:
		case WopiRequest.UnlockAndRelock:
			RunLock(context, requestData, responseData);
			break;
		case WopiRequest.Cobalt:
			RunCobalt(context, requestData, responseData);
			break;
		case WopiRequest.DeleteFile:
			RunDeleteFile(context, requestData, responseData);
			break;
		case WopiRequest.ReadSecureStore:
			RunReadSecureStore(context, requestData, responseData);
			break;
		case WopiRequest.RenameFile:
			RunRenameFile(context, requestData, responseData);
			break;
		case WopiRequest.GetMoreInfo:
			RunGetMoreInfo(context, requestData, responseData);
			break;
		case WopiRequest.AddActivities:
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableWOPIActivity))
			{
				RunAddActivities(context, requestData, responseData);
			}
			break;
		case WopiRequest.GetActivities:
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableWOPIActivity) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileGetClientActivities) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesStorage))
			{
				RunGetActivities(context, requestData, responseData);
			}
			break;
		case WopiRequest.CheckUserAccess:
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableWOPIActivity))
			{
				RunCheckUserAccess(context, requestData, responseData);
			}
			break;
		}
	}
}
