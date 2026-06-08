using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Access.Server.UI;
using Microsoft.Office.Access.Server.UI.Macros;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Data;

public sealed class AccessServicesDataSourceView : DataSourceView
{
	private static readonly char[] ParameterDelimiters = new char[1] { ';' };

	private static readonly char[] NameValueDelimiters = new char[1] { '=' };

	private static readonly char[] TypeValueDelimiters = new char[1] { ":"[0] };

	private AccessServicesDataSource m_dataSource;

	private string m_sessionId;

	private AccessServerSession m_serverSession;

	private SPWeb m_web;

	private string m_selectCommand;

	private string m_restriction;

	private string m_filter;

	private string m_ordering;

	private ParameterCollection m_selectParameters;

	private Collection<AggregateExpression> m_aggregateExpressions;

	private SchemaFields m_schemaFields;

	private int m_totalRowCount;

	private int m_firstRow;

	private Collection<object> m_aggregateValues;

	private string m_moniker;

	private string m_dataMacroInstanceId;

	private bool m_autoResync = true;

	public override bool CanInsert => CanUpdate;

	public override bool CanDelete => CanUpdate;

	public override bool CanUpdate
	{
		get
		{
			if (string.IsNullOrEmpty(SelectCommand))
			{
				return false;
			}
			SchemaFields schemaFields = SchemaFields;
			if (schemaFields != null)
			{
				foreach (SchemaField item in schemaFields)
				{
					if (item.Updatable)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public override bool CanPage => !string.IsNullOrEmpty(SelectCommand);

	public override bool CanSort => !string.IsNullOrEmpty(SelectCommand);

	public override bool CanRetrieveTotalRowCount => !string.IsNullOrEmpty(SelectCommand);

	public string SelectCommand
	{
		get
		{
			return SPHttpUtility.HtmlDecode(m_selectCommand);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value != m_selectCommand)
			{
				m_selectCommand = value;
				m_schemaFields = null;
				m_totalRowCount = 0;
				m_firstRow = 0;
			}
		}
	}

	public bool AutoResync
	{
		get
		{
			return m_autoResync;
		}
		set
		{
			m_autoResync = value;
		}
	}

	public string Restriction
	{
		get
		{
			if (m_restriction == null && m_selectParameters != null)
			{
				if (DataMode != OpenFormDataMode.Add)
				{
					m_restriction = SelectParameterValues["AccSrv_Where"] as string;
				}
				else
				{
					m_restriction = "=0=1";
				}
			}
			return m_restriction;
		}
		set
		{
			m_restriction = value;
		}
	}

	public string Filter
	{
		get
		{
			return m_filter;
		}
		set
		{
			m_filter = value;
		}
	}

	public string Moniker
	{
		get
		{
			return m_moniker;
		}
		set
		{
			m_moniker = value;
		}
	}

	public ParameterCollection SelectParameters
	{
		get
		{
			if (m_selectParameters == null)
			{
				HttpContext current = HttpContext.Current;
				m_selectParameters = new ParameterCollection();
				if (current != null)
				{
					UnpackParameters(current, m_web, m_selectParameters);
				}
			}
			return m_selectParameters;
		}
	}

	public Collection<AggregateExpression> AggregateExpressions
	{
		get
		{
			if (m_aggregateExpressions == null)
			{
				m_aggregateExpressions = new Collection<AggregateExpression>();
			}
			return m_aggregateExpressions;
		}
	}

	public Collection<object> AggregateValues => m_aggregateValues;

	internal string ServerRelativeUrl => m_web.ServerRelativeUrl;

	internal DataMacroInstanceToken DataMacroInstanceToken
	{
		get
		{
			DataMacroInstanceToken result = null;
			if (m_dataMacroInstanceId != null)
			{
				result = new DataMacroInstanceToken(m_sessionId, m_dataMacroInstanceId);
			}
			return result;
		}
	}

	internal AccessServerSession ServerSession
	{
		get
		{
			if (m_serverSession == null)
			{
				m_serverSession = GetExistingServerSession();
				if (m_serverSession == null)
				{
					m_serverSession = AccessServerSession.CreateNewSession();
				}
			}
			return m_serverSession;
		}
	}

	internal string ResultSetMoniker
	{
		get
		{
			if (string.IsNullOrEmpty(m_moniker))
			{
				return "Default";
			}
			return m_moniker;
		}
	}

	internal string SessionId
	{
		get
		{
			return ServerSession.SessionId;
		}
		set
		{
			m_sessionId = value;
		}
	}

	internal int TotalRowCount => m_totalRowCount;

	internal int FirstRow => m_firstRow;

	internal SchemaFields SchemaFields
	{
		get
		{
			if (m_schemaFields == null)
			{
				ISchemaProvider schemaProvider = new QueryManager(m_web, null);
				IObjectMetaData metaData = schemaProvider.GetMetaData(m_selectCommand, AccessServerObjectType.Unknown);
				if (metaData != null)
				{
					m_schemaFields = metaData.Fields;
				}
			}
			return m_schemaFields;
		}
	}

	private static bool DataLayerOwnsCorrelationId
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				return !current.Items.Contains("AccSrv_CIDSetByUILayer");
			}
			return true;
		}
	}

