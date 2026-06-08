using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.ResourceStorage;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FASTAdminProxy
{
	private class LinguisticManagerServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\LinguisticManagerService";

		protected override string ServicePostfix => "LinguisticManagerService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.LinguisticManagerService";

		public LinguisticManagerServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class PersistedDictionaryServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\PersistedDictionaryService";

		protected override string ServicePostfix => "PersistedDictionaryService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.PersistedDictionaryService";

		public PersistedDictionaryServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class TermEntityExtractorServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\TermEntityExtractorService";

		protected override string ServicePostfix => "TermEntityExtractorService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.TermEntityExtractorService";

		public TermEntityExtractorServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class DeploymentServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\DeploymentService";

		protected override string ServicePostfix => "DeploymentService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.DeploymentService";

		public DeploymentServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class ContentCollectionServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\ContentCollectionService";

		protected override string ServicePostfix => "ContentCollection.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.ContentCollectionService";

		public ContentCollectionServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class SchemaServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\SchemaService";

		protected override string ServicePostfix => "SchemaService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.SchemaService";

		public SchemaServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class CompiledDictionaryServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\CompiledDictionaryService";

		protected override string ServicePostfix => "CompiledDictionaryService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.CompiledDictionaryService";

		public CompiledDictionaryServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class SpellCheckerServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\SpellCheckerService";

		protected override string ServicePostfix => "SpellCheckerService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.SpellCheckerService";

		public SpellCheckerServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class KeywordServiceFactory : AbstractFastAdminFactory
	{
		protected override string ConfigPath => "WebClients\\FASTSearchAdmin\\KeywordService";

		protected override string ServicePostfix => "KeywordService.svc";

		protected override string ContractType => "Microsoft.SharePoint.Search.Extended.Administration.Service.KeywordService";

		public KeywordServiceFactory(string adminLocation, string adminUser)
			: base(adminLocation, adminUser)
		{
		}
	}

	private class ResourceStoreContextProvider
	{
		private UserContextManagement ucm;

		private string currentConfig;

		private ResourceStorageContext resourceStoreContext;

		public ResourceStoreContextProvider(SearchServiceApplicationProxy ssaProxy)
		{
			if ((SPPersistedObject)(object)ssaProxy == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("ssaProxy");
			}
			ucm = ssaProxy.FASTUserContextManagement;
		}

		public ResourceStoreContextProvider(SearchServiceApplication ssa)
		{
			if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("ssa");
			}
			ucm = ssa.FASTUserContextManagement;
		}

		public ResourceStorageContext GetResourceStoreContext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			string resourceStoreUriString = GetResourceStoreUriString();
			if (currentConfig != null && !currentConfig.Equals(resourceStoreUriString))
			{
				currentConfig = null;
			}
			if (currentConfig == null)
			{
				currentConfig = resourceStoreUriString;
				if (string.IsNullOrEmpty(currentConfig))
				{
					ULS.SendTraceTag(1684811896u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "FAST Resource Store Location not configured!");
					throw new ConstraintException("FAST Resource Store Location not configured");
				}
				resourceStoreContext = new ResourceStorageContext(new Uri(currentConfig));
			}
			return resourceStoreContext;
		}

		private string GetResourceStoreUriString()
		{
			return FastServiceApplicationPropertiesHelper.GetProtocolHostPort(ucm.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchResourceStoreLocation) as string);
		}
	}

	private static object instanceLock;

	private static IDictionary<string, FASTAdminProxy> proxyDictionary;

	private SearchServiceApplicationProxy ssaProxy;

	private SearchServiceApplication ssa;

	private UserContextManagement ucm;

	[ThreadStatic]
	private static string currentAdminLocation;

	[ThreadStatic]
	private static string currentAdminUser;

	private static object contextLock;

	private ResourceStoreContextProvider resourceStoreContextProvider;

	[ThreadStatic]
	private static KeywordContext keywordContext;

	[ThreadStatic]
	private static SchemaContext schemaContext;

	[ThreadStatic]
	private static SpellCheckerContext spellCheckerContext;

	[ThreadStatic]
	private static CompiledDictionaryContext compiledDictionaryContext;

	[ThreadStatic]
	private static ContentContext contentContext;

	[ThreadStatic]
	private static DeploymentContext deploymentContext;

	[ThreadStatic]
	private static EntityExtractorContext entityExtractorContext;

	[ThreadStatic]
	private static PersistedDictionaryContext persistedDictionaryContext;

	[ThreadStatic]
	private static LinguisticManagerContext linguisticManagerContext;

	private static IDictionary<string, FASTAdminProxy> ProxyDictionary
	{
		get
		{
			if (proxyDictionary == null)
			{
				proxyDictionary = new Dictionary<string, FASTAdminProxy>();
			}
			return proxyDictionary;
		}
	}

	private static object InstanceLock
	{
		get
		{
			if (instanceLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref instanceLock, value, null);
			}
			return instanceLock;
		}
	}

	private static object ContextLock
	{
		get
		{
			if (contextLock == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref contextLock, value, null);
			}
			return contextLock;
		}
	}

	public KeywordContext KeywordContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (keywordContext == null)
				{
					KeywordServiceFactory keywordServiceFactory = new KeywordServiceFactory(currentAdminLocation, currentAdminUser);
					keywordContext = new KeywordContext(keywordServiceFactory.GetConfiguration(), keywordServiceFactory.GetEndpointConfigurationName());
				}
				return keywordContext;
			}
		}
	}

	public SchemaContext SchemaContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (schemaContext == null)
				{
					SchemaServiceFactory schemaServiceFactory = new SchemaServiceFactory(currentAdminLocation, currentAdminUser);
					schemaContext = new SchemaContext(schemaServiceFactory.GetConfiguration(), schemaServiceFactory.GetEndpointConfigurationName());
				}
				return schemaContext;
			}
		}
	}

	public SpellCheckerContext SpellCheckerContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (spellCheckerContext == null)
				{
					SpellCheckerServiceFactory spellCheckerServiceFactory = new SpellCheckerServiceFactory(currentAdminLocation, currentAdminUser);
					spellCheckerContext = new SpellCheckerContext(spellCheckerServiceFactory.GetConfiguration(), spellCheckerServiceFactory.GetEndpointConfigurationName());
				}
				return spellCheckerContext;
			}
		}
	}

	public CompiledDictionaryContext CompiledDictionaryContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (compiledDictionaryContext == null)
				{
					CompiledDictionaryServiceFactory compiledDictionaryServiceFactory = new CompiledDictionaryServiceFactory(currentAdminLocation, currentAdminUser);
					compiledDictionaryContext = new CompiledDictionaryContext(compiledDictionaryServiceFactory.GetConfiguration(), compiledDictionaryServiceFactory.GetEndpointConfigurationName());
				}
				return compiledDictionaryContext;
			}
		}
	}

	public ContentContext ContentCollectionContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (contentContext == null)
				{
					ContentCollectionServiceFactory contentCollectionServiceFactory = new ContentCollectionServiceFactory(currentAdminLocation, currentAdminUser);
					contentContext = new ContentContext(contentCollectionServiceFactory.GetConfiguration(), contentCollectionServiceFactory.GetEndpointConfigurationName());
				}
				return contentContext;
			}
		}
	}

	public DeploymentContext DeploymentContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (deploymentContext == null)
				{
					DeploymentServiceFactory deploymentServiceFactory = new DeploymentServiceFactory(currentAdminLocation, currentAdminUser);
					deploymentContext = new DeploymentContext(deploymentServiceFactory.GetConfiguration(), deploymentServiceFactory.GetEndpointConfigurationName());
				}
				return deploymentContext;
			}
		}
	}

	public EntityExtractorContext EntityExtractorContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (entityExtractorContext == null)
				{
					TermEntityExtractorServiceFactory termEntityExtractorServiceFactory = new TermEntityExtractorServiceFactory(currentAdminLocation, currentAdminUser);
					entityExtractorContext = new EntityExtractorContext(termEntityExtractorServiceFactory.GetConfiguration(), termEntityExtractorServiceFactory.GetEndpointConfigurationName());
				}
				return entityExtractorContext;
			}
		}
	}

	public PersistedDictionaryContext PersistedDictionaryContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (persistedDictionaryContext == null)
				{
					PersistedDictionaryServiceFactory persistedDictionaryServiceFactory = new PersistedDictionaryServiceFactory(currentAdminLocation, currentAdminUser);
					persistedDictionaryContext = new PersistedDictionaryContext(persistedDictionaryServiceFactory.GetConfiguration(), persistedDictionaryServiceFactory.GetEndpointConfigurationName());
				}
				return persistedDictionaryContext;
			}
		}
	}

	public LinguisticManagerContext LinguisticManagerContext
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			lock (ContextLock)
			{
				if (AdminServiceConfigChanged(out var adminLocation, out var adminUser))
				{
					DisposeContexts();
					currentAdminLocation = adminLocation;
					currentAdminUser = adminUser;
				}
				if (linguisticManagerContext == null)
				{
					LinguisticManagerServiceFactory linguisticManagerServiceFactory = new LinguisticManagerServiceFactory(currentAdminLocation, currentAdminUser);
					linguisticManagerContext = new LinguisticManagerContext(linguisticManagerServiceFactory.GetConfiguration(), linguisticManagerServiceFactory.GetEndpointConfigurationName());
				}
				return linguisticManagerContext;
			}
		}
	}

	public ResourceStorageContext ResourceStorageContext
	{
		get
		{
			if (resourceStoreContextProvider == null)
			{
				resourceStoreContextProvider = (((SPPersistedObject)(object)ssaProxy != (SPPersistedObject)null) ? new ResourceStoreContextProvider(ssaProxy) : new ResourceStoreContextProvider(ssa));
			}
			return resourceStoreContextProvider.GetResourceStoreContext();
		}
	}

	private FASTAdminProxy(SearchServiceApplicationProxy ssaProxy)
	{
		ULS.SendTraceTag(1731212407u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FASTAdminProxy::FASTAdminProxy(ssaProxy)--ThreadId={0}", Thread.CurrentThread.ManagedThreadId);
		this.ssaProxy = ssaProxy;
		ucm = ssaProxy.FASTUserContextManagement;
	}

	private FASTAdminProxy(SearchServiceApplication ssa)
	{
		ULS.SendTraceTag(1731212408u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FASTAdminProxy::FASTAdminProxy(ssa)--ThreadId={0}", Thread.CurrentThread.ManagedThreadId);
		this.ssa = ssa;
		ucm = ssa.FASTUserContextManagement;
	}

	internal static FASTAdminProxy GetInstance(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		return GetInstance(ssa, null);
	}

	internal static FASTAdminProxy GetInstance(SearchServiceApplicationProxy ssaProxy)
	{
		if ((SPPersistedObject)(object)ssaProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssaProxy");
		}
		return GetInstance(null, ssaProxy);
	}

	private static FASTAdminProxy GetInstance(SearchServiceApplication ssa, SearchServiceApplicationProxy ssaProxy)
	{
		lock (InstanceLock)
		{
			bool flag = (SPPersistedObject)(object)ssaProxy != (SPPersistedObject)null;
			string text = (flag ? (((SPPersistedObject)ssaProxy).Name + ") (Proxy") : ((SPPersistedObject)ssa).Name);
			string text2 = "FASTAdminProxy::GetInstance(" + text + ")";
			DateTime now = DateTime.Now;
			FASTAdminProxy value = null;
			string key = (flag ? ((SPPersistedObject)ssaProxy).Id.ToString() : ((SPPersistedObject)ssa).Id.ToString());
			ProxyDictionary.TryGetValue(key, out value);
			if (value == null)
			{
				value = (flag ? new FASTAdminProxy(ssaProxy) : new FASTAdminProxy(ssa));
				if (ProxyDictionary.ContainsKey(key))
				{
					ProxyDictionary.Remove(key);
				}
				ProxyDictionary.Add(key, value);
			}
			value.UpdateConfigIfNeeded(ssa, ssaProxy, flag);
			TimeSpan timeSpan = DateTime.Now.Subtract(now);
			ULS.SendTraceTag(1731424099u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0}--Elapsed time fetching/creating FASTAdminProxy instance: {1}--ThreadId={2}", text2, timeSpan.TotalMilliseconds, Thread.CurrentThread.ManagedThreadId);
			return value;
		}
	}

	private void UpdateConfigIfNeeded(SearchServiceApplication updatedSsa, SearchServiceApplicationProxy updatedSsaProxy, bool isProxy)
	{
		UserContextManagement userContextManagement = (isProxy ? updatedSsaProxy.FASTUserContextManagement : updatedSsa.FASTUserContextManagement);
		string text = userContextManagement.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAdminServiceLocation) as string;
		string text2 = userContextManagement.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAdminServiceAuthenticationUser) as string;
		if (text == null || text2 == null || !text.Equals(currentAdminLocation) || !text2.Equals(currentAdminUser))
		{
			ULS.SendTraceTag(1731212409u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FASTAdminProxy::UpdateAdminProxyConfig(thread local variables)--Service location is '{0}', admin user is '{1}'. ThreadId={2}", text, "<PII adminUserTmp>", Thread.CurrentThread.ManagedThreadId);
			DisposeContexts();
			currentAdminUser = text2;
			currentAdminLocation = text;
			ucm = userContextManagement;
			ssa = updatedSsa;
			ssaProxy = updatedSsaProxy;
		}
	}

	internal bool AdminServiceConfigChanged(out string adminLocation, out string adminUser)
	{
		adminLocation = currentAdminLocation;
		adminUser = currentAdminUser;
		string text = ucm.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAdminServiceLocation) as string;
		string text2 = ucm.GetCachedSearchServiceAppProperty(FastServiceApplicationProperties.FASTSearchAdminServiceAuthenticationUser) as string;
		if (text != null && text2 != null && text.Equals(currentAdminLocation) && text2.Equals(currentAdminUser))
		{
			return false;
		}
		adminLocation = text;
		adminUser = text2;
		ULS.SendTraceTag(1731424100u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "FASTAdminProxy::AdminServiceConfigChanged--Either new instance of a Search Service Application has been created or config changed. Service location is '{0}', admin user is '{1}'. ThreadId={2}", adminLocation, "<PII adminUser>", Thread.CurrentThread.ManagedThreadId);
		return true;
	}

	private static void DisposeContexts()
	{
		ULS.SendTraceTag(1731212410u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "FASTAdminProxy::DisposeContexts--Disposing contexts. ThreadId={0}", Thread.CurrentThread.ManagedThreadId);
		try
		{
			try
			{
				if (keywordContext != null)
				{
					((IDisposable)keywordContext).Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731487795u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing keywordContext. Ex: {0}", ex.GetType());
			}
			try
			{
				if (schemaContext != null)
				{
					((IDisposable)schemaContext).Dispose();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1731487796u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing schemaContext Ex: {0}", ex2.GetType());
			}
			try
			{
				if (spellCheckerContext != null)
				{
					((IDisposable)spellCheckerContext).Dispose();
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1731487797u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing spellCheckerContext. Ex: {0}", ex3.GetType());
			}
			try
			{
				if (compiledDictionaryContext != null)
				{
					((IDisposable)compiledDictionaryContext).Dispose();
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1731487798u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing compiledDictionaryContext! Ex: {0}", ex4.GetType());
			}
			try
			{
				if (contentContext != null)
				{
					((IDisposable)contentContext).Dispose();
				}
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(1731487799u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing contentContext. Ex: {0}", ex5.GetType());
			}
			try
			{
				if (deploymentContext != null)
				{
					((IDisposable)deploymentContext).Dispose();
				}
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1731487800u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing deploymentContext. Ex: {0}", ex6.GetType());
			}
			try
			{
				if (entityExtractorContext != null)
				{
					((IDisposable)entityExtractorContext).Dispose();
				}
			}
			catch (Exception ex7)
			{
				ULS.SendTraceTag(1731487801u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing entityExtractorContext. Ex: {0}", ex7.GetType());
			}
			try
			{
				if (persistedDictionaryContext != null)
				{
					((IDisposable)persistedDictionaryContext).Dispose();
				}
			}
			catch (Exception ex8)
			{
				ULS.SendTraceTag(1731487841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing persistedDictionaryContext. Ex: {0}", ex8.GetType());
			}
			try
			{
				if (linguisticManagerContext != null)
				{
					((IDisposable)linguisticManagerContext).Dispose();
				}
			}
			catch (Exception ex9)
			{
				ULS.SendTraceTag(1731487842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "FASTAdminProxy::DisposeContexts--Error disposing linguisticManagerContext. Ex: {0}", ex9.GetType());
			}
		}
		finally
		{
			keywordContext = null;
			schemaContext = null;
			spellCheckerContext = null;
			compiledDictionaryContext = null;
			contentContext = null;
			deploymentContext = null;
			entityExtractorContext = null;
			persistedDictionaryContext = null;
			linguisticManagerContext = null;
		}
	}
}
