using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Client.ServerRuntime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Mime;

namespace Microsoft.SharePoint.Client;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal class ClientMethodsProcessor : RequestProcessor, IDisposable
{
	private class WriterSnapshot
	{
		public object JsonWriterSnapshot;

		public int WriterBufferLength;
	}

	internal class AttachmentStream
	{
		public Stream Stream;

		public string Id;
	}

	private const int MaxGetObjectDepth = 10;

	private const int MaxUninitiateParentObjectPaths = 100000;

	internal const string XmlnsPrefix = "cq:";

	private const string MultiPartContentTypeFormat = "multipart/related;type=\"application/jop+json\";boundary=\"{0}\";start=\"{1}\";start-info=\"application/json\"";

	private const string MultiPartMainPartContentType = "application/jop+json;charset=utf-8;type=\"application/json\"";

	private const int MaxLogMessageSize = 40000;

	private const string AttachmentStreamIdPrefix = "http://sharepoint.microsoft.com/client/attachment/";

	private static object s_lock = new object();

	private XmlDocument m_xmlRequest;

	private JsonWriter m_writer;

	private Stream m_inputStream;

	private MimeReader m_mimeReader;

	private TextPeekReader m_peekReader;

	private XmlReader m_xmlReader;

	private ChunkStringBuilder m_sb;

	private bool m_strongTypedExpandoField;

	private ProxyContext m_proxyContext;

	private ClientServiceHost m_serviceSurrogate;

	private static XmlNamespaceManager s_namespaceManager;

	private Version m_requestSchemaVersion;

	private Version m_requestLibraryVersion;

	private DateTime m_dtTimeout;

	private int m_getObjectDepth;

	private Dictionary<string, ChunkStreamBuilder> m_streamsFromClient;

	private IList<IDisposable> m_pendingDisposableQueue;

	private static Regex s_regexSchemaVersion = new Regex("<(\\w+:)?Request[^>]+SchemaVersion\\s*=\\s*\"(?<version>\\d{1,8}\\.\\d{1,8}\\.\\d{1,8}\\.\\d{1,8})\"\\s+[^>]*>", RegexOptions.Compiled);

	private static Regex s_regexLibraryVersion = new Regex("<(\\w+:)?Request[^>]+LibraryVersion\\s*=\\s*\"(?<version>\\d{1,8}\\.\\d{1,8}\\.\\d{1,8}\\.\\d{1,8})\"\\s+[^>]*>", RegexOptions.Compiled);

	internal static Version[] s_supportedRequestVersions = new Version[2]
	{
		SchemaVersions.Version14,
		SchemaVersions.Version15
	};

	private static XmlSchemaSet s_schemaSet;

	private static XmlSchemaSet s_schemaSet15;

	private static XmlSchema s_schema;

	private static XmlSchema s_schema15;

	private Dictionary<string, XmlElement> m_pathIdToObjectPathMap = new Dictionary<string, XmlElement>();

	private Dictionary<string, object> m_pathIdToObjectMap = new Dictionary<string, object>();

	private Dictionary<string, bool> m_pathIdToCalculateStartedMap = new Dictionary<string, bool>();

	private Dictionary<string, bool> m_pathIdToVersionCheckedMap = new Dictionary<string, bool>();

	private Dictionary<Guid, ClientCallableObjectFactory> m_objectFactories;

	private Stack<Dictionary<string, object>> m_evaluationParametersStack;

	private List<AttachmentStream> m_ouputStreams;

	private static readonly Guid MonitoredScopeRemovalKillSwitch = Guid.Parse("59B10E33-0406-44E6-AD03-6E2D254620FE");

	internal static XmlSchemaSet SchemaSet
	{
		get
		{
			if (s_schemaSet == null)
			{
				lock (s_lock)
				{
					if (s_schemaSet == null)
					{
						XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
						xmlSchemaSet.ValidationEventHandler += XmlSchema_ValidationEventHandler;
						xmlSchemaSet.Add(Schema);
						xmlSchemaSet.Compile();
						s_schemaSet = xmlSchemaSet;
					}
				}
			}
			return s_schemaSet;
		}
	}

	internal static XmlSchemaSet SchemaSet15
	{
		get
		{
			if (s_schemaSet15 == null)
			{
				lock (s_lock)
				{
					if (s_schemaSet15 == null)
					{
						XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
						xmlSchemaSet.ValidationEventHandler += XmlSchema_ValidationEventHandler;
						xmlSchemaSet.Add(Schema15);
						xmlSchemaSet.Compile();
						s_schemaSet15 = xmlSchemaSet;
					}
				}
			}
			return s_schemaSet15;
		}
	}

	private static XmlSchema Schema
	{
		get
		{
			XmlSchema xmlSchema = s_schema;
			if (xmlSchema == null)
			{
				Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Microsoft.SharePoint.Client.xsd");
				XmlReader reader = XmlReader.Create(manifestResourceStream);
				xmlSchema = XmlSchema.Read(reader, XmlSchema_ValidationEventHandler);
				manifestResourceStream.Close();
				s_schema = xmlSchema;
			}
			return xmlSchema;
		}
	}

	private static XmlSchema Schema15
	{
		get
		{
			XmlSchema xmlSchema = s_schema15;
			if (xmlSchema == null)
			{
				Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Microsoft.SharePoint.Client.15.xsd");
				XmlReader reader = XmlReader.Create(manifestResourceStream);
				xmlSchema = XmlSchema.Read(reader, XmlSchema_ValidationEventHandler);
				manifestResourceStream.Close();
				s_schema15 = xmlSchema;
			}
			return xmlSchema;
		}
	}

