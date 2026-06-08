using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class ExecutionPlanAssembler
{
	internal enum JoinType
	{
		NonOptimized,
		SemiJoin,
		IntersectionJoin
	}

	internal static ExecutionPlan CreateExecutionPlan(IMSysAso msysaso, MetaDataCache metaDataCache, QueryObject queryObject)
	{
		PlanCompilationContext planCompilationContext = new PlanCompilationContext(msysaso, metaDataCache, queryObject.Parameters.Count);
		RegisterQueryParametersWithPlan(planCompilationContext, queryObject);
		BaseOperator baseOperator = CompileProjectOperator(planCompilationContext, queryObject, null);
		baseOperator.PushRequestedFieldsToSource(metaDataCache, planCompilationContext.ExpectedParameters, null);
		baseOperator.PerformStaticOptimizations(planCompilationContext);
		baseOperator = baseOperator.PushRestrictionsToSource(new LinkedList<AbstractSyntaxTreeNode>());
		baseOperator.OptimizeJoinOrders();
		baseOperator.InvalidateFieldBindings();
		IDictionary<string, string> dependentSupportingFieldMap = BuildDependentToSupportingFieldMapFromQueryObject(queryObject);
		return new ExecutionPlan(queryObject.Name, baseOperator, planCompilationContext.ExpectedParameters.Values, dependentSupportingFieldMap);
	}

	internal static ExecutionPlan CreateDirectTableQuery(IObjectMetaData metaData, MetaDataCache metaDataCache)
	{
		FetchOperator childOperator = new FetchOperator(metaData.Name, metaData.Name, metaData.ObjectGuid);
		ProjectOperator projectOperator = new ProjectOperator(null, metaData.Fields.Count);
		foreach (SchemaField field in metaData.Fields)
		{
			projectOperator.AddOutput(QueryUtilities.QualifyField(metaData.Name, field.DisplayName), field.DisplayName, hidden: false, isExplicitlyAliased: false);
		}
		projectOperator.ChildOperator = childOperator;
		projectOperator.PushRequestedFieldsToSource(metaDataCache, new Dictionary<string, QueryObjectParameter>(), null);
		return new ExecutionPlan(metaData.Name, projectOperator, null, null);
	}

	internal static ExecutionPlan CreateRestrictedProjectedPlan(ExecutionPlan executionPlan, MetaDataCache metaDataCache, ICollection<string> fields, string restriction)
	{
		BaseOperator baseOperator = executionPlan.HeadOperator;
		ExecutionPlanReferenceResolver executionPlanReferenceResolver = new ExecutionPlanReferenceResolver(executionPlan);
		bool flag = false;
		if (!string.IsNullOrEmpty(restriction))
		{
			RestrictOperator restrictOperator = new RestrictOperator();
			QueryExpression queryExpression = new QueryExpression(restriction);
			AbstractSyntaxTreeNode astExpression = queryExpression.AstExpression;
			QueryUtilities.ResolveAstReferences(executionPlanReferenceResolver, astExpression);
			restrictOperator.SetAdHocExpression(astExpression);
			restrictOperator.ChildOperator = baseOperator;
			baseOperator = restrictOperator;
			flag = true;
		}
		if (fields != null)
		{
			ProjectOperator projectOperator = new ProjectOperator(null, fields.Count);
			foreach (SchemaField schemaField in executionPlan.SchemaFields)
			{
				if (schemaField.IsKey && !fields.Contains(schemaField.DisplayName))
				{
					fields.Add(schemaField.DisplayName);
				}
				if (schemaField.IdColumn != null && fields.Contains(schemaField.DisplayName) && !fields.Contains(schemaField.IdColumn))
				{
					fields.Add(schemaField.IdColumn);
				}
			}
			foreach (string field in fields)
			{
				string text = executionPlanReferenceResolver.ResolveSimpleFieldReference(field);
				projectOperator.AddOutput(text, text, hidden: false, isExplicitlyAliased: false);
			}
			projectOperator.ChildOperator = baseOperator;
			baseOperator = projectOperator;
			baseOperator.PushRequestedFieldsToSource(metaDataCache, executionPlan.CreateParameterLookup(), null);
		}
		IDictionary<string, string> dependentSupportingFieldMap = BuildDependentToSupportingFieldMapFromExecutionPlan(executionPlan);
		ExecutionPlan executionPlan2 = new ExecutionPlan(executionPlan.Name, baseOperator, executionPlan.ExpectedParameters, dependentSupportingFieldMap);
		if (flag || executionPlan.NeedsDynamicOptimization)
		{
			executionPlan2.SetNeedsDynamicOptimization();
		}
		return executionPlan2;
	}

	public static ExecutionPlan CreateUnrestrictedPlanForRequery(MetaDataCache metaDataCache, ExecutionPlan executionPlan, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalcColumns)
	{
		BaseOperator baseOperator = executionPlan.HeadOperator.PrepareForRequery(metaDataCache, primaryKeyName, whatIfValues, promoteCalcColumns);
		baseOperator.InvalidateFieldBindings();
		baseOperator.PushRequestedFieldsToSource(metaDataCache, CreateParameterLookup(executionPlan.ExpectedParameters), null);
		IDictionary<string, string> dependentSupportingFieldMap = BuildDependentToSupportingFieldMapFromExecutionPlan(executionPlan);
		return new ExecutionPlan(executionPlan.Name, baseOperator, executionPlan.ExpectedParameters, dependentSupportingFieldMap);
	}

	private static IDictionary<string, QueryObjectParameter> CreateParameterLookup(ICollection<QueryObjectParameter> parameters)
	{
		return parameters.ToDictionary((QueryObjectParameter param) => param.Name);
	}

	private static void RegisterQueryParametersWithPlan(PlanCompilationContext compilationContext, QueryObject queryObject)
	{
		foreach (QueryObjectParameter parameter in queryObject.Parameters)
		{
			compilationContext.ExpectedParameters.Add(parameter.Name, parameter);
		}
	}

	private static void RegisterQueryParametersWithPlan(PlanCompilationContext compilationContext, ExecutionPlan executionPlan)
	{
		foreach (QueryObjectParameter expectedParameter in executionPlan.ExpectedParameters)
		{
			if (compilationContext.ExpectedParameters.TryGetValue(expectedParameter.Name, out var value))
			{
				if (expectedParameter.Type != value.Type)
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterType);
				}
				compilationContext.ExpectedParameters.Remove(expectedParameter.Name);
			}
			compilationContext.ExpectedParameters.Add(expectedParameter.Name, expectedParameter);
		}
	}

	private static BaseOperator CompileProjectOperator(PlanCompilationContext context, QueryObject queryObject, string projectionAlias)
	{
		ProjectOperator projectOperator = new ProjectOperator(projectionAlias, queryObject.Outputs.Count);
		foreach (QueryObjectOutputBase output in queryObject.Outputs)
		{
			if (output is QueryObjectOutputDirect queryObjectOutputDirect)
			{
				projectOperator.AddOutput(queryObjectOutputDirect.SourceField.QualifiedName, output.DisplayName, output.Hidden, output.IsExplicitlyAliased);
			}
			else
			{
				projectOperator.AddOutput(output.QualifiedName, output.DisplayName, hidden: false, output.IsExplicitlyAliased);
			}
		}
		projectOperator.ChildOperator = CompileSortOperator(context, queryObject);
		return projectOperator;
	}

	private static BaseOperator CompileSortOperator(PlanCompilationContext context, QueryObject queryObject)
	{
		if (queryObject.LocalOrdering.Count == 0)
		{
			return CompileRestrictOperator(context, queryObject);
		}
		SortOperator sortOperator = new SortOperator(queryObject.LocalOrdering.Count);
		sortOperator.ChildOperator = CompileRestrictOperator(context, queryObject);
		if (queryObject.LocalOrdering.Count > 0)
		{
			foreach (QueryObjectOrder item in queryObject.LocalOrdering)
			{
				sortOperator.AddSortEntry(item.Field.QualifiedName, item.Ascending);
			}
		}
		return sortOperator;
	}

	private static BaseOperator CompileRestrictOperator(PlanCompilationContext context, QueryObject queryObject)
	{
		if (queryObject.Restriction == null)
		{
			return CompileExtendOperator(context, queryObject);
		}
		RestrictOperator restrictOperator = new RestrictOperator();
		restrictOperator.ChildOperator = CompileExtendOperator(context, queryObject);
		if (queryObject.Restriction != null)
		{
			restrictOperator.FilterExpressions = queryObject.Restriction.Select((QueryExpression expression) => expression.AstExpression);
		}
		return restrictOperator;
	}

	private static BaseOperator CompileExtendOperator(PlanCompilationContext context, QueryObject queryObject)
	{
		if (queryObject.Calculations.Count == 0)
		{
			return CompileJoinOperators(context, queryObject);
		}
		ExtendOperator extendOperator = new ExtendOperator(queryObject.Calculations.Count);
		foreach (QueryObjectCalculation calculation in queryObject.Calculations)
		{
			extendOperator.Add(calculation.QualifiedName, calculation.Expression);
		}
		extendOperator.ChildOperator = CompileJoinOperators(context, queryObject);
		return extendOperator;
	}

	private static BaseOperator CompileJoinOperators(PlanCompilationContext context, QueryObject queryObject)
	{
		if (queryObject.Joins.Count == 0)
		{
			return CompileSourceOperator(context, queryObject.Sources.Single());
		}
		JoinOrder joinOrder = JoinOrderAssembler.FindJoinOrder(queryObject);
		if (joinOrder == null)
		{
			ULS.SendTraceTag(1937272184u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "ExecutionPlanAssembler.CreateExecutionPlan: Failed to generate JoinOrder.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
		}
		HashSet<QueryObjectSource> hashSet = new HashSet<QueryObjectSource>();
		HashJoinOperator hashJoinOperator = null;
		foreach (QueryObjectJoin item in joinOrder)
		{
			BaseOperator baseOperator;
			BaseOperator baseOperator2;
			if (hashJoinOperator != null)
			{
				if (hashSet.Contains(item.Left))
				{
					baseOperator = hashJoinOperator;
					baseOperator2 = CompileSourceOperator(context, item.Right);
				}
				else
				{
					baseOperator = CompileSourceOperator(context, item.Left);
					baseOperator2 = hashJoinOperator;
				}
			}
			else
			{
				baseOperator = CompileSourceOperator(context, item.Left);
				baseOperator2 = CompileSourceOperator(context, item.Right);
			}
			QueryObjectJoin.JoinKeyPair joinKeyPair = item.KeyPairs.First();
			string qualifiedName = joinKeyPair.LeftProperty.QualifiedName;
			string qualifiedName2 = joinKeyPair.RightProperty.QualifiedName;
			switch (item.Type)
			{
			case QueryObjectJoinType.Inner:
				hashJoinOperator = new InnerJoinOperator(baseOperator, qualifiedName, baseOperator2, qualifiedName2, writeSecondSourceFirst: false);
				break;
			case QueryObjectJoinType.LeftOuter:
				hashJoinOperator = new OuterJoinOperator(baseOperator, qualifiedName, baseOperator2, qualifiedName2);
				break;
			case QueryObjectJoinType.RightOuter:
				hashJoinOperator = new OuterJoinOperator(baseOperator2, qualifiedName2, baseOperator, qualifiedName);
				break;
			}
			hashSet.Add(item.Left);
			hashSet.Add(item.Right);
		}
		return hashJoinOperator;
	}

	private static BaseOperator CompileSourceOperator(PlanCompilationContext context, QueryObjectSource source)
	{
		if (source.Type == QueryObjectSourceType.Entity)
		{
			return CompileFetchOperator(source);
		}
		ExecutionPlan executionPlan = QueryStorage.GetExecutionPlan(context.IMSysAso, source.Name);
		RegisterQueryParametersWithPlan(context, executionPlan);
		ProjectOperator projectOperator = new ProjectOperator(source.Alias, executionPlan.SchemaFields.Count);
		foreach (SchemaField schemaField in executionPlan.SchemaFields)
		{
			projectOperator.AddOutput(schemaField.DisplayName, schemaField.DisplayName, schemaField.Hidden, isExplicitlyAliased: false);
		}
		projectOperator.ChildOperator = executionPlan.HeadOperator;
		return projectOperator;
	}

	private static BaseOperator CompileFetchOperator(QueryObjectSource source)
	{
		return new FetchOperator(source.Name, source.Alias, source.ID);
	}

	private static IDictionary<string, string> BuildDependentToSupportingFieldMapFromQueryObject(QueryObject queryObject)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (QueryObjectOutputDirect directOutput in queryObject.Outputs.DirectOutputs)
		{
			if (directOutput.IdColumn != null)
			{
				dictionary.Add(directOutput.DisplayName, directOutput.IdColumn);
			}
		}
		return dictionary;
	}

	private static IDictionary<string, string> BuildDependentToSupportingFieldMapFromExecutionPlan(ExecutionPlan executionPlan)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (SchemaField schemaField in executionPlan.SchemaFields)
		{
			if (schemaField.IdColumn != null)
			{
				dictionary.Add(schemaField.DisplayName, schemaField.IdColumn);
			}
		}
		return dictionary;
	}
}
