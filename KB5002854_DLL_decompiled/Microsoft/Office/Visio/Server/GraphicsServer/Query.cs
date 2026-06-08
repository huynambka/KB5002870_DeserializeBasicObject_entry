using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class Query
{
	private const int InvalidId = -1;

	private const string RecordsetElement = "DataRecordset";

	private const string RecordsetIdAttribute = "ID";

	private const string RecordsetConnectionIdAttribute = "ConnectionID";

	private const string RecordsetQueryAttribute = "Command";

	private const string RecordsetPagesAttribute = "Pages";

	private const string RecordsetRowOrderAttribute = "RowOrder";

	private const string PrimaryKeyXPath = "PrimaryKeys/PrimaryKey";

	private const string RecordsetPrimaryKeysElement = "PrimaryKeys";

	private const string RecordsetPrimaryKeyElement = "PrimaryKey";

	private const string RecordsetPrimaryKeyAttribute = "Key";

	private const string ColumnXPath = "DataColumns/DataColumn";

	private const string RecordsetColumnsElement = "DataColumns";

	private const string RecordsetColumnElement = "DataColumn";

	private const string RecordsetColumnNameAttribute = "Name";

	private const string RecordsetColumnDisplayNameAttribute = "DisplayName";

	private const string RecordsetColumnTypeAttribute = "Type";

	private int queryId = -1;

	private int connectionId = -1;

	private string recordsetName;

	private string commandText;

	private string pageNumbers;

	private string sortCriteria;

	private bool isRowOrder;

	private StringCollection primaryKeys = new StringCollection();

	private Dictionary<string, Column> columns = new Dictionary<string, Column>();

	private Dictionary<string, string> columnNamesMap = new Dictionary<string, string>();

	internal Dictionary<string, Column> Columns => columns;

	internal int ConnectionId => connectionId;

	internal string CommandText => commandText;

	internal bool IsRowOrder => isRowOrder;

	internal int QueryId => queryId;

	internal string RecordsetName => recordsetName;

	internal string SortCriteria
	{
		get
		{
			return sortCriteria;
		}
		set
		{
			sortCriteria = value;
		}
	}

	public string GetMappedColumnName(string displayName)
	{
		if (columnNamesMap.Count == 0)
		{
			return displayName;
		}
		try
		{
			return columnNamesMap[displayName];
		}
		catch (KeyNotFoundException)
		{
			return displayName;
		}
	}

	internal void Load(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601783u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Query.Load");
		XPathNavigator navigator2 = navigator.Clone();
		ReadPrimaryKeys(navigator2);
		ReadColumnData(navigator2);
		ReadQueryData(navigator2);
	}

	internal DataSet GetDataStructure()
	{
		ULS.SendTraceTag(1647601784u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Query.GetDataStructure");
		if (columns.Values.Count == 0)
		{
			throw new InvalidOperationException();
		}
		DataSet dataSet = new DataSet();
		try
		{
			dataSet.Locale = CultureInfo.InvariantCulture;
			DataTable dataTable = new DataTable();
			dataSet.Tables.Add(dataTable);
			dataTable.Locale = CultureInfo.InvariantCulture;
			System.Data.DataColumn dataColumn = null;
			foreach (Column value in columns.Values)
			{
				dataColumn = new System.Data.DataColumn(value.Name);
				dataTable.Columns.Add(dataColumn);
			}
			DataSet result = dataSet;
			dataSet = null;
			return result;
		}
		finally
		{
			dataSet?.Dispose();
		}
	}

	internal bool IsUsedInPage(int pageNumber)
	{
		if (string.IsNullOrEmpty(pageNumbers))
		{
			return true;
		}
		char[] separator = new char[1] { ',' };
		string[] array = pageNumbers.Split(separator);
		string[] array2 = array;
		foreach (string s in array2)
		{
			if (int.TryParse(s, out var result) && pageNumber == result)
			{
				return true;
			}
		}
		return false;
	}

	private void ReadColumnData(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601785u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Query.ReadColumnData");
		if (!navigator.Name.Equals("DataRecordset", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(909209908u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Invalid context node while reading column data");
			throw new InvalidOperationException();
		}
		XPathNodeIterator xPathNodeIterator = navigator.Select("DataColumns/DataColumn");
		XmlDataRetriever xmlDataRetriever = new XmlDataRetriever();
		while (xPathNodeIterator.MoveNext())
		{
			xmlDataRetriever.Current = xPathNodeIterator.Current;
			string attribute = xmlDataRetriever.GetAttribute("Name");
			string attribute2 = xmlDataRetriever.GetAttribute("DisplayName");
			string attribute3 = xmlDataRetriever.GetAttribute("Type");
			if (Column.TryConvert((AdoDataType)Enum.ToObject(typeof(AdoDataType), Convert.ToInt32(attribute3, CultureInfo.InvariantCulture)), out var visioDataType))
			{
				VisioDataType type = visioDataType;
				bool isPrimaryKey = primaryKeys.Contains(attribute);
				lock (((ICollection)columns).SyncRoot)
				{
					columns.Add(attribute, new Column(attribute, attribute2, type, isPrimaryKey));
					if (!attribute.Equals(attribute2))
					{
						columnNamesMap.Add(attribute2, attribute);
					}
				}
				continue;
			}
			ULS.SendTraceTag(909210166u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.High, "Failed to convert ADO column data type {0} to Visio data type {1}", attribute3, visioDataType);
			throw new InvalidOperationException();
		}
	}

	private void ReadPrimaryKeys(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601786u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Query.ReadPrimaryKeys");
		if (!navigator.Name.Equals("DataRecordset", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(909210423u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Incorrect context node while reading primary keys");
			throw new InvalidOperationException();
		}
		XPathNodeIterator xPathNodeIterator = navigator.Select("PrimaryKeys/PrimaryKey");
		XmlDataRetriever xmlDataRetriever = new XmlDataRetriever();
		while (xPathNodeIterator.MoveNext())
		{
			xmlDataRetriever.Current = xPathNodeIterator.Current;
			string attribute = xmlDataRetriever.GetAttribute("Key");
			primaryKeys.Add(attribute);
		}
	}

	private void ReadQueryData(XPathNavigator navigator)
	{
		ULS.SendTraceTag(1647601968u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Query.ReadQueryData");
		if (!navigator.Name.Equals("DataRecordset", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(909210476u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Incorrect context node while reading query data");
			throw new InvalidOperationException();
		}
		XmlDataRetriever xmlDataRetriever = new XmlDataRetriever(navigator);
		queryId = Convert.ToInt32(xmlDataRetriever.GetAttribute("ID"), CultureInfo.InvariantCulture);
		connectionId = Convert.ToInt32(xmlDataRetriever.GetAttribute("ConnectionID"), CultureInfo.InvariantCulture);
		commandText = xmlDataRetriever.GetAttribute("Command");
		xmlDataRetriever.TryGetAttribute("Pages", out pageNumbers);
		if (xmlDataRetriever.TryGetAttribute("RowOrder", out var attributeValue))
		{
			isRowOrder = Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture) > 0;
		}
		else
		{
			isRowOrder = false;
		}
	}

	internal void Load(DataRecordset dataRecordset)
	{
		ULS.SendTraceTag(263571u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering Query.Load");
		foreach (PrimaryKeyEntry primaryKeyDatum in dataRecordset.PrimaryKeyData)
		{
			primaryKeys.Add(primaryKeyDatum.ColumnNameID);
		}
		foreach (Microsoft.Office.Visio.Server.Model.DataColumn value in dataRecordset.DataColumns.Values)
		{
			string nameID = value.NameID;
			string label = value.Label;
			VisioDataType dataType = (VisioDataType)value.DataType;
			bool isPrimaryKey = primaryKeys.Contains(nameID);
			lock (((ICollection)columns).SyncRoot)
			{
				columns.Add(nameID, new Column(nameID, label, dataType, isPrimaryKey));
				if (!nameID.Equals(label))
				{
					columnNamesMap.Add(label, nameID);
				}
			}
		}
		checked
		{
			queryId = (int)dataRecordset.ID;
			connectionId = (int)dataRecordset.Connection.ID;
			commandText = dataRecordset.Command;
			recordsetName = dataRecordset.Name;
			if (string.IsNullOrEmpty(commandText))
			{
				commandText = dataRecordset.Connection.Command;
			}
			isRowOrder = dataRecordset.RefreshKeyType == RefreshKeyTypes.RowOrder;
		}
	}
}
