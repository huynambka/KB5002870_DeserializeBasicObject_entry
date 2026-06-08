using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdConnection : Component, IDbConnection, IDisposable, ICloneable
{
	private interface IXmlaClientProviderEx
	{
		string ConnectionString { get; set; }

		bool IsExternalSession { get; }

		string SessionID { get; set; }

		bool ShowHiddenObjects { get; set; }

		int ConnectionTimeout { get; }

		string ServerName { get; }

		string InstanceName { get; }

		ConnectTo ConnectTo { get; }

		ConnectionType ConnectionType { get; }

		uint AutoSyncPeriod { get; }

		SafetyOptions SafetyOptions { get; }

		bool IsXmlaClientConnected { get; }

		bool IsIXMLAMode { get; }

		bool UseEU { get; set; }

		bool IsForTestConnection { get; }

		string ServerVersion { get; }

		string ProviderVersion { get; }

		RowsetFormatter Discover(string requestType, IDictionary restrictions, InlineErrorHandlingType inlineErrorHandling, bool sendNamespaceCompatibility);

		RowsetFormatter Discover(string requestType, string requestnNamespace, IDictionary restrictions, InlineErrorHandlingType inlineErrorHandling, IDictionary requestProperties);

		RowsetFormatter DiscoverSchema(string requestType, IDictionary restrictions, InlineErrorHandlingType inlineErrorHandling);

		RowsetFormatter DiscoverWithCreateSession(string requestType, bool sendNamespaceCompatibility);

		void CreateSession(bool sendNamespaceCompatibility);

		void EndSession();

		void ConnectXmla();

		void ConnectIXmla();

		void Connect();

		void Disconnect(bool endSession);

		void CancelCommand(string sessionID);

		string GetPropertyFromServer(string propName, bool sendNSCompatibility);

		void SetXmlaProperty(string propertyName, string propertyValue);

		string GetXmlaProperty(string propertyName);

		void ResetSession();

		void ResetInternalState();

		bool IsPostYukonProvider();

		void MarkConnectionStringRestricted();
	}

	private class XmlaClientProvider : IDiscoverProvider, IExecuteProvider, IXmlaClientProviderEx
	{
		private class StringCommandContentProvider : ICommandContentProvider
		{
			private string commandText = string.Empty;

			private bool isMdx = true;

			Stream ICommandContentProvider.CommandStream => null;

			string ICommandContentProvider.CommandText => commandText;

			bool ICommandContentProvider.IsContentMdx => isMdx;

			internal StringCommandContentProvider(string commandText, bool isMdx)
			{
				this.commandText = commandText;
				this.isMdx = isMdx;
			}
		}

		private const string contentProperty = "Content";

		private const string dataContent = "Data";

		private const string schemaContent = "Schema";

		private const string schemaDataContent = "SchemaData";

		private const string metadataContent = "Metadata";

		private const string noneContent = "None";

		private const string axisFormatProperty = "AxisFormat";

		private const string tupleFormat = "TupleFormat";

		private const string formatProperty = "Format";

		private const string tabularFormat = "Tabular";

		private const string multidimensionalFormat = "Multidimensional";

		private const string nativeFormat = "Native";

		private const string beginRange = "BeginRange";

		private const string endRange = "EndRange";

		private const string executionModeProperty = "ExecutionMode";

		private const string prepare = "Prepare";

		private const string providerVersionProp = "ProviderVersion";

		private const string serverVersionProp = "DBMSVersion";

		private const string propertyNameRest = "PropertyName";

		private const string discoverPropertiesType = "DISCOVER_PROPERTIES";

		private const int PFE_MDX_CREATE_LOCAL_CUBE = -1056309049;

		private const string fileNameStr = "FILENAME|";

		private const string ddlStr = "|DDL|";

		private static readonly XmlaPropertyKey ContentPropertyXmlaKey;

		private static readonly Dictionary<string, Dictionary<string, bool>> localTimeConversionMap;

		private ListDictionary discoverProperties;

		private ListDictionary executeProperties;

		private ConnectionInfo connectionInfo;

		private string sessionID;

		private bool showHiddenObjects;

		private string originalConnectionStringShowHiddenCubePropertyValue;

		private XmlaClient client;

		private Version serverVersionObject;

		private string providerVersion;

		private string serverVersion;

		string IXmlaClientProviderEx.ConnectionString
		{
			get
			{
				if (connectionInfo == null)
				{
					return null;
				}
				return connectionInfo.ConnectionString;
			}
			set
			{
				if (connectionInfo == null)
				{
					connectionInfo = new ConnectionInfo(value);
				}
				else
				{
					connectionInfo.ConnectionString = value;
				}
				if (!string.IsNullOrEmpty(connectionInfo.SessionID))
				{
					SessionID = connectionInfo.SessionID;
				}
				originalConnectionStringShowHiddenCubePropertyValue = ((IXmlaClientProviderEx)this).GetXmlaProperty("ShowHiddenCubes");
				if (showHiddenObjects)
				{
					UpdateShowHiddenCubesProperty(newValue: true);
				}
				discoverProperties = null;
				executeProperties = null;
			}
		}

		bool IXmlaClientProviderEx.IsExternalSession => sessionID != null;

		private string SessionID
		{
			get
			{
				if (client != null)
				{
					return client.SessionID;
				}
				return sessionID;
			}
			set
			{
				sessionID = value;
			}
		}

		string IXmlaClientProviderEx.SessionID
		{
			get
			{
				return SessionID;
			}
			set
			{
				SessionID = value;
			}
		}

		bool IXmlaClientProviderEx.ShowHiddenObjects
		{
			get
			{
				return showHiddenObjects;
			}
			set
			{
				if (showHiddenObjects != value)
				{
					showHiddenObjects = value;
					UpdateShowHiddenCubesProperty(value);
				}
			}
		}

		int IXmlaClientProviderEx.ConnectionTimeout
		{
			get
			{
				if (connectionInfo == null)
				{
					return 60;
				}
				return connectionInfo.ConnectTimeout;
			}
		}

		string IXmlaClientProviderEx.ServerName => connectionInfo.Server;

		string IXmlaClientProviderEx.InstanceName => connectionInfo.InstanceName;

		ConnectTo IXmlaClientProviderEx.ConnectTo => connectionInfo.ConnectTo;

		ConnectionType IXmlaClientProviderEx.ConnectionType => connectionInfo.ConnectionType;

		uint IXmlaClientProviderEx.AutoSyncPeriod
		{
			get
			{
				if (connectionInfo == null)
				{
					return 10000u;
				}
				return connectionInfo.AutoSyncPeriod;
			}
		}

		SafetyOptions IXmlaClientProviderEx.SafetyOptions => connectionInfo.SafetyOptions;

		private bool IsXmlaClientConnected
		{
			get
			{
				if (client != null)
				{
					return client.IsConnected;
				}
				return false;
			}
		}

		bool IXmlaClientProviderEx.IsXmlaClientConnected => IsXmlaClientConnected;

		bool IXmlaClientProviderEx.IsIXMLAMode => connectionInfo.IXMLAMode;

		string IXmlaClientProviderEx.ServerVersion => ServerVersion;

		string IXmlaClientProviderEx.ProviderVersion => ProviderVersion;

		bool IXmlaClientProviderEx.IsForTestConnection
		{
			get
			{
				if (connectionInfo != null)
				{
					return connectionInfo.IsForTestConnection;
				}
				return false;
			}
		}

		bool IXmlaClientProviderEx.UseEU
		{
			get
			{
				if (connectionInfo == null)
				{
					return false;
				}
				return connectionInfo.UseEU;
			}
			set
			{
				if (connectionInfo != null)
				{
					connectionInfo.UseEU = value;
				}
			}
		}

		private ListDictionary DiscoverProperties
		{
			get
			{
				if (discoverProperties == null)
				{
					discoverProperties = new ListDictionary();
					foreach (string key in connectionInfo.ExtendedProperties.Keys)
					{
						discoverProperties[key] = connectionInfo.ExtendedProperties[key];
					}
					if (discoverProperties.Contains("AxisFormat"))
					{
						discoverProperties.Remove("AxisFormat");
					}
					discoverProperties["Content"] = "SchemaData";
					discoverProperties["Format"] = "Tabular";
				}
				return discoverProperties;
			}
		}

		private ListDictionary ExecuteProperties
		{
			get
			{
				if (executeProperties == null)
				{
					executeProperties = new ListDictionary();
					foreach (string key in connectionInfo.ExtendedProperties.Keys)
					{
						if (key != "AxisFormat" && key != "Content" && key != "Format" && key != "ExecutionMode")
						{
							executeProperties[key] = connectionInfo.ExtendedProperties[key];
						}
					}
				}
				return executeProperties;
			}
		}

		private Version ServerVersionObject
		{
			get
			{
				if (null == serverVersionObject)
				{
					serverVersionObject = AdomdUtils.ConvertVersionStringToVersionObject(ServerVersion);
				}
				return serverVersionObject;
			}
		}

		private bool IsPostYukonProvider => AdomdUtils.IsPostYukonVersion(ServerVersionObject);

		private string ServerVersion
		{
			get
			{
				if (serverVersion == null)
				{
					try
					{
						serverVersion = ((IXmlaClientProviderEx)this).GetPropertyFromServer("DBMSVersion", sendNSCompatibility: false);
					}
					catch (NotSupportedException)
					{
						serverVersion = ProviderVersion;
					}
				}
				return serverVersion;
			}
		}

		private string ProviderVersion
		{
			get
			{
				if (providerVersion == null)
				{
					providerVersion = ((IXmlaClientProviderEx)this).GetPropertyFromServer("ProviderVersion", sendNSCompatibility: false);
				}
				return providerVersion;
			}
		}

		private Dictionary<string, bool> GetTimeConversionMap(string discoverType)
		{
			Dictionary<string, bool> value = null;
			if (localTimeConversionMap.TryGetValue(discoverType, out value) && !IsPostYukonProvider)
			{
				value = null;
			}
			return value;
		}

		static XmlaClientProvider()
		{
			ContentPropertyXmlaKey = new XmlaPropertyKey("Content", null);
			localTimeConversionMap = new Dictionary<string, Dictionary<string, bool>>(4);
			Dictionary<string, bool> value = new Dictionary<string, bool> { ["DATE_MODIFIED"] = true };
			localTimeConversionMap["DBSCHEMA_CATALOGS"] = value;
			value = new Dictionary<string, bool> { ["DATE_MODIFIED"] = true };
			localTimeConversionMap["DBSCHEMA_TABLES"] = value;
			value = new Dictionary<string, bool>
			{
				["LAST_SCHEMA_UPDATE"] = true,
				["LAST_DATA_UPDATE"] = true
			};
			localTimeConversionMap["MDSCHEMA_CUBES"] = value;
			value = new Dictionary<string, bool>
			{
				["CREATED_ON"] = true,
				["LAST_SCHEMA_UPDATE"] = true
			};
			localTimeConversionMap["MDSCHEMA_INPUT_DATASOURCES"] = value;
			value = new Dictionary<string, bool>
			{
				["DATE_CREATED"] = true,
				["DATE_MODIFIED"] = true,
				["LAST_PROCESSED"] = true
			};
			localTimeConversionMap["DMSCHEMA_MINING_MODELS"] = value;
			value = new Dictionary<string, bool>
			{
				["DATE_CREATED"] = true,
				["DATE_MODIFIED"] = true,
				["LAST_PROCESSED"] = true
			};
			localTimeConversionMap["DMSCHEMA_MINING_STRUCTURES"] = value;
		}

		internal XmlaClientProvider()
		{
		}

		internal XmlaClientProvider(XmlaClientProvider provider)
			: this(new ConnectionInfo(provider.connectionInfo))
		{
		}

		internal XmlaClientProvider(ConnectionInfo info)
		{
			connectionInfo = info;
		}

		RowsetFormatter IXmlaClientProviderEx.Discover(string requestType, IDictionary restrictions, InlineErrorHandlingType inlineErrorHandling, bool sendNamespaceCompatibility)
		{
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.Discover(requestType, DiscoverProperties, restrictions, sendNamespaceCompatibility);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				ResultsetFormatter resultsetFormatter = soapFormatter.ReadDiscoverResponse(reader, inlineErrorHandling, null, timeConversionMap);
				if (!(resultsetFormatter is RowsetFormatter))
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, "");
				}
				return (RowsetFormatter)resultsetFormatter;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		RowsetFormatter IXmlaClientProviderEx.Discover(string requestType, string requestNamespace, IDictionary restrictions, InlineErrorHandlingType inlineErrorHandling, IDictionary requestProperties)
		{
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.Discover(requestType, requestNamespace, DiscoverProperties, restrictions, requestProperties);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				ResultsetFormatter resultsetFormatter = soapFormatter.ReadDiscoverResponse(reader, inlineErrorHandling, null, timeConversionMap);
				if (!(resultsetFormatter is RowsetFormatter))
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, "");
				}
				return (RowsetFormatter)resultsetFormatter;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		RowsetFormatter IXmlaClientProviderEx.DiscoverSchema(string requestType, IDictionary restrictions, InlineErrorHandlingType inlineErrorHandling)
		{
			DiscoverProperties["Content"] = "Schema";
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.Discover(requestType, DiscoverProperties, restrictions);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				ResultsetFormatter resultsetFormatter = soapFormatter.ReadDiscoverResponse(reader, inlineErrorHandling, null, timeConversionMap);
				if (!(resultsetFormatter is RowsetFormatter))
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, "");
				}
				return (RowsetFormatter)resultsetFormatter;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
			finally
			{
				DiscoverProperties["Content"] = "SchemaData";
			}
		}

		RowsetFormatter IXmlaClientProviderEx.DiscoverWithCreateSession(string requestType, bool sendNamespaceCompatibility)
		{
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.DiscoverWithCreateSession(requestType, DiscoverProperties, sendNamespaceCompatibility);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				ResultsetFormatter resultsetFormatter = soapFormatter.ReadDiscoverResponse(reader, InlineErrorHandlingType.StoreInCell, null, timeConversionMap);
				if (!(resultsetFormatter is RowsetFormatter))
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, "");
				}
				return (RowsetFormatter)resultsetFormatter;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IXmlaClientProviderEx.CreateSession(bool sendNamespaceCompatibility)
		{
			try
			{
				client.CreateSession(connectionInfo.ExtendedProperties, sendNamespaceCompatibility);
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IXmlaClientProviderEx.EndSession()
		{
			try
			{
				client.EndSession(connectionInfo.ExtendedProperties);
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IXmlaClientProviderEx.ConnectXmla()
		{
			Connect(toIXMLA: false);
		}

		void IXmlaClientProviderEx.ConnectIXmla()
		{
			Connect(toIXMLA: true);
		}

		private void Connect(bool toIXMLA)
		{
			try
			{
				connectionInfo.IXMLAMode = toIXMLA;
				discoverProperties = null;
				executeProperties = null;
				if (client == null)
				{
					client = new AdomdClient();
				}
				client.Connect(connectionInfo, beginSession: false);
				client.SessionID = sessionID;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IXmlaClientProviderEx.Connect()
		{
			try
			{
				if (connectionInfo.IXMLAMode)
				{
					((IXmlaClientProviderEx)this).ConnectIXmla();
				}
				else
				{
					((IXmlaClientProviderEx)this).ConnectXmla();
				}
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IXmlaClientProviderEx.Disconnect(bool endSession)
		{
			try
			{
				if (client != null)
				{
					client.Disconnect(endSession);
				}
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IXmlaClientProviderEx.CancelCommand(string sessionID)
		{
			try
			{
				client.CancelCommand(sessionID);
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		string IXmlaClientProviderEx.GetPropertyFromServer(string propName, bool sendNSCompatibility)
		{
			ListDictionary listDictionary = new ListDictionary();
			listDictionary.Add("PropertyName", propName);
			RowsetFormatter rowsetFormatter = ((IXmlaClientProviderEx)this).Discover("DISCOVER_PROPERTIES", (IDictionary)listDictionary, InlineErrorHandlingType.StoreInCell, sendNSCompatibility);
			DataRowCollection rows = rowsetFormatter.MainRowsetTable.Rows;
			if (rows.Count != 1)
			{
				throw new NotSupportedException(SR.Connection_InvalidProperty(propName));
			}
			DataRow dataRow = rows[0];
			return dataRow["Value"].ToString();
		}

		void IXmlaClientProviderEx.SetXmlaProperty(string propertyName, string propertyValue)
		{
			if (propertyValue == null)
			{
				if (!connectionInfo.ExtendedProperties.Contains(propertyName))
				{
					return;
				}
				connectionInfo.ExtendedProperties.Remove(propertyName);
			}
			else
			{
				connectionInfo.ExtendedProperties[propertyName] = propertyValue;
			}
			discoverProperties = null;
			executeProperties = null;
		}

		string IXmlaClientProviderEx.GetXmlaProperty(string propertyName)
		{
			return connectionInfo.ExtendedProperties[propertyName] as string;
		}

		void IXmlaClientProviderEx.ResetSession()
		{
			client.SessionID = sessionID;
		}

		void IXmlaClientProviderEx.MarkConnectionStringRestricted()
		{
			if (connectionInfo != null)
			{
				connectionInfo.RestrictConnectionString = true;
			}
		}

		void IXmlaClientProviderEx.ResetInternalState()
		{
			serverVersionObject = null;
			serverVersion = null;
			providerVersion = null;
		}

		bool IXmlaClientProviderEx.IsPostYukonProvider()
		{
			return IsPostYukonProvider;
		}

		void IDiscoverProvider.Discover(string requestType, IDictionary restrictions, DataTable table)
		{
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.Discover(requestType, DiscoverProperties, restrictions);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				soapFormatter.ReadDiscoverResponse(reader, InlineErrorHandlingType.StoreInCell, table, schemaOnly: false, timeConversionMap);
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IDiscoverProvider.DiscoverData(string requestType, IDictionary restrictions, DataTable table)
		{
			DiscoverProperties["Content"] = "Data";
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.Discover(requestType, DiscoverProperties, restrictions);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				soapFormatter.ReadDiscoverResponse(reader, InlineErrorHandlingType.StoreInCell, table, schemaOnly: false, timeConversionMap);
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
			finally
			{
				DiscoverProperties["Content"] = "SchemaData";
			}
		}

		RowsetFormatter IDiscoverProvider.Discover(string requestType, IDictionary restrictions)
		{
			try
			{
				Dictionary<string, bool> timeConversionMap = GetTimeConversionMap(requestType);
				XmlaReader reader = (XmlaReader)client.Discover(requestType, DiscoverProperties, restrictions);
				SoapFormatter soapFormatter = new SoapFormatter(client);
				ResultsetFormatter resultsetFormatter = soapFormatter.ReadDiscoverResponse(reader, InlineErrorHandlingType.StoreInCell, null, schemaOnly: false, timeConversionMap);
				if (!(resultsetFormatter is RowsetFormatter))
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, "");
				}
				return (RowsetFormatter)resultsetFormatter;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		MDDatasetFormatter IExecuteProvider.ExecuteMultidimensional(ICommandContentProvider contentProvider, AdomdPropertyCollection commandProperties, IDataParameterCollection parameters)
		{
			try
			{
				AdomdPropertyCollection adomdPropertyCollection = new AdomdPropertyCollection();
				adomdPropertyCollection.Add("Format", "Multidimensional");
				adomdPropertyCollection.Add("AxisFormat", "TupleFormat");
				adomdPropertyCollection.Add("Content", GetContentAtLeastMetadata(commandProperties));
				IDictionary executionCommandProperties = GetExecutionCommandProperties(commandProperties, adomdPropertyCollection);
				XmlaReader xmlaReader = null;
				xmlaReader = ((contentProvider.CommandText == null) ? ((XmlaReader)client.ExecuteStream(contentProvider.CommandStream, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx)) : ((XmlaReader)client.ExecuteStatement(contentProvider.CommandText, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx)));
				SoapFormatter soapFormatter = new SoapFormatter(client);
				ResultsetFormatter resultsetFormatter = soapFormatter.ReadResponse(xmlaReader);
				if (!(resultsetFormatter is MDDatasetFormatter))
				{
					throw new AdomdUnknownResponseException(SR.Resultset_IsNotDataset, "");
				}
				return (MDDatasetFormatter)resultsetFormatter;
			}
			catch (AdomdErrorResponseException ex)
			{
				if (ex.ErrorCode == -1056309049)
				{
					throw new AdomdUnknownResponseException(SR.Resultset_IsNotDataset, ex);
				}
				throw;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				AdomdErrorResponseException ex3 = new AdomdErrorResponseException(innerException);
				if (ex3.ErrorCode == -1056309049)
				{
					throw new AdomdUnknownResponseException(SR.Resultset_IsNotDataset, ex3);
				}
				throw ex3;
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		XmlaReader IExecuteProvider.ExecuteTabular(CommandBehavior behavior, ICommandContentProvider contentProvider, AdomdPropertyCollection commandProperties, IDataParameterCollection parameters)
		{
			try
			{
				AdomdPropertyCollection adomdPropertyCollection = new AdomdPropertyCollection();
				adomdPropertyCollection.Add("Format", "Tabular");
				if ((behavior & CommandBehavior.SchemaOnly) != CommandBehavior.Default)
				{
					adomdPropertyCollection.Add("Content", "Schema");
				}
				else
				{
					adomdPropertyCollection.Add("Content", GetContentAtLeastSchema(commandProperties));
					if ((behavior & CommandBehavior.SingleRow) != CommandBehavior.Default)
					{
						adomdPropertyCollection.Add("BeginRange", -1);
						adomdPropertyCollection.Add("EndRange", 0);
					}
				}
				IDictionary executionCommandProperties = GetExecutionCommandProperties(commandProperties, adomdPropertyCollection);
				if (contentProvider.CommandText != null)
				{
					return (XmlaReader)client.ExecuteStatement(contentProvider.CommandText, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx);
				}
				return (XmlaReader)client.ExecuteStream(contentProvider.CommandStream, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx);
			}
			catch (AdomdErrorResponseException ex)
			{
				if (ex.ErrorCode == -1056309049)
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, ex);
				}
				throw;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				AdomdErrorResponseException ex3 = new AdomdErrorResponseException(innerException);
				if (ex3.ErrorCode == -1056309049)
				{
					throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, ex3);
				}
				throw ex3;
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IExecuteProvider.ExecuteAny(ICommandContentProvider contentProvider, AdomdPropertyCollection commandProperties, IDataParameterCollection parameters)
		{
			try
			{
				AdomdPropertyCollection adomdPropertyCollection = new AdomdPropertyCollection();
				adomdPropertyCollection.Add("Format", "Native");
				IDictionary executionCommandProperties = GetExecutionCommandProperties(commandProperties, adomdPropertyCollection);
				XmlaReader xmlaReader = null;
				xmlaReader = ((contentProvider.CommandText == null) ? ((XmlaReader)client.ExecuteStream(contentProvider.CommandStream, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx)) : ((XmlaReader)client.ExecuteStatement(contentProvider.CommandText, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx)));
				try
				{
					if (XmlaClient.IsExecuteResponseS(xmlaReader))
					{
						XmlaClient.ReadExecuteResponse(xmlaReader);
						return;
					}
					throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected element {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis", "ExecuteResponse", xmlaReader.Name));
				}
				catch (XmlException innerException)
				{
					throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
				}
				catch (COMException innerException2)
				{
					if (client != null)
					{
						client.Disconnect(endSession: false);
					}
					throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
				}
				catch (IOException innerException3)
				{
					if (client != null)
					{
						client.Disconnect(endSession: false);
					}
					throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException3);
				}
				finally
				{
					xmlaReader.Close();
				}
			}
			catch (AdomdErrorResponseException ex)
			{
				if (ex.ErrorCode == -1056309049)
				{
					HandleCreateLocalCube(ex);
					return;
				}
				throw;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException4)
			{
				AdomdErrorResponseException ex3 = new AdomdErrorResponseException(innerException4);
				if (ex3.ErrorCode == -1056309049)
				{
					HandleCreateLocalCube(ex3);
					return;
				}
				throw ex3;
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		XmlaReader IExecuteProvider.Execute(ICommandContentProvider contentProvider, AdomdPropertyCollection commandProperties, IDataParameterCollection parameters)
		{
			try
			{
				AdomdPropertyCollection adomdPropertyCollection = new AdomdPropertyCollection();
				adomdPropertyCollection.Add("Format", "Native");
				adomdPropertyCollection.Add("AxisFormat", "TupleFormat");
				adomdPropertyCollection.Add("Content", GetContentAtLeastMetadata(commandProperties));
				IDictionary executionCommandProperties = GetExecutionCommandProperties(commandProperties, adomdPropertyCollection);
				if (contentProvider.CommandText != null)
				{
					return (XmlaReader)client.ExecuteStatement(contentProvider.CommandText, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx);
				}
				return (XmlaReader)client.ExecuteStream(contentProvider.CommandStream, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx);
			}
			catch (AdomdErrorResponseException ex)
			{
				if (ex.ErrorCode == -1056309049)
				{
					HandleCreateLocalCube(ex);
					return null;
				}
				throw;
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				AdomdErrorResponseException ex3 = new AdomdErrorResponseException(innerException);
				if (ex3.ErrorCode == -1056309049)
				{
					HandleCreateLocalCube(ex3);
					return null;
				}
				throw ex3;
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		void IExecuteProvider.Prepare(ICommandContentProvider contentProvider, AdomdPropertyCollection commandProperties, IDataParameterCollection parameters)
		{
			try
			{
				AdomdPropertyCollection adomdPropertyCollection = new AdomdPropertyCollection();
				adomdPropertyCollection.Add("Format", "Native");
				adomdPropertyCollection.Add("Content", "Metadata");
				adomdPropertyCollection.Add("ExecutionMode", "Prepare");
				IDictionary executionCommandProperties = GetExecutionCommandProperties(commandProperties, adomdPropertyCollection);
				if (contentProvider.CommandText != null)
				{
					XmlaReader xmlaReader = (XmlaReader)client.ExecuteStatement(contentProvider.CommandText, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx);
					xmlaReader.Close();
				}
				else
				{
					XmlaReader xmlaReader2 = (XmlaReader)client.ExecuteStream(contentProvider.CommandStream, ExecuteProperties, executionCommandProperties, parameters, contentProvider.IsContentMdx);
					xmlaReader2.Close();
				}
			}
			catch (AdomdException)
			{
				throw;
			}
			catch (XmlaException innerException)
			{
				throw new AdomdErrorResponseException(innerException);
			}
			catch
			{
				if (client != null)
				{
					client.Disconnect(endSession: false);
				}
				throw;
			}
		}

		private void UpdateShowHiddenCubesProperty(bool newValue)
		{
			if (connectionInfo != null)
			{
				if (newValue)
				{
					((IXmlaClientProviderEx)this).SetXmlaProperty("ShowHiddenCubes", "true");
				}
				else
				{
					((IXmlaClientProviderEx)this).SetXmlaProperty("ShowHiddenCubes", originalConnectionStringShowHiddenCubePropertyValue);
				}
			}
		}

		private IDictionary GetExecutionCommandProperties(AdomdPropertyCollection commandProperties, AdomdPropertyCollection overrides)
		{
			if (commandProperties == null && overrides == null)
			{
				return null;
			}
			if (commandProperties == null)
			{
				return overrides.InternalCollection;
			}
			if (overrides == null)
			{
				return commandProperties.InternalCollection;
			}
			AdomdPropertyCollection.Enumerator enumerator = commandProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				AdomdProperty current = enumerator.Current;
				if (!overrides.InternalCollection.Contains((IXmlaPropertyKey)current))
				{
					overrides.Add(new AdomdProperty(current.Name, current.Namespace, current.Value));
				}
			}
			return overrides.InternalCollection;
		}

		private string GetContentAtLeastMetadata(AdomdPropertyCollection commandProperties)
		{
			string text = "SchemaData";
			if (commandProperties != null && commandProperties.InternalCollection.Contains(ContentPropertyXmlaKey))
			{
				if (commandProperties.InternalCollection[ContentPropertyXmlaKey] is IXmlaProperty { Value: not null } xmlaProperty)
				{
					text = xmlaProperty.Value as string;
				}
			}
			else if (connectionInfo.ExtendedProperties.Contains("Content"))
			{
				text = connectionInfo.ExtendedProperties["Content"] as string;
			}
			if (text == "Data")
			{
				text = "SchemaData";
			}
			else if (text != "SchemaData")
			{
				text = "Metadata";
			}
			return text;
		}

		private string GetContentAtLeastSchema(AdomdPropertyCollection commandProperties)
		{
			string text = "SchemaData";
			if (commandProperties != null && commandProperties.InternalCollection.Contains(ContentPropertyXmlaKey))
			{
				if (commandProperties.InternalCollection[ContentPropertyXmlaKey] is IXmlaProperty { Value: not null } xmlaProperty)
				{
					text = xmlaProperty.Value as string;
				}
			}
			else if (connectionInfo.ExtendedProperties.Contains("Content"))
			{
				text = connectionInfo.ExtendedProperties["Content"] as string;
			}
			if (text == "Data")
			{
				text = "SchemaData";
			}
			else if (text != "Metadata" && text != "SchemaData")
			{
				text = "Schema";
			}
			return text;
		}

		private void HandleCreateLocalCube(AdomdErrorResponseException ex)
		{
			string filename = null;
			string ddl = null;
			if (!ParseCreateGlobalCubeErrorMessage(ex.Message, out filename, out ddl))
			{
				throw new AdomdUnknownResponseException(ex);
			}
			IXmlaClientProviderEx xmlaClientProviderEx = new XmlaClientProvider(ConnectionInfo.GetModifiedConnectionInfo(connectionInfo, filename));
			xmlaClientProviderEx.Connect();
			try
			{
				IExecuteProvider executeProvider = xmlaClientProviderEx as IExecuteProvider;
				XmlaReader xmlaReader = executeProvider.Execute(new StringCommandContentProvider(ddl, isMdx: false), null, null);
				try
				{
					if (XmlaClient.IsExecuteResponseS(xmlaReader))
					{
						XmlaClient.ReadExecuteResponse(xmlaReader);
						return;
					}
					throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected element {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis", "ExecuteResponse", xmlaReader.Name));
				}
				finally
				{
					xmlaReader.Close();
				}
			}
			catch (XmlException innerException)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
			}
			catch (IOException innerException2)
			{
				throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
			}
			catch (XmlaException innerException3)
			{
				throw new AdomdErrorResponseException(innerException3);
			}
			finally
			{
				if (xmlaClientProviderEx != null && xmlaClientProviderEx.IsXmlaClientConnected)
				{
					xmlaClientProviderEx.Disconnect(endSession: false);
				}
			}
		}

		private static bool ParseCreateGlobalCubeErrorMessage(string message, out string filename, out string ddl)
		{
			filename = null;
			ddl = null;
			if (string.IsNullOrEmpty(message))
			{
				return false;
			}
			int num = message.IndexOf("FILENAME|", 0, StringComparison.Ordinal);
			if (num == -1)
			{
				return false;
			}
			num += "FILENAME|".Length;
			int num2 = message.IndexOf("|DDL|", num, StringComparison.Ordinal);
			if (num2 == -1)
			{
				return false;
			}
			filename = message.Substring(num, num2 - num);
			num2 += "|DDL|".Length;
			ddl = message.Substring(num2);
			return true;
		}
	}

	internal class XmlaMDSchemas
	{
		private const string MembersSchemaName = "MDSCHEMA_MEMBERS";

		private Hashtable schemasByName;

		private Hashtable schemasByGuid;

		internal XmlaMDSchemas(RowsetFormatter formatter)
		{
			PopulateSchemasInfos(formatter);
		}

		internal XmlaMDSchemas()
		{
			schemasByGuid = ShilohSchemas.SchemasByGuid;
			schemasByName = ShilohSchemas.SchemasByName;
		}

		internal XmlaMDSchema GetSchemaInfo(Guid schemaGuid)
		{
			if (!schemasByGuid.ContainsKey(schemaGuid))
			{
				throw new ArgumentException(SR.Schema_InvalidGuid, "schemaGuid");
			}
			return (XmlaMDSchema)schemasByGuid[schemaGuid];
		}

		private void PopulateSchemasInfos(RowsetFormatter formatter)
		{
			schemasByGuid = new Hashtable(formatter.MainRowsetTable.Rows.Count);
			schemasByName = new Hashtable(formatter.MainRowsetTable.Rows.Count);
			foreach (DataRow row in formatter.MainRowsetTable.Rows)
			{
				if (!(AdomdUtils.GetProperty(row, "SchemaName") is string schemaName))
				{
					throw new AdomdUnknownResponseException(SR.Schema_PropertyIsMissingOrOfAnUnexpectedType("DISCOVER_SCHEMA_ROWSETS", "SchemaName"), "");
				}
				Guid guid = Guid.Empty;
				object obj = null;
				if (formatter.MainRowsetTable.Columns.Contains("SchemaGuid"))
				{
					obj = AdomdUtils.GetProperty(row, "SchemaGuid");
					if (obj is DBNull)
					{
						obj = null;
					}
				}
				if (obj != null && obj is Guid)
				{
					guid = (Guid)obj;
				}
				DataRow[] childRows = row.GetChildRows(formatter.MainRowsetTable.TableName + "Restrictions");
				XmlaMDSchemaRestriction[] array = new XmlaMDSchemaRestriction[childRows.Length];
				int num = 0;
				string text = null;
				string text2 = null;
				DataRow[] array2 = childRows;
				foreach (DataRow dataRow2 in array2)
				{
					if (!(AdomdUtils.GetProperty(dataRow2, "Name") is string name))
					{
						throw new AdomdUnknownResponseException(SR.Schema_PropertyIsMissingOrOfAnUnexpectedType("DISCOVER_SCHEMA_ROWSETS", "Name"), "");
					}
					if (!(AdomdUtils.GetProperty(dataRow2, "Type") is string xmlTypeWithPrefix))
					{
						throw new AdomdUnknownResponseException(SR.Schema_PropertyIsMissingOrOfAnUnexpectedType("DISCOVER_SCHEMA_ROWSETS", "Type"), "");
					}
					ref XmlaMDSchemaRestriction reference = ref array[num];
					reference = new XmlaMDSchemaRestriction(name, NetTypeMapper.GetNetTypeWithPrefix(xmlTypeWithPrefix));
					num++;
				}
				XmlaMDSchema xmlaMDSchema = new XmlaMDSchema(schemaName, guid, array);
				schemasByName[xmlaMDSchema.SchemaName] = xmlaMDSchema;
				if (guid != Guid.Empty)
				{
					schemasByGuid[xmlaMDSchema.SchemaGuid] = xmlaMDSchema;
				}
			}
		}

		internal static void ConvertOleDbRestrictionsToXmlA(XmlaMDSchema schemaInfo, object[] restrictions, ListDictionary xmlaRestrictions)
		{
			if (restrictions.Length > schemaInfo.Restrictions.Length)
			{
				throw new ArgumentException(SR.Schema_RestOutOfRange, "restrictions");
			}
			for (int i = 0; i < restrictions.Length; i++)
			{
				object obj = restrictions[i];
				if (obj != null)
				{
					try
					{
						obj = Convert.ChangeType(obj, schemaInfo.Restrictions[i].Type, CultureInfo.InvariantCulture);
					}
					catch (InvalidCastException innerException)
					{
						throw new ArgumentException(SR.Restrictions_TypesMismatch(schemaInfo.Restrictions[i].Name, schemaInfo.Restrictions[i].Type.FullName, restrictions[i].GetType().FullName), innerException);
					}
				}
				if (obj != null)
				{
					xmlaRestrictions.Add(schemaInfo.Restrictions[i].Name, obj);
				}
			}
		}

		internal static void MungeMembersSchemaColumnNames(string schemaName, string schemaNamespace, DataSet dataSet)
		{
			if (dataSet == null || dataSet.Tables.Count != 1 || !(schemaName == "MDSCHEMA_MEMBERS") || (schemaNamespace != null && schemaNamespace.Length != 0))
			{
				return;
			}
			DataTable dataTable = dataSet.Tables[0];
			foreach (DataColumn column in dataTable.Columns)
			{
				try
				{
					column.ColumnName = column.Caption;
				}
				catch (DuplicateNameException)
				{
				}
			}
		}
	}

	private static class ShilohSchemas
	{
		private static XmlaMDSchema[] shilohSchemas;

		private static Hashtable schemasByGuid;

		private static Hashtable schemasByName;

		internal static Hashtable SchemasByGuid => schemasByGuid;

		internal static Hashtable SchemasByName => schemasByName;

		static ShilohSchemas()
		{
			shilohSchemas = new XmlaMDSchema[28]
			{
				new XmlaMDSchema("DBSCHEMA_CATALOGS", new Guid("{C8B52211-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[1]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string))
				}),
				new XmlaMDSchema("DBSCHEMA_TABLES", new Guid("{C8B52229-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[4]
				{
					new XmlaMDSchemaRestriction("TABLE_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_TYPE", typeof(string))
				}),
				new XmlaMDSchema("DBSCHEMA_TABLES_INFO", new Guid("{C8B522E0-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[4]
				{
					new XmlaMDSchemaRestriction("TABLE_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_TYPE", typeof(string))
				}),
				new XmlaMDSchema("DBSCHEMA_COLUMNS", new Guid("{C8B52214-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[4]
				{
					new XmlaMDSchemaRestriction("TABLE_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("TABLE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("COLUMN_NAME", typeof(string))
				}),
				new XmlaMDSchema("DBSCHEMA_PROVIDER_TYPES", new Guid("{C8B5222C-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[2]
				{
					new XmlaMDSchemaRestriction("DATA_TYPE", typeof(ushort)),
					new XmlaMDSchemaRestriction("BEST_MATCH", typeof(bool))
				}),
				new XmlaMDSchema("MDSCHEMA_CUBES", new Guid("{C8B522D8-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[3]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string))
				}),
				new XmlaMDSchema("MDSCHEMA_DIMENSIONS", new Guid("{C8B522D9-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[5]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("DIMENSION_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("DIMENSION_UNIQUE_NAME", typeof(string))
				}),
				new XmlaMDSchema("MDSCHEMA_HIERARCHIES", new Guid("{C8B522DA-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[6]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("DIMENSION_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("HIERARCHY_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("HIERARCHY_UNIQUE_NAME", typeof(string))
				}),
				new XmlaMDSchema("MDSCHEMA_LEVELS", new Guid("{C8B522DB-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[7]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("DIMENSION_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("HIERARCHY_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("LEVEL_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("LEVEL_UNIQUE_NAME", typeof(string))
				}),
				new XmlaMDSchema("MDSCHEMA_MEASURES", new Guid("{C8B522DC-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[5]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MEASURE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MEASURE_UNIQUE_NAME", typeof(string))
				}),
				new XmlaMDSchema("MDSCHEMA_PROPERTIES", new Guid("{C8B522DD-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[9]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("DIMENSION_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("HIERARCHY_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("LEVEL_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MEMBER_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("PROPERTY_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("PROPERTY_TYPE", typeof(short))
				}),
				new XmlaMDSchema("MDSCHEMA_MEMBERS", new Guid("{C8B522DE-5CF3-11CE-ADE5-00AA0044773D}"), new XmlaMDSchemaRestriction[12]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("DIMENSION_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("HIERARCHY_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("LEVEL_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("LEVEL_NUMBER", typeof(uint)),
					new XmlaMDSchemaRestriction("MEMBER_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MEMBER_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MEMBER_CAPTION", typeof(string)),
					new XmlaMDSchemaRestriction("MEMBER_TYPE", typeof(int)),
					new XmlaMDSchemaRestriction("TREE_OP", typeof(int))
				}),
				new XmlaMDSchema("MDSCHEMA_FUNCTIONS", new Guid("{A07CCD07-8148-11D0-87BB-00C04FC33942}"), new XmlaMDSchemaRestriction[5]
				{
					new XmlaMDSchemaRestriction("LIBRARY_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("INTERFACE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("FUNCTION_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("ORIGIN", typeof(int)),
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string))
				}),
				new XmlaMDSchema("MDSCHEMA_ACTIONS", new Guid("{A07CCD08-8148-11D0-87BB-00C04FC33942}"), new XmlaMDSchemaRestriction[8]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("ACTION_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("ACTION_TYPE", typeof(int)),
					new XmlaMDSchemaRestriction("COORDINATE", typeof(string)),
					new XmlaMDSchemaRestriction("COORDINATE_TYPE", typeof(int)),
					new XmlaMDSchemaRestriction("INVOCATION", typeof(int))
				}),
				new XmlaMDSchema("MDSCHEMA_SETS", new Guid("{A07CCD0B-8148-11D0-87BB-00C04FC33942}"), new XmlaMDSchemaRestriction[5]
				{
					new XmlaMDSchemaRestriction("CATALOG_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCHEMA_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("CUBE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SET_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SCOPE", typeof(int))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_SERVICES", new Guid("{3ADD8A95-D8B9-11D2-8D2A-00E029154FDE}"), new XmlaMDSchemaRestriction[2]
				{
					new XmlaMDSchemaRestriction("SERVICE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SERVICE_TYPE_ID", typeof(uint))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_SERVICE_PARAMETERS", new Guid("{3ADD8A75-D8B9-11D2-8D2A-00E029154FDE}"), new XmlaMDSchemaRestriction[2]
				{
					new XmlaMDSchemaRestriction("SERVICE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("PARAMETER_NAME", typeof(string))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_MODEL_CONTENT", new Guid("{3ADD8A76-D8B9-11D2-8D2A-00E029154FDE}"), new XmlaMDSchemaRestriction[10]
				{
					new XmlaMDSchemaRestriction("MODEL_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("ATTRIBUTE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("NODE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("NODE_UNIQUE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("NODE_TYPE", typeof(int)),
					new XmlaMDSchemaRestriction("NODE_GUID", typeof(string)),
					new XmlaMDSchemaRestriction("NODE_CAPTION", typeof(string)),
					new XmlaMDSchemaRestriction("TREE_OPERATION", typeof(uint))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_MODELS", new Guid("{3ADD8A77-D8B9-11D2-8D2A-00E029154FDE}"), new XmlaMDSchemaRestriction[6]
				{
					new XmlaMDSchemaRestriction("MODEL_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_TYPE", typeof(string)),
					new XmlaMDSchemaRestriction("SERVICE_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("SERVICE_TYPE_ID", typeof(uint))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_COLUMNS", new Guid("{3ADD8A78-D8B9-11D2-8D2A-00E029154FDE}"), new XmlaMDSchemaRestriction[4]
				{
					new XmlaMDSchemaRestriction("MODEL_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("COLUMN_NAME", typeof(string))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_MODEL_XML", new Guid("{4290B2D5-0E9C-4AA7-9369-98C95CFD9D13}"), new XmlaMDSchemaRestriction[4]
				{
					new XmlaMDSchemaRestriction("MODEL_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_TYPE", typeof(string))
				}),
				new XmlaMDSchema("DMSCHEMA_MINING_MODEL_PMML", new Guid("{4290B2D5-0E9C-4AA7-9369-98C95CFD9D13}"), new XmlaMDSchemaRestriction[4]
				{
					new XmlaMDSchemaRestriction("MODEL_CATALOG", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_SCHEMA", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_NAME", typeof(string)),
					new XmlaMDSchemaRestriction("MODEL_TYPE", typeof(string))
				}),
				new XmlaMDSchema("DISCOVER_DATASOURCES", new Guid("{06C03D41-F66D-49F3-B1B8-987F7AF4CF18}"), new XmlaMDSchemaRestriction[5]
				{
					new XmlaMDSchemaRestriction("DataSourceName", typeof(string)),
					new XmlaMDSchemaRestriction("URL", typeof(string)),
					new XmlaMDSchemaRestriction("ProviderName", typeof(string)),
					new XmlaMDSchemaRestriction("ProviderType", typeof(string)),
					new XmlaMDSchemaRestriction("AuthenticationMode", typeof(string))
				}),
				new XmlaMDSchema("DISCOVER_PROPERTIES", new Guid("{4B40ADFB-8B09-4758-97BB-636E8AE97BCF}"), new XmlaMDSchemaRestriction[1]
				{
					new XmlaMDSchemaRestriction("PropertyName", typeof(string))
				}),
				new XmlaMDSchema("DISCOVER_SCHEMA_ROWSETS", new Guid("{EEA0302B-7922-4992-8991-0E605D0E5593}"), new XmlaMDSchemaRestriction[1]
				{
					new XmlaMDSchemaRestriction("SchemaName", typeof(string))
				}),
				new XmlaMDSchema("DISCOVER_ENUMERATORS", new Guid("{55A9E78B-ACCB-45B4-95A6-94C5065617A7}"), new XmlaMDSchemaRestriction[1]
				{
					new XmlaMDSchemaRestriction("EnumName", typeof(string))
				}),
				new XmlaMDSchema("DISCOVER_KEYWORDS", new Guid("{1426C443-4CDD-4A40-8F45-572FAB9BBAA1}"), new XmlaMDSchemaRestriction[1]
				{
					new XmlaMDSchemaRestriction("Keyword", typeof(string))
				}),
				new XmlaMDSchema("DISCOVER_LITERALS", new Guid("{C3EF5ECB-0A07-4665-A140-B075722DBDC2}"), new XmlaMDSchemaRestriction[1]
				{
					new XmlaMDSchemaRestriction("LiteralName", typeof(string))
				})
			};
			schemasByGuid = new Hashtable(shilohSchemas.Length);
			schemasByName = new Hashtable(shilohSchemas.Length);
			XmlaMDSchema[] array = shilohSchemas;
			for (int i = 0; i < array.Length; i++)
			{
				XmlaMDSchema xmlaMDSchema = array[i];
				schemasByGuid[xmlaMDSchema.SchemaGuid] = xmlaMDSchema;
				schemasByName[xmlaMDSchema.SchemaName] = xmlaMDSchema;
			}
		}
	}

	internal struct XmlaMDSchema
	{
		private string schemaName;

		private Guid schemaGuid;

		private XmlaMDSchemaRestriction[] restictions;

		internal string SchemaName => schemaName;

		internal Guid SchemaGuid => schemaGuid;

		internal XmlaMDSchemaRestriction[] Restrictions => restictions;

		internal XmlaMDSchema(string schemaName, Guid schemaGuid, XmlaMDSchemaRestriction[] restrictions)
		{
			this.schemaName = schemaName;
			this.schemaGuid = schemaGuid;
			restictions = restrictions;
		}
	}

	internal struct XmlaMDSchemaRestriction
	{
		private string name;

		private Type type;

		internal string Name => name;

		internal Type Type => type;

		internal XmlaMDSchemaRestriction(string name, Type type)
		{
			this.name = name;
			this.type = type;
		}
	}

	private const string propertyValueColumn = "Value";

	private const string catalogPropertyName = "Catalog";

	private const string providerType = "ProviderType";

	private const string discoverDatasources = "DISCOVER_DATASOURCES";

	private const string dataSourceInfo = "DataSourceInfo";

	private const string discoverSchemaRowsets = "DISCOVER_SCHEMA_ROWSETS";

	private const string schemaNameProp = "SchemaName";

	private const string schemaGuidProp = "SchemaGuid";

	private const string restrictionsProp = "Restrictions";

	private const string nameProp = "Name";

	private const string typeProp = "Type";

	private const string actionsSchemaRowsetName = "MDSCHEMA_ACTIONS";

	private const string actionsTypeRestrictionName = "ACTION_TYPE";

	private const string actionsContentName = "CONTENT";

	private const string showHiddenCubesPropery = "ShowHiddenCubes";

	private const int MDACTION_TYPE_URL = 1;

	private const int MDACTION_TYPE_HTML = 2;

	private const int MDACTION_TYPE_COMMANDLINE = 32;

	private const string multidimentionalProviderRestriction = "<MDP/>";

	private CubeCollection cubes;

	private XmlaClientProvider xmlaClientProvider;

	private MiningModelCollection miningModels;

	private MiningStructureCollection miningStructures;

	private MiningServiceCollection miningServices;

	private string providerVersion;

	private string serverVersion;

	private XmlaMDSchemas schemasInfos;

	private DataSet cachedActionsDataSet;

	private string clientVersion;

	private object openedReader;

	private bool userOpened;

	public string SessionID
	{
		get
		{
			return XmlaClientProviderEx.SessionID;
		}
		set
		{
			if (ConnectionState.Open == State)
			{
				throw new InvalidOperationException(SR.Connection_SessionID_SessionIsAlreadyOpen);
			}
			XmlaClientProviderEx.SessionID = value;
		}
	}

	public bool ShowHiddenObjects
	{
		get
		{
			return XmlaClientProviderEx.ShowHiddenObjects;
		}
		set
		{
			if (State == ConnectionState.Open)
			{
				throw new InvalidOperationException(SR.Connection_ShowHiddenObjects_ConnectionAlreadyOpen);
			}
			XmlaClientProviderEx.ShowHiddenObjects = value;
		}
	}

	[Browsable(false)]
	public CubeCollection Cubes
	{
		get
		{
			AdomdUtils.CheckConnectionOpened(this);
			if (cubes == null)
			{
				cubes = new CubeCollection(this);
			}
			else
			{
				cubes.CollectionInternal.CheckCache();
			}
			return cubes;
		}
	}

	[Browsable(false)]
	public MiningModelCollection MiningModels
	{
		get
		{
			AdomdUtils.CheckConnectionOpened(this);
			if (miningModels == null)
			{
				miningModels = new MiningModelCollection(this);
			}
			else
			{
				miningModels.CollectionInternal.CheckCache();
			}
			return miningModels;
		}
	}

	[Browsable(false)]
	public MiningStructureCollection MiningStructures
	{
		get
		{
			AdomdUtils.CheckConnectionOpened(this);
			if (miningStructures == null)
			{
				miningStructures = new MiningStructureCollection(this);
			}
			else
			{
				miningStructures.CollectionInternal.CheckCache();
			}
			return miningStructures;
		}
	}

	[Browsable(false)]
	public MiningServiceCollection MiningServices
	{
		get
		{
			AdomdUtils.CheckConnectionOpened(this);
			if (miningServices == null)
			{
				miningServices = new MiningServiceCollection(this);
			}
			else
			{
				miningServices.CollectionInternal.CheckCache();
			}
			return miningServices;
		}
	}

	public string ConnectionString
	{
		get
		{
			return XmlaClientProviderEx.ConnectionString;
		}
		set
		{
			if (State == ConnectionState.Open)
			{
				throw new InvalidOperationException(SR.Server_IsAlreadyConnected);
			}
			XmlaClientProviderEx.ConnectionString = value;
		}
	}

	[Browsable(false)]
	public int ConnectionTimeout => XmlaClientProviderEx.ConnectionTimeout;

	[Browsable(false)]
	public string Database
	{
		get
		{
			if (State != ConnectionState.Open)
			{
				return XmlaClientProviderEx.GetXmlaProperty("Catalog");
			}
			string empty = string.Empty;
			return GetProperty("Catalog");
		}
	}

	[Browsable(false)]
	public ConnectionState State
	{
		get
		{
			if (XmlaClientProviderEx == null || !XmlaClientProviderEx.IsXmlaClientConnected)
			{
				return ConnectionState.Closed;
			}
			return ConnectionState.Open;
		}
	}

	[Browsable(false)]
	public string ProviderVersion
	{
		get
		{
			if (providerVersion == null)
			{
				AdomdUtils.CheckConnectionOpened(this);
				providerVersion = XmlaClientProviderEx.ProviderVersion;
			}
			return providerVersion;
		}
	}

	[Browsable(false)]
	public string ServerVersion
	{
		get
		{
			if (serverVersion == null)
			{
				AdomdUtils.CheckConnectionOpened(this);
				serverVersion = XmlaClientProviderEx.ServerVersion;
			}
			return serverVersion;
		}
	}

	public string ClientVersion
	{
		get
		{
			if (clientVersion == null)
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(executingAssembly.Location);
				clientVersion = versionInfo.FileVersion;
			}
			return clientVersion;
		}
	}

	public bool IsForTestConnection => XmlaClientProviderEx.IsForTestConnection;

	internal object OpenedReader
	{
		set
		{
			openedReader = value;
		}
	}

	internal bool UserOpened => userOpened;

	internal IDiscoverProvider IDiscoverProvider => xmlaClientProvider;

	internal IExecuteProvider IExecuteProvider => xmlaClientProvider;

	internal string CatalogConnectionStringProperty => XmlaClientProviderEx.GetXmlaProperty("Catalog");

	private uint AutoSyncPeriod => XmlaClientProviderEx.AutoSyncPeriod;

	private IXmlaClientProviderEx XmlaClientProviderEx => xmlaClientProvider;

	public AdomdConnection()
	{
		xmlaClientProvider = new XmlaClientProvider();
	}

	public AdomdConnection(string connectionString)
		: this()
	{
		ConnectionString = connectionString;
	}

	public AdomdConnection(AdomdConnection connection)
	{
		xmlaClientProvider = new XmlaClientProvider(connection.xmlaClientProvider);
	}

	public AdomdTransaction BeginTransaction()
	{
		return BeginTransaction(IsolationLevel.ReadCommitted);
	}

	public AdomdTransaction BeginTransaction(IsolationLevel isolationLevel)
	{
		AdomdUtils.CheckConnectionOpened(this);
		if (isolationLevel == IsolationLevel.ReadCommitted)
		{
			return new AdomdTransaction(this);
		}
		throw new NotSupportedException();
	}

	public void ChangeEffectiveUser(string effectiveUserName)
	{
		if (string.IsNullOrEmpty(effectiveUserName))
		{
			throw new ArgumentException(SR.Connection_EffectiveUserNameEmpty);
		}
		AdomdUtils.CheckConnectionOpened(this);
		ResetInternalState();
		CloseOpenedReader();
		try
		{
			XmlaClientProviderEx.EndSession();
			XmlaClientProviderEx.SetXmlaProperty("EffectiveUserName", effectiveUserName);
			XmlaClientProviderEx.CreateSession(sendNamespaceCompatibility: false);
		}
		catch (AdomdException)
		{
			if (XmlaClientProviderEx.IsXmlaClientConnected)
			{
				XmlaClientProviderEx.Disconnect(endSession: true);
			}
			throw;
		}
	}

	public void ChangeDatabase(string database)
	{
		if (database == null || database.Trim().Length == 0)
		{
			throw new ArgumentException(SR.Connection_DatabaseNameEmpty);
		}
		AdomdUtils.CheckConnectionOpened(this);
		if (IsPostYukonProvider())
		{
			SetProperty("Catalog", database);
		}
		else
		{
			string database2 = Database;
			try
			{
				if (database2 != database)
				{
					if (XmlaClientProviderEx.SessionID != null && !XmlaClientProviderEx.IsExternalSession)
					{
						XmlaClientProviderEx.EndSession();
					}
					else
					{
						XmlaClientProviderEx.SessionID = null;
					}
					XmlaClientProviderEx.SetXmlaProperty("Catalog", database);
					XmlaClientProviderEx.CreateSession(sendNamespaceCompatibility: false);
				}
			}
			catch (AdomdException)
			{
				if (database2 == null || database2.Length != 0)
				{
					XmlaClientProviderEx.SetXmlaProperty("Catalog", database2);
				}
				if (XmlaClientProviderEx.IsXmlaClientConnected)
				{
					if (XmlaClientProviderEx.IsExternalSession)
					{
						XmlaClientProviderEx.ResetSession();
					}
					else
					{
						XmlaClientProviderEx.CreateSession(sendNamespaceCompatibility: false);
					}
				}
				throw;
			}
		}
		ResetInternalState();
	}

	public void Close()
	{
		Close(endSession: true);
	}

	public void Close(bool endSession)
	{
		switch (State)
		{
		case ConnectionState.Closed:
			if (XmlaClientProviderEx != null)
			{
				XmlaClientProviderEx.Disconnect(endSession: false);
			}
			break;
		case ConnectionState.Open:
			CloseOpenedReader();
			XmlaClientProviderEx.Disconnect(endSession);
			break;
		}
		userOpened = false;
	}

	public AdomdCommand CreateCommand()
	{
		AdomdCommand adomdCommand = new AdomdCommand();
		adomdCommand.Connection = this;
		return adomdCommand;
	}

	public void Open()
	{
		if (State == ConnectionState.Open)
		{
			throw new InvalidOperationException(SR.Server_IsAlreadyConnected);
		}
		if (XmlaClientProviderEx.ConnectionString == null)
		{
			throw new InvalidOperationException(SR.Connection_ConnectionString_NotInitialized);
		}
		if (XmlaClientProviderEx.ConnectionType == ConnectionType.LocalServer)
		{
			throw new InvalidOperationException(SR.Connection_ConnectionToLocalServerNotSupported);
		}
		cachedActionsDataSet = null;
		string serverName = XmlaClientProviderEx.ServerName;
		if (serverName == null || serverName.Length == 0)
		{
			throw new InvalidOperationException(SR.Server_NoServerName);
		}
		bool flag = !XmlaClientProviderEx.IsExternalSession;
		bool flag2 = ConnectionInfo.IsHttpAddress(serverName);
		bool flag3 = ConnectionInfo.IsBism(serverName);
		try
		{
			if (XmlaClientProviderEx.ConnectTo != ConnectTo.Shiloh)
			{
				try
				{
					ConnectToXMLA(flag, flag2);
				}
				catch (AdomdConnectionException ex)
				{
					if (XmlaClientProviderEx.ConnectTo == ConnectTo.Default && ((!flag2 && XmlaClientProviderEx.InstanceName == null) || (flag2 && !AddressHasExtension(serverName)) || XmlaClientProviderEx.ConnectionType == ConnectionType.LocalCube))
					{
						bool flag4 = true;
						try
						{
							ConnectToIXMLA(flag);
						}
						catch (AdomdException)
						{
							flag4 = false;
						}
						if (!flag4)
						{
							throw;
						}
					}
					else
					{
						if (!(ex.InnerException is IOException) || !flag3)
						{
							throw;
						}
						XmlaClientProviderEx.UseEU = true;
						ConnectToXMLA(flag, flag2);
					}
				}
			}
			else
			{
				ConnectToIXMLA(flag);
			}
		}
		catch (AdomdException)
		{
			if (XmlaClientProviderEx.IsXmlaClientConnected)
			{
				XmlaClientProviderEx.Disconnect(flag);
			}
			throw;
		}
		ResetInternalState();
		XmlaClientProviderEx.MarkConnectionStringRestricted();
		userOpened = true;
	}

	public void Open(string path)
	{
	}

	public DataSet GetSchemaDataSet(Guid schema, object[] restrictions, bool throwOnInlineErrors)
	{
		AdomdUtils.CheckConnectionOpened(this);
		if (schemasInfos == null)
		{
			if (XmlaClientProviderEx.IsIXMLAMode)
			{
				schemasInfos = new XmlaMDSchemas();
			}
			else
			{
				RetrieveSchemaRowsets(createSession: false);
			}
		}
		XmlaMDSchema schemaInfo = schemasInfos.GetSchemaInfo(schema);
		ListDictionary listDictionary = new ListDictionary();
		if (restrictions != null)
		{
			XmlaMDSchemas.ConvertOleDbRestrictionsToXmlA(schemaInfo, restrictions, listDictionary);
		}
		bool restrictActionsOnSafe = false;
		DataSet dataSet = CheckOnActionsAndSafety(schemaInfo.SchemaName, null, ref restrictActionsOnSafe, listDictionary);
		if (dataSet == null)
		{
			dataSet = GetSchemaDataSet(schemaInfo.SchemaName, null, listDictionary, throwOnInlineErrors, null);
			if (restrictActionsOnSafe)
			{
				FilterActionsOnSafety(dataSet);
			}
			return dataSet;
		}
		return dataSet;
	}

	public DataSet GetSchemaDataSet(string schemaName, AdomdRestrictionCollection restrictions, bool throwOnInlineErrors)
	{
		return GetSchemaDataSet(schemaName, null, restrictions, throwOnInlineErrors);
	}

	public DataSet GetSchemaDataSet(string schemaName, string schemaNamespace, AdomdRestrictionCollection restrictions, bool throwOnInlineErrors)
	{
		return GetSchemaDataSet(schemaName, schemaNamespace, restrictions, throwOnInlineErrors, null);
	}

	public DataSet GetSchemaDataSet(string schemaName, string schemaNamespace, AdomdRestrictionCollection restrictions, bool throwOnInlineErrors, AdomdPropertyCollection requestProperties)
	{
		if (string.IsNullOrEmpty(schemaName))
		{
			throw new ArgumentNullException("schemaName");
		}
		AdomdUtils.CheckConnectionOpened(this);
		bool restrictActionsOnSafe = false;
		DataSet dataSet = null;
		dataSet = ((restrictions != null) ? CheckOnActionsAndSafety(schemaName, schemaNamespace, ref restrictActionsOnSafe, restrictions.InternalCollection) : CheckOnActionsAndSafety(schemaName, schemaNamespace, ref restrictActionsOnSafe, null));
		if (dataSet == null)
		{
			AdomdRestrictionCollectionInternal adomdRestrictions = restrictions?.InternalCollection;
			AdomdPropertyCollectionInternal requestProperties2 = requestProperties?.InternalCollection;
			dataSet = GetSchemaDataSet(schemaName, schemaNamespace, adomdRestrictions, throwOnInlineErrors, requestProperties2);
			if (restrictActionsOnSafe)
			{
				FilterActionsOnSafety(dataSet);
			}
			return dataSet;
		}
		return dataSet;
	}

	public DataSet GetSchemaDataSet(Guid schema, object[] restrictions)
	{
		return GetSchemaDataSet(schema, restrictions, throwOnInlineErrors: true);
	}

	public DataSet GetSchemaDataSet(string schemaName, AdomdRestrictionCollection restrictions)
	{
		return GetSchemaDataSet(schemaName, null, restrictions, throwOnInlineErrors: true);
	}

	public DataSet GetSchemaDataSet(string schemaName, string schemaNamespace, AdomdRestrictionCollection restrictions)
	{
		return GetSchemaDataSet(schemaName, schemaNamespace, restrictions, throwOnInlineErrors: true);
	}

	public void RefreshMetadata()
	{
		ClearMetadataCache();
	}

	public AdomdConnection Clone()
	{
		return new AdomdConnection(this);
	}

	IDbCommand IDbConnection.CreateCommand()
	{
		return CreateCommand();
	}

	IDbTransaction IDbConnection.BeginTransaction()
	{
		return BeginTransaction();
	}

	IDbTransaction IDbConnection.BeginTransaction(IsolationLevel isolationLevel)
	{
		return BeginTransaction(isolationLevel);
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	internal bool IsPostYukonProvider()
	{
		return XmlaClientProviderEx.IsPostYukonProvider();
	}

	internal object GetObjectData(SchemaObjectType schemaObjectType, string cubeName, string uniqueName)
	{
		CubeDef cubeDef = Cubes[cubeName];
		return cubeDef.InternalGetSchemaObject(schemaObjectType, uniqueName);
	}

	internal static void CancelCommand(AdomdConnection originalConnection)
	{
		if (originalConnection.XmlaClientProviderEx.IsIXMLAMode)
		{
			return;
		}
		IXmlaClientProviderEx xmlaClientProviderEx = new XmlaClientProvider(originalConnection.xmlaClientProvider);
		xmlaClientProviderEx.Connect();
		try
		{
			xmlaClientProviderEx.CancelCommand(originalConnection.SessionID);
		}
		finally
		{
			xmlaClientProviderEx.Disconnect(endSession: false);
		}
	}

	private string GetProperty(string propName)
	{
		return GetProperty(propName, sendNSCompatibility: false);
	}

	private string GetProperty(string propName, bool sendNSCompatibility)
	{
		return XmlaClientProviderEx.GetPropertyFromServer(propName, sendNSCompatibility);
	}

	internal bool HasAutoSyncTimeElapsed(DateTime origTime, DateTime nowTime)
	{
		if (AutoSyncPeriod != 0)
		{
			return (nowTime - origTime).TotalMilliseconds > (double)AutoSyncPeriod;
		}
		return false;
	}

	internal void MarkCacheNeedsCheckForValidness()
	{
		if (cubes != null)
		{
			cubes.CollectionInternal.MarkCacheAsNeedCheckForValidness();
		}
		if (miningModels != null)
		{
			miningModels.CollectionInternal.MarkCacheAsNeedCheckForValidness();
		}
		if (miningServices != null)
		{
			miningServices.CollectionInternal.MarkCacheAsNeedCheckForValidness();
		}
		if (miningStructures != null)
		{
			miningStructures.CollectionInternal.MarkCacheAsNeedCheckForValidness();
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				try
				{
					Close();
				}
				catch (AdomdException)
				{
				}
				xmlaClientProvider = null;
				userOpened = false;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private void ConnectToXMLA(bool createSession, bool isHTTP)
	{
		try
		{
			XmlaClientProviderEx.ConnectXmla();
			if (isHTTP)
			{
				ReadDataSourceInfo();
			}
			if (createSession)
			{
				XmlaClientProviderEx.CreateSession(sendNamespaceCompatibility: true);
			}
			else
			{
				GetProperty("Catalog", sendNSCompatibility: true);
			}
		}
		catch
		{
			if (XmlaClientProviderEx.IsXmlaClientConnected)
			{
				XmlaClientProviderEx.Disconnect(createSession);
			}
			throw;
		}
	}

	private void ConnectToIXMLA(bool createSession)
	{
		try
		{
			XmlaClientProviderEx.ConnectIXmla();
			if (createSession)
			{
				XmlaClientProviderEx.CreateSession(sendNamespaceCompatibility: false);
			}
			else
			{
				GetProperty("Catalog");
			}
		}
		catch
		{
			if (XmlaClientProviderEx.IsXmlaClientConnected)
			{
				XmlaClientProviderEx.Disconnect(createSession);
			}
			throw;
		}
	}

	private void ReadDataSourceInfo()
	{
		ListDictionary listDictionary = new ListDictionary();
		listDictionary["ProviderType"] = "<MDP/>";
		RowsetFormatter rowsetFormatter = XmlaClientProviderEx.Discover("DISCOVER_DATASOURCES", null, InlineErrorHandlingType.StoreInCell, sendNamespaceCompatibility: false);
		DataRowCollection rows = rowsetFormatter.MainRowsetTable.Rows;
		if (rows.Count <= 0)
		{
			throw new AdomdUnknownResponseException(SR.Connection_NoInformationAboutDataSourcesReturned, "");
		}
		DataRow dataRow = rows[0];
		if (!rowsetFormatter.MainRowsetTable.Columns.Contains("DataSourceInfo"))
		{
			throw new AdomdUnknownResponseException(SR.Connection_NoInformationAboutDataSourcesReturned, "");
		}
		if (XmlaClientProviderEx.GetXmlaProperty("DataSourceInfo") == null && AdomdUtils.GetProperty(dataRow, "DataSourceInfo") is string propertyValue)
		{
			XmlaClientProviderEx.SetXmlaProperty("DataSourceInfo", propertyValue);
		}
	}

	private void RetrieveSchemaRowsets(bool createSession)
	{
		RowsetFormatter rowsetFormatter = null;
		rowsetFormatter = ((!createSession) ? XmlaClientProviderEx.Discover("DISCOVER_SCHEMA_ROWSETS", null, InlineErrorHandlingType.StoreInCell, sendNamespaceCompatibility: false) : XmlaClientProviderEx.DiscoverWithCreateSession("DISCOVER_SCHEMA_ROWSETS", sendNamespaceCompatibility: false));
		if (rowsetFormatter.RowsetDataset.Tables.Count <= 1)
		{
			throw new AdomdUnknownResponseException(SR.Schema_UnexpectedResponseForSchema("DISCOVER_SCHEMA_ROWSETS"), "");
		}
		schemasInfos = new XmlaMDSchemas(rowsetFormatter);
	}

	private DataSet GetSchemaDataSet(string schemaName, string schemaNamespace, IDictionary adomdRestrictions, bool throwOnInlineErrors, IDictionary requestProperties)
	{
		RowsetFormatter rowsetFormatter = XmlaClientProviderEx.Discover(schemaName, schemaNamespace, adomdRestrictions, (!throwOnInlineErrors) ? InlineErrorHandlingType.StoreInErrorsCollection : InlineErrorHandlingType.Throw, requestProperties);
		DataSet rowsetDataset = rowsetFormatter.RowsetDataset;
		XmlaMDSchemas.MungeMembersSchemaColumnNames(schemaName, schemaNamespace, rowsetDataset);
		return rowsetDataset;
	}

	private void SetProperty(string propertyName, string propValue)
	{
		if (propertyName == null || propertyName.Trim().Length == 0)
		{
			throw new ArgumentException(SR.Connection_PropertyNameEmpty, "propertyName");
		}
		string xmlaProperty = XmlaClientProviderEx.GetXmlaProperty(propertyName);
		XmlaClientProviderEx.SetXmlaProperty(propertyName, propValue);
		try
		{
			if (GetProperty(propertyName) != propValue)
			{
				throw new NotSupportedException(SR.Connection_FailedToSetProperty(propertyName, propValue));
			}
		}
		catch
		{
			XmlaClientProviderEx.SetXmlaProperty(propertyName, xmlaProperty);
			throw;
		}
	}

	private static bool AddressHasExtension(string serverName)
	{
		bool flag = false;
		try
		{
			string extension = Path.GetExtension(new Uri(serverName).LocalPath);
			return extension != null && extension.Length > 0;
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (UriFormatException)
		{
			return false;
		}
	}

	private void CloseOpenedReader()
	{
		if (openedReader != null)
		{
			if (openedReader is AdomdDataReader)
			{
				AdomdDataReader adomdDataReader = openedReader as AdomdDataReader;
				adomdDataReader.Close();
			}
			else if (openedReader is XmlReader)
			{
				XmlReader xmlReader = openedReader as XmlReader;
				xmlReader.Close();
			}
		}
		openedReader = null;
	}

	private void ResetInternalState()
	{
		ClearMetadataCache();
		providerVersion = null;
		serverVersion = null;
		XmlaClientProviderEx.ResetInternalState();
	}

	private void ClearMetadataCache()
	{
		if (cubes != null)
		{
			cubes.CollectionInternal.AbandonCache();
			cubes = null;
		}
		if (miningModels != null)
		{
			miningModels.CollectionInternal.AbandonCache();
			miningModels = null;
		}
		if (miningServices != null)
		{
			miningServices.CollectionInternal.AbandonCache();
			miningServices = null;
		}
		if (miningStructures != null)
		{
			miningStructures.CollectionInternal.AbandonCache();
			miningStructures = null;
		}
	}

	private DataSet CheckOnActionsAndSafety(string schemaName, string schemaNamespace, ref bool restrictActionsOnSafe, IDictionary restrictions)
	{
		if (XmlaClientProviderEx.SafetyOptions != SafetyOptions.All && schemaName == "MDSCHEMA_ACTIONS" && (schemaNamespace == null || schemaNamespace.Length == 0))
		{
			if (XmlaClientProviderEx.SafetyOptions == SafetyOptions.None)
			{
				return GetEmptyActionsDataSet(restrictions);
			}
			restrictActionsOnSafe = true;
		}
		else
		{
			restrictActionsOnSafe = false;
		}
		return null;
	}

	private void FilterActionsOnSafety(DataSet dataSet)
	{
		if (dataSet.Tables.Count != 1)
		{
			throw new AdomdUnknownResponseException(SR.Schema_UnexpectedResponseForSchema("MDSCHEMA_ACTIONS"), "");
		}
		DataTable dataTable = dataSet.Tables[0];
		string empty = string.Empty;
		int num = 0;
		int num2 = 0;
		while (num < dataTable.Rows.Count)
		{
			string columnError = dataTable.Rows[num].GetColumnError("ACTION_TYPE");
			if (!string.IsNullOrEmpty(columnError))
			{
				throw new AdomdErrorResponseException(columnError);
			}
			switch ((int)dataTable.Rows[num]["ACTION_TYPE"])
			{
			case 2:
			case 32:
				dataTable.Rows.RemoveAt(num);
				continue;
			case 1:
				columnError = dataTable.Rows[num].GetColumnError("CONTENT");
				if (!string.IsNullOrEmpty(columnError))
				{
					throw new AdomdErrorResponseException(columnError);
				}
				empty = dataTable.Rows[num]["CONTENT"] as string;
				if (!ConnectionInfo.IsHttpAddress(empty))
				{
					dataTable.Rows.RemoveAt(num);
					continue;
				}
				break;
			}
			num++;
		}
	}

	private DataSet GetEmptyActionsDataSet(IDictionary restrictions)
	{
		if (cachedActionsDataSet == null)
		{
			RowsetFormatter rowsetFormatter = XmlaClientProviderEx.DiscoverSchema("MDSCHEMA_ACTIONS", restrictions, InlineErrorHandlingType.Throw);
			cachedActionsDataSet = rowsetFormatter.RowsetDataset;
		}
		return cachedActionsDataSet.Clone();
	}
}
