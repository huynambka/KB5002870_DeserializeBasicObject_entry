using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPStoredProcedureVerifier
{
	private const string strCREATE = "CREATE";

	private SqlSession m_sqlSession;

	private SPLog m_log;

	private string m_sqlFile;

	private IXPathNavigable m_sqlXPathNavigable;

	private int m_sqlTimeOut;

	private StreamReader m_sqlStreamReader;

	private bool m_refreshTriggerAndView;

	private Dictionary<string, Tuple<DatabaseObjectType, string>> m_dictDatabaseObjects;

	private Dictionary<string, Tuple<DatabaseObjectType, string>> m_dictObjects;

	private Dictionary<string, string> m_dictRoles;

	private byte[] m_SqlFileHash;

	private string m_schemaName;

	private string[] m_nonModifiableFunctions;

	internal static string[] DefaultNonModifiableFunctions = new string[9] { "fn_RbsReference", "fn_RbsStoreFromId", "fn_RbsStoreFromName", "fn_RbsGetBlobId", "fn_RbsBlobDetails_RbsId", "fn_RbsBlobDetails_CollectionId", "fn_RbsBlobDetails_StorePoolBlob", "fn_RbsPools", "fn_RbsGetCollectionId" };

	private SPDatabaseObjectPermissionManager m_permissionManager;

	private string m_schemaNameDot;

	private SqlSession SqlSession => m_sqlSession;

	private SPLog Log => m_log;

	private string SqlFile => m_sqlFile;

	private int SqlTimeOut => m_sqlTimeOut;

	private StreamReader SqlStreamReader => m_sqlStreamReader;

	private bool RefreshTriggerAndView => m_refreshTriggerAndView;

	private string SchemaName => m_schemaName;

	private string[] NonModifiableFunctions => m_nonModifiableFunctions;

	internal byte[] SqlFileHash
	{
		get
		{
			ParseSQLFile();
			Log.VerboseTag(3465751u, string.Format(CultureInfo.InvariantCulture, "SqlFileHash is null ? [{0}]", new object[1] { m_SqlFileHash == null }));
			return m_SqlFileHash;
		}
	}

	private string SchemaNameDot
	{
		get
		{
			if (m_schemaNameDot == null)
			{
				m_schemaNameDot = m_schemaName + ".";
			}
			return m_schemaNameDot;
		}
	}

	private SqlSession CopySqlSessionIfNecessary(SqlSession session, int sqlTimeOut)
	{
		if (sqlTimeOut > 0 && (session.MinimumCommandTimeout == 0 || session.MinimumCommandTimeout > sqlTimeOut))
		{
			session = new SqlSession(session);
			session.MinimumCommandTimeout = sqlTimeOut;
		}
		return session;
	}

	internal SPStoredProcedureVerifier(SqlSession sqlSession, SPLog log, IXPathNavigable sqlXPathNavigable, int sqlTimeOut, bool refreshTriggerAndView, string schemaName, string[] nonModifiableFunctions)
	{
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		if (sqlXPathNavigable == null)
		{
			throw new ArgumentNullException("sqlXPathNavigable");
		}
		m_sqlSession = CopySqlSessionIfNecessary(sqlSession, sqlTimeOut);
		m_log = log;
		m_sqlXPathNavigable = sqlXPathNavigable;
		m_sqlTimeOut = sqlTimeOut;
		m_refreshTriggerAndView = refreshTriggerAndView;
		m_schemaName = schemaName;
		m_nonModifiableFunctions = ((nonModifiableFunctions == null) ? DefaultNonModifiableFunctions : nonModifiableFunctions);
	}

	internal SPStoredProcedureVerifier(SqlSession sqlSession, SPLog log, string sqlFile, int sqlTimeOut, bool refreshTriggerAndView, string schemaName, string[] nonModifiableFunctions)
	{
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		if (string.IsNullOrEmpty(sqlFile))
		{
			throw new ArgumentNullException("sqlFile");
		}
		m_sqlSession = CopySqlSessionIfNecessary(sqlSession, sqlTimeOut);
		m_log = log;
		m_sqlFile = sqlFile;
		m_sqlTimeOut = sqlTimeOut;
		m_refreshTriggerAndView = refreshTriggerAndView;
		m_schemaName = schemaName;
		m_nonModifiableFunctions = ((nonModifiableFunctions == null) ? DefaultNonModifiableFunctions : nonModifiableFunctions);
	}

	public SPStoredProcedureVerifier(SPDatabaseSequence database, SPLog log, StreamReader sqlStreamReader, int sqlTimeOut, bool refreshTriggerAndView)
		: this(database, log, sqlStreamReader, sqlTimeOut, refreshTriggerAndView, "dbo", DefaultNonModifiableFunctions)
	{
	}

	internal SPStoredProcedureVerifier(SPDatabaseSequence database, SPLog log, StreamReader sqlStreamReader, int sqlTimeOut, bool refreshTriggerAndView, string schemaName, string[] nonModifiableFunctions)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		m_sqlSession = database.SqlSession;
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		m_log = log;
		if (sqlStreamReader == null)
		{
			throw new ArgumentNullException("sqlStreamReader");
		}
		m_sqlStreamReader = sqlStreamReader;
		if (sqlTimeOut < 0)
		{
			throw new ArgumentOutOfRangeException("sqlTimeOut");
		}
		m_sqlTimeOut = sqlTimeOut;
		m_refreshTriggerAndView = refreshTriggerAndView;
		m_schemaName = schemaName;
		m_nonModifiableFunctions = ((nonModifiableFunctions == null) ? DefaultNonModifiableFunctions : nonModifiableFunctions);
	}

	public void SetPermissionManager(SPDatabaseObjectPermissionManager manager)
	{
		m_permissionManager = manager;
	}

	public void RefreshAll()
	{
		RefreshAll(createDBRoles: true);
	}

	public void RefreshAll(bool createDBRoles)
	{
		ParseSQLFile();
		InitAllUserDefinedModules();
		bool flag = false;
		using (TransactionalSqlSession transactionalSqlSession = TransactionalSqlSession.GetSession(SqlSession, allowCommit: true, null, IsolationLevel.ReadCommitted))
		{
			try
			{
				foreach (KeyValuePair<string, Tuple<DatabaseObjectType, string>> dictObject in m_dictObjects)
				{
					if (!VerifyUserDefinedDatabaseObject(dictObject.Key, dictObject.Value, out var bExists, out var bCanChange) && bCanChange)
					{
						if (bExists)
						{
							AlterUserDefinedDatabaseFunction(transactionalSqlSession, dictObject.Key, dictObject.Value);
						}
						else
						{
							CreateUserDefinedDatabaseFunction(transactionalSqlSession, dictObject.Key, dictObject.Value);
						}
					}
				}
				if (createDBRoles)
				{
					foreach (KeyValuePair<string, string> dictRole in m_dictRoles)
					{
						CreateUserDefinedDatabaseFunction(transactionalSqlSession, dictRole.Key, new Tuple<DatabaseObjectType, string>(DatabaseObjectType.Role, dictRole.Value));
					}
				}
				RemoveObsoleteProcedureOrFunction(transactionalSqlSession);
				transactionalSqlSession.Commit();
				flag = true;
			}
			catch
			{
				if (!flag)
				{
					transactionalSqlSession.Rollback();
				}
				throw;
			}
		}
		m_dictDatabaseObjects = null;
	}

	public bool RetrieveIncorrectlyModifiedStoredProcedures()
	{
		ParseSQLFile();
		InitAllUserDefinedModules();
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		foreach (KeyValuePair<string, Tuple<DatabaseObjectType, string>> dictObject in m_dictObjects)
		{
			if (!VerifyUserDefinedDatabaseObject(dictObject.Key, dictObject.Value, out var bExists, out var _))
			{
				list.Add(new Tuple<string, bool>(dictObject.Key, bExists));
			}
		}
		bool result = false;
		if (list.Count > 0)
		{
			Log.ErrorTag(2459160u, string.Format(CultureInfo.InvariantCulture, "Number of user defined objects dropped incorrectly = '{0}'", new object[1] { list.Count }));
			foreach (Tuple<string, bool> item in list)
			{
				Log.ErrorTag(2459161u, string.Format(CultureInfo.InvariantCulture, "User Defined Object [{0}] {1}", new object[2]
				{
					item.Item1,
					item.Item2 ? "Modified" : "Not Exist"
				}));
			}
			result = true;
		}
		return result;
	}

	private bool VerifyUserDefinedDatabaseObject(string name, Tuple<DatabaseObjectType, string> userDefinedObject, out bool bExists, out bool bCanChange)
	{
		bCanChange = true;
		bExists = false;
		Log.VerboseTag(2459203u, string.Format(CultureInfo.InvariantCulture, "Comparing the definition for [{0}] from script against the database.", new object[1] { name }));
		Tuple<DatabaseObjectType, string> value = null;
		bExists = m_dictDatabaseObjects.TryGetValue(name, out value);
		if (bExists)
		{
			if (value.Item2 == null)
			{
				Log.DebugTag(2459204u, string.Format(CultureInfo.InvariantCulture, "Can't verify stored procedure or function [{0}] because it is compressed or encrypted in the database", new object[1] { name }));
				bCanChange = false;
			}
			if (value.Item1 != userDefinedObject.Item1)
			{
				Log.ErrorTag(3465752u, string.Format(CultureInfo.InvariantCulture, "object {0} type is {1} in database, but changed to {2} in SQL file", new object[3] { name, value.Item1, userDefinedObject.Item1 }));
				bCanChange = false;
			}
		}
		if (!bExists)
		{
			Log.DebugTag(2459205u, string.Format(CultureInfo.InvariantCulture, "The definition for [{0}] does not exist in the database.", new object[1] { name }));
			return false;
		}
		if (!IsNonModifyableFunction(name) && (value == null || !userDefinedObject.Item2.Equals(value.Item2, StringComparison.Ordinal)))
		{
			Log.DebugTag(2459206u, string.Format(CultureInfo.InvariantCulture, "The definition for [{0}] from the database does not match the one in [{1}].", new object[2]
			{
				name,
				(SqlFile == null) ? "Stream reader" : SqlFile
			}));
			Log.DebugTag(3524759u, string.Format(CultureInfo.InvariantCulture, "Definition in database: {0}", new object[1] { value.Item2 }));
			Log.DebugTag(3524760u, string.Format(CultureInfo.InvariantCulture, "Definition in sqlFile: {0}", new object[1] { userDefinedObject.Item2 }));
			return false;
		}
		return true;
	}

	private void AlterUserDefinedDatabaseFunction(SqlSession session, string name, Tuple<DatabaseObjectType, string> databaseObject)
	{
		string item = databaseObject.Item2;
		int num = item.IndexOf("CREATE", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			Log.ErrorTag(2459207u, string.Format(CultureInfo.InvariantCulture, "SQL code for [{0}] does not contain CREATE. Check the upgrade SQL file [{1}].", new object[2]
			{
				name,
				(SqlFile == null) ? "Stream reader" : SqlFile
			}));
			return;
		}
		item = item.Remove(num, 6);
		item = item.Insert(num, "ALTER");
		Log.DebugTag(2459208u, string.Format(CultureInfo.InvariantCulture, "Altering stored procedure or function [{0}].", new object[1] { name }));
		using SqlCommand sqlCommand = new SqlCommand(item);
		sqlCommand.CommandTimeout = SqlTimeOut;
		try
		{
			session.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 207 || ex.Number == 4413)
			{
				Log.ErrorTag(2459209u, string.Format(CultureInfo.InvariantCulture, "Error when altering [{0}]: {1}. ErrorCode [{2}]", new object[3] { name, ex.Message, ex.Number }));
			}
			throw;
		}
	}

	private void CreateUserDefinedDatabaseFunction(SqlSession session, string name, Tuple<DatabaseObjectType, string> databaseObject)
	{
		DatabaseObjectType item = databaseObject.Item1;
		string item2 = databaseObject.Item2;
		Log.DebugTag(2459210u, string.Format(CultureInfo.InvariantCulture, "Creating stored procedure or function [{0}].", new object[1] { name }));
		using (SqlCommand sqlCommand = new SqlCommand(item2))
		{
			sqlCommand.CommandTimeout = SqlTimeOut;
			try
			{
				session.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				if (ex.Number == 207 || ex.Number == 4413)
				{
					Log.ErrorTag(2459211u, string.Format(CultureInfo.InvariantCulture, "Error when creating [{0}]: {1}. ErrorCode [{2}]", new object[3] { name, ex.Message, ex.Number }));
				}
				throw;
			}
		}
		if (m_permissionManager == null)
		{
			return;
		}
		string grantPermissionScript = m_permissionManager.GetGrantPermissionScript(name, item, SchemaName);
		if (!string.IsNullOrEmpty(grantPermissionScript))
		{
			Log.DebugTag(3465753u, string.Format(CultureInfo.InvariantCulture, "Granting permission to database object [{0}].", new object[1] { name }));
			using SqlCommand sqlCommand2 = new SqlCommand(grantPermissionScript);
			sqlCommand2.CommandTimeout = SqlTimeOut;
			session.ExecuteNonQuery(sqlCommand2);
		}
	}

	private void RemoveObsoleteProcedureOrFunction(SqlSession session)
	{
		InitAllUserDefinedModules();
		List<Tuple<DatabaseObjectType, string>> list = new List<Tuple<DatabaseObjectType, string>>();
		foreach (KeyValuePair<string, Tuple<DatabaseObjectType, string>> dictDatabaseObject in m_dictDatabaseObjects)
		{
			string key = dictDatabaseObject.Key;
			if (!key.StartsWith("rbs_", StringComparison.OrdinalIgnoreCase) && (DatabaseObjectType.Function == dictDatabaseObject.Value.Item1 || DatabaseObjectType.Procedure == dictDatabaseObject.Value.Item1) && !m_dictObjects.ContainsKey(key))
			{
				Log.DebugTag(2459169u, string.Format(CultureInfo.InvariantCulture, "Object [{0}] is obsolete and will be dropped.", new object[1] { key }));
				list.Add(new Tuple<DatabaseObjectType, string>(dictDatabaseObject.Value.Item1, key));
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Tuple<DatabaseObjectType, string> item in list)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "DROP {0} [{1}].[{2}];", new object[3]
			{
				(DatabaseObjectType.Procedure == item.Item1) ? "PROCEDURE" : "FUNCTION",
				SchemaName,
				item.Item2
			}));
		}
		if (stringBuilder.Length <= 0)
		{
			return;
		}
		string text = stringBuilder.ToString();
		Log.DebugTag(2459171u, string.Format(CultureInfo.InvariantCulture, "Dropping obsolete stored procedure and functions."));
		Log.VerboseTag(3465754u, string.Format(CultureInfo.InvariantCulture, text));
		using SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandTimeout = SqlTimeOut;
		try
		{
			session.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			Log.ErrorTag(2459200u, string.Format(CultureInfo.InvariantCulture, "Exception happened when dropping obsolete stored procedure and functions: {0}", new object[1] { ex }));
		}
	}

	private bool IsNonModifyableFunction(string name)
	{
		StringComparer ordinal = StringComparer.Ordinal;
		string[] nonModifiableFunctions = NonModifiableFunctions;
		foreach (string x in nonModifiableFunctions)
		{
			if (ordinal.Equals(x, name))
			{
				return true;
			}
		}
		return false;
	}

	private void InitAllUserDefinedModules()
	{
		if (m_dictDatabaseObjects != null)
		{
			Log.DebugTag(3465755u, string.Format(CultureInfo.InvariantCulture, "UserDefinedModules already parsed. Found {0} objects.", new object[1] { m_dictDatabaseObjects.Count }));
			return;
		}
		m_dictDatabaseObjects = new Dictionary<string, Tuple<DatabaseObjectType, string>>(StringComparer.OrdinalIgnoreCase);
		string format = (RefreshTriggerAndView ? "SELECT\r\n                    SO.name,\r\n                    SO.type,\r\n                    SM.definition\r\n                FROM\r\n                    sys.sql_modules SM\r\n                JOIN\r\n                    sys.objects SO\r\n                ON\r\n                    SM.object_id = SO.object_id\r\n                WHERE\r\n                    SCHEMA_NAME(SO.schema_id) = '{0}' AND                \r\n                    (SO.type = 'IF' OR \r\n                     SO.type = 'FN' OR\r\n                     SO.type = 'TF' OR\r\n                     SO.type = 'P' OR\r\n                     SO.type = 'TR' OR \r\n                     SO.type = 'V' )" : "SELECT\r\n                    SO.name,\r\n                    SO.type,\r\n                    SM.definition\r\n                FROM\r\n                    sys.sql_modules SM\r\n                JOIN\r\n                    sys.objects SO\r\n                ON\r\n                    SM.object_id = SO.object_id\r\n                WHERE\r\n                    SCHEMA_NAME(SO.schema_id) = '{0}' AND                \r\n                    (SO.type = 'IF' OR \r\n                     SO.type = 'FN' OR\r\n                     SO.type = 'TF' OR\r\n                     SO.type = 'P' )");
		Log.DebugTag(2459201u, string.Format(CultureInfo.InvariantCulture, "Retrieving the definition for user-defined modules from the database."));
		using SqlCommand sqlCommand = new SqlCommand(string.Format(format, SchemaName.ToUpper(CultureInfo.InvariantCulture)));
		sqlCommand.CommandTimeout = SqlTimeOut;
		using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(0);
			string text2 = sqlDataReader.GetString(1).TrimEnd();
			DatabaseObjectType databaseObjectType = ParseDatabaseObjectType(text2);
			string text3 = null;
			if (DatabaseObjectType.Other == databaseObjectType)
			{
				Log.ErrorTag(3465756u, string.Format(CultureInfo.InvariantCulture, "Unexpected DatabaseObjecType = '{0}'", new object[1] { text2 }));
				continue;
			}
			if (!sqlDataReader.IsDBNull(2))
			{
				text3 = sqlDataReader.GetString(2);
				text3 = NormalizeSQLObjectDefinition(text3);
			}
			if (text3 == null)
			{
				Log.DebugTag(2459202u, string.Format(CultureInfo.InvariantCulture, "Can't verify stored procedure or function [{0}] because it is compressed or encrypted in the database", new object[1] { text }));
			}
			Tuple<DatabaseObjectType, string> value = new Tuple<DatabaseObjectType, string>(databaseObjectType, text3);
			m_dictDatabaseObjects[text] = value;
		}
	}

	private void ParseSQLXml()
	{
		XPathNavigator xPathNavigator = m_sqlXPathNavigable.CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/sql");
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("sp:DataObjects/sp:DataObject", xmlNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			string attribute = current.GetAttribute("Type", "");
			DatabaseObjectType databaseObjectType = DatabaseObjectType.Other;
			if ("StoredProcedure" == attribute)
			{
				databaseObjectType = DatabaseObjectType.Procedure;
			}
			else if ("Function" == attribute)
			{
				databaseObjectType = DatabaseObjectType.Function;
			}
			else if ("Trigger" == attribute)
			{
				databaseObjectType = DatabaseObjectType.Trigger;
			}
			else
			{
				if (!("View" == attribute))
				{
					continue;
				}
				databaseObjectType = DatabaseObjectType.View;
			}
			string attribute2 = current.GetAttribute("Name", "");
			if (!attribute2.StartsWith(SchemaNameDot, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "name must start with an allowed schema name: {0}", new object[1] { attribute2 }));
			}
			attribute2 = attribute2.Substring(SchemaNameDot.Length);
			if (!current.MoveToFollowing("SQL", "http://schemas.microsoft.com/sharepoint/sql"))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Cannot find SQL node for {0}", new object[1] { attribute2 }));
			}
			string value = current.Value;
			value = NormalizeSQLObjectDefinition(value);
			Tuple<DatabaseObjectType, string> value2 = new Tuple<DatabaseObjectType, string>(databaseObjectType, value);
			m_dictObjects.Add(attribute2, value2);
		}
		using HashAlgorithm hashAlgorithm = new SHA256Managed();
		byte[] bytes = Encoding.UTF8.GetBytes(xPathNavigator.OuterXml);
		m_SqlFileHash = hashAlgorithm.ComputeHash(bytes);
	}

	private void ParseSQLFile()
	{
		if (m_dictObjects != null)
		{
			Log.DebugTag(3465757u, string.Format(CultureInfo.InvariantCulture, "SQLFile already parsed. Found {0} objects.", new object[1] { m_dictObjects.Count }));
			return;
		}
		m_dictObjects = new Dictionary<string, Tuple<DatabaseObjectType, string>>(StringComparer.OrdinalIgnoreCase);
		m_dictRoles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (m_sqlXPathNavigable != null)
		{
			ParseSQLXml();
			return;
		}
		FileInfo fileInfo = null;
		StreamReader streamReader = null;
		try
		{
			if (SqlFile != null)
			{
				fileInfo = new FileInfo(SqlFile);
				streamReader = new StreamReader(fileInfo.OpenRead());
			}
			else
			{
				streamReader = SqlStreamReader;
			}
			StringBuilder stringBuilder = null;
			char[] separator = new char[4] { ' ', ']', '[', '.' };
			Log.DebugTag(2459212u, string.Format(CultureInfo.InvariantCulture, "Parsing stored procedures and functions from [{0}].", new object[1] { (SqlFile == null) ? "Stream reader" : SqlFile }));
			string text = null;
			DatabaseObjectType databaseObjectType = DatabaseObjectType.Other;
			using MemoryStream memoryStream = new MemoryStream();
			using StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.Unicode);
			while (true)
			{
				string text2 = streamReader.ReadLine();
				if (!string.IsNullOrEmpty(text2))
				{
					text2 = ((!SqlSession.IsSqlAzure) ? SqlSession.StripSqlLocalNonCompliantText(text2) : SqlSession.StripSqlAzureNonCompliantText(text2));
				}
				streamWriter.WriteLine(text2);
				if (text2 == null)
				{
					break;
				}
				if (text != null)
				{
					if (text2.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
					{
						if (DatabaseObjectType.Role == databaseObjectType)
						{
							m_dictRoles[text] = stringBuilder.ToString();
							Log.VerboseTag(3465758u, string.Format(CultureInfo.InvariantCulture, "Parsed role [{0}] from script.", new object[1] { text }));
						}
						else
						{
							Tuple<DatabaseObjectType, string> value = new Tuple<DatabaseObjectType, string>(databaseObjectType, stringBuilder.ToString().Trim());
							m_dictObjects[text] = value;
							Log.VerboseTag(3465759u, string.Format(CultureInfo.InvariantCulture, "Parsed object [{0}] with type [{1}] from script.", new object[2] { text, databaseObjectType }));
						}
						text = null;
						databaseObjectType = DatabaseObjectType.Other;
					}
					else
					{
						stringBuilder.AppendLine(text2);
					}
					continue;
				}
				string[] array = text2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				if (array == null || array.Length < 3)
				{
					continue;
				}
				if (array[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && (array[1].Equals("PROCEDURE", StringComparison.OrdinalIgnoreCase) || array[1].Equals("PROC", StringComparison.OrdinalIgnoreCase)))
				{
					if (array[2].Equals(SchemaName, StringComparison.OrdinalIgnoreCase))
					{
						databaseObjectType = DatabaseObjectType.Procedure;
						text = NormalizeSQLFileObjectName(array[3]);
						stringBuilder = new StringBuilder(NormalizeSQLFileObjectFirstLine(text2));
						stringBuilder.AppendLine();
					}
					else
					{
						Log.ErrorTag(2459213u, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[2] { SchemaName, text2 }));
					}
				}
				else if (array[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && (array[1].Equals("FUNCTION", StringComparison.OrdinalIgnoreCase) || array[1].Equals("FUNC", StringComparison.OrdinalIgnoreCase)))
				{
					if (array[2].Equals(SchemaName, StringComparison.OrdinalIgnoreCase))
					{
						databaseObjectType = DatabaseObjectType.Function;
						text = NormalizeSQLFileObjectName(array[3]);
						stringBuilder = new StringBuilder(NormalizeSQLFileObjectFirstLine(text2));
						stringBuilder.AppendLine();
					}
					else
					{
						Log.ErrorTag(3465760u, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[2] { SchemaName, text2 }));
					}
				}
				else if (array[0].Equals("--FixO15:3174405", StringComparison.OrdinalIgnoreCase) && array[1].Equals("create", StringComparison.OrdinalIgnoreCase) && array[2].Equals("role", StringComparison.OrdinalIgnoreCase))
				{
					databaseObjectType = DatabaseObjectType.Role;
					text = array[3];
					stringBuilder = new StringBuilder();
				}
				else
				{
					if (!RefreshTriggerAndView)
					{
						continue;
					}
					if (array[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && array[1].Equals("TRIGGER", StringComparison.OrdinalIgnoreCase))
					{
						if (array[2].Equals(SchemaName, StringComparison.OrdinalIgnoreCase))
						{
							databaseObjectType = DatabaseObjectType.Trigger;
							text = NormalizeSQLFileObjectName(array[3]);
							stringBuilder = new StringBuilder(NormalizeSQLFileObjectFirstLine(text2));
							stringBuilder.AppendLine();
						}
						else
						{
							Log.ErrorTag(2459215u, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[2] { SchemaName, text2 }));
						}
					}
					else if (array[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && array[1].Equals("VIEW", StringComparison.OrdinalIgnoreCase))
					{
						if (array[2].Equals(SchemaName, StringComparison.OrdinalIgnoreCase))
						{
							databaseObjectType = DatabaseObjectType.View;
							text = NormalizeSQLFileObjectName(array[3]);
							stringBuilder = new StringBuilder(NormalizeSQLFileObjectFirstLine(text2));
							stringBuilder.AppendLine();
						}
						else
						{
							Log.ErrorTag(2459216u, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[2] { SchemaName, text2 }));
						}
					}
				}
			}
			memoryStream.Seek(0L, SeekOrigin.Begin);
			using HashAlgorithm hashAlgorithm = new SHA256Managed();
			m_SqlFileHash = hashAlgorithm.ComputeHash(memoryStream);
		}
		finally
		{
			streamReader?.Dispose();
		}
		Log.DebugTag(2459217u, string.Format(CultureInfo.InvariantCulture, "Found {0} objects.", new object[1] { m_dictObjects.Count }));
	}

	private static DatabaseObjectType ParseDatabaseObjectType(string type)
	{
		if (string.Compare(type, "IF", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(type, "FN", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(type, "TF", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return DatabaseObjectType.Function;
		}
		if (string.Compare(type, "P", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return DatabaseObjectType.Procedure;
		}
		if (string.Compare(type, "V", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return DatabaseObjectType.View;
		}
		if (string.Compare(type, "TR", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return DatabaseObjectType.Trigger;
		}
		return DatabaseObjectType.Other;
	}

	private static string NormalizeSQLFileObjectName(string name)
	{
		if (name.IndexOf('(') >= 0)
		{
			name = name.Remove(name.IndexOf('('));
		}
		return name;
	}

	private string NormalizeSQLFileObjectFirstLine(string sLine)
	{
		sLine = sLine.Trim();
		if (!sLine.StartsWith("CREATE", StringComparison.OrdinalIgnoreCase))
		{
			Log.ErrorTag(3524761u, string.Format(CultureInfo.InvariantCulture, "FirstLine should start with 'CREATE': {0}", new object[1] { sLine }));
			throw new ArgumentOutOfRangeException("sLine");
		}
		if (!sLine.StartsWith("CREATE", StringComparison.Ordinal))
		{
			sLine = "CREATE" + sLine.Substring("CREATE".Length);
		}
		sLine = sLine.Replace("[", string.Empty);
		sLine = sLine.Replace("]", string.Empty);
		return sLine;
	}

	private string NormalizeSQLObjectDefinition(string definition)
	{
		Log.VerboseTag(3524762u, string.Format(CultureInfo.InvariantCulture, "NormalizeSQLObjectDefinition: {0}", new object[1] { definition }));
		if (definition.StartsWith("/* QH:"))
		{
			int num = definition.IndexOf(":QH */");
			if (num >= 0)
			{
				num += ":QH */".Length;
				definition = definition.Substring(num).TrimStart();
			}
		}
		int num2 = 0;
		int num3 = -1;
		bool flag;
		bool flag2;
		bool flag3;
		do
		{
			num2 = num3 + 1;
			num3 = definition.IndexOf("\n", num2, StringComparison.Ordinal);
			flag = definition.IndexOf("--", num2, StringComparison.Ordinal) == num2;
			flag2 = num3 == num2;
			flag3 = num3 >= num2;
			if (num3 > num2)
			{
				string value = definition.Substring(num2, num3 - num2);
				if (string.IsNullOrWhiteSpace(value))
				{
					flag2 = true;
				}
			}
		}
		while ((flag && flag3) || flag2);
		if (num2 > 0)
		{
			definition = definition.Substring(num2);
			if (num3 > 0)
			{
				num3 -= num2;
			}
		}
		if (num3 > 0)
		{
			string sLine = definition.Substring(0, num3);
			sLine = NormalizeSQLFileObjectFirstLine(sLine);
			definition = sLine + "\r\n" + definition.Substring(num3 + 1).TrimEnd();
		}
		else
		{
			definition = definition.Trim();
		}
		if (!definition.StartsWith("CREATE", StringComparison.OrdinalIgnoreCase))
		{
			Log.WarningTag(3524763u, string.Format(CultureInfo.InvariantCulture, "database object definition should start with 'CREATE': {0}", new object[1] { definition }));
		}
		return definition;
	}
}
