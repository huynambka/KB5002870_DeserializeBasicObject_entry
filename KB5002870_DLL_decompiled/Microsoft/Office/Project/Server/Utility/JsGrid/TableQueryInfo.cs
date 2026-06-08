using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal abstract class TableQueryInfo
{
	public enum ImportantColumn
	{
		Key,
		OutlineText,
		ParentKey,
		Start,
		Finish,
		IsMilestone,
		IsSummary,
		IsCritical,
		IsExternal,
		ProjectType,
		OutlineLevel,
		Predecessors,
		UidKey
	}

	public enum GanttSourceType
	{
		None,
		Task,
		Assignment
	}

	private IPlatformContext _context;

	private DataStoreEnum _store;

	private HashSet<string> _postSliceCustomFieldNames = new HashSet<string>();

	private HashSet<string> _postSliceIntrinsicFieldNames = new HashSet<string>();

	private IList<Tuple<GridColumn, string>> _postSliceColumnNames = new List<Tuple<GridColumn, string>>();

	private static ConcurrentDictionary<int, IDictionary<ConversionType, LookupTypeInfo>> _lookupTypeCache = new ConcurrentDictionary<int, IDictionary<ConversionType, LookupTypeInfo>>();

	private IDictionary<string, ValueLocalizer> _customValueLocalizers = new Dictionary<string, ValueLocalizer>();

	private DataTable _mainTable;

	private IDictionary<string, IDictionary> _builtIndicies = new Dictionary<string, IDictionary>();

	private bool? _protectedActuals;

	public abstract string Name { get; }

	public abstract IDictionary<ImportantColumn, string> ImportantColumnNames { get; }

	public abstract bool HierarchyEnabled { get; }

	public abstract bool GanttEnabled { get; }

	public abstract bool LinksEnabled { get; }

	public abstract FieldOrderCollection DefaultSort { get; }

	public abstract string CustomFieldTableName { get; }

	public abstract IEnumerable<FieldDataElement> Fields { get; }

	public virtual bool EditingEnabled => false;

	public virtual bool CustomFieldEditingEnabled => false;

	public virtual bool SupportsSummaryTasks => true;

	public virtual GanttSourceType GanttSource => GanttSourceType.None;

	public virtual bool ShowGraphicalIndicators => true;

	public virtual bool AllowTimeInDatePicker => true;

	protected virtual ViewConstants.ViewType ViewType => ViewConstants.ViewType.NONE;

	protected virtual IEnumerable<Entity> Entities => null;

	protected virtual IEnumerable<string> TableNames => null;

	public virtual bool HasUnfilteredHierarchy => false;

	public virtual bool ManualFieldsEnabled => false;

	public virtual bool UseSecondaryCustomFieldUid => false;

	public virtual bool ShouldDoPostSliceCustomFieldsQuery => false;

	public virtual bool ShouldDoPostSliceIntrinsicFieldsQuery => false;

	public bool IsIdUsedAsKey => ImportantColumnNames[ImportantColumn.Key] != ImportantColumnNames[ImportantColumn.UidKey];

	public virtual bool IncludeSummaryValuesInGroupRollup => false;

	public virtual string KeysTableName => string.Empty;

	public IPlatformContext Context => _context;

	public virtual int LCID => Context.LCID;

	public DataStoreEnum Store => _store;

	public HashSet<string> PostSliceCustomFieldNames => _postSliceCustomFieldNames;

	public HashSet<string> PostSliceIntrinsicFieldNames => _postSliceIntrinsicFieldNames;

	public IList<Tuple<GridColumn, string>> PostSliceColumnNames => _postSliceColumnNames;

	public Func<string, bool> ShouldMoveCustomFieldToPostSlicePopulation { get; set; }

	public Func<string, bool> ShouldMoveIntrinsicFieldToPostSlicePopulation { get; set; }

	public virtual Guid LocalCustomFieldProjectUid => Guid.Empty;

	public virtual IEnumerable<Guid> AdditionalCustomFieldDefinitionsToLoad => new Guid[0];

	public virtual IEnumerable<string> RequiredFieldsForGantt { get; set; }

	public virtual string CostCustomFieldCurrency => new Microsoft.Office.Project.Server.BusinessLayer.Admin(Context).GetServerCurrency();

	public DAL.StoreDal DAL
	{
		get
		{
			if (Store != DataStoreEnum.WorkingStore)
			{
				return Context.Dal.Operational;
			}
			return Context.Dal.Working;
		}
	}

	private IDictionary<ConversionType, LookupTypeInfo> LookupTypeCache => GetLookupTypeCache(Context);

	public IDictionary<string, ValueLocalizer> CustomValueLocalizers => _customValueLocalizers;

	public DataTable MainTable
	{
		get
		{
			return _mainTable;
		}
		set
		{
			_mainTable = value;
			ValidateImportantColumns();
		}
	}

	public bool ProtectedActuals
	{
		get
		{
			if (!_protectedActuals.HasValue)
			{
				_protectedActuals = Context.Dal.Operational.Admin.ReadActualsProtected();
			}
			return _protectedActuals.Value;
		}
	}

	public virtual bool PresenceEnabled => Context.Site.WebApplication.PresenceEnabled;

	public virtual IDictionary<string, string> PresenceDisplayNameToIdentifierFieldMap => new Dictionary<string, string>();

	public abstract TextConverter GetTextConvForRecord(DataRow row);

	public virtual IEnumerable<string> GetRequiredPreSliceFields(IEnumerable<string> requiredFields)
	{
		return new string[0];
	}

	public virtual CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
	{
		return new CustomFieldUtility(Context, Store).LoadEnterpriseCustomFieldDefinitions(mdPropUids);
	}

	public void AddPostSliceColumn(GridColumn gc, string afterColumnKey)
	{
		_postSliceColumnNames.Add(new Tuple<GridColumn, string>(gc, afterColumnKey));
	}

	public virtual LookupTypeInfo GetLookupType(ConversionType type)
	{
		LookupTypeCache.TryGetValue(type, out var value);
		return value;
	}

	public static IDictionary<ConversionType, LookupTypeInfo> GetLookupTypeCache(IPlatformContext context)
	{
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		if (!_lookupTypeCache.TryGetValue(context.LCID, out var value))
		{
			value = new[]
			{
				new
				{
					ConvType = ConversionType.ConstraintType,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Task.ConstraintType)
				},
				new
				{
					ConvType = ConversionType.ContourType,
					Enumeration = typeof(ContourType)
				},
				new
				{
					ConvType = ConversionType.ResourceType,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Resource.Type)
				},
				new
				{
					ConvType = ConversionType.CoreResourceType,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Resource.CoreType)
				},
				new
				{
					ConvType = ConversionType.BookingType,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Resource.BookingType)
				},
				new
				{
					ConvType = ConversionType.TaskType,
					Enumeration = typeof(TaskType)
				},
				new
				{
					ConvType = ConversionType.Accrual,
					Enumeration = typeof(Accrual)
				},
				new
				{
					ConvType = ConversionType.StatusUpdateType,
					Enumeration = typeof(StatusUpdateType)
				},
				new
				{
					ConvType = ConversionType.EVMETH,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Task.EarnedValueMethod)
				},
				new
				{
					ConvType = ConversionType.ProjectType,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Project.ProjectType)
				},
				new
				{
					ConvType = ConversionType.TaskStatus,
					Enumeration = typeof(TaskStatus)
				},
				new
				{
					ConvType = ConversionType.WorflowStageStatus,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Workflow.StageStatus)
				},
				new
				{
					ConvType = ConversionType.CommittedDecisionResult,
					Enumeration = typeof(Microsoft.Office.Project.Server.Library.Optimizer.CommittedDecisionResult)
				},
				new
				{
					ConvType = ConversionType.EngagementStatus,
					Enumeration = typeof(ResourceEngagements.Status)
				}
			}.ToDictionary(info => info.ConvType, info => new LookupTypeInfo(info.ConvType.ToString(), (IEnumerable<LookupTypeItem>)GetLookupTableItems(context, info.ConvType, info.Enumeration, sorted: false)));
			value[ConversionType.YesNo] = new LookupTypeInfo(ConversionType.YesNo.ToString(), (IEnumerable<LookupTypeItem>)GetYesNoLookupTableItems(context));
			IDictionary<ConversionType, LookupTypeInfo> dictionary = value;
			LookupTypeInfo val = new LookupTypeInfo(ConversionType.TaskMode.ToString(), (IEnumerable<LookupTypeItem>)GetTaskModeLookupTableItems(context));
			val.ShowImage = true;
			val.ShowText = false;
			dictionary[ConversionType.TaskMode] = val;
			_lookupTypeCache[context.LCID] = value;
		}
		return value;
	}

	private static IList<LookupTypeItem> GetYesNoLookupTableItems(ITextConvCultureProvider context)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		TextConverter textConverter = new TextConverter(context);
		return (IList<LookupTypeItem>)(object)new LookupTypeItem[2]
		{
			new LookupTypeItem((object)false, textConverter.ToString(ConversionType.YesNo, false)),
			new LookupTypeItem((object)true, textConverter.ToString(ConversionType.YesNo, true))
		};
	}

	private static IList<LookupTypeItem> GetTaskModeLookupTableItems(ITextConvCultureProvider context)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		string text = "/" + SPUtility.ContextLayoutsFolder;
		TextConverter textConverter = new TextConverter(context);
		LookupTypeItem[] array = (LookupTypeItem[])(object)new LookupTypeItem[2];
		LookupTypeItem val = new LookupTypeItem((object)false, textConverter.ToString(ConversionType.TaskMode, false));
		val.ImageUrl = text + "/inc/pwa/images/AutoTask.png";
		array[0] = val;
		LookupTypeItem val2 = new LookupTypeItem((object)true, textConverter.ToString(ConversionType.TaskMode, true));
		val2.ImageUrl = text + "/inc/pwa/images/ManualTask.png";
		array[1] = val2;
		return array;
	}

	private static IList<LookupTypeItem> GetLookupTableItems(ITextConvCultureProvider context, ConversionType t, Type enumType, bool sorted)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		List<LookupTypeItem> list = new List<LookupTypeItem>();
		TextConverter textConverter = new TextConverter(context);
		foreach (int value in Enum.GetValues(enumType))
		{
			string text = textConverter.ToString(t, -1, value);
			if (text != null)
			{
				list.Add(new LookupTypeItem((object)value, text));
			}
		}
		if (sorted)
		{
			PJLocalStringComparer localStringComparer = new PJLocalStringComparer(context);
			list.Sort((LookupTypeItem x, LookupTypeItem y) => localStringComparer.Compare(x.LocalString, y.LocalString));
		}
		return list;
	}

	public abstract DataSet Query();

	public virtual DataTable GetUnfilteredHierarchyTable()
	{
		throw new NotImplementedException();
	}

	public virtual DateTime[] GetEarliestAndLatestDates()
	{
		throw new NotImplementedException();
	}

	public virtual CustomFieldDataSet LoadLocalCustomFieldDefinitions()
	{
		throw new NotImplementedException();
	}

	public virtual bool ShouldIncludeRow(DataRow row, OrderInfo inf)
	{
		return true;
	}

	public IDictionary<T, DataRow> GetIndex<T>(string columnName)
	{
		if (MainTable == null)
		{
			return null;
		}
		if (_builtIndicies.ContainsKey(columnName))
		{
			return (IDictionary<T, DataRow>)_builtIndicies[columnName];
		}
		DataColumn dc = MainTable.Columns[columnName];
		IDictionary dictionary = (_builtIndicies[columnName] = (IDictionary)MainTable.BuildIndex((DataRow dr) => (T)dr[dc]));
		return (IDictionary<T, DataRow>)dictionary;
	}

	public DataRow GetDataRowByRecordUidKey(Guid key)
	{
		IDictionary<Guid, DataRow> index = GetIndex<Guid>(ImportantColumnNames[ImportantColumn.UidKey]);
		if (!index.ContainsKey(key))
		{
			return null;
		}
		return index[key];
	}

	public void SetGridRowStyles(GridSerializer serializer, DataTable tbl)
	{
		foreach (DataRow row in tbl.Rows)
		{
			string styleForRow = GetStyleForRow(row);
			if (styleForRow != null)
			{
				row[serializer.GridRowStyleIdColumnName] = styleForRow;
			}
		}
	}

	public void SetEditModes(GridSerializer serializer, DataTable tbl)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		foreach (DataRow row in tbl.Rows)
		{
			EditMode? editModeForRow = GetEditModeForRow(row);
			if (editModeForRow.HasValue)
			{
				row[serializer.RecordEditModeColumnName] = editModeForRow.Value;
			}
		}
	}

	public virtual string GetStyleForRow(DataRow dr)
	{
		return null;
	}

	public virtual EditMode? GetEditModeForRow(DataRow dr)
	{
		return null;
	}

	public bool IsGroupingRow(DataRow dr)
	{
		return dr[ImportantColumnNames[ImportantColumn.Key]].ToString().StartsWith("grp_", StringComparison.Ordinal);
	}

	protected ConversionType? GetConversionTypeCore(string fieldName)
	{
		if (ViewType == ViewConstants.ViewType.NONE)
		{
			return TextConvUtilities.GetConversionType(fieldName, TableNames, Entities);
		}
		return ConversionTypeManager.GetConversionType(Context, fieldName, ViewType);
	}

	public virtual ConversionType GetConversionType(string fieldName)
	{
		if (ViewType == ViewConstants.ViewType.NONE && (TableNames == null || Entities == null))
		{
			throw new InvalidOperationException("Either override the ViewType property (preferable), or the TableNames and Entities properties");
		}
		ConversionType? conversionTypeCore = GetConversionTypeCore(fieldName);
		if (!conversionTypeCore.HasValue)
		{
			return ConversionType.Invalid;
		}
		return conversionTypeCore.Value;
	}

	public virtual void PopulateGroupingRows(GridSerializer gs, IEnumerable<GroupingNode> nodes)
	{
	}

	public virtual DataTable QueryPostSliceCustomFields(IEnumerable<Guid> keys, CustomFieldDefinitionCollection cfDefCol)
	{
		return null;
	}

	public virtual DataTable QueryPostSliceIntrinsicFields(IEnumerable<Guid> keys)
	{
		return null;
	}

	public TableQueryInfo(IPlatformContext context, DataStoreEnum store)
	{
		_context = context;
		_store = store;
		if (store != DataStoreEnum.PublishedStore && store != DataStoreEnum.WorkingStore)
		{
			throw new ArgumentException("store must be published or working");
		}
	}

	private void ValidateImportantColumns()
	{
		if (!ImportantColumnNames.ContainsKey(ImportantColumn.Key))
		{
			throw new InvalidOperationException("The 'key' important column is required");
		}
		if (!ImportantColumnNames.ContainsKey(ImportantColumn.UidKey))
		{
			ImportantColumnNames[ImportantColumn.UidKey] = ImportantColumnNames[ImportantColumn.Key];
		}
		if (MainTable.Columns[ImportantColumnNames[ImportantColumn.UidKey]].DataType != typeof(Guid) && MainTable.Columns[ImportantColumnNames[ImportantColumn.UidKey]].DataType.UnderlyingSystemType != typeof(Guid))
		{
			throw new InvalidOperationException("The uidkey column must be of type Guid");
		}
		if (ImportantColumnNames[ImportantColumn.UidKey] != ImportantColumnNames[ImportantColumn.Key] && MainTable.Columns[ImportantColumnNames[ImportantColumn.Key]].DataType != typeof(int))
		{
			throw new InvalidOperationException("If the uidkey column is not the same ad the key column, the key column must be of type Int32");
		}
	}
}
