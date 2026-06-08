using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding
{
	// Token: 0x02000D20 RID: 3360
	internal class AzureAccount
	{
		// Token: 0x17002B04 RID: 11012
		// (get) Token: 0x06008F83 RID: 36739 RVA: 0x003E45B9 File Offset: 0x003E27B9
		public string SubscriptionId
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.subscriptionId;
			}
		}

		// Token: 0x17002B05 RID: 11013
		// (get) Token: 0x06008F84 RID: 36740 RVA: 0x003E45CF File Offset: 0x003E27CF
		public X509Certificate2 ManagementApiCert
		{
			get
			{
				if (!this.isInitialized)
				{
					this.Init();
				}
				return this.managementCert;
			}
		}

		// Token: 0x06008F85 RID: 36741 RVA: 0x003E45E8 File Offset: 0x003E27E8
		private void Init()
		{
			ISecureStoreProvider secureStoreProvider = AzureAccount.CreateSecureStoreProvider(AzureAccount.sssProvider);
			try
			{
				SecureString secureString = null;
				StringBuilder stringBuilder = new StringBuilder(3072);
				using (SecureStoreCredentialCollection credentials = secureStoreProvider.GetCredentials("__AzureAccount_Part1__"))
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
									if (this.subscriptionId == null)
									{
										this.subscriptionId = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
									}
									break;
								case SecureStoreCredentialType.Password:
									secureString = secureStoreCredential.Credential;
									break;
								case SecureStoreCredentialType.Generic:
								{
									string stringFromSecureString = AzureAccount.GetStringFromSecureString(secureStoreCredential.Credential);
									if (!string.IsNullOrWhiteSpace(stringFromSecureString))
									{
										stringBuilder.Append(stringFromSecureString);
									}
									break;
								}
								}
							}
						}
						ULS.SendTraceTag(1835231538U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Retrieving the 2nd part of the certificate (target app name={0}.)", new object[] { "__AzureAccount_Part1__" });
						using (SecureStoreCredentialCollection credentials2 = secureStoreProvider.GetCredentials("__AzureAccount_Part2__"))
						{
							if (credentials2 != null)
							{
								foreach (ISecureStoreCredential secureStoreCredential2 in credentials2)
								{
									if (secureStoreCredential2 != null)
									{
										SecureStoreCredentialType credentialType = secureStoreCredential2.CredentialType;
										if (credentialType == SecureStoreCredentialType.Generic)
										{
											string stringFromSecureString2 = AzureAccount.GetStringFromSecureString(secureStoreCredential2.Credential);
											if (!string.IsNullOrWhiteSpace(stringFromSecureString2))
											{
												stringBuilder.Append(stringFromSecureString2);
											}
										}
									}
								}
							}
						}
						if (secureString != null && stringBuilder.Length > 0)
						{
							byte[] array = Convert.FromBase64String(stringBuilder.ToString());
							this.managementCert = new X509Certificate2(array, secureString);
							ULS.SendTraceTag(1835231539U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Successfully retrieved the certificate (target app name={0}).", new object[] { "__AzureAccount_Part1__" });
						}
					}
				}
			}
			catch (SecureStoreTargetApplicationNotFoundException ex)
			{
				ULS.SendTraceTag(1835231540U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Unable to get the Azure account information for the tenant (target app name={0}.  Exception: {1}).", new object[]
				{
					"__AzureAccount_Part1__",
					ex.ToString()
				});
			}
			catch (SecureStoreCredentialsNotFoundException ex2)
			{
				ULS.SendTraceTag(1835231541U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Unable to get the Azure account information for the tenant (target app name={0}.  Exception: {1}).", new object[]
				{
					"__AzureAccount_Part1__",
					ex2.ToString()
				});
			}
			catch (SecureStoreException ex3)
			{
				ULS.SendTraceTag(1835231542U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Unable to get the Azure account information for the tenant (target app name={0}.  Exception: {1})", new object[]
				{
					"__AzureAccount_Part1__",
					ex3.ToString()
				});
			}
			this.isInitialized = true;
		}

		// Token: 0x06008F86 RID: 36742 RVA: 0x003E4920 File Offset: 0x003E2B20
		public static string GetStringFromSecureString(SecureString secStr)
		{
			if (secStr == null)
			{
				return null;
			}
			IntPtr intPtr = IntPtr.Zero;
			string text;
			try
			{
				intPtr = Marshal.SecureStringToBSTR(secStr);
				text = Marshal.PtrToStringBSTR(intPtr);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeBSTR(intPtr);
				}
			}
			return text;
		}

		// Token: 0x06008F87 RID: 36743 RVA: 0x003E4970 File Offset: 0x003E2B70
		public static ISecureStoreProvider CreateSecureStoreProvider(string assemblyQualifiedTypeName)
		{
			Type type = null;
			try
			{
				type = Type.GetType(assemblyQualifiedTypeName, true);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1835231543U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex);
			}
			catch (TargetInvocationException ex2)
			{
				ULS.SendTraceTag(1835231544U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex2.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex2);
			}
			catch (TypeLoadException ex3)
			{
				ULS.SendTraceTag(1835231545U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex3.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex3);
			}
			if (type == null)
			{
				ULS.SendTraceTag(1835231792U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}", new object[] { assemblyQualifiedTypeName }));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}", new object[] { assemblyQualifiedTypeName }));
			}
			ISecureStoreProvider secureStoreProvider2;
			try
			{
				object obj = Activator.CreateInstance(type);
				ISecureStoreProvider secureStoreProvider = obj as ISecureStoreProvider;
				if (secureStoreProvider == null)
				{
					ULS.SendTraceTag(1835231793U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the ISecureStoreProvider type. Type Name = {0}", new object[] { assemblyQualifiedTypeName }));
					throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the ISecureStoreProvider type. Type Name = {0}", new object[] { assemblyQualifiedTypeName }));
				}
				secureStoreProvider2 = secureStoreProvider;
			}
			catch (MissingMethodException ex4)
			{
				ULS.SendTraceTag(1835231794U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex4.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex4);
			}
			catch (TypeLoadException ex5)
			{
				ULS.SendTraceTag(1835231795U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex5.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex5);
			}
			catch (FileNotFoundException ex6)
			{
				ULS.SendTraceTag(1835231796U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex6.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex6);
			}
			catch (MemberAccessException ex7)
			{
				ULS.SendTraceTag(1835231797U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex7.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex7);
			}
			catch (TargetInvocationException ex8)
			{
				ULS.SendTraceTag(1835231798U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex8.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex8);
			}
			catch (InvalidComObjectException ex9)
			{
				ULS.SendTraceTag(1835231799U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex9.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex9);
			}
			catch (NotSupportedException ex10)
			{
				ULS.SendTraceTag(1835231800U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex10.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex10);
			}
			catch (BadImageFormatException ex11)
			{
				ULS.SendTraceTag(1835231801U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex11.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex11);
			}
			catch (FileLoadException ex12)
			{
				ULS.SendTraceTag(1835232048U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[]
				{
					assemblyQualifiedTypeName,
					ex12.ToString()
				}));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[] { assemblyQualifiedTypeName }), ex12);
			}
			return secureStoreProvider2;
		}

		// Token: 0x04005033 RID: 20531
		private const string targetAppid1 = "__AzureAccount_Part1__";

		// Token: 0x04005034 RID: 20532
		private const string targetAppid2 = "__AzureAccount_Part2__";

		// Token: 0x04005035 RID: 20533
		private string subscriptionId;

		// Token: 0x04005036 RID: 20534
		private X509Certificate2 managementCert;

		// Token: 0x04005037 RID: 20535
		private bool isInitialized;

		// Token: 0x04005038 RID: 20536
		private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
	}
}
