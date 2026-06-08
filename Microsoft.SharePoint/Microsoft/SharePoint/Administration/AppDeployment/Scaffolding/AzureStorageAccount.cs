using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding
{
	// Token: 0x02000D21 RID: 3361
	internal class AzureStorageAccount
	{
		// Token: 0x17002B06 RID: 11014
		// (get) Token: 0x06008F89 RID: 36745 RVA: 0x003E4F8C File Offset: 0x003E318C
		public string AccountName
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.accountName;
			}
		}

		// Token: 0x17002B07 RID: 11015
		// (get) Token: 0x06008F8A RID: 36746 RVA: 0x003E4FA2 File Offset: 0x003E31A2
		public string Key
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.accountKey;
			}
		}

		// Token: 0x06008F8B RID: 36747 RVA: 0x003E4FB8 File Offset: 0x003E31B8
		private void Init()
		{
			ISecureStoreProvider secureStoreProvider = AzureAccount.CreateSecureStoreProvider(AzureStorageAccount.sssProvider);
			try
			{
				using (SecureStoreCredentialCollection credentials = secureStoreProvider.GetCredentials("__AzureCommonStorageAccount__"))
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
									if (this.accountName == null)
									{
										this.accountName = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
									}
									break;
								case SecureStoreCredentialType.Password:
									if (this.accountKey == null)
									{
										this.accountKey = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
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
				ULS.SendTraceTag(1835232049U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureStorageAccount - Unable to get the Azure storage account information for the tenant (target app name={0}.  Exception: {1}).", new object[]
				{
					"__AzureCommonStorageAccount__",
					ex.ToString()
				});
			}
			catch (SecureStoreCredentialsNotFoundException ex2)
			{
				ULS.SendTraceTag(1835232050U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureStorageAccount - Unable to get the Azure storage account information for the tenant (target app name={0}.  Exception: {1}).", new object[]
				{
					"__AzureCommonStorageAccount__",
					ex2.ToString()
				});
			}
			catch (SecureStoreException ex3)
			{
				ULS.SendTraceTag(1835232051U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureStorageAccount - Unable to get the Azure storage account information for the tenant (target app name={0}.  Exception: {1})", new object[]
				{
					"__AzureCommonStorageAccount__",
					ex3.ToString()
				});
			}
			this.isInitialized = true;
		}

		// Token: 0x04005039 RID: 20537
		private const string targetAppid = "__AzureCommonStorageAccount__";

		// Token: 0x0400503A RID: 20538
		private string accountName;

		// Token: 0x0400503B RID: 20539
		private string accountKey;

		// Token: 0x0400503C RID: 20540
		private bool isInitialized;

		// Token: 0x0400503D RID: 20541
		private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
	}
}
