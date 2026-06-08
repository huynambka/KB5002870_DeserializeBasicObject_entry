using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

internal class ExpertiseLookupService
{
	internal IEvaluationService EvaluationService { get; private set; }

	internal IOperatorDecorator Decorator { get; private set; }

	internal IQueryPipelineService QueryPipelineService { get; private set; }

	public ExpertiseLookupService(IEvaluationService evaluationService, IOperatorDecorator decorator, IQueryPipelineService queryPipelineService)
	{
		EvaluationService = evaluationService;
		Decorator = decorator;
		QueryPipelineService = queryPipelineService;
	}

	public bool ExecuteQuery(TreeNode inputQueryTreeNode, IList<string> selectProperties, int rowCount, Guid tenantId, Guid searchApplicationId, string rankingModelId, Guid correlationId, IList<string> refinementFilters, ref QueryWord generatedQueryWord, out string errMessage)
	{
		bool flag = true;
		errMessage = null;
		if (inputQueryTreeNode == null || selectProperties == null || selectProperties.Count == 0 || rowCount < 0 || searchApplicationId == Guid.Empty || generatedQueryWord == null)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "Expertise lookup service cannot process input query:{0} on TenantId:{1} for ServiceApplicationId:{2}. One or more input parameters are invalid.", new object[3]
			{
				(generatedQueryWord == null) ? "null" : generatedQueryWord.QueryString,
				tenantId,
				searchApplicationId
			});
			return false;
		}
		ExpertiseFeedBackQueryBuilder expertiseFeedBackQueryBuilder = new ExpertiseFeedBackQueryBuilder(EvaluationService, Decorator, QueryPipelineService, inputQueryTreeNode, selectProperties, generatedQueryWord, rowCount, tenantId, searchApplicationId, rankingModelId, correlationId, refinementFilters);
		string statusMessage = null;
		flag = expertiseFeedBackQueryBuilder.ExecuteExpertiseQuery(out statusMessage);
		if (!flag)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "Expertise lookup service failed to process input records for query:{0} on TenantId:{1} for ServiceApplicationId:{2}. ErrorMessage: {3}", generatedQueryWord.QueryString, tenantId, searchApplicationId, statusMessage);
		}
		return flag;
	}
}
