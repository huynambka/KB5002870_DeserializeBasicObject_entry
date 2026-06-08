using System;
using System.Collections.Generic;
using Microsoft.Online.Administration;
using Microsoft.Online.Administration.WebService;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003B6 RID: 950
	internal sealed class SPBECWebServiceApplicationAuthenticationManager : SPApplicationAuthenticationManagementComponent, IApplicationPrincipalManager, IApplicationPrincipalCredentialsManager
	{
		// Token: 0x06002D58 RID: 11608 RVA: 0x001F28EF File Offset: 0x001F0AEF
		internal SPBECWebServiceApplicationAuthenticationManager(SPServiceContext serviceContext)
			: base(serviceContext)
		{
			this.m_OperationContext = new SPBECWebServiceOperationContext();
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x001F2920 File Offset: 0x001F0B20
		SPApplicationPrincipal IApplicationPrincipalManager.CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			ULS.SendTraceTag(20017347U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPBECWebServiceApplicationAuthenticationManager creating application principal");
			Guid guid = this.ApplicationIdentifierToPrincipalIdentifier(creationParameters.ApplicationIdentifier);
			AddServicePrincipalRequest request = new AddServicePrincipalRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				AppPrincipalId = new Guid?(guid),
				AccountEnabled = new bool?(true),
				DisplayName = creationParameters.DisplayName,
				TrustedForDelegation = new bool?(creationParameters.TrustedForDelegation)
			};
			List<string> list = new List<string>();
			List<string> list2 = this.BuildServicePrincipalNames(creationParameters.ApplicationIdentifier, creationParameters.ApplicationEndpointAuthorities, list);
			request.ServicePrincipalNames = list2.ToArray();
			List<RedirectUri> list3 = this.BuildRedirectUris(creationParameters.RedirectAddresses);
			request.Addresses = list3.ToArray();
			SPApplicationPrincipalCredential applicationPrincipalCredential = creationParameters.ApplicationPrincipalCredential;
			if (applicationPrincipalCredential.CredentialType == SPApplicationPrincipalCredentialType.KeyGroupIdentifier)
			{
				ServicePrincipalCredential servicePrincipalCredential = new ServicePrincipalCredential
				{
					KeyGroupId = new Guid?(creationParameters.ApplicationPrincipalCredential.AsKeyGroupIdentifier()),
					Type = ServicePrincipalCredentialType.Asymmetric,
					Usage = new ServicePrincipalCredentialUsage?(ServicePrincipalCredentialUsage.Verify)
				};
				request.Credentials = new ServicePrincipalCredential[] { servicePrincipalCredential };
			}
			else if (applicationPrincipalCredential.CredentialType == SPApplicationPrincipalCredentialType.Symmetric)
			{
				ServicePrincipalCredential[] array = this.PrepareSymmetricKeyCredentials(applicationPrincipalCredential);
				request.Credentials = array;
			}
			AddServicePrincipalResponse response = null;
			this.BECWebServiceApplicationProxy.ExecuteOperation("CreateApplicationPrincipal", this.OperationContext, delegate(IBecWebService channel)
			{
				response = channel.AddServicePrincipal(request);
			});
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(creationParameters.ApplicationIdentifier, null, base.HomeRealm);
			string text = spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationRealm);
			ULS.SendTraceTag(20017348U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "AddServicePrincipal returned, nameIdentifier: {0}", new object[] { text });
			return new SPApplicationPrincipal(text, creationParameters.DisplayName, creationParameters.TrustedForDelegation, creationParameters.ApplicationEndpointAuthorities, list, creationParameters.RedirectAddresses);
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x001F2B24 File Offset: 0x001F0D24
		SPApplicationPrincipal IApplicationPrincipalManager.LookupApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipal spapplicationPrincipal = null;
			ServicePrincipal servicePrincipal = this.LookupServicePrincipal(nameIdentifier);
			if (servicePrincipal != null)
			{
				spapplicationPrincipal = this.ServicePrincipalToApplicationPrincipal(nameIdentifier, servicePrincipal);
			}
			return spapplicationPrincipal;
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x001F2B78 File Offset: 0x001F0D78
		private ServicePrincipal LookupServicePrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = null;
			try
			{
				spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(2185348U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The format of the input name identifier '{0}' is not valid.  The principal will not be looked up.", new object[] { nameIdentifier });
				return null;
			}
			string applicationIdentifier = spapplicationPrincipalName.ApplicationIdentifier;
			if (!this.IsLocalPrincipal(spapplicationPrincipalName))
			{
				ULS.SendTraceTag(2131347U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm principal lookup.  Skipping.", new object[] { nameIdentifier });
				return null;
			}
			Guid empty = Guid.Empty;
			if (!Guid.TryParse(applicationIdentifier, out empty))
			{
				throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue", new object[0]));
			}
			ServicePrincipal servicePrincipal = null;
			GetServicePrincipalByAppPrincipalIdRequest request = new GetServicePrincipalByAppPrincipalIdRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				AppPrincipalId = empty
			};
			GetServicePrincipalByAppPrincipalIdResponse response = null;
			try
			{
				this.BECWebServiceApplicationProxy.ExecuteOperation("LookupApplicationPrincipal", this.OperationContext, delegate(IBecWebService channel)
				{
					response = channel.GetServicePrincipalByAppPrincipalId(request);
				});
				servicePrincipal = response.ReturnValue;
			}
			catch (SPPrincipalManagementException ex)
			{
				if (SPPrincipalManagementExceptionDetail.PrincipalNotFound != ex.Detail)
				{
					throw;
				}
				ULS.SendTraceTag(1865238U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "App principal with name '{0}' does not exist in tenant '{1}'. Exception details: {2}", new object[]
				{
					applicationIdentifier,
					this.TenantIdentifier.ToString(),
					(ex.InnerException != null) ? ex.InnerException.ToString() : ex.ToString()
				});
			}
			return servicePrincipal;
		}

		// Token: 0x06002D5C RID: 11612 RVA: 0x001F2D54 File Offset: 0x001F0F54
		void IApplicationPrincipalManager.DeleteApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
			string applicationIdentifier = spapplicationPrincipalName.ApplicationIdentifier;
			if (!this.IsLocalPrincipal(spapplicationPrincipalName))
			{
				throw new ArgumentException("Principal cannot be deleted.");
			}
			Guid empty = Guid.Empty;
			if (!Guid.TryParse(applicationIdentifier, out empty))
			{
				throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue", new object[0]));
			}
			RemoveServicePrincipalByAppPrincipalIdRequest request = new RemoveServicePrincipalByAppPrincipalIdRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				AppPrincipalId = empty
			};
			this.BECWebServiceApplicationProxy.ExecuteOperation("DeleteApplicationPrincipal", this.OperationContext, delegate(IBecWebService channel)
			{
				channel.RemoveServicePrincipalByAppPrincipalId(request);
			});
		}

		// Token: 0x06002D5D RID: 11613 RVA: 0x001F2E10 File Offset: 0x001F1010
		SPApplicationPrincipalConfiguration IApplicationPrincipalManager.GetApplicationPrincipalConfiguration(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			ServicePrincipal servicePrincipal = this.LookupServicePrincipal(nameIdentifier);
			if (servicePrincipal == null)
			{
				throw new InvalidOperationException("The specified principal could not be found.");
			}
			SPApplicationPrincipal spapplicationPrincipal = this.ServicePrincipalToApplicationPrincipal(nameIdentifier, servicePrincipal);
			return new SPApplicationPrincipalConfiguration(nameIdentifier, spapplicationPrincipal.ApplicationEndpointAuthorities, spapplicationPrincipal.ApplicationPrincipalNames, spapplicationPrincipal.RedirectAddresses);
		}

		// Token: 0x06002D5E RID: 11614 RVA: 0x001F2E80 File Offset: 0x001F1080
		void IApplicationPrincipalManager.SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
		{
			if (principalConfiguration == null)
			{
				throw new ArgumentNullException("principalConfiguration");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, principalConfiguration.NameIdentifier);
			if (!this.IsLocalPrincipal(spapplicationPrincipalName))
			{
				ULS.SendTraceTag(2167264U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", new object[] { principalConfiguration.NameIdentifier });
				throw new ArgumentException("The principal specified cannot be managed.");
			}
			Guid empty = Guid.Empty;
			if (!Guid.TryParse(spapplicationPrincipalName.ApplicationIdentifier, out empty))
			{
				throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue", new object[0]));
			}
			List<string> list = this.BuildServicePrincipalNames(spapplicationPrincipalName.ApplicationIdentifier, principalConfiguration.ApplicationEndpointAuthorities, principalConfiguration.ApplicationPrincipalNames);
			List<RedirectUri> list2 = this.BuildRedirectUris(principalConfiguration.RedirectAddresses);
			ServicePrincipal servicePrincipal = new ServicePrincipal
			{
				AppPrincipalId = new Guid?(empty),
				ServicePrincipalNames = list.ToArray(),
				Addresses = list2.ToArray()
			};
			SetServicePrincipalRequest request = new SetServicePrincipalRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				ServicePrincipal = servicePrincipal
			};
			this.BECWebServiceApplicationProxy.ExecuteOperation("SetApplicationPrincipalConfiguration", this.OperationContext, delegate(IBecWebService channel)
			{
				channel.SetServicePrincipal(request);
			});
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x001F2FD8 File Offset: 0x001F11D8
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
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
			string applicationIdentifier = spapplicationPrincipalName.ApplicationIdentifier;
			if (!this.IsLocalPrincipal(spapplicationPrincipalName))
			{
				ULS.SendTraceTag(2131348U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", new object[] { nameIdentifier });
				throw new ArgumentException("The principal specified cannot be managed.");
			}
			Guid guid = this.ApplicationIdentifierToPrincipalIdentifier(applicationIdentifier);
			ServicePrincipalCredential[] array = this.PrepareSymmetricKeyCredentials(credential);
			AddServicePrincipalCredentialsByAppPrincipalIdRequest request = new AddServicePrincipalCredentialsByAppPrincipalIdRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				AppPrincipalId = guid,
				Credentials = array
			};
			this.BECWebServiceApplicationProxy.ExecuteOperation("AddApplicationPrincipalCredential", this.OperationContext, delegate(IBecWebService channel)
			{
				channel.AddServicePrincipalCredentialsByAppPrincipalId(request);
			});
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x001F30D8 File Offset: 0x001F12D8
		IEnumerable<SPApplicationPrincipalCredentialReference> IApplicationPrincipalCredentialsManager.GetApplicationPrincipalCredentials(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, nameIdentifier);
			string applicationIdentifier = spapplicationPrincipalName.ApplicationIdentifier;
			if (!this.IsLocalPrincipal(spapplicationPrincipalName))
			{
				ULS.SendTraceTag(2131349U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", new object[] { nameIdentifier });
				throw new ArgumentException("The principal specified cannot be managed.");
			}
			Guid guid = this.ApplicationIdentifierToPrincipalIdentifier(applicationIdentifier);
			ListServicePrincipalCredentialsByAppPrincipalIdRequest request = new ListServicePrincipalCredentialsByAppPrincipalIdRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				AppPrincipalId = guid
			};
			ListServicePrincipalCredentialsByAppPrincipalIdResponse response = null;
			this.BECWebServiceApplicationProxy.ExecuteOperation("GetApplicationPrincipalCredentials", this.OperationContext, delegate(IBecWebService channel)
			{
				response = channel.ListServicePrincipalCredentialsByAppPrincipalId(request);
			});
			IEnumerable<SPApplicationPrincipalCredentialReference> enumerable = null;
			ServicePrincipalCredential[] returnValue = response.ReturnValue;
			if (returnValue != null)
			{
				enumerable = this.TranslateServicePrincipalCredentials(nameIdentifier, returnValue);
			}
			return enumerable;
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x001F31DC File Offset: 0x001F13DC
		void IApplicationPrincipalCredentialsManager.DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference)
		{
			if (credentialReference == null)
			{
				throw new ArgumentNullException("credentialReference");
			}
			SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationRealm, credentialReference.NameIdentifier);
			string applicationIdentifier = spapplicationPrincipalName.ApplicationIdentifier;
			if (!this.IsLocalPrincipal(spapplicationPrincipalName))
			{
				ULS.SendTraceTag(2131350U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The name identifier '{0}' does not represent a principal in the current realm.  The BEC web service does not support cross-realm credential management.", new object[] { credentialReference.NameIdentifier });
				throw new ArgumentException("The principal specified cannot be managed.");
			}
			Guid guid = this.ApplicationIdentifierToPrincipalIdentifier(applicationIdentifier);
			Guid[] array = new Guid[] { credentialReference.ID };
			RemoveServicePrincipalCredentialsByAppPrincipalIdRequest request = new RemoveServicePrincipalCredentialsByAppPrincipalIdRequest
			{
				TenantId = new Guid?(this.TenantIdentifier),
				AppPrincipalId = guid,
				KeyIds = array
			};
			this.BECWebServiceApplicationProxy.ExecuteOperation("DeleteApplicationPrincipalCredential", this.OperationContext, delegate(IBecWebService channel)
			{
				channel.RemoveServicePrincipalCredentialsByAppPrincipalId(request);
			});
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x001F32CB File Offset: 0x001F14CB
		private SPBECWebServiceOperationContext OperationContext
		{
			get
			{
				return this.m_OperationContext;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x001F32D4 File Offset: 0x001F14D4
		private Guid TenantIdentifier
		{
			get
			{
				if (Guid.Empty == this.m_TenantIdentifier && !Guid.TryParse(base.HomeRealm, out this.m_TenantIdentifier))
				{
					throw new InvalidOperationException(SPResource.GetString("BECWebServiceRealmMustBeAValidGuid", new object[0]));
				}
				return this.m_TenantIdentifier;
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x001F3324 File Offset: 0x001F1524
		private SPBECWebServiceApplicationProxy BECWebServiceApplicationProxy
		{
			get
			{
				if (null == this.m_BECWebServiceApplicationProxy)
				{
					this.m_BECWebServiceApplicationProxy = SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(base.ServiceContext);
				}
				if (null == this.m_BECWebServiceApplicationProxy)
				{
					ULS.SendTraceTag(1855585U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Unexpected, "A BEC web service application proxy is required to complete this action.");
					throw new InvalidOperationException();
				}
				return this.m_BECWebServiceApplicationProxy;
			}
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x001F3380 File Offset: 0x001F1580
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
			foreach (string text in servicePrincipal.ServicePrincipalNames)
			{
				try
				{
					SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromString(SPApplicationPrincipalNameType.ApplicationHost, text);
					list.Add(spapplicationPrincipalName.EndpointHostname);
				}
				catch (NotSupportedException)
				{
					ULS.SendTraceTag(2412766U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Verbose, "The service principal name '{0}' for principal '{1}' is not fully qualified.  This SPN will be stored as an application principal name instead of an application endpoint authority.", new object[] { text, nameIdentifier });
					list2.Add(text);
				}
			}
			List<Uri> list3 = new List<Uri>();
			foreach (RedirectUri redirectUri in servicePrincipal.Addresses)
			{
				if (redirectUri.AddressType == AddressType.Reply)
				{
					Uri uri = new Uri(redirectUri.Address);
					list3.Add(uri);
				}
			}
			bool flag = false;
			if (servicePrincipal.TrustedForDelegation != null)
			{
				flag = servicePrincipal.TrustedForDelegation.Value;
			}
			return new SPApplicationPrincipal(nameIdentifier, servicePrincipal.DisplayName, flag, list, list2, list3);
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x001F34B8 File Offset: 0x001F16B8
		private ServicePrincipalCredential[] PrepareSymmetricKeyCredentials(SPApplicationPrincipalCredential principalCredential)
		{
			if (principalCredential == null)
			{
				throw new ArgumentNullException("principalCredential");
			}
			ServicePrincipalCredential servicePrincipalCredential = new ServicePrincipalCredential
			{
				Type = ServicePrincipalCredentialType.Symmetric,
				StartDate = new DateTime?(principalCredential.NotBefore),
				EndDate = new DateTime?(principalCredential.NotAfter),
				Usage = new ServicePrincipalCredentialUsage?(ServicePrincipalCredentialUsage.Sign),
				Value = SPSecureString.ToString(principalCredential.AsSymmetricKey())
			};
			ServicePrincipalCredential servicePrincipalCredential2 = new ServicePrincipalCredential
			{
				Type = ServicePrincipalCredentialType.Symmetric,
				StartDate = new DateTime?(principalCredential.NotBefore),
				EndDate = new DateTime?(principalCredential.NotAfter),
				Usage = new ServicePrincipalCredentialUsage?(ServicePrincipalCredentialUsage.Verify),
				Value = SPSecureString.ToString(principalCredential.AsSymmetricKey())
			};
			ServicePrincipalCredential servicePrincipalCredential3 = new ServicePrincipalCredential
			{
				Type = ServicePrincipalCredentialType.Password,
				StartDate = new DateTime?(principalCredential.NotBefore),
				EndDate = new DateTime?(principalCredential.NotAfter),
				Usage = new ServicePrincipalCredentialUsage?(ServicePrincipalCredentialUsage.Verify),
				Value = SPSecureString.ToString(principalCredential.AsSymmetricKey())
			};
			return new ServicePrincipalCredential[] { servicePrincipalCredential, servicePrincipalCredential2, servicePrincipalCredential3 };
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x001F35F0 File Offset: 0x001F17F0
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
				if (servicePrincipalCredential.KeyId == null)
				{
					throw new InvalidOperationException(SPResource.GetString("BECWebServiceInvalidCredentialID", new object[0]));
				}
				if (servicePrincipalCredential.StartDate == null)
				{
					throw new InvalidOperationException(SPResource.GetString("BECWebServiceInvalidCredentialStartDate", new object[0]));
				}
				if (servicePrincipalCredential.EndDate == null)
				{
					throw new InvalidOperationException(SPResource.GetString("BECWebServiceInvalidCredentialEndDate", new object[0]));
				}
				SPApplicationPrincipalCredentialReference spapplicationPrincipalCredentialReference = new SPApplicationPrincipalCredentialReference(nameIdentifier, servicePrincipalCredential.KeyId.Value, servicePrincipalCredential.StartDate.Value, servicePrincipalCredential.EndDate.Value);
				list.Add(spapplicationPrincipalCredentialReference);
			}
			return list;
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x001F36F8 File Offset: 0x001F18F8
		private Guid ApplicationIdentifierToPrincipalIdentifier(string applicationIdentifier)
		{
			if (string.IsNullOrEmpty(applicationIdentifier))
			{
				throw new ArgumentNullException("applicationIdentifier");
			}
			Guid empty = Guid.Empty;
			if (!Guid.TryParse(applicationIdentifier, out empty))
			{
				throw new ArgumentException(SPResource.GetString("InvalidApplicationIdentifierValue", new object[0]));
			}
			return empty;
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x001F3740 File Offset: 0x001F1940
		private bool IsLocalPrincipal(SPApplicationPrincipalName applicationPrincipalName)
		{
			if (applicationPrincipalName == null)
			{
				throw new ArgumentNullException("applicationPrincipalName");
			}
			bool flag = false;
			if (string.Equals(base.HomeRealm, applicationPrincipalName.Realm, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x001F3774 File Offset: 0x001F1974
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
			foreach (string text in applicationEndpointAuthorities)
			{
				SPApplicationPrincipalName spapplicationPrincipalName = SPApplicationPrincipalName.CreateFromComponents(applicationIdentifier, text, base.HomeRealm);
				list.Add(spapplicationPrincipalName.ToString(SPApplicationPrincipalNameType.ApplicationHost));
			}
			list.AddRange(applicationPrincipalNames);
			return list;
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x001F3814 File Offset: 0x001F1A14
		private List<RedirectUri> BuildRedirectUris(List<Uri> redirectAddresses)
		{
			if (redirectAddresses == null)
			{
				throw new ArgumentNullException("redirectAddresses");
			}
			List<RedirectUri> list = new List<RedirectUri>();
			foreach (Uri uri in redirectAddresses)
			{
				RedirectUri redirectUri = new RedirectUri
				{
					Address = uri.ToString(),
					AddressType = AddressType.Reply
				};
				list.Add(redirectUri);
			}
			return list;
		}

		// Token: 0x040020CC RID: 8396
		private Guid m_TenantIdentifier;

		// Token: 0x040020CD RID: 8397
		private SPBECWebServiceApplicationProxy m_BECWebServiceApplicationProxy;

		// Token: 0x040020CE RID: 8398
		private SPBECWebServiceOperationContext m_OperationContext;
	}
}
