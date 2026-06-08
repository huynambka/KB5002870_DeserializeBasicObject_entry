using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.SearchCore.Indexes.FastServerIndex;
using Microsoft.Ceres.SearchCore.Search.QueryService;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class InputDataResolver : DataContractResolver
{
	private const string NameSpaceOfArrays = "http://schemas.microsoft.com/2003/10/Serialization/Arrays";

	private const string NameSpaceOfMarsLookupService = "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent";

	private const string TypeNameOfArrayOfstring = "ArrayOfstring";

	private const string TypeNameOfArrayOfByteArray = "ArrayOfByteArray";

	private const string TypeNameOfArrayOfException = "ArrayOfException";

	private const string TypeNameOfListOfIndexNodeQueryRequest = "ListOfIndexNodeQueryRequest";

	private const string TypeNameOfListOfExecuteQueryRequest = "ListOfExecuteQueryRequest";

	private const string TypeNameOfExecuteQueryRequest = "ExecuteQueryRequest";

	private const string TypeNameOfIndexSystemQueryResult = "IndexSystemQueryResult";

	private const string TypeNameOfRefinementResult = "RefinementResult";

	private const string TypeNameOfRefinerEntry = "RefinerEntry";

	private const string TypeNameOfEvaluationException = "EvaluationException";

	private const string TypeNameOfDictionaryFrequencyRequest = "DictionaryFrequencyRequest";

	private const string TypeNameOfDictionaryFrequencyResult = "DictionaryFrequencyResult";

	private const string TypeNameOfTermStatisticsRequest = "TermStatisticsRequest";

	private const string TypeNameOfIndexSystemTermStatisticsResult = "IndexSystemTermStatisticsResult";

	private const string TypeNameOfExecuteGraphQueryRequest = "ExecuteGraphQueryRequest";

	private const string TypeNameOfExecuteGraphQueryResult = "ExecuteGraphQueryResult";

	private const string TypeNameOfExecuteDescribeResultsRequest = "ExecuteDescribeResultsRequest";

	private const string TypeNameOfExecuteDescribeResultsResult = "ExecuteDescribeResultsResult";

	private const string TypeNameOfExecuteWarmupQueryRequest = "ExecuteWarmupQueryRequest";

	private const string TypeNameOfDictionaryOfStringStringKeyValue = "DictionaryOfStringStringKeyValue";

	private const string TypeNameOfArgumentException = "ArgumentException";

	private const string TypeNameOfTimeoutException = "TimeoutException";

	private const string TypeNameOfApplicationSpecificEvaluationException = "ApplicationSpecificEvaluationException";

	private const string TypeNameOfIndexLookupFailureOnSimpleModeException = "IndexLookupFailureOnSimpleModeException";

	private const string TypeNameOfPermanentFailureException = "PermanentFailureException";

	private const string TypeNameOfCannotPlanQueryException = "CannotPlanQueryExceptoin";

	private const string TypeNameOfIndexNodeQueryServiceQueueFullException = "IndexNodeQueryServiceQueueFullException";

	private const string TypeNameOfAggregateException = "AggregateException";

	private const string TypeNameOfException = "Exception";

	private static string componentName;

	private static readonly XmlDictionary TypeNameAndNamespaceCache;

	static InputDataResolver()
	{
		componentName = typeof(InputDataResolver).FullName;
		TypeNameAndNamespaceCache = new XmlDictionary();
		TypeNameAndNamespaceCache.Add("ArrayOfstring");
		TypeNameAndNamespaceCache.Add("ArrayOfByteArray");
		TypeNameAndNamespaceCache.Add("ArrayOfException");
		TypeNameAndNamespaceCache.Add("ListOfIndexNodeQueryRequest");
		TypeNameAndNamespaceCache.Add("ListOfExecuteQueryRequest");
		TypeNameAndNamespaceCache.Add("ExecuteQueryRequest");
		TypeNameAndNamespaceCache.Add("IndexSystemQueryResult");
		TypeNameAndNamespaceCache.Add("RefinementResult");
		TypeNameAndNamespaceCache.Add("RefinerEntry");
		TypeNameAndNamespaceCache.Add("EvaluationException");
		TypeNameAndNamespaceCache.Add("DictionaryOfStringStringKeyValue");
		TypeNameAndNamespaceCache.Add("DictionaryFrequencyRequest");
		TypeNameAndNamespaceCache.Add("DictionaryFrequencyResult");
		TypeNameAndNamespaceCache.Add("TermStatisticsRequest");
		TypeNameAndNamespaceCache.Add("IndexSystemTermStatisticsResult");
		TypeNameAndNamespaceCache.Add("ExecuteGraphQueryRequest");
		TypeNameAndNamespaceCache.Add("ExecuteGraphQueryResult");
		TypeNameAndNamespaceCache.Add("ExecuteDescribeResultsRequest");
		TypeNameAndNamespaceCache.Add("ExecuteDescribeResultsResult");
		TypeNameAndNamespaceCache.Add("ExecuteWarmupQueryRequest");
		TypeNameAndNamespaceCache.Add("ArgumentException");
		TypeNameAndNamespaceCache.Add("TimeoutException");
		TypeNameAndNamespaceCache.Add("ApplicationSpecificEvaluationException");
		TypeNameAndNamespaceCache.Add("IndexLookupFailureOnSimpleModeException");
		TypeNameAndNamespaceCache.Add("PermanentFailureException");
		TypeNameAndNamespaceCache.Add("CannotPlanQueryExceptoin");
		TypeNameAndNamespaceCache.Add("IndexNodeQueryServiceQueueFullException");
		TypeNameAndNamespaceCache.Add("AggregateException");
		TypeNameAndNamespaceCache.Add("Exception");
		TypeNameAndNamespaceCache.Add("http://schemas.microsoft.com/2003/10/Serialization/Arrays");
		TypeNameAndNamespaceCache.Add("http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent");
	}

	public override bool TryResolveType(Type dataContractType, Type declaredType, DataContractResolver knownTypeResolver, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace)
	{
		bool flag = ((!(dataContractType == typeof(List<string>)) && !(dataContractType == typeof(string[]))) ? ((!(dataContractType == typeof(List<byte[]>)) && !(dataContractType == typeof(byte[][]))) ? ((dataContractType == typeof(Exception[])) ? GetTypeAndNamespaceDictionaryStringsFromCache("ArrayOfException", "http://schemas.microsoft.com/2003/10/Serialization/Arrays", out typeName, out typeNamespace) : ((dataContractType == typeof(List<IIndexNodeQueryRequest>)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ListOfIndexNodeQueryRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ExecuteQueryRequest<ExecuteQueryParameters>)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ExecuteQueryRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(List<ExecuteQueryRequest<ExecuteQueryParameters>>) || dataContractType == typeof(ExecuteQueryRequest<ExecuteQueryParameters>[])) ? GetTypeAndNamespaceDictionaryStringsFromCache("ListOfExecuteQueryRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(IndexSystemQueryResult)) ? GetTypeAndNamespaceDictionaryStringsFromCache("IndexSystemQueryResult", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(RefinerResult)) ? GetTypeAndNamespaceDictionaryStringsFromCache("RefinementResult", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(RefinerEntry)) ? GetTypeAndNamespaceDictionaryStringsFromCache("RefinerEntry", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(EvaluationException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("EvaluationException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(DictionaryFrequencyRequest)) ? GetTypeAndNamespaceDictionaryStringsFromCache("DictionaryFrequencyRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(DictionaryFrequencyResult)) ? GetTypeAndNamespaceDictionaryStringsFromCache("DictionaryFrequencyResult", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(TermStatisticsRequest)) ? GetTypeAndNamespaceDictionaryStringsFromCache("TermStatisticsRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(IndexSystemTermStatisticsResult)) ? GetTypeAndNamespaceDictionaryStringsFromCache("IndexSystemTermStatisticsResult", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ExecuteQueryRequest<ExecuteIndexSystemGraphQueryParameters>)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ExecuteGraphQueryRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ExecuteGraphQueryResult)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ExecuteGraphQueryResult", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ExecuteQueryRequest<ExecuteIndexSystemDescribeResultsParameters>)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ExecuteDescribeResultsRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(IndexSystemDocSumResult)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ExecuteDescribeResultsResult", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ExecuteQueryRequest<ExecuteWarmupQueryParameters>)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ExecuteWarmupQueryRequest", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(Dictionary<string, string>)) ? GetTypeAndNamespaceDictionaryStringsFromCache("DictionaryOfStringStringKeyValue", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ArgumentException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ArgumentException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(TimeoutException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("TimeoutException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(ApplicationSpecificEvaluationException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("ApplicationSpecificEvaluationException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(IndexLookupFailureOnSimpleModeException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("IndexLookupFailureOnSimpleModeException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(PermanentFailureException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("PermanentFailureException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(CannotPlanQueryException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("CannotPlanQueryExceptoin", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((dataContractType == typeof(IndexNodeQueryServiceQueueFullException)) ? GetTypeAndNamespaceDictionaryStringsFromCache("IndexNodeQueryServiceQueueFullException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace) : ((!(dataContractType == typeof(AggregateException))) ? knownTypeResolver.TryResolveType(dataContractType, declaredType, null, out typeName, out typeNamespace) : GetTypeAndNamespaceDictionaryStringsFromCache("AggregateException", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace))))))))))))))))))))))))))) : GetTypeAndNamespaceDictionaryStringsFromCache("ArrayOfByteArray", "http://schemas.microsoft.com/2003/10/Serialization/Arrays", out typeName, out typeNamespace)) : GetTypeAndNamespaceDictionaryStringsFromCache("ArrayOfstring", "http://schemas.microsoft.com/2003/10/Serialization/Arrays", out typeName, out typeNamespace));
		if (!flag)
		{
			if (typeof(Exception).IsAssignableFrom(dataContractType))
			{
				flag = GetTypeAndNamespaceDictionaryStringsFromCache("Exception", "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent", out typeName, out typeNamespace);
			}
			else
			{
				ULS.SendTraceTag(8746204u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, string.Concat(componentName, " : InputDataResolver.TryResolveType: ", dataContractType, " FAILED"));
			}
		}
		return flag;
	}

	private static bool GetTypeAndNamespaceDictionaryStringsFromCache(string typeName, string typeNamespace, out XmlDictionaryString typeNameDictionaryString, out XmlDictionaryString typeNamespaceDictionaryString)
	{
		bool flag = TypeNameAndNamespaceCache.TryLookup(typeName, out typeNameDictionaryString);
		bool result = TypeNameAndNamespaceCache.TryLookup(typeNamespace, out typeNamespaceDictionaryString);
		if (flag)
		{
			return result;
		}
		return false;
	}

	public override Type ResolveName(string typeName, string typeNamespace, Type declaredType, DataContractResolver knownTypeResolver)
	{
		Type type = null;
		switch (typeNamespace)
		{
		case "http://schemas.microsoft.com/2003/10/Serialization/Arrays":
			switch (typeName)
			{
			case "ArrayOfstring":
				type = typeof(List<string>);
				break;
			case "ArrayOfByteArray":
				type = typeof(List<byte[]>);
				break;
			case "ArrayOfException":
				type = typeof(Exception[]);
				break;
			}
			break;
		case "http://schemas.datacontract.org/2004/07/Microsoft.Ceres.SearchCore.Query.MarsLookupComponent":
			switch (typeName)
			{
			case "ListOfIndexNodeQueryRequest":
				type = typeof(List<IIndexNodeQueryRequest>);
				break;
			case "ExecuteQueryRequest":
				type = typeof(ExecuteQueryRequest<ExecuteQueryParameters>);
				break;
			case "ListOfExecuteQueryRequest":
				type = typeof(List<ExecuteQueryRequest<ExecuteQueryParameters>>);
				break;
			case "IndexSystemQueryResult":
				type = typeof(IndexSystemQueryResult);
				break;
			case "RefinementResult":
				type = typeof(RefinerResult);
				break;
			case "RefinerEntry":
				type = typeof(RefinerEntry);
				break;
			case "EvaluationException":
				type = typeof(EvaluationException);
				break;
			case "DictionaryFrequencyRequest":
				type = typeof(DictionaryFrequencyRequest);
				break;
			case "DictionaryFrequencyResult":
				type = typeof(DictionaryFrequencyResult);
				break;
			case "TermStatisticsRequest":
				type = typeof(TermStatisticsRequest);
				break;
			case "IndexSystemTermStatisticsResult":
				type = typeof(IndexSystemTermStatisticsResult);
				break;
			case "ExecuteGraphQueryRequest":
				type = typeof(ExecuteQueryRequest<ExecuteIndexSystemGraphQueryParameters>);
				break;
			case "ExecuteGraphQueryResult":
				type = typeof(ExecuteGraphQueryResult);
				break;
			case "ExecuteDescribeResultsRequest":
				type = typeof(ExecuteQueryRequest<ExecuteIndexSystemDescribeResultsParameters>);
				break;
			case "ExecuteDescribeResultsResult":
				type = typeof(IndexSystemDocSumResult);
				break;
			case "ExecuteWarmupQueryRequest":
				type = typeof(ExecuteQueryRequest<ExecuteWarmupQueryParameters>);
				break;
			case "DictionaryOfStringStringKeyValue":
				type = typeof(Dictionary<string, string>);
				break;
			case "ArgumentException":
				type = typeof(ArgumentException);
				break;
			case "TimeoutException":
				type = typeof(TimeoutException);
				break;
			case "ApplicationSpecificEvaluationException":
				type = typeof(ApplicationSpecificEvaluationException);
				break;
			case "IndexLookupFailureOnSimpleModeException":
				type = typeof(IndexLookupFailureOnSimpleModeException);
				break;
			case "PermanentFailureException":
				type = typeof(PermanentFailureException);
				break;
			case "CannotPlanQueryExceptoin":
				type = typeof(CannotPlanQueryException);
				break;
			case "IndexNodeQueryServiceQueueFullException":
				type = typeof(IndexNodeQueryServiceQueueFullException);
				break;
			case "AggregateException":
				type = typeof(AggregateException);
				break;
			case "Exception":
				type = typeof(Exception);
				break;
			}
			break;
		default:
			type = knownTypeResolver.ResolveName(typeName, typeNamespace, declaredType, knownTypeResolver);
			break;
		}
		if (type == null)
		{
			ULS.SendTraceTag(8746205u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : InputDataResolver.ResolveName, typeName: " + typeName + " typeNamespace: " + typeNamespace + " FAILED");
		}
		return type;
	}
}