	private string Ordering
	{
		get
		{
			if (m_ordering == null && m_selectParameters != null)
			{
				m_ordering = SelectParameterValues["AccSrv_Ordering"] as string;
			}
			return m_ordering;
		}
	}

	private OpenFormDataMode DataMode
	{
		get
		{
			if (m_selectParameters != null && SelectParameterValues["AccSrv_DataMode"] is string value)
			{
				return (OpenFormDataMode)Enum.Parse(typeof(OpenFormDataMode), value, ignoreCase: true);
			}
			return OpenFormDataMode.Edit;
		}
	}

	private IOrderedDictionary SelectParameterValues => GetSelectParameterValues(null);

	internal AccessServicesDataSourceView(AccessServicesDataSource dataSource, string viewName, SPWeb web)
		: base(dataSource, viewName)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_dataSource = dataSource;
		m_web = web;
	}

	public void SelectCacheData(CacheSelectArguments arguments, DataSourceViewSelectCallback callback)
	{
		if (callback == null)
		{
			throw new ArgumentException("Invalid argument.", "callback");
		}
		IEnumerable data = ExecuteCacheSelect(arguments);
		callback(data);
	}

	public void CloseSession()
	{
		if (m_serverSession == null)
		{
			m_serverSession = GetExistingServerSession();
		}
		if (m_serverSession != null)
		{
			m_serverSession.CloseSession();
			m_serverSession = null;
		}
	}

	internal void KeepAlive()
	{
		if (m_serverSession == null)
		{
			m_serverSession = GetExistingServerSession();
		}
		if (m_serverSession != null)
		{
			m_serverSession.KeepAlive();
		}
	}

	internal static List<KeyValuePair> UnpackParametersCookie(HttpContext httpContext, SPWeb web)
	{
		List<KeyValuePair> list = null;
		HttpCookie httpCookie = httpContext.Request.Cookies["AccSrv_Parameters"];
		if (httpCookie != null)
		{
			try
			{
				list = new List<KeyValuePair>();
				string text = SPHttpUtility.UrlKeyValueDecode(httpCookie.Value);
				string[] array = text.Split(ParameterDelimiters);
				ULS.SendTraceTag(5275671u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.UnpackParametersCookie: Found parameters cookie.");
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					string[] array3 = text2.Split(NameValueDelimiters);
					if (array3.Length == 2)
					{
						string[] array4 = array3[1].Split(TypeValueDelimiters);
						if (array4.Length == 2)
						{
							string text3 = SPHttpUtility.UrlKeyValueDecode(array4[1]);
							object obj = null;
							if (array4[0] == "D")
							{
								ULS.SendTraceTag(5275674u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.UnpackParametersCookie: Parsing date: {0}.", text3);
								obj = DateTime.SpecifyKind(GlobalizationUtilities.GetCurrentTimeZone().LocalTimeToUTC(DateTime.Parse(text3, CultureInfo.InvariantCulture)), DateTimeKind.Utc);
							}
							else if (array4[0] == "N")
							{
								ULS.SendTraceTag(5275675u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.UnpackParametersCookie: Parsing double: {0}.", text3);
								obj = double.Parse(text3, CultureInfo.InvariantCulture);
							}
							else if (array4[0] == "B")
							{
								ULS.SendTraceTag(5275676u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.UnpackParametersCookie: Parsing boolean: {0}.", text3);
								obj = bool.Parse(text3);
							}
							else if (array4[0] == "X")
							{
								obj = null;
							}
							else
							{
								ULS.SendTraceTag(5275678u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.UnpackParametersCookie: Found string: {0}.", text3);
								obj = text3;
							}
							list.Add(new KeyValuePair
							{
								Key = SPHttpUtility.UrlKeyValueDecode(array3[0]),
								Value = obj
							});
						}
					}
					else
					{
						ULS.SendTraceTag(5275679u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "AccessServicesDataSourceView.UnpackParametersCookie: Found malformed parameters cookie.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5275680u, ULSCat.msoulscat_ACCSRV14_Data, ex, "AccessServicesDataSourceView.UnpackParametersCookie - An unhandled exception has occurred.");
				throw;
			}
			finally
			{
				httpCookie.Path = StringUtilities.EncodeForHttpHeader(web.ServerRelativeUrl, encodeUnicode: true);
				httpCookie.Value = "";
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
				httpContext.Response.Cookies.Add(httpCookie);
				ULS.SendTraceTag(5275681u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.UnpackParametersCookie: Cleared parameters cookie.");
			}
		}
		return list;
	}

	internal static void UnpackParameters(HttpContext httpContext, SPWeb web, ParameterCollection parametersCollection)
	{
		ParameterValue[] array = (ParameterValue[])HttpContext.Current.Items["ProvidedParameters"];
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				AddParameterKeyValuePair(parametersCollection, new KeyValuePair
				{
					Key = array[i].Name,
					Value = array[i].Value
				});
			}
			return;
		}
		List<KeyValuePair> list = UnpackParametersCookie(httpContext, web);
		if (list == null)
		{
			return;
		}
		foreach (KeyValuePair item in list)
		{
			AddParameterKeyValuePair(parametersCollection, item);
		}
	}

	internal static IOrderedDictionary GetInvariantParameterValues(ParameterCollection parameters, Control control)
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			return parameters.GetValues(HttpContext.Current, control);
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}

	internal void EnsureExistingSession()
	{
		if (m_serverSession == null)
		{
			m_serverSession = GetExistingServerSession();
		}
		if (m_serverSession == null)
		{
			throw new DataException(AccessServerMessageId.DataException_CacheOperationInvalid);
		}
	}

	internal IEnumerable ExecuteSelectInternal(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}

	internal IEnumerable ExecuteCacheSelectInternal(CacheSelectArguments arguments)
	{
		return ExecuteCacheSelect(arguments);
	}

	internal int ExecuteUpdateInternal(IDictionary keys, IDictionary values, IDictionary oldValues)
	{
		return ExecuteUpdate(keys, values, oldValues);
	}

	internal int ExecuteInsertInternal(IDictionary values)
	{
		return ExecuteInsert(values);
	}

	internal int ExecuteDeleteInternal(IDictionary keys, IDictionary oldValues)
	{
		return ExecuteDelete(keys, oldValues);
	}

	internal IEnumerable ExecuteRowFixupInternal(IDictionary keys, IDictionary values)
	{
		return ExecuteRowFixup(keys, values);
	}

	internal void UpdateCache(int key, IDictionary values)
	{
		bool applicationCorrelationIdStarted = SetCorrelationId();
		try
		{
			GetExistingServerSession()?.UpdateCache(ResultSetMoniker, key, values);
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
		}
	}

	internal DataTable GetDistinctValues(string columnName, int maximumRows)
	{
		bool applicationCorrelationIdStarted = SetCorrelationId();
		DataTable table = null;
		try
		{
			GetExistingServerSession()?.GetDistinctValues(ResultSetMoniker, columnName, maximumRows, out table);
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
		}
		return table;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		long ticks = DateTime.Now.Ticks;
		bool applicationCorrelationIdStarted = SetCorrelationId();
		ULS.PerfmonEvent(PCID.As14DscSelectRequestsPerSecond);
		try
		{
			arguments.TotalRowCount = 0;
			ULS.SendTraceTag(5275682u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServicesDataSourceView.ExecuteSelect requesting rows: {0}, max rows: {1}.", arguments.StartRowIndex, arguments.MaximumRows);
			AdjustStartRowAndMaximum(arguments.StartRowIndex, arguments.MaximumRows, out m_firstRow, out var maximumRowsOut);
			m_totalRowCount = 0;
			DataTable dataTable;
			if (SharePointHelperMethods.IsSearchCrawlerRequest())
			{
				ULS.SendTraceTag(5275683u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServicesDataSourceView.ExecuteSelect: Request User Agent for Search Crawler found: Returning 0 Rows");
				dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				arguments.TotalRowCount = 0;
				return new DataView(dataTable);
			}
			if (string.IsNullOrEmpty(m_selectCommand))
			{
				dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
			}
			else
			{
				string[] array = null;
				if (m_aggregateExpressions != null)
				{
					array = new string[m_aggregateExpressions.Count];
					for (int i = 0; i < m_aggregateExpressions.Count; i++)
					{
						array[i] = m_aggregateExpressions[i].Expression;
					}
				}
				m_aggregateValues = null;
				IDictionary selectParameterValues = GetSelectParameterValues(m_dataSource);
				ServerSession.OpenResultSet(m_selectCommand, Restriction, selectParameterValues, (arguments.SortExpression == null) ? Ordering : arguments.SortExpression, Filter, array, ResultSetMoniker, m_firstRow, maximumRowsOut, m_autoResync, out dataTable, out var aggregateValues, out m_totalRowCount);
				SaveAggregateValues(aggregateValues);
			}
			if (arguments.RetrieveTotalRowCount)
			{
				arguments.TotalRowCount = m_totalRowCount;
			}
			ULS.SendTraceTag(5275712u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServicesDataSourceView.ExecuteSelect returning rows: {0}, columns: {1}, max rows: {2} (requested: {3}).", dataTable.Rows.Count, dataTable.Columns.Count, m_totalRowCount, arguments.RetrieveTotalRowCount);
			return new DataView(dataTable);
		}
		catch
		{
			ULS.PerfmonEvent(PCID.As14DscSelectFailuresPerSecond);
			throw;
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DscSelectProcessingTimeAvg, PCID.As14DscSelectProcessingTimeAvgBase, ticks);
		}
	}

	protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
	{
		long ticks = DateTime.Now.Ticks;
		EnsureExistingSession();
		ULS.PerfmonEvent(PCID.As14DscUpdateRequestsPerSecond);
		bool applicationCorrelationIdStarted = SetCorrelationId();
		try
		{
			ServerSession.UpdateData(ResultSetMoniker, m_selectCommand, keys, values, oldValues, out var recordsUpdated, out var macroInstanceId);
			m_dataMacroInstanceId = macroInstanceId;
			OnDataSourceViewChanged(EventArgs.Empty);
			return recordsUpdated;
		}
		catch
		{
			ULS.PerfmonEvent(PCID.As14DscUpdateFailuresPerSecond);
			throw;
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DscUpdateProcessingTimeAvg, PCID.As14DscUpdateProcessingTimeAvgBase, ticks);
		}
	}

	protected override int ExecuteInsert(IDictionary values)
	{
		long ticks = DateTime.Now.Ticks;
		EnsureExistingSession();
		ULS.PerfmonEvent(PCID.As14DscInsertRequestsPerSecond);
		bool applicationCorrelationIdStarted = SetCorrelationId();
		try
		{
			ServerSession.InsertData(ResultSetMoniker, m_selectCommand, values, out var recordsInserted, out var macroInstanceId);
			m_dataMacroInstanceId = macroInstanceId;
			OnDataSourceViewChanged(EventArgs.Empty);
			return recordsInserted;
		}
		catch
		{
			ULS.PerfmonEvent(PCID.As14DscInsertFailuresPerSecond);
			throw;
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DscInsertProcessingTimeAvg, PCID.As14DscInsertProcessingTimeAvgBase, ticks);
		}
	}

	protected override int ExecuteDelete(IDictionary keys, IDictionary oldValues)
	{
		long ticks = DateTime.Now.Ticks;
		EnsureExistingSession();
		ULS.PerfmonEvent(PCID.As14DscDeleteRequestsPerSecond);
		bool applicationCorrelationIdStarted = SetCorrelationId();
		try
		{
			ServerSession.DeleteData(ResultSetMoniker, m_selectCommand, keys, oldValues, out var recordsDeleted, out var macroInstanceId);
			m_dataMacroInstanceId = macroInstanceId;
			OnDataSourceViewChanged(EventArgs.Empty);
			return recordsDeleted;
		}
		catch
		{
			ULS.PerfmonEvent(PCID.As14DscDeleteFailuresPerSecond);
			throw;
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DscDeleteProcessingTimeAvg, PCID.As14DscDeleteProcessingTimeAvgBase, ticks);
		}
	}

	private static bool SetCorrelationId()
	{
		if (DataLayerOwnsCorrelationId)
		{
			bool result = ApplicationCookie.StartApplicationCorrelationId();
			ULSUtilities.SetCorrelationId();
			return result;
		}
		return false;
	}

	private static void RemoveCorrelationId(bool applicationCorrelationIdStarted)
	{
		if (DataLayerOwnsCorrelationId)
		{
			ULS.CorrelationEnd();
			if (applicationCorrelationIdStarted)
			{
				ApplicationCookie.EndApplicationCorrelationId();
			}
		}
	}

	private static void AddParameterKeyValuePair(ParameterCollection parametersCollection, KeyValuePair kvp)
	{
		TypeCode type;
		string value;
		if (kvp.Value == null)
		{
			type = TypeCode.Empty;
			value = null;
		}
		else if (kvp.Value is DateTime)
		{
			type = TypeCode.DateTime;
			value = GlobalizationUtilities.GetCurrentTimeZone().UTCToLocalTime((DateTime)kvp.Value).ToString(CultureInfo.InvariantCulture);
		}
		else if (kvp.Value is int)
		{
			type = TypeCode.Int32;
			value = ((int)kvp.Value).ToString(CultureInfo.InvariantCulture);
		}
		else if (kvp.Value is decimal)
		{
			type = TypeCode.Decimal;
			value = ((decimal)kvp.Value).ToString(CultureInfo.InvariantCulture);
		}
		else if (kvp.Value is double)
		{
			type = TypeCode.Double;
			value = ((double)kvp.Value).ToString(CultureInfo.InvariantCulture);
		}
		else if (kvp.Value is bool)
		{
			type = TypeCode.Boolean;
			value = kvp.Value.ToString();
		}
		else if (kvp.Value is string)
		{
			type = TypeCode.String;
			value = (string)kvp.Value;
		}
		else
		{
			ULS.ShipAssertTag(5275713u, ULSCat.msoulscat_ACCSRV14_Data, false, "AccessServicesDataSourceView.AddParameterKeyValuePair: Unhandled parameter type: {0}", kvp.Value.GetType().FullName);
			type = TypeCode.String;
			value = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { kvp.Value });
		}
		parametersCollection.Add((string)kvp.Key, type, value);
	}

	private IEnumerable ExecuteCacheSelect(CacheSelectArguments arguments)
	{
		EnsureExistingSession();
		bool applicationCorrelationIdStarted = SetCorrelationId();
		try
		{
			AdjustStartRowAndMaximum(arguments.StartRowIndex, arguments.MaximumRows, out var startRowIndexOut, out var maximumRowsOut);
			m_aggregateValues = null;
			ServerSession.GetData(ResultSetMoniker, startRowIndexOut, maximumRowsOut, arguments.CacheCommands, arguments.SortExpression, arguments.Filter, out var table, out var aggregateValues, out var totalRowCount);
			SaveAggregateValues(aggregateValues);
			arguments.FilteredRowCount = totalRowCount;
			return new DataView(table);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5275714u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServicesDataSourceView.SelectCacheData: An exception occurred trying to retrieve data from the cache: {0}", ex);
			throw;
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
		}
	}

	private IEnumerable ExecuteRowFixup(IDictionary keys, IDictionary values)
	{
		EnsureExistingSession();
		bool applicationCorrelationIdStarted = SetCorrelationId();
		try
		{
			ServerSession.FixupRow(ResultSetMoniker, keys, values, out var table);
			return new DataView(table);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5275715u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "AccessServicesDataSourceView.SelectCacheData: An exception occurred trying to retrieve data from the cache: {0}", ex);
			throw;
		}
		finally
		{
			RemoveCorrelationId(applicationCorrelationIdStarted);
		}
	}

	private void AdjustStartRowAndMaximum(int startRowIndexIn, int maximumRowsIn, out int startRowIndexOut, out int maximumRowsOut)
	{
		if (maximumRowsIn == 0)
		{
			GetPagingInfoFromSelectParameters(out startRowIndexOut, out maximumRowsOut);
		}
		else
		{
			startRowIndexOut = startRowIndexIn;
			maximumRowsOut = maximumRowsIn;
		}
		if (m_selectParameters != null)
		{
			try
			{
				IOrderedDictionary selectParameterValues = GetSelectParameterValues(m_dataSource);
				if (selectParameterValues.Contains("AccSrv_Page"))
				{
					int num = (int)selectParameterValues["AccSrv_Page"];
					if (num > 1)
					{
						startRowIndexOut = (num - 1) * maximumRowsOut;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5275716u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "AccessServicesDataSourceView.AdjustStartRowAndMaximum: Unhandled exception: {0}", ex);
				throw new AccessArgumentException(null);
			}
		}
		startRowIndexOut = ((startRowIndexOut >= 0) ? startRowIndexOut : 0);
		maximumRowsOut = ((maximumRowsOut >= 0) ? maximumRowsOut : 0);
	}

	private void SaveAggregateValues(object[] aggregateValues)
	{
		if (aggregateValues != null)
		{
			m_aggregateValues = new Collection<object>();
			for (int i = 0; i < aggregateValues.Length; i++)
			{
				m_aggregateValues.Add(aggregateValues[i]);
			}
		}
	}

	private void GetPagingInfoFromSelectParameters(out int startRowIndex, out int maximumRows)
	{
		startRowIndex = 0;
		maximumRows = 0;
		if (m_selectParameters == null)
		{
			return;
		}
		foreach (Parameter selectParameter in m_selectParameters)
		{
			string defaultValue = selectParameter.DefaultValue;
			switch (selectParameter.Name)
			{
			case "AccSrv_startrowindex":
				if (!int.TryParse(defaultValue, out startRowIndex))
				{
					startRowIndex = 0;
					ULS.SendTraceTag(5275717u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.GetPagingInfoFromSelectParameters: StartRowIndex parameter has invalid value: '{0}'.", defaultValue);
				}
				break;
			case "AccSrv_maximumrows":
				if (!int.TryParse(defaultValue, out maximumRows))
				{
					maximumRows = 0;
					ULS.SendTraceTag(5275718u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "AccessServicesDataSourceView.GetPagingInfoFromSelectParameters: MaximumRows parameter has invalid value: '{0}'.", defaultValue);
				}
				break;
			}
		}
	}

	private AccessServerSession GetExistingServerSession()
	{
		if (m_sessionId == null && m_selectParameters != null)
		{
			m_sessionId = m_selectParameters.GetValues(HttpContext.Current, null)["AccSrv_sessionid"] as string;
		}
		if (m_sessionId != null)
		{
			return AccessServerSession.OpenExistingSession(m_sessionId);
		}
		return null;
	}

	private IOrderedDictionary GetSelectParameterValues(Control control)
	{
		return GetInvariantParameterValues(SelectParameters, control);
	}
}
