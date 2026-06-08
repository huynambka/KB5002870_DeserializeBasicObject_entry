using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;

namespace Microsoft.SharePoint.Client;

public sealed class ProxyContext
{
	private class PerformanceMarkerScope : IDisposable
	{
		private const int SlowestMarkerCount = 5;

		private const int SignificantMilliseconds = 3;

		private readonly string m_scopeName;

		private readonly ClientServiceHost m_serviceHost;

		private readonly Dictionary<string, int> m_perfMarkerBegins;

		private readonly List<KeyValuePair<string, int>> m_perfMarkerDurations;

		private Stack<PerformanceMarkerScope> m_scopeStack;

		public PerformanceMarkerScope(ClientServiceHost serviceHost, Stack<PerformanceMarkerScope> scopeStack, string scopeName)
		{
			m_scopeName = scopeName;
			m_serviceHost = serviceHost;
			m_scopeStack = scopeStack;
			m_perfMarkerBegins = new Dictionary<string, int>();
			m_perfMarkerDurations = new List<KeyValuePair<string, int>>();
			m_scopeStack.Push(this);
		}

		public void BeginPerformanceMarker(string markerName)
		{
			m_perfMarkerBegins[markerName] = Environment.TickCount;
		}

		public void EndPerformanceMarker(string markerName)
		{
			if (m_perfMarkerBegins.TryGetValue(markerName, out var value))
			{
				int value2 = Environment.TickCount - value;
				m_perfMarkerDurations.Add(new KeyValuePair<string, int>(markerName, value2));
				m_perfMarkerBegins.Remove(markerName);
			}
		}

