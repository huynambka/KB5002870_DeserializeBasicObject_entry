using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Turtle;

public class Server : IDisposable
{
	private class Transaction
	{
		public Database Database;
	}

	private Server server;

	private bool privateServer = true;

	private AdomdConnection connection;

	private Transaction transaction;

	private bool useSeparateSession;

	private List<Database> deletedDatabases = new List<Database>();

	public DatabaseCollection Databases { get; private set; }

	public Server AMOServer
	{
		get
		{
			ConnectAMOServer();
			return server;
		}
	}

	public AdomdConnection Connection
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			if (connection == null)
			{
				if (server == null)
				{
					throw new Exception("Connection string is missing, call Connect(string connectionString) first");
				}
				connection = new AdomdConnection();
				connection.ConnectionString = ((Server)server).ConnectionString;
				connection.SessionID = ((Server)server).SessionID;
			}
			if (connection.State != ConnectionState.Open)
			{
				connection.Open();
			}
			return connection;
		}
	}

	public static bool DisableValidation { get; set; }

	public static bool EnableRefreshValidation { get; set; }

	public static bool IncludeInternalObjects { get; set; }

	public bool InTransaction => transaction != null;

	static Server()
	{
	}

	private void ConnectAMOServer()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (server == null)
		{
			if (Connection == null)
			{
				throw new Exception("Connection string is missing, call Connect(string connectionString) first");
			}
			server = new Server();
			privateServer = true;
		}
		if (!((Server)server).Connected)
		{
			if (!privateServer)
			{
				throw new Exception("Using a shared AMO server instance, not going to modify its connection string");
			}
			if (!useSeparateSession)
			{
				((Server)server).Connect(Connection.ConnectionString, Connection.SessionID);
			}
			else
			{
				((Server)server).Connect(Connection.ConnectionString);
			}
		}
	}

	public Server()
	{
		Databases = new DatabaseCollection(this);
	}

	public Server(Server server, bool privateServer = false)
		: this()
	{
		this.server = server;
		this.privateServer = privateServer;
		try
		{
			RefreshInternal(databasesOnly: false);
		}
		catch (Exception)
		{
			Dispose();
			throw;
		}
	}

	public void Connect(string connectionString, bool useSeparateSession = false)
	{
		this.useSeparateSession = useSeparateSession;
		Connect(connectionString, null);
	}

	public void Connect(string connectionString, string sessionId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (!privateServer)
		{
			throw new Exception("Using shared AMO server instance, not going to modify its connection settings");
		}
		if (connection != null && connection.State == ConnectionState.Open)
		{
			throw new Exception("Already connected");
		}
		if (server != null && ((Server)server).Connected)
		{
			throw new Exception("Already connected");
		}
		if (connection == null)
		{
			connection = new AdomdConnection();
		}
		connection.ConnectionString = connectionString;
		connection.SessionID = sessionId;
		connection.Open();
		RefreshInternal(databasesOnly: false);
	}

	public void Update()
	{
		Update(UpdateFlags.ThrowOnError);
	}

	private List<DatabaseUpdateResult> Update(UpdateFlags flags)
	{
		List<DatabaseUpdateResult> list = FlushRequests(flags & ~UpdateFlags.ThrowOnError);
		if ((flags & UpdateFlags.ThrowOnError) != UpdateFlags.None)
		{
			foreach (DatabaseUpdateResult item in list)
			{
				Util.CheckErrors(item);
			}
		}
		return list;
	}

	internal DatabaseUpdateResult UpdateDatabase(Database db, UpdateParameters updateParams, UpdateFlags flags)
	{
		DatabaseUpdateResult databaseUpdateResult = db.FlushRequests(updateParams, flags & ~UpdateFlags.ThrowOnError);
		if ((flags & UpdateFlags.ThrowOnError) != UpdateFlags.None)
		{
			Util.CheckErrors(databaseUpdateResult);
		}
		if (db.IsDeleted)
		{
			deletedDatabases.Remove(db);
		}
		if (databaseUpdateResult.DbResults != null && databaseUpdateResult.DbResults.Count != 0)
		{
			((MajorObject)AMOServer).Refresh(false);
		}
		return databaseUpdateResult;
	}

	internal void OnModelOperation(Database db)
	{
		if (transaction != null)
		{
			if (!DisableValidation && transaction.Database != null && transaction.Database != db)
			{
				throw new Exception("Attempt to modify more than one model in the same transaction");
			}
			transaction.Database = db;
		}
	}

	public void BeginTransaction()
	{
		Util.Verify(transaction == null, "Transaction has already been started");
		Util.Verify(!HasPendingChanges(), "There are pending changes, use Update() or Refresh(discardPendingChanges=true) first");
		AMOServer.BeginTransaction();
		transaction = new Transaction();
	}

	internal void TransactionFailed()
	{
		transaction = null;
	}

	public TurtleTransactionImpact CommitTransaction()
	{
		try
		{
			Util.Verify(transaction != null, "Transaction has not been started");
			if (transaction.Database == null)
			{
				AMOServer.CommitTransaction();
				return TurtleTransactionImpact.CreateEmpty();
			}
			Database database = transaction.Database;
			DatabaseUpdateResult result = UpdateDatabase(database, null, UpdateFlags.NoModelRefresh);
			Util.CheckErrors(result);
			XElement command = new XElement(XNS.ddl + "CommitTransaction");
			string requestText;
			ImpactDataSet impactDataSet;
			XmlaResultCollection val = RunCommand(command, null, requestImpact: true, database.Version, out requestText, out impactDataSet);
			if (val.ContainsErrors)
			{
				database.Rollback();
				Util.CheckErrors(val);
			}
			database.RefreshAfterCommit(impactDataSet, out var impact);
			return impact;
		}
		finally
		{
			transaction = null;
		}
	}

	public void RollbackTransaction()
	{
		Util.Verify(transaction != null, "Transaction has not been started");
		AMOServer.RollbackTransaction();
		Database database = transaction.Database;
		transaction = null;
		if (database != null)
		{
			database.Rollback();
		}
		else
		{
			Refresh();
		}
	}

	internal XmlaResultCollection RunCommand(XElement command, IEnumerable<IXmlaParameter> parameters, bool requestImpact, long impactSinceVersion, out string requestText, out ImpactDataSet impactDataSet)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		XmlWriter xmlWriter = ((Server)AMOServer).StartXmlaRequest((XmlaRequestType)2);
		List<XmlaProperty> list = null;
		if (requestImpact)
		{
			list = new List<XmlaProperty>();
			list.Add(new XmlaProperty
			{
				Name = "ReturnAffectedObjects",
				Value = impactSinceVersion.ToString()
			});
		}
		string commandText = command.ToString();
		requestText = commandText;
		XmlaWriter.WriteCommand(xmlWriter, delegate(XmlWriter xw)
		{
			xw.WriteRaw(commandText);
		}, parameters, list, ((Server)AMOServer).SessionID);
		if (requestImpact)
		{
			XmlaResultCollection results = default(XmlaResultCollection);
			AmoDataReader val = ((Server)AMOServer).EndXmlaRequestWithReader(ref results);
			try
			{
				if (val != null)
				{
					AmoDataAdapter val2 = new AmoDataAdapter(val);
					DataSet dataSet = new DataSet();
					((DataAdapter)(object)val2).Fill(dataSet);
					impactDataSet = new ImpactDataSet(dataSet, val.TopLevelAttributes);
					results = val.Results;
					return results;
				}
				impactDataSet = null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return results;
		}
		impactDataSet = null;
		return ((Server)AMOServer).EndXmlaRequestAndGetResults();
	}

	public void Reconnect()
	{
		Disconnect();
		ConnectAMOServer();
	}

	public void Disconnect()
	{
		bool flag = false;
		if (privateServer && server != null && ((Server)server).Connected)
		{
			((Server)server).Disconnect(true);
			flag = true;
		}
		if (connection != null && connection.State != ConnectionState.Closed)
		{
			connection.Close(privateServer && !flag);
		}
	}

	public void Dispose()
	{
		Disconnect();
		if (privateServer && server != null)
		{
			((Component)(object)server).Dispose();
		}
		if (connection != null)
		{
			((Component)(object)connection).Dispose();
		}
		connection = null;
		server = null;
	}

	internal void OnDatabaseDelete(Database db)
	{
		if (!db.IsNew)
		{
			deletedDatabases.Add(db);
		}
		db.IsDeleted = true;
	}

	private List<DatabaseUpdateResult> FlushRequests(UpdateFlags flags)
	{
		List<DatabaseUpdateResult> list = new List<DatabaseUpdateResult>();
		List<Database> list2 = new List<Database>(deletedDatabases);
		foreach (Database item3 in list2)
		{
			DatabaseUpdateResult item = item3.FlushRequests(null, flags);
			list.Add(item);
			deletedDatabases.Remove(item3);
		}
		foreach (Database database in Databases)
		{
			DatabaseUpdateResult item2 = database.FlushRequests(null, flags);
			list.Add(item2);
		}
		return list;
	}

	public void RefreshDatabases()
	{
		RefreshInternal(databasesOnly: true);
	}

	public void Refresh()
	{
		Refresh(discardPendingChanges: false);
	}

	public bool HasPendingChanges()
	{
		if (deletedDatabases.Count == 0)
		{
			return Databases.Any((Database db) => db.HasRequestsPending);
		}
		return true;
	}

	public void Refresh(bool discardPendingChanges)
	{
		if (!discardPendingChanges)
		{
			Util.Verify(!HasPendingChanges(), "There are pending changes, use Update() first or specify discardPendingChanges=true");
		}
		RefreshInternal(databasesOnly: false);
	}

	private void RefreshInternal(bool databasesOnly)
	{
		((MajorObject)AMOServer).Refresh(false);
		deletedDatabases.Clear();
		List<Database> list = new List<Database>();
		List<DatabaseInfo> list2 = DiscoverDatabases(Connection);
		foreach (DatabaseInfo item in list2)
		{
			Database database = Databases.FindById(item.ID);
			if (database != null)
			{
				if (!databasesOnly)
				{
					database.Reload(item);
				}
			}
			else
			{
				database = new Database(this, item);
			}
			list.Add(database);
		}
		foreach (Database database2 in Databases)
		{
			if (database2.IsNew)
			{
				list.Add(database2);
			}
			else if (!list.Contains(database2))
			{
				database2.DeletedOnServer();
			}
		}
		Databases = new DatabaseCollection(this, list);
	}

	internal void RefreshDatabase(Database db, bool discardPendingChanges)
	{
		if (!discardPendingChanges)
		{
			Util.Verify(!db.HasRequestsPending, "There are pending changes, use Update() first or specify discardPendingChanges=true");
		}
		DatabaseInfo databaseInfo = DiscoverDatabase(db.ID, Connection);
		if (databaseInfo == null)
		{
			Databases.Remove(db);
			db.DeletedOnServer();
		}
		else
		{
			db.Reload(databaseInfo);
		}
	}

	private string RunDiscoverXmlMetadata(AdomdConnection conn, string dbId, string objectExpansion)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AdomdRestrictionCollection val = new AdomdRestrictionCollection();
		val.Add("ObjectExpansion", (object)objectExpansion);
		if (!string.IsNullOrEmpty(dbId))
		{
			val.Add("DatabaseID", (object)dbId);
		}
		DataSet schemaDataSet = conn.GetSchemaDataSet("DISCOVER_XML_METADATA", val);
		DataTable dataTable = schemaDataSet.Tables[0];
		if (dataTable.Rows.Count == 1)
		{
			DataRow dataRow = dataTable.Rows[0];
			return (string)dataRow["METADATA"];
		}
		return null;
	}

	private List<DatabaseInfo> DiscoverDatabases(AdomdConnection conn)
	{
		List<DatabaseInfo> list = new List<DatabaseInfo>();
		string text = RunDiscoverXmlMetadata(conn, null, "ExpandObject");
		Util.Verify(text != null);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("ddl", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlNamespaceManager.AddNamespace("ddl200_200", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200");
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("descendant::ddl:Database", xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			string innerText = item.SelectSingleNode("ddl:ID", xmlNamespaceManager).InnerText;
			DatabaseInfo databaseInfo = DiscoverDatabase(innerText, conn);
			if (databaseInfo != null)
			{
				list.Add(databaseInfo);
			}
		}
		return list;
	}

	private DatabaseInfo DiscoverDatabase(string dbId, AdomdConnection conn)
	{
		string text = RunDiscoverXmlMetadata(conn, dbId, "ObjectProperties");
		if (text == null)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("ddl", "http://schemas.microsoft.com/analysisservices/2003/engine");
		xmlNamespaceManager.AddNamespace("ddl200_200", "http://schemas.microsoft.com/analysisservices/2010/engine/200/200");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("descendant::ddl:Database", xmlNamespaceManager);
		DatabaseInfo databaseInfo = new DatabaseInfo();
		databaseInfo.ID = dbId;
		DatabaseInfo databaseInfo2 = databaseInfo;
		databaseInfo2.Name = xmlNode.SelectSingleNode("ddl:Name", xmlNamespaceManager).InnerText;
		databaseInfo2.Description = xmlNode.SelectSingleNode("ddl:Description", xmlNamespaceManager).InnerText;
		string innerText = xmlNode.SelectSingleNode("ddl200_200:StorageEngineUsed", xmlNamespaceManager).InnerText;
		databaseInfo2.IsTM = innerText.Equals("TabularMetadata", StringComparison.OrdinalIgnoreCase);
		return databaseInfo2;
	}
}
