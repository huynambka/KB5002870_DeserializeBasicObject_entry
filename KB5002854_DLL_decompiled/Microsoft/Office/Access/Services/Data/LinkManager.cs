using System;
using System.Collections.Concurrent;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.LocalDB;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class LinkManager
{
	internal class LinkReference
	{
		public string LinkName { get; private set; }

		public string DatabaseName { get; private set; }

		public LinkReference(string linkName, string databaseName)
		{
			LinkName = linkName;
			DatabaseName = databaseName;
		}
	}

	public interface ILinkedProxyInfo
	{
		string OledbProviderName { get; }

		string MonikerDisplayString { get; }
	}

	public interface ILinkedServerProxyNames
	{
		string this[string collationName] { get; }
	}

	private class LinkedServerProxyNamesImpl : ILinkedServerProxyNames
	{
		private LinkManager m_linkManager;

		private ConcurrentDictionary<string, string> m_linkedServerLookup = new ConcurrentDictionary<string, string>();

		public string this[string collationName]
		{
			get
			{
				if (!m_linkedServerLookup.TryGetValue(collationName, out var value))
				{
					value = m_linkManager.CreateProxyLink(collationName);
					value = m_linkedServerLookup.GetOrAdd(collationName, value);
					ULS.SendTraceTag(1396998u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Assigned linked server '{0}' for collation '{1}'.", value, collationName);
				}
				return value;
			}
		}

		public LinkedServerProxyNamesImpl(LinkManager linkManager)
		{
			m_linkManager = linkManager;
		}
	}

	private const int SqlError_ServerExists = 15028;

	private const string localLinkPrefix = "LocalLink";

	private readonly InstanceManager m_localdbInstance;

	private readonly ConcurrentDictionary<string, LinkReference> m_localLinks;

	private ILinkedProxyInfo m_linkedProxyInfo;

	private int m_nextLinkIndex;

	private LinkedServerProxyNamesImpl m_proxyNames;

	public ILinkedServerProxyNames LinkedServerProxyNames => m_proxyNames;

	public LinkManager(InstanceManager localDBInstance, ILinkedProxyInfo linkedProxyInfo)
	{
		m_localdbInstance = localDBInstance;
		DeleteLinkedServers();
		m_localLinks = new ConcurrentDictionary<string, LinkReference>(StringComparer.Ordinal);
		m_linkedProxyInfo = linkedProxyInfo;
		m_proxyNames = new LinkedServerProxyNamesImpl(this);
	}

	public bool TryGetLinkName(string linkId, out LinkReference linkReference)
	{
		return m_localLinks.TryGetValue(linkId, out linkReference);
	}

	private string CreateProxyLink(string collationName)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.IntegratedSecurity = true;
		sqlConnectionStringBuilder.DataSource = m_localdbInstance.ConnectionString;
		using (SecurityContext.RevertToSelf())
		{
			SecureSqlConnection sqlConnection = new SecureSqlConnection(sqlConnectionStringBuilder.ToString());
			try
			{
				int linkAttempt = 1;
				string linkName = null;
				sqlConnection.Open();
				ULS.SendTraceTag(1396997u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Defining linked server for collation '{0}'.", collationName);
				SecureSqlCommand command;
				RunAndRepeatIfServerExists(delegate
				{
					linkName = MakeProxyLinkName(linkAttempt);
					command = sqlConnection.CreateCommand();
					command.CommandText = GetLinkedServerProxyStatement(command.Parameters, linkName, m_linkedProxyInfo);
					command.CommandType = CommandType.StoredProcedure;
					command.ExecuteNonQueryLogged();
				}, delegate
				{
					ULS.SendTraceTag(1086364u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Linked server name '{0}' already exists. LocalDB instance may be stale or under concurrent usage.", linkName);
					linkAttempt++;
				});
				command = sqlConnection.CreateCommand();
				command.CommandText = GetLinkedServerProxyOptionStatement1(command.Parameters, linkName);
				command.CommandType = CommandType.StoredProcedure;
				command.ExecuteNonQueryLogged();
				command = sqlConnection.CreateCommand();
				command.CommandText = GetLinkedServerProxyOptionStatement2(command.Parameters, linkName, collationName);
				command.CommandType = CommandType.StoredProcedure;
				command.ExecuteNonQueryLogged();
				return linkName;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1069888u, ULSCat.msoulscat_ACCSRV_ExternalData, ex, "Exception while registering linked server proxy on localdb.");
				throw;
			}
			finally
			{
				if (sqlConnection != null)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
		}
	}

	private void DeleteLinkedServers()
	{
		ULS.SendTraceTag(2167297u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "LinkManager.DeleteLinkedServers: Deleting the stale linked servers.");
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.IntegratedSecurity = true;
		sqlConnectionStringBuilder.DataSource = m_localdbInstance.ConnectionString;
		using (SecurityContext.RevertToSelf())
		{
			using SecureSqlConnection secureSqlConnection = new SecureSqlConnection(sqlConnectionStringBuilder.ToString());
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			try
			{
				secureSqlConnection.Open();
				SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
				secureSqlCommand.CommandType = CommandType.Text;
				GetCommandTextDropServers(secureSqlCommand);
				secureSqlCommand.ExecuteNonQueryLogged();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2167298u, ULSCat.msoulscat_ACCSRV_ExternalData, ex, "LinkManager.DeleteLinkedServers: Exception while removing all the linked servers.");
				throw;
			}
		}
	}

	private static void GetCommandTextDropServers(SecureSqlCommand command)
	{
		command.CommandText = SqlString.Constant("DECLARE @ServerName NVARCHAR(128)\r\nDECLARE cur CURSOR LOCAL FAST_FORWARD FOR\r\n\tSELECT\r\n\t\tname\r\n\tFROM\r\n\t\tsys.servers\r\n\tWHERE \r\n\t\tname LIKE 'LocalLink%' OR name LIKE 'AccessServices%'\r\nOPEN cur\r\nFETCH NEXT FROM\r\n\tcur\r\nINTO\r\n\t@ServerName\r\nWHILE @@FETCH_STATUS = 0\r\nBEGIN\r\n\tEXEC sp_dropserver @ServerName, 'droplogins'\r\n\tFETCH NEXT FROM\r\n\t\tcur\r\n\tINTO\r\n\t\t@ServerName\r\nEND\r\nCLOSE cur\r\nDEALLOCATE cur");
	}

	public LinkReference CreateLocalLink(string linkId, IDataLinkProperties properties)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.IntegratedSecurity = true;
		sqlConnectionStringBuilder.DataSource = m_localdbInstance.ConnectionString;
		using (SecurityContext.RevertToSelf())
		{
			SecureSqlConnection sqlConnection = new SecureSqlConnection(sqlConnectionStringBuilder.ToString());
			LinkReference linkReference;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				try
				{
					string newLinkName = null;
					sqlConnection.Open();
					RunAndRepeatIfServerExists(delegate
					{
						newLinkName = "LocalLink" + Interlocked.Increment(ref m_nextLinkIndex).ToString(CultureInfo.InvariantCulture);
						SecureSqlCommand secureSqlCommand2 = sqlConnection.CreateCommand();
						secureSqlCommand2.CommandText = GetLocalLinkedServerStatement(newLinkName, properties, secureSqlCommand2.Parameters, m_linkedProxyInfo);
						secureSqlCommand2.CommandType = CommandType.StoredProcedure;
						secureSqlCommand2.ExecuteNonQueryLogged();
					}, delegate
					{
						ULS.SendTraceTag(1086365u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Linked server name '{0}' already exists. LocalDB instance may be stale or under concurrent usage.", newLinkName);
					});
					if (properties.Credentials != null)
					{
						ULS.SendTraceTag(2146320u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "LinkManager:SQL auth login is retrieved for linked server");
						SecureSqlCommand secureSqlCommand = sqlConnection.CreateCommand();
						secureSqlCommand.CommandText = GetLinkedServerLoginStatement(newLinkName, properties, secureSqlCommand.Parameters);
						secureSqlCommand.CommandType = CommandType.StoredProcedure;
						secureSqlCommand.ExecuteNonQuery();
					}
					linkReference = new LinkReference(newLinkName, properties.DatabaseName);
					if (!m_localLinks.TryAdd(linkId, linkReference))
					{
						ULS.SendTraceTag(2405724u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Duplicate (concurrent) definition for link '{0}' to database '{1}' added as linked server '{2}'. Leaking the duplicate linked server definition until next startup.", linkId, linkReference.DatabaseName, linkReference.LinkName);
						linkReference = m_localLinks[linkId];
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(825041u, ULSCat.msoulscat_ACCSRV_ExternalData, ex, "Exception while registering local linked server on localdb.");
					throw;
				}
			}
			finally
			{
				if (sqlConnection != null)
				{
					((IDisposable)sqlConnection).Dispose();
				}
			}
			return linkReference;
		}
	}

	private static string MakeProxyLinkName(int linkNumber)
	{
		return "AccessServices" + linkNumber.ToString(CultureInfo.InvariantCulture);
	}

	private static void RunAndRepeatIfServerExists(Action createLinkedServerDelegate, Action onServerExistsDelegate)
	{
		while (true)
		{
			try
			{
				createLinkedServerDelegate();
				break;
			}
			catch (SqlException ex)
			{
				if (ex.Number == 15028)
				{
					onServerExistsDelegate();
					continue;
				}
				throw;
			}
		}
	}

	private static SqlString GetLocalLinkedServerStatement(string linkName, IDataLinkProperties properties, SqlParameterCollection parameters, ILinkedProxyInfo linkedProxyInfo)
	{
		parameters.AddWithValue("server", linkName);
		parameters.AddWithValue("provider", linkedProxyInfo.OledbProviderName);
		parameters.AddWithValue("srvproduct", string.Empty);
		parameters.AddWithValue("datasrc", properties.ServerName);
		parameters.AddWithValue("catalog", properties.DatabaseName);
		return SqlString.Constant("sp_addlinkedserver");
	}

	private static SqlString GetLinkedServerProxyStatement(SqlParameterCollection parameters, string linkName, ILinkedProxyInfo linkedProxyInfo)
	{
		parameters.AddWithValue("server", linkName);
		parameters.AddWithValue("provider", linkedProxyInfo.OledbProviderName);
		parameters.AddWithValue("srvproduct", "localhost");
		parameters.AddWithValue("datasrc", linkedProxyInfo.MonikerDisplayString);
		return SqlString.Constant("sp_addlinkedserver");
	}

	private static SqlString GetLinkedServerProxyOptionStatement1(SqlParameterCollection parameters, string linkName)
	{
		parameters.AddWithValue("server", linkName);
		parameters.AddWithValue("optname", "use remote collation");
		parameters.AddWithValue("optvalue", "true");
		return SqlString.Constant("sp_serveroption");
	}

	private static SqlString GetLinkedServerProxyOptionStatement2(SqlParameterCollection parameters, string linkName, string collationName)
	{
		parameters.AddWithValue("server", linkName);
		parameters.AddWithValue("optname", "collation name");
		parameters.AddWithValue("optvalue", collationName);
		return SqlString.Constant("sp_serveroption");
	}

	private static SqlString GetLinkedServerLoginStatement(string linkName, IDataLinkProperties properties, SqlParameterCollection parameters)
	{
		string userName = properties.Credentials.UserName;
		string password = properties.Credentials.Password;
		return GetLinkedServerLoginStatement(linkName, userName, password, parameters);
	}

	private static SqlString GetLinkedServerLoginStatement(string linkName, string sqlUser, string sqlPassword, SqlParameterCollection parameters)
	{
		parameters.AddWithValue("rmtsrvname", linkName);
		parameters.AddWithValue("useself", "false");
		parameters.AddWithValue("rmtuser", sqlUser);
		parameters.AddWithValue("rmtpassword", sqlPassword);
		return SqlString.Constant("sp_addlinkedsrvlogin");
	}
}
