using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class AdoConversionHelper
{
	[Serializable]
	internal sealed class TableMappingsHelper
	{
		private StringDictionary _tableParentTableNamePair;

		internal TableMappingsHelper()
		{
			_tableParentTableNamePair = new StringDictionary();
		}

		internal void AddTableParentTablePair(string table, string parentTable)
		{
			_tableParentTableNamePair.Add(table, parentTable);
		}

		internal string FindParentTable(string table)
		{
			return _tableParentTableNamePair[table];
		}

		internal bool ContainsParentTable(string table)
		{
			return _tableParentTableNamePair.ContainsKey(table);
		}
	}

	internal sealed class BinaryDataHelper : StringCollection
	{
	}

	internal sealed class ExtraColumnMappingsHelper
	{
		private StringCollection _extraColumnNames;

		private StringCollection _originalColumnNames;

		internal int Count => _extraColumnNames.Count;

		internal StringCollection ExtraColumnName => _extraColumnNames;

		internal StringCollection OriginalColumnName => _originalColumnNames;

		internal ExtraColumnMappingsHelper()
		{
			_extraColumnNames = new StringCollection();
			_originalColumnNames = new StringCollection();
		}

		internal void AddColumnPair(string extraColumn, string originalColumn)
		{
			_extraColumnNames.Add(extraColumn);
			_originalColumnNames.Add(originalColumn);
		}
	}

	private static string DateTimeType = "xsd:dateTime";

	private static string TimeType = "xsd:time";

	private static string DateType = "xsd:date";

	private static string StringType = "xsd:string";

	private static string NullType = "d:optional";

	private static string DataTypeNamespacePrefix = "xsd:";

	private TableMappingsHelper _tableMappingsHelper;

	private BinaryDataHelper _binaryDataHelper;

	private ExtraColumnMappingsHelper _extraColumnMappingsHelper;

	private StringCollection _guidDataHelper;

	private XPathNavigator _originalSchema;

	private XPathNavigator _modifiedSchema;

	private SchemaNavigator _originalSchemaNavigator;

	internal TableMappingsHelper FlattenedTables => _tableMappingsHelper;

	internal XPathNavigator OriginalSchema => _originalSchema;

	internal XPathNavigator ModifiedSchema => _modifiedSchema;

	internal SchemaNavigator OriginalSchemaNavigator => _originalSchemaNavigator.Clone() as SchemaNavigator;

	internal void RetrieveAndFixUpSchemas(string namespaceUri, Solution solution, string dataObjectName)
	{
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		DatabaseHelper.GetSchemaXml(namespaceUri, solution, dataObjectName, out _originalSchemaNavigator, out _originalSchema, out var namespaceManager);
		xmlDocument.Load(_originalSchema.ReadSubtree());
		_modifiedSchema = xmlDocument.CreateNavigator().SelectSingleNode("/xsd:schema", namespaceManager);
		FixSchemaForAdoNet(_modifiedSchema, namespaceManager, OriginalSchemaNavigator);
	}

	internal static void AddTableMappingsToDataAdapter(DataSet dataSet, OleDbDataAdapter dataAdapter, TableMappingsHelper tableMappingsHelper)
	{
		if (tableMappingsHelper == null)
		{
			return;
		}
		foreach (DataTable table in dataSet.Tables)
		{
			string text = tableMappingsHelper.FindParentTable(table.TableName);
			if (text != null)
			{
				ULS.SendTraceTag(1831952761u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Entering data adapter construct complete table name.");
				try
				{
					string text2 = ConstructCompleteTableName(text, tableMappingsHelper);
					dataAdapter.TableMappings.Add(text2 + table.TableName, table.TableName);
				}
				finally
				{
					ULS.SendTraceTag(1831952762u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Leaving data adapter construct complete table name.");
				}
			}
			else
			{
				dataAdapter.TableMappings.Add("Table", table.TableName);
			}
		}
	}

	internal void FixUpDataSetXml(DataSet dataSet, XPathNavigator scratch)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("d", scratch.NamespaceURI);
		foreach (DataRelation relation in dataSet.Relations)
		{
			string tableName = relation.ParentTable.TableName;
			string tableName2 = relation.ChildTable.TableName;
			DataColumn[] parentColumns = relation.ParentColumns;
			DataColumn[] childColumns = relation.ChildColumns;
			XPathNodeIterator xPathNodeIterator = scratch.CreateNavigator().Select("//d:" + tableName, xmlNamespaceManager);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				StringBuilder stringBuilder = new StringBuilder("//d:" + tableName2);
				int num = 0;
				for (num = 0; num < parentColumns.Length; num++)
				{
					stringBuilder.Append("[child::d:");
					stringBuilder.Append(childColumns[num].ColumnName);
					stringBuilder.Append("[text() = '");
					stringBuilder.Append(item.SelectSingleNode("d:" + parentColumns[num].ColumnName, xmlNamespaceManager).Value);
					stringBuilder.Append("']]");
				}
				XPathNodeIterator nodeIterator = scratch.CreateNavigator().Select(stringBuilder.ToString(), xmlNamespaceManager);
				DataColumn[] array = parentColumns;
				foreach (DataColumn dataColumn in array)
				{
					XPathNavigator xPathNavigator2 = item.SelectSingleNode("d:" + dataColumn.ColumnName, xmlNamespaceManager);
					xPathNavigator2.DeleteSelf();
				}
				XPathNavigator[] array2 = DatabaseHelper.TransferFromNodeIteratorToArray(nodeIterator);
				XPathNavigator[] array3 = array2;
				foreach (XPathNavigator xPathNavigator3 in array3)
				{
					DataColumn[] array4 = childColumns;
					foreach (DataColumn dataColumn2 in array4)
					{
						XPathNavigator xPathNavigator4 = xPathNavigator3.SelectSingleNode("d:" + dataColumn2.ColumnName, xmlNamespaceManager);
						xPathNavigator4.DeleteSelf();
					}
					item.AppendChild(xPathNavigator3);
					xPathNavigator3.CreateNavigator().DeleteSelf();
				}
			}
		}
		if (_binaryDataHelper != null)
		{
			StringEnumerator enumerator3 = _binaryDataHelper.GetEnumerator();
			try
			{
				while (enumerator3.MoveNext())
				{
					string current = enumerator3.Current;
					XPathNodeIterator nodeIterator2 = scratch.Select("/*/*//*[local-name(.) = '" + current + "']");
					XPathNavigator[] array5 = DatabaseHelper.TransferFromNodeIteratorToArray(nodeIterator2);
					XPathNavigator[] array6 = array5;
					foreach (XPathNavigator xPathNavigator5 in array6)
					{
						XPathNavigator xPathNavigator6 = xPathNavigator5.Clone();
						xPathNavigator6.MoveToParent();
						byte[] array7 = Convert.FromBase64String(xPathNavigator5.Value);
						StringBuilder stringBuilder2 = new StringBuilder(array7.Length * 2);
						byte[] array8 = array7;
						foreach (byte b in array8)
						{
							string text = Convert.ToString(b, 16);
							if (text.Length == 1)
							{
								stringBuilder2.Append("0");
							}
							stringBuilder2.Append(text);
						}
						xPathNavigator6.CreateAttribute(string.Empty, current, string.Empty, stringBuilder2.ToString());
						xPathNavigator5.DeleteSelf();
					}
				}
			}
			finally
			{
				if (enumerator3 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		if (_guidDataHelper == null)
		{
			return;
		}
		StringEnumerator enumerator4 = _guidDataHelper.GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				string current2 = enumerator4.Current;
				XPathNodeIterator xPathNodeIterator2 = scratch.Select("/*/*//@*[local-name(.)='" + current2 + "']");
				foreach (XPathNavigator item2 in xPathNodeIterator2)
				{
					string value = item2.Value;
					StringBuilder stringBuilder3 = new StringBuilder(value.Length + 2);
					if (!value.StartsWith("{", StringComparison.Ordinal))
					{
						stringBuilder3.Append("{");
					}
					stringBuilder3.Append(value.ToUpperInvariant());
					if (!value.EndsWith("}", StringComparison.Ordinal))
					{
						stringBuilder3.Append("}");
					}
					item2.SetValue(stringBuilder3.ToString());
				}
			}
		}
		finally
		{
			if (enumerator4 is IDisposable disposable2)
			{
				disposable2.Dispose();
			}
		}
	}

	internal void FixUpDataSet(ref DataSet dataSet)
	{
		int[] array = null;
		int[] array2 = null;
		DataTable dataTable = dataSet.Tables[0];
		DataColumnCollection columns = dataTable.Columns;
		List<int> list = new List<int>();
		for (int i = 0; i < columns.Count; i++)
		{
			if (columns[i].DataType == typeof(string))
			{
				list.Add(i);
			}
		}
		if (_extraColumnMappingsHelper != null && _extraColumnMappingsHelper.Count > 0)
		{
			array = new int[_extraColumnMappingsHelper.Count];
			array2 = new int[_extraColumnMappingsHelper.Count];
			for (int i = 0; i < _extraColumnMappingsHelper.Count; i++)
			{
				string name = _extraColumnMappingsHelper.ExtraColumnName[i];
				string name2 = _extraColumnMappingsHelper.OriginalColumnName[i];
				array2[i] = columns[name].Ordinal;
				array[i] = columns[name2].Ordinal;
			}
		}
		foreach (DataRow row in dataTable.Rows)
		{
			if (array != null && array2 != null)
			{
				for (int i = 0; i < array2.Length; i++)
				{
					if (row[array2[i]] == DBNull.Value)
					{
						row[array2[i]] = row[array[i]];
					}
				}
			}
			foreach (int item in list)
			{
				if (row[item] == DBNull.Value)
				{
					row[item] = string.Empty;
				}
			}
		}
	}

	private static string ConstructCompleteTableName(string tableName, TableMappingsHelper tableMappingsHelper)
	{
		string text = tableMappingsHelper.FindParentTable(tableName);
		if (text != null)
		{
			string text2 = ConstructCompleteTableName(text, tableMappingsHelper);
			return text2 + tableName;
		}
		return tableName;
	}

	private void FixSchemaForAdoNet(XPathNavigator originalSchema, XmlNamespaceManager namespaceManager, SchemaNavigator schema)
	{
		_tableMappingsHelper = null;
		_binaryDataHelper = null;
		_extraColumnMappingsHelper = null;
		_guidDataHelper = null;
		ULS.SendTraceTag(1831952944u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Entering data adapter remove nested relationships.");
		try
		{
			RemoveNestedRelationships(schema, originalSchema, namespaceManager);
		}
		finally
		{
			ULS.SendTraceTag(1831952945u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Recursion: Leaving data adapter remove nested relationships.");
		}
		XPathNodeIterator nodeIterator = originalSchema.Select("//xsd:simpleType[child::xsd:union]", namespaceManager);
		XPathNavigator[] array = DatabaseHelper.TransferFromNodeIteratorToArray(nodeIterator);
		XPathNavigator[] array2 = array;
		foreach (XPathNavigator xPathNavigator in array2)
		{
			string attribute = xPathNavigator.GetAttribute("name", string.Empty);
			if (string.IsNullOrEmpty(attribute))
			{
				bool flag = xPathNavigator.SelectSingleNode(".//*[@base='xsd:hexBinary']") != null;
				XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
				xPathNavigator2.MoveToParent();
				xPathNavigator.DeleteSelf();
				if (flag)
				{
					XPathNavigator xPathNavigator3 = xPathNavigator2.SelectSingleNode("../xsd:sequence", namespaceManager);
					string attribute2 = xPathNavigator2.GetAttribute("name", string.Empty);
					string attribute3 = xPathNavigator2.GetAttribute("use", string.Empty);
					bool flag2 = !string.IsNullOrEmpty(attribute3) && attribute3 == "required";
					StringBuilder stringBuilder = ((xPathNavigator3 == null) ? new StringBuilder("<xsd:sequence><xsd:element ") : new StringBuilder("<xsd:element "));
					stringBuilder.Append("name=\"");
					stringBuilder.Append(attribute2);
					stringBuilder.Append("\" ");
					if (!flag2)
					{
						stringBuilder.Append(" minOccurs=\"0\" ");
					}
					stringBuilder.Append("type=\"xsd:hexBinary\"");
					if (xPathNavigator3 != null)
					{
						stringBuilder.Append("/>");
					}
					else
					{
						stringBuilder.Append("/></xsd:sequence>");
					}
					if (xPathNavigator3 != null)
					{
						xPathNavigator3.AppendChild(stringBuilder.ToString());
					}
					else
					{
						XPathNavigator xPathNavigator4 = xPathNavigator2.Clone();
						xPathNavigator4.MoveToFirst();
						xPathNavigator4.InsertBefore(stringBuilder.ToString());
					}
					xPathNavigator2.DeleteSelf();
					if (_binaryDataHelper == null)
					{
						_binaryDataHelper = new BinaryDataHelper();
					}
					_binaryDataHelper.Add(attribute2);
				}
				else
				{
					xPathNavigator2.CreateAttribute(string.Empty, "type", string.Empty, "xsd:string");
				}
				continue;
			}
			XPathNavigator xPathNavigator5 = xPathNavigator.SelectSingleNode("xsd:union", namespaceManager);
			string attribute4 = xPathNavigator5.GetAttribute("memberTypes", string.Empty);
			string value = ResolveUnionType(attribute4);
			string xpath = string.Format(CultureInfo.InvariantCulture, "//xsd:attribute[@type='{0}:{1}']", new object[2]
			{
				GetTargetNamespacePrefix(originalSchema),
				attribute
			});
			XPathNodeIterator xPathNodeIterator = originalSchema.Select(xpath, namespaceManager);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				XPathNavigator xPathNavigator7 = item.Clone();
				xPathNavigator7.MoveToAttribute("type", string.Empty);
				xPathNavigator7.DeleteSelf();
				item.CreateAttribute(string.Empty, "type", string.Empty, value);
			}
			xPathNavigator.DeleteSelf();
		}
		DetectExtraAdoColumn(originalSchema, namespaceManager);
		DetectGuidColumns(originalSchema, namespaceManager);
		originalSchema.SelectSingleNode("/xsd:schema", namespaceManager);
	}

	private static string GetTargetNamespacePrefix(XPathNavigator schemaNode)
	{
		XPathNavigator xPathNavigator = schemaNode.SelectSingleNode("/*/@targetNamespace");
		string text = ((xPathNavigator != null) ? xPathNavigator.Value : "");
		foreach (KeyValuePair<string, string> item in schemaNode.GetNamespacesInScope(XmlNamespaceScope.All))
		{
			if (item.Value == text)
			{
				return item.Key;
			}
		}
		return "d";
	}

	private void RemoveNestedRelationships(SchemaNavigator inputSchema, XPathNavigator schemaDocument, XmlNamespaceManager namespaceManager)
	{
		if (_tableMappingsHelper == null)
		{
			_tableMappingsHelper = new TableMappingsHelper();
		}
		SchemaNavigator schemaNavigator = (SchemaNavigator)inputSchema.Clone();
		if (!schemaNavigator.MoveToFirstChild())
		{
			return;
		}
		do
		{
			RemoveNestedRelationships(schemaNavigator, schemaDocument, namespaceManager);
			if (inputSchema.NodeType != XPathNodeType.Root && !_tableMappingsHelper.ContainsParentTable(schemaNavigator.LocalName))
			{
				_tableMappingsHelper.AddTableParentTablePair(schemaNavigator.LocalName, inputSchema.LocalName);
				XPathNavigator xPathNavigator = schemaDocument.SelectSingleNode("//xsd:element[@name='" + inputSchema.LocalName + "']//xsd:sequence/xsd:element[@ref='d:" + schemaNavigator.LocalName + "']", namespaceManager);
				XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
				xPathNavigator2.MoveToParent();
				xPathNavigator.DeleteSelf();
				if (!xPathNavigator2.HasChildren)
				{
					xPathNavigator2.DeleteSelf();
				}
			}
		}
		while (schemaNavigator.MoveToNext());
	}

	private void DetectExtraAdoColumn(XPathNavigator schema, XmlNamespaceManager namespaceManager)
	{
		StringDictionary stringDictionary = new StringDictionary();
		StringCollection stringCollection = new StringCollection();
		ArrayList arrayList = new ArrayList();
		XPathNavigator xPathNavigator = schema.SelectSingleNode("/xsd:schema/xsd:element", namespaceManager);
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("xsd:complexType/xsd:attribute", namespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("name", string.Empty);
			if (!string.IsNullOrEmpty(attribute))
			{
				stringDictionary.Add(attribute, null);
				if (attribute[attribute.Length - 1] == '1')
				{
					stringCollection.Add(attribute);
					arrayList.Add(item);
				}
			}
		}
		for (int i = 0; i < stringCollection.Count; i++)
		{
			string text = stringCollection[i];
			string text2 = text.Substring(0, text.Length - 1);
			if (!stringDictionary.ContainsKey(text2))
			{
				continue;
			}
			if (_extraColumnMappingsHelper == null)
			{
				_extraColumnMappingsHelper = new ExtraColumnMappingsHelper();
			}
			_extraColumnMappingsHelper.AddColumnPair(text, text2);
			XPathNavigator xPathNavigator3 = (XPathNavigator)arrayList[i];
			if (xPathNavigator3.GetAttribute("use", string.Empty) != "optional")
			{
				XPathNavigator xPathNavigator4 = xPathNavigator3.Clone();
				if (xPathNavigator4.MoveToAttribute("use", string.Empty))
				{
					xPathNavigator4.DeleteSelf();
				}
				xPathNavigator3.CreateAttribute(string.Empty, "use", string.Empty, "optional");
			}
		}
	}

	private void DetectGuidColumns(XPathNavigator schema, XmlNamespaceManager namespaceManager)
	{
		XPathNavigator xPathNavigator = schema.SelectSingleNode("/xsd:schema/xsd:element", namespaceManager);
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("xsd:complexType/xsd:attribute[xsd:simpleType/xsd:restriction/xsd:pattern/@value=\"\\{[0-9A-F]{8,8}\\-[0-9A-F]{4,4}\\-[0-9A-F]{4,4}\\-[0-9A-F]{4,4}\\-[0-9A-F]{12,12}\\}\"]", namespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (_guidDataHelper == null)
			{
				_guidDataHelper = new StringCollection();
			}
			_guidDataHelper.Add(item.GetAttribute("name", string.Empty));
		}
	}

	private static string ResolveUnionType(string memberTypes)
	{
		string[] array = memberTypes.Split(' ');
		string text = string.Empty;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (string.Equals(text2, DateType, StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(text, TimeType, StringComparison.OrdinalIgnoreCase))
				{
					text = DateTimeType;
					continue;
				}
				if (text.Length == 0)
				{
					text = DateType;
					break;
				}
				if (!string.Equals(text, DateTimeType, StringComparison.OrdinalIgnoreCase))
				{
					text = GetDefaultDataTypeForUnion();
					break;
				}
			}
			else if (string.Equals(text2, TimeType, StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(text, DateType, StringComparison.OrdinalIgnoreCase))
				{
					text = DateTimeType;
					continue;
				}
				if (text.Length == 0)
				{
					text = TimeType;
					break;
				}
				if (!string.Equals(text, DateTimeType, StringComparison.OrdinalIgnoreCase))
				{
					text = GetDefaultDataTypeForUnion();
					break;
				}
			}
			else
			{
				if (string.Equals(text2, NullType, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (text2.StartsWith(DataTypeNamespacePrefix, StringComparison.CurrentCultureIgnoreCase))
				{
					if (text.Length == 0)
					{
						text = text2;
						continue;
					}
					if (!string.Equals(text2, DateTimeType, StringComparison.OrdinalIgnoreCase) || (!string.Equals(text, TimeType, StringComparison.OrdinalIgnoreCase) && !string.Equals(text, DateType, StringComparison.OrdinalIgnoreCase)))
					{
						text = GetDefaultDataTypeForUnion();
						break;
					}
					text = text2;
				}
				else if (!HasWhiteSpaceOnly(text2))
				{
					text = GetDefaultDataTypeForUnion();
					break;
				}
			}
		}
		return text;
	}

	private static bool HasWhiteSpaceOnly(string s)
	{
		if (s != null)
		{
			foreach (char c in s)
			{
				if (!char.IsWhiteSpace(c))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static string GetDefaultDataTypeForUnion()
	{
		ULS.SendTraceTag(1831952948u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Possible data type lost during conversion of data from database.");
		return StringType;
	}
}
