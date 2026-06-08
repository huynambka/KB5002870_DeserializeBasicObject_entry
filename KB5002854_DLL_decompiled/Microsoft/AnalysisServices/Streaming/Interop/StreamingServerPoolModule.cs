using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web;
using Microsoft.AnalysisServices.Streaming.Callbacks;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[Guid("8ecd2c76-bb3d-4698-aeac-fd132f8bc61e")]
public sealed class StreamingServerPoolModule : IStreamingConnector, ICallbacks
{
	private sealed class LoadCallbackWrapper
	{
		private SSPM_LoadCallback callback;

		private IntPtr pThis;

		public LoadCallbackWrapper(IntPtr pThis, SSPM_LoadCallback callback)
		{
			this.callback = callback;
			this.pThis = pThis;
		}

		public void Invoke(string server, string database, bool isReadOnly)
		{
			callback(pThis, server, database, !isReadOnly);
		}
	}

	private sealed class CloneCallbackWrapper
	{
		private SSPM_CloneCallback callback;

		private IntPtr pThis;

		public CloneCallbackWrapper(IntPtr pThis, SSPM_CloneCallback callback)
		{
			this.callback = callback;
			this.pThis = pThis;
		}

		public void Invoke(string server, string sourceDatabase, string targetDatabase)
		{
			callback(pThis, server, sourceDatabase, targetDatabase);
		}
	}

	private sealed class SetNativeMethodsToken : IDisposable
	{
		private StreamingServerPoolModule parent;

		public SetNativeMethodsToken(StreamingServerPoolModule parent)
		{
			this.parent = parent;
		}

		public void Dispose()
		{
			parent.nativeMethods.Value = default(SSPM_CALLBACKS);
		}
	}

	private const int CommandTimeoutOverrideInSeconds = 480;

	private const string LogicalActivityContextClient = "AnalysisServices.ClientActivityId";

	private const string LogicalActivityContextCurrent = "AnalysisServices.CurrentActivityId";

	private ThreadLocal<SSPM_CALLBACKS> nativeMethods = new ThreadLocal<SSPM_CALLBACKS>();

	LoadDatabase ICallbacks.LoadDatabase
	{
		get
		{
			LoadCallbackWrapper loadCallbackWrapper = new LoadCallbackWrapper(nativeMethods.Value.pThis, nativeMethods.Value.pfnLoad);
			return loadCallbackWrapper.Invoke;
		}
	}

	CloneDatabase ICallbacks.CloneDatabase
	{
		get
		{
			CloneCallbackWrapper cloneCallbackWrapper = new CloneCallbackWrapper(nativeMethods.Value.pThis, nativeMethods.Value.pfnClone);
			return cloneCallbackWrapper.Invoke;
		}
	}

	public StreamingServerPoolModule()
	{
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
	}

	IStreamingConnection IStreamingConnector.Connect(SSPM_CONNPROPS in_connprops, SSPM_CALLBACKS in_callbacks)
	{
		ServerPool.Diagnostics.LogInformation(in_connprops.ToString());
		using (SetNativeMethods(in_callbacks))
		{
			using (ServerPool.SetInteropCallbacks(this))
			{
				try
				{
					Guid clientActivityID = GetClientActivityID();
					if (!object.Equals(clientActivityID, Guid.Empty))
					{
						Trace.CorrelationManager.ActivityId = clientActivityID;
					}
					Guid currentActivityID = GetCurrentActivityID();
					ServerPool.Diagnostics.LogInformation("Client Activity ID is {0}, Current Activity ID is {1}", clientActivityID.ToString(), currentActivityID.ToString());
					ServerPool.TryInitializeFromConfiguration();
					IDatabase database;
					if (in_connprops.uidParentImageID == Guid.Empty)
					{
						if (in_connprops.pStream != null)
						{
							Stream workbookStream = ComStream.FromIStream(in_connprops.pStream);
							database = ServerPool.DatabaseFactory.CreateLoadingDatabase(in_connprops.uidImageID, in_connprops.uidItemID, workbookStream, in_connprops.in_fLoadReadOnly, in_connprops.bstrUserTenant);
						}
						else
						{
							database = ServerPool.DatabaseFactory.CreateDatabase(in_connprops.uidImageID, in_connprops.in_fLoadReadOnly, in_connprops.bstrUserTenant, in_connprops.bstrParentDatabaseUri);
						}
					}
					else
					{
						database = ServerPool.DatabaseFactory.CreateCloningDatabase(in_connprops.uidImageID, in_connprops.uidParentImageID, in_connprops.in_fLoadReadOnly, in_connprops.bstrUserTenant, in_connprops.bstrParentDatabaseUri);
					}
					if (database.LoadedBy == null)
					{
						database.LoadedBy = in_connprops.bstrUserName;
					}
					database.LoadedByUserId = in_connprops.bstrUserID;
					database.Location = HttpUtility.UrlDecode(in_connprops.bstrLocation);
					database.Version = in_connprops.nVersion;
					database.UnattendedRefresh = in_connprops.fUnattendedRefresh;
					int? num = in_connprops.nRetries;
					if (num < 0)
					{
						num = null;
					}
					int nTimeoutSeconds = in_connprops.nTimeoutSeconds;
					TimeSpan? timeout = ((nTimeoutSeconds <= 0) ? ((TimeSpan?)null) : new TimeSpan?(TimeSpan.FromSeconds(nTimeoutSeconds)));
					DatabaseConnectionProperties databaseConnectionProperties = new DatabaseConnectionProperties();
					databaseConnectionProperties.Retries = num;
					databaseConnectionProperties.Timeout = timeout;
					DatabaseConnectionProperties props = databaseConnectionProperties;
					IConnection connection = database.Connect(props);
					connection.UserName = in_connprops.bstrUserName;
					connection.UsageHandle = WorkbookModelUsageWrapper.Connect(database.UsageHandle, in_connprops.bstrUserName);
					return new StreamingConnection(connection);
				}
				catch (Exception e)
				{
					ServerPool.Diagnostics.LogInteropError(e);
					throw;
				}
			}
		}
	}

	string IStreamingConnector.GetClientCertificateThumbprint()
	{
		return ServerPool.ClientCertificateThumbprint;
	}

	public bool ShouldOverrideCommandTimeout(out int out_commandTimeoutInSeconds)
	{
		out_commandTimeoutInSeconds = 480;
		return true;
	}

	public bool IsCloudService()
	{
		return ServerPool.IsCloudService;
	}

	private IDisposable SetNativeMethods(SSPM_CALLBACKS callbacks)
	{
		nativeMethods.Value = callbacks;
		try
		{
			return new SetNativeMethodsToken(this);
		}
		catch
		{
			nativeMethods.Value = default(SSPM_CALLBACKS);
			throw;
		}
	}

	private Guid GetClientActivityID()
	{
		Guid clientActivityID = NativeMethods.GetClientActivityID();
		if (!object.Equals(clientActivityID, Guid.Empty))
		{
			return clientActivityID;
		}
		return GetCurrentActivityID();
	}

	private Guid GetCurrentActivityID()
	{
		Guid currentActivityID = NativeMethods.GetCurrentActivityID();
		if (!object.Equals(currentActivityID, Guid.Empty))
		{
			return currentActivityID;
		}
		return NativeMethods.GetETWActivityID();
	}
}
