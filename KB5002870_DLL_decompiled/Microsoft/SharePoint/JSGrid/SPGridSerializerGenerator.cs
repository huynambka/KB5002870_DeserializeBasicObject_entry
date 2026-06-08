using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.JSGrid;

internal class SPGridSerializerGenerator
{
	private class GroupingRowPopulator
	{
		private interface IHierarchyDataProvider
		{
			IEnumerable<object> GetChildKeys(object nodeKey);

			bool HasChildren(object nodeKey);

			bool IsSummaryRow(object nodeKey);

			uint GetDescendantCount(object nodeKey, bool includeSummaryNodes, bool includeGroupingNodes);

			object GetFieldData(object nodeKey, string fieldKey);
		}

		private interface IObjectDoubleConverter
		{
			double? ObjectToDouble(object obj);

			object DoubleToObject(double? doub);
		}

		private interface IHierarchyAggregator
		{
			object Aggregate(IObjectDoubleConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey);
		}

		private class GroupingNodeDataProvider : IHierarchyDataProvider
		{
			private class DescCounts
			{
				public uint Total { get; set; }

				public uint Summary { get; set; }

				public uint Grouping { get; set; }
			}

			private Dictionary<object, HierarchyNode> m_index;

			private Dictionary<object, DescCounts> m_descCountCache = new Dictionary<object, DescCounts>();

			public GroupingNodeDataProvider(IEnumerable<GroupingNode> nodes)
			{
				m_index = nodes.SelectMany((GroupingNode node) => node.Children).ToDictionary((HierarchyNode node) => node.Row["ID"]);
				foreach (KeyValuePair<object, HierarchyNode> item in nodes.ToDictionary((Func<GroupingNode, object>)((GroupingNode node) => node.Row["ID"]), (Func<GroupingNode, HierarchyNode>)((GroupingNode node) => node)))
				{
					m_index[item.Key] = item.Value;
				}
			}

			public IEnumerable<object> GetChildKeys(object nodeKey)
			{
				List<HierarchyNode> children = m_index[nodeKey].Children;
				if (children == null)
				{
					return new object[0];
				}
				return children.Select((HierarchyNode node) => node.Row["ID"]);
			}

			public bool HasChildren(object nodeKey)
			{
				List<HierarchyNode> children = m_index[nodeKey].Children;
				if (children != null)
				{
					return children.Count != 0;
				}
				return false;
			}

			public bool IsSummaryRow(object nodeKey)
			{
				return false;
			}

			public uint GetDescendantCount(object nodeKey, bool includeSummaryNodes, bool includeGroupingNodes)
			{
				DescCounts descendantCounts = GetDescendantCounts(m_index[nodeKey]);
				return descendantCounts.Total - ((!includeSummaryNodes) ? descendantCounts.Summary : 0) - ((!includeGroupingNodes) ? descendantCounts.Grouping : 0);
			}

			private DescCounts GetDescendantCounts(HierarchyNode node)
			{
				object key = node.Row["ID"];
				if (!m_descCountCache.TryGetValue(key, out var value))
				{
					value = (m_descCountCache[key] = new DescCounts());
					if (node.Children != null)
					{
						value.Total += (uint)node.Children.Count;
						foreach (HierarchyNode child in node.Children)
						{
							if (IsSummaryRow(child.Row["ID"]))
							{
								value.Summary++;
							}
							if (child.Children != null)
							{
								value.Grouping++;
								DescCounts descendantCounts = GetDescendantCounts(child);
								value.Total += descendantCounts.Total;
								value.Summary += descendantCounts.Summary;
								value.Grouping += descendantCounts.Grouping;
							}
						}
					}
				}
				return value;
			}

			public object GetFieldData(object nodeKey, string fieldKey)
			{
				return m_index[nodeKey].Row[fieldKey];
			}
		}

		private class DoubleConverter : IObjectDoubleConverter
		{
			public double? ObjectToDouble(object obj)
			{
				if (obj != null && obj != DBNull.Value)
				{
					return (double)obj;
				}
				return null;
			}

			public object DoubleToObject(double? doub)
			{
				if (doub.HasValue)
				{
					return doub.Value;
				}
				return null;
			}
		}

		private class DateTimeConverter : IObjectDoubleConverter
		{
			public double? ObjectToDouble(object obj)
			{
				if (obj != null && obj != DBNull.Value)
				{
					return Convert.ToDouble(((DateTime)obj).Ticks);
				}
				return null;
			}

			public object DoubleToObject(double? doub)
			{
				if (doub.HasValue)
				{
					return new DateTime(Convert.ToInt64(doub.Value));
				}
				return null;
			}
		}

		private class SimpleAggregator : IHierarchyAggregator
		{
			private Func<double, double, double> m_aggFunc;

			private bool m_includeSummaries;

			public SimpleAggregator(Func<double, double, double> aggFunc, bool includeSummaries)
			{
				m_aggFunc = aggFunc;
				m_includeSummaries = includeSummaries;
			}

			public object Aggregate(IObjectDoubleConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
			{
				IEnumerable<double> source = from childKey in dataProvider.GetChildKeys(nodeKey)
					where m_includeSummaries || !dataProvider.IsSummaryRow(childKey)
					select conv.ObjectToDouble(dataProvider.GetFieldData(childKey, fieldKey)) into doub
					where doub.HasValue
					select doub.Value;
				if (!source.Any())
				{
					return null;
				}
				return conv.DoubleToObject(source.Aggregate(m_aggFunc));
			}
		}

		private class AverageAggregator : IHierarchyAggregator
		{
			public object Aggregate(IObjectDoubleConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
			{
				IEnumerable<double> source = from childKey in dataProvider.GetChildKeys(nodeKey)
					where !dataProvider.IsSummaryRow(childKey)
					select conv.ObjectToDouble(dataProvider.GetFieldData(childKey, fieldKey)) * (double)Math.Max(dataProvider.GetDescendantCount(childKey, includeSummaryNodes: false, includeGroupingNodes: false), 1u) into doub
					where doub.HasValue
					select doub.Value;
				uint descendantCount = dataProvider.GetDescendantCount(nodeKey, includeSummaryNodes: false, includeGroupingNodes: false);
				if (!source.Any() || descendantCount == 0)
				{
					return null;
				}
				return conv.DoubleToObject(source.Aggregate((double accum, double value) => accum + value) / (double)descendantCount);
			}
		}

		private class StdDevAggregator : IHierarchyAggregator
		{
			private IHierarchyAggregator m_varAgg = new VarianceAggregator();

			public object Aggregate(IObjectDoubleConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
			{
				object obj = m_varAgg.Aggregate(conv, dataProvider, nodeKey, fieldKey);
				if (obj != null)
				{
					return conv.DoubleToObject(Math.Sqrt(conv.ObjectToDouble(obj).Value));
				}
				return null;
			}
		}

		private class VarianceAggregator : IHierarchyAggregator
		{
			private class NodeInfo
			{
				public double Sum { get; set; }

				public double SumOfSquares { get; set; }
			}

			private class NodeInfoCacheKey
			{
				private object nodeKey;

