using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.ServiceModel;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class DataBinding
{
	internal enum SQMDataSourcesType
	{
		SQL,
		Excel,
		Wss,
		OleDbOdbc,
		OtherAddon
	}

	internal sealed class DataBindingItem
	{
		private int connectionId;

		private int queryId;

		private Binding binding;

		private DataRowView rowCache;

		internal int ConnectionId => connectionId;

		internal int QueryId => queryId;

		internal Binding Binding => binding;

		internal DataRowView RowCache
		{
			get
			{
				return rowCache;
			}
			set
			{
				rowCache = value;
			}
		}

		internal DataBindingItem(int connectionId, int queryId, Binding binding)
		{
			this.connectionId = connectionId;
			this.queryId = queryId;
			this.binding = binding;
		}
	}

	private const string SortDelimeter = ",";

	private const string ShapeInfoXPath = "//Page/ShapeInfo";

	private const string ShapeDataXPath = "ShapeData";

	private const string PageElement = "Page";

	private const string ConflictAttribute = "Conflict";

	private const string ShapeDataItemsElement = "ShapeDataItems";

	private const string ShapeDataElement = "ShapeData";

	private const string ShapeDataNameAttribute = "Name";

	private const string ShapeDataValueAttribute = "Value";

	private const string ShapeDataFormatAttribute = "Format";

	private const string ShapeDataTypeAttribute = "Type";

	private const string ShapeDataLanguageIdAttribute = "LangID";

	private const string ShapeDataBindingIdAttribute = "BindingID";

	private const string ShapeDataHyperlinkIdAttribute = "HyperlinkID";

	private const string HyperlinksElement = "Hyperlinks";

	private const string HyperlinkDataValueAttribute = "Value";

	private const string HyperlinkXPath = "./Hyperlink[@Name={0}]";

	private const string ShapeDataBindingFormattedValueAttribute = "FormattedValue";

	private const string ShapeDataNameSelector = "descendant::*[@Name={0}]";

	private const string DefaultNamespaceUri = "";

	private Dictionary<int, DataBindingItem> bindings = new Dictionary<int, DataBindingItem>();

	private Dictionary<int, DataView> dataViews = new Dictionary<int, DataView>();

	private DataProviderManager dataManager;

	private PublishedDiagram publishedDiagram;

	private DataBindingStates bindingStates;

	private Dictionary<string, int> shapeInfoChanged;

	internal DataProviderManager DataProviderManager
	{
		get
		{
			return dataManager;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			dataManager = value;
		}
	}

	internal DataBindingStates State => bindingStates;

	internal Dictionary<string, int> ShapeInfoChanged
	{
		get
		{
			return shapeInfoChanged;
		}
		set
		{
			shapeInfoChanged = value;
		}
	}

	internal DataBinding(DataProviderManager dataManager, PublishedDiagram publishedDiagram)
	{
		this.dataManager = dataManager;
		this.publishedDiagram = publishedDiagram;
	}

	internal static void SetBindingStatus(XPathNavigator shapeInfo, DataBindingStates bindingStatus)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		shapeInfo.MoveToRoot();
		if (!shapeInfo.MoveToChild("Page", ""))
		{
			throw new InvalidOperationException();
		}
		string value = Convert.ToString(Convert.ToUInt32(bindingStatus, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
		if (shapeInfo.MoveToAttribute("Conflict", ""))
		{
			shapeInfo.SetValue(value);
		}
		else
		{
			shapeInfo.CreateAttribute(string.Empty, "Conflict", "", value);
		}
		if ((int)bindingStatus != 0)
		{
			VisioGraphicsServiceFault val = VisioGraphicsService.GenerateException((FaultCode)23);
			val.Flags = (int)bindingStatus;
			throw new FaultException<VisioGraphicsServiceFault>(val);
		}
	}

	internal static void SqmDataSources(DataProvider provider, ref bool[] hasDataSource)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected I4, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		SQMDP sQMDP = (SQMDP)0;
		DataProviderType providerType = provider.ProviderType;
		switch (providerType - 1)
		{
		case 1:
			hasDataSource[0] = true;
			sQMDP = SQMDP.DATAID_VISIOSERVER_DATASOURCESTYPE_SQL;
			break;
		case 4:
			hasDataSource[2] = true;
			sQMDP = SQMDP.DATAID_VISIOSERVER_DATASOURCESTYPE_WSS;
			break;
		case 0:
		case 2:
		case 3:
			hasDataSource[3] = true;
			sQMDP = SQMDP.DATAID_VISIOSERVER_DATASOURCESTYPE_OLEDBODBC;
			break;
		case 5:
		{
			string providerId = provider.ProviderId;
			if (providerId.Contains("Microsoft.Office.Visio.Server.EcsDataHandler"))
			{
				hasDataSource[1] = true;
				sQMDP = SQMDP.DATAID_VISIOSERVER_DATASOURCESTYPE_EXCEL;
			}
			else
			{
				hasDataSource[4] = true;
				sQMDP = SQMDP.DATAID_VISIOSERVER_DATASOURCESTYPE_OTHERADDON;
			}
			break;
		}
		}
		if (sQMDP != 0)
		{
			SQM.DpIncrementOne(sQMDP);
		}
		ULS.SendTraceTag(4565062u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "[Telemetry] Data Source Type = {0}", provider.ProviderType);
	}

	internal static void SqmColumnDataTypes(DataTable table, ref uint columnDataTypes)
	{
		foreach (DataColumn column in table.Columns)
		{
			if (Type.GetType("System.Boolean") == column.DataType)
			{
				columnDataTypes |= 1u;
			}
			else if (Type.GetType("System.Byte") == column.DataType)
			{
				columnDataTypes |= 2u;
			}
			else if (Type.GetType("System.Char") == column.DataType)
			{
				columnDataTypes |= 4u;
			}
			else if (Type.GetType("System.DateTime") == column.DataType)
			{
				columnDataTypes |= 8u;
			}
			else if (Type.GetType("System.Decimal") == column.DataType)
			{
				columnDataTypes |= 16u;
			}
			else if (Type.GetType("System.Int16") == column.DataType)
			{
				columnDataTypes |= 32u;
			}
			else if (Type.GetType("System.Int32") == column.DataType)
			{
				columnDataTypes |= 64u;
			}
			else if (Type.GetType("System.Int64") == column.DataType)
			{
				columnDataTypes |= 2048u;
			}
			else if (Type.GetType("System.SByte") == column.DataType)
			{
				columnDataTypes |= 256u;
			}
			else if (Type.GetType("System.Single") == column.DataType)
			{
				columnDataTypes |= 512u;
			}
			else if (Type.GetType("System.String") == column.DataType)
			{
				columnDataTypes |= 1024u;
			}
			else if (Type.GetType("System.TimeSpan") == column.DataType)
			{
				columnDataTypes |= 2048u;
			}
			else if (Type.GetType("System.UInt16") == column.DataType)
			{
				columnDataTypes |= 4096u;
			}
			else if (Type.GetType("System.UInt32") == column.DataType)
			{
				columnDataTypes |= 8192u;
			}
			else if (Type.GetType("System.UInt64") == column.DataType)
			{
				columnDataTypes |= 16384u;
			}
			else if (Type.GetType("System.Byte[]") == column.DataType)
			{
				columnDataTypes |= 32768u;
			}
		}
	}

	internal static void SqmDataReport(bool[] hasDataSource, uint columnDataTypes)
	{
		uint num = 0u;
		checked
		{
			if (hasDataSource[0])
			{
				num++;
			}
			if (hasDataSource[2])
			{
				num++;
			}
			if (hasDataSource[3])
			{
				num++;
			}
			if (hasDataSource[1])
			{
				num++;
			}
			if (hasDataSource[4])
			{
				num++;
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATASOURCES, num);
			uint num2 = 0u;
			for (int i = 0; i < 32; i++)
			{
				if ((columnDataTypes & 1) == 1)
				{
					num2++;
				}
				columnDataTypes >>= 1;
			}
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATATYPES, num2);
		}
	}

	internal void Load(VGSDataBinding bindingInfos)
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Invalid comparison between I4 and Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1647601518u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataBinding.Load");
		if (dataManager == null)
		{
			throw new InvalidOperationException();
		}
		if (bindingInfos.BindingConnections.Count > 0)
		{
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATACONNECTED, 100u);
		}
		else
		{
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATACONNECTED, 0u);
		}
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		bool[] hasDataSource = new bool[5];
		uint columnDataTypes = 0u;
		checked
		{
			foreach (Connection bindingConnection in bindingInfos.BindingConnections)
			{
				int num4 = -1;
				int num5 = Convert.ToInt32(bindingConnection.RecordsetID, CultureInfo.InvariantCulture);
				DataView dataView = null;
				foreach (DataProvider value in dataManager.DataProviders.Values)
				{
					foreach (Query value2 in value.Queries.Values)
					{
						if (num5 != value2.QueryId)
						{
							continue;
						}
						num4 = value.ConnectionSettings.ID;
						dataView = value.GetData(num5);
						num += (uint)value.Queries.Count;
						num2 += (uint)dataView.Table.Columns.Count;
						num3 += (uint)dataView.Table.Rows.Count;
						SqmDataSources(value, ref hasDataSource);
						SqmColumnDataTypes(dataView.Table, ref columnDataTypes);
						if (!value2.IsRowOrder)
						{
							try
							{
								string text = BuildSortCriteria(value2);
								if (!string.IsNullOrEmpty(text))
								{
									dataView.Sort = text;
								}
							}
							catch (IndexOutOfRangeException ex)
							{
								bindingStates = (DataBindingStates)(bindingStates | 0x10);
								ULS.SendTraceTag(4015196u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "DataBinding.Load Exception={0}", ex);
								ULSEvent.eventVsrvPrimaryKeyColumnDeleted.Send(ex.Message);
								return;
							}
						}
						if (2 == (bindingStates & 2))
						{
							break;
						}
						foreach (Column value3 in value2.Columns.Values)
						{
							if (ColumnState.Changed == value3.State)
							{
								bindingStates = (DataBindingStates)(bindingStates | 2);
								ULS.SendTraceTag(1647731061u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.ColumnTypeChanged");
								break;
							}
						}
						break;
					}
				}
				if (num4 <= 0)
				{
					continue;
				}
				lock (((ICollection)dataViews).SyncRoot)
				{
					dataViews.Add(num5, dataView);
				}
				foreach (Binding binding in bindingConnection.Bindings)
				{
					int key = Convert.ToInt32(binding.BindingID, CultureInfo.InvariantCulture);
					lock (((ICollection)bindings).SyncRoot)
					{
						bindings.Add(key, new DataBindingItem(num4, num5, binding));
					}
				}
			}
			if (bindingInfos.BindingConnections.Count > 0)
			{
				SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATARECORDSETS, num);
				SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATACOLUMNS, num2);
				SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_DATAROWS, num3);
				SqmDataReport(hasDataSource, columnDataTypes);
			}
		}
	}

	internal bool IsBindingStateValid()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between I4 and Unknown
		return 16 != (bindingStates & 0x10);
	}

	internal void UpdateShapeInfo(XPathNavigator navigator)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1647601519u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataBinding.UpdateShapeInfo");
		if (IsBindingStateValid())
		{
			XPathExpression expr = navigator.Compile("//Page/ShapeInfo");
			XPathNodeIterator xPathNodeIterator = navigator.Select(expr);
			while (xPathNodeIterator.MoveNext())
			{
				XPathNavigator xPathNavigator = xPathNodeIterator.Current.Clone();
				if (!xPathNavigator.MoveToChild("Hyperlinks", ""))
				{
					xPathNavigator = null;
				}
				XPathNavigator current = xPathNodeIterator.Current;
				if (current.MoveToChild("ShapeDataItems", ""))
				{
					List<int> shapeBindingIds = GetShapeBindingIds(current);
					DeleteUnlinkedShapeData(current, shapeBindingIds);
					XPathNodeIterator xPathNodeIterator2 = SelectShapeData(current);
					while (xPathNodeIterator2.MoveNext())
					{
						UpdateShapeData(xPathNodeIterator2.Current, xPathNavigator);
					}
					AddNewShapeData(current, shapeBindingIds);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(909206887u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "skip updating shape info since data binding state is invalid. Most likely the primary key was deleted.");
		}
		SetBindingStatus(navigator, bindingStates);
	}

	private static XPathNodeIterator SelectShapeData(XPathNavigator shapeInfo)
	{
		ULS.SendTraceTag(1647601520u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataBinding.SelectShapeData");
		if (!shapeInfo.Name.Equals("ShapeDataItems", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException();
		}
		XPathExpression expr = shapeInfo.Compile("ShapeData");
		return shapeInfo.Select(expr);
	}

	private static string BuildSortCriteria(Query query)
	{
		ULS.SendTraceTag(1647601521u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataBinding.BuildSortCriteria");
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Column value in query.Columns.Values)
		{
			if (value.IsPrimaryKey)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "[{0}]", new object[1] { value.Name }));
			}
		}
		return stringBuilder.ToString();
	}

	private static List<int> GetShapeBindingIds(XPathNavigator shapeInfo)
	{
		ULS.SendTraceTag(1647601522u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering DataBinding.GetShapeBindingIds");
		List<int> list = new List<int>();
		XPathNodeIterator xPathNodeIterator = SelectShapeData(shapeInfo);
		while (xPathNodeIterator.MoveNext())
		{
			string attribute = xPathNodeIterator.Current.GetAttribute("BindingID", "");
			if (!string.IsNullOrEmpty(attribute))
			{
				int item = Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private DataRowView GetData(int bindingId)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		DataBindingItem dataBindingItem = bindings[bindingId];
		if (dataBindingItem.RowCache != null)
		{
			return dataBindingItem.RowCache;
		}
		DataView dataView = dataViews[dataBindingItem.QueryId];
		Binding binding = dataBindingItem.Binding;
		if (binding.PrimaryKeys.Count == 0)
		{
			if (binding.Row == null)
			{
				ULS.SendTraceTag(1630889569u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.Medium, "Primary key info is missing - the file was not published correctly.");
				return null;
			}
			int num = checked(Convert.ToInt32(binding.Row, CultureInfo.InvariantCulture) - 1);
			if (num < dataView.Count)
			{
				dataBindingItem.RowCache = dataView[num];
				return dataBindingItem.RowCache;
			}
			bindingStates = (DataBindingStates)(bindingStates | 4);
			ULS.SendTraceTag(1647731062u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.RowDeleted");
		}
		else
		{
			string[] array = new string[binding.PrimaryKeys.Count];
			binding.PrimaryKeys.CopyTo(array);
			DataRowView[] array2 = dataView.FindRows(array);
			if (array2.Length == 0)
			{
				bindingStates = (DataBindingStates)(bindingStates | 4);
				ULS.SendTraceTag(1647731063u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.RowDeleted");
			}
			else
			{
				if (array2.Length <= 1)
				{
					dataBindingItem.RowCache = array2[0];
					return dataBindingItem.RowCache;
				}
				bindingStates = (DataBindingStates)(bindingStates | 8);
				ULS.SendTraceTag(1647731064u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.RowDuplicated");
			}
		}
		return null;
	}

	private void AddNewShapeData(XPathNavigator shapeInfo, List<int> shapeBindingIds)
	{
		foreach (int shapeBindingId in shapeBindingIds)
		{
			DataRowView data = GetData(shapeBindingId);
			if (data == null)
			{
				break;
			}
			DataBindingItem dataBindingItem = bindings[shapeBindingId];
			DataProvider dataProvider = dataManager.DataProviders[dataBindingItem.ConnectionId];
			Query query = dataProvider.Queries[dataBindingItem.QueryId];
			foreach (Column value in query.Columns.Values)
			{
				if (value.State != ColumnState.Added)
				{
					continue;
				}
				bool flag = false;
				if (shapeInfo.MoveToChild("ShapeData", ""))
				{
					do
					{
						if (shapeInfo.GetAttribute("Name", "") == value.Name)
						{
							if (shapeInfo.MoveToAttribute("Value", ""))
							{
								shapeInfo.SetTypedValue(Convert.ToString(data[value.Name], CultureInfo.InvariantCulture));
								shapeInfo.MoveToParent();
							}
							if (shapeInfo.MoveToAttribute("Format", ""))
							{
								shapeInfo.SetTypedValue(string.Empty);
								shapeInfo.MoveToParent();
							}
							if (shapeInfo.MoveToAttribute("Type", ""))
							{
								shapeInfo.SetTypedValue(Convert.ToString((int)value.Type, CultureInfo.InvariantCulture));
								shapeInfo.MoveToParent();
							}
							if (shapeInfo.MoveToAttribute("LangID", ""))
							{
								shapeInfo.SetTypedValue(Convert.ToString(CultureInfo.CurrentCulture.LCID, CultureInfo.InvariantCulture));
								shapeInfo.MoveToParent();
							}
							flag = true;
							break;
						}
					}
					while (shapeInfo.MoveToNext());
					shapeInfo.MoveToParent();
				}
				if (!flag)
				{
					using XmlWriter xmlWriter = shapeInfo.AppendChild();
					xmlWriter.WriteStartElement("ShapeData");
					xmlWriter.WriteAttributeString("Name", value.Name);
					xmlWriter.WriteAttributeString("Value", Convert.ToString(data[value.Name], CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("Format", string.Empty);
					xmlWriter.WriteAttributeString("Type", Convert.ToString((int)value.Type, CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("LangID", Convert.ToString(CultureInfo.CurrentCulture.LCID, CultureInfo.InvariantCulture));
					xmlWriter.WriteEndElement();
				}
			}
		}
	}

	private void DeleteUnlinkedShapeData(XPathNavigator shapeInfo, List<int> shapeBindingIds)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		foreach (int shapeBindingId in shapeBindingIds)
		{
			DataBindingItem dataBindingItem = bindings[shapeBindingId];
			DataProvider dataProvider = dataManager.DataProviders[dataBindingItem.ConnectionId];
			Query query = dataProvider.Queries[dataBindingItem.QueryId];
			foreach (Column value in query.Columns.Values)
			{
				if (value.State == ColumnState.Deleted)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendFormat("descendant::*[@Name={0}]", VwaUtility.XPathEscapeSingleQuote(value.Name));
					XPathNavigator xPathNavigator = shapeInfo.SelectSingleNode(stringBuilder.ToString());
					if (xPathNavigator != null)
					{
						xPathNavigator.DeleteSelf();
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append(shapeBindingId.ToString(CultureInfo.InvariantCulture));
						stringBuilder2.Append(",");
						stringBuilder2.Append(value.Name);
						ShapeInfoChanged[stringBuilder2.ToString()] = 1;
					}
					bindingStates = (DataBindingStates)(bindingStates | 1);
					ULS.SendTraceTag(1647731065u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Conflict detected: DataBindingStates.ColumnDeleted");
				}
			}
		}
	}

	private void UpdateShapeData(XPathNavigator shapeData, XPathNavigator hyperlinksNav)
	{
		XmlDataRetriever xmlDataRetriever = new XmlDataRetriever(shapeData);
		if (!xmlDataRetriever.TryGetAttribute("BindingID", out var attributeValue))
		{
			return;
		}
		int bindingId = Convert.ToInt32(attributeValue, CultureInfo.InvariantCulture);
		DataRowView data = GetData(bindingId);
		if (data == null)
		{
			return;
		}
		string mappedColumnName = GetMappedColumnName(xmlDataRetriever.GetAttribute("Name"), bindingId);
		object empty = string.Empty;
		if (data.Row.IsNull(mappedColumnName))
		{
			empty = string.Empty;
		}
		else
		{
			empty = data[mappedColumnName];
			if (empty.GetType() == typeof(Guid))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{");
				stringBuilder.Append(empty.ToString());
				stringBuilder.Append("}");
				empty = stringBuilder.ToString();
			}
			if (xmlDataRetriever.TryGetAttribute("Type", out var attributeValue2))
			{
				switch ((VisioDataType)Enum.Parse(typeof(VisioDataType), attributeValue2, ignoreCase: true))
				{
				case VisioDataType.Date:
					try
					{
						empty = Convert.ToDateTime(empty, CultureInfo.InvariantCulture).ToOADate();
					}
					catch (InvalidCastException)
					{
					}
					break;
				case VisioDataType.Boolean:
					empty = empty.ToString().ToUpper(CultureInfo.InvariantCulture);
					break;
				}
			}
		}
		if (shapeData.MoveToAttribute("Value", ""))
		{
			shapeData.SetTypedValue(empty);
			shapeData.MoveToParent();
		}
		string text = empty.ToString();
		text = DataFormatter.Format(publishedDiagram, shapeData, empty);
		if (shapeData.MoveToAttribute("FormattedValue", ""))
		{
			if (!shapeData.ToString().Equals(text))
			{
				shapeData.SetTypedValue(text);
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(bindingId.ToString(CultureInfo.InvariantCulture));
				stringBuilder2.Append(",");
				stringBuilder2.Append(mappedColumnName);
				ShapeInfoChanged[stringBuilder2.ToString()] = 1;
			}
			shapeData.MoveToParent();
		}
		else
		{
			shapeData.CreateAttribute(string.Empty, "FormattedValue", "", text);
		}
		if (!xmlDataRetriever.TryGetAttribute("HyperlinkID", out var attributeValue3))
		{
			return;
		}
		string xpath = string.Format(CultureInfo.InvariantCulture, "./Hyperlink[@Name={0}]", new object[1] { VwaUtility.XPathEscapeSingleQuote(attributeValue3) });
		XPathExpression expr = hyperlinksNav.Compile(xpath);
		XPathNodeIterator xPathNodeIterator = hyperlinksNav.Select(expr);
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator current = xPathNodeIterator.Current;
			if (current.MoveToAttribute("Value", ""))
			{
				if (text.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.Append("http://");
					stringBuilder3.Append(text);
					text = stringBuilder3.ToString();
				}
				current.SetValue(text);
			}
		}
	}

	private string GetMappedColumnName(string propertyName, int bindingId)
	{
		if (dataManager == null)
		{
			throw new InvalidOperationException();
		}
		DataBindingItem dataBindingItem = bindings[bindingId];
		DataProvider dataProvider = dataManager.DataProviders[dataBindingItem.ConnectionId];
		Query query = dataProvider.Queries[dataBindingItem.QueryId];
		return query.GetMappedColumnName(propertyName);
	}
}
