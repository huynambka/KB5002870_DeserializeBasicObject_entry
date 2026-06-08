using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Serialization;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal abstract class BasePipeOperator : BaseOperator, IJoinOrderOptimization, IRowRequery, IRestrictionOptimizations
{
	private BaseOperator m_childOperator;

	public BaseOperator ChildOperator
	{
		get
		{
			return m_childOperator;
		}
		set
		{
			m_childOperator = value;
		}
	}

	public override IEnumerable<string> ProvidedSourceNames => m_childOperator.ProvidedSourceNames;

	public override IEnumerable<BaseOperator> ChildOperators
	{
		get
		{
			yield return m_childOperator;
		}
	}

	public override bool NeedsDynamicOptimizations => m_childOperator.NeedsDynamicOptimizations;

	public override void PushRequestedFieldsToSource(MetaDataCache metaDataCache, IDictionary<string, QueryObjectParameter> parameters, HashSet<string> requestedFields)
	{
		foreach (string requestedField in GetRequestedFields(parameters))
		{
			requestedFields.Add(requestedField);
		}
		m_childOperator.PushRequestedFieldsToSource(metaDataCache, parameters, requestedFields);
	}

	public abstract override void Serialize(CustomBinaryWriter writer);

	public abstract override void Deserialize(CustomBinaryReader reader);

	public abstract override StaticMetrics GetStaticMetrics();

	protected abstract IEnumerable<string> GetRequestedFields(IDictionary<string, QueryObjectParameter> parameters);

	protected override void DeserializeCore(CustomBinaryReader reader)
	{
		base.DeserializeCore(reader);
		m_childOperator = (BaseOperator)reader.ReadObject();
	}

	protected override void SerializeCore(CustomBinaryWriter writer)
	{
		base.SerializeCore(writer);
		writer.WriteObject(m_childOperator);
	}

	public override RestrictionQuality GetRestrictionQuality()
	{
		return m_childOperator.GetRestrictionQuality();
	}

	public override void OptimizeJoinOrders()
	{
		m_childOperator.OptimizeJoinOrders();
	}

	public override BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns)
	{
		m_childOperator = m_childOperator.PrepareForRequery(metaDataCache, primaryKeyName, whatIfValues, promoteCalculatedColumns);
		return this;
	}

	public override IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field)
	{
		IEnumerable<string> dependentFields = m_childOperator.GetDependentFields(metaDataCache, field);
		return GetDependentFieldsInternal(dependentFields);
	}

	protected virtual IEnumerable<string> GetDependentFieldsInternal(IEnumerable<string> dependentFieldsFromChild)
	{
		return dependentFieldsFromChild;
	}

	public override void PerformStaticOptimizations(PlanCompilationContext compilationContext)
	{
		m_childOperator.PerformStaticOptimizations(compilationContext);
	}

	public override void PerformDynamicOptimizations(ExecutionContext executionContext)
	{
		m_childOperator.PerformDynamicOptimizations(executionContext);
	}

	public override BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		m_childOperator = m_childOperator.PushRestrictionsToSource(astNodes);
		return this;
	}
}
