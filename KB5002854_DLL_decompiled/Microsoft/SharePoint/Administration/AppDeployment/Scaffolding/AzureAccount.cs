using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment.Scaffolding;

internal class AzureAccount
{
	private const string targetAppid1 = "__AzureAccount_Part1__";

	private const string targetAppid2 = "__AzureAccount_Part2__";

	private string subscriptionId;

	private X509Certificate2 managementCert;

	private bool isInitialized;

	private static string sssProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	public string SubscriptionId
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return subscriptionId;
		}
	}

	public X509Certificate2 ManagementApiCert
	{
		get
		{
			if (!isInitialized)
			{
				Init();
			}
			return managementCert;
		}
	}

	private void Init()
	{
		//IL_01cf: Expected O, but got Unknown
		//IL_0207: Expected O, but got Unknown
		//IL_023f: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected I4, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Invalid comparison between Unknown and I4
		ISecureStoreProvider val = CreateSecureStoreProvider(sssProvider);
		try
		{
			SecureString secureString = null;
			StringBuilder stringBuilder = new StringBuilder(3072);
			SecureStoreCredentialCollection credentials = val.GetCredentials("__AzureAccount_Part1__");
			try
			{
				if (credentials != null)
				{
					foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)credentials)
					{
						if (item == null)
						{
							continue;
						}
						SecureStoreCredentialType credentialType = item.CredentialType;
						switch ((int)credentialType)
						{
						case 0:
							if (subscriptionId == null)
							{
								subscriptionId = GetStringFromSecureString(item.Credential);
							}
							break;
						case 1:
							secureString = item.Credential;
							break;
						case 4:
						{
							string stringFromSecureString = GetStringFromSecureString(item.Credential);
							if (!string.IsNullOrWhiteSpace(stringFromSecureString))
							{
								stringBuilder.Append(stringFromSecureString);
							}
							break;
						}
						}
					}
					ULS.SendTraceTag(1835231538u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Retrieving the 2nd part of the certificate (target app name={0}.)", "__AzureAccount_Part1__");
					SecureStoreCredentialCollection credentials2 = val.GetCredentials("__AzureAccount_Part2__");
					try
					{
						if (credentials2 != null)
						{
							foreach (ISecureStoreCredential item2 in (ReadOnlyCollection<ISecureStoreCredential>)(object)credentials2)
							{
								if (item2 == null)
								{
									continue;
								}
								SecureStoreCredentialType credentialType2 = item2.CredentialType;
								if ((int)credentialType2 == 4)
								{
									string stringFromSecureString2 = GetStringFromSecureString(item2.Credential);
									if (!string.IsNullOrWhiteSpace(stringFromSecureString2))
									{
										stringBuilder.Append(stringFromSecureString2);
									}
								}
							}
						}
					}
					finally
					{
						((IDisposable)credentials2)?.Dispose();
					}
					if (secureString != null && stringBuilder.Length > 0)
					{
						byte[] rawData = Convert.FromBase64String(stringBuilder.ToString());
						managementCert = new X509Certificate2(rawData, secureString);
						ULS.SendTraceTag(1835231539u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Successfully retrieved the certificate (target app name={0}).", "__AzureAccount_Part1__");
					}
				}
			}
			finally
			{
				((IDisposable)credentials)?.Dispose();
			}
		}
		catch (SecureStoreTargetApplicationNotFoundException ex)
		{
			SecureStoreTargetApplicationNotFoundException ex2 = ex;
			ULS.SendTraceTag(1835231540u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Unable to get the Azure account information for the tenant (target app name={0}.  Exception: {1}).", "__AzureAccount_Part1__", ((object)ex2).ToString());
		}
		catch (SecureStoreCredentialsNotFoundException ex3)
		{
			SecureStoreCredentialsNotFoundException ex4 = ex3;
			ULS.SendTraceTag(1835231541u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Unable to get the Azure account information for the tenant (target app name={0}.  Exception: {1}).", "__AzureAccount_Part1__", ((object)ex4).ToString());
		}
		catch (SecureStoreException ex5)
		{
			SecureStoreException ex6 = ex5;
			ULS.SendTraceTag(1835231542u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AzureAccount - Unable to get the Azure account information for the tenant (target app name={0}.  Exception: {1})", "__AzureAccount_Part1__", ((object)ex6).ToString());
		}
		isInitialized = true;
	}

	public static string GetStringFromSecureString(SecureString secStr)
	{
		if (secStr == null)
		{
			return null;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(secStr);
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeBSTR(intPtr);
			}
		}
	}

	public static ISecureStoreProvider CreateSecureStoreProvider(string assemblyQualifiedTypeName)
	{
		Type type = null;
		try
		{
			type = Type.GetType(assemblyQualifiedTypeName, throwOnError: true);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1835231543u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex);
		}
		catch (TargetInvocationException ex2)
		{
			ULS.SendTraceTag(1835231544u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex2.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex2);
		}
		catch (TypeLoadException ex3)
		{
			ULS.SendTraceTag(1835231545u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex3.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex3);
		}
		if (type == null)
		{
			ULS.SendTraceTag(1835231792u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the type. Type Name = {0}", new object[1] { assemblyQualifiedTypeName }));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the type. Type Name = {0}", new object[1] { assemblyQualifiedTypeName }));
		}
		try
		{
			object obj = Activator.CreateInstance(type);
			ISecureStoreProvider val = (ISecureStoreProvider)((obj is ISecureStoreProvider) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(1835231793u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to load the ISecureStoreProvider type. Type Name = {0}", new object[1] { assemblyQualifiedTypeName }));
				throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to load the ISecureStoreProvider type. Type Name = {0}", new object[1] { assemblyQualifiedTypeName }));
			}
			return val;
		}
		catch (MissingMethodException ex4)
		{
			ULS.SendTraceTag(1835231794u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex4.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex4);
		}
		catch (TypeLoadException ex5)
		{
			ULS.SendTraceTag(1835231795u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex5.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex5);
		}
		catch (FileNotFoundException ex6)
		{
			ULS.SendTraceTag(1835231796u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex6.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex6);
		}
		catch (MemberAccessException ex7)
		{
			ULS.SendTraceTag(1835231797u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex7.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex7);
		}
		catch (TargetInvocationException ex8)
		{
			ULS.SendTraceTag(1835231798u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex8.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex8);
		}
		catch (InvalidComObjectException ex9)
		{
			ULS.SendTraceTag(1835231799u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex9.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex9);
		}
		catch (NotSupportedException ex10)
		{
			ULS.SendTraceTag(1835231800u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex10.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex10);
		}
		catch (BadImageFormatException ex11)
		{
			ULS.SendTraceTag(1835231801u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex11.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex11);
		}
		catch (FileLoadException ex12)
		{
			ULS.SendTraceTag(1835232048u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}. {1}", new object[2]
			{
				assemblyQualifiedTypeName,
				ex12.ToString()
			}));
			throw new AppDeploymentException(string.Format(CultureInfo.CurrentCulture, "Unable to create an instance of ISecureStoreProvider. Type Name = {0}.", new object[1] { assemblyQualifiedTypeName }), ex12);
		}
	}
}