				private string fieldKey;

				public NodeInfoCacheKey(object nodeKey, string fieldKey)
				{
					this.nodeKey = nodeKey;
					this.fieldKey = fieldKey;
				}

				public override bool Equals(object ob)
				{
					if (ob is NodeInfoCacheKey nodeInfoCacheKey && nodeInfoCacheKey.nodeKey.Equals(nodeKey))
					{
						return nodeInfoCacheKey.fieldKey.Equals(fieldKey);
					}
					return false;
				}

				public override int GetHashCode()
				{
					return nodeKey.GetHashCode() ^ fieldKey.GetHashCode();
				}
			}

			private IDictionary<NodeInfoCacheKey, NodeInfo> m_nodeInfoCache = new Dictionary<NodeInfoCacheKey, NodeInfo>();

			public object Aggregate(IObjectDoubleConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
			{
				IEnumerable<NodeInfo> source = from nodeInfo in (from childKey in dataProvider.GetChildKeys(nodeKey)
						where !dataProvider.IsSummaryRow(childKey)
						select childKey).Select(delegate(object childKey)
					{
						if (dataProvider.HasChildren(childKey))
						{
							NodeInfoCacheKey key = new NodeInfoCacheKey(childKey, fieldKey);
							if (!m_nodeInfoCache.ContainsKey(key))
							{
								return (NodeInfo)null;
							}
							return m_nodeInfoCache[key];
						}
						double? num = conv.ObjectToDouble(dataProvider.GetFieldData(childKey, fieldKey));
						if (!num.HasValue)
						{
							return (NodeInfo)null;
						}
						NodeInfo nodeInfo = new NodeInfo
						{
							Sum = num.Value
						};
						double? num2 = num;
						nodeInfo.SumOfSquares = (num2 * num2).Value;
						return nodeInfo;
					})
					where nodeInfo != null
					select nodeInfo;
				uint totalDesc = dataProvider.GetDescendantCount(nodeKey, includeSummaryNodes: false, includeGroupingNodes: false);
				if (!source.Any() || totalDesc == 0)
				{
					return null;
				}
				return conv.DoubleToObject(source.Aggregate(new NodeInfo(), delegate(NodeInfo accum, NodeInfo value)
				{
					accum.Sum += value.Sum;
					accum.SumOfSquares += value.SumOfSquares;
					return accum;
				}, delegate(NodeInfo accum)
				{
					m_nodeInfoCache[new NodeInfoCacheKey(nodeKey, fieldKey)] = accum;
					return accum.SumOfSquares / (double)totalDesc - accum.Sum * accum.Sum / (double)(totalDesc * totalDesc);
				}));
			}
		}

		private class CountAggregator : IHierarchyAggregator
		{
			public object Aggregate(IObjectDoubleConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
			{
				return conv.DoubleToObject(dataProvider.GetDescendantCount(nodeKey, includeSummaryNodes: true, includeGroupingNodes: false));
			}
		}

		private GridSerializer m_serializer;

		private SPView m_spView;

		private SPList m_spList;

		private string m_taskTitleColumnName;

		private Dictionary<string, IHierarchyAggregator> m_aggregatorMap = new Dictionary<string, IHierarchyAggregator>
		{
			{
				"MAX",
				new SimpleAggregator((double accum, double next) => Math.Max(accum, next), includeSummaries: true)
			},
			{
				"MIN",
				new SimpleAggregator((double accum, double next) => Math.Min(accum, next), includeSummaries: true)
			},
			{
				"SUM",
				new SimpleAggregator((double accum, double next) => accum + next, includeSummaries: false)
			},
			{
				"AVG",
				new AverageAggregator()
			},
			{
				"COUNT",
				new CountAggregator()
			},
			{
				"VAR",
				new VarianceAggregator()
			},
			{
				"STDEV",
				new StdDevAggregator()
			}
		};

		private static readonly Dictionary<Type, IObjectDoubleConverter> s_dataConverters = new Dictionary<Type, IObjectDoubleConverter>
		{
			{
				typeof(double),
				new DoubleConverter()
			},
			{
				typeof(DateTime),
				new DateTimeConverter()
			}
		};

		public GroupingRowPopulator(GridSerializer serializer, SPView spView, SPList spList, string taskTitleColumnName)
		{
			m_serializer = serializer;
			m_spView = spView;
			m_spList = spList;
			m_taskTitleColumnName = taskTitleColumnName;
		}

		public void Populate(IEnumerable<GroupingNode> nodes)
		{
			GroupingNodeDataProvider dataProvider = new GroupingNodeDataProvider(nodes);
			foreach (GroupingNode node in nodes)
			{
				GroupBy groupBy = node.Criteria[node.Criteria.Count - 1];
				node.Row[m_taskTitleColumnName] = m_spList.Fields.GetFieldByInternalName(groupBy.FieldKey).Title + ": " + m_serializer.LocalizeField(node.Row, m_serializer.GridFieldMap[groupBy.FieldKey], groupBy.DataValue);
				foreach (string item in m_serializer.GridColumns.SelectMany((GridColumn col) => col.FieldKeys))
				{
					SPField fieldByInternalName = m_spList.Fields.GetFieldByInternalName(item);
					string aggregationString = m_spView.GetAggregationString(fieldByInternalName.InternalName);
					if (!string.IsNullOrEmpty(aggregationString) && m_aggregatorMap.TryGetValue(aggregationString, out var value) && s_dataConverters.TryGetValue(fieldByInternalName.FieldValueType, out var value2))
					{
						node.Row[item] = value.Aggregate(value2, dataProvider, node.Row["ID"], item) ?? DBNull.Value;
					}
				}
			}
		}
	}

	private class HierarchyTaskExtraInfo : IJsonSerializable
	{
		public double Order { get; set; }

		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}

	private enum BarStyle
	{
		Summary,
		Standard,
		Milestone,
		PctComplete
	}

	private const int NowDateDiff = 14;

	private static readonly HashSet<SPFieldType> readOnlyFieldTypes = new HashSet<SPFieldType>(new SPFieldType[8]
	{
		SPFieldType.AllDayEvent,
		SPFieldType.Attachments,
		SPFieldType.Calculated,
		SPFieldType.Computed,
		SPFieldType.Counter,
		SPFieldType.CrossProjectLink,
		SPFieldType.Geolocation,
		SPFieldType.Recurrence
	});

	public IDictionary<string, string> FilterState = new Dictionary<string, string>();

	private SPView m_view;

	private SPList m_list;

	private SPWeb m_web;

	private bool m_bSharePointGrid;

	private GanttIntrinsicFields m_ganttFields;

	private HierarchyIntrinsicFields m_hierarchyFields;

	private IDictionary<string, GridField> m_gridFields;

	private IList<GridColumn> m_gridColumns;

	private IList<LookupTypeInfo> m_choiceFields;

	private IDictionary<string, object> m_customFieldInfo;

	private SPGridHelper.ViewFieldFilter m_viewFields;

	private Dictionary<string, Dictionary<int, object>> m_fullFieldValueCache = new Dictionary<string, Dictionary<int, object>>();

	private HashSet<string> m_requiredColumnNames;

