using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[DataContract]
[KnownType("GetKnownSearchExceptions")]
internal class QueryPipelineFault
{
	[DataMember]
	public string SystemExceptionInterestingString;

	[DataMember]
	public SearchObjectException SearchException { get; set; }

	[DataMember]
	public string SystemExceptionType { get; set; }

	private QueryPipelineFault()
	{
	}

	public QueryPipelineFault(Exception ex)
	{
		if (ex is SearchObjectException searchException)
		{
			SearchException = searchException;
			return;
		}
		SystemExceptionType = ex.GetType().ToString();
		SystemExceptionInterestingString = QueryPipelineErrorHandler.KnownSystemExceptionsByTypeString[SystemExceptionType].StringGetter(ex);
	}

	private static IEnumerable<Type> GetKnownSearchExceptions()
	{
		return QueryPipelineErrorHandler.KnownSearchExceptionTypes;
	}
}
