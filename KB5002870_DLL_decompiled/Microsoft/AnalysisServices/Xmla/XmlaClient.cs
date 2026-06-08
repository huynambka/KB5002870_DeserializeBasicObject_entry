using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Xml;

namespace Microsoft.AnalysisServices.Xmla;

public class XmlaClient
{
	private class Lock
	{
	}

	private enum CommandFormat
	{
		Unknown,
		Xml,
		Json
	}

	internal const string IntegrationDllStrongName = "Microsoft.AnalysisServices.SharePoint.Integration, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0";

	internal const string WCFXmlaClientClassName = "Microsoft.AnalysisServices.SharePoint.Integration.WCFXmlaClient";

	internal const string OnPremisesExternalChannelManifest = "Microsoft.DataProxy.NativeClient.dll.manifest";

	private const bool BeginSessionOnConnect = true;

	private const bool EndSessionOnDisconnect = true;

	internal const int ReadStreamBufferSize = 4096;

	internal const int MaxHttpConnections = 1000;

	internal const string LocaleIdentifierName = "LocaleIdentifier";

	private const string PropertyListName = "PropertyList";

	protected const string ActivityIDPropertyName = "DbpropMsmdActivityID";

	protected const string RequestIDPropertyName = "DbpropMsmdRequestID";

	protected const string CurrentActivityIDPropertyName = "DbpropMsmdCurrentActivityID";

	protected const string RequestMemoryLimitPropertyName = "DbPropmsmdRequestMemoryLimit";

	private const string VersionSequenceNumber = "500";

	private static Type wcfXmlaClientType;

	private static object clientInstance;

	protected internal static readonly TraceSwitch TRACESWITCH;

	internal static int HttpStreamBufferSize;

	internal static int BufferSizeForNetworkStream;

	private static int EndSessionTimeout;

	private string sessionID;

	private Guid activityID = Guid.Empty;

	private bool connected;

	internal bool captureXml;

	private StringCollection captureLog;

	private BufferedStream networkStream;

	internal XmlaStream xmlaStream;

	private TcpClient tcpClient;

	private ConnectionInfo connInfo;

	private IdentityTransferToken identityTransferToken;

	internal XmlWriter writer;

	internal XmlReader reader;

	internal StringWriter logEntry;

	private NamespacesMgr namespacesManager;

	private NameTable nameTable;

	private ConnectionState connectionState;

	private readonly Lock lockForCloseAll = new Lock();

	private bool userOpened;

	private CookieContainer cookieContainer;

	private bool supportsActivityIDAndRequestID;

	private bool supportsCurrentActivityID;

	private bool isCompressionEnabled;

	private static readonly byte[] preSessionID;

	private static readonly byte[] preDatabaseName;

	private static readonly byte[] preDatabaseID;

	private static readonly byte[] preReadWriteMode;

	private static readonly byte[] preAbfContent;

	private static readonly byte[] localeBegin;

	private static readonly byte[] localeEnd;

	private static readonly byte[] activityIDBegin;

	private static readonly byte[] activityIDEnd;

	private static readonly byte[] requestIDBegin;

	private static readonly byte[] requestIDEnd;

	private static readonly byte[] currentActivityIDBegin;

	private static readonly byte[] currentActivityIDEnd;

	private static readonly byte[] endContent;

	internal bool IsConnected => connected;

	public bool IsCompressionEnabled
	{
		get
		{
			return isCompressionEnabled;
		}
		set
		{
			isCompressionEnabled = value;
			if (xmlaStream != null)
			{
				xmlaStream.IsCompressionEnabled = value;
			}
		}
	}

	public string SessionID
	{
		get
		{
			return sessionID;
		}
		set
		{
			sessionID = value;
			if (xmlaStream != null)
			{
				xmlaStream.SessionID = sessionID;
			}
		}
	}

	public ConnectionInfo ConnectionInfo => connInfo;

	public IdentityTransferToken IdentityTransferToken
	{
		get
		{
			return identityTransferToken;
		}
		set
		{
			identityTransferToken = value;
		}
	}

	public string TransportCapabilities
	{
		get
		{
			CheckConnection();
			if (xmlaStream == null)
			{
				throw new InvalidOperationException(XmlaSR.NotConnected);
			}
			TransportCapabilitiesAwareXmlaStream transportCapabilitiesAwareXmlaStream = (TransportCapabilitiesAwareXmlaStream)((CompressedStream)xmlaStream).BaseXmlaStream;
			return transportCapabilitiesAwareXmlaStream.GetTransportCapabilitiesString();
		}
		set
		{
			CheckConnection();
			if (xmlaStream == null)
			{
				throw new InvalidOperationException(XmlaSR.NotConnected);
			}
			TransportCapabilitiesAwareXmlaStream transportCapabilitiesAwareXmlaStream = (TransportCapabilitiesAwareXmlaStream)((CompressedStream)xmlaStream).BaseXmlaStream;
			transportCapabilitiesAwareXmlaStream.SetTransportCapabilities(value);
		}
	}

	public string RequestDataType
	{
		get
		{
			CheckConnection();
			if (xmlaStream == null)
			{
				throw new InvalidOperationException(XmlaSR.NotConnected);
			}
			TcpStream tcpStream = (TcpStream)(TransportCapabilitiesAwareXmlaStream)((CompressedStream)xmlaStream).BaseXmlaStream;
			return DataTypes.GetDataTypeFromEnum(tcpStream.GetRequestDataType());
		}
		set
		{
			CheckConnection();
			if (xmlaStream == null)
			{
				throw new InvalidOperationException(XmlaSR.NotConnected);
			}
			TcpStream tcpStream = (TcpStream)(TransportCapabilitiesAwareXmlaStream)((CompressedStream)xmlaStream).BaseXmlaStream;
			tcpStream.SetRequestDataType(DataTypes.GetDataTypeFromString(value));
		}
	}

	public string ResponseDataType
	{
		get
		{
			CheckConnection();
			if (xmlaStream == null)
			{
				throw new InvalidOperationException(XmlaSR.NotConnected);
			}
			TcpStream tcpStream = (TcpStream)(TransportCapabilitiesAwareXmlaStream)((CompressedStream)xmlaStream).BaseXmlaStream;
			return DataTypes.GetDataTypeFromEnum(tcpStream.GetResponseDataType());
		}
	}

	internal bool SupportsActivityIDAndRequestID
	{
		get
		{
			return supportsActivityIDAndRequestID;
		}
		set
		{
			supportsActivityIDAndRequestID = value;
		}
	}

	internal bool SupportsCurrentActivityID => supportsCurrentActivityID;

	internal bool IsReaderDetached
	{
		get
		{
			if (reader is XmlaReader xmlaReader)
			{
				return xmlaReader.IsReaderDetached;
			}
			return false;
		}
	}

	internal bool CaptureXml
	{
		get
		{
			return captureXml;
		}
		set
		{
			captureXml = value;
		}
	}

	internal StringCollection CaptureLog => captureLog;

	internal static object InvokeMemberFromWCFXmlaClientClass(string methodName, object[] invokeArgs)
	{
		if (wcfXmlaClientType == null || clientInstance == null)
		{
			Assembly assembly = Assembly.Load("Microsoft.AnalysisServices.SharePoint.Integration, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0");
			wcfXmlaClientType = assembly.GetType("Microsoft.AnalysisServices.SharePoint.Integration.WCFXmlaClient", throwOnError: true, ignoreCase: true);
			clientInstance = Activator.CreateInstance(wcfXmlaClientType);
		}
		return wcfXmlaClientType.InvokeMember(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, clientInstance, invokeArgs, CultureInfo.InvariantCulture);
	}

