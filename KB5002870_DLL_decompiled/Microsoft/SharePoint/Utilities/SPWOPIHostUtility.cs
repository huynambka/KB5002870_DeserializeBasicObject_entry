using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CloudApps;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "D695593A-D289-4151-9C0F-5AA5C350E98A", Name = "WopiHostUtility")]
public static class SPWOPIHostUtility
{
	internal const string YammerEnabledSessionContextName = "YammerEnabled";

	internal const string HostDomainSessionContextName = "hostdomain";

	internal const string EmbeddingPageOrigin = "EmbeddingPageOrigin";

	internal const string EmbeddingPageSessionInfo = "EmbeddingPageSessionInfo";

	internal const string TurnIn = "TurnIn";

	private const string YammerAppPrincipalId = "00000005-0000-0FF1-CE00-000000000000";

	private const string ExchangeAppPrincipalId = "00000002-0000-0FF1-CE00-000000000000";

	internal const string TeamspaceAppPrincipalId = "6B4B7FB3-0CD3-406A-85D0-4E4DBB1C4A66";

	internal const string TeamspaceClientAppPrincipalId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346";

	internal const string TeamspaceAdditionalClientAppPrincipalId = "1fec8e78-bce4-4aaf-ab1b-5451cc387264";

	internal const string TeamspaceFirstPartyServiceAppPrincipalId = "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe";

	private const string MediaTAServiceAppPrincipalId = "944f0bd1-117b-4b1c-af26-804ed95e767e";

	private const string ClassDashboardAppPrincipalId = "fe217466-5583-431c-9531-14ff7268b7b3";

	private const string O365SuiteUXAppPrincipalId = "4345a7b9-9a63-4910-a426-35363201d503";

	private const string OutlookMobileAppPrincipalId = "27922004-5251-4030-b22d-91ecd9a37ea4";

	private const string PowerBIAppPrincipalId = "00000009-0000-0000-c000-000000000000";

	private const uint maxExecutionTimeForGetWOPITargetProperties = 200u;

	private const int maxRoundTripsForGetWOPITargetProperties = 5;

	internal const SPBasePermissions ViewOnlyPermissionLevel = SPBasePermissions.ViewListItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts;

	private static Dictionary<SPWOPIFrameAction, SPWOPIAction> _actionFrameToActionMap = LoadActionFrameToActionMap();

	private static long _wopiActionOriginsVersion = SPConstants.InvalidRowVersion;

	private static HashSet<string> _wopiActionOrigins = null;

	private static readonly string[] s_allowedCallerIdWhiteList = new string[9] { "00000002-0000-0FF1-CE00-000000000000", "2d4d3d8e-2be3-4bef-9f87-7875a61c29de", "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe", "5e3ce6c0-2b1f-4285-8d4b-75ee78787346", "1fec8e78-bce4-4aaf-ab1b-5451cc387264", "3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21", "944f0bd1-117b-4b1c-af26-804ed95e767e", "4345a7b9-9a63-4910-a426-35363201d503", "27922004-5251-4030-b22d-91ecd9a37ea4" };

	private static Dictionary<SPWOPIFrameAction, SPWOPIAction> LoadActionFrameToActionMap()
	{
		Dictionary<SPWOPIFrameAction, SPWOPIAction> dictionary = new Dictionary<SPWOPIFrameAction, SPWOPIAction>();
		dictionary[SPWOPIFrameAction.View] = SPWOPIAction.View;
		dictionary[SPWOPIFrameAction.Edit] = SPWOPIAction.Edit;
		dictionary[SPWOPIFrameAction.MobileView] = SPWOPIAction.MobileView;
		dictionary[SPWOPIFrameAction.InteractivePreview] = SPWOPIAction.InteractivePreview;
		dictionary[SPWOPIFrameAction.Syndicate] = SPWOPIAction.Syndicate;
		dictionary[SPWOPIFrameAction.LegacyWebService] = SPWOPIAction.LegacyWebService;
		return dictionary;
	}

	internal static void AppendToSessionContext(WopiUrlData wopiData, string name, string value)
	{
		string sessionContext = wopiData.SessionContext;
		wopiData.SessionContext = sessionContext + (string.IsNullOrEmpty(sessionContext) ? string.Empty : "&") + name + "=" + value;
	}

	internal static string GetValueFromSessionContext(string sessionContext, string name)
	{
		if (string.IsNullOrWhiteSpace(sessionContext))
		{
			return null;
		}
		string[] array = sessionContext.Split('&');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('=');
			if (array3.Length == 2 && string.Compare(array3[0], name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return array3[1];
			}
		}
		return null;
	}

