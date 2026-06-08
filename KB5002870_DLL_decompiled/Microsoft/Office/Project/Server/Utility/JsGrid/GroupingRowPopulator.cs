using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class GroupingRowPopulator
{
	private interface IHierarchyDataProvider
	{
		IEnumerable<object> GetChildKeys(object nodeKey);

		bool HasChildren(object nodeKey);

		bool IsSummaryRow(object nodeKey);

		uint GetDescendantCount(object nodeKey, bool includeSummaryNodes, bool includeGroupingNodes);

		object GetFieldData(object nodeKey, string fieldKey);

		Type GetFieldType(string fieldKey);
	}

	private interface IObjectDecimalConverter
	{
		decimal? ObjectToDecimal(object obj);

		object DecimalToObject(decimal? dec);
	}

	private interface IHierarchyAggregator
	{
		object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey);
	}

	private class GroupingNodeDataProvider : IHierarchyDataProvider
	{
		private class DescCounts
		{
			public uint Total { get; set; }

			public uint Summary { get; set; }

			public uint Grouping { get; set; }
		}

		private string _keyColumnName;

		private string _optIsSummaryColumnName;

		private bool _summaryRowsArePossible;

		private Dictionary<object, HierarchyNode> _index;

		private Dictionary<object, GroupingNode> _groupingIndex;

		private Dictionary<object, DescCounts> _descCountCache = new Dictionary<object, DescCounts>();

		private List<KeyValuePair<string, object>> _validHierarchyNode;

		private bool _excludeGroupingNodeFieldKey;

		public GroupingNodeDataProvider(IEnumerable<GroupingNode> nodes, string keyColumnName, string optIsSummaryColumnName, List<KeyValuePair<string, object>> validHierarchyNode, bool excludeGroupingNodeFieldKey)
		{
			_keyColumnName = keyColumnName;
			Func<GroupingNode, object> keySelector = (GroupingNode node) => ((HierarchyNode)node).Row[keyColumnName];
			_groupingIndex = nodes.ToDictionary(keySelector);
			_index = nodes.SelectMany((GroupingNode node) => ((HierarchyNode)node).Children).ToDictionary((HierarchyNode node) => node.Row[keyColumnName]);
			foreach (KeyValuePair<object, HierarchyNode> item in nodes.ToDictionary((GroupingNode node) => ((HierarchyNode)node).Row[keyColumnName], (GroupingNode node) => (HierarchyNode)(object)node))
			{
				_index[item.Key] = item.Value;
			}
			_optIsSummaryColumnName = optIsSummaryColumnName;
			_summaryRowsArePossible = !string.IsNullOrEmpty(optIsSummaryColumnName) && nodes.Any() && ((HierarchyNode)nodes.First()).Row.Table.Columns.Contains(optIsSummaryColumnName);
			_validHierarchyNode = validHierarchyNode;
			_excludeGroupingNodeFieldKey = excludeGroupingNodeFieldKey;
		}

		public IEnumerable<object> GetChildKeys(object nodeKey)
		{
			IList<HierarchyNode> list = _index[nodeKey].Children;
			if (_validHierarchyNode != null && _validHierarchyNode.Count > 0)
			{
				list = new List<HierarchyNode>();
				foreach (HierarchyNode child in _index[nodeKey].Children)
				{
					if (_groupingIndex.ContainsKey(nodeKey) && _groupingIndex[nodeKey].Criteria.Count > 1)
					{
						list.Add(child);
						continue;
					}
					foreach (KeyValuePair<string, object> item in _validHierarchyNode)
					{
						if (child != null && child.Row[item.Key].Equals(item.Value))
						{
							list.Add(child);
							break;
						}
						if (!(child is GroupingNode))
						{
							continue;
						}
						GroupingNode val = _groupingIndex[child.Row[_keyColumnName]];
						foreach (GroupBy criterion in val.Criteria)
						{
							if (item.Equals(new KeyValuePair<string, object>(criterion.FieldKey, criterion.DataValue)))
							{
								list.Add(child);
								break;
							}
						}
					}
				}
			}
			if (list == null)
			{
				return new object[0];
			}
			return list.Select((HierarchyNode node) => node.Row[_keyColumnName]);
		}

		public bool HasChildren(object nodeKey)
		{
			List<HierarchyNode> children = _index[nodeKey].Children;
			if (children != null)
			{
				return children.Count != 0;
			}
			return false;
		}

		public bool IsSummaryRow(object nodeKey)
		{
			if (_summaryRowsArePossible)
			{
				bool? flag = _index[nodeKey].Row[_optIsSummaryColumnName] as bool?;
				if (flag.HasValue)
				{
					return flag.Value;
				}
				return false;
			}
			return false;
		}

		public uint GetDescendantCount(object nodeKey, bool includeSummaryNodes, bool includeGroupingNodes)
		{
			DescCounts descendantCounts = GetDescendantCounts(_index[nodeKey]);
			return descendantCounts.Total - ((!includeSummaryNodes) ? descendantCounts.Summary : 0) - ((!includeGroupingNodes) ? descendantCounts.Grouping : 0);
		}

		private DescCounts GetDescendantCounts(HierarchyNode node)
		{
			object key = node.Row[_keyColumnName];
			if (!_descCountCache.TryGetValue(key, out var value))
			{
				value = (_descCountCache[key] = new DescCounts());
				if (node.Children != null)
				{
					value.Total += (uint)node.Children.Count;
					foreach (HierarchyNode child in node.Children)
					{
						if (IsSummaryRow(child.Row[_keyColumnName]))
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
			return _index[nodeKey].Row.Field<object>(fieldKey);
		}

		public Type GetFieldType(string fieldKey)
		{
			if (_index.Any())
			{
				DataColumn dataColumn = _index.First().Value.Row.Table.Columns[fieldKey];
				if (dataColumn != null)
				{
					return dataColumn.DataType;
				}
			}
			return typeof(object);
		}
	}

	private class NumericConverter<T> : IObjectDecimalConverter where T : struct, IConvertible
	{
		public decimal? ObjectToDecimal(object obj)
		{
			T? val = obj as T?;
			if (val.HasValue)
			{
				return System.Convert.ToDecimal(val, CultureInfo.InvariantCulture);
			}
			return null;
		}

		public object DecimalToObject(decimal? dec)
		{
			if (dec.HasValue)
			{
				return System.Convert.ChangeType(dec.Value, typeof(T), CultureInfo.InvariantCulture);
			}
			return null;
		}
	}

	private class DateTimeConverter : IObjectDecimalConverter
	{
		public decimal? ObjectToDecimal(object obj)
		{
			DateTime? dateTime = obj as DateTime?;
			if (dateTime.HasValue)
			{
				return System.Convert.ToDecimal(dateTime.Value.Ticks, CultureInfo.InvariantCulture);
			}
			return null;
		}

		public object DecimalToObject(decimal? dec)
		{
			if (dec.HasValue)
			{
				return new DateTime(decimal.ToInt64(dec.Value));
			}
			return null;
		}
	}

	private class BooleanConverter : IObjectDecimalConverter
	{
		public decimal? ObjectToDecimal(object obj)
		{
			if (obj != null)
			{
				return ((bool)obj) ? 1 : 0;
			}
			return null;
		}

		public object DecimalToObject(decimal? dec)
		{
			if (dec.HasValue)
			{
				decimal? num = dec;
				return num.GetValueOrDefault() != 0m || !num.HasValue;
			}
			return null;
		}
	}

	private class SimpleAggregator : IHierarchyAggregator
	{
		private Func<decimal, decimal, decimal> _aggFunc;

		private bool _includeSummaries;

		public SimpleAggregator(Func<decimal, decimal, decimal> aggFunc, bool includeSummaries)
		{
			_aggFunc = aggFunc;
			_includeSummaries = includeSummaries;
		}

		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			IEnumerable<decimal> source = from childKey in dataProvider.GetChildKeys(nodeKey)
				where _includeSummaries || !dataProvider.IsSummaryRow(childKey)
				select conv.ObjectToDecimal(dataProvider.GetFieldData(childKey, fieldKey)) into dec
				where dec.HasValue
				select dec.Value;
			if (!source.Any())
			{
				return null;
			}
			return conv.DecimalToObject(source.Aggregate(_aggFunc));
		}
	}

	private class AverageAggregator : IHierarchyAggregator
	{
		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			IEnumerable<decimal> source = from childKey in dataProvider.GetChildKeys(nodeKey)
				where !dataProvider.IsSummaryRow(childKey)
				select conv.ObjectToDecimal(dataProvider.GetFieldData(childKey, fieldKey)) * (decimal?)Math.Max(dataProvider.GetDescendantCount(childKey, includeSummaryNodes: false, includeGroupingNodes: false), 1u) into dec
				where dec.HasValue
				select dec.Value;
			uint descendantCount = dataProvider.GetDescendantCount(nodeKey, includeSummaryNodes: false, includeGroupingNodes: false);
			if (!source.Any() || descendantCount == 0)
			{
				return null;
			}
			return conv.DecimalToObject(source.Aggregate((decimal accum, decimal value) => accum + value) / (decimal)descendantCount);
		}
	}

	private class AverageFirstSubLevelAggregator : IHierarchyAggregator
	{
		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			object[] array = dataProvider.GetChildKeys(nodeKey).ToArray();
			IEnumerable<decimal> source = from childKey in array
				select conv.ObjectToDecimal(dataProvider.GetFieldData(childKey, fieldKey)) into dec
				where dec.HasValue
				select dec.Value;
			if (!source.Any())
			{
				return null;
			}
			return conv.DecimalToObject(source.Aggregate((decimal accum, decimal value) => accum + value) / (decimal)array.Length);
		}
	}

	private class AllOrNothingAggregator : IHierarchyAggregator
	{
		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			object[] array = (from childKey in dataProvider.GetChildKeys(nodeKey)
				select dataProvider.GetFieldData(childKey, fieldKey)).Distinct().Take(2).ToArray();
			if (array.Length != 1)
			{
				return null;
			}
			return array.First();
		}
	}

	private class CountAggregator : IHierarchyAggregator
	{
		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			return conv.DecimalToObject(dataProvider.GetDescendantCount(nodeKey, includeSummaryNodes: true, includeGroupingNodes: false));
		}
	}

	private class CountFirstSubLevelAggregator : IHierarchyAggregator
	{
		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			return conv.DecimalToObject(dataProvider.GetChildKeys(nodeKey).Count());
		}
	}

	private class CountNonSummaryAggregator : IHierarchyAggregator
	{
		public object Aggregate(IObjectDecimalConverter conv, IHierarchyDataProvider dataProvider, object nodeKey, string fieldKey)
		{
			return conv.DecimalToObject(dataProvider.GetDescendantCount(nodeKey, includeSummaryNodes: false, includeGroupingNodes: false));
		}
	}

	private GridSerializer _serializer;

	private TableQueryInfo _tableInfo;

	private IDictionary<GridField, FieldDataElement> _fieldToFieldDataElementMap;

	private IDictionary<Guid, CustomFieldDefinition> _customFieldDefinitions;

	private string _optIsSummaryColumnName;

	private List<KeyValuePair<string, object>> _validHierarchyNode;

	private bool _excludeGroupingNodeFieldKey;

	private bool _showRollups;

	private static IHierarchyAggregator mySimpleAggregatorWithSummary = new SimpleAggregator((decimal accum, decimal next) => accum + next, includeSummaries: true);

	private static Dictionary<ConversionType, RollupType> _intrinsicRollupTypes = new Dictionary<ConversionType, RollupType>
	{
		{
			ConversionType.Cost,
			RollupType.Sum
		},
		{
			ConversionType.Work,
			RollupType.Sum
		},
		{
			ConversionType.Duration,
			RollupType.Maximum
		},
		{
			ConversionType.StartDate,
			RollupType.Minimum
		},
		{
			ConversionType.FinishDate,
			RollupType.Maximum
		},
		{
			ConversionType.ElapsedDuration,
			RollupType.Sum
		}
	};

	private static Dictionary<CustomField.SummaryRollup, RollupType> _customFieldTypes = new Dictionary<CustomField.SummaryRollup, RollupType>
	{
		{
			CustomField.SummaryRollup.Max,
			RollupType.Maximum
		},
		{
			CustomField.SummaryRollup.Min,
			RollupType.Minimum
		},
		{
			CustomField.SummaryRollup.Count,
			RollupType.CountAll
		},
		{
			CustomField.SummaryRollup.Sum,
			RollupType.Sum
		},
		{
			CustomField.SummaryRollup.Average,
			RollupType.Average
		},
		{
			CustomField.SummaryRollup.AverageSublevel,
			RollupType.AverageFirstSubLevel
		},
		{
			CustomField.SummaryRollup.CountSublevel,
			RollupType.CountFirstSublevel
		},
		{
			CustomField.SummaryRollup.CountNonSummary,
			RollupType.CountNonSummary
		}
	};

	private static Dictionary<RollupType, IHierarchyAggregator> _aggregatorMap = new Dictionary<RollupType, IHierarchyAggregator>
	{
		{
			RollupType.Maximum,
			new SimpleAggregator((decimal accum, decimal next) => Math.Max(accum, next), includeSummaries: true)
		},
		{
			RollupType.Minimum,
			new SimpleAggregator((decimal accum, decimal next) => Math.Min(accum, next), includeSummaries: true)
		},
		{
			RollupType.Sum,
			new SimpleAggregator((decimal accum, decimal next) => accum + next, includeSummaries: false)
		},
		{
			RollupType.And,
			new SimpleAggregator((decimal accum, decimal next) => (accum != 0m && next != 0m) ? 1 : 0, includeSummaries: true)
		},
		{
			RollupType.Or,
			new SimpleAggregator((decimal accum, decimal next) => (accum != 0m || next != 0m) ? 1 : 0, includeSummaries: true)
		},
		{
			RollupType.Average,
			new AverageAggregator()
		},
		{
			RollupType.AverageFirstSubLevel,
			new AverageFirstSubLevelAggregator()
		},
		{
			RollupType.CountAll,
			new CountAggregator()
		},
		{
			RollupType.CountFirstSublevel,
			new CountFirstSubLevelAggregator()
		},
		{
			RollupType.CountNonSummary,
			new CountNonSummaryAggregator()
		},
		{
			RollupType.AllOrNothing,
			new AllOrNothingAggregator()
		}
	};

	private static Dictionary<Type, IObjectDecimalConverter> _dataConverters = new Dictionary<Type, IObjectDecimalConverter>
	{
		{
			typeof(decimal),
			new NumericConverter<decimal>()
		},
		{
			typeof(int),
			new NumericConverter<int>()
		},
		{
			typeof(double),
			new NumericConverter<double>()
		},
		{
			typeof(short),
			new NumericConverter<short>()
		},
		{
			typeof(DateTime),
			new DateTimeConverter()
		},
		{
			typeof(bool),
			new BooleanConverter()
		}
	};

	public GroupingRowPopulator(GridSerializer serializer, TableQueryInfo tableInfo, IDictionary<GridField, FieldDataElement> fieldToFieldDataElementMap, IDictionary<Guid, CustomFieldDefinition> customFieldDefinitions, string optIsSummaryColumnName, List<KeyValuePair<string, object>> validHierarchyNode, bool excludeGroupingNodeFieldKey, bool showRollups)
	{
		_serializer = serializer;
		_tableInfo = tableInfo;
		_fieldToFieldDataElementMap = fieldToFieldDataElementMap;
		_customFieldDefinitions = customFieldDefinitions;
		_optIsSummaryColumnName = optIsSummaryColumnName;
		_validHierarchyNode = validHierarchyNode;
		_excludeGroupingNodeFieldKey = excludeGroupingNodeFieldKey;
		_showRollups = showRollups;
	}

	public void Populate(IEnumerable<GroupingNode> nodes)
	{
		string keyColumnName = _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Key];
		GroupingNodeDataProvider hierarchyDataProvider = new GroupingNodeDataProvider(nodes, keyColumnName, _optIsSummaryColumnName, _validHierarchyNode, _excludeGroupingNodeFieldKey);
		foreach (GroupingNode node in nodes)
		{
			GroupBy val = node.Criteria[node.Criteria.Count - 1];
			((HierarchyNode)node).Row[_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineText]] = (_excludeGroupingNodeFieldKey ? val.DataValue : string.Format(_tableInfo.Context.LanguageCulture, PSResourceManager.PSI.GetString("SHARED_A_COLON_B"), new object[2]
			{
				_serializer.GridColumnMap.ContainsKey(val.FieldKey) ? ((BaseGridColumn)_serializer.GridColumnMap[val.FieldKey]).Name : string.Empty,
				_serializer.LocalizeField(((HierarchyNode)node).Row, _serializer.GridFieldMap[val.FieldKey], val.DataValue)
			}));
			if (_showRollups)
			{
				PopulateRollups(node, keyColumnName, hierarchyDataProvider);
			}
		}
		_tableInfo.PopulateGroupingRows(_serializer, nodes);
	}

	private void PopulateRollups(GroupingNode node, string keyColumnName, GroupingNodeDataProvider hierarchyDataProvider)
	{
		IEnumerable<BaseGridColumn> source = ((_serializer.PivotedGridColumns == null) ? _serializer.GridColumns.OfType<BaseGridColumn>() : _serializer.GridColumns.OfType<BaseGridColumn>().Concat(_serializer.PivotedGridColumns.OfType<BaseGridColumn>()));
		HashSet<GridField> hashSet = (from fieldKey in source.SelectMany((BaseGridColumn col) => col.FieldKeys)
			select _serializer.GridFieldMap[fieldKey]).ToSet();
		foreach (GridField gridField in _serializer.GridFields)
		{
			if (!_fieldToFieldDataElementMap.TryGetValue(gridField, out var value) || !value.ConversionType.HasValue || (!hashSet.Contains(gridField) && !value.RollupType.HasValue) || (value.IsCustomField && !_customFieldDefinitions.ContainsKey(new Guid(value.FieldName))))
			{
				continue;
			}
			if (value.FieldName == "TASK_IS_MANUAL")
			{
				((HierarchyNode)node).Row[gridField.FieldKey] = DBNull.Value;
			}
			else
			{
				if (gridField.FieldKey == keyColumnName)
				{
					continue;
				}
				RollupType rollupType = (value.RollupType.HasValue ? value.RollupType.Value : (value.IsCustomField ? DetermineCustomFieldRollupType(_customFieldDefinitions[new Guid(value.FieldName)]) : DetermineIntrinsicFieldRollupType(value.ConversionType.Value)));
				Type type = hierarchyDataProvider.GetFieldType(value.FieldName);
				if (type == typeof(object))
				{
					type = TextConverter.GetSystemType(value.ConversionType.Value);
				}
				if (_aggregatorMap.TryGetValue(rollupType, out var value2) && _dataConverters.TryGetValue(type, out var value3))
				{
					if (rollupType == RollupType.Sum && _tableInfo.IncludeSummaryValuesInGroupRollup)
					{
						value2 = mySimpleAggregatorWithSummary;
					}
					((HierarchyNode)node).Row[gridField.FieldKey] = value2.Aggregate(value3, hierarchyDataProvider, ((HierarchyNode)node).Row[keyColumnName], gridField.FieldKey) ?? DBNull.Value;
				}
			}
		}
	}

	private static RollupType DetermineIntrinsicFieldRollupType(ConversionType convType)
	{
		if (!_intrinsicRollupTypes.TryGetValue(convType, out var value))
		{
			return RollupType.AllOrNothing;
		}
		return value;
	}

	internal static RollupType DetermineCustomFieldRollupType(CustomFieldDefinition cfDef)
	{
		if (_customFieldTypes.TryGetValue(cfDef.SummaryRollup, out var value))
		{
			if (cfDef.ConvType == ConversionType.YesNo)
			{
				switch (value)
				{
				case RollupType.Maximum:
					return RollupType.Or;
				case RollupType.Minimum:
					return RollupType.And;
				}
			}
		}
		else if (cfDef.LookupTableUid.HasValue || !cfDef.ConvType.HasValue || cfDef.EntityType != CustomFieldEntityType.Project || !_intrinsicRollupTypes.TryGetValue(cfDef.ConvType.Value, out value))
		{
			return RollupType.None;
		}
		return value;
	}
}
