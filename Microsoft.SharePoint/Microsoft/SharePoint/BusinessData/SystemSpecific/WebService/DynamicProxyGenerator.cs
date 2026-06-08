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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService
{
	// Token: 0x020037BC RID: 14268
	internal class DynamicProxyGenerator : MarshalByRefObject, IAuthenticatedWork
	{
		// Token: 0x0602107C RID: 135292 RVA: 0x00B77C59 File Offset: 0x00B75E59
		private DynamicProxyGenerator()
		{
		}

		// Token: 0x1700A7AA RID: 42922
		// (get) Token: 0x0602107D RID: 135293 RVA: 0x00B77C61 File Offset: 0x00B75E61
		public static DynamicProxyGenerator Value
		{
			get
			{
				return DynamicProxyGenerator.value;
			}
		}

		// Token: 0x0602107E RID: 135294 RVA: 0x00B77C68 File Offset: 0x00B75E68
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
			DiscoveryClientDocumentCollection discoveryClientDocumentCollection = this.DiscoverServiceDocuments(discoveryUrl, webProxy, authenticationMode, username, password);
			string text = null;
			Assembly assembly = this.GenerateProxyAssembly(discoveryClientDocumentCollection, proxyNamespace, assemblyPath, protocolName, out text);
			foreach (Type type in assembly.GetTypes())
			{
				if (type.IsSubclassOf(typeof(HttpWebClientProtocol)))
				{
					return type;
				}
			}
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_GenFailure"));
		}

		// Token: 0x0602107F RID: 135295 RVA: 0x00B77D74 File Offset: 0x00B75F74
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
			DiscoveryClientDocumentCollection discoveryClientDocumentCollection = this.DiscoverServiceDocuments(discoveryUrl, webProxy, authenticationMode, username, password);
			string text = null;
			Assembly proxyAssembly = this.GenerateProxyAssembly(discoveryClientDocumentCollection, proxyNamespaceName, assemblyPathAndName, protocolName, out text);
			if (string.IsNullOrEmpty(proxyAssembly.Location))
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs0"));
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(539107792, ULSCat.msoulscat_SPS_BusinessData, "Trying to read generated assembly's binary data from filesystem", new object[0]);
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
				if (fs.Length >= 2147483647L)
				{
					throw new OverflowException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DynamicProxyGenerator_cs1"), new object[] { int.MaxValue }));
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
			return new object[] { array, proxyAssembly.Location, text };
		}

		// Token: 0x06021080 RID: 135296 RVA: 0x00B77F78 File Offset: 0x00B76178
		public virtual Assembly GenerateProxyAssembly(DiscoveryClientDocumentCollection serviceDescriptionDocuments, string proxyNamespaceName, string assemblyPathAndName, string protocolName, out string sourceCode)
		{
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
			string[] array = proxyNamespaceName.Split(new char[] { '.' });
			List<string> list = new List<string>();
			foreach (string text in array)
			{
				string text2 = codeDomProvider.CreateEscapedIdentifier(text);
				if (!codeDomProvider.IsValidIdentifier(text2))
				{
					throw new ArgumentException("Invalid proxyNamespaceName");
				}
				list.Add(text2);
			}
			string text3 = string.Join(".", list);
			CodeNamespace codeNamespace = new CodeNamespace(text3);
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(539107793, ULSCat.msoulscat_SPS_BusinessData, "Trying to generate code dom for Proxy Assembly", new object[0]);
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
			codeCompileUnit.ReferencedAssemblies.Add(DynamicProxyGenerator.BdcSoapHttpClientProtocolType.Assembly.Location);
			StringCollection stringCollection = null;
			try
			{
				stringCollection = ServiceDescriptionImporter.GenerateWebReferences(webReferenceCollection, codeDomProvider, codeCompileUnit, webReferenceOptions);
			}
			catch (Exception ex)
			{
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_ReferenceGenerationFailure"), new object[] { ex.Message }), ex);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				if (stringCollection != null && stringCollection.Count != 0)
				{
					foreach (string text4 in stringCollection)
					{
						PortalLog.LogStringTag(539107794, ULSCat.msoulscat_SPS_BusinessData, "Warning '" + text4 + "' generated during Code dom creation and Service Description import", new object[0]);
					}
				}
				foreach (string text5 in webReference.ValidationWarnings)
				{
					PortalLog.LogStringTag(539107795, ULSCat.msoulscat_SPS_BusinessData, "Warning '" + text5 + "' generated on WebReference during Code dom creation", new object[0]);
				}
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(539107796, ULSCat.msoulscat_SPS_BusinessData, "Trying to compile and link generated proxy assembly to filesystem", new object[0]);
			}
			CompilerParameters compilerParameters = new CompilerParameters();
			compilerParameters.GenerateInMemory = false;
			compilerParameters.CompilerOptions = "/optimize";
			compilerParameters.OutputAssembly = assemblyPathAndName;
			foreach (object obj in codeNamespace.Types)
			{
				CodeTypeDeclaration codeTypeDeclaration = (CodeTypeDeclaration)obj;
				if (codeTypeDeclaration != null && codeTypeDeclaration.BaseTypes != null)
				{
					for (int j = 0; j < codeTypeDeclaration.BaseTypes.Count; j++)
					{
						if (codeTypeDeclaration.BaseTypes[j].BaseType != null && string.CompareOrdinal(codeTypeDeclaration.BaseTypes[j].BaseType, "System.Web.Services.Protocols.SoapHttpClientProtocol") == 0)
						{
							codeTypeDeclaration.BaseTypes[j] = new CodeTypeReference(typeof(BdcSoapHttpClientProtocol).FullName);
						}
					}
				}
			}
			using (TextWriter textWriter = new StringWriter(new StringBuilder(), CultureInfo.InvariantCulture))
			{
				CodeGeneratorOptions codeGeneratorOptions = new CodeGeneratorOptions();
				codeDomProvider.GenerateCodeFromCompileUnit(codeCompileUnit, textWriter, codeGeneratorOptions);
				textWriter.Flush();
				sourceCode = textWriter.ToString();
			}
			CompilerResults compilerResults = codeDomProvider.CompileAssemblyFromDom(compilerParameters, new CodeCompileUnit[] { codeCompileUnit });
			if (compilerResults.Errors.Count > 0)
			{
				foreach (object obj2 in compilerResults.Errors)
				{
					CompilerError compilerError = (CompilerError)obj2;
					PortalLog.LogStringTag(539107797, ULSCat.msoulscat_SPS_BusinessData, "Error during web service Proxy compile: " + compilerError.ToString(), new object[0]);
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

		// Token: 0x06021081 RID: 135297 RVA: 0x00B784C0 File Offset: 0x00B766C0
		protected virtual DiscoveryClientDocumentCollection DiscoverServiceDocuments(Uri discoveryUrl, WebProxy webProxy, HttpAuthenticationMode authenticationMode, string username, string password)
		{
			DiscoveryClientProtocol discoveryClientProtocol = new DiscoveryClientProtocol();
			discoveryClientProtocol.Proxy = webProxy;
			discoveryClientProtocol.Credentials = CredentialCache.DefaultNetworkCredentials;
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(539107798, ULSCat.msoulscat_SPS_BusinessData, "Trying to discover WSDL at '" + discoveryUrl.ToString() + "'", new object[0]);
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
					string[] array = username.ToString().Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
					string text = array[1].Trim();
					string text2 = array[0].Trim();
					discoveryClientProtocol.Credentials = new NetworkCredential(text, password, text2);
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(539107799, ULSCat.msoulscat_SPS_BusinessData, "Setting Windows credentials from SSO on WSDL fetch request", new object[0]);
					}
				}
				else
				{
					discoveryClientProtocol.Credentials = new NetworkCredential(username, password);
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(539107800, ULSCat.msoulscat_SPS_BusinessData, "Setting credentials from SSO on WSDL fetch request", new object[0]);
					}
				}
				this.Execute(new object[] { discoveryClientProtocol, discoveryUrl });
			}
			else if (authenticationMode.Equals(HttpAuthenticationMode.RevertToSelf))
			{
				windowsAuthenticator.ExecuteAfterRevertToSelf(new object[] { discoveryClientProtocol, discoveryUrl });
			}
			else
			{
				if (!authenticationMode.Equals(HttpAuthenticationMode.PassThrough))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_InvalidHttpAuthMode"), "authenticationMode");
				}
				windowsAuthenticator.ExecuteAfterConstrainedDelegation(new object[] { discoveryClientProtocol, discoveryUrl });
			}
			return discoveryClientProtocol.Documents;
		}

		// Token: 0x06021082 RID: 135298 RVA: 0x00B786BC File Offset: 0x00B768BC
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
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DynamicProxyGenerator_DiscoveryFailure"), new object[] { ex.Message }));
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(539107801, ULSCat.msoulscat_SPS_BusinessData, "Fetched and resolved WSDL.", new object[0]);
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				if (discoveryClientProtocol.Errors.Count > 0)
				{
					PortalLog.LogStringTag(539107802, ULSCat.msoulscat_SPS_BusinessData, "There were Discovery errors.", new object[0]);
				}
				else
				{
					PortalLog.LogStringTag(539107803, ULSCat.msoulscat_SPS_BusinessData, "There were no Discovery errors:", new object[0]);
				}
			}
			foreach (object obj in discoveryClientProtocol.Errors)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(539107804, ULSCat.msoulscat_SPS_BusinessData, dictionaryEntry.Key + ": " + dictionaryEntry.Value.ToString(), new object[0]);
				}
			}
			return null;
		}

		// Token: 0x0401AC6F RID: 109679
		private static Type BdcSoapHttpClientProtocolType = typeof(BdcSoapHttpClientProtocol);

		// Token: 0x0401AC70 RID: 109680
		private static DynamicProxyGenerator value = new DynamicProxyGenerator();
	}
}
