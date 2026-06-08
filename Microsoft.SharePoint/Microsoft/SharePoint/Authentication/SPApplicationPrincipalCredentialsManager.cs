using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001029 RID: 4137
	internal sealed class SPApplicationPrincipalCredentialsManager
	{
		// Token: 0x0600A731 RID: 42801 RVA: 0x0043BBA6 File Offset: 0x00439DA6
		internal static SPApplicationPrincipalCredentialsManager GetManager(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return new SPApplicationPrincipalCredentialsManager(serviceContext);
		}

		// Token: 0x0600A732 RID: 42802 RVA: 0x0043BBC2 File Offset: 0x00439DC2
		private SPApplicationPrincipalCredentialsManager(SPServiceContext serviceContext)
		{
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x0600A733 RID: 42803 RVA: 0x0043BBDC File Offset: 0x00439DDC
		internal void AddApplicationPrincipalCredential(string nameIdentifier, SPApplicationPrincipalCredential credential)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			if (credential == null)
			{
				throw new ArgumentNullException("credential");
			}
			this.CredentialsManager.AddApplicationPrincipalCredential(nameIdentifier, credential);
		}

		// Token: 0x0600A734 RID: 42804 RVA: 0x0043BC0C File Offset: 0x00439E0C
		internal IEnumerable<SPApplicationPrincipalCredentialReference> GetApplicationPrincipalCredentials(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			return this.CredentialsManager.GetApplicationPrincipalCredentials(nameIdentifier);
		}

		// Token: 0x0600A735 RID: 42805 RVA: 0x0043BC2D File Offset: 0x00439E2D
		internal void DeleteApplicationPrincipalCredential(SPApplicationPrincipalCredentialReference credentialReference)
		{
			if (credentialReference == null)
			{
				throw new ArgumentNullException("credentialReference");
			}
			this.CredentialsManager.DeleteApplicationPrincipalCredential(credentialReference);
		}

		// Token: 0x170032D1 RID: 13009
		// (get) Token: 0x0600A736 RID: 42806 RVA: 0x0043BC4C File Offset: 0x00439E4C
		private IApplicationPrincipalCredentialsManager CredentialsManager
		{
			get
			{
				if (this.m_ApplicationPrincipalCredentialsManager == null)
				{
					lock (this.m_ApplicationPrincipalCredentialsManagerLock)
					{
						if (this.m_ApplicationPrincipalCredentialsManager == null)
						{
							if (null != SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(this.m_ServiceContext))
							{
								this.m_ApplicationPrincipalCredentialsManager = new SPBECWebServiceApplicationAuthenticationManager(this.m_ServiceContext);
							}
							else
							{
								if (!(null != SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(this.m_ServiceContext)))
								{
									throw new NotSupportedException(SPResource.GetString("BECWebServiceNotConfigured", new object[0]));
								}
								this.m_ApplicationPrincipalCredentialsManager = new SPOnlineApplicationPrincipalManager(this.m_ServiceContext);
							}
						}
					}
				}
				return this.m_ApplicationPrincipalCredentialsManager;
			}
		}

		// Token: 0x040060A0 RID: 24736
		private SPServiceContext m_ServiceContext;

		// Token: 0x040060A1 RID: 24737
		private IApplicationPrincipalCredentialsManager m_ApplicationPrincipalCredentialsManager;

		// Token: 0x040060A2 RID: 24738
		private object m_ApplicationPrincipalCredentialsManagerLock = new object();
	}
}
