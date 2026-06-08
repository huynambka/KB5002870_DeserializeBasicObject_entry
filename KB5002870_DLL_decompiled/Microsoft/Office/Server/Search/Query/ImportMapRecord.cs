using System;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Query;

internal class ImportMapRecord
{
	public const string RecType_QueryRule = "QueryRule";

	public const string RecType_QueryRuleGroup = "QueryRuleGroup";

	public const string RecType_Source = "Source";

	public const string RecType_ResultType = "ResultType";

	public const string RecType_BestBet = "BestBet";

	public const string RecType_UserSegment = "UserSegment";

	public Guid PackageId;

	public Guid OriginalId;

	public Guid ImportedId;

	public ImportMapRecordType Type;

	public Guid OwnerId;

	public bool StoreInSql;

	public ImportMapRecord(Guid packageId, Guid originalId, Guid importedId, ImportMapRecordType type, Guid ownerId, bool storeInSql)
	{
		OriginalId = originalId;
		ImportedId = importedId;
		Type = type;
		OwnerId = ownerId;
		StoreInSql = storeInSql;
	}

	public ImportMapRecord(SqlDataReader reader)
	{
		OwnerId = (reader.IsDBNull(reader.GetOrdinal("OwnerId")) ? Guid.Empty : ((Guid)reader["OwnerId"]));
		OriginalId = (reader.IsDBNull(reader.GetOrdinal("OriginalId")) ? Guid.Empty : ((Guid)reader["OriginalId"]));
		ImportedId = (reader.IsDBNull(reader.GetOrdinal("ImportedId")) ? Guid.Empty : ((Guid)reader["ImportedId"]));
		string text = (reader.IsDBNull(reader.GetOrdinal("RecordType")) ? "" : ((string)reader["RecordType"])).ToLower();
		if (text == "QueryRule".ToLower())
		{
			Type = ImportMapRecordType.QueryRule;
			return;
		}
		if (text == "QueryRuleGroup".ToLower())
		{
			Type = ImportMapRecordType.QueryRuleGroup;
			return;
		}
		if (text == "Source".ToLower())
		{
			Type = ImportMapRecordType.Source;
			return;
		}
		if (text == "ResultType".ToLower())
		{
			Type = ImportMapRecordType.ResultType;
			return;
		}
		if (text == "BestBet".ToLower())
		{
			Type = ImportMapRecordType.BestBet;
			return;
		}
		if (text == "UserSegment".ToLower())
		{
			Type = ImportMapRecordType.UserSegment;
			return;
		}
		string message = $"ImportMapRecord - Invalid record type : {text}";
		throw new InvalidCastException(message);
	}

	public static string RecTypeToString(ImportMapRecordType type)
	{
		switch (type)
		{
		case ImportMapRecordType.Source:
			return "Source";
		case ImportMapRecordType.QueryRule:
			return "QueryRule";
		case ImportMapRecordType.QueryRuleGroup:
			return "QueryRuleGroup";
		case ImportMapRecordType.ResultType:
			return "ResultType";
		case ImportMapRecordType.BestBet:
			return "BestBet";
		case ImportMapRecordType.UserSegment:
			return "UserSegment";
		default:
		{
			string message = $"ImportMapRecord - unimplemented conversion for record type : {Enum.GetName(typeof(ImportMapRecordType), type)}";
			throw new InvalidCastException(message);
		}
		}
	}
}
