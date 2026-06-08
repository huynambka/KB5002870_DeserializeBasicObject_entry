using System;
using System.Collections.Specialized;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal abstract class QueryPipelineProducerBase<TOperator> : TransformationBasedProducer<TOperator> where TOperator : OperatorBase, ITransformationBasedOperator
{
	private Guid _SearchServiceApplicationId;

	internal ILogWriter Logger { get; private set; }

	internal IQueryPipelineService QueryPipelineService { get; private set; }

	internal Guid SearchServiceApplicationId
	{
		get
		{
			return _SearchServiceApplicationId;
		}
		set
		{
			_SearchServiceApplicationId = value;
		}
	}

	internal SearchServiceApplication SearchServiceApplication
	{
		get
		{
			if (!_SearchServiceApplicationId.Equals(Guid.Empty))
			{
				return SearchServiceApplication.GetApplication(SearchServiceApplicationId);
			}
			return null;
		}
	}

	protected QueryPipelineProducerBase(IQueryPipelineService service)
	{
		QueryPipelineService = service;
		Logger = Logs.Get(((object)this).GetType().FullName);
	}

	protected static T GetPropertyValue<T>(IReadOnlyPropertyCollection intentQueryProperties, IReadOnlyPropertyCollection substrateQueryProperties, string propertyName, T defaultValue)
	{
		T result = defaultValue;
		object obj = null;
		if ((intentQueryProperties == null || !intentQueryProperties.TryGetValue(propertyName, ref obj)) && substrateQueryProperties != null)
		{
			substrateQueryProperties.TryGetValue(propertyName, ref obj);
		}
		if (obj != null)
		{
			result = (T)obj;
		}
		return result;
	}

	protected static bool IsNextPageQuery(IReadOnlyPropertyCollection queryProperties)
	{
		int num = 1;
		if (queryProperties.ContainsKey("StartRow"))
		{
			num = (int)queryProperties["StartRow"];
		}
		return num > 1;
	}

	protected static bool IsRefinementQuery(IReadOnlyPropertyCollection queryProperties)
	{
		StringCollection stringCollection = null;
		if (queryProperties.ContainsKey("RefinementFilters"))
		{
			stringCollection = (StringCollection)queryProperties["RefinementFilters"];
		}
		if (stringCollection != null)
		{
			return stringCollection.Count > 0;
		}
		return false;
	}

	protected static bool IsMoreLinkQuery(IReadOnlyPropertyCollection queryProperties)
	{
		bool result = false;
		if (queryProperties.ContainsKey("MoreLink"))
		{
			result = (bool)queryProperties["MoreLink"];
		}
		return result;
	}
}
