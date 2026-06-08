using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding
{
	// Token: 0x02000D23 RID: 3363
	internal class HostedServicePrefix
	{
		// Token: 0x17002B0B RID: 11019
		// (get) Token: 0x06008F94 RID: 36756 RVA: 0x003E5390 File Offset: 0x003E3590
		public string EndPoint
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
					if (string.IsNullOrWhiteSpace(this.endpoint))
					{
						this.endpoint = "https://management.core.windows.net";
					}
				}
				return this.endpoint;
			}
		}

		// Token: 0x17002B0C RID: 11020
		// (get) Token: 0x06008F95 RID: 36757 RVA: 0x003E53BE File Offset: 0x003E35BE
		public string Name
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.name;
			}
		}

		// Token: 0x06008F96 RID: 36758 RVA: 0x003E53D4 File Offset: 0x003E35D4
		private void Init()
		{
			ISecureStoreProvider secureStoreProvider = AzureAccount.CreateSecureStoreProvider(HostedServicePrefix.sssProvider);
			try
			{
				using (SecureStoreCredentialCollection credentials = secureStoreProvider.GetCredentials("__HostedServicePrefix__"))
				{
					if (credentials != null)
					{
						foreach (ISecureStoreCredential secureStoreCredential in credentials)
						{
							if (secureStoreCredential != null)
							{
								SecureStoreCredentialType credentialType = secureStoreCredential.CredentialType;
								if (credentialType != SecureStoreCredentialType.UserName)
								{
									if (credentialType == SecureStoreCredentialType.Generic)
									{
										if (this.endpoint == null)
										{
											this.endpoint = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
											ULS.SendTraceTag(1836136052U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Retrieved EndPoint from SecureStore: {0}.", new object[] { this.endpoint });
										}
									}
								}
								else if (this.name == null)
								{
									this.name = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
								}
							}
						}
					}
				}
			}
			catch (SecureStoreTargetApplicationNotFoundException ex)
			{
				ULS.SendTraceTag(1835232055U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Unable to get the prefix for the target name (target app name={0}.  Exception: {1}).", new object[]
				{
					"__HostedServicePrefix__",
					ex.ToString()
				});
			}
			catch (SecureStoreCredentialsNotFoundException ex2)
			{
				ULS.SendTraceTag(1835232056U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Unable to get the prefix for the target name (target app name={0}.  Exception: {1}).", new object[]
				{
					"__HostedServicePrefix__",
					ex2.ToString()
				});
			}
			catch (SecureStoreException ex3)
			{
				ULS.SendTraceTag(1835232057U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "HostedServicePrefix - Unable to get the prefix for the target name (target app name={0}.  Exception: {1}).", new object[]
				{
					"__HostedServicePrefix__",
					ex3.ToString()
				});
			}
			this.isInitialized = true;
		}

		// Token: 0x04005044 RID: 20548
		private const string targetAppid = "__HostedServicePrefix__";

		// Token: 0x04005045 RID: 20549
		private string endpoint;

		// Token: 0x04005046 RID: 20550
		private string name;

		// Token: 0x04005047 RID: 20551
		private bool isInitialized;

		// Token: 0x04005048 RID: 20552
		private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
	}
}