	internal static XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (s_namespaceManager == null)
			{
				s_namespaceManager = CreateNamespaceManager();
			}
			return s_namespaceManager;
		}
	}

	public override bool StrongTypedExpandoField => m_strongTypedExpandoField;

	internal Version RequestSchemaVersion => m_requestSchemaVersion;

	private Stack<Dictionary<string, object>> EvaluationParametersStack
	{
		get
		{
			if (m_evaluationParametersStack == null)
			{
				m_evaluationParametersStack = new Stack<Dictionary<string, object>>();
			}
			return m_evaluationParametersStack;
		}
	}

	internal IList<AttachmentStream> OutputStreams => m_ouputStreams;

	private static bool IsMonitoredScopeRemovalKillSwitchActive => KillSwitch.IsActivated(MonitoredScopeRemovalKillSwitch, "2018/01/06", "IsMonitoredScopeRemovalKillSwitchActive");

	public ClientMethodsProcessor(Stream batchRequest, ClientServiceHost host, string boundary, IList<IDisposable> pendingDisposableQueue)
		: base(host)
	{
		if (batchRequest == null)
		{
			throw new ArgumentNullException("batchRequest");
		}
		if (host == null)
		{
			throw new ArgumentNullException("host");
		}
		if (pendingDisposableQueue == null)
		{
			throw new ArgumentNullException("pendingDisposableQueue");
		}
		m_inputStream = batchRequest;
		m_serviceSurrogate = host;
		m_pendingDisposableQueue = pendingDisposableQueue;
		int maxParseMessageSizeOrDefault = host.ClientRequestServiceSettings.MaxParseMessageSizeOrDefault;
		if (!string.IsNullOrEmpty(boundary))
		{
			m_mimeReader = new MimeReader(batchRequest, boundary);
			if (!m_mimeReader.ReadNextPart())
			{
				throw GenericInvalidRequestException();
			}
			LoadRequestXml(new MaxSizeRequestStream(m_mimeReader.GetContentStream(), maxParseMessageSizeOrDefault), host);
		}
		else
		{
			LoadRequestXml(new MaxSizeRequestStream(batchRequest, maxParseMessageSizeOrDefault), host);
		}
		m_sb = new ChunkStringBuilder();
		m_writer = new JsonWriter(m_sb.CreateTextWriter(CultureInfo.InvariantCulture));
		XmlAttribute xmlAttribute = m_xmlRequest.DocumentElement.Attributes["AddExpandoFieldTypeSuffix"];
		if (xmlAttribute != null)
		{
			m_strongTypedExpandoField = Utility.IsBooleanValueTrue(xmlAttribute.Value);
		}
		XmlAttribute xmlAttribute2 = m_xmlRequest.DocumentElement.Attributes["ApplicationName"];
		if (xmlAttribute2 != null && xmlAttribute2.Value != null)
		{
			base.ServiceHost.SetServiceRequestApplicationName(xmlAttribute2.Value);
		}
		m_proxyContext = new ProxyContext(this);
		if (ClientServiceOperationContext.Current != null)
		{
			ClientServiceOperationContext.Current.ProxyContext = m_proxyContext;
		}
	}

	private void LoadRequestXml(Stream batchRequest, ClientServiceHost host)
	{
		m_xmlRequest = new XmlDocument();
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
		m_xmlRequest.XmlResolver = xmlResolver;
		TextReader reader = new StreamReader(batchRequest, Encoding.UTF8);
		m_peekReader = new TextPeekReader(reader, 1024);
		string text = SimpleCheckRequestVersion(m_peekReader, host);
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			if (host.ClientCallableSettings.EnableXsdValidation)
			{
				if (m_requestSchemaVersion == SchemaVersions.Version14)
				{
					host.SendTraceTag(2418178u, TraceLevel.Verbose, "Request schema version is 14");
					xmlReaderSettings.Schemas = SchemaSet;
				}
				else
				{
					host.SendTraceTag(2418179u, TraceLevel.Verbose, "Request schema version is 15");
					xmlReaderSettings.Schemas = SchemaSet15;
				}
				xmlReaderSettings.ValidationType = ValidationType.Schema;
			}
			m_xmlReader = XmlReader.Create(m_peekReader, xmlReaderSettings);
			ClientXmlReader reader2 = new ClientXmlReader(m_xmlReader, host.ClientCallableSettings.RequestXmlMaxDepth);
			m_xmlRequest.Load(reader2);
		}
		catch (Exception ex)
		{
			host.SendTraceTag(2418180u, TraceLevel.Error, "Cannot load request message. Exception={0}, PeekedMessage={1}", ex.ToString(), text);
			throw;
		}
		if (host.ShouldTrace(TraceLevel.Verbose))
		{
			host.SendTraceTag(1406304u, TraceLevel.Verbose, "CSOM Request XML: " + GetRequestMessageToLog());
		}
		if (m_xmlRequest.DocumentElement == null || m_xmlRequest.DocumentElement.LocalName != "Request")
		{
			host.SendTraceTag(2418181u, TraceLevel.Error, "Invalid request message, cannot find Request element. PeekedMessage={0}", text);
			throw GenericInvalidRequestException();
		}
		if (m_xmlRequest.DocumentElement.Attributes["SchemaVersion"] == null || m_requestSchemaVersion == null || m_xmlRequest.DocumentElement.Attributes["SchemaVersion"].Value != m_requestSchemaVersion.ToString())
		{
			host.SendTraceTag(2418182u, TraceLevel.Error, "Invalid request message, the schema version does not match. PeekedMessage={0}", text);
			throw GenericInvalidRequestException();
		}
		if (m_xmlRequest.DocumentElement.Attributes["LibraryVersion"] == null || m_requestLibraryVersion == null || m_xmlRequest.DocumentElement.Attributes["LibraryVersion"].Value != m_requestLibraryVersion.ToString())
		{
			host.SendTraceTag(2418183u, TraceLevel.Error, "Invalid request message, the library version does not match. PeekedMessage={0}", text);
			throw GenericInvalidRequestException();
		}
	}

	private static ClientServiceException GenericInvalidRequestException()
	{
		return new ClientServiceException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
	}

	private string SimpleCheckRequestVersion(TextPeekReader reader, ClientServiceHost host)
	{
		char[] array = new char[reader.BufferSize];
		int length = reader.Peek(array, array.Length);
		string text = new string(array, 0, length);
		Match match = s_regexSchemaVersion.Match(text);
		if (match.Success)
		{
			m_requestSchemaVersion = new Version(match.Groups["version"].Value);
			match = s_regexLibraryVersion.Match(text);
			if (match.Success)
			{
				m_requestLibraryVersion = new Version(match.Groups["version"].Value);
				if (!CanHandleRequestSchema(m_requestSchemaVersion))
				{
					host.SendTraceTag(2418186u, TraceLevel.Error, "Cannot handle the request schema version {0} in message {1}", m_requestSchemaVersion, text);
					throw new NotSupportedRequestVersionException(m_requestSchemaVersion);
				}
				return text;
			}
			host.SendTraceTag(2418185u, TraceLevel.Error, "Cannot find library version information from message: {0}", text);
			throw GenericInvalidRequestException();
		}
		host.SendTraceTag(2418184u, TraceLevel.Error, "Cannot find schema version information from message: {0}", text);
		throw GenericInvalidRequestException();
	}

	private static bool CanHandleRequestSchema(Version requestSchemaVersion)
	{
		for (int i = 0; i < s_supportedRequestVersions.Length; i++)
		{
			if (s_supportedRequestVersions[i] == requestSchemaVersion)
			{
				return true;
			}
		}
		return false;
	}

	private static void XmlSchema_ValidationEventHandler(object sender, ValidationEventArgs args)
	{
	}

	[Conditional("DEBUG")]
	private static void CheckSchema()
	{
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Microsoft.SharePoint.Client.xsd");
		XmlDocument xmlDocument = new XmlDocument();
		XmlReader reader = XmlReader.Create(manifestResourceStream);
		xmlDocument.Load(reader);
		manifestResourceStream.Close();
		XmlNameTable nameTable = new NameTable();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
		xmlNamespaceManager.AddNamespace("xs", "http://www.w3.org/2001/XMLSchema");
		XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("xs:simpleType[@name='MethodParameterTypeType']/xs:restriction", xmlNamespaceManager);
		if (xmlNode == null)
		{
			return;
		}
		foreach (XmlNode childNode in xmlNode.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				string value = childNode.Attributes["value"].Value;
				WellknownTypeBehavior.s_wellknownTypeGetObjectHandler.ContainsKey(value);
			}
		}
	}

	private static XmlNamespaceManager CreateNamespaceManager()
	{
		XmlNameTable nameTable = new NameTable();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
		xmlNamespaceManager.AddNamespace("cq", "http://schemas.microsoft.com/sharepoint/clientquery/2009");
		return xmlNamespaceManager;
	}

	public ClientMethodsProcessorResult Process()
	{
		try
		{
			m_dtTimeout = Utility.GetExecutionTimeout(base.ServiceHost);
			XmlNode xmlNode = m_xmlRequest.DocumentElement.SelectSingleNode("cq:ObjectPaths", NamespaceManager);
			if (xmlNode != null)
			{
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					if (childNode.NodeType == XmlNodeType.Element)
					{
						string attributeValue = Utility.GetAttributeValue(childNode, "Id");
						if (m_pathIdToObjectPathMap.ContainsKey(attributeValue))
						{
							throw new ClientServiceException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
						}
						m_pathIdToObjectPathMap[attributeValue] = (XmlElement)childNode;
					}
				}
			}
			m_serviceSurrogate.EnsureRequestHandlers();
			m_serviceSurrogate.OnRequestExecuting(ClientServiceEventArgs.Empty);
			try
			{
				m_writer.StartArrayScope();
				WriteResponseHeader(m_writer, null, m_proxyContext);
				ProcessStatements(m_xmlRequest.DocumentElement.SelectSingleNode("cq:Actions", NamespaceManager));
				m_writer.EndScope();
				return CreateResult();
			}
			finally
			{
				m_serviceSurrogate.OnRequestExecuted(new ClientServiceEventArgs(base.RequestedObjects.AsReadOnly()));
			}
		}
		catch (Exception ex)
		{
			base.ServiceHost.LogRequestScopeException(ex);
			if (Utility.FIsFatalException(ex))
			{
				throw;
			}
			string requestMessageToLog = GetRequestMessageToLog();
			Exception ex2 = ReplaceExceptionWithRedirectExceptionIfNecessary(ex);
			m_serviceSurrogate.SendTraceTag(1406305u, TraceLevel.Error, ex2.ToString());
			m_serviceSurrogate.SendTraceTag(2185096u, TraceLevel.Error, "RequestMessage: {0}", requestMessageToLog);
			m_sb = new ChunkStringBuilder();
			m_writer = new JsonWriter(m_sb.CreateTextWriter(CultureInfo.InvariantCulture));
			m_writer.StartArrayScope();
			WriteResponseHeader(m_writer, ex2, m_proxyContext);
			m_writer.EndScope();
			return new ClientMethodsProcessorResult("application/json; charset=utf-8", m_sb.CreateUTF8ReadonlyStream());
		}
	}

	private string GetRequestMessageToLog()
	{
		if (m_xmlRequest != null)
		{
			ChunkStringBuilder chunkStringBuilder = new ChunkStringBuilder();
			using (XmlWriter w = chunkStringBuilder.CreateXmlWriter())
			{
				m_xmlRequest.WriteTo(w);
			}
			int num = chunkStringBuilder.Length;
			if (num > 40000)
			{
				num = 40000;
			}
			char[] array = new char[num];
			TextReader textReader = chunkStringBuilder.CreateTextReader();
			int length = textReader.Read(array, 0, num);
			return new string(array, 0, length);
		}
		return null;
	}

	private static Exception ReplaceExceptionWithRedirectExceptionIfNecessary(Exception ex)
	{
		if (ex == null)
		{
			return ex;
		}
		int hRForException = Marshal.GetHRForException(ex);
		if (hRForException == -2130575152 && HttpContext.Current != null && HttpContext.Current.Items[typeof(RedirectException)] != null)
		{
			RedirectException ex2 = HttpContext.Current.Items[typeof(RedirectException)] as RedirectException;
			HttpContext.Current.Items[typeof(RedirectException)] = null;
			if (ex2 != null)
			{
				ex = ex2;
			}
		}
		return ex;
	}

	internal static void WriteResponseHeader(JsonWriter writer, Exception ex, ClientServiceHost serviceHost)
	{
		WriteResponseHeaderPrivate(writer, ex, null, serviceHost);
	}

	internal static void WriteResponseHeader(JsonWriter writer, Exception ex, ProxyContext proxyContext)
	{
		WriteResponseHeaderPrivate(writer, ex, proxyContext, null);
	}

	private static void WriteResponseHeaderPrivate(JsonWriter writer, Exception ex, ProxyContext proxyContext, ClientServiceHost serviceHost)
	{
		writer.StartObjectScope();
		writer.WriteName("SchemaVersion");
		if (proxyContext != null)
		{
			writer.WriteValue(proxyContext.RequestSchemaVersion.ToString());
		}
		else
		{
			writer.WriteValue(SchemaVersions.CurrentVersion.ToString());
		}
		writer.WriteName("LibraryVersion");
		writer.WriteValue(OfficeVersionInternal.FullBuildVersion);
		writer.WriteName("ErrorInfo");
		if (ex == null)
		{
			writer.WriteNullValue();
		}
		else
		{
			WriteError(ex, writer, proxyContext, serviceHost);
		}
		writer.WriteName("TraceCorrelationId");
		string s = null;
		if (proxyContext != null)
		{
			s = proxyContext.ServiceHost.TraceCorrelationId;
		}
		else if (serviceHost != null)
		{
			s = serviceHost.TraceCorrelationId;
		}
		writer.WriteValue(s);
		writer.EndScope();
	}

	private static void WriteError(Exception ex, JsonWriter writer, ProxyContext proxyContext, ClientServiceHost serviceHost)
	{
		writer.StartObjectScope();
		WriteErrorCore(ex, writer, proxyContext, serviceHost);
		writer.EndScope();
	}

	private static void WriteErrorCore(Exception ex, JsonWriter writer, ProxyContext proxyContext, ClientServiceHost serviceHost)
	{
		if (serviceHost == null && proxyContext != null)
		{
			serviceHost = proxyContext.ServiceHost;
		}
		ErrorInformation errorInformation = GetErrorInformation(ex, serviceHost);
		string message = errorInformation.Message;
		writer.WriteName("ErrorMessage");
		writer.WriteValue(message);
		writer.WriteName("ErrorValue");
		writer.WriteValue(errorInformation.ErrorValue);
		string s = null;
		if (serviceHost != null)
		{
			s = serviceHost.TraceCorrelationId;
		}
		writer.WriteName("TraceCorrelationId");
		writer.WriteValue(s);
		if (serviceHost?.ClientCallableSettings.EnableStackTrace ?? false)
		{
			writer.WriteName("ErrorStackTrace");
			writer.WriteValue(ex.StackTrace);
		}
		writer.WriteName("ErrorCode");
		writer.WriteValue(errorInformation.ErrorCode);
		writer.WriteName("ErrorTypeName");
		writer.WriteValue(errorInformation.ErrorTypeName);
		if (serviceHost != null && proxyContext != null)
		{
			ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(ex.GetType(), serviceHost);
			if (valueTypeConverter != null)
			{
				writer.WriteName("ErrorDetails");
				valueTypeConverter.WriteAsJson(writer, ex, proxyContext);
			}
		}
	}

	internal static ErrorInformation GetErrorInformation(Exception ex, ClientServiceHost serviceHost)
	{
		ErrorInformation errorInformation = null;
		serviceHost?.SendTraceTag(1622607u, TraceLevel.Warning, "Original error: " + ex.ToString());
		if (ErrorCodeMap.ShouldHideExceptionDetails(ex.GetType()))
		{
			serviceHost?.SendTraceTag(6403168u, TraceLevel.Warning, "Masking internal Exception '{0}' and sending Generic ExceptionType='{1}' ErrorCode='{2}' to Client instead.", ex.GetType().ToString(), "Microsoft.SharePoint.Client.UnknownError", -1);
			errorInformation = new ErrorInformation();
			errorInformation.ErrorCode = -1;
			errorInformation.Message = Resources.GetString("UnknownError");
			errorInformation.ErrorTypeName = "Microsoft.SharePoint.Client.UnknownError";
			errorInformation.HttpStatusCode = HttpStatusCode.InternalServerError;
		}
		if (errorInformation == null && serviceHost != null)
		{
			foreach (ClientServiceProcessingHandler requestHandler in serviceHost.RequestHandlers)
			{
				if (requestHandler.TryGetErrorInformation(ex, out errorInformation))
				{
					break;
				}
			}
		}
		if (errorInformation == null)
		{
			ErrorInformation errorInformation2 = null;
			ClientServiceException clientServiceException = GetClientServiceException(ex);
			if (clientServiceException != null)
			{
				errorInformation2 = clientServiceException.ErrorInformation;
			}
			errorInformation = errorInformation2;
		}
		if (errorInformation == null && serviceHost != null)
		{
			errorInformation = serviceHost.GetErrorInformation(ex);
		}
		if (errorInformation == null)
		{
			errorInformation = new ErrorInformation();
			if (ErrorCodeMap.TryGetErrorCode(ex.GetType(), out var errorCode))
			{
				errorInformation.ErrorCode = errorCode;
			}
			else if (ex is COMException)
			{
				errorInformation.ErrorCode = ((COMException)ex).ErrorCode;
			}
			else if (ex is VersionConflictException)
			{
				errorInformation.ErrorCode = -2130575339;
			}
			else if (ex is ApiBlockedException)
			{
				errorInformation.ErrorCode = -2147024846;
			}
			else if (ex is ClientServiceTimeoutException)
			{
				errorInformation.ErrorCode = -2146233083;
			}
			else if (ex is RedirectException)
			{
				errorInformation.ErrorCode = -2130575152;
				errorInformation.ErrorValue = ((RedirectException)ex).RedirectUrl;
			}
			else if (ex is NotSupportedRequestVersionException)
			{
				errorInformation.ErrorCode = -2130575151;
				StringBuilder stringBuilder = new StringBuilder();
				NotSupportedRequestVersionException ex2 = (NotSupportedRequestVersionException)ex;
				foreach (Version supportedRequestVersion in ex2.SupportedRequestVersions)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(supportedRequestVersion.ToString());
				}
				errorInformation.ErrorValue = stringBuilder.ToString();
			}
		}
		if (ex is FileNotFoundException || ex is DirectoryNotFoundException)
		{
			errorInformation.Message = Resources.GetString("FileNotFound");
			errorInformation.HttpStatusCode = HttpStatusCode.NotFound;
		}
		else if (ex is UnauthorizedAccessException)
		{
			errorInformation.Message = Resources.GetString("AccessDenied");
			if (!errorInformation.HttpStatusCode.HasValue)
			{
				errorInformation.HttpStatusCode = HttpStatusCode.Unauthorized;
			}
		}
		else if (ex is InvalidOperationException)
		{
			if (!errorInformation.HttpStatusCode.HasValue)
			{
				errorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
			}
		}
		else if ((ex is ArgumentNullException || ex is ArgumentOutOfRangeException || ex is InvalidEnumArgumentException || ex.GetType() == typeof(ArgumentException)) && !errorInformation.HttpStatusCode.HasValue)
		{
			errorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
		}
		FillErrorInformation(errorInformation, ex);
		return errorInformation;
	}

	private static void FillErrorInformation(ErrorInformation errorInfo, Exception ex)
	{
		if (string.IsNullOrEmpty(errorInfo.Message))
		{
			errorInfo.Message = ex.Message;
		}
		if (string.IsNullOrEmpty(errorInfo.ErrorTypeName))
		{
			errorInfo.ErrorTypeName = ex.GetType().FullName;
		}
		if (errorInfo.ErrorCode == 0)
		{
			errorInfo.ErrorCode = -1;
		}
		if (!errorInfo.HttpStatusCode.HasValue)
		{
			errorInfo.HttpStatusCode = HttpStatusCode.InternalServerError;
		}
	}

	private static ClientServiceException GetClientServiceException(Exception ex)
	{
		ClientServiceException ex2 = null;
		for (Exception ex3 = ex; ex3 != null; ex3 = ex3.InnerException)
		{
			ex2 = ex3 as ClientServiceException;
			if (ex2 != null)
			{
				break;
			}
		}
		return ex2;
	}

	public void WriteResultsTo(TextWriter writer)
	{
		m_sb.WriteContentTo(writer);
	}

	private ClientMethodsProcessorResult CreateResult()
	{
		string contentType = "application/json; charset=utf-8";
		Stream stream = m_sb.CreateUTF8ReadonlyStream();
		if (OutputStreams != null && OutputStreams.Count != 0)
		{
			string text = MimeUtility.CreateBoundary();
			string text2 = "<http://sharepoint.microsoft.com/client/" + DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture) + ">";
			List<MimePart> list = new List<MimePart>();
			list.Add(new MimePart
			{
				ContentId = text2,
				ContentTransferEncoding = ContentTransferEncoding.EightBit,
				ContentType = "application/jop+json;charset=utf-8;type=\"application/json\"",
				Stream = stream
			});
			foreach (AttachmentStream outputStream in OutputStreams)
			{
				list.Add(new MimePart
				{
					ContentId = "<" + outputStream.Id + ">",
					ContentTransferEncoding = ContentTransferEncoding.Binary,
					ContentType = "application/octet-stream",
					Stream = outputStream.Stream
				});
			}
			stream = new MimeMergedStream(text, list);
			contentType = string.Format(CultureInfo.InvariantCulture, "multipart/related;type=\"application/jop+json\";boundary=\"{0}\";start=\"{1}\";start-info=\"application/json\"", new object[2] { text, text2 });
			m_ouputStreams = null;
		}
		return new ClientMethodsProcessorResult(contentType, stream);
	}

	private void ProcessOne(XmlElement xe)
	{
		Utility.ThrowIfTimeout(base.ServiceHost, m_dtTimeout);
		if (xe.Name == "Query")
		{
			ProcessQuery(xe);
		}
		else if (xe.Name == "Method")
		{
			ProcessMethod(xe);
		}
		else if (xe.Name == "StaticMethod")
		{
			ProcessStaticMethod(xe);
		}
		else if (xe.Name == "SetProperty")
		{
			ProcessSetProperty(xe);
		}
		else if (xe.Name == "SetStaticProperty")
		{
			ProcessSetStaticProperty(xe);
		}
		else if (xe.Name == "ObjectPath")
		{
			ProcessInstantiateObjectPath(xe);
		}
		else if (xe.Name == "ObjectIdentityQuery")
		{
			ProcessObjectIdentityQuery(xe);
		}
		else if (xe.Name == "ExceptionHandlingScope" || xe.Name == "ExceptionHandlingScopeSimple")
		{
			ProcessExceptionHandlingScope(xe);
		}
		else if (xe.Name == "ConditionalScope")
		{
			ProcessConditionalScope(xe);
		}
	}

	private void ProcessQuery(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "ObjectPathId");
		object objectFromObjectPathId = GetObjectFromObjectPathId(attributeValue);
		string attributeValue2 = Utility.GetAttributeValue(xe, "Id");
		long value = long.Parse(attributeValue2, CultureInfo.InvariantCulture);
		if (objectFromObjectPathId == null)
		{
			m_writer.WriteValue(value);
			m_writer.WriteNullValue();
			return;
		}
		XmlElement xeQuery = (XmlElement)xe.SelectSingleNode("cq:Query", NamespaceManager);
		ClientQuery query = new ClientQuery(xeQuery);
		ClientQuery childItemQuery = null;
		XmlElement xmlElement = (XmlElement)xe.SelectSingleNode("cq:ChildItemQuery", NamespaceManager);
		if (xmlElement != null)
		{
			childItemQuery = new ClientQuery(xmlElement);
		}
		ServerStub serverStub = GetServerStub(objectFromObjectPathId.GetType());
		serverStub.OnQuerying(objectFromObjectPathId, query, childItemQuery);
		WriterSnapshot snapshot = TakeWriterSnapshot();
		try
		{
			m_writer.WriteValue(value);
			ClientObjectQuery objQuery = new ClientObjectQuery(selectAll: false, query, childItemQuery);
			WriteQueryResults(objectFromObjectPathId, objQuery);
		}
		catch (Exception)
		{
			RestoreWriterSnapshot(snapshot);
			throw;
		}
	}

	private void WriteQueryResults(object obj, ClientObjectQuery objQuery)
	{
		ServerStub serverStub = GetServerStub(obj.GetType());
		if (IsMonitoredScopeRemovalKillSwitchActive)
		{
			serverStub.WriteAsJsonWithMonitoredScope(m_writer, obj, objQuery, m_proxyContext, MonitoredScopeType.Api);
			return;
		}
		Type type = obj?.GetType();
		using IClientServiceMonitoredScope clientServiceMonitoredScope = m_proxyContext.ServiceHost.CreateMonitoredScope(type, "_SerializeToJson", MonitoredScopeType.Api);
		try
		{
			serverStub.WriteAsJsonWithMonitoredScope(m_writer, obj, objQuery, m_proxyContext, MonitoredScopeType.Api);
		}
		catch (Exception exception)
		{
			clientServiceMonitoredScope.LogException(exception);
			throw;
		}
	}

	private void ProcessMethod(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "Name");
		string attributeValue2 = Utility.GetAttributeValue(xe, "ObjectPathId");
		object objectFromObjectPathId = GetObjectFromObjectPathId(attributeValue2);
		if (objectFromObjectPathId == null)
		{
			ThrowNullReference(GetObjectStackTrace(attributeValue2));
		}
		if (xe.Attributes["Version"] != null)
		{
			CheckObjectVersionForMethod(attributeValue2, objectFromObjectPathId, attributeValue, xe.Attributes["Version"].Value);
		}
		bool isVoid;
		object obj = InvokeMethod(objectFromObjectPathId, attributeValue, ((XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager))?.ChildNodes, out isVoid);
		if (xe.Attributes["Id"] == null || isVoid)
		{
			return;
		}
		string value = xe.Attributes["Id"].Value;
		long value2 = long.Parse(value, CultureInfo.InvariantCulture);
		WriterSnapshot snapshot = TakeWriterSnapshot();
		try
		{
			m_writer.WriteValue(value2);
			if (obj == null)
			{
				m_writer.WriteNullValue();
			}
			else
			{
				DataConverter.WriteAsJson(m_writer, obj, m_proxyContext);
			}
		}
		catch (Exception)
		{
			RestoreWriterSnapshot(snapshot);
			throw;
		}
	}

	private void ProcessStaticMethod(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "TypeId");
		string attributeValue2 = Utility.GetAttributeValue(xe, "Name");
		bool isVoid;
		object obj = InvokeStaticMethod(attributeValue, attributeValue2, ((XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager))?.ChildNodes, out isVoid);
		if (isVoid || xe.Attributes["Id"] == null)
		{
			return;
		}
		string value = xe.Attributes["Id"].Value;
		long value2 = long.Parse(value, CultureInfo.InvariantCulture);
		WriterSnapshot snapshot = TakeWriterSnapshot();
		try
		{
			m_writer.WriteValue(value2);
			if (obj == null)
			{
				m_writer.WriteNullValue();
			}
			else
			{
				DataConverter.WriteAsJson(m_writer, obj, m_proxyContext);
			}
		}
		catch (Exception)
		{
			RestoreWriterSnapshot(snapshot);
			throw;
		}
	}

	private void ProcessSetProperty(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "ObjectPathId");
		object objectFromObjectPathId = GetObjectFromObjectPathId(attributeValue);
		if (objectFromObjectPathId == null)
		{
			ThrowNullReference(GetObjectStackTrace(attributeValue));
		}
		string attributeValue2 = Utility.GetAttributeValue(xe, "Name");
		XmlElement node = (XmlElement)xe.SelectSingleNode("cq:Parameter", NamespaceManager);
		ServerStub serverStub = GetServerStub(objectFromObjectPathId.GetType());
		serverStub.SetPropertyWithMonitoredScope(objectFromObjectPathId, attributeValue2, node, m_proxyContext);
	}

	private void ProcessSetStaticProperty(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "TypeId");
		Guid typeId = new Guid(attributeValue);
		string attributeValue2 = Utility.GetAttributeValue(xe, "Name");
		XmlElement node = (XmlElement)xe.SelectSingleNode("cq:Parameter", NamespaceManager);
		ServerStub serverStub = GetServerStub(typeId);
		serverStub.SetStaticPropertyWithMonitoredScope(attributeValue2, node, m_proxyContext);
	}

	private void ProcessInstantiateObjectPath(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "Id");
		long value = long.Parse(attributeValue, CultureInfo.InvariantCulture);
		string attributeValue2 = Utility.GetAttributeValue(xe, "ObjectPathId");
		object objectFromObjectPathId = GetObjectFromObjectPathId(attributeValue2);
		bool value2 = objectFromObjectPathId == null;
		WriterSnapshot snapshot = TakeWriterSnapshot();
		try
		{
			m_writer.WriteValue(value);
			m_writer.StartObjectScope();
			m_writer.WriteName("IsNull");
			m_writer.WriteValue(value2);
			m_writer.EndScope();
		}
		catch (Exception)
		{
			RestoreWriterSnapshot(snapshot);
			throw;
		}
	}

	private void ProcessObjectIdentityQuery(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "ObjectPathId");
		object objectFromObjectPathId = GetObjectFromObjectPathId(attributeValue);
		string attributeValue2 = Utility.GetAttributeValue(xe, "Id");
		long value = long.Parse(attributeValue2, CultureInfo.InvariantCulture);
		if (objectFromObjectPathId == null)
		{
			m_writer.WriteValue(value);
			m_writer.WriteNullValue();
			return;
		}
		string objectIdentity = GetObjectIdentity(objectFromObjectPathId);
		WriterSnapshot snapshot = TakeWriterSnapshot();
		try
		{
			m_writer.WriteValue(value);
			m_writer.StartObjectScope();
			m_writer.WriteName("_ObjectIdentity_");
			m_writer.WriteValue(objectIdentity);
			m_writer.EndScope();
		}
		catch (Exception)
		{
			RestoreWriterSnapshot(snapshot);
			throw;
		}
	}

	private void ProcessStatements(XmlNode xe)
	{
		if (xe == null)
		{
			return;
		}
		foreach (XmlNode childNode in xe.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element)
			{
				ProcessOne((XmlElement)childNode);
			}
		}
	}

	private void ProcessExceptionHandlingScope(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "Id");
		long value = long.Parse(attributeValue, CultureInfo.InvariantCulture);
		Exception ex = null;
		Exception ex2 = null;
		Exception ex3 = null;
		XmlNode xmlNode = xe.SelectSingleNode("cq:TryScope", NamespaceManager);
		if (xmlNode == null)
		{
			xmlNode = xe;
			try
			{
				ProcessStatements(xmlNode);
			}
			catch (ClientServiceTimeoutException)
			{
				throw;
			}
			catch (Exception ex5)
			{
				Exception ex6 = ReplaceExceptionWithRedirectExceptionIfNecessary(ex5);
				m_serviceSurrogate.SendTraceTag(846035001u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Ignore exception '{0}' when executing '{1}'.", new object[2]
				{
					ex6.ToString(),
					xe.OuterXml
				}));
				ex = ex6;
			}
		}
		else
		{
			XmlNode xmlNode2 = xe.SelectSingleNode("cq:CatchScope", NamespaceManager);
			XmlNode xmlNode3 = xe.SelectSingleNode("cq:FinallyScope", NamespaceManager);
			try
			{
				ProcessStatements(xmlNode);
			}
			catch (ClientServiceTimeoutException)
			{
				throw;
			}
			catch (Exception ex8)
			{
				Exception ex9 = ReplaceExceptionWithRedirectExceptionIfNecessary(ex8);
				ex = ex9;
				m_serviceSurrogate.SendTraceTag(846035045u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Got exception '{0}' when executing '{1}'.", new object[2]
				{
					ex9.ToString(),
					xe.OuterXml
				}));
				if (xmlNode2 != null)
				{
					try
					{
						ProcessStatements(xmlNode2);
					}
					catch (ClientServiceTimeoutException)
					{
						throw;
					}
					catch (Exception ex11)
					{
						Exception ex12 = ReplaceExceptionWithRedirectExceptionIfNecessary(ex11);
						m_serviceSurrogate.SendTraceTag(846559077u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Got exception '{0}' when executing catch block '{1}'.", new object[2]
						{
							ex12.ToString(),
							xmlNode2.OuterXml
						}));
						ex2 = ex12;
					}
				}
			}
			finally
			{
				if (xmlNode3 != null)
				{
					try
					{
						ProcessStatements(xmlNode3);
					}
					catch (Exception ex13)
					{
						Exception ex14 = ReplaceExceptionWithRedirectExceptionIfNecessary(ex13);
						m_serviceSurrogate.SendTraceTag(846559078u, TraceLevel.Error, string.Format(CultureInfo.InvariantCulture, "Got exception '{0}' when executing finally block '{1}'.", new object[2]
						{
							ex14.ToString(),
							xmlNode3.OuterXml
						}));
						ex3 = ex14;
					}
				}
			}
		}
		WriterSnapshot snapshot = TakeWriterSnapshot();
		try
		{
			m_writer.WriteValue(value);
			m_writer.StartObjectScope();
			if (ex == null)
			{
				m_writer.WriteName("HasException");
				m_writer.WriteValue(value: false);
				m_writer.WriteName("ErrorInfo");
				m_writer.WriteNullValue();
			}
			else
			{
				m_writer.WriteName("HasException");
				m_writer.WriteValue(value: true);
				m_writer.WriteName("ErrorInfo");
				WriteError(ex, m_writer, m_proxyContext, base.ServiceHost);
			}
			m_writer.EndScope();
		}
		catch (Exception)
		{
			RestoreWriterSnapshot(snapshot);
			throw;
		}
		if (ex3 != null)
		{
			m_serviceSurrogate.SendTraceTag(846559079u, TraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Throw exception that got in finally block: '{0}'.", new object[1] { ex3.ToString() }));
			throw ex3;
		}
		if (ex2 != null)
		{
			m_serviceSurrogate.SendTraceTag(846559080u, TraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Throw exception that got in catch block: '{0}'.", new object[1] { ex2.ToString() }));
			throw ex2;
		}
	}

	private void ProcessConditionalScope(XmlElement xe)
	{
		string attributeValue = Utility.GetAttributeValue(xe, "Id");
		long value = long.Parse(attributeValue, CultureInfo.InvariantCulture);
		XmlElement xe2 = (XmlElement)xe.SelectSingleNode("cq:Test/cq:Body", NamespaceManager);
		XmlElement xmlElement = null;
		XmlElement xmlElement2 = null;
		xmlElement = (XmlElement)xe.SelectSingleNode("cq:IfTrueScope", NamespaceManager);
		xmlElement2 = (XmlElement)xe.SelectSingleNode("cq:IfFalseScope", NamespaceManager);
		bool flag = EvaluateConditionalClause(xe2);
		m_writer.WriteValue(value);
		m_writer.StartObjectScope();
		m_writer.WriteName("Test");
		m_writer.WriteValue(flag);
		m_writer.EndScope();
		if (flag)
		{
			if (xmlElement != null)
			{
				ProcessStatements(xmlElement);
			}
		}
		else if (xmlElement2 != null)
		{
			ProcessStatements(xmlElement2);
		}
	}

	private XmlElement GetObjectPathByPathId(string pathId)
	{
		return m_pathIdToObjectPathMap[pathId];
	}

	internal object GetObjectFromObjectPathId(string objectPathId)
	{
		if (m_pathIdToObjectMap.ContainsKey(objectPathId))
		{
			return m_pathIdToObjectMap[objectPathId];
		}
		if (!m_pathIdToObjectPathMap.ContainsKey(objectPathId))
		{
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
		}
		bool value = false;
		if (m_pathIdToCalculateStartedMap.TryGetValue(objectPathId, out value) && value)
		{
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
		}
		if (m_getObjectDepth > 10)
		{
			base.ServiceHost.SendTraceTag(8455833u, TraceLevel.Warning, "Recursive depth exceeds the max value. The depth is {0}", m_getObjectDepth);
			if (m_getObjectDepth == 11)
			{
				base.ServiceHost.SendTraceTag(8455834u, TraceLevel.Warning, "RequestXml: {0}", GetRequestMessageToLog());
			}
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
		}
		m_pathIdToCalculateStartedMap[objectPathId] = true;
		object obj = null;
		m_getObjectDepth++;
		try
		{
			List<string> uninitializedParentObjectPathIdsReverseOrder = GetUninitializedParentObjectPathIdsReverseOrder(objectPathId);
			for (int num = uninitializedParentObjectPathIdsReverseOrder.Count - 1; num >= 0; num--)
			{
				GetObjectFromObjectPathId(uninitializedParentObjectPathIdsReverseOrder[num]);
			}
			XmlElement xe = m_pathIdToObjectPathMap[objectPathId];
			obj = GetObjectFromObjectPath(xe);
			if (obj is IDisposable item)
			{
				m_pendingDisposableQueue.Add(item);
			}
			AddRequestedObject(obj);
			m_pathIdToObjectMap[objectPathId] = obj;
			return obj;
		}
		catch (Exception)
		{
			m_pathIdToCalculateStartedMap[objectPathId] = false;
			throw;
		}
		finally
		{
			m_getObjectDepth--;
		}
	}

	private List<string> GetUninitializedParentObjectPathIdsReverseOrder(string objectPathId)
	{
		List<string> list = new List<string>();
		string text = objectPathId;
		bool flag = false;
		for (int i = 0; i < 100000; i++)
		{
			if (flag)
			{
				break;
			}
			if (!m_pathIdToObjectPathMap.TryGetValue(objectPathId, out var value))
			{
				base.ServiceHost.SendTraceTag(8462859u, TraceLevel.Warning, "Unknown object path id {0} in request {1}", objectPathId, GetRequestMessageToLog());
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
			}
			string text2 = null;
			bool flag2;
			switch (value.Name)
			{
			case "Property":
				text2 = Utility.GetAttributeValue(value, "ParentId");
				flag2 = true;
				break;
			case "Method":
				text2 = Utility.GetAttributeValue(value, "ParentId");
				flag2 = true;
				break;
			case "StaticProperty":
			case "Identity":
			case "StaticMethod":
			case "Constructor":
				flag2 = false;
				break;
			default:
				base.ServiceHost.SendTraceTag(8462860u, TraceLevel.Warning, "Unknown element {0} in request {1}", value.Name, GetRequestMessageToLog());
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
			}
			if (!flag2 || m_pathIdToObjectMap.ContainsKey(text2))
			{
				flag = true;
				break;
			}
			if (text2 == text)
			{
				base.ServiceHost.SendTraceTag(8462861u, TraceLevel.Warning, "Circular reference for objectPathId {0} in request {1}", text, GetRequestMessageToLog());
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
			}
			list.Add(text2);
			objectPathId = text2;
		}
		if (!flag)
		{
			base.ServiceHost.SendTraceTag(8462862u, TraceLevel.Warning, "Cannot find all parent elements for object path {0}, within {1} loops for request {2}", text, 100000, GetRequestMessageToLog());
			throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
		}
		return list;
	}

	private object GetObjectFromObjectPath(XmlElement xe)
	{
		object obj = null;
		if (xe.Name == "Property")
		{
			string attributeValue = Utility.GetAttributeValue(xe, "ParentId");
			obj = GetObjectFromObjectPathId(attributeValue);
			if (obj == null)
			{
				ThrowNullReference(GetObjectStackTrace(attributeValue));
			}
			string attributeValue2 = Utility.GetAttributeValue(xe, "Name");
			obj = InvokeGetProperty(obj, attributeValue2);
		}
		else if (xe.Name == "StaticProperty")
		{
			string attributeValue3 = Utility.GetAttributeValue(xe, "TypeId");
			string attributeValue4 = Utility.GetAttributeValue(xe, "Name");
			obj = InvokeStaticGetProperty(attributeValue3, attributeValue4);
		}
		else if (xe.Name == "Method")
		{
			string attributeValue5 = Utility.GetAttributeValue(xe, "ParentId");
			obj = GetObjectFromObjectPathId(attributeValue5);
			if (obj == null)
			{
				ThrowNullReference(GetObjectStackTrace(attributeValue5));
			}
			string attributeValue6 = Utility.GetAttributeValue(xe, "Name");
			obj = InvokeMethod(obj, attributeValue6, ((XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager))?.ChildNodes, out var isVoid);
			if (isVoid)
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestVoidMethod"));
			}
		}
		else if (xe.Name == "Identity")
		{
			string attributeValue7 = Utility.GetAttributeValue(xe, "Name");
			obj = GetObjectFromObjectIdentity(attributeValue7);
		}
		else if (xe.Name == "StaticMethod")
		{
			string attributeValue8 = Utility.GetAttributeValue(xe, "Name");
			string attributeValue9 = Utility.GetAttributeValue(xe, "TypeId");
			obj = InvokeStaticMethod(attributeValue9, attributeValue8, ((XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager))?.ChildNodes, out var isVoid2);
			if (isVoid2)
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestVoidMethod"));
			}
		}
		else
		{
			if (!(xe.Name == "Constructor"))
			{
				throw new InvalidClientQueryException(Resources.GetString("ClientRequestInvalidRequestGenericError"));
			}
			string attributeValue10 = Utility.GetAttributeValue(xe, "TypeId");
			obj = InvokeConstructor(attributeValue10, ((XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager))?.ChildNodes);
		}
		return obj;
	}

	private string GetObjectStackTrace(string objectPathId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlElement xmlElement = null;
		while ((xmlElement = GetObjectPathByPathId(objectPathId)) != null)
		{
			if (xmlElement.Name == "Property")
			{
				string attributeValue = Utility.GetAttributeValue(xmlElement, "Name");
				stringBuilder.AppendLine(attributeValue);
				objectPathId = Utility.GetAttributeValue(xmlElement, "ParentId");
				continue;
			}
			if (xmlElement.Name == "StaticProperty")
			{
				string attributeValue2 = Utility.GetAttributeValue(xmlElement, "TypeId");
				Guid typeId = new Guid(attributeValue2);
				string attributeValue3 = Utility.GetAttributeValue(xmlElement, "Name");
				ServerStub serverStub = GetServerStub(typeId);
				stringBuilder.AppendLine(serverStub.TargetType.FullName + "." + attributeValue3);
				break;
			}
			if (xmlElement.Name == "Method")
			{
				string attributeValue4 = Utility.GetAttributeValue(xmlElement, "Name");
				stringBuilder.AppendLine(attributeValue4);
				objectPathId = Utility.GetAttributeValue(xmlElement, "ParentId");
				continue;
			}
			if (xmlElement.Name == "StaticMethod")
			{
				string attributeValue5 = Utility.GetAttributeValue(xmlElement, "Name");
				string attributeValue6 = Utility.GetAttributeValue(xmlElement, "TypeId");
				Guid typeId2 = new Guid(attributeValue6);
				ServerStub serverStub2 = GetServerStub(typeId2);
				stringBuilder.AppendLine(serverStub2.TargetType.FullName + "." + attributeValue5);
			}
			else if (xmlElement.Name == "Constructor")
			{
				string attributeValue7 = Utility.GetAttributeValue(xmlElement, "TypeId");
				Guid typeId3 = new Guid(attributeValue7);
				ServerStub serverStub3 = GetServerStub(typeId3);
				stringBuilder.AppendLine("new " + serverStub3.TargetType.FullName + "()");
			}
			break;
		}
		return stringBuilder.ToString();
	}

	private void ThrowNullReference(string objectStackTrace)
	{
		throw new ClientServiceException(Resources.GetString("ClientRequestNullObject", objectStackTrace));
	}

	internal object GetObjectFromObjectIdentity(string identity)
	{
		ParseObjectIdentity(identity, out var factoryTypeId, out var objectIdentity);
		ClientCallableObjectFactory objectFactory = GetObjectFactory(factoryTypeId);
		return objectFactory.GetObjectByIdWithMonitoredScope(objectIdentity, m_proxyContext);
	}

	private void ParseObjectIdentity(string identity, out Guid factoryTypeId, out string objectIdentity)
	{
		if (string.IsNullOrWhiteSpace(identity))
		{
			base.ServiceHost.SendTraceTag(6129870u, TraceLevel.Warning, "Input object identity is '{0}', this is not a valid object identity", identity);
			throw new InvalidClientQueryException(Resources.GetString("InvalidObjectIdentity", identity));
		}
		int num = identity.IndexOf(':');
		if (num <= 0)
		{
			base.ServiceHost.SendTraceTag(6129871u, TraceLevel.Warning, "Input object identity is '{0}', it does not have factoryTypeId", identity);
			throw new InvalidClientQueryException(Resources.GetString("InvalidObjectIdentity", identity));
		}
		int num2 = identity.IndexOf('|');
		if (num2 >= 0)
		{
			string text = identity.Substring(0, num2);
			base.ServiceHost.SendTraceTag(6129872u, TraceLevel.Warning, "Found correlationid '{0}' as part of identity", text);
		}
		num2++;
		if (!Guid.TryParse(identity.Substring(num2, num - num2), out factoryTypeId))
		{
			throw new InvalidClientQueryException(Resources.GetString("InvalidObjectIdentity", identity));
		}
		objectIdentity = identity.Substring(num + 1);
	}

	internal string GetObjectIdentity(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		ServerStub serverStub = GetServerStub(value.GetType());
		string objectIdentity = serverStub.GetObjectIdentity(value);
		return Utility.AddCorrelationIdToObjectId(objectIdentity, base.ServiceHost.TraceCorrelationId);
	}

	private object InvokeStaticMethod(string typeId, string methodName, XmlNodeList xmlargs, out bool isVoid)
	{
		Guid typeId2 = new Guid(typeId);
		ServerStub serverStub = GetServerStub(typeId2);
		return serverStub.InvokeStaticMethodWithMonitoredScope(methodName, xmlargs, m_proxyContext, out isVoid);
	}

	private object InvokeMethod(object obj, string methodName, XmlNodeList xmlargs, out bool isVoid)
	{
		Type type = obj.GetType();
		ServerStub serverStub = GetServerStub(type);
		obj = serverStub.InvokeMethodWithMonitoredScope(obj, methodName, xmlargs, m_proxyContext, out isVoid);
		return obj;
	}

	private object InvokeConstructor(string typeId, XmlNodeList xmlargs)
	{
		object obj = null;
		Guid typeId2 = new Guid(typeId);
		ServerStub serverStub = GetServerStub(typeId2);
		return serverStub.InvokeConstructorWithMonitoredScope(xmlargs, m_proxyContext);
	}

	private void CheckObjectVersionForMethod(string objectPathId, object obj, string methodName, string expectedObjectVersion)
	{
		if (m_pathIdToVersionCheckedMap.ContainsKey(objectPathId))
		{
			return;
		}
		Type type = obj.GetType();
		ServerStub serverStub = GetServerStub(type);
		if (serverStub.ShouldCheckObjectVersionForMethod(methodName))
		{
			string objectVersion = serverStub.GetObjectVersion(obj);
			if (expectedObjectVersion != objectVersion)
			{
				throw new VersionConflictException(Resources.GetString("ClientRequestObjectVersionNotMatch"));
			}
			m_pathIdToVersionCheckedMap[objectPathId] = true;
		}
	}

	private object InvokeGetProperty(object obj, string propName)
	{
		Type type = obj.GetType();
		ServerStub serverStub = ProxyMap.GetServerStub(type, m_serviceSurrogate);
		if (serverStub != null)
		{
			obj = serverStub.GetPropertyWithMonitoredScope(obj, propName, m_proxyContext);
			return obj;
		}
		ValueTypeConverter valueTypeConverter = ProxyMap.GetValueTypeConverter(type, m_serviceSurrogate);
		if (valueTypeConverter != null)
		{
			obj = valueTypeConverter.GetPropertyWithMonitoredScope(obj, propName, m_proxyContext);
			return obj;
		}
		throw new ServerProxyNotFoundException(type);
	}

	private object InvokeStaticGetProperty(string typeId, string propName)
	{
		Guid typeId2 = new Guid(typeId);
		ServerStub serverStub = GetServerStub(typeId2);
		return serverStub.GetStaticPropertyWithMonitoredScope(propName, m_proxyContext);
	}

	private ServerStub GetServerStub(Type type)
	{
		ServerStub serverStub = ProxyMap.GetServerStub(type, m_serviceSurrogate);
		if (serverStub == null)
		{
			throw new ServerProxyNotFoundException(type);
		}
		return serverStub;
	}

	private ServerStub GetServerStub(Guid typeId)
	{
		ServerStub serverStub = ProxyMap.GetServerStub(typeId, m_serviceSurrogate);
		if (serverStub == null)
		{
			throw new ServerProxyNotFoundException(typeId);
		}
		return serverStub;
	}

	private ClientCallableObjectFactory GetObjectFactory(Guid factoryTypeId)
	{
		if (m_objectFactories == null)
		{
			m_objectFactories = new Dictionary<Guid, ClientCallableObjectFactory>();
		}
		ClientCallableObjectFactory value = null;
		if (m_objectFactories.TryGetValue(factoryTypeId, out value))
		{
			return value;
		}
		value = ProxyMap.CreateObjectFactory(factoryTypeId, m_serviceSurrogate);
		if (value == null)
		{
			throw new ServerProxyNotFoundException(factoryTypeId);
		}
		value.Init(GetObjectIdHints(factoryTypeId));
		m_objectFactories[factoryTypeId] = value;
		return value;
	}

	private string[] GetObjectIdHints(Guid factoryTypeId)
	{
		return new string[0];
	}

	private WriterSnapshot TakeWriterSnapshot()
	{
		WriterSnapshot writerSnapshot = new WriterSnapshot();
		writerSnapshot.JsonWriterSnapshot = m_writer.TakeSnapshot();
		writerSnapshot.WriterBufferLength = m_sb.Length;
		return writerSnapshot;
	}

	private void RestoreWriterSnapshot(WriterSnapshot snapshot)
	{
		m_writer.RestoreToSnapshot(snapshot.JsonWriterSnapshot);
		m_sb.Length = snapshot.WriterBufferLength;
	}

	private bool EvaluateConditionalClause(XmlElement xe)
	{
		object obj = ((xe.ChildNodes.Count != 0) ? EvaluateExpressionWithContextParameters(GetChildElement(xe, 0), null) : DataConverter.ToObject(xe, m_proxyContext));
		if (obj is bool)
		{
			return (bool)obj;
		}
		throw new InvalidClientQueryException();
	}

	internal bool TryEvaluateExpressionUsingCurrentEvaluationContext(XmlElement xe, out object value)
	{
		value = null;
		if (xe == null)
		{
			return false;
		}
		if (EvaluationParametersStack.Count == 0)
		{
			return false;
		}
		Dictionary<string, object> parameters = EvaluationParametersStack.Peek();
		switch (xe.Name)
		{
		case "AND":
		case "OR":
		case "GT":
		case "GE":
		case "LT":
		case "LE":
		case "EQ":
		case "NE":
		case "NOT":
		case "ExpressionProperty":
		case "ExpressionMethod":
		case "ExpressionParameter":
		case "ExpressionConvert":
		case "ExpressionTypeIs":
			value = EvaluateExpression(xe, parameters);
			return true;
		default:
			return false;
		}
	}

	internal object EvaluateExpressionWithContextParameters(XmlElement xe, Dictionary<string, object> parameters)
	{
		EvaluationParametersStack.Push(parameters);
		try
		{
			return EvaluateExpression(xe, parameters);
		}
		finally
		{
			EvaluationParametersStack.Pop();
		}
	}

	private object EvaluateExpression(XmlElement xe, Dictionary<string, object> parameters)
	{
		switch (xe.Name)
		{
		case "AND":
		{
			object obj12 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			bool flag6 = false;
			bool flag7 = false;
			if (obj12 is bool flag8)
			{
				if (!flag8)
				{
					return false;
				}
				object obj13 = EvaluateExpression(GetChildElement(xe, 1), parameters);
				if (!(obj13 is bool flag9))
				{
					base.ServiceHost.SendTraceTag(1855642u, TraceLevel.Error, "The right expression value {0} is not boolean. Expression is {1}.", obj13, xe.OuterXml);
					throw new InvalidClientQueryException();
				}
				return flag8 && flag9;
			}
			base.ServiceHost.SendTraceTag(1855643u, TraceLevel.Error, "The left expression value {0} is not boolean. Expression is {1}.", obj12, xe.OuterXml);
			throw new InvalidClientQueryException();
		}
		case "OR":
		{
			object obj9 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			bool flag = false;
			bool flag2 = false;
			if (obj9 is bool flag3)
			{
				if (flag3)
				{
					return true;
				}
				object obj10 = EvaluateExpression(GetChildElement(xe, 1), parameters);
				if (!(obj10 is bool flag4))
				{
					base.ServiceHost.SendTraceTag(1855644u, TraceLevel.Error, "The right expression value {0} is not boolean. The expression is {1}.", obj10, xe.OuterXml);
					throw new InvalidClientQueryException();
				}
				return flag3 || flag4;
			}
			base.ServiceHost.SendTraceTag(1855645u, TraceLevel.Error, "The left expression value {0} is not boolean. The expression is {1}.", obj9, xe.OuterXml);
			throw new InvalidClientQueryException();
		}
		case "GT":
		case "GE":
		case "LT":
		case "LE":
		{
			object left = EvaluateExpression(GetChildElement(xe, 0), parameters);
			object right = EvaluateExpression(GetChildElement(xe, 1), parameters);
			int num = RequestProcessor.ObjectsCompare(left, right);
			return (xe.Name == "GT" && num > 0) || (xe.Name == "GE" && num >= 0) || (xe.Name == "LT" && num < 0) || (xe.Name == "LE" && num <= 0);
		}
		case "EQ":
		{
			object obj3 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			object obj4 = EvaluateExpression(GetChildElement(xe, 1), parameters);
			return RequestProcessor.ObjectsEqual(obj3, obj4);
		}
		case "NE":
		{
			object obj5 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			object obj6 = EvaluateExpression(GetChildElement(xe, 1), parameters);
			return !RequestProcessor.ObjectsEqual(obj5, obj6);
		}
		case "ExpressionConstant":
			return DataConverter.ToObject(xe, m_proxyContext);
		case "NOT":
		{
			object obj11 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			if (obj11 is bool flag5)
			{
				return !flag5;
			}
			base.ServiceHost.SendTraceTag(1855646u, TraceLevel.Error, "The expression value {0} is not boolean. The expression is {1}", obj11, xe.OuterXml);
			throw new InvalidClientQueryException();
		}
		case "ExpressionProperty":
		{
			object obj2 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			string attributeValue3 = Utility.GetAttributeValue(xe, "Name");
			if (attributeValue3 == "ServerObjectIsNull")
			{
				return obj2 == null;
			}
			return InvokeGetProperty(obj2, attributeValue3);
		}
		case "StaticProperty":
		{
			string attributeValue = Utility.GetAttributeValue(xe, "Name");
			string attributeValue2 = Utility.GetAttributeValue(xe, "TypeId");
			return InvokeStaticGetProperty(attributeValue2, attributeValue);
		}
		case "ExpressionMethod":
		{
			object obj8 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			string attributeValue4 = Utility.GetAttributeValue(xe, "Name");
			XmlElement xmlElement = (XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager);
			bool isVoid = false;
			obj8 = InvokeMethod(obj8, attributeValue4, xmlElement?.ChildNodes, out isVoid);
			if (isVoid)
			{
				base.ServiceHost.SendTraceTag(1855647u, TraceLevel.Error, "The method {0} does not return value.", attributeValue4);
				throw new InvalidClientQueryException();
			}
			return obj8;
		}
		case "ExpressionStaticMethod":
		{
			string attributeValue6 = Utility.GetAttributeValue(xe, "Name");
			string attributeValue7 = Utility.GetAttributeValue(xe, "TypeId");
			XmlElement xmlElement2 = (XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager);
			bool isVoid2 = false;
			object result = InvokeStaticMethod(attributeValue7, attributeValue6, xmlElement2?.ChildNodes, out isVoid2);
			if (isVoid2)
			{
				base.ServiceHost.SendTraceTag(1855648u, TraceLevel.Error, "The method {0} does not return value.", attributeValue6);
				throw new InvalidClientQueryException();
			}
			return result;
		}
		case "ExpressionParameter":
		{
			string attributeValue5 = Utility.GetAttributeValue(xe, "Name");
			if (parameters == null || !parameters.ContainsKey(attributeValue5))
			{
				base.ServiceHost.SendTraceTag(1855649u, TraceLevel.Error, "The parameter {0} does not exists.", attributeValue5);
				throw new InvalidClientQueryException();
			}
			return parameters[attributeValue5];
		}
		case "ExpressionTypeIs":
		{
			Type typeFromTypeOrTypeIdAttribute2 = Utility.GetTypeFromTypeOrTypeIdAttribute(xe, base.ServiceHost);
			object obj7 = EvaluateExpression(GetChildElement(xe, 0), parameters);
			if (obj7 == null)
			{
				return false;
			}
			return typeFromTypeOrTypeIdAttribute2.IsAssignableFrom(obj7.GetType());
		}
		case "ExpressionConvert":
		{
			Type typeFromTypeOrTypeIdAttribute = Utility.GetTypeFromTypeOrTypeIdAttribute(xe, base.ServiceHost);
			object obj = EvaluateExpression(GetChildElement(xe, 0), parameters);
			if (xe.Attributes["Type"] != null)
			{
				string value = xe.Attributes["Type"].Value;
				switch (value)
				{
				case "Boolean":
					CheckConvertNull(obj);
					return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
				case "Byte":
					CheckConvertNull(obj);
					return Convert.ToByte(obj, CultureInfo.InvariantCulture);
				case "SByte":
					CheckConvertNull(obj);
					return Convert.ToSByte(obj, CultureInfo.InvariantCulture);
				case "Char":
					CheckConvertNull(obj);
					return Convert.ToChar(obj, CultureInfo.InvariantCulture);
				case "Int16":
					CheckConvertNull(obj);
					return Convert.ToInt16(obj, CultureInfo.InvariantCulture);
				case "UInt16":
					CheckConvertNull(obj);
					return Convert.ToUInt16(obj, CultureInfo.InvariantCulture);
				case "Int32":
					CheckConvertNull(obj);
					return Convert.ToInt32(obj, CultureInfo.InvariantCulture);
				case "UInt32":
					CheckConvertNull(obj);
					return Convert.ToUInt32(obj, CultureInfo.InvariantCulture);
				case "Int64":
					CheckConvertNull(obj);
					return Convert.ToInt64(obj, CultureInfo.InvariantCulture);
				case "UInt64":
					CheckConvertNull(obj);
					return Convert.ToUInt64(obj, CultureInfo.InvariantCulture);
				case "DateTime":
					CheckConvertNull(obj);
					return Convert.ToDateTime(obj, CultureInfo.InvariantCulture);
				case "Single":
					CheckConvertNull(obj);
					return Convert.ToSingle(obj, CultureInfo.InvariantCulture);
				case "Double":
					CheckConvertNull(obj);
					return Convert.ToDouble(obj, CultureInfo.InvariantCulture);
				case "String":
					return Convert.ToString(obj, CultureInfo.InvariantCulture);
				case "Decimal":
					CheckConvertNull(obj);
					return Convert.ToDecimal(obj, CultureInfo.InvariantCulture);
				default:
					base.ServiceHost.SendTraceTag(1855650u, TraceLevel.Error, "Cannot find type for type {0}", value);
					throw new InvalidClientQueryException();
				}
			}
			if (obj == null || typeFromTypeOrTypeIdAttribute.IsAssignableFrom(obj.GetType()))
			{
				return obj;
			}
			base.ServiceHost.SendTraceTag(1855651u, TraceLevel.Error, "Cannot case value to {0}", typeFromTypeOrTypeIdAttribute.FullName);
			throw new InvalidCastException();
		}
		default:
			base.ServiceHost.SendTraceTag(1855680u, TraceLevel.Error, "Cannot evaluate expression {0}", xe.OuterXml);
			throw new InvalidClientQueryException();
		}
	}

	internal Expression GetExpression(XmlElement xe, ParameterExpression p)
	{
		switch (xe.Name)
		{
		case "AND":
		case "OR":
		case "GT":
		case "GE":
		case "LT":
		case "LE":
		case "EQ":
		case "NE":
		{
			Expression expression6 = GetExpression(GetChildElement(xe, 0), p);
			Expression expression7 = GetExpression(GetChildElement(xe, 1), p);
			return Expression.MakeBinary(GetExpressionType(xe.Name), expression6, expression7);
		}
		case "ExpressionConstant":
		{
			object obj = DataConverter.ToObject(xe, m_proxyContext);
			return Expression.Constant(obj, (obj == null) ? typeof(object) : obj.GetType());
		}
		case "NOT":
		{
			Expression expression5 = GetExpression(GetChildElement(xe, 0), p);
			return Expression.Not(expression5);
		}
		case "ExpressionProperty":
		{
			Expression expression3 = GetExpression(GetChildElement(xe, 0), p);
			string attributeValue2 = Utility.GetAttributeValue(xe, "Name");
			if (attributeValue2 == "ServerObjectIsNull")
			{
				return Expression.MakeBinary(ExpressionType.Equal, expression3, Expression.Constant(null, typeof(object)));
			}
			PropertyInfo property = RequestProcessor.GetProperty(expression3, attributeValue2, m_proxyContext);
			return Expression.MakeMemberAccess(expression3, property);
		}
		case "StaticProperty":
		{
			string attributeValue6 = Utility.GetAttributeValue(xe, "Name");
			string attributeValue7 = Utility.GetAttributeValue(xe, "TypeId");
			PropertyInfo staticProperty = GetStaticProperty(attributeValue7, attributeValue6, m_proxyContext);
			return Expression.MakeMemberAccess(null, staticProperty);
		}
		case "ExpressionMethod":
		{
			Expression expression4 = GetExpression(GetChildElement(xe, 0), p);
			string attributeValue3 = Utility.GetAttributeValue(xe, "Name");
			XmlElement xmlElement = (XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager);
			MethodInfo method = GetMethod(expression4, attributeValue3, m_proxyContext);
			return Expression.Call(expression4, method, (from XmlElement e in xmlElement?.ChildNodes
				select GetExpression(e, p)).ToArray());
		}
		case "ExpressionStaticMethod":
		{
			string attributeValue4 = Utility.GetAttributeValue(xe, "Name");
			string attributeValue5 = Utility.GetAttributeValue(xe, "TypeId");
			XmlElement xmlElement2 = (XmlElement)xe.SelectSingleNode("cq:Parameters", NamespaceManager);
			MethodInfo staticMethod = GetStaticMethod(attributeValue5, attributeValue4, m_proxyContext);
			return Expression.Call(staticMethod, (from XmlElement e in xmlElement2?.ChildNodes
				select GetExpression(e, p)).ToArray());
		}
		case "ExpressionParameter":
		{
			string attributeValue = Utility.GetAttributeValue(xe, "Name");
			if (attributeValue == p.Name)
			{
				return p;
			}
			base.ServiceHost.SendTraceTag(1855681u, TraceLevel.Error, "Unknown parameter {0} as it does not match the parameter {1}", attributeValue, p.Name);
			throw new InvalidClientQueryException();
		}
		case "ExpressionTypeIs":
		{
			Type typeFromTypeOrTypeIdAttribute2 = Utility.GetTypeFromTypeOrTypeIdAttribute(xe, base.ServiceHost);
			Expression expression2 = GetExpression(GetChildElement(xe, 0), p);
			return Expression.TypeIs(expression2, typeFromTypeOrTypeIdAttribute2);
		}
		case "ExpressionConvert":
		{
			Type typeFromTypeOrTypeIdAttribute = Utility.GetTypeFromTypeOrTypeIdAttribute(xe, base.ServiceHost);
			Expression expression = GetExpression(GetChildElement(xe, 0), p);
			return Expression.Convert(expression, typeFromTypeOrTypeIdAttribute);
		}
		default:
			base.ServiceHost.SendTraceTag(1855682u, TraceLevel.Error, "Cannot handle expression {0}", xe.OuterXml);
			throw new InvalidClientQueryException();
		}
	}

	private ExpressionType GetExpressionType(string op)
	{
		return op switch
		{
			"AND" => ExpressionType.AndAlso, 
			"OR" => ExpressionType.OrElse, 
			"GT" => ExpressionType.GreaterThan, 
			"GE" => ExpressionType.GreaterThanOrEqual, 
			"LT" => ExpressionType.LessThan, 
			"LE" => ExpressionType.LessThanOrEqual, 
			"EQ" => ExpressionType.Equal, 
			"NE" => ExpressionType.NotEqual, 
			_ => throw new InvalidClientQueryException(), 
		};
	}

	private static void CheckConvertNull(object obj)
	{
		if (obj == null)
		{
			throw new ClientServiceException(Resources.GetString("ClientRequestCannotConvertNullToValue"));
		}
	}

	private XmlElement GetChildElement(XmlElement xe, int i)
	{
		XmlElement childElement = Utility.GetChildElement(xe, i);
		if (childElement == null)
		{
			throw new InvalidClientQueryException();
		}
		return childElement;
	}

	internal string AddOutputAttachmentStream(Stream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (m_ouputStreams == null)
		{
			m_ouputStreams = new List<AttachmentStream>();
		}
		for (int i = 0; i < m_ouputStreams.Count; i++)
		{
			if (object.ReferenceEquals(m_ouputStreams[i], stream))
			{
				return m_ouputStreams[i].Id;
			}
		}
		string text = "http://sharepoint.microsoft.com/client/attachment/" + m_ouputStreams.Count.ToString(CultureInfo.InvariantCulture) + "/" + DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture);
		m_ouputStreams.Add(new AttachmentStream
		{
			Id = text,
			Stream = stream
		});
		return text;
	}

	internal Stream GetInputAttachmentStreamAndRemoveFromContext(string streamId)
	{
		if (m_mimeReader == null)
		{
			return null;
		}
		ChunkStreamBuilder value = null;
		if (m_streamsFromClient != null && m_streamsFromClient.TryGetValue(streamId, out value))
		{
			m_streamsFromClient.Remove(streamId);
			return value.CreateReadonlyStream();
		}
		while (m_mimeReader.ReadNextPart())
		{
			int maxBuffer = 1000;
			int remaining = 1000;
			string text = null;
			MimeHeaders mimeHeaders = m_mimeReader.ReadHeaders(maxBuffer, ref remaining);
			if (mimeHeaders.ContentID != null && !string.IsNullOrEmpty(mimeHeaders.ContentID.Value))
			{
				if (mimeHeaders.ContentID.Value.StartsWith("<", StringComparison.Ordinal) && mimeHeaders.ContentID.Value.EndsWith(">", StringComparison.Ordinal))
				{
					text = mimeHeaders.ContentID.Value.Substring(1, mimeHeaders.ContentID.Value.Length - 2);
				}
				text = "cid:" + text;
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidClientQueryException(Resources.GetString("InvalidContentIdInMimeMessage"));
			}
			if (mimeHeaders.ContentLength == null)
			{
				throw new InvalidClientQueryException(Resources.GetString("ContentLengthHeaderNotExist"));
			}
			Stream contentStream = m_mimeReader.GetContentStream(mimeHeaders.ContentLength.Length);
			if (text == streamId)
			{
				return contentStream;
			}
			base.ServiceHost.SendTraceTag(1406306u, TraceLevel.Warning, "Buffering MIME part " + text);
			if (m_streamsFromClient == null)
			{
				m_streamsFromClient = new Dictionary<string, ChunkStreamBuilder>();
			}
			value = new ChunkStreamBuilder();
			value.CopyFrom(contentStream);
			m_streamsFromClient[text] = value;
		}
		throw new InvalidClientQueryException(Resources.GetString("StreamNotExist", streamId));
	}

	public void Dispose()
	{
		if (m_peekReader != null)
		{
			m_peekReader.Close();
		}
		if (m_xmlReader != null)
		{
			m_xmlReader.Close();
		}
		if (m_inputStream != null)
		{
			m_inputStream.Dispose();
		}
		if (m_writer != null)
		{
			m_writer.Dispose();
		}
		if (m_mimeReader != null)
		{
			m_mimeReader.Close();
		}
		if (m_streamsFromClient != null)
		{
			foreach (ChunkStreamBuilder value in m_streamsFromClient.Values)
			{
				value.Close();
			}
			m_streamsFromClient = null;
		}
		if (m_ouputStreams == null)
		{
			return;
		}
		foreach (AttachmentStream ouputStream in m_ouputStreams)
		{
			if (ouputStream.Stream != null)
			{
				ouputStream.Stream.Dispose();
			}
		}
	}
}
