using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlDelegationTable : SPApplicationAuthenticationManagementComponent, IApplicationDelegationTable
{
	internal SPAzureAccessControlDelegationTable(SPServiceContext serviceContext)
		: base(serviceContext)
	{
	}

	SPApplicationDelegation IApplicationDelegationTable.CreateOrUpdateDelegation(SPApplicationDelegationCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		ULS.SendTraceTag(1446177u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Create Delegation - CreationParameters: [{0}]", creationParameters.DiagnosticString);
		string value = null;
		switch (creationParameters.Consent)
		{
		case SPApplicationDelegationConsentType.None:
			value = "useExistingUserConsent";
			break;
		case SPApplicationDelegationConsentType.User:
			value = "userConsentProvided";
			ULS.SendTraceTag(18743713u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "CreateOrUpdateDelegation: Overriding User delegation request to use Admin delegation.");
			value = "administratorConsentProvided";
			break;
		case SPApplicationDelegationConsentType.Administrator:
			value = "administratorConsentProvided";
			break;
		}
		SPAzureAccessControlDelegationServiceClient sPAzureAccessControlDelegationServiceClient = CreateDelegationServiceClient();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("clientId", creationParameters.ApplicationPrincipal.ToApplicationPrincipalName(base.ServiceContext));
		nameValueCollection.Add("nameId", creationParameters.UserPrincipal.NameIdentifier);
		nameValueCollection.Add("identityProvider", creationParameters.UserPrincipal.IdentityProvider);
		nameValueCollection.Add("redirectUri", creationParameters.RedirectAddress.ToString());
		nameValueCollection.Add("consent", value);
		NameValueCollection inputParameters = nameValueCollection;
		SPAzureAccessControlDelegationServiceResponse sPAzureAccessControlDelegationServiceResponse = sPAzureAccessControlDelegationServiceClient.ExecuteOperation("CreateOrUpdateDelegation", inputParameters);
		if (SPAzureAccessControlDelegationServiceResponseCode.Error == sPAzureAccessControlDelegationServiceResponse.ResponseCode)
		{
			SPAzureAccessControlDelegationServiceError sPAzureAccessControlDelegationServiceError = sPAzureAccessControlDelegationServiceResponse.DecodeResponse<SPAzureAccessControlDelegationServiceError>();
			if (string.Equals("consent_required", sPAzureAccessControlDelegationServiceError.Error))
			{
				throw new SPException(SPResource.GetString("AzureAccessControlDelegationCreationRequiresConsent"));
			}
			sPAzureAccessControlDelegationServiceClient.HandleUnexpectedError(sPAzureAccessControlDelegationServiceResponse);
		}
		SPAzureAccessControlCreateOrUpdateDelegationResponse sPAzureAccessControlCreateOrUpdateDelegationResponse = sPAzureAccessControlDelegationServiceResponse.DecodeResponse<SPAzureAccessControlCreateOrUpdateDelegationResponse>();
		ULS.SendTraceTag(1446178u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created a delegation - AuthorizationCode: '{0}', ApplicationPrincipal: '{1}', UserPrincipal: [{2}]", sPAzureAccessControlCreateOrUpdateDelegationResponse.Code, creationParameters.ApplicationPrincipal.ToString(), creationParameters.UserPrincipal.DiagnosticString);
		return new SPApplicationDelegation(sPAzureAccessControlCreateOrUpdateDelegationResponse.Code, creationParameters.UserPrincipal, creationParameters.ApplicationPrincipal, null);
	}

	List<SPApplicationDelegation> IApplicationDelegationTable.LookupDelegations(SPApplicationDelegationLookupKey lookupKey)
	{
		if (lookupKey == null)
		{
			throw new ArgumentNullException("lookupKey");
		}
		ULS.SendTraceTag(1446179u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Lookup Delegations - LookupKey: [{0}]", lookupKey.DiagnosticString);
		List<SPApplicationDelegation> list = new List<SPApplicationDelegation>();
		SPAzureAccessControlDelegationServiceClient sPAzureAccessControlDelegationServiceClient = CreateDelegationServiceClient();
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (lookupKey.ApplicationPrincipal != null)
		{
			string value = lookupKey.ApplicationPrincipal.ToApplicationPrincipalName(base.ServiceContext);
			nameValueCollection.Add("clientId", value);
		}
		if (lookupKey.UserPrincipal != null)
		{
			string nameIdentifier = lookupKey.UserPrincipal.NameIdentifier;
			nameValueCollection.Add("nameId", nameIdentifier);
			string identityProvider = lookupKey.UserPrincipal.IdentityProvider;
			nameValueCollection.Add("identityProvider", identityProvider);
		}
		SPAzureAccessControlDelegationServiceResponse sPAzureAccessControlDelegationServiceResponse = sPAzureAccessControlDelegationServiceClient.ExecuteOperation("ReadDelegation", nameValueCollection);
		if (SPAzureAccessControlDelegationServiceResponseCode.Error == sPAzureAccessControlDelegationServiceResponse.ResponseCode)
		{
			sPAzureAccessControlDelegationServiceClient.HandleUnexpectedError(sPAzureAccessControlDelegationServiceResponse);
		}
		SPAzureAccessControlReadDelegationResponse sPAzureAccessControlReadDelegationResponse = sPAzureAccessControlDelegationServiceResponse.DecodeResponse<SPAzureAccessControlReadDelegationResponse>();
		foreach (SPAzureAccessControlDelegation item in sPAzureAccessControlReadDelegationResponse.Delegation)
		{
			SPApplicationDelegationUserPrincipal userPrincipal = SPApplicationDelegationUserPrincipal.FromNameIdentifier(item.NameId, item.IdentityProvider);
			SPApplicationDelegationApplicationPrincipal sPApplicationDelegationApplicationPrincipal = null;
			try
			{
				sPApplicationDelegationApplicationPrincipal = SPApplicationDelegationApplicationPrincipal.CreateFromApplicationPrincipalName(item.ClientId);
			}
			catch (NotSupportedException)
			{
				sPApplicationDelegationApplicationPrincipal = SPApplicationDelegationApplicationPrincipal.Create(item.ClientId);
			}
			list.Add(new SPApplicationDelegation(item.AuthorizationCode, userPrincipal, sPApplicationDelegationApplicationPrincipal, null));
		}
		return list;
	}

	void IApplicationDelegationTable.DeleteDelegation(SPApplicationDelegationLookupKey lookupKey)
	{
		if (lookupKey == null)
		{
			throw new ArgumentNullException("lookupKey");
		}
		ULS.SendTraceTag(1446208u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Delete Delegations - LookupKey: [{0}]", lookupKey.DiagnosticString);
		if (SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser != lookupKey.LookupKeyType)
		{
			throw new InvalidOperationException();
		}
		SPAzureAccessControlDelegationServiceClient sPAzureAccessControlDelegationServiceClient = CreateDelegationServiceClient();
		string value = lookupKey.ApplicationPrincipal.ToApplicationPrincipalName(base.ServiceContext);
		string nameIdentifier = lookupKey.UserPrincipal.NameIdentifier;
		string identityProvider = lookupKey.UserPrincipal.IdentityProvider;
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("clientId", value);
		nameValueCollection.Add("nameId", nameIdentifier);
		nameValueCollection.Add("identityProvider", identityProvider);
		NameValueCollection inputParameters = nameValueCollection;
		SPAzureAccessControlDelegationServiceResponse sPAzureAccessControlDelegationServiceResponse = sPAzureAccessControlDelegationServiceClient.ExecuteOperation("DeleteDelegation", inputParameters);
		if (SPAzureAccessControlDelegationServiceResponseCode.Error == sPAzureAccessControlDelegationServiceResponse.ResponseCode)
		{
			sPAzureAccessControlDelegationServiceClient.HandleUnexpectedError(sPAzureAccessControlDelegationServiceResponse);
		}
	}
}
