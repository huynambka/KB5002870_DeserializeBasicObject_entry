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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200216D RID: 8557
	[ClientCallableType(ServerTypeId = "D695593A-D289-4151-9C0F-5AA5C350E98A", Name = "WopiHostUtility")]
	public static class SPWOPIHostUtility
	{
		// Token: 0x06014F0C RID: 85772 RVA: 0x00814AF0 File Offset: 0x00812CF0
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

		// Token: 0x06014F0D RID: 85773 RVA: 0x00814B38 File Offset: 0x00812D38
		internal static void AppendToSessionContext(WopiUrlData wopiData, string name, string value)
		{
			string sessionContext = wopiData.SessionContext;
			wopiData.SessionContext = string.Concat(new string[]
			{
				sessionContext,
				string.IsNullOrEmpty(sessionContext) ? string.Empty : "&",
				name,
				"=",
				value
			});
		}

		// Token: 0x06014F0E RID: 85774 RVA: 0x00814B8C File Offset: 0x00812D8C
		internal static string GetValueFromSessionContext(string sessionContext, string name)
		{
			if (string.IsNullOrWhiteSpace(sessionContext))
			{
				return null;
			}
			string[] array = sessionContext.Split(new char[] { '&' });
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[] { '=' });
				if (array3.Length == 2 && string.Compare(array3[0], name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return array3[1];
				}
			}
			return null;
		}

		// Token: 0x06014F0F RID: 85775 RVA: 0x00814C08 File Offset: 0x00812E08
		internal static Uri ContextUriForLogging(Uri uri)
		{
			if (uri != null && !SPKillSwitch.IsActivated(new Guid("3fab0d38-be5e-404b-b009-655d15606770"), "05/04/2018", "Remove pii from the uri"))
			{
				return ULSSanitizer.SanitizeAbsoluteUri(uri);
			}
			return uri;
		}

		// Token: 0x06014F10 RID: 85776 RVA: 0x00814C38 File Offset: 0x00812E38
		internal static SPWOPIProperties GetWOPITargetPropertiesWithOptionalValidation(string fileUrl, SPWOPIFrameAction requestedAction, bool validateCaller = true)
		{
			SPWOPIProperties spwopiproperties = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetWopiTargetProperties", TaggingUtilities.ReserveTag(8945669U), TaggingUtilities.ReserveTag(8945670U), TaggingUtilities.ReserveTag(8945671U), SPLogType.Engagement, null))
			{
				string text = null;
				if (validateCaller)
				{
					SPWOPIHostUtility.ValidateCaller(spreliabilityMonitor, out text);
				}
				SPWeb spweb = null;
				object obj = null;
				SPRegionalSettings spregionalSettings = null;
				try
				{
					using (new SPMonitoredScope("GetWOPITargetProperties", 200U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(5)
					}))
					{
						HttpContext httpContext = HttpContext.Current;
						bool flag = false;
						Uri uri;
						if (Uri.TryCreate(fileUrl, UriKind.Absolute, out uri))
						{
							Uri uri2 = new Uri(SPHttpUtility.UrlPathEncode(fileUrl, false));
							Uri uri3 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri2);
							fileUrl = SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true);
						}
						if (fileUrl.IndexOf("/guestaccess.aspx?", StringComparison.OrdinalIgnoreCase) != -1)
						{
							SPWeb web = SPContext.GetContext(httpContext).Web;
							using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(new Uri(fileUrl), web))
							{
								if (spsharingLinkHandler.IsShareByLinkRequest)
								{
									if (spsharingLinkHandler.ValidateForOpen(false) && spsharingLinkHandler.IsWOPISupported)
									{
										if (spsharingLinkHandler.LinkKind == SharingLinkKind.AnonymousEdit || spsharingLinkHandler.LinkKind == SharingLinkKind.AnonymousView)
										{
											flag = true;
											ULS.SendTraceTag(20509892U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WOPI infrastructure is getting target properties as a ShareByLinkGuest user.");
											spweb = spsharingLinkHandler.WebAsUser;
											obj = spsharingLinkHandler.FileOrFolderObjectAsUser;
											SPWeb spweb2 = ((ISPShareableByLinkObject)obj).Web ?? web;
											spregionalSettings = spweb2.RegionalSettings;
										}
									}
									else
									{
										ULS.SendTraceTag(19273931U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetPropertiesByUrl - fileUrl is a sharing link, but ValidateForOpen() failed or IsWOPISupported=false.");
									}
								}
							}
						}
						if (!flag && !SPWOPIHost.GetWopiTarget(httpContext, out spweb, out obj, out spregionalSettings, fileUrl, null))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17340386U), "Could not obtain the WOPI target itself", null);
							throw new SPException(string.Format(CultureInfo.InvariantCulture, "Failed to obtain the WOPI target info for file : '{0}'.", new object[] { fileUrl }));
						}
						if (!string.IsNullOrEmpty(text))
						{
							SPWOPIHostUtility.AuditCaller(obj, text);
						}
						SPWOPIAction spwopiaction = SPWOPIAction.Default;
						if (!SPWOPIHostUtility._actionFrameToActionMap.TryGetValue(requestedAction, out spwopiaction))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8945674U), "The requested action is unknown", null);
							throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unknown requested action for file : '{0}'.", new object[] { fileUrl }));
						}
						if (spweb != null && obj != null)
						{
							try
							{
								spwopiproperties = SPWOPIHostUtility.GetWOPITargetProperties(httpContext, spweb, obj, spwopiaction, spregionalSettings, string.Empty);
							}
							catch (Exception ex)
							{
								spreliabilityMonitor.UnexpectedFailure(ex, null);
								throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unexpected exception for file '{0}'. This file type is currently not supported by WAC.", new object[] { fileUrl }));
							}
							if (spwopiproperties == null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20235794U), "WOPI call completed, but with no result.", null);
								throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unable to obtain WOPI target info for '{0}'. This file type is currently not supported by WAC.", new object[] { fileUrl }));
							}
							if (!string.IsNullOrEmpty(spwopiproperties.ErrorMessageToDisplay))
							{
								ULS.SendTraceTag(8945675U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "WOPI infrastructure encountered a known error: " + spwopiproperties.ErrorMessageToDisplay);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8945676U), "The WOPI infrastructure encountered a known error. See above trace for the actual error", null);
								throw new SPException(spwopiproperties.ErrorMessageToDisplay);
							}
						}
					}
				}
				catch (FileNotFoundException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20836746U), ex2, null);
					throw;
				}
				catch (UnauthorizedAccessException ex3)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20836747U), ex3, null);
					throw;
				}
				catch (Exception ex4)
				{
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
				finally
				{
					if (spweb != null)
					{
						spweb.Close();
						spweb = null;
					}
				}
				spreliabilityMonitor.Success(null);
			}
			return spwopiproperties;
		}

		// Token: 0x06014F11 RID: 85777 RVA: 0x00815078 File Offset: 0x00813278
		internal static SPFileHandlerWOPIProperties GetFileHandlerWOPITargetPropertiesWithOptionalValidation(string fileUrl, string appId, bool validateCaller = true)
		{
			SPFileHandlerWOPIProperties spfileHandlerWOPIProperties = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetFileHandlerWopiTargetProperties", TaggingUtilities.ReserveTag(18178128U), TaggingUtilities.ReserveTag(18178129U), TaggingUtilities.ReserveTag(18178130U), SPLogType.Engagement, null))
			{
				string text = null;
				if (validateCaller)
				{
					SPWOPIHostUtility.ValidateCaller(spreliabilityMonitor, out text);
				}
				try
				{
					spfileHandlerWOPIProperties = SPAppProvider.Local.GetFileHandlerWOPIProperties(fileUrl, appId);
					spreliabilityMonitor.Success(null);
				}
				catch (SPException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18178132U), ex, null);
					throw;
				}
				catch (ArgumentException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18178133U), ex2, null);
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
			return spfileHandlerWOPIProperties;
		}

		// Token: 0x06014F12 RID: 85778 RVA: 0x00815150 File Offset: 0x00813350
		[ClientCallableMethod(OperationType = OperationType.Read, Name = "GetWebApplicationUrls", IsBeta = true)]
		public static List<SPWOPIWebAppProperties> GetWebApplicationUrls(string appNames, string actions)
		{
			return SPWOPIHost.GetWebApplicationUrlsInternal(appNames, actions);
		}

		// Token: 0x06014F13 RID: 85779 RVA: 0x00815159 File Offset: 0x00813359
		[ClientCallableMethod(OperationType = OperationType.Read, Name = "GetWopiTargetPropertiesByUrl")]
		public static SPWOPIProperties GetWOPITargetPropertiesByUrl(string fileUrl, SPWOPIFrameAction requestedAction)
		{
			return SPWOPIHostUtility.GetWOPITargetPropertiesWithOptionalValidation(fileUrl, requestedAction, true);
		}

		// Token: 0x06014F14 RID: 85780 RVA: 0x00815164 File Offset: 0x00813364
		private static bool isAppWhilteListed(string appIdentifier)
		{
			foreach (string text in SPWOPIHostUtility.s_allowedCallerIdWhiteList)
			{
				if (string.Compare(appIdentifier, text, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014F15 RID: 85781 RVA: 0x0081519A File Offset: 0x0081339A
		[ClientCallableMethod(OperationType = OperationType.Read, Name = "GetFileHandlerWopiTargetPropertiesByUrl", IsBeta = true)]
		public static SPFileHandlerWOPIProperties GetFileHandlerWOPITargetPropertiesByUrl(string fileUrl, string appId)
		{
			return SPWOPIHostUtility.GetFileHandlerWOPITargetPropertiesWithOptionalValidation(fileUrl, appId, true);
		}

		// Token: 0x06014F16 RID: 85782 RVA: 0x008151A4 File Offset: 0x008133A4
		private static void ValidateCaller(SPReliabilityMonitor monitor, out string appIdentifier)
		{
			appIdentifier = string.Empty;
			string text = string.Empty;
			SPAppPrincipal spappPrincipal = null;
			if (SPAppRequestContext.Current == null && !SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
			{
				ULS.SendTraceTag(22299527U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetPropertiesWithOptionalValidation: cookie auth");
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
				spappPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
				if (spappPrincipal == null)
				{
					text = "Null principal in app context.";
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				appIdentifier = SPWOPIHostUtility.GetAppPrincipalFromAppId(spappPrincipal.NameIdentifier);
				if (string.IsNullOrEmpty(appIdentifier) || (SPGlobal.IsSPO && !SPWOPIHostUtility.isAppWhilteListed(appIdentifier)))
				{
					text = "The app does not have permissions to call this API: " + appIdentifier;
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17053122U), "failed caller validation", null);
				throw new UnauthorizedAccessException(text);
			}
			if (string.IsNullOrEmpty(appIdentifier))
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17053121U), "failed caller validation", null);
				throw new UnauthorizedAccessException("Unknown app identifier.");
			}
		}

		// Token: 0x06014F17 RID: 85783 RVA: 0x008152C8 File Offset: 0x008134C8
		private static void AuditCaller(object fileOrFolderObject, string appIdentifier)
		{
			SPFile spfile = fileOrFolderObject as SPFile;
			SPFolder spfolder = fileOrFolderObject as SPFolder;
			string text = "App [" + appIdentifier + "] requested WAC token.";
			if (spfile != null)
			{
				SPWOPIHostUtility.AuditOpen(spfile, text);
				return;
			}
			SPWOPIHostUtility.AuditOpen(spfolder, text);
		}

		// Token: 0x06014F18 RID: 85784 RVA: 0x00815308 File Offset: 0x00813508
		internal static string GetAppPrincipalFromAppId(string appIdentifier)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				return string.Empty;
			}
			string[] array = appIdentifier.Split(new char[] { '@' }, StringSplitOptions.None);
			if (array.Length > 0)
			{
				return array[0].Trim();
			}
			return string.Empty;
		}

		// Token: 0x06014F19 RID: 85785 RVA: 0x0081534C File Offset: 0x0081354C
		public static SPWOPIProperties GetWOPITargetProperties(HttpContext httpContext, SPWeb web, object fileOrFolder, SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction)
		{
			string text;
			string text2;
			string text3;
			long num;
			string text4;
			string text5;
			if (SPWOPIHost.GetWOPITargetInternal(httpContext, web, ref fileOrFolder, ref requestedAction, spSettings, restriction, out text, out text2, out text3, out num, out text4, out text5))
			{
				SPWOPIProperties spwopiproperties = new SPWOPIProperties();
				spwopiproperties.AccessToken = text3;
				spwopiproperties.AccessTokenTtl = num;
				spwopiproperties.WebApplicationUrl = text;
				spwopiproperties.RedirectUrl = text5;
				spwopiproperties.ErrorMessageToDisplay = text4;
				spwopiproperties.AppIconUrl = text2;
				ULS.SendTraceTag(3761863U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWopiTargetProperties: Success");
				return spwopiproperties;
			}
			ULS.SendTraceTag(3761864U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWopiTargetProperties: Failed to get WOPI target. Error message: '{0}", new object[] { text4 });
			return null;
		}

		// Token: 0x06014F1A RID: 85786 RVA: 0x008153F0 File Offset: 0x008135F0
		public static bool IsAllowedWopiOrigin(string wopiOrigin)
		{
			bool flag = SPWOPIHostUtility.AggregateWopiOrigins().Contains(wopiOrigin);
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, string.Concat(new object[] { "IsAllowedWopiOrigin Called with", wopiOrigin, ". Result: ", flag }));
			return flag;
		}

		// Token: 0x06014F1B RID: 85787 RVA: 0x00815444 File Offset: 0x00813644
		public static HashSet<string> AggregateWopiOrigins()
		{
			if (SPWOPIHostUtility._wopiActionOriginsVersion != SPFileUrlRedirectManager.Local.Version)
			{
				HashSet<string> hashSet = new HashSet<string>();
				List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
				if (discoveryActionEntries != null)
				{
					foreach (ActionEntry actionEntry in discoveryActionEntries)
					{
						Uri uri = new Uri(actionEntry.UrlSrc);
						string leftPart = uri.GetLeftPart(UriPartial.Authority);
						if (!hashSet.Contains(leftPart))
						{
							hashSet.Add(leftPart);
						}
					}
				}
				SPWOPIHostUtility._wopiActionOrigins = hashSet;
				SPWOPIHostUtility._wopiActionOriginsVersion = SPFileUrlRedirectManager.Local.Version;
			}
			return SPWOPIHostUtility._wopiActionOrigins;
		}

		// Token: 0x06014F1C RID: 85788 RVA: 0x008154F0 File Offset: 0x008136F0
		internal static bool IsWOPIMessagingEnabled()
		{
			return SPUtility.IsCompatibilityLevel15Up;
		}

		// Token: 0x06014F1D RID: 85789 RVA: 0x008154F8 File Offset: 0x008136F8
		internal static void AuditOpen(SPListItem listItem, string brandString)
		{
			if (listItem == null)
			{
				throw new ArgumentException("AuditOpen: Invalid List Item");
			}
			SPFile file = listItem.File;
			SPFolder spfolder = ((file != null) ? null : listItem.Folder);
			if (file == null && spfolder == null)
			{
				return;
			}
			if ((file != null && (file.EffectiveAuditMask & SPAuditMaskType.View) == SPAuditMaskType.None) || (spfolder != null && (spfolder.EffectiveAuditMask & SPAuditMaskType.View) == SPAuditMaskType.None))
			{
				return;
			}
			string empty = string.Empty;
			if (listItem.Audit != null)
			{
				listItem.Audit.WriteAuditEvent(SPAuditEventType.View, brandString, empty);
				return;
			}
			if (listItem.Web.Audit != null)
			{
				listItem.Web.Audit.WriteAuditEvent(SPAuditEventType.View, brandString, empty);
			}
		}

		// Token: 0x06014F1E RID: 85790 RVA: 0x00815588 File Offset: 0x00813788
		internal static void AuditOpen(SPFile file, string auditString)
		{
			if (SPKillSwitch.IsActivated(new Guid("7287a3f0-edfc-49f7-94bb-c8bd9d1b931c"), "9/30/2016", "SNAP_PoundPercent_SPAuditInterop"))
			{
				SPFile.WriteFileActivityLog(file, SharePointAuditOperation.WACTokenShared, file.Url, null, auditString, default(Guid), default(Guid), false, null, null, 0L);
				return;
			}
			SPFile.WriteFileActivityLog(file, SharePointAuditOperation.WACTokenShared, file.Path, null, auditString, default(Guid), default(Guid), false, 0L);
		}

		// Token: 0x06014F1F RID: 85791 RVA: 0x008155FD File Offset: 0x008137FD
		internal static void AuditOpen(SPFolder folder, string auditString)
		{
			SPFile.WriteFolderActivityLog(folder, SharePointAuditOperation.WACTokenShared, null, auditString);
		}

		// Token: 0x06014F20 RID: 85792 RVA: 0x0081560C File Offset: 0x0081380C
		internal static SPBasePermissions ApplyPolicyToEffectiveRawPermissions(WopiTokenContext tokenContext, SPBasePermissions effectivePermissions, SPSite site)
		{
			if (tokenContext == null)
			{
				ULS.SendTraceTag(19785221U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ApplyPolicyToEffectiveRawPermissions: Token context is null.");
				return effectivePermissions;
			}
			return effectivePermissions;
		}

		// Token: 0x06014F21 RID: 85793 RVA: 0x00815638 File Offset: 0x00813838
		internal static SPBasePermissions ApplyPolicyToEffectiveRawPermissions(SPBasePermissions effectivePermissions, out bool isViewOnlyEnforcedByPolicy, SPSite site)
		{
			isViewOnlyEnforcedByPolicy = false;
			if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(19796823U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ApplyPolicyToEffectiveRawPermissions: Current HttpContext is null.");
				return effectivePermissions;
			}
			return effectivePermissions;
		}

		// Token: 0x0400DA2C RID: 55852
		internal const string YammerEnabledSessionContextName = "YammerEnabled";

		// Token: 0x0400DA2D RID: 55853
		internal const string HostDomainSessionContextName = "hostdomain";

		// Token: 0x0400DA2E RID: 55854
		internal const string EmbeddingPageOrigin = "EmbeddingPageOrigin";

		// Token: 0x0400DA2F RID: 55855
		internal const string EmbeddingPageSessionInfo = "EmbeddingPageSessionInfo";

		// Token: 0x0400DA30 RID: 55856
		internal const string TurnIn = "TurnIn";

		// Token: 0x0400DA31 RID: 55857
		private const string YammerAppPrincipalId = "00000005-0000-0FF1-CE00-000000000000";

		// Token: 0x0400DA32 RID: 55858
		private const string ExchangeAppPrincipalId = "00000002-0000-0FF1-CE00-000000000000";

		// Token: 0x0400DA33 RID: 55859
		internal const string TeamspaceAppPrincipalId = "6B4B7FB3-0CD3-406A-85D0-4E4DBB1C4A66";

		// Token: 0x0400DA34 RID: 55860
		internal const string TeamspaceClientAppPrincipalId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346";

		// Token: 0x0400DA35 RID: 55861
		internal const string TeamspaceAdditionalClientAppPrincipalId = "1fec8e78-bce4-4aaf-ab1b-5451cc387264";

		// Token: 0x0400DA36 RID: 55862
		internal const string TeamspaceFirstPartyServiceAppPrincipalId = "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe";

		// Token: 0x0400DA37 RID: 55863
		private const string MediaTAServiceAppPrincipalId = "944f0bd1-117b-4b1c-af26-804ed95e767e";

		// Token: 0x0400DA38 RID: 55864
		private const string ClassDashboardAppPrincipalId = "fe217466-5583-431c-9531-14ff7268b7b3";

		// Token: 0x0400DA39 RID: 55865
		private const string O365SuiteUXAppPrincipalId = "4345a7b9-9a63-4910-a426-35363201d503";

		// Token: 0x0400DA3A RID: 55866
		private const string OutlookMobileAppPrincipalId = "27922004-5251-4030-b22d-91ecd9a37ea4";

		// Token: 0x0400DA3B RID: 55867
		private const string PowerBIAppPrincipalId = "00000009-0000-0000-c000-000000000000";

		// Token: 0x0400DA3C RID: 55868
		private const uint maxExecutionTimeForGetWOPITargetProperties = 200U;

		// Token: 0x0400DA3D RID: 55869
		private const int maxRoundTripsForGetWOPITargetProperties = 5;

		// Token: 0x0400DA3E RID: 55870
		internal const SPBasePermissions ViewOnlyPermissionLevel = SPBasePermissions.ViewListItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts;

		// Token: 0x0400DA3F RID: 55871
		private static Dictionary<SPWOPIFrameAction, SPWOPIAction> _actionFrameToActionMap = SPWOPIHostUtility.LoadActionFrameToActionMap();

		// Token: 0x0400DA40 RID: 55872
		private static long _wopiActionOriginsVersion = (long)SPConstants.InvalidRowVersion;

		// Token: 0x0400DA41 RID: 55873
		private static HashSet<string> _wopiActionOrigins = null;

		// Token: 0x0400DA42 RID: 55874
		private static readonly string[] s_allowedCallerIdWhiteList = new string[] { "00000002-0000-0FF1-CE00-000000000000", "2d4d3d8e-2be3-4bef-9f87-7875a61c29de", "cc15fd57-2c6c-4117-a88c-83b1d56b4bbe", "5e3ce6c0-2b1f-4285-8d4b-75ee78787346", "1fec8e78-bce4-4aaf-ab1b-5451cc387264", "3ab4b783-69c8-4af2-b6b3-7bb6d4bcff21", "944f0bd1-117b-4b1c-af26-804ed95e767e", "4345a7b9-9a63-4910-a426-35363201d503", "27922004-5251-4030-b22d-91ecd9a37ea4" };
	}
}