	private Dictionary<int, int> m_idToIndexMap;

	public DataTable DataSource { get; set; }

	public SerializeMode SerializeMode { get; set; }

	public bool HierarchyEnabled { get; private set; }

	public PagingFilter PagingFilter { get; set; }

	private ICollection<string> RequiredColumnNames
	{
		get
		{
			if (m_requiredColumnNames == null)
			{
				if (m_bSharePointGrid)
				{
					m_requiredColumnNames = new HashSet<string> { "ID", "Edit" };
				}
				else
				{
					m_requiredColumnNames = new HashSet<string> { "ID", m_ganttFields.StartDate, m_ganttFields.EndDate, "Edit" };
					if (!string.IsNullOrEmpty(m_ganttFields.PercentComplete))
					{
						m_requiredColumnNames.Add(m_ganttFields.PercentComplete);
					}
					if (!string.IsNullOrEmpty(m_ganttFields.Predecessors))
					{
						m_requiredColumnNames.Add(m_ganttFields.Predecessors);
					}
				}
				if (HierarchyEnabled)
				{
					m_requiredColumnNames.Add(m_hierarchyFields.Order);
				}
			}
			return m_requiredColumnNames;
		}
	}

	private Dictionary<int, int> IdToIndexMap
	{
		get
		{
			if (m_idToIndexMap == null)
			{
				m_idToIndexMap = new Dictionary<int, int>();
				for (int i = 0; i < DataSourceItemCollection.Count; i++)
				{
					m_idToIndexMap[DataSourceItemCollection[i].ID] = i;
				}
			}
			return m_idToIndexMap;
		}
	}

	public SPListItemCollection DataSourceItemCollection { get; set; }

	public SPGridSerializerGenerator(SPList list, SPView view, SPWeb web)
		: this(list, view, web, bSharePointGrid: false)
	{
	}

	public SPGridSerializerGenerator(SPList list, SPView view, SPWeb web, bool bSharePointGrid)
	{
		m_bSharePointGrid = bSharePointGrid;
		m_list = list;
		m_view = view;
		m_web = web;
		SerializeMode = SerializeMode.Full;
		m_viewFields = new SPGridHelper.ViewFieldFilter(m_list, m_view, m_bSharePointGrid);
	}

	public void EnableGanttPane(GanttIntrinsicFields fields)
	{
		m_ganttFields = fields;
	}

	public void EnableHierarchy(HierarchyIntrinsicFields fields)
	{
		m_hierarchyFields = fields;
		HierarchyEnabled = true;
	}

	private void AddEditField()
	{
		if (DataSource == null)
		{
			return;
		}
		DataColumn dataColumn = DataSource.Columns["Edit"];
		if (dataColumn == null)
		{
			dataColumn = DataSource.Columns.Add("Edit", typeof(short));
		}
		DataColumn column = DataSource.Columns["ID"];
		foreach (DataRow row in DataSource.Rows)
		{
			row[dataColumn] = (short)((!DataSourceItemCollection.List.ReadOnlyUI) ? ((short)DataSourceItemCollection.PermissionsHelper(IdToIndexMap[(int)row[column]])) : 0);
		}
	}

	private void AddFolderLinkField()
	{
		if (DataSource == null || HierarchyEnabled)
		{
			return;
		}
		DataColumn column = DataSource.Columns.Add("_FolderLink", typeof(string));
		DataColumn column2 = DataSource.Columns["ID"];
		foreach (DataRow row in DataSource.Rows)
		{
			SPListItem sPListItem = DataSourceItemCollection[IdToIndexMap[(int)row[column2]]];
			if (sPListItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				row[column] = sPListItem.Url;
			}
		}
	}

	private void AddContentTypeIdField()
	{
		if (DataSource == null)
		{
			return;
		}
		DataColumn column = DataSource.Columns.Add("_ContentTypeId", typeof(string));
		DataColumn column2 = DataSource.Columns["ID"];
		foreach (DataRow row in DataSource.Rows)
		{
			SPListItem sPListItem = DataSourceItemCollection[IdToIndexMap[(int)row[column2]]];
			row[column] = sPListItem.ContentTypeId.ToString();
		}
	}

	private void RegisterLookupTables(GridSerializer gds)
	{
		foreach (LookupTypeInfo choiceField in m_choiceFields)
		{
			gds.RegisterPropLookupType(choiceField);
		}
		gds.RegisterPropLookupType(new LookupTypeInfo("SPAttachmentsFlag", new LookupTypeItem[2]
		{
			new LookupTypeItem(0, string.Empty),
			new LookupTypeItem(1, SPResource.GetString(CultureInfo.CurrentCulture, "RssAttachmentsField"))
			{
				ImageUrl = SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "attach16.png"), "attach16")
			}
		})
		{
			ShowText = false,
			ShowImage = true
		});
	}

	private static void SetAutoFilterState(GridSerializer gs)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = 1;
		while (true)
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterField" + num.ToString(CultureInfo.InvariantCulture));
			if (string.IsNullOrEmpty(value))
			{
				break;
			}
			dictionary[value] = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterValue" + num.ToString(CultureInfo.InvariantCulture));
			num++;
		}
		if (dictionary.Count() != 0)
		{
			gs.RowAutoFilter = dictionary;
		}
	}

	private IEnumerable<DataColumn> GetFilteredDataSourceColumns(SPFieldType typeFilter, Func<SPField, bool> pred)
	{
		return (from dc in DataSource.Columns.OfType<DataColumn>()
			where m_list.Fields.GetFieldByInternalName(dc.ColumnName).Type == typeFilter && (pred == null || pred(m_list.Fields.GetFieldByInternalName(dc.ColumnName)))
			select dc).ToArray();
	}

	private void NormalizeDateFields()
	{
		TransformDataTableColumns(GetFilteredDataSourceColumns(SPFieldType.DateTime, null), (DateTime? value) => SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(value.Value));
	}

	private void NormalizeUrlFields()
	{
		TransformDataTableColumns(GetFilteredDataSourceColumns(SPFieldType.URL, null), delegate(string value)
		{
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(value);
			return new Hyperlink
			{
				Display = sPFieldUrlValue.Description,
				Address = sPFieldUrlValue.Url
			};
		});
	}

	private void NormalizeLookupFields()
	{
		IEnumerable<DataColumn> filteredDataSourceColumns = GetFilteredDataSourceColumns(SPFieldType.Lookup, (SPField f) => !((SPFieldLookup)f).AllowMultipleValues && !f.Hidden);
		IEnumerable<DataColumn> filteredDataSourceColumns2 = GetFilteredDataSourceColumns(SPFieldType.Lookup, (SPField f) => ((SPFieldLookup)f).AllowMultipleValues && !f.Hidden);
		CacheOriginalLookupFieldValues(filteredDataSourceColumns, isSingleValue: true);
		CacheOriginalLookupFieldValues(filteredDataSourceColumns2, isSingleValue: false);
		TransformDataTableColumns(filteredDataSourceColumns, (string value) => new SPFieldLookupValue(value).LookupId);
		TransformDataTableColumns(filteredDataSourceColumns2, (string value) => new SPFieldLookupValueCollection(value).Select((SPFieldLookupValue lv) => lv.LookupId));
	}