		public void Dispose()
		{
			if (m_scopeStack == null)
			{
				return;
			}
			PerformanceMarkerScope performanceMarkerScope = m_scopeStack.Peek();
			if (performanceMarkerScope == this)
			{
				m_scopeStack.Pop();
				if (m_perfMarkerDurations.Count > 0)
				{
					m_perfMarkerDurations.Sort((KeyValuePair<string, int> v1, KeyValuePair<string, int> v2) => v1.Value.CompareTo(v2.Value) * -1);
					if (m_perfMarkerDurations[0].Value > 3)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (KeyValuePair<string, int> item in m_perfMarkerDurations.Take(5))
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append(", ");
							}
							stringBuilder.Append(item.Key);
							stringBuilder.Append("=");
							stringBuilder.Append(item.Value);
						}
						m_serviceHost.SendTraceTag(5908444u, TraceLevel.Warning, "{0}: top {1} perf markers are: {2}", m_scopeName, 5, stringBuilder.ToString());
					}
					else
					{
						m_serviceHost.SendTraceTag(5908445u, TraceLevel.Verbose, "{0}: the top perf marker is: {0}={1}", m_scopeName, m_perfMarkerDurations[0].Key, m_perfMarkerDurations[0].Value);
					}
				}
			}
			else
			{
				m_serviceHost.SendTraceTag(5908446u, TraceLevel.Error, "Invalid usage of perf marker scope");
			}
			m_scopeStack = null;
		}
	}

	private RequestProcessor m_processor;

	private ClientMethodsProcessor m_xmlRequestProcessor;

	private bool m_currentUserIsAnonymous;

	private bool m_onlyAllowReadOperation;

	private ODataMetadataLevel m_metadataLevel;

	private object m_edmModel;

	private Stack<PerformanceMarkerScope> m_perfMarkerScopes;

	private static string[] s_writeOperationAllowedHttpMethods = new string[5] { "POST", "PUT", "DELETE", "MERGE", "PATCH" };

	private Dictionary<string, object> m_restfulBatchResultObjects = new Dictionary<string, object>();

	[ThreadStatic]
	private static ClientServiceHost s_host;

	internal bool OnlyAllowReadOperation => m_onlyAllowReadOperation;

	internal ODataMetadataLevel MetadataLevel
	{
		get
		{
			return m_metadataLevel;
		}
		set
		{
			m_metadataLevel = value;
		}
	}

	internal object EdmModel
	{
		get
		{
			return m_edmModel;
		}
		set
		{
			m_edmModel = value;
		}
	}

	private string UrlPathPartition { get; set; }

	internal string UrlPathPartitionOrDefault
	{
		get
		{
			if (UrlPathPartition == null)
			{
				ServiceHost.SendTraceTag(6604111u, TraceLevel.Error, "UrlPathPartition was not initialized for the callstack {0}.", new StackTrace());
				return string.Empty;
			}
			return UrlPathPartition;
		}
	}

	internal RESTfulODataSerializer ODataSerializer { get; set; }

	public bool StrongTypedExpandoField
	{
		get
		{
			if (m_processor == null)
			{
				return false;
			}
			return m_processor.StrongTypedExpandoField;
		}
	}

	public Version RequestSchemaVersion
	{
		get
		{
			if (m_xmlRequestProcessor == null)
			{
				return SchemaVersions.CurrentVersion;
			}
			return m_xmlRequestProcessor.RequestSchemaVersion;
		}
	}

	public bool CaseInsensitiveMemberName
	{
		get
		{
			if (m_processor == null)
			{
				return false;
			}
			return m_processor.CaseInsensitiveMemberName;
		}
	}

	internal RequestProcessor RequestProcessor => m_processor;

	internal Dictionary<string, object> RESTfulBatchResultObjects => m_restfulBatchResultObjects;

	internal ClientServiceHost ServiceHost
	{
		get
		{
			if (m_processor == null)
			{
				if (s_host == null)
				{
					s_host = ClientServiceHost.CreateServiceHost();
				}
				return s_host;
			}
			return m_processor.ServiceHost;
		}
	}

	internal ProxyContext()
		: this(null)
	{
	}

	internal ProxyContext(RequestProcessor processor)
	{
		m_processor = processor;
		if (m_processor != null)
		{
			m_currentUserIsAnonymous = processor.ServiceHost.IsAnonymousRequestInternal;
			m_onlyAllowReadOperation = HttpContext.Current != null && HttpContext.Current.Request != null && !s_writeOperationAllowedHttpMethods.Contains(HttpContext.Current.Request.HttpMethod);
			UrlPathPartition = processor.ServiceHost.RESTfulRequestPathPartition;
		}
		m_xmlRequestProcessor = m_processor as ClientMethodsProcessor;
		m_perfMarkerScopes = new Stack<PerformanceMarkerScope>();
	}

	public object GetObjectFromObjectPathId(string pathId)
	{
		if (m_xmlRequestProcessor == null)
		{
			return null;
		}
		return m_xmlRequestProcessor.GetObjectFromObjectPathId(pathId);
	}

	public bool IsGetPropertyBlocked(Guid typeId, string propName)
	{
		if (m_processor == null)
		{
			return false;
		}
		return m_processor.ServiceHost.IsGetPropertyBlocked(typeId, propName, m_currentUserIsAnonymous);
	}

	public bool IsSetPropertyBlocked(Guid typeId, string propName)
	{
		if (m_processor == null)
		{
			return false;
		}
		return m_processor.ServiceHost.IsSetPropertyBlocked(typeId, propName, m_currentUserIsAnonymous);
	}

	public bool IsMethodBlocked(Guid typeId, string methodName)
	{
		if (m_processor == null)
		{
			return false;
		}
		return m_processor.ServiceHost.IsMethodBlocked(typeId, methodName, m_currentUserIsAnonymous);
	}

	internal IDisposable CreatePerformanceMarkerScope(string scopeName)
	{
		return new PerformanceMarkerScope(ServiceHost, m_perfMarkerScopes, scopeName);
	}

	public void BeginPerformanceMarker(string markerName)
	{
		if (m_perfMarkerScopes.Count > 0)
		{
			m_perfMarkerScopes.Peek().BeginPerformanceMarker(markerName);
		}
	}

	public void EndPerformanceMarker(string markerName)
	{
		if (m_perfMarkerScopes.Count > 0)
		{
			m_perfMarkerScopes.Peek().EndPerformanceMarker(markerName);
		}
	}

	internal bool TryEvaluateExpression(XmlNode xe, out object value)
	{
		if (m_xmlRequestProcessor == null || xe.NodeType != XmlNodeType.Element)
		{
			value = null;
			return false;
		}
		return m_xmlRequestProcessor.TryEvaluateExpressionUsingCurrentEvaluationContext((XmlElement)xe, out value);
	}

	internal string AddOutputAttachmentStream(Stream stream)
	{
		if (m_xmlRequestProcessor == null)
		{
			return null;
		}
		return m_xmlRequestProcessor.AddOutputAttachmentStream(stream);
	}

	internal Stream GetInputAttachmentStream(string streamId)
	{
		if (m_xmlRequestProcessor == null)
		{
			return null;
		}
		return new AttachmentStreamFromClient(m_xmlRequestProcessor, streamId);
	}
}
