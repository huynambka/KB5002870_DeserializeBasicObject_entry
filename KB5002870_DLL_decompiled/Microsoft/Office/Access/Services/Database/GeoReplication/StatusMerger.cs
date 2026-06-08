using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class StatusMerger
{
	private IEnumerable<IDatabaseConfiguration> m_databaseConfigurations;

	private IDatabaseServerConfiguration m_databaseServerConfiguration;

	private ICopyManager m_copyManager;

	public StatusMerger(IDatabaseServerConfiguration databaseServerConfiguration, ISet<IDatabaseConfiguration> databaseConfigurations, ICopyManager copyManager)
	{
		m_databaseServerConfiguration = databaseServerConfiguration;
		m_databaseConfigurations = databaseConfigurations;
		m_copyManager = copyManager;
	}

	public Dictionary<string, List<DatabaseCopyRelationship>> GetCopyStatuses()
	{
		m_copyManager.GetDatabaseCopyStatus(out Dictionary<string, List<DatabaseStatus>> primaryCopyStatuses, out Dictionary<string, List<DatabaseStatus>> secondaryCopyStatuses);
		if (primaryCopyStatuses == null || secondaryCopyStatuses == null)
		{
			throw new InvalidOperationException("GetDatabaseCopyStatus must supply non null primary and secondary login statuses.");
		}
		Dictionary<string, List<DatabaseCopyRelationship>> dictionary = new Dictionary<string, List<DatabaseCopyRelationship>>(primaryCopyStatuses.Count + secondaryCopyStatuses.Count);
		foreach (IDatabaseConfiguration databaseConfiguration in m_databaseConfigurations)
		{
			string databaseName = databaseConfiguration.DatabaseName;
			if (dictionary.ContainsKey(databaseName))
			{
				ULS.SendTraceTag(6361570u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationServerVerifier.GetStatuses: More than one database configuration for database: {0}.", databaseName);
				continue;
			}
			if (databaseConfiguration.LoginTypesRetrieved == DatabaseLoginTypes.None)
			{
				ULS.SendTraceTag(6361571u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationVerifier.GetCopyStatuses: For Disaster Recovery purpose, still protecting this database even though we failed to retrieve SSS logins. DatabaseName: {0}; ServerName: {1}.", databaseName, databaseConfiguration.ServerName);
			}
			List<DatabaseStatus> value = null;
			List<DatabaseStatus> value2 = null;
			bool flag = primaryCopyStatuses.TryGetValue(databaseName, out value);
			bool flag2 = secondaryCopyStatuses.TryGetValue(databaseName, out value2);
			if (flag || flag2)
			{
				List<DatabaseCopyRelationship> copyStatusesForDatabase = GetCopyStatusesForDatabase(value, value2);
				dictionary.Add(databaseName, copyStatusesForDatabase);
			}
			else
			{
				ULS.SendTraceTag(6361600u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "GeoReplicationServerVerifier.GetStatuses: No primary copy or secondary copy found for this database: {0}. This might be an orphaned app.", databaseName);
			}
		}
		return dictionary;
	}

	public List<DatabaseCopyRelationship> GetCopyStatusesForDatabase(List<DatabaseStatus> primaryStatuses, List<DatabaseStatus> secondaryStatuses)
	{
		List<DatabaseCopyRelationship> list = new List<DatabaseCopyRelationship>((primaryStatuses?.Count ?? 0) + (secondaryStatuses?.Count ?? 0));
		List<DatabaseStatus> list2 = ((secondaryStatuses != null) ? new List<DatabaseStatus>(secondaryStatuses) : new List<DatabaseStatus>());
		if (primaryStatuses != null)
		{
			foreach (DatabaseStatus primaryStatus in primaryStatuses)
			{
				Func<DatabaseStatus, bool> predicate = (DatabaseStatus ss) => ss != null && DatabaseCopyRelationship.AreCopyPair(m_databaseServerConfiguration, primaryStatus, ss);
				DatabaseStatus databaseStatus = list2.SingleOrDefault(predicate);
				list.Add(new DatabaseCopyRelationship(primaryStatus, databaseStatus));
				if (databaseStatus != null)
				{
					list2.Remove(databaseStatus);
				}
			}
		}
		foreach (DatabaseStatus item in list2)
		{
			list.Add(new DatabaseCopyRelationship(null, item));
		}
		return list;
	}

	public Dictionary<string, List<DatabaseLoginRelationship>> GetLogins()
	{
		m_copyManager.GetLoginsForServer(out var primaryLoginStatuses, out var secondaryLoginStatuses);
		if (primaryLoginStatuses == null || secondaryLoginStatuses == null)
		{
			throw new InvalidOperationException("GetLoginsForServer must supply non null primary and secondary login statuses.");
		}
		Dictionary<string, List<DatabaseLoginRelationship>> dictionary = new Dictionary<string, List<DatabaseLoginRelationship>>(primaryLoginStatuses.Count / 2);
		foreach (IDatabaseConfiguration databaseConfiguration in m_databaseConfigurations)
		{
			string databaseName = databaseConfiguration.DatabaseName;
			if (dictionary.ContainsKey(databaseName))
			{
				ULS.SendTraceTag(6361601u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "GeoReplicationServerVerifier.GetLogins: More than one database configuration for database: {0}.", databaseName);
			}
			else
			{
				dictionary.Add(databaseName, GetLoginsForDatabase(databaseConfiguration, primaryLoginStatuses, secondaryLoginStatuses));
			}
		}
		return dictionary;
	}

	private static List<DatabaseLoginRelationship> GetLoginsForDatabase(IDatabaseConfiguration databaseConfiguration, Dictionary<string, DatabaseLogin> primaryLoginStatuses, Dictionary<string, DatabaseLogin> secondaryLoginStatuses)
	{
		List<DatabaseLoginRelationship> list = new List<DatabaseLoginRelationship>(primaryLoginStatuses.Count + secondaryLoginStatuses.Count);
		Dictionary<string, DatabaseLogin> databaseLoginStatus = GetDatabaseLoginStatus(databaseConfiguration, primaryLoginStatuses);
		Dictionary<string, DatabaseLogin> databaseLoginStatus2 = GetDatabaseLoginStatus(databaseConfiguration, secondaryLoginStatuses);
		foreach (string loginName in GetLoginNamesRequested(databaseConfiguration))
		{
			if (!databaseLoginStatus.TryGetValue(loginName, out var value))
			{
				value = null;
			}
			if (!databaseLoginStatus2.TryGetValue(loginName, out var value2))
			{
				value2 = null;
			}
			if (value != null || databaseConfiguration.Logins.Any((LoginConfiguration l) => l.UserName == loginName))
			{
				list.Add(new DatabaseLoginRelationship(loginName, value, value2));
			}
		}
		return list;
	}

	private static IEnumerable<string> GetLoginNamesRequested(IDatabaseConfiguration databaseConfiguration)
	{
		string databaseName = databaseConfiguration.DatabaseName;
		DatabaseLoginTypes loginTypesRetrieved = databaseConfiguration.LoginTypesRetrieved;
		List<string> list = new List<string>();
		if ((loginTypesRetrieved | DatabaseLoginTypes.DboLogin) != DatabaseLoginTypes.None)
		{
			list.Add(LoginConfiguration.DboLoginNameFromDatabaseName(databaseName));
		}
		if ((loginTypesRetrieved | DatabaseLoginTypes.CustomLogin) != DatabaseLoginTypes.None)
		{
			list.Add(LoginConfiguration.CustomLoginNameFromDatabaseName(databaseName));
		}
		if ((loginTypesRetrieved | DatabaseLoginTypes.ExternalReaderLogin) != DatabaseLoginTypes.None)
		{
			list.Add(LoginConfiguration.ExternalLoginNameFromDatabaseName(databaseName, ConnectivityPermissionLevel.Reader));
		}
		if ((loginTypesRetrieved | DatabaseLoginTypes.ExternalWriterLogin) != DatabaseLoginTypes.None)
		{
			list.Add(LoginConfiguration.ExternalLoginNameFromDatabaseName(databaseName, ConnectivityPermissionLevel.Writer));
		}
		return list;
	}

	private static Dictionary<string, DatabaseLogin> GetDatabaseLoginStatus(IDatabaseConfiguration databaseConfiguration, Dictionary<string, DatabaseLogin> loginStatuses)
	{
		Dictionary<string, DatabaseLogin> dictionary = new Dictionary<string, DatabaseLogin>();
		foreach (string item in databaseConfiguration.Logins.Select((LoginConfiguration l) => l.UserName))
		{
			if (loginStatuses.TryGetValue(item, out var value))
			{
				dictionary.Add(item, value);
			}
			else
			{
				dictionary.Add(item, null);
			}
		}
		return dictionary;
	}
}
