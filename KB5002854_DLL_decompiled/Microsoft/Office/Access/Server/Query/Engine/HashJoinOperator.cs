using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal abstract class HashJoinOperator : BaseOperator, IRowRequery, IRestrictionOptimizations
{
	protected BaseOperator m_hashProbeSource;

	protected BaseOperator m_hashBuildSource;

	protected string m_hashProbeSourceKey;

	protected string m_hashBuildSourceKey;

	protected bool m_isOuterJoin;

	protected bool m_writeBuildSideFirst;

	public override IEnumerable<string> ProvidedSourceNames
	{
		get
		{
			foreach (string providedSourceName in m_hashProbeSource.ProvidedSourceNames)
			{
				yield return providedSourceName;
			}
			foreach (string providedSourceName2 in m_hashBuildSource.ProvidedSourceNames)
			{
				yield return providedSourceName2;
			}
		}
	}

	public override IEnumerable<BaseOperator> ChildOperators
	{
		get
		{
			yield return m_hashProbeSource;
			yield return m_hashBuildSource;
		}
	}

	public override bool NeedsDynamicOptimizations
	{
		get
		{
			if (!m_hashBuildSource.NeedsDynamicOptimizations)
			{
				return m_hashProbeSource.NeedsDynamicOptimizations;
			}
			return true;
		}
	}

	protected HashJoinOperator(BaseOperator hashBuildSource, string hashBuildSourceKey, BaseOperator hashProbeSource, string hashProbeSourceKey, bool isOuterJoin, bool writeBuildSideFirst)
	{
		m_hashBuildSource = hashBuildSource;
		m_hashBuildSourceKey = hashBuildSourceKey;
		m_hashProbeSource = hashProbeSource;
		m_hashProbeSourceKey = hashProbeSourceKey;
		m_isOuterJoin = isOuterJoin;
		m_writeBuildSideFirst = writeBuildSideFirst;
	}

	public override void Serialize(CustomBinaryWriter writer)
	{
		base.SerializeCore(writer);
		writer.WriteObject(m_hashProbeSource);
		writer.WriteObject(m_hashBuildSource);
		writer.Write(m_hashProbeSourceKey);
		writer.Write(m_hashBuildSourceKey);
		writer.Write(m_isOuterJoin);
		writer.Write(m_writeBuildSideFirst);
	}

	public override void Deserialize(CustomBinaryReader reader)
	{
		base.DeserializeCore(reader);
		m_hashProbeSource = (BaseOperator)reader.ReadObject();
		m_hashBuildSource = (BaseOperator)reader.ReadObject();
		m_hashProbeSourceKey = reader.ReadString();
		m_hashBuildSourceKey = reader.ReadString();
		m_isOuterJoin = reader.ReadBoolean();
		m_writeBuildSideFirst = reader.ReadBoolean();
	}

	protected override FieldDescription[] BuildProvidedFields()
	{
		FieldDescription[] providedFields = m_hashProbeSource.ProvidedFields;
		FieldDescription[] providedFields2 = m_hashBuildSource.ProvidedFields;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = true;
		bool flag4 = true;
		flag = providedFields.Single((FieldDescription field) => field.Name == m_hashProbeSourceKey).IsKey;
		flag2 = providedFields2.Single((FieldDescription field) => field.Name == m_hashBuildSourceKey).IsKey;
		if (flag && flag2)
		{
			ULS.SendTraceTag(1681287273u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "HashJoinOperator.BuildProvidedFields: Analyzing a join on two primary keys. Unable to pick an updatable side.");
		}
		else if (!flag && !flag2)
		{
			ULS.SendTraceTag(1681287274u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "HashJoinOperator.BuildProvidedFields: Analyzing a join on two non-key columns. Unable to pick an updatable side.");
		}
		if (flag || !flag2)
		{
			flag3 = false;
		}
		if (m_isOuterJoin || flag2 || !flag)
		{
			flag4 = false;
		}
		FieldDescription[] array = new FieldDescription[providedFields.Length + providedFields2.Length];
		string keyNameIfKeyIsRequired = null;
		string keyNameIfKeyIsRequired2 = null;
		if (!m_isOuterJoin)
		{
			if (flag4)
			{
				keyNameIfKeyIsRequired = m_hashBuildSourceKey;
			}
			if (flag3)
			{
				keyNameIfKeyIsRequired2 = m_hashProbeSourceKey;
			}
		}
		if (m_writeBuildSideFirst)
		{
			WriteFieldDescriptionSide(array, providedFields2, 0, flag4, keyNameIfKeyIsRequired);
			WriteFieldDescriptionSide(array, providedFields, providedFields2.Length, flag3, keyNameIfKeyIsRequired2);
		}
		else
		{
			WriteFieldDescriptionSide(array, providedFields, 0, flag3, keyNameIfKeyIsRequired2);
			WriteFieldDescriptionSide(array, providedFields2, providedFields.Length, flag4, keyNameIfKeyIsRequired);
		}
		return array;
	}

	protected static IEnumerable<KeyValuePair<object, object[]>> CreateKeyTupleEnumerator(ExecutionContext executionContext, BranchContext branchContext, SemiJoinListContainer newSemiJoinValueList, BaseOperator source, int keyIndex, Type keyType, Type opposingKeyType, bool needsStableResults)
	{
		BranchContext branchContext2 = CreateNewChildBranchContext(source, branchContext, newSemiJoinValueList);
		branchContext2.NeedsStableTuple = needsStableResults;
		IEnumerable<object[]> rows = source.GetRows(executionContext, branchContext2);
		IEnumerable<KeyValuePair<object, object[]>> resolvingKeyTupleEnumerator = GetKeyTupleEnumerator(executionContext, rows, keyIndex);
		MismatchedTypeJoinHelper.ResolveTypeMatchConflicts(keyType, opposingKeyType, ref resolvingKeyTupleEnumerator);
		return resolvingKeyTupleEnumerator;
	}

	private static BranchContext CreateNewChildBranchContext(BaseOperator childOperator, BranchContext parentBranchContext, SemiJoinListContainer newSemiJoinValueList)
	{
		BranchContext branchContext = parentBranchContext.CloneWithoutSemiJoinLists();
		if (parentBranchContext.HasSemiJoinValueLists)
		{
			FieldDescription[] providedFields = childOperator.ProvidedFields;
			for (int i = 0; i < providedFields.Length; i++)
			{
				FieldDescription fieldDescription = providedFields[i];
				if (parentBranchContext.TryGetSemiJoinValueList(fieldDescription.Name, out var semJoinValueList))
				{
					branchContext.AddSemiJoinValueList(fieldDescription.Name, semJoinValueList);
				}
			}
		}
		if (newSemiJoinValueList != null)
		{
			if (branchContext.TryGetSemiJoinValueList(newSemiJoinValueList.Key, out var semJoinValueList2))
			{
				semJoinValueList2.Join(newSemiJoinValueList);
			}
			else
			{
				branchContext.AddSemiJoinValueList(newSemiJoinValueList.Key, newSemiJoinValueList);
			}
		}
		return branchContext;
	}

	protected abstract void CreateBuildAndProbeSources(ExecutionContext executionContext, BranchContext branchContext, int hashBuildKeyIndex, Type hashBuildKeyType, int hashProbeKeyIndex, Type hashProbeKeyType, out IBag<object, object[]> hashBuildTupleLookup, out IEnumerable<KeyValuePair<object, object[]>> hashProbeKeyTupleEnumerator);

	public override IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext)
	{
		FieldDescription[] providedFields = m_hashProbeSource.ProvidedFields;
		FieldDescription[] providedFields2 = m_hashBuildSource.ProvidedFields;
		int num = Array.FindIndex(providedFields, (FieldDescription field) => field.Name == m_hashProbeSourceKey);
		int num2 = Array.FindIndex(providedFields2, (FieldDescription field) => field.Name == m_hashBuildSourceKey);
		int outerTupleLength = providedFields.Length;
		int innerTupleLength = providedFields2.Length;
		Type type = providedFields[num].Type;
		Type type2 = providedFields2[num2].Type;
		CreateBuildAndProbeSources(executionContext, branchContext, num2, type2, num, type, out var hashBuildTupleLookup, out var hashProbeKeyTupleEnumerator);
		return GetJoinResults(hashProbeKeyTupleEnumerator, outerTupleLength, hashBuildTupleLookup, innerTupleLength, m_isOuterJoin, m_writeBuildSideFirst, branchContext.NeedsStableTuple);
	}

	public override void PushRequestedFieldsToSource(MetaDataCache metaDataCache, IDictionary<string, QueryObjectParameter> parameters, HashSet<string> requestedFields)
	{
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<string> hashSet2 = new HashSet<string>();
		SplitRequestedFieldsOnJoin(requestedFields, hashSet, hashSet2);
		m_hashProbeSource.PushRequestedFieldsToSource(metaDataCache, parameters, hashSet);
		m_hashBuildSource.PushRequestedFieldsToSource(metaDataCache, parameters, hashSet2);
	}

	public override StaticMetrics GetStaticMetrics()
	{
		StaticMetrics staticMetrics = new StaticMetrics();
		StaticMetrics staticMetrics2 = m_hashBuildSource.GetStaticMetrics();
		StaticMetrics staticMetrics3 = m_hashProbeSource.GetStaticMetrics();
		staticMetrics.TotalSources = staticMetrics2.TotalSources + staticMetrics3.TotalSources;
		staticMetrics.MostOutputsPerSource = Math.Max(staticMetrics2.MostOutputsPerSource, staticMetrics3.MostOutputsPerSource);
		staticMetrics.NonRemotableQueries = staticMetrics2.NonRemotableQueries || staticMetrics3.NonRemotableQueries;
		staticMetrics.TotalCalculatedColumns = staticMetrics2.TotalCalculatedColumns + staticMetrics3.TotalCalculatedColumns;
		staticMetrics.TotalSortColumns = staticMetrics2.TotalSortColumns + staticMetrics3.TotalSortColumns;
		staticMetrics.OuterJoins = staticMetrics2.OuterJoins || staticMetrics3.OuterJoins;
		staticMetrics.OuterJoins = m_isOuterJoin;
		return staticMetrics;
	}

	protected static IEnumerable<KeyValuePair<object, object[]>> GetKeyTupleEnumerator(ExecutionContext context, IEnumerable<object[]> rowSource, int keyIndex)
	{
		foreach (object[] tuple in rowSource)
		{
			yield return new KeyValuePair<object, object[]>(tuple[keyIndex], tuple);
		}
	}

	protected static IBag<object, object[]> GetTupleLookup(ExecutionContext executionContext, IEnumerable<KeyValuePair<object, object[]>> keyTupleEnumerator)
	{
		IEqualityComparer<object> comparer = new QueryValueComparer(executionContext.DataAccessLayer.CollationLocale);
		DictionaryBag<object, object[]> dictionaryBag = new DictionaryBag<object, object[]>(comparer);
		foreach (KeyValuePair<object, object[]> item in keyTupleEnumerator)
		{
			if (!QueryUtilities.IsNull(item.Key))
			{
				dictionaryBag.Add(item.Key, (object[])item.Value.Clone());
			}
		}
		return dictionaryBag;
	}

	protected static IEnumerable<object[]> GetJoinResults(IEnumerable<KeyValuePair<object, object[]>> outerKeyTuplePairList, int outerTupleLength, IBag<object, object[]> innerLookup, int innerTupleLength, bool isOuterJoin, bool writeInnerSideFirst, bool outputStableTuples)
	{
		object[] nullInnerTuple = null;
		object[] outputTuple = null;
		if (isOuterJoin)
		{
			nullInnerTuple = new object[innerTupleLength];
		}
		if (!outputStableTuples)
		{
			outputTuple = new object[outerTupleLength + innerTupleLength];
		}
		foreach (KeyValuePair<object, object[]> outerKeyTuplePair in outerKeyTuplePairList)
		{
			KeyValuePair<object, object[]> keyValuePair = outerKeyTuplePair;
			object outerTupleKey = keyValuePair.Key;
			KeyValuePair<object, object[]> keyValuePair2 = outerKeyTuplePair;
			object[] outerTuple = keyValuePair2.Value;
			if (!QueryUtilities.IsNull(outerTupleKey) && innerLookup.TryGetValue(outerTupleKey, out var innerTuples))
			{
				foreach (object[] innerTuple in innerTuples)
				{
					if (outputStableTuples)
					{
						outputTuple = new object[outerTupleLength + innerTupleLength];
					}
					if (!writeInnerSideFirst)
					{
						outerTuple.CopyTo(outputTuple, 0);
						innerTuple.CopyTo(outputTuple, outerTupleLength);
					}
					else
					{
						innerTuple.CopyTo(outputTuple, 0);
						outerTuple.CopyTo(outputTuple, innerTupleLength);
					}
					yield return outputTuple;
				}
			}
			else if (isOuterJoin)
			{
				if (outputStableTuples)
				{
					outputTuple = new object[outerTupleLength + innerTupleLength];
				}
				outerTuple.CopyTo(outputTuple, 0);
				nullInnerTuple.CopyTo(outputTuple, outerTupleLength);
				yield return outputTuple;
			}
		}
	}

	private static void WriteFieldDescriptionSide(FieldDescription[] providedFields, FieldDescription[] childFields, int offset, bool isSideUpdatable, string keyNameIfKeyIsRequired)
	{
		for (int i = 0; i < childFields.Length; i++)
		{
			int num = offset + i;
			ref FieldDescription reference = ref providedFields[num];
			reference = childFields[i];
			if (!isSideUpdatable)
			{
				providedFields[num].IsKey = false;
				providedFields[num].IsUpdatable = false;
			}
			if (keyNameIfKeyIsRequired != null && providedFields[num].Name.Equals(keyNameIfKeyIsRequired, StringComparison.Ordinal))
			{
				providedFields[num].IsRequired = true;
			}
		}
	}

	private void SplitRequestedFieldsOnJoin(HashSet<string> requestedFieldsFromJoin, HashSet<string> requestedFieldsOnOuterSource, HashSet<string> requestedFieldsOnInnerSource)
	{
		IDictionary<string, HashSet<string>> dictionary = new Dictionary<string, HashSet<string>>(3);
		foreach (string providedSourceName in m_hashProbeSource.ProvidedSourceNames)
		{
			dictionary.Add(providedSourceName, requestedFieldsOnOuterSource);
		}
		foreach (string providedSourceName2 in m_hashBuildSource.ProvidedSourceNames)
		{
			dictionary.Add(providedSourceName2, requestedFieldsOnInnerSource);
		}
		foreach (string item in requestedFieldsFromJoin)
		{
			QueryUtilities.ParseField(item, out var sourceName, out var _);
			if (!dictionary.TryGetValue(sourceName, out var value))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinUsage);
			}
			value.Add(item);
		}
		requestedFieldsOnOuterSource.Add(m_hashProbeSourceKey);
		requestedFieldsOnInnerSource.Add(m_hashBuildSourceKey);
	}

	protected void CopyFrom(HashJoinOperator other)
	{
		m_hashBuildSource = other.m_hashBuildSource;
		m_hashBuildSourceKey = other.m_hashBuildSourceKey;
		m_hashProbeSource = other.m_hashProbeSource;
		m_hashProbeSourceKey = other.m_hashProbeSourceKey;
		m_isOuterJoin = other.m_isOuterJoin;
		m_writeBuildSideFirst = other.m_writeBuildSideFirst;
	}

	public override BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns)
	{
		IDictionary<string, BaseOperator> dictionary = BuildFieldToSourceLookup();
		BaseOperator value;
		if (primaryKeyName == null || m_isOuterJoin)
		{
			value = null;
		}
		else if (!dictionary.TryGetValue(primaryKeyName, out value))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		IDictionary<string, object> dictionary2 = null;
		IDictionary<string, object> dictionary3 = null;
		if (whatIfValues != null)
		{
			dictionary2 = new Dictionary<string, object>(StringComparer.Ordinal);
			dictionary3 = new Dictionary<string, object>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, object> whatIfValue in whatIfValues)
			{
				if (!dictionary.TryGetValue(whatIfValue.Key, out var value2))
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
				}
				if (value2 == m_hashBuildSource)
				{
					dictionary2.Add(whatIfValue);
					continue;
				}
				if (value2 == m_hashProbeSource)
				{
					dictionary3.Add(whatIfValue);
					continue;
				}
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
			}
		}
		BaseOperator baseOperator = m_hashBuildSource.PrepareForRequery(metaDataCache, (value == m_hashBuildSource) ? primaryKeyName : null, dictionary2, promoteCalculatedColumns);
		BaseOperator baseOperator2 = m_hashProbeSource.PrepareForRequery(metaDataCache, (value == m_hashProbeSource) ? primaryKeyName : null, dictionary3, promoteCalculatedColumns);
		if (value == null || m_isOuterJoin)
		{
			m_hashBuildSource = baseOperator;
			m_hashProbeSource = baseOperator2;
			return this;
		}
		if (value == m_hashBuildSource)
		{
			return new OuterJoinOperator(baseOperator, m_hashBuildSourceKey, baseOperator2, m_hashProbeSourceKey);
		}
		if (value == m_hashProbeSource)
		{
			return new OuterJoinOperator(baseOperator2, m_hashProbeSourceKey, baseOperator, m_hashBuildSourceKey);
		}
		throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
	}

	private BaseOperator FindSourceWithField(string fieldName)
	{
		if (m_hashBuildSource.ProvidedFields.Any((FieldDescription field) => field.Name.Equals(fieldName, StringComparison.Ordinal)))
		{
			return m_hashBuildSource;
		}
		if (m_hashProbeSource.ProvidedFields.Any((FieldDescription field) => field.Name.Equals(fieldName, StringComparison.Ordinal)))
		{
			return m_hashProbeSource;
		}
		throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
	}

	public override IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field)
	{
		BaseOperator baseOperator = FindSourceWithField(field);
		IEnumerable<string> dependentFields = baseOperator.GetDependentFields(metaDataCache, field);
		string text = ((baseOperator == m_hashBuildSource) ? m_hashBuildSourceKey : m_hashProbeSourceKey);
		foreach (string item in dependentFields)
		{
			if (text.Equals(item, StringComparison.Ordinal))
			{
				BaseOperator baseOperator2 = ((baseOperator == m_hashBuildSource) ? m_hashProbeSource : m_hashBuildSource);
				IEnumerable<string> second = baseOperator2.ProvidedFields.Select((FieldDescription childField) => childField.Name);
				return dependentFields.Concat(second);
			}
		}
		return dependentFields;
	}

	private IDictionary<string, BaseOperator> BuildFieldToSourceLookup()
	{
		IDictionary<string, BaseOperator> dictionary = new Dictionary<string, BaseOperator>(StringComparer.Ordinal);
		FieldDescription[] providedFields = m_hashBuildSource.ProvidedFields;
		for (int i = 0; i < providedFields.Length; i++)
		{
			FieldDescription fieldDescription = providedFields[i];
			dictionary.Add(fieldDescription.Name, m_hashBuildSource);
		}
		FieldDescription[] providedFields2 = m_hashProbeSource.ProvidedFields;
		for (int j = 0; j < providedFields2.Length; j++)
		{
			FieldDescription fieldDescription2 = providedFields2[j];
			dictionary.Add(fieldDescription2.Name, m_hashProbeSource);
		}
		return dictionary;
	}

	public override void PerformStaticOptimizations(PlanCompilationContext compilationContext)
	{
		m_hashProbeSource.PerformStaticOptimizations(compilationContext);
		m_hashBuildSource.PerformStaticOptimizations(compilationContext);
	}

	public override void PerformDynamicOptimizations(ExecutionContext executionContext)
	{
		m_hashProbeSource.PerformDynamicOptimizations(executionContext);
		m_hashBuildSource.PerformDynamicOptimizations(executionContext);
	}

	public override BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		LinkedList<AbstractSyntaxTreeNode> linkedList = new LinkedList<AbstractSyntaxTreeNode>();
		LinkedList<AbstractSyntaxTreeNode> linkedList2 = new LinkedList<AbstractSyntaxTreeNode>();
		LinkedList<AbstractSyntaxTreeNode> linkedList3 = new LinkedList<AbstractSyntaxTreeNode>();
		foreach (AbstractSyntaxTreeNode astNode in astNodes)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (string key in astNode.VariableNames.Keys)
			{
				if (QueryUtilities.ParseField(key, out var sourceName, out var _))
				{
					bool flag3 = m_hashBuildSource.ProvidedSourceNames.Contains(sourceName);
					bool flag4 = m_hashProbeSource.ProvidedSourceNames.Contains(sourceName);
					if (!flag3 && !flag4)
					{
						throw new QueryException(AccessServerMessageId.QueryException_FailedFilterOperation);
					}
					flag = flag || flag3;
					flag2 = flag2 || flag4;
				}
			}
			if (m_isOuterJoin && flag)
			{
				linkedList3.AddLast(astNode);
			}
			else if (flag2 && flag)
			{
				linkedList3.AddLast(astNode);
			}
			else if (flag2)
			{
				linkedList.AddLast(astNode);
			}
			else if (flag)
			{
				linkedList2.AddLast(astNode);
			}
			else
			{
				linkedList3.AddLast(astNode);
			}
		}
		m_hashBuildSource = m_hashBuildSource.PushRestrictionsToSource(linkedList2);
		m_hashProbeSource = m_hashProbeSource.PushRestrictionsToSource(linkedList);
		return CreateNewRestrictParentIfNeeded(linkedList3);
	}
}
