using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Client;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
[ClientRequestServiceBehavior]
[ServiceBehavior(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public sealed class ClientRequestService : IClientRequestService
{
	public class StreamWrapperForPerfTracing : Stream
	{
		private Stream _stream;

		private readonly ClientServiceHost _serviceHost;

		public override bool CanRead => _stream.CanRead;

		public override bool CanSeek => _stream.CanSeek;

		public override bool CanWrite => _stream.CanWrite;

		public override long Length => _stream.Length;

		public override long Position
		{
			get
			{
				return _stream.Position;
			}
			set
			{
				_stream.Position = value;
			}
		}

		public StreamWrapperForPerfTracing(Stream stream, ClientServiceHost serviceHost)
		{
			_stream = stream;
			_serviceHost = serviceHost;
		}

		public override void Flush()
		{
			_stream.Flush();
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return _stream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			_stream.SetLength(value);
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.ClientSvcWcfRead, "WCF read from stream"))
			{
				return _stream.Read(buffer, offset, count);
			}
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			_stream.Write(buffer, offset, count);
		}

		protected override void Dispose(bool disposing)
		{
			if (_stream != null)
			{
				_stream.Dispose();
				_stream = null;
			}
		}
	}

	internal const string ServiceNamespace = "http://schemas.microsoft.com/sharepoint/soap/";

	private const char ODataVersionSeparator = ';';

	private static object s_lock = new object();

	private static Type s_OData4RestServiceType;

	private static readonly Guid RequestPerfTraceKillSwitchId = new Guid("29314AB0-4033-4279-AC4D-39C8ABC7D49C");

	internal static Type GetOData4RestServiceType(ClientServiceHost serviceHost)
	{
		if (s_OData4RestServiceType == null)
		{
			lock (s_lock)
			{
				if (s_OData4RestServiceType == null)
				{
					AssemblyName name = Assembly.GetExecutingAssembly().GetName();
					name.Name += ".OData";
					Assembly assembly = Assembly.Load(name);
					if (assembly == null)
					{
						serviceHost.SendTraceTag(6555608u, TraceLevel.Error, "Cannot load assembly {0}", name.Name);
						throw new InvalidOperationException(Resources.GetString("ODataLibMissing", "https://go.microsoft.com/fwlink/?LinkId=511784"));
					}
					Type type = assembly.GetType("Microsoft.SharePoint.Client.OData.RestService");
					if (type == null)
					{
						serviceHost.SendTraceTag(6555609u, TraceLevel.Error, "Cannot load type {0}", "Microsoft.SharePoint.Client.OData.RestService");
						throw new InvalidOperationException(Resources.GetString("ODataLibMissing", "https://go.microsoft.com/fwlink/?LinkId=511784"));
					}
					s_OData4RestServiceType = type;
				}
			}
		}
		return s_OData4RestServiceType;
	}

	private static ODataProtocolVersion GetRequestODataProtocolVersion(ClientServiceHost serviceHost)
	{
		ODataProtocolVersion oDataProtocolVersion = ODataProtocolVersion.None;
		string text = WebOperationContext.Current.IncomingRequest.Headers["ODATA-VERSION"];
		string text2 = WebOperationContext.Current.IncomingRequest.Headers["DATASERVICEVERSION"];
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array = text2.Split(';');
			if (array != null && array.Length > 0 && array[0] != null && "3.0".Equals(array[0].Trim(), StringComparison.OrdinalIgnoreCase))
			{
				serviceHost.SendTraceTag(6670402u, TraceLevel.Info, "Has ODataV3 request header");
				oDataProtocolVersion = ODataProtocolVersion.V3;
			}
			else
			{
				serviceHost.SendTraceTag(6670403u, TraceLevel.Warning, "Unknown value for {0} header. Value={1}", "DATASERVICEVERSION", text2);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			string[] array2 = text.Split(';');
			if (array2 != null && array2.Length > 0 && array2[0] != null && "4.0".Equals(array2[0].Trim(), StringComparison.OrdinalIgnoreCase))
			{
				if (oDataProtocolVersion != ODataProtocolVersion.None)
				{
					serviceHost.SendTraceTag(6670404u, TraceLevel.Warning, "Overwrite protocol version to be V4");
				}
				else
				{
					serviceHost.SendTraceTag(6670405u, TraceLevel.Info, "Has ODATAV4 request header");
				}
				oDataProtocolVersion = ODataProtocolVersion.V4;
			}
			else
			{
				serviceHost.SendTraceTag(6670406u, TraceLevel.Warning, "Unknown value for {0} header. Value={1}", "ODATA-VERSION", text);
			}
		}
		if (oDataProtocolVersion == ODataProtocolVersion.None && string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text))
		{
			string webOperationContextIncomingRequestQueryPath = Utility.GetWebOperationContextIncomingRequestQueryPath();
			oDataProtocolVersion = ProxyMap.GetDefaultODataProtocolVersion(serviceHost, webOperationContextIncomingRequestQueryPath);
			serviceHost.SendTraceTag(6670407u, TraceLevel.Info, "The partition's default odata protocol is {0}", oDataProtocolVersion);
		}
		return oDataProtocolVersion;
	}

	public Stream ProcessQuery(Stream inputStream)
	{
		ClientServiceOperationContext.InitCurrent();
		ClientServiceOperationContext.Current.RequireFormDigestValidationOnHttpGet = true;
		return new ClientRequestServiceImpl().ProcessQuery(inputStream, ClientServiceOperationContext.Current.PendingDisposableObjects);
	}

	public Stream ProcessRestQuery(Stream inputStream)
	{
		ClientServiceOperationContext.InitCurrent();
		ClientServiceOperationContext.Current.RequireFormDigestValidationOnHttpGet = false;
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		bool flag = KillSwitch.IsActivated(RequestPerfTraceKillSwitchId, "07/17/2017", "RequestPerfTrace");
		Stream stream = null;
		using (flag ? null : ComponentTracer.Create(ComponentId.ClientSvcProcessRestQuery, "ProcessRestQuery", "d:\\dbs\\el\\zlt\\dev\\sts\\Client\\ServerRuntime\\Client.svc.cs", 419))
		{
			using (clientServiceHost.CreateMonitoredScope("ClientRequestService.ProcessRestQuery", MonitoredScopeType.AzureTelemetry))
			{
				ODataProtocolVersion requestODataProtocolVersion = GetRequestODataProtocolVersion(clientServiceHost);
				if (requestODataProtocolVersion == ODataProtocolVersion.V4)
				{
					clientServiceHost.SendTraceTag(6670408u, TraceLevel.Info, "OData4 request");
				}
				else
				{
					clientServiceHost.SendTraceTag(6670409u, TraceLevel.Info, "OData3 request");
				}
				IRESTfulService iRESTfulService;
				if (requestODataProtocolVersion == ODataProtocolVersion.V4)
				{
					clientServiceHost.SendTraceTag(6555610u, TraceLevel.Info, "OData4 Request and OData4 is enabled");
					iRESTfulService = (IRESTfulService)Activator.CreateInstance(GetOData4RestServiceType(clientServiceHost));
				}
				else
				{
					iRESTfulService = new RestService();
				}
				stream = iRESTfulService.ProcessQuery(clientServiceHost, inputStream, ClientServiceOperationContext.Current.PendingDisposableObjects);
			}
		}
		if (!flag)
		{
			if (stream == null)
			{
				return null;
			}
			return new StreamWrapperForPerfTracing(stream, clientServiceHost);
		}
		return stream;
	}
}