	internal static Uri ContextUriForLogging(Uri uri)
	{
		if (uri != null && !SPKillSwitch.IsActivated(new Guid("3fab0d38-be5e-404b-b009-655d15606770"), "05/04/2018", "Remove pii from the uri"))
		{
			return ULSSanitizer.SanitizeAbsoluteUri(uri);
		}
		return uri;
	}

	internal static SPWOPIProperties GetWOPITargetPropertiesWithOptionalValidation(string fileUrl, SPWOPIFrameAction requestedAction, bool validateCaller = true)
	{
		SPWOPIProperties sPWOPIProperties = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetWopiTargetProperties", TaggingUtilities.ReserveTag(8945669u), TaggingUtilities.ReserveTag(8945670u), TaggingUtilities.ReserveTag(8945671u));
		string appIdentifier = null;
		if (validateCaller)
		{
			ValidateCaller(sPReliabilityMonitor, out appIdentifier);
		}
		SPWeb web = null;
		object fileOrFolderObject = null;
		SPRegionalSettings spSettings = null;
		try
		{
			using (new SPMonitoredScope("GetWOPITargetProperties", 200u, new SPSqlQueryCounter(5)))
			{
				HttpContext current = HttpContext.Current;
				bool flag = false;
				if (Uri.TryCreate(fileUrl, UriKind.Absolute, out var _))
				{
					Uri url = new Uri(SPHttpUtility.UrlPathEncode(fileUrl, allowHashParameter: false));
					Uri uri = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(url);
					fileUrl = SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, allowHashParameter: true);
				}
				if (fileUrl.IndexOf("/guestaccess.aspx?", StringComparison.OrdinalIgnoreCase) != -1)
				{
					SPWeb web2 = SPContext.GetContext(current).Web;
					using SPSharingLinkHandler sPSharingLinkHandler = SPSharingLinkHandler.Create(new Uri(fileUrl), web2);
					if (sPSharingLinkHandler.IsShareByLinkRequest)
					{
						if (sPSharingLinkHandler.ValidateForOpen() && sPSharingLinkHandler.IsWOPISupported)
						{
							if (sPSharingLinkHandler.LinkKind == SharingLinkKind.AnonymousEdit || sPSharingLinkHandler.LinkKind == SharingLinkKind.AnonymousView)
							{
								flag = true;
								ULS.SendTraceTag(20509892u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WOPI infrastructure is getting target properties as a ShareByLinkGuest user.");
								web = sPSharingLinkHandler.WebAsUser;
								fileOrFolderObject = sPSharingLinkHandler.FileOrFolderObjectAsUser;
								SPWeb sPWeb = ((ISPShareableByLinkObject)fileOrFolderObject).Web ?? web2;
								spSettings = sPWeb.RegionalSettings;
							}
						}
						else
						{
							ULS.SendTraceTag(19273931u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetPropertiesByUrl - fileUrl is a sharing link, but ValidateForOpen() failed or IsWOPISupported=false.");
						}
					}
				}
				if (!flag && !SPWOPIHost.GetWopiTarget(current, out web, out fileOrFolderObject, out spSettings, fileUrl))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17340386u), "Could not obtain the WOPI target itself");
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Failed to obtain the WOPI target info for file : '{0}'.", new object[1] { fileUrl }));
				}
				if (!string.IsNullOrEmpty(appIdentifier))
				{
					AuditCaller(fileOrFolderObject, appIdentifier);
				}
				SPWOPIAction value = SPWOPIAction.Default;
				if (!_actionFrameToActionMap.TryGetValue(requestedAction, out value))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8945674u), "The requested action is unknown");
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unknown requested action for file : '{0}'.", new object[1] { fileUrl }));
				}
				if (web != null && fileOrFolderObject != null)
				{
					try
					{
						sPWOPIProperties = GetWOPITargetProperties(current, web, fileOrFolderObject, value, spSettings, string.Empty);
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(ex);
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unexpected exception for file '{0}'. This file type is currently not supported by WAC.", new object[1] { fileUrl }));
					}
					if (sPWOPIProperties == null)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20235794u), "WOPI call completed, but with no result.");
						throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unable to obtain WOPI target info for '{0}'. This file type is currently not supported by WAC.", new object[1] { fileUrl }));
					}
					if (!string.IsNullOrEmpty(sPWOPIProperties.ErrorMessageToDisplay))
					{
						ULS.SendTraceTag(8945675u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "WOPI infrastructure encountered a known error: " + sPWOPIProperties.ErrorMessageToDisplay);
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8945676u), "The WOPI infrastructure encountered a known error. See above trace for the actual error");
						throw new SPException(sPWOPIProperties.ErrorMessageToDisplay);
					}
				}
			}
		}
		catch (FileNotFoundException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20836746u), ex2);
			throw;
		}
		catch (UnauthorizedAccessException ex3)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20836747u), ex3);
			throw;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
		finally
		{
			if (web != null)
			{
				web.Close();
				web = null;
			}
		}
		sPReliabilityMonitor.Success();
		return sPWOPIProperties;
	}

	internal static SPFileHandlerWOPIProperties GetFileHandlerWOPITargetPropertiesWithOptionalValidation(string fileUrl, string appId, bool validateCaller = true)
	{
		SPFileHandlerWOPIProperties sPFileHandlerWOPIProperties = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetFileHandlerWopiTargetProperties", TaggingUtilities.ReserveTag(18178128u), TaggingUtilities.ReserveTag(18178129u), TaggingUtilities.ReserveTag(18178130u));
		string appIdentifier = null;
		if (validateCaller)
		{
			ValidateCaller(sPReliabilityMonitor, out appIdentifier);
		}
		try
		{
			sPFileHandlerWOPIProperties = SPAppProvider.Local.GetFileHandlerWOPIProperties(fileUrl, appId);
			sPReliabilityMonitor.Success();
			return sPFileHandlerWOPIProperties;
		}
		catch (SPException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18178132u), ex);
			throw;
		}
		catch (ArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18178133u), ex2);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "GetWebApplicationUrls", IsBeta = true)]
	public static List<SPWOPIWebAppProperties> GetWebApplicationUrls(string appNames, string actions)
	{
		return SPWOPIHost.GetWebApplicationUrlsInternal(appNames, actions);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "GetWopiTargetPropertiesByUrl")]
	public static SPWOPIProperties GetWOPITargetPropertiesByUrl(string fileUrl, SPWOPIFrameAction requestedAction)
	{
		return GetWOPITargetPropertiesWithOptionalValidation(fileUrl, requestedAction);
	}

	private static bool isAppWhilteListed(string appIdentifier)
	{
		string[] array = s_allowedCallerIdWhiteList;
		foreach (string strB in array)
		{
			if (string.Compare(appIdentifier, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "GetFileHandlerWopiTargetPropertiesByUrl", IsBeta = true)]
	public static SPFileHandlerWOPIProperties GetFileHandlerWOPITargetPropertiesByUrl(string fileUrl, string appId)
	{
		return GetFileHandlerWOPITargetPropertiesWithOptionalValidation(fileUrl, appId);
	}

	private static void ValidateCaller(SPReliabilityMonitor monitor, out string appIdentifier)
	{
		appIdentifier = string.Empty;
		string text = string.Empty;
		SPAppPrincipal sPAppPrincipal = null;
		if (SPAppRequestContext.Current == null && !SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
		{
			ULS.SendTraceTag(22299527u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetPropertiesWithOptionalValidation: cookie auth");
			return;
		}
		if (string.IsNullOrEmpty(text) && SPAppRequestContext.Current == null)
		{
			text = "The app context is null. This API can only be called from apps.";
		}
		if (!SPGlobal.IsSPO && string.IsNullOrEmpty(text) && !SPUtility.IsAppWithFullControl())
		{
			text = "This API can only be called from apps having full control permission.";
		}
		if (string.IsNullOrEmpty(text))
		{
			sPAppPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
			if (sPAppPrincipal == null)
			{
				text = "Null principal in app context.";
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			appIdentifier = GetAppPrincipalFromAppId(sPAppPrincipal.NameIdentifier);
			if (string.IsNullOrEmpty(appIdentifier) || (SPGlobal.IsSPO && !isAppWhilteListed(appIdentifier)))
			{
				text = "The app does not have permissions to call this API: " + appIdentifier;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17053121u), "failed caller validation");
				throw new UnauthorizedAccessException("Unknown app identifier.");
			}
			return;
		}
		monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17053122u), "failed caller validation");
		throw new UnauthorizedAccessException(text);
	}

	private static void AuditCaller(object fileOrFolderObject, string appIdentifier)
	{
		SPFile sPFile = fileOrFolderObject as SPFile;
		SPFolder folder = fileOrFolderObject as SPFolder;
		string auditString = "App [" + appIdentifier + "] requested WAC token.";
		if (sPFile != null)
		{
			AuditOpen(sPFile, auditString);
		}
		else
		{
			AuditOpen(folder, auditString);
		}
	}

	internal static string GetAppPrincipalFromAppId(string appIdentifier)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			return string.Empty;
		}
		string[] array = appIdentifier.Split(new char[1] { '@' }, StringSplitOptions.None);
		if (array.Length > 0)
		{
			return array[0].Trim();
		}
		return string.Empty;
	}

	public static SPWOPIProperties GetWOPITargetProperties(HttpContext httpContext, SPWeb web, object fileOrFolder, SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction)
	{
		if (SPWOPIHost.GetWOPITargetInternal(httpContext, web, ref fileOrFolder, ref requestedAction, spSettings, restriction, out var wopiAppUrl, out var wopiFavIconUrl, out var wopiAccessToken, out var wopiAccessTokenTtl, out var errorMessageToDisplay, out var redirectUrl))
		{
			SPWOPIProperties sPWOPIProperties = new SPWOPIProperties();
			sPWOPIProperties.AccessToken = wopiAccessToken;
			sPWOPIProperties.AccessTokenTtl = wopiAccessTokenTtl;
			sPWOPIProperties.WebApplicationUrl = wopiAppUrl;
			sPWOPIProperties.RedirectUrl = redirectUrl;
			sPWOPIProperties.ErrorMessageToDisplay = errorMessageToDisplay;
			sPWOPIProperties.AppIconUrl = wopiFavIconUrl;
			ULS.SendTraceTag(3761863u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWopiTargetProperties: Success");
			return sPWOPIProperties;
		}
		ULS.SendTraceTag(3761864u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWopiTargetProperties: Failed to get WOPI target. Error message: '{0}", errorMessageToDisplay);
		return null;
	}

	public static bool IsAllowedWopiOrigin(string wopiOrigin)
	{
		bool flag = AggregateWopiOrigins().Contains(wopiOrigin);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsAllowedWopiOrigin Called with" + wopiOrigin + ". Result: " + flag);
		return flag;
	}

	public static HashSet<string> AggregateWopiOrigins()
	{
		if (_wopiActionOriginsVersion != SPFileUrlRedirectManager.Local.Version)
		{
			HashSet<string> hashSet = new HashSet<string>();
			List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
			if (discoveryActionEntries != null)
			{
				foreach (ActionEntry item in discoveryActionEntries)
				{
					Uri uri = new Uri(item.UrlSrc);
					string leftPart = uri.GetLeftPart(UriPartial.Authority);
					if (!hashSet.Contains(leftPart))
					{
						hashSet.Add(leftPart);
					}
				}
			}
			_wopiActionOrigins = hashSet;
			_wopiActionOriginsVersion = SPFileUrlRedirectManager.Local.Version;
		}
		return _wopiActionOrigins;
	}

	internal static bool IsWOPIMessagingEnabled()
	{
		return SPUtility.IsCompatibilityLevel15Up;
	}

	internal static void AuditOpen(SPListItem listItem, string brandString)
	{
		if (listItem == null)
		{
			throw new ArgumentException("AuditOpen: Invalid List Item");
		}
		SPFile file = listItem.File;
		SPFolder sPFolder = ((file != null) ? null : listItem.Folder);
		if ((file != null || sPFolder != null) && (file == null || (file.EffectiveAuditMask & SPAuditMaskType.View) != SPAuditMaskType.None) && (sPFolder == null || (sPFolder.EffectiveAuditMask & SPAuditMaskType.View) != SPAuditMaskType.None))
		{
			string empty = string.Empty;
			if (listItem.Audit != null)
			{
				listItem.Audit.WriteAuditEvent(SPAuditEventType.View, brandString, empty);
			}
			else if (listItem.Web.Audit != null)
			{
				listItem.Web.Audit.WriteAuditEvent(SPAuditEventType.View, brandString, empty);
			}
		}
	}

	internal static void AuditOpen(SPFile file, string auditString)
	{
		if (SPKillSwitch.IsActivated(new Guid("7287a3f0-edfc-49f7-94bb-c8bd9d1b931c"), "9/30/2016", "SNAP_PoundPercent_SPAuditInterop"))
		{
			SPFile.WriteFileActivityLog(file, SharePointAuditOperation.WACTokenShared, file.Url, null, auditString, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
		}
		else
		{
			SPFile.WriteFileActivityLog(file, SharePointAuditOperation.WACTokenShared, file.Path, null, auditString, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		}
	}

	internal static void AuditOpen(SPFolder folder, string auditString)
	{
		SPFile.WriteFolderActivityLog(folder, SharePointAuditOperation.WACTokenShared, null, auditString);
	}

	internal static SPBasePermissions ApplyPolicyToEffectiveRawPermissions(WopiTokenContext tokenContext, SPBasePermissions effectivePermissions, SPSite site)
	{
		if (tokenContext != null)
		{
			return effectivePermissions;
		}
		ULS.SendTraceTag(19785221u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ApplyPolicyToEffectiveRawPermissions: Token context is null.");
		return effectivePermissions;
	}

	internal static SPBasePermissions ApplyPolicyToEffectiveRawPermissions(SPBasePermissions effectivePermissions, out bool isViewOnlyEnforcedByPolicy, SPSite site)
	{
		isViewOnlyEnforcedByPolicy = false;
		if (HttpContext.Current != null)
		{
			return effectivePermissions;
		}
		ULS.SendTraceTag(19796823u, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ApplyPolicyToEffectiveRawPermissions: Current HttpContext is null.");
		return effectivePermissions;
	}
}
