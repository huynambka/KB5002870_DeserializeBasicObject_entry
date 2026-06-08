using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x0200101B RID: 4123
	internal sealed class SPApplicationAuthenticationManager
	{
		// Token: 0x0600A6E1 RID: 42721 RVA: 0x0043AF40 File Offset: 0x00439140
		internal static SPApplicationAuthenticationManager GetManager(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return new SPApplicationAuthenticationManager(serviceContext);
		}

		// Token: 0x0600A6E2 RID: 42722 RVA: 0x0043AF5C File Offset: 0x0043915C
		private SPApplicationAuthenticationManager(SPServiceContext serviceContext)
		{
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x170032A9 RID: 12969
		// (get) Token: 0x0600A6E3 RID: 42723 RVA: 0x0043AF8C File Offset: 0x0043918C
		internal SPApplicationDelegationTable DelegationTable
		{
			get
			{
				if (this.m_DelegationTable == null)
				{
					lock (this.m_DelegationTableLock)
					{
						if (this.m_DelegationTable == null)
						{
							this.m_DelegationTable = new SPApplicationDelegationTable(this.m_ServiceContext);
						}
					}
				}
				return this.m_DelegationTable;
			}
		}

		// Token: 0x0600A6E4 RID: 42724 RVA: 0x0043AFF0 File Offset: 0x004391F0
		internal SPApplicationPrincipal CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			return this.ApplicationPrincipalManager.CreateApplicationPrincipal(creationParameters);
		}

		// Token: 0x0600A6E5 RID: 42725 RVA: 0x0043B00C File Offset: 0x0043920C
		internal SPApplicationPrincipal LookupApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			SPApplicationPrincipal spapplicationPrincipal = this.LocalApplicationPrincipalManager.LookupApplicationPrincipal(nameIdentifier);
			if (spapplicationPrincipal == null && !(this.ApplicationPrincipalManager is SPLocalApplicationAuthenticationManager))
			{
				spapplicationPrincipal = this.ApplicationPrincipalManager.LookupApplicationPrincipal(nameIdentifier);
			}
			return spapplicationPrincipal;
		}

		// Token: 0x0600A6E6 RID: 42726 RVA: 0x0043B057 File Offset: 0x00439257
		internal void DeleteApplicationPrincipal(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			this.ApplicationPrincipalManager.DeleteApplicationPrincipal(nameIdentifier);
		}

		// Token: 0x0600A6E7 RID: 42727 RVA: 0x0043B078 File Offset: 0x00439278
		internal SPApplicationPrincipalConfiguration GetApplicationPrincipalConfiguration(string nameIdentifier)
		{
			if (string.IsNullOrEmpty(nameIdentifier))
			{
				throw new ArgumentNullException("nameIdentifier");
			}
			return this.ApplicationPrincipalManager.GetApplicationPrincipalConfiguration(nameIdentifier);
		}

		// Token: 0x0600A6E8 RID: 42728 RVA: 0x0043B099 File Offset: 0x00439299
		internal void SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration)
		{
			if (principalConfiguration == null)
			{
				throw new ArgumentNullException("principalConfiguration");
			}
			this.ApplicationPrincipalManager.SetApplicationPrincipalConfiguration(principalConfiguration);
		}

		// Token: 0x170032AA RID: 12970
		// (get) Token: 0x0600A6E9 RID: 42729 RVA: 0x0043B0B8 File Offset: 0x004392B8
		private IApplicationPrincipalManager ApplicationPrincipalManager
		{
			get
			{
				if (this.m_ApplicationPrincipalManager == null)
				{
					lock (this.m_ApplicationPrincipalManagerLock)
					{
						if (this.m_ApplicationPrincipalManager == null)
						{
							if (null != SPBECWebServiceApplicationProxy.GetServiceApplicationProxy(this.m_ServiceContext))
							{
								this.m_ApplicationPrincipalManager = new SPBECWebServiceApplicationAuthenticationManager(this.m_ServiceContext);
							}
							else if (null != SPOnlineApplicationPrincipalManagementServiceApplicationProxy.GetServiceApplicationProxy(this.m_ServiceContext))
							{
								this.m_ApplicationPrincipalManager = new SPOnlineApplicationPrincipalManager(this.m_ServiceContext);
							}
							else
							{
								this.m_ApplicationPrincipalManager = this.LocalApplicationPrincipalManager;
							}
						}
					}
				}
				return this.m_ApplicationPrincipalManager;
			}
		}

		// Token: 0x170032AB RID: 12971
		// (get) Token: 0x0600A6EA RID: 42730 RVA: 0x0043B160 File Offset: 0x00439360
		private IApplicationPrincipalManager LocalApplicationPrincipalManager
		{
			get
			{
				if (this.m_LocalApplicationPrincipalManager == null)
				{
					lock (this.m_LocalApplicationPrincipalManagerLock)
					{
						if (this.m_LocalApplicationPrincipalManager == null)
						{
							this.m_LocalApplicationPrincipalManager = new SPLocalApplicationAuthenticationManager(this.m_ServiceContext);
						}
					}
				}
				return this.m_LocalApplicationPrincipalManager;
			}
		}

		// Token: 0x04006069 RID: 24681
		private SPServiceContext m_ServiceContext;

		// Token: 0x0400606A RID: 24682
		private SPApplicationDelegationTable m_DelegationTable;

		// Token: 0x0400606B RID: 24683
		private object m_DelegationTableLock = new object();

		// Token: 0x0400606C RID: 24684
		private IApplicationPrincipalManager m_ApplicationPrincipalManager;

		// Token: 0x0400606D RID: 24685
		private object m_ApplicationPrincipalManagerLock = new object();

		// Token: 0x0400606E RID: 24686
		private IApplicationPrincipalManager m_LocalApplicationPrincipalManager;

		// Token: 0x0400606F RID: 24687
		private object m_LocalApplicationPrincipalManagerLock = new object();
	}
}
