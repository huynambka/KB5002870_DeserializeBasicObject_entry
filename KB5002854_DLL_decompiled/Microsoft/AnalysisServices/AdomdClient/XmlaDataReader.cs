using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class XmlaDataReader : IDataReader, IDisposable, IDataRecord
{
	private class SchemaColumnName
	{
		public const string ColumnName = "ColumnName";

		public const string ColumnOrdinal = "ColumnOrdinal";

		public const string ColumnSize = "ColumnSize";

		public const string NumericPrecision = "NumericPrecision";

		public const string NumericScale = "NumericScale";

		public const string DataType = "DataType";

		public const string ProviderType = "ProviderType";

		public const string IsLong = "IsLong";

		public const string AllowDBNull = "AllowDBNull";

		public const string IsReadOnly = "IsReadOnly";

		public const string IsRowVersion = "IsRowVersion";

		public const string IsUnique = "IsUnique";

		public const string IsKeyColumn = "IsKeyColumn";

		public const string IsAutoIncrement = "IsAutoIncrement";

		public const string BaseSchemaName = "BaseSchemaName";

		public const string BaseCatalogName = "BaseCatalogName";

		public const string BaseTableName = "BaseTableName";

		public const string BaseColumnName = "BaseColumnName";

		private SchemaColumnName()
		{
		}
	}

	public struct Enumerator : IEnumerator
	{
		private DbEnumerator enumerator;

		public IDataRecord Current => (IDataRecord)enumerator.Current;

		object IEnumerator.Current => Current;

		internal Enumerator(XmlaDataReader dataReader)
		{
			bool closeReader = (CommandBehavior.CloseConnection & dataReader.commandBehavior) != 0;
			enumerator = new DbEnumerator(dataReader, closeReader);
		}

		public bool MoveNext()
		{
			return enumerator.MoveNext();
		}

		public void Reset()
		{
			enumerator.Reset();
		}
	}

	private const string rootTag = "root";

	private const int schemaTableColumnCount = 18;

	private IXmlaDataReaderOwner owner;

	private XmlReader xmlReader;

	private CommandBehavior commandBehavior;

	private DataTable schemaTable;

	private bool sequentialAccess;

	private int columnCount;

	private int currentColumn;

	private bool dataReady;

	private Hashtable columnNameLookup = new Hashtable();

	private Hashtable columnXmlNameLookup = new Hashtable();

	private int depth;

	private bool isClosed;

	private bool isMultipleResult;

	private bool emptyResult;

	private List<string> rowsetNames = new List<string>();

	private XmlaDataReader[] nestedDataReaders;

	private XmlaDataReader parentReader;

	private DataTable dtStore;

	private int currentRow;

	private int currentParentRow;

	private string rowElement = FormattersHelpers.RowElement;

	private string rowNamespace = FormattersHelpers.RowElementNamespace;

	private int readersXmlDepth = -1;

	private static string[] schemaTableColumnNames = new string[18]
	{
		"ColumnName", "ColumnOrdinal", "ColumnSize", "NumericPrecision", "NumericScale", "DataType", "ProviderType", "IsLong", "AllowDBNull", "IsReadOnly",
		"IsRowVersion", "IsUnique", "IsKeyColumn", "IsAutoIncrement", "BaseSchemaName", "BaseCatalogName", "BaseTableName", "BaseColumnName"
	};

	private static Type[] schemaTableColumnTypes = new Type[18]
	{
		typeof(string),
		typeof(int),
		typeof(int),
		typeof(int),
		typeof(int),
		typeof(Type),
		typeof(object),
		typeof(bool),
		typeof(bool),
		typeof(bool),
		typeof(bool),
		typeof(bool),
		typeof(bool),
		typeof(bool),
		typeof(string),
		typeof(string),
		typeof(string),
		typeof(string)
	};

	internal bool IsAffectedObjects { get; private set; }

	internal string RowsetName { get; private set; }

	internal List<string> RowsetNames => rowsetNames;

	internal XmlReader XmlReader => xmlReader;

	internal CommandBehavior CommandBehavior => commandBehavior;

	internal XmlaResultCollection Results { get; private set; }

	internal Dictionary<XName, string> TopLevelAttributes { get; private set; }

	public int Depth => depth;

	public int FieldCount => columnCount;

	public bool IsClosed => isClosed;

	public int RecordsAffected => -1;

	private XmlaResult CurrentResult
	{
		get
		{
			if (parentReader != null)
			{
				return parentReader.CurrentResult;
			}
			return Results[Results.Count - 1];
		}
	}

	public object this[int index] => GetValue(index);

	public object this[string columnName]
	{
		get
		{
			int ordinal = GetOrdinal(columnName);
			return GetValue(ordinal);
		}
	}

	internal int ParentId
	{
		get
		{
			if (parentReader == null)
			{
				return -1;
			}
			return FieldCount;
		}
	}

	internal XmlaDataReader(XmlReader xmlReader, CommandBehavior commandBehavior = CommandBehavior.Default)
		: this(xmlReader, commandBehavior, isXmlReaderAtRoot: false, null)
	{
	}

	internal XmlaDataReader(XmlReader xmlReader, CommandBehavior commandBehavior, bool isXmlReaderAtRoot, IXmlaDataReaderOwner owner)
	{
		try
		{
			InternalInitialize(xmlReader, commandBehavior, owner);
			if (!isXmlReaderAtRoot)
			{
				XmlaClient.ReadUptoRoot(xmlReader);
			}
			IsAffectedObjects = XmlaClient.IsAffectedObjectsResponseS(xmlReader);
			isMultipleResult = IsAffectedObjects || XmlaClient.IsMultipleResultResponseS(xmlReader);
			Results = new XmlaResultCollection();
			CollectTopLevelAttributes();
			if (XmlaClient.IsRowsetResponseS(xmlReader))
			{
				RowsetName = xmlReader.GetAttribute("name");
				rowsetNames.Add(RowsetName);
				EnsureResultForNewRowset();
				XmlaClient.StartRowsetResponseS(xmlReader);
				LoadResponseSchema();
				return;
			}
			if (XmlaClient.IsMultipleResultResponseS(xmlReader) || XmlaClient.IsAffectedObjectsResponseS(xmlReader))
			{
				XmlaClient.StartElementS(xmlReader, IsAffectedObjects ? "AffectedObjects" : "results", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
				if (XmlaClient.IsRootElementS(xmlReader))
				{
					InternalNextResult(first: true);
					return;
				}
				if (IsAffectedObjects)
				{
					StartEmptyAffectedObjects();
					return;
				}
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Expected at least one root element");
			}
			if (XmlaClient.IsDatasetResponseS(xmlReader))
			{
				throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, string.Format(CultureInfo.InvariantCulture, "Got {0}:{1}", "urn:schemas-microsoft-com:xml-analysis:mddataset", "root"));
			}
			if (!XmlaClient.IsEmptyResultS(xmlReader))
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis:empty", "root", xmlReader.Name));
			}
			XmlaClient.ReadEmptyRootS(xmlReader);
			throw new AdomdUnknownResponseException(XmlaSR.Resultset_IsNotRowset, string.Format(CultureInfo.InvariantCulture, "Unexpected node {0}", xmlReader.Name));
		}
		catch (AdomdUnknownResponseException)
		{
			xmlReader.Close();
			throw;
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			xmlReader.Close();
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			if (this.owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (XmlaException innerException3)
		{
			xmlReader.Close();
			throw new AdomdErrorResponseException(innerException3);
		}
		catch
		{
			if (this.owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw;
		}
	}

	private XmlaDataReader(XmlaDataReader parentReader)
	{
		this.parentReader = parentReader;
		InternalInitialize(parentReader.xmlReader, parentReader.commandBehavior, parentReader.owner);
	}

	private XmlaDataReader(XmlaDataReader parentReader, XmlaDataReader nested)
	{
		xmlReader = nested.xmlReader;
		commandBehavior = nested.commandBehavior & ~CommandBehavior.SequentialAccess;
		owner = nested.owner;
		schemaTable = nested.schemaTable;
		sequentialAccess = false;
		columnCount = nested.columnCount;
		currentColumn = 0;
		dataReady = false;
		columnNameLookup = nested.columnNameLookup;
		columnXmlNameLookup = nested.columnXmlNameLookup;
		depth = nested.depth;
		isClosed = false;
		this.parentReader = nested.parentReader;
		dtStore = nested.dtStore;
		currentRow = -1;
		currentParentRow = nested.currentParentRow;
		rowElement = nested.rowElement;
		rowNamespace = nested.rowNamespace;
		nestedDataReaders = new XmlaDataReader[nested.nestedDataReaders.Length];
		for (int i = 0; i < nested.nestedDataReaders.Length; i++)
		{
			if (nested.nestedDataReaders[i] != null)
			{
				nestedDataReaders[i] = new XmlaDataReader(nested, nested.nestedDataReaders[i]);
			}
			else
			{
				nestedDataReaders[i] = null;
			}
		}
	}

	private void CollectTopLevelAttributes()
	{
		int attributeCount = xmlReader.AttributeCount;
		for (int i = 0; i < attributeCount; i++)
		{
			xmlReader.MoveToNextAttribute();
			if (TopLevelAttributes == null)
			{
				TopLevelAttributes = new Dictionary<XName, string>();
			}
			XName key;
			if (!string.IsNullOrEmpty(xmlReader.NamespaceURI))
			{
				XNamespace xNamespace = xmlReader.NamespaceURI;
				key = xNamespace + xmlReader.LocalName;
			}
			else
			{
				key = xmlReader.LocalName;
			}
			TopLevelAttributes.Add(key, xmlReader.Value);
		}
	}

	public void Dispose()
	{
		Close();
	}

	public void Close()
	{
		ResetCurrentRowCache();
		dataReady = false;
		if (Depth == 0 && xmlReader != null)
		{
			xmlReader.Close();
			if (xmlReader != null)
			{
				((IDisposable)xmlReader).Dispose();
			}
			xmlReader = null;
		}
		isClosed = true;
	}

	public DataTable GetSchemaTable()
	{
		return schemaTable;
	}

	private void StartEmptyAffectedObjects()
	{
		EnsureResultForNewRowset();
		CheckForMessages();
		isMultipleResult = false;
		emptyResult = true;
	}

	private void SkipRootContents()
	{
		do
		{
			IL_0000:
			switch (xmlReader.NodeType)
			{
			case XmlNodeType.Element:
				if (xmlReader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty") || xmlReader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset"))
				{
					return;
				}
				if (CheckForMessages())
				{
					goto IL_0000;
				}
				break;
			case XmlNodeType.EndElement:
				if ((xmlReader.LocalName == "results" || xmlReader.LocalName == "AffectedObjects") && xmlReader.NamespaceURI == "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults")
				{
					return;
				}
				break;
			}
		}
		while (xmlReader.Read());
	}

	private void EnsureResultForNewRowset()
	{
		if (parentReader == null && (!IsAffectedObjects || Results.Count == 0))
		{
			Results.Add(new XmlaResult());
		}
	}

	private bool CheckForMessages()
	{
		XmlaMessageCollection xmlaMessages = null;
		if (!XmlaClient.CheckForMessages(xmlReader, ref xmlaMessages))
		{
			return false;
		}
		XmlaResult currentResult = CurrentResult;
		foreach (XmlaMessage item in (IEnumerable)xmlaMessages)
		{
			currentResult.Messages.Add(item);
		}
		return true;
	}

	private bool InternalNextResult(bool first)
	{
		if (!first)
		{
			InitResultData();
			SkipRootContents();
		}
		if (XmlaClient.IsEmptyResultS(xmlReader))
		{
			if (IsAffectedObjects)
			{
				throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Got an empty result inside AffectedObjects");
			}
			RowsetName = null;
			xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:empty");
			GenerateSchemaForEmptyResult();
			emptyResult = true;
			EnsureResultForNewRowset();
			return true;
		}
		if (xmlReader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset"))
		{
			RowsetName = xmlReader.GetAttribute("name");
			rowsetNames.Add(RowsetName);
			XmlaClient.StartRowsetResponseS(xmlReader);
			LoadResponseSchema();
			dataReady = true;
			emptyResult = false;
			EnsureResultForNewRowset();
			return true;
		}
		if (first)
		{
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, "Expected at least one root element");
		}
		CheckForMessages();
		XmlaClient.EndElementS(xmlReader, IsAffectedObjects ? "AffectedObjects" : "results", "http://schemas.microsoft.com/analysisservices/2003/xmla-multipleresults");
		isMultipleResult = false;
		return false;
	}

	public bool NextResult()
	{
		if (!isMultipleResult)
		{
			return false;
		}
		return InternalNextResult(first: false);
	}

	public bool Read()
	{
		if (parentReader == null || sequentialAccess)
		{
			currentRow = 0;
			ResetCurrentRowCache();
			return InternalRead();
		}
		currentRow++;
		dataReady = currentRow < dtStore.Rows.Count;
		if (dataReady)
		{
			int num = (int)dtStore.Rows[currentRow][ParentId];
			dataReady = num == parentReader.currentRow;
		}
		return dataReady;
	}

	public IDataReader GetData(int ordinal)
	{
		return (IDataReader)GetValue(ordinal);
	}

	public bool GetBoolean(int ordinal)
	{
		return (bool)InternalGetValue(ordinal);
	}

	public byte GetByte(int ordinal)
	{
		return (byte)InternalGetValue(ordinal);
	}

	public long GetBytes(int ordinal, long dataIndex, byte[] buffer, int bufferIndex, int length)
	{
		throw new NotSupportedException();
	}

	public char GetChar(int ordinal)
	{
		return (char)InternalGetValue(ordinal);
	}

	public long GetChars(int ordinal, long dataIndex, char[] buffer, int bufferIndex, int length)
	{
		int num = 0;
		string text = (string)InternalGetValue(ordinal);
		char[] array = text.ToCharArray();
		num = array.Length;
		if (dataIndex > int.MaxValue)
		{
			throw new ArgumentOutOfRangeException("dataIndex", XmlaSR.DataReader_IndexOutOfRange);
		}
		int num2 = (int)dataIndex;
		if (buffer == null)
		{
			return num;
		}
		if (num2 < 0 || num2 >= num)
		{
			return 0L;
		}
		if (num2 < num)
		{
			num = ((num2 + length <= num) ? length : (num - num2));
		}
		Array.Copy(array, num2, buffer, bufferIndex, num);
		return num;
	}

	public string GetDataTypeName(int index)
	{
		return GetFieldType(index).Name;
	}

	public DateTime GetDateTime(int ordinal)
	{
		return (DateTime)Convert.ChangeType(InternalGetValue(ordinal), typeof(DateTime), CultureInfo.InvariantCulture);
	}

	public decimal GetDecimal(int ordinal)
	{
		return (decimal)Convert.ChangeType(InternalGetValue(ordinal), typeof(decimal), CultureInfo.InvariantCulture);
	}

	public double GetDouble(int ordinal)
	{
		return (double)Convert.ChangeType(InternalGetValue(ordinal), typeof(double), CultureInfo.InvariantCulture);
	}

	public Type GetFieldType(int ordinal)
	{
		return (Type)schemaTable.Rows[ordinal]["DataType"];
	}

	public float GetFloat(int ordinal)
	{
		return (float)Convert.ChangeType(InternalGetValue(ordinal), typeof(float), CultureInfo.InvariantCulture);
	}

	public Guid GetGuid(int ordinal)
	{
		return (Guid)Convert.ChangeType(InternalGetValue(ordinal), typeof(Guid), CultureInfo.InvariantCulture);
	}

	public short GetInt16(int ordinal)
	{
		return (short)Convert.ChangeType(InternalGetValue(ordinal), typeof(short), CultureInfo.InvariantCulture);
	}

	public int GetInt32(int ordinal)
	{
		return (int)Convert.ChangeType(InternalGetValue(ordinal), typeof(int), CultureInfo.InvariantCulture);
	}

	public long GetInt64(int ordinal)
	{
		return (long)Convert.ChangeType(InternalGetValue(ordinal), typeof(long), CultureInfo.InvariantCulture);
	}

	public string GetName(int ordinal)
	{
		return (string)schemaTable.Rows[ordinal]["ColumnName"];
	}

	public int GetOrdinal(string name)
	{
		object obj = columnNameLookup[name];
		if (obj == null)
		{
			throw new ArgumentException(XmlaSR.InvalidArgument);
		}
		return (int)obj;
	}

	public string GetString(int ordinal)
	{
		return InternalGetValue(ordinal).ToString();
	}

	public TimeSpan GetTimeSpan(int ordinal)
	{
		return (TimeSpan)Convert.ChangeType(InternalGetValue(ordinal), typeof(TimeSpan), CultureInfo.InvariantCulture);
	}

	public object GetValue(int ordinal)
	{
		object obj = InternalGetValue(ordinal);
		if (FormattersHelpers.GetColumnXsdTypeName(dtStore.Columns[ordinal]) == "xmlDocument")
		{
			ColumnXmlReader columnXmlReader = obj as ColumnXmlReader;
			obj = ((!columnXmlReader.IsDataSet) ? ((IDisposable)columnXmlReader) : ((IDisposable)columnXmlReader.Dataset));
		}
		return obj;
	}

	public XmlaDataReader GetDataReader(int ordinal)
	{
		object obj = InternalGetValue(ordinal);
		return (XmlaDataReader)obj;
	}

	public int GetValues(object[] values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		int num = Math.Min(values.Length, FieldCount);
		for (int i = 0; i < num; i++)
		{
			if (sequentialAccess && nestedDataReaders[i] != null)
			{
				currentColumn = i + 1;
				XmlaDataReader xmlaDataReader = new XmlaDataReader(this, nestedDataReaders[i]);
				xmlaDataReader.currentParentRow = dtStore.Rows.Count;
				while (xmlaDataReader.InternalRead())
				{
				}
				values[i] = xmlaDataReader;
			}
			else
			{
				values[i] = GetValue(i);
				if (sequentialAccess && values[i] is ColumnXmlReader)
				{
					values[i] = new ColumnXmlReader(values[i].ToString());
				}
			}
		}
		return num;
	}

	public bool IsDBNull(int ordinal)
	{
		object value = GetValue(ordinal);
		if (value != null)
		{
			return Convert.IsDBNull(value);
		}
		return true;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	private void InitResultData()
	{
		nestedDataReaders = null;
		schemaTable = CreateSchemaTable();
		currentRow = -1;
	}

	private void InternalInitialize(XmlReader xmlReader, CommandBehavior commandBehavior, IXmlaDataReaderOwner owner)
	{
		this.xmlReader = xmlReader;
		this.commandBehavior = commandBehavior;
		this.owner = owner;
		sequentialAccess = (commandBehavior & CommandBehavior.SequentialAccess) != 0;
		InitResultData();
		depth = 0;
		isClosed = false;
		if (parentReader != null)
		{
			depth = parentReader.Depth + 1;
		}
	}

	private int GetOrdinalFromXmlName(string xmlName)
	{
		object obj = columnXmlNameLookup[xmlName];
		if (obj == null)
		{
			return -1;
		}
		return (int)obj;
	}

	private int GetRowXmlValues(object[] xmlValues)
	{
		int fieldCount = FieldCount;
		for (int i = 0; i < fieldCount; i++)
		{
			xmlValues[i] = SequentialReadXmlValue(i);
		}
		return fieldCount;
	}

	private object SequentialReadXmlValue(int ordinal)
	{
		if (ordinal < currentColumn)
		{
			throw new ArgumentException(XmlaSR.NonSequentialColumnAccessError, "ordinal");
		}
		if (ordinal >= FieldCount)
		{
			throw new ArgumentOutOfRangeException("ordinal");
		}
		try
		{
			currentColumn = ordinal + 1;
			object result = null;
			while (xmlReader.IsStartElement() && xmlReader.Depth == readersXmlDepth)
			{
				int ordinalFromXmlName = GetOrdinalFromXmlName(xmlReader.LocalName);
				if (ordinalFromXmlName == -1)
				{
					FormattersHelpers.CheckException(xmlReader);
					throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Unexpected element {0}", xmlReader.Name));
				}
				bool flag = false;
				bool skipElements = false;
				if (FormattersHelpers.GetColumnXsdTypeName(dtStore.Columns[ordinalFromXmlName]) == "xmlDocument")
				{
					flag = true;
					skipElements = ((XmlaReader)xmlReader).SkipElements;
					((XmlaReader)xmlReader).SkipElements = false;
				}
				try
				{
					FormattersHelpers.CheckException(xmlReader);
				}
				finally
				{
					if (flag)
					{
						((XmlaReader)xmlReader).SkipElements = skipElements;
					}
				}
				if (ordinalFromXmlName == ordinal)
				{
					if (!FormattersHelpers.IsNullContentElement(xmlReader))
					{
						result = ReadColumnValue(ordinal);
					}
					else
					{
						xmlReader.Skip();
					}
					break;
				}
				if (ordinalFromXmlName >= ordinal)
				{
					break;
				}
				string name = xmlReader.Name;
				while (xmlReader.IsStartElement(name))
				{
					xmlReader.Skip();
				}
			}
			return result;
		}
		catch (AdomdUnknownResponseException)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw;
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			if (owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (XmlaException innerException3)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw new AdomdErrorResponseException(innerException3);
		}
		catch
		{
			if (owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw;
		}
	}

	private object ReadColumnValue(int ordinal)
	{
		Type type = FormattersHelpers.GetElementType(xmlReader, "http://www.w3.org/2001/XMLSchema-instance", (Type)null);
		if (type == null)
		{
			type = GetFieldType(ordinal);
		}
		XmlaDataReader xmlaDataReader = nestedDataReaders[ordinal];
		object obj;
		if (xmlaDataReader == null)
		{
			string columnXsdTypeName = FormattersHelpers.GetColumnXsdTypeName(dtStore.Columns[ordinal]);
			bool flag = columnXsdTypeName == "xmlDocument";
			bool isArray = type.IsArray && columnXsdTypeName != "base64Binary";
			if (!sequentialAccess)
			{
				obj = FormattersHelpers.ReadRowsetProperty(xmlReader, xmlReader.LocalName, xmlReader.LookupNamespace(xmlReader.Prefix), type, throwOnInlineError: false, isArray, convertToLocalTime: false);
				if (flag)
				{
					string strIn = obj as string;
					ColumnXmlReader columnXmlReader = new ColumnXmlReader(strIn);
					obj = columnXmlReader;
				}
			}
			else if (flag)
			{
				ColumnXmlReader columnXmlReader2 = new ColumnXmlReader(xmlReader, xmlReader.LocalName, xmlReader.NamespaceURI);
				obj = columnXmlReader2;
			}
			else
			{
				obj = FormattersHelpers.ReadRowsetProperty(xmlReader, xmlReader.LocalName, xmlReader.NamespaceURI, type, throwOnInlineError: false, isArray, convertToLocalTime: false);
			}
		}
		else if (sequentialAccess)
		{
			obj = xmlaDataReader;
		}
		else
		{
			if (xmlaDataReader.IsClosed)
			{
				xmlaDataReader.ReOpen();
			}
			int count = xmlaDataReader.dtStore.Rows.Count;
			xmlaDataReader.currentParentRow = dtStore.Rows.Count;
			while (xmlaDataReader.InternalRead())
			{
			}
			obj = count;
		}
		return obj;
	}

	private void ThrowIfInlineError(object columnValue)
	{
		if (columnValue is XmlaError)
		{
			throw new AdomdErrorResponseException((XmlaError)columnValue);
		}
	}

	private bool BeginNewRow()
	{
		try
		{
			if (xmlReader.IsStartElement(rowElement, rowNamespace))
			{
				readersXmlDepth = xmlReader.Depth + 1;
				xmlReader.ReadStartElement();
				currentColumn = 0;
				return true;
			}
			FormattersHelpers.CheckException(xmlReader);
			return false;
		}
		catch (AdomdUnknownResponseException)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw;
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			if (owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (XmlaException innerException3)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw new AdomdErrorResponseException(innerException3);
		}
		catch
		{
			if (owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw;
		}
	}

	private void CompletePreviousRow()
	{
		try
		{
			if (xmlReader.IsStartElement(rowElement, rowNamespace))
			{
				return;
			}
			while (xmlReader.IsStartElement() && xmlReader.Depth == readersXmlDepth)
			{
				if (xmlReader.IsEmptyElement)
				{
					FormattersHelpers.CheckException(xmlReader);
				}
				int ordinalFromXmlName = GetOrdinalFromXmlName(xmlReader.LocalName);
				if (ordinalFromXmlName == -1)
				{
					throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Unexpected element {0}", xmlReader.Name));
				}
				xmlReader.Skip();
			}
			currentColumn = FieldCount;
			if (xmlReader.MoveToContent() == XmlNodeType.EndElement && xmlReader.LocalName == rowElement && xmlReader.NamespaceURI == rowNamespace)
			{
				xmlReader.ReadEndElement();
			}
		}
		catch (AdomdUnknownResponseException)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw;
		}
		catch (AdomdConnectionException)
		{
			throw;
		}
		catch (XmlException innerException)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException);
		}
		catch (IOException innerException2)
		{
			if (owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw new AdomdConnectionException(XmlaSR.ConnectionBroken, innerException2);
		}
		catch (XmlaException innerException3)
		{
			if (xmlReader != null)
			{
				xmlReader.Close();
			}
			throw new AdomdErrorResponseException(innerException3);
		}
		catch
		{
			if (owner != null)
			{
				owner.CloseConnection(endSession: false);
			}
			throw;
		}
	}

	private DataTable CreateSchemaTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		for (int i = 0; i < 18; i++)
		{
			dataTable.Columns.Add(schemaTableColumnNames[i], schemaTableColumnTypes[i]);
		}
		return dataTable;
	}

	private void GenerateSchemaForEmptyResult()
	{
		columnCount = 0;
		dtStore = new DataTable();
		dtStore.Locale = CultureInfo.InvariantCulture;
	}

	private void LoadResponseSchema()
	{
		FormattersHelpers.ColumnDefinitionDelegate definitionDelegate = ColumnDef;
		FormattersHelpers.LoadSchema(xmlReader, definitionDelegate, requirePrePostInit: true);
	}

	private object ColumnDef(int ordinal, string name, string colNamespace, string caption, Type type, bool isNested, object parent, string strColumnXsdType)
	{
		switch (ordinal)
		{
		case -1:
			columnCount = (int)parent;
			dtStore = new DataTable();
			dtStore.Locale = CultureInfo.InvariantCulture;
			if (nestedDataReaders == null)
			{
				nestedDataReaders = new XmlaDataReader[columnCount];
			}
			return null;
		case -2:
			if (parentReader != null)
			{
				dtStore.Columns.Add(string.Empty, currentRow.GetType());
			}
			return null;
		default:
		{
			Type type2 = type;
			FormattersHelpers.ColumnDefinitionDelegate result = null;
			if (strColumnXsdType == "xmlDocument")
			{
				type2 = typeof(object);
			}
			if (isNested)
			{
				type2 = typeof(XmlaDataReader);
				nestedDataReaders[ordinal] = new XmlaDataReader(this);
				nestedDataReaders[ordinal].rowElement = name;
				nestedDataReaders[ordinal].rowNamespace = colNamespace;
				result = nestedDataReaders[ordinal].ColumnDef;
			}
			DataRow dataRow = schemaTable.NewRow();
			columnXmlNameLookup[name] = ordinal;
			columnNameLookup[caption] = ordinal;
			dataRow["ColumnName"] = caption;
			dataRow["ColumnOrdinal"] = ordinal;
			dataRow["ColumnSize"] = 0;
			if (type2 == typeof(decimal))
			{
				dataRow["NumericPrecision"] = 19;
				dataRow["NumericScale"] = 4;
			}
			else
			{
				dataRow["NumericPrecision"] = 0;
				dataRow["NumericScale"] = 0;
			}
			dataRow["DataType"] = type2;
			dataRow["ProviderType"] = type2;
			dataRow["IsLong"] = false;
			dataRow["AllowDBNull"] = true;
			dataRow["IsReadOnly"] = true;
			dataRow["IsRowVersion"] = false;
			dataRow["IsUnique"] = false;
			dataRow["IsKeyColumn"] = false;
			dataRow["IsAutoIncrement"] = false;
			dataRow["BaseSchemaName"] = null;
			dataRow["BaseCatalogName"] = null;
			dataRow["BaseTableName"] = null;
			dataRow["BaseColumnName"] = null;
			schemaTable.Rows.Add(dataRow);
			if (isNested)
			{
				dtStore.Columns.Add(name, currentRow.GetType());
			}
			else
			{
				DataColumn column = dtStore.Columns.Add(name, typeof(object));
				FormattersHelpers.SetColumnXsdTypeName(column, strColumnXsdType);
			}
			return result;
		}
		}
	}

	private bool InternalRead()
	{
		if (isClosed)
		{
			throw new InvalidOperationException(XmlaSR.DataReaderClosedError);
		}
		if (xmlReader == null || xmlReader.ReadState == ReadState.Closed)
		{
			throw new InvalidOperationException();
		}
		if (emptyResult)
		{
			XmlaClient.CheckForException(xmlReader, null, throwIfError: true);
			return false;
		}
		if (dataReady)
		{
			CompletePreviousRow();
		}
		dataReady = BeginNewRow();
		if (dataReady)
		{
			if (!sequentialAccess)
			{
				int num = FieldCount;
				if (parentReader != null)
				{
					num++;
				}
				object[] array = new object[num];
				GetRowXmlValues(array);
				if (parentReader != null)
				{
					array[ParentId] = currentParentRow;
				}
				dtStore.Rows.Add(array);
			}
		}
		else if (Depth == 0)
		{
			XmlaClient.EndRowsetResponseS(xmlReader);
		}
		return dataReady;
	}

	private void ResetCurrentRowCache()
	{
		try
		{
			if (dtStore != null)
			{
				dtStore.Rows.Clear();
			}
			if (nestedDataReaders == null)
			{
				return;
			}
			for (int i = 0; i < FieldCount; i++)
			{
				if (nestedDataReaders[i] != null)
				{
					nestedDataReaders[i].ResetCurrentRowCache();
				}
			}
		}
		catch (NullReferenceException)
		{
		}
	}

	private void ReOpen()
	{
		if (IsClosed)
		{
			isClosed = false;
		}
	}

	private object InternalGetValue(int ordinal)
	{
		if (isClosed)
		{
			throw new InvalidOperationException(XmlaSR.DataReaderClosedError);
		}
		if (!dataReady)
		{
			throw new InvalidOperationException(XmlaSR.DataReaderInvalidRowError);
		}
		if (xmlReader == null || xmlReader.ReadState == ReadState.Closed)
		{
			throw new InvalidOperationException();
		}
		if (ordinal < 0 || ordinal >= FieldCount)
		{
			throw new ArgumentOutOfRangeException("ordinal");
		}
		object obj;
		if (sequentialAccess)
		{
			obj = SequentialReadXmlValue(ordinal);
		}
		else
		{
			DataRow dataRow = dtStore.Rows[currentRow];
			if (nestedDataReaders[ordinal] == null)
			{
				obj = null;
				if (!(dataRow[ordinal] is DBNull))
				{
					obj = dataRow[ordinal];
				}
			}
			else
			{
				int num = 0;
				if (!(dataRow[ordinal] is DBNull))
				{
					num = (int)dataRow[ordinal];
				}
				XmlaDataReader xmlaDataReader = nestedDataReaders[ordinal];
				xmlaDataReader.currentRow = num - 1;
				obj = xmlaDataReader;
			}
		}
		ThrowIfInlineError(obj);
		if (obj is XmlaDataReader)
		{
			XmlaDataReader xmlaDataReader2 = obj as XmlaDataReader;
			if (xmlaDataReader2.IsClosed)
			{
				xmlaDataReader2.ReOpen();
			}
		}
		return obj;
	}
}
