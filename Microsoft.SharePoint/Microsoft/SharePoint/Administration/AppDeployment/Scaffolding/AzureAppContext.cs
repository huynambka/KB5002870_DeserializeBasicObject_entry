using System;
using System.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding
{
	// Token: 0x02000D1F RID: 3359
	internal class AzureAppContext
	{
		// Token: 0x06008F77 RID: 36727 RVA: 0x003E44F1 File Offset: 0x003E26F1
		public AzureAppContext()
		{
			this.account = new AzureAccount();
			this.storage = new AzureStorageAccount();
			this.sqlaccount = new SqlAzureAccount();
			this.hostedServicePrefix = new HostedServicePrefix();
		}

		// Token: 0x06008F78 RID: 36728 RVA: 0x003E4525 File Offset: 0x003E2725
		public bool IsAzureAccountAvailable()
		{
			return !string.IsNullOrWhiteSpace(this.account.SubscriptionId);
		}

		// Token: 0x17002AFB RID: 11003
		// (get) Token: 0x06008F79 RID: 36729 RVA: 0x003E453C File Offset: 0x003E273C
		public string SubscriptionId
		{
			get
			{
				return this.account.SubscriptionId;
			}
		}

		// Token: 0x17002AFC RID: 11004
		// (get) Token: 0x06008F7A RID: 36730 RVA: 0x003E4549 File Offset: 0x003E2749
		public X509Certificate2 ManagementApiCert
		{
			get
			{
				return this.account.ManagementApiCert;
			}
		}

		// Token: 0x17002AFD RID: 11005
		// (get) Token: 0x06008F7B RID: 36731 RVA: 0x003E4556 File Offset: 0x003E2756
		public string CommonStorageAccountName
		{
			get
			{
				return this.storage.AccountName;
			}
		}

		// Token: 0x17002AFE RID: 11006
		// (get) Token: 0x06008F7C RID: 36732 RVA: 0x003E4563 File Offset: 0x003E2763
		public string CommonStorageAccountKey
		{
			get
			{
				return this.storage.Key;
			}
		}

		// Token: 0x17002AFF RID: 11007
		// (get) Token: 0x06008F7D RID: 36733 RVA: 0x003E4570 File Offset: 0x003E2770
		public string SqlAzureMasterDbAdminName
		{
			get
			{
				return this.sqlaccount.AdminName;
			}
		}

		// Token: 0x17002B00 RID: 11008
		// (get) Token: 0x06008F7E RID: 36734 RVA: 0x003E457D File Offset: 0x003E277D
		public SecureString SqlAzureMasterDbAdminPassword
		{
			get
			{
				return this.sqlaccount.Password;
			}
		}

		// Token: 0x17002B01 RID: 11009
		// (get) Token: 0x06008F7F RID: 36735 RVA: 0x003E458A File Offset: 0x003E278A
		public string SqlAzureServerName
		{
			get
			{
				return this.sqlaccount.ServerName;
			}
		}

		// Token: 0x17002B02 RID: 11010
		// (get) Token: 0x06008F80 RID: 36736 RVA: 0x003E4597 File Offset: 0x003E2797
		public string HostedServicePrefix
		{
			get
			{
				return this.hostedServicePrefix.Name;
			}
		}

		// Token: 0x17002B03 RID: 11011
		// (get) Token: 0x06008F81 RID: 36737 RVA: 0x003E45A4 File Offset: 0x003E27A4
		public string AzureServiceEndPoint
		{
			get
			{
				return this.hostedServicePrefix.EndPoint;
			}
		}

		// Token: 0x0400502F RID: 20527
		private AzureAccount account;

		// Token: 0x04005030 RID: 20528
		private AzureStorageAccount storage;

		// Token: 0x04005031 RID: 20529
		private SqlAzureAccount sqlaccount;

		// Token: 0x04005032 RID: 20530
		private HostedServicePrefix hostedServicePrefix;
	}
}
