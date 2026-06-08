using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "ResultTable", ServerTypeId = "{6780DF59-1036-4912-829B-432354F22656}", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType("GetExplicitKnownTypes")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ResultTable : IDataReader, IDisposable, IDataRecord
{
	private DataTable _Table;

	private IDataReader _TableReader;

	private bool _TableReaderReady;

	private int _RowCount;

	private int _TotalRows;

	private bool _IsTotalRowsExact;

	private SPTimeZone _TimeZone;

	private int _TimeZoneID;

	private PropertyBag<ResultTable> _Properties;

	private Stopwatch _DeserializationStopwatch;

	[DataMember]
	[PropertyBagIgnored]
	public DataTable Table
	{
		get
		{
			return _Table;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Table");
			}
			DisposeObject(_Table);
			_Table = value;
			ResetDataReader();
		}
	}

	[ClientCallable]
	[PropertyBagIgnored]
	public DataRowCollection ResultRows => _Table.Rows;

	[DataMember(Name = "Properties", Order = 2)]
	private IDictionary<string, object> WireProperties
	{
		get
		{
			return _Properties.GetDictionaryForSerialization();
		}
		set
		{
			_Properties = new PropertyBag<ResultTable>(this);
			foreach (KeyValuePair<string, object> item in value)
			{
				_Properties.InternalSet(item.Key, item.Value);
			}
		}
	}

	[PropertyBagIgnored]
	public IPropertyCollection Properties => _Properties;

	[ClientCallableProperty(Name = "Properties")]
	[PropertyBagIgnored]
	public Dictionary<string, object> Properties_Client => _Properties.InternalStorage;

	[PropertyBagDataMember]
	public int Order { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string ResultTitle { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string ResultTitleUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string GroupTemplateId { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string ItemTemplateId { get; set; }

	[PropertyBagDataMember]
	public Guid QueryRuleId { get; set; }

	[ClientCallableProperty(Name = "QueryRuleId")]
	[PropertyBagIgnored]
	public string QueryRuleId_Client => QueryRuleId.ToString();

	[PropertyBagDataMember]
	public Exception Error { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string TableType { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	[PropertyBagDataMember]
	public string QueryId { get; internal set; }

	[DataMember]
	[Obsolete("Use TableType instead.")]
	public ResultType ResultType
	{
		get
		{
			if (!Enum.TryParse<ResultType>(TableType, ignoreCase: false, out var result))
			{
				return ResultType.Extended;
			}
			return result;
		}
		private set
		{
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[DataMember]
	public int RowCount
	{
		get
		{
			return _RowCount;
		}
		set
		{
			_RowCount = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[DataMember]
	public int TotalRows
	{
		get
		{
			return _TotalRows;
		}
		set
		{
			_TotalRows = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	[DataMember]
	public int TotalRowsIncludingDuplicates { get; set; }

	[DataMember]
	public bool IsTotalRowsExact
	{
		get
		{
			return _IsTotalRowsExact;
		}
		internal set
		{
			_IsTotalRowsExact = value;
		}
	}

	[DataMember]
	internal int TimeZoneID
	{
		get
		{
			return _TimeZoneID;
		}
		set
		{
			_TimeZoneID = value;
			_TimeZone = null;
		}
	}

	private SPTimeZone TimeZone
	{
		get
		{
			if (_TimeZone == null)
			{
				_TimeZone = TimeZoneManager.LookupTimeZone(_TimeZoneID);
			}
			return _TimeZone;
		}
	}

	[PropertyBagIgnored]
	public int Depth => 0;

	[PropertyBagIgnored]
	public bool IsClosed => _TableReader.IsClosed;

	[PropertyBagIgnored]
	public int RecordsAffected => _TableReader.RecordsAffected;

	[PropertyBagIgnored]
	public int FieldCount => _TableReader.FieldCount;

	public object this[string name] => _TableReader[name];

	public object this[int i]
	{
		get
		{
			if (IsDBNull(i))
			{
				return null;
			}
			return _TableReader[i];
		}
	}

	public ResultTable()
	{
		_Properties = new PropertyBag<ResultTable>(this);
	}

	[Obsolete]
	public ResultTable(ResultTableInternal resultTableInternal, int timeZoneID)
	{
		if (resultTableInternal == null)
		{
			throw new ArgumentNullException("resultTableInternal");
		}
		DataTable dataTable = new DataTable(resultTableInternal.ResultType.ToString());
		dataTable.Load((IDataReader)resultTableInternal);
		Table = dataTable;
		TableType = resultTableInternal.ResultType.ToString();
		_RowCount = resultTableInternal.RowCount;
		_TotalRows = resultTableInternal.TotalRows;
		_IsTotalRowsExact = resultTableInternal.IsTotalRowsExact;
		_TimeZoneID = timeZoneID;
		_TimeZone = null;
		_Properties = new PropertyBag<ResultTable>(this);
		DisposeObject((IDisposable)resultTableInternal);
	}

	public ResultTable(DataTable resultTable, string tableType, int rowCount, int totalRows, bool isTotalRowsExact, int timeZoneID)
	{
		Init(resultTable, tableType, rowCount, totalRows, isTotalRowsExact, timeZoneID);
	}

	[Obsolete("Use a construtor that receives a string TableType rather than a ResultType")]
	public ResultTable(DataTable resultTable, ResultType resultType, int rowCount, int totalRows, bool isTotalRowsExact, int timeZoneID)
	{
		Init(resultTable, resultType.ToString(), rowCount, totalRows, isTotalRowsExact, timeZoneID);
	}

	private void Init(DataTable resultTable, string tableType, int rowCount, int totalRows, bool isTotalRowsExact, int timeZoneID)
	{
		if (resultTable == null)
		{
			throw new ArgumentNullException("resultTable");
		}
		Table = resultTable;
		TableType = tableType;
		_RowCount = rowCount;
		_TotalRows = totalRows;
		_IsTotalRowsExact = isTotalRowsExact;
		_TimeZoneID = timeZoneID;
		_TimeZone = null;
		_Properties = new PropertyBag<ResultTable>(this);
	}

	private void ResetDataReader()
	{
		DisposeObject(_TableReader);
		_TableReader = _Table.CreateDataReader();
		_TableReaderReady = true;
	}

	private void DisposeObject(IDisposable disposableObject)
	{
		if (disposableObject != null)
		{
			disposableObject.Dispose();
			disposableObject = null;
		}
	}

	private static List<Type> GetExplicitKnownTypes()
	{
		return PropertyBag.GetExplicitKnownTypes();
	}

	internal void CopyPropertiesTo(ResultTable destination, ICollection<string> skipProperties)
	{
		foreach (KeyValuePair<string, object> property in Properties)
		{
			if (!string.IsNullOrEmpty(property.Key) && (skipProperties == null || !skipProperties.Contains(property.Key)) && !destination._Properties.IsReadOnlyProperty(property.Key))
			{
				destination._Properties.InternalSet(property.Key, property.Value);
			}
		}
	}

	internal void RemoveColumn(string columnName)
	{
		if (_Table != null && _Table.Columns != null)
		{
			_Table.Columns.Remove(columnName);
			ResetDataReader();
		}
	}

	internal void AddColumn(string columnName)
	{
		if (_Table == null || _Table.Columns == null)
		{
			throw new InvalidOperationException();
		}
		_Table.Columns.Add(columnName);
		ResetDataReader();
	}

	internal void AddColumn(DataColumn column)
	{
		if (_Table == null || _Table.Columns == null)
		{
			throw new InvalidOperationException();
		}
		_Table.Columns.Add(column);
		ResetDataReader();
	}

	internal void RenameColumn(string oldName, string newName)
	{
		if (string.IsNullOrWhiteSpace(oldName))
		{
			throw new ArgumentOutOfRangeException("oldName");
		}
		if (string.IsNullOrWhiteSpace(newName))
		{
			throw new ArgumentOutOfRangeException("newName");
		}
		_Table.Columns[oldName].ColumnName = newName;
		ResetDataReader();
	}

	internal bool ContainsColumn(string columnName)
	{
		if (_Table == null || _Table.Columns == null)
		{
			return false;
		}
		return _Table.Columns.Contains(columnName);
	}

	public void Close()
	{
		Dispose();
	}

	public DataTable GetSchemaTable()
	{
		return _TableReader.GetSchemaTable();
	}

	public bool NextResult()
	{
		return false;
	}

	public bool Read()
	{
		if (!_TableReaderReady)
		{
			ResetDataReader();
		}
		_TableReaderReady = _TableReader.Read();
		return _TableReaderReady;
	}

	public void Dispose()
	{
		DisposeObject(_Table);
		DisposeObject(_TableReader);
	}

	public bool GetBoolean(int i)
	{
		if (IsDBNull(i))
		{
			return false;
		}
		return _TableReader.GetBoolean(i);
	}

	public byte GetByte(int i)
	{
		if (IsDBNull(i))
		{
			return 0;
		}
		return _TableReader.GetByte(i);
	}

	public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
	{
		return _TableReader.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
	}

	public char GetChar(int i)
	{
		if (IsDBNull(i))
		{
			return '\0';
		}
		return _TableReader.GetChar(i);
	}

	public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
	{
		return _TableReader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
	}

	public IDataReader GetData(int i)
	{
		throw new NotSupportedException();
	}

	public string GetDataTypeName(int i)
	{
		return _TableReader.GetDataTypeName(i);
	}

	public DateTime GetDateTime(int i)
	{
		if (IsDBNull(i))
		{
			return DateTime.MinValue;
		}
		DateTime dateTime = _TableReader.GetDateTime(i);
		if (TimeZone != null)
		{
			return TimeZone.UTCToLocalTime(dateTime);
		}
		return System.TimeZone.CurrentTimeZone.ToLocalTime(dateTime);
	}

	public DateTime GetDateTimeUtc(int i)
	{
		if (IsDBNull(i))
		{
			return DateTime.MinValue;
		}
		return _TableReader.GetDateTime(i);
	}

	public decimal GetDecimal(int i)
	{
		if (IsDBNull(i))
		{
			return 0m;
		}
		return _TableReader.GetDecimal(i);
	}

	public double GetDouble(int i)
	{
		if (IsDBNull(i))
		{
			return 0.0;
		}
		return _TableReader.GetDouble(i);
	}

	public Type GetFieldType(int i)
	{
		return _TableReader.GetFieldType(i);
	}

	public float GetFloat(int i)
	{
		if (IsDBNull(i))
		{
			return 0f;
		}
		return _TableReader.GetFloat(i);
	}

	public Guid GetGuid(int i)
	{
		return _TableReader.GetGuid(i);
	}

	public short GetInt16(int i)
	{
		if (IsDBNull(i))
		{
			return 0;
		}
		return _TableReader.GetInt16(i);
	}

	public int GetInt32(int i)
	{
		if (IsDBNull(i))
		{
			return 0;
		}
		return _TableReader.GetInt32(i);
	}

	public long GetInt64(int i)
	{
		if (IsDBNull(i))
		{
			return 0L;
		}
		return _TableReader.GetInt64(i);
	}

	public string GetName(int i)
	{
		return _TableReader.GetName(i);
	}

	public int GetOrdinal(string name)
	{
		return _TableReader.GetOrdinal(name);
	}

	public string GetString(int i)
	{
		if (IsDBNull(i))
		{
			return null;
		}
		return _TableReader.GetString(i);
	}

	public object GetValue(int i)
	{
		return _TableReader.GetValue(i);
	}

	public int GetValues(object[] values)
	{
		return _TableReader.GetValues(values);
	}

	public bool IsDBNull(int i)
	{
		return _TableReader.IsDBNull(i);
	}

	[OnDeserializing]
	private void OnDeserializingMethod(StreamingContext context)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			_DeserializationStopwatch = Stopwatch.StartNew();
		}
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		if (_DeserializationStopwatch != null)
		{
			_DeserializationStopwatch.Stop();
			ULS.SendTraceTag(1664269u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ResultTable deserialization for QueryId {0} TableType {1} took {2} ms", QueryId, TableType, _DeserializationStopwatch.ElapsedMilliseconds);
			_DeserializationStopwatch = null;
		}
	}
}
