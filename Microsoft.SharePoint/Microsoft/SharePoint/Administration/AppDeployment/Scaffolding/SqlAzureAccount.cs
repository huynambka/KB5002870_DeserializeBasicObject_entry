using System;
using System.Security;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding
{
	// Token: 0x02000D22 RID: 3362
	internal class SqlAzureAccount
	{
		// Token: 0x17002B08 RID: 11016
		// (get) Token: 0x06008F8E RID: 36750 RVA: 0x003E516C File Offset: 0x003E336C
		public string AdminName
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.adminName;
			}
		}

		// Token: 0x17002B09 RID: 11017
		// (get) Token: 0x06008F8F RID: 36751 RVA: 0x003E5182 File Offset: 0x003E3382
		public SecureString Password
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.password;
			}
		}

		// Token: 0x17002B0A RID: 11018
		// (get) Token: 0x06008F90 RID: 36752 RVA: 0x003E5198 File Offset: 0x003E3398
		public string ServerName
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.serverName;
			}
		}

		// Token: 0x06008F91 RID: 36753 RVA: 0x003E51B0 File Offset: 0x003E33B0
		private void Init()
		{
			ISecureStoreProvider secureStoreProvider = AzureAccount.CreateSecureStoreProvider(SqlAzureAccount.sssProvider);
			try
			{
				using (SecureStoreCredentialCollection credentials = secureStoreProvider.GetCredentials("__SqlAzureMasterDb__"))
				{
					if (credentials != null)
					{
						foreach (ISecureStoreCredential secureStoreCredential in credentials)
						{
							if (secureStoreCredential != null)
							{
								switch (secureStoreCredential.CredentialType)
								{
								case SecureStoreCredentialType.UserName:
									if (this.adminName == null)
									{
										this.adminName = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
									}
									break;
								case SecureStoreCredentialType.Password:
									if (this.password == null)
									{
										this.password = secureStoreCredential.Credential.Copy();
									}
									break;
								case SecureStoreCredentialType.Generic:
									if (this.serverName == null)
									{
										this.serverName = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
									}
									break;
								}
							}
						}
					}
				}
			}
			catch (SecureStoreTargetApplicationNotFoundException ex)
			{
				ULS.SendTraceTag(1835232052U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SqlAzureAccount - Unable to get the SQL Azure account information for the tenant (target app name={0}.  Exception: {1}).", new object[]
				{
					"__SqlAzureMasterDb__",
					ex.ToString()
				});
			}
			catch (SecureStoreCredentialsNotFoundException ex2)
			{
				ULS.SendTraceTag(1835232053U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SqlAzureAccount - Unable to get the SQL Azure account information for the tenant (target app name={0}.  Exception: {1}).", new object[]
				{
					"__SqlAzureMasterDb__",
					ex2.ToString()
				});
			}
			catch (SecureStoreException ex3)
			{
				ULS.SendTraceTag(1835232054U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SqlAzureAccount - Unable to get the SQL Azure account information for the tenant {target app name={0}.  Exception: {1}", new object[]
				{
					"__SqlAzureMasterDb__",
					ex3.ToString()
				});
			}
			this.isInitialized = true;
		}

		// Token: 0x0400503E RID: 20542
		private const string targetAppid = "__SqlAzureMasterDb__";

		// Token: 0x0400503F RID: 20543
		private string adminName;

		// Token: 0x04005040 RID: 20544
		private string serverName;

		// Token: 0x04005041 RID: 20545
		private bool isInitialized;

		// Token: 0x04005042 RID: 20546
		private SecureString password;

		// Token: 0x04005043 RID: 20547
		private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
	}
}
