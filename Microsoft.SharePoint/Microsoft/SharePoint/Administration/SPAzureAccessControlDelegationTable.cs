using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000387 RID: 903
	internal sealed class SPAzureAccessControlDelegationTable : SPApplicationAuthenticationManagementComponent, IApplicationDelegationTable
	{
		// Token: 0x06002AA8 RID: 10920 RVA: 0x001ED3FC File Offset: 0x001EB5FC
		internal SPAzureAccessControlDelegationTable(SPServiceContext serviceContext)
			: base(serviceContext)
		{
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x001ED408 File Offset: 0x001EB608
		SPApplicationDelegation IApplicationDelegationTable.CreateOrUpdateDelegation(SPApplicationDelegationCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			ULS.SendTraceTag(1446177U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Create Delegation - CreationParameters: [{0}]", new object[] { creationParameters.DiagnosticString });
			string text = null;
			switch (creationParameters.Consent)
			{
			case SPApplicationDelegationConsentType.None:
				text = "useExistingUserConsent";
				break;
			case SPApplicationDelegationConsentType.Administrator:
				text = "administratorConsentProvided";
				break;
			case SPApplicationDelegationConsentType.User:
				ULS.SendTraceTag(18743713U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "CreateOrUpdateDelegation: Overriding User delegation request to use Admin delegation.");
				text = "administratorConsentProvided";
				break;
			}
			SPAzureAccessControlDelegationServiceClient spazureAccessControlDelegationServiceClient = base.CreateDelegationServiceClient();
			NameValueCollection nameValueCollection = new NameValueCollection
			{
				{
					"clientId",
					creationParameters.ApplicationPrincipal.ToApplicationPrincipalName(base.ServiceContext)
				},
				{
					"nameId",
					creationParameters.UserPrincipal.NameIdentifier
				},
				{
					"identityProvider",
					creationParameters.UserPrincipal.IdentityProvider
				},
				{
					"redirectUri",
					creationParameters.RedirectAddress.ToString()
				},
				{ "consent", text }
			};
			SPAzureAccessControlDelegationServiceResponse spazureAccessControlDelegationServiceResponse = spazureAccessControlDelegationServiceClient.ExecuteOperation("CreateOrUpdateDelegation", nameValueCollection);
			if (SPAzureAccessControlDelegationServiceResponseCode.Error == spazureAccessControlDelegationServiceResponse.ResponseCode)
			{
				SPAzureAccessControlDelegationServiceError spazureAccessControlDelegationServiceError = spazureAccessControlDelegationServiceResponse.DecodeResponse<SPAzureAccessControlDelegationServiceError>();
				if (string.Equals("consent_required", spazureAccessControlDelegationServiceError.Error))
				{
					throw new SPException(SPResource.GetString("AzureAccessControlDelegationCreationRequiresConsent", new object[0]));
				}
				spazureAccessControlDelegationServiceClient.HandleUnexpectedError(spazureAccessControlDelegationServiceResponse);
			}
			SPAzureAccessControlCreateOrUpdateDelegationResponse spazureAccessControlCreateOrUpdateDelegationResponse = spazureAccessControlDelegationServiceResponse.DecodeResponse<SPAzureAccessControlCreateOrUpdateDelegationResponse>();
			ULS.SendTraceTag(1446178U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Created a delegation - AuthorizationCode: '{0}', ApplicationPrincipal: '{1}', UserPrincipal: [{2}]", new object[]
			{
				spazureAccessControlCreateOrUpdateDelegationResponse.Code,
				creationParameters.ApplicationPrincipal.ToString(),
				creationParameters.UserPrincipal.DiagnosticString
			});
			return new SPApplicationDelegation(spazureAccessControlCreateOrUpdateDelegationResponse.Code, creationParameters.UserPrincipal, creationParameters.ApplicationPrincipal, null);
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x001ED5D8 File Offset: 0x001EB7D8
		List<SPApplicationDelegation> IApplicationDelegationTable.LookupDelegations(SPApplicationDelegationLookupKey lookupKey)
		{
			if (lookupKey == null)
			{
				throw new ArgumentNullException("lookupKey");
			}
			ULS.SendTraceTag(1446179U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Lookup Delegations - LookupKey: [{0}]", new object[] { lookupKey.DiagnosticString });
			List<SPApplicationDelegation> list = new List<SPApplicationDelegation>();
			SPAzureAccessControlDelegationServiceClient spazureAccessControlDelegationServiceClient = base.CreateDelegationServiceClient();
			NameValueCollection nameValueCollection = new NameValueCollection();
			if (lookupKey.ApplicationPrincipal != null)
			{
				string text = lookupKey.ApplicationPrincipal.ToApplicationPrincipalName(base.ServiceContext);
				nameValueCollection.Add("clientId", text);
			}
			if (lookupKey.UserPrincipal != null)
			{
				string nameIdentifier = lookupKey.UserPrincipal.NameIdentifier;
				nameValueCollection.Add("nameId", nameIdentifier);
				string identityProvider = lookupKey.UserPrincipal.IdentityProvider;
				nameValueCollection.Add("identityProvider", identityProvider);
			}
			SPAzureAccessControlDelegationServiceResponse spazureAccessControlDelegationServiceResponse = spazureAccessControlDelegationServiceClient.ExecuteOperation("ReadDelegation", nameValueCollection);
			if (SPAzureAccessControlDelegationServiceResponseCode.Error == spazureAccessControlDelegationServiceResponse.ResponseCode)
			{
				spazureAccessControlDelegationServiceClient.HandleUnexpectedError(spazureAccessControlDelegationServiceResponse);
			}
			SPAzureAccessControlReadDelegationResponse spazureAccessControlReadDelegationResponse = spazureAccessControlDelegationServiceResponse.DecodeResponse<SPAzureAccessControlReadDelegationResponse>();
			foreach (SPAzureAccessControlDelegation spazureAccessControlDelegation in spazureAccessControlReadDelegationResponse.Delegation)
			{
				SPApplicationDelegationUserPrincipal spapplicationDelegationUserPrincipal = SPApplicationDelegationUserPrincipal.FromNameIdentifier(spazureAccessControlDelegation.NameId, spazureAccessControlDelegation.IdentityProvider);
				SPApplicationDelegationApplicationPrincipal spapplicationDelegationApplicationPrincipal = null;
				try
				{
					spapplicationDelegationApplicationPrincipal = SPApplicationDelegationApplicationPrincipal.CreateFromApplicationPrincipalName(spazureAccessControlDelegation.ClientId);
				}
				catch (NotSupportedException)
				{
					spapplicationDelegationApplicationPrincipal = SPApplicationDelegationApplicationPrincipal.Create(spazureAccessControlDelegation.ClientId);
				}
				list.Add(new SPApplicationDelegation(spazureAccessControlDelegation.AuthorizationCode, spapplicationDelegationUserPrincipal, spapplicationDelegationApplicationPrincipal, null));
			}
			return list;
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x001ED75C File Offset: 0x001EB95C
		void IApplicationDelegationTable.DeleteDelegation(SPApplicationDelegationLookupKey lookupKey)
		{
			if (lookupKey == null)
			{
				throw new ArgumentNullException("lookupKey");
			}
			ULS.SendTraceTag(1446208U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Delete Delegations - LookupKey: [{0}]", new object[] { lookupKey.DiagnosticString });
			if (SPApplicationDelegationLookupKeyType.LookupByApplicationAndUser != lookupKey.LookupKeyType)
			{
				throw new InvalidOperationException();
			}
			SPAzureAccessControlDelegationServiceClient spazureAccessControlDelegationServiceClient = base.CreateDelegationServiceClient();
			string text = lookupKey.ApplicationPrincipal.ToApplicationPrincipalName(base.ServiceContext);
			string nameIdentifier = lookupKey.UserPrincipal.NameIdentifier;
			string identityProvider = lookupKey.UserPrincipal.IdentityProvider;
			NameValueCollection nameValueCollection = new NameValueCollection
			{
				{ "clientId", text },
				{ "nameId", nameIdentifier },
				{ "identityProvider", identityProvider }
			};
			SPAzureAccessControlDelegationServiceResponse spazureAccessControlDelegationServiceResponse = spazureAccessControlDelegationServiceClient.ExecuteOperation("DeleteDelegation", nameValueCollection);
			if (SPAzureAccessControlDelegationServiceResponseCode.Error == spazureAccessControlDelegationServiceResponse.ResponseCode)
			{
				spazureAccessControlDelegationServiceClient.HandleUnexpectedError(spazureAccessControlDelegationServiceResponse);
			}
		}
	}
}
