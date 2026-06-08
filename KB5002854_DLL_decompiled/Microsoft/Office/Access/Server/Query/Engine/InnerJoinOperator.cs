using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class InnerJoinOperator : HashJoinOperator, IJoinOrderOptimization
{
	public BaseOperator FirstSource => m_hashBuildSource;

	public string FirstSourceKey => m_hashBuildSourceKey;

	public BaseOperator SecondSource => m_hashProbeSource;

	public string SecondSourceKey => m_hashProbeSourceKey;

	public bool WriteSecondSourceFirst => !m_writeBuildSideFirst;

	public InnerJoinOperator(BaseOperator firstSource, string firstSourceKey, BaseOperator secondSource, string secondSourceKey, bool writeSecondSourceFirst)
		: base(firstSource, firstSourceKey, secondSource, secondSourceKey, isOuterJoin: false, !writeSecondSourceFirst)
	{
	}

	protected override void CreateBuildAndProbeSources(ExecutionContext executionContext, BranchContext branchContext, int hashBuildKeyIndex, Type hashBuildKeyType, int hashProbeKeyIndex, Type hashProbeKeyType, out IBag<object, object[]> hashBuildTupleLookup, out IEnumerable<KeyValuePair<object, object[]>> hashProbeKeyTupleEnumerator)
	{
		IEnumerable<KeyValuePair<object, object[]>> keyTupleEnumerator = HashJoinOperator.CreateKeyTupleEnumerator(executionContext, branchContext, null, m_hashBuildSource, hashBuildKeyIndex, hashBuildKeyType, hashProbeKeyType, needsStableResults: true);
		hashBuildTupleLookup = HashJoinOperator.GetTupleLookup(executionContext, keyTupleEnumerator);
		SemiJoinListContainer newSemiJoinValueList = new SemiJoinListContainer(m_hashProbeSourceKey, hashBuildTupleLookup.Keys);
		hashProbeKeyTupleEnumerator = HashJoinOperator.CreateKeyTupleEnumerator(executionContext, branchContext, newSemiJoinValueList, m_hashProbeSource, hashProbeKeyIndex, hashProbeKeyType, hashBuildKeyType, needsStableResults: false);
	}

	public override RestrictionQuality GetRestrictionQuality()
	{
		RestrictionQuality restrictionQuality = m_hashBuildSource.GetRestrictionQuality();
		RestrictionQuality restrictionQuality2 = m_hashProbeSource.GetRestrictionQuality();
		return (RestrictionQuality)Math.Max((int)restrictionQuality, (int)restrictionQuality2);
	}

	public override void OptimizeJoinOrders()
	{
		InnerJoinOptimizer innerJoinOptimizer = new InnerJoinOptimizer(this);
		foreach (BaseOperator source in innerJoinOptimizer.Sources)
		{
			source.OptimizeJoinOrders();
		}
		HashJoinOperator other = (HashJoinOperator)innerJoinOptimizer.GetOptimizedOperatorTree();
		CopyFrom(other);
	}
}
