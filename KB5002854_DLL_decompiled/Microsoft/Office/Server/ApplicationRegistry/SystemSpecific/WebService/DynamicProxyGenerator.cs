using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Web.Services.Description;
using System.Web.Services.Discovery;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DynamicProxyGenerator : MarshalByRefObject, IAuthenticatedWork
{
	private static DynamicProxyGenerator value = new DynamicProxyGenerator();

	public static DynamicProxyGenerator Value => value;

	private DynamicProxyGenerator()
	{
	}

	public virtual Type GenerateProxy(Uri discoveryUrl, string proxyNamespace, string protocolName, WebProxy webProxy, HttpAuthenticationMode authenticationMode, ISecureStoreProvider ssoProvider, string ssoApplicationId)
	{
		if (discoveryUrl == null)
		{
			throw new ArgumentNullException("discoveryUrl");
		}
		if (string.IsNullOrEmpty(proxyNamespace))
		{
			throw new ArgumentNullException("proxyNamespace");
		}
		if (authenticationMode.Equals(HttpAuthenticationMode.Credentials) || authenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
		{
			if (ssoProvider == null)
			{
				throw new ArgumentNullException("ssoProvider");
			}
			if (string.IsNullOrEmpty(ssoApplicationId))
			{
				throw new ArgumentNullException("ssoApplicationId");
			}
		}
		DiscoveryClientDocumentCollection serviceDescriptionDocuments = DiscoverServiceDocuments(discoveryUrl, webProxy, authenticationMode, ssoProvider, ssoApplicationId);
		Assembly assembly = GenerateProxyAssembly(serviceDescriptionDocuments, proxyNamespace, null, protocolName);
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				return type;
			}
		}
		throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8651));
	}

	public virtual object[] GenerateProxyAssemblyInfo(Uri discoveryUrl, string proxyNamespaceName, string protocolName, WebProxy webProxy, HttpAuthenticationMode authenticationMode, string ssoProviderTypeName, string ssoApplicationId)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ISecureStoreProvider val2 = null;
		if (discoveryUrl == null)
		{
			throw new ArgumentNullException("discoveryUrl");
		}
		if (string.IsNullOrEmpty(proxyNamespaceName))
		{
			throw new ArgumentNullException("proxyNamespaceName");
		}
		if (authenticationMode.Equals(HttpAuthenticationMode.Credentials) || authenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
		{
			val2 = LobSystemInstancePropertyParser.GetSsoProvider(ssoProviderTypeName);
			if (val2 == null)
			{
				throw new ArgumentNullException("ssoProviderTypeName");
			}
			if (string.IsNullOrEmpty(ssoApplicationId))
			{
				throw new ArgumentNullException("ssoApplicationId");
			}
		}
		DiscoveryClientDocumentCollection serviceDescriptionDocuments = DiscoverServiceDocuments(discoveryUrl, webProxy, authenticationMode, val2, ssoApplicationId);
		Assembly proxyAssembly = GenerateProxyAssembly(serviceDescriptionDocuments, proxyNamespaceName, null, protocolName);
		if (string.IsNullOrEmpty(proxyAssembly.Location))
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8817));
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987962u, ULSCat.msoulscat_SPS_BusinessData, "Trying to read generated assembly's binary data from filesystem");
		}
		FileStream fs = null;
		byte[] array = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					fs = new FileStream(proxyAssembly.Location, FileMode.Open, FileAccess.Read);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			array = new byte[fs.Length];
			if (fs.Length >= int.MaxValue)
			{
				throw new OverflowException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8818), new object[1] { int.MaxValue }));
			}
			fs.Read(array, 0, checked((int)fs.Length));
		}
		finally
		{
			if (fs != null)
			{
				fs.Close();
			}
		}
		return new object[2] { array, proxyAssembly.Location };
	}

	public virtual Assembly GenerateProxyAssembly(DiscoveryClientDocumentCollection serviceDescriptionDocuments, string proxyNamespaceName, string assemblyName, string protocolName)
	{
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected O, but got Unknown
		if (serviceDescriptionDocuments == null)
		{
			throw new ArgumentNullException("serviceDescriptionDocuments");
		}
		if (string.IsNullOrEmpty(proxyNamespaceName))
		{
			throw new ArgumentNullException("proxyNamespaceName");
		}
		if (string.IsNullOrEmpty(protocolName))
		{
			throw new ArgumentNullException("protocolName");
		}
		CodeDomProvider codeDomProvider = CodeDomProvider.CreateProvider("CSharp");
		string[] array = proxyNamespaceName.Split('.');
		List<string> list = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			string item = codeDomProvider.CreateEscapedIdentifier(text);
			if (!codeDomProvider.IsValidIdentifier(item))
			{
				throw new ArgumentException("Invalid proxyNamespaceName");
			}
			list.Add(item);
		}
		string name = string.Join(".", list);
		CodeNamespace codeNamespace = new CodeNamespace(name);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988144u, ULSCat.msoulscat_SPS_BusinessData, "Trying to generate code dom for Proxy Assembly");
		}
		WebReference webReference = new WebReference(serviceDescriptionDocuments, codeNamespace, protocolName, null, null);
		WebReferenceCollection webReferenceCollection = new WebReferenceCollection();
		webReferenceCollection.Add(webReference);
		WebReferenceOptions webReferenceOptions = new WebReferenceOptions();
		webReferenceOptions.Style = ServiceDescriptionImportStyle.Client;
		webReferenceOptions.Verbose = true;
		webReferenceOptions.CodeGenerationOptions = CodeGenerationOptions.None;
		CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
		codeCompileUnit.Namespaces.Add(codeNamespace);
		codeCompileUnit.ReferencedAssemblies.Add("System.dll");
		codeCompileUnit.ReferencedAssemblies.Add("System.Data.dll");
		codeCompileUnit.ReferencedAssemblies.Add("System.Xml.dll");
		codeCompileUnit.ReferencedAssemblies.Add("System.Web.Services.dll");
		codeCompileUnit.ReferencedAssemblies.Add("System.EnterpriseServices.dll");
		codeCompileUnit.ReferencedAssemblies.Add(Assembly.GetExecutingAssembly().Location);
		StringCollection stringCollection = ServiceDescriptionImporter.GenerateWebReferences(webReferenceCollection, codeDomProvider, codeCompileUnit, webReferenceOptions);
		if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
		{
			if (stringCollection.Count != 0)
			{
				StringEnumerator enumerator = stringCollection.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						PortalLog.LogStringTag(926508080u, ULSCat.msoulscat_SPS_BusinessData, "Warning '" + current + "' generated during Code dom creation and Service Description import");
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
			}
			StringEnumerator enumerator2 = webReference.ValidationWarnings.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current2 = enumerator2.Current;
					PortalLog.LogStringTag(926508081u, ULSCat.msoulscat_SPS_BusinessData, "Warning '" + current2 + "' generated on WebReference during Code dom creation");
				}
			}
			finally
			{
				if (enumerator2 is IDisposable disposable2)
				{
					disposable2.Dispose();
				}
			}
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988146u, ULSCat.msoulscat_SPS_BusinessData, "Trying to compile and link generated proxy assembly to filesystem");
		}
		CompilerParameters compilerParameters = new CompilerParameters();
		compilerParameters.GenerateInMemory = false;
		compilerParameters.CompilerOptions = "/optimize";
		compilerParameters.OutputAssembly = assemblyName;
		if (codeNamespace.Types != null)
		{
			foreach (CodeTypeDeclaration type in codeNamespace.Types)
			{
				if (type == null || type.BaseTypes == null)
				{
					continue;
				}
				for (int j = 0; j < type.BaseTypes.Count; j = checked(j + 1))
				{
					if (type.BaseTypes[j].BaseType != null && string.CompareOrdinal(type.BaseTypes[j].BaseType, "System.Web.Services.Protocols.SoapHttpClientProtocol") == 0)
					{
						type.BaseTypes[j] = new CodeTypeReference("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.BdcSoapHttpClientProtocol");
					}
				}
			}
		}
		CompilerResults compilerResults = codeDomProvider.CompileAssemblyFromDom(compilerParameters, codeCompileUnit);
		if (compilerResults.Errors.Count > 0)
		{
			foreach (CompilerError error in compilerResults.Errors)
			{
				PortalLog.LogStringTag(925988147u, ULSCat.msoulscat_SPS_BusinessData, "Error during web service Proxy compile: " + error.ToString());
			}
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8819));
		}
		Assembly proxyAssembly = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			proxyAssembly = compilerResults.CompiledAssembly;
		});
		return proxyAssembly;
	}

	protected virtual DiscoveryClientDocumentCollection DiscoverServiceDocuments(Uri discoveryUrl, WebProxy webProxy, HttpAuthenticationMode authenticationMode, ISecureStoreProvider ssoProvider, string ssoApplicationId)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected I4, but got Unknown
		DiscoveryClientProtocol discoveryClientProtocol = new DiscoveryClientProtocol();
		discoveryClientProtocol.Proxy = webProxy;
		discoveryClientProtocol.Credentials = CredentialCache.DefaultNetworkCredentials;
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925988148u, ULSCat.msoulscat_SPS_BusinessData, "Trying to discover WSDL at '" + discoveryUrl.ToString() + "'");
		}
		WindowsAuthenticator windowsAuthenticator = new WindowsAuthenticator(this);
		if (authenticationMode.Equals(HttpAuthenticationMode.Credentials) || authenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
		{
			string text = "";
			string text2 = "";
			SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoApplicationId);
			try
			{
				SecureString secureString = null;
				SecureString secureString2 = null;
				if (restrictedCredentials != null)
				{
					foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
					{
						if (item == null)
						{
							continue;
						}
						SecureStoreCredentialType credentialType = item.CredentialType;
						switch ((int)credentialType)
						{
						case 0:
						case 5:
							if (secureString == null)
							{
								secureString = item.Credential;
							}
							break;
						case 1:
						case 6:
							if (secureString2 == null)
							{
								secureString2 = item.Credential;
							}
							break;
						}
						if (secureString2 != null && secureString != null)
						{
							break;
						}
					}
				}
				if (secureString == null || secureString2 == null)
				{
					throw new FormatException(StringResourceManager.GetString((LocStringId)8653));
				}
				IntPtr ptr = (IntPtr)0;
				try
				{
					ptr = Marshal.SecureStringToBSTR(secureString);
					text = Marshal.PtrToStringBSTR(ptr);
				}
				finally
				{
					Marshal.FreeBSTR(ptr);
				}
				try
				{
					ptr = Marshal.SecureStringToBSTR(secureString2);
					text2 = Marshal.PtrToStringBSTR(ptr);
				}
				finally
				{
					Marshal.FreeBSTR(ptr);
				}
				if (text == null || text2 == null)
				{
					throw new FormatException(StringResourceManager.GetString((LocStringId)8653));
				}
			}
			finally
			{
				((IDisposable)restrictedCredentials)?.Dispose();
			}
			if (authenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
			{
				string[] array = text.ToString().Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				string userName = array[1].Trim();
				string domain = array[0].Trim();
				discoveryClientProtocol.Credentials = new NetworkCredential(userName, text2, domain);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988149u, ULSCat.msoulscat_SPS_BusinessData, "Setting Windows credentials from SSO on WSDL fetch request");
				}
			}
			else
			{
				discoveryClientProtocol.Credentials = new NetworkCredential(text, text2);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925988150u, ULSCat.msoulscat_SPS_BusinessData, "Setting credentials from SSO on WSDL fetch request");
				}
			}
			Execute(new object[2] { discoveryClientProtocol, discoveryUrl });
		}
		else if (authenticationMode.Equals(HttpAuthenticationMode.RevertToSelf))
		{
			windowsAuthenticator.ExecuteAfterRevertToSelf(new object[2] { discoveryClientProtocol, discoveryUrl });
		}
		else
		{
			if (!authenticationMode.Equals(HttpAuthenticationMode.PassThrough))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8652), "authenticationMode");
			}
			windowsAuthenticator.ExecuteAfterConstrainedDelegation(new object[2] { discoveryClientProtocol, discoveryUrl });
		}
		return discoveryClientProtocol.Documents;
	}

	public object Execute(object[] args)
	{
		DiscoveryClientProtocol discoveryClientProtocol = args[0] as DiscoveryClientProtocol;
		Uri uri = args[1] as Uri;
		discoveryClientProtocol.DiscoverAny(uri.ToString());
		discoveryClientProtocol.ResolveAll();
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926508082u, ULSCat.msoulscat_SPS_BusinessData, "Fetched and resolved WSDL.");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			if (discoveryClientProtocol.Errors.Count > 0)
			{
				PortalLog.LogStringTag(926508083u, ULSCat.msoulscat_SPS_BusinessData, "There were no Discovery errors.");
			}
			else
			{
				PortalLog.LogStringTag(926508084u, ULSCat.msoulscat_SPS_BusinessData, "There were Discovery errors:");
			}
		}
		foreach (DictionaryEntry error in discoveryClientProtocol.Errors)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926508085u, ULSCat.msoulscat_SPS_BusinessData, string.Concat(error.Key, ": ", error.Value.ToString()));
			}
		}
		return null;
	}
}
