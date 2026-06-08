using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public interface IProjectServerDataReader : IDataReader, IDataRecord, IDisposable
{
	SqlDataReader SqlDataReader { get; }

	bool HasRows { get; }

	int VisibleFieldCount { get; }

	DateTimeOffset GetDateTimeOffset(int i);

	IEnumerator GetEnumerator();

	Type GetProviderSpecificFieldType(int i);

	object GetProviderSpecificValue(int i);

	int GetProviderSpecificValues(object[] values);

	SqlBinary GetSqlBinary(int i);

	SqlBoolean GetSqlBoolean(int i);

	SqlByte GetSqlByte(int i);

	SqlBytes GetSqlBytes(int i);

	SqlChars GetSqlChars(int i);

	SqlDateTime GetSqlDateTime(int i);

	SqlDecimal GetSqlDecimal(int i);

	SqlDouble GetSqlDouble(int i);

	SqlGuid GetSqlGuid(int i);

	SqlInt16 GetSqlInt16(int i);

	SqlInt32 GetSqlInt32(int i);

	SqlInt64 GetSqlInt64(int i);

	SqlMoney GetSqlMoney(int i);

	SqlSingle GetSqlSingle(int i);

	SqlString GetSqlString(int i);

	object GetSqlValue(int i);

	int GetSqlValues(object[] values);

	SqlXml GetSqlXml(int i);

	TimeSpan GetTimeSpan(int i);
}
