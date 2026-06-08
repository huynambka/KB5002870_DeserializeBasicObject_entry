using System;
using System.Collections.Generic;
using Microsoft.Online.Administration;
using Microsoft.Online.Administration.WebService;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPBECWebServiceApplicationAuthenticationManager : SPApplicationAuthenticationManagementComponent, IApplicationPrincipalManager, IApplicationPrincipalCredentialsManager
{
	private Guid m_TenantIdentifier;

	private SPBECWebServiceApplicationProxy m_BECWebServiceApplicationProxy;

	private SPBECWebServiceOperationContext m_OperationContext;

	private SPBECWebServiceOperationContext OperationContext => m_OperationContext;

	private Guid TenantIdentifier
	{
		get
		{
			if (Guid.Empty == m_TenantIdentifier && !Guid.TryParse(base.HomeRealm, out m_TenantIdentifier))
			{
				throw new InvalidOperationException(SPResource.GetString("BECWebServiceRealmMustBeAValidGuid"));
			}
			return m_TenantIdentifier;
		}
	}

	private SPBECWebServiceApplicationProxy BECWebServiceApplicationProxy
	{
		get
		{
			if (null == m_BECWebServiceApplicationProxy)
			{
				m_BECWebServiceApplicationProxy = SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(base.ServiceContext);
			}
			if (null == m_BECWebServiceApplicationProxy)
			{
				ULS.SendTraceTag(1855585u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Unexpected, "A BEC web service application proxy is required to complete this action.");
				throw new InvalidOperationException();
			}
			return m_BECWebServiceApplicationProxy;
		}
	}

	internal SPBECWebServiceApplicationAuthenticationManager(SPServiceContext serviceContext)
		: base(serviceContext)
	{
		m_OperationContext = new SPBECWebServiceOperationContext();
	}

	SPApplicationPrincipal IApplicationPrincipalManager.CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		ULS.SendTraceTag(20017347u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPBECWebServiceApplicationAuthenticationManager creating application principal");
		Guid value = ApplicationIdentifierToPrincipalIdentifier(creationParameters.ApplicationIdentifier);
		AddServicePrincipalRequest request = new AddServicePrincipalRequest
		{
			TenantId = TenantIdentifier,
			AppPrincipalId = value,
			AccountEnabled = true,
			DisplayName = creationParameters.DisplayName,
			TrustedForDelegation = creationParameters.TrustedForDelegation
		};
		List<string> applicationPrincipalNames = new List<string>();
		List<string> list = BuildServicePrincipalNames(creationParameters.ApplicationIdentifier, creationParameters.ApplicationEndpointAuthorities, applicationPrincipalNames);
		request.ServicePrincipalNames = list.ToArray();
		List<RedirectUri> list2 = BuildRedirectUris(creationParameters.RedirectAddresses);
		request.Addresses = list2.ToArray();
		SPApplicationPrincipalCredential applicationPrincipalCredential = creationParameters.ApplicationPrincipalCredential;
		if (applicationPrincipalCredential.CredentialType == SPApplicationPrincipalCredentialType.KeyGroupIdentifier)
		{
			ServicePrincipalCredential servicePrincipalCredential = new ServicePrincipalCredential();
			servicePrincipalCredential.KeyGroupId = creationParameters.ApplicationPrincipalCredential.AsKeyGroupIdentifier();
			servicePrincipalCredential.Type = ServicePrincipalCredentialType.Asymmetric;
			servicePrincipalCredential.Usage = ServicePrincipalCredentialUsage.Verify;
			ServicePrincipalCredential servicePrincipalCredential2 = servicePrincipalCredential;
			request.Credentials = new ServicePrincipalCredential[1] { servicePrincipalCredential2 };
		}
		else if (applicationPrincipalCredential.CredentialType == SPApplicationPrincipalCredentialType.Symmetric)
		{
			ServicePrincipalCredential[] credentials = PrepareSymmetricKeyCredentials(applicationPrincipalCredential);
			request.Credentials = credentials;
		}
		AddServicePrincipalResponse response = null;
		BECWebServiceApplicationProxy.ExecuteOperation("CreateApplicationPrincipal", OperationContext, delegate(IBecWebService channel)
		{
			response = channel.AddServicePrincipal(request);
		});
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(creationParameters.ApplicationIdentifier, null, base.HomeRealm);
		string text = sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
		ULS.SendTraceTag(20017348u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "AddServicePrincipal returned, nameIdentifier: {0}", text);
		return new SPApplicationPrincipal(text, creationParameters.DisplayName, creationParameters.TrustedForDelegation, creationParameters.ApplicationEndpointAuthorities, applicationPrincipalNames, creationParameters.RedirectAddresses);
	}

	SPApplicationPrincipal IApplicationPrincipalManager.LookupApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		SPApplicationPrincipal result = null;
		ServicePrincipal servicePrincipal = LookupServicePrincipal(nameIdentifier);
		if (servicePrincipal != null)
		{
			result = ServicePrincipalToApplicationPrincipal(nameIdentifier, servicePrincipal);
		}
		return result;
	}

	private ServicePrincipal LookupServicePrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = null;
		try
		{
			sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
		}
		catch (NotSupportedException)
		{
			ULS.SendTraceTag(2185348u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The format of the input name identifier '{0}' is not valid.  The principal will not be looked up.", nameIdentifier);
			return null;
		}
		string applicationIdentifier = sPApplicationPrincipalName.ApplicationIdentifier;
		if (!IsLocalPrincipal(sPApplicationPrincipalName))
		{
			ULS.SendTraceTag(2131347u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm principal lookup.  Skipping.", nameIdentifier);
			return null;
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(applicationIdentifier, out result))
		{
			throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue"));
		}
		ServicePrincipal result2 = null;
		GetServicePrincipalByAppPrincipalIdRequest request = new GetServicePrincipalByAppPrincipalIdRequest
		{
			TenantId = TenantIdentifier,
			AppPrincipalId = result
		};
		GetServicePrincipalByAppPrincipalIdResponse response = null;
		try
		{
			BECWebServiceApplicationProxy.ExecuteOperation("LookupApplicationPrincipal", OperationContext, delegate(IBecWebService channel)
			{
				response = channel.GetServicePrincipalByAppPrincipalId(request);
			});
			result2 = response.ReturnValue;
		}
		catch (SPPrincipalManagementException ex2)
		{
			if (SPPrincipalManagementExceptionDetail.PrincipalNotFound != ex2.Detail)
			{
				throw;
			}
			ULS.SendTraceTag(1865238u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "App principal with name '{0}' does not exist in tenant '{1}'. Exception details: {2}", applicationIdentifier, TenantIdentifier.ToString(), (ex2.InnerException != null) ? ex2.InnerException.ToString() : ex2.ToString());
		}
		return result2;
	}

	void IApplicationPrincipalManager.DeleteApplicationPrincipal(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
		string applicationIdentifier = sPApplicationPrincipalName.ApplicationIdentifier;
		if (!IsLocalPrincipal(sPApplicationPrincipalName))
		{
			throw new ArgumentException("Principal cannot be deleted.");
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(applicationIdentifier, out result))
		{
			throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue"));
		}
		RemoveServicePrincipalByAppPrincipalIdRequest request = new RemoveServicePrincipalByAppPrincipalIdRequest
		{
			TenantId = TenantIdentifier,
			AppPrincipalId = result
		};
		BECWebServiceApplicationProxy.ExecuteOperation("DeleteApplicationPrincipal", OperationContext, delegate(IBecWebService channel)
		{
			channel.RemoveServicePrincipalByAppPrincipalId(request);
		});
	}

	SPApplicationPrincipalConfiguration IApplicationPrincipalManager.GetApplicationPrincipalConfiguration(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		ServicePrincipal servicePrincipal = LookupServicePrincipal(nameIdentifier);
		if (servicePrincipal == null)
		{
			throw new InvalidOperationException("The specified principal could not be found.");
		}
		SPApplicationPrincipal sPApplicationPrincipal = ServicePrincipalToApplicationPrincipal(nameIdentifier, servicePrincipal);
		return new SPApplicationPrincipalConfiguration(nameIdentifier, sPApplicationPrincipal.ApplicationEndpointAuthorities, sPApplicationPrincipal.ApplicationPrincipalNames, sPApplicationPrincipal.RedirectAddresses);
	}

	void IApplicationPrincipalManager.SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
	{
		if (principalConfiguration == null)
		{
			throw new ArgumentNullException("principalConfiguration");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, principalConfiguration.NameIdentifier);
		if (!IsLocalPrincipal(sPApplicationPrincipalName))
		{
			ULS.SendTraceTag(2167264u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", principalConfiguration.NameIdentifier);
			throw new ArgumentException("The principal specified cannot be managed.");
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(sPApplicationPrincipalName.ApplicationIdentifier, out result))
		{
			throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue"));
		}
		List<string> list = BuildServicePrincipalNames(sPApplicationPrincipalName.ApplicationIdentifier, principalConfiguration.ApplicationEndpointAuthorities, principalConfiguration.ApplicationPrincipalNames);
		List<RedirectUri> list2 = BuildRedirectUris(principalConfiguration.RedirectAddresses);
		ServicePrincipal servicePrincipal = new ServicePrincipal();
		servicePrincipal.AppPrincipalId = result;
		servicePrincipal.ServicePrincipalNames = list.ToArray();
		servicePrincipal.Addresses = list2.ToArray();
		ServicePrincipal servicePrincipal2 = servicePrincipal;
		SetServicePrincipalRequest request = new SetServicePrincipalRequest
		{
			TenantId = TenantIdentifier,
			ServicePrincipal = servicePrincipal2
		};
		BECWebServiceApplicationProxy.ExecuteOperation("SetApplicationPrincipalConfiguration", OperationContext, delegate(IBecWebService channel)
		{
			channel.SetServicePrincipal(request);
		});
	}

	void IApplicationPrincipalCredentialsManager.AddApplicationPrincipalCredential(string nameIdentifier, SPApplicationPrincipalCredential credential)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (credential == null)
		{
			throw new ArgumentNullException("credential");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
		string applicationIdentifier = sPApplicationPrincipalName.ApplicationIdentifier;
		if (!IsLocalPrincipal(sPApplicationPrincipalName))
		{
			ULS.SendTraceTag(2131348u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", nameIdentifier);
			throw new ArgumentException("The principal specified cannot be managed.");
		}
		Guid appPrincipalId = ApplicationIdentifierToPrincipalIdentifier(applicationIdentifier);
		ServicePrincipalCredential[] credentials = PrepareSymmetricKeyCredentials(credential);
		AddServicePrincipalCredentialsByAppPrincipalIdRequest request = new AddServicePrincipalCredentialsByAppPrincipalIdRequest
		{
			TenantId = TenantIdentifier,
			AppPrincipalId = appPrincipalId,
			Credentials = credentials
		};
		BECWebServiceApplicationProxy.ExecuteOperation("AddApplicationPrincipalCredential", OperationContext, delegate(IBecWebService channel)
		{
			channel.AddServicePrincipalCredentialsByAppPrincipalId(request);
		});
	}

	IEnumerable<SPApplicationPrincipalCredentialReference> IApplicationPrincipalCredentialsManager.GetApplicationPrincipalCredentials(string nameIdentifier)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
		string applicationIdentifier = sPApplicationPrincipalName.ApplicationIdentifier;
		if (!IsLocalPrincipal(sPApplicationPrincipalName))
		{
			ULS.SendTraceTag(2131349u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", nameIdentifier);
			throw new ArgumentException("The principal specified cannot be managed.");
		}
		Guid appPrincipalId = ApplicationIdentifierToPrincipalIdentifier(applicationIdentifier);
		ListServicePrincipalCredentialsByAppPrincipalIdRequest request = new ListServicePrincipalCredentialsByAppPrincipalIdRequest
		{
			TenantId = TenantIdentifier,
			AppPrincipalId = appPrincipalId
		};
		ListServicePrincipalCredentialsByAppPrincipalIdResponse response = null;
		BECWebServiceApplicationProxy.ExecuteOperation("GetApplicationPrincipalCredentials", OperationContext, delegate(IBecWebService channel)
		{
			response = channel.ListServicePrincipalCredentialsByAppPrincipalId(request);
		});
		IEnumerable<SPApplicationPrincipalCredentialReference> result = null;
		ServicePrincipalCredential[] returnValue = response.ReturnValue;
		if (returnValue != null)
		{
			result = TranslateServicePrincipalCredentials(nameIdentifier, returnValue);
		}
		return result;
	}

	void IApplicationPrincipalCredentialsManager.DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference)
	{
		if (credentialReference == null)
		{
			throw new ArgumentNullException("credentialReference");
		}
		SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, credentialReference.NameIdentifier);
		string applicationIdentifier = sPApplicationPrincipalName.ApplicationIdentifier;
		if (!IsLocalPrincipal(sPApplicationPrincipalName))
		{
			ULS.SendTraceTag(2131350u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", credentialReference.NameIdentifier);
			throw new ArgumentException("The principal specified cannot be managed.");
		}
		Guid appPrincipalId = ApplicationIdentifierToPrincipalIdentifier(applicationIdentifier);
		Guid[] keyIds = new Guid[1] { credentialReference.ID };
		RemoveServicePrincipalCredentialsByAppPrincipalIdRequest request = new RemoveServicePrincipalCredentialsByAppPrincipalIdRequest
		{
			TenantId = TenantIdentifier,
			AppPrincipalId = appPrincipalId,
			KeyIds = keyIds
		};
		BECWebServiceApplicationProxy.ExecuteOperation("DeleteApplicationPrincipalCredential", OperationContext, delegate(IBecWebService channel)
		{
			channel.RemoveServicePrincipalCredentialsByAppPrincipalId(request);
		});
	}

	private SPApplicationPrincipal ServicePrincipalToApplicationPrincipal(string nameIdentifier, ServicePrincipal servicePrincipal)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (servicePrincipal == null)
		{
			throw new ArgumentNullException("servicePrincipal");
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] servicePrincipalNames = servicePrincipal.ServicePrincipalNames;
		foreach (string text in servicePrincipalNames)
		{
			SPApplicationPrincipalName sPApplicationPrincipalName = null;
			try
			{
				sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationHost, text);
				list.Add(sPApplicationPrincipalName.EndpointHostname);
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(2412766u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Verbose, "The service principal name '{0}' for principal '{1}' is not fully qualified.  This SPN will be stored as an application principal name instead of an application endpoint authority.", text, nameIdentifier);
				list2.Add(text);
			}
		}
		List<Uri> list3 = new List<Uri>();
		RedirectUri[] addresses = servicePrincipal.Addresses;
		foreach (RedirectUri redirectUri in addresses)
		{
			if (redirectUri.AddressType == AddressType.Reply)
			{
				Uri item = new Uri(redirectUri.Address);
				list3.Add(item);
			}
		}
		bool trustedForDelegation = false;
		if (servicePrincipal.TrustedForDelegation.HasValue)
		{
			trustedForDelegation = servicePrincipal.TrustedForDelegation.Value;
		}
		return new SPApplicationPrincipal(nameIdentifier, servicePrincipal.DisplayName, trustedForDelegation, list, list2, list3);
	}

	private ServicePrincipalCredential[] PrepareSymmetricKeyCredentials(SPApplicationPrincipalCredential principalCredential)
	{
		if (principalCredential == null)
		{
			throw new ArgumentNullException("principalCredential");
		}
		ServicePrincipalCredential servicePrincipalCredential = new ServicePrincipalCredential();
		servicePrincipalCredential.Type = ServicePrincipalCredentialType.Symmetric;
		servicePrincipalCredential.StartDate = principalCredential.NotBefore;
		servicePrincipalCredential.EndDate = principalCredential.NotAfter;
		servicePrincipalCredential.Usage = ServicePrincipalCredentialUsage.Sign;
		servicePrincipalCredential.Value = SPSecureString.ToString(principalCredential.AsSymmetricKey());
		ServicePrincipalCredential servicePrincipalCredential2 = servicePrincipalCredential;
		ServicePrincipalCredential servicePrincipalCredential3 = new ServicePrincipalCredential();
		servicePrincipalCredential3.Type = ServicePrincipalCredentialType.Symmetric;
		servicePrincipalCredential3.StartDate = principalCredential.NotBefore;
		servicePrincipalCredential3.EndDate = principalCredential.NotAfter;
		servicePrincipalCredential3.Usage = ServicePrincipalCredentialUsage.Verify;
		servicePrincipalCredential3.Value = SPSecureString.ToString(principalCredential.AsSymmetricKey());
		ServicePrincipalCredential servicePrincipalCredential4 = servicePrincipalCredential3;
		ServicePrincipalCredential servicePrincipalCredential5 = new ServicePrincipalCredential();
		servicePrincipalCredential5.Type = ServicePrincipalCredentialType.Password;
		servicePrincipalCredential5.StartDate = principalCredential.NotBefore;
		servicePrincipalCredential5.EndDate = principalCredential.NotAfter;
		servicePrincipalCredential5.Usage = ServicePrincipalCredentialUsage.Verify;
		servicePrincipalCredential5.Value = SPSecureString.ToString(principalCredential.AsSymmetricKey());
		ServicePrincipalCredential servicePrincipalCredential6 = servicePrincipalCredential5;
		return new ServicePrincipalCredential[3] { servicePrincipalCredential2, servicePrincipalCredential4, servicePrincipalCredential6 };
	}

	private IEnumerable<SPApplicationPrincipalCredentialReference> TranslateServicePrincipalCredentials(string nameIdentifier, ServicePrincipalCredential[] servicePrincipalCredentials)
	{
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		if (servicePrincipalCredentials == null)
		{
			throw new ArgumentNullException("servicePrincipalCredentials");
		}
		List<SPApplicationPrincipalCredentialReference> list = new List<SPApplicationPrincipalCredentialReference>(servicePrincipalCredentials.Length);
		foreach (ServicePrincipalCredential servicePrincipalCredential in servicePrincipalCredentials)
		{
			if (!servicePrincipalCredential.KeyId.HasValue)
			{
				throw new InvalidOperationException(SPResource.GetString("BECWebServiceInvalidCredentialID"));
			}
			if (!servicePrincipalCredential.StartDate.HasValue)
			{
				throw new InvalidOperationException(SPResource.GetString("BECWebServiceInvalidCredentialStartDate"));
			}
			if (!servicePrincipalCredential.EndDate.HasValue)
			{
				throw new InvalidOperationException(SPResource.GetString("BECWebServiceInvalidCredentialEndDate"));
			}
			SPApplicationPrincipalCredentialReference item = new SPApplicationPrincipalCredentialReference(nameIdentifier, servicePrincipalCredential.KeyId.Value, servicePrincipalCredential.StartDate.Value, servicePrincipalCredential.EndDate.Value);
			list.Add(item);
		}
		return list;
	}

	private Guid ApplicationIdentifierToPrincipalIdentifier(string applicationIdentifier)
	{
		if (string.IsNullOrEmpty(applicationIdentifier))
		{
			throw new ArgumentNullException("applicationIdentifier");
		}
		Guid result = Guid.Empty;
		if (!Guid.TryParse(applicationIdentifier, out result))
		{
			throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue"));
		}
		return result;
	}

	private bool IsLocalPrincipal(SPApplicationPrincipalName applicationPrincipalName)
	{
		if (applicationPrincipalName == null)
		{
			throw new ArgumentNullException("applicationPrincipalName");
		}
		bool result = false;
		if (string.Equals(base.HomeRealm, applicationPrincipalName.Realm, StringComparison.OrdinalIgnoreCase))
		{
			result = true;
		}
		return result;
	}

	private List<string> BuildServicePrincipalNames(string applicationIdentifier, List<string> applicationEndpointAuthorities, List<string> applicationPrincipalNames)
	{
		if (string.IsNullOrEmpty(applicationIdentifier))
		{
			throw new ArgumentNullException("applicationIdentifier");
		}
		if (applicationEndpointAuthorities == null)
		{
			throw new ArgumentNullException("applicationEndpointAuthorities");
		}
		if (applicationPrincipalNames == null)
		{
			throw new ArgumentNullException("applicationPrincipalNames");
		}
		List<string> list = new List<string>();
		foreach (string applicationEndpointAuthority in applicationEndpointAuthorities)
		{
			SPApplicationPrincipalName sPApplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(applicationIdentifier, applicationEndpointAuthority, base.HomeRealm);
			list.Add(sPApplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationHost));
		}
		list.AddRange(applicationPrincipalNames);
		return list;
	}

	private List<RedirectUri> BuildRedirectUris(List<Uri> redirectAddresses)
	{
		if (redirectAddresses == null)
		{
			throw new ArgumentNullException("redirectAddresses");
		}
		List<RedirectUri> list = new List<RedirectUri>();
		foreach (Uri redirectAddress in redirectAddresses)
		{
			RedirectUri redirectUri = new RedirectUri();
			redirectUri.Address = redirectAddress.ToString();
			redirectUri.AddressType = AddressType.Reply;
			RedirectUri item = redirectUri;
			list.Add(item);
		}
		return list;
	}
}
