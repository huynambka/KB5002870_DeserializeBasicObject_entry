using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryProcessor : IDataProvider
{
	private static QueryAstIndexer s_astIndexer = new QueryAstIndexer();

	private IDataAccessLayer m_dal;

	private ISchemaProvider m_schema;

	private IMSysAso m_msysAso;

	private CultureInfo m_cultureInfo;

	private SPWeb m_web;

	internal static IAbstractSyntaxTreeIndexer AstIndexer => s_astIndexer;

	internal IDataAccessLayer InternalDataAccessLayer
	{
		get
		{
			return m_dal;
		}
		set
		{
			m_dal = value;
		}
	}

	public QueryProcessor(SPWeb web)
		: this(web, null)
	{
	}

	public QueryProcessor(SPWeb web, IMSysAso msysAso)
	{
		ULS.ShipAssertTag(1870230650u, ULSCat.msoulscat_ACCSRV14_Query, null != web, "QueryProcessor.QueryProcessor: WEB argument should be valid.");
		m_cultureInfo = web.Locale;
		if (msysAso == null)
		{
			m_msysAso = new MSysAso(web);
		}
		else
		{
			m_msysAso = msysAso;
		}
		m_web = web;
		m_dal = new DataAccessLayer(web, m_msysAso);
		m_schema = new QuerySchema(web, m_msysAso);
	}

	internal QueryProcessor(IDataAccessLayer dal, ISchemaProvider schema, IMSysAso msysAso)
	{
		ULS.ShipAssertTag(1852535914u, ULSCat.msoulscat_ACCSRV14_Query, null != dal, "QueryProcessor.QueryProcessor: m_dal should be valid.");
		m_dal = dal;
		m_schema = schema;
		m_msysAso = msysAso;
	}

	public DataTable GetData(string source, string restriction)
	{
		return GetData(source, null, restriction, null);
	}

	public DataTable GetData(string source, ICollection<string> fields, string restriction)
	{
		return GetData(source, fields, restriction, null);
	}

	public DataTable GetData(string source, ICollection<string> fields, string restriction, IDictionary<string, object> queryParameters)
	{
		VerifyRunState();
		ULS.PerfmonIncrement(PCID.As14QpActiveGetDataRequests, 1L);
		ULS.PerfmonEvent(PCID.As14QpGetDataPerSecond);
		DataTable dataTable;
		try
		{
			ExecutionPlan executionPlan = CreateExecutionPlan(source, fields, restriction);
			if (executionPlan == null)
			{
				ULS.SendTraceTag(1852535916u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryProcessor.GetData: No Query Object after compilation/reading step, so we're bailing.");
				return null;
			}
			dataTable = ExecuteQueryCore(executionPlan, source, queryParameters, promoteCalcCols: false);
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14QpActiveGetDataRequests, -1L);
		}
		ULS.SendTraceTag(1634612848u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "QueryProcessor.GetData row count: '{0}'.", dataTable.Rows.Count);
		return dataTable;
	}

	public int Update(string listName, IDictionary keys, IDictionary values, IDictionary oldValues)
	{
		int result = 0;
		VerifyRunState();
		ULS.PerfmonIncrement(PCID.As14QpActiveUpdateRequests, 1L);
		try
		{
			IObjectMetaData metaData = m_schema.GetMetaData(listName, AccessServerObjectType.Unknown);
			if (metaData == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, listName);
			}
			switch (metaData.ObjectType)
			{
			case AccessServerObjectType.Entity:
				result = m_dal.Update(listName, keys, ConvertNames(metaData, values), ConvertNames(metaData, oldValues));
				break;
			case AccessServerObjectType.Query:
			{
				if (keys.Count > 1)
				{
					throw new QueryException(AccessServerMessageId.QueryException_BulkUpdatesNotSupported);
				}
				if (keys.Count != 1)
				{
					throw new QueryException(AccessServerMessageId.QueryException_MissingKeyColumn);
				}
				string listName2 = metaData.Fields.KeyField.ListName;
				foreach (SchemaField field in metaData.Fields)
				{
					if (!values.Contains(field.DisplayName))
					{
						continue;
					}
					object obj = values[field.DisplayName];
					if (field.IsKey && oldValues.Contains(field.DisplayName))
					{
						object obj2 = oldValues[field.DisplayName];
						if (obj2 != obj)
						{
							throw new QueryException(AccessServerMessageId.QueryException_CannotSetKeyColumn);
						}
						continue;
					}
					if (!field.Updatable)
					{
						throw new QueryException(AccessServerMessageId.QueryException_CannotUpdateNonUpdatableColumn);
					}
					if (!field.ListName.Equals(listName2, StringComparison.OrdinalIgnoreCase))
					{
						throw new QueryException(AccessServerMessageId.QueryException_MultiTableUpdatesNotSupported);
					}
				}
				result = m_dal.Update(listName2, keys, ConvertNames(metaData, values), ConvertNames(metaData, oldValues));
				break;
			}
			default:
				throw new NotSupportedException();
			}
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14QpActiveUpdateRequests, -1L);
		}
		return result;
	}

	public int Insert(string listName, IDictionary values, out int newKey)
	{
		int result = 0;
		VerifyRunState();
		ULS.PerfmonIncrement(PCID.As14QpActiveInsertRequests, 1L);
		try
		{
			IObjectMetaData metaData = m_schema.GetMetaData(listName, AccessServerObjectType.Unknown);
			if (metaData == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, listName);
			}
			switch (metaData.ObjectType)
			{
			case AccessServerObjectType.Entity:
				result = m_dal.Insert(listName, ConvertNames(metaData, values), out newKey);
				break;
			case AccessServerObjectType.Unknown:
			case AccessServerObjectType.Query:
			{
				string listName2 = metaData.Fields.KeyField.ListName;
				foreach (SchemaField field in metaData.Fields)
				{
					if (values.Contains(field.DisplayName))
					{
						object obj = values[field.DisplayName];
						if (field.IsKey)
						{
							if (obj != null)
							{
								throw new QueryException(AccessServerMessageId.QueryException_CannotSetKeyColumn);
							}
							continue;
						}
						if (!field.Updatable)
						{
							throw new QueryException(AccessServerMessageId.QueryException_CannotUpdateNonUpdatableColumn);
						}
						if (!field.ListName.Equals(listName2, StringComparison.OrdinalIgnoreCase))
						{
							throw new QueryException(AccessServerMessageId.QueryException_MultiTableUpdatesNotSupported);
						}
					}
					else if (field.Required && field.ListName.Equals(listName2, StringComparison.OrdinalIgnoreCase))
					{
						throw new QueryException(AccessServerMessageId.QueryException_RequiredFieldNotSupplied);
					}
				}
				result = m_dal.Insert(listName2, ConvertNames(metaData, values), out newKey);
				break;
			}
			default:
				throw new NotSupportedException();
			}
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14QpActiveInsertRequests, -1L);
		}
		return result;
	}

	public int Delete(string listName, IDictionary keys)
	{
		int result = 0;
		VerifyRunState();
		ULS.PerfmonIncrement(PCID.As14QpActiveDeleteRequests, 1L);
		try
		{
			IObjectMetaData metaData = m_schema.GetMetaData(listName, AccessServerObjectType.Unknown);
			if (metaData == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, listName);
			}
			switch (metaData.ObjectType)
			{
			case AccessServerObjectType.Entity:
				result = m_dal.Delete(listName, keys);
				break;
			case AccessServerObjectType.Query:
			{
				string listName2 = metaData.Fields.KeyField.ListName;
				result = m_dal.Delete(listName2, keys);
				break;
			}
			default:
				throw new NotSupportedException();
			}
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14QpActiveDeleteRequests, -1L);
		}
		return result;
	}

	public DataTable RequeryRow(string source, int primaryKey, IDictionary<string, object> queryParameters, IDictionary<string, object> whatIfValues)
	{
		try
		{
			IDictionary<string, object> dictionary = null;
			bool flag = whatIfValues != null;
			ExecutionPlan executionPlan = CreateExecutionPlan(source, null, null);
			SchemaField schemaField = executionPlan.SchemaFields.SingleOrDefault((SchemaField field) => field.IsKey);
			if (schemaField == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_MissingKeyColumn);
			}
			if (whatIfValues != null && whatIfValues.Count > 0)
			{
				dictionary = SanitizeFieldValues(executionPlan.SchemaFields, whatIfValues, CultureInfo.InvariantCulture);
			}
			if (dictionary != null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose))
				{
					StringBuilder stringBuilder = new StringBuilder(200);
					bool flag2 = true;
					foreach (KeyValuePair<string, object> item in dictionary)
					{
						if (!flag2)
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(item.Key);
						flag2 = false;
					}
					ULS.SendTraceTag(1719170866u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Executing requery with uncommitted data on row with key '{0}' for fields: {1}", primaryKey, stringBuilder.ToString());
				}
			}
			else
			{
				ULS.SendTraceTag(1719170867u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Executing requery on row with key '{0}'.", primaryKey);
			}
			string restriction = CreateKeyFieldRestriction(schemaField, primaryKey);
			MetaDataCache metaDataCache = new MetaDataCache(m_schema);
			executionPlan = ExecutionPlanAssembler.CreateUnrestrictedPlanForRequery(metaDataCache, executionPlan, schemaField.DisplayName, dictionary, flag);
			executionPlan = ExecutionPlanAssembler.CreateRestrictedProjectedPlan(executionPlan, metaDataCache, null, restriction);
			return ExecuteQueryCore(executionPlan, null, queryParameters, flag);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719170868u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Failure during row requery. Exception: {0}", ex);
			throw;
		}
	}

	private static IDictionary<string, object> SanitizeFieldValues(ICollection<SchemaField> schemaFields, IDictionary<string, object> whatIfValues, CultureInfo cultureInfo)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		IDictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, object> kvp in whatIfValues)
		{
			Func<SchemaField, bool> predicate = delegate(SchemaField field)
			{
				string displayName = field.DisplayName;
				KeyValuePair<string, object> keyValuePair2 = kvp;
				return displayName.Equals(keyValuePair2.Key, QueryReferenceComparer.StringComparison);
			};
			SchemaField schemaField = schemaFields.SingleOrDefault(predicate);
			if (schemaField == null)
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterName);
			}
			KeyValuePair<string, object> keyValuePair = kvp;
			object value = keyValuePair.Value;
			dictionary.Add(value: (value != null) ? (QueryUtilities.GetAstValueTypeFromSPFieldTypeForFixup(DataUtilities.GetEvaluatedSPFieldTypeFromSchemaField(schemaField), schemaField.AllowMultipleValues) switch
			{
				AstValueTypeInformation.Boolean => Convert.ToBoolean(value, cultureInfo), 
				AstValueTypeInformation.Date => Convert.ToDateTime(value, cultureInfo), 
				AstValueTypeInformation.Number => Convert.ToDouble(value, cultureInfo), 
				AstValueTypeInformation.String => Convert.ToString(value, cultureInfo), 
				_ => throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterType), 
			}) : null, key: schemaField.DisplayName);
		}
		return dictionary;
	}

	private static string CreateKeyFieldRestriction(SchemaField field, int value)
	{
		return string.Format(CultureInfo.InvariantCulture, "=[{0}]={1}", new object[2] { field.DisplayName, value });
	}

	internal string GetUpdatableListName(string rowSource)
	{
		string result = null;
		IObjectMetaData metaData = m_schema.GetMetaData(rowSource, AccessServerObjectType.Unknown);
		if (metaData == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, rowSource);
		}
		switch (metaData.ObjectType)
		{
		case AccessServerObjectType.Entity:
			result = rowSource;
			break;
		case AccessServerObjectType.Query:
		{
			SchemaField keyField = metaData.Fields.KeyField;
			if (keyField != null)
			{
				result = keyField.ListName;
			}
			break;
		}
		default:
			throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, rowSource);
		}
		return result;
	}

	internal IEnumerable<SchemaField> GetDependentFields(string source, string field)
	{
		ExecutionPlan executionPlan = CreateExecutionPlan(source, null, null);
		if (executionPlan == null)
		{
			ULS.SendTraceTag(1702326329u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryProcessor.GetDependentFields: No Query Object after compilation/reading step, so we're bailing.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference);
		}
		List<string> depFieldsAsStrings;
		try
		{
			MetaDataCache metaDataCache = new MetaDataCache(m_schema);
			IEnumerable<string> dependentFields = executionPlan.HeadOperator.GetDependentFields(metaDataCache, field);
			depFieldsAsStrings = new List<string>(dependentFields);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719170869u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Failure attempting to determine dependent fields of field '{0}'. Exception: '{1}'", field, ex);
			LoggingTable.LogEvent(m_web, LoggingCategory.Compilation, AccessServerObjectType.Query, executionPlan.Name, StringManager.StringId.QueryError_CouldNotFindDependencies, field);
			throw;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose))
		{
			StringBuilder stringBuilder = new StringBuilder(200);
			bool flag = true;
			foreach (string item in depFieldsAsStrings)
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(item);
				flag = false;
			}
			ULS.SendTraceTag(1719170871u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Dependent fields determined for supporting field '{0}' from source '{1}' (including itself): {2}", field, executionPlan.Name, stringBuilder.ToString());
		}
		foreach (string dependentField in depFieldsAsStrings)
		{
			if (!dependentField.Equals(field, StringComparison.Ordinal))
			{
				yield return executionPlan.SchemaFields.Single((SchemaField schemaField) => schemaField.DisplayName.Equals(dependentField, StringComparison.Ordinal));
			}
		}
	}

	internal string LookupDisplayName(string spInternalName, string listName)
	{
		IObjectMetaData metaData = m_schema.GetMetaData(listName, AccessServerObjectType.Unknown);
		if (metaData == null)
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, listName);
		}
		SchemaField schemaField = metaData.Fields.FindBySPInternalName(spInternalName);
		if (schemaField != null)
		{
			return schemaField.DisplayName;
		}
		ULS.SendTraceTag(1664299628u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryProcessor.LookupDisplayName did not find field: '{0}'.", spInternalName);
		return null;
	}

	internal ExecutionPlan TestCompile(string markup, string restriction)
	{
		ExecutionPlan executionPlan = QueryStorage.CreateTransientExecutionPlan(m_schema, markup, m_msysAso);
		if (restriction != null)
		{
			executionPlan = ExecutionPlanAssembler.CreateRestrictedProjectedPlan(executionPlan, null, null, restriction);
		}
		return executionPlan;
	}

	internal ExecutionPlan TestCompile(IMSysAsoItem item, string restriction)
	{
		return TestCompile(item.ServerObject, restriction);
	}

	private static IDictionary ConvertNames(IObjectMetaData metadata, IDictionary values)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(values.Count);
		foreach (DictionaryEntry value2 in values)
		{
			SchemaField schemaField = metadata.Fields.FindByDisplayName((string)value2.Key);
			if (dictionary.TryGetValue(schemaField.SPInternalName, out var value))
			{
				if (!object.Equals(value2.Value, value))
				{
					ULS.SendTraceTag(1667326769u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "QueryProcessor.ConvertNames: ambiguous new values were provided for a field with multiple outputs. SPField: '{0}'. Conflicting values: '{1}', '{2}'.", schemaField.SPInternalName, value, value2.Value);
					throw new QueryException(AccessServerMessageId.QueryException_AmbiguousValuesProvided, schemaField.SPInternalName, value, value2.Value);
				}
			}
			else
			{
				dictionary[schemaField.SPInternalName] = value2.Value;
			}
		}
		return dictionary;
	}

	private static void VerifyStaticThrottles(SPSite site, ExecutionPlan executionPlan, bool suppressMaxCalcField, out int maxRowThrottle)
	{
		StaticMetrics staticMetrics = executionPlan.StaticMetrics;
		QueryThrottle queryThrottle = new QueryThrottle(site);
		if (staticMetrics.MostOutputsPerSource > queryThrottle.MaxOutputs || executionPlan.SchemaFields.Count > queryThrottle.MaxOutputs)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleMaxOutputsExceeded, queryThrottle.MaxOutputs);
		}
		if (staticMetrics.NonRemotableQueries && !queryThrottle.AllowNonRemotableQueries)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleRemotableQueriesDisabled);
		}
		if (staticMetrics.OuterJoins && !queryThrottle.AllowOuterJoins)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleOuterJoinsDisabled);
		}
		if (!suppressMaxCalcField && staticMetrics.TotalCalculatedColumns > queryThrottle.MaxOutputCalculatedColumns)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleMaxOutputCalculatedColumnsExceeded, queryThrottle.MaxOutputCalculatedColumns);
		}
		if (staticMetrics.TotalSortColumns > queryThrottle.MaxOrderByColumns)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleMaxOrderByColumnsExceeded, queryThrottle.MaxOrderByColumns);
		}
		if (staticMetrics.TotalSources > queryThrottle.MaxSources)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleMaxSourcesExceeded, queryThrottle.MaxSources);
		}
		maxRowThrottle = queryThrottle.MaxRows;
	}

	private static void VerifyRunState()
	{
		if (Licensing.HasExpired)
		{
			throw new QueryException(AccessServerMessageId.QueryException_LicenseExpired);
		}
	}

	private ExecutionPlan CreateExecutionPlan(string source, ICollection<string> fields, string restriction)
	{
		string text = null;
		IMSysAsoItem item = null;
		ExecutionPlan executionPlan = null;
		if (string.IsNullOrEmpty(source))
		{
			throw new ArgumentNullException("source");
		}
		IObjectMetaData objectMetaData;
		if (QueryUtilities.ValidObjectName(source))
		{
			objectMetaData = m_schema.GetMetaData(source, AccessServerObjectType.Unknown);
			if (objectMetaData == null)
			{
				ULS.SendTraceTag(1664562480u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Query '{0}' not found.", source);
				throw new QueryException(AccessServerMessageId.QueryException_InvalidListOrQueryReference, source);
			}
		}
		else
		{
			objectMetaData = null;
		}
		if (objectMetaData != null)
		{
			switch (objectMetaData.ObjectType)
			{
			case AccessServerObjectType.Query:
				text = objectMetaData.MSysAsoItem.ServerObject;
				if (string.IsNullOrEmpty(objectMetaData.MSysAsoItem.ServerObjectProperties))
				{
					executionPlan = QueryStorage.CreateStoredExecutionPlan(m_schema, text, m_msysAso, item, updateStorage: true);
					break;
				}
				executionPlan = QueryStorage.GetExecutionPlan(objectMetaData.MSysAsoItem, m_msysAso.Web);
				if (executionPlan == null)
				{
					ULS.SendTraceTag(1903649395u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "QueryProcessor.GetData: Invalid stored Execution Plan. We will now recompile it.");
					executionPlan = QueryStorage.CreateStoredExecutionPlan(m_schema, text, m_msysAso, item, updateStorage: true);
				}
				break;
			case AccessServerObjectType.Entity:
				executionPlan = ExecutionPlanAssembler.CreateDirectTableQuery(objectMetaData, new MetaDataCache(m_schema));
				break;
			default:
				ULS.SendTraceTag(1852535915u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryProcessor.GetData: Source '{0}' is not a Entity or Query, but a '{1}'.", source, objectMetaData.ObjectType.ToString());
				return null;
			}
			item = objectMetaData.MSysAsoItem;
		}
		else
		{
			executionPlan = QueryStorage.CreateTransientExecutionPlan(m_schema, source, m_msysAso);
		}
		if ((executionPlan != null && fields != null) || !string.IsNullOrEmpty(restriction))
		{
			executionPlan = ExecutionPlanAssembler.CreateRestrictedProjectedPlan(executionPlan, new MetaDataCache(m_schema), fields, restriction);
		}
		return executionPlan;
	}

	private DataTable ExecuteQueryCore(ExecutionPlan executionPlan, string source, IDictionary<string, object> queryParameters, bool promoteCalcCols)
	{
		ExecutionEngine.FailureEventDelegate failureEventDelegate = delegate
		{
			if (m_web != null)
			{
				string @string = (QueryUtilities.ValidObjectName(source) ? source : "(dynamically generated)");
				string url = m_web.Url;
				ULSEvent.eventAccSrv14QPInvalidExecutionState_ss.Send(@string, url);
			}
		};
		VerifyStaticThrottles(m_web.Site, executionPlan, promoteCalcCols, out var maxRowThrottle);
		DataTable dataTable = ExecutionEngine.Execute(m_dal, m_cultureInfo, executionPlan, queryParameters, maxRowThrottle, failureEventDelegate);
		if (dataTable.Rows.Count > maxRowThrottle)
		{
			throw new QueryThrottleException(AccessServerMessageId.QueryThrottleMaxRowsExceeded, maxRowThrottle);
		}
		return dataTable;
	}
}
