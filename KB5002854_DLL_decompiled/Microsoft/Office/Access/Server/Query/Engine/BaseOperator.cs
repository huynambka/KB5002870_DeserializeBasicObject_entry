using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal abstract class BaseOperator : ICustomSerializable, IJoinOrderOptimization, IRowRequery, IRestrictionOptimizations
{
	private FieldDescription[] m_providedFields;

	public FieldDescription[] ProvidedFields
	{
		get
		{
			if (m_providedFields == null)
			{
				m_providedFields = BuildProvidedFields();
			}
			return m_providedFields;
		}
	}

	public abstract IEnumerable<string> ProvidedSourceNames { get; }

	public abstract IEnumerable<BaseOperator> ChildOperators { get; }

	public abstract bool NeedsDynamicOptimizations { get; }

	public abstract IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext);

	public abstract void Serialize(CustomBinaryWriter writer);

	public abstract void Deserialize(CustomBinaryReader reader);

	public abstract void PushRequestedFieldsToSource(MetaDataCache metaDataCache, IDictionary<string, QueryObjectParameter> parameters, HashSet<string> requestedFields);

	public abstract StaticMetrics GetStaticMetrics();

	public void InvalidateFieldBindings()
	{
		foreach (BaseOperator childOperator in ChildOperators)
		{
			childOperator.InvalidateFieldBindings();
		}
		m_providedFields = null;
	}

	protected abstract FieldDescription[] BuildProvidedFields();

	protected virtual void DeserializeCore(CustomBinaryReader reader)
	{
		m_providedFields = null;
	}

	protected virtual void SerializeCore(CustomBinaryWriter writer)
	{
	}

	[Conditional("DEBUG")]
	protected void ValidatePreCondition(BranchContext branchContext)
	{
		FieldDescription[] array = BuildProvidedFields();
		for (int i = 0; i < Math.Max(array.Length, m_providedFields.Length); i++)
		{
		}
	}

	protected static int[] GetUrlFieldIndexes(FieldDescription[] providedFields)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < providedFields.Length; i++)
		{
			if (providedFields[i].IsUrl)
			{
				list.Add(i);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list.ToArray();
	}

	public abstract RestrictionQuality GetRestrictionQuality();

	public abstract void OptimizeJoinOrders();

	public virtual void UpdateSemiJoinFieldNames(ICollection<SemiJoinListContainer> semiJoinValueLists)
	{
	}

	public abstract BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns);

	public abstract IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field);

	public abstract BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes);

	public abstract void PerformStaticOptimizations(PlanCompilationContext compilationContext);

	public abstract void PerformDynamicOptimizations(ExecutionContext executionContext);

	public BaseOperator CreateNewRestrictParentIfNeeded(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		if (astNodes.Count > 0)
		{
			RestrictOperator restrictOperator = new RestrictOperator();
			restrictOperator.ChildOperator = this;
			restrictOperator.FilterExpressions = astNodes;
			return restrictOperator;
		}
		return this;
	}
}
