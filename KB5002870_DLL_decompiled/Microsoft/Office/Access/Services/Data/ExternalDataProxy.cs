using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using Microsoft.Office.Access.Services.DataProxy;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class ExternalDataProxy : IExternalDataProxy, LinkManager.ILinkedProxyInfo, IDisposable
{
	private class ExternalDataSchemaWrapper : IExternalDataSchema
	{
		private ContextBoundLink m_contextBoundLink;

		private IList<IField> m_fieldInfos;

		private Func<IList<IField>> m_fieldListGetter;

		protected ContextBoundLink ContextBoundLink => m_contextBoundLink;

		public ExternalDataSchemaWrapper(ContextBoundLink contextBoundLink)
			: this(contextBoundLink, () => contextBoundLink.Link.GetLinkSchema().ToList())
		{
		}

		public ExternalDataSchemaWrapper(ContextBoundLink contextBoundLink, Func<IList<IField>> fieldListGetter)
		{
			m_contextBoundLink = contextBoundLink;
			m_fieldListGetter = fieldListGetter;
		}

		private void EnsureFieldInfos()
		{
			if (m_fieldInfos == null)
			{
				m_fieldInfos = m_fieldListGetter();
			}
		}

		public Array GetSchema()
		{
			FieldSchema[] ptypes = null;
			ExecuteContextBoundProxyMethod(m_contextBoundLink, delegate
			{
				EnsureFieldInfos();
				ptypes = (FieldSchema[])(object)new FieldSchema[m_fieldInfos.Count];
				for (int i = 0; i < ptypes.Length; i++)
				{
					ptypes[i].name = m_fieldInfos[i].Name;
					ptypes[i].dbtype = DbTypeFromType(m_fieldInfos[i].Type);
					ptypes[i].lcid = m_fieldInfos[i].LCID;
				}
			});
			return ptypes;
		}

		private static ushort DbTypeFromType(Type type)
		{
			if (type == typeof(int))
			{
				return 3;
			}
			if (type == typeof(double))
			{
				return 5;
			}
			if (type == typeof(bool))
			{
				return 11;
			}
			if (type == typeof(DateTime))
			{
				return 7;
			}
			return 8;
		}
	}

	private class ExternalDataValuesWrapper : ExternalDataSchemaWrapper, IExternalDataValues, IExternalDataSchema
	{
		private IEnumerator<object[]> m_rowEnumerator;

		private int m_rowCount;

		private bool m_truncated;

		private readonly int m_maxRows;

		public ExternalDataValuesWrapper(ContextBoundLink contextBoundLink, IExternalDataQuery query, int maxRows)
			: this(contextBoundLink, query, query.GetRows(), maxRows)
		{
		}

		protected ExternalDataValuesWrapper(ContextBoundLink contextBoundLink, IExternalDataQuery query, IEnumerable<object[]> rowEnumerable, int maxRows)
			: base(contextBoundLink, () => query.GetQuerySchema().ToList())
		{
			m_rowEnumerator = rowEnumerable.GetEnumerator();
			m_rowCount = 0;
			m_truncated = false;
			m_maxRows = maxRows;
		}

		public Array GetValues(int rowsRequested)
		{
			object[,] values = null;
			ExecuteContextBoundProxyMethod(base.ContextBoundLink, delegate
			{
				List<object[]> list = new List<object[]>(rowsRequested);
				long num = 0L;
				while (num < rowsRequested && !m_truncated && m_rowEnumerator.MoveNext())
				{
					if (m_rowCount >= m_maxRows)
					{
						m_truncated = true;
						break;
					}
					list.Add(m_rowEnumerator.Current);
					num++;
					m_rowCount++;
				}
				if (m_truncated)
				{
					throw new AccessWebServiceException(AccessServerMessageId.ExternalData_TooMuchData);
				}
				values = MakeMultidimensionalArray(list);
			});
			return values;
		}

		private object[,] MakeMultidimensionalArray(List<object[]> valuesList)
		{
			int count = valuesList.Count;
			int length = GetSchema().Length;
			object[,] array = new object[count, length];
			for (int i = 0; i < count; i++)
			{
				object[] array2 = valuesList[i];
				int num = array2.Length;
				for (int j = 0; j < num; j++)
				{
					array[i, j] = array2[j];
				}
			}
			return array;
		}
	}

	private class NullExternalDataValuesWrapper : ExternalDataValuesWrapper
	{
		public NullExternalDataValuesWrapper(ContextBoundLink contextBoundLink, IExternalDataQuery query)
			: base(contextBoundLink, query, Enumerable.Empty<object[]>(), 0)
		{
		}
	}

	private class ContextBoundLink : IDisposable
	{
		private Action<Exception> m_setCallbackException;

		public IExternalDataLink Link { get; private set; }

		public ExecutionContext ExecutionContext { get; private set; }

		public CultureInfo ListCulture { get; private set; }

		public ContextBoundLink(IExternalDataLink link, ExecutionContext executionContext, Action<Exception> setCallbackException, CultureInfo listCulture)
		{
			Link = link;
			ExecutionContext = executionContext;
			m_setCallbackException = setCallbackException;
			ListCulture = listCulture;
		}

		public void SetException(Exception exception)
		{
			m_setCallbackException(exception);
		}

		public void Dispose()
		{
			Link.Dispose();
			ExecutionContext.Dispose();
		}
	}

	private class ROTRegistrationScope : IDisposable
	{
		private static class NativeMethods
		{
			[Flags]
			public enum ROTRegisterFlags
			{
				RegistrationKeepAlive = 1,
				AllowAnyClient = 2
			}

			[DllImport("ole32.dll", PreserveSig = false)]
			private static extern void GetRunningObjectTable(int reserved, out IRunningObjectTable rot);

			[DllImport("ole32.dll", PreserveSig = false)]
			private static extern void CreateObjrefMoniker([MarshalAs(UnmanagedType.IUnknown)] object obj, out IMoniker moniker);

			[DllImport("ole32.dll", PreserveSig = false)]
			private static extern void CreateBindCtx(uint reserved, out IBindCtx bindContext);

			public static IRunningObjectTable GetRunningObjectTable()
			{
				GetRunningObjectTable(0, out var rot);
				return rot;
			}

			public static IMoniker CreateObjrefMoniker(object obj)
			{
				CreateObjrefMoniker(obj, out var moniker);
				return moniker;
			}

			public static IBindCtx CreateBindCtx()
			{
				CreateBindCtx(0u, out var bindContext);
				return bindContext;
			}
		}

		private int m_rotInstance;

		private bool m_instanceIsRegistered;

		private string m_monikerDisplayString;

		public string MonikerDisplayString => m_monikerDisplayString;

		public ROTRegistrationScope(ExternalDataProxy proxy, bool allowAnyClient)
		{
			IRunningObjectTable runningObjectTable = NativeMethods.GetRunningObjectTable();
			IMoniker moniker = NativeMethods.CreateObjrefMoniker(proxy);
			string monikerDisplayString = GetMonikerDisplayString(moniker);
			ULS.SendTraceTag(1107977u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Created moniker for proxy object. Display string: {0}", monikerDisplayString);
			NativeMethods.ROTRegisterFlags rOTRegisterFlags = NativeMethods.ROTRegisterFlags.RegistrationKeepAlive;
			if (allowAnyClient)
			{
				rOTRegisterFlags |= NativeMethods.ROTRegisterFlags.AllowAnyClient;
			}
			m_rotInstance = runningObjectTable.Register((int)rOTRegisterFlags, proxy, moniker);
			ULS.SendTraceTag(1107978u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Registered moniker on ROT. ID: {0}", m_rotInstance);
			m_instanceIsRegistered = true;
			m_monikerDisplayString = monikerDisplayString;
		}

		~ROTRegistrationScope()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (m_instanceIsRegistered)
			{
				ULS.SendTraceTag(1107979u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Revoking moniker registration on ROT. ID: {0}", m_rotInstance);
				IRunningObjectTable runningObjectTable = NativeMethods.GetRunningObjectTable();
				runningObjectTable.Revoke(m_rotInstance);
				m_instanceIsRegistered = false;
				m_monikerDisplayString = null;
			}
		}

		private static string GetMonikerDisplayString(IMoniker moniker)
		{
			IBindCtx pbc = NativeMethods.CreateBindCtx();
			moniker.GetDisplayName(pbc, null, out var ppszDisplayName);
			return ppszDisplayName;
		}
	}

	private long m_nextLinkId;

	private ConcurrentDictionary<long, ContextBoundLink> m_links = new ConcurrentDictionary<long, ContextBoundLink>();

	private ROTRegistrationScope m_rotScope;

	private ExternalDataCapabilities m_capabilities;

	string LinkManager.ILinkedProxyInfo.OledbProviderName => "AccessServices.OLEDB." + m_capabilities.ProviderProgIdVersion;

	string LinkManager.ILinkedProxyInfo.MonikerDisplayString => m_rotScope.MonikerDisplayString;

	public ExternalDataProxy(ExternalDataCapabilities capabilities)
		: this(capabilities, allowAnyClient: false)
	{
	}

	public ExternalDataProxy(ExternalDataCapabilities capabilities, bool allowAnyClient)
	{
		m_capabilities = capabilities;
		m_rotScope = new ROTRegistrationScope(this, allowAnyClient);
	}

	public string RegisterLinkWithCurrentThreadContext(string sourceName, IExternalDataLink link, Action<Exception> setCallbackException, CultureInfo listCulture)
	{
		long num = Interlocked.Increment(ref m_nextLinkId);
		string text = MonikerFromLinkId(num);
		ULS.SendTraceTag(1069857u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Registering external data link '{0}' with moniker '{1}'.", sourceName, text);
		if (!m_links.TryAdd(num, new ContextBoundLink(link, ExecutionContext.Capture(), setCallbackException, listCulture)))
		{
			throw new InvalidOperationException("Unexpected duplicate link id");
		}
		return text;
	}

	public void RevokeLink(string moniker)
	{
		long key = LinkIdFromMoniker(moniker);
		ULS.SendTraceTag(1069858u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "Revoking external data link with moniker '{0}'.", moniker);
		if (!m_links.TryRemove(key, out var value))
		{
			throw new ArgumentException("Unknown link moniker", "moniker");
		}
		value.Dispose();
	}

	public IExternalDataLink GetLink(string moniker)
	{
		return GetContextLink(moniker).Link;
	}

	public void Dispose()
	{
		m_rotScope.Dispose();
	}

	public IExternalDataSchema GetSchema(string source)
	{
		IExternalDataSchema schemaApi = null;
		ExecuteUnboundProxyMethod(delegate
		{
			ContextBoundLink contextLink = GetContextLink(source);
			schemaApi = (IExternalDataSchema)(object)new ExternalDataSchemaWrapper(contextLink);
		});
		return schemaApi;
	}

	public IExternalDataValues ExecuteQuery(string source, Array paramValues)
	{
		IExternalDataValues valuesApi = null;
		SQLToLinqTranslator.IParsedQuery parsedQuery = null;
		ContextBoundLink contextBoundLink = null;
		ExecuteUnboundProxyMethod(delegate
		{
			parsedQuery = SQLToLinqTranslator.Parse(source);
			contextBoundLink = GetContextLink(parsedQuery.LinkName);
		});
		ExecuteContextBoundProxyMethod(contextBoundLink, delegate
		{
			QueryInfo queryInfo = SQLToLinqTranslator.Translate(parsedQuery, contextBoundLink.Link, paramValues);
			queryInfo.Where = ExpressionReducer.Reduce(queryInfo.Where);
			bool result;
			bool deterministicPredicate = ExpressionReducer.GetDeterministicPredicate(queryInfo.Where, out result);
			if (deterministicPredicate && result)
			{
				queryInfo.Where = null;
			}
			int maxRows = m_capabilities.MaxExternalQueryInputRows + 1;
			IExternalDataQuery query = ExternalDataClient.ExecuteQuery(queryInfo, maxRows);
			if (deterministicPredicate && !result)
			{
				valuesApi = (IExternalDataValues)(object)new NullExternalDataValuesWrapper(contextBoundLink, query);
			}
			else
			{
				valuesApi = (IExternalDataValues)(object)new ExternalDataValuesWrapper(contextBoundLink, query, m_capabilities.MaxExternalQueryInputRows);
			}
		});
		return valuesApi;
	}

	private ContextBoundLink GetContextLink(string moniker)
	{
		long key = LinkIdFromMoniker(moniker);
		ULS.SendTraceTag(1069859u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "Retrieving external data link with moniker '{0}'.", moniker);
		if (!m_links.TryGetValue(key, out var value))
		{
			throw new ArgumentException("Unknown link moniker", "moniker");
		}
		return value;
	}

	private static string MonikerFromLinkId(long linkId)
	{
		return "Link" + linkId.ToString(CultureInfo.InvariantCulture);
	}

	private static long LinkIdFromMoniker(string moniker)
	{
		if (moniker.StartsWith("Link", StringComparison.Ordinal))
		{
			string s = moniker.Substring(4);
			if (long.TryParse(s, out var result))
			{
				return result;
			}
		}
		throw new ArgumentException("Bad link moniker format", "moniker");
	}

	private static void ExecuteUnboundProxyMethod(Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1115870u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Exception in external data proxy API: {{{0}}}", ex);
			throw;
		}
	}

	private static void ExecuteContextBoundProxyMethod(ContextBoundLink contextBoundLink, Action action)
	{
		ContextCallback callback = delegate
		{
			try
			{
				ULS.SendTraceTag(4071559u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "ExternalDataProxy.ExecuteContextBoundProxyMethod : Current thread's UI culture is '{0}'. External list's (web's) culture is '{1}'.\r\n\t\t\t\t\t\tAdjusting thread's UI culture to match list's culture in order to make sure culture specific operations (such as retrieving name of the fields) take place correclty.", Thread.CurrentThread.CurrentUICulture.Name, contextBoundLink.ListCulture.Name);
				Thread.CurrentThread.CurrentUICulture = contextBoundLink.ListCulture;
				action();
			}
			catch (Exception exception)
			{
				contextBoundLink.SetException(exception);
				throw;
			}
		};
		ExecuteUnboundProxyMethod(delegate
		{
			ExecutionContext.Run(contextBoundLink.ExecutionContext.CreateCopy(), callback, null);
		});
	}
}