	private void NormalizeMultiChoiceFields()
	{
		TransformDataTableColumns(GetFilteredDataSourceColumns(SPFieldType.MultiChoice, null), delegate(string value)
		{
			SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue(value);
			List<string> list = new List<string>();
			for (int i = 0; i < sPFieldMultiChoiceValue.Count; i++)
			{
				list.Add(sPFieldMultiChoiceValue[i]);
			}
			return list;
		});
	}

	private void NormalizeUserFields()
	{
		TransformDataTableColumns(GetFilteredDataSourceColumns(SPFieldType.User, (SPField f) => !((SPFieldUser)f).AllowMultipleValues), (string value) => new HierarchyTaskListSPFieldUserValue(m_web, value));
		TransformDataTableColumns(GetFilteredDataSourceColumns(SPFieldType.User, (SPField f) => ((SPFieldUser)f).AllowMultipleValues), (string value) => new SPFieldUserValueCollection(m_web, value));
	}

	private bool ShouldSkipLookupfield(string fieldName)
	{
		switch (fieldName)
		{
		case "_ComplianceTag":
		case "_ComplianceFlags":
		case "_ComplianceTagWrittenTime":
		case "_ComplianceTagUserId":
			return true;
		default:
			return false;
		}
	}

	private void CacheOriginalLookupFieldValues(IEnumerable<DataColumn> cols, bool isSingleValue)
	{
		foreach (DataColumn col in cols)
		{
			string columnName = col.ColumnName;
			if (ShouldSkipLookupfield(columnName))
			{
				continue;
			}
			Dictionary<int, object> dictionary = (m_fullFieldValueCache[columnName] = new Dictionary<int, object>());
			Dictionary<int, object> dictionary3 = dictionary;
			foreach (DataRow row in DataSource.Rows)
			{
				string text = row[col] as string;
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (isSingleValue)
				{
					try
					{
						SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(text);
						dictionary3[sPFieldLookupValue.LookupId] = sPFieldLookupValue;
					}
					catch (ArgumentOutOfRangeException)
					{
						ULS.SendTraceTag(18494404u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "CacheOriginalLookupFieldValues method. Field value look up failed for data column name {0}", col.ColumnName);
						throw;
					}
					catch (Exception)
					{
						ULS.SendTraceTag(18494405u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "CacheOriginalLookupFieldValues method. Field value look up failed for data column name {0}", col.ColumnName);
						throw;
					}
					continue;
				}
				foreach (SPFieldLookupValue item in new SPFieldLookupValueCollection(text))
				{
					dictionary3[item.LookupId] = item;
				}
			}
		}
	}

	private void TransformDataTableColumns<TSource, TResult>(IEnumerable<DataColumn> cols, Func<TSource, TResult> transform)
	{
		foreach (DataColumn col in cols)
		{
			string columnName = col.ColumnName;
			if (ShouldSkipLookupfield(columnName))
			{
				continue;
			}
			col.ColumnName += "_old";
			DataColumn dataColumn = new DataColumn(columnName, typeof(TResult));
			if (typeof(TResult) == typeof(DateTime))
			{
				dataColumn.DateTimeMode = col.DateTimeMode;
			}
			DataSource.Columns.Add(dataColumn);
			foreach (DataRow row in DataSource.Rows)
			{
				TSource val = row.Field<TSource>(col);
				if (val != null)
				{
					row.SetField(dataColumn, transform(val));
				}
			}
			DataSource.Columns.Remove(col);
		}
	}

	internal static bool IsReadOnlyField(SPField field)
	{
		bool flag = field is SPFieldMultiLineText sPFieldMultiLineText && (sPFieldMultiLineText.AppendOnly || (sPFieldMultiLineText.RichText && sPFieldMultiLineText.RichTextMode != SPRichTextMode.FullHtml));
		bool flag2 = field is SPFieldMultiChoice sPFieldMultiChoice && !(field is SPFieldChoice) && sPFieldMultiChoice.FillInChoice;
		if (!flag && !flag2 && !field.ReadOnlyField)
		{
			return readOnlyFieldTypes.Contains(field.Type);
		}
		return true;
	}

