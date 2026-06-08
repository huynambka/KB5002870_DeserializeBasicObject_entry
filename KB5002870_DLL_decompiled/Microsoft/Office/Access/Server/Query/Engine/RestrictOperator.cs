using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class RestrictOperator : BasePipeOperator, IRowRequery, IRestrictionOptimizations
{
	private ExpressionContainer m_filterExpression;

	public IEnumerable<AbstractSyntaxTreeNode> FilterExpressions
	{
		set
		{
			m_filterExpression = new ExpressionContainer();
			foreach (AbstractSyntaxTreeNode item in value)
			{
				m_filterExpression.AppendAndSeparatedExpression(item);
			}
		}
	}

	public override bool NeedsDynamicOptimizations
	{
		get
		{
			if (!m_filterExpression.HasDynamicDependencies)
			{
				return base.ChildOperator.NeedsDynamicOptimizations;
			}
			return true;
		}
	}

	public void SetAdHocExpression(AbstractSyntaxTreeNode expression)
	{
		m_filterExpression = new ExpressionContainer(expression);
		m_filterExpression.HasDynamicDependencies = true;
	}

	public override IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext)
	{
		if (ExpressionContainer.IsNullOrEmpty(m_filterExpression))
		{
			return base.ChildOperator.GetRows(executionContext, branchContext);
		}
		if (m_filterExpression.HasStaticValue)
		{
			if (QueryUtilities.CoerceValueToBool(m_filterExpression.StaticValue, treatNullAsFalse: true, throwQueryExceptionOnCalcError: true))
			{
				return base.ChildOperator.GetRows(executionContext, branchContext);
			}
			return Enumerable.Empty<object[]>();
		}
		ULS.SendTraceTag(1684240695u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Executing local restriction: {0}", m_filterExpression.Expression);
		return GetRowsCore(executionContext, branchContext);
	}

	public override void Serialize(CustomBinaryWriter writer)
	{
		SerializeCore(writer);
		writer.WriteObject(m_filterExpression);
	}

	public override void Deserialize(CustomBinaryReader reader)
	{
		DeserializeCore(reader);
		m_filterExpression = (ExpressionContainer)reader.ReadObject();
	}

	public override StaticMetrics GetStaticMetrics()
	{
		StaticMetrics staticMetrics = base.ChildOperator.GetStaticMetrics();
		if (!ExpressionContainer.IsNullOrEmpty(m_filterExpression))
		{
			staticMetrics.NonRemotableQueries = true;
		}
		return staticMetrics;
	}

	protected override FieldDescription[] BuildProvidedFields()
	{
		return base.ChildOperator.ProvidedFields;
	}

	protected override IEnumerable<string> GetRequestedFields(IDictionary<string, QueryObjectParameter> parameters)
	{
		if (ExpressionContainer.IsNullOrEmpty(m_filterExpression))
		{
			yield break;
		}
		foreach (string field in m_filterExpression.AstExpression.VariableNames.Keys)
		{
			if (!parameters.ContainsKey(field))
			{
				yield return field;
			}
		}
	}

	private IEnumerable<object[]> GetRowsCore(ExecutionContext executionContext, BranchContext branchContext)
	{
		FieldDescription[] providedFields = base.ChildOperator.ProvidedFields;
		IEnumerable<string> fieldNames = providedFields.Select((FieldDescription field) => field.Name);
		EngineAstCalcContext engineCalcContext = new EngineAstCalcContext(fieldNames, executionContext.QueryParameters, null, executionContext.WebCurrentUser);
		engineCalcContext.SetUrlFieldIndexes(BaseOperator.GetUrlFieldIndexes(providedFields));
		using TupleFilter tupleFilter = new TupleFilter(engineCalcContext, m_filterExpression, executionContext.DataAccessLayer.DataLocale.LCID, executionContext.DataAccessLayer.CollationLocale.LCID);
		using IEnumerator<object[]> enumerator = base.ChildOperator.GetRows(executionContext, branchContext).GetEnumerator();
		while (enumerator.MoveNext())
		{
			object[] childValues = (engineCalcContext.InputValues = enumerator.Current);
			if (!tupleFilter.IsTupleFiltered())
			{
				yield return childValues;
			}
		}
	}

	public override BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns)
	{
		return base.ChildOperator.PrepareForRequery(metaDataCache, primaryKeyName, whatIfValues, promoteCalculatedColumns);
	}

	public override void PerformStaticOptimizations(PlanCompilationContext compilationContext)
	{
		if (!ExpressionContainer.IsNullOrEmpty(m_filterExpression))
		{
			ULS.SendTraceTag(1731557734u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "RestrictOperator: Beginning compile-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_filterExpression));
			AbstractSyntaxTreeNode astExpression = m_filterExpression.AstExpression;
			RestrictionOptimizationHelper.PreExecuteStaticBranches(compilationContext, astExpression, out var _, out var hasDynamicDependencies);
			m_filterExpression = new ExpressionContainer(astExpression);
			m_filterExpression.HasDynamicDependencies = hasDynamicDependencies;
			ULS.SendTraceTag(1731557735u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "RestrictOperator: Finished compile-time optimization of expression: {0}. Remaining dynamic dependencies? {1}", new ExpressionContainer.DeferredLoggingWrapper(m_filterExpression), hasDynamicDependencies);
		}
		base.ChildOperator.PerformStaticOptimizations(compilationContext);
	}

	public override void PerformDynamicOptimizations(ExecutionContext executionContext)
	{
		if (!ExpressionContainer.IsNullOrEmpty(m_filterExpression) && m_filterExpression.HasDynamicDependencies)
		{
			ULS.SendTraceTag(1731557736u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "RestrictOperator: Beginning execution-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_filterExpression));
			AbstractSyntaxTreeNode astExpression = m_filterExpression.AstExpression;
			IEnumerable<string> fieldNames = base.ChildOperator.ProvidedFields.Select((FieldDescription field) => field.Name);
			RestrictionOptimizationHelper.PreExecuteDynamicBranches(executionContext.QueryParameters, astExpression, fieldNames, executionContext.DataAccessLayer.CollationLocale.LCID, executionContext.WebCurrentUser, out var _);
			m_filterExpression = new ExpressionContainer(astExpression);
			ULS.SendTraceTag(1731557737u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "RestrictOperator: Finishing execution-time optimization of expression: {0}", new ExpressionContainer.DeferredLoggingWrapper(m_filterExpression));
		}
		base.ChildOperator.PerformDynamicOptimizations(executionContext);
	}

	public override BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		if (ExpressionContainer.IsNullOrEmpty(m_filterExpression))
		{
			base.PushRestrictionsToSource(astNodes);
		}
		else
		{
			foreach (AbstractSyntaxTreeNode andSeparatedExpression in m_filterExpression.GetAndSeparatedExpressions())
			{
				astNodes.Add(andSeparatedExpression);
			}
			base.PushRestrictionsToSource(astNodes);
		}
		return base.ChildOperator;
	}
}
