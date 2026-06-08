using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class MDDatasetFormatter : ResultsetFormatter
{
	private class DataSetFormatterAxis : IDSFDataSet, ICollection, IEnumerable
	{
		private ArrayList tables;

		private Dictionary<string, DataTable> hash;

		private string name;

		public string DataSetName => name;

		int ICollection.Count => tables.Count;

		DataTable IDSFDataSet.this[int index] => (DataTable)tables[index];

		DataTable IDSFDataSet.this[string index] => hash[index];

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => tables.SyncRoot;

		internal DataSetFormatterAxis(string datasetName)
		{
			name = datasetName;
			tables = new ArrayList();
			hash = new Dictionary<string, DataTable>(StringComparer.OrdinalIgnoreCase);
		}

		internal int AddTable(DataTable table)
		{
			if (hash.ContainsKey(table.TableName))
			{
				throw new AdomdUnknownResponseException(SR.DatasetResponse_HierarchyWithSameNameOnSameAxis(table.TableName, name), "");
			}
			tables.Add(table);
			hash[table.TableName] = table;
			return tables.Count - 1;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return tables.GetEnumerator();
		}

		bool IDSFDataSet.Contains(string tableName)
		{
			return hash.ContainsKey(tableName);
		}

		void ICollection.CopyTo(Array array, int index)
		{
			tables.CopyTo(array, index);
		}
	}

	private class DataSetFormatterAxisCollection : IDSFAxisCollection, ICollection, IEnumerable
	{
		private ArrayList collection;

		public IDSFDataSet this[int index] => (IDSFDataSet)collection[index];

		int ICollection.Count => collection.Count;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => collection.SyncRoot;

		internal DataSetFormatterAxisCollection()
		{
			collection = new ArrayList();
		}

		internal int Add(IDSFDataSet set)
		{
			return collection.Add(set);
		}

		void ICollection.CopyTo(Array array, int index)
		{
			collection.CopyTo(array, index);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return collection.GetEnumerator();
		}
	}

	private const string dataSetNamespace = "urn:schemas-microsoft-com:xml-analysis:mddataset";

	private const string xsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

	private const string ddlNamespace = "http://schemas.microsoft.com/analysisservices/2003/engine";

	private const string olapInfoElement = "OlapInfo";

	private const string axesInfoElement = "AxesInfo";

	private const string axisInfoElement = "AxisInfo";

	private const string hierarchyInfoElement = "HierarchyInfo";

	private const string elementCellInfo = "CellInfo";

	private const string slicerAxisName = "SlicerAxis";

	private const string axesElement = "Axes";

	private const string axisElement = "Axis";

	private const string tuplesElement = "Tuples";

	private const string tupleElement = "Tuple";

	private const string memberElement = "Member";

	private const string cellDataElement = "CellData";

	private const string cellElement = "Cell";

	internal const string cubeInfoElement = "CubeInfo";

	internal const string cubeElement = "Cube";

	internal const string cubeNameElement = "CubeName";

	internal const string lastDataUpdateElement = "LastDataUpdate";

	internal const string lastSchemaUpdateElement = "LastSchemaUpdate";

	private const string nameAtribute = "name";

	private const string hierarchyAttribute = "Hierarchy";

	internal const string cellOrdinalAttribute = "CellOrdinal";

	internal const string valueProperty = "Value";

	internal const string frmValueProperty = "FmtValue";

	internal const string uniqueNameProperty = "UName";

	internal const string levelNameProperty = "LName";

	internal const string levelNumberProperty = "LNum";

	internal const string captionProperty = "Caption";

	internal const string parentProperty = "Parent";

	internal const string descriptionProperty = "Description";

	internal const string displayInfoProperty = "DisplayInfo";

	internal const string MemberPropertiesIndexMapProp = "MemberProperties";

	private DataSetFormatterAxis filterAxis;

	private DataSetFormatterAxisCollection axesList;

	private DataTable cellTable;

	private DataTable cubesInfos;

	internal IDSFAxisCollection AxesList => axesList;

	internal DataTable CellTable => cellTable;

	internal IDSFDataSet FilterAxis => filterAxis;

	internal DataTable CubesInfos => cubesInfos;

	internal string CubeName
	{
		get
		{
			if (cubesInfos == null || cubesInfos.Rows.Count == 0)
			{
				return null;
			}
			return cubesInfos.Rows[0]["CubeName"] as string;
		}
	}

	internal MDDatasetFormatter()
	{
		axesList = new DataSetFormatterAxisCollection();
	}

	public void ReadMDDataset(XmlReader reader)
	{
		if (reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
		{
			ReadXSD(reader);
		}
		if (reader.IsStartElement("OlapInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			ReadOlapInfo(reader);
		}
		ReadMembers(reader);
		ReadCells(reader);
	}

	private void ReadMembers(XmlReader reader)
	{
		if (!reader.IsStartElement("Axes", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			if (reader.IsEmptyElement)
			{
				FormattersHelpers.CheckException(reader);
			}
			return;
		}
		if (reader.IsEmptyElement)
		{
			FormattersHelpers.CheckException(reader);
			reader.Skip();
			return;
		}
		BeginLoadAxisTables();
		reader.ReadStartElement("Axes", "urn:schemas-microsoft-com:xml-analysis:mddataset");
		int num = 0;
		while (reader.IsStartElement("Axis", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			string attribute = reader.GetAttribute("name");
			reader.ReadStartElement();
			IDSFDataSet iDSFDataSet = ((!(attribute != "SlicerAxis")) ? filterAxis : axesList[num++]);
			reader.MoveToContent();
			if (!reader.IsEmptyElement)
			{
				reader.ReadStartElement("Tuples", "urn:schemas-microsoft-com:xml-analysis:mddataset");
				while (reader.IsStartElement("Tuple", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
				{
					reader.ReadStartElement();
					while (reader.IsStartElement("Member", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
					{
						DataTable dataTable = iDSFDataSet[reader.GetAttribute("Hierarchy")];
						reader.ReadStartElement();
						DataRow dataRow = dataTable.NewRow();
						DataColumnCollection columns = dataTable.Columns;
						while (reader.IsStartElement())
						{
							FormattersHelpers.CheckException(reader);
							DataColumn dataColumn = columns[reader.Name];
							if (dataColumn == null)
							{
								throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Unexpected element {0}", reader.Name));
							}
							if (!FormattersHelpers.IsNullContentElement(reader))
							{
								Type elementType = FormattersHelpers.GetElementType(reader, "http://www.w3.org/2001/XMLSchema-instance", dataColumn);
								dataRow[dataColumn] = FormattersHelpers.ReadDataSetProperty(reader, elementType);
							}
							else
							{
								reader.Skip();
							}
						}
						dataTable.Rows.Add(dataRow);
						reader.ReadEndElement();
					}
					FormattersHelpers.CheckException(reader);
					reader.ReadEndElement();
				}
				FormattersHelpers.CheckException(reader);
				reader.ReadEndElement();
			}
			else
			{
				FormattersHelpers.CheckException(reader);
				reader.ReadStartElement();
			}
			reader.ReadEndElement();
		}
		FormattersHelpers.CheckException(reader);
		reader.ReadEndElement();
		EndLoadAxisTables();
	}

	private void BeginLoadAxisTables()
	{
		foreach (IDSFDataSet item in (IEnumerable)axesList)
		{
			foreach (DataTable item2 in item)
			{
				item2.BeginLoadData();
			}
		}
		if (filterAxis == null)
		{
			return;
		}
		foreach (DataTable item3 in (IEnumerable)filterAxis)
		{
			item3.BeginLoadData();
		}
	}

	private void EndLoadAxisTables()
	{
		foreach (IDSFDataSet item in (IEnumerable)axesList)
		{
			foreach (DataTable item2 in item)
			{
				item2.EndLoadData();
			}
		}
		if (filterAxis == null)
		{
			return;
		}
		foreach (DataTable item3 in (IEnumerable)filterAxis)
		{
			item3.EndLoadData();
		}
	}

	private void ReadXSD(XmlReader reader)
	{
		reader.Skip();
	}

	private void ReadOlapInfo(XmlReader reader)
	{
		reader.ReadStartElement();
		ReadCubeInfo(reader);
		ReadAxesInfo(reader);
		ReadCellInfo(reader);
		reader.ReadEndElement();
	}

	private void ReadAxesInfo(XmlReader reader)
	{
		reader.MoveToContent();
		if (reader.IsEmptyElement)
		{
			FormattersHelpers.CheckException(reader);
			if (reader.IsStartElement("AxesInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
			{
				reader.Skip();
			}
			return;
		}
		reader.ReadStartElement("AxesInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset");
		while (reader.IsStartElement("AxisInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			DataSetFormatterAxis dataSetFormatterAxis = new DataSetFormatterAxis(reader.GetAttribute("name"));
			if (!reader.IsEmptyElement)
			{
				reader.ReadStartElement();
				while (reader.IsStartElement("HierarchyInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
				{
					DataTable dataTable = new DataTable(reader.GetAttribute("name"));
					dataTable.Locale = CultureInfo.InvariantCulture;
					dataSetFormatterAxis.AddTable(dataTable);
					Collection<int> collection = new Collection<int>();
					dataTable.ExtendedProperties["MemberProperties"] = collection;
					reader.ReadStartElement();
					DataColumnCollection columns = dataTable.Columns;
					while (reader.IsStartElement())
					{
						FormattersHelpers.CheckException(reader);
						try
						{
							DataColumn dataColumn = new DataColumn(reader.Name, typeof(object));
							dataColumn.Namespace = reader.NamespaceURI;
							FormattersHelpers.SetColumnType(dataColumn, FormattersHelpers.GetElementType(reader));
							dataColumn.Caption = reader.GetAttribute("name");
							columns.Add(dataColumn);
							collection.Add(columns.Count - 1);
						}
						catch (DuplicateNameException)
						{
							collection.Add(columns.IndexOf(reader.Name));
						}
						reader.Skip();
					}
					reader.ReadEndElement();
				}
				FormattersHelpers.CheckException(reader);
				reader.ReadEndElement();
			}
			else
			{
				FormattersHelpers.CheckException(reader);
				reader.Skip();
			}
			if ("SlicerAxis" == dataSetFormatterAxis.DataSetName)
			{
				filterAxis = dataSetFormatterAxis;
			}
			else
			{
				axesList.Add(dataSetFormatterAxis);
			}
		}
		FormattersHelpers.CheckException(reader);
		reader.ReadEndElement();
	}

	private void ReadCellInfo(XmlReader reader)
	{
		cellTable = new DataTable();
		cellTable.Locale = CultureInfo.InvariantCulture;
		Collection<int> collection = new Collection<int>();
		cellTable.ExtendedProperties["MemberProperties"] = collection;
		DataColumn dataColumn = new DataColumn("CellOrdinal", typeof(int));
		dataColumn.Caption = "CellOrdinal";
		dataColumn.Namespace = "urn:schemas-microsoft-com:xml-analysis:mddataset";
		cellTable.Columns.Add(dataColumn);
		collection.Add(cellTable.Columns.Count - 1);
		reader.MoveToContent();
		if (reader.IsEmptyElement)
		{
			FormattersHelpers.CheckException(reader);
			if (reader.IsStartElement("CellInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
			{
				reader.Skip();
				return;
			}
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Expected element {0}:{1}, got {2}", "urn:schemas-microsoft-com:xml-analysis:mddataset", "CellInfo", reader.Name));
		}
		reader.ReadStartElement("CellInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset");
		while (reader.IsStartElement())
		{
			FormattersHelpers.CheckException(reader);
			if (reader.Name != "CellOrdinal" || reader.NamespaceURI != "urn:schemas-microsoft-com:xml-analysis:mddataset")
			{
				try
				{
					dataColumn = new DataColumn(reader.Name, typeof(object));
					dataColumn.Namespace = reader.NamespaceURI;
					FormattersHelpers.SetColumnType(dataColumn, FormattersHelpers.GetElementType(reader));
					dataColumn.Caption = reader.GetAttribute("name");
					cellTable.Columns.Add(dataColumn);
					collection.Add(cellTable.Columns.Count - 1);
				}
				catch (DuplicateNameException)
				{
					collection.Add(cellTable.Columns.IndexOf(reader.Name));
				}
			}
			reader.Skip();
		}
		reader.ReadEndElement();
	}

	private void ReadCubeInfo(XmlReader reader)
	{
		if (!reader.IsStartElement("CubeInfo", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			FormattersHelpers.CheckException(reader);
			return;
		}
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			return;
		}
		reader.ReadStartElement();
		CreateCubesInfosTable();
		DataRow dataRow = null;
		cubesInfos.BeginLoadData();
		while (reader.IsStartElement("Cube", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			reader.ReadStartElement();
			dataRow = cubesInfos.NewRow();
			if (reader.IsStartElement("CubeName", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
			{
				dataRow["CubeName"] = FormattersHelpers.ReadDataSetProperty(reader, typeof(string));
			}
			if (reader.IsStartElement("LastDataUpdate", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				dataRow["LastDataUpdate"] = GetDateTimeIfValid(reader);
			}
			if (reader.IsStartElement("LastSchemaUpdate", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				dataRow["LastSchemaUpdate"] = GetDateTimeIfValid(reader);
			}
			cubesInfos.Rows.Add(dataRow);
			FormattersHelpers.CheckException(reader);
			reader.ReadEndElement();
		}
		cubesInfos.EndLoadData();
		FormattersHelpers.CheckException(reader);
		reader.ReadEndElement();
	}

	private void ReadCells(XmlReader reader)
	{
		if (!reader.IsStartElement("CellData", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			if (reader.IsEmptyElement)
			{
				FormattersHelpers.CheckException(reader);
			}
			return;
		}
		if (reader.IsEmptyElement)
		{
			FormattersHelpers.CheckException(reader);
			reader.Skip();
			return;
		}
		cellTable.BeginLoadData();
		DataColumn column = cellTable.Columns["CellOrdinal"];
		reader.ReadStartElement("CellData", "urn:schemas-microsoft-com:xml-analysis:mddataset");
		while (reader.IsStartElement("Cell", "urn:schemas-microsoft-com:xml-analysis:mddataset"))
		{
			DataRow dataRow = cellTable.NewRow();
			string attribute = reader.GetAttribute("CellOrdinal");
			dataRow[column] = XmlConvert.ToInt32(attribute);
			if (!reader.IsEmptyElement)
			{
				reader.ReadStartElement();
				while (reader.IsStartElement())
				{
					FormattersHelpers.CheckException(reader);
					DataColumn dataColumn = cellTable.Columns[reader.Name];
					if (dataColumn != null)
					{
						if (!FormattersHelpers.IsNullContentElement(reader))
						{
							Type elementType = FormattersHelpers.GetElementType(reader, "http://www.w3.org/2001/XMLSchema-instance", dataColumn);
							dataRow[dataColumn] = FormattersHelpers.ReadDataSetProperty(reader, elementType);
						}
						else
						{
							reader.Skip();
						}
						continue;
					}
					throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, string.Format(CultureInfo.InvariantCulture, "Unexpected element {0}", reader.Name));
				}
				reader.ReadEndElement();
			}
			else
			{
				FormattersHelpers.CheckException(reader);
				reader.ReadStartElement();
			}
			cellTable.Rows.Add(dataRow);
		}
		FormattersHelpers.CheckException(reader);
		reader.ReadEndElement();
		cellTable.EndLoadData();
	}

	private void CreateCubesInfosTable()
	{
		cubesInfos = new DataTable();
		cubesInfos.Locale = CultureInfo.InvariantCulture;
		cubesInfos.Columns.Add("CubeName", typeof(string));
		cubesInfos.Columns.Add("LastSchemaUpdate", typeof(DateTime));
		cubesInfos.Columns.Add("LastDataUpdate", typeof(DateTime));
		cubesInfos.Columns[1].DateTimeMode = DataSetDateTime.Local;
		cubesInfos.Columns[2].DateTimeMode = DataSetDateTime.Local;
	}

	private static object GetDateTimeIfValid(XmlReader reader)
	{
		object result = DBNull.Value;
		try
		{
			result = ((DateTime)FormattersHelpers.ReadDataSetProperty(reader, typeof(DateTime))).ToLocalTime();
		}
		catch (ArgumentNullException)
		{
		}
		catch (FormatException)
		{
		}
		return result;
	}
}
