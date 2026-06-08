using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200216C RID: 8556
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class SPWOPIHost
	{
		// Token: 0x06014E67 RID: 85607 RVA: 0x0080CD24 File Offset: 0x0080AF24
		internal static bool ReadSecureStore(SPSite site, string applicationId, out SecureString username, out SecureString password, out bool isGroup, out bool isWindows, out string failReason)
		{
			username = null;
			password = null;
			isGroup = false;
			isWindows = false;
			bool flag = false;
			failReason = string.Empty;
			try
			{
				SecureStoreHelper secureStoreHelper = new SecureStoreHelper(site);
				SecureStoreCredentialCollection restrictedCredentials = secureStoreHelper.GetRestrictedCredentials(applicationId);
				bool flag2 = false;
				foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
				{
					if (!flag && secureStoreCredential != null)
					{
						switch (secureStoreCredential.CredentialType)
						{
						case SecureStoreCredentialType.UserName:
							if (username != null || (flag2 && isWindows))
							{
								flag = true;
								continue;
							}
							flag2 = true;
							username = secureStoreCredential.Credential.Copy();
							continue;
						case SecureStoreCredentialType.Password:
							if (password != null || (flag2 && isWindows))
							{
								flag = true;
								continue;
							}
							flag2 = true;
							password = secureStoreCredential.Credential.Copy();
							continue;
						case SecureStoreCredentialType.WindowsUserName:
							if (username != null || (flag2 && !isWindows))
							{
								flag = true;
								continue;
							}
							flag2 = true;
							isWindows = true;
							username = secureStoreCredential.Credential.Copy();
							continue;
						case SecureStoreCredentialType.WindowsPassword:
							if (password != null || (flag2 && !isWindows))
							{
								flag = true;
								continue;
							}
							flag2 = true;
							isWindows = true;
							password = secureStoreCredential.Credential.Copy();
							continue;
						}
						flag = true;
					}
				}
				if (username == null || password == null)
				{
					flag = true;
					failReason = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[]
					{
						(username == null) ? "Username is absent. " : string.Empty,
						(password == null) ? "Password is absent. " : string.Empty
					});
				}
				if (!flag)
				{
					ISecureStoreProviderExtended secureStoreProviderExtended = SecureStoreHelper.GetSecureStoreProvider() as ISecureStoreProviderExtended;
					if (secureStoreProviderExtended != null)
					{
						ULS.SendTraceTag(1917085U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "SPWOPIHost.ReadSecureStore - found extended store");
						ITargetApplicationDefinition targetApplication = secureStoreProviderExtended.GetTargetApplication(applicationId);
						if (targetApplication != null && (targetApplication.Type & TargetApplicationType.Group) != TargetApplicationType.Individual)
						{
							isGroup = true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				flag = true;
				failReason = (string.IsNullOrEmpty(failReason) ? ex.Message : failReason);
				ULS.SendTraceTag(1917086U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWOPIHost.ReadSecureStore unexpected exception [e: {0}]", new object[] { ex });
			}
			if (flag)
			{
				ULS.SendTraceTag(1917087U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "SPWOPIHost.ReadSecureStore - read inconsistent data");
				return false;
			}
			return true;
		}

		// Token: 0x17006448 RID: 25672
		// (get) Token: 0x06014E68 RID: 85608 RVA: 0x0080CF98 File Offset: 0x0080B198
		internal static List<ActionEntry> DiscoveryActionEntries
		{
			get
			{
				if (SPFileUrlRedirectManager.Local == null)
				{
					return null;
				}
				if (SPWOPIHost._discoveryVersion != SPFileUrlRedirectManager.Local.Version)
				{
					SPWOPIHost._discoveryVersion = SPFileUrlRedirectManager.Local.Version;
					SPWOPIHost._discoveryActions = SPFileUrlRedirectManager.Local.DiscoveryServerToActionsMap.ToDiscoveryActions();
				}
				return SPWOPIHost._discoveryActions;
			}
		}

		// Token: 0x06014E69 RID: 85609 RVA: 0x0080CFF0 File Offset: 0x0080B1F0
		[Conditional("DEBUG")]
		private static void ValidateCacheConsistency()
		{
			if (!SPFileUrlRedirectManager.Local.HasDiscoveryXml)
			{
				if (SPWOPIHost._discoveryActions != null && SPWOPIHost._discoveryActions.Count > 0)
				{
					throw new InvalidDataException("XMl in config DB is empty but cached discovery data is not.");
				}
				return;
			}
			else
			{
				List<ActionEntry> list = SPFileUrlRedirectManager.Local.DiscoveryServerToActionsMap.ToDiscoveryActions();
				if (list.Count != SPWOPIHost._discoveryActions.Count)
				{
					throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
				}
				foreach (ActionEntry actionEntry in list)
				{
					if (!SPWOPIHost._discoveryActions.Contains(actionEntry))
					{
						throw new InvalidDataException("Cached discovery data is not consistent with XMl in config DB.");
					}
				}
				return;
			}
		}

		// Token: 0x06014E6A RID: 85610 RVA: 0x0080D0A8 File Offset: 0x0080B2A8
		private static Dictionary<string, SPWOPIAction> LoadActionMap()
		{
			Dictionary<string, SPWOPIAction> dictionary = new Dictionary<string, SPWOPIAction>(StringComparer.OrdinalIgnoreCase);
			dictionary["edit"] = SPWOPIAction.Edit;
			dictionary["editnew"] = SPWOPIAction.EditNew;
			dictionary["view"] = SPWOPIAction.View;
			dictionary["embedview"] = SPWOPIAction.EmbedView;
			dictionary["embededit"] = SPWOPIAction.EmbedEdit;
			dictionary["default"] = SPWOPIAction.Default;
			dictionary["mobileview"] = SPWOPIAction.MobileView;
			dictionary["imagepreview"] = SPWOPIAction.ImagePreview;
			dictionary["formsubmit"] = SPWOPIAction.FormSubmit;
			dictionary["formedit"] = SPWOPIAction.FormEdit;
			dictionary["interactivepreview"] = SPWOPIAction.InteractivePreview;
			dictionary["rest"] = SPWOPIAction.Rest;
			dictionary["syndicate"] = SPWOPIAction.Syndicate;
			dictionary["legacywebservice"] = SPWOPIAction.LegacyWebService;
			dictionary["rtc"] = SPWOPIAction.RealTimeService;
			dictionary["preloadview"] = SPWOPIAction.PreloadView;
			dictionary["preloadedit"] = SPWOPIAction.PreloadEdit;
			dictionary["collab"] = SPWOPIAction.Collab;
			dictionary["documentchat"] = SPWOPIAction.DocumentChat;
			dictionary["preloadunifiedapp"] = SPWOPIAction.PreloadUnifiedApp;
			dictionary["open"] = SPWOPIAction.Open;
			return dictionary;
		}

		// Token: 0x06014E6B RID: 85611 RVA: 0x0080D1CC File Offset: 0x0080B3CC
		private static Dictionary<SPWOPIAction, string> LoadActionReverseMap()
		{
			Dictionary<SPWOPIAction, string> dictionary = new Dictionary<SPWOPIAction, string>();
			foreach (string text in SPWOPIHost._actionMap.Keys)
			{
				dictionary[SPWOPIHost._actionMap[text]] = text;
			}
			return dictionary;
		}

		// Token: 0x17006449 RID: 25673
		// (get) Token: 0x06014E6C RID: 85612 RVA: 0x0080D238 File Offset: 0x0080B438
		internal static Dictionary<string, SPWOPIAction> ActionMap
		{
			get
			{
				return SPWOPIHost._actionMap;
			}
		}

		// Token: 0x06014E6D RID: 85613 RVA: 0x0080D240 File Offset: 0x0080B440
		internal static string GetAccessToken(SPFile file, string proofKeyId, SPUrlZone zone, string restriction, out long ttl)
		{
			SPWeb web = file.Web;
			bool flag = true;
			if (web.CurrentUser != null && !SPWOPIHost.IsShareByLinkGuestUser(web) && !SPWOPIHost.IsEmailAuthenticationGuestUser(web))
			{
				flag = web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit");
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
			{
				string extension = Path.GetExtension(file.Name);
				if (extension.Equals(".vsdx", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			return SPWOPIHost.GetAccessToken(web, file.UniqueId, proofKeyId, zone, file.EffectiveRawPermissions, flag, restriction, out ttl);
		}

		// Token: 0x06014E6E RID: 85614 RVA: 0x0080D2E0 File Offset: 0x0080B4E0
		internal static string GetAccessToken(SPFolder folder, string proofKeyId, SPUrlZone zone, string restriction, out long ttl)
		{
			SPWeb parentWeb = folder.ParentWeb;
			bool flag = true;
			if (parentWeb.CurrentUser != null && !SPWOPIHost.IsShareByLinkGuestUser(parentWeb) && !SPWOPIHost.IsEmailAuthenticationGuestUser(parentWeb))
			{
				flag = parentWeb.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit");
			}
			return SPWOPIHost.GetAccessToken(parentWeb, folder.UniqueId, proofKeyId, zone, folder.EffectiveRawPermissions, flag, restriction, out ttl);
		}

		// Token: 0x06014E6F RID: 85615 RVA: 0x0080D33C File Offset: 0x0080B53C
		internal static string GetAccessToken(SPFile file, WopiTokenContext tokenContext, out long ttl)
		{
			SPBasePermissions spbasePermissions = (file.Exists ? file.EffectiveRawPermissions : file.ParentFolder.EffectiveRawPermissions);
			return SPWOPIHost.GetAccessToken(file.Web, file.UniqueIdOrNew, tokenContext.ProofKeyId, tokenContext.Zone, spbasePermissions, tokenContext.HasEditLicense, tokenContext.Restriction, out ttl);
		}

		// Token: 0x06014E70 RID: 85616 RVA: 0x0080D390 File Offset: 0x0080B590
		internal static string GetAccessTokenForAuthenticatedWopi(SPFile file, WopiTokenContext tokenContext)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (tokenContext == null)
			{
				throw new ArgumentNullException("tokenContext");
			}
			if (file.Web == null)
			{
				return string.Empty;
			}
			DateTime dateTime;
			return SPOAuth2SecurityTokenManager.IssueVerificationLoopbackTokenString(new Uri(SPWOPIHost.GetWOPIEndpoint(file.Web)), file.Web.CurrentUser, SPWOPIHost.GetApplicationContext(file.Web.CurrentUser, file.UniqueId, tokenContext.ProofKeyId, tokenContext.Zone, tokenContext.HasEditLicense, file.EffectiveRawPermissions, tokenContext.Restriction, tokenContext.ApplicationId), false, null, null, null, false, out dateTime);
		}

		// Token: 0x06014E71 RID: 85617 RVA: 0x0080D42C File Offset: 0x0080B62C
		private static bool FileSupportsNoAuthEmbed(SPFile file)
		{
			string extension = Path.GetExtension(file.Name);
			bool flag = extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".pptx", StringComparison.OrdinalIgnoreCase) || extension.Equals(".one", StringComparison.OrdinalIgnoreCase);
			if (!flag)
			{
				ULS.SendTraceTag(16819419U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Noauth tokens are not supported for this file extension: {0}", new object[] { extension });
			}
			return flag;
		}

		// Token: 0x1700644A RID: 25674
		// (get) Token: 0x06014E72 RID: 85618 RVA: 0x0080D4A8 File Offset: 0x0080B6A8
		internal static bool IsPreAuthWopiRequest
		{
			get
			{
				SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				return withoutCreating != null && withoutCreating.IsPreAuthWopiRequest;
			}
		}

		// Token: 0x06014E73 RID: 85619 RVA: 0x0080D4C8 File Offset: 0x0080B6C8
		internal static bool IsDocAspxRequest(HttpContext context)
		{
			bool flag = false;
			if (context != null && context.Request != null && context.Request.Url != null)
			{
				string absolutePath = context.Request.Url.AbsolutePath;
				if (!SPKillSwitch.IsActivated(SPWOPIHost.Doc2PageKillSwitch, "04/27/2018", "missing doc2.aspx from being as docaspx request"))
				{
					if (absolutePath.ToLower().IndexOf("/doc.aspx") != -1 && absolutePath.ToLower().IndexOf("/doc2.aspx") != -1)
					{
						flag = true;
					}
				}
				else if (absolutePath.ToLower().IndexOf("/doc.aspx") != -1)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x1700644B RID: 25675
		// (get) Token: 0x06014E74 RID: 85620 RVA: 0x0080D560 File Offset: 0x0080B760
		internal static bool IsAppPlusUserWopiRequest
		{
			get
			{
				SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				return withoutCreating != null && withoutCreating.IsAppPlusUserWopiRequest;
			}
		}

		// Token: 0x1700644C RID: 25676
		// (get) Token: 0x06014E75 RID: 85621 RVA: 0x0080D580 File Offset: 0x0080B780
		internal static bool IsAppOnlyWopiRequest
		{
			get
			{
				SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				return withoutCreating != null && withoutCreating.IsAppOnlyWopiRequest;
			}
		}

		// Token: 0x06014E76 RID: 85622 RVA: 0x0080D5A0 File Offset: 0x0080B7A0
		internal static string GetPreAuthTokenForWopi(SPFile file, out long ttl)
		{
			ttl = 0L;
			SPWOPIAction spwopiaction = SPWOPIAction.View;
			return SPWOPIHost.GetAppPlusUserTokenForWopi(file, true, spwopiaction, out ttl);
		}

		// Token: 0x06014E77 RID: 85623 RVA: 0x0080D5BC File Offset: 0x0080B7BC
		internal static string GetAppPlusUserTokenForWopi(SPFile file, bool shortLived, SPWOPIAction wopiAction, out long ttl)
		{
			ttl = 0L;
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			if (file.Web == null)
			{
				return string.Empty;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OldExtensionForWebEmbed))
			{
				ULS.SendTraceTag(18948512U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "OldExtensionForWebEmbed feature is enabled");
				if (!SPWOPIHost.IsWOPIEnabled(file, wopiAction))
				{
					ULS.SendTraceTag(18948513U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "NoAuth tokens are not supported for this file {0}", new object[] { file.Url });
					throw new NotSupportedException("NoAuth tokens are not supported for this file.");
				}
			}
			else if (!SPWOPIHost.FileSupportsNoAuthEmbed(file))
			{
				ULS.SendTraceTag(16783441U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "NoAuth tokens are not supported for this filetype {0}", new object[] { file.Url });
				throw new NotSupportedException("NoAuth tokens are not supported for this filetype.");
			}
			if (SPAppRequestContext.Current == null || SPAppRequestContext.Current.ClientId == null)
			{
				ULS.SendTraceTag(16783442U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetNoAuthTokenForWopi can only be called when there is a valid app context {0}", new object[] { file.Url });
				throw new NotSupportedException("GetNoAuthTokenForWopi can only be called when there is a valid app context");
			}
			SPBasePermissions effectiveRawPermissions = file.EffectiveRawPermissions;
			if (!SPWOPIHost.PermsValidForRead(effectiveRawPermissions))
			{
				ULS.SendTraceTag(16783443U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "No read permissions for document: {0}", new object[] { file.Url });
				throw new UnauthorizedAccessException();
			}
			WopiTokenContext wopiTokenContext = new WopiTokenContext();
			string extension = Path.GetExtension(file.Name);
			wopiTokenContext.ProofKeyId = SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(extension));
			wopiTokenContext.Zone = file.Web.Site.Zone;
			wopiTokenContext.HasEditLicense = SPWOPIHost.PermsValidForWrite(effectiveRawPermissions);
			wopiTokenContext.Restriction = null;
			wopiTokenContext.ApplicationId = SPAppRequestContext.Current.ClientId;
			SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
			if (withoutCreating == null)
			{
				ULS.SendTraceTag(16783444U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "No SPSharedRequestContext set.");
				throw new SPException("No SPSharedRequestContext set.");
			}
			if (string.IsNullOrEmpty(withoutCreating.TidClaim))
			{
				ULS.SendTraceTag(16783445U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "tid claim not present in incoming evosts token");
				throw new SPException("tid claim not present in incoming evosts token");
			}
			if (string.IsNullOrEmpty(withoutCreating.PermClaim))
			{
				ULS.SendTraceTag(16783446U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "wopi_ap claim not present in incoming evosts token");
				throw new SPException("wopi_ap claim not present in incoming evosts token");
			}
			Guid guid;
			if (!Guid.TryParse(withoutCreating.TidClaim, out guid))
			{
				ULS.SendTraceTag(16783447U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "tid claim is not a well-formed guid: {0}", new object[] { (withoutCreating.TidClaim == null) ? "null" : withoutCreating.TidClaim });
				throw new SPException("tid claim is not a well-formed guid");
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AppNoAuthEmbedPageFileCheck) && SPWOPIHost.IsPreAuthWopiRequest)
			{
				ULS.SendTraceTag(25274335U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Doing additional PreAuthWopiChecks");
				WopiTokenContext wopiTokenContext2 = SPWOPIHost.ParseApplicationContext(withoutCreating.AppCtxClaim);
				string text = file.UniqueId.ToString("N");
				if (!text.Equals(wopiTokenContext2.ItemUniqueId, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(25274336U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "The fileId of the incoming preauth token does not match the file id of the requested token's file: {0}, {1}", new object[] { wopiTokenContext2.ItemUniqueId, text });
					throw new UnauthorizedAccessException();
				}
				if (SPKillSwitch.IsActivated(SPWOPIHost.DoNotCheckTenantIdKillSwitch, "3/30/2018", "DoNotCheckTenantIdKillSwitch"))
				{
					if (file.Web.Site.SiteSubscription != null && !(file.Web.Site.SiteSubscription.Id == null))
					{
						Guid id = file.Web.Site.SiteSubscription.Id.Id;
						if (file.Web.Site.SiteSubscription.Id.Id.Equals(guid))
						{
							goto IL_03DE;
						}
					}
					ULS.SendTraceTag(25274337U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "The tid of the incoming preauth token does not match the current tenancy: {0} fileId: {1}", new object[] { guid, text });
					throw new UnauthorizedAccessException();
				}
				IL_03DE:
				if (!SPKillSwitch.IsActivated(SPWOPIHost.AllowEmbedViewEditKillSwitch, "3/30/2018", "AllowEmbedViewEditKillSwitch"))
				{
					if (wopiAction != SPWOPIAction.Edit && wopiAction != SPWOPIAction.View && wopiAction != SPWOPIAction.EmbedEdit && wopiAction != SPWOPIAction.EmbedView)
					{
						ULS.SendTraceTag(36739222U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Preauth tokens are only supported for wopi  [embed]edit and [embed]view actions.  Action requested: {0}", new object[] { wopiAction.ToString() });
						throw new UnauthorizedAccessException();
					}
					if ((wopiAction == SPWOPIAction.Edit || wopiAction == SPWOPIAction.EmbedEdit) && !SPWOPIHost.PermsValidForWrite(effectiveRawPermissions))
					{
						ULS.SendTraceTag(36739223U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WopiAction.[Embed]Edit requested but authed app+user has no write permissions for document: {0}", new object[] { file.Url });
						throw new UnauthorizedAccessException();
					}
				}
				else
				{
					if (wopiAction != SPWOPIAction.Edit && wopiAction != SPWOPIAction.View)
					{
						ULS.SendTraceTag(25274338U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Preauth tokens are only supported for wopi edit and view actions.  Action requested: {0}", new object[] { wopiAction.ToString() });
						throw new UnauthorizedAccessException();
					}
					if (wopiAction == SPWOPIAction.Edit && !SPWOPIHost.PermsValidForWrite(effectiveRawPermissions))
					{
						ULS.SendTraceTag(25274339U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WopiAction.Edit requested but authed app+user has no write permissions for document: {0}", new object[] { file.Url });
						throw new UnauthorizedAccessException();
					}
				}
			}
			DateTime dateTime;
			string text2 = SPOAuth2SecurityTokenManager.IssueVerificationLoopbackTokenString(new Uri(SPWOPIHost.GetWOPIEndpoint(file.Web)), file.Web.CurrentUser, SPWOPIHost.GetApplicationContext(file.Web.CurrentUser, file.UniqueId, wopiTokenContext.ProofKeyId, wopiTokenContext.Zone, wopiTokenContext.HasEditLicense, file.EffectiveRawPermissions, wopiTokenContext.Restriction, wopiTokenContext.ApplicationId), true, wopiTokenContext.ApplicationId, guid.ToString("D"), withoutCreating.PermClaim, shortLived, out dateTime);
			ttl = SPUtility.ConvertDateTimeToJavaScriptTimeStamp(dateTime);
			return text2;
		}

		// Token: 0x1700644D RID: 25677
		// (get) Token: 0x06014E78 RID: 85624 RVA: 0x0080DB47 File Offset: 0x0080BD47
		internal static bool IsPreAuthWopiFeatureEnabled
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppNoAuthFlow);
			}
		}

		// Token: 0x1700644E RID: 25678
		// (get) Token: 0x06014E79 RID: 85625 RVA: 0x0080DB53 File Offset: 0x0080BD53
		internal static bool IsDefaultToDocAspxForWordEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DefaultToDocAspxForWord);
			}
		}

		// Token: 0x1700644F RID: 25679
		// (get) Token: 0x06014E7A RID: 85626 RVA: 0x0080DB64 File Offset: 0x0080BD64
		internal static bool IsDocAspxForWordEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForWord);
			}
		}

		// Token: 0x17006450 RID: 25680
		// (get) Token: 0x06014E7B RID: 85627 RVA: 0x0080DB75 File Offset: 0x0080BD75
		internal static bool IsDocAspxForPowerpointEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForPowerpoint);
			}
		}

		// Token: 0x17006451 RID: 25681
		// (get) Token: 0x06014E7C RID: 85628 RVA: 0x0080DB86 File Offset: 0x0080BD86
		internal static bool IsWebEqualOneRedirectForPPTXEnabled
		{
			get
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx);
			}
		}

		// Token: 0x17006452 RID: 25682
		// (get) Token: 0x06014E7D RID: 85629 RVA: 0x0080DB92 File Offset: 0x0080BD92
		internal static bool IsDocAspxForVisioEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForVisio);
			}
		}

		// Token: 0x17006453 RID: 25683
		// (get) Token: 0x06014E7E RID: 85630 RVA: 0x0080DBA3 File Offset: 0x0080BDA3
		internal static bool IsDocAspxForExcelEnabled
		{
			get
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxForExcel);
			}
		}

		// Token: 0x17006454 RID: 25684
		// (get) Token: 0x06014E7F RID: 85631 RVA: 0x0080DBB4 File Offset: 0x0080BDB4
		internal static bool IsPreAuthWopiEmbedPageFeatureEnabled
		{
			get
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AppNoAuthEmbedPageFileCheck))
				{
					return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AppNoAuthEmbedPage);
				}
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppNoAuthEmbedPage);
			}
		}

		// Token: 0x06014E80 RID: 85632 RVA: 0x0080DBE1 File Offset: 0x0080BDE1
		internal static string GetAccessToken(SPFolder folder, WopiTokenContext tokenContext, out long ttl)
		{
			return SPWOPIHost.GetAccessToken(folder.ParentWeb, folder.UniqueId, tokenContext.ProofKeyId, tokenContext.Zone, folder.EffectiveRawPermissions, tokenContext.HasEditLicense, tokenContext.Restriction, out ttl);
		}

		// Token: 0x06014E81 RID: 85633 RVA: 0x0080DC14 File Offset: 0x0080BE14
		private static string GetAccessToken(SPWeb web, Guid uniqueId, string proofKeyId, SPUrlZone zone, SPBasePermissions perms, bool hasEditLicense, string restriction, out long ttl)
		{
			ttl = 0L;
			if (web == null)
			{
				return string.Empty;
			}
			DateTime dateTime;
			string text;
			if ((SPIdentityContext.Current.IsAnonymous && (web.CurrentUser == null || !web.CurrentUser.IsShareByLinkGuestUser)) || (SPWOPIHost.IsExcelLegacyWebService(restriction) && SPContext.Current == null && SPServiceContext.Current != null))
			{
				text = SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(new Uri(SPWOPIHost.GetWOPIEndpoint(web)), SPIdentityContext.Current, SPWOPIHost.GetApplicationContext(null, uniqueId, proofKeyId, zone, hasEditLicense, perms, restriction, null), SPOAuthTokenScenario.Wopi, out dateTime);
			}
			else
			{
				text = SPOAuth2SecurityTokenManager.IssueLoopbackTokenString(new Uri(SPWOPIHost.GetWOPIEndpoint(web)), web.CurrentUser, SPWOPIHost.GetApplicationContext(web.CurrentUser, uniqueId, proofKeyId, zone, hasEditLicense, perms, restriction, null), SPOAuthTokenScenario.Wopi, out dateTime);
			}
			if (DateTime.MinValue == dateTime)
			{
				ttl = 0L;
			}
			else
			{
				ttl = SPUtility.ConvertDateTimeToJavaScriptTimeStamp(dateTime);
			}
			return text;
		}

		// Token: 0x06014E82 RID: 85634 RVA: 0x0080DCE5 File Offset: 0x0080BEE5
		private static bool IsExcelLegacyWebService(string restriction)
		{
			return "LEGACYWEBSERVICE".Equals(restriction);
		}

		// Token: 0x06014E83 RID: 85635 RVA: 0x0080DCF2 File Offset: 0x0080BEF2
		internal static bool FPermsMatchTokenContext(SPBasePermissions perms, WopiTokenContext context, SPSite site)
		{
			return !string.IsNullOrEmpty(context.UserUniqueId) || perms == context.Permissions;
		}

		// Token: 0x06014E84 RID: 85636 RVA: 0x0080DD0C File Offset: 0x0080BF0C
		private static string GetApplicationContext(SPUser currentUser, Guid uniqueId, string proofKeyId, SPUrlZone zone, bool hasEditLicense, SPBasePermissions perms, string restriction, string applicationId = null)
		{
			StringBuilder stringBuilder = new StringBuilder(uniqueId.ToString("N"));
			stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
			stringBuilder.Append(proofKeyId);
			stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
			stringBuilder.Append(zone.ToString());
			stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
			if (currentUser != null && currentUser.IsShareByLinkGuestUser)
			{
				stringBuilder.Append(Guid.NewGuid().ToString("N"));
				stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
				stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
				stringBuilder.Append(bool.TrueString);
			}
			else
			{
				stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
				StringBuilder stringBuilder2 = stringBuilder;
				ulong num = (ulong)perms;
				stringBuilder2.Append(num.ToString("X", CultureInfo.InvariantCulture));
				stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
				stringBuilder.Append(hasEditLicense.ToString());
			}
			stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
			stringBuilder.Append(restriction);
			if (SPGlobal.IsSPO)
			{
				string text = applicationId ?? string.Empty;
				stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
				stringBuilder.Append(text);
				stringBuilder.Append(SPWOPIHost.ApplicationContextSeparator);
				SPWOPIHost.AppendPolicyBehavior(stringBuilder);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014E85 RID: 85637 RVA: 0x0080DE48 File Offset: 0x0080C048
		private static void AppendPolicyBehavior(StringBuilder sb)
		{
			if (sb == null)
			{
				ULS.SendTraceTag(22299101U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AppendPolicyBehavior: String builder is null.");
				return;
			}
		}

		// Token: 0x06014E86 RID: 85638 RVA: 0x0080DE70 File Offset: 0x0080C070
		internal static WopiTokenContext ParseApplicationContext(string applicationContext)
		{
			if (string.IsNullOrEmpty(applicationContext))
			{
				throw new ArgumentNullException("applicationContext");
			}
			string text = string.Empty;
			string[] array = applicationContext.Split(new char[] { SPWOPIHost.ApplicationContextSeparator });
			WopiTokenContext wopiTokenContext = new WopiTokenContext();
			wopiTokenContext.ItemUniqueId = ((array.Length >= 1) ? array[0] : string.Empty);
			wopiTokenContext.ProofKeyId = ((array.Length >= 2) ? array[1] : string.Empty);
			text = ((array.Length >= 3) ? array[2] : string.Empty);
			wopiTokenContext.UserUniqueId = ((array.Length >= 4) ? array[3] : string.Empty);
			string text2 = ((array.Length >= 5) ? array[4] : string.Empty);
			string text3 = ((array.Length >= 6) ? array[5] : string.Empty);
			wopiTokenContext.Restriction = ((array.Length >= 7) ? array[6] : string.Empty);
			if (SPGlobal.IsSPO)
			{
				wopiTokenContext.ApplicationId = ((array.Length >= 8) ? array[7] : string.Empty);
				if (array.Length < 9)
				{
					string empty = string.Empty;
				}
				else
				{
					string text4 = array[8];
				}
			}
			wopiTokenContext.Zone = SPUrlZone.Default;
			if (!string.IsNullOrEmpty(text))
			{
				SPUrlZone spurlZone;
				if (!Enum.TryParse<SPUrlZone>(text, true, out spurlZone))
				{
					wopiTokenContext.Zone = SPUrlZone.Default;
				}
				else
				{
					wopiTokenContext.Zone = spurlZone;
				}
			}
			ulong num;
			if (string.IsNullOrEmpty(wopiTokenContext.UserUniqueId) && ulong.TryParse(text2, NumberStyles.HexNumber, NumberFormatInfo.InvariantInfo, out num))
			{
				wopiTokenContext.Permissions = (SPBasePermissions)num;
			}
			wopiTokenContext.HasEditLicense = true;
			bool flag;
			if (!string.IsNullOrEmpty(text3) && bool.TryParse(text3, out flag))
			{
				wopiTokenContext.HasEditLicense = flag;
			}
			return wopiTokenContext;
		}

		// Token: 0x06014E87 RID: 85639 RVA: 0x0080DFEA File Offset: 0x0080C1EA
		private static void PruneTrailingSlash(StringBuilder sb)
		{
			if (sb.Length > 0 && sb[sb.Length - 1] == '/')
			{
				sb.Remove(sb.Length - 1, 1);
			}
		}

		// Token: 0x06014E88 RID: 85640 RVA: 0x0080E018 File Offset: 0x0080C218
		private static string GetWOPIEndpoint(SPWeb web)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(web.Site.PrimaryUri.Scheme);
			stringBuilder.Append("://");
			stringBuilder.Append(web.Site.PrimaryUri.Host);
			if (!web.Site.PrimaryUri.IsDefaultPort)
			{
				stringBuilder.Append(":");
				stringBuilder.Append(web.Site.PrimaryUri.Port);
			}
			stringBuilder.Append(web.ServerRelativeUrl);
			SPWOPIHost.PruneTrailingSlash(stringBuilder);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(4023747U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI endpoint before encoding: {0}", new object[] { text });
			text = SPHttpUtility.UrlPathEncode(text, false, true, true) + "/_vti_bin/wopi.ashx";
			ULS.SendTraceTag(4023748U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "WOPI endpoint after encoding: {0}", new object[] { text });
			return text;
		}

		// Token: 0x06014E89 RID: 85641 RVA: 0x0080E110 File Offset: 0x0080C310
		internal static string GetWOPISrc(SPFile file)
		{
			if (SPFarm.Local.ServerDebugFlags.Contains(53510))
			{
				ULS.SendTraceTag(504235858U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: DisableWopiTagForFile flag enabled, Returning WOPI src without wopi tag.");
				return SPWOPIHost.GetWOPISrc(file.Web, file.UniqueIdOrNew, false, "");
			}
			try
			{
				if (file.Web.CurrentUser == null)
				{
					ULS.SendTraceTag(504226055U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: File Current user is null, Returning WOPI src without wopi tag.");
					return SPWOPIHost.GetWOPISrc(file.Web, file.UniqueIdOrNew, false, "");
				}
				DraftVisibilityType draftVisibility = SPWOPIHost.GetDraftVisibility(file);
				string text = SPWOPIHost.constructWopiTag(draftVisibility, file.EffectiveRawPermissions, file.Web.CurrentUser.ID);
				return SPWOPIHost.GetWOPISrc(file.Web, file.UniqueIdOrNew, false, text);
			}
			catch (SPException)
			{
				ULS.SendTraceTag(504226054U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Could not determine draft visibility for file {0}. Returning WOPI src without wopi tag.", new object[] { file.ServerRelativeUrl });
			}
			return SPWOPIHost.GetWOPISrc(file.Web, file.UniqueIdOrNew, false, "");
		}

		// Token: 0x06014E8A RID: 85642 RVA: 0x0080E22C File Offset: 0x0080C42C
		internal static string GetWOPISrc(SPFolder folder)
		{
			if (SPFarm.Local.ServerDebugFlags.Contains(53511))
			{
				ULS.SendTraceTag(504235857U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: DisableWopiTagForFolder flag enabled, Returning WOPI src without wopi tag.");
				return SPWOPIHost.GetWOPISrc(folder.ParentWeb, folder.UniqueId, true, "");
			}
			string text;
			try
			{
				if (folder.ParentWeb.CurrentUser == null)
				{
					ULS.SendTraceTag(504227214U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Folder Current user is null, Returning WOPI src without wopi tag.");
					text = SPWOPIHost.GetWOPISrc(folder.ParentWeb, folder.UniqueId, true, "");
				}
				else
				{
					DraftVisibilityType draftVisibility = SPWOPIHost.GetDraftVisibility(folder);
					string text2 = SPWOPIHost.constructWopiTag(draftVisibility, folder.EffectiveRawPermissions, folder.ParentWeb.CurrentUser.ID);
					text = SPWOPIHost.GetWOPISrc(folder.ParentWeb, folder.UniqueId, true, text2);
				}
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(504235856U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Could not determine draft visibility for folder {0}. ArgumentNullException: {1}. Returning WOPI src without wopi tag.", new object[] { folder.ServerRelativeUrl, ex });
				text = SPWOPIHost.GetWOPISrc(folder.ParentWeb, folder.UniqueId, true, "");
			}
			catch (SPException ex2)
			{
				ULS.SendTraceTag(504235856U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPISrc: Could not determine draft visibility for folder {0}. SPException: {1}. Returning WOPI src without wopi tag.", new object[] { folder.ServerRelativeUrl, ex2 });
				text = SPWOPIHost.GetWOPISrc(folder.ParentWeb, folder.UniqueId, true, "");
			}
			return text;
		}

		// Token: 0x06014E8B RID: 85643 RVA: 0x0080E3B0 File Offset: 0x0080C5B0
		private static string GetWOPISrc(SPWeb web, Guid uniqueId, bool isFolder, string wopiTag = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPWOPIHost.GetWOPIEndpoint(web));
			stringBuilder.Append('/');
			stringBuilder.Append(isFolder ? "folders/" : "files/");
			stringBuilder.Append(uniqueId.ToString("N"));
			if (!string.IsNullOrEmpty(wopiTag))
			{
				stringBuilder.Append(wopiTag);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014E8C RID: 85644 RVA: 0x0080E418 File Offset: 0x0080C618
		internal static string constructWopiTag(DraftVisibilityType draftVisibilityType, SPBasePermissions permissions, int userId)
		{
			string text = string.Empty;
			if (draftVisibilityType == DraftVisibilityType.Approver)
			{
				ULS.SendTraceTag(504235855U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "constructWopiTag: Draft visibility enabled for Approver");
				if (permissions.HasFlag(SPBasePermissions.ApproveItems))
				{
					text = "_A";
				}
				else if (permissions.HasFlag(SPBasePermissions.EditListItems))
				{
					text = "_E" + userId;
				}
				else
				{
					text = "_V" + userId;
				}
			}
			else if (draftVisibilityType == DraftVisibilityType.Author)
			{
				ULS.SendTraceTag(504235854U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "constructWopiTag: Draft visibility enabled for Author");
				if (permissions.HasFlag(SPBasePermissions.EditListItems))
				{
					text = "_E";
				}
				else
				{
					text = "_V" + userId;
				}
			}
			return text;
		}

		// Token: 0x06014E8D RID: 85645 RVA: 0x0080E4F0 File Offset: 0x0080C6F0
		internal static DraftVisibilityType GetDraftVisibility(SPFile file)
		{
			if (file.Item == null)
			{
				ULS.SendTraceTag(504226053U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "GetDraftVisibility: File item is null, Returning WOPI src without wopi tag.");
				throw new SPException("GetDraftVisibility: file item is null");
			}
			SPList parentList = file.Item.ParentList;
			return parentList.DraftVersionVisibility;
		}

		// Token: 0x06014E8E RID: 85646 RVA: 0x0080E538 File Offset: 0x0080C738
		internal static DraftVisibilityType GetDraftVisibility(SPFolder folder)
		{
			if (folder == null)
			{
				ULS.SendTraceTag(504226052U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetDraftVisibility: folder is null");
				throw new ArgumentNullException("GetDraftVisibility: folder is null");
			}
			SPList splist = null;
			if (folder.Item != null)
			{
				splist = folder.Item.ParentList;
			}
			else
			{
				try
				{
					splist = folder.ParentWeb.GetList(folder.ServerRelativeUrl);
				}
				catch (SPException)
				{
					ULS.SendTraceTag(504226051U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetDraftVisibility: SPException caught while resolving list from folder path");
					throw;
				}
			}
			if (splist == null)
			{
				ULS.SendTraceTag(504226050U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetDraftVisibility: list is null");
				throw new SPException("GetDraftVisibility: list is null for folder path");
			}
			return splist.DraftVersionVisibility;
		}

		// Token: 0x06014E8F RID: 85647 RVA: 0x0080E5E8 File Offset: 0x0080C7E8
		private static string CultureStringFromLCID(int lcid)
		{
			string text;
			try
			{
				CultureInfo cultureInfo = new CultureInfo(lcid);
				text = cultureInfo.Name;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2393985U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "CultureStringFromLCID: failed to get culture string from lcid. [lcid: {0}, exception: {1}]", new object[] { lcid, ex });
				text = "en-us";
			}
			return text;
		}

		// Token: 0x06014E90 RID: 85648 RVA: 0x0080E64C File Offset: 0x0080C84C
		internal static bool IsFileBlocked(HttpContext context, SPFile file)
		{
			string extension = Path.GetExtension(file.Name);
			SPWebApplication spwebApplication = ((context != null) ? SPControl.GetContextWebApplication(context) : file.Web.Site.WebApplication);
			foreach (string text in spwebApplication.BlockedFileExtensions)
			{
				if (string.Equals(WopiOM.FixupExtension(extension), WopiOM.FixupExtension(text)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014E91 RID: 85649 RVA: 0x0080E6DC File Offset: 0x0080C8DC
		internal static SPResourcePath ProcessItemUrl(SPWeb web, string itemUrl, bool bDecodedItemUrl = false)
		{
			SPResourcePath spresourcePath = null;
			if (itemUrl.Length > 0)
			{
				if (itemUrl.Substring(0, 1) == "{")
				{
					try
					{
						Guid guid = new Guid(itemUrl);
						SPResourcePath serverRelativePathFromUniqueId = web.GetServerRelativePathFromUniqueId(guid);
						if (serverRelativePathFromUniqueId != null)
						{
							spresourcePath = serverRelativePathFromUniqueId;
						}
						goto IL_014D;
					}
					catch (FormatException)
					{
						goto IL_014D;
					}
				}
				Guid uniqueIdFromLinkingUrl = SPUtility.GetUniqueIdFromLinkingUrl(itemUrl);
				if (uniqueIdFromLinkingUrl != Guid.Empty)
				{
					SPResourcePath serverRelativePathFromUniqueId2 = web.GetServerRelativePathFromUniqueId(uniqueIdFromLinkingUrl);
					if (serverRelativePathFromUniqueId2 != null)
					{
						spresourcePath = serverRelativePathFromUniqueId2;
					}
				}
				if (spresourcePath == null)
				{
					bool flag = false;
					Uri uri = null;
					try
					{
						uri = new Uri(itemUrl);
					}
					catch (UriFormatException)
					{
						flag = true;
					}
					if (flag || (uri != null && string.IsNullOrEmpty(uri.Scheme)))
					{
						if (bDecodedItemUrl && !SPKillSwitch.IsActivated(SPWOPIHost.UseDecodedUrrlKillSwitchId, "9/30/2016", "SPUtility.UseDecodedUrrlKillSwitchId") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
						{
							spresourcePath = web.GetServerRelativeUrlFromUrl(SPResourcePath.FromDecodedUrl(itemUrl), true, false);
						}
						else
						{
							spresourcePath = SPResourcePath.FromNonCanonicalUrl(web.GetServerRelativeUrlFromUrl(itemUrl));
						}
					}
					else
					{
						int num = itemUrl.IndexOf("?Web=1", StringComparison.OrdinalIgnoreCase);
						if (num != -1)
						{
							if (bDecodedItemUrl && !SPKillSwitch.IsActivated(SPWOPIHost.UseDecodedUrrlKillSwitchId, "9/30/2016", "SPUtility.UseDecodedUrrlKillSwitchId"))
							{
								spresourcePath = SPResourcePath.FromDecodedUrl(itemUrl.Substring(0, num));
							}
							else
							{
								spresourcePath = SPResourcePath.FromNonCanonicalUrl(itemUrl.Substring(0, num));
							}
						}
					}
				}
			}
			IL_014D:
			if (bDecodedItemUrl && !SPKillSwitch.IsActivated(SPWOPIHost.UseDecodedUrrlKillSwitchId, "9/30/2016", "SPUtility.UseDecodedUrrlKillSwitchId"))
			{
				if (itemUrl.Contains("%"))
				{
					ULS.SendTraceTag(20279829U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "DecodedUrl unexpected contains % char for itemUrl " + itemUrl);
				}
				if (!(spresourcePath != null))
				{
					return SPResourcePath.FromDecodedUrl(itemUrl);
				}
				return spresourcePath;
			}
			else
			{
				if (!(spresourcePath != null))
				{
					return SPResourcePath.FromNonCanonicalUrl(itemUrl);
				}
				return spresourcePath;
			}
		}

		// Token: 0x06014E92 RID: 85650 RVA: 0x0080E8B8 File Offset: 0x0080CAB8
		internal static string UnifiedAppTreatment(string ext, string progId, string app, SPFile spFile)
		{
			if ((string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId) && string.IsNullOrEmpty(app)) || spFile == null)
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(app))
			{
				app = SPWOPIHost.GetAppName(ext, progId);
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.AppNameCheckKillSwitch, "04/30/2018", "killswitch for Application Name check."))
			{
				if (string.IsNullOrEmpty(app) || (string.Compare(app, "Word", true) != 0 && string.Compare(app, "ms-word", true) != 0))
				{
					return string.Empty;
				}
			}
			else if (string.IsNullOrEmpty(app) || string.Compare(app, "Word", true) != 0)
			{
				return string.Empty;
			}
			string text = ((spFile.Web != null && spFile.Web.CurrentUser != null && spFile.Web.CurrentUser.UserId != null) ? spFile.Web.CurrentUser.UserId.NameId : "");
			if (string.IsNullOrEmpty(text) || SPWOPIHost.IsDocAspxForWordEnabled || !SPWOPIHost.IsDefaultToDocAspxForWordEnabled)
			{
				return string.Empty;
			}
			bool flag = (text + "UnifiedAppWordExperiment").GetHashCode() % 2 == 0;
			if (flag)
			{
				return "Treatment";
			}
			return "Control";
		}

		// Token: 0x06014E93 RID: 85651 RVA: 0x0080E9D8 File Offset: 0x0080CBD8
		internal static string GetUnifiedAppAAExperiment(string ext, string progId, string app)
		{
			if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId) && string.IsNullOrEmpty(app))
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(app))
			{
				app = SPWOPIHost.GetAppName(ext, progId);
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.AppNameCheckKillSwitch, "04/30/2018", "killswitch for Application Name check."))
			{
				if (string.IsNullOrEmpty(app) || (string.Compare(app, "Word", true) != 0 && string.Compare(app, "ms-word", true) != 0))
				{
					return string.Empty;
				}
			}
			else if (string.IsNullOrEmpty(app) || string.Compare(app, "Word", true) != 0)
			{
				return string.Empty;
			}
			if (SPWOPIHost.IsDocAspxForWordEnabled || !SPWOPIHost.IsDefaultToDocAspxForWordEnabled)
			{
				return string.Empty;
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.ABExprimentKillSwitch, "03/30/2018", "killswitch for AA test or AB test when activated."))
			{
				return "WordMode_AA";
			}
			return "WordMode_AB";
		}

		// Token: 0x06014E94 RID: 85652 RVA: 0x0080EAA8 File Offset: 0x0080CCA8
		internal static bool GetDocWebAppUrl(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiBootstrapperUrl, out string ext, out string progId, out string appName, out string errorMessageToDisplay, out string redirectUrl)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWopiDocWebAppUrl()", TaggingUtilities.ReserveTag(22413893U), TaggingUtilities.ReserveTag(22413894U), TaggingUtilities.ReserveTag(22413895U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413896U), "SPWeb was null.", null);
						throw new ArgumentNullException("web");
					}
					wopiAppUrl = string.Empty;
					wopiFavIconUrl = string.Empty;
					wopiBootstrapperUrl = string.Empty;
					ext = string.Empty;
					progId = string.Empty;
					errorMessageToDisplay = string.Empty;
					redirectUrl = string.Empty;
					appName = string.Empty;
					SPFile spfile = spPrimeObject as SPFile;
					SPFolder spfolder = spPrimeObject as SPFolder;
					if (spfile == null && spfolder == null)
					{
						ULS.SendTraceTag(22413897U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetDocWebAppUrl: file and folder cannot be both null. [Action: {0}, Url {1}]", new object[]
						{
							requestedAction,
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
						});
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413898U), "SPFile and SPFolder object was null.", null);
						flag = false;
					}
					else
					{
						if (spfile != null)
						{
							ext = Path.GetExtension(spfile.Name);
						}
						else
						{
							progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(spfolder) ? "OneNote.Notebook" : spfolder.ProgID);
							if (requestedAction == SPWOPIAction.LegacyWebService || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "FixProgId"))
							{
								SPWOPIHost.FixUpProgId(ref progId, requestedAction);
							}
						}
						SPWOPIHost.AdjustSPWOPIActionIfNeeded(httpContext, web, spfile, spfolder, ext, progId, ref requestedAction);
						if (!SPWOPIHost.ShouldProcessWopiTarget(httpContext, web, spfile, spfolder, requestedAction, out errorMessageToDisplay, out redirectUrl))
						{
							if (string.IsNullOrEmpty(redirectUrl))
							{
								SPReliabilityMonitorBase.WriteStartTag(22413900U, "Number of times ShouldProcessWopiTarget() returns false, but doesn't need a redirect.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413901U), "ShouldProcessWopiTarget() failed, but didn't have a redirect URL. [Filename: " + ((spfile != null) ? spfile.Name : "") + ", Folder: " + ((spfolder != null) ? spfolder.Name : ""), null);
							}
							else
							{
								SPReliabilityMonitorBase.WriteStartTag(22413902U, "Number of times WOPI needs to redirect due to ShouldProcessWopiTarget() function.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.Success(null);
							}
							flag = false;
						}
						else if (SPWOPIHost.ShouldRedirectToUniqueId(httpContext, spfile, spfolder, out redirectUrl, null))
						{
							if (string.IsNullOrEmpty(redirectUrl))
							{
								SPReliabilityMonitorBase.WriteStartTag(22413903U, "Number of times ShouldRedirectToUniqueId() returns false, but doesn't need a redirect.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413904U), "ShouldRedirectToUniqueId() failed, but didn't have a redirect URL. [Filename: " + ((spfile != null) ? spfile.Name : "") + ", Folder: " + ((spfolder != null) ? spfolder.Name : ""), null);
							}
							else
							{
								SPReliabilityMonitorBase.WriteStartTag(22413905U, "Number of times WOPI needs to redirect due to ShouldRedirectToUniqueId() function.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.Success(null);
							}
							flag = false;
						}
						else
						{
							WopiAction wopiAction = SPWOPIHost.GetWopiAction(ext, progId, requestedAction, WopiAction.View);
							if (SPWOPIHost.AdjustWopiTargetIfNeeded(web, ref spfile, ref spfolder, ext, wopiAction))
							{
								ext = string.Empty;
								progId = string.Empty;
								if (spfile != null)
								{
									ext = Path.GetExtension(spfile.Name);
								}
								else
								{
									if (spfolder == null)
									{
										ULS.SendTraceTag(22413907U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWopiDoc: file and folder are both null after adjusting target. [Action: {0}, Url {1}]", new object[]
										{
											wopiAction,
											SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
										});
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413908U), string.Concat(new object[]
										{
											"SPFile or SPFolder are both null after adjusting the WOPI target. [Action: ",
											wopiAction,
											", URL: ",
											SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
										}), null);
										return false;
									}
									progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(spfolder) ? "OneNote.Notebook" : spfolder.ProgID);
									SPWOPIHost.FixUpProgId(ref progId, requestedAction);
								}
							}
							SPBasePermissions spbasePermissions;
							if (spfile != null)
							{
								try
								{
									spbasePermissions = spfile.EffectiveRawPermissions;
									goto IL_047A;
								}
								catch (Exception ex)
								{
									if (ex is ThreadAbortException)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413909U), "SPFile.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex.ToString() + "]", null);
									}
									else
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22413910U), "SPFile.EffectiveRawPermissions threw an exception. [Exception: " + ex.ToString() + "]", null);
									}
									throw;
								}
							}
							try
							{
								spbasePermissions = spfolder.EffectiveRawPermissions;
							}
							catch (Exception ex2)
							{
								if (ex2 is ThreadAbortException)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413911U), "SPFolder.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex2.ToString() + "]", null);
								}
								else
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22413912U), "SPFolder.EffectiveRawPermissions threw an exception. [Exception: " + ex2.ToString() + "]", null);
								}
								throw;
							}
							IL_047A:
							if (!SPWOPIHost.PermsValidForRead(spbasePermissions))
							{
								ULS.SendTraceTag(22413913U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetDocWebAppUrl: no read permission, so handle UnauthorizedAccessException");
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413914U), "No read permissions. Redirecting to Access Denied page.", null);
								SPUtility.HandleAccessDenied(httpContext, false);
								flag = false;
							}
							else
							{
								SPWOPIHost.GetWebAppUrlSimple(httpContext, web, ref requestedAction, spSettings, ext, progId, out wopiAppUrl, out wopiFavIconUrl, out wopiBootstrapperUrl, out appName, out errorMessageToDisplay);
								spreliabilityMonitor.Success(null);
								flag = true;
							}
						}
					}
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06014E95 RID: 85653 RVA: 0x0080F018 File Offset: 0x0080D218
		internal static void AddEmbedPageInfoToSessionContext(HttpContext httpContext, WopiUrlData wopiData, string webUrl)
		{
			string text = httpContext.Request.Params["EmbeddingPageOrigin"];
			string text2 = httpContext.Request.Params["EmbeddingPageSessionInfo"];
			if (SPWOPIHost.IsValidEmbeddingPageOriginAndSessionInfo(text, text2, webUrl))
			{
				SPWOPIHostUtility.AppendToSessionContext(wopiData, "EmbeddingPageOrigin", text);
				SPWOPIHostUtility.AppendToSessionContext(wopiData, "EmbeddingPageSessionInfo", text2);
			}
		}

		// Token: 0x06014E96 RID: 85654 RVA: 0x0080F074 File Offset: 0x0080D274
		internal static bool GetWebAppUrlSimple(HttpContext httpContext, SPWeb web, ref SPWOPIAction requestedAction, SPRegionalSettings spRegionalSettings, string ext, string progId, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiBootstrapperUrl, out string appName, out string errorMessageToDisplay)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWebAppUrlSimple()", TaggingUtilities.ReserveTag(22913425U), TaggingUtilities.ReserveTag(22913426U), TaggingUtilities.ReserveTag(22913427U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913428U), "SPWeb was null.", null);
						throw new ArgumentNullException("web");
					}
					if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913429U), "ext and progId were null.", null);
						throw new ArgumentNullException("extension and progId");
					}
					wopiAppUrl = string.Empty;
					wopiFavIconUrl = string.Empty;
					wopiBootstrapperUrl = string.Empty;
					errorMessageToDisplay = string.Empty;
					appName = string.Empty;
					WopiAction wopiAction = SPWOPIHost.GetWopiAction(ext, progId, requestedAction, WopiAction.View);
					SPUtility.SetThreadCulture(web);
					int num = SPWOPIHost.FetchUILcid(web);
					int num2 = num;
					if (spRegionalSettings != null)
					{
						num2 = (int)spRegionalSettings.LocaleId;
					}
					WopiUrlData wopiUrlData = new WopiUrlData();
					wopiUrlData.UiCulture = SPWOPIHost.CultureStringFromLCID(num);
					wopiUrlData.DataCulture = SPWOPIHost.CultureStringFromLCID(num2);
					wopiUrlData.Extension = ext;
					wopiUrlData.ProgId = progId;
					wopiUrlData.Zone = SPWOPIHost.GetWOPIZone();
					wopiUrlData.Action = wopiAction;
					wopiUrlData.SessionContext = SPWOPIHost.GetSessionContext(httpContext, web.Site);
					SPWOPIHost.AddTurnInParam(httpContext, wopiUrlData);
					SPWOPIHost.AddEmbedPageInfoToSessionContext(httpContext, wopiUrlData, web.Url);
					if (httpContext != null)
					{
						wopiUrlData.WacDataList = WopiOM.ParseWacDataList(httpContext.Request.QueryString, false);
						if (!string.IsNullOrEmpty(wopiUrlData.WacDataList["wdAppCrid"]))
						{
							ULS.SendTraceWithCallStackTag(22913430U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Partner App correlationId: {0}", new object[] { wopiUrlData.WacDataList["wdAppCrid"] });
						}
						if (!SPKillSwitch.IsActivated(SPWOPIHost.QueryStringUpdateKillSwitch, "10/24/2017", "Add new queryStrings to host request url") && httpContext.Request != null)
						{
							wopiUrlData.ActivityNavId = SPRequestParameterUtility.TryGetValue<string>(httpContext.Request, "nav");
						}
					}
					ActionEntry actionEntry;
					wopiAppUrl = WopiOM.GenerateWacUrl(SPWOPIHost.DiscoveryActionEntries, wopiUrlData, out actionEntry, false);
					if (string.IsNullOrEmpty(wopiAppUrl) || actionEntry == null)
					{
						ULS.SendTraceWithCallStackTag(22413916U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWebAppUrlSimple Early - GenerateWacUrl failed to produce a URL/actionEntry for ext: {0} progId: {1} action: {2}", new object[]
						{
							ext,
							progId,
							wopiUrlData.Action.ToString()
						});
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22913431U), "GenerateWacUrl() failed to generate a URL or action entry.", null);
						flag = false;
					}
					else
					{
						bool flag2 = web.Site.CompatibilityLevel >= 15;
						if (flag2)
						{
							wopiAppUrl = string.Format(CultureInfo.InvariantCulture, SPWOPIHost.s_wopiAppUrlFormatString, new object[] { wopiAppUrl, "wdEnableRoaming", "1" });
						}
						wopiAppUrl = SPWOPIHost.AddWopiAppUrlQueryString(httpContext, web, wopiAppUrl);
						wopiFavIconUrl = actionEntry.FavIconUrl;
						wopiBootstrapperUrl = actionEntry.BootstrapperUrl;
						appName = actionEntry.App;
						spreliabilityMonitor.Success(null);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06014E97 RID: 85655 RVA: 0x0080F3B4 File Offset: 0x0080D5B4
		private static string AddWopiAppUrlQueryString(HttpContext httpContext, SPWeb web, string wopiAppUrl)
		{
			if (SPKillSwitch.IsActivated(SPWOPIHost.ReturnFirstReleaseSwitchId, "05/10/2017", "Return FirstRelease"))
			{
				return wopiAppUrl;
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WACFirstReleaseTracking))
			{
				wopiAppUrl = string.Format(CultureInfo.InvariantCulture, SPWOPIHost.s_wopiAppUrlFormatString, new object[] { wopiAppUrl, "wdFR", "1" });
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.AddMsccQueryStrKillSwitchId, "08/18/2017", "Add cookie complience parm mscc=? to WAC"))
			{
				string text = "1";
				if (SPWOPIHost.IsShareByLinkGuestUser(web) || SPWOPIHost.IsEmailAuthenticationGuestUser(web))
				{
					text = "0";
				}
				wopiAppUrl = string.Format(CultureInfo.InvariantCulture, SPWOPIHost.s_wopiAppUrlFormatString, new object[] { wopiAppUrl, "mscc", text });
			}
			if (web.WebTemplateId == 21)
			{
				wopiAppUrl = string.Format(CultureInfo.InvariantCulture, SPWOPIHost.s_wopiAppUrlFormatString, new object[] { wopiAppUrl, "wdODB", "1" });
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.AddHidKillSwitch, "04/02/2018", "Add host session id to wac url."))
			{
				wopiAppUrl = string.Format(CultureInfo.InvariantCulture, SPWOPIHost.s_wopiAppUrlFormatString, new object[]
				{
					wopiAppUrl,
					"hid",
					ULS.CorrelationGet()
				});
			}
			return wopiAppUrl;
		}

		// Token: 0x06014E98 RID: 85656 RVA: 0x0080F500 File Offset: 0x0080D700
		private static void AddTurnInParam(HttpContext httpContext, WopiUrlData wopiData)
		{
			if (SPKillSwitch.IsActivated(SPWOPIHost.ReturnFirstReleaseSwitchId, "05/10/2017", "Return FirstRelease"))
			{
				return;
			}
			string text = httpContext.Request.Params["TurnIn"];
			if (!string.IsNullOrEmpty(text))
			{
				SPWOPIHostUtility.AppendToSessionContext(wopiData, "TurnIn", text);
			}
		}

		// Token: 0x06014E99 RID: 85657 RVA: 0x0080F550 File Offset: 0x0080D750
		internal static bool GetDocTarget(HttpContext httpContext, SPWeb web, string ext, string progId, ref object spPrimeObject, string restriction, string substituteAccessToken, long substituteAccessTokenTtl, out string wopiTargetSrcUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWopiDocTarget()", TaggingUtilities.ReserveTag(22413919U), TaggingUtilities.ReserveTag(22413920U), TaggingUtilities.ReserveTag(22413921U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413922U), "SPWeb was null.", null);
						throw new ArgumentNullException("web");
					}
					wopiAccessToken = string.Empty;
					wopiAccessTokenTtl = 0L;
					errorMessageToDisplay = string.Empty;
					wopiTargetSrcUrl = string.Empty;
					SPFile spfile = spPrimeObject as SPFile;
					SPFolder spfolder = spPrimeObject as SPFolder;
					if (spfile == null && spfolder == null)
					{
						ULS.SendTraceTag(22413923U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetDocTarget: file and folder cannot be both null. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413952U), "SPFile and SPFolder object was null.", null);
						flag = false;
					}
					else
					{
						if (spfile != null)
						{
							wopiTargetSrcUrl = SPWOPIHost.GetWOPISrc(spfile);
						}
						else
						{
							wopiTargetSrcUrl = SPWOPIHost.GetWOPISrc(spfolder);
						}
						bool flag2 = spfolder != null;
						string text = (flag2 ? SPFileUrlRedirectManager.Local.GetProofKeyIdForFolder(progId) : SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(ext)));
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceWithCallStackTag(22413953U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetDocTarget Early - Could not find ProofKeyId for {0} with {1} '{2}'", new object[]
							{
								flag2 ? ("folder " + spfolder.Name) : ("file " + spfile.Name),
								flag2 ? "progId" : "extension",
								flag2 ? progId : WopiOM.FixupExtension(ext)
							});
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22413954U), "proofKeyId is null or empty.", null);
							flag = false;
						}
						else
						{
							if (spfile != null)
							{
								if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && !string.IsNullOrEmpty(substituteAccessToken))
								{
									wopiAccessToken = substituteAccessToken;
									wopiAccessTokenTtl = substituteAccessTokenTtl;
								}
								else
								{
									wopiAccessToken = SPWOPIHost.GetAccessToken(spfile, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
								}
							}
							else
							{
								wopiAccessToken = SPWOPIHost.GetAccessToken(spfolder, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
							}
							spreliabilityMonitor.Success(null);
							flag = true;
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06014E9A RID: 85658 RVA: 0x0080F7B0 File Offset: 0x0080D9B0
		internal static bool GetWopiTarget(HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, string itemUrl = null, SPWeb elevatedWeb = null)
		{
			Guid guid;
			int num;
			string text;
			return SPWOPIHost.GetWopiTarget(httpContext, out web, out fileOrFolderObject, out spSettings, out guid, out num, out text, itemUrl, elevatedWeb);
		}

		// Token: 0x06014E9B RID: 85659 RVA: 0x0080F7D0 File Offset: 0x0080D9D0
		internal static bool GetWopiTarget(HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, out Guid listGuid, out int listItemId, out string errorMsgToDisplay, string itemUrl = null, SPWeb elevatedWeb = null)
		{
			bool flag5;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWopiTarget()", TaggingUtilities.ReserveTag(5636571U), TaggingUtilities.ReserveTag(5636572U), TaggingUtilities.ReserveTag(5636573U), SPLogType.Engagement, null))
			{
				listGuid = Guid.Empty;
				listItemId = 0;
				errorMsgToDisplay = null;
				try
				{
					web = null;
					fileOrFolderObject = null;
					SPWeb spweb = elevatedWeb ?? SPContext.GetContext(httpContext).Web;
					spSettings = spweb.RegionalSettings;
					bool flag = false;
					if (string.IsNullOrEmpty(itemUrl))
					{
						itemUrl = httpContext.Request.Params["sourcedoc"];
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash))
						{
							flag = true;
						}
					}
					if (string.IsNullOrEmpty(itemUrl))
					{
						bool flag2 = false;
						Guid guid;
						Guid guid2;
						Guid guid3;
						Guid guid4;
						if (!SPWOPIHost.TryParseFileRep(httpContext.Request.Params["d"], out guid, out guid2, out guid3, out guid4, out flag2))
						{
							ULS.ShipAssertTag(1643917U, ULSCat.msoulscat_WSS_WOPI, spweb.ID.Equals(guid2), string.Format(CultureInfo.InvariantCulture, "Failed to parse file representation {0}. Current site: {1}", new object[]
							{
								httpContext.Request.Params["d"],
								spweb.Url
							}), new object[0]);
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636574U), "TryParseFileRep() failed. [Representation: " + httpContext.Request.Params["d"] + "]", null);
							return false;
						}
						if (flag2)
						{
							SPFolder spfolder = spweb.GetFolder(guid4);
							fileOrFolderObject = spfolder;
						}
						else
						{
							SPFile spfile = spweb.GetFile(guid3);
							fileOrFolderObject = spfile;
						}
					}
					else
					{
						bool flag3 = true;
						bool flag4 = !SPKillSwitch.IsActivated(SPWOPIHost.UseItemPathKillSwitchId, "09/30/2016", "Use ItemPath");
						SPResourcePath spresourcePath = null;
						if (flag4)
						{
							spresourcePath = SPWOPIHost.ProcessItemUrl(spweb, itemUrl, flag);
						}
						else
						{
							itemUrl = SPResourcePath.GetDecodedUrlOrDefault(SPWOPIHost.ProcessItemUrl(spweb, itemUrl, flag));
						}
						if (flag3)
						{
							try
							{
								listGuid = SPRequestParameterUtility.TryGetValue<Guid>(HttpContext.Current.Request, "ListId");
								listItemId = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "ListItemId");
							}
							catch (Exception)
							{
								ULS.SendTraceTag(20018385U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWopiTarget: QueryString for ListId and ListItemId are bad, url = " + HttpContext.Current.Request.RawUrl);
							}
							if (listGuid == Guid.Empty || listItemId <= 0)
							{
								flag3 = false;
							}
						}
						if (flag3 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "IsList") && ((!SPResourcePath.IsNullOrEmpty(spresourcePath) && flag4) || (!string.IsNullOrEmpty(itemUrl) && !flag4)))
						{
							SPFile spfile2;
							if (flag4)
							{
								spfile2 = spweb.GetFile(spresourcePath);
							}
							else
							{
								spfile2 = spweb.GetFile(itemUrl);
							}
							if (spfile2 != null && spfile2.Exists)
							{
								fileOrFolderObject = spfile2;
							}
						}
						else if (flag3 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "IsFolder") && ((!SPResourcePath.IsNullOrEmpty(spresourcePath) && flag4) || (!string.IsNullOrEmpty(itemUrl) && !flag4)))
						{
							SPFolder spfolder2;
							if (flag4)
							{
								spfolder2 = spweb.GetFolder(spresourcePath);
							}
							else
							{
								spfolder2 = spweb.GetFolder(itemUrl);
							}
							if (spfolder2 != null && spfolder2.Exists)
							{
								fileOrFolderObject = spfolder2;
							}
						}
						if (fileOrFolderObject == null)
						{
							spweb.IsWOPIFrameRequest = true;
							if (flag4)
							{
								fileOrFolderObject = spweb.GetFileOrFolderObjectEx(spresourcePath, out listGuid, out listItemId);
							}
							else
							{
								fileOrFolderObject = spweb.GetFileOrFolderObjectEx(itemUrl, out listGuid, out listItemId);
							}
						}
						SPFile spfile = fileOrFolderObject as SPFile;
						SPFolder spfolder = fileOrFolderObject as SPFolder;
						if (spfile == null && spfolder == null)
						{
							ULS.SendTraceTag(2393986U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWopiTarget: file and folder cannot be both empty.");
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636575U), "SPFile and SPFolder object cannot both be null.", null);
							return false;
						}
						if (spfile != null)
						{
							web = spfile.Web;
						}
						else
						{
							web = spfolder.ParentWeb;
						}
					}
					spreliabilityMonitor.Success(null);
					flag5 = true;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return flag5;
		}

		// Token: 0x06014E9C RID: 85660 RVA: 0x0080FBF4 File Offset: 0x0080DDF4
		internal static bool GetWopiTargetInfo(SPSharingLinkHandler shareByLinkHandler, HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, out string errorMsgToDisplay, SPWeb targetWeb = null)
		{
			Guid guid;
			int num;
			return SPWOPIHost.GetWopiTargetInfo(shareByLinkHandler, httpContext, out web, out fileOrFolderObject, out spSettings, out errorMsgToDisplay, out guid, out num, targetWeb, false);
		}

		// Token: 0x06014E9D RID: 85661 RVA: 0x0080FC18 File Offset: 0x0080DE18
		internal static bool GetWopiTargetInfo(SPSharingLinkHandler shareByLinkHandler, HttpContext httpContext, out SPWeb web, out object fileOrFolderObject, out SPRegionalSettings spSettings, out string errorMsgToDisplay, out Guid listGuid, out int listItemId, SPWeb targetWeb = null, bool bHasFixProgIdQueryString = false)
		{
			listGuid = Guid.Empty;
			listItemId = 0;
			web = null;
			fileOrFolderObject = null;
			spSettings = null;
			errorMsgToDisplay = string.Empty;
			if (shareByLinkHandler == null || !shareByLinkHandler.IsShareByLinkRequest)
			{
				return SPWOPIHost.GetWopiTarget(httpContext, out web, out fileOrFolderObject, out spSettings, out listGuid, out listItemId, out errorMsgToDisplay, null, targetWeb);
			}
			if (!shareByLinkHandler.IsWOPISupported && !bHasFixProgIdQueryString)
			{
				throw new InvalidOperationException();
			}
			web = shareByLinkHandler.WebAsUser;
			fileOrFolderObject = shareByLinkHandler.FileOrFolderObjectAsUser;
			return true;
		}

		// Token: 0x06014E9E RID: 85662 RVA: 0x0080FC8C File Offset: 0x0080DE8C
		private static bool ShouldRedirectToUniqueId(HttpContext httpContext, SPFile file, SPFolder folder, out string redirectUrl, string baseUrl = null)
		{
			redirectUrl = string.Empty;
			if (httpContext == null)
			{
				return false;
			}
			string text = httpContext.Request.Params["sourcedoc"];
			if (string.IsNullOrEmpty(text) || SPWOPIHost.IsUniqueIdRedirectSuppressed())
			{
				return false;
			}
			if (text.Length > 0 && text.Substring(0, 1) == "{")
			{
				return false;
			}
			if (file == null && folder == null)
			{
				return false;
			}
			Guid guid;
			SPWeb spweb;
			if (file != null)
			{
				guid = file.UniqueId;
				spweb = file.Web;
			}
			else
			{
				guid = folder.UniqueId;
				spweb = folder.ParentWeb;
			}
			redirectUrl = httpContext.Request.Path;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("?");
			foreach (object obj in httpContext.Request.QueryString.Keys)
			{
				string text2 = (string)obj;
				if (text2 == "sourcedoc")
				{
					stringBuilder.Append(text2);
					stringBuilder.Append("=");
					stringBuilder.Append(guid.ToString("B"));
				}
				else
				{
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2, httpContext.Request.Params[text2]));
				}
				stringBuilder.Append("&");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			if (baseUrl == null)
			{
				redirectUrl = SPUrlUtility.CombineUrl(spweb.ServerRelativeUrl, redirectUrl);
			}
			else
			{
				redirectUrl = SPUrlUtility.CombineUrl(baseUrl, redirectUrl);
			}
			redirectUrl += stringBuilder.ToString();
			return true;
		}

		// Token: 0x06014E9F RID: 85663 RVA: 0x0080FE30 File Offset: 0x0080E030
		private static bool ShouldProcessWopiTarget(HttpContext httpContext, SPWeb web, SPFile file, SPFolder folder, SPWOPIAction spWopiAction, out string errorMessageToDisplay, out string redirectUrl)
		{
			errorMessageToDisplay = string.Empty;
			redirectUrl = string.Empty;
			if (file == null && folder == null)
			{
				ULS.SendTraceTag(2393987U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "ShouldProcessWopiTarget: file and folder cannot both be null.");
				return false;
			}
			if (file != null && folder != null)
			{
				ULS.SendTraceTag(2393988U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ShouldProcessWopiTarget: file and folder cannot both be set.");
				return false;
			}
			bool flag = ((file != null) ? (!SPWOPIHost.IsWOPIEnabled(file, spWopiAction)) : (!SPWOPIHost.IsWOPIEnabled(folder.DocumentLibrary, spWopiAction)));
			if (flag)
			{
				ULS.SendTraceTag(2369376U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ShouldProcessWopiTarget: WOPI is not enabled for the file or list.");
				if (spWopiAction == SPWOPIAction.EmbedView || spWopiAction == SPWOPIAction.InteractivePreview || web.CurrentUser == null || web.CurrentUser.IsShareByLinkGuestUser)
				{
					ULS.SendTraceTag(2393989U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ShouldProcessWopiTarget: WOPI is disable and will fail.");
				}
				else
				{
					if (file != null)
					{
						bool flag2 = false;
						web.Request.IsAttachment(file.ServerRelativeUrl, out flag2);
						redirectUrl = SPWOPIHost.GetHomeUrlForFile(file, flag2);
					}
					else
					{
						redirectUrl = SPWOPIHost.GetHomeUrlForFolder(folder, flag);
					}
					ULS.SendTraceTag(2430026U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ShouldProcessWopiTarget: WOPI is disabled and the request will be redirected to home url.");
				}
				return false;
			}
			if (file != null && SPWOPIHost.IsFileBlocked(httpContext, file))
			{
				ULS.SendTraceTag(2393990U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ShouldProcessWopiTarget: file type is blocked. [filename: {0}]", new object[] { file.Name });
				return false;
			}
			return true;
		}

		// Token: 0x06014EA0 RID: 85664 RVA: 0x0080FF7C File Offset: 0x0080E17C
		private static bool AdjustWopiTargetIfNeeded(SPWeb web, ref SPFile file, ref SPFolder folder, string ext, WopiAction wopiAction)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(ext) && file != null)
			{
				ActionEntry actionEntryForDocType = WopiOM.GetActionEntryForDocType(SPWOPIHost.DiscoveryActionEntries, SPWOPIHost.GetWOPIZone(), wopiAction, ext, string.Empty);
				if (actionEntryForDocType != null && actionEntryForDocType.UseParent)
				{
					if (file.ParentFolder == null)
					{
						ULS.SendTraceTag(2393991U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "TryAdjustWopiTarget: discovery data said to use parent folder, but parent folder is null. [Action: {0}, Url: {1}]", new object[]
						{
							wopiAction,
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
						});
						return flag;
					}
					bool flag2 = false;
					web.Request.IsAttachment(file.ServerRelativeUrl, out flag2);
					if (flag2)
					{
						ULS.SendTraceTag(2393992U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Monitorable, "TryAdjustWopiTarget: discovery data said to use parent folder, but we cannot do it for attachment files. [Action: {0}, Url: {1}]", new object[]
						{
							wopiAction,
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
						});
						return flag;
					}
					folder = file.ParentFolder;
					file = null;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06014EA1 RID: 85665 RVA: 0x0081006C File Offset: 0x0080E26C
		private static bool AdjustSPWOPIActionIfNeeded(HttpContext httpContext, SPWeb web, SPFile file, SPFolder folder, string ext, string progId, ref SPWOPIAction requestedAction)
		{
			bool flag = false;
			if (file == null && folder == null)
			{
				ULS.SendTraceTag(19761238U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AdjustSPWOPIActionIfNeeded: file and folder are both null. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
				return flag;
			}
			if (file != null && folder != null)
			{
				ULS.SendTraceTag(19761239U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "AdjustSPWOPIActionIfNeeded: file and folder are both set. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
			}
			if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
			{
				ULS.SendTraceTag(19761240U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "AdjustSPWOPIActionIfNeeded: extension and prog id are both empty. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
				return flag;
			}
			string appName = SPWOPIHost.GetAppName(ext, progId);
			bool flag2;
			bool flag3;
			if (!SPKillSwitch.IsActivated(SPWOPIHost.AppNameCheckKillSwitch, "04/30/2018", "killswitch for Application Name check."))
			{
				flag2 = SPWOPIHost.UnifiedAppTreatment(ext, progId, appName, file) == "Treatment";
				flag3 = SPWOPIHost.GetUnifiedAppAAExperiment(ext, progId, appName) == "WordMode_AB";
			}
			else
			{
				flag2 = SPWOPIHost.UnifiedAppTreatment(ext, progId, null, file) == "Treatment";
				flag3 = SPWOPIHost.GetUnifiedAppAAExperiment(ext, progId, null) == "WordMode_AB";
			}
			if (SPWOPIHost.IsDocAspxRequest(httpContext) && requestedAction == SPWOPIAction.Default && SPWOPIHost.IsUnifiedAppUpsell(ext, progId, appName, flag2 && flag3) && string.Compare(appName, "ms-excel", true) != 0 && string.Compare(appName, "ms-visio", true) != 0)
			{
				requestedAction = SPWOPIAction.Edit;
			}
			if (!SPWOPIHost.IsWOPIEnabled(ext, progId, requestedAction, false))
			{
				requestedAction = SPWOPIAction.View;
				return true;
			}
			bool flag4 = false;
			SPBasePermissions spbasePermissions;
			if (file != null)
			{
				spbasePermissions = SPWOPIHostUtility.ApplyPolicyToEffectiveRawPermissions(file.EffectiveRawPermissions, out flag4, web.Site);
			}
			else
			{
				spbasePermissions = SPWOPIHostUtility.ApplyPolicyToEffectiveRawPermissions(folder.EffectiveRawPermissions, out flag4, web.Site);
			}
			bool flag5 = SPWOPIHost.PermsValidForWrite(spbasePermissions);
			bool flag6 = web.Site.ReadOnly || !flag5;
			bool flag7 = ((file != null) ? file.IsIRMed : folder.DocumentLibrary.IrmEnabled);
			if (flag6 || flag7)
			{
				switch (requestedAction)
				{
				case SPWOPIAction.View:
				case SPWOPIAction.ImagePreview:
				case SPWOPIAction.EmbedView:
				case SPWOPIAction.MobileView:
					goto IL_0326;
				case SPWOPIAction.Edit:
				case SPWOPIAction.EditNew:
				{
					SPWOPIAction spwopiaction = requestedAction;
					requestedAction = SPWOPIAction.View;
					flag = true;
					ULS.SendTraceTag(19761241U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustSPWOPIActionIfNeeded: Change action from {0} to {1} because of read-only. [site read-only: {2}, user write permission: {3}, IrmEnabled {4}, Url {5} ]", new object[]
					{
						spwopiaction,
						requestedAction,
						web.Site.ReadOnly,
						flag5,
						flag7,
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
					});
					goto IL_0326;
				}
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenViewOnlyEditModeSwitchForBlockDownloadPolicy) && flag4)
				{
					ULS.SendTraceTag(24949710U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustSPWOPIActionIfNeeded: Changing action from '{0}' to 'View' due to the currently enforced policy. Url: '{1}'.", new object[]
					{
						requestedAction,
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
					});
					requestedAction = SPWOPIAction.View;
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(19761242U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustSPWOPIActionIfNeeded: Do not know how to handle non-view action when site collection is read-only or IrmEnabled. [Action: {0}, Url {1}]", new object[]
					{
						requestedAction,
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
					});
				}
			}
			IL_0326:
			if (requestedAction == SPWOPIAction.View && SPMobileUtility.IsMobilePageRequest(httpContext, httpContext.Request.Browser) && SPWOPIHost.IsWOPIEnabled(ext, progId, SPWOPIAction.MobileView, false))
			{
				requestedAction = SPWOPIAction.MobileView;
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014EA2 RID: 85666 RVA: 0x008103CC File Offset: 0x0080E5CC
		private static bool AdjustActionIfNeeded(HttpContext httpContext, SPWeb web, SPFile file, SPFolder folder, string ext, string progId, ref WopiAction requestedAction)
		{
			bool flag = false;
			if (file == null && folder == null)
			{
				ULS.SendTraceTag(2402130U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "TryAdjustAction: file and folder are both null. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
				return flag;
			}
			if (file != null && folder != null)
			{
				ULS.SendTraceTag(2402131U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "TryAdjustAction: file and folder are both set. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
			}
			if (string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
			{
				ULS.SendTraceTag(2393993U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "TryAdjustAction: extension and prog id are both empty. [Url {0}]", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
				return flag;
			}
			if (!SPWOPIHost.IsWOPIEnabled(ext, progId, requestedAction, false))
			{
				requestedAction = WopiAction.View;
				return true;
			}
			SPBasePermissions spbasePermissions;
			if (file != null)
			{
				spbasePermissions = file.EffectiveRawPermissions;
			}
			else
			{
				spbasePermissions = folder.EffectiveRawPermissions;
			}
			bool flag2 = SPWOPIHost.PermsValidForWrite(spbasePermissions);
			bool flag3 = web.Site.ReadOnly || !flag2;
			bool flag4 = ((file != null) ? file.IsIRMed : folder.DocumentLibrary.IrmEnabled);
			if (flag3 || flag4)
			{
				switch (requestedAction)
				{
				case WopiAction.View:
				case WopiAction.ImagePreview:
				case WopiAction.MobileView:
				case WopiAction.EmbedView:
					goto IL_01F5;
				case WopiAction.Edit:
				case WopiAction.EditNew:
				{
					WopiAction wopiAction = requestedAction;
					requestedAction = WopiAction.View;
					flag = true;
					ULS.SendTraceTag(2402132U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustActionIfNeeded: Change action from {0} to {1} because of read-only. [site read-only: {2}, user write permission: {3}, IrmEnabled {4}, Url {5} ]", new object[]
					{
						wopiAction,
						requestedAction,
						web.Site.ReadOnly,
						flag2,
						flag4,
						SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
					});
					goto IL_01F5;
				}
				}
				ULS.SendTraceTag(2212308U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AdjustActionIfNeeded: Do not know how to handle non-view action when site collection is read-only or IrmEnabled. [Action: {0}, Url {1}]", new object[]
				{
					requestedAction,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
				});
			}
			IL_01F5:
			if (requestedAction == WopiAction.View && SPMobileUtility.IsMobilePageRequest(httpContext, httpContext.Request.Browser) && SPWOPIHost.IsWOPIEnabled(ext, progId, SPWOPIAction.MobileView, false))
			{
				requestedAction = WopiAction.MobileView;
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014EA3 RID: 85667 RVA: 0x008105FC File Offset: 0x0080E7FC
		private static int FetchUILcid(SPWeb spWeb)
		{
			int num = Thread.CurrentThread.CurrentUICulture.LCID;
			if (!SPKillSwitch.IsActivated(SPWOPIHost.ReturnLocaleKillSwitch, "09/02/2017", "Return server locale if possible for WAC"))
			{
				int num2;
				if (Utility.GetUICultureForMUIWeb(spWeb, out num2))
				{
					num = num2;
				}
			}
			else if (!SPKillSwitch.IsActivated(SPWOPIHost.ReturnENGBKillSwitch, "06/02/2017", "Return en-gb is possible for WAC") && Utility.IsUICultureForMUIWebENGB(spWeb))
			{
				num = Utility.ENGBLCID;
			}
			return num;
		}

		// Token: 0x06014EA4 RID: 85668 RVA: 0x00810664 File Offset: 0x0080E864
		internal static string GetWOPIPreloadTargetUrl(HttpContext httpContext, SPWeb web, SPWOPIAction requestedAction, SPRegionalSettings spSettings, string ext, string progId)
		{
			SPUtility.SetThreadCulture(web);
			int num = SPWOPIHost.FetchUILcid(web);
			int num2 = num;
			if (spSettings != null)
			{
				num2 = (int)spSettings.LocaleId;
			}
			WopiAction wopiAction = SPWOPIHost.GetWopiAction(ext, progId, requestedAction, WopiAction.View);
			WopiUrlData wopiUrlData = new WopiUrlData();
			wopiUrlData.Extension = ext;
			wopiUrlData.ProgId = progId;
			wopiUrlData.UiCulture = SPWOPIHost.CultureStringFromLCID(num);
			wopiUrlData.DataCulture = SPWOPIHost.CultureStringFromLCID(num2);
			wopiUrlData.Zone = SPWOPIHost.GetWOPIZone();
			wopiUrlData.Action = wopiAction;
			wopiUrlData.SessionContext = SPWOPIHost.GetSessionContext(httpContext, web.Site);
			ActionEntry actionEntry;
			string text = WopiOM.GenerateWacUrl(SPWOPIHost.DiscoveryActionEntries, wopiUrlData, out actionEntry, false);
			if (string.IsNullOrEmpty(text) || actionEntry == null)
			{
				ULS.SendTraceWithCallStackTag(19527768U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWOPIPreloadTargetUrl Early - GenerateWacUrl failed to produce a URL/actionEntry for {0}, {1}, {2}, {3}, {4} DiscoveryActionEntries: {5}", new object[]
				{
					wopiUrlData.Extension,
					wopiUrlData.ProgId,
					wopiUrlData.UiCulture,
					wopiUrlData.Zone.ToString(),
					wopiUrlData.Action,
					SPWOPIHost.DiscoveryActionEntries.Count
				});
				return string.Empty;
			}
			ULS.SendTraceWithCallStackTag(19527769U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Exiting GetWOPIPreloadTargetUrl success - to produce a URL/actionEntry: {0} '", new object[] { text });
			return text;
		}

		// Token: 0x06014EA5 RID: 85669 RVA: 0x008107A8 File Offset: 0x0080E9A8
		internal static bool GetWOPITargetInternal(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl)
		{
			string[] array;
			return SPWOPIHost.GetWOPITargetInternalEx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, null, 0L, out wopiAppUrl, out wopiFavIconUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out array, null);
		}

		// Token: 0x06014EA6 RID: 85670 RVA: 0x008107D4 File Offset: 0x0080E9D4
		internal static bool GetWOPITargetInternalExForEmbed(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, string baseUrl)
		{
			wopiAppUrl = string.Empty;
			wopiFavIconUrl = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			wopiAccessToken = string.Empty;
			wopiAccessTokenTtl = 0L;
			errorMessageToDisplay = string.Empty;
			redirectUrl = string.Empty;
			allowedOrigins = null;
			long num = 0L;
			SPFile spfile = spPrimeObject as SPFile;
			if (spfile == null)
			{
				ULS.SendTraceTag(16783449U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternal: file cannot be null. [Action: {0}, Url {1}]", new object[]
				{
					requestedAction,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
				});
				return false;
			}
			string appPlusUserTokenForWopi = SPWOPIHost.GetAppPlusUserTokenForWopi(spfile, false, SPWOPIAction.View, out num);
			if (string.IsNullOrWhiteSpace(appPlusUserTokenForWopi))
			{
				ULS.SendTraceTag(16783448U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternalExForNoAuthEmbed: Unable to get wopi token. [Action: {0}, Url {1}]", new object[]
				{
					requestedAction,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
				});
				return false;
			}
			return SPWOPIHost.GetWOPITargetInternalEx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, appPlusUserTokenForWopi, num, out wopiAppUrl, out wopiFavIconUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins, baseUrl);
		}

		// Token: 0x06014EA7 RID: 85671 RVA: 0x008108D4 File Offset: 0x0080EAD4
		internal static bool GetWOPITargetInternalExForGraph(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, string baseUrl)
		{
			wopiAppUrl = string.Empty;
			wopiFavIconUrl = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			wopiAccessToken = string.Empty;
			wopiAccessTokenTtl = 0L;
			errorMessageToDisplay = string.Empty;
			redirectUrl = string.Empty;
			allowedOrigins = null;
			SPFile spfile = spPrimeObject as SPFile;
			if (spfile == null)
			{
				ULS.SendTraceTag(17950020U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternal: file cannot be null. [Action: {0}, Url {1}]", new object[]
				{
					requestedAction,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
				});
				return false;
			}
			long num = 0L;
			string appPlusUserTokenForWopi = SPWOPIHost.GetAppPlusUserTokenForWopi(spfile, false, SPWOPIAction.Rest, out num);
			if (string.IsNullOrEmpty(appPlusUserTokenForWopi))
			{
				ULS.SendTraceTag(16783450U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternalExForGraph: Unable to get wopi token. [Action: {0}, Url {1}]", new object[]
				{
					requestedAction,
					SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
				});
				return false;
			}
			return SPWOPIHost.GetWOPITargetInternalEx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, appPlusUserTokenForWopi, num, out wopiAppUrl, out wopiFavIconUrl, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins, baseUrl);
		}

		// Token: 0x06014EA8 RID: 85672 RVA: 0x008109D4 File Offset: 0x0080EBD4
		internal static bool GetWOPITargetInternalEx(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, string substituteAccessToken, long substituteAccessTokenTtl, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, string baseUrl = null)
		{
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			return SPWOPIHost.GetWOPITargetInternalForDocAspx(httpContext, web, ref spPrimeObject, ref requestedAction, spSettings, restriction, substituteAccessToken, substituteAccessTokenTtl, out wopiAppUrl, out wopiFavIconUrl, out text, out wopiAccessToken, out wopiAccessTokenTtl, out errorMessageToDisplay, out redirectUrl, out allowedOrigins, out text2, out text3, out text4, out text5, baseUrl);
		}

		// Token: 0x06014EA9 RID: 85673 RVA: 0x00810A0C File Offset: 0x0080EC0C
		internal static bool GetWOPITargetInternalForDocAspx(HttpContext httpContext, SPWeb web, ref object spPrimeObject, ref SPWOPIAction requestedAction, SPRegionalSettings spSettings, string restriction, string substituteAccessToken, long substituteAccessTokenTtl, out string wopiAppUrl, out string wopiFavIconUrl, out string wopiBootstrapperUrl, out string wopiAccessToken, out long wopiAccessTokenTtl, out string errorMessageToDisplay, out string redirectUrl, out string[] allowedOrigins, out string ext, out string progId, out string appName, out string wopiSrcUrl, string baseUrl = null)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.GetWOPITargetInternalForDocAspx()", TaggingUtilities.ReserveTag(5636576U), TaggingUtilities.ReserveTag(5636577U), TaggingUtilities.ReserveTag(5636578U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636579U), "SPWeb was null.", null);
						throw new ArgumentNullException("web");
					}
					wopiAppUrl = string.Empty;
					wopiFavIconUrl = string.Empty;
					wopiBootstrapperUrl = string.Empty;
					wopiAccessToken = string.Empty;
					wopiAccessTokenTtl = 0L;
					errorMessageToDisplay = string.Empty;
					redirectUrl = string.Empty;
					allowedOrigins = null;
					ext = string.Empty;
					progId = string.Empty;
					appName = string.Empty;
					wopiSrcUrl = string.Empty;
					SPFile spfile = spPrimeObject as SPFile;
					SPFolder spfolder = spPrimeObject as SPFolder;
					if (spfile == null && spfolder == null)
					{
						ULS.SendTraceTag(2393994U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetWOPITargetInternal: file and folder cannot be both null. [Action: {0}, Url {1}]", new object[]
						{
							requestedAction,
							SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
						});
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636608U), "SPFile and SPFolder object was null.", null);
						flag = false;
					}
					else
					{
						if (spfile != null)
						{
							ext = Path.GetExtension(spfile.Name);
						}
						else
						{
							progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(spfolder) ? "OneNote.Notebook" : spfolder.ProgID);
							if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "FixProgId") || requestedAction == SPWOPIAction.LegacyWebService)
							{
								SPWOPIHost.FixUpProgId(ref progId, requestedAction);
							}
						}
						SPWOPIHost.AdjustSPWOPIActionIfNeeded(httpContext, web, spfile, spfolder, ext, progId, ref requestedAction);
						if (!SPWOPIHost.ShouldProcessWopiTarget(httpContext, web, spfile, spfolder, requestedAction, out errorMessageToDisplay, out redirectUrl))
						{
							if (string.IsNullOrEmpty(redirectUrl))
							{
								SPReliabilityMonitorBase.WriteStartTag(5251293U, "Number of times ShouldProcessWopiTarget() returns false, but doesn't need a redirect.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636609U), "ShouldProcessWopiTarget() failed, but didn't have a redirect URL. [Filename: " + spfile.Name + ", Folder: " + spfolder.Name, null);
							}
							else
							{
								SPReliabilityMonitorBase.WriteStartTag(5251294U, "Number of times WOPI needs to redirect due to ShouldProcessWopiTarget() function.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.Success(null);
							}
							flag = false;
						}
						else if (SPWOPIHost.ShouldRedirectToUniqueId(httpContext, spfile, spfolder, out redirectUrl, baseUrl))
						{
							if (string.IsNullOrEmpty(redirectUrl))
							{
								SPReliabilityMonitorBase.WriteStartTag(5251295U, "Number of times ShouldRedirectToUniqueId() returns false, but doesn't need a redirect.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636610U), "ShouldRedirectToUniqueId() failed, but didn't have a redirect URL. [Filename: " + spfile.Name + ", Folder: " + spfolder.Name, null);
							}
							else
							{
								SPReliabilityMonitorBase.WriteStartTag(5251296U, "Number of times WOPI needs to redirect due to ShouldRedirectToUniqueId() function.", null, default(Guid), SPLogType.Engagement, null, null);
								spreliabilityMonitor.Success(null);
							}
							flag = false;
						}
						else
						{
							WopiAction wopiAction = SPWOPIHost.GetWopiAction(ext, progId, requestedAction, WopiAction.View);
							if (SPWOPIHost.AdjustWopiTargetIfNeeded(web, ref spfile, ref spfolder, ext, wopiAction))
							{
								ext = string.Empty;
								progId = string.Empty;
								if (spfile != null)
								{
									ext = Path.GetExtension(spfile.Name);
								}
								else
								{
									if (spfolder == null)
									{
										ULS.SendTraceTag(2393996U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWOPITargetInternal: file and folder are both null after adjusting target. [Action: {0}, Url {1}]", new object[]
										{
											wopiAction,
											SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
										});
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636611U), string.Concat(new object[]
										{
											"SPFile or SPFolder are both null after adjusting the WOPI target. [Action: ",
											wopiAction,
											", URL: ",
											SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri)
										}), null);
										return false;
									}
									progId = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(spfolder) ? "OneNote.Notebook" : spfolder.ProgID);
									SPWOPIHost.FixUpProgId(ref progId, requestedAction);
								}
							}
							SPBasePermissions spbasePermissions;
							if (spfile != null)
							{
								try
								{
									spbasePermissions = spfile.EffectiveRawPermissions;
									goto IL_046C;
								}
								catch (Exception ex)
								{
									if (ex is ThreadAbortException)
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5846601U), "SPFile.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex.ToString() + "]", null);
									}
									else
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5846602U), "SPFile.EffectiveRawPermissions threw an exception. [Exception: " + ex.ToString() + "]", null);
									}
									throw;
								}
							}
							try
							{
								spbasePermissions = spfolder.EffectiveRawPermissions;
							}
							catch (Exception ex2)
							{
								if (ex2 is ThreadAbortException)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5846603U), "SPFolder.EffectiveRawPermissions threw a TheadAbortException because GetSecurityInfo() got an access denied. [Exception: " + ex2.ToString() + "]", null);
								}
								else
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5846604U), "SPFolder.EffectiveRawPermissions threw an exception. [Exception: " + ex2.ToString() + "]", null);
								}
								throw;
							}
							IL_046C:
							if (!SPWOPIHost.PermsValidForRead(spbasePermissions))
							{
								ULS.SendTraceTag(2483476U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetInternal: no read permission, so handle UnauthorizedAccessException");
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636612U), "No read permissions. Redirecting to Access Denied page.", null);
								SPUtility.HandleAccessDenied(httpContext, false);
								flag = false;
							}
							else if (spfile != null && !SPWOPIHost.IsWOPIEnabled(Path.GetExtension(spfile.Name), string.Empty, wopiAction, SPWOPIHost.IsShareByLinkGuestUser(spfile.Web) || SPWOPIHost.IsEmailAuthenticationGuestUser(spfile.Web)))
							{
								ULS.SendTraceTag(19527770U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPITargetInternal: WOPI is not enabled for {0}-{1}", new object[] { spfile.Name, wopiAction });
								spreliabilityMonitor.Success(null);
								flag = false;
							}
							else
							{
								SPWOPIHost.TryGetSPWopiAction(wopiAction, out requestedAction);
								SPUtility.SetThreadCulture(web);
								int num = SPWOPIHost.FetchUILcid(web);
								int num2 = num;
								if (spSettings != null)
								{
									num2 = (int)spSettings.LocaleId;
								}
								WopiUrlData wopiUrlData = new WopiUrlData();
								wopiUrlData.Extension = ext;
								wopiUrlData.ProgId = progId;
								wopiUrlData.UiCulture = SPWOPIHost.CultureStringFromLCID(num);
								wopiUrlData.DataCulture = SPWOPIHost.CultureStringFromLCID(num2);
								wopiUrlData.Zone = SPWOPIHost.GetWOPIZone();
								wopiUrlData.Action = wopiAction;
								wopiUrlData.SessionContext = SPWOPIHost.GetSessionContext(httpContext, web.Site);
								SPWOPIHost.AddTurnInParam(httpContext, wopiUrlData);
								SPWOPIHost.AddEmbedPageInfoToSessionContext(httpContext, wopiUrlData, web.Url);
								if (spfile != null)
								{
									wopiUrlData.WopiSrc = SPWOPIHost.GetWOPISrc(spfile);
								}
								else
								{
									wopiUrlData.WopiSrc = SPWOPIHost.GetWOPISrc(spfolder);
								}
								bool flag2 = spfolder != null;
								string text = (flag2 ? SPFileUrlRedirectManager.Local.GetProofKeyIdForFolder(progId) : SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(ext)));
								if (string.IsNullOrEmpty(text))
								{
									ULS.SendTraceWithCallStackTag(1967362U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWOPITargetInternal Early - Could not find ProofKeyId for {0} with {1} '{2}'", new object[]
									{
										flag2 ? ("folder " + spfolder.Name) : ("file " + spfile.Name),
										flag2 ? "progId" : "extension",
										flag2 ? progId : WopiOM.FixupExtension(ext)
									});
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636613U), "proofKeyId is null or empty.", null);
									flag = false;
								}
								else
								{
									if (spfile != null)
									{
										if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && !string.IsNullOrEmpty(substituteAccessToken))
										{
											wopiUrlData.AccessToken = substituteAccessToken;
											wopiAccessTokenTtl = substituteAccessTokenTtl;
										}
										else
										{
											wopiUrlData.AccessToken = SPWOPIHost.GetAccessToken(spfile, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
										}
									}
									else
									{
										wopiUrlData.AccessToken = SPWOPIHost.GetAccessToken(spfolder, text, web.Site.Zone, restriction, out wopiAccessTokenTtl);
									}
									wopiUrlData.AccessTokenTtl = wopiAccessTokenTtl;
									wopiAccessToken = wopiUrlData.AccessToken;
									if (httpContext != null)
									{
										wopiUrlData.WacDataList = WopiOM.ParseWacDataList(httpContext.Request.QueryString, false);
										if (!string.IsNullOrEmpty(wopiUrlData.WacDataList["wdAppCrid"]))
										{
											ULS.SendTraceWithCallStackTag(9192004U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Partner App correlationId: {0}", new object[] { wopiUrlData.WacDataList["wdAppCrid"] });
										}
										if (!SPKillSwitch.IsActivated(SPWOPIHost.QueryStringUpdateKillSwitch, "10/24/2017", "Add new queryStrings to host request url") && httpContext.Request != null)
										{
											wopiUrlData.ActivityNavId = SPRequestParameterUtility.TryGetValue<string>(httpContext.Request, "nav");
										}
									}
									ActionEntry actionEntry;
									wopiAppUrl = WopiOM.GenerateWacUrl(SPWOPIHost.DiscoveryActionEntries, wopiUrlData, out actionEntry, false);
									if (string.IsNullOrEmpty(wopiAppUrl) || actionEntry == null)
									{
										ULS.SendTraceWithCallStackTag(1967363U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "Exiting GetWOPITargetInternal Early - GenerateWacUrl failed to produce a URL/actionEntry for {0} with {1} '{2}'", new object[]
										{
											flag2 ? ("folder " + spfolder.Name) : ("file " + spfile.Name),
											flag2 ? "progId" : "extension",
											flag2 ? progId : WopiOM.FixupExtension(ext)
										});
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636614U), "GenerateWacUrl() failed to generate a URL or action entry.", null);
										flag = false;
									}
									else
									{
										allowedOrigins = SPWOPIHost.GetViewEditActionOrigins(SPWOPIHost.DiscoveryActionEntries, ext, wopiAppUrl);
										if (allowedOrigins.Length == 0 || string.IsNullOrEmpty(allowedOrigins[0]))
										{
											ULS.SendTraceWithCallStackTag(4863948U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetViewEditActionOrigins - failed to produce any valid origin for {0} with {1} '{2}'", new object[]
											{
												"file " + spfile.Name,
												"extension",
												WopiOM.FixupExtension(ext)
											});
										}
										bool flag3 = web.Site.CompatibilityLevel >= 15;
										if (flag3)
										{
											wopiAppUrl = string.Format(CultureInfo.InvariantCulture, SPWOPIHost.s_wopiAppUrlFormatString, new object[] { wopiAppUrl, "wdEnableRoaming", "1" });
										}
										wopiAppUrl = SPWOPIHost.AddWopiAppUrlQueryString(httpContext, web, wopiAppUrl);
										wopiFavIconUrl = actionEntry.FavIconUrl;
										wopiBootstrapperUrl = actionEntry.BootstrapperUrl;
										appName = actionEntry.App;
										wopiSrcUrl = wopiUrlData.WopiSrc;
										if (!SPGlobal.IsSPO)
										{
											string text2 = "WOPI App";
											if (!string.IsNullOrEmpty(actionEntry.App))
											{
												text2 = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[] { text2, actionEntry.App });
											}
											if (spfile != null)
											{
												if (spfile.Item != null)
												{
													SPWOPIHostUtility.AuditOpen(spfile.Item, text2);
												}
												else
												{
													SPWOPIHostUtility.AuditOpen(spfile, text2);
												}
											}
											else if (spfolder.Item != null)
											{
												SPWOPIHostUtility.AuditOpen(spfolder.Item, text2);
											}
											else
											{
												SPWOPIHostUtility.AuditOpen(spfolder, text2);
											}
										}
										spreliabilityMonitor.Success(null);
										flag = true;
									}
								}
							}
						}
					}
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06014EAA RID: 85674 RVA: 0x0081149C File Offset: 0x0080F69C
		internal static void GetQuerySignature(SPFile spFile, out string querySignature, out long accessTokenTtl)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = SPWOPIHost.GetWOPISrc(spFile);
			string extension = Path.GetExtension(spFile.Name);
			string proofKeyIdForFile = SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(extension));
			long num;
			string accessToken = SPWOPIHost.GetAccessToken(spFile, proofKeyIdForFile, spFile.Web.Site.Zone, "", out num);
			text = SPHttpUtility.UrlKeyValueEncode(text);
			stringBuilder.AppendFormat("{0}={1}", "WopiSrc", text);
			stringBuilder.AppendFormat("&{0}={1}", "access_token", accessToken);
			stringBuilder.AppendFormat("&{0}={1}", "access_token_ttl", num);
			accessTokenTtl = num;
			querySignature = stringBuilder.ToString();
		}

		// Token: 0x06014EAB RID: 85675 RVA: 0x00811543 File Offset: 0x0080F743
		internal static string GetWopiSrc(SPFile spFile)
		{
			return SPWOPIHost.GetWOPISrc(spFile);
		}

		// Token: 0x06014EAC RID: 85676 RVA: 0x0081154C File Offset: 0x0080F74C
		internal static string GetAccessToken(SPFile spFile)
		{
			string extension = Path.GetExtension(spFile.Name);
			string proofKeyIdForFile = SPFileUrlRedirectManager.Local.GetProofKeyIdForFile(WopiOM.FixupExtension(extension));
			long num;
			return SPWOPIHost.GetAccessToken(spFile, proofKeyIdForFile, spFile.Web.Site.Zone, "", out num);
		}

		// Token: 0x06014EAD RID: 85677 RVA: 0x00811594 File Offset: 0x0080F794
		private static string[] GetViewEditActionOrigins(List<ActionEntry> discoveries, string extension, string wopiappurl)
		{
			WopiAction[] array = new WopiAction[]
			{
				WopiAction.View,
				WopiAction.Edit,
				WopiAction.EditNew
			};
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(wopiappurl))
			{
				string components = new Uri(wopiappurl).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
				list.Add(components);
			}
			if (!string.IsNullOrEmpty(extension))
			{
				foreach (WopiAction wopiAction in array)
				{
					ActionEntry actionEntryForDocType = WopiOM.GetActionEntryForDocType(discoveries, SPWOPIHost.GetWOPIZone(), wopiAction, extension, string.Empty);
					if (actionEntryForDocType != null && actionEntryForDocType.UrlSrc != null)
					{
						string components2 = new Uri(actionEntryForDocType.UrlSrc).GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
						if (!list.Contains(components2))
						{
							list.Add(components2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06014EAE RID: 85678 RVA: 0x00811654 File Offset: 0x0080F854
		internal static string GetFrameUrl(SPListItem item, SPWOPIAction action)
		{
			if (item.File != null)
			{
				return SPWOPIHost.GetFrameUrl(item.File, action);
			}
			if (item.Folder != null)
			{
				return SPWOPIHost.GetFrameUrl(item.Folder, action);
			}
			ULS.SendTraceTag(2393998U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "GetFrameUrl - Could not find file or folder for list item {0}", new object[] { item.ServerRedirectedUrl });
			return string.Empty;
		}

		// Token: 0x06014EAF RID: 85679 RVA: 0x008116B8 File Offset: 0x0080F8B8
		internal static string GetFrameUrl(SPFile file, SPWOPIAction action)
		{
			if (file.Web.CurrentUser != null && file.Web.CurrentUser.IsShareByLinkGuestUser)
			{
				return SPWOPIHost.GetFrameUrlForShareByLink(file, action, SPShareByLinkHelper.GetLinkType(file.Web.CurrentUser));
			}
			if (!SPWOPIHost.IsWOPIEnabled(file, action))
			{
				return string.Empty;
			}
			string text = SPUrlUtility.CombineUrl(file.Web.ServerRelativeUrl, file.Url);
			string text2 = Path.GetExtension(file.Url).TrimStart(new char[] { '.' });
			if (file.UniqueId != Guid.Empty)
			{
				return SPWOPIHost.GetFrameUrl(file.Web.Url, file.UniqueId, action, null, text2, null);
			}
			return SPWOPIHost.GetFrameUrl(file.Web.Url, text, action, text2, null);
		}

		// Token: 0x06014EB0 RID: 85680 RVA: 0x00811784 File Offset: 0x0080F984
		internal static string GetFrameUrl(SPFolder folder, SPWOPIAction action)
		{
			if (folder.ParentWeb.CurrentUser != null && folder.ParentWeb.CurrentUser.IsShareByLinkGuestUser)
			{
				return SPWOPIHost.GetFrameUrlForShareByLink(folder, action, SPShareByLinkHelper.GetLinkType(folder.ParentWeb.CurrentUser));
			}
			if (!SPWOPIHost.IsWOPIEnabled(folder, action))
			{
				return string.Empty;
			}
			string text = SPUrlUtility.CombineUrl(folder.ParentWeb.ServerRelativeUrl, folder.Url);
			if (folder.UniqueId != Guid.Empty)
			{
				return SPWOPIHost.GetFrameUrl(folder.ParentWeb.Url, folder.UniqueId, action, null, null, null);
			}
			return SPWOPIHost.GetFrameUrl(folder.ParentWeb.Url, text, action, null, null);
		}

		// Token: 0x06014EB1 RID: 85681 RVA: 0x0081182F File Offset: 0x0080FA2F
		private static bool IsUniqueIdRedirectSuppressed()
		{
			return HttpContext.Current.Request != null && HttpContext.Current.Request.Headers["NoUniqueIdRedirect"] == "1";
		}

		// Token: 0x06014EB2 RID: 85682 RVA: 0x00811868 File Offset: 0x0080FA68
		internal static void SuppressUniqueIdRedirect(bool bSuppress)
		{
			if (HttpContext.Current.Request == null)
			{
				throw new NotSupportedException();
			}
			if (bSuppress)
			{
				HttpContext.Current.Request.Headers["NoUniqueIdRedirect"] = "1";
				return;
			}
			HttpContext.Current.Request.Headers["NoUniqueIdRedirect"] = null;
		}

		// Token: 0x06014EB3 RID: 85683 RVA: 0x008118C4 File Offset: 0x0080FAC4
		private static string GetFrameUrlForShareByLink(SPFile file, SPWOPIAction action, SPShareByLinkHelper.SharingType type)
		{
			if (!SPWOPIHost._actionReverseMap.ContainsKey(action))
			{
				return string.Empty;
			}
			Uri uri = SPShareByLinkHelper.FormWOPILink(file.Web, false, file.UniqueId, action, type);
			if (uri == null)
			{
				return string.Empty;
			}
			return uri.AbsoluteUri;
		}

		// Token: 0x06014EB4 RID: 85684 RVA: 0x00811910 File Offset: 0x0080FB10
		private static string GetFrameUrlForShareByLink(SPFolder folder, SPWOPIAction action, SPShareByLinkHelper.SharingType type)
		{
			if (!SPWOPIHost._actionReverseMap.ContainsKey(action))
			{
				return string.Empty;
			}
			Uri uri = SPShareByLinkHelper.FormWOPILink(folder.ParentWeb, false, folder.UniqueId, action, type);
			if (uri == null)
			{
				return string.Empty;
			}
			return uri.AbsoluteUri;
		}

		// Token: 0x06014EB5 RID: 85685 RVA: 0x0081195C File Offset: 0x0080FB5C
		internal static SPWOPIAction GetWOPIActionFromUrl(Uri url)
		{
			string text = (string.IsNullOrEmpty(url.Query) ? null : HttpUtility.ParseQueryString(url.Query)["action"]);
			SPWOPIAction spwopiaction;
			if (string.IsNullOrEmpty(text) || !SPWOPIHost._actionMap.TryGetValue(text, out spwopiaction))
			{
				if (!SPKillSwitch.IsActivated(SPWOPIHost.FixShareLinkActionKillSwitch, "03/22/2018", "Fix shareLink to unifiedApp only change action if it is default."))
				{
					spwopiaction = SPWOPIAction.Default;
				}
				else
				{
					spwopiaction = SPWOPIAction.View;
				}
			}
			return spwopiaction;
		}

		// Token: 0x06014EB6 RID: 85686 RVA: 0x008119C4 File Offset: 0x0080FBC4
		internal static string AppendWOPIActionToUrl(string url, SPWOPIAction action)
		{
			StringBuilder stringBuilder = new StringBuilder(url);
			stringBuilder.Append("&");
			stringBuilder.Append("action");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPWOPIHost._actionReverseMap[action]));
			return stringBuilder.ToString();
		}

		// Token: 0x06014EB7 RID: 85687 RVA: 0x00811A19 File Offset: 0x0080FC19
		internal static void AddWOPIActionQueryParameter(NameValueCollection queryParameters, SPWOPIAction action)
		{
			if (queryParameters == null)
			{
				throw new ArgumentNullException("queryParameters");
			}
			queryParameters["action"] = SPWOPIHost._actionReverseMap[action];
		}

		// Token: 0x06014EB8 RID: 85688 RVA: 0x00811A3F File Offset: 0x0080FC3F
		internal static string GetFrameUrl(string webUrl, string itemFullUrl, SPWOPIAction action, string ext = null, string progId = null)
		{
			return SPWOPIHost.GetFrameUrlCore(webUrl, "sourcedoc=" + SPHttpUtility.UrlKeyValueEncode(itemFullUrl), action, ext, progId, null);
		}

		// Token: 0x06014EB9 RID: 85689 RVA: 0x00811A5C File Offset: 0x0080FC5C
		internal static string GetFrameUrl(string webUrl, Guid uniqueId, SPWOPIAction action, string noAuthToken, string ext = null, string progId = null)
		{
			return SPWOPIHost.GetFrameUrlCore(webUrl, "sourcedoc=" + uniqueId.ToString("B"), action, noAuthToken, ext, progId);
		}

		// Token: 0x06014EBA RID: 85690 RVA: 0x00811A80 File Offset: 0x0080FC80
		internal static string GetFrameUrlWithFileRep(string webUrl, string fileRep, SPWOPIAction action)
		{
			return SPWOPIHost.GetFrameUrlCore(webUrl, "d=" + SPHttpUtility.UrlKeyValueEncode(fileRep), action, null, null, null);
		}

		// Token: 0x06014EBB RID: 85691 RVA: 0x00811A9C File Offset: 0x0080FC9C
		private static string GetFrameUrlCore(string webUrl, string docParamValue, SPWOPIAction action, string noAuthToken, string ext = null, string progId = null)
		{
			if (!SPWOPIHost._actionReverseMap.ContainsKey(action))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(webUrl);
			stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
			if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && noAuthToken != null)
			{
				stringBuilder.Append("PreAuth.aspx?");
			}
			else if (SPWOPIHost.ToDocAspxKillSwitchCheck(null, ext, progId, false))
			{
				stringBuilder.Append("Doc.aspx?");
			}
			else
			{
				stringBuilder.Append("WopiFrame.aspx?");
			}
			stringBuilder.Append(docParamValue);
			stringBuilder.Append("&");
			stringBuilder.Append("action");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPWOPIHost._actionReverseMap[action]));
			if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && noAuthToken != null)
			{
				stringBuilder.Append("#");
				stringBuilder.Append("access_token");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(noAuthToken));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014EBC RID: 85692 RVA: 0x00811BA8 File Offset: 0x0080FDA8
		internal static string GetCreateNewDocumentUrl(string progId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
			stringBuilder.Append("CreateNewDocument.aspx?");
			stringBuilder.Append("id");
			stringBuilder.Append("=");
			stringBuilder.Append("|0");
			if (!string.IsNullOrEmpty(progId))
			{
				stringBuilder.Append("&");
				stringBuilder.Append("progid");
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(progId));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014EBD RID: 85693 RVA: 0x00811C45 File Offset: 0x0080FE45
		private static string GetFrameRedirUrl(SPWOPIAction action)
		{
			return SPWOPIHost.GetFrameRedirUrl(action, "|1", true);
		}

		// Token: 0x06014EBE RID: 85694 RVA: 0x00811C54 File Offset: 0x0080FE54
		internal static string GetFrameRedirUrl(SPWOPIAction action, string frameItemId, bool addLayoutsVersionUrl = true)
		{
			if (!SPWOPIHost._actionReverseMap.ContainsKey(action))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (addLayoutsVersionUrl)
			{
				stringBuilder.Append("/" + SPUtility.ContextLayoutsFolder + "/");
			}
			stringBuilder.Append("WopiFrame.aspx?");
			stringBuilder.Append("sourcedoc");
			stringBuilder.Append("=");
			stringBuilder.Append(frameItemId);
			stringBuilder.Append("&");
			stringBuilder.Append("action");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPWOPIHost._actionReverseMap[action]));
			return stringBuilder.ToString();
		}

		// Token: 0x06014EBF RID: 85695 RVA: 0x00811D08 File Offset: 0x0080FF08
		internal static string GetFrameUrlForECB(string ext, string progId, SPWOPIAction action)
		{
			if (!SPWOPIHost._actionReverseMap.ContainsKey(action))
			{
				return string.Empty;
			}
			if (!SPWOPIHost.IsWOPIEnabled(ext, progId, action, false))
			{
				return string.Empty;
			}
			string text = "WopiFrame.aspx";
			if (!SPKillSwitch.IsActivated(SPWOPIHost.UseDocAspxKillSwitch, "6/20/2017", "Wopi Edit to doc.aspx") && (SPWOPIHost.ToDocAspxKillSwitchCheck(null, ext, progId, false) || SPWOPIHost.UnifiedAppEnabled(ext, progId, action)))
			{
				text = "Doc.aspx";
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}?{3}={4}&{5}={6}&{7}", new object[]
			{
				"{SiteUrl}",
				SPUtility.ContextLayoutsFolder,
				text,
				"sourcedoc",
				"{ItemUrl}",
				"action",
				SPHttpUtility.UrlKeyValueEncode(SPWOPIHost._actionReverseMap[action]),
				"source={Source}"
			});
		}

		// Token: 0x06014EC0 RID: 85696 RVA: 0x00811DD0 File Offset: 0x0080FFD0
		internal static string GetAppName(string ext, string progId)
		{
			string text = "1." + ext;
			return SPUtility.GetFileType(progId, text);
		}

		// Token: 0x06014EC1 RID: 85697 RVA: 0x00811DF4 File Offset: 0x0080FFF4
		internal static bool IsUnifiedAppUpsell(string ext, string progId, string app, bool isABExperimentTreatment = false)
		{
			if (string.IsNullOrEmpty(app) && string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(app))
			{
				app = SPWOPIHost.GetAppName(ext, progId);
			}
			return ((string.Compare(app, "ms-word", true) == 0 || string.Compare(app, "Word", true) == 0) && (SPWOPIHost.IsDocAspxForWordEnabled || isABExperimentTreatment)) || ((string.Compare(app, "ms-powerpoint", true) == 0 || string.Compare(app, "PowerPoint", true) == 0) && SPWOPIHost.IsDocAspxForPowerpointEnabled) || ((string.Compare(app, "ms-visio", true) == 0 || string.Compare(app, "Visio", true) == 0) && SPWOPIHost.IsDocAspxForVisioEnabled) || ((string.Compare(app, "ms-excel", true) == 0 || string.Compare(app, "Excel", true) == 0) && SPWOPIHost.IsDocAspxForExcelEnabled);
		}

		// Token: 0x06014EC2 RID: 85698 RVA: 0x00811EC0 File Offset: 0x008100C0
		internal static bool UnifiedAppEnabled(string ext, string progId, SPWOPIAction action)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx))
			{
				return false;
			}
			string text = "1." + ext;
			string fileType = SPUtility.GetFileType(progId, text);
			return !SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser) && ((action == SPWOPIAction.Edit && string.Compare(ext, "docx", true) == 0 && SPWOPIHost.IsDocAspxForWordEnabled) || (string.Compare(fileType, "ms-powerpoint", true) == 0 && SPWOPIHost.IsDocAspxForPowerpointEnabled) || (string.Compare(fileType, "ms-visio", true) == 0 && SPWOPIHost.IsDocAspxForVisioEnabled) || (string.Compare(fileType, "ms-excel", true) == 0 && SPWOPIHost.IsDocAspxForExcelEnabled));
		}

		// Token: 0x06014EC3 RID: 85699 RVA: 0x00811F68 File Offset: 0x00810168
		internal static bool ToDocAspxKillSwitchCheck(string app, string ext, string progId, bool addMobileCheck = false)
		{
			if (string.IsNullOrEmpty(app) && string.IsNullOrEmpty(ext) && string.IsNullOrEmpty(progId))
			{
				return false;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx))
			{
				return false;
			}
			if (string.IsNullOrEmpty(app))
			{
				app = SPWOPIHost.GetAppName(ext, progId);
			}
			return (!addMobileCheck || !SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser)) && ((string.Compare(app, "ms-word", true) == 0 && !SPKillSwitch.IsActivated(SPWOPIHost.WordToDocAspxKillSwitch, "04/13/2018", "all word requests to docAspx Switch.")) || (string.Compare(app, "ms-excel", true) == 0 && !SPKillSwitch.IsActivated(SPWOPIHost.ExcelToDocAspxKillSwitch, "03/13/2018", "all excel requests to docAspx Switch.")));
		}

		// Token: 0x06014EC4 RID: 85700 RVA: 0x00812018 File Offset: 0x00810218
		internal static SPWOPIAction UnifiedAppAction(SPListItem item, SPWOPIAction spwopiAction)
		{
			string fileType = SPUtility.GetFileType(item.ProgId, item.Url);
			if (SPWOPIHost.ToDocAspxKillSwitchCheck(fileType, null, null, false))
			{
				return spwopiAction;
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.FixShareLinkActionKillSwitch, "03/22/2018", "Fix shareLink to unifiedApp only change action if it is default."))
			{
				string text;
				if (spwopiAction == SPWOPIAction.Default && (text = fileType) != null)
				{
					if (text == "ms-word" || text == "ms-powerpoint")
					{
						return SPWOPIAction.Edit;
					}
					if (text == "ms-visio")
					{
						return SPWOPIAction.View;
					}
				}
				return spwopiAction;
			}
			string text2;
			switch (text2 = fileType)
			{
			case "ms-word":
				return SPWOPIAction.Edit;
			case "ms-powerpoint":
				return SPWOPIAction.Edit;
			case "ms-visio":
				return SPWOPIAction.View;
			case "ms-excel":
			case "onenote|UsePlain":
			case "ms-access":
			case "ms-project":
			case "ms-publisher":
			case "":
				return SPWOPIAction.Default;
			}
			ULS.SendTraceTag(25010587U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UsePreviewerForWopiFiles: Encountered an unknown app string: '{0}'.", new object[] { fileType });
			return SPWOPIAction.Default;
		}

		// Token: 0x06014EC5 RID: 85701 RVA: 0x00812188 File Offset: 0x00810388
		internal static bool TryGetDocAspxUri(SPListItem item, SPWOPIAction action, out Uri docAspxUri)
		{
			docAspxUri = null;
			bool flag;
			try
			{
				UriBuilder uriBuilder;
				if (item.Folder != null)
				{
					SPFolder folder = item.Folder;
					if (folder.UniqueId != Guid.Empty)
					{
						uriBuilder = new UriBuilder(SPWOPIHost.GetFrameUrl(folder.ParentWeb.Url, folder.UniqueId, action, null, null, null));
					}
					else
					{
						string text = SPUrlUtility.CombineUrl(folder.ParentWeb.ServerRelativeUrl, folder.Url);
						uriBuilder = new UriBuilder(SPWOPIHost.GetFrameUrl(folder.ParentWeb.Url, text, action, null, null));
					}
				}
				else
				{
					if (item.File == null)
					{
						return false;
					}
					SPFile file = item.File;
					if (file.UniqueId != Guid.Empty)
					{
						uriBuilder = new UriBuilder(SPWOPIHost.GetFrameUrl(file.Web.Url, file.UniqueId, action, null, null, null));
					}
					else
					{
						string text2 = SPUrlUtility.CombineUrl(file.Web.ServerRelativeUrl, file.Url);
						uriBuilder = new UriBuilder(SPWOPIHost.GetFrameUrl(file.Web.Url, text2, action, null, null));
					}
				}
				uriBuilder.Path = uriBuilder.Path.Replace("WopiFrame.aspx", "Doc.aspx");
				docAspxUri = uriBuilder.Uri;
				flag = docAspxUri != null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25010588U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SPWOPIHost.TryGetDocAspxUri: Failed to generate Doc.Aspx url. Exception: {0}", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014EC6 RID: 85702 RVA: 0x00812308 File Offset: 0x00810508
		internal static string TryGetFrameUrl(string webUrl, string itemFullUrl, Guid uniqueId, string progId, SPWOPIAction action)
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(progId))
			{
				text = SPUtility.GetUrlLeafExtension(itemFullUrl);
				if (string.IsNullOrEmpty(text))
				{
					return string.Empty;
				}
			}
			if (!SPWOPIHost.IsWOPIEnabled(text, progId, action, false))
			{
				return string.Empty;
			}
			if (uniqueId != Guid.Empty)
			{
				return SPWOPIHost.GetFrameUrl(webUrl, uniqueId, action, null, text, progId);
			}
			return SPWOPIHost.GetFrameUrl(webUrl, itemFullUrl, action, text, progId);
		}

		// Token: 0x06014EC7 RID: 85703 RVA: 0x00812370 File Offset: 0x00810570
		internal static Uri TryGetFrameUri(string webUrl, SPResourcePath itemFullPath, Guid uniqueId, string progId, SPWOPIAction action)
		{
			string text = SPWOPIHost.TryGetFrameUrl(webUrl, itemFullPath.DecodedUrl, uniqueId, progId, action);
			if (!string.IsNullOrEmpty(text))
			{
				return new Uri(text);
			}
			return null;
		}

		// Token: 0x06014EC8 RID: 85704 RVA: 0x008123A0 File Offset: 0x008105A0
		internal static string GetFormsLink(SPFile file)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return ((ISPShareableByLinkObject)file).ShareByLink(true, SPShareByLinkHelper.SharingType.Forms, null, out sharingLinkInfo);
		}

		// Token: 0x06014EC9 RID: 85705 RVA: 0x008123C2 File Offset: 0x008105C2
		internal static void RevokeFormsLink(SPFile file)
		{
			((ISPShareableByLinkObject)file).UnshareLink(true, SPShareByLinkHelper.SharingType.Forms, SPShareByLinkHelper.ShareByLinkOptions.None);
		}

		// Token: 0x06014ECA RID: 85706 RVA: 0x008123D0 File Offset: 0x008105D0
		internal static string GetWOPIRedirectUrl(string extension, string progId, SPTypeOfRedirect redirect)
		{
			if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId))
			{
				return string.Empty;
			}
			if (!SPFileUrlRedirectManager.HasWopiBinding())
			{
				return string.Empty;
			}
			List<ActionEntry> discoveryActionEntries = SPWOPIHost.DiscoveryActionEntries;
			WopiZone wopizone = SPWOPIHost.GetWOPIZone();
			if (redirect == SPTypeOfRedirect.GetCreateRedirect)
			{
				ActionEntry actionEntryForDocType = WopiOM.GetActionEntryForDocType(discoveryActionEntries, wopizone, WopiAction.EditNew, extension, progId);
				if (actionEntryForDocType == null)
				{
					return string.Empty;
				}
				if (!SPWOPIHost.IsWOPIEnabled(extension, progId, actionEntryForDocType.Action, false))
				{
					return string.Empty;
				}
				return SPWOPIHost.GetWOPICreateUrl(extension, progId);
			}
			else
			{
				if (WopiOM.GetDefaultActionForExtension(discoveryActionEntries, wopizone, extension, progId) == WopiAction.Invalid)
				{
					return string.Empty;
				}
				return SPWOPIHost.GetWOPIRedirectUrl(extension, progId, SPWOPIAction.Default);
			}
		}

		// Token: 0x06014ECB RID: 85707 RVA: 0x0081245D File Offset: 0x0081065D
		internal static string GetWOPICreateUrl(string extension, string progId)
		{
			if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId))
			{
				return string.Empty;
			}
			if (!SPFileUrlRedirectManager.HasWopiBinding())
			{
				return string.Empty;
			}
			return SPWOPIHost.GetCreateNewDocumentUrl(progId);
		}

		// Token: 0x06014ECC RID: 85708 RVA: 0x00812488 File Offset: 0x00810688
		internal static string GetWOPIRedirectUrl(string extension, string progId, SPWOPIAction spWopiAction)
		{
			if (string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId))
			{
				return string.Empty;
			}
			if (!SPFileUrlRedirectManager.HasWopiBinding())
			{
				return string.Empty;
			}
			if (!SPWOPIHost.IsWOPIEnabled(extension, progId, spWopiAction, false))
			{
				return string.Empty;
			}
			return SPWOPIHost.GetFrameRedirUrl(spWopiAction);
		}

		// Token: 0x06014ECD RID: 85709 RVA: 0x008124C4 File Offset: 0x008106C4
		internal static string GetWOPISignInUrl(string webUrl, string redirectUrl, bool formsSignIn = false)
		{
			try
			{
				if (string.IsNullOrEmpty(webUrl) || string.IsNullOrEmpty(redirectUrl) || SPUtility.UrlSubsumes(new Uri(redirectUrl), new Uri(webUrl), false) == -1)
				{
					ULS.SendTraceTag(4838999U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWOPIHost.GetWOPISignInUrl: Invalid arguments. WebUrl: '{0}'; GuestAccessUrl: '{1}'", new object[] { webUrl, redirectUrl });
					return string.Empty;
				}
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(4839000U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWOPIHost.GetWOPISignInUrl: Caught an exception while checking if '{0}' subsumes '{1}': {2}", new object[] { webUrl, redirectUrl, ex });
				return string.Empty;
			}
			if (formsSignIn)
			{
				return new UriBuilder(webUrl)
				{
					Path = "/_forms/default.aspx",
					Query = SPHttpUtility.UrlKeyValueEncode("ReturnUrl", redirectUrl)
				}.Uri.AbsoluteUri;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "SignInRedirector.aspx");
			stringBuilder.Append(SPUrlUtility.CombineUrl(webUrl, text));
			stringBuilder.Append("?" + SPHttpUtility.UrlKeyValueEncode("RedirectUrl", redirectUrl));
			return stringBuilder.ToString();
		}

		// Token: 0x06014ECE RID: 85710 RVA: 0x008125F4 File Offset: 0x008107F4
		internal static WopiZone GetWOPIZone()
		{
			if (SPFileUrlRedirectManager.Local == null)
			{
				return WopiZone.Invalid;
			}
			return SPFileUrlRedirectManager.Local.WOPIZone;
		}

		// Token: 0x06014ECF RID: 85711 RVA: 0x0081260F File Offset: 0x0081080F
		public static string WopiQueryClientRenderString()
		{
			return SPWOPIHost.WOPIQUERY_ClientRender;
		}

		// Token: 0x06014ED0 RID: 85712 RVA: 0x00812616 File Offset: 0x00810816
		public static bool IsClientRenderEnabled(string queryString)
		{
			return queryString.IndexOf(SPWOPIHost.WOPIQUERY_ClientRender) != -1;
		}

		// Token: 0x06014ED1 RID: 85713 RVA: 0x00812629 File Offset: 0x00810829
		public static bool IsPreAuthRequest(string queryString)
		{
			return queryString.IndexOf(SPWOPIHost.WOPIQUERY_PreAuth) != -1;
		}

		// Token: 0x06014ED2 RID: 85714 RVA: 0x0081263C File Offset: 0x0081083C
		private static string GetSessionContext(HttpContext httpContext, SPSite site)
		{
			HttpCookie httpCookie = ((httpContext == null) ? null : httpContext.Request.Cookies["WOPISessionContext"]);
			string text = ((httpCookie == null || site.CompatibilityLevel < 15) ? string.Empty : httpCookie.Value);
			return SPHttpUtility.UrlKeyValueDecode(text);
		}

		// Token: 0x06014ED3 RID: 85715 RVA: 0x00812688 File Offset: 0x00810888
		internal static SPWOPIAction GetSPWopiAction(HttpContext context)
		{
			string text = context.Request.Params["action"];
			SPWOPIAction spwopiaction;
			if (string.IsNullOrEmpty(text) || !SPWOPIHost._actionMap.TryGetValue(text, out spwopiaction))
			{
				if (SPWOPIHost.IsDocAspxRequest(context))
				{
					spwopiaction = SPWOPIAction.Default;
				}
				else
				{
					spwopiaction = SPWOPIAction.View;
				}
			}
			return spwopiaction;
		}

		// Token: 0x06014ED4 RID: 85716 RVA: 0x008126D4 File Offset: 0x008108D4
		internal static bool TryGetSPWopiAction(WopiAction wopiAction, out SPWOPIAction spWOPIAction)
		{
			spWOPIAction = SPWOPIAction.Default;
			string empty = string.Empty;
			bool flag = WopiOM.ReverseActionMap.TryGetValue(wopiAction, out empty);
			return flag && SPWOPIHost._actionMap.TryGetValue(empty, out spWOPIAction);
		}

		// Token: 0x06014ED5 RID: 85717 RVA: 0x0081270C File Offset: 0x0081090C
		private static bool IsSuppressed(string extOrProgId, WopiAction action)
		{
			string text;
			return WopiOM.ReverseActionMap.TryGetValue(action, out text) && SPWOPISuppressionSettingCollection.GetWOPISuppressionSetting(extOrProgId, text) != null;
		}

		// Token: 0x06014ED6 RID: 85718 RVA: 0x00812738 File Offset: 0x00810938
		internal static WopiAction GetWopiAction(string extension, string progId, SPWOPIAction spWopiAction, WopiAction defaultWopiAction = WopiAction.View)
		{
			WopiAction wopiAction = WopiAction.Invalid;
			if (SPWOPIHost.TryConvertWopiAction(extension, progId, spWopiAction, out wopiAction))
			{
				return wopiAction;
			}
			return defaultWopiAction;
		}

		// Token: 0x06014ED7 RID: 85719 RVA: 0x00812758 File Offset: 0x00810958
		internal static bool TryConvertWopiAction(string extension, string progId, SPWOPIAction spWopiAction, out WopiAction wopiAction)
		{
			wopiAction = WopiAction.Invalid;
			if (spWopiAction == SPWOPIAction.Default)
			{
				WopiZone wopizone = SPWOPIHost.GetWOPIZone();
				wopiAction = WopiOM.GetDefaultActionForExtension(SPWOPIHost.DiscoveryActionEntries, wopizone, extension, progId);
				return true;
			}
			string text;
			return SPWOPIHost._actionReverseMap.TryGetValue(spWopiAction, out text) && WopiOM.ActionMap.TryGetValue(text, out wopiAction);
		}

		// Token: 0x06014ED8 RID: 85720 RVA: 0x008127A8 File Offset: 0x008109A8
		internal static bool IsWOPIEnabled(SPWeb web)
		{
			if (web == null)
			{
				ULS.SendTraceWithCallStackTag(2430027U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "web should not be null.");
				return false;
			}
			if (!web.Site.WebApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(2430028U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI is disabled because claims authentication is not used.");
				return false;
			}
			if (!SPFileUrlRedirectManager.HasWopiBinding())
			{
				ULS.SendTraceTag(2430029U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI is disabled because no discovery data are found.");
				return false;
			}
			return true;
		}

		// Token: 0x06014ED9 RID: 85721 RVA: 0x0081281C File Offset: 0x00810A1C
		internal static bool IsWOPIEnabled(SPList list)
		{
			if (list == null)
			{
				ULS.SendTraceWithCallStackTag(2430030U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "List should not be null.");
				return false;
			}
			SPWeb parentWeb = list.ParentWeb;
			if (!SPWOPIHost.IsWOPIEnabled(parentWeb))
			{
				return false;
			}
			if (list.IrmEnabled)
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					ULS.SendTraceTag(2369377U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in IRM protected Document Libraries in O14 and earlier");
					return false;
				}
				if (SPWOPIHost.IsWacDisabledDueToIrm(list))
				{
					ULS.SendTraceTag(2369378U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in this particular IRM protected Document Library");
					return false;
				}
			}
			return true;
		}

		// Token: 0x06014EDA RID: 85722 RVA: 0x0081289F File Offset: 0x00810A9F
		internal static bool IsWOPIEnabled(SPList list, SPWOPIAction spWopiAction)
		{
			if (!SPWOPIHost.IsWOPIEnabled(list))
			{
				return false;
			}
			if (list.IrmEnabled && (SPWOPIAction.Edit == spWopiAction || SPWOPIAction.EditNew == spWopiAction))
			{
				ULS.SendTraceTag(2430031U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is not supported for editing in this IRM protected Document Library");
				return false;
			}
			return true;
		}

		// Token: 0x06014EDB RID: 85723 RVA: 0x008128D4 File Offset: 0x00810AD4
		private static bool IsWOPIEnabled(SPFolder folder, SPWOPIAction spWopiAction)
		{
			if (folder == null)
			{
				return false;
			}
			if (!SPWOPIHost.IsWOPIEnabled(folder.DocumentLibrary, spWopiAction))
			{
				return false;
			}
			string text = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(folder) ? "OneNote.Notebook" : folder.ProgID);
			SPWOPIHost.FixUpProgId(ref text, spWopiAction);
			return SPWOPIHost.IsWOPIEnabled(string.Empty, text, spWopiAction, SPWOPIHost.IsShareByLinkGuestUser(folder.ParentWeb) || SPWOPIHost.IsEmailAuthenticationGuestUser(folder.ParentWeb));
		}

		// Token: 0x06014EDC RID: 85724 RVA: 0x0081293C File Offset: 0x00810B3C
		internal static bool IsWOPIEnabled(SPFile file)
		{
			if (file == null)
			{
				ULS.SendTraceWithCallStackTag(8943776U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "File should not be null.");
				return false;
			}
			SPList splist = file.DocumentLibrary ?? file.GetContainingList();
			if (splist == null)
			{
				ULS.SendTraceWithCallStackTag(8943777U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "containingList should not be null.");
				return false;
			}
			SPWeb parentWeb = splist.ParentWeb;
			if (!SPWOPIHost.IsWOPIEnabled(parentWeb))
			{
				return false;
			}
			if (file.IsIRMed)
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					ULS.SendTraceTag(8943778U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in IRM protected files in O14 and earlier");
					return false;
				}
				if (SPWOPIHost.IsWacDisabledDueToIrm(file))
				{
					ULS.SendTraceTag(8943779U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is disabled in this particular IRM protected file");
					return false;
				}
			}
			return true;
		}

		// Token: 0x06014EDD RID: 85725 RVA: 0x008129EC File Offset: 0x00810BEC
		private static bool IsWOPIEnabled(SPFile file, SPWOPIAction spWopiAction)
		{
			if (file == null)
			{
				return false;
			}
			if (!SPWOPIHost.IsWOPIEnabled(file))
			{
				return false;
			}
			if (file.IsIRMed && (SPWOPIAction.Edit == spWopiAction || SPWOPIAction.EditNew == spWopiAction))
			{
				ULS.SendTraceTag(8943808U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IsWOPIEnabled: false - WAC is not supported for editing in this IRM protected file");
				return false;
			}
			return SPWOPIHost.IsWOPIEnabled(Path.GetExtension(file.Name), string.Empty, spWopiAction, SPWOPIHost.IsShareByLinkGuestUser(file.Web) || SPWOPIHost.IsEmailAuthenticationGuestUser(file.Web));
		}

		// Token: 0x06014EDE RID: 85726 RVA: 0x00812A64 File Offset: 0x00810C64
		internal static bool IsWOPIEnabled(string extension, string progId, SPWOPIAction spWopiAction, bool isShareByLinkRequest = false)
		{
			WopiAction wopiAction;
			if (!SPWOPIHost.TryConvertWopiAction(extension, progId, spWopiAction, out wopiAction))
			{
				ULS.SendTraceTag(1876962U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Failed to convert SPWOPIaction {0} for extension {1}, progid {2}", new object[]
				{
					SPWOPIHost._actionReverseMap.ContainsKey(spWopiAction) ? SPWOPIHost._actionReverseMap[spWopiAction] : "Invalid",
					extension,
					progId
				});
				return false;
			}
			return SPWOPIHost.IsWOPIEnabled(extension, progId, wopiAction, isShareByLinkRequest);
		}

		// Token: 0x06014EDF RID: 85727 RVA: 0x00812AD0 File Offset: 0x00810CD0
		private static string GetActionEntryCacheKey(string appName, WopiZone zone, WopiAction action, string extension, string progId, WopiCapability capability)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}|{5}", new object[]
			{
				appName ?? "",
				(int)zone,
				(int)action,
				extension ?? "",
				progId ?? "",
				(int)capability
			});
		}

		// Token: 0x06014EE0 RID: 85728 RVA: 0x00812B38 File Offset: 0x00810D38
		private static void TryFlushActionEntryCache()
		{
			bool flag = false;
			lock (SPWOPIHost.s_ActionEntryCacheLockObj)
			{
				if (DateTime.UtcNow.Ticks > SPWOPIHost.s_ActionEntryCacheTimer)
				{
					SPWOPIHost.s_ActionEntryCacheTimer = DateTime.UtcNow.AddMinutes(60.0).Ticks;
					flag = true;
				}
			}
			if (flag)
			{
				SPWOPIHost.s_ActionEntryCache.Clear();
				ULS.SendTraceTag(21313540U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "ActionEntryCache flush, cache miss: {0}, cache hit: {1}", new object[]
				{
					SPWOPIHost.s_ActionEntryCacheMiss,
					SPWOPIHost.s_ActionEntryCacheHit
				});
				SPWOPIHost.s_ActionEntryCacheOverflowLogged = false;
			}
		}

		// Token: 0x06014EE1 RID: 85729 RVA: 0x00812C10 File Offset: 0x00810E10
		internal static bool IsWOPIEnabled(string extension, string progId, WopiAction wopiAction, bool isShareByLinkRequest = false)
		{
			if (!SPFileUrlRedirectManager.HasWopiBinding())
			{
				return false;
			}
			if ((string.IsNullOrEmpty(extension) && string.IsNullOrEmpty(progId)) || wopiAction == WopiAction.Invalid)
			{
				return false;
			}
			WopiZone wopizone = SPWOPIHost.GetWOPIZone();
			if (!SPKillSwitch.IsActivated(SPWOPIHost.s_CacheActionEntriesKillSwitch, "1/19/2017", "cache action entry KillSwitch"))
			{
				string actionEntryCacheKey = SPWOPIHost.GetActionEntryCacheKey(string.Empty, wopizone, wopiAction, extension, progId, WopiCapability.Invalid);
				if (DateTime.UtcNow.Ticks > SPWOPIHost.s_ActionEntryCacheTimer)
				{
					SPWOPIHost.TryFlushActionEntryCache();
				}
				ActionEntry entry;
				if (SPWOPIHost.s_ActionEntryCache.TryGetValue(actionEntryCacheKey, out entry))
				{
					SPWOPIHost.s_ActionEntryCacheHit++;
				}
				else
				{
					SPWOPIHost.s_ActionEntryCacheMiss++;
					entry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(string.Empty, wopizone, wopiAction, extension, progId, WopiCapability.Invalid));
					if (SPWOPIHost.s_ActionEntryCache.Count < 20000)
					{
						SPWOPIHost.s_ActionEntryCache.AddOrUpdate(actionEntryCacheKey, entry, (string k, ActionEntry oldEntry) => entry);
					}
					else if (!SPWOPIHost.s_ActionEntryCacheOverflowLogged)
					{
						ULS.SendTraceTag(21313541U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "ActionEntryCache overflow, current size: {0}", new object[] { SPWOPIHost.s_ActionEntryCache.Count });
						SPWOPIHost.s_ActionEntryCacheOverflowLogged = true;
					}
				}
				if (entry == null)
				{
					return false;
				}
			}
			else if (SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(string.Empty, wopizone, wopiAction, extension, progId, WopiCapability.Invalid)) == null)
			{
				return false;
			}
			return (!SPWOPIHost.IsSuppressed(extension, wopiAction) && !SPWOPIHost.IsSuppressed(progId, wopiAction)) || isShareByLinkRequest;
		}

		// Token: 0x06014EE2 RID: 85730 RVA: 0x00812D90 File Offset: 0x00810F90
		private static bool TryParseFileRep(string representation, out Guid siteId, out Guid webId, out Guid fileId, out Guid folderId, out bool isFolder)
		{
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWOPIHost.TryParseFileRep()", TaggingUtilities.ReserveTag(5636615U), TaggingUtilities.ReserveTag(5636616U), TaggingUtilities.ReserveTag(5636617U), SPLogType.Engagement, null))
			{
				try
				{
					string text = SPHttpUtility.UrlKeyValueDecode(representation);
					siteId = Guid.Empty;
					webId = Guid.Empty;
					fileId = Guid.Empty;
					folderId = Guid.Empty;
					isFolder = false;
					if (string.IsNullOrEmpty(text))
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636618U), "Decoded URL from representation is null or empty. [Representation: " + representation + "]", null);
						flag = false;
					}
					else if (text.Length != 100)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636619U), "Decoded URL length is incorrect. [Decoded URL: " + text + "]", null);
						flag = false;
					}
					else
					{
						isFolder = false;
						string text2 = string.Empty;
						if (text.StartsWith("O", StringComparison.OrdinalIgnoreCase))
						{
							isFolder = true;
							text2 = text.Substring("O".Length);
						}
						else
						{
							if (!text.StartsWith("F", StringComparison.OrdinalIgnoreCase))
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636620U), "Parsing function only works for files or folders. [Decoded URL: " + text + "]", null);
								return false;
							}
							isFolder = false;
							text2 = text.Substring("F".Length);
						}
						Guid[] array = new Guid[3];
						for (int i = 0; i < array.Length; i++)
						{
							int num = text2.IndexOf('m');
							if (num != 32)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636621U), "GUID is malformed; not 32 characters long. [Suffix string: " + text2 + "]", null);
								return false;
							}
							string text3 = text2.Substring(0, num);
							try
							{
								array[i] = new Guid(text3);
							}
							catch (FormatException)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5636622U), "GUID is bad. [GUID string: " + text3 + "]", null);
								return false;
							}
							text2 = text2.Substring(num + 1);
						}
						siteId = array[0];
						webId = array[1];
						if (isFolder)
						{
							folderId = array[2];
						}
						else
						{
							fileId = array[2];
						}
						spreliabilityMonitor.Success(null);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06014EE3 RID: 85731 RVA: 0x00813054 File Offset: 0x00811254
		internal static bool IsWopiAppOverrideEnabled()
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SPWOPIHost.DebugOnlyWACTokenBypassKillSwitch, "11/24/2017", "use DebugOnlyWACTokenBypass KillSwitch") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyWACTokenBypass))
			{
				flag = true;
			}
			ULS.SendTraceTag(2122894U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "SPWOPIHost.IsWopiAppOverrideEnabled - " + flag);
			return flag;
		}

		// Token: 0x06014EE4 RID: 85732 RVA: 0x008130B8 File Offset: 0x008112B8
		internal static void DoWopiAppOverride(string wopiTarget, out string newWopiTarget)
		{
			newWopiTarget = wopiTarget;
			string text = HttpContext.Current.Request.Params["wachost"];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			Uri uri = null;
			try
			{
				uri = new Uri(text);
			}
			catch (UriFormatException)
			{
			}
			if (uri == null)
			{
				try
				{
					uri = new Uri("http://" + text);
				}
				catch (UriFormatException)
				{
				}
			}
			Uri uri2 = new Uri(wopiTarget);
			if (!string.IsNullOrEmpty(wopiTarget) && uri != null && uri.IsAbsoluteUri)
			{
				Uri uri3 = new Uri(uri, uri2.PathAndQuery);
				newWopiTarget = uri3.ToString();
			}
			ULS.SendTraceTag(2122895U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.VerboseEx, "Since SPWOPIHost.IsWopiAppOverrideEnabled is true, wopiTarget was modified from - " + wopiTarget + " to " + newWopiTarget);
		}

		// Token: 0x06014EE5 RID: 85733 RVA: 0x00813190 File Offset: 0x00811390
		internal static string GetHostRestUrl(SPFile file)
		{
			if (file == null)
			{
				return string.Empty;
			}
			if (!SPWOPIHost.IsWOPIEnabled(file, SPWOPIAction.Rest))
			{
				return string.Empty;
			}
			string text = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(file.Web.Url, "_vti_bin/ExcelRest.aspx"), file.Url);
			return SPHttpUtility.UrlPathEncode(text, true, true);
		}

		// Token: 0x06014EE6 RID: 85734 RVA: 0x008131E0 File Offset: 0x008113E0
		internal static bool TryCreateProxyRequest(HttpContext context, string url, string accessToken, long accessTokenTtl, out HttpWebRequest proxyRequest)
		{
			proxyRequest = null;
			string text = context.Request.Params["framemode"] ?? string.Empty;
			if (text.Equals("proxy", StringComparison.OrdinalIgnoreCase))
			{
				proxyRequest = WopiOM.CreateProxyRequest(context, url, accessToken, accessTokenTtl);
			}
			if (proxyRequest != null)
			{
				SPWOPIHost.SetProxyRequestTimeout(proxyRequest);
				if (SPMonitoredScope.Current != null)
				{
					proxyRequest.Headers["X-CorrelationId"] = SPMonitoredScope.Current.Id.ToString();
				}
			}
			return proxyRequest != null;
		}

		// Token: 0x06014EE7 RID: 85735 RVA: 0x00813274 File Offset: 0x00811474
		internal static void SetProxyRequestTimeout(WebRequest request)
		{
			int proxyRequestTimeout = SPWOPIHost.GetProxyRequestTimeout();
			if (proxyRequestTimeout > 0)
			{
				request.Timeout = proxyRequestTimeout;
				ULS.SendTraceTag(8230724U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost.SetProxyRequestTimeout: Setting proxy request timeout to: {0}", new object[] { proxyRequestTimeout });
			}
		}

		// Token: 0x06014EE8 RID: 85736 RVA: 0x008132BC File Offset: 0x008114BC
		private static int GetProxyRequestTimeout()
		{
			int? num = SPFarm.Local.Properties["WopiProxyRequestTimeout"] as int?;
			if (num == null)
			{
				return 0;
			}
			return num.GetValueOrDefault();
		}

		// Token: 0x06014EE9 RID: 85737 RVA: 0x008132FC File Offset: 0x008114FC
		internal static bool TryGetObjectInfo(object fileOrFolderObject, out SPWeb web, out string itemUrl, out string itemName, out string progID)
		{
			web = null;
			itemUrl = string.Empty;
			itemName = string.Empty;
			progID = string.Empty;
			SPFile spfile = fileOrFolderObject as SPFile;
			SPFolder spfolder = fileOrFolderObject as SPFolder;
			if (spfile == null && spfolder == null)
			{
				return false;
			}
			if (spfile != null)
			{
				web = spfile.Web;
				itemUrl = spfile.Url;
				itemName = spfile.Name;
				progID = spfile.ProgID;
			}
			else
			{
				web = spfolder.ParentWeb;
				itemUrl = spfolder.Url;
				itemName = spfolder.Name;
				progID = (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(spfolder) ? "OneNote.Notebook" : spfolder.ProgID);
			}
			return true;
		}

		// Token: 0x06014EEA RID: 85738 RVA: 0x0081338F File Offset: 0x0081158F
		private static bool IsShareByLinkGuestUser(SPWeb web)
		{
			return web != null && web.CurrentUser != null && web.CurrentUser.IsShareByLinkGuestUser;
		}

		// Token: 0x06014EEB RID: 85739 RVA: 0x008133A9 File Offset: 0x008115A9
		private static bool IsEmailAuthenticationGuestUser(SPWeb web)
		{
			return (web == null || web.CurrentUser == null) && false;
		}

		// Token: 0x06014EEC RID: 85740 RVA: 0x008133B9 File Offset: 0x008115B9
		private static void FixUpProgId(ref string progId, SPWOPIAction action)
		{
			if (action == SPWOPIAction.LegacyWebService)
			{
				progId = "Excel.LegacyWebService";
			}
			if (string.IsNullOrEmpty(progId))
			{
				progId = "OneNote.Notebook";
			}
		}

		// Token: 0x06014EED RID: 85741 RVA: 0x008133D8 File Offset: 0x008115D8
		internal static string GetHomeUrlForFile(SPFile file, bool isAttachment)
		{
			SPWeb web = file.Web;
			string text = string.Empty;
			SPList splist = file.DocumentLibrary ?? file.GetContainingList();
			if (splist == null)
			{
				ULS.SendTraceTag(2394000U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetHomeUrlForFile: No containing SPList for file {0}", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
				return string.Empty;
			}
			if (SPKillSwitch.IsActivated(SPWOPIHost.NoCheckSIteAssetLibraryKillSwitch, "03/25/2016", "Don't check Asset Library") && web.SiteAssetsLibrary != null && splist.ID == web.SiteAssetsLibrary.ID)
			{
				text = web.ServerRelativeUrl;
			}
			else
			{
				SPFolder spfolder;
				if (!SPKillSwitch.IsActivated(SPWOPIHost.PerfImprovementKillSwitch, "03/25/2016", "WAC perf improvement"))
				{
					text = splist.RootFolderUrl;
					spfolder = file.CachedParentFolder;
				}
				else
				{
					text = splist.DefaultViewUrl;
					spfolder = file.ParentFolder;
				}
				bool flag = false;
				if (!SPKillSwitch.IsActivated(SPWOPIHost.FixDocsetUrlKillSwitch, "10/20/2016", "FixDocsetUrl"))
				{
					flag = spfolder != null && spfolder.Exists && splist.ContentTypesEnabled && !string.IsNullOrEmpty(spfolder.ProgID) && spfolder.ProgID.Equals("Sharepoint.DocumentSet", StringComparison.Ordinal);
					if (flag)
					{
						string serverRedirectedUrl = spfolder.Item.ServerRedirectedUrl;
						if (!string.IsNullOrEmpty(serverRedirectedUrl))
						{
							text = serverRedirectedUrl;
						}
						else
						{
							flag = false;
						}
					}
				}
				if (!flag && spfolder != splist.RootFolder && !isAttachment)
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "RootFolder", spfolder.ServerRelativeUrl);
				}
			}
			return text;
		}

		// Token: 0x06014EEE RID: 85742 RVA: 0x00813544 File Offset: 0x00811744
		internal static string GetHomeUrlForFolder(SPFolder folder, bool bBindingFail = false)
		{
			SPWeb parentWeb = folder.ParentWeb;
			string text = string.Empty;
			if (folder.DocumentLibrary == null)
			{
				ULS.SendTraceTag(2394001U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "TryGetRedirectUrlForFolder: No DocumentLibrary for folder {0}", new object[] { SPWOPIHostUtility.ContextUriForLogging(SPAlternateUrl.ContextUri) });
				return string.Empty;
			}
			if (!bBindingFail && parentWeb.SiteAssetsLibrary != null && folder.DocumentLibrary.ID == parentWeb.SiteAssetsLibrary.ID)
			{
				text = parentWeb.ServerRelativeUrl;
			}
			else
			{
				text = folder.DocumentLibrary.DefaultViewUrl;
				if (folder.ParentFolder != folder.DocumentLibrary.RootFolder)
				{
					text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "RootFolder", folder.ParentFolder.ServerRelativeUrl);
				}
			}
			return text;
		}

		// Token: 0x06014EEF RID: 85743 RVA: 0x00813600 File Offset: 0x00811800
		internal static void GetWopiRedirectXml(out string xml)
		{
			xml = string.Empty;
			SPWOPIHost.AttemptedGetWopiRedirectXml = true;
			if (SPFileUrlRedirectManager.Local == null || !SPFileUrlRedirectManager.HasWopiBinding())
			{
				return;
			}
			WopiZone wopizone = SPFileUrlRedirectManager.Local.WOPIZone;
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			foreach (ActionEntry actionEntry in SPWOPIHost.DiscoveryActionEntries)
			{
				if (actionEntry.Zone == wopizone && (actionEntry.Action == WopiAction.View || actionEntry.ClaimsDefault || actionEntry.Action == WopiAction.EditNew))
				{
					bool flag = !string.IsNullOrEmpty(actionEntry.Extension);
					string text = (flag ? actionEntry.Extension : actionEntry.ProgId);
					if (!SPWOPIHost.IsSuppressed(text, actionEntry.Action))
					{
						dictionary[text.ToUpperInvariant()] = flag;
					}
				}
			}
			if (dictionary.Count == 0)
			{
				return;
			}
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
				{
					spxmlTextWriter.WriteStartDocument();
					spxmlTextWriter.WriteStartElement("ServerFiles");
					foreach (string text2 in dictionary.Keys)
					{
						bool flag2 = dictionary[text2];
						string text3 = (flag2 ? text2 : string.Empty);
						string text4 = (flag2 ? string.Empty : text2);
						string text5 = SPWOPIHost.GetWOPIRedirectUrl(text3, text4, SPTypeOfRedirect.None);
						string wopiredirectUrl = SPWOPIHost.GetWOPIRedirectUrl(text3, text4, SPTypeOfRedirect.GetCreateRedirect);
						if (!string.IsNullOrEmpty(text5) || !string.IsNullOrEmpty(wopiredirectUrl))
						{
							spxmlTextWriter.WriteStartElement("Mapping");
							if (!string.IsNullOrEmpty(text3))
							{
								spxmlTextWriter.WriteAttributeString("FileExtension", text3);
							}
							if (!string.IsNullOrEmpty(text4))
							{
								spxmlTextWriter.WriteAttributeString("ProgId", text4);
							}
							if (!string.IsNullOrEmpty(text5))
							{
								string appName = SPWOPIHost.GetAppName(text3, text4);
								if (!SPKillSwitch.IsActivated(SPWOPIHost.MoveToDocAspxKillSwitch, "08/13/2017", "Use doc.aspx endpoint"))
								{
									if ((appName == "ms-powerpoint" && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WebEqualOneRedirectToDocAspx)) || SPWOPIHost.ToDocAspxKillSwitchCheck(appName, text3, text4, false))
									{
										text5 = text5.Replace("/WopiFrame.aspx", "/Doc.aspx");
										if (appName != "ms-excel" && appName != "ms-word")
										{
											text5 = text5.Replace("action=default", "action=edit");
										}
										text5 = text5 + "&" + SPWOPIHost.s_MobileRedirect + "=true";
									}
									else if (appName == "ms-visio")
									{
										text5 = text5.Replace("/WopiFrame.aspx", "/Doc.aspx");
									}
								}
								spxmlTextWriter.WriteAttributeString("RedirectUrlTemplate", text5);
							}
							if (!string.IsNullOrEmpty(wopiredirectUrl))
							{
								spxmlTextWriter.WriteAttributeString("CreateRedirectUrlTemplate", wopiredirectUrl);
							}
							spxmlTextWriter.WriteAttributeString("NoGetRedirect", "TRUE");
							spxmlTextWriter.WriteEndElement();
						}
					}
					spxmlTextWriter.WriteEndElement();
					spxmlTextWriter.WriteEndDocument();
					spxmlTextWriter.Flush();
					xml = spchunkedStringBuffer.ToString();
				}
			}
		}

		// Token: 0x06014EF0 RID: 85744 RVA: 0x00813974 File Offset: 0x00811B74
		internal static bool HasViewListItems(SPBasePermissions perms)
		{
			return (perms & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems;
		}

		// Token: 0x06014EF1 RID: 85745 RVA: 0x0081397E File Offset: 0x00811B7E
		internal static bool HasOpenItems(SPBasePermissions perms)
		{
			return (perms & SPBasePermissions.OpenItems) == SPBasePermissions.OpenItems;
		}

		// Token: 0x06014EF2 RID: 85746 RVA: 0x0081398A File Offset: 0x00811B8A
		internal static bool HasReviewListItems(SPBasePermissions perms)
		{
			return (perms & SPBasePermissions.ReviewListItems) == SPBasePermissions.ReviewListItems;
		}

		// Token: 0x06014EF3 RID: 85747 RVA: 0x0081399C File Offset: 0x00811B9C
		internal static bool PermsValidForRead(SPBasePermissions perms)
		{
			return SPWOPIHost.HasViewListItems(perms) || SPWOPIHost.HasOpenItems(perms);
		}

		// Token: 0x06014EF4 RID: 85748 RVA: 0x008139AE File Offset: 0x00811BAE
		internal static bool PermsValidForReview(SPBasePermissions perms)
		{
			return SPWOPIHost.PermsValidForWrite(perms) || SPWOPIHost.HasReviewListItems(perms);
		}

		// Token: 0x06014EF5 RID: 85749 RVA: 0x008139C0 File Offset: 0x00811BC0
		internal static bool PermsValidForWrite(SPBasePermissions perms)
		{
			return (perms & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
		}

		// Token: 0x06014EF6 RID: 85750 RVA: 0x008139CC File Offset: 0x00811BCC
		internal static SPInformationRightsManagementSettings GetIrmSettings(SPList list)
		{
			if (list == null)
			{
				ULS.SendTraceTag(2412819U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Can't get IRM Settings for null list");
				return null;
			}
			SPInformationRightsManagementSettings spinformationRightsManagementSettings;
			try
			{
				spinformationRightsManagementSettings = list.InformationRightsManagementSettings;
			}
			catch (NotSupportedException ex)
			{
				ULS.SendTraceTag(2412820U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "IRM Settings are not supported on this list [ID: {0}].  \n{1}", new object[] { list.ID, ex });
				spinformationRightsManagementSettings = null;
			}
			return spinformationRightsManagementSettings;
		}

		// Token: 0x06014EF7 RID: 85751 RVA: 0x00813A44 File Offset: 0x00811C44
		internal static SPEffectiveInformationRightsManagementSettings GetIrmSettings(SPFile file)
		{
			if (file == null)
			{
				ULS.SendTraceTag(8943809U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Can't get IRM Settings for null file");
				return null;
			}
			return file.EffectiveInformationRightsManagementSettings;
		}

		// Token: 0x06014EF8 RID: 85752 RVA: 0x00813A68 File Offset: 0x00811C68
		internal static bool IsWacDisabledDueToIrm(SPList list)
		{
			SPInformationRightsManagementSettings irmSettings = SPWOPIHost.GetIrmSettings(list);
			return irmSettings != null && irmSettings.DisableDocumentBrowserView;
		}

		// Token: 0x06014EF9 RID: 85753 RVA: 0x00813A88 File Offset: 0x00811C88
		internal static bool IsWacDisabledDueToIrm(SPFile file)
		{
			SPEffectiveInformationRightsManagementSettings irmSettings = SPWOPIHost.GetIrmSettings(file);
			return irmSettings != null && irmSettings.DisableDocumentBrowserView;
		}

		// Token: 0x06014EFA RID: 85754 RVA: 0x00813AA8 File Offset: 0x00811CA8
		internal static string GetWopiUrlForAction(SPWOPIAction wopiAction)
		{
			string text = null;
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null)
			{
				text = contextUri.OriginalString;
				if (!string.IsNullOrEmpty(text))
				{
					bool flag = false;
					text = text.Split(new char[] { '?' })[0];
					if (!string.IsNullOrEmpty(text))
					{
						NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(contextUri.Query);
						if (nameValueCollection != null)
						{
							string text2 = "?";
							foreach (object obj in nameValueCollection)
							{
								string text3 = (string)obj;
								if (!string.IsNullOrEmpty(text3))
								{
									string text4 = nameValueCollection[text3];
									if (string.Compare(text3, "action", StringComparison.OrdinalIgnoreCase) == 0)
									{
										flag = true;
										text4 = wopiAction.ToString();
									}
									text = text + text2 + SPHttpUtility.UrlKeyValueEncode(text3, text4);
									text2 = "&";
								}
							}
						}
					}
					if (!flag)
					{
						text = null;
					}
				}
			}
			return text;
		}

		// Token: 0x06014EFB RID: 85755 RVA: 0x00813BB4 File Offset: 0x00811DB4
		internal static string GetWOPIRestrictedTargetUrl(object spFileOrFolder, SPWOPIFrameAction frameAction)
		{
			SPFile spfile = spFileOrFolder as SPFile;
			SPFolder spfolder = spFileOrFolder as SPFolder;
			if (spfile == null && spfolder == null)
			{
				ULS.SendTraceTag(2990611U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Invalid spFileOrFolder: {0}", new object[] { spFileOrFolder });
				return string.Empty;
			}
			SPWOPIAction spwopiaction;
			string text;
			switch (frameAction)
			{
			case SPWOPIFrameAction.Syndicate:
				spwopiaction = SPWOPIAction.Syndicate;
				text = "SYNDICATE";
				break;
			case SPWOPIFrameAction.LegacyWebService:
				spwopiaction = SPWOPIAction.LegacyWebService;
				text = "LEGACYWEBSERVICE";
				break;
			default:
				ULS.SendTraceTag(2990612U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Invalid SPWOPIAction: {0}", new object[] { frameAction });
				return string.Empty;
			}
			SPWeb spweb = ((spfile != null) ? spfile.Web : spfolder.ParentWeb);
			SPRegionalSettings spregionalSettings = null;
			try
			{
				if (spweb.CurrentUser != null && spweb.CurrentUser.RegionalSettings != null)
				{
					spregionalSettings = spweb.CurrentUser.RegionalSettings;
				}
				else
				{
					spregionalSettings = spweb.RegionalSettings;
				}
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(2990613U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Unexpected exception trying to get SPRegionalSettings: {0}", new object[] { ex });
			}
			string text2;
			string text3;
			string text4;
			long num;
			string text5;
			string text6;
			if (!SPWOPIHost.GetWOPITargetInternal(HttpContext.Current, spweb, ref spFileOrFolder, ref spwopiaction, spregionalSettings, text, out text2, out text3, out text4, out num, out text5, out text6))
			{
				ULS.SendTraceTag(2990615U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "GetWOPIRestrictedTargetUrl: Failed to get WOPI target. Error message: '{0}", new object[] { text5 });
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(text4))
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "{0}&{1}={2}&{3}={4}", new object[]
				{
					text2,
					"access_token",
					SPHttpUtility.UrlKeyValueEncode(text4),
					"access_token_ttl",
					num
				});
			}
			ULS.SendTraceTag(2990617U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "GetWOPIRestrictedTargetUrl: Generated WOPI app url: '{0}", new object[] { text2 });
			return text2;
		}

		// Token: 0x06014EFC RID: 85756 RVA: 0x00813DB0 File Offset: 0x00811FB0
		internal static bool IsWopiFileUrl(string url)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			string text = "/_vti_bin/wopi.ashx/files/";
			return url.Contains(text);
		}

		// Token: 0x06014EFD RID: 85757 RVA: 0x00813DD8 File Offset: 0x00811FD8
		internal static bool IsWopiFrameOrDurableLinkUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return false;
			}
			int num = url.IndexOf("?", StringComparison.InvariantCulture);
			string text = url;
			string text2 = string.Empty;
			string text3 = "d=w";
			if (num >= 0)
			{
				text = url.Substring(0, num);
				text2 = url.Substring(num);
			}
			return text.EndsWith("WopiFrame.aspx", StringComparison.OrdinalIgnoreCase) || text.EndsWith("WopiFrame2.aspx", StringComparison.OrdinalIgnoreCase) || text2.IndexOf(text3, StringComparison.OrdinalIgnoreCase) != -1;
		}

		// Token: 0x06014EFE RID: 85758 RVA: 0x00813E4C File Offset: 0x0081204C
		internal static string GetWopiQueryStringValue(string url, string key)
		{
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			int num = url.IndexOf("?", StringComparison.InvariantCulture);
			if (num == -1)
			{
				return null;
			}
			int num2 = url.IndexOf(key + "=", num, StringComparison.InvariantCulture);
			if (num2 == -1)
			{
				return null;
			}
			string text = url.Substring(num2 + key.Length + 1);
			int num3 = text.IndexOf("&");
			if (num3 != -1)
			{
				text = text.Substring(0, num3);
			}
			return text;
		}

		// Token: 0x06014EFF RID: 85759 RVA: 0x00813EBC File Offset: 0x008120BC
		internal static string GetWopiSourceDocumentFromQuery(string docUrl)
		{
			string text = SPWOPIHost.GetWopiQueryStringValue(docUrl, "sourcedoc");
			if (string.IsNullOrEmpty(text))
			{
				text = SPWOPIHost.GetWopiQueryStringValue(docUrl, "d");
			}
			return text;
		}

		// Token: 0x06014F00 RID: 85760 RVA: 0x00813EEC File Offset: 0x008120EC
		private static bool IsEmbeddingPageOriginInAllowedlist(string embeddingPageOrigin)
		{
			int num = SPWOPIHost.s_TrustedEmbeddingPageOrigins.Length;
			for (int i = 0; i < num; i++)
			{
				if (!string.IsNullOrEmpty(SPWOPIHost.s_TrustedEmbeddingPageOrigins[i]))
				{
					ULS.SendTraceTag(22333020U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "Matching {0} and {1}", new object[]
					{
						embeddingPageOrigin,
						SPWOPIHost.s_TrustedEmbeddingPageOrigins[i]
					});
					if (embeddingPageOrigin.Equals(SPWOPIHost.s_TrustedEmbeddingPageOrigins[i], StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(22333021U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Found EmbeddingPageOrigin in Allowed list : {0}", new object[] { embeddingPageOrigin });
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06014F01 RID: 85761 RVA: 0x00813F7C File Offset: 0x0081217C
		private static bool IsValidEmbeddingPageOriginAndSessionInfo(string embeddingPageOrigin, string embeddingPageSessionInfo, string webUrl)
		{
			if (string.IsNullOrEmpty(embeddingPageOrigin) || string.IsNullOrEmpty(embeddingPageSessionInfo))
			{
				return false;
			}
			if (SPAppRequestContext.Current != null && SPWOPIHost.IsPreAuthWopiFeatureEnabled && SPWOPIHost.IsPreAuthWopiEmbedPageFeatureEnabled)
			{
				ULS.SendTraceTag(21284240U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Found Valid EmbeddingPageOrigin, EmbeddingPageSessionInfo in SPAppRequestContext:{0}", new object[] { embeddingPageOrigin });
				return true;
			}
			if (SPAppRequestContext.Current != null)
			{
				return false;
			}
			if (SPSite.ValidateDomainCompatibility(embeddingPageOrigin, webUrl) || SPWOPIHost.IsEmbeddingPageOriginInAllowedlist(embeddingPageOrigin))
			{
				ULS.SendTraceTag(21284241U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Found Valid EmbeddingPageOrigin, EmbeddingPageSessionInfo in Non-SPAppRequestContext:{0}", new object[] { embeddingPageOrigin });
				return true;
			}
			ULS.SendTraceTag(21284242U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "Mismatch EmbeddingPageOrigin, File domian url in Non-SPAppRequestContext:{0}, {1}", new object[] { embeddingPageOrigin, webUrl });
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Mismatch between Embedding Origin and File domain", new object[0]));
		}

		// Token: 0x06014F02 RID: 85762 RVA: 0x00814054 File Offset: 0x00812254
		internal static List<SPWOPIWebAppProperties> GetWebApplicationUrlsInternal(string appNames, string actions)
		{
			List<SPWOPIWebAppProperties> list = new List<SPWOPIWebAppProperties>();
			using (new SPReliabilityMonitor("GetWebApplicationUrlsInternal", TaggingUtilities.ReserveTag(22110807U), TaggingUtilities.ReserveTag(22110808U), TaggingUtilities.ReserveTag(22110809U), SPLogType.Engagement, null))
			{
				if (!SPFileUrlRedirectManager.HasWopiBinding() || string.IsNullOrEmpty(appNames) || string.IsNullOrEmpty(actions))
				{
					ULS.SendTraceTag(22110810U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWebApplicationUrlsInternal is called on environment no wopibinding enabled or argument is null.");
					return list;
				}
				string[] array = appNames.Split(new char[] { ',' });
				string[] array2 = actions.Split(new char[] { ',' });
				WopiZone wopizone = SPWOPIHost.GetWOPIZone();
				foreach (string text in array)
				{
					SPWOPIWebAppProperties spwopiwebAppProperties = new SPWOPIWebAppProperties();
					spwopiwebAppProperties.App = text;
					List<SPWebAppUrlsByAction> list2 = new List<SPWebAppUrlsByAction>();
					foreach (string text2 in array2)
					{
						SPWOPIAction spwopiaction = (SPWOPIAction)int.Parse(text2);
						WopiAction wopiAction = SPWOPIHost.GetWopiAction(string.Empty, string.Empty, spwopiaction, WopiAction.View);
						list2.Add(new SPWebAppUrlsByAction
						{
							Action = wopiAction.ToString(),
							UrlsByExt = SPWOPIHost.GetWebAppUrlsByAction(wopizone, text, wopiAction)
						});
					}
					if (!SPKillSwitch.IsActivated(SPWOPIHost.UseDiscoveryBootstrapperUrlKillSwitch, "3/02/2018", "API return WAC CDN from Discovery killswitch."))
					{
						spwopiwebAppProperties.BootstrapperUrl = SPWOPIHost.GetWebAppBootStrapperUrl(wopizone, text, WopiAction.Edit);
					}
					spwopiwebAppProperties.ListByAction = list2;
					list.Add(spwopiwebAppProperties);
				}
			}
			return list;
		}

		// Token: 0x06014F03 RID: 85763 RVA: 0x0081420C File Offset: 0x0081240C
		internal static string GetEnvironment()
		{
			string text = "none";
			string text2;
			string text3;
			int num;
			int num2;
			bool flag;
			if (SPUtility.TryGetGridInformation(SPFarm.Local, out text2, out text3, out num, out num2, out flag) && string.Equals(text2, "DataCenter", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(text3, "ProdBubble", StringComparison.OrdinalIgnoreCase))
				{
					text = "prodbubble";
				}
				else if (string.Equals(text3, "Prod", StringComparison.OrdinalIgnoreCase))
				{
					text = "prod";
				}
				else if (string.Equals(text3, "EDog", StringComparison.OrdinalIgnoreCase))
				{
					text = "edog";
				}
			}
			return text;
		}

		// Token: 0x06014F04 RID: 85764 RVA: 0x0081428C File Offset: 0x0081248C
		internal static string GetDefaultBootstrapperUrl(string env, string appName)
		{
			string text = string.Empty;
			if (appName.Equals("Word", StringComparison.InvariantCultureIgnoreCase))
			{
				if (env.Equals("edog", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "https://c1-word-view-df.cdn.office.net/wv/s/App_Scripts/word.boot.js";
				}
				else if (env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "https://c4-word-view-15.cdn.office.net/wv/s/App_Scripts/word.boot.js";
				}
				else
				{
					text = "https://c1-word-view-15.cdn.office.net/wv/s/App_Scripts/word.boot.js";
				}
			}
			else if (appName.Equals("PowerPoint", StringComparison.InvariantCultureIgnoreCase))
			{
				text = "https://contentstorage.osi.office.net/boot/powerpoint.boot.js";
			}
			else if (appName.Equals("Visio", StringComparison.InvariantCultureIgnoreCase))
			{
				if (env.Equals("edog", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "https://c2-visio-df.cdn.office.net/v/s/App_Scripts/visio.boot.js";
				}
				else if (env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "https://c4-visio-15.cdn.office.net/v/s/App_Scripts/visio.boot.js";
				}
				else
				{
					text = "https://c1-visio-15.cdn.office.net/v/s/App_Scripts/visio.boot.js";
				}
			}
			else if (appName.Equals("Excel", StringComparison.InvariantCultureIgnoreCase))
			{
				if (env.Equals("edog", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "https://c2-excel-df.cdn.office.net/x/s/_layouts/app_scripts/excel-boot.min.js";
				}
				else if (env.Equals("prodbubble", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "https://c4-excel-15.cdn.office.net/x/s/_layouts/App_Scripts/excel-boot.min.js";
				}
				else
				{
					text = "https://c1-excel-15.cdn.office.net/x/s/_layouts/App_Scripts/excel-boot.min.js";
				}
			}
			else
			{
				ULS.SendTraceTag(36579467U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Unexpected, "SPWopiHost - Unspecifined boot js url for app: {0} on env {1}", new object[] { appName, env });
			}
			return text;
		}

		// Token: 0x06014F05 RID: 85765 RVA: 0x008143B4 File Offset: 0x008125B4
		private static string GetWebAppBootStrapperUrl(WopiZone zone, string app, WopiAction wopiAction)
		{
			string text = string.Empty;
			ActionEntry actionEntry = SPWOPIHost.DiscoveryActionEntries.Find(ActionEntry.FindActionEntry(app, zone, wopiAction, string.Empty, string.Empty, WopiCapability.Invalid));
			if (actionEntry != null)
			{
				string environment = SPWOPIHost.GetEnvironment();
				if (environment.Equals("none", StringComparison.InvariantCultureIgnoreCase) || string.IsNullOrEmpty(actionEntry.BootstrapperUrl))
				{
					text = SPWOPIHost.GetDefaultBootstrapperUrl(string.Empty, app);
				}
				else
				{
					text = actionEntry.BootstrapperUrl;
				}
			}
			else
			{
				ULS.SendTraceTag(36579468U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWebAppBootStrapperUrl does not find any action entries for app {0}, zone {1} action {2}.", new object[]
				{
					app,
					zone,
					wopiAction.ToString()
				});
			}
			return text;
		}

		// Token: 0x06014F06 RID: 85766 RVA: 0x0081445C File Offset: 0x0081265C
		private static List<WebAppExtUrlPair> GetWebAppUrlsByAction(WopiZone zone, string app, WopiAction wopiAction)
		{
			List<WebAppExtUrlPair> list = new List<WebAppExtUrlPair>();
			List<ActionEntry> list2 = SPWOPIHost.DiscoveryActionEntries.FindAll(ActionEntry.FindActionEntry(app, zone, wopiAction, string.Empty, string.Empty, WopiCapability.Invalid));
			if (list2 == null || list2.Count == 0)
			{
				ULS.SendTraceTag(22110811U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "GetWebAppUrlsByAction does not find any action entries for app {0}, zone {1} action {2}.", new object[]
				{
					app,
					zone,
					wopiAction.ToString()
				});
				return list;
			}
			foreach (ActionEntry actionEntry in list2)
			{
				list.Add(new WebAppExtUrlPair
				{
					Ext = actionEntry.Extension,
					WacUrl = actionEntry.UrlSrc
				});
			}
			return list;
		}

		// Token: 0x06014F07 RID: 85767 RVA: 0x00814550 File Offset: 0x00812750
		private static bool IsValidAppForWopiOAuth()
		{
			string[] array = new string[] { "4345a7b9-9a63-4910-a426-35363201d503" };
			bool flag = false;
			if (SPAppRequestContext.Current == null)
			{
				ULS.SendTraceTag(36558087U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: SPAppRequestContext.Current is null.");
			}
			else if (string.IsNullOrWhiteSpace(SPAppRequestContext.Current.ClientId))
			{
				ULS.SendTraceTag(36558088U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: SPAppRequestContext.Current is empty.");
			}
			else if (array.Any<string>((string x) => SPAppRequestContext.Current.ClientId.Equals(x, StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(36558089U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: Client Id is whitelisted to use OAuth against WopiFrame / WopiDoc. Client Id : '{0}'.", new object[] { SPAppRequestContext.Current.ClientId });
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(36558090U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "SPWopiHost: Client Id is not whitelisted to use OAuth against WopiFrame / WopiDoc. Client Id : '{0}'.", new object[] { SPAppRequestContext.Current.ClientId });
			}
			return flag;
		}

		// Token: 0x06014F08 RID: 85768 RVA: 0x00814644 File Offset: 0x00812844
		internal static bool IsValidOAuthCall(out string errorMsg)
		{
			errorMsg = "";
			bool flag;
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				errorMsg = "User / App isn't authenticated.";
				ULS.SendTraceTag(35734016U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "SPWopiHost: User / App isn't authenciated. Transferring to error page.");
				flag = false;
			}
			else if (SPAppRequestContext.Current != null && SPWOPIHost.IsValidAppForWopiOAuth())
			{
				ULS.SendTraceTag(36558091U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWopiHost: This is a not a native app, but a client authorized to use OAuth on WopiFrame / WopiDoc.");
				flag = true;
			}
			else if (SPAppRequestContext.Current != null)
			{
				errorMsg = "Client is not whitelisted to use OAuth to call WopiFrame / WopiDoc.";
				string clientId = SPAppRequestContext.Current.ClientId;
				ULS.SendTraceTag(35734017U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWopiHost: This is not a native app. Hence it isn't whitelisted for OAuth to WopiFrame / WopiDoc. ClientId: '{0}'.", new object[] { clientId });
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(35734018U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "SPWopiHost: SpAPPRequestContext.Current is null. This is an OAuth call from a native app.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x06014F09 RID: 85769 RVA: 0x00814704 File Offset: 0x00812904
		internal static bool SuccessfulValidationsIfOAuthRequest(out string errorMsg)
		{
			errorMsg = "";
			bool flag;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenWopiOAuthSupport))
			{
				if (HttpContext.Current == null)
				{
					ULS.SendTraceTag(35734019U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "HttpContext.Current is null. Ignoring validations for OAuth request.");
					flag = true;
				}
				else if (!SPApplicationRequestHelper.IsOAuthRequest(HttpContext.Current))
				{
					ULS.SendTraceTag(35734020U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "This is not an OAuth call. Ignoring validations for OAuth request.");
					flag = true;
				}
				else if (!SPWOPIHost.IsValidOAuthCall(out errorMsg))
				{
					ULS.SendTraceTag(35734021U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Invalid OAuth call to WopiFrame / WopiDoc.");
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(35734022U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.High, "Valid OAuth call to WopiFrame / WopiDoc.");
					flag = true;
				}
			}
			else
			{
				ULS.SendTraceTag(35734023U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Medium, "AuthZenWopiOAuthSupport flight is disabled.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400D9D7 RID: 55767
		private const string WopiSessionContextCookieName = "WOPISessionContext";

		// Token: 0x0400D9D8 RID: 55768
		private const string CorrelationIdHeaderName = "X-CorrelationId";

		// Token: 0x0400D9D9 RID: 55769
		private const int ActionEntryCacheSizeLoggingThreshold = 20000;

		// Token: 0x0400D9DA RID: 55770
		internal const string WOPIFramePage = "WopiFrame.aspx";

		// Token: 0x0400D9DB RID: 55771
		internal const string DocAspxPage = "Doc.aspx";

		// Token: 0x0400D9DC RID: 55772
		internal const string WOPIEmbedFramePage = "WopiEmbedFrame.aspx";

		// Token: 0x0400D9DD RID: 55773
		internal const string PreAuthPage = "PreAuth.aspx";

		// Token: 0x0400D9DE RID: 55774
		internal const string WOPIFrameSecurePage = "WopiFrame2.aspx";

		// Token: 0x0400D9DF RID: 55775
		internal const string CreateNewDocumentPage = "CreateNewDocument.aspx";

		// Token: 0x0400D9E0 RID: 55776
		internal const string WOPISignInPage = "SignInRedirector.aspx";

		// Token: 0x0400D9E1 RID: 55777
		internal const string WOPISignInPageUrlParam = "RedirectUrl";

		// Token: 0x0400D9E2 RID: 55778
		internal const string FormsSignInPage = "/_forms/default.aspx";

		// Token: 0x0400D9E3 RID: 55779
		internal const string FormsSignInPageUrlParam = "ReturnUrl";

		// Token: 0x0400D9E4 RID: 55780
		internal const string OneNoteNotebookProgId = "OneNote.Notebook";

		// Token: 0x0400D9E5 RID: 55781
		internal const string ExcelLegacyWebServiceProgId = "Excel.LegacyWebService";

		// Token: 0x0400D9E6 RID: 55782
		internal const string ExcelLegacyWebServiceRestriction = "LEGACYWEBSERVICE";

		// Token: 0x0400D9E7 RID: 55783
		internal const string SyndicationRestriction = "SYNDICATE";

		// Token: 0x0400D9E8 RID: 55784
		internal const string c_strNoUniqueIdRedirect = "NoUniqueIdRedirect";

		// Token: 0x0400D9E9 RID: 55785
		private const string _wopiPath = "/_vti_bin/wopi.ashx";

		// Token: 0x0400D9EA RID: 55786
		private const string _wopiFileSubpath = "files/";

		// Token: 0x0400D9EB RID: 55787
		private const string _wopiFolderSubpath = "folders/";

		// Token: 0x0400D9EC RID: 55788
		private const string _documentTemplateIdName = "id";

		// Token: 0x0400D9ED RID: 55789
		internal const string _frameItemIdName = "sourcedoc";

		// Token: 0x0400D9EE RID: 55790
		private const string _frameActionName = "action";

		// Token: 0x0400D9EF RID: 55791
		private const string _frameSourceFieldForECB = "source={Source}";

		// Token: 0x0400D9F0 RID: 55792
		private const string _progIdName = "progid";

		// Token: 0x0400D9F1 RID: 55793
		private const string _frameModeName = "framemode";

		// Token: 0x0400D9F2 RID: 55794
		private const string _frameModeProxy = "proxy";

		// Token: 0x0400D9F3 RID: 55795
		private const string _enableRoamingParamName = "wdEnableRoaming";

		// Token: 0x0400D9F4 RID: 55796
		private const string _firstReleaseParamName = "wdFR";

		// Token: 0x0400D9F5 RID: 55797
		private const string _odbParamName = "wdODB";

		// Token: 0x0400D9F6 RID: 55798
		private const string _msccParamName = "mscc";

		// Token: 0x0400D9F7 RID: 55799
		private const string FileAbbr = "F";

		// Token: 0x0400D9F8 RID: 55800
		private const string FolderAbbr = "O";

		// Token: 0x0400D9F9 RID: 55801
		private const char FileRepDelimeter = 'm';

		// Token: 0x0400D9FA RID: 55802
		internal const string MainFileAttribute = "d";

		// Token: 0x0400D9FB RID: 55803
		private static List<ActionEntry> _discoveryActions = null;

		// Token: 0x0400D9FC RID: 55804
		private static long _discoveryVersion = (long)SPConstants.InvalidRowVersion;

		// Token: 0x0400D9FD RID: 55805
		private static char ApplicationContextSeparator = ';';

		// Token: 0x0400D9FE RID: 55806
		private static ConcurrentDictionary<string, ActionEntry> s_ActionEntryCache = new ConcurrentDictionary<string, ActionEntry>();

		// Token: 0x0400D9FF RID: 55807
		private static long s_ActionEntryCacheTimer = DateTime.UtcNow.AddMinutes(60.0).Ticks;

		// Token: 0x0400DA00 RID: 55808
		private static int s_ActionEntryCacheHit = 0;

		// Token: 0x0400DA01 RID: 55809
		private static int s_ActionEntryCacheMiss = 0;

		// Token: 0x0400DA02 RID: 55810
		private static object s_ActionEntryCacheLockObj = new object();

		// Token: 0x0400DA03 RID: 55811
		private static bool s_ActionEntryCacheOverflowLogged = false;

		// Token: 0x0400DA04 RID: 55812
		private static Guid UseItemPathKillSwitchId = new Guid("FDB6A316-259C-442F-9036-D67E9124FEE8");

		// Token: 0x0400DA05 RID: 55813
		private static Guid ReturnFirstReleaseSwitchId = new Guid("66947112-6460-42D0-82DC-93AC54900AAB");

		// Token: 0x0400DA06 RID: 55814
		private static Guid ReturnENGBKillSwitch = new Guid("35F581C2-C4F9-4382-A449-24B68E569B25");

		// Token: 0x0400DA07 RID: 55815
		private static Guid ReturnLocaleKillSwitch = new Guid("11DE26D8-B056-49A2-B77F-D8353A550F7F");

		// Token: 0x0400DA08 RID: 55816
		private static readonly Guid AddMsccQueryStrKillSwitchId = new Guid("67A384BD-EC49-4E1E-8963-717ACAA3E80D");

		// Token: 0x0400DA09 RID: 55817
		internal static readonly Guid MoveToDocAspxKillSwitch = new Guid("3F2F451C-2088-4641-9F16-AA494FD03BC5");

		// Token: 0x0400DA0A RID: 55818
		internal static readonly Guid WopiTokenConsolidationFeature = new Guid("0fed5c79-8fa1-4dd8-a971-932aaf896c14");

		// Token: 0x0400DA0B RID: 55819
		internal static readonly Guid WopiTokenCreationForConsolidationFeature = new Guid("f3a9e837-4528-44dd-adb9-3820896ec3e7");

		// Token: 0x0400DA0C RID: 55820
		internal static readonly Guid WopiAppOnlyTokenFeature = new Guid("3bd21e08-3575-4f58-ad11-a4ab085237af");

		// Token: 0x0400DA0D RID: 55821
		internal static readonly Guid QueryStringUpdateKillSwitch = new Guid("336B37E0-5815-4E86-B5BD-F01A40CD646C");

		// Token: 0x0400DA0E RID: 55822
		internal static readonly Guid DebugOnlyWACTokenBypassKillSwitch = new Guid("0EBC7F8E-F754-4585-89AE-61087F0E7690");

		// Token: 0x0400DA0F RID: 55823
		internal static readonly Guid BlockAcessPolicyKillSwitch = new Guid("25b3f4a8-63f8-4977-aa7f-cecc068d3c89");

		// Token: 0x0400DA10 RID: 55824
		internal static readonly Guid UseDiscoveryBootstrapperUrlKillSwitch = new Guid("15EDDEDF-F04D-4086-9629-61D811332876");

		// Token: 0x0400DA11 RID: 55825
		internal static readonly Guid DoNotCheckTenantIdKillSwitch = new Guid("D2C1C2FF-E3D7-4CB7-8DA3-D8B903A3123A");

		// Token: 0x0400DA12 RID: 55826
		internal static readonly Guid AllowEmbedViewEditKillSwitch = new Guid("4AB8CC95-CE5F-42E3-8408-91FC5A58FBD0");

		// Token: 0x0400DA13 RID: 55827
		internal static readonly Guid Doc2PageKillSwitch = new Guid("418817EF-C93F-4909-BB60-4FED7C94988D");

		// Token: 0x0400DA14 RID: 55828
		internal static readonly Guid AppNameCheckKillSwitch = new Guid("8055006D-8A10-4900-8317-201A30405B39");

		// Token: 0x0400DA15 RID: 55829
		internal static readonly Guid WordToDocAspxKillSwitch = new Guid("88E16BF7-E8BC-4ABA-ABE7-001818C101E8");

		// Token: 0x0400DA16 RID: 55830
		internal static readonly Guid PPTXToDocAspxKillSwitch = new Guid("77A21EA2-30E7-45D1-B0AF-A2D077987565");

		// Token: 0x0400DA17 RID: 55831
		internal static readonly Guid ExcelToDocAspxKillSwitch = new Guid("57F7A161-5FE9-4E3C-A822-58F45D1EE64F");

		// Token: 0x0400DA18 RID: 55832
		internal static readonly Guid VisioToDocAspxKillSwitch = new Guid("672514A8-4390-4DBF-A607-104A86DC22BE");

		// Token: 0x0400DA19 RID: 55833
		internal static readonly Guid FixShareLinkActionKillSwitch = new Guid("7B44E772-EFA0-443A-A87A-7117B519546C");

		// Token: 0x0400DA1A RID: 55834
		internal static readonly Guid AddHidKillSwitch = new Guid("2F5B83AB-DA09-4FC3-A2F0-E4CC93F5DC59");

		// Token: 0x0400DA1B RID: 55835
		private static readonly string[] s_TrustedEmbeddingPageOrigins = new string[]
		{
			"https://app.powerbi.de", "https://app.powerbigov.us", "https://app.powerbi.cn", "https://app.powerbi.com", "https://dxt.powerbi.com", "https://msit.powerbi.com", "https://portal.analysis.windows-int.net", "https://powerbi-df.analysis-df.windows.net", "https://powerbi-wow-int3.analysis-df.windows.net", "https://embedded.powerbi.com",
			"https://embedded.powerbigov.us", "https://embedded.powerbi.cn", "https://embedded.powerbi.de", "https://app.L4.powerbigov.us", "https://app.L5.powerbigov.us", "https://embedded.L4.powerbigov.us", "https://embedded.L5.powerbigov.us", "ms-pbi://pbi.microsoft.com"
		};

		// Token: 0x0400DA1C RID: 55836
		private static Dictionary<string, SPWOPIAction> _actionMap = SPWOPIHost.LoadActionMap();

		// Token: 0x0400DA1D RID: 55837
		private static Dictionary<SPWOPIAction, string> _actionReverseMap = SPWOPIHost.LoadActionReverseMap();

		// Token: 0x0400DA1E RID: 55838
		private static readonly Guid KillSwitchVisioEditLicense = new Guid("75d2f2a7-baaa-4fe4-a315-d9c10a9f33ae");

		// Token: 0x0400DA1F RID: 55839
		internal static Guid UseDecodedUrrlKillSwitchId = new Guid("FE5966F0-6D88-45EC-9009-DDF52A411820");

		// Token: 0x0400DA20 RID: 55840
		private static readonly Guid ABExprimentKillSwitch = new Guid("4BB8101C-31DB-4928-81C4-6E9A4E3F49FA");

		// Token: 0x0400DA21 RID: 55841
		private static readonly string s_wopiAppUrlFormatString = "{0}&{1}={2}";

		// Token: 0x0400DA22 RID: 55842
		internal static Guid UseDocAspxKillSwitch = new Guid("D8D402DA-D1D9-4385-8122-53F9FEB1270A");

		// Token: 0x0400DA23 RID: 55843
		private static string WOPIQUERY_ClientRender = "&ClientRender=1";

		// Token: 0x0400DA24 RID: 55844
		private static string WOPIQUERY_PreAuth = "preauth=1";

		// Token: 0x0400DA25 RID: 55845
		private static readonly Guid s_CacheActionEntriesKillSwitch = new Guid("9716EB8D-18D8-413D-B736-0AADA03DEA64");

		// Token: 0x0400DA26 RID: 55846
		private static readonly Guid FixDocsetUrlKillSwitch = new Guid("016B4C85-27E6-4D20-B824-4B97C85096F4");

		// Token: 0x0400DA27 RID: 55847
		private static readonly Guid NoCheckSIteAssetLibraryKillSwitch = new Guid("45389797-B869-485B-A03A-F88536862B9A");

		// Token: 0x0400DA28 RID: 55848
		internal static readonly Guid PerfImprovementKillSwitch = new Guid("45389797-B869-485B-A03A-F88536862B9A");

		// Token: 0x0400DA29 RID: 55849
		internal static bool AttemptedGetWopiRedirectXml = false;

		// Token: 0x0400DA2A RID: 55850
		internal static string s_MobileRedirect = "mobileredirect";
	}
}
