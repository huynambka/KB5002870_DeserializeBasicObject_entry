using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Reflection;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;
using System.Web;
using System.Web.Configuration;

namespace Microsoft.SharePoint.Client;

public abstract class ClientServiceHost
{
	private class DefaultMonitoredScope : IClientServiceMonitoredScope, IDisposable
	{
		private ClientServiceHost m_serviceHost;

		private string m_name;

		public DefaultMonitoredScope(ClientServiceHost serviceHost, string name)
		{
			if (serviceHost == null)
			{
				throw new ArgumentNullException("serviceHost");
			}
			m_serviceHost = serviceHost;
			m_name = name;
			serviceHost.SendTraceTag(1406307u, TraceLevel.Verbose, "Begin " + name);
		}

		public void LogException(Exception ex)
		{
			m_serviceHost.SendTraceTag(1872922u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Error in scope {0}: {1}", new object[2]
			{
				m_name,
				ex.ToString()
			}));
		}

		public void Dispose()
		{
			m_serviceHost.SendTraceTag(1406336u, TraceLevel.Verbose, "End " + m_name);
		}
	}

	private class SuppressBlockedServerStubAssemblyCheckScope : IDisposable
	{
		private ClientServiceHost m_serviceHost;

		private bool m_oldValue;

		public SuppressBlockedServerStubAssemblyCheckScope(ClientServiceHost serviceHost)
		{
			if (serviceHost == null)
			{
				throw new ArgumentNullException("serviceHost");
			}
			m_serviceHost = serviceHost;
			m_oldValue = m_serviceHost.m_shouldCheckBlockedServerStubAssembly;
			m_serviceHost.m_shouldCheckBlockedServerStubAssembly = false;
		}

		public void Dispose()
		{
			m_serviceHost.m_shouldCheckBlockedServerStubAssembly = m_oldValue;
		}
	}

	private ClientCallableSettings m_clientCallableSettings;

	private ClientRequestServiceSettings m_clientRequestServiceSettings;

	private bool m_shouldCheckBlockedServerStubAssembly = true;

	private ResourceUsageHints m_aggregatedResourceUsageHints;

	private string m_urlPathPartition;

	private TimeSpan? m_timeSpan;

	private static IEnumerable<Type> s_Types;

	private IEnumerable<ClientServiceProcessingHandler> m_requestHandlers;

	protected internal virtual string TraceCorrelationId => null;

	internal bool ShouldCheckBlockedServerStubAssembly => m_shouldCheckBlockedServerStubAssembly;

	public string RESTfulRequestPathPartition
	{
		get
		{
			return m_urlPathPartition;
		}
		internal set
		{
			m_urlPathPartition = value;
		}
	}

	public virtual Uri ServiceBaseUriWithPathPartition
	{
		get
		{
			string urlPathPartitionOrDefault = UrlPathPartitionOrDefault;
			Uri serviceBaseUri = ServiceBaseUri;
			if (string.IsNullOrEmpty(urlPathPartitionOrDefault))
			{
				return serviceBaseUri;
			}
			return new Uri(serviceBaseUri, urlPathPartitionOrDefault + "/");
		}
	}

	internal string UrlPathPartitionOrDefault
	{
		get
		{
			if (m_urlPathPartition == null)
			{
				SendTraceTag(6604110u, TraceLevel.Error, "UrlPathPartition was not initialized for the callstack {0}.", new StackTrace());
				return string.Empty;
			}
			return m_urlPathPartition;
		}
	}

	internal bool IsAnonymousRequestInternal => IsAnonymousRequest;

	protected virtual bool IsAnonymousRequest
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				bool flag = current.User != null && current.User.Identity != null && current.User.Identity.IsAuthenticated;
				return !flag;
			}
			return false;
		}
	}

	internal ResourceUsageHints AggregatedResourceUsageHints => m_aggregatedResourceUsageHints;

	public virtual TimeSpan ExecutionTimeout
	{
		get
		{
			if (!m_timeSpan.HasValue)
			{
				HttpContext current = HttpContext.Current;
				if (current != null && current.GetSection("system.web/httpRuntime") is HttpRuntimeSection httpRuntimeSection)
				{
					m_timeSpan = httpRuntimeSection.ExecutionTimeout;
				}
				if (!m_timeSpan.HasValue)
				{
					m_timeSpan = TimeSpan.FromSeconds(180.0);
				}
			}
			return m_timeSpan.Value;
		}
	}

	public abstract IEnumerable<string> ProxyAssemblyNames { get; }

	protected internal virtual bool ShouldCheckRequiredResourceRight => false;

	public virtual Uri ServiceBaseUri
	{
		get
		{
			Uri url = HttpContext.Current.Request.Url;
			string text = HttpContext.Current.Request.FilePath;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			Uri relativeUri = new Uri(text, UriKind.Relative);
			return new Uri(url, relativeUri);
		}
	}

	public virtual ClientCallableSettings ClientCallableSettings => m_clientCallableSettings;

	public virtual ClientRequestServiceSettings ClientRequestServiceSettings => m_clientRequestServiceSettings;

	internal IEnumerable<ClientServiceProcessingHandler> RequestHandlers
	{
		get
		{
			EnsureRequestHandlers();
			return m_requestHandlers;
		}
	}

	public event EventHandler<ClientServiceEventArgs> RequestExecuting;

	public event EventHandler<ClientServiceEventArgs> RequestExecuted;

	public ClientServiceHost()
	{
		m_clientCallableSettings = new ClientCallableSettings();
		m_clientRequestServiceSettings = new ClientRequestServiceSettings();
	}

	protected virtual void Initialize(ClientServiceHost previous)
	{
	}

	public virtual void SendTraceTag(uint tagId, TraceLevel traceLevel, string message)
	{
	}

	internal void SendTraceTag(uint tagId, TraceLevel traceLevel, string format, params object[] args)
	{
		SendTraceTag(tagId, traceLevel, string.Format(CultureInfo.InvariantCulture, format, args));
	}

	public virtual bool ShouldTrace(TraceLevel traceLevel)
	{
		return false;
	}

	protected internal virtual IClientServiceMonitoredScope CreateMonitoredScope(string name, MonitoredScopeType scopeType)
	{
		return new DefaultMonitoredScope(this, name);
	}

	protected internal virtual IClientServiceMonitoredScope CreateMonitoredScope(string name, MonitoredScopeType scopeType, string description)
	{
		return CreateMonitoredScope(name, scopeType);
	}

	internal IClientServiceMonitoredScope CreateMonitoredScope(Type type, string memberName)
	{
		return CreateMonitoredScope(type, memberName, MonitoredScopeType.Api);
	}

	internal IClientServiceMonitoredScope CreateMonitoredScope(Type type, string memberName, MonitoredScopeType scopeType)
	{
		string monitoredScopeName = Utility.GetMonitoredScopeName(type, memberName);
		return CreateMonitoredScope(monitoredScopeName, scopeType);
	}

	protected internal virtual void LogRequestScopeException(Exception ex)
	{
	}

	internal virtual void SetServiceRequestApplicationName(string applicationName)
	{
	}

	internal IDisposable CreateSuppressBlockedServerStubAssemblyCheckScope()
	{
		return new SuppressBlockedServerStubAssemblyCheckScope(this);
	}

	internal void OnServiceHostOpeningInternal(ServiceHost serviceHost)
	{
		OnServiceHostOpening(serviceHost);
	}

	protected virtual void OnServiceHostOpening(ServiceHost serviceHost)
	{
	}

	internal void OnCreatingBindingInternal(Uri endpointAddress, Binding binding)
	{
		OnCreatingBinding(endpointAddress, binding);
	}

	protected virtual void OnCreatingBinding(Uri endpointAddress, Binding binding)
	{
	}

	protected internal virtual ServerStub GetLocalServerStubForEdmTypeName(string edmTypeName)
	{
		return null;
	}

	protected internal virtual ServerStub GetLocalStubFromType(Type type)
	{
		return null;
	}

	protected internal virtual void InitRESTfulRequestPath(string path)
	{
	}

	protected internal virtual void SendAccessDeniedHeader()
	{
		WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Unauthorized;
	}

	internal void AddResourceUsageHints(ResourceUsageHints hint)
	{
		if ((hint & ResourceUsageHints.LongOperation) != ResourceUsageHints.None)
		{
			SendTraceTag(3516561u, TraceLevel.Info, "The request involves long operation.");
		}
		m_aggregatedResourceUsageHints |= hint;
	}

	public virtual string GetUserID()
	{
		return null;
	}

	public virtual string GetCookie()
	{
		return null;
	}

	public virtual string GetTenant()
	{
		return null;
	}

	public virtual string GetInstallPath()
	{
		return null;
	}

	public virtual string GetThumbprint()
	{
		return null;
	}

	public virtual string GetRing()
	{
		return null;
	}

	public virtual IDisposable CMRevertToSelf()
	{
		return null;
	}

	public virtual void SendQosMessage(string s, bool failed, bool cumulative)
	{
	}

	public virtual bool OnBeginRequest()
	{
		return true;
	}

	public virtual void OnEndRequest()
	{
	}

	internal virtual bool IsFeatureEnabled(ClientServiceExpFeatureId featureId)
	{
		return true;
	}

	protected internal virtual void OnRequestExecuting(ClientServiceEventArgs e)
	{
		this.RequestExecuting?.Invoke(this, e);
	}

	protected internal virtual void OnRequestExecuted(ClientServiceEventArgs e)
	{
		this.RequestExecuted?.Invoke(this, e);
	}

	public virtual bool IsGetPropertyBlocked(Guid typeId, string propName, bool currentUserIsAnonymous)
	{
		return false;
	}

	public virtual bool IsSetPropertyBlocked(Guid typeId, string propName, bool currentUserIsAnonymous)
	{
		return false;
	}

	public virtual bool IsMethodBlocked(Guid typeId, string methodName, bool currentUserIsAnonymous)
	{
		return false;
	}

	protected internal virtual void CheckBlockedServerStubAssembly(Assembly serverStubAssembly)
	{
	}

	protected internal virtual bool DoesRequestHaveRequiredResourceRight(ResourceRight resourceRight)
	{
		return true;
	}

	public virtual ErrorInformation GetErrorInformation(Exception ex)
	{
		return null;
	}

	private static IEnumerable<Type> GetServiceHostTypes()
	{
		List<Type> list = new List<Type>();
		ClientServiceServerRuntimeSection clientServiceServerRuntimeSection = (ClientServiceServerRuntimeSection)ConfigurationManager.GetSection("microsoft.sharepoint.client/serverRuntime");
		if (clientServiceServerRuntimeSection != null)
		{
			foreach (ClientServiceHostElement hostType in clientServiceServerRuntimeSection.HostTypes)
			{
				Type type = Type.GetType(hostType.Type);
				list.Add(type);
			}
		}
		list.Insert(0, typeof(SimpleClientServiceHost));
		return list;
	}

	internal static ClientServiceHost CreateServiceHost()
	{
		if (s_Types == null)
		{
			s_Types = GetServiceHostTypes();
		}
		ClientServiceHost clientServiceHost = null;
		ClientServiceHost previous = null;
		foreach (Type s_Type in s_Types)
		{
			clientServiceHost = (ClientServiceHost)Activator.CreateInstance(s_Type);
			clientServiceHost.Initialize(previous);
			previous = clientServiceHost;
		}
		return clientServiceHost;
	}

	internal void EnsureRequestHandlers()
	{
		if (m_requestHandlers == null)
		{
			m_requestHandlers = ProxyMap.CreateServiceRequestHandlers(this).ToList();
		}
	}
}
