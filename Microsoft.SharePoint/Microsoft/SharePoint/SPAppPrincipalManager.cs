using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001272 RID: 4722
	[ClientCallableType(Name = "AppPrincipalManager", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{1daee121-93ea-40e6-aad2-15252287f09a}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalManager
	{
		// Token: 0x0600BAF3 RID: 47859 RVA: 0x004BDA7E File Offset: 0x004BBC7E
		public static SPAppPrincipalManager GetManager(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPAppPrincipalManager.DemandPrincipalManagementAccess(web);
			return new SPAppPrincipalManager(web, null);
		}

		// Token: 0x0600BAF4 RID: 47860 RVA: 0x004BDA9B File Offset: 0x004BBC9B
		internal static SPAppPrincipalManager GetManager(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return new SPAppPrincipalManager(null, serviceContext);
		}

		// Token: 0x0600BAF5 RID: 47861 RVA: 0x004BDAB8 File Offset: 0x004BBCB8
		private SPAppPrincipalManager(SPWeb web, SPServiceContext serviceContext)
		{
			if (web == null && serviceContext == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_Web = web;
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x0600BAF6 RID: 47862 RVA: 0x004BDB08 File Offset: 0x004BBD08
		public SPAppPrincipal CreateAppPrincipal(SPInternalAppPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			if (SPAppPrincipalManager.ListContainsDuplicates<string>(creationParameters.ApplicationEndpointAuthorities))
			{
				throw new ArgumentException("Duplicate values in ApplicationEndpointAuthorities", "creationParameters");
			}
			if (SPAppPrincipalManager.ListContainsDuplicates<Uri>(creationParameters.RedirectAddresses))
			{
				throw new ArgumentException("Duplicate values in RedirectAddresses", "creationParameters");
			}
			SPAppPrincipalName spappPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(creationParameters.AppIdentifier);
			string principalNameIdentifier = spappPrincipalName.GetPrincipalNameIdentifier(this.ServiceContext);
			SPAppPrincipalInfo spappPrincipalInfo = this.RegisterWithInternalDirectory(SPAppPrincipalIdentityProvider.Internal, principalNameIdentifier, creationParameters.DisplayName, creationParameters.ApplicationEndpointAuthorities, creationParameters.RedirectAddresses, false, false);
			return new SPAppPrincipal(spappPrincipalInfo, SPAppPrincipalIdentityProvider.Internal, principalNameIdentifier);
		}

		// Token: 0x0600BAF7 RID: 47863 RVA: 0x004BDBA4 File Offset: 0x004BBDA4
		public SPAppPrincipal CreateAppPrincipal(SPExternalAppPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			if (SPAppPrincipalManager.ListContainsDuplicates<string>(creationParameters.ApplicationEndpointAuthorities))
			{
				throw new ArgumentException("Duplicate values in ApplicationEndpointAuthorities", "creationParameters");
			}
			if (SPAppPrincipalManager.ListContainsDuplicates<Uri>(creationParameters.RedirectAddresses))
			{
				throw new ArgumentException("Duplicate values in RedirectAddresses", "creationParameters");
			}
			ULS.SendTraceTag(20017351U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Creating an external app principal");
			SPAppPrincipalName spappPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(creationParameters.AppIdentifier);
			string principalNameIdentifier = spappPrincipalName.GetPrincipalNameIdentifier(this.ServiceContext);
			SPAppPrincipalInfo spappPrincipalInfo = this.RegisterWithInternalDirectory(SPAppPrincipalIdentityProvider.External, principalNameIdentifier, creationParameters.DisplayName, creationParameters.ApplicationEndpointAuthorities, creationParameters.RedirectAddresses, creationParameters.DelegateAppPermissions, creationParameters.SkipExternalDirectoryRegistration);
			if (!creationParameters.SkipExternalDirectoryRegistration)
			{
				try
				{
					if (this.RegisterWithExternalDirectory(creationParameters) == null)
					{
						throw new InvalidOperationException();
					}
					goto IL_0110;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7365510U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Error occured creating the app principal in BEC appid='{0}', error='{1}'", new object[] { principalNameIdentifier, ex });
					this.DeleteFromInternalDirectory(SPAppPrincipalIdentityProvider.External, principalNameIdentifier);
					throw;
				}
			}
			ULS.SendTraceTag(20017352U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Skipping external directory registration");
			IL_0110:
			return new SPAppPrincipal(spappPrincipalInfo, SPAppPrincipalIdentityProvider.External, principalNameIdentifier);
		}

		// Token: 0x0600BAF8 RID: 47864 RVA: 0x004BDCE0 File Offset: 0x004BBEE0
		internal SPAppPrincipal LookupAppPrincipal(SPAppPrincipalIdentifier appPrincipalIdentifier)
		{
			if (appPrincipalIdentifier == null)
			{
				throw new ArgumentNullException("appPrincipalIdentifier");
			}
			string nameIdentifier = appPrincipalIdentifier.NameIdentifier;
			SPAppPrincipalIdentityProvider identityProvider = appPrincipalIdentifier.IdentityProvider;
			SPAppPrincipalInfo spappPrincipalInfo = this.LookupInInternalDirectory(identityProvider, nameIdentifier);
			return this.CreateAppPrincipalFromInternalDirectoryLookupResult(appPrincipalIdentifier, spappPrincipalInfo);
		}

		// Token: 0x0600BAF9 RID: 47865 RVA: 0x004BDD1E File Offset: 0x004BBF1E
		[ClientCallableMethod]
		public SPAppPrincipal LookupAppPrincipal(SPAppPrincipalIdentityProvider identityProvider, SPAppPrincipalName appPrincipalName)
		{
			return this.LookupAppPrincipalInternal(identityProvider, appPrincipalName, false);
		}

		// Token: 0x0600BAFA RID: 47866 RVA: 0x004BDD2C File Offset: 0x004BBF2C
		internal SPAppPrincipal LookupAppPrincipalInternal(SPAppPrincipalIdentityProvider identityProvider, SPAppPrincipalName appPrincipalName, bool onlyInExternalDirectory)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			if (appPrincipalName == null)
			{
				throw new ArgumentNullException("appPrincipalName");
			}
			string principalNameIdentifier = appPrincipalName.GetPrincipalNameIdentifier(this.ServiceContext);
			SPAppPrincipalInfo spappPrincipalInfo = null;
			if (!onlyInExternalDirectory)
			{
				spappPrincipalInfo = this.LookupInInternalDirectory(identityProvider, principalNameIdentifier);
			}
			SPAppPrincipalIdentifier spappPrincipalIdentifier = SPAppPrincipalIdentifier.CreateFromNameIdentifier(principalNameIdentifier, identityProvider);
			SPAppPrincipal spappPrincipal = this.CreateAppPrincipalFromInternalDirectoryLookupResult(spappPrincipalIdentifier, spappPrincipalInfo);
			if (spappPrincipal != null)
			{
				ULS.SendTraceTag(5002273U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPAppPrincipal found: {" + spappPrincipal.EncodedNameIdentifier + "}.");
			}
			else
			{
				ULS.SendTraceTag(5002274U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPAppPrincipal not found for {" + spappPrincipalIdentifier.EncodedNameIdentifier + "}. Returning null.");
			}
			return spappPrincipal;
		}

		// Token: 0x0600BAFB RID: 47867 RVA: 0x004BDDD8 File Offset: 0x004BBFD8
		private SPAppPrincipal CreateAppPrincipalFromInternalDirectoryLookupResult(SPAppPrincipalIdentifier appPrincipalIdentifier, SPAppPrincipalInfo appPrincipalInfo)
		{
			if (appPrincipalIdentifier == null)
			{
				throw new ArgumentNullException("appPrincipalIdentifier");
			}
			SPAppPrincipal spappPrincipal = null;
			SPAppPrincipalIdentityProvider identityProvider = appPrincipalIdentifier.IdentityProvider;
			string nameIdentifier = appPrincipalIdentifier.NameIdentifier;
			if (this.PrincipalExists(appPrincipalInfo))
			{
				spappPrincipal = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
			}
			else if (!this.PrincipalExists(appPrincipalInfo) && SPAppPrincipalIdentityProviderType.External == identityProvider.IdentityProviderType)
			{
				string text = null;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity))
				{
					string versionFromIncomingToken = this.GetVersionFromIncomingToken(appPrincipalIdentifier);
					bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyClientAppIdAsIdentity);
					if (!string.IsNullOrEmpty(versionFromIncomingToken) && (versionFromIncomingToken.Equals("app_asserted_user_v1", StringComparison.InvariantCultureIgnoreCase) || (flag && versionFromIncomingToken.Equals("service_asserted_app_v1", StringComparison.InvariantCultureIgnoreCase))))
					{
						text = this.GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, true);
					}
					if (string.IsNullOrEmpty(text))
					{
						text = this.GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, false);
					}
				}
				else
				{
					text = this.GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, false);
				}
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(18716740U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Skipping app principal lookup from the external directory");
					appPrincipalInfo = this.RegisterWithInternalDirectory(identityProvider, nameIdentifier, text, new List<string>(), new List<Uri>(), false, false);
					spappPrincipal = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
				}
				else
				{
					SPApplicationPrincipal spapplicationPrincipal = this.LookupInExternalDirectory(nameIdentifier);
					if (spapplicationPrincipal != null)
					{
						appPrincipalInfo = this.RegisterWithInternalDirectory(identityProvider, nameIdentifier, spapplicationPrincipal.DisplayName, spapplicationPrincipal.ApplicationEndpointAuthorities, spapplicationPrincipal.RedirectAddresses, false, false);
						spappPrincipal = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
					}
				}
			}
			else if (!this.PrincipalExists(appPrincipalInfo) && SPAppPrincipalIdentityProviderType.Native == identityProvider.IdentityProviderType)
			{
				SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(appPrincipalIdentifier);
				spappPrincipalInfo.Title = appPrincipalIdentifier.NameIdentifier.ToString();
				spappPrincipal = new SPAppPrincipal(spappPrincipalInfo, identityProvider, appPrincipalIdentifier.NameIdentifier);
				string text2 = this.GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, false);
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(18716741U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "The display name from the incoming token is null or empty (or the feature was disabled), so falling back to the original display name");
					text2 = spappPrincipal.DisplayName;
				}
				appPrincipalInfo = this.RegisterWithInternalDirectory(identityProvider, nameIdentifier, text2, new List<string>(spappPrincipalInfo.EndpointAuthorities), new List<Uri>(spappPrincipal.RedirectAddresses), false, false);
				spappPrincipal = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
			}
			return spappPrincipal;
		}

		// Token: 0x0600BAFC RID: 47868 RVA: 0x004BDFC8 File Offset: 0x004BC1C8
		private string GetAppDisplayNameFromIncomingToken(SPAppPrincipalIdentifier appPrincipalIdentifier, bool useClientAppDisplayName)
		{
			string text = null;
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null)
			{
				string text2 = SPAppPrincipalInfo.NormalizeAppIdentifier(this.ServiceContext, appPrincipalIdentifier.EncodedNameIdentifier);
				if (string.Equals(text2, spappRequestContext.AppIdentifier, StringComparison.OrdinalIgnoreCase))
				{
					SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
					if (withoutCreating == null)
					{
						ULS.SendTraceTag(18716742U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "There is no SPSharedRequestContext in the thread context");
					}
					else
					{
						text = (useClientAppDisplayName ? withoutCreating.ClientAppDisplayNameClaim : withoutCreating.AppDisplayNameClaim);
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(18716743U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "The display name claim was not found or was empty in the SPSharedRequestContext");
						}
						else
						{
							ULS.SendTraceTag(18716744U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Display name claim value: {0}", new object[] { text });
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0600BAFD RID: 47869 RVA: 0x004BE080 File Offset: 0x004BC280
		private string GetVersionFromIncomingToken(SPAppPrincipalIdentifier appPrincipalIdentifier)
		{
			string text = null;
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null)
			{
				string text2 = SPAppPrincipalInfo.NormalizeAppIdentifier(this.ServiceContext, appPrincipalIdentifier.EncodedNameIdentifier);
				if (string.Equals(text2, spappRequestContext.AppIdentifier, StringComparison.OrdinalIgnoreCase))
				{
					SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
					if (withoutCreating == null)
					{
						ULS.SendTraceTag(20314119U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "There is no SPSharedRequestContext in the thread context");
					}
					else
					{
						text = withoutCreating.ClientAppTokenVersionClaim;
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(20314120U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "The version claim was not found or was empty in the SPSharedRequestContext");
						}
						else
						{
							ULS.SendTraceTag(20314121U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Version claim value: {0}", new object[] { text });
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0600BAFE RID: 47870 RVA: 0x004BE12C File Offset: 0x004BC32C
		[ClientCallableMethod]
		public void DeleteAppPrincipal(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (SPAppPrincipalIdentityProviderType.External == appPrincipal.IdentityProvider.IdentityProviderType && !appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
			{
				this.DeleteFromExternalDirectory(appPrincipal.NameIdentifier);
			}
			this.DeleteFromInternalDirectory(appPrincipal.IdentityProvider, appPrincipal.NameIdentifier);
		}

		// Token: 0x0600BAFF RID: 47871 RVA: 0x004BE180 File Offset: 0x004BC380
		public SPAppPrincipalConfiguration GetAppPrincipalConfiguration(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (SPAppPrincipalIdentityProvider.External != appPrincipal.IdentityProvider)
			{
				throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportManagement", new object[0]), "appPrincipal");
			}
			if (appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
			{
				ULS.SendTraceTag(2630400U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "App principal is created in internal directory, can't get configurations. NameIdentifier: {0}", new object[] { appPrincipal.NameIdentifier });
				throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportManagement", new object[0]), "appPrincipal");
			}
			SPApplicationPrincipalConfiguration applicationPrincipalConfiguration = this.ApplicationAuthenticationManager.GetApplicationPrincipalConfiguration(appPrincipal.NameIdentifier);
			if (applicationPrincipalConfiguration == null)
			{
				throw new InvalidOperationException("The principal configuration could not be retrieved.");
			}
			return new SPAppPrincipalConfiguration(applicationPrincipalConfiguration.NameIdentifier, applicationPrincipalConfiguration.ApplicationEndpointAuthorities, applicationPrincipalConfiguration.ApplicationPrincipalNames, applicationPrincipalConfiguration.RedirectAddresses);
		}

		// Token: 0x0600BB00 RID: 47872 RVA: 0x004BE250 File Offset: 0x004BC450
		public void SetAppPrincipalConfiguration(SPAppPrincipalConfiguration appPrincipalConfiguration)
		{
			if (appPrincipalConfiguration == null)
			{
				throw new ArgumentNullException("appPrincipalConfiguration");
			}
			SPAppPrincipalName spappPrincipalName = SPAppPrincipalName.CreateFromNameIdentifier(appPrincipalConfiguration.NameIdentifier);
			SPAppPrincipal spappPrincipal = this.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, spappPrincipalName);
			if (spappPrincipal == null)
			{
				throw new InvalidOperationException();
			}
			SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(spappPrincipal.AppPrincipalInfo.Name);
			spappPrincipalInfo.CopyFrom(spappPrincipal.AppPrincipalInfo);
			this.SetConfigurationInInternalDirectory(spappPrincipal.AppPrincipalInfo, appPrincipalConfiguration);
			try
			{
				SPApplicationPrincipalConfiguration spapplicationPrincipalConfiguration = new SPApplicationPrincipalConfiguration(appPrincipalConfiguration.NameIdentifier, appPrincipalConfiguration.ApplicationEndpointAuthorities, appPrincipalConfiguration.ApplicationPrincipalNames, appPrincipalConfiguration.RedirectAddresses);
				this.ApplicationAuthenticationManager.SetApplicationPrincipalConfiguration(spapplicationPrincipalConfiguration);
			}
			catch (Exception)
			{
				AppRegistration appRegistration = new AppRegistration(this.ServiceContext);
				appRegistration.AddOrUpdateAppNoPermissionCheck(spappPrincipalInfo);
				throw;
			}
		}

		// Token: 0x0600BB01 RID: 47873 RVA: 0x004BE30C File Offset: 0x004BC50C
		[ClientCallableMethod]
		public void AddAppPrincipalCredential(SPAppPrincipal appPrincipal, SPAppPrincipalCredential credential)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (SPAppPrincipalIdentityProvider.External != appPrincipal.IdentityProvider)
			{
				throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement", new object[0]), "appPrincipal");
			}
			if (credential == null)
			{
				throw new ArgumentNullException("credential");
			}
			if (SPAppPrincipalCredentialType.Symmetric != credential.CredentialType)
			{
				throw new ArgumentException(SPResource.GetString("UnsupportedAppPrincipalCredentialType", new object[0]), "credential");
			}
			if (appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
			{
				ULS.SendTraceTag(2630401U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "App principal is created in internal directory, can't update credentials. NameIdentifier: {0}", new object[] { appPrincipal.NameIdentifier });
				throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement", new object[0]), "appPrincipal");
			}
			SPApplicationPrincipalCredential spapplicationPrincipalCredential = SPApplicationPrincipalCredential.CreateFromSymmetricKey(credential.AsSymmetricKey(), credential.NotBefore, credential.NotAfter);
			this.ApplicationPrincipalCredentialsManager.AddApplicationPrincipalCredential(appPrincipal.NameIdentifier, spapplicationPrincipalCredential);
		}

		// Token: 0x0600BB02 RID: 47874 RVA: 0x004BE3FC File Offset: 0x004BC5FC
		public IEnumerable<SPAppPrincipalCredentialReference> GetAppPrincipalCredentials(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (SPAppPrincipalIdentityProvider.External != appPrincipal.IdentityProvider)
			{
				throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement", new object[0]), "appPrincipal");
			}
			if (appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
			{
				ULS.SendTraceTag(2630402U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "App principal is created in internal directory, can't get app credentials. NameIdentifier: {0}", new object[] { appPrincipal.NameIdentifier });
				throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement", new object[0]), "appPrincipal");
			}
			IEnumerable<SPApplicationPrincipalCredentialReference> applicationPrincipalCredentials = this.ApplicationPrincipalCredentialsManager.GetApplicationPrincipalCredentials(appPrincipal.NameIdentifier);
			List<SPAppPrincipalCredentialReference> list = new List<SPAppPrincipalCredentialReference>();
			foreach (SPApplicationPrincipalCredentialReference spapplicationPrincipalCredentialReference in applicationPrincipalCredentials)
			{
				SPAppPrincipalCredentialReference spappPrincipalCredentialReference = new SPAppPrincipalCredentialReference(spapplicationPrincipalCredentialReference.NameIdentifier, spapplicationPrincipalCredentialReference.ID, spapplicationPrincipalCredentialReference.NotBefore, spapplicationPrincipalCredentialReference.NotAfter);
				list.Add(spappPrincipalCredentialReference);
			}
			return list;
		}

		// Token: 0x0600BB03 RID: 47875 RVA: 0x004BE508 File Offset: 0x004BC708
		public void DeleteAppPrincipalCredential(SPAppPrincipalCredentialReference credentialReference)
		{
			if (credentialReference == null)
			{
				throw new ArgumentNullException("credentialReference");
			}
			SPApplicationPrincipalCredentialReference spapplicationPrincipalCredentialReference = new SPApplicationPrincipalCredentialReference(credentialReference.NameIdentifier, credentialReference.ID, credentialReference.NotBefore, credentialReference.NotAfter);
			this.ApplicationPrincipalCredentialsManager.DeleteApplicationPrincipalCredential(spapplicationPrincipalCredentialReference);
		}

		// Token: 0x170037E1 RID: 14305
		// (get) Token: 0x0600BB04 RID: 47876 RVA: 0x004BE54D File Offset: 0x004BC74D
		private SPServiceContext ServiceContext
		{
			get
			{
				if (null == this.m_ServiceContext)
				{
					this.m_ServiceContext = SPServiceContext.GetContext(this.m_Web.Site);
				}
				return this.m_ServiceContext;
			}
		}

		// Token: 0x0600BB05 RID: 47877 RVA: 0x004BE579 File Offset: 0x004BC779
		private static void DemandPrincipalManagementAccess(SPWeb web)
		{
			SPAppPrincipalPermissionsManager.DemandWebAdmin(web);
		}

		// Token: 0x0600BB06 RID: 47878 RVA: 0x004BE584 File Offset: 0x004BC784
		private SPAppPrincipalInfo RegisterWithInternalDirectory(SPAppPrincipalIdentityProvider identityProvider, string nameIdentifier, string displayName, List<string> appEndpointAuthorities, List<Uri> redirectAddresses, bool delegateAppPermissions, bool isInternalDirectoryApp)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			if (appEndpointAuthorities == null)
			{
				throw new ArgumentNullException("appEndpointAuthorities");
			}
			if (redirectAddresses == null)
			{
				throw new ArgumentNullException("redirectAddresses");
			}
			ULS.SendTraceTag(20017353U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Registering with internal directory");
			string text = identityProvider.BuildEncodedClaimValue(nameIdentifier);
			AppRegistration appRegistration = new AppRegistration(this.ServiceContext);
			SPAppPrincipalInfo spappPrincipalInfo = new SPAppPrincipalInfo(text);
			spappPrincipalInfo.Title = displayName;
			if (0 < redirectAddresses.Count)
			{
				spappPrincipalInfo.RedirectUrl = redirectAddresses[0];
			}
			if (0 < appEndpointAuthorities.Count)
			{
				spappPrincipalInfo.AddEndpointAuthorities(appEndpointAuthorities);
			}
			if (SPAppPrincipalIdentityProvider.External == identityProvider)
			{
				spappPrincipalInfo.Source = SPAppPrincipalInfoSource.AzureConrolService;
			}
			if (delegateAppPermissions)
			{
				if (string.IsNullOrEmpty(this.m_Web.OAuthAppId))
				{
					ULS.SendTraceTag(2458183U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Attempting to delegate app '{0}' permissions on web '{1}' with no OAuthAppId.", new object[]
					{
						nameIdentifier,
						this.m_Web.ID.ToString()
					});
					throw new ArgumentException(SPResource.GetString("CannotDelegatePermissionsNoAppId", new object[0]), "delegateAppPermissions");
				}
				spappPrincipalInfo.DelegateAppId = SPAppPrincipalInfo.NormalizeAppIdentifier(this.m_Web.OAuthAppId);
			}
			spappPrincipalInfo.IsInternalDirectoryOnlyApp = isInternalDirectoryApp;
			appRegistration.AddOrUpdateAppNoPermissionCheck(spappPrincipalInfo);
			appRegistration.UpdateDeletedFlagNoPermissionsCheck(identityProvider, nameIdentifier, false);
			return spappPrincipalInfo;
		}

		// Token: 0x0600BB07 RID: 47879 RVA: 0x004BE6F8 File Offset: 0x004BC8F8
		internal SPApplicationPrincipal RegisterWithExternalDirectory(SPExternalAppPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			ULS.SendTraceTag(20017354U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Registering with external directory");
			SPApplicationPrincipalCredential spapplicationPrincipalCredential;
			if (creationParameters.Credential.CredentialType == SPAppPrincipalCredentialType.KeyGroup)
			{
				ULS.SendTraceTag(20017355U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using credential type Key Group");
				spapplicationPrincipalCredential = SPApplicationPrincipalCredential.CreateFromKeyGroup(creationParameters.Credential.AsKeyGroupIdentifier());
			}
			else
			{
				ULS.SendTraceTag(20017356U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using symetric key");
				spapplicationPrincipalCredential = SPApplicationPrincipalCredential.CreateFromSymmetricKey(creationParameters.Credential.AsSymmetricKey(), creationParameters.Credential.NotBefore, creationParameters.Credential.NotAfter);
			}
			SPApplicationPrincipalCreationParameters spapplicationPrincipalCreationParameters = new SPApplicationPrincipalCreationParameters(creationParameters.AppIdentifier, creationParameters.DisplayName, spapplicationPrincipalCredential)
			{
				TrustedForDelegation = creationParameters.TrustedForDelegation
			};
			if (creationParameters.ApplicationEndpointAuthorities != null)
			{
				spapplicationPrincipalCreationParameters.ApplicationEndpointAuthorities = creationParameters.ApplicationEndpointAuthorities;
			}
			if (creationParameters.RedirectAddresses != null)
			{
				spapplicationPrincipalCreationParameters.RedirectAddresses = creationParameters.RedirectAddresses;
			}
			return this.ApplicationAuthenticationManager.CreateApplicationPrincipal(spapplicationPrincipalCreationParameters);
		}

		// Token: 0x0600BB08 RID: 47880 RVA: 0x004BE7F4 File Offset: 0x004BC9F4
		internal SPAppPrincipalInfo LookupInInternalDirectory(SPAppPrincipalIdentityProvider identityProvider, string nameIdentifier)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			string text = identityProvider.BuildEncodedClaimValue(nameIdentifier);
			AppRegistration appRegistration = new AppRegistration(this.ServiceContext);
			SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(text, false);
			if (appInfo != null && SPAppPrincipalIdentityProvider.External == identityProvider)
			{
				appInfo.Source = SPAppPrincipalInfoSource.AzureConrolService;
			}
			return appInfo;
		}

		// Token: 0x0600BB09 RID: 47881 RVA: 0x004BE852 File Offset: 0x004BCA52
		private SPApplicationPrincipal LookupInExternalDirectory(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			return this.ApplicationAuthenticationManager.LookupApplicationPrincipal(nameIdentifier);
		}

		// Token: 0x0600BB0A RID: 47882 RVA: 0x004BE873 File Offset: 0x004BCA73
		private void DeleteFromExternalDirectory(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			this.ApplicationAuthenticationManager.DeleteApplicationPrincipal(nameIdentifier);
		}

		// Token: 0x0600BB0B RID: 47883 RVA: 0x004BE894 File Offset: 0x004BCA94
		internal void DeleteFromInternalDirectory(SPAppPrincipalIdentityProvider identityProvider, string nameIdentifier)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			AppRegistration appRegistration = new AppRegistration(this.ServiceContext);
			appRegistration.UpdateDeletedFlagNoPermissionsCheck(identityProvider, nameIdentifier, true);
		}

		// Token: 0x0600BB0C RID: 47884 RVA: 0x004BE8D8 File Offset: 0x004BCAD8
		private void SetConfigurationInInternalDirectory(SPAppPrincipalInfo appPrincipalInfo, SPAppPrincipalConfiguration appPrincipalConfiguration)
		{
			if (appPrincipalInfo == null)
			{
				throw new ArgumentNullException("appPrincipalInfo");
			}
			if (appPrincipalConfiguration == null)
			{
				throw new ArgumentNullException("appPrincipalConfiguration");
			}
			if (SPAppPrincipalManager.ListContainsDuplicates<string>(appPrincipalConfiguration.ApplicationEndpointAuthorities))
			{
				throw new ArgumentException("Duplicate values in ApplicationEndpointAuthorities", "appPrincipalConfiguration");
			}
			if (SPAppPrincipalManager.ListContainsDuplicates<Uri>(appPrincipalConfiguration.RedirectAddresses))
			{
				throw new ArgumentException("Duplicate values in RedirectAddresses", "appPrincipalConfiguration");
			}
			appPrincipalInfo.ClearEndpointAuthorities();
			appPrincipalInfo.AddEndpointAuthorities(appPrincipalConfiguration.ApplicationEndpointAuthorities);
			if (0 < appPrincipalConfiguration.RedirectAddresses.Count)
			{
				appPrincipalInfo.RedirectUrl = appPrincipalConfiguration.RedirectAddresses[0];
			}
			AppRegistration appRegistration = new AppRegistration(this.ServiceContext);
			appRegistration.AddOrUpdateAppNoPermissionCheck(appPrincipalInfo);
		}

		// Token: 0x0600BB0D RID: 47885 RVA: 0x004BE980 File Offset: 0x004BCB80
		private bool PrincipalExists(SPAppPrincipalInfo appPrincipalInfo)
		{
			bool flag = false;
			if (appPrincipalInfo != null && (8 & appPrincipalInfo.Flag) == 0)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600BB0E RID: 47886 RVA: 0x004BE9A0 File Offset: 0x004BCBA0
		private static bool ListContainsDuplicates<T>(List<T> inputList)
		{
			if (inputList == null)
			{
				throw new ArgumentNullException("inputList");
			}
			bool flag = false;
			HashSet<T> hashSet = new HashSet<T>(inputList);
			if (inputList.Count != hashSet.Count)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x170037E2 RID: 14306
		// (get) Token: 0x0600BB0F RID: 47887 RVA: 0x004BE9D8 File Offset: 0x004BCBD8
		private SPApplicationAuthenticationManager ApplicationAuthenticationManager
		{
			get
			{
				if (this.m_ApplicationAuthenticationManager == null)
				{
					lock (this.m_ApplicationAuthenticationManagerLock)
					{
						if (this.m_ApplicationAuthenticationManager == null)
						{
							this.m_ApplicationAuthenticationManager = SPApplicationAuthenticationManager.GetManager(this.ServiceContext);
						}
					}
				}
				return this.m_ApplicationAuthenticationManager;
			}
		}

		// Token: 0x170037E3 RID: 14307
		// (get) Token: 0x0600BB10 RID: 47888 RVA: 0x004BEA3C File Offset: 0x004BCC3C
		private SPApplicationPrincipalCredentialsManager ApplicationPrincipalCredentialsManager
		{
			get
			{
				if (this.m_ApplicationPrincipalCredentialsManager == null)
				{
					lock (this.m_ApplicationPrincipalCredentialsManagerLock)
					{
						if (this.m_ApplicationPrincipalCredentialsManager == null)
						{
							this.m_ApplicationPrincipalCredentialsManager = SPApplicationPrincipalCredentialsManager.GetManager(this.ServiceContext);
						}
					}
				}
				return this.m_ApplicationPrincipalCredentialsManager;
			}
		}

		// Token: 0x0600BB11 RID: 47889 RVA: 0x004BEAA0 File Offset: 0x004BCCA0
		[ClientCallableMethod(Name = "GetManager")]
		internal static SPAppPrincipalManager GetManager_Client(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (SPAppRequestContext.Current == null)
			{
				ULS.SendTraceTag(2482694U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "There is no app request context");
				UnauthorizedAccessException ex = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
				throw ex;
			}
			if (!SPAppRequestContext.Current.HasFullControl(SPServiceContext.GetContext(web.Site)))
			{
				ULS.SendTraceTag(2482695U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "The app does not have full control over the tenant");
				UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
				SPGlobal.HandleUnauthorizedAccessException(ex2, false);
				throw ex2;
			}
			return SPAppPrincipalManager.GetManager(web);
		}

		// Token: 0x0600BB12 RID: 47890 RVA: 0x004BEB2C File Offset: 0x004BCD2C
		[ClientCallableMethod(Name = "CreateAppPrincipal", ReturnObjectIdentity = true)]
		internal SPAppPrincipal CreateAppPrincipal_Client(SPExternalAppPrincipalCreationParameters_Client parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPExternalAppPrincipalCreationParameters spexternalAppPrincipalCreationParameters = new SPExternalAppPrincipalCreationParameters(parameters.AppIdentifier, parameters.DisplayName, parameters.ApplicationEndpointAuthorities, parameters.Credential);
			if (parameters.RedirectAddresses != null)
			{
				spexternalAppPrincipalCreationParameters.RedirectAddresses.AddRange(parameters.RedirectAddresses);
			}
			spexternalAppPrincipalCreationParameters.TrustedForDelegation = parameters.TrustedForDelegation;
			return this.CreateAppPrincipal(spexternalAppPrincipalCreationParameters);
		}

		// Token: 0x0600BB13 RID: 47891 RVA: 0x004BEB94 File Offset: 0x004BCD94
		[ClientCallableMethod(Name = "GetAppPrincipalConfiguration")]
		internal SPAppPrincipalConfiguration_Client GetAppPrincipalConfiguration_Client(SPAppPrincipal appPrincipal)
		{
			SPAppPrincipalConfiguration appPrincipalConfiguration = this.GetAppPrincipalConfiguration(appPrincipal);
			if (appPrincipalConfiguration == null)
			{
				return null;
			}
			return new SPAppPrincipalConfiguration_Client
			{
				NameIdentifier = appPrincipalConfiguration.NameIdentifier,
				ApplicationEndpointAuthorities = appPrincipalConfiguration.ApplicationEndpointAuthorities,
				ApplicationPrincipalNames = appPrincipalConfiguration.ApplicationPrincipalNames,
				RedirectAddresses = appPrincipalConfiguration.RedirectAddresses
			};
		}

		// Token: 0x0600BB14 RID: 47892 RVA: 0x004BEBE8 File Offset: 0x004BCDE8
		[ClientCallableMethod(Name = "SetAppPrincipalConfiguration")]
		internal void SetAppPrincipalConfiguration_Client(SPAppPrincipalConfiguration_Client appPrincipalConfiguration)
		{
			if (appPrincipalConfiguration == null)
			{
				throw new ArgumentNullException("appPrincipalConfiguration");
			}
			SPAppPrincipalConfiguration spappPrincipalConfiguration = new SPAppPrincipalConfiguration(appPrincipalConfiguration.NameIdentifier, appPrincipalConfiguration.ApplicationEndpointAuthorities, appPrincipalConfiguration.ApplicationPrincipalNames, appPrincipalConfiguration.RedirectAddresses);
			this.SetAppPrincipalConfiguration(spappPrincipalConfiguration);
		}

		// Token: 0x0600BB15 RID: 47893 RVA: 0x004BEC28 File Offset: 0x004BCE28
		[ClientCallableMethod(Name = "GetAppPrincipalCredentials")]
		internal IEnumerable<SPAppPrincipalCredentialReference_Client> GetAppPrincipalCredentials_Client(SPAppPrincipal appPrincipal)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			IEnumerable<SPAppPrincipalCredentialReference> appPrincipalCredentials = this.GetAppPrincipalCredentials(appPrincipal);
			List<SPAppPrincipalCredentialReference_Client> list = new List<SPAppPrincipalCredentialReference_Client>();
			if (appPrincipalCredentials != null)
			{
				foreach (SPAppPrincipalCredentialReference spappPrincipalCredentialReference in appPrincipalCredentials)
				{
					list.Add(new SPAppPrincipalCredentialReference_Client
					{
						NameIdentifier = spappPrincipalCredentialReference.NameIdentifier,
						Id = spappPrincipalCredentialReference.ID,
						NotBefore = spappPrincipalCredentialReference.NotBefore,
						NotAfter = spappPrincipalCredentialReference.NotAfter
					});
				}
			}
			return list;
		}

		// Token: 0x0600BB16 RID: 47894 RVA: 0x004BECCC File Offset: 0x004BCECC
		[ClientCallableMethod(Name = "DeleteAppPrincipalCredential")]
		internal void DeleteAppPrincipalCredential_Client(SPAppPrincipalCredentialReference_Client credentialReference)
		{
			if (credentialReference == null)
			{
				throw new ArgumentNullException("credentialReference");
			}
			SPAppPrincipalCredentialReference spappPrincipalCredentialReference = new SPAppPrincipalCredentialReference(credentialReference.NameIdentifier, credentialReference.Id, credentialReference.NotBefore, credentialReference.NotAfter);
			this.DeleteAppPrincipalCredential(spappPrincipalCredentialReference);
		}

		// Token: 0x04006E2A RID: 28202
		private SPWeb m_Web;

		// Token: 0x04006E2B RID: 28203
		private SPServiceContext m_ServiceContext;

		// Token: 0x04006E2C RID: 28204
		private SPApplicationAuthenticationManager m_ApplicationAuthenticationManager;

		// Token: 0x04006E2D RID: 28205
		private object m_ApplicationAuthenticationManagerLock = new object();

		// Token: 0x04006E2E RID: 28206
		private SPApplicationPrincipalCredentialsManager m_ApplicationPrincipalCredentialsManager;

		// Token: 0x04006E2F RID: 28207
		private object m_ApplicationPrincipalCredentialsManagerLock = new object();
	}
}