	internal void WCFConnect(string dataSource, string dataSourceVersion, ref string timeLastModified, ref string databaseId, ref string databaseName, ref string loginName, ref string serverEndpointAddress)
	{
		try
		{
			object[] array = new object[7] { dataSource, dataSourceVersion, timeLastModified, databaseId, databaseName, loginName, serverEndpointAddress };
			InvokeMemberFromWCFXmlaClientClass("WCFConnect", array);
			timeLastModified = Convert.ToString(array[2], CultureInfo.InvariantCulture);
			databaseId = Convert.ToString(array[3], CultureInfo.InvariantCulture);
			databaseName = Convert.ToString(array[4], CultureInfo.InvariantCulture);
			loginName = Convert.ToString(array[5], CultureInfo.InvariantCulture);
			serverEndpointAddress = Convert.ToString(array[6], CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			if (ex.InnerException == null)
			{
				throw new ConnectionException(XmlaSR.CannotConnect);
			}
			throw new ConnectionException(XmlaSR.CannotConnect, ex.InnerException);
		}
	}

	internal static void UlsWriterSetCurrentRequestCategoryToRequestProcessing()
	{
		InvokeMemberFromWCFXmlaClientClass("UlsWriterSetCurrentRequestCategoryToRequestProcessing", null);
	}

	internal static void UlsWriterLogException(Exception e)
	{
		try
		{
			object[] invokeArgs = new object[1] { e };
			InvokeMemberFromWCFXmlaClientClass("UlsWriterLogException", invokeArgs);
		}
		catch
		{
		}
	}

	internal static IDisposable CreateSPSite(string dataSource)
	{
		object[] invokeArgs = new object[1] { dataSource };
		return (IDisposable)InvokeMemberFromWCFXmlaClientClass("CreateSPSite", invokeArgs);
	}

	internal static Stream GetResponseStreamHelper(object spSite, Stream inStream, string serverEndpointAddress, string loginName, string databaseId, bool specificVersion, bool isFirstRequest, string userAgent, string applicationName, string userAddress, string requestFlags, string requestDataType, ref string responseFlags, ref string responseDataType, ref bool outdatedVersion)
	{
		object[] array = new object[15]
		{
			spSite, inStream, serverEndpointAddress, loginName, databaseId, specificVersion, isFirstRequest, userAgent, applicationName, userAddress,
			requestFlags, requestDataType, responseFlags, responseDataType, outdatedVersion
		};
		Stream result = (Stream)InvokeMemberFromWCFXmlaClientClass("GetResponseStreamHelper", array);
		responseFlags = Convert.ToString(array[12], CultureInfo.InvariantCulture);
		responseDataType = Convert.ToString(array[13], CultureInfo.InvariantCulture);
		outdatedVersion = Convert.ToBoolean(array[14], CultureInfo.InvariantCulture);
		return result;
	}

	static XmlaClient()
	{
		wcfXmlaClientType = null;
		clientInstance = null;
		TRACESWITCH = new TraceSwitch(typeof(XmlaClient).FullName, typeof(XmlaClient).FullName, TraceLevel.Off.ToString());
		HttpStreamBufferSize = 131072;
		BufferSizeForNetworkStream = 8192;
		EndSessionTimeout = 30000;
		preSessionID = new byte[489]
		{
			223, 255, 1, 176, 4, 254, 3, 49, 0, 46,
			0, 48, 0, 253, 6, 85, 0, 84, 0, 70,
			0, 45, 0, 49, 0, 54, 0, 0, 240, 41,
			104, 0, 116, 0, 116, 0, 112, 0, 58, 0,
			47, 0, 47, 0, 115, 0, 99, 0, 104, 0,
			101, 0, 109, 0, 97, 0, 115, 0, 46, 0,
			120, 0, 109, 0, 108, 0, 115, 0, 111, 0,
			97, 0, 112, 0, 46, 0, 111, 0, 114, 0,
			103, 0, 47, 0, 115, 0, 111, 0, 97, 0,
			112, 0, 47, 0, 101, 0, 110, 0, 118, 0,
			101, 0, 108, 0, 111, 0, 112, 0, 101, 0,
			47, 0, 240, 8, 69, 0, 110, 0, 118, 0,
			101, 0, 108, 0, 111, 0, 112, 0, 101, 0,
			239, 1, 0, 2, 248, 1, 240, 5, 120, 0,
			109, 0, 108, 0, 110, 0, 115, 0, 239, 0,
			3, 0, 246, 2, 14, 41, 104, 0, 116, 0,
			116, 0, 112, 0, 58, 0, 47, 0, 47, 0,
			115, 0, 99, 0, 104, 0, 101, 0, 109, 0,
			97, 0, 115, 0, 46, 0, 120, 0, 109, 0,
			108, 0, 115, 0, 111, 0, 97, 0, 112, 0,
			46, 0, 111, 0, 114, 0, 103, 0, 47, 0,
			115, 0, 111, 0, 97, 0, 112, 0, 47, 0,
			101, 0, 110, 0, 118, 0, 101, 0, 108, 0,
			111, 0, 112, 0, 101, 0, 47, 0, 240, 6,
			72, 0, 101, 0, 97, 0, 100, 0, 101, 0,
			114, 0, 239, 1, 0, 4, 245, 248, 3, 240,
			38, 117, 0, 114, 0, 110, 0, 58, 0, 115,
			0, 99, 0, 104, 0, 101, 0, 109, 0, 97,
			0, 115, 0, 45, 0, 109, 0, 105, 0, 99,
			0, 114, 0, 111, 0, 115, 0, 111, 0, 102,
			0, 116, 0, 45, 0, 99, 0, 111, 0, 109,
			0, 58, 0, 120, 0, 109, 0, 108, 0, 45,
			0, 97, 0, 110, 0, 97, 0, 108, 0, 121,
			0, 115, 0, 105, 0, 115, 0, 240, 1, 120,
			0, 240, 7, 83, 0, 101, 0, 115, 0, 115,
			0, 105, 0, 111, 0, 110, 0, 239, 5, 6,
			7, 248, 4, 240, 7, 120, 0, 109, 0, 108,
			0, 110, 0, 115, 0, 58, 0, 120, 0, 239,
			0, 8, 0, 246, 5, 14, 38, 117, 0, 114,
			0, 110, 0, 58, 0, 115, 0, 99, 0, 104,
			0, 101, 0, 109, 0, 97, 0, 115, 0, 45,
			0, 109, 0, 105, 0, 99, 0, 114, 0, 111,
			0, 115, 0, 111, 0, 102, 0, 116, 0, 45,
			0, 99, 0, 111, 0, 109, 0, 58, 0, 120,
			0, 109, 0, 108, 0, 45, 0, 97, 0, 110,
			0, 97, 0, 108, 0, 121, 0, 115, 0, 105,
			0, 115, 0, 240, 9, 83, 0, 101, 0, 115,
			0, 115, 0, 105, 0, 111, 0, 110, 0, 73,
			0, 100, 0, 239, 0, 0, 9, 246, 6
		};
		preDatabaseName = new byte[523]
		{
			240, 14, 109, 0, 117, 0, 115, 0, 116, 0,
			85, 0, 110, 0, 100, 0, 101, 0, 114, 0,
			115, 0, 116, 0, 97, 0, 110, 0, 100, 0,
			239, 1, 0, 10, 246, 7, 14, 1, 49, 0,
			245, 247, 247, 240, 4, 66, 0, 111, 0, 100,
			0, 121, 0, 239, 1, 0, 11, 248, 8, 240,
			7, 69, 0, 120, 0, 101, 0, 99, 0, 117,
			0, 116, 0, 101, 0, 239, 5, 0, 12, 248,
			9, 246, 2, 14, 38, 117, 0, 114, 0, 110,
			0, 58, 0, 115, 0, 99, 0, 104, 0, 101,
			0, 109, 0, 97, 0, 115, 0, 45, 0, 109,
			0, 105, 0, 99, 0, 114, 0, 111, 0, 115,
			0, 111, 0, 102, 0, 116, 0, 45, 0, 99,
			0, 111, 0, 109, 0, 58, 0, 120, 0, 109,
			0, 108, 0, 45, 0, 97, 0, 110, 0, 97,
			0, 108, 0, 121, 0, 115, 0, 105, 0, 115,
			0, 240, 7, 67, 0, 111, 0, 109, 0, 109,
			0, 97, 0, 110, 0, 100, 0, 239, 5, 0,
			13, 245, 248, 10, 240, 57, 104, 0, 116, 0,
			116, 0, 112, 0, 58, 0, 47, 0, 47, 0,
			115, 0, 99, 0, 104, 0, 101, 0, 109, 0,
			97, 0, 115, 0, 46, 0, 109, 0, 105, 0,
			99, 0, 114, 0, 111, 0, 115, 0, 111, 0,
			102, 0, 116, 0, 46, 0, 99, 0, 111, 0,
			109, 0, 47, 0, 97, 0, 110, 0, 97, 0,
			108, 0, 121, 0, 115, 0, 105, 0, 115, 0,
			115, 0, 101, 0, 114, 0, 118, 0, 105, 0,
			99, 0, 101, 0, 115, 0, 47, 0, 50, 0,
			48, 0, 48, 0, 51, 0, 47, 0, 101, 0,
			110, 0, 103, 0, 105, 0, 110, 0, 101, 0,
			240, 9, 73, 0, 109, 0, 97, 0, 103, 0,
			101, 0, 76, 0, 111, 0, 97, 0, 100, 0,
			239, 14, 0, 15, 248, 11, 246, 2, 14, 57,
			104, 0, 116, 0, 116, 0, 112, 0, 58, 0,
			47, 0, 47, 0, 115, 0, 99, 0, 104, 0,
			101, 0, 109, 0, 97, 0, 115, 0, 46, 0,
			109, 0, 105, 0, 99, 0, 114, 0, 111, 0,
			115, 0, 111, 0, 102, 0, 116, 0, 46, 0,
			99, 0, 111, 0, 109, 0, 47, 0, 97, 0,
			110, 0, 97, 0, 108, 0, 121, 0, 115, 0,
			105, 0, 115, 0, 115, 0, 101, 0, 114, 0,
			118, 0, 105, 0, 99, 0, 101, 0, 115, 0,
			47, 0, 50, 0, 48, 0, 48, 0, 51, 0,
			47, 0, 101, 0, 110, 0, 103, 0, 105, 0,
			110, 0, 101, 0, 240, 14, 65, 0, 108, 0,
			108, 0, 111, 0, 119, 0, 79, 0, 118, 0,
			101, 0, 114, 0, 119, 0, 114, 0, 105, 0,
			116, 0, 101, 0, 239, 0, 0, 16, 246, 12,
			14, 4, 116, 0, 114, 0, 117, 0, 101, 0,
			240, 12, 68, 0, 97, 0, 116, 0, 97, 0,
			98, 0, 97, 0, 115, 0, 101, 0, 78, 0,
			97, 0, 109, 0, 101, 0, 239, 14, 0, 17,
			245, 248, 13
		};
		preDatabaseID = new byte[29]
		{
			247, 240, 10, 68, 0, 97, 0, 116, 0, 97,
			0, 98, 0, 97, 0, 115, 0, 101, 0, 73,
			0, 68, 0, 239, 14, 0, 18, 248, 14
		};
		preReadWriteMode = new byte[286]
		{
			247, 240, 61, 104, 0, 116, 0, 116, 0, 112,
			0, 58, 0, 47, 0, 47, 0, 115, 0, 99,
			0, 104, 0, 101, 0, 109, 0, 97, 0, 115,
			0, 46, 0, 109, 0, 105, 0, 99, 0, 114,
			0, 111, 0, 115, 0, 111, 0, 102, 0, 116,
			0, 46, 0, 99, 0, 111, 0, 109, 0, 47,
			0, 97, 0, 110, 0, 97, 0, 108, 0, 121,
			0, 115, 0, 105, 0, 115, 0, 115, 0, 101,
			0, 114, 0, 118, 0, 105, 0, 99, 0, 101,
			0, 115, 0, 47, 0, 50, 0, 48, 0, 48,
			0, 56, 0, 47, 0, 101, 0, 110, 0, 103,
			0, 105, 0, 110, 0, 101, 0, 47, 0, 49,
			0, 48, 0, 48, 0, 240, 13, 82, 0, 101,
			0, 97, 0, 100, 0, 87, 0, 114, 0, 105,
			0, 116, 0, 101, 0, 77, 0, 111, 0, 100,
			0, 101, 0, 239, 19, 0, 20, 248, 15, 246,
			2, 14, 61, 104, 0, 116, 0, 116, 0, 112,
			0, 58, 0, 47, 0, 47, 0, 115, 0, 99,
			0, 104, 0, 101, 0, 109, 0, 97, 0, 115,
			0, 46, 0, 109, 0, 105, 0, 99, 0, 114,
			0, 111, 0, 115, 0, 111, 0, 102, 0, 116,
			0, 46, 0, 99, 0, 111, 0, 109, 0, 47,
			0, 97, 0, 110, 0, 97, 0, 108, 0, 121,
			0, 115, 0, 105, 0, 115, 0, 115, 0, 101,
			0, 114, 0, 118, 0, 105, 0, 99, 0, 101,
			0, 115, 0, 47, 0, 50, 0, 48, 0, 48,
			0, 56, 0, 47, 0, 101, 0, 110, 0, 103,
			0, 105, 0, 110, 0, 101, 0, 47, 0, 49,
			0, 48, 0, 48, 0, 245
		};
		preAbfContent = new byte[43]
		{
			247, 240, 4, 68, 0, 97, 0, 116, 0, 97,
			0, 239, 14, 0, 21, 248, 16, 240, 9, 68,
			0, 97, 0, 116, 0, 97, 0, 66, 0, 108,
			0, 111, 0, 99, 0, 107, 0, 239, 14, 0,
			22, 248, 17
		};
		localeBegin = new byte[104]
		{
			247, 247, 247, 247, 240, 10, 80, 0, 114, 0,
			111, 0, 112, 0, 101, 0, 114, 0, 116, 0,
			105, 0, 101, 0, 115, 0, 239, 5, 0, 23,
			248, 18, 240, 12, 80, 0, 114, 0, 111, 0,
			112, 0, 101, 0, 114, 0, 116, 0, 121, 0,
			76, 0, 105, 0, 115, 0, 116, 0, 239, 5,
			0, 24, 248, 19, 240, 16, 76, 0, 111, 0,
			99, 0, 97, 0, 108, 0, 101, 0, 73, 0,
			100, 0, 101, 0, 110, 0, 116, 0, 105, 0,
			102, 0, 105, 0, 101, 0, 114, 0, 239, 5,
			0, 25, 248, 20
		};
		localeEnd = new byte[1] { 247 };
		activityIDBegin = new byte[48]
		{
			240, 20, 68, 0, 98, 0, 112, 0, 114, 0,
			111, 0, 112, 0, 77, 0, 115, 0, 109, 0,
			100, 0, 65, 0, 99, 0, 116, 0, 105, 0,
			118, 0, 105, 0, 116, 0, 121, 0, 73, 0,
			68, 0, 239, 5, 0, 26, 248, 21
		};
		activityIDEnd = new byte[1] { 247 };
		requestIDBegin = new byte[46]
		{
			240, 19, 68, 0, 98, 0, 112, 0, 114, 0,
			111, 0, 112, 0, 77, 0, 115, 0, 109, 0,
			100, 0, 82, 0, 101, 0, 113, 0, 117, 0,
			101, 0, 115, 0, 116, 0, 73, 0, 68, 0,
			239, 5, 0, 27, 248, 22
		};
		requestIDEnd = new byte[1] { 247 };
		currentActivityIDBegin = new byte[62]
		{
			240, 27, 68, 0, 98, 0, 112, 0, 114, 0,
			111, 0, 112, 0, 77, 0, 115, 0, 109, 0,
			100, 0, 67, 0, 117, 0, 114, 0, 114, 0,
			101, 0, 110, 0, 116, 0, 65, 0, 99, 0,
			116, 0, 105, 0, 118, 0, 105, 0, 116, 0,
			121, 0, 73, 0, 68, 0, 239, 5, 0, 28,
			248, 23
		};
		currentActivityIDEnd = new byte[1] { 247 };
		endContent = new byte[5] { 247, 247, 247, 247, 247 };
		ServicePointManager.DefaultConnectionLimit = 1000;
	}

	public XmlaClient()
		: this(new StringCollection())
	{
		ReadSettingsFromConfiguration();
	}

	private void ReadSettingsFromConfiguration()
	{
		if (TryGetConfigValue("AS_HttpStreamBufferSize", out var result, (int val) => val >= 0 && val <= 10240))
		{
			HttpStreamBufferSize = result * 1024;
		}
		if (TryGetConfigValue("AS_TcpStreamBufferSize", out result, (int val) => val >= 0 && val <= 10240))
		{
			BufferSizeForNetworkStream = result * 1024;
		}
		if (TryGetConfigValue("AS_EndSessionTimeout", out result, (int val) => val >= 0 || val == -1))
		{
			EndSessionTimeout = result;
		}
	}

	private bool TryGetConfigValue<T>(string configName, out T result)
	{
		return TryGetConfigValue(configName, out result, (Predicate<T>)null);
	}

	private bool TryGetConfigValue<T>(string configName, out T result, Predicate<T> validationFunc)
	{
		result = default(T);
		try
		{
			string value = ConfigurationManager.AppSettings[configName];
			if (!string.IsNullOrEmpty(value))
			{
				result = (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
				return validationFunc?.Invoke(result) ?? true;
			}
		}
		catch
		{
		}
		return false;
	}

	public XmlaClient(bool enableCompression, bool ignoreActivityIDDiscover)
		: this()
	{
		isCompressionEnabled = enableCompression;
		supportsActivityIDAndRequestID = ignoreActivityIDDiscover;
		supportsCurrentActivityID = ignoreActivityIDDiscover;
	}

	internal XmlaClient(StringCollection log)
	{
		ServicePointManager.UseNagleAlgorithm = false;
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		captureLog = log;
		namespacesManager = new NamespacesMgr();
		nameTable = XmlaConstants.GetNameTable();
	}

	internal static bool CheckForError(XmlReader reader, XmlaResult xmlaResult, bool throwIfError)
	{
		return CheckForSoapFault(reader, xmlaResult, throwIfError) | CheckForException(reader, xmlaResult, throwIfError) | CheckForRowsetError(reader, xmlaResult, throwIfError) | CheckForDatasetError(reader, xmlaResult, throwIfError);
	}

	internal static bool CheckForSoapFault(XmlReader reader, XmlaResult xmlaResult, bool throwIfError)
	{
		if (reader.IsStartElement("Fault", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			reader.ReadStartElement();
			ReadFaultBody(reader, xmlaResult.Messages);
			reader.ReadEndElement();
			if (throwIfError)
			{
				throw XmlaResultCollection.ExceptionOnError(xmlaResult);
			}
			return true;
		}
		return false;
	}

	internal static bool CheckForException(XmlReader reader, XmlaResult xmlaResult, bool throwIfError)
	{
		if (reader.IsStartElement("Exception", "urn:schemas-microsoft-com:xml-analysis:exception"))
		{
			reader.Skip();
			try
			{
				while (!reader.IsStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/") && !reader.IsStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception"))
				{
					reader.ReadEndElement();
				}
			}
			catch (XmlException innerException)
			{
				throw new ResponseFormatException(XmlaSR.AfterExceptionAllTagsShouldCloseUntilMessagesSection, innerException);
			}
			if (!reader.IsStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception"))
			{
				throw new ResponseFormatException(XmlaSR.AfterExceptionAllTagsShouldCloseUntilMessagesSection, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis:exception", "Messages", reader.Name));
			}
			if (xmlaResult == null)
			{
				xmlaResult = new XmlaResult();
			}
			ReadXmlaMessages(reader, xmlaResult.Messages);
			if (!xmlaResult.ContainsErrors)
			{
				throw new ResponseFormatException(XmlaSR.ExceptionRequiresXmlaErrorsInMessagesSection, "No errors in XMLA result");
			}
			if (throwIfError)
			{
				throw XmlaResultCollection.ExceptionOnError(xmlaResult);
			}
			return true;
		}
		return false;
	}

	internal static bool CheckForRowsetError(XmlReader reader, XmlaResult xmlaResult, bool throwIfError)
	{
		return CheckForInlineError(reader, xmlaResult, throwIfError, "urn:schemas-microsoft-com:xml-analysis:exception");
	}

	internal static bool CheckForDatasetError(XmlReader reader, XmlaResult xmlaResult, bool throwIfError)
	{
		return CheckForInlineError(reader, xmlaResult, throwIfError, "urn:schemas-microsoft-com:xml-analysis:mddataset");
	}

	internal static XmlaError CheckAndGetRowsetError(XmlReader reader, bool throwIfError)
	{
		return CheckAndGetInlineError(reader, throwIfError, "urn:schemas-microsoft-com:xml-analysis:exception");
	}

	internal static XmlaError CheckAndGetDatasetError(XmlReader reader)
	{
		return CheckAndGetInlineError(reader, throwIfError: false, "urn:schemas-microsoft-com:xml-analysis:mddataset");
	}

	private static bool CheckForInlineError(XmlReader reader, XmlaResult xmlaResult, bool throwIfError, string errorNamespace)
	{
		if (reader.IsStartElement("Error", errorNamespace))
		{
			XmlaError item = ReadInlineError(reader, errorNamespace);
			xmlaResult.Messages.Add(item);
			if (throwIfError)
			{
				throw XmlaResultCollection.ExceptionOnError(xmlaResult);
			}
			return true;
		}
		return false;
	}

	private static XmlaError CheckAndGetInlineError(XmlReader reader, bool throwIfError, string errorNamespace)
	{
		if (reader.IsStartElement("Error", errorNamespace))
		{
			XmlaError xmlaError = ReadInlineError(reader, errorNamespace);
			if (throwIfError)
			{
				XmlaResult xmlaResult = new XmlaResult();
				xmlaResult.Messages.Add(xmlaError);
				throw XmlaResultCollection.ExceptionOnError(xmlaResult);
			}
			return xmlaError;
		}
		return null;
	}

	private static XmlaError ReadInlineError(XmlReader reader, string errorNamespace)
	{
		if (reader.IsEmptyElement)
		{
			throw new ResponseFormatException(XmlaSR.ErrorCodeIsMissingFromDatasetError, "Empty Error element");
		}
		reader.ReadStartElement();
		string text = null;
		string text2 = null;
		string callStack = null;
		XmlaMessageLocation location = null;
		while (reader.IsStartElement())
		{
			if (reader.LocalName == "ErrorCode" && reader.NamespaceURI == errorNamespace)
			{
				text = reader.ReadElementString();
			}
			else if (reader.LocalName == "Description" && reader.NamespaceURI == errorNamespace)
			{
				text2 = reader.ReadElementString();
				XmlaReader xmlaReader = reader as XmlaReader;
				if (!xmlaReader.HasExtendedErrorInfoBeenRead)
				{
					text2 += xmlaReader.GetExtendedErrorInfo();
				}
			}
			else if (reader.LocalName == "Location" && reader.NamespaceURI == "http://schemas.microsoft.com/analysisservices/2003/engine")
			{
				location = ReadXmlaMessageLocation(reader);
			}
			else if (reader.LocalName == "CallStack" && reader.NamespaceURI == "http://schemas.microsoft.com/analysisservices/2011/engine/300")
			{
				callStack = reader.ReadElementString();
			}
			else if ("errortype".Equals(reader.LocalName) && "http://schemas.microsoft.com/analysisservices/2018/engine/800".Equals(reader.NamespaceURI))
			{
				XmlConvert.ToInt32(reader.ReadElementContentAsString());
			}
			else if ("isprimary".Equals(reader.LocalName) && "http://schemas.microsoft.com/analysisservices/2018/engine/800".Equals(reader.NamespaceURI))
			{
				XmlConvert.ToBoolean(reader.ReadElementContentAsString());
			}
			else
			{
				reader.Skip();
			}
		}
		reader.ReadEndElement();
		if (text == null)
		{
			throw new ResponseFormatException(XmlaSR.ErrorCodeIsMissingFromDatasetError, "Missing error code");
		}
		return new XmlaError((int)XmlConvert.ToUInt32(text), text2, null, null, location, callStack);
	}

	private static XmlaMessageLocation ReadXmlaMessageLocation(XmlReader reader)
	{
		if (reader.IsEmptyElement)
		{
			return null;
		}
		int line = -1;
		int line2 = -1;
		int column = -1;
		int column2 = -1;
		int num = -1;
		int num2 = -1;
		XmlaLocationReference sourceObject = null;
		XmlaLocationReference dependsOnObject = null;
		long num3 = -1L;
		reader.ReadStartElement();
		ReadPosition(reader, "Start", ref line, ref column);
		ReadPosition(reader, "End", ref line2, ref column2);
		num = ReadIntElementIfAny(reader, "LineOffset", "http://schemas.microsoft.com/analysisservices/2003/engine");
		num2 = ReadIntElementIfAny(reader, "TextLength", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (reader.IsStartElement("SourceObject", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
		{
			sourceObject = ReadXmlaLocationReference(reader);
		}
		if (reader.IsStartElement("DependsOnObject", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
		{
			dependsOnObject = ReadXmlaLocationReference(reader);
		}
		num3 = ReadLongElementIfAny(reader, "RowNumber", "http://schemas.microsoft.com/analysisservices/2010/engine/200");
		reader.ReadEndElement();
		return new XmlaMessageLocation(line, column, line2, column2, num, num2, sourceObject, dependsOnObject, num3);
	}

	private static XmlaLocationReference ReadXmlaLocationReference(XmlReader reader)
	{
		reader.ReadStartElement();
		string dimension = null;
		string hierarchy = null;
		string attribute = null;
		string cube = null;
		string measureGroup = null;
		string memberName = null;
		string role = null;
		string tableName = null;
		string columnName = null;
		string partitionName = null;
		string measureName = null;
		string roleName = null;
		bool flag;
		do
		{
			flag = false;
			if (reader.IsStartElement("Dimension", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
			{
				dimension = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("Hierarchy", "http://schemas.microsoft.com/analysisservices/2011/engine/300"))
			{
				hierarchy = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("Attribute", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
			{
				attribute = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("Cube", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
			{
				cube = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("MeasureGroup", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
			{
				measureGroup = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("MemberName", "http://schemas.microsoft.com/analysisservices/2010/engine/200"))
			{
				memberName = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("Role", "http://schemas.microsoft.com/analysisservices/2011/engine/300/300"))
			{
				role = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("RoleName", "http://schemas.microsoft.com/analysisservices/2013/engine/500/500"))
			{
				roleName = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("TableName", "http://schemas.microsoft.com/analysisservices/2013/engine/500/500"))
			{
				tableName = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("ColumnName", "http://schemas.microsoft.com/analysisservices/2013/engine/500/500"))
			{
				columnName = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("PartitionName", "http://schemas.microsoft.com/analysisservices/2013/engine/500/500"))
			{
				partitionName = reader.ReadElementString();
				flag = true;
			}
			else if (reader.IsStartElement("MeasureName", "http://schemas.microsoft.com/analysisservices/2013/engine/500/500"))
			{
				measureName = reader.ReadElementString();
				flag = true;
			}
		}
		while (flag);
		reader.ReadEndElement();
		return new XmlaLocationReference(dimension, hierarchy, attribute, cube, measureGroup, memberName, role, tableName, columnName, partitionName, measureName, roleName);
	}

	private static void ReadPosition(XmlReader reader, string positionName, ref int line, ref int column)
	{
		if (reader.IsStartElement(positionName, "http://schemas.microsoft.com/analysisservices/2003/engine"))
		{
			if (reader.IsEmptyElement)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Empty {0} element", positionName));
			}
			reader.ReadStartElement();
			line = ReadIntElementIfAny(reader, "Line", "http://schemas.microsoft.com/analysisservices/2003/engine");
			column = ReadIntElementIfAny(reader, "Column", "http://schemas.microsoft.com/analysisservices/2003/engine");
			reader.ReadEndElement();
		}
	}

	private static int ReadIntElementIfAny(XmlReader reader, string elementName, string elementNamespace)
	{
		if (reader.IsStartElement(elementName, elementNamespace))
		{
			if (reader.IsEmptyElement)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Empty {0}:{1} element", elementNamespace, elementName));
			}
			return XmlConvert.ToInt32(reader.ReadElementString(elementName, elementNamespace));
		}
		return -1;
	}

	private static long ReadLongElementIfAny(XmlReader reader, string elementName, string elementNamespace)
	{
		if (reader.IsStartElement(elementName, elementNamespace))
		{
			if (reader.IsEmptyElement)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected non-empty {0}:{1} element, but it is empty", elementNamespace, elementName));
			}
			return XmlConvert.ToInt64(reader.ReadElementString(elementName, elementNamespace));
		}
		return -1L;
	}

	internal static bool CheckForMessages(XmlReader reader, ref XmlaMessageCollection xmlaMessages)
	{
		if (reader.IsStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception"))
		{
			if (xmlaMessages == null)
			{
				xmlaMessages = new XmlaMessageCollection();
			}
			ReadXmlaMessages(reader, xmlaMessages);
			return true;
		}
		return false;
	}

	internal static bool CheckForMessages(XmlReader reader, XmlaMessageCollection xmlaMessages)
	{
		return CheckForMessages(reader, ref xmlaMessages);
	}

	internal static void ReadFaultBody(XmlReader reader, XmlaMessageCollection xmlaMessages)
	{
		string text = null;
		while (!IsStartDetailElement(reader) && reader.NodeType != XmlNodeType.EndElement)
		{
			if (reader.IsStartElement("faultstring"))
			{
				text = reader.ReadElementString();
			}
			else
			{
				reader.Skip();
			}
		}
		bool flag = false;
		if (IsStartDetailElement(reader) && !reader.IsEmptyElement)
		{
			reader.ReadStartElement();
			while (reader.IsStartElement())
			{
				if (reader.LocalName == "Error")
				{
					flag = true;
					xmlaMessages.Add(ReadXmlaError(reader));
				}
				else if (reader.LocalName == "Warning")
				{
					xmlaMessages.Add(ReadXmlaWarning(reader));
				}
				else
				{
					reader.Skip();
				}
			}
			CheckEndElement(reader, "detail");
			if (reader.NamespaceURI != "" && reader.NamespaceURI != "http://schemas.xmlsoap.org/soap/envelope/")
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Got {0}", reader.Name));
			}
			reader.ReadEndElement();
		}
		while (reader.IsStartElement())
		{
			reader.Skip();
		}
		if (!flag)
		{
			if (text == null)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, "Missing fault string");
			}
			xmlaMessages.Add(new XmlaError(0, text, null, null, null));
		}
	}

	private static bool IsStartDetailElement(XmlReader reader)
	{
		if (reader.IsStartElement() && reader.LocalName == "detail")
		{
			if (!(reader.NamespaceURI == ""))
			{
				return reader.NamespaceURI == "http://schemas.xmlsoap.org/soap/envelope/";
			}
			return true;
		}
		return false;
	}

	internal static void ReadXmlaMessages(XmlReader reader, XmlaMessageCollection xmlaMessages)
	{
		int num = 0;
		reader.ReadStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception");
		while (reader.IsStartElement())
		{
			if (reader.LocalName == "Error")
			{
				xmlaMessages.Add(ReadXmlaError(reader));
			}
			else
			{
				if (!(reader.LocalName == "Warning"))
				{
					throw new ResponseFormatException(XmlaSR.UnrecognizedElementInMessagesSection(reader.Name), XmlaSR.UnrecognizedElementInMessagesSection(reader.Name));
				}
				xmlaMessages.Add(ReadXmlaWarning(reader));
			}
			num++;
		}
		reader.ReadEndElement();
		if (num == 0)
		{
			throw new ResponseFormatException(XmlaSR.MessagesSectionIsEmpty, XmlaSR.MessagesSectionIsEmpty);
		}
	}

	internal static XmlaError ReadXmlaError(XmlReader reader)
	{
		int errorCode = (int)XmlConvert.ToUInt32(reader.GetAttribute("ErrorCode"));
		string attribute = reader.GetAttribute("Source");
		string attribute2 = reader.GetAttribute("HelpFile");
		string callStack = null;
		XmlaMessageLocation location = null;
		string text = reader.GetAttribute("Description");
		XmlaReader xmlaReader = reader as XmlaReader;
		if (!xmlaReader.HasExtendedErrorInfoBeenRead)
		{
			text += xmlaReader.GetExtendedErrorInfo();
		}
		if (reader.IsEmptyElement)
		{
			reader.Skip();
		}
		else
		{
			reader.ReadStartElement();
			bool flag = true;
			if (string.Equals(reader.LocalName, "Location") && string.Equals(reader.NamespaceURI, "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				location = ReadXmlaMessageLocation(reader);
				flag = false;
			}
			if (string.Equals(reader.LocalName, "CallStack") && string.Equals(reader.NamespaceURI, "http://schemas.microsoft.com/analysisservices/2011/engine/300"))
			{
				callStack = reader.ReadElementContentAsString();
				flag = false;
			}
			if ("errortype".Equals(reader.LocalName) && "http://schemas.microsoft.com/analysisservices/2018/engine/800".Equals(reader.NamespaceURI))
			{
				XmlConvert.ToInt32(reader.ReadElementContentAsString());
				flag = false;
			}
			if ("isprimary".Equals(reader.LocalName) && "http://schemas.microsoft.com/analysisservices/2018/engine/800".Equals(reader.NamespaceURI))
			{
				XmlConvert.ToBoolean(reader.ReadElementContentAsString());
				flag = false;
			}
			if (flag)
			{
				reader.Skip();
			}
			reader.ReadEndElement();
		}
		return new XmlaError(errorCode, text, attribute, attribute2, location, callStack);
	}

	internal static XmlaWarning ReadXmlaWarning(XmlReader reader)
	{
		int warningCode = (int)XmlConvert.ToUInt32(reader.GetAttribute("WarningCode"));
		string attribute = reader.GetAttribute("Description");
		string attribute2 = reader.GetAttribute("Source");
		string attribute3 = reader.GetAttribute("HelpFile");
		XmlaMessageLocation location = null;
		if (reader.IsEmptyElement)
		{
			reader.Skip();
		}
		else
		{
			reader.ReadStartElement();
			if (reader.IsStartElement("Location", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				location = ReadXmlaMessageLocation(reader);
			}
			else
			{
				reader.Skip();
			}
			reader.ReadEndElement();
		}
		return new XmlaWarning(warningCode, attribute, attribute2, attribute3, location);
	}

	private void CheckAndGetHttpStreamSoapFault()
	{
		if (!(xmlaStream is HttpStream) || ((HttpStream)xmlaStream).StreamException == null)
		{
			return;
		}
		HttpStream httpStream = (HttpStream)xmlaStream;
		if (!reader.IsStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			throw new ConnectionException(XmlaSR.ConnectionBroken, httpStream.StreamException);
		}
		reader.ReadStartElement();
		if (reader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			reader.Skip();
		}
		if (!reader.IsStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			throw new ConnectionException(XmlaSR.ConnectionBroken, httpStream.StreamException);
		}
		reader.ReadStartElement();
		try
		{
			if (!CheckForSoapFault(reader, new XmlaResult(), throwIfError: true))
			{
				throw new ConnectionException(XmlaSR.ConnectionBroken, httpStream.StreamException);
			}
		}
		catch (XmlaException)
		{
			throw;
		}
		catch (XmlException e)
		{
			throw new ResponseFormatException(e);
		}
		throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, httpStream.StreamException.InnerException);
	}

	public void Connect(ConnectionInfo connectionInfo, bool beginSession)
	{
		if (connected)
		{
			throw new InvalidOperationException(XmlaSR.AlreadyConnected);
		}
		if (connectionInfo == null)
		{
			throw new ArgumentNullException("connectionInfo");
		}
		bool flag = captureXml;
		captureXml = false;
		bool isSessionTokenNeeded = false;
		try
		{
			try
			{
				connectionInfo.ResolveLinkFileDataSource();
				if (connectionInfo.UseEU)
				{
					if (!ConnectionInfo.AllowDelegation)
					{
						throw new ConnectionException(XmlaSR.ConnectionString_LinkFileCannotDelegate);
					}
					connectionInfo.TryAddEffectiveUserName();
				}
				OpenConnection(connectionInfo, out isSessionTokenNeeded);
				ConnectionInfo connectionInfo2 = connInfo;
				try
				{
					connInfo = connectionInfo;
					if (beginSession)
					{
						string sessionToken = string.Empty;
						if (isSessionTokenNeeded)
						{
							sessionToken = GetSessionToken(connectionInfo.ExtendedProperties, sendNamespaceCompatibility: false);
						}
						CreateSession(connectionInfo.ExtendedProperties, sendNamespaceCompatibility: false, sessionToken);
					}
				}
				finally
				{
					connInfo = connectionInfo2;
				}
				connInfo = connectionInfo;
				xmlaStream.IsCompressionEnabled = isCompressionEnabled;
				connInfo.RestrictConnectionString = true;
				userOpened = true;
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.CannotConnect, innerException);
			}
			catch (XmlException innerException2)
			{
				CloseAll();
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
			}
			catch (ConnectionException ex)
			{
				if (ex.Message == XmlaSR.ConnectionBroken)
				{
					throw new ConnectionException(XmlaSR.CannotConnect, ex.InnerException);
				}
				throw;
			}
			catch
			{
				CloseAll();
				throw;
			}
			finally
			{
				captureXml = flag;
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void OpenConnection(ConnectionInfo connectionInfo, out bool isSessionTokenNeeded)
	{
		WindowsImpersonationContext windowsImpersonationContext = null;
		isSessionTokenNeeded = false;
		try
		{
			if (connectionInfo.RevertToProcessAccountForConnection)
			{
				try
				{
					windowsImpersonationContext = WindowsIdentity.Impersonate(IntPtr.Zero);
				}
				catch (Exception innerException)
				{
					throw new ConnectionException(XmlaSR.ConnectionString_LinkFileCannotRevert, innerException);
				}
			}
			switch (connectionInfo.ConnectionType)
			{
			case ConnectionType.Native:
			{
				ConnectionException ex = null;
				object obj;
				if (!connectionInfo.IsSchannelSspi())
				{
					SecurityContextMode[] array = new SecurityContextMode[1];
					obj = array;
				}
				else
				{
					obj = new SecurityContextMode[1] { SecurityContextMode.stream };
				}
				SecurityContextMode[] array2 = (SecurityContextMode[])obj;
				SecurityContextMode[] array3 = array2;
				foreach (SecurityContextMode securityContextMode in array3)
				{
					ex = null;
					try
					{
						OpenTcpConnection(connectionInfo, securityContextMode);
					}
					catch (ConnectionException ex2)
					{
						ex = ex2;
						continue;
					}
					catch (Win32Exception innerException2)
					{
						ex = new ConnectionException(XmlaSR.Authentication_Failed, innerException2, ConnectionExceptionCause.AuthenticationFailed);
						continue;
					}
					break;
				}
				if (ex != null)
				{
					throw ex;
				}
				break;
			}
			case ConnectionType.Http:
				OpenHttpConnection(connectionInfo, out isSessionTokenNeeded);
				break;
			case ConnectionType.Wcf:
				OpenWcfConnection(connectionInfo);
				break;
			case ConnectionType.LocalServer:
				OpenLocalServerConnection(connectionInfo);
				break;
			case ConnectionType.LocalCube:
				OpenLocalCubeConnection(connectionInfo);
				break;
			case ConnectionType.OnPremFromCloudAccess:
				OpenOnPremFromCloudAccessConnection(connectionInfo, out isSessionTokenNeeded);
				break;
			default:
				throw new NotImplementedException();
			}
		}
		finally
		{
			if (windowsImpersonationContext != null)
			{
				windowsImpersonationContext.Undo();
				windowsImpersonationContext = null;
			}
		}
	}

	public void Connect(ConnectionInfo connectionInfo, string sessionID)
	{
		if (string.IsNullOrEmpty(sessionID))
		{
			this.sessionID = null;
			Connect(connectionInfo, beginSession: true);
		}
		else
		{
			this.sessionID = sessionID;
			Connect(connectionInfo, beginSession: false);
		}
	}

	private bool IsCompressionDesired(ConnectionInfo connectionInfo)
	{
		if ((connectionInfo.TransportCompression == TransportCompression.Compressed || connectionInfo.TransportCompression == TransportCompression.Default) && !connectionInfo.IsOnPremFromCloudAccess)
		{
			return XpressMethodsWrapper.XpressAvailable;
		}
		return false;
	}

	private bool IsBinaryDesired(ConnectionInfo connectionInfo)
	{
		return false;
	}

	private DataType GetDesiredRequestType(ConnectionInfo connectionInfo)
	{
		if (IsCompressionDesired(connectionInfo))
		{
			return DataType.CompressedXml;
		}
		return DataType.TextXml;
	}

	private DataType GetDesiredResponseType(ConnectionInfo connectionInfo)
	{
		if (IsCompressionDesired(connectionInfo) && IsBinaryDesired(connectionInfo))
		{
			return DataType.CompressedBinaryXml;
		}
		if (IsCompressionDesired(connectionInfo))
		{
			return DataType.CompressedXml;
		}
		if (IsBinaryDesired(connectionInfo))
		{
			return DataType.BinaryXml;
		}
		return DataType.TextXml;
	}

	private void OpenOnPremFromCloudAccessConnection(ConnectionInfo connectionInfo, out bool isSessionTokenNeeded)
	{
		throw new NotImplementedException();
	}

	private void OpenTcpConnection(ConnectionInfo connectionInfo, SecurityContextMode securityContextMode)
	{
		DateTime now = DateTime.Now;
		int num = connectionInfo.ConnectTimeout * 1000;
		tcpClient = GetTcpClient(connectionInfo);
		try
		{
			if (connectionInfo.ConnectTimeout > 0)
			{
				num = (int)((double)num - DateTime.Now.Subtract(now).TotalMilliseconds);
				if (num <= 0)
				{
					throw new ConnectionException(XmlaSR.XmlaClient_ConnectTimedOut);
				}
				SetReadWriteTimeouts(num, num);
			}
			networkStream = new BufferedStream(tcpClient.GetStream(), BufferSizeForNetworkStream);
			TcpStream tcpStream = new TcpStream(networkStream, connectionInfo.PacketSize, GetDesiredRequestType(connectionInfo), GetDesiredResponseType(connectionInfo));
			CompressedStream compressedStream = (CompressedStream)(xmlaStream = new CompressedStream(tcpStream, connectionInfo.CompressionLevel));
			if (identityTransferToken != null)
			{
				connected = true;
				connInfo = connectionInfo;
				AuthenticateWithIdentityTransferToken(connectionInfo, now);
			}
			else if (!connectionInfo.IsSspiAnonymous && connectionInfo.ProtectionLevel != ProtectionLevel.None)
			{
				connected = true;
				connInfo = connectionInfo;
				SecurityContext securityContext = Authenticate(connectionInfo, now, securityContextMode);
				switch (connectionInfo.ProtectionLevel)
				{
				case ProtectionLevel.Connection:
					securityContext.Close();
					break;
				case ProtectionLevel.Integrity:
				{
					TcpSignedStream baseXmlaStream2 = new TcpSignedStream(tcpStream, securityContext);
					compressedStream.SetBaseXmlaStream(baseXmlaStream2);
					break;
				}
				case ProtectionLevel.Privacy:
				{
					TcpEncryptedStream baseXmlaStream = new TcpEncryptedStream(tcpStream, securityContext);
					compressedStream.SetBaseXmlaStream(baseXmlaStream);
					break;
				}
				}
			}
			if (connectionInfo.ConnectionType == ConnectionType.Native && !string.IsNullOrEmpty(connectionInfo.AuthenticationScheme))
			{
				SendExtAuth(connectionInfo);
			}
			SetReadWriteTimeouts(0, 0);
			connected = true;
		}
		catch
		{
			connected = false;
			connInfo = null;
			if (tcpClient != null)
			{
				tcpClient.Close();
				tcpClient = null;
			}
			throw;
		}
	}

	internal HttpWebResponse GetHttpResponse(string url, string soapAction, string user, string password)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = "POST";
		httpWebRequest.Timeout = -1;
		httpWebRequest.Credentials = ((user == null) ? CredentialCache.DefaultCredentials : new NetworkCredential(user, password));
		httpWebRequest.UserAgent = "XmlaClient";
		if (soapAction != null)
		{
			httpWebRequest.Headers.Add(soapAction);
		}
		httpWebRequest.ContentLength = 0L;
		httpWebRequest.CookieContainer = cookieContainer;
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		try
		{
			if (httpWebResponse.ContentLength == 0)
			{
				return httpWebResponse;
			}
			using XmlTextReader xmlTextReader = new XmlTextReader(httpWebResponse.GetResponseStream());
			try
			{
				xmlTextReader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				if (xmlTextReader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
				{
					xmlTextReader.Skip();
				}
				xmlTextReader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
				CheckForSoapFault(xmlTextReader, new XmlaResult(), throwIfError: true);
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected soap:Fault, got {0}", xmlTextReader.Name));
			}
			catch (XmlException innerException)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException);
			}
			catch (IOException innerException2)
			{
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
			}
		}
		catch
		{
			httpWebResponse.Close();
			throw;
		}
	}

	internal void SetAuthContext(string token, string databaseID, IDictionary commandProperties)
	{
		if (token == null || databaseID == null)
		{
			throw new ArgumentNullException();
		}
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("SetAuthContext", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteElementString("Token", token);
			writer.WriteElementString("DatabaseID", databaseID);
			writer.WriteEndElement();
			WriteEndCommand(ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	private void OpenWcfConnection(ConnectionInfo connectionInfo)
	{
		string databaseId = string.Empty;
		string databaseName = string.Empty;
		string loginName = string.Empty;
		string serverEndpointAddress = string.Empty;
		string timeLastModified = string.Empty;
		WCFConnect(connectionInfo.Server, connectionInfo.DataSourceVersion, ref timeLastModified, ref databaseId, ref databaseName, ref loginName, ref serverEndpointAddress);
		bool specificVersion = true;
		if (string.IsNullOrEmpty(connectionInfo.DataSourceVersion))
		{
			specificVersion = false;
			if (string.IsNullOrEmpty(timeLastModified))
			{
				throw new ConnectionException(XmlaSR.Connect_RedirectorDidntReturnDatabaseInfo);
			}
			connectionInfo.DataSourceVersion = timeLastModified;
		}
		connectionInfo.SetCatalog(databaseName);
		WcfStream wcfStream = new WcfStream(connectionInfo.Server, serverEndpointAddress, specificVersion, loginName, databaseId, GetDesiredRequestType(connectionInfo), GetDesiredResponseType(connectionInfo), connectionInfo.ApplicationName);
		xmlaStream = new CompressedStream(wcfStream, connectionInfo.CompressionLevel);
		connected = true;
	}

	private void OpenHttpConnection(ConnectionInfo connectionInfo, out bool isSessionTokenNeeded)
	{
		isSessionTokenNeeded = false;
		bool acceptCompressedResponses = false;
		if (cookieContainer == null)
		{
			cookieContainer = new CookieContainer();
		}
		Uri dataSourceUri;
		if (connectionInfo.IsForRedirector)
		{
			using HttpWebResponse httpWebResponse = GetHttpResponse(connectionInfo.GetRedirectorUrlForDatabase(), null, connectionInfo.UserID, connectionInfo.Password);
			string text = httpWebResponse.Headers["DatabaseId"];
			if (text != null)
			{
				text = text.Trim();
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new ConnectionException(XmlaSR.Connect_RedirectorDidntReturnDatabaseInfo);
			}
			string text2 = httpWebResponse.Headers["DatabaseName"];
			if (text2 != null)
			{
				text2 = text2.Trim();
			}
			if (string.IsNullOrEmpty(text2))
			{
				throw new ConnectionException(XmlaSR.Connect_RedirectorDidntReturnDatabaseInfo);
			}
			bool specificVersion = true;
			if (string.IsNullOrEmpty(connectionInfo.DataSourceVersion))
			{
				specificVersion = false;
				string text3 = httpWebResponse.Headers["DataSourceVersion"];
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = text3.Trim();
				}
				if (string.IsNullOrEmpty(text3))
				{
					throw new ConnectionException(XmlaSR.Connect_RedirectorDidntReturnDatabaseInfo);
				}
				connectionInfo.DataSourceVersion = text3;
			}
			connectionInfo.SetCatalog(text2);
			dataSourceUri = new Uri(connectionInfo.GetRedirectorUrlForRedirect(text, specificVersion));
			httpWebResponse.Close();
		}
		else
		{
			dataSourceUri = new Uri(connectionInfo.Server);
		}
		if (connectionInfo.IsAsAzure)
		{
			AadAuthenticator aadAuthenticator = new AadAuthenticator();
			connectionInfo.BearerAuthToken = aadAuthenticator.AcquireToken(dataSourceUri, connectionInfo.DataSource, connectionInfo.IdentityProvider, connectionInfo.UserID, connectionInfo.Password, connectionInfo.UseAdalCache);
			TimeoutUtils.TimeLeft timeLeft = TimeoutUtils.TimeLeft.FromSeconds(connectionInfo.ConnectTimeout);
			dataSourceUri = ASAzureUtility.ResolveActualClusterUri(dataSourceUri, connectionInfo.AsAzureServerName, connectionInfo.BearerAuthToken, ref timeLeft, delegate
			{
				throw new ConnectionException(XmlaSR.XmlaClient_ConnectTimedOut);
			});
			connectionInfo.ConnectTimeout = timeLeft.TimeSec;
		}
		if (connectionInfo.ClientCertificateThumbprint != null || connectionInfo.IntegratedSecurity == IntegratedSecurity.Federated)
		{
			isSessionTokenNeeded = true;
		}
		int timeoutMs = ((connectionInfo.Timeout > 0) ? (connectionInfo.Timeout * 1000) : (-1));
		HttpStream httpStream = new HttpStream(dataSourceUri, acceptCompressedResponses, GetDesiredRequestType(connectionInfo), GetDesiredResponseType(connectionInfo), cookieContainer, timeoutMs, connectionInfo);
		xmlaStream = new CompressedStream(httpStream, connectionInfo.CompressionLevel);
		connected = true;
	}

	private void OpenLocalServerConnection(ConnectionInfo connectionInfo)
	{
		xmlaStream = new LocalServerStream();
		connected = true;
	}

	private void OpenLocalCubeConnection(ConnectionInfo connectionInfo)
	{
		if (connectionInfo.RestrictedClient)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_CannotConnectToLocalCubeWithRestictedClient);
		}
		string cubeFile;
		string serverName;
		MsmdlocalWrapper.OpenFlags settings;
		if (connectionInfo.IsEmbedded)
		{
			cubeFile = null;
			serverName = connectionInfo.Location;
			settings = MsmdlocalWrapper.OpenFlags.OpenExisting | MsmdlocalWrapper.OpenFlags.UseImbi;
		}
		else
		{
			cubeFile = connectionInfo.Server;
			serverName = null;
			settings = (connectionInfo.UseExistingFile ? MsmdlocalWrapper.OpenFlags.OpenExisting : MsmdlocalWrapper.OpenFlags.OpenOrCreate);
		}
		xmlaStream = new LocalCubeStream(cubeFile, settings, connectionInfo.Timeout, connectionInfo.EncryptionPassword, serverName);
		connected = true;
	}

	private void WriteIfNonEmptyElement(string elementName, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			writer.WriteStartElement(elementName);
			writer.WriteString(value);
			writer.WriteEndElement();
		}
	}

	private void WriteIfNonEmptyElement(StringBuilder sb, string elementName, string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			sb.AppendFormat("<{0}>{1}</{0}>", elementName, value);
		}
	}

	private void SendExtAuth(ConnectionInfo connectionInfo)
	{
		StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"", addCreateSession: true, sendNamespaceCompatibility: true, addGetSessionToken: false);
		XmlaResult xmlaResult = new XmlaResult();
		try
		{
			writer.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
			writer.WriteStartElement("Command");
			writer.WriteStartElement("ExtAuth", "http://schemas.microsoft.com/analysisservices/2003/engine");
			WriteIfNonEmptyElement("AuthenticationScheme", connectionInfo.AuthenticationScheme);
			writer.WriteStartElement("ExtAuthInfo");
			if (!string.IsNullOrEmpty(connectionInfo.ExtAuthInfo))
			{
				writer.WriteString(connectionInfo.ExtAuthInfo);
			}
			else if (connectionInfo.AuthenticationScheme.Equals("ActAs", StringComparison.OrdinalIgnoreCase))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Properties>");
				WriteIfNonEmptyElement(stringBuilder, "IdentityProvider", EscapeXMLString(connectionInfo.IdentityProvider));
				WriteIfNonEmptyElement(stringBuilder, "UserName", EscapeXMLString(connectionInfo.UserID));
				WriteIfNonEmptyElement(stringBuilder, "BypassAuthorization", EscapeXMLString(connectionInfo.BypassAuthorization));
				if (connectionInfo.RestrictCatalog.Equals("true", StringComparison.OrdinalIgnoreCase))
				{
					WriteIfNonEmptyElement(stringBuilder, "RestrictCatalog", EscapeXMLString(connectionInfo.Catalog));
				}
				if (!string.IsNullOrEmpty(connectionInfo.RestrictRoles))
				{
					WriteIfNonEmptyElement(stringBuilder, "RestrictRoles", EscapeXMLString(connectionInfo.RestrictRoles));
				}
				WriteIfNonEmptyElement(stringBuilder, "AccessMode", EscapeXMLString(connectionInfo.AccessMode));
				stringBuilder.Append("</Properties>");
				writer.WriteString(stringBuilder.ToString());
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			WriteProperties(null, null);
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		EndMessage();
		EndRequest();
		try
		{
			reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			ReadEnvelopeHeader(reader, readSession: false, readNamepsaceCompatibility: true);
			reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
			CheckForError(reader, xmlaResult, throwIfError: true);
			reader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
			reader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
			if (IsEmptyResultS(reader))
			{
				reader.Skip();
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				CheckEndElement(reader, "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				return;
			}
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis:empty", "root", reader.Name));
		}
		catch (XmlException innerException2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
		catch (IOException innerException3)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	private string EscapeXMLString(string xmlString)
	{
		return SecurityElement.Escape(xmlString);
	}

	private SecurityContext Authenticate(ConnectionInfo connectionInfo, DateTime startTime, SecurityContextMode securityContextMode)
	{
		try
		{
			NTAuthentication nTAuthentication = new NTAuthentication(connectionInfo, securityContextMode);
			bool handshakeComplete = false;
			byte[] array = null;
			XmlaResult xmlaResult = new XmlaResult();
			double num = connectionInfo.ConnectTimeout * 1000;
			bool flag = connectionInfo.ConnectTimeout > 0;
			while (!handshakeComplete)
			{
				array = nTAuthentication.GetOutgoingBlob(array, out handshakeComplete);
				if (array == null)
				{
					break;
				}
				if (flag)
				{
					int num2 = (int)(num - DateTime.Now.Subtract(startTime).TotalMilliseconds);
					if (num2 <= 0)
					{
						throw new ConnectionException(XmlaSR.XmlaClient_ConnectTimedOut);
					}
					SetReadWriteTimeouts(num2, num2);
				}
				StartRequest(null);
				writer.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				writer.WriteStartElement("Body");
				writer.WriteStartElement("Authenticate", "http://schemas.microsoft.com/analysisservices/2003/ext");
				if (nTAuthentication.IsSchannel)
				{
					if (securityContextMode == SecurityContextMode.stream)
					{
						writer.WriteElementString("ClientVersion", "1");
					}
					writer.WriteElementString("AuthProtocol", "Schannel");
				}
				writer.WriteElementString("SspiHandshake", Convert.ToBase64String(array));
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
				EndRequest();
				reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				ReadEnvelopeHeader(reader, readSession: false, readNamepsaceCompatibility: false);
				reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
				CheckForError(reader, xmlaResult, throwIfError: true);
				reader.ReadStartElement("AuthenticateResponse", "http://schemas.microsoft.com/analysisservices/2003/ext");
				reader.ReadStartElement("return", "http://schemas.microsoft.com/analysisservices/2003/ext");
				reader.MoveToContent();
				object obj;
				if (reader.IsEmptyElement)
				{
					obj = string.Empty;
					reader.Skip();
				}
				else
				{
					obj = reader.ReadElementContentAsObject("SspiHandshake", "http://schemas.microsoft.com/analysisservices/2003/ext");
				}
				array = ((obj is string) ? Convert.FromBase64String((string)obj) : ((byte[])obj));
				if (handshakeComplete && array != null && array.Length != 0)
				{
					throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, "Non-empty SSPI token value");
				}
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				EndReceival(closeReader: true);
			}
			return nTAuthentication.SecurityContext;
		}
		catch (Win32Exception innerException)
		{
			throw new ConnectionException(XmlaSR.Authentication_Failed, innerException, ConnectionExceptionCause.AuthenticationFailed);
		}
	}

	private void AuthenticateWithIdentityTransferToken(ConnectionInfo connectionInfo, DateTime startTime)
	{
		try
		{
			bool flag = false;
			XmlaResult xmlaResult = new XmlaResult();
			double num = connectionInfo.ConnectTimeout * 1000;
			bool flag2 = connectionInfo.ConnectTimeout > 0;
			while (!flag)
			{
				if (flag2)
				{
					int num2 = (int)(num - DateTime.Now.Subtract(startTime).TotalMilliseconds);
					if (num2 <= 0)
					{
						throw new ConnectionException(XmlaSR.XmlaClient_ConnectTimedOut);
					}
					SetReadWriteTimeouts(num2, num2);
				}
				StartRequest(null);
				writer.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				writer.WriteStartElement("Body");
				writer.WriteStartElement("Authenticate", "http://schemas.microsoft.com/analysisservices/2003/ext");
				string text = BuildIdentityTransferToken(identityTransferToken);
				writer.WriteStartElement("AuthToken");
				writer.WriteAttributeString("TokenType", "IdentityTransferToken");
				writer.WriteString(text);
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
				EndRequest();
				reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				ReadEnvelopeHeader(reader, readSession: false, readNamepsaceCompatibility: false);
				reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
				CheckForError(reader, xmlaResult, throwIfError: true);
				reader.ReadStartElement("AuthenticateResponse", "http://schemas.microsoft.com/analysisservices/2003/ext");
				reader.ReadStartElement("return", "http://schemas.microsoft.com/analysisservices/2003/ext");
				reader.MoveToContent();
				object obj;
				if (reader.IsEmptyElement)
				{
					obj = string.Empty;
					reader.Skip();
				}
				else
				{
					obj = reader.ReadElementContentAsObject("AuthToken", "http://schemas.microsoft.com/analysisservices/2003/ext");
				}
				obj.ToString();
				flag = true;
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				EndReceival(closeReader: true);
			}
		}
		catch (Win32Exception innerException)
		{
			throw new ConnectionException(XmlaSR.Authentication_Failed, innerException, ConnectionExceptionCause.AuthenticationFailed);
		}
	}

	private static string BuildIdentityTransferToken(IdentityTransferToken token)
	{
		return token.GetTokenXml();
	}

	internal void CreateSession(ListDictionary properties, bool sendNamespaceCompatibility)
	{
		CreateSession(properties, sendNamespaceCompatibility, string.Empty);
	}

	internal void CreateSession(ListDictionary properties, bool sendNamespaceCompatibility, string sessionToken)
	{
		SessionID = null;
		IDictionary commandProperties = null;
		PopulateActivityIDAndRequestID(ref commandProperties, isCommand: false);
		StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"", addCreateSession: true, sendNamespaceCompatibility, addGetSessionToken: false);
		XmlaResult xmlaResult = new XmlaResult();
		try
		{
			writer.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
			writer.WriteStartElement("Command");
			if (string.IsNullOrEmpty(sessionToken))
			{
				writer.WriteElementString("Statement", string.Empty);
			}
			else
			{
				writer.WriteStartElement("ExtAuth");
				writer.WriteStartElement("AuthenticationScheme");
				writer.WriteString("DelegateToken");
				writer.WriteEndElement();
				writer.WriteStartElement("ExtAuthInfo");
				writer.WriteString(sessionToken);
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			WriteProperties(properties, commandProperties);
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		EndMessage();
		EndRequest();
		try
		{
			reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			ReadEnvelopeHeader(reader, readSession: true, sendNamespaceCompatibility);
			reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
			CheckForError(reader, xmlaResult, throwIfError: true);
			reader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
			reader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
			if (IsEmptyResultS(reader))
			{
				reader.Skip();
				reader.ReadEndElement();
				reader.ReadEndElement();
				reader.ReadEndElement();
				CheckEndElement(reader, "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				return;
			}
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis:empty", "root", reader.Name));
		}
		catch (XmlException innerException2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
		catch (IOException innerException3)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	private string GetSessionToken(ListDictionary properties, bool sendNamespaceCompatibility)
	{
		try
		{
			IDictionary commandProperties = null;
			PopulateActivityIDAndRequestID(ref commandProperties, isCommand: false);
			xmlaStream.IsSessionTokenNeeded = true;
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"", addCreateSession: false, sendNamespaceCompatibility, addGetSessionToken: true);
			new XmlaResult();
			try
			{
				writer.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
				writer.WriteStartElement("Command");
				writer.WriteElementString("Statement", string.Empty);
				writer.WriteEndElement();
				WriteProperties(properties, commandProperties);
				writer.WriteEndElement();
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
			EndMessage();
			try
			{
				EndRequest();
				reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				return GetTokenFromEnvelopeHeader(reader);
			}
			catch (WebException ex)
			{
				if (ex.Response is HttpWebResponse { StatusCode: HttpStatusCode.BadRequest })
				{
					return string.Empty;
				}
				throw new ConnectionException(XmlaSR.ConnectionBroken, ex);
			}
			catch (XmlException innerException2)
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
			}
			catch (IOException innerException3)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
			}
			catch (ResponseFormatException)
			{
				throw;
			}
			catch (XmlaException)
			{
				throw;
			}
			catch
			{
				CloseAll();
				throw;
			}
			finally
			{
				if (connected)
				{
					EndReceival(closeReader: true);
				}
			}
		}
		catch
		{
			if (xmlaStream != null)
			{
				return string.Empty;
			}
			throw;
		}
		finally
		{
			if (xmlaStream != null)
			{
				xmlaStream.IsSessionTokenNeeded = false;
			}
		}
	}

	public void Disconnect(bool endSession)
	{
		try
		{
			if (SessionID == null || !endSession)
			{
				return;
			}
			if (connected && connInfo != null)
			{
				int readTimeout = -1;
				try
				{
					if (xmlaStream.CanTimeout)
					{
						readTimeout = xmlaStream.ReadTimeout;
						xmlaStream.ReadTimeout = EndSessionTimeout;
					}
					EndSession(connInfo.ExtendedProperties);
				}
				catch (ConnectionException)
				{
				}
				catch (XmlaException)
				{
				}
				catch (ResponseFormatException)
				{
				}
				catch (SocketException)
				{
				}
				catch (XmlException)
				{
				}
				catch (IOException)
				{
				}
				catch (Exception)
				{
					throw;
				}
				finally
				{
					if (xmlaStream != null && xmlaStream.CanTimeout)
					{
						xmlaStream.ReadTimeout = readTimeout;
					}
				}
			}
			SessionID = null;
		}
		finally
		{
			userOpened = false;
			CloseAll();
		}
	}

	internal void EndSession(ListDictionary properties)
	{
		if (SessionID != null && !captureXml)
		{
			IDictionary commandProperties = null;
			PopulateActivityIDAndRequestID(ref commandProperties, isCommand: false);
			StartRequest("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			try
			{
				writer.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				writer.WriteStartElement("Header");
				writer.WriteStartElement("EndSession", "urn:schemas-microsoft-com:xml-analysis");
				writer.WriteAttributeString("soap", "mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", "1");
				writer.WriteAttributeString("SessionId", SessionID);
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteStartElement("Body");
				writer.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
				writer.WriteStartElement("Command");
				writer.WriteElementString("Statement", string.Empty);
				writer.WriteEndElement();
				WriteProperties(properties, commandProperties);
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
			SendExecuteAndReadResponse(skipResults: true, throwIfError: true);
		}
	}

	internal void CloseAll()
	{
		lock (lockForCloseAll)
		{
			connected = false;
			connectionState = ConnectionState.Closed;
			if (cookieContainer != null)
			{
				cookieContainer = new CookieContainer();
			}
			try
			{
				if (tcpClient != null)
				{
					try
					{
						if (networkStream != null)
						{
							networkStream.Close();
						}
						tcpClient.Close();
					}
					catch (SocketException)
					{
					}
					catch (IOException)
					{
					}
					networkStream = null;
					tcpClient = null;
				}
				if (xmlaStream != null)
				{
					xmlaStream.Dispose();
					xmlaStream = null;
				}
				if (writer != null)
				{
					try
					{
						writer.Close();
					}
					catch (ObjectDisposedException)
					{
					}
					catch (InvalidOperationException)
					{
					}
					writer = null;
				}
				if (reader == null)
				{
					return;
				}
				try
				{
					if (reader is XmlaReader)
					{
						((XmlaReader)reader).CloseWithoutEndReceival();
					}
					else
					{
						reader.Close();
					}
				}
				catch (InvalidOperationException)
				{
				}
				reader = null;
			}
			catch (SocketException)
			{
			}
			catch (XmlException)
			{
			}
			catch (IOException)
			{
			}
			catch (WebException)
			{
			}
			catch (Win32Exception)
			{
			}
			catch (COMException)
			{
			}
		}
	}

	internal XmlWriter StartMessage(string action)
	{
		return StartMessage(action, addCreateSession: false, sendNamespaceCompatibility: false, addGetSessionToken: false);
	}

	private XmlWriter StartMessage(string action, bool addCreateSession, bool sendNamespaceCompatibility, bool addGetSessionToken)
	{
		StartRequest(action);
		if (!captureXml)
		{
			try
			{
				writer.WriteStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
				writer.WriteStartElement("Header");
				if (SessionID != null)
				{
					WriteSessionId();
				}
				else
				{
					if (addGetSessionToken)
					{
						WriteBeginGetSessionToken();
					}
					if (addCreateSession)
					{
						WriteBeginSession();
					}
					WriteVersionHeader();
				}
				if (sendNamespaceCompatibility)
				{
					writer.WriteRaw("<NamespaceCompatibility xmlns=\"http://schemas.microsoft.com/analysisservices/2003/xmla\" mustUnderstand=\"0\"/>");
				}
				writer.WriteEndElement();
				writer.WriteStartElement("Body");
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
		}
		return writer;
	}

	internal void EndMessage()
	{
		VerifyIfCanWrite();
		if (!captureXml)
		{
			try
			{
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
		}
	}

	private void VerifyIfCanWrite()
	{
		VerifyIfCanWrite(useBinaryXml: false);
	}

	private void VerifyIfCanWrite(bool useBinaryXml)
	{
		CheckConnection();
		if (reader != null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_SendRequest_ThereIsAnotherPendingResponse);
		}
		if (!useBinaryXml && writer == null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_SendRequest_NoRequestWasCreated);
		}
	}

	internal XmlWriter StartRequest(string action)
	{
		CheckConnection();
		if (writer != null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_StartRequest_ThereIsAnotherPendingRequest);
		}
		if (reader != null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_StartRequest_ThereIsAnotherPendingResponse);
		}
		try
		{
			if (captureXml)
			{
				logEntry = new StringWriter(CultureInfo.InvariantCulture);
				XmlTextWriter xmlTextWriter = (XmlTextWriter)(writer = new XmlTextWriter(logEntry));
				xmlTextWriter.Formatting = Formatting.Indented;
				xmlTextWriter.Indentation = 2;
			}
			else
			{
				xmlaStream.WriteSoapActionHeader(action);
				DataType requestDataType = xmlaStream.GetRequestDataType();
				if (requestDataType == DataType.BinaryXml)
				{
					throw new NotSupportedException();
				}
				XmlTextWriter xmlTextWriter2 = (XmlTextWriter)(writer = new XmlTextWriter(xmlaStream, connInfo.CharacterEncoding));
				xmlTextWriter2.Formatting = Formatting.Indented;
				xmlTextWriter2.Indentation = 2;
			}
			connectionState = ConnectionState.Executing;
			return writer;
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	private void WriteEndOfMessage()
	{
		WriteEndOfMessage(callBaseDirect: false);
	}

	private void WriteEndOfMessage(bool callBaseDirect)
	{
		_ = TRACESWITCH.TraceVerbose;
		if (callBaseDirect)
		{
			((CompressedStream)xmlaStream).BaseXmlaStream.WriteEndOfMessage();
		}
		else
		{
			xmlaStream.WriteEndOfMessage();
		}
		connectionState = ConnectionState.Fetching;
	}

	internal XmlReader EndRequest()
	{
		return EndRequest(useBinaryXml: false);
	}

	internal XmlReader EndRequest(bool useBinaryXml)
	{
		VerifyIfCanWrite(useBinaryXml);
		_ = TRACESWITCH.TraceVerbose;
		try
		{
			lock (lockForCloseAll)
			{
				if (writer != null)
				{
					writer.Flush();
					writer.Close();
					writer = null;
				}
				if (useBinaryXml)
				{
					xmlaStream.Flush();
					xmlaStream.Close();
				}
			}
			if (captureXml)
			{
				captureLog.Add(logEntry.ToString());
				logEntry.Close();
				logEntry = null;
				connectionState = ConnectionState.Open;
				return null;
			}
			WriteEndOfMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		try
		{
			DataType responseDataType = xmlaStream.GetResponseDataType();
			_ = TRACESWITCH.TraceVerbose;
			XmlReader xmlReader;
			switch (responseDataType)
			{
			case DataType.BinaryXml:
			case DataType.CompressedBinaryXml:
				xmlReader = SqlBinaryReaderCreator.CreateReader(xmlaStream);
				break;
			case DataType.TextXml:
			case DataType.CompressedXml:
			{
				Encoding uTF = Encoding.UTF8;
				bool detectEncodingFromByteOrderMarks = true;
				xmlReader = new XmlTextReader(new StreamReader(xmlaStream, uTF, detectEncodingFromByteOrderMarks), nameTable);
				((XmlTextReader)xmlReader).WhitespaceHandling = WhitespaceHandling.None;
				break;
			}
			default:
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken);
			}
			reader = new XmlaReader(xmlReader, this, namespacesManager);
			CheckAndGetHttpStreamSoapFault();
			return reader;
		}
		catch (ConnectionException)
		{
			throw;
		}
		catch (IOException innerException2)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch
		{
			CloseAll();
			throw;
		}
	}

	public Stream GetTcpStream()
	{
		CheckConnection();
		if ((connInfo.ConnectionType != ConnectionType.Native && connInfo.ConnectionType != ConnectionType.LocalFarm) || captureXml)
		{
			throw new InvalidOperationException();
		}
		if (writer != null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_StartRequest_ThereIsAnotherPendingRequest);
		}
		if (reader != null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_StartRequest_ThereIsAnotherPendingResponse);
		}
		return ((CompressedStream)xmlaStream).BaseXmlaStream;
	}

	public void SignalEndRequest()
	{
		CheckConnection();
		if ((connInfo.ConnectionType != ConnectionType.Native && connInfo.ConnectionType != ConnectionType.LocalFarm) || captureXml)
		{
			throw new InvalidOperationException();
		}
		if (reader != null)
		{
			throw new InvalidOperationException(XmlaSR.XmlaClient_StartRequest_ThereIsAnotherPendingResponse);
		}
		WriteEndOfMessage(callBaseDirect: true);
	}

	public void SignalEndResponse()
	{
		CheckConnection();
		if ((connInfo.ConnectionType != ConnectionType.Native && connInfo.ConnectionType != ConnectionType.LocalFarm) || captureXml)
		{
			throw new InvalidOperationException();
		}
		EndReceival();
	}

	public List<string> DeleteCorruptedDatabases()
	{
		CheckConnection();
		if (CaptureXml)
		{
			throw new InvalidOperationException();
		}
		List<string> list = new List<string>();
		string corruptedDatabaseId;
		while (!string.IsNullOrEmpty(corruptedDatabaseId = GetCorruptedDatabaseId()))
		{
			DeleteDatabase(corruptedDatabaseId, ignoreFailures: true);
			list.Add(corruptedDatabaseId);
		}
		return list;
	}

	private string GetCorruptedDatabaseId()
	{
		ListDictionary listDictionary = new ListDictionary();
		listDictionary.Add("ObjectExpansion", "ExpandObject");
		XmlReader xmlReader = Discover("DISCOVER_XML_METADATA", null, connInfo.ExtendedProperties, listDictionary, sendNamespacesCompatibility: false, null);
		try
		{
			xmlReader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
			if (xmlReader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
			{
				xmlReader.Skip();
			}
			xmlReader.ReadStartElement("row", "urn:schemas-microsoft-com:xml-analysis:rowset");
			xmlReader.ReadStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset");
			xmlReader.ReadStartElement("Server", "http://schemas.microsoft.com/analysisservices/2003/engine");
			if (xmlReader.IsEmptyElement)
			{
				return null;
			}
			while (!xmlReader.IsStartElement("Databases", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					return null;
				}
				xmlReader.Skip();
			}
			xmlReader.ReadStartElement("Databases", "http://schemas.microsoft.com/analysisservices/2003/engine");
			while (xmlReader.IsStartElement("Database", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				if (xmlReader.IsEmptyElement)
				{
					throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, "Empty Database element");
				}
				xmlReader.ReadStartElement();
				string text = null;
				while (true)
				{
					if (xmlReader.IsStartElement("ID", "http://schemas.microsoft.com/analysisservices/2003/engine"))
					{
						text = xmlReader.ReadElementContentAsString("ID", "http://schemas.microsoft.com/analysisservices/2003/engine");
						continue;
					}
					if (xmlReader.IsStartElement("Exception", "urn:schemas-microsoft-com:xml-analysis:exception"))
					{
						if (string.IsNullOrEmpty(text))
						{
							throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, "Missing database ID");
						}
						return text;
					}
					if (xmlReader.NodeType == XmlNodeType.EndElement)
					{
						break;
					}
					xmlReader.Skip();
				}
				if (xmlReader.Name != "Database" || xmlReader.NamespaceURI != "http://schemas.microsoft.com/analysisservices/2003/engine")
				{
					throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected end of element {0}:Database, got {1}", "http://schemas.microsoft.com/analysisservices/2003/engine", xmlReader.Name));
				}
				xmlReader.ReadEndElement();
			}
			return null;
		}
		catch (XmlException innerException)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	private void DeleteDatabase(string databaseId, bool ignoreFailures)
	{
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Delete", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteAttributeString("IgnoreFailures", XmlConvert.ToString(ignoreFailures));
			writer.WriteStartElement("Object", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteElementString("DatabaseID", "http://schemas.microsoft.com/analysisservices/2003/engine", databaseId);
			writer.WriteEndElement();
			writer.WriteEndElement();
			WriteEndCommand(ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	private void WriteStatement(string command)
	{
		CheckConnection();
		try
		{
			writer.WriteStartElement("Statement");
			writer.WriteString(command);
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	private void WriteCommandContent(string command)
	{
		try
		{
			writer.WriteRaw(command);
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	internal void WriteStartCommand(ref IDictionary commandProperties)
	{
		CheckConnection();
		try
		{
			if (!captureXml)
			{
				PopulateActivityIDAndRequestID(ref commandProperties, isCommand: true);
				if (commandProperties == null)
				{
					commandProperties = new ListDictionary();
				}
				writer.WriteStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis");
				writer.WriteStartElement("Command");
			}
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	private void PopulateActivityIDAndRequestID(ref IDictionary commandProperties, bool isCommand)
	{
		if (SupportsActivityIDAndRequestID)
		{
			if (commandProperties == null)
			{
				commandProperties = new ListDictionary();
			}
			bool flag = SupportsCurrentActivityID;
			commandProperties["DbpropMsmdActivityID"] = connInfo.ClientActivityID;
			xmlaStream.ActivityID = (Guid)commandProperties["DbpropMsmdActivityID"];
			Guid guid = Guid.NewGuid();
			commandProperties["DbpropMsmdRequestID"] = guid;
			xmlaStream.RequestID = guid;
			if (flag)
			{
				Guid currentActivityID = connInfo.CurrentActivityID;
				commandProperties["DbpropMsmdCurrentActivityID"] = currentActivityID;
				xmlaStream.CurrentActivityID = currentActivityID;
			}
		}
	}

	private bool SupportsProperty(string propName)
	{
		try
		{
			ListDictionary listDictionary = new ListDictionary();
			listDictionary.Add("PropertyName", propName);
			XmlReader xmlReader = Discover("DISCOVER_PROPERTIES", null, ConnectionInfo.ExtendedProperties, listDictionary, sendNamespacesCompatibility: false, null);
			xmlReader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("return");
			xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
			if (!xmlReader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1}, got {2}", "http://www.w3.org/2001/XMLSchema", "schema", xmlReader.Name));
			}
			xmlReader.Skip();
			if (xmlReader.IsStartElement("row", "urn:schemas-microsoft-com:xml-analysis:rowset"))
			{
				xmlReader.ReadStartElement();
				if (xmlReader.IsStartElement("PropertyName", "urn:schemas-microsoft-com:xml-analysis:rowset"))
				{
					return true;
				}
			}
			return false;
		}
		finally
		{
			EndReceival(closeReader: true);
		}
	}

	internal void WriteEndCommand(IDictionary connectionProperties, IDictionary commandProperties, IDataParameterCollection parameters)
	{
		CheckConnection();
		try
		{
			if (!captureXml)
			{
				writer.WriteEndElement();
				WriteProperties(connectionProperties, commandProperties);
				WriteParameters(parameters);
				writer.WriteEndElement();
			}
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	internal virtual void WriteProperties(IDictionary connectionProperties, IDictionary commandProperties)
	{
		writer.WriteStartElement("Properties");
		writer.WriteStartElement("PropertyList");
		if (connectionProperties != null && connectionProperties.Count > 0)
		{
			foreach (DictionaryEntry connectionProperty in connectionProperties)
			{
				if (connectionProperty.Value != null && (commandProperties == null || commandProperties.Count <= 0 || !commandProperties.Contains(connectionProperty.Key)))
				{
					WriteVersionSafeProperty(connectionProperty);
				}
			}
		}
		if (commandProperties != null && commandProperties.Count > 0)
		{
			foreach (DictionaryEntry commandProperty in commandProperties)
			{
				if (commandProperty.Value != null)
				{
					WriteVersionSafeProperty(commandProperty);
				}
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	private void WriteVersionSafeProperty(DictionaryEntry propertyEntry)
	{
		string text = (string)propertyEntry.Key;
		if (text.Equals("DbpropMsmdCurrentActivityID", StringComparison.OrdinalIgnoreCase))
		{
			if (SupportsCurrentActivityID)
			{
				writer.WriteElementString(text, FormattersHelpers.ConvertToXml(propertyEntry.Value));
			}
		}
		else if (text.Equals("DbpropMsmdRequestID", StringComparison.OrdinalIgnoreCase))
		{
			if (SupportsActivityIDAndRequestID)
			{
				writer.WriteElementString(text, FormattersHelpers.ConvertToXml(propertyEntry.Value));
			}
		}
		else if (text.Equals("DbpropMsmdActivityID", StringComparison.OrdinalIgnoreCase))
		{
			if (SupportsActivityIDAndRequestID)
			{
				writer.WriteElementString(text, FormattersHelpers.ConvertToXml(propertyEntry.Value));
			}
		}
		else if (text.Equals("DbPropmsmdRequestMemoryLimit", StringComparison.OrdinalIgnoreCase))
		{
			if (!ConnectionInfo.IsOnPremFromCloudAccess)
			{
				writer.WriteElementString(text, FormattersHelpers.ConvertToXml(propertyEntry.Value));
			}
		}
		else
		{
			writer.WriteElementString(text, FormattersHelpers.ConvertToXml(propertyEntry.Value));
		}
	}

	internal virtual void WriteXmlaProperty(DictionaryEntry entry)
	{
		writer.WriteElementString((string)entry.Key, FormattersHelpers.ConvertToXml(entry.Value));
	}

	private void WriteParameters(IDataParameterCollection parameters)
	{
		if (parameters == null || parameters.Count <= 0)
		{
			return;
		}
		writer.WriteStartElement("Parameters");
		writer.WriteAttributeString("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
		writer.WriteAttributeString("xmlns:xsd", "http://www.w3.org/2001/XMLSchema");
		foreach (IDataParameter parameter in parameters)
		{
			if (parameter.Value == null)
			{
				continue;
			}
			writer.WriteStartElement("Parameter");
			writer.WriteElementString("Name", parameter.ParameterName);
			if (typeof(IDataReader).IsInstanceOfType(parameter.Value) || typeof(DataTable).IsInstanceOfType(parameter.Value))
			{
				WriteTabularParameterValue(parameter.Value);
			}
			else
			{
				writer.WriteStartElement("Value");
				if (typeof(DBNull) == parameter.Value.GetType())
				{
					writer.WriteAttributeString("xsi:nil", "true");
				}
				else
				{
					writer.WriteAttributeString("xsi:type", XmlTypeMapper.GetXmlType(parameter.Value.GetType()));
					writer.WriteString(FormattersHelpers.ConvertToXml(parameter.Value));
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	private void WriteTabularParameterValue(object value)
	{
		IDataReader dataReader = null;
		if (typeof(DataTable).IsInstanceOfType(value))
		{
			DataTable dataTable = (DataTable)value;
			dataReader = dataTable.CreateDataReader();
		}
		if (typeof(IDataReader).IsInstanceOfType(value))
		{
			dataReader = (IDataReader)value;
		}
		writer.WriteStartElement("Value");
		writer.WriteAttributeString("xmlns", "urn:schemas-microsoft-com:xml-analysis:rowset");
		writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		writer.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
		WriteTabularSchema(dataReader);
		while (dataReader.Read())
		{
			writer.WriteStartElement("row");
			for (int i = 0; i < dataReader.FieldCount; i++)
			{
				object value2 = dataReader.GetValue(i);
				if (value2 != null && !dataReader.IsDBNull(i))
				{
					writer.WriteStartElement(XmlConvert.EncodeLocalName(dataReader.GetName(i)));
					writer.WriteString(FormattersHelpers.ConvertToXml(value2));
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	private void WriteTabularSchema(IDataReader dataReader)
	{
		DataTable schemaTable = dataReader.GetSchemaTable();
		writer.WriteStartElement("schema", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("targetNamespace", "urn:schemas-microsoft-com:xml-analysis:rowset");
		writer.WriteAttributeString("elementFormDefault", "qualified");
		writer.WriteAttributeString("xmlns:sql", "urn:schemas-microsoft-com:xml-sql");
		writer.WriteStartElement("element", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("name", "root");
		writer.WriteStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
		writer.WriteStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("minOccurs", "0");
		writer.WriteAttributeString("maxOccurs", "unbounded");
		writer.WriteStartElement("element", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("name", "row");
		writer.WriteAttributeString("type", "row");
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement("simpleType", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("name", "uuid");
		writer.WriteStartElement("restriction", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("base", "xsd:string");
		writer.WriteStartElement("pattern", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("value", "[0-9a-zA-Z]{8}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{4}-[0-9a-zA-Z]{12}");
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteStartElement("complexType", "http://www.w3.org/2001/XMLSchema");
		writer.WriteAttributeString("name", "row");
		writer.WriteStartElement("sequence", "http://www.w3.org/2001/XMLSchema");
		for (int i = 0; i < schemaTable.Rows.Count; i++)
		{
			DataRow dataRow = schemaTable.Rows[i];
			writer.WriteStartElement("element", "http://www.w3.org/2001/XMLSchema");
			writer.WriteAttributeString("sql:field", dataRow["ColumnName"].ToString());
			writer.WriteAttributeString("name", XmlConvert.EncodeLocalName(dataRow["ColumnName"].ToString()));
			writer.WriteAttributeString("type", XmlTypeMapper.GetXmlType((Type)dataRow["DataType"]));
			if ((bool)dataRow["AllowDBNull"])
			{
				writer.WriteAttributeString("minOccurs", "0");
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	private void WriteRestrictions(IDictionary restrictions)
	{
		writer.WriteStartElement("Restrictions");
		if (restrictions != null && restrictions.Count > 0)
		{
			writer.WriteStartElement("RestrictionList");
			foreach (DictionaryEntry restriction in restrictions)
			{
				if (restriction.Value != null)
				{
					WriteXmlaProperty(restriction);
				}
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	internal void WriteStartDiscover(string requestType, string requestNamespace)
	{
		CheckConnection();
		try
		{
			writer.WriteStartElement("Discover", "urn:schemas-microsoft-com:xml-analysis");
			if (requestNamespace == null || requestNamespace.Length == 0)
			{
				writer.WriteElementString("RequestType", requestType);
				return;
			}
			writer.WriteStartElement("RequestType");
			writer.WriteAttributeString("xmlns", "rt", null, requestNamespace);
			writer.WriteString("rt:" + requestType);
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	internal void WriteEndDiscover(ListDictionary properties)
	{
		WriteEndDiscover(properties, null);
	}

	internal void WriteEndDiscover(ListDictionary properties, IDictionary requestProperties)
	{
		CheckConnection();
		try
		{
			IDictionary commandProperties = properties;
			PopulateActivityIDAndRequestID(ref commandProperties, isCommand: false);
			WriteProperties(properties, requestProperties);
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	private XmlReader Discover(string requestType, string requestNamespace, ListDictionary properties, IDictionary restrictions, bool sendNamespacesCompatibility, IDictionary requestProperties)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"", addCreateSession: false, sendNamespacesCompatibility, addGetSessionToken: false);
			WriteStartDiscover(requestType, requestNamespace);
			WriteRestrictions(restrictions);
			WriteEndDiscover(properties, requestProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		return SendMessage(endReceivalIfException: true, readSession: false, sendNamespacesCompatibility);
	}

	internal static XmlaResult ReadToXmlaResponse(XmlReader reader)
	{
		new XmlaResultCollection();
		reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		if (reader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			reader.Skip();
		}
		reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
		XmlaResult xmlaResult = new XmlaResult();
		if (CheckForSoapFault(reader, xmlaResult, throwIfError: false))
		{
			return xmlaResult;
		}
		return null;
	}

	internal static XmlaResultCollection ReadResponse(XmlReader reader, bool skipResults, bool throwIfError)
	{
		XmlaResultCollection xmlaResultCollection = new XmlaResultCollection();
		XmlaResult xmlaResult = new XmlaResult();
		reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		if (reader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			reader.Skip();
		}
		reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
		if (CheckForSoapFault(reader, xmlaResult, throwIfError: false))
		{
			xmlaResultCollection.Add(xmlaResult);
		}
		else
		{
			ReadExecuteResponsePrivate(reader, skipResults: true, xmlaResultCollection, xmlaResult);
		}
		CheckEndElement(reader, "Body", "http://schemas.xmlsoap.org/soap/envelope/");
		reader.ReadEndElement();
		CheckEndElement(reader, "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		reader.ReadEndElement();
		if (throwIfError && xmlaResultCollection.ContainsErrors)
		{
			throw XmlaResultCollection.ExceptionOnError(xmlaResultCollection);
		}
		return xmlaResultCollection;
	}

	internal XmlaResultCollection SendExecuteAndReadResponse(bool skipResults, bool throwIfError)
	{
		return SendExecuteAndReadResponse(skipResults, throwIfError, useBinaryXml: false);
	}

	internal XmlaResultCollection SendExecuteAndReadResponse(bool skipResults, bool throwIfError, bool useBinaryXml)
	{
		_ = TRACESWITCH.TraceVerbose;
		EndRequest(useBinaryXml);
		if (captureXml)
		{
			return null;
		}
		try
		{
			XmlaResultCollection xmlaResultCollection = new XmlaResultCollection();
			XmlaResult xmlaResult = new XmlaResult();
			reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			if (reader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
			{
				reader.Skip();
			}
			reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
			if (CheckForSoapFault(reader, xmlaResult, throwIfError: false))
			{
				xmlaResultCollection.Add(xmlaResult);
			}
			else
			{
				ReadExecuteResponsePrivate(reader, skipResults, xmlaResultCollection, xmlaResult);
			}
			CheckEndElement(reader, "Body", "http://schemas.xmlsoap.org/soap/envelope/");
			reader.ReadEndElement();
			CheckEndElement(reader, "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			reader.ReadEndElement();
			if (throwIfError && xmlaResultCollection.ContainsErrors)
			{
				throw XmlaResultCollection.ExceptionOnError(xmlaResultCollection);
			}
			return xmlaResultCollection;
		}
		catch (XmlException innerException)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	private static void ReadExecuteResponsePrivate(XmlReader reader, bool skipResults, XmlaResultCollection results, XmlaResult xmlaResult)
	{
		reader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
		reader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
		if (reader.IsStartElement("results", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults"))
		{
			ReadMultipleResults(reader, results, skipResults);
		}
		else
		{
			ReadRoot(reader, xmlaResult, skipResults);
			results.Add(xmlaResult);
		}
		CheckEndElement(reader, "return", "urn:schemas-microsoft-com:xml-analysis");
		reader.ReadEndElement();
		CheckEndElement(reader, "ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
		reader.ReadEndElement();
	}

	internal static bool IsMultipleResult(XmlReader reader)
	{
		return reader.IsStartElement("results", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
	}

	internal static bool IsAffectedObjects(XmlReader reader)
	{
		return reader.IsStartElement("AffectedObjects", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
	}

	private static void ReadMultipleResults(XmlReader reader, XmlaResultCollection results, bool skipResults)
	{
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			return;
		}
		string localname = (IsAffectedObjects(reader) ? "AffectedObjects" : "results");
		reader.ReadStartElement(localname, "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
		while (reader.IsStartElement())
		{
			XmlaResult xmlaResult = new XmlaResult();
			ReadRoot(reader, xmlaResult, skipResults);
			results.Add(xmlaResult);
		}
		CheckEndElement(reader, localname, "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
		reader.ReadEndElement();
	}

	private static void ReadRoot(XmlReader reader, XmlaResult xmlaResult, bool skipResults)
	{
		if (reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty"))
		{
			ReadEmptyRoot(reader, xmlaResult, skipResults);
			return;
		}
		if (reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset"))
		{
			ReadRowsetRoot(reader, xmlaResult, skipResults);
			return;
		}
		if (reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			ReadDatasetRoot(reader, xmlaResult, skipResults);
			return;
		}
		throw new ResponseFormatException(XmlaSR.UnexpectedElement(reader.LocalName, reader.NamespaceURI), "Expected root element");
	}

	private static void ReadEmptyRoot(XmlReader reader, XmlaResult xmlaResult, bool skipResults)
	{
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			if (!skipResults)
			{
				xmlaResult.SetValue(string.Empty);
			}
			return;
		}
		reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty");
		CheckAndSkipXsdSchema(reader);
		if (!CheckForException(reader, xmlaResult, throwIfError: false))
		{
			CheckForMessages(reader, xmlaResult.Messages);
		}
		if (!IsEndElement(reader, "root", "urn:schemas-microsoft-com:xml-analysis:empty"))
		{
			throw new ResponseFormatException(XmlaSR.EmptyRootIsNotEmpty, string.Format(CultureInfo.InvariantCulture, "Expected end of {0}:{1} element, got {2}", "urn:schemas-microsoft-com:xml-analysis:empty", "root", reader.Name));
		}
		reader.ReadEndElement();
	}

	private static bool IsEndElement(XmlReader reader, string localName, string ns)
	{
		reader.MoveToContent();
		if (reader.NodeType == XmlNodeType.EndElement && reader.LocalName == localName)
		{
			return reader.NamespaceURI == ns;
		}
		return false;
	}

	private static bool CheckAndSkipXsdSchema(XmlReader reader)
	{
		if (reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
		{
			reader.Skip();
			return true;
		}
		return false;
	}

	private static void ReadRowsetRoot(XmlReader reader, XmlaResult xmlaResult, bool skipResults)
	{
		if (skipResults)
		{
			reader.Skip();
		}
		else
		{
			xmlaResult.SetValue(reader.ReadInnerXml());
		}
	}

	private static void ReadDatasetRoot(XmlReader reader, XmlaResult xmlaResult, bool skipResults)
	{
		if (skipResults)
		{
			reader.Skip();
		}
		else
		{
			xmlaResult.SetValue(reader.ReadInnerXml());
		}
	}

	public void CancelCommand(string sessionID)
	{
		if (sessionID == null || sessionID.Length == 0)
		{
			throw new ArgumentException(XmlaSR.Cancel_SessionIDNotSpecified);
		}
		CheckConnection();
		string text = SessionID;
		try
		{
			SessionID = sessionID;
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Cancel", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteEndElement();
			WriteEndCommand(ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		finally
		{
			SessionID = text;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	private string PopulateActivityIDAndRequestIDIntoProperties(string properties, IDictionary commandProperties, bool propertiesXmlIsComplete)
	{
		if (SupportsActivityIDAndRequestID)
		{
			if (propertiesXmlIsComplete)
			{
				if (string.IsNullOrEmpty(properties))
				{
					properties = string.Format(CultureInfo.InvariantCulture, "<{0}></{0}>", "PropertyList");
				}
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(properties);
				XmlNode xmlNode = xmlDocument.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/{0}", "PropertyList"));
				if (xmlNode != null && commandProperties != null && commandProperties.Contains("DbpropMsmdActivityID"))
				{
					XmlElement xmlElement = xmlDocument.CreateElement("DbpropMsmdActivityID");
					xmlElement.InnerText = commandProperties["DbpropMsmdActivityID"].ToString();
					XmlElement xmlElement2 = xmlDocument.CreateElement("DbpropMsmdRequestID");
					xmlElement2.InnerText = commandProperties["DbpropMsmdRequestID"].ToString();
					xmlNode.AppendChild(xmlElement);
					xmlNode.AppendChild(xmlElement2);
					if (SupportsCurrentActivityID && commandProperties.Contains("DbpropMsmdCurrentActivityID"))
					{
						XmlElement newChild = xmlDocument.CreateElement("DbpropMsmdCurrentActivityID");
						xmlElement2.InnerText = commandProperties["DbpropMsmdCurrentActivityID"].ToString();
						xmlNode.AppendChild(newChild);
					}
				}
				return xmlDocument.OuterXml;
			}
			if (commandProperties != null && commandProperties.Contains("DbpropMsmdActivityID"))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", "DbpropMsmdActivityID", commandProperties["DbpropMsmdActivityID"].ToString());
				string text2 = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", "DbpropMsmdRequestID", commandProperties["DbpropMsmdRequestID"].ToString());
				properties = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", properties, text, text2);
				if (SupportsCurrentActivityID && commandProperties.Contains("DbpropMsmdCurrentActivityID"))
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", "DbpropMsmdCurrentActivityID", commandProperties["DbpropMsmdCurrentActivityID"].ToString());
					properties = string.Format(CultureInfo.InvariantCulture, "{0}{1}", properties, text3);
				}
			}
		}
		return properties;
	}

	internal XmlReader SendMessage(bool endReceivalIfException, bool readSession, bool readNamespaceCompatibility)
	{
		if (TRACESWITCH.TraceVerbose)
		{
			StackTrace stackTrace = new StackTrace();
			stackTrace.GetFrame(1).GetMethod();
		}
		EndRequest();
		if (captureXml)
		{
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace2 = new StackTrace();
				stackTrace2.GetFrame(1).GetMethod();
			}
			return null;
		}
		try
		{
			reader.ReadStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			ReadEnvelopeHeader(reader, readSession, readNamespaceCompatibility);
			reader.ReadStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/");
			CheckForError(reader, new XmlaResult(), throwIfError: true);
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace3 = new StackTrace();
				stackTrace3.GetFrame(1).GetMethod();
			}
			return reader;
		}
		catch (XmlException innerException)
		{
			if (endReceivalIfException)
			{
				EndReceival(closeReader: true);
			}
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace4 = new StackTrace();
				stackTrace4.GetFrame(1).GetMethod();
			}
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			CloseAll();
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace5 = new StackTrace();
				stackTrace5.GetFrame(1).GetMethod();
			}
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (ResponseFormatException)
		{
			if (endReceivalIfException)
			{
				EndReceival(closeReader: true);
			}
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace6 = new StackTrace();
				stackTrace6.GetFrame(1).GetMethod();
			}
			throw;
		}
		catch (XmlaException)
		{
			if (endReceivalIfException)
			{
				EndReceival(closeReader: true);
			}
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace7 = new StackTrace();
				stackTrace7.GetFrame(1).GetMethod();
			}
			throw;
		}
		catch (Exception)
		{
			CloseAll();
			if (TRACESWITCH.TraceVerbose)
			{
				StackTrace stackTrace8 = new StackTrace();
				stackTrace8.GetFrame(1).GetMethod();
			}
			throw;
		}
	}

	internal static void CheckEndElement(XmlReader reader, string localname)
	{
		reader.MoveToContent();
		if (reader.LocalName != localname)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected end of {0} element, got {1}", localname, reader.Name));
		}
	}

	internal static void CheckEndElement(XmlReader reader, string localname, string ns)
	{
		reader.MoveToContent();
		if (reader.LocalName != localname || reader.NamespaceURI != ns)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Exected end of {0}:{1} element, got {2}", ns, localname, reader.Name));
		}
	}

	internal static void CheckAndSkipEmptyElement(XmlReader reader, string localname, string ns)
	{
		if (!reader.IsStartElement(localname, ns))
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1} element, got {2}", ns, localname, reader.Name));
		}
		if (!reader.IsEmptyElement)
		{
			reader.ReadStartElement();
			if (!IsEndElement(reader, localname, ns))
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected end of {0}:{1} element, got {2}", ns, localname, reader.Name));
			}
			reader.ReadEndElement();
		}
		else
		{
			reader.Skip();
		}
	}

	internal static bool IsEmptyResultS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty");
	}

	internal static bool IsExecuteResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
	}

	internal static bool IsDiscoverResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
	}

	internal static bool IsDatasetResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:mddataset");
	}

	internal static bool IsRowsetResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
	}

	internal static bool IsMultipleResultResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("results", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
	}

	internal static bool IsAffectedObjectsResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		return reader.IsStartElement("AffectedObjects", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
	}

	internal static void ReadUptoRoot(XmlReader reader)
	{
		if (IsExecuteResponseS(reader))
		{
			StartExecuteResponseS(reader);
		}
		else if (IsDiscoverResponseS(reader))
		{
			StartDiscoverResponseS(reader);
		}
		else if (!IsEmptyResultS(reader) && !IsRootElementS(reader))
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected execute response, discover response, empty result, or root, got {0}", reader.Name));
		}
		if (!reader.EOF)
		{
			reader.MoveToContent();
		}
	}

	private static void SkipXmlaMessages(XmlReader reader)
	{
		if (reader.IsStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception"))
		{
			XmlaMessageCollection xmlaMessages = new XmlaMessageCollection();
			ReadXmlaMessages(reader, xmlaMessages);
		}
	}

	internal static void ReadEmptyRootS(XmlReader reader)
	{
		XmlaResult xmlaResult = new XmlaResult();
		ReadEmptyRoot(reader, xmlaResult, skipResults: true);
		if (xmlaResult.ContainsErrors)
		{
			throw XmlaResultCollection.ExceptionOnError(xmlaResult);
		}
	}

	internal static void StartElementS(XmlReader reader, string element, string xmlNamespace)
	{
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement(element, xmlNamespace);
	}

	internal static void EndElementS(XmlReader reader, string element, string xmlNamespace)
	{
		CheckForException(reader, null, throwIfError: true);
		ReadEndElementS(reader, element, xmlNamespace);
	}

	internal static void StartExecuteResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
	}

	internal static void EndExecuteResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		ReadEndElementS(reader, "return", "urn:schemas-microsoft-com:xml-analysis");
		CheckForException(reader, null, throwIfError: true);
		ReadEndElementS(reader, "ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
	}

	internal static void StartDiscoverResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
	}

	internal static void EndDiscoverResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		ReadEndElementS(reader, "return", "urn:schemas-microsoft-com:xml-analysis");
		CheckForException(reader, null, throwIfError: true);
		ReadEndElementS(reader, "DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
	}

	internal static void StartDatasetResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:mddataset");
	}

	internal static void EndDatasetResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		SkipXmlaMessages(reader);
		ReadEndElementS(reader, "root", "urn:schemas-microsoft-com:xml-analysis:mddataset");
	}

	internal static void StartRowsetResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
	}

	internal static void EndRowsetResponseS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		SkipXmlaMessages(reader);
		ReadEndElementS(reader, "root", "urn:schemas-microsoft-com:xml-analysis:rowset");
	}

	internal static void ReadEndElementS(XmlReader reader, string name, string ns)
	{
		CheckForException(reader, null, throwIfError: true);
		if (reader.MoveToContent() != XmlNodeType.EndElement || reader.LocalName != name || reader.NamespaceURI != ns)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1}, got {2}", ns, name, reader.Name));
		}
		reader.ReadEndElement();
	}

	internal static bool IsRootElementS(XmlReader reader)
	{
		CheckForException(reader, null, throwIfError: true);
		if (!reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty") && !reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset"))
		{
			return reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:mddataset");
		}
		return true;
	}

	internal void EndReceival()
	{
		EndReceival(closeReader: true);
	}

	internal void EndReceival(bool closeReader)
	{
		try
		{
			if (xmlaStream != null && connected && connectionState == ConnectionState.Fetching)
			{
				xmlaStream.Skip();
				connectionState = ConnectionState.Open;
			}
			lock (lockForCloseAll)
			{
				if (reader != null)
				{
					if (closeReader)
					{
						reader.Close();
					}
					reader = null;
				}
			}
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			CloseAll();
			throw;
		}
	}

	private static int GetInstancePort(ConnectionInfo connectionInfo)
	{
		if (connectionInfo.InstanceName == null)
		{
			if (connectionInfo.Port == null)
			{
				return 2383;
			}
			try
			{
				return int.Parse(connectionInfo.Port, CultureInfo.InvariantCulture);
			}
			catch (FormatException innerException)
			{
				throw new ConnectionException(XmlaSR.ConnectionString_Invalid, innerException);
			}
			catch (OverflowException innerException2)
			{
				throw new ConnectionException(XmlaSR.ConnectionString_Invalid, innerException2);
			}
		}
		ConnectionInfo connectionInfo2 = connectionInfo.CloneForInstanceLookup();
		XmlaClient xmlaClient = new XmlaClient();
		xmlaClient.Connect(connectionInfo2, beginSession: false);
		try
		{
			ListDictionary listDictionary = new ListDictionary();
			listDictionary.Add("INSTANCE_NAME", connectionInfo.InstanceName);
			XmlReader xmlReader = xmlaClient.Discover("DISCOVER_INSTANCES", null, connectionInfo2.ExtendedProperties, listDictionary, sendNamespacesCompatibility: false, null);
			xmlReader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("return");
			xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
			if (!xmlReader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
			{
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1} element, got {2}", "http://www.w3.org/2001/XMLSchema", "schema", xmlReader.Name));
			}
			xmlReader.Skip();
			if (xmlReader.IsStartElement("row", "urn:schemas-microsoft-com:xml-analysis:rowset"))
			{
				xmlReader.ReadStartElement();
				while (xmlReader.IsStartElement())
				{
					if (xmlReader.IsStartElement("INSTANCE_PORT_NUMBER", "urn:schemas-microsoft-com:xml-analysis:rowset"))
					{
						if (!int.TryParse(xmlReader.ReadElementString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
						{
							break;
						}
						return result;
					}
					xmlReader.Skip();
				}
			}
			throw new ConnectionException(XmlaSR.Instance_NotFound(connectionInfo.InstanceName, connectionInfo.Server));
		}
		finally
		{
			xmlaClient.Disconnect(endSession: false);
		}
	}

	private static TcpClient GetTcpClient(ConnectionInfo connectionInfo)
	{
		int instancePort = GetInstancePort(connectionInfo);
		string text = connectionInfo.Location;
		if (text == null)
		{
			text = (connectionInfo.IsServerLocal ? "localhost" : connectionInfo.Server);
		}
		if (string.Compare(text, Environment.MachineName, StringComparison.OrdinalIgnoreCase) == 0 && InternalGetComputerName(ComputerNameFormat.ComputerNameNetBIOS) == InternalGetComputerName(ComputerNameFormat.ComputerNamePhysicalNetBIOS))
		{
			text = "localhost";
		}
		TcpClient tcpClient = null;
		try
		{
			if (IPAddress.TryParse(text, out var address))
			{
				tcpClient = new TcpClient(address.AddressFamily);
				tcpClient.Connect(address, instancePort);
			}
			else
			{
				tcpClient = new TcpClient(text, instancePort);
			}
		}
		catch (ArgumentNullException innerException)
		{
			throw new ConnectionException(XmlaSR.ConnectionString_Invalid, innerException);
		}
		catch (ArgumentOutOfRangeException innerException2)
		{
			throw new ConnectionException(XmlaSR.ConnectionString_Invalid, innerException2);
		}
		catch (ArgumentException innerException3)
		{
			throw new ConnectionException(connectionInfo.IsForSqlBrowser ? XmlaSR.CannotConnectToRedirector : XmlaSR.CannotConnect, innerException3);
		}
		catch (SocketException innerException4)
		{
			throw new ConnectionException(connectionInfo.IsForSqlBrowser ? XmlaSR.CannotConnectToRedirector : XmlaSR.CannotConnect, innerException4);
		}
		tcpClient.NoDelay = true;
		tcpClient.ReceiveBufferSize = BufferSizeForNetworkStream;
		tcpClient.SendBufferSize = BufferSizeForNetworkStream;
		return tcpClient;
	}

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool GetComputerNameEx([In][MarshalAs(UnmanagedType.I4)] int nameFormat, [MarshalAs(UnmanagedType.LPTStr)][Out] StringBuilder name, [In][Out] ref int size);

	private static string InternalGetComputerName(ComputerNameFormat nameFormat)
	{
		int size = 64;
		StringBuilder stringBuilder = new StringBuilder(size);
		if (!GetComputerNameEx((int)nameFormat, stringBuilder, ref size))
		{
			int lastError = (int)UnsafeNclNativeMethods.GetLastError();
			throw new ConnectionException(XmlaSR.CannotConnect, new Win32Exception(lastError));
		}
		return stringBuilder.ToString();
	}

	private void SetReadWriteTimeouts(int readTimeoutMilliseconds, int writeTimeoutMilliseconds)
	{
		tcpClient.ReceiveTimeout = ((writeTimeoutMilliseconds != -1 && writeTimeoutMilliseconds >= 0) ? writeTimeoutMilliseconds : 0);
		tcpClient.SendTimeout = ((readTimeoutMilliseconds != -1 && readTimeoutMilliseconds >= 0) ? readTimeoutMilliseconds : 0);
	}

	internal void CheckConnection()
	{
		if (!connected && !captureXml)
		{
			if (userOpened)
			{
				throw new ConnectionException(XmlaSR.NotConnected);
			}
			throw new InvalidOperationException(XmlaSR.NotConnected);
		}
		CheckIfReaderDetached();
	}

	private void CheckIfReaderDetached()
	{
		if (IsReaderDetached)
		{
			throw new InvalidOperationException(XmlaSR.ConnectionCannotBeUsedWhileXmlReaderOpened);
		}
	}

	internal static XmlReader GetReaderToReturnToPublic(XmlReader reader)
	{
		if (reader is XmlaReader { IsReaderDetached: false } xmlaReader)
		{
			xmlaReader.DetachReader();
		}
		return reader;
	}

	internal void HandleMessageCreationException()
	{
		if (captureXml)
		{
			connectionState = ConnectionState.Closed;
			if (writer != null)
			{
				writer.Close();
				writer = null;
			}
			if (logEntry != null)
			{
				logEntry.Close();
				logEntry = null;
			}
		}
		else
		{
			CloseAll();
		}
	}

	private void WriteBeginSession()
	{
		writer.WriteStartElement("BeginSession", "urn:schemas-microsoft-com:xml-analysis");
		writer.WriteAttributeString("soap", "mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", "1");
		writer.WriteEndElement();
	}

	private void WriteBeginGetSessionToken()
	{
		writer.WriteStartElement("BeginGetSessionToken", "http://schemas.microsoft.com/analysisservices/2003/xmla");
		writer.WriteAttributeString("soap", "mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", "1");
		writer.WriteEndElement();
	}

	private void WriteSessionId()
	{
		writer.WriteStartElement("XA", "Session", "urn:schemas-microsoft-com:xml-analysis");
		writer.WriteAttributeString("soap", "mustUnderstand", "http://schemas.xmlsoap.org/soap/envelope/", "1");
		writer.WriteAttributeString("SessionId", SessionID);
		writer.WriteEndElement();
	}

	private void WriteVersionHeader()
	{
		writer.WriteStartElement("Version", "http://schemas.microsoft.com/analysisservices/2003/engine/2");
		writer.WriteAttributeString("Sequence", "500");
		writer.WriteEndElement();
	}

	private void ReadEnvelopeHeader(XmlReader reader, bool readSession, bool readNamepsaceCompatibility)
	{
		if (!reader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			return;
		}
		reader.ReadStartElement();
		while (reader.IsStartElement())
		{
			if (reader.IsStartElement("Session", "urn:schemas-microsoft-com:xml-analysis"))
			{
				if (readSession)
				{
					SessionID = reader.GetAttribute("SessionId");
					CheckAndSkipEmptyElement(reader, "Session", "urn:schemas-microsoft-com:xml-analysis");
				}
				else
				{
					reader.Skip();
				}
				continue;
			}
			if (reader.IsStartElement("Session", "http://schemas.xmlsoap.org/soap/envelope/"))
			{
				if (readSession)
				{
					SessionID = reader.GetAttribute("SessionId");
					CheckAndSkipEmptyElement(reader, "Session", "http://schemas.xmlsoap.org/soap/envelope/");
				}
				else
				{
					reader.Skip();
				}
				continue;
			}
			if (reader.IsStartElement("NamespaceCompatibility", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				if (readNamepsaceCompatibility)
				{
					namespacesManager.PopulateIgnorableNamespaces(reader);
				}
				else
				{
					reader.Skip();
				}
				continue;
			}
			string attribute = reader.GetAttribute("mustUnderstand");
			if (attribute == null || attribute.Trim() == "0")
			{
				reader.Skip();
				continue;
			}
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Unexpected value of MustUnderstand attribute: '{0}'", attribute));
		}
		reader.ReadEndElement();
	}

	private string GetTokenFromEnvelopeHeader(XmlReader reader)
	{
		string result = string.Empty;
		if (reader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
		{
			reader.ReadStartElement();
			while (reader.IsStartElement())
			{
				if (!reader.IsStartElement("SessionToken", "http://schemas.microsoft.com/analysisservices/2003/xmla"))
				{
					continue;
				}
				string text = reader.ReadOuterXml();
				int num = text.IndexOf(">", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					int num2 = text.IndexOf(string.Format(CultureInfo.InvariantCulture, "</{0}>", "SessionToken"), StringComparison.OrdinalIgnoreCase);
					if (num2 != -1)
					{
						result = text.Substring(num + 1, num2 - num - 1).Trim();
					}
				}
				break;
			}
		}
		return result;
	}

	public void BeginSession()
	{
		CheckConnection();
		CreateSession((connInfo == null) ? null : connInfo.ExtendedProperties, sendNamespaceCompatibility: false, string.Empty);
	}

	internal static void TraceVerbose(string message, params object[] args)
	{
	}

	internal static void TraceWarning(string message, params object[] args)
	{
	}

	internal static void TraceError(string message, params object[] args)
	{
	}

	public ConnectionState GetConnectionState(bool pingServer)
	{
		if (!connected)
		{
			return ConnectionState.Closed;
		}
		if (writer != null)
		{
			return ConnectionState.Executing;
		}
		if (reader != null)
		{
			return ConnectionState.Fetching;
		}
		if (pingServer)
		{
			try
			{
				ExecuteStatement(string.Empty, null, out var _, skipResult: true, propertiesXmlIsComplete: false);
				return ConnectionState.Open;
			}
			catch (ConnectionException)
			{
				return ConnectionState.Broken;
			}
		}
		return ConnectionState.Open;
	}

	internal void SetConnectionInfo(ConnectionInfo ci)
	{
		connInfo = ci;
	}

	public void Connect(string connectionString)
	{
		Connect(new ConnectionInfo(connectionString));
	}

	public void Connect(string connectionString, bool beginSession)
	{
		Connect(new ConnectionInfo(connectionString), beginSession);
	}

	public void Connect(string connectionString, string sessionID)
	{
		Connect(new ConnectionInfo(connectionString), sessionID);
	}

	public void Connect(ConnectionInfo connectionInfo)
	{
		if (connectionInfo == null)
		{
			throw new ArgumentNullException("connectionInfo");
		}
		sessionID = (string.IsNullOrEmpty(connectionInfo.SessionID) ? null : connectionInfo.SessionID);
		bool beginSession = SessionID == null;
		Connect(connectionInfo, beginSession);
	}

	public void Disconnect()
	{
		Disconnect(endSession: true);
	}

	public void Reconnect()
	{
		if (connInfo == null)
		{
			throw new InvalidOperationException(XmlaSR.Reconnect_ConnectionInfoIsMissing);
		}
		if (connected)
		{
			CloseAll();
		}
		if (sessionID == null)
		{
			Connect(connInfo);
			return;
		}
		Connect(connInfo, sessionID);
		try
		{
			ExecuteStatement(string.Empty, null, out var _, skipResult: true, propertiesXmlIsComplete: false);
		}
		catch (ConnectionException)
		{
			Disconnect(endSession: false);
			Connect(connInfo);
		}
		catch (XmlaException)
		{
			Disconnect(endSession: false);
			Connect(connInfo);
		}
	}

	private void WriteEndCommand(string properties, bool propertiesXmlIsComplete, string parameters, bool parametersXmlIsComplete, IDictionary commandProperties)
	{
		CheckConnection();
		try
		{
			if (captureXml)
			{
				return;
			}
			properties = PopulateActivityIDAndRequestIDIntoProperties(properties, commandProperties, propertiesXmlIsComplete);
			writer.WriteEndElement();
			WriteProperties(properties, !propertiesXmlIsComplete);
			if (parameters != null && parameters.Length > 0)
			{
				if (parametersXmlIsComplete)
				{
					writer.WriteRaw(parameters);
				}
				else
				{
					writer.WriteStartElement("Parameters");
					writer.WriteAttributeString("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
					writer.WriteAttributeString("xmlns:xsd", "http://www.w3.org/2001/XMLSchema");
					writer.WriteRaw(parameters);
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	private void WriteProperties(string properties, bool writeListElement)
	{
		writer.WriteStartElement("Properties");
		if (properties != null)
		{
			if (writeListElement)
			{
				writer.WriteStartElement("PropertyList");
				writer.WriteRaw(properties);
				writer.WriteEndElement();
			}
			else
			{
				writer.WriteRaw(properties);
			}
		}
		writer.WriteEndElement();
	}

	private void ExecuteStatement(string statement, string properties, out string result, bool skipResult, bool propertiesXmlIsComplete)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteStatement(statement);
			WriteEndCommand(properties, propertiesXmlIsComplete, null, parametersXmlIsComplete: true, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendMessageAndReturnResult(out result, skipResult);
	}

	private void Cancel(string sessionID, string spID, string connectionID, bool cancelAssociated)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("Cancel", "http://schemas.microsoft.com/analysisservices/2003/engine");
			if (sessionID != null)
			{
				writer.WriteElementString("SessionID", sessionID);
			}
			if (connectionID != null)
			{
				writer.WriteElementString("ConnectionID", connectionID);
			}
			if (spID != null)
			{
				writer.WriteElementString("SPID", spID);
			}
			if (cancelAssociated)
			{
				writer.WriteElementString("CancelAssociated", XmlConvert.ToString(cancelAssociated));
			}
			writer.WriteEndElement();
			WriteEndCommand(ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	internal void CancelSession(string sessionID)
	{
		if (sessionID == null || sessionID.Length == 0)
		{
			throw new ArgumentException(XmlaSR.Cancel_SessionIDNotSpecified);
		}
		Cancel(sessionID, null, null, cancelAssociated: false);
	}

	internal void CancelSession(string sessionID, bool cancelAssociated)
	{
		if (sessionID == null || sessionID.Length == 0)
		{
			throw new ArgumentException(XmlaSR.Cancel_SessionIDNotSpecified);
		}
		Cancel(sessionID, null, null, cancelAssociated);
	}

	internal void CancelSession(int spid, bool cancelAssociated)
	{
		Cancel(null, XmlConvert.ToString(spid), null, cancelAssociated);
	}

	internal void CancelConnection(int connectionID, bool cancelAssociated)
	{
		Cancel(null, null, XmlConvert.ToString(connectionID), cancelAssociated);
	}

	internal void WriteStartBatch(bool transactional, bool processAffected, bool skipVolatileObjects)
	{
		CheckConnection();
		try
		{
			writer.WriteStartElement("Batch", "http://schemas.microsoft.com/analysisservices/2003/engine");
			if (!transactional)
			{
				writer.WriteAttributeString("Transaction", XmlConvert.ToString(transactional));
			}
			if (processAffected)
			{
				writer.WriteAttributeString("ProcessAffectedObjects", XmlConvert.ToString(processAffected));
			}
			if (skipVolatileObjects)
			{
				writer.WriteAttributeString("SkipVolatileObjects", XmlConvert.ToString(skipVolatileObjects));
			}
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	internal void WriteEndBatch()
	{
		CheckConnection();
		try
		{
			writer.WriteEndElement();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
	}

	internal void WriteCommandText(string commandText)
	{
		CommandFormat commandFormat = GetCommandFormat(commandText);
		if (commandFormat == CommandFormat.Json)
		{
			WriteStatement(commandText);
		}
		else
		{
			WriteCommandContent(commandText);
		}
	}

	private void SendMessageAndReturnResult(out string result, bool skipResult)
	{
		result = null;
		try
		{
			XmlReader xmlReader = SendMessage(endReceivalIfException: false, readSession: false, readNamespaceCompatibility: false);
			if (xmlReader != null && !skipResult)
			{
				xmlReader.MoveToContent();
				result = xmlReader.ReadInnerXml();
			}
		}
		catch (XmlException innerException)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	public void ImageLoad(string databaseName, string databaseId, Stream sourceDbStream, bool allowOverwrite, string readWriteMode)
	{
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("ImageLoad", "http://schemas.microsoft.com/analysisservices/2003/engine");
			if (allowOverwrite)
			{
				writer.WriteAttributeString("AllowOverwrite", "true");
			}
			writer.WriteElementString("DatabaseName", databaseName);
			writer.WriteElementString("DatabaseID", databaseId);
			writer.WriteStartElement("ReadWriteMode", "http://schemas.microsoft.com/analysisservices/2008/engine/100");
			writer.WriteString(readWriteMode);
			writer.WriteEndElement();
			writer.WriteStartElement("Data");
			int num = 0;
			byte[] array = new byte[65536];
			do
			{
				num = sourceDbStream.Read(array, 0, array.Length);
				if (num != 0)
				{
					writer.WriteStartElement("DataBlock");
					writer.WriteBase64(array, 0, num);
					writer.WriteEndElement();
				}
			}
			while (num != 0);
			writer.WriteEndElement();
			writer.WriteEndElement();
			WriteEndCommand(ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendExecuteAndReadResponse(skipResults: false, throwIfError: true);
	}

	public void BinaryImageLoad(string databaseName, string databaseId, Stream sourceAbfStream, bool allowOverwrite, string readWriteMode)
	{
		DataType requestDataType = xmlaStream.GetRequestDataType();
		TransportCapabilitiesAwareXmlaStream transportCapabilitiesAwareXmlaStream = null;
		try
		{
			CheckConnection();
			transportCapabilitiesAwareXmlaStream = (TransportCapabilitiesAwareXmlaStream)((CompressedStream)xmlaStream).BaseXmlaStream;
			requestDataType = xmlaStream.GetRequestDataType();
			transportCapabilitiesAwareXmlaStream.SetRequestDataType(DataType.BinaryXml);
			connectionState = ConnectionState.Executing;
			IDictionary commandProperties = null;
			PopulateActivityIDAndRequestID(ref commandProperties, isCommand: true);
			WriteContent(xmlaStream, preSessionID, SessionID, BinaryXmlTokenType.XmlAttribute);
			WriteContent(xmlaStream, preDatabaseName, databaseName, BinaryXmlTokenType.StringContent);
			WriteContent(xmlaStream, preDatabaseID, databaseId, BinaryXmlTokenType.StringContent);
			WriteContent(xmlaStream, preReadWriteMode, readWriteMode, BinaryXmlTokenType.StringContent);
			WriteAbfContent(xmlaStream, preAbfContent, sourceAbfStream, BinaryXmlTokenType.BinaryContent);
			WriteContent(xmlaStream, localeBegin, (string)ConnectionInfo.ExtendedProperties["LocaleIdentifier"], BinaryXmlTokenType.Int32Content);
			WriteContent(xmlaStream, localeEnd, null, BinaryXmlTokenType.StringContent);
			WritePropertiesBinaryXmla(xmlaStream, commandProperties);
			WriteContent(xmlaStream, endContent, null, BinaryXmlTokenType.StringContent);
		}
		catch (IOException innerException)
		{
			transportCapabilitiesAwareXmlaStream?.SetRequestDataType(requestDataType);
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			transportCapabilitiesAwareXmlaStream?.SetRequestDataType(requestDataType);
			HandleMessageCreationException();
			throw;
		}
		try
		{
			SendExecuteAndReadResponse(skipResults: false, throwIfError: true, useBinaryXml: true);
		}
		finally
		{
			transportCapabilitiesAwareXmlaStream?.SetRequestDataType(requestDataType);
		}
	}

	private void WritePropertiesBinaryXmla(Stream xmlaStream, IDictionary commandProperties)
	{
		if (SupportsActivityIDAndRequestID && commandProperties.Contains("DbpropMsmdActivityID"))
		{
			WriteContent(this.xmlaStream, activityIDBegin, ((Guid)commandProperties["DbpropMsmdActivityID"]/*cast due to .constrained prefix*/).ToString(), BinaryXmlTokenType.StringContent);
			WriteContent(this.xmlaStream, activityIDEnd, null, BinaryXmlTokenType.StringContent);
		}
		if (SupportsActivityIDAndRequestID && commandProperties.Contains("DbpropMsmdRequestID"))
		{
			WriteContent(this.xmlaStream, requestIDBegin, ((Guid)commandProperties["DbpropMsmdRequestID"]/*cast due to .constrained prefix*/).ToString(), BinaryXmlTokenType.StringContent);
			WriteContent(this.xmlaStream, requestIDEnd, null, BinaryXmlTokenType.StringContent);
		}
		if (SupportsCurrentActivityID && commandProperties.Contains("DbpropMsmdCurrentActivityID"))
		{
			WriteContent(this.xmlaStream, currentActivityIDBegin, ((Guid)commandProperties["DbpropMsmdCurrentActivityID"]/*cast due to .constrained prefix*/).ToString(), BinaryXmlTokenType.StringContent);
			WriteContent(this.xmlaStream, currentActivityIDEnd, null, BinaryXmlTokenType.StringContent);
		}
	}

	private void WriteContent(Stream xmlaStream, byte[] preContent, string content, BinaryXmlTokenType tokenType)
	{
		xmlaStream.Write(preContent, 0, preContent.Length);
		if (content != null)
		{
			WriteStartToken(xmlaStream, tokenType);
			byte[] array;
			if (tokenType == BinaryXmlTokenType.Int32Content)
			{
				int value = int.Parse(content);
				array = BitConverter.GetBytes(value);
			}
			else
			{
				WriteLength(xmlaStream, (ulong)content.Length);
				array = new byte[content.Length * 2];
				Buffer.BlockCopy(content.ToCharArray(), 0, array, 0, array.Length);
			}
			xmlaStream.Write(array, 0, array.Length);
		}
	}

	private void WriteAbfContent(Stream xmlsStream, byte[] preContent, Stream abfContent, BinaryXmlTokenType tokenType)
	{
		xmlsStream.Write(preContent, 0, preContent.Length);
		if (abfContent == null)
		{
			return;
		}
		WriteStartToken(xmlsStream, tokenType);
		WriteLength(xmlsStream, (ulong)abfContent.Length);
		int num = 0;
		byte[] array = new byte[65536];
		abfContent.Position = 0L;
		do
		{
			num = abfContent.Read(array, 0, array.Length);
			if (num != 0)
			{
				xmlsStream.Write(array, 0, num);
			}
		}
		while (num != 0);
	}

	private void WriteLength(Stream xmlaStream, ulong length)
	{
		for (int i = 0; (i <= 4 && length != 0) || i == 0; i++)
		{
			byte b = (byte)(length & 0x7F);
			length >>= 7;
			if (length != 0)
			{
				b |= 0x80;
			}
			xmlaStream.WriteByte(b);
		}
	}

	private void WriteStartToken(Stream xmlaStream, BinaryXmlTokenType tokenType)
	{
		switch (tokenType)
		{
		case BinaryXmlTokenType.BinaryContent:
			xmlaStream.WriteByte(12);
			break;
		case BinaryXmlTokenType.XmlAttribute:
			xmlaStream.WriteByte(14);
			break;
		case BinaryXmlTokenType.Int32Content:
			xmlaStream.WriteByte(2);
			break;
		default:
			xmlaStream.WriteByte(17);
			break;
		}
	}

	public void ImageSave(string databaseId, Stream targetDbStream)
	{
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteStartElement("ImageSave", "http://schemas.microsoft.com/analysisservices/2003/engine");
			writer.WriteStartElement("Object");
			writer.WriteElementString("DatabaseID", databaseId);
			writer.WriteEndElement();
			writer.WriteElementString("Data", "true");
			writer.WriteEndElement();
			WriteEndCommand(ConnectionInfo.ExtendedProperties, commandProperties, null);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		try
		{
			XmlReader xmlReader = SendMessage(endReceivalIfException: true, readSession: false, readNamespaceCompatibility: false);
			if (xmlReader == null)
			{
				return;
			}
			xmlReader.MoveToContent();
			xmlReader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("return", "urn:schemas-microsoft-com:xml-analysis");
			xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
			if (xmlReader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
			{
				xmlReader.Skip();
			}
			int num = 0;
			byte[] array = new byte[65536];
			while (xmlReader.IsStartElement("row", "urn:schemas-microsoft-com:xml-analysis:rowset"))
			{
				xmlReader.ReadStartElement();
				while ((num = xmlReader.ReadElementContentAsBase64(array, 0, array.Length)) > 0)
				{
					targetDbStream.Write(array, 0, num);
				}
				xmlReader.ReadEndElement();
			}
			xmlReader.ReadEndElement();
			xmlReader.ReadEndElement();
			xmlReader.ReadEndElement();
			xmlReader.ReadEndElement();
			CheckEndElement(xmlReader, "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
		}
		catch (XmlException innerException2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
		catch (IOException innerException3)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	private static CommandFormat GetCommandFormat(string commandText)
	{
		if (string.IsNullOrEmpty(commandText))
		{
			return CommandFormat.Unknown;
		}
		int i;
		for (i = 0; i < commandText.Length && char.IsWhiteSpace(commandText[i]); i++)
		{
		}
		if (i >= commandText.Length)
		{
			return CommandFormat.Unknown;
		}
		return commandText[i] switch
		{
			'<' => CommandFormat.Xml, 
			'{' => CommandFormat.Json, 
			'/' => CommandFormat.Json, 
			_ => CommandFormat.Unknown, 
		};
	}

	private void WriteRestrictions(string restrictions, bool writeListElement)
	{
		writer.WriteStartElement("Restrictions");
		if (restrictions != null)
		{
			if (writeListElement)
			{
				writer.WriteStartElement("RestrictionList");
			}
			writer.WriteRaw(restrictions);
			if (writeListElement)
			{
				writer.WriteEndElement();
			}
		}
		writer.WriteEndElement();
	}

	public void Discover(string requestType, string restrictions, string properties, out string result, bool skipResult, bool restrictionsXmlIsComplete, bool propertiesXmlIsComplete)
	{
		if (requestType == null)
		{
			throw new ArgumentNullException("requestType");
		}
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"");
			WriteStartDiscover(requestType, null);
			writer.WriteStartElement("Restrictions");
			if (restrictions != null)
			{
				if (!restrictionsXmlIsComplete)
				{
					writer.WriteStartElement("RestrictionList");
				}
				writer.WriteRaw(restrictions);
				if (!restrictionsXmlIsComplete)
				{
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
			WriteProperties(properties, !propertiesXmlIsComplete);
			writer.WriteEndElement();
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendMessageAndReturnResult(out result, skipResult);
	}

	public void Execute(string command, string properties, out string result, bool skipResult, bool propertiesXmlIsComplete)
	{
		CheckConnection();
		CommandFormat commandFormat = GetCommandFormat(command);
		if (commandFormat == CommandFormat.Json)
		{
			ExecuteStatement(command, properties, out result, skipResult, propertiesXmlIsComplete);
			return;
		}
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			writer.WriteRaw(command);
			WriteEndCommand(properties, propertiesXmlIsComplete, null, parametersXmlIsComplete: true, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendMessageAndReturnResult(out result, skipResult);
	}

	public void ExecuteStatement(string statement, out string result, bool skipResult, string properties, string parameters)
	{
		CheckConnection();
		try
		{
			StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			WriteStartCommand(ref commandProperties);
			WriteStatement(statement);
			WriteEndCommand(properties, propertiesXmlIsComplete: true, parameters, parametersXmlIsComplete: true, commandProperties);
			EndMessage();
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		SendMessageAndReturnResult(out result, skipResult);
	}

	private string Send(string message, string soapAction)
	{
		CheckConnection();
		StartRequest(soapAction);
		try
		{
			writer.WriteRaw(message);
		}
		catch (IOException innerException)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
		}
		catch
		{
			HandleMessageCreationException();
			throw;
		}
		EndRequest();
		try
		{
			reader.MoveToContent();
			return reader.ReadOuterXml();
		}
		catch (XmlException innerException2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
		catch (IOException innerException3)
		{
			CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
		}
		catch (ResponseFormatException)
		{
			throw;
		}
		catch (XmlaException)
		{
			throw;
		}
		catch
		{
			CloseAll();
			throw;
		}
		finally
		{
			if (connected)
			{
				EndReceival(closeReader: true);
			}
		}
	}

	public string Send(string message, IDictionary commandProperties)
	{
		if (message == null)
		{
			throw new ArgumentNullException();
		}
		CheckConnection();
		CommandFormat commandFormat = GetCommandFormat(message);
		if (commandFormat == CommandFormat.Json)
		{
			try
			{
				StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
				WriteStartCommand(ref commandProperties);
				WriteStatement(message);
				WriteEndCommand(connInfo.ExtendedProperties, commandProperties, null);
				EndMessage();
			}
			catch (IOException innerException)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
			SendMessageAndReturnResult(out var result, skipResult: false);
			return result;
		}
		XmlReader xmlReader = new XmlTextReader(new StringReader(message));
		try
		{
			if (xmlReader.IsStartElement("Envelope", "http://schemas.xmlsoap.org/soap/envelope/"))
			{
				string soapAction = null;
				xmlReader.ReadStartElement();
				if (xmlReader.IsStartElement("Header", "http://schemas.xmlsoap.org/soap/envelope/"))
				{
					xmlReader.Skip();
				}
				if (xmlReader.IsStartElement("Body", "http://schemas.xmlsoap.org/soap/envelope/"))
				{
					xmlReader.ReadStartElement();
					if (xmlReader.IsStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis"))
					{
						soapAction = "SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"";
					}
					else if (xmlReader.IsStartElement("Discover", "urn:schemas-microsoft-com:xml-analysis"))
					{
						soapAction = "SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"";
					}
				}
				return Send(message, soapAction);
			}
			if (xmlReader.IsStartElement("Execute", "urn:schemas-microsoft-com:xml-analysis"))
			{
				try
				{
					StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
					writer.WriteRaw(message);
					EndMessage();
				}
				catch (IOException innerException2)
				{
					CloseAll();
					throw new ConnectionException(XmlaSR.ConnectionBroken, innerException2);
				}
				catch
				{
					HandleMessageCreationException();
					throw;
				}
				SendMessageAndReturnResult(out var result2, skipResult: false);
				return result2;
			}
			if (xmlReader.IsStartElement("Discover", "urn:schemas-microsoft-com:xml-analysis"))
			{
				try
				{
					StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"");
					writer.WriteRaw(message);
					EndMessage();
				}
				catch (IOException innerException3)
				{
					CloseAll();
					throw new ConnectionException(XmlaSR.ConnectionBroken, innerException3);
				}
				catch
				{
					HandleMessageCreationException();
					throw;
				}
				SendMessageAndReturnResult(out var result3, skipResult: false);
				return result3;
			}
			try
			{
				StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
				WriteStartCommand(ref commandProperties);
				writer.WriteRaw(message);
				WriteEndCommand(connInfo.ExtendedProperties, commandProperties, null);
				EndMessage();
			}
			catch (IOException innerException4)
			{
				CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, innerException4);
			}
			catch
			{
				HandleMessageCreationException();
				throw;
			}
			SendMessageAndReturnResult(out var result4, skipResult: false);
			return result4;
		}
		finally
		{
			xmlReader.Close();
			xmlReader = null;
		}
	}

	public void ImageLoad(string databaseName, string databaseId, Stream sourceAbfStream, bool allowOverwrite, bool isReadOnly)
	{
		ImageLoad(databaseName, databaseId, sourceAbfStream, allowOverwrite, isReadOnly ? "ReadOnlyExclusive" : "ReadWrite");
	}

	public void BinaryImageLoad(string databaseName, string databaseId, Stream sourceAbfStream, bool allowOverwrite, bool isReadOnly)
	{
		BinaryImageLoad(databaseName, databaseId, sourceAbfStream, allowOverwrite, isReadOnly ? "ReadOnlyExclusive" : "ReadWrite");
	}
}
