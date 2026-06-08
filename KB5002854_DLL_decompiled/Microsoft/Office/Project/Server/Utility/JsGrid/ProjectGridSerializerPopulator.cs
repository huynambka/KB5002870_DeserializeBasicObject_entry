using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class ProjectGridSerializerPopulator
{
	private class ManualFieldComparer
	{
		private ValueComparer StringComparer { get; set; }

		private ValueComparer BaseComparer { get; set; }

		public ManualFieldComparer(ITextConvCultureProvider context, ValueComparer baseComparer)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			BaseComparer = (ValueComparer)((baseComparer != null) ? ((object)baseComparer) : ((object)new ValueComparer(GridSerializer.DefaultCompare)));
			StringComparer = new ValueComparer(new PJLocalStringComparer(context).Compare);
		}

		public int Compare(object x, object y, bool strict)
		{
			string text = x as string;
			string text2 = y as string;
			bool flag = x == null || text != null;
			bool flag2 = y == null || text2 != null;
			if (flag && flag2)
			{
				return StringComparer.Invoke((object)text, (object)text2, strict);
			}
			if (flag && !flag2)
			{
				return 1;
			}
			if (!flag && flag2)
			{
				return -1;
			}
			return BaseComparer.Invoke(x, y, strict);
		}
	}

	public class PropertyTypeIdParts
	{
		private static Regex _regex = new Regex("^(?'conv'[^\\[_]+)(\\[(?'dconv'[^\\]]+)\\])?(_(?'ext'.+))?$", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);

		public ConversionType ConvType { get; set; }

		public string ExtendedName { get; set; }

		public ConversionType DeserializationConvType { get; set; }

		public static PropertyTypeIdParts ParsePropertyTypeId(string propTypeId)
		{
			if (string.IsNullOrEmpty(propTypeId))
			{
				throw new ArgumentNullException("propTypeId");
			}
			try
			{
				Match match = _regex.Match(propTypeId);
				if (match.Success)
				{
					ConversionType conversionType = (ConversionType)Enum.Parse(typeof(ConversionType), match.Groups["conv"].Value);
					PropertyTypeIdParts propertyTypeIdParts = new PropertyTypeIdParts();
					propertyTypeIdParts.ConvType = conversionType;
					propertyTypeIdParts.DeserializationConvType = ((!match.Groups["dconv"].Success) ? conversionType : ((ConversionType)Enum.Parse(typeof(ConversionType), match.Groups["dconv"].Value)));
					propertyTypeIdParts.ExtendedName = match.Groups["ext"].Value;
					return propertyTypeIdParts;
				}
			}
			catch (ArgumentException)
			{
			}
			ULS.ShipAssertTag(1752313956u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unable to parse PropTypeId {0}", propTypeId);
			throw new InvalidOperationException("Unable to parse PropTypeId " + propTypeId);
		}
	}

	private TableQueryInfo _tableInfo;

	private JsGridSerializerArguments _jsGridSerializerArguments;

	private ViewPropertyGroup _properties;

	private OrderInfo _orderInfo;

	protected string _rowFilter;

	private SliceInfo _sliceInfo;

	private GanttManager _ganttManager;

	private GridSerializer _gds;

	private Dictionary<string, object> _additionalPJParams = new Dictionary<string, object>();

	private Func<NormalizedGridChangeList> _getChanges;

	private CustomFieldDefinitionCollection _originalCfDefs;

	private IEnumerable<LookupTypeInfo> _lookupTypes;

	private IDictionary<Guid, CustomFieldDefinition> _aggregateCfDefs;

	private IDictionary<string, ConversionType?> _fieldKeyConvTypeMap;

	private IDictionary<GridField, FieldDataElement> _fieldToFieldDataElementMap;

	private IDictionary<FieldDataElement, FieldDataElement> _giFieldtoBaseFieldMap;

	private Dictionary<string, GridField> _fieldKeyGridFieldMap;

	private bool _beganPopulation;

	public GridSerializer Serializer => _gds;

	public ProjectGridSerializerPopulator(TableQueryInfo tableInfo, ViewPropertyGroup properties, JsGridSerializerArguments gridSerializerArgs)
	{
		_tableInfo = tableInfo;
		_jsGridSerializerArguments = gridSerializerArgs;
		_properties = properties;
	}

	public void EnableChanges(IPlatformContext context, ViewConstants.ViewType viewType, TextConverter textConv, string changesJson, Action<NormalizedGridChangeList> postProcessUpdates)
	{
		EnsureState();
		_getChanges = delegate
		{
			NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(context, viewType, textConv);
			normalizedGridChangeList.PopulateFromJson(changesJson);
			if (postProcessUpdates != null && normalizedGridChangeList != null && normalizedGridChangeList.Any())
			{
				postProcessUpdates(normalizedGridChangeList);
			}
			return normalizedGridChangeList;
		};
	}

	public void EnableChanges(Func<NormalizedGridChangeList> getChanges)
	{
		EnsureState();
		_getChanges = getChanges;
	}

	private void EnsureState()
	{
		if (_beganPopulation)
		{
			throw new InvalidOperationException("Once a populator has generated a GridSerializer, no further changes can be made to its state.");
		}
	}

	private void PopulateGanttManager()
	{
		_ganttManager = new GanttManager();
		_ganttManager.Populate(_tableInfo, _jsGridSerializerArguments.GanttSchemeUid.Value);
		_tableInfo.RequiredFieldsForGantt = _ganttManager.RequiredFields;
	}

	private void LoadCustomFieldsDefinitions()
	{
		IEnumerable<Guid> enumerable = (from f in _tableInfo.Fields
			where f.IsCustomField
			select new Guid(f.FieldName)).Concat(_tableInfo.AdditionalCustomFieldDefinitionsToLoad).ToSet();
		_originalCfDefs = null;
		if (enumerable.Any())
		{
			_originalCfDefs = _tableInfo.LoadCustomFieldDefinitions(enumerable);
		}
		CustomFieldDefinitionCollection localOriginalCfDefs = _originalCfDefs;
		_aggregateCfDefs = enumerable.ToDictionary((Guid mdPropUid) => mdPropUid, (Guid mdPropUid) => CustomFieldManager.GetAggregateCustomFieldDefinition(mdPropUid, localOriginalCfDefs));
	}

	protected void PreProcessArguments()
	{
		if (_jsGridSerializerArguments.GroupColumnNames == null && _properties != null)
		{
			_jsGridSerializerArguments.GroupColumnNames = _properties.GroupBy;
		}
		if (_jsGridSerializerArguments.SortColumnNames == null && _properties != null)
		{
			_jsGridSerializerArguments.SortColumnNames = new string[1] { _properties.SortBy };
			_jsGridSerializerArguments.SortColumnOrders = new bool[1] { _properties.SortByOrder > 0 };
		}
		_orderInfo = new OrderInfo(_jsGridSerializerArguments.SortColumnNames, _jsGridSerializerArguments.SortColumnOrders, _jsGridSerializerArguments.GroupColumnNames, _jsGridSerializerArguments.GroupColumnOrders);
		if (_orderInfo.SortInfo == null || !((IEnumerable<FieldOrder>)_orderInfo.SortInfo).Any())
		{
			_orderInfo = new OrderInfo(_tableInfo.DefaultSort, _orderInfo.GroupInfo);
		}
		_sliceInfo = new SliceInfo(_jsGridSerializerArguments.RequestType, _jsGridSerializerArguments.PagingInfo);
		if (_jsGridSerializerArguments.RowFilterXml == null && _properties != null)
		{
			_jsGridSerializerArguments.RowFilterXml = _properties.FilterBy;
		}
		_rowFilter = _jsGridSerializerArguments.RowFilterXml;
	}

	private void InitPostSliceCustomFieldsQuery()
	{
		LoadCustomFieldsDefinitions();
		HashSet<string> fieldsRequiredForOrder = GetFieldsRequiredForOrder();
		_tableInfo.ShouldMoveCustomFieldToPostSlicePopulation = (string fieldKey) => PSUtility.TryParseGuid(fieldKey, out var guid) && !fieldsRequiredForOrder.Contains(fieldKey) && (_jsGridSerializerArguments.GroupColumnNames == null || !_jsGridSerializerArguments.ShowRollups || GroupingRowPopulator.DetermineCustomFieldRollupType(_aggregateCfDefs[guid]) == RollupType.None);
	}

	private void InitPostSliceIntrinsicFieldsQuery()
	{
		HashSet<string> requiredPreSliceFields = GetFieldsRequiredForOrder();
		if (_tableInfo.ManualFieldsEnabled)
		{
			HashSet<string> manualFields = ManualFieldUtil.ManualFields.ToSet();
			manualFields.UnionWith(ManualFieldUtil.ManualFields.Select((string fieldKey) => ManualFieldUtil.ManKeyToTextKey(fieldKey)));
			manualFields.Add("TASK_IS_MANUAL");
			if (requiredPreSliceFields.Any((string f) => manualFields.Contains(f)))
			{
				requiredPreSliceFields.UnionWith(manualFields);
			}
		}
		requiredPreSliceFields.UnionWith(_tableInfo.GetRequiredPreSliceFields(requiredPreSliceFields));
		_tableInfo.ShouldMoveIntrinsicFieldToPostSlicePopulation = (string fieldKey) => (_jsGridSerializerArguments.GroupColumnNames == null || !_jsGridSerializerArguments.ShowRollups) && !PSUtility.TryParseGuid(fieldKey, out var _) && fieldKey != _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Key] && !requiredPreSliceFields.Contains(fieldKey);
	}

	private bool IsPostSliceGridField(GridField gf)
	{
		Dictionary<string, string> dictionary = _giFieldtoBaseFieldMap.ToDictionary((KeyValuePair<FieldDataElement, FieldDataElement> kvp) => kvp.Key.FieldName, (KeyValuePair<FieldDataElement, FieldDataElement> kvp) => kvp.Value.FieldName);
		if (!_tableInfo.PostSliceCustomFieldNames.Contains(gf.FieldKey) && !_tableInfo.PostSliceIntrinsicFieldNames.Contains(gf.FieldKey))
		{
			if (dictionary.ContainsKey(gf.FieldKey))
			{
				if (!_tableInfo.PostSliceCustomFieldNames.Contains(dictionary[gf.FieldKey]))
				{
					return _tableInfo.PostSliceIntrinsicFieldNames.Contains(dictionary[gf.FieldKey]);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private HashSet<string> GetFieldsRequiredForOrder()
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add(_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineText]);
		if (_orderInfo.GroupInfo != null)
		{
			hashSet.UnionWith(((IEnumerable<FieldOrder>)_orderInfo.GroupInfo).Select((FieldOrder foElem) => foElem.FieldKey));
		}
		if (_orderInfo.SortInfo != null)
		{
			hashSet.UnionWith(((IEnumerable<FieldOrder>)_orderInfo.SortInfo).Select((FieldOrder foElem) => foElem.FieldKey));
		}
		if (_rowFilter != null)
		{
			hashSet.UnionWith(GridSerializer.GetFilterFields(_rowFilter));
		}
		return hashSet;
	}

	protected void MoveFilterToFilterDal(FilterDalQueryInfo filterTableInfo)
	{
		if (!FilterUtil.IsClientFilter(_rowFilter))
		{
			ULS.SendTraceTag(22349720u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Creating SQL filter from ad-hoc filter XML...");
			if (FilterUtil.TryCreateFilterFromXml(_rowFilter, out var filter))
			{
				Filter filter2 = filterTableInfo.Filter;
				if (filter2.Criteria != null)
				{
					filter2.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, filter2.Criteria, filter.Criteria);
				}
				else
				{
					filter2.Criteria = filter.Criteria;
				}
				_rowFilter = string.Empty;
			}
			else
			{
				ULS.SendTraceTag(22381511u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Ad-hoc filter is not valid filter XML. Clearing filter.");
				_rowFilter = string.Empty;
				_properties.FilterBy = string.Empty;
			}
		}
		else if (!string.IsNullOrEmpty(_rowFilter))
		{
			ULS.SendTraceTag(22053889u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Client filter received and flight is active. Proceeding with client filter.");
		}
	}

	public void PopulateSerializer(Action<DataSet> processDataSetAction = null)
	{
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected O, but got Unknown
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected O, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected O, but got Unknown
		_beganPopulation = true;
		PreProcessArguments();
		if (_tableInfo.GanttSource != TableQueryInfo.GanttSourceType.None)
		{
			if (!_jsGridSerializerArguments.GanttSchemeUid.HasValue)
			{
				throw new InvalidOperationException("The calling code has specified a Gantt source, but there is no Gantt Scheme Uid. A Gantt Scheme Uid is required to render a Gantt");
			}
			PopulateGanttManager();
		}
		FilterDalQueryInfo filterDalQueryInfo = _tableInfo as Microsoft.Office.Project.Server.BusinessLayer.Project.ProjectCenterQueryInfo;
		if (filterDalQueryInfo != null)
		{
			MoveFilterToFilterDal(filterDalQueryInfo);
		}
		if (_tableInfo.ShouldDoPostSliceCustomFieldsQuery)
		{
			InitPostSliceCustomFieldsQuery();
		}
		if (_tableInfo.ShouldDoPostSliceIntrinsicFieldsQuery)
		{
			InitPostSliceIntrinsicFieldsQuery();
		}
		DataSet dataSet = _tableInfo.Query();
		processDataSetAction?.Invoke(dataSet);
		if (dataSet == null)
		{
			throw new InvalidOperationException("Query cannot return null.");
		}
		InitTable(dataSet);
		int pSortColumnCount = ((_jsGridSerializerArguments.SortColumnNames != null) ? _jsGridSerializerArguments.SortColumnNames.Count((string name) => !string.IsNullOrEmpty(name)) : 0);
		int pGroupColumnCount = ((_jsGridSerializerArguments.GroupColumnNames != null) ? _jsGridSerializerArguments.GroupColumnNames.Count((string name) => !string.IsNullOrEmpty(name)) : 0);
		int pFilterColumnCount = GridSerializer.GetFilterFields(_rowFilter).Count();
		bool pIsFirstSlice = _jsGridSerializerArguments.PagingInfo != null && _jsGridSerializerArguments.PagingInfo.Any((string s) => s.StartsWith("FirstVisible"));
		ProjectGridQueryLog.WriteLog(_tableInfo.Context.CorrelationId, _tableInfo.Context.SiteId, _tableInfo.Context.Site.Url, _tableInfo.Name, dataSet.Tables[_tableInfo.Name].Rows.Count, pSortColumnCount, pGroupColumnCount, pFilterColumnCount, pIsFirstSlice);
		if (_aggregateCfDefs == null)
		{
			LoadCustomFieldsDefinitions();
		}
		CustomFieldManager.PopulateCustomFields(dataSet.Tables[_tableInfo.CustomFieldTableName], _tableInfo, _aggregateCfDefs, _originalCfDefs);
		NormalizeDataColumnTypes(_tableInfo);
		GenerateGridFields();
		if (_tableInfo.LinksEnabled)
		{
			AddLinkColumns(dataSet.Tables["Dependency"], _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Predecessors], null);
		}
		EnsureDefaultGridFieldsPresent();
		_gds = new GridSerializer(_sliceInfo.SerializeMode, _tableInfo.MainTable, _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Key], _orderInfo.SortInfo, (IEnumerable<GridField>)_fieldKeyGridFieldMap.Values.Where((GridField gf) => !IsPostSliceGridField(gf)).ToArray(), (IEnumerable<GridColumn>)null);
		_gds.AdditionalParams["PJGridSerializer"] = _additionalPJParams;
		_gds.MultiValueSeparator = _tableInfo.Context.LocaleCulture.TextInfo.ListSeparator;
		_gds.KeyDeserializer = new KeyDeserializer(PJKeyDeserializer);
		_gds.LocaleCulture = _tableInfo.Context.LocaleCulture;
		_gds.EnableRowFiltering((IEnumerable<FilterComparisonOperator>)null, new ObjectBuilderFromSerialized(TryBuildObjectFromPropTypeIdAndSerializedValue));
		if (_getChanges != null)
		{
			ApplyChanges();
		}
		foreach (LookupTypeInfo lookupType in _lookupTypes)
		{
			_gds.RegisterPropLookupType(lookupType);
		}
		if (_tableInfo.HierarchyEnabled)
		{
			EnableHierarchy();
		}
		_gds.PagingFilter = _sliceInfo.PagingFilter;
		if (_jsGridSerializerArguments.SerializeStyles)
		{
			_gds.EnableGridRowStyles(new PostFilterUpdate(_tableInfo.SetGridRowStyles));
		}
		_gds.EnableRecordEditMode(new PostFilterUpdate(_tableInfo.SetEditModes));
		if (_tableInfo.GanttEnabled && _tableInfo.GanttSource != TableQueryInfo.GanttSourceType.None)
		{
			EnableGantt();
		}
		EnableGrouping();
		_additionalPJParams["GraphicalIndicatorInfo"] = (_tableInfo.ShowGraphicalIndicators ? GetGraphicalIndicatorInfo(_aggregateCfDefs.Values) : null);
		if (_jsGridSerializerArguments.SerializeLookupTableInfo && _tableInfo.EditingEnabled && _tableInfo.CustomFieldEditingEnabled)
		{
			HandleLookupTableEditing();
		}
		if (_tableInfo.ManualFieldsEnabled)
		{
			HandleManualFields(_gds, _tableInfo);
		}
		if (_tableInfo.PresenceEnabled)
		{
			_additionalPJParams["PresenceFieldsInfo"] = PresenceManager.GetPresenceFieldsInfo(_tableInfo, _fieldKeyGridFieldMap);
		}
		_gds.PostSliceFieldAppender = (IEnumerable<object> entityUids) => AddFieldsAfterSlice(entityUids);
		if (_rowFilter != null)
		{
			_gds.RowFilter = _rowFilter;
		}
		PostProcessArguments();
	}

	private void PostProcessArguments()
	{
		_gds.DisableRecordKeyHash = _jsGridSerializerArguments.DisableRecordKeyHash;
		_gds.RememberedRecordKeyHash = _jsGridSerializerArguments.RememberedRecordKeyHash;
		if (_jsGridSerializerArguments.AutoFilterColumnKeys != null && _jsGridSerializerArguments.AutoFilterColumnKeys.Length > 0)
		{
			_gds.AutoFilterColumnKeys = _jsGridSerializerArguments.AutoFilterColumnKeys;
		}
		if (!string.IsNullOrEmpty(_jsGridSerializerArguments.RowAutoFilterStateJson))
		{
			_gds.RowAutoFilter = SerializerHelpers.DeserializeDictionary<string, string>(_jsGridSerializerArguments.RowAutoFilterStateJson);
		}
		if (!string.IsNullOrEmpty(_jsGridSerializerArguments.HierarchyStateJson))
		{
			_gds.RestoreHierarchyState(_jsGridSerializerArguments.HierarchyStateJson);
			return;
		}
		if (!_jsGridSerializerArguments.ViewOutlineLevel.HasValue && _properties != null)
		{
			_jsGridSerializerArguments.ViewOutlineLevel = _properties.ViewOutlineLevel;
		}
		if (_jsGridSerializerArguments.ViewOutlineLevel.HasValue)
		{
			_gds.SetOutlineLevel(_jsGridSerializerArguments.ViewOutlineLevel.Value, _jsGridSerializerArguments.GroupColumnNames, _jsGridSerializerArguments.HideTopOutlineLevel);
		}
	}

	private void InitTable(DataSet ds)
	{
		DataTable dt = ds.Tables[_tableInfo.Name].Clone();
		if (dt.Constraints != null)
		{
			dt.Constraints.Clear();
		}
		dt.Columns.OfType<DataColumn>().Apply(delegate(DataColumn dc)
		{
			dc.ReadOnly = false;
			dc.AllowDBNull = true;
		});
		(from dr in ds.Tables[_tableInfo.Name].Rows.OfType<DataRow>()
			where _tableInfo.ShouldIncludeRow(dr, _orderInfo)
			select dr).Apply(delegate(DataRow dr)
		{
			DataRow dataRow = dt.NewRow();
			dataRow.ItemArray = (object[])dr.ItemArray.Clone();
			dt.Rows.Add(dataRow);
		});
		_tableInfo.MainTable = dt;
	}

	private void EnsureDefaultGridFieldsPresent()
	{
		if (!_tableInfo.MainTable.Columns.Contains("_GRIDROWSTYLEID"))
		{
			_tableInfo.MainTable.Columns.Add("_GRIDROWSTYLEID", typeof(object));
		}
		if (!_tableInfo.MainTable.Columns.Contains("_EDITMODE"))
		{
			_tableInfo.MainTable.Columns.Add("_EDITMODE", typeof(EditMode));
		}
	}

	private void ApplyChanges()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		NormalizedGridChangeList normalizedGridChangeList = _getChanges();
		_gds.EnableIncrementalChanges((ObjectBuilderFromLocalized)delegate(DataRow dr, string fieldKey, string localizedValue, out object createdObject)
		{
			createdObject = null;
			TextConverter textConvForRecord = _tableInfo.GetTextConvForRecord(dr);
			bool result = false;
			if (_fieldKeyConvTypeMap.ContainsKey(fieldKey) && _fieldKeyConvTypeMap[fieldKey].HasValue)
			{
				try
				{
					createdObject = textConvForRecord.Parse(_fieldKeyConvTypeMap[fieldKey].Value, localizedValue);
					result = true;
				}
				catch (ArgumentException)
				{
				}
			}
			return result;
		});
		if (normalizedGridChangeList != null && normalizedGridChangeList.Any())
		{
			_gds.ApplyIncrementalChanges((IEnumerable<Change>)normalizedGridChangeList);
		}
	}

	private void EnableHierarchy()
	{
		DataTable dataTable = (_tableInfo.HasUnfilteredHierarchy ? _tableInfo.GetUnfilteredHierarchyTable() : null);
		if (dataTable != null && !dataTable.Rows.OfType<DataRow>().Any())
		{
			ULS.SendTraceTag(3733472u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "why do we have a non null unfilteredHierarchyTable with no DataRows in it");
			dataTable = null;
		}
		_gds.ReserveHierarchy(dataTable, _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.ParentKey], _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineText], _jsGridSerializerArguments.SerializeUnfilteredHierarchy && _tableInfo.EditingEnabled);
		if (_tableInfo.ImportantColumnNames.ContainsKey(TableQueryInfo.ImportantColumn.OutlineLevel) && _tableInfo.MainTable.Columns.Contains(_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineLevel]))
		{
			_gds.HierarchyOutlineLevelColumnName = _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineLevel];
		}
	}

	private void EnableGantt()
	{
		DateTime[] earliestAndLatestDates = _tableInfo.GetEarliestAndLatestDates();
		_tableInfo.MainTable.Columns.Add(_gds.GanttBarStyleIdsColumnName, typeof(object));
		_gds.EnableGantt(earliestAndLatestDates[0], earliestAndLatestDates[1], _ganttManager.StyleInfo, _tableInfo.LinksEnabled ? _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Predecessors] : null);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["BarStyleConditionsMap"] = _ganttManager.BarStyleConditionsMap;
		dictionary["RequiredConditions"] = _ganttManager.RequiredConditions;
		_additionalPJParams["GanttInfo"] = dictionary;
	}

	private void EnableGrouping()
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		string text = string.Empty;
		if (_tableInfo.ImportantColumnNames.ContainsKey(TableQueryInfo.ImportantColumn.OutlineText))
		{
			if (_properties == null || _properties.Fields == null || _properties.Fields.Any((PWAViewReportField vf) => vf.SQLName == _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineText]))
			{
				text = _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineText];
			}
			else
			{
				if (_properties.Fields.Count() <= 0)
				{
					ULS.SendTraceTag(8271372u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "No fields in view.");
					return;
				}
				ULS.SendTraceTag(8271371u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, $"Required field '{_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.OutlineText]}' not present.");
				text = _properties.Fields.First().SQLName;
			}
			_gds.ReserveGrouping(text);
		}
		if ((int)_sliceInfo.SerializeMode == 0 || (int)_sliceInfo.SerializeMode == 1)
		{
			GroupingUtilities.RegisterGroupingGridRowStyles(new Microsoft.Office.Project.Server.BusinessLayer.Admin(_tableInfo.Context).GetGroupSettingsForGridTyped(), _jsGridSerializerArguments.GroupSchemeUid, _gds);
		}
		if (_orderInfo.GroupInfo != null && ((List<FieldOrder>)(object)_orderInfo.GroupInfo).Count > 0 && text != null)
		{
			_gds.EnableGrouping(_orderInfo.GroupInfo, GroupingUtilities.GetGroupingGridRowStyleIds(_jsGridSerializerArguments.GroupSchemeUid), (IEnumerable<object>)((_tableInfo.GanttEnabled && _tableInfo.GanttSource != TableQueryInfo.GanttSourceType.None) ? new object[1] { GanttManager.BarStyle.GroupBySummary } : null), new PopulateGroupingRows(new GroupingRowPopulator(_gds, _tableInfo, _fieldToFieldDataElementMap, _aggregateCfDefs, _tableInfo.SupportsSummaryTasks ? "TASK_IS_SUMMARY" : null, _jsGridSerializerArguments.validHierarchyNode, _jsGridSerializerArguments.excludeGroupingNodeFieldKey, _jsGridSerializerArguments.ShowRollups).Populate), text, true);
		}
		else if (_tableInfo.HierarchyEnabled)
		{
			_gds.EnableReservedHierarchy();
		}
	}

	private void HandleLookupTableEditing()
	{
		CustomFieldDefinition[] source = _aggregateCfDefs.Values.Where((CustomFieldDefinition cfDef) => _fieldKeyGridFieldMap.ContainsKey(cfDef.Uid.ToString(string.Empty, CultureInfo.InvariantCulture))).ToArray();
		var value = source.ToDictionary((CustomFieldDefinition cfDef) => cfDef.Uid.ToString(string.Empty, CultureInfo.InvariantCulture), (CustomFieldDefinition cfDef) => new { cfDef.IsRequired });
		var value2 = source.Where((CustomFieldDefinition cfDef) => cfDef.LookupTable != null).ToDictionary((CustomFieldDefinition cfDef) => cfDef.Uid.ToString(string.Empty, CultureInfo.InvariantCulture), (CustomFieldDefinition cfDef) => new
		{
			LeafOnly = cfDef.IsLeafOnly,
			MultiValue = cfDef.IsMultiValue,
			LookupTableUid = cfDef.LookupTableUid.Value,
			IsEnterprise = cfDef.IsEnterprise
		});
		_additionalPJParams["CustomFieldInfo"] = value;
		_additionalPJParams["CustomFieldLookupTableInfo"] = value2;
		_additionalPJParams["LocalCustomFieldProjUid"] = _tableInfo.LocalCustomFieldProjectUid;
		_additionalPJParams["CostCustomFieldCurrency"] = _tableInfo.CostCustomFieldCurrency;
	}

	private void GenerateGridFields()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Expected O, but got Unknown
		_fieldKeyGridFieldMap = new Dictionary<string, GridField>();
		_fieldKeyConvTypeMap = new Dictionary<string, ConversionType?>();
		_fieldToFieldDataElementMap = new Dictionary<GridField, FieldDataElement>();
		Dictionary<ConversionType, LookupTypeInfo> dictionary = new Dictionary<ConversionType, LookupTypeInfo>();
		PJLocalStringComparer pJLocalStringComparer = new PJLocalStringComparer(_tableInfo.Context);
		_giFieldtoBaseFieldMap = (_tableInfo.ShowGraphicalIndicators ? CreateFieldDataElementsForGraphicalIndicators(_tableInfo.Fields, _aggregateCfDefs) : new Dictionary<FieldDataElement, FieldDataElement>());
		foreach (FieldDataElement item in _tableInfo.Fields.Concat(_giFieldtoBaseFieldMap.Keys))
		{
			if (string.IsNullOrEmpty(item.FieldName) || (!item.SendData && !item.SendLocalized))
			{
				continue;
			}
			GridField val = new GridField();
			_fieldToFieldDataElementMap[val] = item;
			CustomFieldDefinition value = null;
			if (item.IsCustomField)
			{
				if (_aggregateCfDefs.TryGetValue(new Guid(item.FieldName), out value))
				{
					item.ConversionType = value.ConvType;
					val.MultiValue = value.IsMultiValue;
					if (value.LookupTable != null)
					{
						val.CustomComparer = new ValueComparer(value.LookupTable.Compare);
						if (!value.IsMultiValue)
						{
							val.HierarchyTable = value.LookupTable.Hierarchy;
						}
					}
					val.EditMode = (EditMode)((_tableInfo.EditingEnabled && _tableInfo.CustomFieldEditingEnabled && value.Formula == null) ? ((value.SummaryRollup == CustomField.SummaryRollup.None) ? 1 : 3) : 0);
				}
			}
			else
			{
				val.EditMode = (EditMode)(_tableInfo.EditingEnabled ? ((int)item.EditMode) : 0);
			}
			bool flag = item.ConversionType.HasValue && (item.ConversionType == ConversionType.Date || item.ConversionType == ConversionType.StartDate || item.ConversionType == ConversionType.FinishDate || item.ConversionType == ConversionType.FinishDateRoundedDown || item.ConversionType == ConversionType.UTCDate);
			val.FieldKey = item.FieldName;
			val.SerializeDataValue = item.SendData || (flag && _tableInfo.EditingEnabled);
			val.SerializeLocalizedValue = item.SendLocalized;
			val.PropertyTypeId = ((item.PropertyTypeId != null) ? item.PropertyTypeId : GeneratePropertyTypeId((!item.ConversionType.HasValue) ? ConversionType.String : item.ConversionType.Value, (!flag || _jsGridSerializerArguments.ShowTimeWithDates) ? null : "notime", (value != null && value.LookupTable != null) ? new ConversionType?(ConversionType.Guid) : ((ConversionType?)null)));
			if (val.PropertyTypeId.Equals("String"))
			{
				val.CustomComparer = new ValueComparer(pJLocalStringComparer.Compare);
			}
			if (_giFieldtoBaseFieldMap.ContainsKey(item))
			{
				val.MultiValue = _aggregateCfDefs[new Guid(_giFieldtoBaseFieldMap[item].FieldName)].IsMultiValue;
			}
			_fieldKeyConvTypeMap[val.FieldKey] = item.ConversionType;
			if (item.ConversionType.HasValue && _tableInfo.GetLookupType(item.ConversionType.Value) != null)
			{
				dictionary[item.ConversionType.Value] = _tableInfo.GetLookupType(item.ConversionType.Value);
			}
			if (flag)
			{
				item.TextConvFormat = ((!_jsGridSerializerArguments.ShowTimeWithDates) ? 1 : 3);
				val.DateOnly = !_tableInfo.AllowTimeInDatePicker;
				if (val.CustomComparer == null)
				{
					val.CustomComparer = new ValueComparer(CompareDates);
				}
			}
			if (item.ConversionType.HasValue && TextConverter.ConversionTypeUsesLocaleCulture(item.ConversionType.Value) && _tableInfo.Context.LanguageCulture.TextInfo.IsRightToLeft != _tableInfo.Context.LocaleCulture.TextInfo.IsRightToLeft)
			{
				val.TextDirection = (TextDirection)(_tableInfo.Context.LocaleCulture.TextInfo.IsRightToLeft ? 1 : 2);
			}
			val.Localizer = ConstructGridFieldLocalizer(item, value, _tableInfo);
			_fieldKeyGridFieldMap[val.FieldKey] = val;
		}
		_lookupTypes = dictionary.Values;
	}

	private IEnumerable<Guid> PostSliceIdsToUids(IEnumerable<int> entityIds)
	{
		DataColumn keyColumn = _tableInfo.MainTable.Columns[_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Key]];
		DataColumn uidKeyColumn = _tableInfo.MainTable.Columns[_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.UidKey]];
		Dictionary<int, Guid> index = (from dr in _tableInfo.MainTable.Rows.OfType<DataRow>()
			where (Guid)dr[uidKeyColumn] != Guid.Empty && entityIds.Contains((int)dr[keyColumn])
			select dr).ToDictionary((DataRow dr) => (int)dr[keyColumn], (DataRow dr) => (Guid)dr[uidKeyColumn]);
		return entityIds.Select((int id) => index[id]).ToArray();
	}

	private SliceUpdate AddFieldsAfterSlice(IEnumerable<object> entityKeys)
	{
		IEnumerable<Guid> entityUids = ((!_tableInfo.IsIdUsedAsKey) ? entityKeys.OfType<Guid>() : PostSliceIdsToUids(entityKeys.OfType<int>()));
		SliceUpdateBuilder sliceUpdateBuilder = new SliceUpdateBuilder();
		if (_tableInfo.ShouldDoPostSliceCustomFieldsQuery)
		{
			AddCustomFieldsAfterSlice(entityUids, sliceUpdateBuilder);
		}
		if (_tableInfo.ShouldDoPostSliceIntrinsicFieldsQuery)
		{
			AddIntrinsicFieldsAfterSlice(entityUids, sliceUpdateBuilder);
		}
		if (_tableInfo.ShouldDoPostSliceCustomFieldsQuery || _tableInfo.ShouldDoPostSliceIntrinsicFieldsQuery)
		{
			AppendPostSliceGridColumnsAndFields(sliceUpdateBuilder);
		}
		SliceUpdate val = sliceUpdateBuilder.ToSliceUpdate();
		if (_tableInfo.IsIdUsedAsKey)
		{
			DataColumn keyColumn = _tableInfo.MainTable.Columns[_tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Key]];
			val.NewValues = val.NewValues.ToDictionary((KeyValuePair<object, IDictionary<string, object>> entry) => _tableInfo.GetDataRowByRecordUidKey((Guid)entry.Key)[keyColumn], (KeyValuePair<object, IDictionary<string, object>> entry) => entry.Value);
		}
		return val;
	}

	private void AddCustomFieldsAfterSlice(IEnumerable<Guid> entityUids, SliceUpdateBuilder sliceUpdateBuilder)
	{
		DataTable dataTable = _tableInfo.QueryPostSliceCustomFields(entityUids, _originalCfDefs);
		DictionaryFieldValueWriter fieldValueWriter = sliceUpdateBuilder.FieldValueWriter;
		if (dataTable == null || dataTable.Rows.Count == 0)
		{
			return;
		}
		DataColumn cfUidCol = dataTable.Columns["MD_PROP_UID"];
		IDictionary<Guid, IGrouping<Guid, DataRow>> cfValueTableIdx = dataTable.BuildChainedIndex((DataRow dr) => (Guid)dr[cfUidCol]);
		foreach (string postSliceCustomFieldName in _tableInfo.PostSliceCustomFieldNames)
		{
			Guid key = new Guid(postSliceCustomFieldName);
			if (_aggregateCfDefs.ContainsKey(key))
			{
				CustomFieldManager.DePivotCustomFieldValues(_aggregateCfDefs[key], cfValueTableIdx, _tableInfo, _originalCfDefs, key.ToString(string.Empty, CultureInfo.InvariantCulture), fieldValueWriter);
			}
		}
	}

	private void AddIntrinsicFieldsAfterSlice(IEnumerable<Guid> entityUids, SliceUpdateBuilder sliceUpdateBuilder)
	{
		DataTable dataTable = _tableInfo.QueryPostSliceIntrinsicFields(entityUids);
		DictionaryFieldValueWriter fieldValueWriter = sliceUpdateBuilder.FieldValueWriter;
		string columnName = _tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.UidKey];
		foreach (DataRow row in dataTable.Rows)
		{
			Guid recordKey = row.Field<Guid>(columnName);
			foreach (string postSliceIntrinsicFieldName in _tableInfo.PostSliceIntrinsicFieldNames)
			{
				fieldValueWriter.WriteFieldValue(recordKey, postSliceIntrinsicFieldName, row[postSliceIntrinsicFieldName], isListValue: false);
			}
		}
	}

	private void AppendPostSliceGridColumnsAndFields(SliceUpdateBuilder sliceUpdateBuilder)
	{
		Dictionary<string, string> colKeyAfterColKeyMap = _tableInfo.PostSliceColumnNames.ToDictionary((Tuple<GridColumn, string> tuple) => ((BaseGridColumn)tuple.Item1).ColumnKey, (Tuple<GridColumn, string> tuple) => tuple.Item2);
		GridField[] gridFields = _fieldKeyGridFieldMap.Values.Where(IsPostSliceGridField).ToArray();
		GridColumn[] gridColumns = _tableInfo.PostSliceColumnNames.Select((Tuple<GridColumn, string> tuple) => tuple.Item1).ToArray();
		sliceUpdateBuilder.Append(gridFields);
		sliceUpdateBuilder.Append(gridColumns);
		sliceUpdateBuilder.Append(colKeyAfterColKeyMap);
	}

	private static void HandleManualFields(GridSerializer gds, TableQueryInfo tableInfo)
	{
		IEnumerable<string> enumerable = ManualFieldUtil.ManualFields.Where((string manFk) => gds.GridFieldMap.ContainsKey(manFk) && tableInfo.MainTable.Columns.Contains(manFk));
		foreach (DataRow row in tableInfo.MainTable.Rows)
		{
			foreach (string item in enumerable)
			{
				if ((bool)row["TASK_IS_MANUAL"] || ManualFieldUtil.IsBaselineManualField(item))
				{
					string columnName = ManualFieldUtil.ManKeyToTextKey(item);
					if (!row.IsNull(columnName))
					{
						row[item] = row[columnName];
					}
				}
			}
		}
		tableInfo.MainTable.AcceptChanges();
		enumerable.Select((string key) => gds.GridFieldMap[key]).Apply(delegate(GridField gf)
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Expected O, but got Unknown
			PropertyTypeIdParts propertyTypeIdParts = PropertyTypeIdParts.ParsePropertyTypeId(gf.PropertyTypeId);
			gf.PropertyTypeId = GeneratePropertyTypeId(propertyTypeIdParts.ConvType, propertyTypeIdParts.ExtendedName + "(manual)", propertyTypeIdParts.DeserializationConvType);
			gf.CustomComparer = new ValueComparer(new ManualFieldComparer(tableInfo.Context, gf.CustomComparer).Compare);
			if (gf.Localizer != null)
			{
				ValueLocalizer origLocalizer = gf.Localizer;
				gf.Localizer = (ValueLocalizer)((DataRow dr, object value) => (value as string) ?? origLocalizer.Invoke(dr, value));
			}
		});
	}

	private static IDictionary<string, bool> GetGraphicalIndicatorInfo(IEnumerable<CustomFieldDefinition> cfDefs)
	{
		return cfDefs.Where((CustomFieldDefinition cfDef) => cfDef.IsGraphicalIndicator).ToDictionary((CustomFieldDefinition cfDef) => cfDef.Uid.ToString(string.Empty, CultureInfo.InvariantCulture), (CustomFieldDefinition cfDef) => cfDef.ShowGraphicalIndicatorToolTip);
	}

	private static object PJKeyDeserializer(string key)
	{
		if (!PSUtility.TryParseGuid(key, out var guid))
		{
			return key;
		}
		return guid;
	}

	private void AddLinkColumns(DataTable links, string predColName, string succColName)
	{
		DataColumn dataColumn = null;
		DataColumn dataColumn2 = null;
		IDictionary<Guid, DataRow> idx = _tableInfo.GetIndex<Guid>("TASK_UID");
		if (predColName != null)
		{
			_tableInfo.MainTable.Columns.Add(dataColumn = new DataColumn(predColName, typeof(IEnumerable<TaskLink>)));
		}
		if (succColName != null)
		{
			_tableInfo.MainTable.Columns.Add(dataColumn2 = new DataColumn(succColName, typeof(IEnumerable<TaskLink>)));
		}
		Func<Guid, DataRow, TaskLink> func = (Guid key, DataRow dr) => CreateTaskLink(key, (int)dr["LINK_TYPE"], (int)dr["LINK_LAG"], (int)dr["LINK_LAG_FMT"], idx[key].Table.Columns.Contains("TASK_OPTINDX") ? ((double?)idx[key]["TASK_OPTINDX"]) : ((double?)null), _tableInfo.EditingEnabled ? ((int?)null) : (idx[key].Table.Columns.Contains("TASK_ID") ? ((int?)idx[key]["TASK_ID"]) : new int?(0)));
		foreach (DataRowView item in links.DefaultView)
		{
			Guid guid = (Guid)item["LINK_SUCC_UID"];
			Guid guid2 = (Guid)item["LINK_PRED_UID"];
			if (dataColumn != null)
			{
				if (idx.ContainsKey(guid))
				{
					if (idx.ContainsKey(guid2))
					{
						if (idx[guid][dataColumn] == null || idx[guid][dataColumn] is DBNull)
						{
							idx[guid][dataColumn] = new List<TaskLink>();
						}
						((IList<TaskLink>)idx[guid][dataColumn]).Add(func(guid2, item.Row));
					}
					else
					{
						ULS.SendTraceTag(5841296u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Unknown predecessor task UID {0} in link table.", guid2);
					}
				}
				else
				{
					ULS.SendTraceTag(5841297u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Unknown successor task UID {0} in link table.", guid);
				}
			}
			if (dataColumn2 == null)
			{
				continue;
			}
			if (idx.ContainsKey(guid))
			{
				if (idx.ContainsKey(guid2))
				{
					if (idx[guid2][dataColumn] == null || idx[guid2][dataColumn] is DBNull)
					{
						idx[guid2][dataColumn] = new List<TaskLink>();
					}
					((IList<TaskLink>)idx[guid2][dataColumn]).Add(func(guid, item.Row));
				}
				else
				{
					ULS.SendTraceTag(5841298u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Unknown predecessor task UID {0} in link table.", guid2);
				}
			}
			else
			{
				ULS.SendTraceTag(5841299u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Unknown successor task UID {0} in link table.", guid);
			}
		}
	}

	public static TaskLink CreateTaskLink(Guid recordKey, int linkType, int linkLag, int linkLagFmt, double? optIdx, int? taskId)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		if (linkLag == 0)
		{
			obj = null;
		}
		else
		{
			GridDuration gridDuration = new GridDuration();
			gridDuration.Value = linkLag;
			gridDuration.Format = (DurationFormatType)Enum.ToObject(typeof(DurationFormatType), linkLagFmt);
			obj = gridDuration;
		}
		GridDuration lagDuration = (GridDuration)obj;
		TaskLink taskLink = new TaskLink();
		taskLink.Key = recordKey;
		taskLink.Type = (LinkType)Enum.ToObject(typeof(LinkType), linkType);
		taskLink.LagDuration = lagDuration;
		taskLink.OptIdx = ((!optIdx.HasValue) ? 0.0 : optIdx.Value);
		taskLink.TaskId = taskId;
		return taskLink;
	}

	private static IDictionary<FieldDataElement, FieldDataElement> CreateFieldDataElementsForGraphicalIndicators(IEnumerable<FieldDataElement> fields, IDictionary<Guid, CustomFieldDefinition> cfDefs)
	{
		Dictionary<FieldDataElement, FieldDataElement> dictionary = new Dictionary<FieldDataElement, FieldDataElement>();
		foreach (FieldDataElement field in fields)
		{
			if (field.IsCustomField && cfDefs.TryGetValue(new Guid(field.FieldName), out var value) && value.IsGraphicalIndicator)
			{
				dictionary[new FieldDataElement(field.TableName, field.FieldName + "_GI", sendLocalized: false, ConversionType.Number)] = field;
			}
		}
		return dictionary;
	}

	public static string GeneratePropertyTypeId(ConversionType convType, string extendedName, ConversionType? deserializationConvType)
	{
		bool flag = deserializationConvType.HasValue && deserializationConvType.Value != convType;
		string format = ((!string.IsNullOrEmpty(extendedName)) ? (flag ? "{0}[{1}]_{2}" : "{0}_{2}") : (flag ? "{0}[{1}]" : "{0}"));
		return string.Format(CultureInfo.InvariantCulture, format, new object[3] { convType, deserializationConvType, extendedName });
	}

	private static int CompareDates(object x, object y, bool strict)
	{
		DateTime? dateTime = x as DateTime?;
		DateTime? dateTime2 = y as DateTime?;
		if (!strict)
		{
			if (dateTime.HasValue)
			{
				dateTime = dateTime.Value.Date;
			}
			if (dateTime2.HasValue)
			{
				dateTime2 = dateTime2.Value.Date;
			}
		}
		return GridSerializer.DefaultCompare((object)dateTime, (object)dateTime2, strict);
	}

	private static ValueLocalizer ConstructGridFieldLocalizer(FieldDataElement el, CustomFieldDefinition cfDef, TableQueryInfo tableInfo)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		ValueLocalizer val = null;
		ValueLocalizer val2 = null;
		tableInfo.CustomValueLocalizers.TryGetValue(el.FieldName, out var customLocalizer);
		ValueLocalizer defaultLocalizer;
		if (el.IsCustomField)
		{
			if (cfDef == null)
			{
				defaultLocalizer = (ValueLocalizer)((DataRow row, object dataValue) => (string)null);
			}
			else
			{
				if (val == null)
				{
					val = (ValueLocalizer)((DataRow row, object dataValue) => (dataValue != null) ? cfDef.GetLocalizedValue(dataValue, el.TextConvFormat, tableInfo.GetTextConvForRecord(row)) : null);
				}
				defaultLocalizer = val;
			}
		}
		else if (el.ConversionType.HasValue && TextConverter.IsConvTypeSupported(el.ConversionType.Value))
		{
			ValueLocalizer val3 = null;
			TextConvFormatSource.SourceInfo fmtSource = TextConvFormatSource.GetFormatSourceInfo(el.FieldName);
			if (fmtSource != null && tableInfo.MainTable.Columns.Contains(fmtSource.FormatFieldName))
			{
				if (val3 == null)
				{
					val3 = (ValueLocalizer)delegate(DataRow row, object dataValue)
					{
						int num = row.GetValue<int>(fmtSource.FormatFieldName);
						if (!fmtSource.FormatValidator(num))
						{
							num = el.TextConvFormat;
						}
						return (dataValue != null) ? tableInfo.GetTextConvForRecord(row).ToString(el.ConversionType.Value, num, dataValue) : null;
					};
				}
				defaultLocalizer = val3;
			}
			else
			{
				if (val2 == null)
				{
					val2 = (ValueLocalizer)((DataRow row, object dataValue) => (dataValue != null) ? tableInfo.GetTextConvForRecord(row).ToString(el.ConversionType.Value, el.TextConvFormat, dataValue) : null);
				}
				defaultLocalizer = val2;
			}
		}
		else
		{
			defaultLocalizer = (ValueLocalizer)((DataRow row, object dataValue) => dataValue?.ToString());
		}
		if (customLocalizer != null)
		{
			return (ValueLocalizer)((DataRow row, object dataValue) => customLocalizer.Invoke(row, dataValue) ?? defaultLocalizer.Invoke(row, dataValue));
		}
		return defaultLocalizer;
	}

	public static bool TryBuildObjectFromPropTypeIdAndSerializedValue(string propTypeId, string serializedValue, out object createdObject)
	{
		ConversionType deserializationConvType = PropertyTypeIdParts.ParsePropertyTypeId(propTypeId).DeserializationConvType;
		bool flag = ObjectDeserializer.Deserialize(deserializationConvType, serializedValue, out createdObject);
		if (!flag && propTypeId.Contains("(manual)"))
		{
			flag = ObjectDeserializer.Deserialize(ConversionType.String, serializedValue, out createdObject);
		}
		if (!flag && string.IsNullOrEmpty(serializedValue))
		{
			createdObject = null;
			flag = true;
		}
		return flag;
	}

	public static void NormalizeDataColumnTypes(TableQueryInfo tableInfo)
	{
		string tempColumnName = tableInfo.MainTable.GetTemporaryColumnName();
		tableInfo.MainTable.Columns.OfType<DataColumn>().ToArray().Apply(delegate(DataColumn origCol)
		{
			ConversionType conversionType = tableInfo.GetConversionType(origCol.ColumnName);
			if (conversionType != ConversionType.Invalid && conversionType != ConversionType.String)
			{
				Type dataType = origCol.DataType;
				Type systemType = TextConverter.GetSystemType(conversionType);
				if (systemType != dataType && systemType != null && dataType != typeof(object) && dataType != typeof(Guid))
				{
					string columnName = origCol.ColumnName;
					origCol.ColumnName = tempColumnName;
					DataColumn column = tableInfo.MainTable.Columns.Add(columnName, systemType);
					foreach (DataRow row in tableInfo.MainTable.Rows)
					{
						if (!row.IsNull(origCol))
						{
							row[column] = System.Convert.ChangeType(row[origCol], systemType, CultureInfo.InvariantCulture);
						}
					}
					tableInfo.MainTable.Columns.Remove(tempColumnName);
				}
			}
		});
	}
}
