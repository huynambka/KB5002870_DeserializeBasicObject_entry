using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.Core;

[Guid("7EC085CF-4008-45FF-9346-64F1D1E44E12")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Server : MajorObject, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private const bool BeginSessionOnConnect = true;

	private const bool EndSessionOnDisconnect = true;

	private Transaction currentTransaction;

	internal AnalysisServicesClient analysisServicesClient;

	internal StringCollection captureLog;

	internal int transactionsCount;

	internal Hashtable pendingCreations = new Hashtable();

	Database IMajorObject.ParentDatabase => null;

	Server IMajorObject.ParentServer => this;

	Type IMajorObject.BaseType => GetBaseType();

	string IMajorObject.Path => string.Empty;

	IObjectReference IMajorObject.ObjectReference => GetObjectReference();

	private new ServerBody Body => (ServerBody)base.Body;

	internal Transaction CurrentTransaction
	{
		get
		{
			return currentTransaction;
		}
		set
		{
			currentTransaction = value;
		}
	}

	[XmlIgnore]
	public string ConnectionString
	{
		get
		{
			if (analysisServicesClient.ConnectionInfo != null)
			{
				return analysisServicesClient.ConnectionInfo.ConnectionString;
			}
			return string.Empty;
		}
	}

	[XmlIgnore]
	public ConnectionInfo ConnectionInfo => analysisServicesClient.ConnectionInfo;

	[XmlIgnore]
	public string SessionID
	{
		get
		{
			if (analysisServicesClient != null)
			{
				return analysisServicesClient.SessionID;
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public bool CaptureXml
	{
		get
		{
			return analysisServicesClient.CaptureXml;
		}
		set
		{
			analysisServicesClient.CaptureXml = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public StringCollection CaptureLog => captureLog;

	[Browsable(false)]
	[XmlIgnore]
	internal XmlaClient Connection => analysisServicesClient;

	[Browsable(false)]
	[XmlIgnore]
	public bool Connected => analysisServicesClient.IsConnected;

	[Browsable(false)]
	[XmlIgnore]
	public bool IsCompressionEnabled
	{
		get
		{
			return analysisServicesClient.IsCompressionEnabled;
		}
		set
		{
			analysisServicesClient.IsCompressionEnabled = value;
		}
	}

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string Version
	{
		get
		{
			return Body.version;
		}
		set
		{
			Body.version = Utils.Trim(value);
		}
	}

	[ReadOnly(true)]
	public ServerEdition Edition
	{
		get
		{
			return Body.edition;
		}
		set
		{
			Body.edition = value;
		}
	}

	[DefaultValue(-1L)]
	[ReadOnly(true)]
	public long EditionID
	{
		get
		{
			return Body.editionID;
		}
		set
		{
			Body.editionID = value;
		}
	}

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string ProductLevel
	{
		get
		{
			return Body.productLevel;
		}
		set
		{
			Body.productLevel = Utils.Trim(value);
		}
	}

	[XmlArray]
	public ServerPropertyCollection ServerProperties => Body.properties;

	[XmlElement(IsNullable = false)]
	public string ProductName
	{
		get
		{
			return Body.productName;
		}
		set
		{
			Body.productName = Utils.Trim(value);
		}
	}

	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public ServerMode ServerMode
	{
		get
		{
			if (Body.serverMode == ServerMode.Default && Connected)
			{
				Body.serverMode = ServerMode.Multidimensional;
			}
			return Body.serverMode;
		}
		set
		{
			Body.serverMode = value;
		}
	}

	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2012/engine/400")]
	public int DefaultCompatibilityLevel
	{
		get
		{
			if (Body.defaultCompatibilityLevel == 0 && Connected)
			{
				if (Body.serverMode == ServerMode.Default)
				{
					return 1050;
				}
				return 1100;
			}
			return Body.defaultCompatibilityLevel;
		}
		private set
		{
			Body.defaultCompatibilityLevel = value;
		}
	}

	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2012/engine/400")]
	public ServerLocation ServerLocation
	{
		get
		{
			return Body.serverLocation;
		}
		private set
		{
			Body.serverLocation = value;
		}
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
	}

	void IMajorObject.CreateBody()
	{
		CreateBodyInternal();
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return false;
	}

	internal override IObjectReference GetObjectReference()
	{
		throw new NotImplementedException();
	}

	internal override Type GetBaseType()
	{
		return typeof(Server);
	}

	internal override void CreateBodyInternal()
	{
		body = new ServerBody(this);
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Server server))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		base.CopyTo(destination, forceBodyLoading);
		if (base.IsLoaded || forceBodyLoading)
		{
			server.Version = Version;
			server.Edition = Edition;
			server.EditionID = EditionID;
			server.ProductLevel = ProductLevel;
			server.ProductName = ProductName;
			server.ServerMode = ServerMode;
			server.DefaultCompatibilityLevel = DefaultCompatibilityLevel;
			server.ServerLocation = ServerLocation;
			ServerProperties.CopyTo(server.ServerProperties);
		}
	}

	internal Server()
	{
		captureLog = new StringCollection();
		analysisServicesClient = new AnalysisServicesClient(captureLog);
	}

	internal abstract bool AnyDatabaseHasLocalChanges();

	internal override void RefreshMajorChildren(RefreshType type)
	{
		throw new NotImplementedException();
	}

	public Server CopyTo(Server obj)
	{
		CopyTo(obj, forceBodyLoading: true);
		return obj;
	}

	public void Connect(string connectionString, bool propertiesOnly)
	{
		Connect(connectionString, null, (!propertiesOnly) ? ObjectExpansion.Partial : ObjectExpansion.ObjectProperties);
	}

	public void Connect(string connectionString)
	{
		Connect(connectionString, null);
	}

	public void Connect(string connectionString, string sessionId)
	{
		Connect(connectionString, sessionId, ObjectExpansion.Partial);
	}

	private void Connect(string connectionString, string sessionId, ObjectExpansion expansionType)
	{
		lock (analysisServicesClient)
		{
			transactionsCount = 0;
			if (sessionId != null)
			{
				analysisServicesClient.Connect(connectionString, sessionId);
			}
			else
			{
				analysisServicesClient.Connect(connectionString, beginSession: true);
			}
			try
			{
				CreateSessionTrace();
				body = null;
				Refresh(expansionType);
				analysisServicesClient.ConnectionInfo.RestrictConnectionString = true;
			}
			catch
			{
				Disconnect(null == sessionId);
				throw;
			}
		}
	}

	internal abstract void CreateSessionTrace();

	public void Disconnect()
	{
		bool endSession = analysisServicesClient.ConnectionInfo != null && analysisServicesClient.ConnectionInfo.ConnectionType != ConnectionType.LocalServer;
		Disconnect(endSession);
	}

	public abstract void Disconnect(bool endSession);

	public void Reconnect()
	{
		lock (analysisServicesClient)
		{
			transactionsCount = 0;
			analysisServicesClient.Reconnect();
		}
	}

	public ConnectionState GetConnectionState(bool pingServer)
	{
		lock (analysisServicesClient)
		{
			return analysisServicesClient.GetConnectionState(pingServer);
		}
	}

	public XmlaResultCollection Execute(string command)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		lock (analysisServicesClient)
		{
			CheckIfConnected(offlineCaptureXmlAllowed: true);
			return analysisServicesClient.Execute(command);
		}
	}

	public XmlaResultCollection Execute(string command, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		if (impactResult == null)
		{
			throw new ArgumentNullException("impactResult");
		}
		lock (analysisServicesClient)
		{
			CheckIfConnected(offlineCaptureXmlAllowed: true);
			if (CaptureXml)
			{
				if (analyzeImpactOnly)
				{
					analysisServicesClient.Execute(command);
				}
				return null;
			}
			int count = impactResult.Count;
			XmlaResultCollection xmlaResultCollection = analysisServicesClient.Execute(command, impactResult);
			if (!xmlaResultCollection.ContainsErrors)
			{
				ResolveImpactReferences(impactResult, count);
				if (!analyzeImpactOnly)
				{
					xmlaResultCollection = analysisServicesClient.Execute(command);
				}
			}
			return xmlaResultCollection;
		}
	}

	public XmlaResultCollection ExecuteCaptureLog(bool transactional, bool parallel)
	{
		return ExecuteCaptureLog(transactional, parallel, processAffected: false, skipVolatileObjects: false);
	}

	public XmlaResultCollection ExecuteCaptureLog(bool transactional, bool parallel, bool processAffected)
	{
		return ExecuteCaptureLog(transactional, parallel, processAffected, skipVolatileObjects: false);
	}

	public XmlaResultCollection ExecuteCaptureLog(bool transactional, bool parallel, bool processAffected, bool skipVolatileObjects)
	{
		lock (analysisServicesClient)
		{
			bool captureXml = CaptureXml;
			try
			{
				CaptureXml = false;
				CheckIfConnected();
				return analysisServicesClient.Execute(CaptureLog, transactional, parallel, processAffected, skipVolatileObjects);
			}
			finally
			{
				CaptureXml = captureXml;
			}
		}
	}

	public string ConcatenateCaptureLog(bool transactional, bool parallel)
	{
		return ConcatenateCaptureLog(transactional, parallel, processAffected: false);
	}

	public string ConcatenateCaptureLog(bool transactional, bool parallel, bool processAffected)
	{
		StringCollection stringCollection = CaptureLog;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("<Batch xmlns='http://schemas.microsoft.com/analysisservices/2003/engine' Transaction='" + XmlConvert.ToString(transactional) + "'>");
		if (parallel)
		{
			stringBuilder.AppendLine("<Parallel>");
		}
		int i = 0;
		for (int count = stringCollection.Count; i < count; i++)
		{
			stringBuilder.AppendLine(stringCollection[i]);
		}
		if (parallel)
		{
			stringBuilder.AppendLine("</Parallel>");
		}
		stringBuilder.AppendLine("</Batch>");
		return stringBuilder.ToString();
	}

	public XmlWriter StartXmlaRequest(XmlaRequestType type)
	{
		CheckIfConnected();
		lock (analysisServicesClient)
		{
			string soapActionHeader = GetSoapActionHeader(type);
			return analysisServicesClient.StartRequest(soapActionHeader);
		}
	}

	public XmlReader EndXmlaRequest()
	{
		CheckIfConnected();
		lock (analysisServicesClient)
		{
			return XmlaClient.GetReaderToReturnToPublic(analysisServicesClient.EndRequest());
		}
	}

	public XmlaResultCollection EndXmlaRequestAndGetResults()
	{
		using XmlReader reader = EndXmlaRequest();
		return XmlaClient.ReadResponse(reader, skipResults: true, throwIfError: false);
	}

	public XmlReader SendXmlaRequest(XmlaRequestType type, Stream requestStream)
	{
		CheckIfConnected();
		lock (analysisServicesClient)
		{
			string soapActionHeader = GetSoapActionHeader(type);
			return XmlaClient.GetReaderToReturnToPublic(analysisServicesClient.SendRequest(soapActionHeader, requestStream));
		}
	}

	public XmlReader SendXmlaRequest(XmlaRequestType type, TextReader request)
	{
		CheckIfConnected();
		lock (analysisServicesClient)
		{
			string soapActionHeader = GetSoapActionHeader(type);
			return XmlaClient.GetReaderToReturnToPublic(analysisServicesClient.SendRequest(soapActionHeader, request));
		}
	}

	public AmoDataReader EndXmlaRequestWithReader(out XmlaResultCollection results)
	{
		XmlReader xmlReader = null;
		try
		{
			xmlReader = EndXmlaRequest();
			if (CaptureXml)
			{
				results = null;
				return null;
			}
			XmlaResult xmlaResult = XmlaClient.ReadToXmlaResponse(xmlReader);
			if (xmlaResult != null)
			{
				results = new XmlaResultCollection();
				results.Add(xmlaResult);
				return null;
			}
			AmoDataReader amoDataReader = null;
			try
			{
				amoDataReader = new AmoDataReader(xmlReader);
			}
			catch (OperationException ex)
			{
				results = ex.Results;
				return null;
			}
			results = null;
			xmlReader = null;
			return amoDataReader;
		}
		finally
		{
			((IDisposable)xmlReader)?.Dispose();
		}
	}

	public AmoDataReader ExecuteReader(string command, out XmlaResultCollection results, IDictionary properties = null, bool wrapCommand = true)
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary commandProperties = null;
			if (wrapCommand)
			{
				analysisServicesClient.WriteStartCommand(ref commandProperties);
			}
			analysisServicesClient.WriteCommandText(command);
			if (wrapCommand)
			{
				if (properties != null && commandProperties != null)
				{
					foreach (object key in properties.Keys)
					{
						commandProperties[key] = properties[key];
					}
				}
				analysisServicesClient.WriteEndCommand(analyzeImpact: false, commandProperties);
			}
			analysisServicesClient.EndMessage();
			return EndXmlaRequestWithReader(out results);
		}
	}

	private string GetSoapActionHeader(XmlaRequestType type)
	{
		return type switch
		{
			XmlaRequestType.Discover => "SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"", 
			XmlaRequestType.Execute => "SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"", 
			XmlaRequestType.Undefined => null, 
			_ => null, 
		};
	}

	private void Refresh(IMajorObject obj, ObjectExpansion expansion)
	{
		lock (analysisServicesClient)
		{
			JaXmlSerializer serializer = GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true);
			MajorObject majorObject = analysisServicesClient.Discover(obj, expansion, serializer);
			if (majorObject == null)
			{
				throw new AmoException(SR.ObjectDoesNotExistOrYouDontHaveReadPermissions);
			}
			if (!majorObject.IsLoaded)
			{
				((IMajorObject)majorObject).CreateBody();
			}
			try
			{
				((MajorObject)obj).internalState = MajorObjectState.Loading;
				majorObject.CopyTo((MajorObject)obj, forceBodyLoading: false);
			}
			finally
			{
				((MajorObject)obj).internalState = MajorObjectState.Ready;
			}
			IContainer container = ((ModelComponent)obj).Container;
			if (container != null)
			{
				((ModelComponent)obj).AddToContainer(container);
			}
		}
	}

	internal void Delete(IMajorObject obj, ImpactDetailCollection impactResult, bool ignoreFailures)
	{
		int startIndex = impactResult?.Count ?? 0;
		lock (analysisServicesClient)
		{
			analysisServicesClient.Delete(obj, impactResult, ignoreFailures);
		}
		if (impactResult != null)
		{
			ResolveImpactReferences(impactResult, startIndex);
		}
	}

	private void Update(IMajorObject obj, UpdateOptions options, UpdateMode mode, XmlaWarningCollection warnings, ImpactDetailCollection impactResult)
	{
		int startIndex = impactResult?.Count ?? 0;
		lock (analysisServicesClient)
		{
			bool flag = (options & UpdateOptions.ExpandFull) != 0;
			bool flag2 = (options & UpdateOptions.AlterDependents) != 0;
			ObjectExpansion objectExpansion = ((!flag) ? ObjectExpansion.Partial : ObjectExpansion.Full);
			JaXmlSerializer serializer = GetSerializer(objectExpansion);
			if (flag)
			{
				obj.Refresh(full: true, RefreshType.UnloadedObjectsOnly);
			}
			else if (!obj.IsLoaded)
			{
				obj.Refresh();
			}
			if (flag2)
			{
				ImpactDetailCollection impactDetailCollection = new ImpactDetailCollection();
				Update(obj, options ^ UpdateOptions.AlterDependents, mode, warnings, impactDetailCollection);
				ArrayList invalidObjects = impactDetailCollection.GetInvalidObjects();
				foreach (IMajorObject item in invalidObjects)
				{
					item.Refresh(full: true, RefreshType.UnloadedObjectsOnly);
				}
				analysisServicesClient.StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
				IDictionary commandProperties = null;
				analysisServicesClient.WriteStartCommand(ref commandProperties);
				analysisServicesClient.WriteStartBatch(transactional: true, processAffected: false, skipVolatileObjects: false);
				switch (mode)
				{
				case UpdateMode.Update:
					analysisServicesClient.WriteAlter(obj, objectExpansion, allowCreate: false, serializer);
					break;
				case UpdateMode.Default:
					analysisServicesClient.WriteAlter(obj, objectExpansion, allowCreate: true, serializer);
					break;
				case UpdateMode.Create:
					analysisServicesClient.WriteCreate(obj, objectExpansion, allowOverwrite: false, serializer);
					break;
				case UpdateMode.CreateOrReplace:
					analysisServicesClient.WriteCreate(obj, objectExpansion, allowOverwrite: true, serializer);
					break;
				default:
					throw new NotImplementedException();
				}
				IMajorObject[] array = new IMajorObject[invalidObjects.Count];
				invalidObjects.CopyTo(array);
				IMajorObject[] array2 = OrderDependentObjects(array);
				foreach (IMajorObject majorObject2 in array2)
				{
					if (majorObject2 != obj)
					{
						analysisServicesClient.WriteAlter(majorObject2, ObjectExpansion.Full, allowCreate: false, GetSerializer(ObjectExpansion.Full));
					}
				}
				analysisServicesClient.WriteEndBatch();
				analysisServicesClient.WriteEndCommand(null != impactResult, commandProperties);
				analysisServicesClient.EndMessage();
				analysisServicesClient.CopyXmlaWarnings(analysisServicesClient.SendExecuteAndReadResponse(impactResult, expectEmptyResults: true, throwIfError: true), warnings);
			}
			else
			{
				switch (mode)
				{
				case UpdateMode.Update:
					analysisServicesClient.Alter(obj, objectExpansion, impactResult, allowCreate: false, warnings, serializer);
					break;
				case UpdateMode.Default:
					analysisServicesClient.Alter(obj, objectExpansion, impactResult, allowCreate: true, warnings, serializer);
					break;
				case UpdateMode.Create:
					analysisServicesClient.Create((IMajorObject)obj.Parent, obj, objectExpansion, impactResult, allowOverwrite: false, warnings, serializer);
					break;
				case UpdateMode.CreateOrReplace:
					analysisServicesClient.Create((IMajorObject)obj.Parent, obj, objectExpansion, impactResult, allowOverwrite: true, warnings, serializer);
					break;
				default:
					throw new NotImplementedException();
				}
			}
			if (impactResult != null)
			{
				ResolveImpactReferences(impactResult, startIndex);
			}
		}
	}

	internal abstract IMajorObject[] OrderDependentObjects(IMajorObject[] objects);

	protected void RenameTable(string databaseId, string tableId, string name, FixUpExpressions fixupExpressions)
	{
		lock (analysisServicesClient)
		{
			analysisServicesClient.RenameTable(databaseId, tableId, name, fixupExpressions);
		}
	}

	protected void RenameTableColumn(string databaseId, string tableId, string columnId, string name, FixUpExpressions fixupExpressions)
	{
		lock (analysisServicesClient)
		{
			analysisServicesClient.RenameTableColumn(databaseId, tableId, columnId, name, fixupExpressions);
		}
	}

	protected void RenameScriptMeasure(string databaseId, string tableId, string measureName, string name, FixUpExpressions fixupExpressions)
	{
		lock (analysisServicesClient)
		{
			analysisServicesClient.RenameScriptMeasure(databaseId, tableId, measureName, name, fixupExpressions);
		}
	}

	internal void Process(IMajorObject obj, ProcessType processType, IBinding source, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		lock (analysisServicesClient)
		{
			if (CaptureXml)
			{
				analysisServicesClient.Process(obj, processType, source, errorConfig, writebackOption, null, null, GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true));
				return;
			}
			if (analyzeImpactOnly)
			{
				if (impactResult != null)
				{
					int count = impactResult.Count;
					analysisServicesClient.Process(obj, processType, source, errorConfig, writebackOption, impactResult, warnings, GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true));
					ResolveImpactReferences(impactResult, count);
				}
				return;
			}
			ImpactDetailCollection impactDetailCollection = ((impactResult == null) ? new ImpactDetailCollection() : impactResult);
			int count2 = impactDetailCollection.Count;
			analysisServicesClient.Process(obj, processType, source, errorConfig, writebackOption, impactDetailCollection, null, GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true));
			ResolveImpactReferences(impactDetailCollection, count2);
			analysisServicesClient.Process(obj, processType, source, errorConfig, writebackOption, null, warnings, GetSerializer(writeMajorChildren: true, writeReadOnlyProperties: true));
			int i = count2;
			for (int count3 = impactDetailCollection.Count; i < count3; i++)
			{
				ImpactDetail impactDetail = impactDetailCollection[i];
				if (impactDetail.Object is ProcessableMajorObject obj2)
				{
					analysisServicesClient.RefreshStateAndLastProcessed(obj2);
				}
			}
		}
	}

	internal abstract void SendBatch(ArrayList objectsToDelete, ArrayList objectToAlter);

	internal abstract JaXmlSerializer GetSerializer(ObjectExpansion objectExpansion);

	internal abstract JaXmlSerializer GetSerializer(bool writeMajorChildren, bool writeReadOnlyProperties);

	internal static void SendCreate(IModelComponent parent, IMajorObject obj)
	{
		if (obj != null && parent != null && ((MajorObject)obj).InternalState != MajorObjectState.Loading)
		{
			if (!obj.IsLoaded)
			{
				obj.CreateBody();
			}
			Server parentServer = ((IMajorObject)parent).ParentServer;
			if (parentServer != null && parentServer.Connected)
			{
				parentServer.pendingCreations[obj] = parent;
			}
		}
	}

	internal static void SendUpdate(IMajorObject obj, UpdateOptions options, UpdateMode mode, XmlaWarningCollection warnings, ImpactDetailCollection impactResult)
	{
		if (obj is Server && !((Server)obj).CaptureXml && (options & UpdateOptions.ExpandFull) != UpdateOptions.Default)
		{
			throw new InvalidOperationException(SR.Server_CannotUpdateFull);
		}
		Server parentServer = obj.ParentServer;
		if (parentServer == null || (!parentServer.Connected && !parentServer.CaptureXml))
		{
			throw new InvalidOperationException(SR.MajorObject_Update_NoConnectedParentServer(obj.GetType().Name, obj.Name));
		}
		parentServer.Update(obj, options, mode, warnings, impactResult);
	}

	internal static void SendRefresh(IMajorObject obj, ObjectExpansion expansion)
	{
		if (((MajorObject)obj).InternalState == MajorObjectState.Ready)
		{
			Server parentServer = obj.ParentServer;
			if (obj == parentServer)
			{
				parentServer.CheckIfConnected();
			}
			else if (parentServer == null || !parentServer.Connected)
			{
				throw new InvalidOperationException(SR.MajorObject_Refresh_NoConnectedParentServer(obj.GetType().Name, obj.Name));
			}
			parentServer.Refresh(obj, expansion);
		}
	}

	internal static void SendProcess(IMajorObject obj, ProcessType processType, IBinding source, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, XmlaWarningCollection warnings, ImpactDetailCollection impactResult, bool analyzeImpactOnly)
	{
		Server parentServer = obj.ParentServer;
		if (parentServer == null || !parentServer.Connected)
		{
			throw new InvalidOperationException(SR.MajorObject_Process_NoConnectedParentServer(obj.GetType().Name, obj.Name));
		}
		parentServer.Process(obj, processType, source, errorConfig, writebackOption, warnings, impactResult, analyzeImpactOnly);
	}

	internal abstract void ResolveImpactReferences(ImpactDetailCollection impacts, int startIndex);

	internal abstract MajorObject GetReferenceMajorObject(IObjectReference objectReference);

	public void CancelCommand()
	{
		CancelCommand(SessionID);
	}

	public void CancelCommand(string sessionId)
	{
		if (sessionId == null || sessionId.Length == 0)
		{
			throw new ArgumentException(XmlaSR.Cancel_SessionIDNotSpecified);
		}
		CheckIfConnected();
		XmlaClient xmlaClient = new XmlaClient();
		ConnectionInfo connectionInfo = new ConnectionInfo(ConnectionInfo);
		connectionInfo.IsLightweightConnection = true;
		xmlaClient.Connect(connectionInfo, beginSession: false);
		try
		{
			xmlaClient.CancelCommand(sessionId);
		}
		finally
		{
			xmlaClient.Disconnect(endSession: false);
			xmlaClient = null;
		}
	}

	public void CancelSession()
	{
		CancelSession(SessionID, cancelAssociated: false);
	}

	public void CancelSession(string sessionId)
	{
		CancelSession(sessionId, cancelAssociated: false);
	}

	public void CancelSession(string sessionId, bool cancelAssociated)
	{
		if (sessionId == null || sessionId.Length == 0)
		{
			throw new ArgumentException(XmlaSR.Cancel_SessionIDNotSpecified);
		}
		CheckIfConnected();
		XmlaClient xmlaClient = new XmlaClient();
		xmlaClient.Connect(ConnectionInfo, beginSession: false);
		try
		{
			xmlaClient.CancelSession(sessionId, cancelAssociated);
		}
		finally
		{
			xmlaClient.Disconnect(endSession: false);
			xmlaClient = null;
		}
	}

	public void CancelSession(int sessionId)
	{
		CancelSession(sessionId, cancelAssociated: false);
	}

	public void CancelSession(int sessionId, bool cancelAssociated)
	{
		CheckIfConnected();
		XmlaClient xmlaClient = new XmlaClient();
		xmlaClient.Connect(ConnectionInfo, beginSession: false);
		try
		{
			xmlaClient.CancelSession(sessionId, cancelAssociated);
		}
		finally
		{
			xmlaClient.Disconnect(endSession: false);
			xmlaClient = null;
		}
	}

	public void CancelConnection(int connectionId)
	{
		CancelConnection(connectionId, cancelAssociated: false);
	}

	public void CancelConnection(int connectionId, bool cancelAssociated)
	{
		CheckIfConnected();
		XmlaClient xmlaClient = new XmlaClient();
		xmlaClient.Connect(ConnectionInfo, beginSession: false);
		try
		{
			xmlaClient.CancelConnection(connectionId, cancelAssociated);
		}
		finally
		{
			xmlaClient.Disconnect(endSession: false);
			xmlaClient = null;
		}
	}

	internal void Backup(Database database, string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations, bool applyCompression, string password)
	{
		if (Edition == ServerEdition.LocalCube || Edition == ServerEdition.LocalCube64)
		{
			throw new AmoException(ValidationSR.Server_BackupNotAllowed);
		}
		Utils.CheckValidPath(file);
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Backup(database, file, allowOverwrite, backupRemotePartitions, locations, applyCompression, password);
		}
	}

	internal void Backup(Database database, BackupInfo backupInfo)
	{
		if (Edition == ServerEdition.LocalCube || Edition == ServerEdition.LocalCube64)
		{
			throw new AmoException(ValidationSR.Server_BackupNotAllowed);
		}
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Backup(database, backupInfo.File, backupInfo.AllowOverwrite, backupInfo.BackupRemotePartitions, backupInfo.Locations, backupInfo.ApplyCompression, backupInfo.Password);
		}
	}

	public void Restore(string file)
	{
		Restore(file, null, allowOverwrite: false, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName)
	{
		Restore(file, databaseName, allowOverwrite: false, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName, bool allowOverwrite)
	{
		Restore(file, databaseName, allowOverwrite, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations)
	{
		Restore(file, databaseName, allowOverwrite, locations, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security)
	{
		Restore(file, databaseName, allowOverwrite, locations, security, null, null, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security, string password)
	{
		Restore(file, databaseName, allowOverwrite, locations, security, password, null, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security, string password, string dbStorageLocation)
	{
		Restore(file, databaseName, allowOverwrite, locations, security, password, dbStorageLocation, ReadWriteMode.ReadWrite);
	}

	public void Restore(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security, string password, string dbStorageLocation, ReadWriteMode readWriteMode)
	{
		if (Edition == ServerEdition.LocalCube || Edition == ServerEdition.LocalCube64)
		{
			throw new AmoException(ValidationSR.Server_RestoreNotAllowed);
		}
		Utils.CheckValidPath(file);
		databaseName = Utils.Trim(databaseName);
		if (databaseName != null && !Utils.IsSyntacticallyValidName(databaseName, typeof(Database), out var error))
		{
			throw new ArgumentException(error, "databaseName");
		}
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Restore(file, databaseName, allowOverwrite, locations, security, password, dbStorageLocation, readWriteMode);
		}
	}

	public void Restore(RestoreInfo restoreInfo)
	{
		if (Edition == ServerEdition.LocalCube || Edition == ServerEdition.LocalCube64)
		{
			throw new AmoException(ValidationSR.Server_RestoreNotAllowed);
		}
		if (restoreInfo == null)
		{
			throw new ArgumentNullException("restoreInfo");
		}
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Restore(restoreInfo.File, restoreInfo.DatabaseName, restoreInfo.AllowOverwrite, restoreInfo.Locations, restoreInfo.Security, restoreInfo.Password, restoreInfo.DbStorageLocation, restoreInfo.DatabaseReadWriteMode);
		}
	}

	public void Synchronize(string databaseID, string source)
	{
		Synchronize(databaseID, source, SynchronizeSecurity.CopyAll, applyCompression: false);
	}

	public void Synchronize(string databaseID, string source, SynchronizeSecurity synchronizeSecurity, bool applyCompression)
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Synchronize(databaseID, source, synchronizeSecurity, applyCompression);
		}
	}

	public void Synchronize(SynchronizeInfo synchronizeInfo)
	{
		if (synchronizeInfo == null)
		{
			throw new ArgumentNullException("synchronizeInfo");
		}
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Synchronize(synchronizeInfo.DatabaseID, synchronizeInfo.Source, synchronizeInfo.SynchronizeSecurity, synchronizeInfo.ApplyCompression);
		}
	}

	[Browsable(false)]
	internal DateTime GetLastSchemaUpdate(IMajorObject obj)
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			return analysisServicesClient.GetLastSchemaUpdate(obj);
		}
	}

	internal bool IsInTransactionInternal()
	{
		return currentTransaction != null;
	}

	internal virtual void BeginTransactionInternal()
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.BeginTransaction();
			transactionsCount++;
		}
	}

	internal virtual void RollbackTransactionInternal()
	{
		lock (analysisServicesClient)
		{
			try
			{
				CheckIfConnected();
				analysisServicesClient.RollbackTransaction();
				transactionsCount = 0;
			}
			catch (OperationException ex)
			{
				bool flag = false;
				foreach (XmlaResult item in (IEnumerable)ex.Results)
				{
					foreach (XmlaMessage item2 in (IEnumerable)item.Messages)
					{
						if (item2 is XmlaError && ((XmlaError)item2).ErrorCode == -1056178164)
						{
							flag = true;
							break;
						}
					}
				}
				if (transactionsCount > 0 && flag)
				{
					transactionsCount = 0;
					return;
				}
				throw;
			}
		}
	}

	internal virtual void CommitTransactionInternal()
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.CommitTransaction();
			if (transactionsCount > 0)
			{
				transactionsCount--;
			}
		}
	}

	public void Attach(string folder)
	{
		Attach(folder, ReadWriteMode.ReadWrite, null);
	}

	public void Attach(string folder, ReadWriteMode readWriteMode)
	{
		Attach(folder, readWriteMode, null);
	}

	public void Attach(string folder, ReadWriteMode readWriteMode, string password)
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Attach(folder, readWriteMode, password);
		}
	}

	internal void Detach(Database db, string password)
	{
		lock (analysisServicesClient)
		{
			CheckIfConnected();
			analysisServicesClient.Detach(db, password);
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing)
			{
				Disconnect();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		ValidateAssemblies(errors, serverEdition);
		return count == errors.Count;
	}

	internal abstract void ValidateAssemblies(ValidationErrorCollection errors, ServerEdition serverEdition);

	internal abstract void CheckIfConnected(bool offlineCaptureXmlAllowed = false);
}
