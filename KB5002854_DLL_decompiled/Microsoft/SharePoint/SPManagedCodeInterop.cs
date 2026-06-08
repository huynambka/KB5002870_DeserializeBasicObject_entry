using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.DirectoryServices;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Cobalt;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint;

internal class SPManagedCodeInterop : ISPManagedCodeInterop
{
	private const int c_bufferSize = 32768;

	private const long c_DefaultCheckUserLinksTimeoutInMilliseconds = 5000L;

	private const string tokenGroupsPropertyName = "tokenGroups";

	private const int searchSizeLimit = 1;

	private const string subscriberIrmServerProperty = "IrmServerUrl";

	private static string s_DynamicClaimsTimeoutPropertyName = "DynamicClaimsTimeoutInMilliSeconds";

	private static long? s_DynamicClaimsTimeoutInMilliseconds = null;

	private static long s_MinDynamicClaimsTimeoutInMilliseconds = 1L;

	private static long s_MaxDynamicClaimsTimeoutInMilliseconds = 60000L;

	private static object s_TimeoutLock = new object();

	private static readonly Guid KillSwitchRemoveBodyMessageFromAlert = new Guid("33bdd3b5-6afd-449e-9b2b-933de6ebe328");

	private static SecurityIdentifier authenticatedUserSid = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);

	private static Guid KillOauthRmsoTokenServiceContextId = new Guid("68B11633-3257-4946-A883-AB6674B8EACC");

	private static int uniqueID = 1;

	private SPOmsMobileFacade mobileFacade;

	private static readonly Guid killSwitchInteropForNativeActivityPipeline = new Guid("473DBF27-6ACE-40BE-AB7E-2A1D6991A1AF");

	private static readonly Guid KillSwitchInteropSetMultiAuthEditorsFlag = new Guid("CAE4C35B-F3FA-4BF0-8FF4-390F8383C8A7");

	private static readonly Guid ListAuditRefactorKilldwitchId = new Guid("2a12c48f-bedf-45bf-8b5a-69c93b5fbb41");

	private SPOmsMobileFacade MobileFacade
	{
		get
		{
			if (mobileFacade == null)
			{
				mobileFacade = new SPOmsMobileFacade();
			}
			return mobileFacade;
		}
	}

	private static bool IsInteropForNativeActivityPipelineKillswitchEnabled => SPKillSwitch.IsActivated(killSwitchInteropForNativeActivityPipeline, "6/9/2017", "Use InteropForNativeActivityPipeline");

	private static Stream StreamFromFileHandle(IntPtr fileHandle, long fileOffset)
	{
		SafeFileHandle handle = new SafeFileHandle(fileHandle, ownsHandle: false);
		FileStream fileStream = new FileStream(handle, FileAccess.Read, 32768, isAsync: false);
		fileStream.Position = fileOffset;
		return fileStream;
	}

	private static BinaryWriter BinaryWriterFromFileHandle(IntPtr fileHandle)
	{
		SafeFileHandle handle = new SafeFileHandle(fileHandle, ownsHandle: false);
		FileStream output = new FileStream(handle, FileAccess.Write, 32768, isAsync: false);
		return new BinaryWriter(output);
	}

	public object CreateFileStreamManager(Guid databaseId)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)35016))
		{
			return new SPFileStreamReaderWriter(databaseId, FilePartitionId.Content);
		}
		return new SPFileStreamManager(PartitionDefinition.Content.SqlId, initedFromNativeCode: true, null, databaseId);
	}

	public IClose CreateScope(uint tagId, uint category, uint level, string name)
	{
		return SPMonitoredScopeFactory.CreateAsIClose(tagId, new ULSCatBase(category), (ULSTraceLevel)Enum.ToObject(typeof(ULSTraceLevel), level), name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, true, new SPCPUCycleCounter(), new SPSqlQueryCounter(), new SPExecutionTimeCounter(150u));
	}

	public bool HandleNotification(Guid alertId, Guid siteId, Guid webId, Guid listId, int listItemId, int userId, int alertType, int alertFrequency, DateTime deliveryTime, int eventTypeBitmask, ref object eventData, string alertTemplateName, string siteUrl, string webUrl, string alertProperties, string handlerAssemblyName, string handlerClassName, string handlerProperties, string recipientEmail, string subject, string body, int lcid, ref object headers)
	{
		return SPAlertManager.HandleNotification(alertId, siteId, webId, listId, listItemId, userId, alertType, alertFrequency, deliveryTime, eventTypeBitmask, ref eventData, alertTemplateName, siteUrl, webUrl, alertProperties, handlerAssemblyName, handlerClassName, handlerProperties, recipientEmail, subject, body, lcid, ref headers);
	}

	public void GetRolesForUser(Guid webApplicationId, Guid siteId, int nUrlZone, string userFullLogin, out uint count, out string roles)
	{
		string text = null;
		bool flag = false;
		string providerName = SPUtility.GetProviderName(userFullLogin);
		string accountName = SPUtility.GetAccountName(userFullLogin);
		if (string.IsNullOrEmpty(providerName))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidArgumentText", "userFullLogin"));
		}
		SPWebApplication sPWebApplication = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
		foreach (SPIisSettings value in sPWebApplication.IisSettings.Values)
		{
			if (SPUtility.StsCompareStrings(value.MembershipProviderName, providerName))
			{
				flag = true;
				text = value.RoleManagerName;
				break;
			}
		}
		if (!flag)
		{
			throw new ConfigurationErrorsException(SPResource.GetString("CannotFindUser"));
		}
		if (string.IsNullOrEmpty(text))
		{
			count = 0u;
			roles = null;
			return;
		}
		SPClaimsOperationContext context = SPClaimsOperationContext.Create(webApplicationId, siteId, (SPUrlZone)nUrlZone);
		using (new SPClaimsOperationContextScope(context))
		{
			SPSecurity.GetRolesForUser(text, accountName, out count, out roles);
		}
	}

	public void GetRolesForPublishingCacheSuperReader(string userName, out uint count, out string roles)
	{
		count = 0u;
		roles = null;
		bool flag = false;
		try
		{
			string[] claims = null;
			if (string.IsNullOrEmpty(userName))
			{
				ULS.SendTraceTag(17961410u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Supplied 'userName' is null or empty. Value: '{0}'.", userName ?? "Null");
			}
			else
			{
				ULS.SendTraceTag(17961411u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting roles from the claims auth role provider.");
				string accountName = SPUtility.GetAccountName(userName);
				if (!SPClaimsAuthRoleProvider.TryGetRolesForPublishingCacheSuperReader(accountName, out claims))
				{
					ULS.SendTraceTag(17961412u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider returned no claims for user. User: '{0}'.", userName);
				}
				else
				{
					count = (uint)claims.Length;
					roles = SPSecurity.GetRolesString("c".ToLower(), claims);
					ULS.SendTraceTag(17961413u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got roles for user from SPClaimsAuthRoleProvider. Count: '{0}', User: '{1}'.", count.ToString(CultureInfo.InvariantCulture), userName);
					flag = true;
				}
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(17961414u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetRolesForPublishingCacheSuperReader failed. User: '{0}', Exception: '{1}'. Stack: '{2}'.", userName ?? "Null", ex, ex.StackTrace);
		}
		if (!flag)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "GetRolesForPublishingCacheSuperReader failed. User: '{0}'.", new object[1] { userName ?? "Null" });
			ULS.SendTraceTag(17961415u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, text);
			throw new COMException(text, -2147467259);
		}
		ULS.SendTraceTag(17961416u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetRolesForPublishingCacheSuperReader succeeded. User: '{0}', Roles count: '{1}'.", userName ?? "Null", count.ToString(CultureInfo.InvariantCulture));
	}

	public void GetTokenGroupsFromAD(Guid webApplicationId, ref byte[] binarySid, string ntDomainName, out int[] groupSizes, out byte[] tokenGroups)
	{
		groupSizes = null;
		tokenGroups = null;
		int num = 0;
		int num2 = 0;
		SPWebApplication webApp = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
		SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(webApp, ntDomainName);
		if (domainControllerToSearch == null)
		{
			throw new ArgumentException("ntDomainName");
		}
		string filter = string.Format(CultureInfo.InvariantCulture, "(&(objectSID={0}))", new object[1] { PeopleEditor.GetLDAPOctetString(binarySid, fWithByteSeperator: true) });
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectorySearcher directorySearcher = domainControllerToSearch.GetDirectorySearcher();
				directorySearcher.Filter = filter;
				directorySearcher.PageSize = 1;
				directorySearcher.SearchScope = SearchScope.Subtree;
				directorySearcher.SizeLimit = 1;
				directorySearcher.ReferralChasing = ReferralChasingOption.None;
				System.DirectoryServices.SearchResult searchResult = directorySearcher.FindOne();
				if (searchResult == null)
				{
					return;
				}
				using DirectoryEntry directoryEntry = searchResult.GetDirectoryEntry();
				directoryEntry.RefreshCache(new string[1] { "tokenGroups" });
				PropertyValueCollection propertyValueCollection = directoryEntry.Properties["tokenGroups"];
				num = propertyValueCollection.Count + 1;
				groupSizes = new int[num];
				groupSizes[0] = authenticatedUserSid.BinaryLength;
				num2 += authenticatedUserSid.BinaryLength + 1;
				int num3 = 1;
				foreach (byte[] item in propertyValueCollection)
				{
					groupSizes[num3] = item.Length;
					num2 += item.Length + 1;
					num3++;
				}
				tokenGroups = new byte[num2];
				authenticatedUserSid.GetBinaryForm(tokenGroups, 0);
				int num4 = authenticatedUserSid.BinaryLength + 1;
				foreach (byte[] item2 in propertyValueCollection)
				{
					item2.CopyTo(tokenGroups, num4);
					num4 += item2.Length;
					tokenGroups[num4] = 0;
					num4++;
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	public void ResolvePrincipal(Guid siteId, int nZone, string serverRelUrl, ref byte[] userToken, ref Guid tranLockerId, string input, int principalType, int principalSource, int userSelectionScope, bool inputIsEmailOnly, out bool bSuccess, out int principalId, out bool bIsSecurityGroup, out string login, out string email, out string title, out string mobilePhone, out int flags)
	{
		if (userToken == null)
		{
			throw new ArgumentNullException("userToken");
		}
		SPPrincipalInfo principalInfo = null;
		SPUrlZone zone = (SPUrlZone)nZone;
		SPUserCollection spUsers = null;
		Uri claimProviderContext = null;
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			using SPSite sPSite = new SPSite(siteId, SPFarm.Local, zone);
			using SPWeb sPWeb = sPSite.OpenWeb(serverRelUrl);
			if (userSelectionScope != -1)
			{
				SPGroup byIDNoThrow = sPWeb.SiteGroups.GetByIDNoThrow(userSelectionScope);
				if (byIDNoThrow != null)
				{
					spUsers = byIDNoThrow.Users;
				}
			}
			principalInfo = SPUtility.ResolvePrincipal(sPWeb, input, (SPPrincipalType)principalType, (SPPrincipalSource)principalSource, spUsers, inputIsEmailOnly);
			claimProviderContext = new Uri(sPWeb.Url);
		});
		flags = -1;
		if (principalInfo == null)
		{
			bSuccess = false;
			principalId = -1;
			bIsSecurityGroup = false;
			login = string.Empty;
			email = string.Empty;
			mobilePhone = string.Empty;
			title = string.Empty;
			return;
		}
		bSuccess = true;
		principalId = principalInfo.PrincipalId;
		bIsSecurityGroup = principalInfo.PrincipalType == SPPrincipalType.SecurityGroup;
		login = principalInfo.LoginName;
		email = principalInfo.Email;
		mobilePhone = principalInfo.Mobile;
		title = principalInfo.DisplayName;
		if (string.IsNullOrEmpty(title))
		{
			title = login;
		}
		if (bIsSecurityGroup && SPClaimProviderOperations.IsDynamicClaim(claimProviderContext, login))
		{
			flags = 256;
		}
	}

	public void GetSiteSubscriptionUserAccountDirectoryPath(Guid siteId, out string userAccountDirectoryPath)
	{
		userAccountDirectoryPath = string.Empty;
		using SPSite sPSite = new SPSite(siteId);
		if (sPSite.SiteSubscription != null)
		{
			SPServiceContext context = SPServiceContext.GetContext(sPSite);
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
			settings.TryGetAdminProperty("UserAccountDirectoryPath", out userAccountDirectoryPath);
		}
	}

	public bool IsFileLevelIrmEnabled(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPFileIrmDownloadPath, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8792010u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsFileLevelIrmEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	public bool IsIrmTemplateEnabled(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmTemplate, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8999428u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsIrmTemplateEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	public bool IsDlpLevelIrmEnabled(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPDlpIrmSettings, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9027790u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsDlpLevelIrmEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	public bool IsIrmBlockMoveEnabled(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmBlockMove, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16871776u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsIrmBlockMoveEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	public bool OauthRmsoEnabled()
	{
		bool result = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OauthRmso, new KeyValuePair<string, string>[0]);
			result = expFeature.Enabled;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6322146u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "OauthRmsoEnabled caught an exception checking flight status on the global snapshot. Exception: {0}", ex.ToString());
		}
		return result;
	}

	public bool ImprovedEmailDigestEnabled()
	{
		bool result = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ImprovedEmailDigest, new KeyValuePair<string, string>[0]);
			result = expFeature.Enabled;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8947651u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "ImprovedEmailDigestEnabled caught an exception checking flight status on the global snapshot. Exception: {0}", ex.ToString());
		}
		return result;
	}

	public bool IsFeatureEnabledForTenant(int expFeatureId, Guid siteSubscriptionId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled((ExpFeatureId)expFeatureId, null, siteSubscriptionId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36976025u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Caught an exception checking '{0}' flight status. Exception: {0}", expFeatureId, ex.ToString());
		}
		return result;
	}

	public void GetOauthRmsoToken(string rmsoServiceRequestUrl, string rmsoServiceChallengeString, Guid webApplicationId, Guid siteSubscriptionId, out string oauthRmsoToken)
	{
		bool flag = true;
		oauthRmsoToken = string.Empty;
		ULS.SendTraceTag(17049738u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Requesting for OAuth token for RMSO service request [{0}] with challenge info [{1}].", rmsoServiceRequestUrl, rmsoServiceChallengeString);
		if (rmsoServiceRequestUrl.IndexOf(Uri.SchemeDelimiter) == -1)
		{
			rmsoServiceRequestUrl = Uri.UriSchemeHttps + Uri.SchemeDelimiter + rmsoServiceRequestUrl;
		}
		Uri requestUri = null;
		if (!Uri.TryCreate(rmsoServiceRequestUrl, UriKind.Absolute, out requestUri))
		{
			ULS.SendTraceTag(6322147u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "RMSO service request [{0}] is not valid URI and cannot get OAuth token.", rmsoServiceRequestUrl);
			return;
		}
		try
		{
			SPOAuth2BearerCredentials tenantCredentials = null;
			Authorization authorization = null;
			if (flag)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					tenantCredentials = SPOAuth2BearerCredentials.Create();
				});
				HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestUri);
				OAuth2BearerAuthenticationModule oAuth2BearerAuthenticationModule = new OAuth2BearerAuthenticationModule();
				if (string.IsNullOrWhiteSpace(rmsoServiceChallengeString))
				{
					authorization = oAuth2BearerAuthenticationModule.PreAuthenticate(request, tenantCredentials);
					if (authorization == null)
					{
						ULS.SendTraceTag(7206432u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Preauthenticate did not return valid auhtorization.");
					}
				}
				else
				{
					authorization = oAuth2BearerAuthenticationModule.Authenticate(rmsoServiceChallengeString, request, tenantCredentials);
					if (authorization == null)
					{
						ULS.SendTraceTag(7206433u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Authenticate did not return valid auhtorization.");
					}
				}
			}
			else
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					SPServiceContextScope sPServiceContextScope = null;
					if (webApplicationId != Guid.Empty)
					{
						SPWebApplication webApplication = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
						SPServiceContext context = SPServiceContext.GetContext(webApplication, siteSubscriptionId);
						sPServiceContextScope = new SPServiceContextScope(context);
					}
					using (sPServiceContextScope)
					{
						tenantCredentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, null);
						HttpWebRequest request2 = (HttpWebRequest)WebRequest.Create(requestUri);
						OAuth2BearerAuthenticationModule oAuth2BearerAuthenticationModule2 = new OAuth2BearerAuthenticationModule();
						if (string.IsNullOrWhiteSpace(rmsoServiceChallengeString))
						{
							authorization = oAuth2BearerAuthenticationModule2.PreAuthenticate(request2, tenantCredentials);
							if (authorization == null)
							{
								ULS.SendTraceTag(36976026u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Preauthenticate did not return valid auhtorization.");
							}
						}
						else
						{
							authorization = oAuth2BearerAuthenticationModule2.Authenticate(rmsoServiceChallengeString, request2, tenantCredentials);
							if (authorization == null)
							{
								ULS.SendTraceTag(36976027u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Authenticate did not return valid auhtorization.");
							}
						}
					}
				});
			}
			oauthRmsoToken = ((authorization == null) ? string.Empty : $"Authorization: {authorization.Message}");
			ULS.SendTraceTag(6322176u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Got RMSO OAuth token [{0}] for RMSO service request [{1}] with challenge info [{2}].", oauthRmsoToken, rmsoServiceRequestUrl, rmsoServiceChallengeString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6322177u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "Failed to get OAuth token for RMSO service request [{0}] with challenge info [{1}]. Exception is: {2}.", rmsoServiceRequestUrl, rmsoServiceChallengeString, ex.ToString());
		}
	}

	public void GetSiteSubscriptionIrmCertificateServer(Guid siteId, out bool siteSubscriptionExist, out string irmServerAddress)
	{
		siteSubscriptionExist = false;
		irmServerAddress = string.Empty;
		using SPSite sPSite = new SPSite(siteId);
		if (sPSite.SiteSubscription != null)
		{
			siteSubscriptionExist = true;
			SPSiteSubscription siteSubscription = sPSite.SiteSubscription;
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			settings.TryGetProperty("IrmServerUrl", out irmServerAddress);
		}
	}

	public void GetUserInfoFromAD(Guid siteId, string loginName, string userAccountDirectoryPath, out bool userExists, out string email, out string title, out string jobTitle, out string department, out string sip, out string mobilePhone)
	{
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
		SPWebApplication webApplicaiton = (SPWebApplication)SPFarm.Local.GetObject(sPSiteLookupInfo.ApplicationId);
		userExists = SPUtility.GetUserInfoFromAD(webApplicaiton, loginName, userAccountDirectoryPath, out email, out title, out jobTitle, out department, out sip, out mobilePhone);
	}

	private void GetUserInfoFromLoginName(SPClaimsOperationContext claimsOperationContext, string loginName, out bool userExists, out string title, bool bIsRole, out string userKey)
	{
		ULS.SendTraceTag(22128729u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromLoginName: Called method. LoginName: '{0}', bIsRole: '{1}'.", loginName ?? string.Empty, bIsRole);
		title = SPClaimEncodingManager.DecodeClaim(loginName).Value;
		if (bIsRole)
		{
			userKey = loginName;
		}
		else if (claimsOperationContext != null)
		{
			using (new SPClaimsOperationContextScope(claimsOperationContext))
			{
				userKey = SPUtility.GetFullUserKeyFromFullName(loginName).ToLowerInvariant();
			}
		}
		else
		{
			userKey = SPUtility.GetFullUserKeyFromFullName(loginName).ToLowerInvariant();
		}
		userExists = true;
		ULS.SendTraceTag(22128730u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromLoginName: Called completed. Title: '{0}', UserKey: '{1}'.", title ?? string.Empty, userKey);
	}

	public void GetUserInfoFromMembershipProvider(Guid siteId, string loginName, bool bIsRole, out bool userExists, out string email, out string title, out string userKey, out string mobilePhone, out bool isShareByEmailGuestUser)
	{
		ULS.SendTraceTag(8741390u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromMembershipProvider: Called method. SiteID: '{0}', LoginName: '{1}', bIsRole: '{2}'.", siteId, loginName ?? string.Empty, bIsRole);
		userExists = false;
		email = null;
		title = null;
		mobilePhone = null;
		userKey = null;
		isShareByEmailGuestUser = false;
		SPPrincipalInfo principal = null;
		string scope = "webapp";
		Guid scopeIdentifier = Guid.Empty;
		SPClaimsOperationContext claimsOperationContext = null;
		try
		{
			ULS.SendTraceTag(8741391u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetUserInfoFromMembershipProvider: Calling ResolvePrincipal. LoginName: '{0}', bIsRole: '{1}'.", loginName ?? string.Empty, bIsRole);
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				scope = "site";
				SPSite site = new SPSite(siteId, SPUserToken.SystemAccount);
				try
				{
					scopeIdentifier = site.ID;
					ULS.SendTraceTag(4474460u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Calling ResolvePrincipal. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", loginName, bIsRole, scope, scopeIdentifier);
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						principal = SPUtility.ResolvePrincipal(site.RootWeb, loginName, (!bIsRole) ? SPPrincipalType.User : SPPrincipalType.SecurityGroup, bIsRole ? SPPrincipalSource.RoleProvider : SPPrincipalSource.MembershipProvider, null, inputIsEmailOnly: false);
						claimsOperationContext = SPClaimsOperationContext.Create(site);
						ULS.SendTraceTag(4474461u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Returned from ResolvePrincipal without exception. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", loginName, bIsRole, scope, scopeIdentifier);
					});
				}
				finally
				{
					if (site != null)
					{
						((IDisposable)site).Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3242138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception in SPUtility.ResolvePrincipal. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}', Exception: '{4}'.", loginName, bIsRole, scope, scopeIdentifier, ex);
			if (!bIsRole)
			{
				throw;
			}
		}
		if (principal == null)
		{
			ULS.SendTraceTag(4474462u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ResolvePrincipal did NOT find a match. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", loginName, bIsRole, scope, scopeIdentifier);
			if (HttpContext.Current == null && OperationContext.Current == null)
			{
				ULS.SendTraceTag(4474463u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetUserInfoFromMembershipProvider is in non web context so we are falling back.");
				if (!bIsRole)
				{
					ULS.SendTraceTag(20713699u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromMembershipProvider is in non web context and failed to resolve a user.This means we are not going to have mail,IsShareByEmailGuestUser filled with right value for the user '{0}'", loginName);
				}
				GetUserInfoFromLoginName(claimsOperationContext, loginName, out userExists, out title, bIsRole, out userKey);
			}
			else
			{
				ULS.SendTraceTag(8741393u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetUserInfoFromMembershipProvider: Request is in a web context and we can't find the user so we are failing. LoginName: '{0}', bIsRole: '{1}'.", loginName ?? string.Empty, bIsRole);
			}
		}
		else
		{
			ULS.SendTraceTag(4474464u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ResolvePrincipal found a match. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", loginName, bIsRole, scope, scopeIdentifier);
			userExists = true;
			email = principal.Email;
			title = principal.DisplayName;
			mobilePhone = principal.Mobile;
			isShareByEmailGuestUser = principal.IsShareByEmailGuestUser;
			if (bIsRole)
			{
				userKey = loginName;
			}
			else if (claimsOperationContext != null)
			{
				using (new SPClaimsOperationContextScope(claimsOperationContext))
				{
					userKey = SPUtility.GetFullUserKeyFromFullName(principal.LoginName).ToLowerInvariant();
				}
			}
			else
			{
				userKey = SPUtility.GetFullUserKeyFromFullName(principal.LoginName).ToLowerInvariant();
			}
		}
		ULS.SendTraceTag(4474465u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetUserInfoFromMembershipProvider completed. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}', Key: '{4}'.", loginName, bIsRole, scope, scopeIdentifier, userKey ?? string.Empty);
	}

	public SPPrincipalInfo GetUserFromFederatedDirectory(string loginName)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		SPPrincipalInfo sPPrincipalInfo = null;
		if (string.IsNullOrEmpty(loginName))
		{
			ULS.SendTraceTag(20713728u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "GetUserFromFederatedDirectory: login name was null or empty. return null.");
			return sPPrincipalInfo;
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPManagedCodeInterop:GetUserFromFederatedDirectory", TaggingUtilities.ReserveTag(20713729u), TaggingUtilities.ReserveTag(20713730u), TaggingUtilities.ReserveTag(20713731u), SPLogType.Diagnostic))
		{
			try
			{
				ULS.SendTraceTag(20713732u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "GetUserFromFederatedDirectory: Calling federated directory to resolve user. LoginName: <name>'{0}'</name>.", loginName);
				UserRequestSchema val = new UserRequestSchema();
				DirectorySession val2 = new DirectorySession(ClientType.SharePointResolveGuestUser, (DirectorySessionOptions)1024, (string)null);
				List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				((RequestSchema)val).Properties.Add(User.BuiltInSchema.Properties.UserType);
				((RequestSchema)val).Properties.Add(((BuiltInProperties)User.BuiltInSchema.Properties).DisplayName);
				((RequestSchema)val).Properties.Add(((BuiltInProperties)User.BuiltInSchema.Properties).Mail);
				list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, loginName));
				User val3 = val2.GetUsers((IEnumerable<KeyValuePair<string, object>>)list, (MatchOption)0, val)?.FirstOrDefault();
				if (val3 != null)
				{
					sPPrincipalInfo = new SPPrincipalInfo(MatchType.EmailAddress, SPPrincipalType.User, loginName, 0, val3.Mail, string.Empty, string.Empty, val3.DisplayName, string.Empty, string.Empty, (int)val3.UserType == 1);
					ULS.SendTraceTag(20713733u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "GetUserFromFederatedDirectory: Successfully found user. LoginName: <name>'{0}'</name>.", loginName);
					sPReliabilityMonitor.Success();
				}
				if (sPPrincipalInfo == null)
				{
					if (loginName.IndexOf("#ext#", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						ULS.SendTraceTag(20713734u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "GetUserFromFederatedDirectory: Failed to resolve user using federated directory and login name has #ext# in it. LoginName: <name>'{0}'</name>.", loginName);
						throw new Exception("User is external and we are unable to resolve properties.");
					}
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20713735u), "GetUserFromFederatedDirectory: User not found");
					ULS.SendTraceTag(20713736u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "GetUserFromFederatedDirectory: User not found. LoginName: <name>'{0}'</name>.", loginName);
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				ULS.SendTraceTag(20713737u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "GetUserFromFederatedDirectory: Failed to resolve user using federated directory. LoginName: <name>'{0}'</name>. Exception:'{1}'.", loginName, ex.ToString());
				throw;
			}
		}
		return sPPrincipalInfo;
	}

	public SPPrincipalInfo GetUserFromFederatedDirectory(SPSite contextSite, string loginName)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(21857665u), ULSCat.msoulscat_WSS_SPFederatedDirectory, "contextSite", contextSite);
		SPPrincipalInfo result = null;
		if (string.IsNullOrEmpty(loginName))
		{
			ULS.SendTraceTag(21857666u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "GetUserFromFederatedDirectory: login name was null or empty. return null.");
			return result;
		}
		try
		{
			using (new SPServiceContextScope(SPServiceContext.GetContext(contextSite)))
			{
				return GetUserFromFederatedDirectory(loginName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21857667u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "GetUserFromFederatedDirectory: Failed to resolve user using federated directory. LoginName: <name>'{0}'</name>. Exception:'{1}'.", loginName, ex.ToString());
			throw;
		}
	}

	public bool IsCurrentUserGlobalAdmin()
	{
		if (!SPFarm.Joined)
		{
			return true;
		}
		return SPFarm.Local.CurrentUserIsAdministrator(allowContentApplicationAccess: true);
	}

	public void GetDomainPropertyFromAD(string domainName, string propertyName, out object value)
	{
		value = SPUtility.GetDomainPropertyFromAD(null, domainName, propertyName);
	}

	public bool CanCurrentUserIgnoreThrottle(Guid siteId)
	{
		if (!SPFarm.Joined || SPFarm.CurrentUserIsBoxAdministrator())
		{
			return true;
		}
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
		SPWebApplication sPWebApplication = (SPWebApplication)SPFarm.Local.GetObject(sPSiteLookupInfo.ApplicationId);
		return sPWebApplication.CurrentUserIgnoreThrottle();
	}

	public bool IsScriptSafeUrl(Guid siteId, string url)
	{
		using SPSite sPSite = new SPSite(siteId);
		return sPSite.IsScriptSafe(url);
	}

	public bool IsRenderingDelta()
	{
		if (HttpContext.Current != null)
		{
			return DeltaPage.IsRenderingDelta(HttpContext.Current);
		}
		return false;
	}

	public bool IsMobilePageRequest()
	{
		if (HttpContext.Current != null)
		{
			return SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser);
		}
		return false;
	}

	public bool RegisterStartupScript(string script)
	{
		SPPageContentManager.RegisterStartupScript(HttpContext.Current.Handler as Page, typeof(DeltaPage), "MDSCAML" + uniqueID.ToString(CultureInfo.InvariantCulture), script);
		uniqueID++;
		return true;
	}

	public void InitMobileMessageQueue(int queueSize)
	{
		MobileFacade.QueueSize = queueSize;
	}

	public void PostWnsNotifications(Guid webappId, Guid databaseId, Guid siteId, Guid webId, ref object subscriptions, int subscriptionCount, int columnCount, string strNotificationIdToIgnore, WnsReasonCode reasonCode)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPWnsNotifcationMgr instance = SPWnsNotifcationMgr.GetInstance(webappId);
			instance.PostNotifications(databaseId, siteId, webId, subscriptions, subscriptionCount, columnCount, strNotificationIdToIgnore, reasonCode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9261197u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Failed to add notifications to queue. Exception - " + ex.ToString());
		}
	}

	public void AddToWnsNotificationQueue(Guid webappId, Guid databaseId, Guid siteId, Guid webId, Guid listId, Guid alertId, string syncNotificationId, int userid, string wnsChannel, string wnsThrottleExpirationTime, string webPushAppServerPublicKey)
	{
		SPWnsNotifcationMgr instance = SPWnsNotifcationMgr.GetInstance(webappId);
		instance.AddToQueue(databaseId, siteId, webId, listId, alertId, syncNotificationId, userid, wnsChannel, wnsThrottleExpirationTime, 0, autoFlush: true, ULS.CorrelationGetVisibleID(), (WnsReasonCode)1, webPushAppServerPublicKey);
	}

	public void FlushWnsNotificationQueue(Guid webappId)
	{
		SPWnsNotifcationMgr instance = SPWnsNotifcationMgr.GetInstance(webappId);
		instance.FlushQueue();
	}

	public void AddToMobileMessageQueue(Guid alertId, Guid siteId, Guid webId, int userId, int alertType, string recipient, string body, string entityUrl, string propertiesText)
	{
		MobileFacade.AddToQueue(alertId, siteId, webId, userId, alertType, recipient, body, entityUrl, propertiesText);
	}

	public void FlushMobileMessageQueue()
	{
		MobileFacade.FlushQueue();
	}

	public void ConvertToExternalUrl(Guid webAppId, string internalUrl, out string externalUrl)
	{
		externalUrl = string.Empty;
		try
		{
			SPWebApplication application = SPOmsMobileFacade.GetApplication(webAppId);
			externalUrl = SPMobileUtility.GenerateExternalUrl(internalUrl, application);
		}
		catch (SPException)
		{
		}
	}

	public void IsTenantAdminSite(string rootWebUrl, out bool result)
	{
		SPTenantAdmin.IsTenantAdminSite(rootWebUrl, out result);
	}

	public void DeleteListItem(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid listid, string itemid)
	{
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = SPFeatureManager.EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				SPList sPList = web.Lists[listid];
				if (sPList != null && sPList.HasExternalDataSource)
				{
					SPServiceContext context = SPServiceContext.GetContext(site);
					SPServiceContextScope sPServiceContextScope = new SPServiceContextScope(context);
					using (sPServiceContextScope)
					{
						sPList.DataSource.DeleteItem(itemid);
						return;
					}
				}
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
	}

	public void GetExternalListFieldSchema(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid listid, out string sxmlExternalListFieldSchema)
	{
		string sxmlSchema = null;
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = SPFeatureManager.EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				SPList sPList = web.Lists[listid];
				if (sPList != null && sPList.HasExternalDataSource)
				{
					sxmlSchema = sPList.Fields.SchemaXml;
				}
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		sxmlExternalListFieldSchema = sxmlSchema;
	}

	public void GetAllowDesignerForWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, out bool fAllowDesignerForCurrentUser)
	{
		bool fAllow = true;
		SPUtility.SetCurrentThreadLockerId(tranLockerId);
		SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
		{
			SPUrlZone zone = (SPUrlZone)nZone;
			SPSite site = null;
			SPWeb web = null;
			bool flag = SPFeatureManager.EnsureSiteAndWeb(zone, databaseid, siteid, webid, out site, out web);
			try
			{
				fAllow = web.AllowDesignerForCurrentUser;
			}
			finally
			{
				if (flag)
				{
					site.Close();
				}
			}
		});
		fAllowDesignerForCurrentUser = fAllow;
	}

	public void BackupSiteStreams(Guid databaseId, Guid siteId, IntPtr fileHandle)
	{
		SPFarm local = SPFarm.Local;
		SPContentDatabase sPContentDatabase = (SPContentDatabase)local.GetObject(databaseId);
		if (null == sPContentDatabase)
		{
			Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
			SPContentDatabase sPContentDatabase2 = null;
			if (hashtable != null)
			{
				sPContentDatabase2 = (SPContentDatabase)hashtable[databaseId];
			}
			if (null != sPContentDatabase2)
			{
				sPContentDatabase = sPContentDatabase2;
			}
		}
		if (null == sPContentDatabase)
		{
			ULS.SendTraceTag(1714846309u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Could not find database with id={0}", databaseId);
			throw new ArgumentException("Could not find database with id=" + databaseId);
		}
		using BinaryWriter bw = BinaryWriterFromFileHandle(fileHandle);
		SPSiteStreamBackup.Backup(sPContentDatabase, siteId, keepABSId: false, bw);
	}

	public void RestoreSiteStreams(Guid databaseId, Guid siteId, IntPtr fileHandle, long fileOffset)
	{
		SPFarm local = SPFarm.Local;
		SPContentDatabase cdb = (SPContentDatabase)local.GetObject(databaseId);
		using Stream stream = StreamFromFileHandle(fileHandle, fileOffset);
		using SeekableBinaryReader br = new SeekableBinaryReader(stream, Encoding.UTF8);
		SPSiteStreamBackup.Restore(cdb, siteId, siteId, br);
	}

	public void SetThreadCulture(string strMUILanguages, uint WebLocale, uint WebLanguage, string strUserOverrideLanguages, string strUserPreferredUILanguages, string strUserAcceptLanguages, int iCompatibilityLevel, out uint pMUILanguage)
	{
		SPThreadContext.Set(SPConstants.ThreadContextUserOverrideLanguages, strUserOverrideLanguages);
		SPThreadContext.Set(SPConstants.ThreadContextUserAcceptLanguages, strUserAcceptLanguages);
		SPThreadContext.Set(SPConstants.ThreadContextUserPreferredUILanguages, strUserPreferredUILanguages);
		SPThreadContext.Set(SPConstants.ThreadContextCompatibilityLevel, iCompatibilityLevel);
		uint uiCultureLcid;
		if (!string.IsNullOrEmpty(strMUILanguages))
		{
			Utility.ComputeUICultureForMUIWebs(strMUILanguages, WebLanguage, out uiCultureLcid);
		}
		else
		{
			uiCultureLcid = WebLanguage;
		}
		CultureInfo culture = new CultureInfo((int)WebLocale, useUserOverride: false);
		CultureInfo uiCulture = new CultureInfo((int)uiCultureLcid, useUserOverride: false);
		Utility.SetThreadCulture(culture, uiCulture, force: true);
		pMUILanguage = uiCultureLcid;
	}

	public string GetContentTypeFromExtAndProgId(Guid webApplicationId, string extension, string progId)
	{
		return MimeMapping.GetMimeMapping("." + extension);
	}

	public void GetAppPrincipalTenantPermission(Guid siteId, string userIdentity, string originalHostHeaderAppPrincipalName, string appPrinicipalName, string appPrinicipalPerms, string siteServerRelativeUrl, string siteFullUrl, int webTemplateId, int webTemplateConfigurationId, out bool exists, out bool allowAppOnlyPolicy, out int perm, out int tenantDeployedAppSitePerm, out int appPermForCurrentWeb)
	{
		exists = false;
		perm = 0;
		tenantDeployedAppSitePerm = 0;
		appPermForCurrentWeb = 0;
		allowAppOnlyPolicy = false;
		try
		{
			using SPSite site = new SPSite(siteId);
			SPServiceContext context = SPServiceContext.GetContext(site);
			SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(siteId, originalHostHeaderAppPrincipalName, appPrinicipalName);
			SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
			SPAppPrincipalWithTenantPermissions sPAppPrincipalWithTenantPermissions;
			if (sPAppRequestContext != null && sPAppRequestContext.HasResolvedHostHeaderAppIdentifier && sPAppRequestContext.AppIdentifier == SPAppPrincipalInfo.NormalizeAppIdentifier(context, appPrinicipalName))
			{
				if ((!string.IsNullOrWhiteSpace(sPAppRequestContext.AppPrincipalPermission) || !string.IsNullOrWhiteSpace(appPrinicipalPerms)) && !string.Equals(sPAppRequestContext.AppPrincipalPermission, appPrinicipalPerms, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(4764560u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The perm token passed to the method '{0}' does not match the perm token '{1}' on the SPAppRequestContext object.", appPrinicipalPerms, sPAppRequestContext.AppPrincipalPermission);
					throw new InvalidOperationException();
				}
				sPAppPrincipalWithTenantPermissions = sPAppRequestContext.EnsureTenantPermissions(context, throwIfAppNotExits: false);
			}
			else
			{
				appPrinicipalName = SPAppPrincipalInfo.NormalizeAppIdentifier(context, appPrinicipalName);
				AppRegistration appRegistration = new AppRegistration(context);
				sPAppPrincipalWithTenantPermissions = appRegistration.GetAppPermissions(appPrinicipalName, new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"), throwIfNotExists: false, string.IsNullOrEmpty(originalHostHeaderAppPrincipalName), allowDelegateAppPartitionKey: false, appPrinicipalPerms);
			}
			if (sPAppPrincipalWithTenantPermissions == null)
			{
				return;
			}
			exists = true;
			if (sPAppPrincipalWithTenantPermissions.HasFullControl)
			{
				ULS.SendTraceTag(1946368u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The app {0} has full control.", appPrinicipalName);
				perm = 5;
			}
			else
			{
				SPAppPrincipalTenantPermissionInfo sPAppPrincipalTenantPermissionInfo = sPAppPrincipalWithTenantPermissions.Permissions.FirstOrDefault((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
				if (sPAppPrincipalTenantPermissionInfo != null && sPAppPrincipalTenantPermissionInfo.Perm != null)
				{
					perm = BitConverter.ToInt32(sPAppPrincipalTenantPermissionInfo.Perm, 0);
				}
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, null, null) && !string.IsNullOrWhiteSpace(appPrinicipalPerms))
			{
				allowAppOnlyPolicy = true;
				ULS.SendTraceTag(9017558u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsAppOnlyRequest={0}", (sPAppRequestContext == null) ? "null" : sPAppRequestContext.IsAppOnlyRequest.ToString());
			}
			else
			{
				allowAppOnlyPolicy = 0 != (sPAppPrincipalWithTenantPermissions.AppPrincipal.Flag & 4);
			}
			appPermForCurrentWeb = (int)sPAppPrincipalWithTenantPermissions.PermissionForCurrentWeb;
			ULS.SendTraceTag(1706188u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "TenantScopedPerm={0}, AllowAppOnlyPolicy={1}, AppId={2}, AppPermForCurrentWeb={3}", perm, allowAppOnlyPolicy, appPrinicipalName, appPermForCurrentWeb);
			if (!sPAppPrincipalWithTenantPermissions.AppInstanceId.HasValue || string.IsNullOrEmpty(sPAppPrincipalWithTenantPermissions.DeploymentData))
			{
				return;
			}
			SPTenantAppInstanceData sPTenantAppInstanceData = null;
			try
			{
				sPTenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(sPAppPrincipalWithTenantPermissions.DeploymentData);
			}
			catch (SerializationException)
			{
				ULS.SendTraceTag(1442967u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Failed to deserialize tenant app data. AppId={0}, DeploymentData={1}", appPrinicipalName, sPAppPrincipalWithTenantPermissions.DeploymentData);
			}
			if (sPTenantAppInstanceData != null)
			{
				if (siteFullUrl != null && siteFullUrl.EndsWith("/", StringComparison.Ordinal))
				{
					siteFullUrl = siteFullUrl.Substring(0, siteFullUrl.Length - 1);
				}
				if (sPTenantAppInstanceData.ShouldApplyTo(siteServerRelativeUrl, siteFullUrl, siteId, SPTenantAppInstanceData.CombineWebTemplateName(webTemplateId, webTemplateConfigurationId)))
				{
					ULS.SendTraceTag(1442968u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The SitePerm={0} and WebPerm={1} will be applied to to app {2} as deployment data is applicable to webTemplateId={3}, webTemplateConfigurationId={4} serverRelativeUrl={5}, fullUrl={6}", sPTenantAppInstanceData.SitePermission, sPTenantAppInstanceData.WebPermission, appPrinicipalName, webTemplateId, webTemplateConfigurationId, siteServerRelativeUrl, siteFullUrl);
					tenantDeployedAppSitePerm = sPTenantAppInstanceData.SitePermission;
					appPermForCurrentWeb = sPTenantAppInstanceData.WebPermission;
				}
				else
				{
					ULS.SendTraceTag(1442969u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The app's deployment data for app {0} does not apply to webTemplateId={1}, webTemplateConfigurationId={2} serverRelativeUrl={3}, fullUrl={4}", appPrinicipalName, webTemplateId, webTemplateConfigurationId, siteServerRelativeUrl, siteFullUrl);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1073687u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Unable to get app principal tenant permission. AppId={0}, SiteId={1}, Exception={2}", appPrinicipalName, siteId.ToString(), ex2.ToString());
			throw;
		}
	}

	public void AddAppPrincipal(Guid siteId, string appPrinicipalName, out bool exists, out int appPrincipalId)
	{
		exists = false;
		appPrincipalId = 0;
		try
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				using SPSite site = new SPSite(siteId);
				SPServiceContext context = SPServiceContext.GetContext(site);
				AppRegistration appRegistration = new AppRegistration(context);
				SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrinicipalName, throwIfNotExists: false);
				if (appInfo != null)
				{
					exists = true;
					SPAppPrincipalPermissionsManager.EnsureInSite(appInfo, site);
					appPrincipalId = appInfo.SiteAppPrincipalId;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1073688u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Unable to add app principal to site collection. AppId={0}, SiteId={1}, Exception={2}", appPrinicipalName, siteId.ToString(), ex.ToString());
			throw;
		}
	}

	private static string GetSharePointAppAccountName()
	{
		string identifier = "microsoft.sharepoint";
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		if (localOrThrow.PidEnabled)
		{
			identifier = "00000003-0000-0ff1-ce00-000000000000";
		}
		string claimOriginalIssuer = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, identifier);
		return SPClaimEncodingManager.EncodeClaim(SPServerToServerProtocolConstants.InternalNameIdClaimType, "app@sharepoint", SPClaimValueTypes.String, claimOriginalIssuer);
	}

	internal static bool IsSharePointAppOnlyAccount(byte[] binarySid)
	{
		if (binarySid == null || binarySid.Length == 0)
		{
			return false;
		}
		string sharePointAppAccountName = GetSharePointAppAccountName();
		byte[] binaryUserId = SPUtility.GetBinaryUserId(sharePointAppAccountName);
		if (binaryUserId.Length != binarySid.Length)
		{
			return false;
		}
		for (int i = 0; i < binaryUserId.Length; i++)
		{
			if (binaryUserId[i] != binarySid[i])
			{
				return false;
			}
		}
		return true;
	}

	public bool IsSharePointAppAccount(ref byte[] binarySid)
	{
		return IsSharePointAppOnlyAccount(binarySid);
	}

	public void GetSharePointAppAccount(out string loginName)
	{
		loginName = GetSharePointAppAccountName();
	}

	public void GetWOPIRedir(out string xml)
	{
		SPWOPIHost.GetWopiRedirectXml(out xml);
	}

	public IClose EstablishTally(string id)
	{
		return SPAggregateResourceTally.EstablishExistingString(id);
	}

	public void ConvertWellKnownTextToHex(string wellKnownText, out string hexValue)
	{
		hexValue = SPFieldGeolocation.ConvertWellKnownTextToHex(wellKnownText);
	}

	public void ConvertHexToWellKnownText(string hexValue, out string wellKnownText)
	{
		wellKnownText = SPFieldGeolocation.ConvertHexToWellKnownText(hexValue);
	}

	public bool IsSqlClrTypesAssemblyInstalled()
	{
		return SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled();
	}

	public void CheckDynamicClaimsForUser(string contextUriString, string login, ref string[] claimValues, out byte[] claimBitmask)
	{
		if (contextUriString == null)
		{
			throw new ArgumentNullException("contextUriString");
		}
		if (string.IsNullOrEmpty(contextUriString))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "contextUriString");
		}
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		if (string.IsNullOrEmpty(login))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "login");
		}
		if (claimValues == null)
		{
			throw new ArgumentNullException("claimValues");
		}
		claimBitmask = null;
		ULS.SendTraceTag(5022037u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "CheckDynamicClaimsForUser entry. Context Uri string: {0} Login: {1} Claim values count: {2}", contextUriString, login, claimValues.Length);
		if (claimValues.Length == 0)
		{
			ULS.SendTraceTag(5022038u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Input list of claims was empty. Context Uri string: {0} Login: {1}", contextUriString, login);
			return;
		}
		using (new SPMonitoredScope("SPManagedCodeInterop.CheckDynamicClaimsForUser", TraceSeverity.Medium))
		{
			Uri uri = null;
			try
			{
				uri = new Uri(contextUriString);
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(5022039u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The supplied Uri string was malformed. Caught UriFormatException. Context Uri string: {0} Login: {1} Claim values count: {2} Exception: {3}", contextUriString, login, claimValues.Length, ex.ToString());
				return;
			}
			SPClaim sPClaim = null;
			try
			{
				sPClaim = SPClaimEncodingManager.DecodeClaim(login);
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(5022041u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The login name supplied to CheckDynamicClaimsForUser is not an encoded claim, or is malformed. Caught ArgumentException. Context Uri string: {0} Login: {1} Exception: {2}", contextUriString, login, ex2.ToString());
				return;
			}
			BitArray bitArray = new BitArray(claimValues.Length, defaultValue: false);
			List<SPClaim> list = new List<SPClaim>();
			int num = 0;
			for (int i = 0; i < claimValues.Length; i++)
			{
				string text = claimValues[i];
				string text2 = null;
				try
				{
					byte[] array = HexStringConverter.ToByteArray(text);
					text2 = Encoding.UTF8.GetString(array, 0, array.Length);
					ULS.SendTraceTag(7365504u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPManagedCodeInterop.CheckDynamicClaimsForUser: Incoming claim value: '{0}' Index: '{1}'", text2, i.ToString(CultureInfo.InvariantCulture));
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(5022043u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not convert a claim from the supplied hex string value. Hex string value: {0} Login: {1} Context Uri: {2} Exception: {3}", text, login, contextUriString, ex3.ToString());
					num++;
					list.Add(null);
					continue;
				}
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(5022045u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "'claimValueString' was unexpectedly null or empty. Hex string value: {0} Login: {1} Context Uri: {2}", text, login, contextUriString);
					num++;
					list.Add(null);
					continue;
				}
				try
				{
					SPClaim item = SPClaimEncodingManager.DecodeClaim(text2);
					list.Add(item);
					bitArray[i] = true;
				}
				catch (ArgumentException ex4)
				{
					ULS.SendTraceTag(5022046u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not decode a supplied claim string to an SPClaim. Hex string value: {0} Converted string value: {1} Login: {2} Context Uri: {3} Exception: {4}", text, text2, login, contextUriString, ex4.ToString());
					num++;
					list.Add(null);
				}
			}
			if (num == claimValues.Length)
			{
				ULS.SendTraceTag(5022047u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No supplied dynamic claims could be successfully decoded! Context Uri string: {0} Login: {1} ", contextUriString, login);
				return;
			}
			TimeSpan dynamicClaimsTimeout = GetDynamicClaimsTimeout();
			ULS.SendTraceTag(5022048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Calling claim providers. We will timeout after a specific duration and return null. Duration: {0}", dynamicClaimsTimeout);
			BitArray dynamicClaimsWithTimeout = GetDynamicClaimsWithTimeout(dynamicClaimsTimeout, uri, sPClaim, list);
			if (dynamicClaimsWithTimeout == null)
			{
				ULS.SendTraceTag(6169795u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CheckDynamicClaimsForUser: The user's access bitmask was null. Returning. Login: '{0}' Context Uri: '{1}'.", login, contextUriString);
				return;
			}
			if (dynamicClaimsWithTimeout.Count != claimValues.Length)
			{
				ULS.SendTraceTag(5022051u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The bitmask of the supplied user's claims is a different length than the supplied list of claims. Expected bitmask length: {0} Actual length: {1} Login: {2} Context Uri: {3}", claimValues.Length, dynamicClaimsWithTimeout.Count, login, contextUriString);
				return;
			}
			dynamicClaimsWithTimeout = dynamicClaimsWithTimeout.And(bitArray);
			int num2 = dynamicClaimsWithTimeout.Count % 8;
			int num3 = (dynamicClaimsWithTimeout.Count - num2) / 8;
			if (num2 > 0)
			{
				num3++;
			}
			claimBitmask = new byte[num3];
			dynamicClaimsWithTimeout.CopyTo(claimBitmask, 0);
		}
	}

	public bool GetIsSPO(bool defaultValue)
	{
		ULS.SendTraceTag(8742920u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetIsSPO managed code called. DefaultValue: '{0}'.", defaultValue);
		bool flag = defaultValue;
		try
		{
			flag = SPGlobal.GetIsSPO(defaultValue);
			ULS.SendTraceTag(8742921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetIsSPO managed code completed successfully. Value: '{0}', DefaultValue: '{1}'.", flag, defaultValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8742922u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetIsSPO managed code caught an exception so using default value. Exception: '{0}', DefaultValue: '{1}'.", ex.ToString(), defaultValue);
			flag = defaultValue;
		}
		return flag;
	}

	private BitArray GetDynamicClaimsWithTimeout(TimeSpan timeout, Uri context, SPClaim userClaim, List<SPClaim> dynamicClaims)
	{
		BitArray bitArray = null;
		try
		{
			SPDiagnosticsState parentThreadState = SPDiagnosticsState.Current;
			Task<BitArray> task = Task<BitArray>.Factory.StartNew(delegate
			{
				using (new SPAsyncThreadDiagnosticsContext(parentThreadState))
				{
					return SPClaimProviderOperations.GetDynamicClaimsForEntity(context, SPClaimProviderOperationOptions.None, userClaim, dynamicClaims);
				}
			});
			task.Wait(timeout);
			if (!task.IsCompleted)
			{
				string baseMessage = string.Format(CultureInfo.InvariantCulture, "Dynamic claims timeout. Timeout (ms): '{0}' User claim: '{1}' Context Uri: '{2}'.", new object[3]
				{
					timeout.TotalMilliseconds,
					userClaim.ToString(full: true),
					context
				});
				ULS.SendMappedEventTag(6169796u, ULSEvent.eventAuthorization_DynamicClaimsCheckTimeout, FederatedDirectoryUtilities.AppendCorrelationId(baseMessage));
				return null;
			}
			return task.Result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6169797u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDynamicClaimsWithTimeout: Caught exception retrieving user's dynamic claims. Returning null. User claim: '{0}' Context Uri: '{1}' Exception: '{2}'.", userClaim.ToString(full: true), context.ToString(), ex.ToString());
			return null;
		}
	}

	private TimeSpan GetDynamicClaimsTimeout()
	{
		if (!s_DynamicClaimsTimeoutInMilliseconds.HasValue)
		{
			lock (s_TimeoutLock)
			{
				if (!s_DynamicClaimsTimeoutInMilliseconds.HasValue)
				{
					using (new SPMonitoredScope("SPManagedCodeInterop.GetDynamicClaimsTimeout", TraceSeverity.Medium))
					{
						if (SPFarm.Local == null)
						{
							ULS.SendTraceTag(5022081u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Attempting to retrieve the dynamic claims timeout property from the local SPFarm but the local farm was null. Property name: {0}", s_DynamicClaimsTimeoutPropertyName);
						}
						else if (SPFarm.Local != null && SPFarm.Local.Properties.ContainsKey(s_DynamicClaimsTimeoutPropertyName))
						{
							s_DynamicClaimsTimeoutInMilliseconds = SPFarm.Local.Properties[s_DynamicClaimsTimeoutPropertyName] as int?;
							if (!s_DynamicClaimsTimeoutInMilliseconds.HasValue)
							{
								ULS.SendTraceTag(5022082u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved the dynamic claims timeout property from the local SPFarm but it was of an unexpected type. Property name: {0} Type: {1}", s_DynamicClaimsTimeoutPropertyName, SPFarm.Local.Properties[s_DynamicClaimsTimeoutPropertyName].GetType());
							}
						}
						if (!s_DynamicClaimsTimeoutInMilliseconds.HasValue)
						{
							ULS.SendTraceTag(21836545u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Using default value for dynamic claims timeout because we could not get value from the SPFarm. Property name: '{0}', Default value: '{1}ms'.", s_DynamicClaimsTimeoutPropertyName, 5000L);
							s_DynamicClaimsTimeoutInMilliseconds = 5000L;
						}
						if (s_DynamicClaimsTimeoutInMilliseconds > s_MaxDynamicClaimsTimeoutInMilliseconds || s_DynamicClaimsTimeoutInMilliseconds < s_MinDynamicClaimsTimeoutInMilliseconds)
						{
							ULS.SendTraceTag(21836546u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Using default value for dynamic claims timeout because SPFarm value was out of bounds. Property name: '{0}', Default: '{1}ms', Max: '{2}ms', Min: '{3}ms', Value: '{4}ms'.", s_DynamicClaimsTimeoutPropertyName, 5000L, s_MaxDynamicClaimsTimeoutInMilliseconds, s_MinDynamicClaimsTimeoutInMilliseconds, s_DynamicClaimsTimeoutInMilliseconds);
							s_DynamicClaimsTimeoutInMilliseconds = 5000L;
						}
					}
				}
			}
		}
		return new TimeSpan(s_DynamicClaimsTimeoutInMilliseconds.Value * 10000);
	}

	public void GetExtensionDataDeletionSprocs(Guid databaseId, out string[] sprocs)
	{
		ULS.SendTraceTag(5841606u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Retrieving extension deletion sprocs.");
		List<string> list = new List<string>();
		SPContentDatabase contentDatabaseById = GetContentDatabaseById(databaseId);
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)contentDatabaseById.DatabaseExtensions)
		{
			ULS.SendTraceTag(5841607u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Found extension {0} with sproc {1}.", item.GetType().Name, item.SiteDeletionStoredProcedureName ?? "null");
			if (!string.IsNullOrEmpty(item.SiteDeletionStoredProcedureName))
			{
				list.Add(item.SiteDeletionStoredProcedureName);
			}
		}
		sprocs = list.ToArray();
	}

	public void ExecuteExtensionsPreDeleteForSPSite(Guid databaseId, Guid siteId, bool gradualDelete, bool deleteForMigration)
	{
		SPContentDatabase database = GetContentDatabaseById(databaseId);
		database.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
		{
			extension.PreSiteDelete(siteId, databaseId, database.WebApplication.Id, gradualDelete, deleteForMigration);
		});
	}

	private SPContentDatabase GetContentDatabaseById(Guid databaseId)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPContentDatabase sPContentDatabase = localOrThrow.GetObject(databaseId) as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The database with Id {0} was not found.", new object[1] { databaseId }));
		}
		return sPContentDatabase;
	}

	public bool SendEmail(Guid webApplicationId, Guid siteId, string from, string replyTo, string sender, ref string[] to, ref string[] cc, ref string[] bcc, ref object headers, string subject, string body, bool isBodyHtml, int bodyCodePage, string bodyTransferEncoding, ref string[] userIds, ref string[] fileTypes)
	{
		bool result = false;
		using (new SPMonitoredScope("SPManagedCodeInterop.SendEmail"))
		{
			if (siteId != Guid.Empty)
			{
				using SPSite site = new SPSite(siteId);
				result = SendEmail(webApplicationId, site, from, replyTo, sender, ref to, ref cc, ref bcc, ref headers, subject, body, isBodyHtml, bodyCodePage, bodyTransferEncoding, ref userIds, ref fileTypes);
			}
			else
			{
				result = SendEmail(webApplicationId, null, from, replyTo, sender, ref to, ref cc, ref bcc, ref headers, subject, body, isBodyHtml, bodyCodePage, bodyTransferEncoding, ref userIds, ref fileTypes);
			}
		}
		return result;
	}

	private bool SendEmail(Guid webApplicationId, SPSite site, string from, string replyTo, string sender, ref string[] to, ref string[] cc, ref string[] bcc, ref object headers, string subject, string body, bool isBodyHtml, int bodyCodePage, string bodyTransferEncoding, ref string[] userIds, ref string[] fileTypes)
	{
		bool result = false;
		SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		StringDictionary headersDictionary = SPUtility.StringDictionaryFromArray((object[,])headers);
		using (System.Net.Mail.MailMessage mailMessage = SPMailMessageHelper.CreateMailMessage(from, replyTo, sender, to, cc, bcc, headersDictionary, subject, body, isBodyHtml, bodyCodePage, bodyTransferEncoding, allowFromHeaderOverride: true))
		{
			if (site != null)
			{
				using SPSmtpClient smtpClient = new SPSmtpClient(site);
				if (ImprovedEmailDigestEnabled() && userIds != null && userIds.Length != 0)
				{
					AlternateView htmlView = AlternateView.CreateAlternateViewFromString(mailMessage.Body, mailMessage.BodyEncoding, "text/html");
					SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView(htmlView, fileTypes);
					SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage(mailMessage, htmlView, site, userIds);
					if (!SPKillSwitch.IsActivated(KillSwitchRemoveBodyMessageFromAlert, "03/21/2017", "Remove the body text from the alert email"))
					{
						mailMessage.Body = null;
					}
				}
				result = SPMailMessageHelper.TrySendMailMessage(smtpClient, mailMessage, out errorCode);
			}
			else
			{
				SPWebApplication webApp = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
				using SPSmtpClient smtpClient2 = new SPSmtpClient(webApp);
				result = SPMailMessageHelper.TrySendMailMessage(smtpClient2, mailMessage, out errorCode);
			}
		}
		return result;
	}

	public void WriteSimpleUsageEventLog(string eventName, ref object properties, ref object piiProperties)
	{
		object[,] properties2 = (object[,])properties;
		object[,] piiProperties2 = (object[,])piiProperties;
		try
		{
			switch (eventName)
			{
			case "UserEngagement":
				WriteUserEngagementEventLog(properties2, piiProperties2);
				break;
			case "SPUnifiedAuditEntry":
				WriteSPUnifiedAuditEntry(properties2, piiProperties2);
				break;
			default:
				WriteSimpleEventLog(eventName, properties2);
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6333195u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPManagedCodeInterop.WriteSimpleUsageEventLog() Error message: {0}", ex);
		}
	}

	private void SetOrganizationId(SharePointBaseAuditRecord auditEntry, Guid siteSubscriptionId)
	{
		if (auditEntry.OrganizationId == Guid.Empty)
		{
			auditEntry.SetOrganizationId(siteSubscriptionId, useFarmRealmAsDefault: true);
		}
	}

	private void WriteSPUnifiedAuditEntry(object[,] properties, object[,] piiProperties)
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("ListCreated");
		hashSet.Add("ListViewed");
		hashSet.Add("ListUpdated");
		hashSet.Add("ListDeleted");
		HashSet<string> hashSet2 = hashSet;
		HashSet<string> hashSet3 = new HashSet<string>();
		hashSet3.Add("DestUrl");
		hashSet3.Add("HostUrl");
		hashSet3.Add("IpAddress");
		hashSet3.Add("LoginName");
		hashSet3.Add("ObjectId");
		hashSet3.Add("Operation");
		hashSet3.Add("OrgId");
		hashSet3.Add("SiteUrl");
		hashSet3.Add("UserAgent");
		hashSet3.Add("UserKey");
		hashSet3.Add("ActivityId");
		hashSet3.Add("ActivityTime");
		hashSet3.Add("ActivityType");
		hashSet3.Add("ActivityTimeCoalesced");
		hashSet3.Add("IsEditActivityCoalesced");
		hashSet3.Add("IsAuditSuppressed");
		hashSet3.Add("VirusInfo");
		hashSet3.Add("VirusVendor");
		hashSet3.Add("ListBaseTemplateType");
		hashSet3.Add("ListBaseType");
		hashSet3.Add("ListTitle");
		HashSet<string> hashSet4 = hashSet3;
		try
		{
			bool flag = SPActivityPipeline.EnabledForInterop && !IsInteropForNativeActivityPipelineKillswitchEnabled;
			bool flag2 = !SPAuditLog.Enabled;
			if (flag2 && !flag)
			{
				return;
			}
			Hashtable hashtable = null;
			Hashtable htPiiProperties = null;
			if (properties.Length > 0)
			{
				hashtable = SPUtility.HashtableFromArray(properties);
			}
			if (piiProperties.Length > 0)
			{
				htPiiProperties = SPUtility.HashtableFromArray(piiProperties);
			}
			if (SPKillSwitch.IsActivated(ListAuditRefactorKilldwitchId, "11/28/2017", "SNAPContentStore-ListAuditRefactorKillswitch"))
			{
				if (!SPKillSwitch.IsActivated(KillSwitchInteropSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from WOPI header") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivityPipelineInteropMultiAuthAttribution))
				{
					WriteSPUnifiedFileAuditEntryEx(hashtable, htPiiProperties, hashSet4);
				}
				else
				{
					if (properties.Length <= 0)
					{
						return;
					}
					SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
					string text = hashtable["LoginName"].ToString();
					SPActivityNative sPActivityNative = null;
					ActivityResource resource = null;
					if (flag)
					{
						sPActivityNative = new SPActivityNative();
					}
					SPClaim identityClaim = null;
					if (IsInteropForNativeActivityPipelineKillswitchEnabled)
					{
						if (SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out identityClaim) && SPOriginalIssuerType.Windows == SPOriginalIssuers.GetIssuerType(identityClaim.OriginalIssuer))
						{
							sharePointFileOperationAuditRecord.SetUserProperties(identityClaim.Value, hashtable["UserKey"] as string);
						}
						else
						{
							sharePointFileOperationAuditRecord.SetUserProperties(text, hashtable["UserKey"] as string);
						}
					}
					else
					{
						string text2 = ((!SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out identityClaim) || SPOriginalIssuerType.Windows != SPOriginalIssuers.GetIssuerType(identityClaim.OriginalIssuer)) ? text : identityClaim.Value);
						sharePointFileOperationAuditRecord.SetUserProperties(text2, hashtable["UserKey"] as string);
						if (flag)
						{
							sPActivityNative.ActorLoginName = text2;
							sPActivityNative.ActorUserKey = sharePointFileOperationAuditRecord.UserKey;
						}
					}
					if (flag)
					{
						if (hashtable.ContainsKey("ActivityTime") && hashtable.ContainsKey("ActivityId"))
						{
							string text3 = hashtable["ActivityTime"] as string;
							string text4 = hashtable["ActivityId"] as string;
							DateTime result;
							int result2;
							if (string.IsNullOrEmpty(text3) || text4 == null || text4.Length == 0)
							{
								ULS.SendTraceTag(23967385u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Activity Enabled but no Activity in interop");
							}
							else if (DateTime.TryParse(text3, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result) && int.TryParse(text4, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
							{
								sPActivityNative.ActivityCreationAttributes = new ActivityCreationAttributes(result, result2);
							}
							else
							{
								ULS.SendTraceTag(23627680u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity time: {0} id: {1}", text3, text4);
							}
						}
						if (hashtable.ContainsKey("ActivityType"))
						{
							string text5 = hashtable["ActivityType"] as string;
							if (!string.IsNullOrEmpty(text5))
							{
								if (long.TryParse(text5, out var result3))
								{
									sPActivityNative.SetSqlActivityType(result3);
								}
								else
								{
									ULS.SendTraceTag(23967386u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity type sql: {0}", text5);
								}
							}
						}
						if (sPActivityNative.HaveRecordableActivity && hashtable.ContainsKey("ActivityTimeCoalesced") && hashtable.ContainsKey("IsEditActivityCoalesced"))
						{
							string text6 = hashtable["ActivityTimeCoalesced"] as string;
							string text7 = hashtable["IsEditActivityCoalesced"] as string;
							if (int.TryParse(text7, out var result4))
							{
								sPActivityNative.IsEditActivityCoalesced = result4 != 0;
							}
							else
							{
								ULS.SendTraceTag(23627681u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse IsEditActivityCoalesced: {0}", text7);
							}
							if (sPActivityNative.IsEditActivityCoalesced)
							{
								if (DateTime.TryParse(text6, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result5))
								{
									sPActivityNative.CoalescedTime = result5;
								}
								else
								{
									ULS.SendTraceTag(23627682u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity coalesce time: {0}", text6);
								}
							}
							if (sPActivityNative.IsEditActivityCoalesced && !sPActivityNative.CoalescedTime.HasValue)
							{
								ULS.SendTraceTag(23627683u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity is coalesced but don't have coalesce time");
							}
						}
					}
					if (hashtable.ContainsKey("IsAuditSuppressed"))
					{
						string text8 = hashtable["IsAuditSuppressed"] as string;
						if (int.TryParse(text8, out var result6))
						{
							flag2 = result6 != 0;
						}
						else
						{
							ULS.SendTraceTag(23627712u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse audit suppressed: {0}", text8);
						}
						if (flag2 && flag && !sPActivityNative.HaveRecordableActivity)
						{
							ULS.SendTraceTag(23627713u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Don't have Activity and Audit is suppressed");
						}
					}
					if (hashtable.ContainsKey("OrgId") && Guid.TryParse(hashtable["OrgId"] as string, out var result7))
					{
						SetOrganizationId(sharePointFileOperationAuditRecord, result7);
					}
					if (hashtable.ContainsKey("Operation"))
					{
						sharePointFileOperationAuditRecord.Operation = hashtable["Operation"] as string;
					}
					Guid result8 = Guid.Empty;
					if (hashtable.ContainsKey("SiteId") && Guid.TryParse(hashtable["SiteId"] as string, out result8))
					{
						sharePointFileOperationAuditRecord.Site = result8;
					}
					Guid result9 = Guid.Empty;
					if (hashtable.ContainsKey("WebId") && Guid.TryParse(hashtable["WebId"] as string, out result9))
					{
						sharePointFileOperationAuditRecord.WebId = result9;
					}
					Guid result10 = Guid.Empty;
					if (hashtable.ContainsKey("DocumentId") && Guid.TryParse(hashtable["DocumentId"] as string, out result10))
					{
						sharePointFileOperationAuditRecord.ListItemUniqueId = result10;
					}
					Guid result11 = Guid.Empty;
					if (hashtable.ContainsKey("ListId") && Guid.TryParse(hashtable["ListId"] as string, out result11) && result11 != Guid.Empty)
					{
						sharePointFileOperationAuditRecord.ListId = result11;
					}
					if (hashtable.ContainsKey("IpAddress"))
					{
						string text9 = hashtable["IpAddress"] as string;
						if (!string.IsNullOrEmpty(text9))
						{
							sharePointFileOperationAuditRecord.ClientIP = text9;
						}
					}
					if (hashtable.ContainsKey("Type"))
					{
						sharePointFileOperationAuditRecord.ItemType = hashtable["Type"] as string;
					}
					if (hashtable.ContainsKey("ObjectId"))
					{
						sharePointFileOperationAuditRecord.SetObjectInfoFromNativePath(result8, SPResourcePath.FromDecodedUrl(hashtable["ObjectId"] as string), SPResourcePath.FromDecodedUrl(hashtable["HostUrl"] as string), SPResourcePath.FromDecodedUrl(hashtable["SiteUrl"] as string), SPResourcePath.FromDecodedUrl(hashtable["DestUrl"] as string));
						if (flag && sPActivityNative.HaveRecordableActivity)
						{
							string text10 = hashtable["ObjectId"] as string;
							string text11 = hashtable["DestUrl"] as string;
							string path = hashtable["SiteUrl"] as string;
							string path2 = hashtable["HostUrl"] as string;
							string path3 = (string.IsNullOrEmpty(text11) ? text10 : text11);
							resource = new SPActivityResourceNative(sharePointFileOperationAuditRecord, SPResourcePath.FromDecodedUrl(path3), SPResourcePath.FromDecodedUrl(path), SPResourcePath.FromDecodedUrl(path2));
						}
					}
					if (hashtable.Contains("VirusInfo"))
					{
						string text12 = hashtable["VirusInfo"] as string;
						if (!string.IsNullOrWhiteSpace(text12))
						{
							sharePointFileOperationAuditRecord.VirusInfo = text12;
						}
					}
					if (hashtable.Contains("VirusVendor"))
					{
						string text13 = hashtable["VirusVendor"] as string;
						if (!string.IsNullOrWhiteSpace(text13))
						{
							sharePointFileOperationAuditRecord.VirusVendor = text13;
						}
					}
					sharePointFileOperationAuditRecord.UserAgent = hashtable["UserAgent"] as string;
					Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
					foreach (string key in hashtable.Keys)
					{
						if (!hashSet4.Contains(key))
						{
							dictionary.Add(key, new KeyValuePair<bool, string>(key: false, hashtable[key] as string));
						}
					}
					if (piiProperties.Length > 0)
					{
						htPiiProperties = SPUtility.HashtableFromArray(piiProperties);
						foreach (string key2 in htPiiProperties.Keys)
						{
							if (!hashSet4.Contains(key2))
							{
								if (!key2.Equals("ParentFolderName"))
								{
									dictionary.Add(key2, new KeyValuePair<bool, string>(key: true, htPiiProperties[key2] as string));
								}
								else
								{
									dictionary.Add(key2, new KeyValuePair<bool, string>(key: true, sharePointFileOperationAuditRecord.SourceRelativeUrl ?? string.Empty));
								}
							}
						}
					}
					if (flag && sPActivityNative.HaveRecordableActivity)
					{
						SPActivityPipeline.WriteActivityFromInterop(sPActivityNative, resource, flag2, sharePointFileOperationAuditRecord, dictionary);
					}
					else if (!flag2)
					{
						SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
					}
				}
			}
			else
			{
				string item = string.Empty;
				if (hashtable.ContainsKey("Operation"))
				{
					item = hashtable["Operation"] as string;
				}
				if (hashSet2.Contains(item))
				{
					WriteSPUnifiedListAuditEntry(hashtable, htPiiProperties, hashSet4);
				}
				else if (!SPKillSwitch.IsActivated(KillSwitchInteropSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from WOPI header") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivityPipelineInteropMultiAuthAttribution))
				{
					WriteSPUnifiedFileAuditEntryEx(hashtable, htPiiProperties, hashSet4);
				}
				else
				{
					WriteSPUnifiedFileAuditEntry(hashtable, htPiiProperties, hashSet4);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6333196u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Error in SPManagedCodeInterop.WriteSPUnifiedAuditEntry() Error message: {0}", ex);
		}
	}

	private void WriteSPUnifiedListAuditEntry(Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys)
	{
		if (htProperties != null && htProperties.ContainsKey("ObjectId"))
		{
			bool suppressAudit = false;
			bool flag = SPActivityPipeline.EnabledForInterop && !IsInteropForNativeActivityPipelineKillswitchEnabled;
			SPActivityNative sPActivityNative = (flag ? new SPActivityNative() : null);
			SharePointListOperationAuditRecord sharePointListOperationAuditRecord = new SharePointListOperationAuditRecord();
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			SetBaseAuditOperationFields(sharePointListOperationAuditRecord, htProperties, htPiiProperties, sPActivityNative, flag, ref suppressAudit);
			SetListOperationAuditFields(sharePointListOperationAuditRecord, htProperties, htPiiProperties);
			SetEventProperties(dictionary, htProperties, htPiiProperties, excludedKeys);
			if (flag)
			{
				_ = sPActivityNative?.HaveRecordableActivity;
			}
			if (!suppressAudit)
			{
				SPAuditLog.WriteAudit(sharePointListOperationAuditRecord, dictionary);
			}
		}
	}

	private void WriteSPUnifiedFileAuditEntry(Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys)
	{
		if (htProperties == null || !htProperties.ContainsKey("ObjectId"))
		{
			return;
		}
		bool suppressAudit = !SPAuditLog.Enabled;
		bool flag = SPActivityPipeline.EnabledForInterop && !IsInteropForNativeActivityPipelineKillswitchEnabled;
		if (!suppressAudit || flag)
		{
			ActivityResource resource = null;
			SPActivityNative sPActivityNative = (flag ? new SPActivityNative() : null);
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
			SetBaseAuditOperationFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, sPActivityNative, flag, ref suppressAudit);
			SetFileOperationAuditFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, sPActivityNative, flag, out resource);
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			SetEventProperties(dictionary, htProperties, htPiiProperties, excludedKeys, sharePointFileOperationAuditRecord.SourceRelativeUrl);
			if (flag && sPActivityNative != null && sPActivityNative.HaveRecordableActivity)
			{
				SPActivityPipeline.WriteActivityFromInterop(sPActivityNative, resource, suppressAudit, sharePointFileOperationAuditRecord, dictionary);
			}
			else if (!suppressAudit)
			{
				SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
			}
		}
	}

	private void WriteSPUnifiedFileAuditEntryEx(Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys)
	{
		if (htProperties == null || !htProperties.ContainsKey("ObjectId"))
		{
			return;
		}
		bool suppressAudit = !SPAuditLog.Enabled;
		bool activityEnabled = SPActivityPipeline.EnabledForInterop && !IsInteropForNativeActivityPipelineKillswitchEnabled;
		if (suppressAudit && !activityEnabled)
		{
			return;
		}
		ActivityResource resource = null;
		SPActivityNative sPActivityNative = (activityEnabled ? new SPActivityNative() : null);
		SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
		List<string> activityIds = new List<string>();
		List<string> activityTimes = new List<string>();
		List<string> activityCoalescedTimes = new List<string>();
		List<string> isEditActivityCoalescedFlags = new List<string>();
		List<string> loginNames = new List<string>();
		List<string> userKeys = new List<string>();
		int entryCount = 1;
		SetMultiAuthOperationActivityFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, sPActivityNative, ref activityEnabled, out activityIds, out activityTimes, out activityCoalescedTimes, out isEditActivityCoalescedFlags, out loginNames, out userKeys, ref entryCount);
		for (int i = 0; i < entryCount; i++)
		{
			if (activityEnabled && sPActivityNative.IsEditActivityOfMultiAuth)
			{
				htProperties["ActivityId"] = activityIds[i];
				htProperties["ActivityTime"] = activityTimes[i];
				htProperties["ActivityTimeCoalesced"] = activityCoalescedTimes[i];
				htProperties["IsEditActivityCoalesced"] = isEditActivityCoalescedFlags[i];
				htProperties["LoginName"] = loginNames[i];
				htProperties["UserKey"] = userKeys[i];
			}
			SetBaseAuditOperationFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, sPActivityNative, activityEnabled, ref suppressAudit);
			SetFileOperationAuditFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, sPActivityNative, activityEnabled, out resource);
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			SetEventProperties(dictionary, htProperties, htPiiProperties, excludedKeys, sharePointFileOperationAuditRecord.SourceRelativeUrl);
			if (activityEnabled && sPActivityNative != null && sPActivityNative.HaveRecordableActivity)
			{
				SPActivityPipeline.WriteActivityFromInterop(sPActivityNative, resource, suppressAudit, sharePointFileOperationAuditRecord, dictionary);
			}
			else if (!suppressAudit)
			{
				SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
			}
		}
	}

	private void SetMultiAuthOperationActivityFields(SharePointFileOperationAuditRecord auditEntry, Hashtable htProperties, Hashtable htPiiProperties, SPActivityNative activity, ref bool activityEnabled, out List<string> activityIds, out List<string> activityTimes, out List<string> activityCoalescedTimes, out List<string> isEditActivityCoalescedFlags, out List<string> loginNames, out List<string> userKeys, ref int entryCount)
	{
		activityIds = new List<string>();
		activityTimes = new List<string>();
		activityCoalescedTimes = new List<string>();
		isEditActivityCoalescedFlags = new List<string>();
		loginNames = new List<string>();
		userKeys = new List<string>();
		if (!activityEnabled)
		{
			return;
		}
		if (htProperties.ContainsKey("IsEditActivityOfMultiAuth"))
		{
			string text = htProperties["IsEditActivityOfMultiAuth"] as string;
			if (int.TryParse(text, out var result))
			{
				activity.IsEditActivityOfMultiAuth = result != 0;
			}
			else
			{
				ULS.SendTraceTag(36284121u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse IsEditActivityOfMultiAuth: {0}", text);
			}
		}
		if (activity.IsEditActivityOfMultiAuth)
		{
			activityIds = (htProperties["ActivityId"] as string).Split(',').ToList();
			activityTimes = (htProperties["ActivityTime"] as string).Split(',').ToList();
			activityCoalescedTimes = (htProperties["ActivityTimeCoalesced"] as string).Split(',').ToList();
			isEditActivityCoalescedFlags = (htProperties["IsEditActivityCoalesced"] as string).Split(',').ToList();
			loginNames = (htProperties["LoginName"] as string).Split(new string[1] { "927FF296-5CF1-48AF-9ABB-2CD42C1E6A6C" }, StringSplitOptions.None).ToList();
			userKeys = (htProperties["UserKey"] as string).Split(new string[1] { "927FF296-5CF1-48AF-9ABB-2CD42C1E6A6C" }, StringSplitOptions.None).ToList();
			entryCount = loginNames.Count;
			if (activityIds.Count != entryCount || activityTimes.Count != entryCount || activityCoalescedTimes.Count != entryCount || isEditActivityCoalescedFlags.Count != entryCount || userKeys.Count != entryCount)
			{
				ULS.SendTraceTag(36284122u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Invalid number of activities entries for multi author edit activity attribution! ids: {0} times: {1} ctimes: {2} cflags: {3} login names: {4}, userkeys: {5}", htProperties["ActivityId"] as string, htProperties["ActivityTime"] as string, htProperties["ActivityTimeCoalesced"] as string, htProperties["IsEditActivityCoalesced"] as string, SPAuditLog.FormatForPIIScrub(htProperties["LoginName"] as string), htProperties["UserKey"] as string);
				entryCount = 1;
				activityEnabled = false;
			}
		}
	}

	private void SetFileOperationAuditFields(SharePointFileOperationAuditRecord auditEntry, Hashtable htProperties, Hashtable htPiiProperties, SPActivityNative activity, bool activityEnabled, out ActivityResource resource)
	{
		resource = null;
		Guid result = Guid.Empty;
		if (htProperties.ContainsKey("SiteId"))
		{
			Guid.TryParse(htProperties["SiteId"] as string, out result);
		}
		if (htProperties.Contains("VirusInfo"))
		{
			string text = htProperties["VirusInfo"] as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				auditEntry.VirusInfo = text;
			}
		}
		if (htProperties.Contains("VirusVendor"))
		{
			string text2 = htProperties["VirusVendor"] as string;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				auditEntry.VirusVendor = text2;
			}
		}
		if (htProperties.ContainsKey("ObjectId"))
		{
			auditEntry.SetObjectInfoFromNativePath(result, SPResourcePath.FromDecodedUrl(htProperties["ObjectId"] as string), SPResourcePath.FromDecodedUrl(htProperties["HostUrl"] as string), SPResourcePath.FromDecodedUrl(htProperties["SiteUrl"] as string), SPResourcePath.FromDecodedUrl(htProperties["DestUrl"] as string));
			if (activityEnabled && activity.HaveRecordableActivity)
			{
				string text3 = htProperties["ObjectId"] as string;
				string text4 = htProperties["DestUrl"] as string;
				string path = htProperties["SiteUrl"] as string;
				string path2 = htProperties["HostUrl"] as string;
				string path3 = (string.IsNullOrEmpty(text4) ? text3 : text4);
				resource = new SPActivityResourceNative(auditEntry, SPResourcePath.FromDecodedUrl(path3), SPResourcePath.FromDecodedUrl(path), SPResourcePath.FromDecodedUrl(path2));
			}
		}
	}

	private void SetListOperationAuditFields(SharePointListOperationAuditRecord auditEntry, Hashtable htProperties, Hashtable htPiiProperties)
	{
		if (htProperties.ContainsKey("ObjectId"))
		{
			auditEntry.ObjectId = htProperties["ObjectId"] as string;
		}
		if (htProperties.ContainsKey("ListTitle"))
		{
			auditEntry.ListTitle = htProperties["ListTitle"] as string;
		}
		if (htProperties.ContainsKey("ListBaseType") && int.TryParse(htProperties["ListBaseType"] as string, out var result))
		{
			auditEntry.ListBaseType = ((SPBaseType)result).ToString();
		}
		if (htProperties.ContainsKey("ListBaseTemplateType") && int.TryParse(htProperties["ListBaseType"] as string, out var result2))
		{
			auditEntry.ListBaseTemplateType = ((SPListTemplateType)result2).ToString();
		}
	}

	private void SetBaseAuditOperationFields(SharePointBaseAuditRecord auditEntry, Hashtable htProperties, Hashtable htPiiProperties, SPActivityNative activity, bool activityEnabled, ref bool suppressAudit)
	{
		string text = htProperties["LoginName"].ToString();
		SPClaim identityClaim = null;
		if (activityEnabled && activity == null)
		{
			ULS.SendTraceTag(36446210u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPManagedCodeInterop::SetBaseAuditOperationFields - SPActivityNative parameter is null.");
			throw new ArgumentNullException("activity");
		}
		if (IsInteropForNativeActivityPipelineKillswitchEnabled)
		{
			if (SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out identityClaim) && SPOriginalIssuerType.Windows == SPOriginalIssuers.GetIssuerType(identityClaim.OriginalIssuer))
			{
				auditEntry.SetUserProperties(identityClaim.Value, htProperties["UserKey"] as string);
			}
			else
			{
				auditEntry.SetUserProperties(text, htProperties["UserKey"] as string);
			}
		}
		else
		{
			string text2 = ((!SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out identityClaim) || SPOriginalIssuerType.Windows != SPOriginalIssuers.GetIssuerType(identityClaim.OriginalIssuer)) ? text : identityClaim.Value);
			auditEntry.SetUserProperties(text2, htProperties["UserKey"] as string);
			if (activityEnabled)
			{
				activity.ActorLoginName = text2;
			}
		}
		if (activityEnabled)
		{
			if (htProperties.ContainsKey("ActivityTime") && htProperties.ContainsKey("ActivityId"))
			{
				string text3 = htProperties["ActivityTime"] as string;
				string text4 = htProperties["ActivityId"] as string;
				DateTime result;
				int result2;
				if (string.IsNullOrEmpty(text3) || text4 == null || text4.Length == 0)
				{
					ULS.SendTraceTag(36230237u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Activity Enabled but no Activity in interop");
				}
				else if (DateTime.TryParse(text3, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out result) && int.TryParse(text4, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
				{
					activity.ActivityCreationAttributes = new ActivityCreationAttributes(result, result2);
				}
				else
				{
					ULS.SendTraceTag(36230238u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity time: {0} id: {1}", text3, text4);
				}
			}
			if (htProperties.ContainsKey("ActivityType"))
			{
				string text5 = htProperties["ActivityType"] as string;
				if (!string.IsNullOrEmpty(text5))
				{
					if (long.TryParse(text5, out var result3))
					{
						activity.SetSqlActivityType(result3);
					}
					else
					{
						ULS.SendTraceTag(36230239u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity type sql: {0}", text5);
					}
				}
			}
			if (activity.HaveRecordableActivity && htProperties.ContainsKey("ActivityTimeCoalesced") && htProperties.ContainsKey("IsEditActivityCoalesced"))
			{
				string text6 = htProperties["ActivityTimeCoalesced"] as string;
				string text7 = htProperties["IsEditActivityCoalesced"] as string;
				if (int.TryParse(text7, out var result4))
				{
					activity.IsEditActivityCoalesced = result4 != 0;
				}
				else
				{
					ULS.SendTraceTag(36230240u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse IsEditActivityCoalesced: {0}", text7);
				}
				if (activity.IsEditActivityCoalesced)
				{
					if (DateTime.TryParse(text6, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result5))
					{
						activity.CoalescedTime = result5;
					}
					else
					{
						ULS.SendTraceTag(36230241u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity coalesce time: {0}", text6);
					}
				}
				if (activity.IsEditActivityCoalesced && !activity.CoalescedTime.HasValue)
				{
					ULS.SendTraceTag(36230242u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity is coalesced but don't have coalesce time");
				}
			}
		}
		if (htProperties.ContainsKey("IsAuditSuppressed"))
		{
			string text8 = htProperties["IsAuditSuppressed"] as string;
			if (int.TryParse(text8, out var result6))
			{
				suppressAudit = result6 != 0;
			}
			else
			{
				ULS.SendTraceTag(36230243u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse audit suppressed: {0}", text8);
			}
			if (suppressAudit && activityEnabled && !activity.HaveRecordableActivity)
			{
				ULS.SendTraceTag(36230272u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Don't have Activity and Audit is suppressed");
			}
		}
		if (htProperties.ContainsKey("OrgId") && Guid.TryParse(htProperties["OrgId"] as string, out var result7))
		{
			SetOrganizationId(auditEntry, result7);
		}
		if (htProperties.ContainsKey("Operation"))
		{
			auditEntry.Operation = htProperties["Operation"] as string;
		}
		Guid result8 = Guid.Empty;
		if (htProperties.ContainsKey("SiteId") && Guid.TryParse(htProperties["SiteId"] as string, out result8))
		{
			auditEntry.Site = result8;
		}
		Guid result9 = Guid.Empty;
		if (htProperties.ContainsKey("WebId") && Guid.TryParse(htProperties["WebId"] as string, out result9))
		{
			auditEntry.WebId = result9;
		}
		Guid result10 = Guid.Empty;
		if (htProperties.ContainsKey("DocumentId") && Guid.TryParse(htProperties["DocumentId"] as string, out result10))
		{
			auditEntry.ListItemUniqueId = result10;
		}
		Guid result11 = Guid.Empty;
		if (htProperties.ContainsKey("ListId") && Guid.TryParse(htProperties["ListId"] as string, out result11) && result11 != Guid.Empty)
		{
			auditEntry.ListId = result11;
		}
		if (htProperties.ContainsKey("IpAddress"))
		{
			string text9 = htProperties["IpAddress"] as string;
			if (!string.IsNullOrEmpty(text9))
			{
				auditEntry.ClientIP = text9;
			}
		}
		if (htProperties.ContainsKey("Type"))
		{
			auditEntry.ItemType = htProperties["Type"] as string;
		}
		if (htProperties.ContainsKey("UserAgent"))
		{
			auditEntry.UserAgent = htProperties["UserAgent"] as string;
		}
	}

	private void SetEventProperties(Dictionary<string, KeyValuePair<bool, string>> dict, Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys, string SourceRelativeUrl = null)
	{
		if (htProperties.Count > 0)
		{
			foreach (string key in htProperties.Keys)
			{
				if (!excludedKeys.Contains(key))
				{
					dict.Add(key, new KeyValuePair<bool, string>(key: false, htProperties[key] as string));
				}
			}
		}
		if (htPiiProperties.Count <= 0)
		{
			return;
		}
		foreach (string key2 in htPiiProperties.Keys)
		{
			if (!excludedKeys.Contains(key2))
			{
				if (!key2.Equals("ParentFolderName"))
				{
					dict.Add(key2, new KeyValuePair<bool, string>(key: true, htPiiProperties[key2] as string));
				}
				else
				{
					dict.Add(key2, new KeyValuePair<bool, string>(key: true, SourceRelativeUrl ?? string.Empty));
				}
			}
		}
	}

	private void WriteUserEngagementEventLog(object[,] properties, object[,] piiProperties)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("EngagementName", null);
		dictionary.Add("SiteSubscriptionId", null);
		dictionary.Add("UserKey", null);
		dictionary.Add("UserLogin", null);
		dictionary.Add("UserAgent", null);
		Hashtable hashtable = null;
		if (properties != null && properties.Length > 0)
		{
			hashtable = SPUtility.HashtableFromArray(properties);
		}
		Hashtable hashtable2 = null;
		if (piiProperties != null && piiProperties.Length > 0)
		{
			hashtable2 = SPUtility.HashtableFromArray(piiProperties);
		}
		SPUserEngagementBag sPUserEngagementBag = new SPUserEngagementBag();
		if (hashtable != null)
		{
			foreach (string key in hashtable.Keys)
			{
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] = (string)hashtable[key];
				}
				else
				{
					sPUserEngagementBag.TryAdd(key, hashtable[key]);
				}
			}
		}
		if (hashtable2 != null)
		{
			foreach (string key2 in hashtable2.Keys)
			{
				sPUserEngagementBag.TryAdd(key2, hashtable2[key2], scrub: true);
			}
		}
		string engagementName = dictionary["EngagementName"];
		string input = dictionary["SiteSubscriptionId"];
		string userKey = dictionary["UserKey"];
		string userLogin = dictionary["UserLogin"];
		string userAgent = dictionary["UserAgent"];
		Guid result = Guid.Empty;
		if (!Guid.TryParse(input, out result))
		{
			result = Guid.Empty;
		}
		SPUserEngagement.WriteLogWithPiiNative(engagementName, userLogin, result, userAgent, userKey, sPUserEngagementBag);
	}

	private void WriteSimpleEventLog(string eventName, object[,] properties)
	{
		Hashtable hashtable = null;
		if (properties.Length > 0)
		{
			hashtable = SPUtility.HashtableFromArray(properties);
		}
		Dictionary<string, object> dictionary = null;
		if (hashtable != null && hashtable.Count > 0)
		{
			dictionary = new Dictionary<string, object>();
			foreach (string key in hashtable.Keys)
			{
				dictionary.Add(key, hashtable[key]);
			}
		}
		SPSimpleUsageEventLog.WriteLog(eventName, dictionary);
	}

	public void GetActivatedKillSwitches(out Guid[] activatedKillSwitches)
	{
		activatedKillSwitches = SPKillSwitch.GetActivatedKillSwitches().ToArray();
	}
}
