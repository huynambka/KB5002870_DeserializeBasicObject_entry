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

namespace Microsoft.SharePoint
{
	// Token: 0x0200153E RID: 5438
	internal class SPManagedCodeInterop : ISPManagedCodeInterop
	{
		// Token: 0x0600DE77 RID: 56951 RVA: 0x00578BF0 File Offset: 0x00576DF0
		private static Stream StreamFromFileHandle(IntPtr fileHandle, long fileOffset)
		{
			SafeFileHandle safeFileHandle = new SafeFileHandle(fileHandle, false);
			return new FileStream(safeFileHandle, FileAccess.Read, 32768, false)
			{
				Position = fileOffset
			};
		}

		// Token: 0x0600DE78 RID: 56952 RVA: 0x00578C1C File Offset: 0x00576E1C
		private static BinaryWriter BinaryWriterFromFileHandle(IntPtr fileHandle)
		{
			SafeFileHandle safeFileHandle = new SafeFileHandle(fileHandle, false);
			FileStream fileStream = new FileStream(safeFileHandle, FileAccess.Write, 32768, false);
			return new BinaryWriter(fileStream);
		}

		// Token: 0x0600DE79 RID: 56953 RVA: 0x00578C48 File Offset: 0x00576E48
		public object CreateFileStreamManager(Guid databaseId)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableAntler))
			{
				return new SPFileStreamReaderWriter(databaseId, FilePartitionId.Content);
			}
			return new SPFileStreamManager(PartitionDefinition.Content.SqlId, true, null, databaseId, null);
		}

		// Token: 0x0600DE7A RID: 56954 RVA: 0x00578C90 File Offset: 0x00576E90
		public IClose CreateScope(uint tagId, uint category, uint level, string name)
		{
			return SPMonitoredScopeFactory.CreateAsIClose(tagId, new ULSCatBase(category), (ULSTraceLevel)Enum.ToObject(typeof(ULSTraceLevel), level), name, SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, true, new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter(),
				new SPSqlQueryCounter(),
				new SPExecutionTimeCounter(150U)
			});
		}

		// Token: 0x0600DE7B RID: 56955 RVA: 0x00578CE8 File Offset: 0x00576EE8
		public bool HandleNotification(Guid alertId, Guid siteId, Guid webId, Guid listId, int listItemId, int userId, int alertType, int alertFrequency, DateTime deliveryTime, int eventTypeBitmask, ref object eventData, string alertTemplateName, string siteUrl, string webUrl, string alertProperties, string handlerAssemblyName, string handlerClassName, string handlerProperties, string recipientEmail, string subject, string body, int lcid, ref object headers)
		{
			return SPAlertManager.HandleNotification(alertId, siteId, webId, listId, listItemId, userId, alertType, alertFrequency, deliveryTime, eventTypeBitmask, ref eventData, alertTemplateName, siteUrl, webUrl, alertProperties, handlerAssemblyName, handlerClassName, handlerProperties, recipientEmail, subject, body, lcid, ref headers);
		}

		// Token: 0x0600DE7C RID: 56956 RVA: 0x00578D28 File Offset: 0x00576F28
		public void GetRolesForUser(Guid webApplicationId, Guid siteId, int nUrlZone, string userFullLogin, out uint count, out string roles)
		{
			string text = null;
			bool flag = false;
			string providerName = SPUtility.GetProviderName(userFullLogin);
			string accountName = SPUtility.GetAccountName(userFullLogin);
			if (string.IsNullOrEmpty(providerName))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidArgumentText", new object[] { "userFullLogin" }));
			}
			SPWebApplication spwebApplication = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
			foreach (SPIisSettings spiisSettings in spwebApplication.IisSettings.Values)
			{
				if (SPUtility.StsCompareStrings(spiisSettings.MembershipProviderName, providerName))
				{
					flag = true;
					text = spiisSettings.RoleManagerName;
					break;
				}
			}
			if (!flag)
			{
				throw new ConfigurationErrorsException(SPResource.GetString("CannotFindUser", new object[0]));
			}
			if (string.IsNullOrEmpty(text))
			{
				count = 0U;
				roles = null;
				return;
			}
			SPClaimsOperationContext spclaimsOperationContext = SPClaimsOperationContext.Create(webApplicationId, siteId, (SPUrlZone)nUrlZone);
			using (new SPClaimsOperationContextScope(spclaimsOperationContext))
			{
				SPSecurity.GetRolesForUser(text, accountName, out count, out roles);
			}
		}

		// Token: 0x0600DE7D RID: 56957 RVA: 0x00578E54 File Offset: 0x00577054
		public void GetRolesForPublishingCacheSuperReader(string userName, out uint count, out string roles)
		{
			count = 0U;
			roles = null;
			bool flag = false;
			try
			{
				string[] array = null;
				if (string.IsNullOrEmpty(userName))
				{
					ULS.SendTraceTag(17961410U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Supplied 'userName' is null or empty. Value: '{0}'.", new object[] { userName ?? "Null" });
				}
				else
				{
					ULS.SendTraceTag(17961411U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting roles from the claims auth role provider.");
					string accountName = SPUtility.GetAccountName(userName);
					if (!SPClaimsAuthRoleProvider.TryGetRolesForPublishingCacheSuperReader(accountName, out array))
					{
						ULS.SendTraceTag(17961412U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPClaimsAuthRoleProvider returned no claims for user. User: '{0}'.", new object[] { userName });
					}
					else
					{
						count = (uint)array.Length;
						roles = SPSecurity.GetRolesString("c".ToLower(), array);
						ULS.SendTraceTag(17961413U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Got roles for user from SPClaimsAuthRoleProvider. Count: '{0}', User: '{1}'.", new object[]
						{
							count.ToString(CultureInfo.InvariantCulture),
							userName
						});
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(17961414U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetRolesForPublishingCacheSuperReader failed. User: '{0}', Exception: '{1}'. Stack: '{2}'.", new object[]
				{
					userName ?? "Null",
					ex,
					ex.StackTrace
				});
			}
			if (!flag)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "GetRolesForPublishingCacheSuperReader failed. User: '{0}'.", new object[] { userName ?? "Null" });
				ULS.SendTraceTag(17961415U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, text);
				throw new COMException(text, -2147467259);
			}
			ULS.SendTraceTag(17961416U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetRolesForPublishingCacheSuperReader succeeded. User: '{0}', Roles count: '{1}'.", new object[]
			{
				userName ?? "Null",
				count.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600DE7E RID: 56958 RVA: 0x00579020 File Offset: 0x00577220
		public void GetTokenGroupsFromAD(Guid webApplicationId, ref byte[] binarySid, string ntDomainName, out int[] groupSizes, out byte[] tokenGroups)
		{
			groupSizes = null;
			tokenGroups = null;
			int num = 0;
			SPWebApplication spwebApplication = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
			SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(spwebApplication, ntDomainName);
			if (domainControllerToSearch == null)
			{
				throw new ArgumentException("ntDomainName");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "(&(objectSID={0}))", new object[] { PeopleEditor.GetLDAPOctetString(binarySid, true) });
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectorySearcher directorySearcher = domainControllerToSearch.GetDirectorySearcher();
					directorySearcher.Filter = text;
					directorySearcher.PageSize = 1;
					directorySearcher.SearchScope = SearchScope.Subtree;
					directorySearcher.SizeLimit = 1;
					directorySearcher.ReferralChasing = ReferralChasingOption.None;
					global::System.DirectoryServices.SearchResult searchResult = directorySearcher.FindOne();
					if (searchResult != null)
					{
						using (DirectoryEntry directoryEntry = searchResult.GetDirectoryEntry())
						{
							directoryEntry.RefreshCache(new string[] { "tokenGroups" });
							PropertyValueCollection propertyValueCollection = directoryEntry.Properties["tokenGroups"];
							int num2 = propertyValueCollection.Count + 1;
							groupSizes = new int[num2];
							groupSizes[0] = SPManagedCodeInterop.authenticatedUserSid.BinaryLength;
							num += SPManagedCodeInterop.authenticatedUserSid.BinaryLength + 1;
							int num3 = 1;
							foreach (object obj in propertyValueCollection)
							{
								byte[] array = (byte[])obj;
								groupSizes[num3] = array.Length;
								num += array.Length + 1;
								num3++;
							}
							tokenGroups = new byte[num];
							SPManagedCodeInterop.authenticatedUserSid.GetBinaryForm(tokenGroups, 0);
							int num4 = SPManagedCodeInterop.authenticatedUserSid.BinaryLength + 1;
							foreach (object obj2 in propertyValueCollection)
							{
								byte[] array2 = (byte[])obj2;
								array2.CopyTo(tokenGroups, num4);
								num4 += array2.Length;
								tokenGroups[num4] = 0;
								num4++;
							}
						}
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0600DE7F RID: 56959 RVA: 0x0057937C File Offset: 0x0057757C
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
				using (SPSite spsite = new SPSite(siteId, SPFarm.Local, zone))
				{
					using (SPWeb spweb = spsite.OpenWeb(serverRelUrl))
					{
						if (userSelectionScope != -1)
						{
							SPGroup byIDNoThrow = spweb.SiteGroups.GetByIDNoThrow(userSelectionScope);
							if (byIDNoThrow != null)
							{
								spUsers = byIDNoThrow.Users;
							}
						}
						principalInfo = SPUtility.ResolvePrincipal(spweb, input, (SPPrincipalType)principalType, (SPPrincipalSource)principalSource, spUsers, inputIsEmailOnly);
						claimProviderContext = new Uri(spweb.Url);
					}
				}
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

		// Token: 0x0600DE80 RID: 56960 RVA: 0x005794D8 File Offset: 0x005776D8
		public void GetSiteSubscriptionUserAccountDirectoryPath(Guid siteId, out string userAccountDirectoryPath)
		{
			userAccountDirectoryPath = string.Empty;
			using (SPSite spsite = new SPSite(siteId))
			{
				if (spsite.SiteSubscription != null)
				{
					SPServiceContext context = SPServiceContext.GetContext(spsite);
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
					settings.TryGetAdminProperty("UserAccountDirectoryPath", out userAccountDirectoryPath);
				}
			}
		}

		// Token: 0x0600DE81 RID: 56961 RVA: 0x00579534 File Offset: 0x00577734
		public bool IsFileLevelIrmEnabled(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPFileIrmDownloadPath, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8792010U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsFileLevelIrmEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600DE82 RID: 56962 RVA: 0x00579598 File Offset: 0x00577798
		public bool IsIrmTemplateEnabled(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmTemplate, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8999428U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsIrmTemplateEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600DE83 RID: 56963 RVA: 0x005795FC File Offset: 0x005777FC
		public bool IsDlpLevelIrmEnabled(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPDlpIrmSettings, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9027790U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsDlpLevelIrmEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600DE84 RID: 56964 RVA: 0x00579660 File Offset: 0x00577860
		public bool IsIrmBlockMoveEnabled(Guid tenantId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmBlockMove, null, tenantId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16871776U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "IsIrmBlockMoveEnabled caught an exception checking flight status on tenant: {0}. Exception: {1}", new object[]
				{
					tenantId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600DE85 RID: 56965 RVA: 0x005796C4 File Offset: 0x005778C4
		public bool OauthRmsoEnabled()
		{
			bool flag = false;
			try
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.OauthRmso, new KeyValuePair<string, string>[0]);
				flag = expFeature.Enabled;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6322146U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "OauthRmsoEnabled caught an exception checking flight status on the global snapshot. Exception: {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x0600DE86 RID: 56966 RVA: 0x00579734 File Offset: 0x00577934
		public bool ImprovedEmailDigestEnabled()
		{
			bool flag = false;
			try
			{
				VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.ImprovedEmailDigest, new KeyValuePair<string, string>[0]);
				flag = expFeature.Enabled;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8947651U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "ImprovedEmailDigestEnabled caught an exception checking flight status on the global snapshot. Exception: {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x0600DE87 RID: 56967 RVA: 0x005797A4 File Offset: 0x005779A4
		public bool IsFeatureEnabledForTenant(int expFeatureId, Guid siteSubscriptionId)
		{
			bool flag = false;
			try
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled((ExpFeatureId)expFeatureId, null, siteSubscriptionId);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36976025U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Caught an exception checking '{0}' flight status. Exception: {0}", new object[]
				{
					expFeatureId,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x0600DE88 RID: 56968 RVA: 0x00579954 File Offset: 0x00577B54
		public void GetOauthRmsoToken(string rmsoServiceRequestUrl, string rmsoServiceChallengeString, Guid webApplicationId, Guid siteSubscriptionId, out string oauthRmsoToken)
		{
			bool flag = true;
			oauthRmsoToken = string.Empty;
			ULS.SendTraceTag(17049738U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Requesting for OAuth token for RMSO service request [{0}] with challenge info [{1}].", new object[] { rmsoServiceRequestUrl, rmsoServiceChallengeString });
			if (rmsoServiceRequestUrl.IndexOf(Uri.SchemeDelimiter) == -1)
			{
				rmsoServiceRequestUrl = Uri.UriSchemeHttps + Uri.SchemeDelimiter + rmsoServiceRequestUrl;
			}
			Uri requestUri = null;
			if (!Uri.TryCreate(rmsoServiceRequestUrl, UriKind.Absolute, out requestUri))
			{
				ULS.SendTraceTag(6322147U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "RMSO service request [{0}] is not valid URI and cannot get OAuth token.", new object[] { rmsoServiceRequestUrl });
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
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
					OAuth2BearerAuthenticationModule oauth2BearerAuthenticationModule = new OAuth2BearerAuthenticationModule();
					if (string.IsNullOrWhiteSpace(rmsoServiceChallengeString))
					{
						authorization = oauth2BearerAuthenticationModule.PreAuthenticate(httpWebRequest, tenantCredentials);
						if (authorization == null)
						{
							ULS.SendTraceTag(7206432U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Preauthenticate did not return valid auhtorization.");
						}
					}
					else
					{
						authorization = oauth2BearerAuthenticationModule.Authenticate(rmsoServiceChallengeString, httpWebRequest, tenantCredentials);
						if (authorization == null)
						{
							ULS.SendTraceTag(7206433U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Authenticate did not return valid auhtorization.");
						}
					}
				}
				else
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						SPServiceContextScope spserviceContextScope = null;
						if (webApplicationId != Guid.Empty)
						{
							SPWebApplication spwebApplication = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
							SPServiceContext context = SPServiceContext.GetContext(spwebApplication, siteSubscriptionId);
							spserviceContextScope = new SPServiceContextScope(context);
						}
						using (spserviceContextScope)
						{
							tenantCredentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, null);
							HttpWebRequest httpWebRequest2 = (HttpWebRequest)WebRequest.Create(requestUri);
							OAuth2BearerAuthenticationModule oauth2BearerAuthenticationModule2 = new OAuth2BearerAuthenticationModule();
							if (string.IsNullOrWhiteSpace(rmsoServiceChallengeString))
							{
								authorization = oauth2BearerAuthenticationModule2.PreAuthenticate(httpWebRequest2, tenantCredentials);
								if (authorization == null)
								{
									ULS.SendTraceTag(36976026U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Preauthenticate did not return valid auhtorization.");
								}
							}
							else
							{
								authorization = oauth2BearerAuthenticationModule2.Authenticate(rmsoServiceChallengeString, httpWebRequest2, tenantCredentials);
								if (authorization == null)
								{
									ULS.SendTraceTag(36976027U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Authenticate did not return valid auhtorization.");
								}
							}
						}
					});
				}
				oauthRmsoToken = ((authorization == null) ? string.Empty : string.Format("Authorization: {0}", authorization.Message));
				ULS.SendTraceTag(6322176U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Medium, "Got RMSO OAuth token [{0}] for RMSO service request [{1}] with challenge info [{2}].", new object[] { oauthRmsoToken, rmsoServiceRequestUrl, rmsoServiceChallengeString });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6322177U, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "Failed to get OAuth token for RMSO service request [{0}] with challenge info [{1}]. Exception is: {2}.", new object[]
				{
					rmsoServiceRequestUrl,
					rmsoServiceChallengeString,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600DE89 RID: 56969 RVA: 0x00579BCC File Offset: 0x00577DCC
		public void GetSiteSubscriptionIrmCertificateServer(Guid siteId, out bool siteSubscriptionExist, out string irmServerAddress)
		{
			siteSubscriptionExist = false;
			irmServerAddress = string.Empty;
			using (SPSite spsite = new SPSite(siteId))
			{
				if (spsite.SiteSubscription != null)
				{
					siteSubscriptionExist = true;
					SPSiteSubscription siteSubscription = spsite.SiteSubscription;
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					settings.TryGetProperty("IrmServerUrl", out irmServerAddress);
				}
			}
		}

		// Token: 0x0600DE8A RID: 56970 RVA: 0x00579C2C File Offset: 0x00577E2C
		public void GetUserInfoFromAD(Guid siteId, string loginName, string userAccountDirectoryPath, out bool userExists, out string email, out string title, out string jobTitle, out string department, out string sip, out string mobilePhone)
		{
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
			SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(spsiteLookupInfo.ApplicationId);
			userExists = SPUtility.GetUserInfoFromAD(spwebApplication, loginName, userAccountDirectoryPath, out email, out title, out jobTitle, out department, out sip, out mobilePhone);
		}

		// Token: 0x0600DE8B RID: 56971 RVA: 0x00579C74 File Offset: 0x00577E74
		private void GetUserInfoFromLoginName(SPClaimsOperationContext claimsOperationContext, string loginName, out bool userExists, out string title, bool bIsRole, out string userKey)
		{
			ULS.SendTraceTag(22128729U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromLoginName: Called method. LoginName: '{0}', bIsRole: '{1}'.", new object[]
			{
				loginName ?? string.Empty,
				bIsRole
			});
			title = SPClaimEncodingManager.DecodeClaim(loginName).Value;
			if (bIsRole)
			{
				userKey = loginName;
			}
			else
			{
				if (claimsOperationContext != null)
				{
					using (new SPClaimsOperationContextScope(claimsOperationContext))
					{
						userKey = SPUtility.GetFullUserKeyFromFullName(loginName).ToLowerInvariant();
						goto IL_007F;
					}
				}
				userKey = SPUtility.GetFullUserKeyFromFullName(loginName).ToLowerInvariant();
			}
			IL_007F:
			userExists = true;
			ULS.SendTraceTag(22128730U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromLoginName: Called completed. Title: '{0}', UserKey: '{1}'.", new object[]
			{
				title ?? string.Empty,
				userKey
			});
		}

		// Token: 0x0600DE8C RID: 56972 RVA: 0x00579E28 File Offset: 0x00578028
		public void GetUserInfoFromMembershipProvider(Guid siteId, string loginName, bool bIsRole, out bool userExists, out string email, out string title, out string userKey, out string mobilePhone, out bool isShareByEmailGuestUser)
		{
			ULS.SendTraceTag(8741390U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromMembershipProvider: Called method. SiteID: '{0}', LoginName: '{1}', bIsRole: '{2}'.", new object[]
			{
				siteId,
				loginName ?? string.Empty,
				bIsRole
			});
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
				ULS.SendTraceTag(8741391U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetUserInfoFromMembershipProvider: Calling ResolvePrincipal. LoginName: '{0}', bIsRole: '{1}'.", new object[]
				{
					loginName ?? string.Empty,
					bIsRole
				});
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					scope = "site";
					using (SPSite site = new SPSite(siteId, SPUserToken.SystemAccount))
					{
						scopeIdentifier = site.ID;
						ULS.SendTraceTag(4474460U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Calling ResolvePrincipal. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", new object[] { loginName, bIsRole, scope, scopeIdentifier });
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							principal = SPUtility.ResolvePrincipal(site.RootWeb, loginName, bIsRole ? SPPrincipalType.SecurityGroup : SPPrincipalType.User, bIsRole ? SPPrincipalSource.RoleProvider : SPPrincipalSource.MembershipProvider, null, false);
							claimsOperationContext = SPClaimsOperationContext.Create(site);
							ULS.SendTraceTag(4474461U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Returned from ResolvePrincipal without exception. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", new object[] { loginName, bIsRole, scope, scopeIdentifier });
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3242138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception in SPUtility.ResolvePrincipal. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}', Exception: '{4}'.", new object[] { loginName, bIsRole, scope, scopeIdentifier, ex });
				if (!bIsRole)
				{
					throw;
				}
			}
			if (principal == null)
			{
				ULS.SendTraceTag(4474462U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ResolvePrincipal did NOT find a match. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", new object[] { loginName, bIsRole, scope, scopeIdentifier });
				bool flag = HttpContext.Current == null && OperationContext.Current == null;
				if (flag)
				{
					ULS.SendTraceTag(4474463U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetUserInfoFromMembershipProvider is in non web context so we are falling back.");
					if (!bIsRole)
					{
						ULS.SendTraceTag(20713699U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "GetUserInfoFromMembershipProvider is in non web context and failed to resolve a user.This means we are not going to have mail,IsShareByEmailGuestUser filled with right value for the user '{0}'", new object[] { loginName });
					}
					this.GetUserInfoFromLoginName(claimsOperationContext, loginName, out userExists, out title, bIsRole, out userKey);
				}
				else
				{
					ULS.SendTraceTag(8741393U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "GetUserInfoFromMembershipProvider: Request is in a web context and we can't find the user so we are failing. LoginName: '{0}', bIsRole: '{1}'.", new object[]
					{
						loginName ?? string.Empty,
						bIsRole
					});
				}
			}
			else
			{
				ULS.SendTraceTag(4474464U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "ResolvePrincipal found a match. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}'.", new object[] { loginName, bIsRole, scope, scopeIdentifier });
				userExists = true;
				email = principal.Email;
				title = principal.DisplayName;
				mobilePhone = principal.Mobile;
				isShareByEmailGuestUser = principal.IsShareByEmailGuestUser;
				if (bIsRole)
				{
					userKey = loginName;
				}
				else
				{
					if (claimsOperationContext != null)
					{
						using (new SPClaimsOperationContextScope(claimsOperationContext))
						{
							userKey = SPUtility.GetFullUserKeyFromFullName(principal.LoginName).ToLowerInvariant();
							goto IL_045D;
						}
					}
					userKey = SPUtility.GetFullUserKeyFromFullName(principal.LoginName).ToLowerInvariant();
				}
			}
			IL_045D:
			ULS.SendTraceTag(4474465U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "GetUserInfoFromMembershipProvider completed. LoginName: '{0}', bIsRole: '{1}' Scope: '{2}', ScopeID: '{3}', Key: '{4}'.", new object[]
			{
				loginName,
				bIsRole,
				scope,
				scopeIdentifier,
				userKey ?? string.Empty
			});
		}

		// Token: 0x0600DE8D RID: 56973 RVA: 0x0057A35C File Offset: 0x0057855C
		public SPPrincipalInfo GetUserFromFederatedDirectory(string loginName)
		{
			SPPrincipalInfo spprincipalInfo = null;
			if (string.IsNullOrEmpty(loginName))
			{
				ULS.SendTraceTag(20713728U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "GetUserFromFederatedDirectory: login name was null or empty. return null.");
				return spprincipalInfo;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPManagedCodeInterop:GetUserFromFederatedDirectory", TaggingUtilities.ReserveTag(20713729U), TaggingUtilities.ReserveTag(20713730U), TaggingUtilities.ReserveTag(20713731U), SPLogType.Diagnostic, null))
			{
				try
				{
					ULS.SendTraceTag(20713732U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "GetUserFromFederatedDirectory: Calling federated directory to resolve user. LoginName: <name>'{0}'</name>.", new object[] { loginName });
					UserRequestSchema userRequestSchema = new UserRequestSchema();
					DirectorySession directorySession = new DirectorySession(ClientType.SharePointResolveGuestUser, DirectorySessionOptions.ForceAppOnlyAuthentication, null);
					List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
					userRequestSchema.Properties.Add(User.BuiltInSchema.Properties.UserType);
					userRequestSchema.Properties.Add(User.BuiltInSchema.Properties.DisplayName);
					userRequestSchema.Properties.Add(User.BuiltInSchema.Properties.Mail);
					list.Add(new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, loginName));
					IEnumerable<User> users = directorySession.GetUsers(list, MatchOption.Exact, userRequestSchema);
					User user = ((users != null) ? users.FirstOrDefault<User>() : null);
					if (user != null)
					{
						spprincipalInfo = new SPPrincipalInfo(MatchType.EmailAddress, SPPrincipalType.User, loginName, 0, user.Mail, string.Empty, string.Empty, user.DisplayName, string.Empty, string.Empty, user.UserType == UserType.Guest);
						ULS.SendTraceTag(20713733U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "GetUserFromFederatedDirectory: Successfully found user. LoginName: <name>'{0}'</name>.", new object[] { loginName });
						spreliabilityMonitor.Success(null);
					}
					if (spprincipalInfo == null)
					{
						if (loginName.IndexOf("#ext#", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							ULS.SendTraceTag(20713734U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "GetUserFromFederatedDirectory: Failed to resolve user using federated directory and login name has #ext# in it. LoginName: <name>'{0}'</name>.", new object[] { loginName });
							throw new Exception("User is external and we are unable to resolve properties.");
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20713735U), "GetUserFromFederatedDirectory: User not found", null);
						ULS.SendTraceTag(20713736U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "GetUserFromFederatedDirectory: User not found. LoginName: <name>'{0}'</name>.", new object[] { loginName });
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(20713737U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "GetUserFromFederatedDirectory: Failed to resolve user using federated directory. LoginName: <name>'{0}'</name>. Exception:'{1}'.", new object[]
					{
						loginName,
						ex.ToString()
					});
					throw;
				}
			}
			return spprincipalInfo;
		}

		// Token: 0x0600DE8E RID: 56974 RVA: 0x0057A5E8 File Offset: 0x005787E8
		public SPPrincipalInfo GetUserFromFederatedDirectory(SPSite contextSite, string loginName)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(21857665U), ULSCat.msoulscat_WSS_SPFederatedDirectory, "contextSite", contextSite);
			SPPrincipalInfo spprincipalInfo = null;
			if (string.IsNullOrEmpty(loginName))
			{
				ULS.SendTraceTag(21857666U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.High, "GetUserFromFederatedDirectory: login name was null or empty. return null.");
				return spprincipalInfo;
			}
			try
			{
				using (new SPServiceContextScope(SPServiceContext.GetContext(contextSite)))
				{
					spprincipalInfo = this.GetUserFromFederatedDirectory(loginName);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21857667U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "GetUserFromFederatedDirectory: Failed to resolve user using federated directory. LoginName: <name>'{0}'</name>. Exception:'{1}'.", new object[]
				{
					loginName,
					ex.ToString()
				});
				throw;
			}
			return spprincipalInfo;
		}

		// Token: 0x0600DE8F RID: 56975 RVA: 0x0057A6A0 File Offset: 0x005788A0
		public bool IsCurrentUserGlobalAdmin()
		{
			return !SPFarm.Joined || SPFarm.Local.CurrentUserIsAdministrator(true);
		}

		// Token: 0x0600DE90 RID: 56976 RVA: 0x0057A6B6 File Offset: 0x005788B6
		public void GetDomainPropertyFromAD(string domainName, string propertyName, out object value)
		{
			value = SPUtility.GetDomainPropertyFromAD(null, domainName, propertyName);
		}

		// Token: 0x0600DE91 RID: 56977 RVA: 0x0057A6C4 File Offset: 0x005788C4
		public bool CanCurrentUserIgnoreThrottle(Guid siteId)
		{
			if (!SPFarm.Joined || SPFarm.CurrentUserIsBoxAdministrator())
			{
				return true;
			}
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
			SPWebApplication spwebApplication = (SPWebApplication)SPFarm.Local.GetObject(spsiteLookupInfo.ApplicationId);
			return spwebApplication.CurrentUserIgnoreThrottle();
		}

		// Token: 0x0600DE92 RID: 56978 RVA: 0x0057A70C File Offset: 0x0057890C
		public bool IsScriptSafeUrl(Guid siteId, string url)
		{
			bool flag;
			using (SPSite spsite = new SPSite(siteId))
			{
				flag = spsite.IsScriptSafe(url);
			}
			return flag;
		}

		// Token: 0x0600DE93 RID: 56979 RVA: 0x0057A748 File Offset: 0x00578948
		public bool IsRenderingDelta()
		{
			return HttpContext.Current != null && DeltaPage.IsRenderingDelta(HttpContext.Current);
		}

		// Token: 0x0600DE94 RID: 56980 RVA: 0x0057A75D File Offset: 0x0057895D
		public bool IsMobilePageRequest()
		{
			return HttpContext.Current != null && SPMobileUtility.IsMobilePageRequest(HttpContext.Current, HttpContext.Current.Request.Browser);
		}

		// Token: 0x0600DE95 RID: 56981 RVA: 0x0057A784 File Offset: 0x00578984
		public bool RegisterStartupScript(string script)
		{
			SPPageContentManager.RegisterStartupScript(HttpContext.Current.Handler as Page, typeof(DeltaPage), "MDSCAML" + SPManagedCodeInterop.uniqueID.ToString(CultureInfo.InvariantCulture), script);
			SPManagedCodeInterop.uniqueID++;
			return true;
		}

		// Token: 0x17004459 RID: 17497
		// (get) Token: 0x0600DE96 RID: 56982 RVA: 0x0057A7D6 File Offset: 0x005789D6
		private SPOmsMobileFacade MobileFacade
		{
			get
			{
				if (this.mobileFacade == null)
				{
					this.mobileFacade = new SPOmsMobileFacade();
				}
				return this.mobileFacade;
			}
		}

		// Token: 0x0600DE97 RID: 56983 RVA: 0x0057A7F1 File Offset: 0x005789F1
		public void InitMobileMessageQueue(int queueSize)
		{
			this.MobileFacade.QueueSize = queueSize;
		}

		// Token: 0x0600DE98 RID: 56984 RVA: 0x0057A800 File Offset: 0x00578A00
		public void PostWnsNotifications(Guid webappId, Guid databaseId, Guid siteId, Guid webId, ref object subscriptions, int subscriptionCount, int columnCount, string strNotificationIdToIgnore, WnsReasonCode reasonCode)
		{
			try
			{
				SPWnsNotifcationMgr instance = SPWnsNotifcationMgr.GetInstance(webappId);
				instance.PostNotifications(databaseId, siteId, webId, subscriptions, subscriptionCount, columnCount, strNotificationIdToIgnore, reasonCode);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9261197U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Failed to add notifications to queue. Exception - " + ex.ToString());
			}
		}

		// Token: 0x0600DE99 RID: 56985 RVA: 0x0057A860 File Offset: 0x00578A60
		public void AddToWnsNotificationQueue(Guid webappId, Guid databaseId, Guid siteId, Guid webId, Guid listId, Guid alertId, string syncNotificationId, int userid, string wnsChannel, string wnsThrottleExpirationTime, string webPushAppServerPublicKey)
		{
			SPWnsNotifcationMgr instance = SPWnsNotifcationMgr.GetInstance(webappId);
			instance.AddToQueue(databaseId, siteId, webId, listId, alertId, syncNotificationId, userid, wnsChannel, wnsThrottleExpirationTime, 0, true, ULS.CorrelationGetVisibleID(), WnsReasonCode.WnsTimerJob, webPushAppServerPublicKey, null);
		}

		// Token: 0x0600DE9A RID: 56986 RVA: 0x0057A8A0 File Offset: 0x00578AA0
		public void FlushWnsNotificationQueue(Guid webappId)
		{
			SPWnsNotifcationMgr instance = SPWnsNotifcationMgr.GetInstance(webappId);
			instance.FlushQueue();
		}

		// Token: 0x0600DE9B RID: 56987 RVA: 0x0057A8BC File Offset: 0x00578ABC
		public void AddToMobileMessageQueue(Guid alertId, Guid siteId, Guid webId, int userId, int alertType, string recipient, string body, string entityUrl, string propertiesText)
		{
			this.MobileFacade.AddToQueue(alertId, siteId, webId, userId, alertType, recipient, body, entityUrl, propertiesText);
		}

		// Token: 0x0600DE9C RID: 56988 RVA: 0x0057A8E3 File Offset: 0x00578AE3
		public void FlushMobileMessageQueue()
		{
			this.MobileFacade.FlushQueue();
		}

		// Token: 0x0600DE9D RID: 56989 RVA: 0x0057A8F0 File Offset: 0x00578AF0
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

		// Token: 0x0600DE9E RID: 56990 RVA: 0x0057A92C File Offset: 0x00578B2C
		public void IsTenantAdminSite(string rootWebUrl, out bool result)
		{
			SPTenantAdmin.IsTenantAdminSite(rootWebUrl, out result);
		}

		// Token: 0x0600DE9F RID: 56991 RVA: 0x0057A9F4 File Offset: 0x00578BF4
		public void DeleteListItem(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid listid, string itemid)
		{
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPList splist = spweb.Lists[listid];
					if (splist != null && splist.HasExternalDataSource)
					{
						SPServiceContext context = SPServiceContext.GetContext(spsite);
						SPServiceContextScope spserviceContextScope = new SPServiceContextScope(context);
						using (spserviceContextScope)
						{
							splist.DataSource.DeleteItem(itemid);
						}
					}
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
		}

		// Token: 0x0600DEA0 RID: 56992 RVA: 0x0057AAE8 File Offset: 0x00578CE8
		public void GetExternalListFieldSchema(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, Guid listid, out string sxmlExternalListFieldSchema)
		{
			string sxmlSchema = null;
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					SPList splist = spweb.Lists[listid];
					if (splist != null && splist.HasExternalDataSource)
					{
						sxmlSchema = splist.Fields.SchemaXml;
					}
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			sxmlExternalListFieldSchema = sxmlSchema;
		}

		// Token: 0x0600DEA1 RID: 56993 RVA: 0x0057ABC0 File Offset: 0x00578DC0
		public void GetAllowDesignerForWeb(ref byte[] userToken, ref Guid tranLockerId, int nZone, Guid databaseid, Guid siteid, Guid webid, out bool fAllowDesignerForCurrentUser)
		{
			bool fAllow = true;
			SPUtility.SetCurrentThreadLockerId(tranLockerId);
			SPSecurity.RunAsUser(new SPUserToken(userToken), delegate
			{
				SPUrlZone nZone2 = (SPUrlZone)nZone;
				SPSite spsite = null;
				SPWeb spweb = null;
				bool flag = SPFeatureManager.EnsureSiteAndWeb(nZone2, databaseid, siteid, webid, out spsite, out spweb);
				try
				{
					fAllow = spweb.AllowDesignerForCurrentUser;
				}
				finally
				{
					if (flag)
					{
						spsite.Close();
					}
				}
			});
			fAllowDesignerForCurrentUser = fAllow;
		}

		// Token: 0x0600DEA2 RID: 56994 RVA: 0x0057AC28 File Offset: 0x00578E28
		public void BackupSiteStreams(Guid databaseId, Guid siteId, IntPtr fileHandle)
		{
			SPFarm local = SPFarm.Local;
			SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(databaseId);
			if (null == spcontentDatabase)
			{
				Hashtable hashtable = SPThreadContext.Get("unattachedDatabases") as Hashtable;
				SPContentDatabase spcontentDatabase2 = null;
				if (hashtable != null)
				{
					spcontentDatabase2 = (SPContentDatabase)hashtable[databaseId];
				}
				if (null != spcontentDatabase2)
				{
					spcontentDatabase = spcontentDatabase2;
				}
			}
			if (null == spcontentDatabase)
			{
				ULS.SendTraceTag(1714846309U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Could not find database with id={0}", new object[] { databaseId });
				throw new ArgumentException("Could not find database with id=" + databaseId);
			}
			using (BinaryWriter binaryWriter = SPManagedCodeInterop.BinaryWriterFromFileHandle(fileHandle))
			{
				SPSiteStreamBackup.Backup(spcontentDatabase, siteId, false, binaryWriter);
			}
		}

		// Token: 0x0600DEA3 RID: 56995 RVA: 0x0057ACFC File Offset: 0x00578EFC
		public void RestoreSiteStreams(Guid databaseId, Guid siteId, IntPtr fileHandle, long fileOffset)
		{
			SPFarm local = SPFarm.Local;
			SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(databaseId);
			using (Stream stream = SPManagedCodeInterop.StreamFromFileHandle(fileHandle, fileOffset))
			{
				using (SeekableBinaryReader seekableBinaryReader = new SeekableBinaryReader(stream, Encoding.UTF8))
				{
					SPSiteStreamBackup.Restore(spcontentDatabase, siteId, siteId, seekableBinaryReader);
				}
			}
		}

		// Token: 0x0600DEA4 RID: 56996 RVA: 0x0057AD70 File Offset: 0x00578F70
		public void SetThreadCulture(string strMUILanguages, uint WebLocale, uint WebLanguage, string strUserOverrideLanguages, string strUserPreferredUILanguages, string strUserAcceptLanguages, int iCompatibilityLevel, out uint pMUILanguage)
		{
			SPThreadContext.Set(SPConstants.ThreadContextUserOverrideLanguages, strUserOverrideLanguages);
			SPThreadContext.Set(SPConstants.ThreadContextUserAcceptLanguages, strUserAcceptLanguages);
			SPThreadContext.Set(SPConstants.ThreadContextUserPreferredUILanguages, strUserPreferredUILanguages);
			SPThreadContext.Set(SPConstants.ThreadContextCompatibilityLevel, iCompatibilityLevel);
			uint num;
			if (!string.IsNullOrEmpty(strMUILanguages))
			{
				Utility.ComputeUICultureForMUIWebs(strMUILanguages, WebLanguage, out num);
			}
			else
			{
				num = WebLanguage;
			}
			CultureInfo cultureInfo = new CultureInfo((int)WebLocale, false);
			CultureInfo cultureInfo2 = new CultureInfo((int)num, false);
			Utility.SetThreadCulture(cultureInfo, cultureInfo2, true);
			pMUILanguage = num;
		}

		// Token: 0x0600DEA5 RID: 56997 RVA: 0x0057ADE3 File Offset: 0x00578FE3
		public string GetContentTypeFromExtAndProgId(Guid webApplicationId, string extension, string progId)
		{
			return MimeMapping.GetMimeMapping("." + extension);
		}

		// Token: 0x0600DEA6 RID: 56998 RVA: 0x0057AE0C File Offset: 0x0057900C
		public void GetAppPrincipalTenantPermission(Guid siteId, string userIdentity, string originalHostHeaderAppPrincipalName, string appPrinicipalName, string appPrinicipalPerms, string siteServerRelativeUrl, string siteFullUrl, int webTemplateId, int webTemplateConfigurationId, out bool exists, out bool allowAppOnlyPolicy, out int perm, out int tenantDeployedAppSitePerm, out int appPermForCurrentWeb)
		{
			exists = false;
			perm = 0;
			tenantDeployedAppSitePerm = 0;
			appPermForCurrentWeb = 0;
			allowAppOnlyPolicy = false;
			try
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					SPServiceContext context = SPServiceContext.GetContext(spsite);
					SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(siteId, originalHostHeaderAppPrincipalName, appPrinicipalName);
					SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
					SPAppPrincipalWithTenantPermissions spappPrincipalWithTenantPermissions;
					if (spappRequestContext != null && spappRequestContext.HasResolvedHostHeaderAppIdentifier && spappRequestContext.AppIdentifier == SPAppPrincipalInfo.NormalizeAppIdentifier(context, appPrinicipalName))
					{
						if ((!string.IsNullOrWhiteSpace(spappRequestContext.AppPrincipalPermission) || !string.IsNullOrWhiteSpace(appPrinicipalPerms)) && !string.Equals(spappRequestContext.AppPrincipalPermission, appPrinicipalPerms, StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(4764560U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The perm token passed to the method '{0}' does not match the perm token '{1}' on the SPAppRequestContext object.", new object[] { appPrinicipalPerms, spappRequestContext.AppPrincipalPermission });
							throw new InvalidOperationException();
						}
						spappPrincipalWithTenantPermissions = spappRequestContext.EnsureTenantPermissions(context, false);
					}
					else
					{
						appPrinicipalName = SPAppPrincipalInfo.NormalizeAppIdentifier(context, appPrinicipalName);
						AppRegistration appRegistration = new AppRegistration(context);
						spappPrincipalWithTenantPermissions = appRegistration.GetAppPermissions(appPrinicipalName, new Guid?(new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267")), false, string.IsNullOrEmpty(originalHostHeaderAppPrincipalName), false, appPrinicipalPerms);
					}
					if (spappPrincipalWithTenantPermissions != null)
					{
						exists = true;
						if (spappPrincipalWithTenantPermissions.HasFullControl)
						{
							ULS.SendTraceTag(1946368U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The app {0} has full control.", new object[] { appPrinicipalName });
							perm = 5;
						}
						else
						{
							SPAppPrincipalTenantPermissionInfo spappPrincipalTenantPermissionInfo = spappPrincipalWithTenantPermissions.Permissions.FirstOrDefault<SPAppPrincipalTenantPermissionInfo>((SPAppPrincipalTenantPermissionInfo p) => p.ProviderTypeId == new Guid("f81d8446-53a4-4752-a2d4-834f87a2e267"));
							if (spappPrincipalTenantPermissionInfo != null && spappPrincipalTenantPermissionInfo.Perm != null)
							{
								perm = BitConverter.ToInt32(spappPrincipalTenantPermissionInfo.Perm, 0);
							}
						}
						if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, null, null) && !string.IsNullOrWhiteSpace(appPrinicipalPerms))
						{
							allowAppOnlyPolicy = true;
							ULS.SendTraceTag(9017558U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "IsAppOnlyRequest={0}", new object[] { (spappRequestContext == null) ? "null" : spappRequestContext.IsAppOnlyRequest.ToString() });
						}
						else
						{
							allowAppOnlyPolicy = 0 != (spappPrincipalWithTenantPermissions.AppPrincipal.Flag & 4);
						}
						appPermForCurrentWeb = (int)spappPrincipalWithTenantPermissions.PermissionForCurrentWeb;
						ULS.SendTraceTag(1706188U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "TenantScopedPerm={0}, AllowAppOnlyPolicy={1}, AppId={2}, AppPermForCurrentWeb={3}", new object[] { perm, allowAppOnlyPolicy, appPrinicipalName, appPermForCurrentWeb });
						if (spappPrincipalWithTenantPermissions.AppInstanceId != null && !string.IsNullOrEmpty(spappPrincipalWithTenantPermissions.DeploymentData))
						{
							SPTenantAppInstanceData sptenantAppInstanceData = null;
							try
							{
								sptenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(spappPrincipalWithTenantPermissions.DeploymentData);
							}
							catch (SerializationException)
							{
								ULS.SendTraceTag(1442967U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Failed to deserialize tenant app data. AppId={0}, DeploymentData={1}", new object[] { appPrinicipalName, spappPrincipalWithTenantPermissions.DeploymentData });
							}
							if (sptenantAppInstanceData != null)
							{
								if (siteFullUrl != null && siteFullUrl.EndsWith("/", StringComparison.Ordinal))
								{
									siteFullUrl = siteFullUrl.Substring(0, siteFullUrl.Length - 1);
								}
								if (sptenantAppInstanceData.ShouldApplyTo(siteServerRelativeUrl, siteFullUrl, siteId, SPTenantAppInstanceData.CombineWebTemplateName(webTemplateId, webTemplateConfigurationId)))
								{
									ULS.SendTraceTag(1442968U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The SitePerm={0} and WebPerm={1} will be applied to to app {2} as deployment data is applicable to webTemplateId={3}, webTemplateConfigurationId={4} serverRelativeUrl={5}, fullUrl={6}", new object[] { sptenantAppInstanceData.SitePermission, sptenantAppInstanceData.WebPermission, appPrinicipalName, webTemplateId, webTemplateConfigurationId, siteServerRelativeUrl, siteFullUrl });
									tenantDeployedAppSitePerm = sptenantAppInstanceData.SitePermission;
									appPermForCurrentWeb = sptenantAppInstanceData.WebPermission;
								}
								else
								{
									ULS.SendTraceTag(1442969U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The app's deployment data for app {0} does not apply to webTemplateId={1}, webTemplateConfigurationId={2} serverRelativeUrl={3}, fullUrl={4}", new object[] { appPrinicipalName, webTemplateId, webTemplateConfigurationId, siteServerRelativeUrl, siteFullUrl });
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1073687U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Unable to get app principal tenant permission. AppId={0}, SiteId={1}, Exception={2}", new object[]
				{
					appPrinicipalName,
					siteId.ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0600DEA7 RID: 56999 RVA: 0x0057B264 File Offset: 0x00579464
		public void AddAppPrincipal(Guid siteId, string appPrinicipalName, out bool exists, out int appPrincipalId)
		{
			exists = false;
			appPrincipalId = 0;
			try
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					using (SPSite spsite = new SPSite(siteId))
					{
						SPServiceContext context = SPServiceContext.GetContext(spsite);
						AppRegistration appRegistration = new AppRegistration(context);
						SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appPrinicipalName, false);
						if (appInfo != null)
						{
							exists = true;
							SPAppPrincipalPermissionsManager.EnsureInSite(appInfo, spsite);
							appPrincipalId = appInfo.SiteAppPrincipalId;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1073688U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Unable to add app principal to site collection. AppId={0}, SiteId={1}, Exception={2}", new object[]
				{
					appPrinicipalName,
					siteId.ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0600DEA8 RID: 57000 RVA: 0x0057B33C File Offset: 0x0057953C
		private static string GetSharePointAppAccountName()
		{
			string text = "microsoft.sharepoint";
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			if (localOrThrow.PidEnabled)
			{
				text = "00000003-0000-0ff1-ce00-000000000000";
			}
			string text2 = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, text);
			return SPClaimEncodingManager.EncodeClaim(SPServerToServerProtocolConstants.InternalNameIdClaimType, "app@sharepoint", SPClaimValueTypes.String, text2);
		}

		// Token: 0x0600DEA9 RID: 57001 RVA: 0x0057B384 File Offset: 0x00579584
		internal static bool IsSharePointAppOnlyAccount(byte[] binarySid)
		{
			if (binarySid == null || binarySid.Length == 0)
			{
				return false;
			}
			string sharePointAppAccountName = SPManagedCodeInterop.GetSharePointAppAccountName();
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

		// Token: 0x0600DEAA RID: 57002 RVA: 0x0057B3CB File Offset: 0x005795CB
		public bool IsSharePointAppAccount(ref byte[] binarySid)
		{
			return SPManagedCodeInterop.IsSharePointAppOnlyAccount(binarySid);
		}

		// Token: 0x0600DEAB RID: 57003 RVA: 0x0057B3D4 File Offset: 0x005795D4
		public void GetSharePointAppAccount(out string loginName)
		{
			loginName = SPManagedCodeInterop.GetSharePointAppAccountName();
		}

		// Token: 0x0600DEAC RID: 57004 RVA: 0x0057B3DD File Offset: 0x005795DD
		public void GetWOPIRedir(out string xml)
		{
			SPWOPIHost.GetWopiRedirectXml(out xml);
		}

		// Token: 0x0600DEAD RID: 57005 RVA: 0x0057B3E5 File Offset: 0x005795E5
		public IClose EstablishTally(string id)
		{
			return SPAggregateResourceTally.EstablishExistingString(id);
		}

		// Token: 0x0600DEAE RID: 57006 RVA: 0x0057B3ED File Offset: 0x005795ED
		public void ConvertWellKnownTextToHex(string wellKnownText, out string hexValue)
		{
			hexValue = SPFieldGeolocation.ConvertWellKnownTextToHex(wellKnownText);
		}

		// Token: 0x0600DEAF RID: 57007 RVA: 0x0057B3F7 File Offset: 0x005795F7
		public void ConvertHexToWellKnownText(string hexValue, out string wellKnownText)
		{
			wellKnownText = SPFieldGeolocation.ConvertHexToWellKnownText(hexValue);
		}

		// Token: 0x0600DEB0 RID: 57008 RVA: 0x0057B401 File Offset: 0x00579601
		public bool IsSqlClrTypesAssemblyInstalled()
		{
			return SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled();
		}

		// Token: 0x0600DEB1 RID: 57009 RVA: 0x0057B408 File Offset: 0x00579608
		public void CheckDynamicClaimsForUser(string contextUriString, string login, ref string[] claimValues, out byte[] claimBitmask)
		{
			if (contextUriString == null)
			{
				throw new ArgumentNullException("contextUriString");
			}
			if (string.IsNullOrEmpty(contextUriString))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "contextUriString");
			}
			if (login == null)
			{
				throw new ArgumentNullException("login");
			}
			if (string.IsNullOrEmpty(login))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "login");
			}
			if (claimValues == null)
			{
				throw new ArgumentNullException("claimValues");
			}
			claimBitmask = null;
			ULS.SendTraceTag(5022037U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "CheckDynamicClaimsForUser entry. Context Uri string: {0} Login: {1} Claim values count: {2}", new object[] { contextUriString, login, claimValues.Length });
			if (claimValues.Length == 0)
			{
				ULS.SendTraceTag(5022038U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Input list of claims was empty. Context Uri string: {0} Login: {1}", new object[] { contextUriString, login });
				return;
			}
			using (new SPMonitoredScope("SPManagedCodeInterop.CheckDynamicClaimsForUser", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				Uri uri = null;
				try
				{
					uri = new Uri(contextUriString);
				}
				catch (UriFormatException ex)
				{
					ULS.SendTraceTag(5022039U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The supplied Uri string was malformed. Caught UriFormatException. Context Uri string: {0} Login: {1} Claim values count: {2} Exception: {3}", new object[]
					{
						contextUriString,
						login,
						claimValues.Length,
						ex.ToString()
					});
					return;
				}
				SPClaim spclaim = null;
				try
				{
					spclaim = SPClaimEncodingManager.DecodeClaim(login);
				}
				catch (ArgumentException ex2)
				{
					ULS.SendTraceTag(5022041U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The login name supplied to CheckDynamicClaimsForUser is not an encoded claim, or is malformed. Caught ArgumentException. Context Uri string: {0} Login: {1} Exception: {2}", new object[]
					{
						contextUriString,
						login,
						ex2.ToString()
					});
					return;
				}
				BitArray bitArray = new BitArray(claimValues.Length, false);
				List<SPClaim> list = new List<SPClaim>();
				int num = 0;
				int i = 0;
				while (i < claimValues.Length)
				{
					string text = claimValues[i];
					string text2 = null;
					try
					{
						byte[] array = HexStringConverter.ToByteArray(text);
						text2 = Encoding.UTF8.GetString(array, 0, array.Length);
						ULS.SendTraceTag(7365504U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPManagedCodeInterop.CheckDynamicClaimsForUser: Incoming claim value: '{0}' Index: '{1}'", new object[]
						{
							text2,
							i.ToString(CultureInfo.InvariantCulture)
						});
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(5022043U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not convert a claim from the supplied hex string value. Hex string value: {0} Login: {1} Context Uri: {2} Exception: {3}", new object[]
						{
							text,
							login,
							contextUriString,
							ex3.ToString()
						});
						num++;
						list.Add(null);
						goto IL_0314;
					}
					goto IL_025A;
					IL_0314:
					i++;
					continue;
					IL_025A:
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(5022045U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "'claimValueString' was unexpectedly null or empty. Hex string value: {0} Login: {1} Context Uri: {2}", new object[] { text, login, contextUriString });
						num++;
						list.Add(null);
						goto IL_0314;
					}
					try
					{
						SPClaim spclaim2 = SPClaimEncodingManager.DecodeClaim(text2);
						list.Add(spclaim2);
						bitArray[i] = true;
					}
					catch (ArgumentException ex4)
					{
						ULS.SendTraceTag(5022046U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not decode a supplied claim string to an SPClaim. Hex string value: {0} Converted string value: {1} Login: {2} Context Uri: {3} Exception: {4}", new object[]
						{
							text,
							text2,
							login,
							contextUriString,
							ex4.ToString()
						});
						num++;
						list.Add(null);
					}
					goto IL_0314;
				}
				if (num == claimValues.Length)
				{
					ULS.SendTraceTag(5022047U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "No supplied dynamic claims could be successfully decoded! Context Uri string: {0} Login: {1} ", new object[] { contextUriString, login });
				}
				else
				{
					TimeSpan dynamicClaimsTimeout = this.GetDynamicClaimsTimeout();
					ULS.SendTraceTag(5022048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Calling claim providers. We will timeout after a specific duration and return null. Duration: {0}", new object[] { dynamicClaimsTimeout });
					BitArray bitArray2 = this.GetDynamicClaimsWithTimeout(dynamicClaimsTimeout, uri, spclaim, list);
					if (bitArray2 == null)
					{
						ULS.SendTraceTag(6169795U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CheckDynamicClaimsForUser: The user's access bitmask was null. Returning. Login: '{0}' Context Uri: '{1}'.", new object[] { login, contextUriString });
					}
					else if (bitArray2.Count != claimValues.Length)
					{
						ULS.SendTraceTag(5022051U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The bitmask of the supplied user's claims is a different length than the supplied list of claims. Expected bitmask length: {0} Actual length: {1} Login: {2} Context Uri: {3}", new object[] { claimValues.Length, bitArray2.Count, login, contextUriString });
					}
					else
					{
						bitArray2 = bitArray2.And(bitArray);
						int num2 = bitArray2.Count % 8;
						int num3 = (bitArray2.Count - num2) / 8;
						if (num2 > 0)
						{
							num3++;
						}
						claimBitmask = new byte[num3];
						bitArray2.CopyTo(claimBitmask, 0);
					}
				}
			}
		}

		// Token: 0x0600DEB2 RID: 57010 RVA: 0x0057B90C File Offset: 0x00579B0C
		public bool GetIsSPO(bool defaultValue)
		{
			ULS.SendTraceTag(8742920U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetIsSPO managed code called. DefaultValue: '{0}'.", new object[] { defaultValue });
			bool flag = defaultValue;
			try
			{
				flag = SPGlobal.GetIsSPO(defaultValue);
				ULS.SendTraceTag(8742921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetIsSPO managed code completed successfully. Value: '{0}', DefaultValue: '{1}'.", new object[] { flag, defaultValue });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8742922U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetIsSPO managed code caught an exception so using default value. Exception: '{0}', DefaultValue: '{1}'.", new object[]
				{
					ex.ToString(),
					defaultValue
				});
				flag = defaultValue;
			}
			return flag;
		}

		// Token: 0x0600DEB3 RID: 57011 RVA: 0x0057BA38 File Offset: 0x00579C38
		private BitArray GetDynamicClaimsWithTimeout(TimeSpan timeout, Uri context, SPClaim userClaim, List<SPClaim> dynamicClaims)
		{
			BitArray bitArray = null;
			try
			{
				SPDiagnosticsState parentThreadState = SPDiagnosticsState.Current;
				Task<BitArray> task = Task<BitArray>.Factory.StartNew(delegate
				{
					BitArray bitArray2;
					using (new SPAsyncThreadDiagnosticsContext(parentThreadState))
					{
						BitArray dynamicClaimsForEntity = SPClaimProviderOperations.GetDynamicClaimsForEntity(context, SPClaimProviderOperationOptions.None, userClaim, dynamicClaims);
						bitArray2 = dynamicClaimsForEntity;
					}
					return bitArray2;
				});
				task.Wait(timeout);
				if (!task.IsCompleted)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Dynamic claims timeout. Timeout (ms): '{0}' User claim: '{1}' Context Uri: '{2}'.", new object[]
					{
						timeout.TotalMilliseconds,
						userClaim.ToString(true),
						context
					});
					ULS.SendMappedEventTag(6169796U, ULSEvent.eventAuthorization_DynamicClaimsCheckTimeout, new object[] { FederatedDirectoryUtilities.AppendCorrelationId(text) });
					bitArray = null;
				}
				else
				{
					bitArray = task.Result;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6169797U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDynamicClaimsWithTimeout: Caught exception retrieving user's dynamic claims. Returning null. User claim: '{0}' Context Uri: '{1}' Exception: '{2}'.", new object[]
				{
					userClaim.ToString(true),
					context.ToString(),
					ex.ToString()
				});
				bitArray = null;
			}
			return bitArray;
		}

		// Token: 0x0600DEB4 RID: 57012 RVA: 0x0057BB80 File Offset: 0x00579D80
		private TimeSpan GetDynamicClaimsTimeout()
		{
			if (SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds == null)
			{
				lock (SPManagedCodeInterop.s_TimeoutLock)
				{
					if (SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds == null)
					{
						using (new SPMonitoredScope("SPManagedCodeInterop.GetDynamicClaimsTimeout", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							if (SPFarm.Local == null)
							{
								ULS.SendTraceTag(5022081U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Attempting to retrieve the dynamic claims timeout property from the local SPFarm but the local farm was null. Property name: {0}", new object[] { SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName });
							}
							else if (SPFarm.Local != null && SPFarm.Local.Properties.ContainsKey(SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName))
							{
								int? num = SPFarm.Local.Properties[SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName] as int?;
								SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds = ((num != null) ? new long?((long)num.GetValueOrDefault()) : null);
								if (SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds == null)
								{
									ULS.SendTraceTag(5022082U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved the dynamic claims timeout property from the local SPFarm but it was of an unexpected type. Property name: {0} Type: {1}", new object[]
									{
										SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName,
										SPFarm.Local.Properties[SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName].GetType()
									});
								}
							}
							if (SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds == null)
							{
								ULS.SendTraceTag(21836545U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Using default value for dynamic claims timeout because we could not get value from the SPFarm. Property name: '{0}', Default value: '{1}ms'.", new object[]
								{
									SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName,
									5000L
								});
								SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds = new long?(5000L);
							}
							if (SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds > SPManagedCodeInterop.s_MaxDynamicClaimsTimeoutInMilliseconds || SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds < SPManagedCodeInterop.s_MinDynamicClaimsTimeoutInMilliseconds)
							{
								ULS.SendTraceTag(21836546U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Using default value for dynamic claims timeout because SPFarm value was out of bounds. Property name: '{0}', Default: '{1}ms', Max: '{2}ms', Min: '{3}ms', Value: '{4}ms'.", new object[]
								{
									SPManagedCodeInterop.s_DynamicClaimsTimeoutPropertyName,
									5000L,
									SPManagedCodeInterop.s_MaxDynamicClaimsTimeoutInMilliseconds,
									SPManagedCodeInterop.s_MinDynamicClaimsTimeoutInMilliseconds,
									SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds
								});
								SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds = new long?(5000L);
							}
						}
					}
				}
			}
			TimeSpan timeSpan = new TimeSpan(SPManagedCodeInterop.s_DynamicClaimsTimeoutInMilliseconds.Value * 10000L);
			return timeSpan;
		}

		// Token: 0x0600DEB5 RID: 57013 RVA: 0x0057BE44 File Offset: 0x0057A044
		public void GetExtensionDataDeletionSprocs(Guid databaseId, out string[] sprocs)
		{
			ULS.SendTraceTag(5841606U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Retrieving extension deletion sprocs.");
			List<string> list = new List<string>();
			SPContentDatabase contentDatabaseById = this.GetContentDatabaseById(databaseId);
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)contentDatabaseById.DatabaseExtensions))
			{
				ULS.SendTraceTag(5841607U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Found extension {0} with sproc {1}.", new object[]
				{
					spcontentDatabaseExtension.GetType().Name,
					spcontentDatabaseExtension.SiteDeletionStoredProcedureName ?? "null"
				});
				if (!string.IsNullOrEmpty(spcontentDatabaseExtension.SiteDeletionStoredProcedureName))
				{
					list.Add(spcontentDatabaseExtension.SiteDeletionStoredProcedureName);
				}
			}
			sprocs = list.ToArray();
		}

		// Token: 0x0600DEB6 RID: 57014 RVA: 0x0057BF4C File Offset: 0x0057A14C
		public void ExecuteExtensionsPreDeleteForSPSite(Guid databaseId, Guid siteId, bool gradualDelete, bool deleteForMigration)
		{
			SPContentDatabase database = this.GetContentDatabaseById(databaseId);
			database.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
			{
				extension.PreSiteDelete(siteId, databaseId, database.WebApplication.Id, gradualDelete, deleteForMigration);
			}, false);
		}

		// Token: 0x0600DEB7 RID: 57015 RVA: 0x0057BFAC File Offset: 0x0057A1AC
		private SPContentDatabase GetContentDatabaseById(Guid databaseId)
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPContentDatabase spcontentDatabase = localOrThrow.GetObject(databaseId) as SPContentDatabase;
			if (spcontentDatabase == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The database with Id {0} was not found.", new object[] { databaseId }));
			}
			return spcontentDatabase;
		}

		// Token: 0x0600DEB8 RID: 57016 RVA: 0x0057BFFC File Offset: 0x0057A1FC
		public bool SendEmail(Guid webApplicationId, Guid siteId, string from, string replyTo, string sender, ref string[] to, ref string[] cc, ref string[] bcc, ref object headers, string subject, string body, bool isBodyHtml, int bodyCodePage, string bodyTransferEncoding, ref string[] userIds, ref string[] fileTypes)
		{
			bool flag = false;
			using (new SPMonitoredScope("SPManagedCodeInterop.SendEmail"))
			{
				if (siteId != Guid.Empty)
				{
					using (SPSite spsite = new SPSite(siteId))
					{
						flag = this.SendEmail(webApplicationId, spsite, from, replyTo, sender, ref to, ref cc, ref bcc, ref headers, subject, body, isBodyHtml, bodyCodePage, bodyTransferEncoding, ref userIds, ref fileTypes);
						goto IL_0075;
					}
				}
				flag = this.SendEmail(webApplicationId, null, from, replyTo, sender, ref to, ref cc, ref bcc, ref headers, subject, body, isBodyHtml, bodyCodePage, bodyTransferEncoding, ref userIds, ref fileTypes);
				IL_0075:;
			}
			return flag;
		}

		// Token: 0x0600DEB9 RID: 57017 RVA: 0x0057C0A8 File Offset: 0x0057A2A8
		private bool SendEmail(Guid webApplicationId, SPSite site, string from, string replyTo, string sender, ref string[] to, ref string[] cc, ref string[] bcc, ref object headers, string subject, string body, bool isBodyHtml, int bodyCodePage, string bodyTransferEncoding, ref string[] userIds, ref string[] fileTypes)
		{
			bool flag = false;
			SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
			StringDictionary stringDictionary = SPUtility.StringDictionaryFromArray((object[,])headers);
			using (MailMessage mailMessage = SPMailMessageHelper.CreateMailMessage(from, replyTo, sender, to, cc, bcc, stringDictionary, subject, body, isBodyHtml, bodyCodePage, bodyTransferEncoding, true))
			{
				if (site != null)
				{
					using (SPSmtpClient spsmtpClient = new SPSmtpClient(site))
					{
						if (this.ImprovedEmailDigestEnabled() && userIds != null && userIds.Length != 0)
						{
							AlternateView alternateView = AlternateView.CreateAlternateViewFromString(mailMessage.Body, mailMessage.BodyEncoding, "text/html");
							SPMailMessageHelper.AddLayoutsImageLinkedResourcesToHtmlView(alternateView, fileTypes);
							SPMailMessageHelper.AddAlternateViewForUserPictureAttachmentsToMailMessage(mailMessage, alternateView, site, userIds);
							if (!SPKillSwitch.IsActivated(SPManagedCodeInterop.KillSwitchRemoveBodyMessageFromAlert, "03/21/2017", "Remove the body text from the alert email"))
							{
								mailMessage.Body = null;
							}
						}
						flag = SPMailMessageHelper.TrySendMailMessage(spsmtpClient, mailMessage, out emailStatusCode, null, null, false, false, null);
						goto IL_0108;
					}
				}
				SPWebApplication spwebApplication = (SPWebApplication)SPConfigurationDatabase.Local.GetObject(webApplicationId);
				using (SPSmtpClient spsmtpClient2 = new SPSmtpClient(spwebApplication))
				{
					flag = SPMailMessageHelper.TrySendMailMessage(spsmtpClient2, mailMessage, out emailStatusCode, null, null, false, false, null);
				}
				IL_0108:;
			}
			return flag;
		}

		// Token: 0x0600DEBA RID: 57018 RVA: 0x0057C1F4 File Offset: 0x0057A3F4
		public void WriteSimpleUsageEventLog(string eventName, ref object properties, ref object piiProperties)
		{
			object[,] array = (object[,])properties;
			object[,] array2 = (object[,])piiProperties;
			try
			{
				if (eventName != null)
				{
					if (eventName == "UserEngagement")
					{
						this.WriteUserEngagementEventLog(array, array2);
						goto IL_004D;
					}
					if (eventName == "SPUnifiedAuditEntry")
					{
						this.WriteSPUnifiedAuditEntry(array, array2);
						goto IL_004D;
					}
				}
				this.WriteSimpleEventLog(eventName, array);
				IL_004D:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6333195U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPManagedCodeInterop.WriteSimpleUsageEventLog() Error message: {0}", new object[] { ex });
			}
		}

		// Token: 0x0600DEBB RID: 57019 RVA: 0x0057C288 File Offset: 0x0057A488
		private void SetOrganizationId(SharePointBaseAuditRecord auditEntry, Guid siteSubscriptionId)
		{
			if (auditEntry.OrganizationId == Guid.Empty)
			{
				auditEntry.SetOrganizationId(siteSubscriptionId, true);
			}
		}

		// Token: 0x1700445A RID: 17498
		// (get) Token: 0x0600DEBC RID: 57020 RVA: 0x0057C2A4 File Offset: 0x0057A4A4
		private static bool IsInteropForNativeActivityPipelineKillswitchEnabled
		{
			get
			{
				return SPKillSwitch.IsActivated(SPManagedCodeInterop.killSwitchInteropForNativeActivityPipeline, "6/9/2017", "Use InteropForNativeActivityPipeline");
			}
		}

		// Token: 0x0600DEBD RID: 57021 RVA: 0x0057C2BC File Offset: 0x0057A4BC
		private void WriteSPUnifiedAuditEntry(object[,] properties, object[,] piiProperties)
		{
			HashSet<string> hashSet = new HashSet<string> { "ListCreated", "ListViewed", "ListUpdated", "ListDeleted" };
			HashSet<string> hashSet2 = new HashSet<string>
			{
				"DestUrl", "HostUrl", "IpAddress", "LoginName", "ObjectId", "Operation", "OrgId", "SiteUrl", "UserAgent", "UserKey",
				"ActivityId", "ActivityTime", "ActivityType", "ActivityTimeCoalesced", "IsEditActivityCoalesced", "IsAuditSuppressed", "VirusInfo", "VirusVendor", "ListBaseTemplateType", "ListBaseType",
				"ListTitle"
			};
			try
			{
				bool flag = SPActivityPipeline.EnabledForInterop && !SPManagedCodeInterop.IsInteropForNativeActivityPipelineKillswitchEnabled;
				bool flag2 = !SPAuditLog.Enabled;
				if (!flag2 || flag)
				{
					Hashtable hashtable = null;
					Hashtable hashtable2 = null;
					if (properties.Length > 0)
					{
						hashtable = SPUtility.HashtableFromArray(properties);
					}
					if (piiProperties.Length > 0)
					{
						hashtable2 = SPUtility.HashtableFromArray(piiProperties);
					}
					if (SPKillSwitch.IsActivated(SPManagedCodeInterop.ListAuditRefactorKilldwitchId, "11/28/2017", "SNAPContentStore-ListAuditRefactorKillswitch"))
					{
						if (!SPKillSwitch.IsActivated(SPManagedCodeInterop.KillSwitchInteropSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from WOPI header") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivityPipelineInteropMultiAuthAttribution))
						{
							this.WriteSPUnifiedFileAuditEntryEx(hashtable, hashtable2, hashSet2);
						}
						else if (properties.Length > 0)
						{
							SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
							string text = hashtable["LoginName"].ToString();
							SPActivityNative spactivityNative = null;
							ActivityResource activityResource = null;
							if (flag)
							{
								spactivityNative = new SPActivityNative();
							}
							SPClaim spclaim = null;
							if (SPManagedCodeInterop.IsInteropForNativeActivityPipelineKillswitchEnabled)
							{
								if (SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out spclaim) && SPOriginalIssuerType.Windows == SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer))
								{
									sharePointFileOperationAuditRecord.SetUserProperties(spclaim.Value, hashtable["UserKey"] as string);
								}
								else
								{
									sharePointFileOperationAuditRecord.SetUserProperties(text, hashtable["UserKey"] as string);
								}
							}
							else
							{
								string text2;
								if (SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out spclaim) && SPOriginalIssuerType.Windows == SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer))
								{
									text2 = spclaim.Value;
								}
								else
								{
									text2 = text;
								}
								sharePointFileOperationAuditRecord.SetUserProperties(text2, hashtable["UserKey"] as string);
								if (flag)
								{
									spactivityNative.ActorLoginName = text2;
									spactivityNative.ActorUserKey = sharePointFileOperationAuditRecord.UserKey;
								}
							}
							if (flag)
							{
								if (hashtable.ContainsKey("ActivityTime") && hashtable.ContainsKey("ActivityId"))
								{
									string text3 = hashtable["ActivityTime"] as string;
									string text4 = hashtable["ActivityId"] as string;
									DateTime dateTime;
									int num;
									if (string.IsNullOrEmpty(text3) || text4 == null || text4.Length == 0)
									{
										ULS.SendTraceTag(23967385U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Activity Enabled but no Activity in interop");
									}
									else if (DateTime.TryParse(text3, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime) && int.TryParse(text4, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
									{
										spactivityNative.ActivityCreationAttributes = new ActivityCreationAttributes(dateTime, (long)num);
									}
									else
									{
										ULS.SendTraceTag(23627680U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity time: {0} id: {1}", new object[] { text3, text4 });
									}
								}
								if (hashtable.ContainsKey("ActivityType"))
								{
									string text5 = hashtable["ActivityType"] as string;
									if (!string.IsNullOrEmpty(text5))
									{
										long num2;
										if (long.TryParse(text5, out num2))
										{
											spactivityNative.SetSqlActivityType(num2);
										}
										else
										{
											ULS.SendTraceTag(23967386U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity type sql: {0}", new object[] { text5 });
										}
									}
								}
								if (spactivityNative.HaveRecordableActivity && hashtable.ContainsKey("ActivityTimeCoalesced") && hashtable.ContainsKey("IsEditActivityCoalesced"))
								{
									string text6 = hashtable["ActivityTimeCoalesced"] as string;
									string text7 = hashtable["IsEditActivityCoalesced"] as string;
									int num3;
									if (int.TryParse(text7, out num3))
									{
										spactivityNative.IsEditActivityCoalesced = num3 != 0;
									}
									else
									{
										ULS.SendTraceTag(23627681U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse IsEditActivityCoalesced: {0}", new object[] { text7 });
									}
									if (spactivityNative.IsEditActivityCoalesced)
									{
										DateTime dateTime2;
										if (DateTime.TryParse(text6, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime2))
										{
											spactivityNative.CoalescedTime = new DateTime?(dateTime2);
										}
										else
										{
											ULS.SendTraceTag(23627682U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity coalesce time: {0}", new object[] { text6 });
										}
									}
									if (spactivityNative.IsEditActivityCoalesced && spactivityNative.CoalescedTime == null)
									{
										ULS.SendTraceTag(23627683U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity is coalesced but don't have coalesce time");
									}
								}
							}
							if (hashtable.ContainsKey("IsAuditSuppressed"))
							{
								string text8 = hashtable["IsAuditSuppressed"] as string;
								int num4;
								if (int.TryParse(text8, out num4))
								{
									flag2 = num4 != 0;
								}
								else
								{
									ULS.SendTraceTag(23627712U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse audit suppressed: {0}", new object[] { text8 });
								}
								if (flag2 && flag && !spactivityNative.HaveRecordableActivity)
								{
									ULS.SendTraceTag(23627713U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Don't have Activity and Audit is suppressed");
								}
							}
							Guid guid;
							if (hashtable.ContainsKey("OrgId") && Guid.TryParse(hashtable["OrgId"] as string, out guid))
							{
								this.SetOrganizationId(sharePointFileOperationAuditRecord, guid);
							}
							if (hashtable.ContainsKey("Operation"))
							{
								sharePointFileOperationAuditRecord.Operation = hashtable["Operation"] as string;
							}
							Guid empty = Guid.Empty;
							if (hashtable.ContainsKey("SiteId") && Guid.TryParse(hashtable["SiteId"] as string, out empty))
							{
								sharePointFileOperationAuditRecord.Site = new Guid?(empty);
							}
							Guid empty2 = Guid.Empty;
							if (hashtable.ContainsKey("WebId") && Guid.TryParse(hashtable["WebId"] as string, out empty2))
							{
								sharePointFileOperationAuditRecord.WebId = new Guid?(empty2);
							}
							Guid empty3 = Guid.Empty;
							if (hashtable.ContainsKey("DocumentId") && Guid.TryParse(hashtable["DocumentId"] as string, out empty3))
							{
								sharePointFileOperationAuditRecord.ListItemUniqueId = new Guid?(empty3);
							}
							Guid empty4 = Guid.Empty;
							if (hashtable.ContainsKey("ListId") && Guid.TryParse(hashtable["ListId"] as string, out empty4) && empty4 != Guid.Empty)
							{
								sharePointFileOperationAuditRecord.ListId = new Guid?(empty4);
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
								sharePointFileOperationAuditRecord.SetObjectInfoFromNativePath(empty, SPResourcePath.FromDecodedUrl(hashtable["ObjectId"] as string), SPResourcePath.FromDecodedUrl(hashtable["HostUrl"] as string), SPResourcePath.FromDecodedUrl(hashtable["SiteUrl"] as string), SPResourcePath.FromDecodedUrl(hashtable["DestUrl"] as string));
								if (flag && spactivityNative.HaveRecordableActivity)
								{
									string text10 = hashtable["ObjectId"] as string;
									string text11 = hashtable["DestUrl"] as string;
									string text12 = hashtable["SiteUrl"] as string;
									string text13 = hashtable["HostUrl"] as string;
									string text14 = (string.IsNullOrEmpty(text11) ? text10 : text11);
									activityResource = new SPActivityResourceNative(sharePointFileOperationAuditRecord, SPResourcePath.FromDecodedUrl(text14), SPResourcePath.FromDecodedUrl(text12), SPResourcePath.FromDecodedUrl(text13));
								}
							}
							if (hashtable.Contains("VirusInfo"))
							{
								string text15 = hashtable["VirusInfo"] as string;
								if (!string.IsNullOrWhiteSpace(text15))
								{
									sharePointFileOperationAuditRecord.VirusInfo = text15;
								}
							}
							if (hashtable.Contains("VirusVendor"))
							{
								string text16 = hashtable["VirusVendor"] as string;
								if (!string.IsNullOrWhiteSpace(text16))
								{
									sharePointFileOperationAuditRecord.VirusVendor = text16;
								}
							}
							sharePointFileOperationAuditRecord.UserAgent = hashtable["UserAgent"] as string;
							Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
							foreach (object obj in hashtable.Keys)
							{
								string text17 = (string)obj;
								if (!hashSet2.Contains(text17))
								{
									dictionary.Add(text17, new KeyValuePair<bool, string>(false, hashtable[text17] as string));
								}
							}
							if (piiProperties.Length > 0)
							{
								hashtable2 = SPUtility.HashtableFromArray(piiProperties);
								foreach (object obj2 in hashtable2.Keys)
								{
									string text18 = (string)obj2;
									if (!hashSet2.Contains(text18))
									{
										if (!text18.Equals("ParentFolderName"))
										{
											dictionary.Add(text18, new KeyValuePair<bool, string>(true, hashtable2[text18] as string));
										}
										else
										{
											dictionary.Add(text18, new KeyValuePair<bool, string>(true, sharePointFileOperationAuditRecord.SourceRelativeUrl ?? string.Empty));
										}
									}
								}
							}
							if (flag && spactivityNative.HaveRecordableActivity)
							{
								SPActivityPipeline.WriteActivityFromInterop(spactivityNative, activityResource, flag2, sharePointFileOperationAuditRecord, dictionary);
							}
							else if (!flag2)
							{
								SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
							}
						}
					}
					else
					{
						string text19 = string.Empty;
						if (hashtable.ContainsKey("Operation"))
						{
							text19 = hashtable["Operation"] as string;
						}
						if (hashSet.Contains(text19))
						{
							this.WriteSPUnifiedListAuditEntry(hashtable, hashtable2, hashSet2);
						}
						else if (!SPKillSwitch.IsActivated(SPManagedCodeInterop.KillSwitchInteropSetMultiAuthEditorsFlag, "02/15/2018", "Set Editors received from WOPI header") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivityPipelineInteropMultiAuthAttribution))
						{
							this.WriteSPUnifiedFileAuditEntryEx(hashtable, hashtable2, hashSet2);
						}
						else
						{
							this.WriteSPUnifiedFileAuditEntry(hashtable, hashtable2, hashSet2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6333196U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Error in SPManagedCodeInterop.WriteSPUnifiedAuditEntry() Error message: {0}", new object[] { ex });
			}
		}

		// Token: 0x0600DEBE RID: 57022 RVA: 0x0057CDF8 File Offset: 0x0057AFF8
		private void WriteSPUnifiedListAuditEntry(Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys)
		{
			if (htProperties == null || !htProperties.ContainsKey("ObjectId"))
			{
				return;
			}
			bool flag = false;
			bool flag2 = SPActivityPipeline.EnabledForInterop && !SPManagedCodeInterop.IsInteropForNativeActivityPipelineKillswitchEnabled;
			SPActivityNative spactivityNative = (flag2 ? new SPActivityNative() : null);
			SharePointListOperationAuditRecord sharePointListOperationAuditRecord = new SharePointListOperationAuditRecord();
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			this.SetBaseAuditOperationFields(sharePointListOperationAuditRecord, htProperties, htPiiProperties, spactivityNative, flag2, ref flag);
			this.SetListOperationAuditFields(sharePointListOperationAuditRecord, htProperties, htPiiProperties);
			this.SetEventProperties(dictionary, htProperties, htPiiProperties, excludedKeys, null);
			if (flag2 && spactivityNative != null)
			{
				bool haveRecordableActivity = spactivityNative.HaveRecordableActivity;
			}
			if (!flag)
			{
				SPAuditLog.WriteAudit(sharePointListOperationAuditRecord, dictionary);
			}
		}

		// Token: 0x0600DEBF RID: 57023 RVA: 0x0057CE80 File Offset: 0x0057B080
		private void WriteSPUnifiedFileAuditEntry(Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys)
		{
			if (htProperties == null || !htProperties.ContainsKey("ObjectId"))
			{
				return;
			}
			bool flag = !SPAuditLog.Enabled;
			bool flag2 = SPActivityPipeline.EnabledForInterop && !SPManagedCodeInterop.IsInteropForNativeActivityPipelineKillswitchEnabled;
			if (flag && !flag2)
			{
				return;
			}
			ActivityResource activityResource = null;
			SPActivityNative spactivityNative = (flag2 ? new SPActivityNative() : null);
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
			this.SetBaseAuditOperationFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, spactivityNative, flag2, ref flag);
			this.SetFileOperationAuditFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, spactivityNative, flag2, out activityResource);
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			this.SetEventProperties(dictionary, htProperties, htPiiProperties, excludedKeys, sharePointFileOperationAuditRecord.SourceRelativeUrl);
			if (flag2 && spactivityNative != null && spactivityNative.HaveRecordableActivity)
			{
				SPActivityPipeline.WriteActivityFromInterop(spactivityNative, activityResource, flag, sharePointFileOperationAuditRecord, dictionary);
				return;
			}
			if (!flag)
			{
				SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
			}
		}

		// Token: 0x0600DEC0 RID: 57024 RVA: 0x0057CF34 File Offset: 0x0057B134
		private void WriteSPUnifiedFileAuditEntryEx(Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys)
		{
			if (htProperties == null || !htProperties.ContainsKey("ObjectId"))
			{
				return;
			}
			bool flag = !SPAuditLog.Enabled;
			bool flag2 = SPActivityPipeline.EnabledForInterop && !SPManagedCodeInterop.IsInteropForNativeActivityPipelineKillswitchEnabled;
			if (flag && !flag2)
			{
				return;
			}
			ActivityResource activityResource = null;
			SPActivityNative spactivityNative = (flag2 ? new SPActivityNative() : null);
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = new SharePointFileOperationAuditRecord();
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			List<string> list5 = new List<string>();
			List<string> list6 = new List<string>();
			int num = 1;
			this.SetMultiAuthOperationActivityFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, spactivityNative, ref flag2, out list, out list2, out list3, out list4, out list5, out list6, ref num);
			for (int i = 0; i < num; i++)
			{
				if (flag2 && spactivityNative.IsEditActivityOfMultiAuth)
				{
					htProperties["ActivityId"] = list[i];
					htProperties["ActivityTime"] = list2[i];
					htProperties["ActivityTimeCoalesced"] = list3[i];
					htProperties["IsEditActivityCoalesced"] = list4[i];
					htProperties["LoginName"] = list5[i];
					htProperties["UserKey"] = list6[i];
				}
				this.SetBaseAuditOperationFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, spactivityNative, flag2, ref flag);
				this.SetFileOperationAuditFields(sharePointFileOperationAuditRecord, htProperties, htPiiProperties, spactivityNative, flag2, out activityResource);
				Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
				this.SetEventProperties(dictionary, htProperties, htPiiProperties, excludedKeys, sharePointFileOperationAuditRecord.SourceRelativeUrl);
				if (flag2 && spactivityNative != null && spactivityNative.HaveRecordableActivity)
				{
					SPActivityPipeline.WriteActivityFromInterop(spactivityNative, activityResource, flag, sharePointFileOperationAuditRecord, dictionary);
				}
				else if (!flag)
				{
					SPAuditLog.WriteAudit(sharePointFileOperationAuditRecord, dictionary);
				}
			}
		}

		// Token: 0x0600DEC1 RID: 57025 RVA: 0x0057D0CC File Offset: 0x0057B2CC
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
				int num;
				if (int.TryParse(text, out num))
				{
					activity.IsEditActivityOfMultiAuth = num != 0;
				}
				else
				{
					ULS.SendTraceTag(36284121U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse IsEditActivityOfMultiAuth: {0}", new object[] { text });
				}
			}
			if (activity.IsEditActivityOfMultiAuth)
			{
				activityIds = (htProperties["ActivityId"] as string).Split(new char[] { ',' }).ToList<string>();
				activityTimes = (htProperties["ActivityTime"] as string).Split(new char[] { ',' }).ToList<string>();
				activityCoalescedTimes = (htProperties["ActivityTimeCoalesced"] as string).Split(new char[] { ',' }).ToList<string>();
				isEditActivityCoalescedFlags = (htProperties["IsEditActivityCoalesced"] as string).Split(new char[] { ',' }).ToList<string>();
				loginNames = (htProperties["LoginName"] as string).Split(new string[] { "927FF296-5CF1-48AF-9ABB-2CD42C1E6A6C" }, StringSplitOptions.None).ToList<string>();
				userKeys = (htProperties["UserKey"] as string).Split(new string[] { "927FF296-5CF1-48AF-9ABB-2CD42C1E6A6C" }, StringSplitOptions.None).ToList<string>();
				entryCount = loginNames.Count;
				if (activityIds.Count != entryCount || activityTimes.Count != entryCount || activityCoalescedTimes.Count != entryCount || isEditActivityCoalescedFlags.Count != entryCount || userKeys.Count != entryCount)
				{
					ULS.SendTraceTag(36284122U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Invalid number of activities entries for multi author edit activity attribution! ids: {0} times: {1} ctimes: {2} cflags: {3} login names: {4}, userkeys: {5}", new object[]
					{
						htProperties["ActivityId"] as string,
						htProperties["ActivityTime"] as string,
						htProperties["ActivityTimeCoalesced"] as string,
						htProperties["IsEditActivityCoalesced"] as string,
						SPAuditLog.FormatForPIIScrub(htProperties["LoginName"] as string),
						htProperties["UserKey"] as string
					});
					entryCount = 1;
					activityEnabled = false;
				}
			}
		}

		// Token: 0x0600DEC2 RID: 57026 RVA: 0x0057D37C File Offset: 0x0057B57C
		private void SetFileOperationAuditFields(SharePointFileOperationAuditRecord auditEntry, Hashtable htProperties, Hashtable htPiiProperties, SPActivityNative activity, bool activityEnabled, out ActivityResource resource)
		{
			resource = null;
			Guid empty = Guid.Empty;
			if (htProperties.ContainsKey("SiteId"))
			{
				Guid.TryParse(htProperties["SiteId"] as string, out empty);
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
				auditEntry.SetObjectInfoFromNativePath(empty, SPResourcePath.FromDecodedUrl(htProperties["ObjectId"] as string), SPResourcePath.FromDecodedUrl(htProperties["HostUrl"] as string), SPResourcePath.FromDecodedUrl(htProperties["SiteUrl"] as string), SPResourcePath.FromDecodedUrl(htProperties["DestUrl"] as string));
				if (activityEnabled && activity.HaveRecordableActivity)
				{
					string text3 = htProperties["ObjectId"] as string;
					string text4 = htProperties["DestUrl"] as string;
					string text5 = htProperties["SiteUrl"] as string;
					string text6 = htProperties["HostUrl"] as string;
					string text7 = (string.IsNullOrEmpty(text4) ? text3 : text4);
					resource = new SPActivityResourceNative(auditEntry, SPResourcePath.FromDecodedUrl(text7), SPResourcePath.FromDecodedUrl(text5), SPResourcePath.FromDecodedUrl(text6));
				}
			}
		}

		// Token: 0x0600DEC3 RID: 57027 RVA: 0x0057D500 File Offset: 0x0057B700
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
			int num;
			if (htProperties.ContainsKey("ListBaseType") && int.TryParse(htProperties["ListBaseType"] as string, out num))
			{
				auditEntry.ListBaseType = ((SPBaseType)num).ToString();
			}
			int num2;
			if (htProperties.ContainsKey("ListBaseTemplateType") && int.TryParse(htProperties["ListBaseType"] as string, out num2))
			{
				auditEntry.ListBaseTemplateType = ((SPListTemplateType)num2).ToString();
			}
		}

		// Token: 0x0600DEC4 RID: 57028 RVA: 0x0057D5C4 File Offset: 0x0057B7C4
		private void SetBaseAuditOperationFields(SharePointBaseAuditRecord auditEntry, Hashtable htProperties, Hashtable htPiiProperties, SPActivityNative activity, bool activityEnabled, ref bool suppressAudit)
		{
			string text = htProperties["LoginName"].ToString();
			SPClaim spclaim = null;
			if (activityEnabled && activity == null)
			{
				ULS.SendTraceTag(36446210U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPManagedCodeInterop::SetBaseAuditOperationFields - SPActivityNative parameter is null.");
				throw new ArgumentNullException("activity");
			}
			if (SPManagedCodeInterop.IsInteropForNativeActivityPipelineKillswitchEnabled)
			{
				if (SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out spclaim) && SPOriginalIssuerType.Windows == SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer))
				{
					auditEntry.SetUserProperties(spclaim.Value, htProperties["UserKey"] as string);
				}
				else
				{
					auditEntry.SetUserProperties(text, htProperties["UserKey"] as string);
				}
			}
			else
			{
				string text2;
				if (SPClaimUserUtility.TryGetIdentityClaimFromClaimUserName(text, out spclaim) && SPOriginalIssuerType.Windows == SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer))
				{
					text2 = spclaim.Value;
				}
				else
				{
					text2 = text;
				}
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
					DateTime dateTime;
					int num;
					if (string.IsNullOrEmpty(text3) || text4 == null || text4.Length == 0)
					{
						ULS.SendTraceTag(36230237U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Activity Enabled but no Activity in interop");
					}
					else if (DateTime.TryParse(text3, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime) && int.TryParse(text4, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
					{
						activity.ActivityCreationAttributes = new ActivityCreationAttributes(dateTime, (long)num);
					}
					else
					{
						ULS.SendTraceTag(36230238U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity time: {0} id: {1}", new object[] { text3, text4 });
					}
				}
				if (htProperties.ContainsKey("ActivityType"))
				{
					string text5 = htProperties["ActivityType"] as string;
					if (!string.IsNullOrEmpty(text5))
					{
						long num2;
						if (long.TryParse(text5, out num2))
						{
							activity.SetSqlActivityType(num2);
						}
						else
						{
							ULS.SendTraceTag(36230239U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity type sql: {0}", new object[] { text5 });
						}
					}
				}
				if (activity.HaveRecordableActivity && htProperties.ContainsKey("ActivityTimeCoalesced") && htProperties.ContainsKey("IsEditActivityCoalesced"))
				{
					string text6 = htProperties["ActivityTimeCoalesced"] as string;
					string text7 = htProperties["IsEditActivityCoalesced"] as string;
					int num3;
					if (int.TryParse(text7, out num3))
					{
						activity.IsEditActivityCoalesced = num3 != 0;
					}
					else
					{
						ULS.SendTraceTag(36230240U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse IsEditActivityCoalesced: {0}", new object[] { text7 });
					}
					if (activity.IsEditActivityCoalesced)
					{
						DateTime dateTime2;
						if (DateTime.TryParse(text6, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out dateTime2))
						{
							activity.CoalescedTime = new DateTime?(dateTime2);
						}
						else
						{
							ULS.SendTraceTag(36230241U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse activity coalesce time: {0}", new object[] { text6 });
						}
					}
					if (activity.IsEditActivityCoalesced && activity.CoalescedTime == null)
					{
						ULS.SendTraceTag(36230242U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity is coalesced but don't have coalesce time");
					}
				}
			}
			if (htProperties.ContainsKey("IsAuditSuppressed"))
			{
				string text8 = htProperties["IsAuditSuppressed"] as string;
				int num4;
				if (int.TryParse(text8, out num4))
				{
					suppressAudit = num4 != 0;
				}
				else
				{
					ULS.SendTraceTag(36230243U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to parse audit suppressed: {0}", new object[] { text8 });
				}
				if (suppressAudit && activityEnabled && !activity.HaveRecordableActivity)
				{
					ULS.SendTraceTag(36230272U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Don't have Activity and Audit is suppressed");
				}
			}
			Guid guid;
			if (htProperties.ContainsKey("OrgId") && Guid.TryParse(htProperties["OrgId"] as string, out guid))
			{
				this.SetOrganizationId(auditEntry, guid);
			}
			if (htProperties.ContainsKey("Operation"))
			{
				auditEntry.Operation = htProperties["Operation"] as string;
			}
			Guid empty = Guid.Empty;
			if (htProperties.ContainsKey("SiteId") && Guid.TryParse(htProperties["SiteId"] as string, out empty))
			{
				auditEntry.Site = new Guid?(empty);
			}
			Guid empty2 = Guid.Empty;
			if (htProperties.ContainsKey("WebId") && Guid.TryParse(htProperties["WebId"] as string, out empty2))
			{
				auditEntry.WebId = new Guid?(empty2);
			}
			Guid empty3 = Guid.Empty;
			if (htProperties.ContainsKey("DocumentId") && Guid.TryParse(htProperties["DocumentId"] as string, out empty3))
			{
				auditEntry.ListItemUniqueId = new Guid?(empty3);
			}
			Guid empty4 = Guid.Empty;
			if (htProperties.ContainsKey("ListId") && Guid.TryParse(htProperties["ListId"] as string, out empty4) && empty4 != Guid.Empty)
			{
				auditEntry.ListId = new Guid?(empty4);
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

		// Token: 0x0600DEC5 RID: 57029 RVA: 0x0057DB44 File Offset: 0x0057BD44
		private void SetEventProperties(Dictionary<string, KeyValuePair<bool, string>> dict, Hashtable htProperties, Hashtable htPiiProperties, HashSet<string> excludedKeys, string SourceRelativeUrl = null)
		{
			if (htProperties.Count > 0)
			{
				foreach (object obj in htProperties.Keys)
				{
					string text = (string)obj;
					if (!excludedKeys.Contains(text))
					{
						dict.Add(text, new KeyValuePair<bool, string>(false, htProperties[text] as string));
					}
				}
			}
			if (htPiiProperties.Count > 0)
			{
				foreach (object obj2 in htPiiProperties.Keys)
				{
					string text2 = (string)obj2;
					if (!excludedKeys.Contains(text2))
					{
						if (!text2.Equals("ParentFolderName"))
						{
							dict.Add(text2, new KeyValuePair<bool, string>(true, htPiiProperties[text2] as string));
						}
						else
						{
							dict.Add(text2, new KeyValuePair<bool, string>(true, SourceRelativeUrl ?? string.Empty));
						}
					}
				}
			}
		}

		// Token: 0x0600DEC6 RID: 57030 RVA: 0x0057DC60 File Offset: 0x0057BE60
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
			SPUserEngagementBag spuserEngagementBag = new SPUserEngagementBag();
			if (hashtable != null)
			{
				foreach (object obj in hashtable.Keys)
				{
					string text = (string)obj;
					if (dictionary.ContainsKey(text))
					{
						dictionary[text] = (string)hashtable[text];
					}
					else
					{
						spuserEngagementBag.TryAdd(text, hashtable[text], false);
					}
				}
			}
			if (hashtable2 != null)
			{
				foreach (object obj2 in hashtable2.Keys)
				{
					string text2 = (string)obj2;
					spuserEngagementBag.TryAdd(text2, hashtable2[text2], true);
				}
			}
			string text3 = dictionary["EngagementName"];
			string text4 = dictionary["SiteSubscriptionId"];
			string text5 = dictionary["UserKey"];
			string text6 = dictionary["UserLogin"];
			string text7 = dictionary["UserAgent"];
			Guid guid = Guid.Empty;
			if (!Guid.TryParse(text4, out guid))
			{
				guid = Guid.Empty;
			}
			SPUserEngagement.WriteLogWithPiiNative(text3, text6, guid, text7, text5, spuserEngagementBag);
		}

		// Token: 0x0600DEC7 RID: 57031 RVA: 0x0057DE2C File Offset: 0x0057C02C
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
				foreach (object obj in hashtable.Keys)
				{
					string text = (string)obj;
					dictionary.Add(text, hashtable[text]);
				}
			}
			SPSimpleUsageEventLog.WriteLog(eventName, dictionary);
		}

		// Token: 0x0600DEC8 RID: 57032 RVA: 0x0057DEBC File Offset: 0x0057C0BC
		public void GetActivatedKillSwitches(out Guid[] activatedKillSwitches)
		{
			activatedKillSwitches = SPKillSwitch.GetActivatedKillSwitches().ToArray<Guid>();
		}

		// Token: 0x04008BFE RID: 35838
		private const int c_bufferSize = 32768;

		// Token: 0x04008BFF RID: 35839
		private const long c_DefaultCheckUserLinksTimeoutInMilliseconds = 5000L;

		// Token: 0x04008C00 RID: 35840
		private const string tokenGroupsPropertyName = "tokenGroups";

		// Token: 0x04008C01 RID: 35841
		private const int searchSizeLimit = 1;

		// Token: 0x04008C02 RID: 35842
		private const string subscriberIrmServerProperty = "IrmServerUrl";

		// Token: 0x04008C03 RID: 35843
		private static string s_DynamicClaimsTimeoutPropertyName = "DynamicClaimsTimeoutInMilliSeconds";

		// Token: 0x04008C04 RID: 35844
		private static long? s_DynamicClaimsTimeoutInMilliseconds = null;

		// Token: 0x04008C05 RID: 35845
		private static long s_MinDynamicClaimsTimeoutInMilliseconds = 1L;

		// Token: 0x04008C06 RID: 35846
		private static long s_MaxDynamicClaimsTimeoutInMilliseconds = 60000L;

		// Token: 0x04008C07 RID: 35847
		private static object s_TimeoutLock = new object();

		// Token: 0x04008C08 RID: 35848
		private static readonly Guid KillSwitchRemoveBodyMessageFromAlert = new Guid("33bdd3b5-6afd-449e-9b2b-933de6ebe328");

		// Token: 0x04008C09 RID: 35849
		private static SecurityIdentifier authenticatedUserSid = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);

		// Token: 0x04008C0A RID: 35850
		private static Guid KillOauthRmsoTokenServiceContextId = new Guid("68B11633-3257-4946-A883-AB6674B8EACC");

		// Token: 0x04008C0B RID: 35851
		private static int uniqueID = 1;

		// Token: 0x04008C0C RID: 35852
		private SPOmsMobileFacade mobileFacade;

		// Token: 0x04008C0D RID: 35853
		private static readonly Guid killSwitchInteropForNativeActivityPipeline = new Guid("473DBF27-6ACE-40BE-AB7E-2A1D6991A1AF");

		// Token: 0x04008C0E RID: 35854
		private static readonly Guid KillSwitchInteropSetMultiAuthEditorsFlag = new Guid("CAE4C35B-F3FA-4BF0-8FF4-390F8383C8A7");

		// Token: 0x04008C0F RID: 35855
		private static readonly Guid ListAuditRefactorKilldwitchId = new Guid("2a12c48f-bedf-45bf-8b5a-69c93b5fbb41");
	}
}
