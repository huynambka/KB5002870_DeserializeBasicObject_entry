using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal static class QueryPipelineErrorHandler
{
	internal class SystemExceptionDefinition
	{
		public Func<string, Exception> Builder { get; set; }

		public Func<Exception, string> StringGetter { get; set; }

		public SystemExceptionDefinition(Func<string, Exception> builder, Func<Exception, string> stringGetter)
		{
			Builder = builder;
			StringGetter = stringGetter;
		}
	}

	internal static readonly List<Type> KnownSearchExceptionTypes = new List<Type>
	{
		typeof(SearchObjectDatabaseException),
		typeof(SearchObjectDependencyException),
		typeof(SearchObjectDuplicateNameException),
		typeof(SearchObjectConcurrencyException),
		typeof(SearchObjectNullFieldException),
		typeof(SearchObjectInvalidDefaultSource),
		typeof(SearchObjectReadOnlyDatabaseException),
		typeof(MaximumQueryRulesExceededException),
		typeof(MaximumBestBetsExceededException),
		typeof(MaximumUserSegmentsExceededException)
	};

	private static readonly Dictionary<int, Exception> SqlBuiltInErrors = new Dictionary<int, Exception>
	{
		{
			515,
			new SearchObjectNullFieldException()
		},
		{
			2627,
			new SearchObjectDuplicateNameException()
		},
		{
			3906,
			new SearchObjectReadOnlyDatabaseException()
		}
	};

	private static readonly Dictionary<string, Exception> SqlCustomErrors = new Dictionary<string, Exception>
	{
		{
			"",
			new SearchObjectDatabaseException()
		},
		{
			"Search.ForeignKeyViolation",
			new SearchObjectDependencyException()
		},
		{
			"Search.DuplicateName",
			new SearchObjectDuplicateNameException()
		},
		{
			"Search.ConcurrencyConflict",
			new SearchObjectConcurrencyException()
		},
		{
			"Search.InvalidOwner",
			new InvalidOperationException()
		},
		{
			"Search.InvalidDefaultSource",
			new SearchObjectInvalidDefaultSource()
		},
		{
			"Search.MaxQueryRuleCountForTenantReached",
			new MaximumQueryRulesExceededException()
		},
		{
			"Search.MaxPromotedResultsCountForTenantReached",
			new MaximumBestBetsExceededException()
		},
		{
			"Search.MaxUserSegmentsCountForTenantReached",
			new MaximumUserSegmentsExceededException()
		}
	};

	private static readonly Dictionary<int, SearchObjectException> SqlCustomErrorCodes = new Dictionary<int, SearchObjectException> { 
	{
		55001,
		new SearchObjectConcurrencyException(LocStringId.SearchObjectConcurrencyException)
	} };

	private static readonly List<SystemExceptionDefinition> KnownSystemExceptionList = new List<SystemExceptionDefinition>
	{
		new SystemExceptionDefinition((string s) => new UnauthorizedAccessException(), (Exception ex) => (string)null),
		new SystemExceptionDefinition((string s) => new InvalidOperationException(), (Exception ex) => (string)null),
		new SystemExceptionDefinition((string s) => new NotSupportedException(), (Exception ex) => (string)null),
		new SystemExceptionDefinition((string s) => new ArgumentNullException(null, s), (Exception ex) => (ex as ArgumentNullException).ParamName),
		new SystemExceptionDefinition((string s) => new ArgumentOutOfRangeException(null, s), (Exception ex) => (ex as ArgumentOutOfRangeException).ParamName)
	};

	internal static readonly Exception DefaultSqlException = SqlCustomErrors[""];

	internal static readonly Dictionary<string, SystemExceptionDefinition> KnownSystemExceptionsByTypeString = KnownSystemExceptionList.ToDictionary((SystemExceptionDefinition exSpec) => exSpec.Builder(null).GetType().ToString(), (SystemExceptionDefinition exSpec) => exSpec);

	internal static readonly List<Type> KnownQueryPipelineException = KnownSearchExceptionTypes.Concat(KnownSystemExceptionList.Select((SystemExceptionDefinition exSpec) => exSpec.Builder(null).GetType())).ToList();

	internal static Exception TranslateSqlException(SqlException ex)
	{
		Exception ex2 = DefaultSqlException;
		IEnumerable<KeyValuePair<int, string>> enumerable = ExtractErrorsFromSqlException(ex);
		foreach (KeyValuePair<int, string> item in enumerable)
		{
			if (SqlBuiltInErrors.ContainsKey(item.Key))
			{
				ex2 = SqlBuiltInErrors[item.Key];
				break;
			}
			if (SqlCustomErrors.ContainsKey(item.Value))
			{
				ex2 = SqlCustomErrors[item.Value];
				break;
			}
		}
		ULS.SendTraceTag(922525u, ULSCat.msoulscat_SEARCH_Admin, (ex2 == DefaultSqlException) ? ULSTraceLevel.High : ULSTraceLevel.Medium, "QueryPipelineDatabase:HandleSqlException - Exception: {0}. Sql Error Codes: {1}", ex.ToString(), string.Join(", ", enumerable.Select((KeyValuePair<int, string> error) => "{" + error.Key + ", " + error.Value + "}").ToArray()));
		throw ex2;
	}

	internal static void TranslateSqlErrorCodeToException(int errorCode, string operation)
	{
		Exception ex = DefaultSqlException;
		if (SqlBuiltInErrors.ContainsKey(errorCode))
		{
			ex = SqlBuiltInErrors[errorCode];
		}
		else if (SqlCustomErrorCodes.ContainsKey(errorCode))
		{
			ex = SqlCustomErrorCodes[errorCode];
		}
		ULS.SendTraceTag(922526u, ULSCat.msoulscat_SEARCH_Admin, (ex == DefaultSqlException) ? ULSTraceLevel.High : ULSTraceLevel.Medium, "QueryPipelineDatabase:TranslateSqlErrorCodeToException - Sql Error Code: {0} in method: {1}", errorCode, operation);
		throw ex;
	}

	private static IEnumerable<KeyValuePair<int, string>> ExtractErrorsFromSqlException(SqlException ex)
	{
		int mainCode = ex.Number;
		yield return new KeyValuePair<int, string>(ex.Number, ex.Message);
		foreach (SqlError error in ex.Errors)
		{
			if (mainCode != error.Number)
			{
				yield return new KeyValuePair<int, string>(error.Number, error.Message);
			}
		}
	}

	internal static void HandleKnownQueryPipelineExceptionsInSsa(Exception ex, string operationName)
	{
		ULS.SendTraceTag(922527u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplication::{0}--Error occured: {1}", operationName, ex.ToString());
		Type type = ex.GetType();
		if (KnownQueryPipelineException.Contains(type))
		{
			throw new FaultException<QueryPipelineFault>(new QueryPipelineFault(ex), new FaultReason(new FaultReasonText(ex.Message, CultureInfo.CurrentUICulture)));
		}
	}

	internal static void HandleQueryPipelineFaultInSsaProxy(FaultException<QueryPipelineFault> ex, string operationName)
	{
		ULS.SendTraceTag(922528u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchServiceApplicationProxy::{0}--Error occured: {1}", operationName, ex.Detail.SearchException.ToString());
		if (ex.Detail.SearchException != null)
		{
			throw ex.Detail.SearchException;
		}
		if (KnownSystemExceptionsByTypeString.ContainsKey(ex.Detail.SystemExceptionType))
		{
			throw KnownSystemExceptionsByTypeString[ex.Detail.SystemExceptionType].Builder(ex.Detail.SystemExceptionInterestingString);
		}
	}
}
