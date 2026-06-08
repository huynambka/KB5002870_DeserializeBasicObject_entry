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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppPrincipalManager", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{1daee121-93ea-40e6-aad2-15252287f09a}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipalManager
{
	private SPWeb m_Web;

	private SPServiceContext m_ServiceContext;

	private SPApplicationAuthenticationManager m_ApplicationAuthenticationManager;

	private object m_ApplicationAuthenticationManagerLock = new object();

	private SPApplicationPrincipalCredentialsManager m_ApplicationPrincipalCredentialsManager;

	private object m_ApplicationPrincipalCredentialsManagerLock = new object();

	private SPServiceContext ServiceContext
	{
		get
		{
			if (null == m_ServiceContext)
			{
				m_ServiceContext = SPServiceContext.GetContext(m_Web.Site);
			}
			return m_ServiceContext;
		}
	}

	private SPApplicationAuthenticationManager ApplicationAuthenticationManager
	{
		get
		{
			if (m_ApplicationAuthenticationManager == null)
			{
				lock (m_ApplicationAuthenticationManagerLock)
				{
					if (m_ApplicationAuthenticationManager == null)
					{
						m_ApplicationAuthenticationManager = SPApplicationAuthenticationManager.GetManager(ServiceContext);
					}
				}
			}
			return m_ApplicationAuthenticationManager;
		}
	}

	private SPApplicationPrincipalCredentialsManager ApplicationPrincipalCredentialsManager
	{
		get
		{
			if (m_ApplicationPrincipalCredentialsManager == null)
			{
				lock (m_ApplicationPrincipalCredentialsManagerLock)
				{
					if (m_ApplicationPrincipalCredentialsManager == null)
					{
						m_ApplicationPrincipalCredentialsManager = SPApplicationPrincipalCredentialsManager.GetManager(ServiceContext);
					}
				}
			}
			return m_ApplicationPrincipalCredentialsManager;
		}
	}

	public static SPAppPrincipalManager GetManager(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		DemandPrincipalManagementAccess(web);
		return new SPAppPrincipalManager(web, null);
	}

	internal static SPAppPrincipalManager GetManager(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return new SPAppPrincipalManager(null, serviceContext);
	}

	private SPAppPrincipalManager(SPWeb web, SPServiceContext serviceContext)
	{
		if (web == null && serviceContext == null)
		{
			throw new ArgumentNullException("web");
		}
		m_Web = web;
		m_ServiceContext = serviceContext;
	}

	public SPAppPrincipal CreateAppPrincipal(SPInternalAppPrincipalCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		if (ListContainsDuplicates(creationParameters.ApplicationEndpointAuthorities))
		{
			throw new ArgumentException("Duplicate values in ApplicationEndpointAuthorities", "creationParameters");
		}
		if (ListContainsDuplicates(creationParameters.RedirectAddresses))
		{
			throw new ArgumentException("Duplicate values in RedirectAddresses", "creationParameters");
		}
		SPAppPrincipalName sPAppPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(creationParameters.AppIdentifier);
		string principalNameIdentifier = sPAppPrincipalName.GetPrincipalNameIdentifier(ServiceContext);
		SPAppPrincipalInfo appPrincipalInfo = RegisterWithInternalDirectory(SPAppPrincipalIdentityProvider.Internal, principalNameIdentifier, creationParameters.DisplayName, creationParameters.ApplicationEndpointAuthorities, creationParameters.RedirectAddresses, delegateAppPermissions: false, isInternalDirectoryApp: false);
		return new SPAppPrincipal(appPrincipalInfo, SPAppPrincipalIdentityProvider.Internal, principalNameIdentifier);
	}

	public SPAppPrincipal CreateAppPrincipal(SPExternalAppPrincipalCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		if (ListContainsDuplicates(creationParameters.ApplicationEndpointAuthorities))
		{
			throw new ArgumentException("Duplicate values in ApplicationEndpointAuthorities", "creationParameters");
		}
		if (ListContainsDuplicates(creationParameters.RedirectAddresses))
		{
			throw new ArgumentException("Duplicate values in RedirectAddresses", "creationParameters");
		}
		ULS.SendTraceTag(20017351u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Creating an external app principal");
		SPAppPrincipalName sPAppPrincipalName = SPAppPrincipalName.CreateFromAppPrincipalIdentifier(creationParameters.AppIdentifier);
		string principalNameIdentifier = sPAppPrincipalName.GetPrincipalNameIdentifier(ServiceContext);
		SPAppPrincipalInfo appPrincipalInfo = RegisterWithInternalDirectory(SPAppPrincipalIdentityProvider.External, principalNameIdentifier, creationParameters.DisplayName, creationParameters.ApplicationEndpointAuthorities, creationParameters.RedirectAddresses, creationParameters.DelegateAppPermissions, creationParameters.SkipExternalDirectoryRegistration);
		if (!creationParameters.SkipExternalDirectoryRegistration)
		{
			SPApplicationPrincipal sPApplicationPrincipal = null;
			try
			{
				sPApplicationPrincipal = RegisterWithExternalDirectory(creationParameters);
				if (sPApplicationPrincipal == null)
				{
					throw new InvalidOperationException();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7365510u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Error occured creating the app principal in BEC appid='{0}', error='{1}'", principalNameIdentifier, ex);
				DeleteFromInternalDirectory(SPAppPrincipalIdentityProvider.External, principalNameIdentifier);
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(20017352u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Skipping external directory registration");
		}
		return new SPAppPrincipal(appPrincipalInfo, SPAppPrincipalIdentityProvider.External, principalNameIdentifier);
	}

	internal SPAppPrincipal LookupAppPrincipal(SPAppPrincipalIdentifier appPrincipalIdentifier)
	{
		if (appPrincipalIdentifier == null)
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		SPAppPrincipal sPAppPrincipal = null;
		string nameIdentifier = appPrincipalIdentifier.NameIdentifier;
		SPAppPrincipalIdentityProvider identityProvider = appPrincipalIdentifier.IdentityProvider;
		SPAppPrincipalInfo appPrincipalInfo = LookupInInternalDirectory(identityProvider, nameIdentifier);
		return CreateAppPrincipalFromInternalDirectoryLookupResult(appPrincipalIdentifier, appPrincipalInfo);
	}

	[ClientCallableMethod]
	public SPAppPrincipal LookupAppPrincipal(SPAppPrincipalIdentityProvider identityProvider, SPAppPrincipalName appPrincipalName)
	{
		return LookupAppPrincipalInternal(identityProvider, appPrincipalName, onlyInExternalDirectory: false);
	}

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
		SPAppPrincipal sPAppPrincipal = null;
		string principalNameIdentifier = appPrincipalName.GetPrincipalNameIdentifier(ServiceContext);
		SPAppPrincipalInfo appPrincipalInfo = null;
		if (!onlyInExternalDirectory)
		{
			appPrincipalInfo = LookupInInternalDirectory(identityProvider, principalNameIdentifier);
		}
		SPAppPrincipalIdentifier sPAppPrincipalIdentifier = SPAppPrincipalIdentifier.CreateFromNameIdentifier(principalNameIdentifier, identityProvider);
		sPAppPrincipal = CreateAppPrincipalFromInternalDirectoryLookupResult(sPAppPrincipalIdentifier, appPrincipalInfo);
		if (sPAppPrincipal != null)
		{
			ULS.SendTraceTag(5002273u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPAppPrincipal found: {" + sPAppPrincipal.EncodedNameIdentifier + "}.");
		}
		else
		{
			ULS.SendTraceTag(5002274u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPAppPrincipal not found for {" + sPAppPrincipalIdentifier.EncodedNameIdentifier + "}. Returning null.");
		}
		return sPAppPrincipal;
	}

	private SPAppPrincipal CreateAppPrincipalFromInternalDirectoryLookupResult(SPAppPrincipalIdentifier appPrincipalIdentifier, SPAppPrincipalInfo appPrincipalInfo)
	{
		if (appPrincipalIdentifier == null)
		{
			throw new ArgumentNullException("appPrincipalIdentifier");
		}
		SPAppPrincipal result = null;
		SPAppPrincipalIdentityProvider identityProvider = appPrincipalIdentifier.IdentityProvider;
		string nameIdentifier = appPrincipalIdentifier.NameIdentifier;
		if (PrincipalExists(appPrincipalInfo))
		{
			result = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
		}
		else if (!PrincipalExists(appPrincipalInfo) && SPAppPrincipalIdentityProviderType.External == identityProvider.IdentityProviderType)
		{
			string text = null;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity))
			{
				string versionFromIncomingToken = GetVersionFromIncomingToken(appPrincipalIdentifier);
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyClientAppIdAsIdentity);
				if (!string.IsNullOrEmpty(versionFromIncomingToken) && (versionFromIncomingToken.Equals("app_asserted_user_v1", StringComparison.InvariantCultureIgnoreCase) || (flag && versionFromIncomingToken.Equals("service_asserted_app_v1", StringComparison.InvariantCultureIgnoreCase))))
				{
					text = GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, useClientAppDisplayName: true);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, useClientAppDisplayName: false);
				}
			}
			else
			{
				text = GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, useClientAppDisplayName: false);
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(18716740u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Skipping app principal lookup from the external directory");
				appPrincipalInfo = RegisterWithInternalDirectory(identityProvider, nameIdentifier, text, new List<string>(), new List<Uri>(), delegateAppPermissions: false, isInternalDirectoryApp: false);
				result = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
			}
			else
			{
				SPApplicationPrincipal sPApplicationPrincipal = LookupInExternalDirectory(nameIdentifier);
				if (sPApplicationPrincipal != null)
				{
					appPrincipalInfo = RegisterWithInternalDirectory(identityProvider, nameIdentifier, sPApplicationPrincipal.DisplayName, sPApplicationPrincipal.ApplicationEndpointAuthorities, sPApplicationPrincipal.RedirectAddresses, delegateAppPermissions: false, isInternalDirectoryApp: false);
					result = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
				}
			}
		}
		else if (!PrincipalExists(appPrincipalInfo) && SPAppPrincipalIdentityProviderType.Native == identityProvider.IdentityProviderType)
		{
			SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(appPrincipalIdentifier);
			sPAppPrincipalInfo.Title = appPrincipalIdentifier.NameIdentifier.ToString();
			result = new SPAppPrincipal(sPAppPrincipalInfo, identityProvider, appPrincipalIdentifier.NameIdentifier);
			string text2 = GetAppDisplayNameFromIncomingToken(appPrincipalIdentifier, useClientAppDisplayName: false);
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(18716741u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "The display name from the incoming token is null or empty (or the feature was disabled), so falling back to the original display name");
				text2 = result.DisplayName;
			}
			appPrincipalInfo = RegisterWithInternalDirectory(identityProvider, nameIdentifier, text2, new List<string>(sPAppPrincipalInfo.EndpointAuthorities), new List<Uri>(result.RedirectAddresses), delegateAppPermissions: false, isInternalDirectoryApp: false);
			result = new SPAppPrincipal(appPrincipalInfo, identityProvider, nameIdentifier);
		}
		return result;
	}

	private string GetAppDisplayNameFromIncomingToken(SPAppPrincipalIdentifier appPrincipalIdentifier, bool useClientAppDisplayName)
	{
		string text = null;
		SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
		if (sPAppRequestContext != null)
		{
			string a = SPAppPrincipalInfo.NormalizeAppIdentifier(ServiceContext, appPrincipalIdentifier.EncodedNameIdentifier);
			if (string.Equals(a, sPAppRequestContext.AppIdentifier, StringComparison.OrdinalIgnoreCase))
			{
				SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				if (withoutCreating == null)
				{
					ULS.SendTraceTag(18716742u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "There is no SPSharedRequestContext in the thread context");
				}
				else
				{
					text = (useClientAppDisplayName ? withoutCreating.ClientAppDisplayNameClaim : withoutCreating.AppDisplayNameClaim);
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(18716743u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "The display name claim was not found or was empty in the SPSharedRequestContext");
					}
					else
					{
						ULS.SendTraceTag(18716744u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Display name claim value: {0}", text);
					}
				}
			}
		}
		return text;
	}

	private string GetVersionFromIncomingToken(SPAppPrincipalIdentifier appPrincipalIdentifier)
	{
		string text = null;
		SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
		if (sPAppRequestContext != null)
		{
			string a = SPAppPrincipalInfo.NormalizeAppIdentifier(ServiceContext, appPrincipalIdentifier.EncodedNameIdentifier);
			if (string.Equals(a, sPAppRequestContext.AppIdentifier, StringComparison.OrdinalIgnoreCase))
			{
				SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
				if (withoutCreating == null)
				{
					ULS.SendTraceTag(20314119u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "There is no SPSharedRequestContext in the thread context");
				}
				else
				{
					text = withoutCreating.ClientAppTokenVersionClaim;
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(20314120u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "The version claim was not found or was empty in the SPSharedRequestContext");
					}
					else
					{
						ULS.SendTraceTag(20314121u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Version claim value: {0}", text);
					}
				}
			}
		}
		return text;
	}

	[ClientCallableMethod]
	public void DeleteAppPrincipal(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		if (SPAppPrincipalIdentityProviderType.External == appPrincipal.IdentityProvider.IdentityProviderType && !appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
		{
			DeleteFromExternalDirectory(appPrincipal.NameIdentifier);
		}
		DeleteFromInternalDirectory(appPrincipal.IdentityProvider, appPrincipal.NameIdentifier);
	}

	public SPAppPrincipalConfiguration GetAppPrincipalConfiguration(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		if (SPAppPrincipalIdentityProvider.External != appPrincipal.IdentityProvider)
		{
			throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportManagement"), "appPrincipal");
		}
		if (appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
		{
			ULS.SendTraceTag(2630400u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "App principal is created in internal directory, can't get configurations. NameIdentifier: {0}", appPrincipal.NameIdentifier);
			throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportManagement"), "appPrincipal");
		}
		SPApplicationPrincipalConfiguration applicationPrincipalConfiguration = ApplicationAuthenticationManager.GetApplicationPrincipalConfiguration(appPrincipal.NameIdentifier);
		if (applicationPrincipalConfiguration == null)
		{
			throw new InvalidOperationException("The principal configuration could not be retrieved.");
		}
		return new SPAppPrincipalConfiguration(applicationPrincipalConfiguration.NameIdentifier, applicationPrincipalConfiguration.ApplicationEndpointAuthorities, applicationPrincipalConfiguration.ApplicationPrincipalNames, applicationPrincipalConfiguration.RedirectAddresses);
	}

	public void SetAppPrincipalConfiguration(SPAppPrincipalConfiguration appPrincipalConfiguration)
	{
		if (appPrincipalConfiguration == null)
		{
			throw new ArgumentNullException("appPrincipalConfiguration");
		}
		SPAppPrincipalName appPrincipalName = SPAppPrincipalName.CreateFromNameIdentifier(appPrincipalConfiguration.NameIdentifier);
		SPAppPrincipal sPAppPrincipal = LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, appPrincipalName);
		if (sPAppPrincipal == null)
		{
			throw new InvalidOperationException();
		}
		SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(sPAppPrincipal.AppPrincipalInfo.Name);
		sPAppPrincipalInfo.CopyFrom(sPAppPrincipal.AppPrincipalInfo);
		SetConfigurationInInternalDirectory(sPAppPrincipal.AppPrincipalInfo, appPrincipalConfiguration);
		try
		{
			SPApplicationPrincipalConfiguration applicationPrincipalConfiguration = new SPApplicationPrincipalConfiguration(appPrincipalConfiguration.NameIdentifier, appPrincipalConfiguration.ApplicationEndpointAuthorities, appPrincipalConfiguration.ApplicationPrincipalNames, appPrincipalConfiguration.RedirectAddresses);
			ApplicationAuthenticationManager.SetApplicationPrincipalConfiguration(applicationPrincipalConfiguration);
		}
		catch (Exception)
		{
			AppRegistration appRegistration = new AppRegistration(ServiceContext);
			appRegistration.AddOrUpdateAppNoPermissionCheck(sPAppPrincipalInfo);
			throw;
		}
	}

	[ClientCallableMethod]
	public void AddAppPrincipalCredential(SPAppPrincipal appPrincipal, SPAppPrincipalCredential credential)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		if (SPAppPrincipalIdentityProvider.External != appPrincipal.IdentityProvider)
		{
			throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement"), "appPrincipal");
		}
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		if (SPAppPrincipalCredentialType.Symmetric != credential.CredentialType)
		{
			throw new ArgumentException(SPResource.GetString("UnsupportedAppPrincipalCredentialType"), "credential");
		}
		if (appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
		{
			ULS.SendTraceTag(2630401u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "App principal is created in internal directory, can't update credentials. NameIdentifier: {0}", appPrincipal.NameIdentifier);
			throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement"), "appPrincipal");
		}
		SPApplicationPrincipalCredential credential2 = SPApplicationPrincipalCredential.CreateFromSymmetricKey(credential.AsSymmetricKey(), credential.NotBefore, credential.NotAfter);
		ApplicationPrincipalCredentialsManager.AddApplicationPrincipalCredential(appPrincipal.NameIdentifier, credential2);
	}

	public IEnumerable<SPAppPrincipalCredentialReference> GetAppPrincipalCredentials(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		if (SPAppPrincipalIdentityProvider.External != appPrincipal.IdentityProvider)
		{
			throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement"), "appPrincipal");
		}
		if (appPrincipal.AppPrincipalInfo.IsInternalDirectoryOnlyApp)
		{
			ULS.SendTraceTag(2630402u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "App principal is created in internal directory, can't get app credentials. NameIdentifier: {0}", appPrincipal.NameIdentifier);
			throw new ArgumentException(SPResource.GetString("AppPrincipalDoesNotSupportCredentialManagement"), "appPrincipal");
		}
		IEnumerable<SPApplicationPrincipalCredentialReference> applicationPrincipalCredentials = ApplicationPrincipalCredentialsManager.GetApplicationPrincipalCredentials(appPrincipal.NameIdentifier);
		List<SPAppPrincipalCredentialReference> list = new List<SPAppPrincipalCredentialReference>();
		foreach (SPApplicationPrincipalCredentialReference item2 in applicationPrincipalCredentials)
		{
			SPAppPrincipalCredentialReference item = new SPAppPrincipalCredentialReference(item2.NameIdentifier, item2.ID, item2.NotBefore, item2.NotAfter);
			list.Add(item);
		}
		return list;
	}

	public void DeleteAppPrincipalCredential(SPAppPrincipalCredentialReference credentialReference)
	{
		if (credentialReference == null)
		{
			throw new ArgumentNullException("credentialReference");
		}
		SPApplicationPrincipalCredentialReference credentialReference2 = new SPApplicationPrincipalCredentialReference(credentialReference.NameIdentifier, credentialReference.ID, credentialReference.NotBefore, credentialReference.NotAfter);
		ApplicationPrincipalCredentialsManager.DeleteApplicationPrincipalCredential(credentialReference2);
	}

	private static void DemandPrincipalManagementAccess(SPWeb web)
	{
		SPAppPrincipalPermissionsManager.DemandWebAdmin(web);
	}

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
		ULS.SendTraceTag(20017353u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Registering with internal directory");
		string name = identityProvider.BuildEncodedClaimValue(nameIdentifier);
		AppRegistration appRegistration = new AppRegistration(ServiceContext);
		SPAppPrincipalInfo sPAppPrincipalInfo = new SPAppPrincipalInfo(name);
		sPAppPrincipalInfo.Title = displayName;
		if (0 < redirectAddresses.Count)
		{
			sPAppPrincipalInfo.RedirectUrl = redirectAddresses[0];
		}
		if (0 < appEndpointAuthorities.Count)
		{
			sPAppPrincipalInfo.AddEndpointAuthorities(appEndpointAuthorities);
		}
		if (SPAppPrincipalIdentityProvider.External == identityProvider)
		{
			sPAppPrincipalInfo.Source = SPAppPrincipalInfoSource.AzureConrolService;
		}
		if (delegateAppPermissions)
		{
			if (string.IsNullOrEmpty(m_Web.OAuthAppId))
			{
				ULS.SendTraceTag(2458183u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Attempting to delegate app '{0}' permissions on web '{1}' with no OAuthAppId.", nameIdentifier, m_Web.ID.ToString());
				throw new ArgumentException(SPResource.GetString("CannotDelegatePermissionsNoAppId"), "delegateAppPermissions");
			}
			sPAppPrincipalInfo.DelegateAppId = SPAppPrincipalInfo.NormalizeAppIdentifier(m_Web.OAuthAppId);
		}
		sPAppPrincipalInfo.IsInternalDirectoryOnlyApp = isInternalDirectoryApp;
		appRegistration.AddOrUpdateAppNoPermissionCheck(sPAppPrincipalInfo);
		appRegistration.UpdateDeletedFlagNoPermissionsCheck(identityProvider, nameIdentifier, deleted: false);
		return sPAppPrincipalInfo;
	}

	internal SPApplicationPrincipal RegisterWithExternalDirectory(SPExternalAppPrincipalCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		ULS.SendTraceTag(20017354u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Registering with external directory");
		SPApplicationPrincipalCredential sPApplicationPrincipalCredential = null;
		if (creationParameters.Credential.CredentialType == SPAppPrincipalCredentialType.KeyGroup)
		{
			ULS.SendTraceTag(20017355u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using credential type Key Group");
			sPApplicationPrincipalCredential = SPApplicationPrincipalCredential.CreateFromKeyGroup(creationParameters.Credential.AsKeyGroupIdentifier());
		}
		else
		{
			ULS.SendTraceTag(20017356u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Using symetric key");
			sPApplicationPrincipalCredential = SPApplicationPrincipalCredential.CreateFromSymmetricKey(creationParameters.Credential.AsSymmetricKey(), creationParameters.Credential.NotBefore, creationParameters.Credential.NotAfter);
		}
		SPApplicationPrincipalCreationParameters sPApplicationPrincipalCreationParameters = new SPApplicationPrincipalCreationParameters(creationParameters.AppIdentifier, creationParameters.DisplayName, sPApplicationPrincipalCredential);
		sPApplicationPrincipalCreationParameters.TrustedForDelegation = creationParameters.TrustedForDelegation;
		SPApplicationPrincipalCreationParameters sPApplicationPrincipalCreationParameters2 = sPApplicationPrincipalCreationParameters;
		if (creationParameters.ApplicationEndpointAuthorities != null)
		{
			sPApplicationPrincipalCreationParameters2.ApplicationEndpointAuthorities = creationParameters.ApplicationEndpointAuthorities;
		}
		if (creationParameters.RedirectAddresses != null)
		{
			sPApplicationPrincipalCreationParameters2.RedirectAddresses = creationParameters.RedirectAddresses;
		}
		return ApplicationAuthenticationManager.CreateApplicationPrincipal(sPApplicationPrincipalCreationParameters2);
	}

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
		string appId = identityProvider.BuildEncodedClaimValue(nameIdentifier);
		AppRegistration appRegistration = new AppRegistration(ServiceContext);
		SPAppPrincipalInfo appInfo = appRegistration.GetAppInfo(appId, throwIfNotExists: false);
		if (appInfo != null && SPAppPrincipalIdentityProvider.External == identityProvider)
		{
			appInfo.Source = SPAppPrincipalInfoSource.AzureConrolService;
		}
		return appInfo;
	}

	private SPApplicationPrincipal LookupInExternalDirectory(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		return ApplicationAuthenticationManager.LookupApplicationPrincipal(nameIdentifier);
	}

	private void DeleteFromExternalDirectory(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		ApplicationAuthenticationManager.DeleteApplicationPrincipal(nameIdentifier);
	}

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
		AppRegistration appRegistration = new AppRegistration(ServiceContext);
		appRegistration.UpdateDeletedFlagNoPermissionsCheck(identityProvider, nameIdentifier, deleted: true);
	}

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
		if (ListContainsDuplicates(appPrincipalConfiguration.ApplicationEndpointAuthorities))
		{
			throw new ArgumentException("Duplicate values in ApplicationEndpointAuthorities", "appPrincipalConfiguration");
		}
		if (ListContainsDuplicates(appPrincipalConfiguration.RedirectAddresses))
		{
			throw new ArgumentException("Duplicate values in RedirectAddresses", "appPrincipalConfiguration");
		}
		appPrincipalInfo.ClearEndpointAuthorities();
		appPrincipalInfo.AddEndpointAuthorities(appPrincipalConfiguration.ApplicationEndpointAuthorities);
		if (0 < appPrincipalConfiguration.RedirectAddresses.Count)
		{
			appPrincipalInfo.RedirectUrl = appPrincipalConfiguration.RedirectAddresses[0];
		}
		AppRegistration appRegistration = new AppRegistration(ServiceContext);
		appRegistration.AddOrUpdateAppNoPermissionCheck(appPrincipalInfo);
	}

	private bool PrincipalExists(SPAppPrincipalInfo appPrincipalInfo)
	{
		bool result = false;
		if (appPrincipalInfo != null && (8 & appPrincipalInfo.Flag) == 0)
		{
			result = true;
		}
		return result;
	}

	private static bool ListContainsDuplicates<T>(List<T> inputList)
	{
		if (inputList == null)
		{
			throw new ArgumentNullException("inputList");
		}
		bool result = false;
		HashSet<T> hashSet = new HashSet<T>(inputList);
		if (inputList.Count != hashSet.Count)
		{
			result = true;
		}
		return result;
	}

	[ClientCallableMethod(Name = "GetManager")]
	internal static SPAppPrincipalManager GetManager_Client(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (SPAppRequestContext.Current == null)
		{
			ULS.SendTraceTag(2482694u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "There is no app request context");
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex);
			throw ex;
		}
		if (!SPAppRequestContext.Current.HasFullControl(SPServiceContext.GetContext(web.Site)))
		{
			ULS.SendTraceTag(2482695u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "The app does not have full control over the tenant");
			UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex2);
			throw ex2;
		}
		return GetManager(web);
	}

	[ClientCallableMethod(Name = "CreateAppPrincipal", ReturnObjectIdentity = true)]
	internal SPAppPrincipal CreateAppPrincipal_Client(SPExternalAppPrincipalCreationParameters_Client parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPExternalAppPrincipalCreationParameters sPExternalAppPrincipalCreationParameters = new SPExternalAppPrincipalCreationParameters(parameters.AppIdentifier, parameters.DisplayName, parameters.ApplicationEndpointAuthorities, parameters.Credential);
		if (parameters.RedirectAddresses != null)
		{
			sPExternalAppPrincipalCreationParameters.RedirectAddresses.AddRange(parameters.RedirectAddresses);
		}
		sPExternalAppPrincipalCreationParameters.TrustedForDelegation = parameters.TrustedForDelegation;
		return CreateAppPrincipal(sPExternalAppPrincipalCreationParameters);
	}

	[ClientCallableMethod(Name = "GetAppPrincipalConfiguration")]
	internal SPAppPrincipalConfiguration_Client GetAppPrincipalConfiguration_Client(SPAppPrincipal appPrincipal)
	{
		SPAppPrincipalConfiguration appPrincipalConfiguration = GetAppPrincipalConfiguration(appPrincipal);
		if (appPrincipalConfiguration == null)
		{
			return null;
		}
		SPAppPrincipalConfiguration_Client sPAppPrincipalConfiguration_Client = new SPAppPrincipalConfiguration_Client();
		sPAppPrincipalConfiguration_Client.NameIdentifier = appPrincipalConfiguration.NameIdentifier;
		sPAppPrincipalConfiguration_Client.ApplicationEndpointAuthorities = appPrincipalConfiguration.ApplicationEndpointAuthorities;
		sPAppPrincipalConfiguration_Client.ApplicationPrincipalNames = appPrincipalConfiguration.ApplicationPrincipalNames;
		sPAppPrincipalConfiguration_Client.RedirectAddresses = appPrincipalConfiguration.RedirectAddresses;
		return sPAppPrincipalConfiguration_Client;
	}

	[ClientCallableMethod(Name = "SetAppPrincipalConfiguration")]
	internal void SetAppPrincipalConfiguration_Client(SPAppPrincipalConfiguration_Client appPrincipalConfiguration)
	{
		if (appPrincipalConfiguration == null)
		{
			throw new ArgumentNullException("appPrincipalConfiguration");
		}
		SPAppPrincipalConfiguration appPrincipalConfiguration2 = new SPAppPrincipalConfiguration(appPrincipalConfiguration.NameIdentifier, appPrincipalConfiguration.ApplicationEndpointAuthorities, appPrincipalConfiguration.ApplicationPrincipalNames, appPrincipalConfiguration.RedirectAddresses);
		SetAppPrincipalConfiguration(appPrincipalConfiguration2);
	}

	[ClientCallableMethod(Name = "GetAppPrincipalCredentials")]
	internal IEnumerable<SPAppPrincipalCredentialReference_Client> GetAppPrincipalCredentials_Client(SPAppPrincipal appPrincipal)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		IEnumerable<SPAppPrincipalCredentialReference> appPrincipalCredentials = GetAppPrincipalCredentials(appPrincipal);
		List<SPAppPrincipalCredentialReference_Client> list = new List<SPAppPrincipalCredentialReference_Client>();
		if (appPrincipalCredentials != null)
		{
			foreach (SPAppPrincipalCredentialReference item in appPrincipalCredentials)
			{
				list.Add(new SPAppPrincipalCredentialReference_Client
				{
					NameIdentifier = item.NameIdentifier,
					Id = item.ID,
					NotBefore = item.NotBefore,
					NotAfter = item.NotAfter
				});
			}
		}
		return list;
	}

	[ClientCallableMethod(Name = "DeleteAppPrincipalCredential")]
	internal void DeleteAppPrincipalCredential_Client(SPAppPrincipalCredentialReference_Client credentialReference)
	{
		if (credentialReference == null)
		{
			throw new ArgumentNullException("credentialReference");
		}
		SPAppPrincipalCredentialReference credentialReference2 = new SPAppPrincipalCredentialReference(credentialReference.NameIdentifier, credentialReference.Id, credentialReference.NotBefore, credentialReference.NotAfter);
		DeleteAppPrincipalCredential(credentialReference2);
	}
}
