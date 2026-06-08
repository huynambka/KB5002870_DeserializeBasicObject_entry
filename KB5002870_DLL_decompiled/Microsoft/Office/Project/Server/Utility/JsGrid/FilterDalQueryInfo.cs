using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal abstract class FilterDalQueryInfo : TableQueryInfo
{
	private IEnumerable<Guid> projectUids = new Guid[0];

	private IEnumerable<FieldDataElement> _fields;

	protected Action<DataSet, FilterDal, Filter.FieldCollection> executyQueryAction;

	private DataTable _projectTable;

	private IDictionary<Guid, DataRow> _projectInfo;

	private Filter _filter;

	private IEnumerable<Filter.FieldBase> _originalFields;

	private IEnumerable<FieldDataElement> _requiredFieldsInternal;

	private static readonly Dictionary<string, string> HyperlinkFieldNameMap = new Dictionary<string, string>
	{
		{ "TASK_HYPERLINK_FRIENDLY_NAME", "TASK_HYPERLINK_HREF" },
		{ "TASK_HYPERLINK_ADDRESS", "TASK_HYPERLINK_HREF" },
		{ "TASK_HYPERLINK_SUB_ADDRESS", "TASK_HYPERLINK_HREF" },
		{ "ASSN_HYPERLINK_FRIENDLY_NAME", "AssignmentHyperlinkHref" },
		{ "ASSN_HYPERLINK_ADDRESS", "AssignmentHyperlinkHref" },
		{ "ASSN_HYPERLINK_SUB_ADDRESS", "AssignmentHyperlinkHref" },
		{ "RES_HYPERLINK_FRIENDLY_NAME", "RES_HYPERLINK_HREF" },
		{ "RES_HYPERLINK_ADDRESS", "RES_HYPERLINK_HREF" },
		{ "RES_HYPERLINK_SUB_ADDRESS", "RES_HYPERLINK_HREF" }
	};

	public IEnumerable<Guid> ProjectUids
	{
		get
		{
			return projectUids;
		}
		protected set
		{
			projectUids = value;
		}
	}

	public override IEnumerable<FieldDataElement> Fields
	{
		get
		{
			if (_fields == null)
			{
				_fields = BuildFields();
			}
			return _fields;
		}
	}

	public virtual IEnumerable<Guid> ProjectTableQueryUids => null;

	public virtual HashSet<string> ProjectTableQueryFields => null;

	protected DataTable ProjectTable
	{
		private get
		{
			if (_projectTable == null)
			{
				_projectTable = ReadProjectInfo(ProjectTableQueryUids);
			}
			return _projectTable;
		}
		set
		{
			_projectTable = value;
		}
	}

	public IDictionary<Guid, DataRow> ProjectInfo
	{
		get
		{
			if (_projectInfo == null)
			{
				DataColumn dc = ProjectTable.Columns["PROJ_UID"];
				_projectInfo = ProjectTable.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr.Field<Guid>(dc), ignoreMultipleEntries: true);
			}
			return _projectInfo;
		}
	}

	public virtual bool HasProjectUid => false;

	protected virtual Dictionary<string, string> TableMappings => null;

	public Filter Filter
	{
		get
		{
			return _filter;
		}
		protected set
		{
			_filter = value;
		}
	}

	public abstract string SQLName { get; }

	protected virtual string SQLViewName => Name;

	public override IEnumerable<string> RequiredFieldsForGantt
	{
		get
		{
			return base.RequiredFieldsForGantt;
		}
		set
		{
			base.RequiredFieldsForGantt = value;
			_requiredFieldsInternal = null;
		}
	}

	public override IDictionary<string, string> PresenceDisplayNameToIdentifierFieldMap
	{
		get
		{
			IDictionary<string, string> presenceDisplayNameToIdentifierFieldMap = base.PresenceDisplayNameToIdentifierFieldMap;
			presenceDisplayNameToIdentifierFieldMap["RES_NAME"] = "WRES_EMAIL";
			presenceDisplayNameToIdentifierFieldMap["RES_TIMESHEET_MGR_NAME"] = "RES_TIMESHEET_MGR_EMAIL";
			presenceDisplayNameToIdentifierFieldMap["RES_DEF_ASSN_OWNER_NAME"] = "RES_DEF_ASSN_OWNER_EMAIL";
			presenceDisplayNameToIdentifierFieldMap["PROJ_CHECKOUTBY"] = "PROJ_CHECKOUTBY_EMAIL";
			presenceDisplayNameToIdentifierFieldMap["ASSN_OWNER_NAME"] = "ASSN_OWNER_EMAIL";
			presenceDisplayNameToIdentifierFieldMap["ASSN_STATUS_MANAGER_NAME"] = "ASSN_STATUS_MANAGER_EMAIL";
			return presenceDisplayNameToIdentifierFieldMap;
		}
	}

	public abstract IList<FieldDataElement> RequiredFields { get; }

	private IEnumerable<FieldDataElement> RequiredFieldsInternal
	{
		get
		{
			if (_requiredFieldsInternal == null)
			{
				if (RequiredFieldsForGantt == null)
				{
					_requiredFieldsInternal = RequiredFields;
				}
				else
				{
					Dictionary<string, FieldDataElement> dictionary = RequiredFields.ToDictionary((FieldDataElement f) => f.FieldName, ignoreMultipleEntries: true);
					List<FieldDataElement> list = new List<FieldDataElement>();
					foreach (string item in RequiredFieldsForGantt)
					{
						if (dictionary.TryGetValue(item, out var value))
						{
							value.SendData = true;
							continue;
						}
						ConversionType? conversionTypeCore = GetConversionTypeCore(item);
						Guid guid;
						bool flag = PSUtility.TryParseGuid(item, out guid);
						list.Add(new FieldDataElement(flag ? CustomFieldTableName : Name, item)
						{
							ConversionType = (conversionTypeCore ?? ConversionTypeManager.GetConversionType(base.Context, item, ViewConstants.ViewType.PROJECT)),
							IsCustomField = flag
						});
					}
					_requiredFieldsInternal = RequiredFields.Concat(list).ToArray();
				}
			}
			return _requiredFieldsInternal;
		}
	}

	protected virtual bool EnforceTypedDataSetConstraints => true;

	public virtual bool FilterByRBS
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected virtual bool InstrumentQuery
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public virtual FilterDalQueryInfoMissingFields MissingFields => new FilterDalQueryInfoMissingFields();

	protected abstract Guid? FilterCategoryPermission { get; }

	protected abstract IEnumerable<Guid> FilterObjects { get; }

	protected abstract FilterDal.SelectQuery[] QueryTemplates { get; }

	protected abstract Dictionary<string, string> TableNamesMap { get; }

	protected abstract FilterDal.JoinClause[] Joins { get; }

	public FilterDalQueryInfo(IPlatformContext context, Filter filter)
		: this(context, DataStoreEnum.PublishedStore, filter)
	{
	}

	public FilterDalQueryInfo(IPlatformContext context, DataStoreEnum store, Filter filter)
		: base(context, store)
	{
		Filter = filter;
		_originalFields = new Filter.FieldBase[_filter.Fields.Count];
		_filter.Fields.CopyTo((Filter.FieldBase[])_originalFields);
		executyQueryAction = ExecuteQuery;
	}

	protected virtual IEnumerable<FieldDataElement> BuildFields()
	{
		Dictionary<string, FieldDataElement> r = RequiredFieldsInternal.ToDictionary((FieldDataElement el) => el.FormattedFieldName);
		foreach (Filter.FieldBase originalField in _originalFields)
		{
			string formattedFieldName = originalField.FormattedFieldName;
			if (!r.TryGetValue(formattedFieldName, out var value))
			{
				value = (r[formattedFieldName] = new FieldDataElement(originalField.TableName, originalField.FieldName));
			}
			value.SendLocalized = true;
		}
		List<FieldDataElement> hrefFieldDataElements = new List<FieldDataElement>();
		r.Values.Where((FieldDataElement el) => HyperlinkFieldNameMap.ContainsKey(el.FieldName)).Apply(delegate(FieldDataElement field)
		{
			hrefFieldDataElements.Add(new FieldDataElement(Name, HyperlinkFieldNameMap[field.FieldName]));
		});
		hrefFieldDataElements.Apply(delegate(FieldDataElement el)
		{
			if (!r.ContainsKey(el.FormattedFieldName))
			{
				el.SendData = true;
				r[el.FormattedFieldName] = el;
			}
		});
		if (PresenceEnabled)
		{
			List<FieldDataElement> presenceIdentifierFieldDataElements = new List<FieldDataElement>();
			r.Values.Where((FieldDataElement el) => PresenceDisplayNameToIdentifierFieldMap.ContainsKey(el.FieldName)).Apply(delegate(FieldDataElement field)
			{
				presenceIdentifierFieldDataElements.Add(new FieldDataElement(Name, PresenceDisplayNameToIdentifierFieldMap[field.FieldName]));
			});
			presenceIdentifierFieldDataElements.Apply(delegate(FieldDataElement el)
			{
				FieldDataElement value2 = null;
				if (!r.TryGetValue(el.FormattedFieldName, out value2))
				{
					r.Add(el.FormattedFieldName, el);
					value2 = el;
				}
				value2.SendData = true;
			});
		}
		Dictionary<string, Filter.FieldBase> filterFields = _filter.Fields.ToDictionary((Filter.FieldBase field) => field.FormattedFieldName, ignoreMultipleEntries: true);
		foreach (FieldDataElement item in r.Values.Where((FieldDataElement el) => filterFields.ContainsKey(el.FormattedFieldName)))
		{
			Filter.FieldBase fieldBase = filterFields[item.FormattedFieldName];
			item.IsCustomField = fieldBase is Filter.CustomField;
			item.ConversionType = item.ConversionType ?? GetConversionType(fieldBase.FieldName);
		}
		return r.Values;
	}

	protected void AddMissingFieldsToDataTable(DataTable table, Filter filter, HashSet<string> possibleMissingFields)
	{
		RequiredFieldsInternal.Where((FieldDataElement el) => !table.Columns.Contains(el.FieldName)).Apply(delegate(FieldDataElement el)
		{
			table.Columns.Add(new DataColumn(el.FieldName, el.ConversionType.HasValue ? TextConverter.GetSystemType(el.ConversionType.Value) : typeof(object)));
		});
		filter.Fields.Where((Filter.FieldBase f) => possibleMissingFields.Contains(f.FieldName) && !table.Columns.Contains(f.FieldName)).Apply(delegate(Filter.FieldBase f)
		{
			ConversionType conversionType = GetConversionType(f.FieldName);
			table.Columns.Add(new DataColumn(f.FieldName, (conversionType == ConversionType.Invalid) ? typeof(object) : TextConverter.GetSystemType(conversionType)));
		});
	}

	private void AddRequiredFields()
	{
		Dictionary<string, Filter.FieldBase> origFieldIdx = _filter.Fields.ToDictionary((Filter.FieldBase f) => f.FormattedFieldName, (Filter.FieldBase f) => f, ignoreMultipleEntries: true);
		RequiredFieldsInternal.Where((FieldDataElement el) => !origFieldIdx.ContainsKey(el.FormattedFieldName) && el.SelectData).Apply(delegate(FieldDataElement el)
		{
			_filter.Fields.Add(el.IsCustomField ? ((Filter.FieldBase)new Filter.CustomField(el.TableName, new Guid(el.FieldName), el.CustomFieldPropertyType)) : ((Filter.FieldBase)new Filter.Field(el.TableName, el.FieldName)));
		});
	}

	protected virtual Filter.FieldCollection GetFieldsForQuery(Filter.FieldCollection fieldCol)
	{
		ULS.SendTraceTag(19985600u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: GetFieldsForQuery: Getting HREF fields");
		List<Filter.Field> hrefFields = new List<Filter.Field>();
		fieldCol.Where((Filter.FieldBase field) => HyperlinkFieldNameMap.ContainsKey(field.FieldName)).Apply(delegate(Filter.FieldBase field)
		{
			hrefFields.Add(new Filter.Field(Name, HyperlinkFieldNameMap[field.FieldName]));
		});
		hrefFields.Where((Filter.Field f) => !fieldCol.Contains(f)).Apply(delegate(Filter.Field f)
		{
			fieldCol.Add(f);
			MissingFields.Add(f.FieldName);
		});
		if (PresenceEnabled)
		{
			ULS.SendTraceTag(19985601u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: GetFieldsForQuery: Getting presence identifier fields");
			List<Filter.Field> presenceIdentifierFields = new List<Filter.Field>();
			fieldCol.Where((Filter.FieldBase field) => PresenceDisplayNameToIdentifierFieldMap.ContainsKey(field.FieldName)).Apply(delegate(Filter.FieldBase field)
			{
				presenceIdentifierFields.Add(new Filter.Field(Name, PresenceDisplayNameToIdentifierFieldMap[field.FieldName]));
			});
			presenceIdentifierFields.Where((Filter.Field f) => !fieldCol.Contains(f)).Apply(delegate(Filter.Field f)
			{
				fieldCol.Add(f);
				MissingFields.Add(f.FieldName);
			});
		}
		if (ManualFieldsEnabled)
		{
			ULS.SendTraceTag(19985602u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: GetFieldsForQuery: Getting manual fields");
			Dictionary<string, Filter.FieldBase> origFieldIdx = fieldCol.ToDictionary((Filter.FieldBase field) => Filter.FieldBase.FormatFieldName(field.TableName, field.FieldName));
			ManualFieldUtil.ManualFields.Apply(delegate(string manFk)
			{
				if (origFieldIdx.ContainsKey(Filter.FieldBase.FormatFieldName(Name, manFk)) && !origFieldIdx.ContainsKey(Filter.FieldBase.FormatFieldName(Name, ManualFieldUtil.ManKeyToTextKey(manFk))))
				{
					string text = ManualFieldUtil.ManKeyToTextKey(manFk);
					fieldCol.Add(new Filter.Field(Name, text));
					MissingFields.Add(text);
				}
			});
		}
		if (base.ShouldMoveCustomFieldToPostSlicePopulation != null)
		{
			ULS.SendTraceTag(19985603u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Moving custom fields to 'post-slice' population");
			for (int num = fieldCol.Count - 1; num >= 0; num--)
			{
				if (base.ShouldMoveCustomFieldToPostSlicePopulation(fieldCol[num].FieldName))
				{
					base.PostSliceCustomFieldNames.Add(new Guid(fieldCol[num].FieldName).ToString(string.Empty, CultureInfo.InvariantCulture));
					fieldCol.RemoveAt(num);
				}
			}
		}
		if (base.ShouldMoveIntrinsicFieldToPostSlicePopulation != null)
		{
			ULS.SendTraceTag(21502148u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Moving intrinsic fields to 'post-slice' population");
			for (int num2 = fieldCol.Count - 1; num2 >= 0; num2--)
			{
				if (base.ShouldMoveIntrinsicFieldToPostSlicePopulation(fieldCol[num2].FieldName))
				{
					base.PostSliceIntrinsicFieldNames.Add(fieldCol[num2].FieldName);
					fieldCol.RemoveAt(num2);
				}
			}
		}
		return fieldCol;
	}

	private void UpdateManualFieldsDataTypes(FilterDal.QueryState st, DataTable dt)
	{
		if (ManualFieldsEnabled)
		{
			Dictionary<string, Type> oldTypes = new Dictionary<string, Type>();
			ManualFieldUtil.ManualFields.Where((string manualFieldKey) => dt.Columns.Contains(manualFieldKey)).Apply(delegate(string manualFieldKey)
			{
				oldTypes[manualFieldKey] = dt.Columns[manualFieldKey].DataType;
				dt.Columns[manualFieldKey].DataType = typeof(object);
			});
			st.FnGetTypeForField = delegate(string tableName, string fieldName)
			{
				oldTypes.TryGetValue(fieldName, out var value);
				return value;
			};
		}
	}

	public override DataTable QueryPostSliceCustomFields(IEnumerable<Guid> keys, CustomFieldDefinitionCollection cfDefs)
	{
		DataTable dataTable = null;
		if (keys.Any() && base.PostSliceCustomFieldNames.Any())
		{
			FilterDal.SelectQuery[] queryTemplates = QueryTemplates;
			FilterDal.SelectQuery selectQuery = queryTemplates.Where((FilterDal.SelectQuery qt) => qt.QueryName.Equals(CustomFieldTableName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
			if (selectQuery != null)
			{
				dataTable = new DataTable();
				IEnumerable<Guid> mdPropUids = base.PostSliceCustomFieldNames.SelectMany(delegate(string name)
				{
					IList<Guid> list = new List<Guid>();
					Guid guid = new Guid(name);
					list.Add(guid);
					Guid? guid2;
					if (CustomFields.IsLocalCustomField(guid))
					{
						guid2 = CustomFields.GetLocalCFComplementUid(guid);
					}
					else
					{
						CustomFieldDefinition enterpriseCFDefinition = cfDefs.GetEnterpriseCFDefinition(guid);
						guid2 = ((enterpriseCFDefinition.Uid != guid) ? new Guid?(enterpriseCFDefinition.Uid) : enterpriseCFDefinition.SecondaryUid);
					}
					if (guid2.HasValue)
					{
						list.Add(guid2.Value);
					}
					return list;
				});
				FilterDal.SelectQuery selectQuery2 = queryTemplates.Where((FilterDal.SelectQuery qt) => qt.QueryName.Equals(Name, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
				if (selectQuery2 != null)
				{
					string keyColumnName = ImportantColumnNames[ImportantColumn.UidKey];
					new FilterDal(base.Context.Dal, DataStoreEnum.PublishedStore).FillCustomFieldDataSet(new FilterDal.CustomFieldsQueryState(dataTable, selectQuery, ProjectUids, keys, mdPropUids, base.Store, keyColumnName, selectQuery2.MainTable.ObjectName, HasProjectUid));
				}
			}
			ConversionTypeManager.ConvertCustomFieldCosts(dataTable, toInternal: false);
		}
		return dataTable;
	}

	public override DataTable QueryPostSliceIntrinsicFields(IEnumerable<Guid> entityUids)
	{
		DataSet dataSet = InstantiateDataSet();
		if (entityUids.Any() && base.PostSliceIntrinsicFieldNames.Any())
		{
			FilterDal filterDal = new FilterDal(base.Context.Dal, base.Store);
			Filter filter = new Filter();
			filter.Fields.AddRange(base.PostSliceIntrinsicFieldNames.Select((string name) => new Filter.Field(name)));
			AddMissingFieldsToDataTable(dataSet.Tables[Name], filter, MissingFields);
			ExecuteQuery(dataSet, filterDal, filter.Fields, entityUids);
			ConversionTypeManager.ConvertCostColumns(dataSet.Tables[Name], toInternal: false, base.Context, ViewType);
		}
		return dataSet.Tables[Name];
	}

	public override DataSet Query()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("FilterDalQuery: " + GetType().Name, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DataSet dataSet = InstantiateDataSet();
			ULS.SendTraceTag(19985604u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Query: Adding required fields");
			AddRequiredFields();
			Filter.FieldCollection fields = _filter.Fields;
			Filter.FieldCollection fieldCollection = new Filter.FieldCollection();
			fieldCollection.AddRange(fields);
			ULS.SendTraceTag(19985605u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Query: Calling GetFieldsForQuery");
			_filter.Fields = GetFieldsForQuery(fieldCollection);
			ULS.SendTraceTag(19985606u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Query: Adding 'missing' fields");
			AddMissingFieldsToDataTable(dataSet.Tables[Name], _filter, MissingFields);
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			FilterDal arg = new FilterDal(base.Context.Dal, store);
			try
			{
				ULS.SendTraceTag(19985607u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Query: Executing query action");
				executyQueryAction(dataSet, arg, _filter.Fields);
				ULS.SendTraceTag(19985608u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Filter DAL Query Info: Query: Finished executing query action");
			}
			catch (ArgumentException ex)
			{
				base.Context.Error.SendExceptionTag(1752313911u, ULSCat.msoulscat_PS_ProjectOperations, ex, "Querying for data caused an exception because of parameter " + ex.ParamName);
				return null;
			}
			_filter.Fields = fields;
			return dataSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void SetQueryStateTableType(FilterDal.QueryState queryState)
	{
	}

	private void ExecuteQuery(DataSet r, FilterDal filterDal, Filter.FieldCollection fieldCollection)
	{
		ExecuteQuery(r, filterDal, fieldCollection, null);
	}

	private void ExecuteQuery(DataSet r, FilterDal filterDal, Filter.FieldCollection fieldCollection, IEnumerable<Guid> entityUids)
	{
		DataStoreEnum store = DataStoreEnum.PublishedStore;
		Filter filter = Filter.Clone();
		filter.Fields = fieldCollection;
		if (entityUids != null)
		{
			filter.Criteria = null;
		}
		using FilterDal.QueryState queryState = new FilterDal.QueryState(store, r, filter, CustomFieldTableName, TableNamesMap, Joins, base.Context.EncodedClaims, base.Context.ResId, base.Context.Dal, FilterByRBS, KeysTableName, null, useHighPrecisionDates: false, InstrumentQuery);
		UpdateManualFieldsDataTypes(queryState, r.Tables[Name]);
		if (entityUids == null)
		{
			entityUids = FilterObjects;
			queryState.PermUid = FilterCategoryPermission;
		}
		queryState.EntityUids = ((entityUids == null) ? null : PSDBUtility.EnumerableToString(entityUids));
		FilterDal.SelectQuery[] queryTemplates = QueryTemplates;
		if (queryTemplates != null)
		{
			FilterDal.SelectQuery[] array = queryTemplates;
			foreach (FilterDal.SelectQuery query in array)
			{
				queryState.Factory.AddQueryTemplate(query);
			}
		}
		queryState.EnforceTypedDataSetConstraints = EnforceTypedDataSetConstraints;
		queryState.UnderlyingStore = base.Store;
		SetQueryStateTableType(queryState);
		filterDal.FillDataSet(queryState);
	}

	private DataTable ReadProjectInfo(IEnumerable<Guid> projectUids)
	{
		ULS.SendTraceTag(3548934u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "ReadProjectInfo called for projectUids: " + projectUids);
		if (projectUids == null || !projectUids.Any())
		{
			ULS.SendTraceTag(3548935u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ReadProjectInfo has bad inputs, projectUids: " + projectUids);
			return null;
		}
		DAL.StoreDal storeDal = ((base.Store != DataStoreEnum.WorkingStore) ? base.Context.Dal.Operational : base.Context.Dal.Working);
		ISqlBatchRequest sqlBatchRequest = base.Context.Dal.GetSqlBatchRequest("FilterDalQueryInfo/GetProjectInfo");
		List<BatchResultForQuery<ProjectDataSet>> list = new List<BatchResultForQuery<ProjectDataSet>>();
		foreach (Guid projectUid in projectUids)
		{
			list.Add(storeDal.Project.GetProjectInfo(sqlBatchRequest, projectUid));
		}
		sqlBatchRequest.ProcessRequests();
		ProjectDataSet projectDataSet = new ProjectDataSet();
		foreach (BatchResultForQuery<ProjectDataSet> item in list)
		{
			projectDataSet.Merge(item.DataSet);
		}
		return projectDataSet.Project;
	}

	protected abstract DataSet InstantiateDataSet();
}