	private void PopulateGridFields()
	{
		m_gridFields = new Dictionary<string, GridField>();
		m_gridColumns = new List<GridColumn>();
		m_choiceFields = new List<LookupTypeInfo>();
		m_customFieldInfo = new Dictionary<string, object>();
		IEnumerable<string> enumerable = m_viewFields.FilteredFields.Select((SPField field) => field.InternalName);
		IEnumerable<string> enumerable2 = enumerable.Union(RequiredColumnNames);
		foreach (string item in enumerable2)
		{
			if (DataSource != null && !DataSource.Columns.Contains(item) && m_bSharePointGrid && !RequiredColumnNames.Contains(item))
			{
				continue;
			}
			SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(item);
			bool flag = fieldByInternalName.Id.Equals(SPBuiltInFieldId.Edit);
			GridField gridField = new GridField();
			gridField.FieldKey = item;
			GridField gridField2 = gridField;
			gridField2.SerializeDataValue = RequiredColumnNames.Contains(item) || fieldByInternalName.Type == SPFieldType.Attachments || fieldByInternalName.Type == SPFieldType.Boolean || fieldByInternalName.Type == SPFieldType.Lookup || fieldByInternalName.Type == SPFieldType.URL || fieldByInternalName.Type == SPFieldType.Invalid || flag;
			gridField2.SerializeLocalizedValue = enumerable.Contains(item) && fieldByInternalName.Type != SPFieldType.Attachments && fieldByInternalName.Type != SPFieldType.Boolean && fieldByInternalName.Type != SPFieldType.URL && !flag;
			gridField2.Localizer = CreateValueLocalizer(fieldByInternalName);
			SPFieldMultiLineText sPFieldMultiLineText = fieldByInternalName as SPFieldMultiLineText;
			bool flag2 = sPFieldMultiLineText != null && sPFieldMultiLineText.RichText && sPFieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml;
			bool flag3 = sPFieldMultiLineText != null && !sPFieldMultiLineText.RichText;
			gridField2.PropertyTypeId = ((fieldByInternalName.InternalName == "Created_x0020_Date" || fieldByInternalName.InternalName == "Last_x0020_Modified") ? GridSerializer.StringPropTypeId : (fieldByInternalName.IsLookupToDocsField ? GridSerializer.StringPropTypeId : ((fieldByInternalName.Type == SPFieldType.DateTime) ? "SPDateTime" : ((fieldByInternalName.Type == SPFieldType.Choice || fieldByInternalName.Type == SPFieldType.MultiChoice) ? (item + "_Choice") : ((fieldByInternalName.Type == SPFieldType.Attachments) ? "SPAttachmentsFlag" : ((fieldByInternalName.Type == SPFieldType.User) ? "SPUser" : ((fieldByInternalName.Type == SPFieldType.URL) ? "Hyperlink" : ((fieldByInternalName.Type == SPFieldType.Lookup) ? (item + "_Lookup") : ((fieldByInternalName.Type == SPFieldType.Boolean && !SPUtility.IsCompatibilityLevel15Up) ? "CheckBoxBoolean" : (flag ? "SPEdit" : ((!SPUtility.IsCompatibilityLevel15Up) ? GridSerializer.StringPropTypeId : (flag2 ? "SPEnhancedRichText" : (flag3 ? "SPMultilineText" : ((fieldByInternalName.TypeAsString == "TaxonomyFieldType" || fieldByInternalName.TypeAsString == "TaxonomyFieldTypeMulti") ? "TaxonomyField" : ((fieldByInternalName.Type == SPFieldType.Text) ? "SPTextMaxLength" : ((fieldByInternalName.Type == SPFieldType.Boolean) ? "DropdownBoolean" : GridSerializer.StringPropTypeId))))))))))))))));
			gridField2.EditMode = (IsReadOnlyField(fieldByInternalName) ? EditMode.ReadOnlyDefer : EditMode.ReadWriteDefer);
			gridField2.MultiValue = fieldByInternalName.Type == SPFieldType.MultiChoice || (fieldByInternalName is SPFieldLookup && ((SPFieldLookup)fieldByInternalName).AllowMultipleValues);
			if (fieldByInternalName.Type == SPFieldType.Choice || fieldByInternalName.Type == SPFieldType.MultiChoice)
			{
				SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)fieldByInternalName;
				StringCollection choices = sPFieldMultiChoice.Choices;
				if (string.IsNullOrEmpty(fieldByInternalName.DefaultValue))
				{
					choices.Add(string.Empty);
				}
				IEnumerable<LookupTypeItem> source = from s in choices.OfType<string>()
					select new LookupTypeItem(s, s);
				m_choiceFields.Add(new LookupTypeInfo(item + "_Choice", source.ToList())
				{
					LimitToList = !sPFieldMultiChoice.FillInChoice
				});
			}
			else if (fieldByInternalName.Type == SPFieldType.User)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					m_customFieldInfo[gridField2.FieldKey] = SPGridHelper.GetPeoplePickerUrl(fieldByInternalName as SPFieldUser, m_web);
				}
				else
				{
					m_customFieldInfo[gridField2.FieldKey] = SPUtility.GetPeoplePickerURL(m_web, fieldByInternalName as SPFieldUser);
				}
				gridField2.CustomComparer = CompareUserFields;
			}
			if (fieldByInternalName.Type == SPFieldType.DateTime)
			{
				gridField2.DateOnly = ((SPFieldDateTime)fieldByInternalName).DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			}
			else
			{
				gridField2.DateOnly = true;
			}
			m_gridFields[gridField2.FieldKey] = gridField2;
		}
		m_gridFields["_FolderLink"] = new GridField
		{
			FieldKey = "_FolderLink",
			SerializeDataValue = true
		};
		m_gridFields["_ContentTypeId"] = new GridField
		{
			FieldKey = "_ContentTypeId",
			SerializeDataValue = true
		};
		foreach (SPField filteredField in m_viewFields.FilteredFields)
		{
			if (!filteredField.Hidden && !m_viewFields.IsOrderedOnlyField(filteredField) && (!m_bSharePointGrid || DataSource == null || DataSource.Columns.Contains(filteredField.InternalName)))
			{
				GridColumn gridColumn = new GridColumn();
				gridColumn.FieldKey = filteredField.InternalName;
				gridColumn.Name = filteredField.Title;
				gridColumn.IsSortable = filteredField.Sortable;
				if (filteredField.Type == SPFieldType.Attachments)
				{
					gridColumn.ImgSrc = SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "attach16.png"), "attach16");
					gridColumn.Width = 50;
					gridColumn.IsResizable = false;
					gridColumn.IsAutoFilterable = false;
				}
				else if (filteredField.InternalName == "Checkmark")
				{
					gridColumn.ImgSrc = "spcommon.png";
					gridColumn.ImgRawSrc = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-chkmark-container\" style=\"padding-left: 3px;cursor: default;\"><div class=\"ms-chkmark-container-centerer\"><span class=\"ms-cui-img-16by16 ms-cui-img-cont-float\" unselectable=\"on\" style=\"z-index:0\"><img class=\"ms-chkmark-marktaskcomplete\" src=\"{0}\" /></span></div></div>", new object[1] { SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "spcommon.png"), "spcommon") });
					gridColumn.Width = 25;
					gridColumn.IsResizable = false;
				}
				else if (filteredField.Id.Equals(SPBuiltInFieldId.Edit))
				{
					gridColumn.Width = 50;
					gridColumn.IsResizable = false;
					gridColumn.IsAutoFilterable = false;
				}
				else if (filteredField.InternalName == "DocIcon")
				{
					gridColumn.ImgSrc = "/" + SPUtility.ContextLayoutsFolder + "/Images/icgen.gif";
					gridColumn.Width = 26;
					gridColumn.IsResizable = false;
				}
				else if (SPUtility.IsCompatibilityLevel15Up && filteredField.Type == SPFieldType.User)
				{
					gridColumn.Width = 165;
				}
				else if (m_bSharePointGrid)
				{
					int num = ((gridColumn.Name != null) ? gridColumn.Name.Length : 0);
					gridColumn.Width = num * 10 + 30;
				}
				else if (filteredField.Id.Equals(SPBuiltInFieldId.Title))
				{
					gridColumn.Width = 250;
				}
				else
				{
					gridColumn.Width = 100;
				}
				m_gridColumns.Add(gridColumn);
			}
		}
	}

	private int CompareUserFields(object x, object y, bool strict)
	{
		SPFieldUserValue sPFieldUserValue = x as SPFieldUserValue;
		SPFieldUserValue sPFieldUserValue2 = y as SPFieldUserValue;
		if (sPFieldUserValue != null && string.IsNullOrEmpty(sPFieldUserValue.LookupValue) && sPFieldUserValue2 != null && string.IsNullOrEmpty(sPFieldUserValue2.LookupValue))
		{
			return StringComparer.CurrentCultureIgnoreCase.Compare((sPFieldUserValue.User != null) ? sPFieldUserValue.User.Name : null, (sPFieldUserValue2.User != null) ? sPFieldUserValue2.User.Name : null);
		}
		return StringComparer.CurrentCultureIgnoreCase.Compare(sPFieldUserValue?.LookupValue, sPFieldUserValue2?.LookupValue);
	}

	private ValueLocalizer CreateValueLocalizer(SPField field)
	{
		return field.Type switch
		{
			SPFieldType.Lookup => CreateLookupValueLocalizer(field as SPFieldLookup), 
			SPFieldType.DateTime => CreateDateTimeValueLocalizer(field), 
			SPFieldType.URL => CreateURLValueLocalizer(), 
			SPFieldType.Calculated => CreateCalculatedValueLocalizer(), 
			SPFieldType.File => CreateFileValueLocalizer(), 
			_ => CreateDefaultValueLocalizer(field), 
		};
	}

	private static ValueLocalizer CreateCalculatedValueLocalizer()
	{
		return (DataRow row, object value) => value as string;
	}

	private static ValueLocalizer CreateURLValueLocalizer()
	{
		return (DataRow row, object value) => (value != null) ? ((Hyperlink)value).Display : null;
	}

	private static ValueLocalizer CreateDateTimeValueLocalizer(SPField field)
	{
		return (DataRow row, object value) => (value != null) ? field.GetFieldValueAsText(SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)value)) : null;
	}

	private ValueLocalizer CreateDefaultValueLocalizer(SPField field)
	{
		return delegate(DataRow row, object value)
		{
			try
			{
				return (value == null) ? null : field.GetFieldValueAsText(value);
			}
			catch (InvalidCastException)
			{
				if (!m_bSharePointGrid)
				{
					throw;
				}
				return (string)null;
			}
		};
	}

	private ValueLocalizer CreateLookupValueLocalizer(SPFieldLookup field)
	{
		if (field.CountRelated)
		{
			return (DataRow row, object value) => value as string;
		}
		object value2;
		if (m_fullFieldValueCache.TryGetValue(field.InternalName, out var fieldValues))
		{
			return (DataRow row, object value) => (value != null && fieldValues.TryGetValue((int)value, out value2)) ? ((value2 is SPFieldLookupValue sPFieldLookupValue) ? sPFieldLookupValue.LookupValue : field.GetFieldValueAsText(value2)) : null;
		}
		return (DataRow row, object value) => string.Empty;
	}

	private ValueLocalizer CreateFileValueLocalizer()
	{
		return delegate(DataRow row, object value)
		{
			string text = value as string;
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = text;
			string[] separator = new string[1] { ";#" };
			string[] array = text.Split(separator, StringSplitOptions.None);
			if (array.Length > 1)
			{
				text2 = array[1];
			}
			char c = '.';
			array = text2.Split(c);
			if (array.Length == 0)
			{
				return (string)null;
			}
			return (array.Length == 1) ? array[0] : string.Join(".", array, 0, array.Length - 1);
		};
	}

	private GridSerializer GenerateGridSerializer()
	{
		if (DataSource != null)
		{
			NormalizeDateFields();
			NormalizeLookupFields();
			NormalizeMultiChoiceFields();
			NormalizeUrlFields();
			NormalizeUserFields();
		}
		PopulateGridFields();
		AddEditField();
		AddContentTypeIdField();
		if (m_bSharePointGrid)
		{
			GetSortAndFilterViewInfo(out var sortInfo, out var groupInfo, out var collapseGrouping);
			GridSerializer gridSerializer = new GridSerializer(SerializeMode, DataSource, "ID", sortInfo, m_gridFields.Values, m_gridColumns);
			gridSerializer.EnableAutoFilterEntryGeneration = true;
			gridSerializer.EnableMinimalMode(DataSourceItemCollection.Count, 0);
			gridSerializer.SharePointGrid = true;
			RegisterLookupTables(gridSerializer);
			if (DataSource != null)
			{
				DataSource.Columns.Add(gridSerializer.GridRowStyleIdColumnName, typeof(object));
				string text = DetermineSPOutlinedField();
				if (!string.IsNullOrEmpty(text))
				{
					if (groupInfo != null)
					{
						gridSerializer.EnableGrouping(groupInfo, null, new object[1] { BarStyle.Summary }, new GroupingRowPopulator(gridSerializer, m_view, m_list, text).Populate, text, enableHierarchicalGrouping: false);
						if (collapseGrouping)
						{
							gridSerializer.SetHierarchyStateExpandedToLevel(0u);
						}
					}
					else if (HierarchyEnabled)
					{
						gridSerializer.EnableHierarchyWithExplicitFilter<HierarchyTaskExtraInfo>(GetUnfilteredHierarchyTable(sortInfo, gridSerializer), m_hierarchyFields.ParentID, text, serializeUnfilteredHierarchy: true, HierarchyValidationMode.ThrowOnInvalidSet, GetFilteredTable());
					}
				}
			}
			int num = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageFirstRow");
			int num2 = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageLastRow");
			if (num == 0 && num2 == 0)
			{
				num = 1;
			}
			if (num != 0)
			{
				num2 = num + DataSourceItemCollection.Count - 1;
			}
			if (num2 != 0)
			{
				num = num2 - DataSourceItemCollection.Count + 1;
			}
			gridSerializer.AdditionalParams["first"] = num;
			gridSerializer.AdditionalParams["last"] = num2;
			if (DataSourceItemCollection.PreviousPage != null)
			{
				gridSerializer.AdditionalParams["prevHref"] = DataSourceItemCollection.PreviousPage.PagingInfo;
			}
			gridSerializer.AdditionalParams["nextHref"] = ((DataSourceItemCollection.ListItemCollectionPosition == null) ? string.Empty : DataSourceItemCollection.ListItemCollectionPosition.PagingInfo);
			return gridSerializer;
		}
		AddFolderLinkField();
		GetSortAndFilterViewInfo(out var sortInfo2, out var groupInfo2, out var collapseGrouping2);
		GridSerializer gridSerializer2 = new GridSerializer(SerializeMode, DataSource, "ID", sortInfo2, m_gridFields.Values, m_gridColumns);
		gridSerializer2.EnableMinimalMode(DataSourceItemCollection.Count, 0);
		RegisterLookupTables(gridSerializer2);
		if (DataSource != null)
		{
			DataSource.Columns.Add(gridSerializer2.GanttBarStyleIdsColumnName, typeof(BarStyle));
		}
		gridSerializer2.EnableGantt(GetEarliestDateInList(), GetLatestDateInList(), CreateAndAssignGanttStyles(), m_ganttFields.Predecessors);
		if (groupInfo2 != null && DataSource != null)
		{
			DataSource.Columns.Add(gridSerializer2.GridRowStyleIdColumnName, typeof(object));
			gridSerializer2.EnableGrouping(groupInfo2, null, new object[1] { BarStyle.Summary }, new GroupingRowPopulator(gridSerializer2, m_view, m_list, m_ganttFields.Title).Populate, m_ganttFields.Title, enableHierarchicalGrouping: false);
			if (collapseGrouping2)
			{
				gridSerializer2.SetHierarchyStateExpandedToLevel(0u);
			}
		}
		SetAutoFilterState(gridSerializer2);
		if (HierarchyEnabled)
		{
			gridSerializer2.PagingFilter = PagingFilter;
			if (!gridSerializer2.IsGroupingEnabled)
			{
				gridSerializer2.EnableHierarchyWithExplicitFilter<HierarchyTaskExtraInfo>(GetUnfilteredHierarchyTable(sortInfo2, gridSerializer2), m_hierarchyFields.ParentID, m_ganttFields.Title, serializeUnfilteredHierarchy: true, HierarchyValidationMode.ThrowOnInvalidSet, GetFilteredTable());
			}
		}
		return gridSerializer2;
	}

	private string DetermineSPOutlinedField()
	{
		if (m_ganttFields != null)
		{
			return m_ganttFields.Title;
		}
		string[] array = new string[4] { "LinkTitle", "LinkTitleNoMenu", "Title", "SelectTitle" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (m_gridFields.ContainsKey(text))
			{
				return text;
			}
		}
		foreach (GridField value in m_gridFields.Values)
		{
			if (value.SerializeLocalizedValue && value.Localizer != null && DataSource.Columns.Contains(value.FieldKey))
			{
				return value.FieldKey;
			}
		}
		return null;
	}

	private DataTable GetFilteredTable()
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPGridSerializerGenerator.GetFilteredItems web: {0} and list: {1}", new object[2]
		{
			m_web.ID.ToString(),
			m_list.ID.ToString()
		})))
		{
			bool flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterField1")) || !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "FilterFields1"));
			if (!flag && !string.IsNullOrEmpty(m_view.Query))
			{
				XDocument xDocument = XDocument.Parse("<Query>" + m_view.Query + "</Query>");
				if (xDocument.Descendants("Where").Count() > 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				SPQuery sPQuery;
				if (m_list.queryForHierarchy == null)
				{
					sPQuery = new SPQuery(m_view);
					QueryViewFieldsHandler queryViewFieldsHandler = new QueryViewFieldsHandler(null);
					queryViewFieldsHandler.ViewFieldNames.Add("ID");
					sPQuery.ViewFields = queryViewFieldsHandler.ComplementViewFields();
				}
				else
				{
					sPQuery = new SPQuery(m_list.queryForHierarchy);
					sPQuery.Query = m_view.Query;
				}
				sPQuery.RowLimit = 2147483647u;
				Dictionary<string, FilterOperation> filterOperationsFromUrl = m_list.GetFilterOperationsFromUrl(HttpContext.Current.Request.QueryString);
				XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(m_list, "<View><Query>" + sPQuery.Query + "</Query></View>", filterOperationsFromUrl);
				if (xmlElement != null)
				{
					sPQuery.Query = xmlElement.SelectSingleNode("Query").InnerXml;
				}
				else
				{
					string text = DataFormWebPart.ApplyFilterToSelectCommandHelper("<View><Query>" + sPQuery.Query + "</Query></View>", filterOperationsFromUrl, bCalledForceDataBind: false, null, m_list);
					if (!string.IsNullOrEmpty(text))
					{
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(XmlReader.Create(new StringReader(text)));
						sPQuery.Query = xmlDocument.SelectSingleNode("View").SelectSingleNode("Query").InnerXml;
					}
				}
				SPListItemCollection items = m_list.GetItems(sPQuery);
				DataTable dataTableCore = items.GetDataTableCore(DataTableFetchOptions.ForGridSerializer);
				m_list.filteredItemsForHierarchy = items;
				return dataTableCore;
			}
			return DataSource;
		}
	}

	private DataTable GetUnfilteredHierarchyTable(FieldOrderCollection sortInfo, GridSerializer gds)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SPGridSerializerGenerator.GetUnfilteredHierarchyTable web: {0} and list: {1}", new object[2]
		{
			m_web.ID.ToString(),
			m_list.ID.ToString()
		})))
		{
			DataRow[] array = DataSource.Select(null, string.Join(",", sortInfo.Select((FieldOrder field) => field.FieldKey + (field.IsDescending ? " DESC" : string.Empty))));
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			DataColumn column = DataSource.Columns["ID"];
			int num = 1;
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				dictionary[(int)dataRow[column]] = num++;
			}
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			DataTable dataTable2 = dataTable;
			dataTable2.Columns.Add("Key", typeof(int));
			dataTable2.Columns.Add("Parent", typeof(int));
			dataTable2.Columns.Add("Tag", typeof(object));
			dataTable2.Rows.Add(0, DBNull.Value, DBNull.Value);
			DataRow[] array3 = array;
			foreach (DataRow dataRow2 in array3)
			{
				int lookupId = new SPFieldLookupValue((string)dataRow2[m_hierarchyFields.ParentID]).LookupId;
				int num4 = 0;
				if (lookupId != 0)
				{
					if (dictionary.ContainsKey(lookupId))
					{
						num4 = dictionary[lookupId];
					}
					else
					{
						gds.AdditionalParams["missingParentLinks"] = true;
					}
				}
				dataTable2.Rows.Add((int)dataRow2["ID"], num4, new HierarchyTaskExtraInfo
				{
					Order = (double)dataRow2[m_hierarchyFields.Order]
				});
			}
			return dataTable2;
		}
	}

	internal GridSerializer CreateGridSerializer()
	{
		if (!m_bSharePointGrid)
		{
			if (DataSourceItemCollection == null)
			{
				DataSourceItemCollection = m_list.GetItems(m_view);
			}
			if (DataSourceItemCollection != null && DataSource == null)
			{
				DataSource = DataSourceItemCollection.GetDataTableCore(DataTableFetchOptions.ForGridSerializer);
			}
		}
		GridSerializer gridSerializer = GenerateGridSerializer();
		gridSerializer.FilterState = FilterState;
		return gridSerializer;
	}

	private DateTime GetEarliestDateInList()
	{
		if (DataSource == null)
		{
			return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Subtract(new TimeSpan(14, 0, 0, 0)));
		}
		return GetMinDate(DataSource.Compute("Min(" + m_ganttFields.StartDate + ")", "") as DateTime?, DataSource.Compute("Min(" + m_ganttFields.EndDate + ")", "") as DateTime?);
	}

	private DateTime GetLatestDateInList()
	{
		if (DataSource == null)
		{
			return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Add(new TimeSpan(14, 0, 0, 0)));
		}
		return GetMaxDate(DataSource.Compute("Max(" + m_ganttFields.StartDate + ")", "") as DateTime?, DataSource.Compute("Max(" + m_ganttFields.EndDate + ")", "") as DateTime?);
	}

	private static DateTime GetMinDate(DateTime? dt1, DateTime? dt2)
	{
		if (!dt1.HasValue || dt2.HasValue)
		{
			if (dt1.HasValue || !dt2.HasValue)
			{
				if (!dt1.HasValue || !dt2.HasValue)
				{
					return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Subtract(new TimeSpan(14, 0, 0, 0)));
				}
				if (dt1.Value.CompareTo(dt2.Value) >= 0)
				{
					return dt2.Value;
				}
				return dt1.Value;
			}
			return dt2.Value;
		}
		return dt1.Value;
	}

	private static DateTime GetMaxDate(DateTime? dt1, DateTime? dt2)
	{
		if (!dt1.HasValue || dt2.HasValue)
		{
			if (dt1.HasValue || !dt2.HasValue)
			{
				if (!dt1.HasValue || !dt2.HasValue)
				{
					return SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow.Add(new TimeSpan(14, 0, 0, 0)));
				}
				if (dt1.Value.CompareTo(dt2.Value) <= 0)
				{
					return dt2.Value;
				}
				return dt1.Value;
			}
			return dt2.Value;
		}
		return dt1.Value;
	}

	private static GanttStyleInfo CreateAndAssignGanttStyles()
	{
		GanttStyleInfo ganttStyleInfo = new GanttStyleInfo();
		ganttStyleInfo.AddBarStyle(new GanttBarStyle(BarStyle.Summary, BarShape.TopHalf, Color.Black, BarPattern.Solid, BarEndShape.HomePlateDown, Color.Black, BarShapePattern.Filled, BarEndShape.HomePlateDown, Color.Black, BarShapePattern.Filled, null, null, 1));
		ganttStyleInfo.AddBarStyle(new GanttBarStyle(BarStyle.Standard, BarShape.Full, Color.FromArgb(19, 154, 161), BarPattern.Solid, BarEndShape.OpenBracket, Color.Black, BarShapePattern.Filled, BarEndShape.CloseBracket, Color.Black, BarShapePattern.Filled, null, null, 1));
		ganttStyleInfo.AddBarStyle(new GanttBarStyle(BarStyle.Milestone, BarShape.None, Color.Black, BarPattern.Solid, BarEndShape.None, Color.Black, BarShapePattern.Filled, BarEndShape.Diamond, Color.FromArgb(19, 154, 161), BarShapePattern.Filled, null, null, 1));
		ganttStyleInfo.AddBarStyle(new GanttBarStyle(BarStyle.PctComplete, BarShape.MidHalf, Color.Black, BarPattern.Solid, BarEndShape.None, Color.Black, BarShapePattern.Filled, BarEndShape.None, Color.Black, BarShapePattern.Filled, null, null, 0));
		return ganttStyleInfo;
	}

	private void GetSortAndFilterViewInfo(out FieldOrderCollection sortInfo, out FieldOrderCollection groupInfo, out bool collapseGrouping)
	{
		sortInfo = (groupInfo = null);
		collapseGrouping = false;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Query>" + m_view.Query + "</Query>"));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.LocalName.Equals("GroupBy", StringComparison.OrdinalIgnoreCase))
			{
				collapseGrouping = xmlTextReader.GetAttribute("Collapse")?.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false;
				groupInfo = ReadXmlFieldRefs(xmlTextReader);
			}
			if ((!m_bSharePointGrid || HierarchyEnabled) && xmlTextReader.LocalName.Equals("OrderBy", StringComparison.OrdinalIgnoreCase))
			{
				sortInfo = ReadXmlFieldRefs(xmlTextReader);
			}
		}
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "SortField");
		bool isDescending = SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "SortDir", "DESC", StringComparison.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(value))
		{
			sortInfo = new FieldOrderCollection
			{
				new FieldOrder(value, isDescending)
			};
		}
		if (sortInfo == null)
		{
			if (HierarchyEnabled)
			{
				sortInfo = new FieldOrderCollection
				{
					new FieldOrder(m_hierarchyFields.Order, isDescending: false)
				};
			}
			else if (m_bSharePointGrid)
			{
				sortInfo = new FieldOrderCollection();
			}
			else
			{
				sortInfo = new FieldOrderCollection
				{
					new FieldOrder("ID", isDescending: false)
				};
			}
		}
		else
		{
			sortInfo = new FieldOrderCollection(sortInfo.Select(delegate(FieldOrder fieldOrder)
			{
				string text = fieldOrder.FieldKey;
				if (text.Equals("LinkTitle", StringComparison.OrdinalIgnoreCase) || text.Equals("LinkTitleNoMenu", StringComparison.OrdinalIgnoreCase) || text.Equals("Title", StringComparison.OrdinalIgnoreCase) || text.Equals("SelectTitle", StringComparison.OrdinalIgnoreCase))
				{
					text = "Title";
				}
				return new FieldOrder(text, fieldOrder.IsDescending);
			}));
		}
		if (!m_bSharePointGrid && ((sortInfo != null && sortInfo.Any((FieldOrder fo) => !m_gridFields.ContainsKey(fo.FieldKey))) || (groupInfo != null && groupInfo.Any((FieldOrder fo) => !m_gridFields.ContainsKey(fo.FieldKey)))))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "GanttFieldNotInView"));
		}
	}

	private static FieldOrderCollection ReadXmlFieldRefs(XmlTextReader rdr)
	{
		FieldOrderCollection fieldOrderCollection = new FieldOrderCollection();
		while (rdr.Read() && rdr.LocalName.Equals("FieldRef", StringComparison.OrdinalIgnoreCase))
		{
			string attribute = rdr.GetAttribute("Name");
			bool isDescending = rdr.GetAttribute("Ascending") == "FALSE";
			fieldOrderCollection.Add(new FieldOrder(attribute, isDescending));
		}
		return fieldOrderCollection;
	}

	public string BuildPagingString(string qualifier)
	{
		int num = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageFirstRow");
		int num2 = SPRequestParameterUtility.TryGetValue<int>(HttpContext.Current.Request, "PageLastRow");
		if (num == 0 && num2 == 0)
		{
			num = 1;
		}
		if (num != 0)
		{
			num2 = num + DataSourceItemCollection.Count - 1;
		}
		if (num2 != 0)
		{
			num = num2 - DataSourceItemCollection.Count + 1;
		}
		string text = (m_web.ServerRelativeUrl.Trim('/') + "/" + m_view.Url.Trim('/')).Trim('/');
		string text2 = ((num > 1 && DataSourceItemCollection.PreviousPage != null) ? string.Format(CultureInfo.InvariantCulture, "<td><a href='javascript:' onclick='javascript:SubmitFormPost(\"/{0}?{1}&PageLastRow={2}\")'><img src='/" + SPUtility.ContextLayoutsFolder + "/{3}/images/{4}' border='0' alt='{5}'/></a></td>", text, DataSourceItemCollection.PreviousPage.PagingInfo, num - 1, m_web.Language, "prev.gif", SPResource.GetString("multipagesPreviousPage")) : string.Empty);
		string text3 = ((DataSourceItemCollection.Count > 0) ? string.Format(CultureInfo.InvariantCulture, "<td class='ms-paging' nowrap='nowrap'>{0}\u00a0-\u00a0{1}</td>", new object[2] { num, num2 }) : string.Empty);
		string text4 = ((DataSourceItemCollection.ListItemCollectionPosition != null) ? string.Format(CultureInfo.InvariantCulture, "<td><a href='javascript:' onclick='javascript:SubmitFormPost(\"/{0}?{1}&PageFirstRow={2}\")'><img src='/" + SPUtility.ContextLayoutsFolder + "/{3}/images/{4}' border='0' alt='{5}'/></a></td>", text, DataSourceItemCollection.ListItemCollectionPosition.PagingInfo, num2 + 1, m_web.Language, "next.gif", SPResource.GetString("multipagesNextPage")) : string.Empty);
		if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(text4))
		{
			return string.Format(CultureInfo.InvariantCulture, "<table width='100%' border='0' cellpadding='0' cellspacing='0' class='ms-bottompaging'><tr><td class='ms-bottompagingline1'><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='1' height='1' alt=''></td></tr><tr><td class='ms-bottompagingline2'><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='1' height='1' alt=''></td></tr><tr><td class='ms-vb' id='bottomPagingCell{0}' align='center'><table><tr>{1}{2}{3}</tr></table></td></tr><tr><td class='ms-bottompagingline3'><img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='1' height='1' alt=''></td></tr></table>", qualifier, text2, text3, text4);
		}
		return string.Empty;
	}
}
