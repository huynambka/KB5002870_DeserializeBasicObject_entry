using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class OuterJoinOperator : HashJoinOperator, IJoinOrderOptimization
{
	public OuterJoinOperator(BaseOperator outerSource, string outerSourceKey, BaseOperator innerSource, string innerSourceKey)
		: base(innerSource, innerSourceKey, outerSource, outerSourceKey, isOuterJoin: true, writeBuildSideFirst: false)
	{
	}

	protected override void CreateBuildAndProbeSources(ExecutionContext executionContext, BranchContext branchContext, int hashBuildKeyIndex, Type hashBuildKeyType, int hashProbeKeyIndex, Type hashProbeKeyType, out IBag<object, object[]> hashBuildTupleLookup, out IEnumerable<KeyValuePair<object, object[]>> hashProbeKeyTupleEnumerator)
	{
		hashProbeKeyTupleEnumerator = HashJoinOperator.CreateKeyTupleEnumerator(executionContext, branchContext, null, m_hashProbeSource, hashProbeKeyIndex, hashProbeKeyType, hashBuildKeyType, needsStableResults: true);
		BlockingEnumerator<KeyValuePair<object, object[]>> blockingEnumerator = new BlockingEnumerator<KeyValuePair<object, object[]>>(hashProbeKeyTupleEnumerator);
		blockingEnumerator.PreFetchData();
		hashProbeKeyTupleEnumerator = blockingEnumerator.CreateEnumerable();
		IEnumerable<object> source = from keyValuePair in blockingEnumerator.CreateEnumerable()
			select keyValuePair.Key;
		source = source.Where((object value) => value != null && value != DBNull.Value);
		BranchContext branchContext2 = branchContext.CloneWithoutSemiJoinLists();
		SemiJoinListContainer newSemiJoinValueList = new SemiJoinListContainer(m_hashBuildSourceKey, source);
		IEnumerable<KeyValuePair<object, object[]>> keyTupleEnumerator = HashJoinOperator.CreateKeyTupleEnumerator(executionContext, branchContext2, newSemiJoinValueList, m_hashBuildSource, hashBuildKeyIndex, hashBuildKeyType, hashProbeKeyType, needsStableResults: true);
		hashBuildTupleLookup = HashJoinOperator.GetTupleLookup(executionContext, keyTupleEnumerator);
	}

	public override RestrictionQuality GetRestrictionQuality()
	{
		return m_hashProbeSource.GetRestrictionQuality();
	}

	public override void OptimizeJoinOrders()
	{
		m_hashBuildSource.OptimizeJoinOrders();
		m_hashProbeSource.OptimizeJoinOrders();
	}
}
