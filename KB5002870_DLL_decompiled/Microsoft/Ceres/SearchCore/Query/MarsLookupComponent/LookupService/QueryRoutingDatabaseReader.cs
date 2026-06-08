using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Utils.Database;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class QueryRoutingDatabaseReader : DatabaseReaderBase
{
	private const string TableName = "MSSTenantMoveTargetEndpoints";

	private const string ReadRoutingDataStatement = "\r\nSELECT [EndPoint], [IndexSystem]\r\nFROM [MSSTenantMoveTargetEndpoints]\r\nWHERE [TenantId] = @TenantId\r\n";

	private const string ReadRoutingTable = "\r\nSELECT [TenantId], [IndexSystem], [EndPoint]\r\nFROM [MSSTenantMoveTargetEndpoints]\r\n";

	private const string ReadTimestampStatement = "SELECT MAX(LastModified) AS LastModified FROM MSSTenantMoveTargetEndpoints";

	private const string GraphPrefix = "#GRAPH#";

	private readonly LogContext log = new LogContext(typeof(QueryRoutingDatabaseReader));

	public QueryRoutingDatabaseReader(Func<IDbConnection> connectionFactory, Func<IDbConnection> reconnectCallback)
		: base("MSSTenantMoveTargetEndpoints", connectionFactory, reconnectCallback)
	{
	}//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	//IL_0015: Expected O, but got Unknown


	public IList<Tuple<string, IList<string>>> GetTargetEndpoints(Guid tenantId, bool graphQuery)
	{
		return ReadFromDatabase((IDbCommand x) => ReadTargetList(x, graphQuery), "\r\nSELECT [EndPoint], [IndexSystem]\r\nFROM [MSSTenantMoveTargetEndpoints]\r\nWHERE [TenantId] = @TenantId\r\n", Tuple.Create("TenantId", (object)tenantId));
	}

	public DateTime? GetLatestSchemaTimestamp()
	{
		return ReadFromDatabase(ReadTimestamp, "SELECT MAX(LastModified) AS LastModified FROM MSSTenantMoveTargetEndpoints");
	}

	public Tuple<IDictionary<Guid, IList<Tuple<string, IList<string>>>>, IDictionary<Guid, IList<Tuple<string, IList<string>>>>> ReadAllTargetEndpoints()
	{
		return ReadFromDatabase(ReadTargetDictionary, "\r\nSELECT [TenantId], [IndexSystem], [EndPoint]\r\nFROM [MSSTenantMoveTargetEndpoints]\r\n");
	}

	private T ReadFromDatabase<T>(Func<IDbCommand, T> getResult, string command, params Tuple<string, object>[] dbParameters)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (!((DatabaseReaderBase)this).TableExists.Value)
		{
			ULS.SendTraceTag(8935506u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Table {0} for reading routing configuration from database does not exist when trying to read from it.", new object[1] { "MSSTenantMoveTargetEndpoints" }));
			return default(T);
		}
		ULS.SendTraceTag(8935507u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Reading query routing configuration from database. command: {0}, parameters: {1}", new object[2]
		{
			command,
			(dbParameters != null) ? ToStringUtils.ConcatenateToString<Tuple<string, object>>((IEnumerable<Tuple<string, object>>)dbParameters) : string.Empty
		}));
		try
		{
			T result;
			lock (((DatabaseReaderBase)this).ConnectionMutex)
			{
				using IDbCommand dbCommand = ((DatabaseReaderBase)this).Connection.Value.CreateCommand();
				dbCommand.CommandText = command;
				if (dbParameters != null)
				{
					foreach (Tuple<string, object> tuple in dbParameters)
					{
						dbCommand.Parameters.Add(DatabaseReaderBase.CreateParameter(dbCommand, tuple.Item1, tuple.Item2));
					}
				}
				result = getResult(dbCommand);
			}
			ULS.SendTraceTag(8935508u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Reading routing configuration from database took {0} ms.", new object[1] { (int)(DateTime.UtcNow - utcNow).TotalMilliseconds }));
			return result;
		}
		catch (DbException ex)
		{
			ULS.SendTraceTag(8935509u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.FormatE("Exception reading from database", (Exception)ex));
			return default(T);
		}
	}

	private IList<Tuple<string, IList<string>>> ReadTargetList(IDbCommand cmd, bool graphQuery)
	{
		List<Tuple<string, IList<string>>> list = new List<Tuple<string, IList<string>>>();
		using IDataReader dataReader = cmd.ExecuteReader();
		while (dataReader.Read())
		{
			string endpoint = dataReader.GetString(0);
			string text = dataReader.GetString(1);
			bool flag = text.StartsWith("#GRAPH#");
			if (graphQuery && flag)
			{
				list.Add(ReadIndexSystemEndpoints(endpoint, text.Substring("#GRAPH#".Length)));
			}
			else if (!graphQuery && !flag)
			{
				list.Add(ReadIndexSystemEndpoints(endpoint, text));
			}
		}
		return list;
	}

	private static Tuple<string, IList<string>> ReadIndexSystemEndpoints(string endpoint, string indexSystem)
	{
		string[] collection = endpoint.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
		return Tuple.Create(indexSystem, (IList<string>)new List<string>(collection));
	}

	private DateTime? ReadTimestamp(IDbCommand cmd)
	{
		using IDataReader dataReader = cmd.ExecuteReader();
		if (dataReader.Read())
		{
			return dataReader.GetDateTime(0);
		}
		return null;
	}

	private Tuple<IDictionary<Guid, IList<Tuple<string, IList<string>>>>, IDictionary<Guid, IList<Tuple<string, IList<string>>>>> ReadTargetDictionary(IDbCommand cmd)
	{
		IDictionary<Guid, IList<Tuple<string, IList<string>>>> dictionary = new Dictionary<Guid, IList<Tuple<string, IList<string>>>>();
		IDictionary<Guid, IList<Tuple<string, IList<string>>>> dictionary2 = new Dictionary<Guid, IList<Tuple<string, IList<string>>>>();
		using (IDataReader dataReader = cmd.ExecuteReader())
		{
			while (dataReader.Read())
			{
				Guid guid = dataReader.GetGuid(0);
				string text = dataReader.GetString(1);
				string endpoint = dataReader.GetString(2);
				if (text.StartsWith("#GRAPH#"))
				{
					if (!dictionary2.TryGetValue(guid, out var value))
					{
						value = new List<Tuple<string, IList<string>>>();
						dictionary2.Add(guid, value);
					}
					value.Add(ReadIndexSystemEndpoints(endpoint, text.Substring(0, "#GRAPH#".Length)));
				}
				else
				{
					if (!dictionary.TryGetValue(guid, out var value2))
					{
						value2 = new List<Tuple<string, IList<string>>>();
						dictionary.Add(guid, value2);
					}
					value2.Add(ReadIndexSystemEndpoints(endpoint, text));
				}
			}
		}
		return Tuple.Create(dictionary, dictionary2);
	}
}
