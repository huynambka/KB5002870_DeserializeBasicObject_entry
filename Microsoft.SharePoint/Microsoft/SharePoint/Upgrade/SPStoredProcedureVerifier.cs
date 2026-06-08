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

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030A2 RID: 12450
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPStoredProcedureVerifier
	{
		// Token: 0x0601E214 RID: 123412 RVA: 0x00A6A7FB File Offset: 0x00A689FB
		private SqlSession CopySqlSessionIfNecessary(SqlSession session, int sqlTimeOut)
		{
			if (sqlTimeOut > 0 && (session.MinimumCommandTimeout == 0 || session.MinimumCommandTimeout > sqlTimeOut))
			{
				session = new SqlSession(session);
				session.MinimumCommandTimeout = sqlTimeOut;
			}
			return session;
		}

		// Token: 0x0601E215 RID: 123413 RVA: 0x00A6A824 File Offset: 0x00A68A24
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
			this.m_sqlSession = this.CopySqlSessionIfNecessary(sqlSession, sqlTimeOut);
			this.m_log = log;
			this.m_sqlXPathNavigable = sqlXPathNavigable;
			this.m_sqlTimeOut = sqlTimeOut;
			this.m_refreshTriggerAndView = refreshTriggerAndView;
			this.m_schemaName = schemaName;
			this.m_nonModifiableFunctions = ((nonModifiableFunctions == null) ? SPStoredProcedureVerifier.DefaultNonModifiableFunctions : nonModifiableFunctions);
		}

		// Token: 0x0601E216 RID: 123414 RVA: 0x00A6A89C File Offset: 0x00A68A9C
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
			this.m_sqlSession = this.CopySqlSessionIfNecessary(sqlSession, sqlTimeOut);
			this.m_log = log;
			this.m_sqlFile = sqlFile;
			this.m_sqlTimeOut = sqlTimeOut;
			this.m_refreshTriggerAndView = refreshTriggerAndView;
			this.m_schemaName = schemaName;
			this.m_nonModifiableFunctions = ((nonModifiableFunctions == null) ? SPStoredProcedureVerifier.DefaultNonModifiableFunctions : nonModifiableFunctions);
		}

		// Token: 0x0601E217 RID: 123415 RVA: 0x00A6A918 File Offset: 0x00A68B18
		public SPStoredProcedureVerifier(SPDatabaseSequence database, SPLog log, StreamReader sqlStreamReader, int sqlTimeOut, bool refreshTriggerAndView)
			: this(database, log, sqlStreamReader, sqlTimeOut, refreshTriggerAndView, "dbo", SPStoredProcedureVerifier.DefaultNonModifiableFunctions)
		{
		}

		// Token: 0x0601E218 RID: 123416 RVA: 0x00A6A934 File Offset: 0x00A68B34
		internal SPStoredProcedureVerifier(SPDatabaseSequence database, SPLog log, StreamReader sqlStreamReader, int sqlTimeOut, bool refreshTriggerAndView, string schemaName, string[] nonModifiableFunctions)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			this.m_sqlSession = database.SqlSession;
			if (log == null)
			{
				throw new ArgumentNullException("log");
			}
			this.m_log = log;
			if (sqlStreamReader == null)
			{
				throw new ArgumentNullException("sqlStreamReader");
			}
			this.m_sqlStreamReader = sqlStreamReader;
			if (sqlTimeOut < 0)
			{
				throw new ArgumentOutOfRangeException("sqlTimeOut");
			}
			this.m_sqlTimeOut = sqlTimeOut;
			this.m_refreshTriggerAndView = refreshTriggerAndView;
			this.m_schemaName = schemaName;
			this.m_nonModifiableFunctions = ((nonModifiableFunctions == null) ? SPStoredProcedureVerifier.DefaultNonModifiableFunctions : nonModifiableFunctions);
		}

		// Token: 0x17009AD6 RID: 39638
		// (get) Token: 0x0601E219 RID: 123417 RVA: 0x00A6A9C6 File Offset: 0x00A68BC6
		private SqlSession SqlSession
		{
			get
			{
				return this.m_sqlSession;
			}
		}

		// Token: 0x17009AD7 RID: 39639
		// (get) Token: 0x0601E21A RID: 123418 RVA: 0x00A6A9CE File Offset: 0x00A68BCE
		private SPLog Log
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x17009AD8 RID: 39640
		// (get) Token: 0x0601E21B RID: 123419 RVA: 0x00A6A9D6 File Offset: 0x00A68BD6
		private string SqlFile
		{
			get
			{
				return this.m_sqlFile;
			}
		}

		// Token: 0x17009AD9 RID: 39641
		// (get) Token: 0x0601E21C RID: 123420 RVA: 0x00A6A9DE File Offset: 0x00A68BDE
		private int SqlTimeOut
		{
			get
			{
				return this.m_sqlTimeOut;
			}
		}

		// Token: 0x17009ADA RID: 39642
		// (get) Token: 0x0601E21D RID: 123421 RVA: 0x00A6A9E6 File Offset: 0x00A68BE6
		private StreamReader SqlStreamReader
		{
			get
			{
				return this.m_sqlStreamReader;
			}
		}

		// Token: 0x17009ADB RID: 39643
		// (get) Token: 0x0601E21E RID: 123422 RVA: 0x00A6A9EE File Offset: 0x00A68BEE
		private bool RefreshTriggerAndView
		{
			get
			{
				return this.m_refreshTriggerAndView;
			}
		}

		// Token: 0x17009ADC RID: 39644
		// (get) Token: 0x0601E21F RID: 123423 RVA: 0x00A6A9F6 File Offset: 0x00A68BF6
		private string SchemaName
		{
			get
			{
				return this.m_schemaName;
			}
		}

		// Token: 0x17009ADD RID: 39645
		// (get) Token: 0x0601E220 RID: 123424 RVA: 0x00A6A9FE File Offset: 0x00A68BFE
		private string[] NonModifiableFunctions
		{
			get
			{
				return this.m_nonModifiableFunctions;
			}
		}

		// Token: 0x17009ADE RID: 39646
		// (get) Token: 0x0601E221 RID: 123425 RVA: 0x00A6AA08 File Offset: 0x00A68C08
		internal byte[] SqlFileHash
		{
			get
			{
				this.ParseSQLFile();
				this.Log.VerboseTag(3465751U, string.Format(CultureInfo.InvariantCulture, "SqlFileHash is null ? [{0}]", new object[] { this.m_SqlFileHash == null }));
				return this.m_SqlFileHash;
			}
		}

		// Token: 0x0601E222 RID: 123426 RVA: 0x00A6AA59 File Offset: 0x00A68C59
		public void SetPermissionManager(SPDatabaseObjectPermissionManager manager)
		{
			this.m_permissionManager = manager;
		}

		// Token: 0x0601E223 RID: 123427 RVA: 0x00A6AA62 File Offset: 0x00A68C62
		public void RefreshAll()
		{
			this.RefreshAll(true);
		}

		// Token: 0x0601E224 RID: 123428 RVA: 0x00A6AA6C File Offset: 0x00A68C6C
		public void RefreshAll(bool createDBRoles)
		{
			this.ParseSQLFile();
			this.InitAllUserDefinedModules();
			bool flag = false;
			using (TransactionalSqlSession session = TransactionalSqlSession.GetSession(this.SqlSession, true, null, IsolationLevel.ReadCommitted))
			{
				try
				{
					foreach (KeyValuePair<string, Tuple<DatabaseObjectType, string>> keyValuePair in this.m_dictObjects)
					{
						bool flag2;
						bool flag3;
						if (!this.VerifyUserDefinedDatabaseObject(keyValuePair.Key, keyValuePair.Value, out flag2, out flag3) && flag3)
						{
							if (flag2)
							{
								this.AlterUserDefinedDatabaseFunction(session, keyValuePair.Key, keyValuePair.Value);
							}
							else
							{
								this.CreateUserDefinedDatabaseFunction(session, keyValuePair.Key, keyValuePair.Value);
							}
						}
					}
					if (createDBRoles)
					{
						foreach (KeyValuePair<string, string> keyValuePair2 in this.m_dictRoles)
						{
							this.CreateUserDefinedDatabaseFunction(session, keyValuePair2.Key, new Tuple<DatabaseObjectType, string>(DatabaseObjectType.Role, keyValuePair2.Value));
						}
					}
					this.RemoveObsoleteProcedureOrFunction(session);
					session.Commit();
					flag = true;
				}
				catch
				{
					if (!flag)
					{
						session.Rollback();
					}
					throw;
				}
			}
			this.m_dictDatabaseObjects = null;
		}

		// Token: 0x0601E225 RID: 123429 RVA: 0x00A6ABCC File Offset: 0x00A68DCC
		public bool RetrieveIncorrectlyModifiedStoredProcedures()
		{
			this.ParseSQLFile();
			this.InitAllUserDefinedModules();
			List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
			foreach (KeyValuePair<string, Tuple<DatabaseObjectType, string>> keyValuePair in this.m_dictObjects)
			{
				bool flag;
				bool flag2;
				if (!this.VerifyUserDefinedDatabaseObject(keyValuePair.Key, keyValuePair.Value, out flag, out flag2))
				{
					list.Add(new Tuple<string, bool>(keyValuePair.Key, flag));
				}
			}
			bool flag3 = false;
			if (list.Count > 0)
			{
				this.Log.ErrorTag(2459160U, string.Format(CultureInfo.InvariantCulture, "Number of user defined objects dropped incorrectly = '{0}'", new object[] { list.Count }));
				foreach (Tuple<string, bool> tuple in list)
				{
					this.Log.ErrorTag(2459161U, string.Format(CultureInfo.InvariantCulture, "User Defined Object [{0}] {1}", new object[]
					{
						tuple.Item1,
						tuple.Item2 ? "Modified" : "Not Exist"
					}));
				}
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x0601E226 RID: 123430 RVA: 0x00A6AD2C File Offset: 0x00A68F2C
		private bool VerifyUserDefinedDatabaseObject(string name, Tuple<DatabaseObjectType, string> userDefinedObject, out bool bExists, out bool bCanChange)
		{
			bCanChange = true;
			bExists = false;
			this.Log.VerboseTag(2459203U, string.Format(CultureInfo.InvariantCulture, "Comparing the definition for [{0}] from script against the database.", new object[] { name }));
			Tuple<DatabaseObjectType, string> tuple = null;
			bExists = this.m_dictDatabaseObjects.TryGetValue(name, out tuple);
			if (bExists)
			{
				if (tuple.Item2 == null)
				{
					this.Log.DebugTag(2459204U, string.Format(CultureInfo.InvariantCulture, "Can't verify stored procedure or function [{0}] because it is compressed or encrypted in the database", new object[] { name }));
					bCanChange = false;
				}
				if (tuple.Item1 != userDefinedObject.Item1)
				{
					this.Log.ErrorTag(3465752U, string.Format(CultureInfo.InvariantCulture, "object {0} type is {1} in database, but changed to {2} in SQL file", new object[] { name, tuple.Item1, userDefinedObject.Item1 }));
					bCanChange = false;
				}
			}
			if (!bExists)
			{
				this.Log.DebugTag(2459205U, string.Format(CultureInfo.InvariantCulture, "The definition for [{0}] does not exist in the database.", new object[] { name }));
				return false;
			}
			if (!this.IsNonModifyableFunction(name) && (tuple == null || !userDefinedObject.Item2.Equals(tuple.Item2, StringComparison.Ordinal)))
			{
				this.Log.DebugTag(2459206U, string.Format(CultureInfo.InvariantCulture, "The definition for [{0}] from the database does not match the one in [{1}].", new object[]
				{
					name,
					(this.SqlFile == null) ? "Stream reader" : this.SqlFile
				}));
				this.Log.DebugTag(3524759U, string.Format(CultureInfo.InvariantCulture, "Definition in database: {0}", new object[] { tuple.Item2 }));
				this.Log.DebugTag(3524760U, string.Format(CultureInfo.InvariantCulture, "Definition in sqlFile: {0}", new object[] { userDefinedObject.Item2 }));
				return false;
			}
			return true;
		}

		// Token: 0x0601E227 RID: 123431 RVA: 0x00A6AF20 File Offset: 0x00A69120
		private void AlterUserDefinedDatabaseFunction(SqlSession session, string name, Tuple<DatabaseObjectType, string> databaseObject)
		{
			string text = databaseObject.Item2;
			int num = text.IndexOf("CREATE", StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				this.Log.ErrorTag(2459207U, string.Format(CultureInfo.InvariantCulture, "SQL code for [{0}] does not contain CREATE. Check the upgrade SQL file [{1}].", new object[]
				{
					name,
					(this.SqlFile == null) ? "Stream reader" : this.SqlFile
				}));
				return;
			}
			text = text.Remove(num, 6);
			text = text.Insert(num, "ALTER");
			this.Log.DebugTag(2459208U, string.Format(CultureInfo.InvariantCulture, "Altering stored procedure or function [{0}].", new object[] { name }));
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.CommandTimeout = this.SqlTimeOut;
				try
				{
					session.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 207 || ex.Number == 4413)
					{
						this.Log.ErrorTag(2459209U, string.Format(CultureInfo.InvariantCulture, "Error when altering [{0}]: {1}. ErrorCode [{2}]", new object[] { name, ex.Message, ex.Number }));
					}
					throw;
				}
			}
		}

		// Token: 0x0601E228 RID: 123432 RVA: 0x00A6B07C File Offset: 0x00A6927C
		private void CreateUserDefinedDatabaseFunction(SqlSession session, string name, Tuple<DatabaseObjectType, string> databaseObject)
		{
			DatabaseObjectType item = databaseObject.Item1;
			string item2 = databaseObject.Item2;
			this.Log.DebugTag(2459210U, string.Format(CultureInfo.InvariantCulture, "Creating stored procedure or function [{0}].", new object[] { name }));
			using (SqlCommand sqlCommand = new SqlCommand(item2))
			{
				sqlCommand.CommandTimeout = this.SqlTimeOut;
				try
				{
					session.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 207 || ex.Number == 4413)
					{
						this.Log.ErrorTag(2459211U, string.Format(CultureInfo.InvariantCulture, "Error when creating [{0}]: {1}. ErrorCode [{2}]", new object[] { name, ex.Message, ex.Number }));
					}
					throw;
				}
			}
			if (this.m_permissionManager != null)
			{
				string grantPermissionScript = this.m_permissionManager.GetGrantPermissionScript(name, item, this.SchemaName);
				if (!string.IsNullOrEmpty(grantPermissionScript))
				{
					this.Log.DebugTag(3465753U, string.Format(CultureInfo.InvariantCulture, "Granting permission to database object [{0}].", new object[] { name }));
					using (SqlCommand sqlCommand2 = new SqlCommand(grantPermissionScript))
					{
						sqlCommand2.CommandTimeout = this.SqlTimeOut;
						session.ExecuteNonQuery(sqlCommand2);
					}
				}
			}
		}

		// Token: 0x0601E229 RID: 123433 RVA: 0x00A6B1FC File Offset: 0x00A693FC
		private void RemoveObsoleteProcedureOrFunction(SqlSession session)
		{
			this.InitAllUserDefinedModules();
			List<Tuple<DatabaseObjectType, string>> list = new List<Tuple<DatabaseObjectType, string>>();
			foreach (KeyValuePair<string, Tuple<DatabaseObjectType, string>> keyValuePair in this.m_dictDatabaseObjects)
			{
				string key = keyValuePair.Key;
				if (!key.StartsWith("rbs_", StringComparison.OrdinalIgnoreCase) && (DatabaseObjectType.Function == keyValuePair.Value.Item1 || DatabaseObjectType.Procedure == keyValuePair.Value.Item1) && !this.m_dictObjects.ContainsKey(key))
				{
					this.Log.DebugTag(2459169U, string.Format(CultureInfo.InvariantCulture, "Object [{0}] is obsolete and will be dropped.", new object[] { key }));
					list.Add(new Tuple<DatabaseObjectType, string>(keyValuePair.Value.Item1, key));
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Tuple<DatabaseObjectType, string> tuple in list)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "DROP {0} [{1}].[{2}];", new object[]
				{
					(DatabaseObjectType.Procedure == tuple.Item1) ? "PROCEDURE" : "FUNCTION",
					this.SchemaName,
					tuple.Item2
				}));
			}
			if (stringBuilder.Length > 0)
			{
				string text = stringBuilder.ToString();
				this.Log.DebugTag(2459171U, string.Format(CultureInfo.InvariantCulture, "Dropping obsolete stored procedure and functions.", new object[0]));
				this.Log.VerboseTag(3465754U, string.Format(CultureInfo.InvariantCulture, text, new object[0]));
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandTimeout = this.SqlTimeOut;
					try
					{
						session.ExecuteNonQuery(sqlCommand);
					}
					catch (SqlException ex)
					{
						this.Log.ErrorTag(2459200U, string.Format(CultureInfo.InvariantCulture, "Exception happened when dropping obsolete stored procedure and functions: {0}", new object[] { ex }));
					}
				}
			}
		}

		// Token: 0x0601E22A RID: 123434 RVA: 0x00A6B448 File Offset: 0x00A69648
		private bool IsNonModifyableFunction(string name)
		{
			StringComparer ordinal = StringComparer.Ordinal;
			foreach (string text in this.NonModifiableFunctions)
			{
				if (ordinal.Equals(text, name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601E22B RID: 123435 RVA: 0x00A6B48C File Offset: 0x00A6968C
		private void InitAllUserDefinedModules()
		{
			if (this.m_dictDatabaseObjects != null)
			{
				this.Log.DebugTag(3465755U, string.Format(CultureInfo.InvariantCulture, "UserDefinedModules already parsed. Found {0} objects.", new object[] { this.m_dictDatabaseObjects.Count }));
				return;
			}
			this.m_dictDatabaseObjects = new Dictionary<string, Tuple<DatabaseObjectType, string>>(StringComparer.OrdinalIgnoreCase);
			string text = (this.RefreshTriggerAndView ? "SELECT\r\n                    SO.name,\r\n                    SO.type,\r\n                    SM.definition\r\n                FROM\r\n                    sys.sql_modules SM\r\n                JOIN\r\n                    sys.objects SO\r\n                ON\r\n                    SM.object_id = SO.object_id\r\n                WHERE\r\n                    SCHEMA_NAME(SO.schema_id) = '{0}' AND                \r\n                    (SO.type = 'IF' OR \r\n                     SO.type = 'FN' OR\r\n                     SO.type = 'TF' OR\r\n                     SO.type = 'P' OR\r\n                     SO.type = 'TR' OR \r\n                     SO.type = 'V' )" : "SELECT\r\n                    SO.name,\r\n                    SO.type,\r\n                    SM.definition\r\n                FROM\r\n                    sys.sql_modules SM\r\n                JOIN\r\n                    sys.objects SO\r\n                ON\r\n                    SM.object_id = SO.object_id\r\n                WHERE\r\n                    SCHEMA_NAME(SO.schema_id) = '{0}' AND                \r\n                    (SO.type = 'IF' OR \r\n                     SO.type = 'FN' OR\r\n                     SO.type = 'TF' OR\r\n                     SO.type = 'P' )");
			this.Log.DebugTag(2459201U, string.Format(CultureInfo.InvariantCulture, "Retrieving the definition for user-defined modules from the database.", new object[0]));
			using (SqlCommand sqlCommand = new SqlCommand(string.Format(text, this.SchemaName.ToUpper(CultureInfo.InvariantCulture))))
			{
				sqlCommand.CommandTimeout = this.SqlTimeOut;
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						string text2 = sqlDataReader.GetString(1).TrimEnd(new char[0]);
						DatabaseObjectType databaseObjectType = SPStoredProcedureVerifier.ParseDatabaseObjectType(text2);
						string text3 = null;
						if (DatabaseObjectType.Other == databaseObjectType)
						{
							this.Log.ErrorTag(3465756U, string.Format(CultureInfo.InvariantCulture, "Unexpected DatabaseObjecType = '{0}'", new object[] { text2 }));
						}
						else
						{
							if (!sqlDataReader.IsDBNull(2))
							{
								text3 = sqlDataReader.GetString(2);
								text3 = this.NormalizeSQLObjectDefinition(text3);
							}
							if (text3 == null)
							{
								this.Log.DebugTag(2459202U, string.Format(CultureInfo.InvariantCulture, "Can't verify stored procedure or function [{0}] because it is compressed or encrypted in the database", new object[] { @string }));
							}
							Tuple<DatabaseObjectType, string> tuple = new Tuple<DatabaseObjectType, string>(databaseObjectType, text3);
							this.m_dictDatabaseObjects[@string] = tuple;
						}
					}
				}
			}
		}

		// Token: 0x0601E22C RID: 123436 RVA: 0x00A6B668 File Offset: 0x00A69868
		private void ParseSQLXml()
		{
			XPathNavigator xpathNavigator = this.m_sqlXPathNavigable.CreateNavigator();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xpathNavigator.NameTable);
			xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/sql");
			XPathNodeIterator xpathNodeIterator = xpathNavigator.Select("sp:DataObjects/sp:DataObject", xmlNamespaceManager);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
				string attribute = xpathNavigator2.GetAttribute("Type", "");
				DatabaseObjectType databaseObjectType;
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
				string text = xpathNavigator2.GetAttribute("Name", "");
				if (!text.StartsWith(this.SchemaNameDot, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "name must start with an allowed schema name: {0}", new object[] { text }));
				}
				text = text.Substring(this.SchemaNameDot.Length);
				if (!xpathNavigator2.MoveToFollowing("SQL", "http://schemas.microsoft.com/sharepoint/sql"))
				{
					throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Cannot find SQL node for {0}", new object[] { text }));
				}
				string text2 = xpathNavigator2.Value;
				text2 = this.NormalizeSQLObjectDefinition(text2);
				Tuple<DatabaseObjectType, string> tuple = new Tuple<DatabaseObjectType, string>(databaseObjectType, text2);
				this.m_dictObjects.Add(text, tuple);
			}
			using (HashAlgorithm hashAlgorithm = new SHA256Managed())
			{
				byte[] bytes = Encoding.UTF8.GetBytes(xpathNavigator.OuterXml);
				this.m_SqlFileHash = hashAlgorithm.ComputeHash(bytes);
			}
		}

		// Token: 0x17009ADF RID: 39647
		// (get) Token: 0x0601E22D RID: 123437 RVA: 0x00A6B828 File Offset: 0x00A69A28
		private string SchemaNameDot
		{
			get
			{
				if (this.m_schemaNameDot == null)
				{
					this.m_schemaNameDot = this.m_schemaName + ".";
				}
				return this.m_schemaNameDot;
			}
		}

		// Token: 0x0601E22E RID: 123438 RVA: 0x00A6B858 File Offset: 0x00A69A58
		private void ParseSQLFile()
		{
			if (this.m_dictObjects != null)
			{
				this.Log.DebugTag(3465757U, string.Format(CultureInfo.InvariantCulture, "SQLFile already parsed. Found {0} objects.", new object[] { this.m_dictObjects.Count }));
				return;
			}
			this.m_dictObjects = new Dictionary<string, Tuple<DatabaseObjectType, string>>(StringComparer.OrdinalIgnoreCase);
			this.m_dictRoles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (this.m_sqlXPathNavigable != null)
			{
				this.ParseSQLXml();
				return;
			}
			StreamReader streamReader = null;
			try
			{
				if (this.SqlFile != null)
				{
					FileInfo fileInfo = new FileInfo(this.SqlFile);
					streamReader = new StreamReader(fileInfo.OpenRead());
				}
				else
				{
					streamReader = this.SqlStreamReader;
				}
				StringBuilder stringBuilder = null;
				char[] array = new char[] { ' ', ']', '[', '.' };
				this.Log.DebugTag(2459212U, string.Format(CultureInfo.InvariantCulture, "Parsing stored procedures and functions from [{0}].", new object[] { (this.SqlFile == null) ? "Stream reader" : this.SqlFile }));
				string text = null;
				DatabaseObjectType databaseObjectType = DatabaseObjectType.Other;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.Unicode))
					{
						for (;;)
						{
							string text2 = streamReader.ReadLine();
							if (!string.IsNullOrEmpty(text2))
							{
								if (this.SqlSession.IsSqlAzure)
								{
									text2 = this.SqlSession.StripSqlAzureNonCompliantText(text2);
								}
								else
								{
									text2 = this.SqlSession.StripSqlLocalNonCompliantText(text2);
								}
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
										this.m_dictRoles[text] = stringBuilder.ToString();
										this.Log.VerboseTag(3465758U, string.Format(CultureInfo.InvariantCulture, "Parsed role [{0}] from script.", new object[] { text }));
									}
									else
									{
										Tuple<DatabaseObjectType, string> tuple = new Tuple<DatabaseObjectType, string>(databaseObjectType, stringBuilder.ToString().Trim());
										this.m_dictObjects[text] = tuple;
										this.Log.VerboseTag(3465759U, string.Format(CultureInfo.InvariantCulture, "Parsed object [{0}] with type [{1}] from script.", new object[] { text, databaseObjectType }));
									}
									text = null;
									databaseObjectType = DatabaseObjectType.Other;
								}
								else
								{
									stringBuilder.AppendLine(text2);
								}
							}
							else
							{
								string[] array2 = text2.Split(array, StringSplitOptions.RemoveEmptyEntries);
								if (array2 != null && array2.Length >= 3)
								{
									if (array2[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && (array2[1].Equals("PROCEDURE", StringComparison.OrdinalIgnoreCase) || array2[1].Equals("PROC", StringComparison.OrdinalIgnoreCase)))
									{
										if (array2[2].Equals(this.SchemaName, StringComparison.OrdinalIgnoreCase))
										{
											databaseObjectType = DatabaseObjectType.Procedure;
											text = SPStoredProcedureVerifier.NormalizeSQLFileObjectName(array2[3]);
											stringBuilder = new StringBuilder(this.NormalizeSQLFileObjectFirstLine(text2));
											stringBuilder.AppendLine();
										}
										else
										{
											this.Log.ErrorTag(2459213U, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[] { this.SchemaName, text2 }));
										}
									}
									else if (array2[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && (array2[1].Equals("FUNCTION", StringComparison.OrdinalIgnoreCase) || array2[1].Equals("FUNC", StringComparison.OrdinalIgnoreCase)))
									{
										if (array2[2].Equals(this.SchemaName, StringComparison.OrdinalIgnoreCase))
										{
											databaseObjectType = DatabaseObjectType.Function;
											text = SPStoredProcedureVerifier.NormalizeSQLFileObjectName(array2[3]);
											stringBuilder = new StringBuilder(this.NormalizeSQLFileObjectFirstLine(text2));
											stringBuilder.AppendLine();
										}
										else
										{
											this.Log.ErrorTag(3465760U, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[] { this.SchemaName, text2 }));
										}
									}
									else if (array2[0].Equals("--FixO15:3174405", StringComparison.OrdinalIgnoreCase) && array2[1].Equals("create", StringComparison.OrdinalIgnoreCase) && array2[2].Equals("role", StringComparison.OrdinalIgnoreCase))
									{
										databaseObjectType = DatabaseObjectType.Role;
										text = array2[3];
										stringBuilder = new StringBuilder();
									}
									else if (this.RefreshTriggerAndView)
									{
										if (array2[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && array2[1].Equals("TRIGGER", StringComparison.OrdinalIgnoreCase))
										{
											if (array2[2].Equals(this.SchemaName, StringComparison.OrdinalIgnoreCase))
											{
												databaseObjectType = DatabaseObjectType.Trigger;
												text = SPStoredProcedureVerifier.NormalizeSQLFileObjectName(array2[3]);
												stringBuilder = new StringBuilder(this.NormalizeSQLFileObjectFirstLine(text2));
												stringBuilder.AppendLine();
											}
											else
											{
												this.Log.ErrorTag(2459215U, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[] { this.SchemaName, text2 }));
											}
										}
										else if (array2[0].Equals("CREATE", StringComparison.OrdinalIgnoreCase) && array2[1].Equals("VIEW", StringComparison.OrdinalIgnoreCase))
										{
											if (array2[2].Equals(this.SchemaName, StringComparison.OrdinalIgnoreCase))
											{
												databaseObjectType = DatabaseObjectType.View;
												text = SPStoredProcedureVerifier.NormalizeSQLFileObjectName(array2[3]);
												stringBuilder = new StringBuilder(this.NormalizeSQLFileObjectFirstLine(text2));
												stringBuilder.AppendLine();
											}
											else
											{
												this.Log.ErrorTag(2459216U, string.Format(CultureInfo.InvariantCulture, "Potential upgrade breaker in least priviledge mode. Missing {0} in {1}", new object[] { this.SchemaName, text2 }));
											}
										}
									}
								}
							}
						}
						memoryStream.Seek(0L, SeekOrigin.Begin);
						using (HashAlgorithm hashAlgorithm = new SHA256Managed())
						{
							this.m_SqlFileHash = hashAlgorithm.ComputeHash(memoryStream);
						}
					}
				}
			}
			finally
			{
				if (streamReader != null)
				{
					streamReader.Dispose();
				}
			}
			this.Log.DebugTag(2459217U, string.Format(CultureInfo.InvariantCulture, "Found {0} objects.", new object[] { this.m_dictObjects.Count }));
		}

		// Token: 0x0601E22F RID: 123439 RVA: 0x00A6BE94 File Offset: 0x00A6A094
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

		// Token: 0x0601E230 RID: 123440 RVA: 0x00A6BEFE File Offset: 0x00A6A0FE
		private static string NormalizeSQLFileObjectName(string name)
		{
			if (name.IndexOf('(') >= 0)
			{
				name = name.Remove(name.IndexOf('('));
			}
			return name;
		}

		// Token: 0x0601E231 RID: 123441 RVA: 0x00A6BF1C File Offset: 0x00A6A11C
		private string NormalizeSQLFileObjectFirstLine(string sLine)
		{
			sLine = sLine.Trim();
			if (!sLine.StartsWith("CREATE", StringComparison.OrdinalIgnoreCase))
			{
				this.Log.ErrorTag(3524761U, string.Format(CultureInfo.InvariantCulture, "FirstLine should start with 'CREATE': {0}", new object[] { sLine }));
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

		// Token: 0x0601E232 RID: 123442 RVA: 0x00A6BFC4 File Offset: 0x00A6A1C4
		private string NormalizeSQLObjectDefinition(string definition)
		{
			this.Log.VerboseTag(3524762U, string.Format(CultureInfo.InvariantCulture, "NormalizeSQLObjectDefinition: {0}", new object[] { definition }));
			if (definition.StartsWith("/* QH:"))
			{
				int num = definition.IndexOf(":QH */");
				if (num >= 0)
				{
					num += ":QH */".Length;
					definition = definition.Substring(num).TrimStart(new char[0]);
				}
			}
			int num2 = -1;
			int num3;
			bool flag;
			bool flag2;
			bool flag3;
			do
			{
				num3 = num2 + 1;
				num2 = definition.IndexOf("\n", num3, StringComparison.Ordinal);
				flag = definition.IndexOf("--", num3, StringComparison.Ordinal) == num3;
				flag2 = num2 == num3;
				flag3 = num2 >= num3;
				if (num2 > num3)
				{
					string text = definition.Substring(num3, num2 - num3);
					if (string.IsNullOrWhiteSpace(text))
					{
						flag2 = true;
					}
				}
			}
			while ((flag && flag3) || flag2);
			if (num3 > 0)
			{
				definition = definition.Substring(num3);
				if (num2 > 0)
				{
					num2 -= num3;
				}
			}
			if (num2 > 0)
			{
				string text2 = definition.Substring(0, num2);
				text2 = this.NormalizeSQLFileObjectFirstLine(text2);
				definition = text2 + "\r\n" + definition.Substring(num2 + 1).TrimEnd(new char[0]);
			}
			else
			{
				definition = definition.Trim();
			}
			if (!definition.StartsWith("CREATE", StringComparison.OrdinalIgnoreCase))
			{
				this.Log.WarningTag(3524763U, string.Format(CultureInfo.InvariantCulture, "database object definition should start with 'CREATE': {0}", new object[] { definition }));
			}
			return definition;
		}

		// Token: 0x04019234 RID: 102964
		private const string strCREATE = "CREATE";

		// Token: 0x04019235 RID: 102965
		private SqlSession m_sqlSession;

		// Token: 0x04019236 RID: 102966
		private SPLog m_log;

		// Token: 0x04019237 RID: 102967
		private string m_sqlFile;

		// Token: 0x04019238 RID: 102968
		private IXPathNavigable m_sqlXPathNavigable;

		// Token: 0x04019239 RID: 102969
		private int m_sqlTimeOut;

		// Token: 0x0401923A RID: 102970
		private StreamReader m_sqlStreamReader;

		// Token: 0x0401923B RID: 102971
		private bool m_refreshTriggerAndView;

		// Token: 0x0401923C RID: 102972
		private Dictionary<string, Tuple<DatabaseObjectType, string>> m_dictDatabaseObjects;

		// Token: 0x0401923D RID: 102973
		private Dictionary<string, Tuple<DatabaseObjectType, string>> m_dictObjects;

		// Token: 0x0401923E RID: 102974
		private Dictionary<string, string> m_dictRoles;

		// Token: 0x0401923F RID: 102975
		private byte[] m_SqlFileHash;

		// Token: 0x04019240 RID: 102976
		private string m_schemaName;

		// Token: 0x04019241 RID: 102977
		private string[] m_nonModifiableFunctions;

		// Token: 0x04019242 RID: 102978
		internal static string[] DefaultNonModifiableFunctions = new string[] { "fn_RbsReference", "fn_RbsStoreFromId", "fn_RbsStoreFromName", "fn_RbsGetBlobId", "fn_RbsBlobDetails_RbsId", "fn_RbsBlobDetails_CollectionId", "fn_RbsBlobDetails_StorePoolBlob", "fn_RbsPools", "fn_RbsGetCollectionId" };

		// Token: 0x04019243 RID: 102979
		private SPDatabaseObjectPermissionManager m_permissionManager;

		// Token: 0x04019244 RID: 102980
		private string m_schemaNameDot;
	}
}
