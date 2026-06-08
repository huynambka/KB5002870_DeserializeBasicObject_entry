using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.AppModel;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Query.Http;
using Microsoft.Office.Server.Search.REST;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "SearchExecutor", ServerTypeId = "{8D2AC302-DB2F-46FE-9015-872B35F15098}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchExecutor
{
	private const int MaxAsyncQueries = 5;

	private const string AuthRealm = "MS.SP.AuthRealm";

	private static readonly string CertificateParameterPrefix = "certificate.";

	private static readonly string EmptyGuid = Guid.Empty.ToString("D");

	private bool? originalRequestorHasRemoteAPIsPermission;

	private bool OriginalRequestorHasRemoteAPIsPermission
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (!originalRequestorHasRemoteAPIsPermission.HasValue)
			{
				throw new SPException("Attempted to retrieve OriginalRequestorHasRemoteAPIsPermission from outside of RunWithRemoteAPIsPermission block.");
			}
			return originalRequestorHasRemoteAPIsPermission.Value;
		}
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public SearchExecutor()
	{
	}

	public ResultTableCollection ExecuteQuery(Query query)
	{
		return ExecuteQuery(query, null);
	}

	private ResultTableCollection ExecuteQuery(Query query, SearchExecutorLogEvent evt)
	{
		bool flag = false;
		if (evt == null)
		{
			flag = true;
			evt = new SearchExecutorLogEvent(SearchExecutorOperation.Execute);
		}
		Stopwatch stopwatch = new Stopwatch();
		Exception ex = null;
		try
		{
			stopwatch.Start();
			PreExecuteQuery(query, evt);
			ResultTableCollection resultTableCollection = ExecuteQueryInternal(query, evt);
			query.DoPostQueryResultProcessing(resultTableCollection);
			PostExecuteQuery(query, resultTableCollection, evt);
			return resultTableCollection;
		}
		catch (Exception ex2)
		{
			ex = ex2;
			throw Extensions.PreserveStackTrace(ex2);
		}
		finally
		{
			stopwatch.Stop();
			evt.TotalQueries++;
			EmitMetric(SPOperationId.Search_Executor_Execute, query.PartitionId, ex, stopwatch.ElapsedMilliseconds);
			if (flag)
			{
				ExtractQueryMetadataToEvent(query, evt);
				evt.LatencyTotal = stopwatch.ElapsedMilliseconds;
				evt.IsSuccessful = ex == null;
				evt.WriteLog();
			}
		}
	}

	internal Task<ResultTableCollection> ExecuteQueryAsync(Query query)
	{
		WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		SearchExecutorLogEvent evt = new SearchExecutorLogEvent(SearchExecutorOperation.AsyncExecute);
		PreExecuteQuery(query, evt);
		Guid correlationId = Guid.NewGuid();
		ULS.SendTraceTag(7082971u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::ExecuteQueryAsync - Starting async query with correlationID: {0}", correlationId.ToString());
		return Task.Factory.StartNew(delegate
		{
			ResultTableCollection resultTableCollection = ExecuteQueryTask(query, correlationId, ULS.CorrelationGet(), windowsIdentity, evt);
			query.DoPostQueryResultProcessing(resultTableCollection);
			PostExecuteQuery(query, resultTableCollection, evt);
			return resultTableCollection;
		});
	}

	private ResultTableCollection ExecuteQueryInternal(Query query, SearchExecutorLogEvent evt)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		Exception exception = null;
		try
		{
			stopwatch.Start();
			SPMonitoredScope val = new SPMonitoredScope("SearchExecutor.ExecuteQuery");
			try
			{
				if (query == null)
				{
					throw new ArgumentNullException("query");
				}
				if (query.Id == null)
				{
					query.Id = Guid.NewGuid().ToString();
				}
				if (string.IsNullOrEmpty(query.ClientType))
				{
					query.ClientType = QueryLogClientType.ObjectModel.ToString();
				}
				return query.ExecuteQuery();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			exception = ex;
			throw Extensions.PreserveStackTrace(ex);
		}
		finally
		{
			stopwatch.Stop();
			if (evt != null)
			{
				evt.LatencyExecute += stopwatch.ElapsedMilliseconds;
			}
			EmitMetric(SPOperationId.Search_Executor_InternalExecute, query.PartitionId, exception, stopwatch.ElapsedMilliseconds);
		}
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "ExecuteQuery", RequiredRight = ResourceRight.None)]
	public ResultTableCollection ExecuteQuery_Client(Query query)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		SearchExecutorLogEvent evt = new SearchExecutorLogEvent(SearchExecutorOperation.ClientExecute);
		Stopwatch stopwatch = new Stopwatch();
		Exception ex = null;
		try
		{
			stopwatch.Start();
			SPMonitoredScope val = new SPMonitoredScope("SearchExecutor.ExecuteQuery_Client");
			try
			{
				bool flag = false;
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string text6 = "";
				string text7 = "";
				string text8 = "";
				string value = "";
				try
				{
					flag = SPUtility.ValidateFormDigest();
				}
				catch (SPException)
				{
					flag = false;
				}
				if (!flag)
				{
					HttpContext current = HttpContext.Current;
					if (current != null && current.Request != null)
					{
						text = current.Request.HttpMethod;
						text8 = current.Request.Headers["Origin"] ?? "";
						value = current.Request.Headers["Referer"] ?? "";
					}
					if (query.Properties.TryGetValue("ClientFunction", out var value2) && value2 != null)
					{
						text2 = value2.ToString();
					}
					if (query.Properties.TryGetValue("ClientFunctionDetails", out var value3) && value3 != null)
					{
						text3 = value3.ToString();
					}
					SPAppRequestContext current2 = SPAppRequestContext.Current;
					if (current2 != null)
					{
						text4 = current2.AppIdentifier;
						text5 = current2.ClientId;
						text6 = current2.IsAppOnlyRequest.ToString();
						SPServiceContext current3 = SPServiceContext.Current;
						if (current3 != (SPServiceContext)null)
						{
							SPAppPrincipal appPrincipal = current2.GetAppPrincipal(current3);
							text7 = ((appPrincipal == null) ? "(null)" : appPrincipal.DisplayName);
						}
					}
					string text9 = $"method={text}, tenant={query.PartitionId}, clientType={query.ClientType}, clientFunction={text2}, clientFunctionDetails={text3}, appId={text4}, clientId={text5}, isAppOnly={text6}, appPrincipal={text7}, has referer={!string.IsNullOrWhiteSpace(value)}";
					ULS.SendTraceTag(33817240u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor: No form digest for query: " + text9);
					if (string.IsNullOrEmpty(text8))
					{
						ULS.SendTraceTag(36573785u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor: Query origin is absent or empty: " + text9);
					}
					else if (IsQueryOriginAccepted(current))
					{
						ULS.SendTraceTag(36573786u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor: Query origin is in whitelist: " + text9);
					}
					else
					{
						ULS.SendTraceTag(36573787u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor: Query origin ({0}) is NOT in whitelist: " + text9, text8);
					}
				}
				ResultTableCollection resultTableCollection = RunWithRemoteAPIsPermission(delegate
				{
					if (query == null)
					{
						throw new ArgumentNullException("query");
					}
					if (string.IsNullOrEmpty(query.ClientType))
					{
						query.ClientType = QueryLogClientType.CSOM.ToString();
					}
					return ExecuteQuery(query, evt);
				});
				if (!flag)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					if (resultTableCollection != null)
					{
						foreach (ResultTable item in resultTableCollection)
						{
							num += item.TotalRows;
							num2 += item.RowCount;
							if (item.TotalRows > item.RowCount)
							{
								num3++;
							}
						}
					}
					if (num3 == 0)
					{
						ULS.SendTraceTag(33817241u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor: XS search detection: method={0}, tenant={1}, clientType={2}, clientFunction={3}, clientFunctionDetails={4}, results={5}", text, query.PartitionId, query.ClientType, text2, text3, num2);
					}
				}
				return resultTableCollection;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			stopwatch.Stop();
			evt.TotalQueries++;
			ExtractQueryMetadataToEvent(query, evt);
			EmitMetric(SPOperationId.Search_Executor_ClientExecute, query.PartitionId, ex, stopwatch.ElapsedMilliseconds);
			evt.LatencyTotal = stopwatch.ElapsedMilliseconds;
			evt.IsSuccessful = ex == null;
			evt.WriteLog();
		}
	}

	public Dictionary<string, ResultTableCollection> ExecuteQueries(Dictionary<string, Query> queries, bool handleExceptions = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		SearchExecutorLogEvent evt = new SearchExecutorLogEvent(SearchExecutorOperation.BatchExecute);
		Stopwatch stopwatch = new Stopwatch();
		Exception ex = null;
		try
		{
			stopwatch.Start();
			SPMonitoredScope val = new SPMonitoredScope("SearchExecutor.ExecuteQueries");
			try
			{
				LogIdentity("SearchExecutor.ExecuteQueries");
				Dictionary<string, ResultTableCollection> dictionary = new Dictionary<string, ResultTableCollection>();
				if (queries.Count == 1)
				{
					KeyValuePair<string, Query> keyValuePair = queries.FirstOrDefault();
					dictionary.Add(keyValuePair.Key, ExecuteQuery(keyValuePair.Value));
					return dictionary;
				}
				WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
				PreExecuteQueries(queries, evt);
				List<string> list = queries.Keys.ToList();
				int num = 0;
				Guid parentCorrelationId = ULS.CorrelationGet();
				while (num < list.Count)
				{
					Dictionary<string, Task<ResultTableCollection>> dictionary2 = new Dictionary<string, Task<ResultTableCollection>>();
					int num2 = ((num + 5 <= list.Count) ? (num + 5) : list.Count);
					for (int i = num; i < num2; i++)
					{
						string key = list[i];
						Query state = queries[key];
						Guid correlationId = Guid.NewGuid();
						ULS.SendTraceTag(2233794u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::ExecuteQueries - Starting ExecuteQueryTask with correlation id {0}", correlationId.ToString());
						Task<ResultTableCollection> value = Task<ResultTableCollection>.Factory.StartNew((object obj) => ExecuteQueryTask((Query)obj, correlationId, parentCorrelationId, windowsIdentity, evt), state);
						dictionary2.Add(key, value);
					}
					try
					{
						Task.WaitAll(dictionary2.Values.ToArray());
						RetrieveQueryResults(dictionary2, dictionary);
					}
					catch (AggregateException ex2)
					{
						if (!handleExceptions)
						{
							throw ex2.InnerExceptions.FirstOrDefault();
						}
						RetrieveQueryResults(dictionary2, dictionary);
					}
					num = num2;
				}
				ProcessResults(queries, dictionary);
				PostExecuteQueries(queries, dictionary, evt);
				return dictionary;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
			throw Extensions.PreserveStackTrace(ex3);
		}
		finally
		{
			stopwatch.Stop();
			if (queries.Count > 0)
			{
				KeyValuePair<string, Query> keyValuePair2 = queries.First();
				if (keyValuePair2.Value != null)
				{
					evt.TotalQueries += queries.Count;
					ExtractQueryMetadataToEvent(keyValuePair2.Value, evt);
					EmitMetric(SPOperationId.Search_Executor_BatchExecute, keyValuePair2.Value.PartitionId, ex, stopwatch.ElapsedMilliseconds);
					evt.LatencyTotal = stopwatch.ElapsedMilliseconds;
					evt.IsSuccessful = ex == null;
					evt.WriteLog();
				}
			}
		}
	}

	private static bool IsQueryOriginAccepted(HttpContext context)
	{
		if (context == null || context.Request == null)
		{
			return false;
		}
		string text = context.Request.Headers["Origin"];
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out var result))
		{
			ULS.SendTraceTag(39339015u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchExecutor: Failed to parse query origin: " + text);
			return false;
		}
		Uri uri = new Uri(SPContext.Current.Site.Url);
		if (result.Authority.Equals(uri.Authority, StringComparison.InvariantCultureIgnoreCase))
		{
			return result.Scheme.Equals(uri.Scheme, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	private void ProcessResults(Dictionary<string, Query> queries, Dictionary<string, ResultTableCollection> results)
	{
		foreach (string key in queries.Keys)
		{
			Query query = queries[key];
			ResultTableCollection results2 = null;
			if (results.ContainsKey(key))
			{
				results2 = results[key];
			}
			query.DoPostQueryResultProcessing(results2);
		}
	}

	private T RunWithRemoteAPIsPermission<T>(Func<T> f)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		originalRequestorHasRemoteAPIsPermission = ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)137438953472L);
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)137438953472L);
		T result;
		try
		{
			result = f();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		originalRequestorHasRemoteAPIsPermission = null;
		return result;
	}

	private void PreExecuteQueries(Dictionary<string, Query> queries, SearchExecutorLogEvent evt)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		Stopwatch stopwatch = new Stopwatch();
		Exception exception = null;
		try
		{
			stopwatch.Start();
			if (queries.Count == 0)
			{
				return;
			}
			ValidateQueryBatch(queries);
			bool flag = true;
			foreach (Query value2 in queries.Values)
			{
				if (!value2.QueryProperties.ContainsKey("DisableTokenExpansion"))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return;
			}
			Query query = queries.Values.FirstOrDefault();
			if (query == null)
			{
				return;
			}
			Stopwatch stopwatch2 = new Stopwatch();
			stopwatch2.Start();
			IEnumerable<string> enumerable;
			try
			{
				enumerable = ((SearchServiceApplicationProxy)query.QueryProxy).QueryParameterCache.GetQueryParameters((QueryProperties)query.Properties);
			}
			finally
			{
				stopwatch2.Stop();
				num3 = stopwatch2.ElapsedMilliseconds;
			}
			foreach (Query value3 in queries.Values)
			{
				OverlaySafeQueryPropertiesTemplate(value3);
				value3.SetQueryAuditData();
				enumerable = enumerable.Concat(GetQueryParametersFromQueryTemplate(value3));
			}
			Stopwatch stopwatch3 = new Stopwatch();
			stopwatch3.Start();
			try
			{
				SearchTokenExpansionContext contextFromQueryProperties = SearchTokenExpansionContext.GetContextFromQueryProperties(query.QueryProperties);
				try
				{
					Dictionary<string, object> tokenValues = SearchTokenExpansion.GetTokenValues(enumerable, contextFromQueryProperties);
					foreach (Query value4 in queries.Values)
					{
						UpdateQueryProperties((QueryProperties)value4.Properties, tokenValues, contextFromQueryProperties);
					}
				}
				finally
				{
					((IDisposable)contextFromQueryProperties)?.Dispose();
				}
			}
			finally
			{
				stopwatch3.Stop();
				num2 = stopwatch3.ElapsedMilliseconds;
			}
		}
		catch (Exception ex)
		{
			exception = ex;
			throw Extensions.PreserveStackTrace(ex);
		}
		finally
		{
			stopwatch.Stop();
			num = stopwatch.ElapsedMilliseconds;
			if (queries.Count > 0)
			{
				if (evt != null)
				{
					evt.LatencyPreExecute += num;
					evt.LatencyPreExecuteBindTokens += num2;
					evt.LatencyPreExecuteFetchParameters += num3;
					evt.LatencyPreExecuteSecureStoreCredential += num4;
				}
				Query value = queries.FirstOrDefault().Value;
				if (value != null)
				{
					EmitMetric(SPOperationId.Search_Executor_BatchPreExecute, value.PartitionId, exception, num);
				}
				ULS.SendTraceTag(36454548u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Preexecute Timings: Fetching={0}, Binding={1}, Total={2}, SecureStoreCred={3}, QueryCount={4}", num3, num2, num, num4, queries.Count);
			}
		}
	}

	private void PreExecuteQuery(Query query, SearchExecutorLogEvent evt)
	{
		PreExecuteQueryWithTimings(query, evt);
	}

	private void PreExecuteQueryWithTimings(Query query, SearchExecutorLogEvent evt)
	{
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		Exception exception = null;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			if (query == null)
			{
				return;
			}
			OverlaySafeQueryPropertiesTemplate(query);
			query.SetQueryAuditData();
			if (query.QueryProperties.ContainsKey("DisableTokenExpansion"))
			{
				return;
			}
			Stopwatch stopwatch2 = new Stopwatch();
			stopwatch2.Start();
			IEnumerable<string> queryParameters;
			try
			{
				queryParameters = ((SearchServiceApplicationProxy)query.QueryProxy).QueryParameterCache.GetQueryParameters((QueryProperties)query.Properties);
			}
			finally
			{
				stopwatch2.Stop();
				num3 = stopwatch2.ElapsedMilliseconds;
			}
			queryParameters = queryParameters.Concat(GetQueryParametersFromQueryTemplate(query));
			SearchTokenExpansionContext contextFromQueryProperties = SearchTokenExpansionContext.GetContextFromQueryProperties(query.QueryProperties);
			try
			{
				Stopwatch stopwatch3 = new Stopwatch();
				Stopwatch stopwatch4 = new Stopwatch();
				stopwatch3.Start();
				Dictionary<string, object> tokenValues;
				try
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
					{
						List<string> list = new List<string>();
						List<string> list2 = new List<string>();
						string text = "";
						foreach (string item in queryParameters)
						{
							text += item;
							if (!item.Contains(CertificateParameterPrefix))
							{
								list.Add(item);
								continue;
							}
							ULS.SendTraceTag(35414161u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchExecutor.PreExecuteQueryWithTimings() - Found certificate parameter: " + item);
							list2.Add(item);
						}
						ULS.SendTraceTag(36312261u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchExecutor.PreExecuteQueryWithTimings() - list of query parameters: " + text);
						tokenValues = SearchTokenExpansion.GetTokenValues((IEnumerable<string>)list, contextFromQueryProperties);
						try
						{
							stopwatch4.Start();
							foreach (string item2 in list2)
							{
								string appIdFromCertParameter = GetAppIdFromCertParameter(item2);
								ULS.SendTraceTag(36312262u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchExecutor.PreExecuteQueryWithTimings() - extracted appid - " + appIdFromCertParameter);
								try
								{
									SerializableSecureStoreCredentialCollection secureStoreCredentialCollection = GetSecureStoreCredentialCollection(appIdFromCertParameter);
									tokenValues.Add(item2, secureStoreCredentialCollection);
									ULS.SendTraceTag(35414162u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor.PreExecuteQueryWithTimings() - certificate credentials added to property bag");
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(35414163u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchExecutor.PreExecuteQueryWithTimings() - " + ex.Message);
								}
							}
						}
						finally
						{
							stopwatch4.Stop();
							num4 = stopwatch4.ElapsedMilliseconds;
						}
					}
					else
					{
						tokenValues = SearchTokenExpansion.GetTokenValues(queryParameters, contextFromQueryProperties);
					}
				}
				finally
				{
					stopwatch3.Stop();
					num2 = stopwatch3.ElapsedMilliseconds;
				}
				UpdateQueryProperties((QueryProperties)query.Properties, tokenValues, contextFromQueryProperties);
			}
			finally
			{
				((IDisposable)contextFromQueryProperties)?.Dispose();
			}
		}
		catch (Exception ex2)
		{
			exception = ex2;
			throw Extensions.PreserveStackTrace(ex2);
		}
		finally
		{
			stopwatch.Stop();
			num = stopwatch.ElapsedMilliseconds;
			if (evt != null)
			{
				evt.LatencyPreExecute += num;
				evt.LatencyPreExecuteBindTokens += num2;
				evt.LatencyPreExecuteFetchParameters += num3;
				evt.LatencyPreExecuteSecureStoreCredential += num4;
			}
			EmitMetric(SPOperationId.Search_Executor_PreExecute, query.PartitionId, exception, num);
			ULS.SendTraceTag(25825315u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Preexecute Timings: Fetching={0}, Binding={1}, Total={2}, SecureStoreCred={3}", num3, num2, num, num4);
		}
	}

	private string GetAppIdFromCertParameter(string param)
	{
		return param.Replace(CertificateParameterPrefix, string.Empty);
	}

	private SerializableSecureStoreCredential CreateCredential(SecureString credVal, SecureStoreCredentialType credType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		uTF8Encoding.GetBytes(SecureStringToString(credVal).ToCharArray());
		return new SerializableSecureStoreCredential(credVal, credType);
	}

	private string SecureStringToString(SecureString value)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToGlobalAllocUnicode(value);
			return Marshal.PtrToStringUni(intPtr);
		}
		finally
		{
			Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
		}
	}

	private SerializableSecureStoreCredentialCollection GetSecureStoreCredentialCollection(string appid)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected I4, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(36312263u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor.GetSecureStoreCredentialCollection() is called");
		SecureStoreCredentialCollection val = null;
		SerializableSecureStoreCredentialCollection val2 = new SerializableSecureStoreCredentialCollection();
		ISecureStoreProvider val3 = SecureStoreProviderFactory.Create();
		if (val3 != null)
		{
			ULS.SendTraceTag(35414164u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "secureStoreProvider created");
		}
		try
		{
			val = val3.GetRestrictedCredentialsTimeout(appid, 1000);
			SecureString secureString = null;
			SecureString secureString2 = null;
			if (val != null)
			{
				foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)val)
				{
					SecureStoreCredential val4 = item;
					if (val4 != null)
					{
						SecureStoreCredentialType credentialType = val4.CredentialType;
						switch (credentialType - 7)
						{
						case 0:
							secureString = val4.Credential;
							ULS.SendTraceTag(35414165u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor.GetSecureStoreCredentialCollection() - certificate is found");
							break;
						case 1:
							secureString2 = val4.Credential;
							ULS.SendTraceTag(35414166u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor.GetSecureStoreCredentialCollection() - certificate password is found");
							break;
						}
					}
				}
				if (secureString == null || secureString2 == null)
				{
					throw new SPException("SearchExecutor.GetSecureStoreCredentialCollection() - failed to find credentials");
				}
				((List<SerializableSecureStoreCredential>)(object)val2).Add(CreateCredential(secureString, (SecureStoreCredentialType)7));
				((List<SerializableSecureStoreCredential>)(object)val2).Add(CreateCredential(secureString2, (SecureStoreCredentialType)8));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35414167u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor.GetSecureStoreCredentialCollection() - Caught exception while trying to retrieve credentials" + ex.ToString());
			throw new SPException(ex.Message);
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
			}
		}
		return val2;
	}

	private static void UpdateQueryProperties(QueryProperties properties, Dictionary<string, object> tokens, SearchTokenExpansionContext context)
	{
		bool flag = false;
		if (properties.ContainsKey("OverrideExpandedTokens"))
		{
			flag = (bool)properties["OverrideExpandedTokens"];
		}
		foreach (KeyValuePair<string, object> token in tokens)
		{
			if ((!properties.ContainsKey(token.Key) || !flag) && token.Value != null)
			{
				properties[token.Key] = token.Value;
			}
		}
		CheckIndexExpansion(properties, tokens);
		SearchTokenExpansion.UpdateBoundVariableValues(properties, context);
	}

	private static void CheckIndexExpansion(QueryProperties properties, Dictionary<string, object> tokens)
	{
		if (tokens == null)
		{
			return;
		}
		StringCollection stringCollection = new StringCollection();
		string text = "Index.";
		foreach (KeyValuePair<string, object> token in tokens)
		{
			if (token.Key.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				stringCollection.Add($"{token.Value}##{token.Key.Substring(text.Length)}");
			}
		}
		if (stringCollection.Count > 0)
		{
			properties["IndexTemplateExpansion"] = stringCollection;
		}
	}

	private IEnumerable<string> GetQueryParametersFromQueryTemplate(Query query)
	{
		List<string> result = new List<string>();
		if (query == null)
		{
			return result;
		}
		if (!string.IsNullOrEmpty(query.QueryTemplate))
		{
			Dictionary<string, bool> templateParameters = QueryTemplateHelper.GetTemplateParameters(query.QueryTemplate);
			if (templateParameters != null)
			{
				return templateParameters.Keys;
			}
		}
		return result;
	}

	private void ValidateQueryBatch(Dictionary<string, Query> queries)
	{
		ThrowIfMultipleIds(queries.Values.Select((Query query) => (!query.PartitionId.Equals(Guid.Empty)) ? query.PartitionId : SearchObjectOwner.DefaultTenantId).Distinct());
		ThrowIfMultipleIds(queries.Values.Select((Query query) => ((QueryProperties)query.Properties).SiteId).Distinct());
		ThrowIfMultipleIds(queries.Values.Select((Query query) => ((QueryProperties)query.Properties).WebId).Distinct());
		ThrowIfMultipleIds(queries.Values.Select((Query query) => ((SPPersistedObject)(SearchServiceApplicationProxy)query.QueryProxy).Id).Distinct());
	}

	private void ThrowIfMultipleIds(IEnumerable<Guid> ids)
	{
		if (ids.Count() > 1)
		{
			throw new NotSupportedException();
		}
	}

	private void OverlaySafeQueryPropertiesTemplate(Query query)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (ClientServiceOperationContext.Current == null)
		{
			ULS.SendTraceTag(2484311u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Skipping safe QueryPropertiesTemplate overlay because there is no CSOM context.");
			return;
		}
		if (query.IgnoreSafeQueryPropertiesTemplateUrl)
		{
			if (OriginalRequestorHasRemoteAPIsPermission)
			{
				return;
			}
			ULS.SendTraceTag(2484312u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "The current user does not have the UseRemoteAPIs permission but is trying to execute a query with IgnoreSafeQueryPropertiesTemplateUrl=true.");
			throw new SPException(StringResourceManager.GetString(LocStringId.Query_CannotQueryWithoutRemoteAPIsOrSafeQueryPropertiesTemplateUrl));
		}
		if (OriginalRequestorHasRemoteAPIsPermission)
		{
			ULS.SendTraceTag(2484313u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "The current user has the UseRemoteAPIs permission so skipping safe QueryPropertiesTemplate overlay.");
			return;
		}
		if (!Uri.TryCreate(query.SafeQueryPropertiesTemplateUrl, UriKind.Absolute, out var result))
		{
			throw new SPException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.Query_InvalidSafeQueryPropertiesTemplateUrlFormat), new object[2] { "The SafeQueryPropertiesTemplateUrl &quot;{0}&quot; is not a valid URL.", query.SafeQueryPropertiesTemplateUrl }));
		}
		IQueryPropertiesTemplateBuilder queryPropertiesTemplateBuilder = QueryPropertiesTemplateBuilderFactory.CreateBuilder(result);
		queryPropertiesTemplateBuilder.CheckPermissions();
		QueryPropertiesTemplate queryPropertiesTemplate = queryPropertiesTemplateBuilder.BuildTemplate();
		foreach (string item in queryPropertiesTemplate.Whitelist)
		{
			if (query.QueryProperties.TryGetValue(item, out var value))
			{
				queryPropertiesTemplate.QueryProperties[item] = value;
			}
		}
		ULSTraceLevel level = ULSTraceLevel.Verbose;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, level))
		{
			ULS.SendTraceTag(2484314u, ULSCat.msoulscat_SEARCH_Query, level, "client-specified QueryProperties");
			ULS.SendTraceTag(2484315u, ULSCat.msoulscat_SEARCH_Query, level, "overlaid QueryProperties");
		}
		query.QueryProperties = queryPropertiesTemplate.QueryProperties;
	}

	private void PostExecuteQueries(Dictionary<string, Query> queries, Dictionary<string, ResultTableCollection> results, SearchExecutorLogEvent evt)
	{
		if (queries.Count == 0)
		{
			return;
		}
		Query query = queries.Values.FirstOrDefault();
		if (query != null)
		{
			IEnumerable<ResultTableCollection> source = results.Values.Where((ResultTableCollection r) => r.QueryParameterTimestamps != null);
			ResultTableCollection resultTableCollection = source.FirstOrDefault();
			if (resultTableCollection != null)
			{
				PostExecuteQuery(query, resultTableCollection, evt);
			}
		}
	}

	private void PostExecuteQuery(Query query, ResultTableCollection result, SearchExecutorLogEvent evt)
	{
		Stopwatch stopwatch = new Stopwatch();
		Exception exception = null;
		try
		{
			stopwatch.Start();
			if (query != null && result != null)
			{
				Dictionary<string, string> queryParameterTimestamps = result.QueryParameterTimestamps;
				((SearchServiceApplicationProxy)query.QueryProxy).QueryParameterCache.TriggerRefreshIfNeeded(queryParameterTimestamps);
			}
		}
		catch (Exception ex)
		{
			exception = ex;
			throw Extensions.PreserveStackTrace(ex);
		}
		finally
		{
			stopwatch.Stop();
			if (evt != null)
			{
				evt.LatencyPostExecute += stopwatch.ElapsedMilliseconds;
			}
			EmitMetric(SPOperationId.Search_Executor_PostExecute, query.PartitionId, exception, stopwatch.ElapsedMilliseconds);
		}
	}

	private void EmitMetric(SPOperationId operation, Guid partitionId, Exception exception, long latency)
	{
		SearchExecutorMonitor searchExecutorMonitor = new SearchExecutorMonitor(operation, partitionId);
		if (exception == null)
		{
			searchExecutorMonitor.Success(latency);
		}
		else
		{
			searchExecutorMonitor.Failure(latency, exception);
		}
	}

	private void ExtractQueryMetadataToEvent(Query query, SearchExecutorLogEvent evt)
	{
		if (query != null && evt != null)
		{
			if (!string.IsNullOrEmpty(query.ClientType))
			{
				evt.ClientType = query.ClientType;
			}
			if (query.QueryProperties.ContainsKey("ClientFunction") && !string.IsNullOrEmpty((string)query.QueryProperties["ClientFunction"]))
			{
				evt.ClientFunction = (string)query.QueryProperties["ClientFunction"];
			}
			if (query.QueryProperties.ContainsKey("ClientFunctionDetails") && !string.IsNullOrEmpty((string)query.QueryProperties["ClientFunctionDetails"]))
			{
				evt.ClientFunctionDetails = (string)query.QueryProperties["ClientFunctionDetails"];
			}
			evt.SiteSubscriptionId = query.PartitionId;
			evt.CorrelationId = ULS.CorrelationGetVisibleID();
		}
	}

	private void RetrieveQueryResults(Dictionary<string, Task<ResultTableCollection>> queryTasks, Dictionary<string, ResultTableCollection> results)
	{
		foreach (KeyValuePair<string, Task<ResultTableCollection>> queryTask in queryTasks)
		{
			Task<ResultTableCollection> value = queryTask.Value;
			if (value.Status != TaskStatus.Faulted)
			{
				results.Add(queryTask.Key, value.Result);
				continue;
			}
			Query query = (Query)value.AsyncState;
			string queryId = ((query != null) ? query.Id : string.Empty);
			ResultTableCollection resultTableCollection = new ResultTableCollection();
			resultTableCollection.QueryTerms = new string[1] { (query != null) ? query.QueryText : string.Empty };
			resultTableCollection.QueryId = queryId;
			ResultTableCollection resultTableCollection2 = resultTableCollection;
			if (value.Exception != null)
			{
				resultTableCollection2.QueryErrors = new Dictionary<string, Exception>();
				resultTableCollection2.QueryErrors.Add(queryTask.Key, value.Exception);
			}
			results.Add(queryTask.Key, resultTableCollection2);
		}
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "ExecuteQueries", RequiredRight = ResourceRight.None)]
	public Dictionary<string, ResultTableCollection> ExecuteQueries_Client(string[] queryIds, Query[] queries, bool handleExceptions)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchExecutor.ExecuteQueries_Client");
		try
		{
			return RunWithRemoteAPIsPermission(delegate
			{
				if (queryIds == null)
				{
					throw new ArgumentNullException("queryIds");
				}
				if (queries == null)
				{
					throw new ArgumentNullException("queries");
				}
				if (queryIds.Length != queries.Length)
				{
					throw new ArgumentException("queryIds");
				}
				Dictionary<string, Query> dictionary = new Dictionary<string, Query>();
				int i = 0;
				for (int num = queryIds.Length; i < num; i++)
				{
					if (queryIds[i] == null)
					{
						throw new ArgumentException("queryIds");
					}
					try
					{
						if (string.IsNullOrEmpty(queries[i].ClientType))
						{
							queries[i].ClientType = QueryLogClientType.CSOM.ToString();
						}
						dictionary.Add(queryIds[i], queries[i]);
					}
					catch (ArgumentException)
					{
						throw new ArgumentException("queryIds");
					}
				}
				return ExecuteQueries(dictionary, handleExceptions);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod]
	public void RecordPageClick(string pageInfo, string clickType, int blockType, string clickedResultId, int subResultIndex, string immediacySourceId, string immediacyQueryString, string immediacyTitle, string immediacyUrl)
	{
		SPWeb val = null;
		if (SPContext.Current != null)
		{
			val = SPContext.Current.Web;
		}
		DataVerification.ThrowIfNull(val, "SPContext.Current.Web");
		SPSite site = val.Site;
		SPServiceContext context = SPServiceContext.GetContext(site);
		DataVerification.ThrowIfNull(context, "SPServiceContext");
		ISearchQueryServiceApplication proxy = SearchServiceApplicationProxy.GetProxy(context);
		if (proxy == null)
		{
			return;
		}
		QueryLogPageClick queryLogPageClick = new QueryLogPageClick();
		string[] array = pageInfo.Split(new char[1] { '_' }, 3, StringSplitOptions.RemoveEmptyEntries);
		queryLogPageClick.PageImpressionId = long.Parse(array[0]);
		queryLogPageClick.PartitionBucket = short.Parse(array[1]);
		queryLogPageClick.BlockType = 0;
		if (blockType >= 0 && blockType < 255)
		{
			queryLogPageClick.BlockType = (byte)blockType;
		}
		queryLogPageClick.ClickType = (QueryLogClickType)Enum.Parse(typeof(QueryLogClickType), clickType);
		if (string.IsNullOrEmpty(clickedResultId))
		{
			queryLogPageClick.ResultPosition = -1;
		}
		else
		{
			string[] array2 = clickedResultId.Split(new char[1] { '_' }, 2, StringSplitOptions.RemoveEmptyEntries);
			queryLogPageClick.ResultPosition = int.Parse(array2[0]);
		}
		queryLogPageClick.ClickTime = DateTime.Now;
		if (subResultIndex > 255)
		{
			queryLogPageClick.SubResultIndex = byte.MaxValue;
		}
		else if (subResultIndex < 0)
		{
			queryLogPageClick.SubResultIndex = 0;
		}
		else
		{
			queryLogPageClick.SubResultIndex = (byte)subResultIndex;
		}
		Guid partitionId = Query.GetPartitionId((SearchServiceApplicationProxy)proxy, site);
		QueryLogImmediacyInfo queryLogImmediacyInfo = null;
		if ((queryLogPageClick.ClickType == QueryLogClickType.Result || queryLogPageClick.ClickType == QueryLogClickType.DeepLink || queryLogPageClick.ClickType == QueryLogClickType.HoverSection || queryLogPageClick.ClickType == QueryLogClickType.ActionFollow || queryLogPageClick.ClickType == QueryLogClickType.ActionEdit || queryLogPageClick.ClickType == QueryLogClickType.ActionSend) && !string.IsNullOrEmpty(immediacyQueryString))
		{
			string name = Thread.CurrentPrincipal.Identity.Name;
			if (!string.IsNullOrEmpty(name))
			{
				queryLogImmediacyInfo = new QueryLogImmediacyInfo();
				Guid result = Guid.Empty;
				if (string.IsNullOrEmpty(immediacySourceId) || !Guid.TryParse(immediacySourceId, out result))
				{
					result = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");
				}
				int lCID = int.Parse(array[2]);
				queryLogImmediacyInfo.QueryString = immediacyQueryString;
				queryLogImmediacyInfo.Title = immediacyTitle;
				queryLogImmediacyInfo.Url = immediacyUrl;
				queryLogImmediacyInfo.UserName = name;
				queryLogImmediacyInfo.SiteGuid = site.ID;
				queryLogImmediacyInfo.WebGuid = val.ID;
				queryLogImmediacyInfo.LCID = lCID;
				queryLogImmediacyInfo.TenantId = partitionId;
				queryLogImmediacyInfo.SourceId = result;
			}
		}
		AsynchronousQueryLogger.GetInstance().RecordPageClick(queryLogPageClick, queryLogImmediacyInfo, proxy, partitionId);
	}

	private static string GetAuthenticationRealmForSiteSubscription()
	{
		string text = null;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
		if (settings == null)
		{
			ULS.SendTraceTag(22402382u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "GetAuthenticationRealmForSiteSubscription: Failed. SiteSubscriptionSettings is null");
			throw new InvalidOperationException("GetAuthenticationRealmForSiteSubscription: Failed. SiteSubscriptionSettings is null");
		}
		settings.TryGetAdminProperty("MS.SP.AuthRealm", ref text);
		if (string.IsNullOrEmpty(text))
		{
			text = ((object)SPServiceContext.Current.SiteSubscriptionId).ToString();
		}
		if (string.IsNullOrEmpty(text) || string.Equals(text, EmptyGuid, StringComparison.Ordinal))
		{
			text = ((SPPersistedObject)SPFarm.Local).Id.ToString();
		}
		return text;
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "ExportPopularQueries")]
	public List<PopularQuery> ExportPopularQueries(SPWeb web, Guid sourceId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPServiceContext context = SPServiceContext.GetContext(web.Site);
		DataVerification.ThrowIfNull(context, "SPServiceContext");
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(context);
		DataVerification.ThrowIfNull(searchServiceApplicationProxy, "SearchServiceApplicationProxy");
		SPServiceContextScope val = new SPServiceContextScope(context);
		try
		{
			SearchObjectOwner searchObjectOwner = new SearchObjectOwner(SearchObjectLevel.SPWeb, web);
			FederationManager federationManager = new FederationManager(searchServiceApplicationProxy);
			SearchObjectFilter searchObjectFilter = new SearchObjectFilter(searchObjectOwner);
			searchObjectFilter.IncludeHigherLevel = true;
			IEnumerable<Source> source = federationManager.ListSources(searchObjectFilter, includeInactive: false);
			Source source2 = source.Where((Source src) => src.Id == sourceId).FirstOrDefault();
			if (source2 == null)
			{
				throw new InvalidOperationException("Source is not available or doesn't exist");
			}
			List<PopularQuery> list = new List<PopularQuery>();
			int num = 3;
			while (num > 0 && !GetLocalPopularQueries(searchServiceApplicationProxy, searchObjectOwner, source2, list))
			{
				num--;
				Thread.Sleep(5000);
			}
			if (num == 0)
			{
				return null;
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "GetPromotedResults")]
	public PromotedResultsOperationsResult GetPromotedResults(bool siteCollectionLevel, int offset, int numberOfRules)
	{
		ULS.SendTraceTag(19706969u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchExecutor:GetPromotedResults siteCollectionLevel: {0} offset: {1}, number of rules: {2} ", siteCollectionLevel, offset, numberOfRules);
		if (!SPContext.IsCurrentContextInitialized)
		{
			DataVerification.ThrowIfNull(null, "SPContext.IsCurrentContextInitialized");
		}
		if (!AppPermissionProvider.CheckAppHasTenantWidePermission())
		{
			string message = StringResourceManager.GetString(LocStringId.AppHasNotTenantWidePermission_DeniedException);
			throw new UnauthorizedAccessException(message);
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		DataVerification.ThrowIfNull(searchServiceApplicationProxy, "SsaProxy");
		SearchObjectOwner searchObjectOwner = (siteCollectionLevel ? new SearchObjectOwner(SearchObjectLevel.SPSite) : (SearchAdminUtils.IsSpo() ? new SearchObjectOwner(SearchObjectLevel.SPSiteSubscription) : new SearchObjectOwner(SearchObjectLevel.Ssa)));
		DataVerification.ThrowIfNull(searchObjectOwner, "search object owner");
		DataVerification.ThrowIfOutOfRange(numberOfRules, "numberOfRules", 1, 101);
		DataVerification.ThrowIfOutOfRange(offset, "offset", 0, 2147483646);
		return searchServiceApplicationProxy.GetPromotedResultQueryRules(searchObjectOwner, offset, numberOfRules);
	}

	[ClientCallableMethod(ScriptReturnJsonObject = true, Name = "GetQueryConfiguration")]
	public QueryConfiguration GetQueryConfiguration(bool callLocalSearchFarmsOnly)
	{
		return GetQueryConfigurationInternal(new SPSearchContext(), callLocalSearchFarmsOnly);
	}

	internal static QueryConfiguration GetQueryConfigurationInternal(SPSearchContext spSearchContext, bool callLocalSearchFarmsOnly = false)
	{
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		ULS.SendTraceTag(34988164u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchExecutor:GetQueryConfigurationInternal HasMultipleInstances: {0}, SiteId: {1}, SiteSubscriptionId: {2}, WebId: {3}, WebUrl: {4}", spSearchContext.HasMultipleInstances, spSearchContext.SiteId, spSearchContext.SiteSubscriptionId, spSearchContext.WebId, spSearchContext.WebUrl);
		if (!AppPermissionProvider.CheckAppHasTenantWidePermission())
		{
			string message = StringResourceManager.GetString(LocStringId.AppHasNotTenantWidePermission_DeniedException);
			throw new UnauthorizedAccessException(message);
		}
		SearchServiceApplicationProxy searchServiceApplicationProxy = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		DataVerification.ThrowIfNull(searchServiceApplicationProxy, "SsaProxy");
		QueryConfiguration queryConfiguration = new QueryConfiguration();
		QueryContext queryContext = new QueryContext();
		queryContext.SpSiteId = spSearchContext.SiteId;
		queryContext.SpWebId = spSearchContext.WebId;
		QueryContext queryContext2 = queryContext;
		queryConfiguration.QueryContext = queryContext2;
		IEnumerable<string> queryParameters = searchServiceApplicationProxy.QueryParameterCache.GetQueryParameters(spSearchContext.SiteSubscriptionId, SearchObjectOwner.LocalSPFarmId, spSearchContext.SiteId, spSearchContext.WebId);
		SearchTokenExpansionContext val = new SearchTokenExpansionContext(Guid.Empty, 0, spSearchContext.WebUrl, Guid.Empty, Guid.Empty, Guid.Empty, -1);
		try
		{
			Dictionary<string, object> tokenValues = SearchTokenExpansion.GetTokenValues(queryParameters, val);
			try
			{
				ULS.SendTraceTag(35780119u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::GetQueryConfigurationInternal - Trying to remove secure store data from properties");
				RemoveSecureStoreDataFromProperties(tokenValues);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35780120u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::GetQueryConfigurationInternal - Caught exception while trying to remove secure store data from properties: {0}", ex.Message);
			}
			queryConfiguration.QueryParameters = new ExpandedQueryParameters
			{
				Properties = tokenValues
			};
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		queryConfiguration.SearchEndpoints = new SearchEndpoints();
		queryConfiguration.SearchEndpoints.QueryEndpoint = searchServiceApplicationProxy.HttpSearchQueryEndpointUri ?? string.Empty;
		queryConfiguration.SearchEndpoints.AdminEndpoint = searchServiceApplicationProxy.HttpSearchAdminEndpointUri ?? string.Empty;
		queryConfiguration.SearchEndpoints.AfdEndpoint = searchServiceApplicationProxy.HttpAfdEndpointUri ?? string.Empty;
		queryConfiguration.SearchEndpoints.Geolocation = string.Empty;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSGetSearchEndpointsFromTenantStore))
		{
			try
			{
				DatacenterInfoProvider datacenterInfoProvider = new DatacenterInfoProvider(Microsoft.Office.Server.Search.Query.Http.Constants.RedirectionInfo.RequestType.Query);
				DatacenterInfoProvider datacenterInfoProvider2 = new DatacenterInfoProvider(Microsoft.Office.Server.Search.Query.Http.Constants.RedirectionInfo.RequestType.Admin, datacenterInfoProvider.GetDatacenterEnvironment());
				ITenantSettings tenantSettings = new TenantStoreSettings();
				IDictionary<string, string> dictionary = tenantSettings.GetDictionary(spSearchContext.SiteSubscriptionId, "SearchFarmLabel");
				string property = tenantSettings.GetProperty(spSearchContext.SiteSubscriptionId, "");
				ULS.SendTraceTag(36988042u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Value for InstanceId property in TenantStore is [{0}].", property);
				if (!string.IsNullOrEmpty(property))
				{
					Guid guid = new Guid(property);
					if (dictionary.TryGetValue(guid.ToString(), out var value))
					{
						ULS.SendTraceTag(36988043u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Found SearchFarmLabel [{0}] for instanceId [{1}].", value, guid);
						queryConfiguration.SearchEndpoints.QueryEndpoint = datacenterInfoProvider.GetEndpointFqdn(value);
						queryConfiguration.SearchEndpoints.AdminEndpoint = datacenterInfoProvider2.GetEndpointFqdn(value);
					}
					else
					{
						ULS.SendTraceTag(36988044u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "No SearchFarmLabel found for instanceId {0}.", guid);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36988045u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to update endpoints using TenantStore dictionary. Exception: {0}.", ex2.ToString());
			}
		}
		queryConfiguration.QueryRoutingInfo = new QueryRoutingInfo();
		queryConfiguration.QueryRoutingInfo.SearchEndpoints = new List<SearchEndpoints>();
		IList<SearchEndpoints> searchEndpoints = queryConfiguration.QueryRoutingInfo.SearchEndpoints;
		if (callLocalSearchFarmsOnly || !spSearchContext.HasMultipleInstances)
		{
			SearchEndpoints searchEndpoints2 = new SearchEndpoints();
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSGetSearchEndpointsFromTenantStore))
			{
				searchEndpoints2.QueryEndpoint = queryConfiguration.SearchEndpoints.QueryEndpoint ?? string.Empty;
				searchEndpoints2.AdminEndpoint = queryConfiguration.SearchEndpoints.AdminEndpoint ?? string.Empty;
			}
			else
			{
				searchEndpoints2.QueryEndpoint = searchServiceApplicationProxy.HttpSearchQueryEndpointUri ?? string.Empty;
				searchEndpoints2.AdminEndpoint = searchServiceApplicationProxy.HttpSearchAdminEndpointUri ?? string.Empty;
			}
			searchEndpoints2.AfdEndpoint = searchServiceApplicationProxy.HttpAfdEndpointUri ?? string.Empty;
			searchEndpoints2.Geolocation = string.Empty;
			searchEndpoints2.QueryContext = new QueryContext
			{
				SpSiteId = spSearchContext.SiteId,
				SpWebId = spSearchContext.WebId
			};
			searchEndpoints2.QueryContext.PortalUrl = GetPortalUrl(spSearchContext.WebUrl);
			searchEndpoints.Add(searchEndpoints2);
		}
		return queryConfiguration;
	}

	private static Uri GetPortalUrl(string uriString, UriKind uriKind = UriKind.Absolute)
	{
		if (Uri.TryCreate(uriString, uriKind, out var result))
		{
			return result;
		}
		return null;
	}

	internal static void RemoveSecureStoreDataFromProperties(Dictionary<string, object> propertyBag)
	{
		try
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, object> item in propertyBag)
			{
				if (item.Key.StartsWith(CertificateParameterPrefix))
				{
					list.Add(item.Key);
				}
			}
			foreach (string item2 in list)
			{
				propertyBag.Remove(item2);
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	private static bool GetLocalPopularQueries(SearchServiceApplicationProxy searchProxy, SearchObjectOwner webOwner, Source source, List<PopularQuery> popularQueries)
	{
		popularQueries.Clear();
		DateTime timeStamp = DateTime.MinValue;
		int num = 10000;
		int num2 = 0;
		while (true)
		{
			PopularQueriesExportResults popularQueries2 = searchProxy.GetPopularQueries(num2, num, webOwner, source.GetSourceRecord(), timeStamp);
			if (popularQueries2 == null)
			{
				return false;
			}
			foreach (PopularQuery popularQuery in popularQueries2.PopularQueries)
			{
				popularQueries.Add(popularQuery);
			}
			if (popularQueries2.LastBucket || popularQueries2.PopularQueries.Count() == 0)
			{
				break;
			}
			timeStamp = popularQueries2.TimeStamp;
			num2 += num;
		}
		return true;
	}

	private ResultTableCollection ExecuteQueryTask(Query query, Guid correlationId, Guid parentCorrelationId, WindowsIdentity windowsIdentity, SearchExecutorLogEvent evt)
	{
		WindowsImpersonationContext windowsImpersonationContext = null;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		ULS.CorrelationCloseExistingAndStartNew(correlationId);
		ULS.SendTraceTag(6157898u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::ExecuteQueryTask - Starting query task for parent correlation id {0}", parentCorrelationId.ToString());
		try
		{
			if (!Thread.CurrentPrincipal.Identity.IsAuthenticated)
			{
				if (windowsIdentity != null)
				{
					windowsImpersonationContext = windowsIdentity.Impersonate();
				}
				else
				{
					ULS.SendTraceTag(2426443u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::ExecuteQueryTask - System.Threading.Thread.CurrentPrincipal.Identity.IsAuthenticated is false and windowsIdentity received is null. Current windows identity is <name>{0}</name>", (WindowsIdentity.GetCurrent() == null) ? string.Empty : WindowsIdentity.GetCurrent().Name);
				}
			}
			LogIdentity("SearchExecutor.ExecuteQueryTask");
			return ExecuteQueryInternal(query, evt);
		}
		finally
		{
			if (windowsImpersonationContext != null)
			{
				windowsImpersonationContext.Undo();
				windowsImpersonationContext = null;
			}
			ULS.CorrelationEnd();
			stopwatch.Stop();
			ULS.SendTraceTag(6157899u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchExecutor::ExecuteQueryTask - Completed query task with correlation id: {0}, task time: {1} ms", correlationId.ToString(), stopwatch.ElapsedMilliseconds);
		}
	}

	private static void LogIdentity(string location)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(2426444u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.VerboseEx, "In {0}, CurrentPrincipal = {1}, WindowsIdentity.GetCurrent = <name>{2}</name>, ExecutionContext.IsFlowSuppressed() = {3}, SecurityContext.IsFlowSuppressed() = {4}, SecurityContext.IsWindowsIdentityFlowSuppressed() = {5}", location, Thread.CurrentPrincipal.Identity.Name, WindowsIdentity.GetCurrent().Name, ExecutionContext.IsFlowSuppressed(), SecurityContext.IsFlowSuppressed(), SecurityContext.IsWindowsIdentityFlowSuppressed());
		}
	}
}
