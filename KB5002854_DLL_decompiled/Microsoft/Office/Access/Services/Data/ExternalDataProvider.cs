using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Queries.Compiler;
using Microsoft.Office.Access.Services.Design.Queries.Converter;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.LocalDB;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class ExternalDataProvider : SqlDataProviderCommon, IReadOnlyDataProvider, IDisposable
{
	private delegate DataTable RunExternalQuery(SecureSqlCommand sqlCommand, ExternalDataQueryContext context);

	private class DataLinkProperties : IDataLinkProperties
	{
		public string ServerName { get; set; }

		public string DatabaseName { get; set; }

		public NetworkCredential Credentials { get; set; }

		public void GetProperties(IDatabaseConfiguration databaseConfiguration)
		{
			ServerName = databaseConfiguration.ServerName;
			DatabaseName = databaseConfiguration.DatabaseName;
			Credentials = databaseConfiguration.DatabaseCustomLogin;
		}
	}

	private class ExternalDataQueryContext : IQueryConverterContext, IDataSourceContext, IDisposable
	{
		private IDictionary<string, QueryObject> m_queryObjectLookup;

		private IDictionary<string, string> m_externalDataLinkLookup;

		private string m_proxyName;

		private string m_linkName;

		private string m_databaseName;

		private Action<IEnumerable<string>> m_linkDisposeDelegate;

		private bool m_useRemoteHint;

		public bool UseRemoteJoinHint
		{
			get
			{
				return m_useRemoteHint;
			}
			set
			{
				m_useRemoteHint = value;
			}
		}

		public ExternalDataQueryContext(IDictionary<string, QueryObject> queryObjectLookup, IDictionary<string, string> externalDataLinkLookup, string proxyName, string linkName, string databaseName, Action<IEnumerable<string>> linkDisposeDelegate, bool useRemoteHints)
		{
			m_queryObjectLookup = queryObjectLookup;
			m_externalDataLinkLookup = externalDataLinkLookup;
			m_proxyName = proxyName;
			m_linkName = linkName;
			m_databaseName = databaseName;
			m_linkDisposeDelegate = linkDisposeDelegate;
			m_useRemoteHint = useRemoteHints;
		}

		public QueryObject GetNestedSource(string source)
		{
			m_queryObjectLookup.TryGetValue(source, out var value);
			return value;
		}

		public bool ForceAlias(string source)
		{
			if (m_externalDataLinkLookup.ContainsKey(source))
			{
				return true;
			}
			return false;
		}

		public SqlString WrapProjectionExpression(SqlString expression)
		{
			return SqlString.Format(SqlString.Constant("CASE WHEN ({0}) IS NOT NULL THEN ({0}) ELSE NULL END"), expression);
		}

		public IEnumerable<string> QualifySource(string schema, string source)
		{
			if (string.Equals(schema, "Access", StringComparison.Ordinal) && m_externalDataLinkLookup.TryGetValue(source, out var linkMonker))
			{
				yield return m_proxyName;
				yield return string.Empty;
				yield return string.Empty;
				yield return linkMonker;
			}
			else
			{
				yield return m_linkName;
				yield return m_databaseName;
				yield return schema;
				yield return source;
			}
		}

		public int GetExternalReferenceCount(string source)
		{
			if (m_externalDataLinkLookup.ContainsKey(source))
			{
				return 1;
			}
			return 0;
		}

		public SqlString GetQualifiedOptAliasedSourceName(string objectName, string schemaName)
		{
			return SqlString.Format("{0} AS {1}", GetBaseSource(this, objectName), SqlString.Identifier(objectName));
		}

		public SqlString GetQualifiedUnaliasedSourceName(string objectName)
		{
			return GetBaseSource(this, objectName);
		}

		public void Dispose()
		{
			m_linkDisposeDelegate(m_externalDataLinkLookup.Values);
		}
	}

	private const int SqlError_CantGenerateRemotePlan = 8622;

	private const int SqlError_UndeclaredParameter = 137;

	private const int SqlError_InvalidColumnName = 207;

	private const int SqlError_DuplicateColumnNames = 492;

	private InstanceManager m_localdbManager;

	private LinkManager m_linkManager;

	private ExternalDataProxy m_externalDataProxy;

	private ExternalDataCapabilities m_capabilities;

	public ExternalDataProvider(string localDBInstanceName)
	{
		m_localdbManager = new InstanceManager(localDBInstanceName);
		m_capabilities = new ExternalDataCapabilities(m_localdbManager.ConnectionString);
		m_externalDataProxy = new ExternalDataProxy(m_capabilities);
		m_linkManager = new LinkManager(m_localdbManager, m_externalDataProxy);
	}

	public void Dispose()
	{
		m_externalDataProxy.Dispose();
		m_localdbManager.Dispose();
		m_localdbManager = null;
		m_linkManager = null;
	}

	public DataTable GetData(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, string sortExpression, IDictionary<string, object> queryParameters, int startRow, int endRow, bool retrieveExactRowCount, ref int totalRowCount)
	{
		int totalRowCountT = totalRowCount;
		RunExternalQuery runExternalQuery = delegate(SecureSqlCommand command, ExternalDataQueryContext context)
		{
			DataTable dataTable = new DataTable
			{
				Locale = CultureInfo.InvariantCulture
			};
			if (retrieveExactRowCount)
			{
				startRow = 1;
				endRow = ExternalDataCapabilities.MaxExternalQueryOutputRows;
			}
			GetCommandDataTextRestrictRows(command, context, objectSchema, fields, restriction, filter, sortExpression, startRow, endRow, UseFullTextSearch(app, filter));
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "RunExternalQuery"))
			{
				monitoredScopeToLogResponseData.AppendNote(command);
				using SqlDataReader reader = command.ExecuteReaderLogged();
				long ticks = DateTime.Now.Ticks;
				dataTable.Load(reader);
				monitoredScopeToLogResponseData.AppendNote("query_time", (DateTime.Now.Ticks - ticks) / 10000);
			}
			if (dataTable.Rows.Count >= ExternalDataCapabilities.MaxExternalQueryOutputRows)
			{
				ULS.SendTraceTag(2220435u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Failing external data call due to too much data requested.");
				throw new AccessWebServiceException(AccessServerMessageId.ExternalData_TooMuchData);
			}
			totalRowCountT = GetTotalRowCount(startRow, endRow, dataTable.Rows.Count, totalRowCountT);
			List<DataColumn> list = new List<DataColumn>();
			int i;
			for (i = 0; i < objectSchema.Keys.Count; i++)
			{
				if (fields == null || fields.Any((FieldInfo fieldInfo) => fieldInfo.FieldName == objectSchema.Keys[i].Name))
				{
					list.Add(dataTable.Columns[objectSchema.Keys[i].Name]);
				}
			}
			dataTable.PrimaryKey = list.ToArray();
			return dataTable;
		};
		IEnumerable<string> fieldNames = ((fields == null) ? null : fields.Select((FieldInfo e) => e.FieldName));
		DataTable dataWrapper = GetDataWrapper(app, user, fieldNames, runExternalQuery, objectSchema);
		totalRowCount = totalRowCountT;
		return dataWrapper;
	}

	public DataTable GetSearchData(Application app, CurrentUser user, AccessObjectSchema objectSchema, string sourceName, string boundField, string primaryDisplayField, string secondaryDisplayField, string primaryLookupDisplayField, string secondaryLookupDisplayField, int maxResults, string userInput)
	{
		MonitoredScopeToLogResponseData monitoredScope = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ExternalData:GetSearchData");
		try
		{
			RunExternalQuery runExternalQuery = delegate(SecureSqlCommand command, ExternalDataQueryContext context)
			{
				using DataSet dataSet = new DataSet();
				dataSet.Locale = CultureInfo.InvariantCulture;
				SqlDataProviderCommon.GetSearchResultsCommand(command, sourceName, boundField, primaryDisplayField, secondaryDisplayField, primaryLookupDisplayField, secondaryLookupDisplayField, maxResults, userInput, context, objectSchema);
				monitoredScope.AppendNote(command);
				long ticks = DateTime.Now.Ticks;
				command.FillLogged(dataSet);
				monitoredScope.AppendNote("query_time", (DateTime.Now.Ticks - ticks) / 10000);
				monitoredScope.AppendNote("tables_count", dataSet.Tables.Count);
				for (int i = 0; i < dataSet.Tables.Count; i++)
				{
					monitoredScope.AppendNote(string.Format(CultureInfo.InvariantCulture, "rows_count{0}", new object[1] { i }), dataSet.Tables[i].Rows.Count);
				}
				return SqlDataProviderCommon.CombinedSearchResult(dataSet);
			};
			IEnumerable<string> fieldNames = new string[3] { boundField, primaryDisplayField, secondaryDisplayField };
			return GetDataWrapper(app, user, fieldNames, runExternalQuery, objectSchema);
		}
		finally
		{
			if (monitoredScope != null)
			{
				((IDisposable)monitoredScope).Dispose();
			}
		}
	}

	public DataTable GetDistinctValues(Application app, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string columnName, string restriction, FilterInfoEx filter, IDictionary<string, object> queryParameters, int maximumRows)
	{
		RunExternalQuery runExternalQuery = delegate(SecureSqlCommand command, ExternalDataQueryContext context)
		{
			DataTable dataTable = new DataTable
			{
				Locale = CultureInfo.InvariantCulture
			};
			SqlDataProviderCommon.GetDistinctValuesCommandDataText(objectSchema, command, context, fields, columnName, restriction, filter, queryParameters, maximumRows, fulltextEnabled: false);
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, SqlOperation.ExecuteReader, "ExternalData:GetDistinctValues");
			monitoredScopeToLogResponseData.AppendNote(command);
			using SqlDataReader reader = command.ExecuteReaderLogged();
			dataTable.Load(reader);
			return dataTable;
		};
		IEnumerable<string> fieldNames = fields.Select((FieldInfo e) => e.FieldName);
		return GetDataWrapper(app, user, fieldNames, runExternalQuery, objectSchema);
	}

	public DataTable ResyncRow(Application application, CurrentUser user, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, IDictionary conditions, IDictionary<string, object> queryParameters)
	{
		RunExternalQuery runExternalQuery = delegate(SecureSqlCommand command, ExternalDataQueryContext context)
		{
			DataTable dataTable = new DataTable
			{
				Locale = CultureInfo.InvariantCulture
			};
			GetCommandDataTextResyncRow(command, context, objectSchema, fields, conditions);
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, SqlOperation.ExecuteReader, "ExternalData:ResyncRow");
			monitoredScopeToLogResponseData.AppendNote(command);
			using SqlDataReader reader = command.ExecuteReaderLogged();
			dataTable.Load(reader);
			return dataTable;
		};
		IEnumerable<string> fieldNames = fields.Select((FieldInfo e) => e.FieldName);
		return GetDataWrapper(application, user, fieldNames, runExternalQuery, objectSchema);
	}

	public bool ShouldResyncModifiedRow()
	{
		return true;
	}

	private DataTable GetDataWrapper(Application app, CurrentUser user, IEnumerable<string> fieldNames, RunExternalQuery runExternalQuery, AccessObjectSchema objectSchema)
	{
		DataTable remotedSchemaTable = objectSchema.RemotedSchemaTable;
		Exception callbackException = null;
		Action<Exception> setCallbackException = delegate(Exception exception)
		{
			callbackException = exception;
		};
		using (SecurityContext.RevertToSelf())
		{
			using SecureSqlConnection secureSqlConnection = new SecureSqlConnection(BuildConnectionString());
			ExternalDataQueryContext context = GetConverterContext(app, user, remotedSchemaTable, setCallbackException);
			try
			{
				SecureSqlCommand command = secureSqlConnection.CreateCommand();
				command.CommandTimeout = ApplicationHost.SessionHost.Settings.QueryTimeout;
				secureSqlConnection.Open();
				string initialTraceStatement = m_capabilities.InitialTraceStatement;
				if (initialTraceStatement != null)
				{
					command.CommandText = SqlString.Constant(initialTraceStatement);
					command.ExecuteNonQueryLogged();
				}
				try
				{
					return RunWithRetryOnRemotingError(context, () => runExternalQuery(command, context));
				}
				catch (AccessServerMessageIdException ex)
				{
					if (ex.ExceptionMessage.Id == AccessServerMessageId.ExternalData_InvalidSource)
					{
						return EmptyResult(fieldNames);
					}
					ULS.SendTraceTag(1418768u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Exception thrown: {{{0}}}", ex);
					throw;
				}
				catch (SqlException ex2)
				{
					if (callbackException != null)
					{
						ULS.SendTraceTag(2396701u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Substituting SqlException: {{{0}}}", ex2);
						ULS.SendTraceTag(2396702u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Rethrowing exception from ExternalDataProxy: {{{0}}}", callbackException);
						throw callbackException;
					}
					if (IsDriverMissing(ex2))
					{
						ULS.SendTraceTag(1651165u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "SQL Native Client not installed. Sql Exception Message: '{0}'", ex2.Message);
						throw new AccessWebServiceException(AccessServerMessageId.ExternalData_ComponentMissing);
					}
					if (ex2.Number == 137)
					{
						ULS.SendTraceTag(2425290u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "External data query failed because it used unsupported query parameters.");
						throw new AccessWebServiceException(AccessServerMessageId.ExternalData_ParametersNotSupported);
					}
					if (ex2.Number == 207)
					{
						ULS.SendTraceTag(2446684u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "External data query failed because of a SQL invalid column name error: {0}", ex2);
						throw new AccessWebServiceException(AccessServerMessageId.ExternalData_RefreshDataSource);
					}
					if (ex2.Number == 492)
					{
						ULS.SendTraceTag(3028622u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "External data query failed because of a SQL duplicate column name error: {0}", ex2);
						throw new AccessWebServiceException(AccessServerMessageId.ExternalData_DuplicateColumns);
					}
					ULS.SendTraceTag(2204352u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Exception thrown: {{{0}}}", ex2);
					throw;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(840136u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "Exception thrown: {{{0}}}", ex3);
					throw;
				}
			}
			finally
			{
				if (context != null)
				{
					((IDisposable)context).Dispose();
				}
			}
		}
	}

	private static int GetTotalRowCount(int startRow_1, int endRow_1, int resultRowCount, int previousTotalCountEstimate)
	{
		int num = startRow_1 - 1;
		int num2 = endRow_1 - 1;
		int num3 = num2 - num;
		AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessADSNoCache);
		if (accessFeature.IsFeatureFlighted() && ContextScope.Current.Application.Properties.NewImageStorage)
		{
			num3++;
		}
		int num4;
		string text;
		if (num2 < previousTotalCountEstimate)
		{
			num4 = previousTotalCountEstimate;
			text = "subset of previous count";
		}
		else if (resultRowCount >= num3)
		{
			num4 = num + resultRowCount + 1;
			text = "+1 of result count";
		}
		else
		{
			num4 = num + resultRowCount;
			text = "actual";
		}
		ULS.SendTraceTag(2127312u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "External query summary: requested startRow {0}, requested endRow {1}, total rows returned {2}, new total count estimate {3}, estimated as {4}", num, num2, resultRowCount, num4, text);
		return num4;
	}

	private static DataTable EmptyResult(IEnumerable<string> fields)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		foreach (string field in fields)
		{
			dataTable.Columns.Add(field);
		}
		return dataTable;
	}

	private string BuildConnectionString()
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
		sqlConnectionStringBuilder.IntegratedSecurity = true;
		sqlConnectionStringBuilder.DataSource = m_localdbManager.ConnectionString;
		return sqlConnectionStringBuilder.ToString();
	}

	private ExternalDataQueryContext GetConverterContext(Application app, CurrentUser user, DataTable remotedSchemaTable, Action<Exception> setCallbackException)
	{
		IDictionary<string, QueryObject> dictionary = new Dictionary<string, QueryObject>();
		IDictionary<string, string> dictionary2 = new Dictionary<string, string>();
		foreach (DataRow row in remotedSchemaTable.DefaultView.ToTable(true, "ObjectName", "LinkedTable", "Definition").Rows)
		{
			QueryObject value = null;
			string text = (string)row["ObjectName"];
			if ((int)row["LinkedTable"] == 0)
			{
				string markup = SqlUtil.FromNullableSqlValue<string>(row["Definition"]);
				value = Compiler.Compile(text, string.Empty, markup);
			}
			else
			{
				string linkDefintion = SqlUtil.FromNullableSqlValue<string>(row["Definition"]);
				CultureInfo linkCulture;
				IExternalDataLink link = ExternalDataLinkFactory.CreateLinkFromDefinition(app, linkDefintion, out linkCulture);
				string value2 = m_externalDataProxy.RegisterLinkWithCurrentThreadContext(text, link, setCallbackException, linkCulture);
				dictionary2.Add(text, value2);
			}
			dictionary.Add(text, value);
		}
		DataLinkProperties dataLinkProperties = new DataLinkProperties();
		string linkId = app.ID.ToString();
		if (!m_linkManager.TryGetLinkName(linkId, out var linkReference))
		{
			dataLinkProperties.GetProperties(app.DatabaseConfiguration);
			linkReference = m_linkManager.CreateLocalLink(linkId, dataLinkProperties);
		}
		string internalCollationName = app.GetInternalCollationName(user);
		string proxyName = m_linkManager.LinkedServerProxyNames[internalCollationName];
		bool useRemoteHints = m_capabilities.UseRemoteHints;
		return new ExternalDataQueryContext(dictionary, dictionary2, proxyName, linkReference.LinkName, linkReference.DatabaseName, DisposeLinks, useRemoteHints);
	}

	private static bool UseFullTextSearch(Application app, FilterInfoEx filter)
	{
		if (filter != null && filter.FieldsInfo != null && filter.FieldsInfo.Any((FieldInfo field) => field.FieldType == SqlDbType.NVarChar))
		{
			return app.FullTextEnabled;
		}
		return false;
	}

	private void DisposeLinks(IEnumerable<string> linkMonikers)
	{
		foreach (string linkMoniker in linkMonikers)
		{
			m_externalDataProxy.RevokeLink(linkMoniker);
		}
	}

	private static DataTable RunWithRetryOnRemotingError(ExternalDataQueryContext context, Func<DataTable> func)
	{
		try
		{
			return func();
		}
		catch (SqlException ex)
		{
			if (ex.Number == 8622 && context.UseRemoteJoinHint)
			{
				ULS.SendTraceTag(2204353u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "SQL plan generation failure. Retrying external data query without REMOTE hint.");
				context.UseRemoteJoinHint = false;
				return func();
			}
			throw;
		}
	}

	private void GetCommandDataTextRestrictRows(SecureSqlCommand sqlCommand, ExternalDataQueryContext context, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, string restriction, FilterInfoEx filter, string sortExpression, int startRow, int endRow, bool fulltextEnabled)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		SqlString sqlString = SqlString.Constant("#RowNum");
		int value = endRow - startRow + 1;
		if (endRow < startRow)
		{
			ULS.SendTraceTag(2127313u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.High, "End and start row mismatch {0}, {1}", endRow, startRow);
			endRow = startRow;
		}
		SqlString escapedString = SqlString.Format("SELECT TOP {0} {1} FROM (SELECT {2}, ROW_NUMBER() OVER({3}) [{4}] FROM {5} {6}) TQ WHERE {7} Between {8} AND {9} ORDER BY {10}", SqlString.ValueAsConstant(value), SqlDataProviderCommon.GetUnqualifiedFieldList(fields), SqlDataProviderCommon.GetAliasedFieldList(objectSchema, fields?.Distinct()), GetRowNumberOrderByClause(objectSchema, sortExpression, fields), sqlString, SqlDataProviderCommon.GetSourceInformation(objectSchema.ObjectName, fields, filter, context, objectSchema), SqlDataProviderCommon.GetWhereClause(restriction, filter, fulltextEnabled, objectSchema.ObjectName), sqlString, SqlString.ParameterizeValue(startRow, sqlCommand.Parameters), SqlString.ParameterizeValue(endRow, sqlCommand.Parameters), sqlString);
		sqlStringBuilder.Append(escapedString);
		sqlCommand.CommandText = sqlStringBuilder.ToString();
	}

	private static void GetCommandDataTextResyncRow(SecureSqlCommand sqlCommand, ExternalDataQueryContext context, AccessObjectSchema objectSchema, IEnumerable<FieldInfo> fields, IDictionary conditions)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		SqlString escapedString = SqlString.Format("SELECT {0} FROM {1} WHERE {2}", SqlDataProviderCommon.GetAliasedFieldList(objectSchema, fields), SqlDataProviderCommon.GetSourceInformation(objectSchema.ObjectName, fields, null, context, objectSchema), SqlDataProviderCommon.GetConditionsClause(conditions, sqlCommand, objectSchema.ObjectName));
		sqlStringBuilder.Append(escapedString);
		sqlCommand.CommandText = sqlStringBuilder.ToString();
	}

	private static SqlString GetBaseSource(IQueryConverterContext context, string objectName)
	{
		QueryObject nestedSource = context.GetNestedSource(objectName);
		if (nestedSource == null)
		{
			return SqlString.QualifiedIdentifier(context.QualifySource("Access", objectName));
		}
		return SqlString.Constant("(") + QueryConverter.GetSelectStatement(nestedSource, context) + SqlString.Constant(")");
	}

	private static bool IsDriverMissing(SqlException ex)
	{
		if (ex.Number != 7403)
		{
			return ex.Number == 7438;
		}
		return true;
	}
}
