using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Web.Services.Description;
using System.Web.Services.Discovery;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

internal class DynamicProxyGenerator : MarshalByRefObject, IAuthenticatedWork
{
	private static Type BdcSoapHttpClientProtocolType = typeof(BdcSoapHttpClientProtocol);

	private static DynamicProxyGenerator value = new DynamicProxyGenerator();

	public static DynamicProxyGenerator Value => value;

	private DynamicProxyGenerator()
	{
	}

	public virtual Type GenerateProxy(Uri discoveryUrl, string proxyNamespace, string protocolName, WebProxy webProxy, HttpAuthenticationMode authenticationMode, string assemblyPath, string username, string password)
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
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
		}
		DiscoveryClientDocumentCollection serviceDescriptionDocuments = DiscoverServiceDocuments(discoveryUrl, webProxy, authenticationMode, username, password);
		string sourceCode = null;
		Assembly assembly = GenerateProxyAssembly(serviceDescriptionDocuments, proxyNamespace, assemblyPath, protocolName, out sourceCode);
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.IsSubclassOf(typeof(HttpWebClientProtocol)))
			{
				return type;
			}
		}
		throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_GenFailure"));
	}

	public virtual object[] GenerateProxyAssemblyInfo(Uri discoveryUrl, string proxyNamespaceName, string protocolName, WebProxy webProxy, string assemblyPathAndName, HttpAuthenticationMode authenticationMode, string username, string password)
	{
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
			if (username == null)
			{
				throw new ArgumentNullException("username");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
		}
		SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
		DiscoveryClientDocumentCollection serviceDescriptionDocuments = DiscoverServiceDocuments(discoveryUrl, webProxy, authenticationMode, username, password);
		string sourceCode = null;
		Assembly proxyAssembly = GenerateProxyAssembly(serviceDescriptionDocuments, proxyNamespaceName, assemblyPathAndName, protocolName, out sourceCode);
		if (string.IsNullOrEmpty(proxyAssembly.Location))
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs0"));
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(539107792, ULSCat.msoulscat_SPS_BusinessData, "Trying to read generated assembly's binary data from filesystem");
		}
		FileStream fs = null;
		byte[] array = null;
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				fs = new FileStream(proxyAssembly.Location, FileMode.Open, FileAccess.Read);
			});
			array = new byte[fs.Length];
			if (fs.Length >= int.MaxValue)
			{
				throw new OverflowException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs1"), new object[1] { int.MaxValue }));
			}
			fs.Read(array, 0, (int)fs.Length);
		}
		finally
		{
			if (fs != null)
			{
				fs.Close();
			}
		}
		return new object[3] { array, proxyAssembly.Location, sourceCode };
	}

	public virtual Assembly GenerateProxyAssembly(DiscoveryClientDocumentCollection serviceDescriptionDocuments, string proxyNamespaceName, string assemblyPathAndName, string protocolName, out string sourceCode)
	{
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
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
			PortalLog.LogStringTag(539107793, ULSCat.msoulscat_SPS_BusinessData, "Trying to generate code dom for Proxy Assembly");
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
		codeCompileUnit.ReferencedAssemblies.Add(BdcSoapHttpClientProtocolType.Assembly.Location);
		StringCollection stringCollection = null;
		try
		{
			stringCollection = ServiceDescriptionImporter.GenerateWebReferences(webReferenceCollection, codeDomProvider, codeCompileUnit, webReferenceOptions);
		}
		catch (Exception ex)
		{
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_ReferenceGenerationFailure"), new object[1] { ex.Message }), ex);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
		{
			if (stringCollection != null && stringCollection.Count != 0)
			{
				StringEnumerator enumerator = stringCollection.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						PortalLog.LogStringTag(539107794, ULSCat.msoulscat_SPS_BusinessData, "Warning '" + current + "' generated during Code dom creation and Service Description import");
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
					PortalLog.LogStringTag(539107795, ULSCat.msoulscat_SPS_BusinessData, "Warning '" + current2 + "' generated on WebReference during Code dom creation");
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
			PortalLog.LogStringTag(539107796, ULSCat.msoulscat_SPS_BusinessData, "Trying to compile and link generated proxy assembly to filesystem");
		}
		CompilerParameters compilerParameters = new CompilerParameters();
		compilerParameters.GenerateInMemory = false;
		compilerParameters.CompilerOptions = "/optimize";
		compilerParameters.OutputAssembly = assemblyPathAndName;
		foreach (CodeTypeDeclaration type in codeNamespace.Types)
		{
			if (type == null || type.BaseTypes == null)
			{
				continue;
			}
			for (int j = 0; j < type.BaseTypes.Count; j++)
			{
				if (type.BaseTypes[j].BaseType != null && string.CompareOrdinal(type.BaseTypes[j].BaseType, "System.Web.Services.Protocols.SoapHttpClientProtocol") == 0)
				{
					type.BaseTypes[j] = new CodeTypeReference(typeof(BdcSoapHttpClientProtocol).FullName);
				}
			}
		}
		using (TextWriter textWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture))
		{
			CodeGeneratorOptions options = new CodeGeneratorOptions();
			codeDomProvider.GenerateCodeFromCompileUnit(codeCompileUnit, textWriter, options);
			textWriter.Flush();
			sourceCode = textWriter.ToString();
		}
		CompilerResults compilerResults = codeDomProvider.CompileAssemblyFromDom(compilerParameters, codeCompileUnit);
		if (compilerResults.Errors.Count > 0)
		{
			foreach (CompilerError error in compilerResults.Errors)
			{
				PortalLog.LogStringTag(539107797, ULSCat.msoulscat_SPS_BusinessData, "Error during web service Proxy compile: " + error.ToString());
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs2"));
		}
		Assembly proxyAssembly = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			proxyAssembly = compilerResults.CompiledAssembly;
		});
		return proxyAssembly;
	}

	protected virtual DiscoveryClientDocumentCollection DiscoverServiceDocuments(Uri discoveryUrl, WebProxy webProxy, HttpAuthenticationMode authenticationMode, string username, string password)
	{
		DiscoveryClientProtocol discoveryClientProtocol = new DiscoveryClientProtocol();
		discoveryClientProtocol.Proxy = webProxy;
		discoveryClientProtocol.Credentials = CredentialCache.DefaultNetworkCredentials;
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(539107798, ULSCat.msoulscat_SPS_BusinessData, "Trying to discover WSDL at '" + discoveryUrl.ToString() + "'");
		}
		WindowsAuthenticator windowsAuthenticator = new WindowsAuthenticator(this);
		if (authenticationMode.Equals(HttpAuthenticationMode.Credentials) || authenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
		{
			if (username == null || password == null)
			{
				throw new FormatException(Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_SsoUsernameOrPwdNull"));
			}
			if (authenticationMode.Equals(HttpAuthenticationMode.WindowsCredentials))
			{
				string[] array = username.ToString().Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				string userName = array[1].Trim();
				string domain = array[0].Trim();
				discoveryClientProtocol.Credentials = new NetworkCredential(userName, password, domain);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(539107799, ULSCat.msoulscat_SPS_BusinessData, "Setting Windows credentials from SSO on WSDL fetch request");
				}
			}
			else
			{
				discoveryClientProtocol.Credentials = new NetworkCredential(username, password);
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(539107800, ULSCat.msoulscat_SPS_BusinessData, "Setting credentials from SSO on WSDL fetch request");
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
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_InvalidHttpAuthMode"), "authenticationMode");
			}
			windowsAuthenticator.ExecuteAfterConstrainedDelegation(new object[2] { discoveryClientProtocol, discoveryUrl });
		}
		return discoveryClientProtocol.Documents;
	}

	public object Execute(object[] args)
	{
		DiscoveryClientProtocol discoveryClientProtocol = args[0] as DiscoveryClientProtocol;
		Uri uri = args[1] as Uri;
		Exception ex = null;
		try
		{
			discoveryClientProtocol.DiscoverAny(uri.ToString());
			discoveryClientProtocol.ResolveAll();
		}
		catch (WebException ex2)
		{
			ex = ex2;
		}
		catch (CommunicationException ex3)
		{
			ex = ex3;
		}
		catch (TimeoutException ex4)
		{
			ex = ex4;
		}
		if (ex != null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_DiscoveryFailure"), new object[1] { ex.Message }));
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(539107801, ULSCat.msoulscat_SPS_BusinessData, "Fetched and resolved WSDL.");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			if (discoveryClientProtocol.Errors.Count > 0)
			{
				PortalLog.LogStringTag(539107802, ULSCat.msoulscat_SPS_BusinessData, "There were Discovery errors.");
			}
			else
			{
				PortalLog.LogStringTag(539107803, ULSCat.msoulscat_SPS_BusinessData, "There were no Discovery errors:");
			}
		}
		foreach (DictionaryEntry error in discoveryClientProtocol.Errors)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(539107804, ULSCat.msoulscat_SPS_BusinessData, string.Concat(error.Key, ": ", error.Value.ToString()));
			}
		}
		return null;
	}
}
