using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class ProjectOperator : BasePipeOperator, IJoinOrderOptimization, IRowRequery, IRestrictionOptimizations
{
	internal struct OutputField : ICustomSerializable
	{
		public string SourceName { get; set; }

		public string OutputName { get; set; }

		public bool Hidden { get; set; }

		public bool IsExplicitAlias { get; set; }

		public void Serialize(CustomBinaryWriter writer)
		{
			writer.Write(SourceName);
			writer.Write(OutputName);
			writer.Write(Hidden);
			writer.Write(IsExplicitAlias);
		}

		public void Deserialize(CustomBinaryReader reader)
		{
			SourceName = reader.ReadString();
			OutputName = reader.ReadString();
			Hidden = reader.ReadBoolean();
			IsExplicitAlias = reader.ReadBoolean();
		}
	}

	private const int DefaultOutputCount = 12;

	private List<OutputField> m_projections;

	private string m_subQueryName;

	private int[] m_outputToSourceMap;

	private bool m_rowEnumeratorIsNoOp;

	public override IEnumerable<string> ProvidedSourceNames
	{
		get
		{
			if (m_subQueryName == null)
			{
				foreach (string providedSourceName in base.ChildOperator.ProvidedSourceNames)
				{
					yield return providedSourceName;
				}
				yield break;
			}
			yield return m_subQueryName;
		}
	}

	public override void UpdateSemiJoinFieldNames(ICollection<SemiJoinListContainer> semiJoinValueLists)
	{
		foreach (SemiJoinListContainer semiJoinValueList in semiJoinValueLists)
		{
			string sourceName = semiJoinValueList.Key;
			int num = m_projections.FindIndex((OutputField outputField) => outputField.OutputName == sourceName);
			if (num >= 0)
			{
				semiJoinValueList.Key = m_projections[num].SourceName;
			}
		}
	}

	public ProjectOperator(string subQueryName, int? outputCountHint)
	{
		m_subQueryName = subQueryName;
		m_projections = new List<OutputField>(outputCountHint ?? 12);
	}

	public void AddOutput(string sourceName, string outputName, bool hidden, bool isExplicitlyAliased)
	{
		m_projections.Add(new OutputField
		{
			OutputName = outputName,
			SourceName = sourceName,
			Hidden = hidden,
			IsExplicitAlias = isExplicitlyAliased
		});
	}

	public override void PushRequestedFieldsToSource(MetaDataCache metaDataCache, IDictionary<string, QueryObjectParameter> parameters, HashSet<string> requestedFields)
	{
		if (requestedFields != null)
		{
			List<OutputField> list = new List<OutputField>(requestedFields.Count);
			foreach (OutputField projection in m_projections)
			{
				if (requestedFields.Contains(QueryUtilities.QualifyField(m_subQueryName, projection.OutputName)))
				{
					list.Add(projection);
				}
			}
			m_projections = list;
		}
		m_outputToSourceMap = null;
		HashSet<string> hashSet = new HashSet<string>();
		foreach (OutputField projection2 in m_projections)
		{
			hashSet.Add(projection2.SourceName);
		}
		base.ChildOperator.PushRequestedFieldsToSource(metaDataCache, parameters, hashSet);
	}

	public override IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext)
	{
		BranchContext branchContext2 = CreatePreProjectedBranchContext(branchContext);
		if (m_rowEnumeratorIsNoOp)
		{
			return base.ChildOperator.GetRows(executionContext, branchContext2);
		}
		return GetRowsCore(executionContext, branchContext2);
	}

	public override void Serialize(CustomBinaryWriter writer)
	{
		SerializeCore(writer);
		writer.WriteObject(m_projections);
		writer.Write(m_subQueryName);
		writer.WriteObject(m_outputToSourceMap);
		writer.Write(m_rowEnumeratorIsNoOp);
	}

	public override void Deserialize(CustomBinaryReader reader)
	{
		DeserializeCore(reader);
		m_projections = (List<OutputField>)reader.ReadObject();
		m_subQueryName = reader.ReadString();
		m_outputToSourceMap = (int[])reader.ReadObject();
		m_rowEnumeratorIsNoOp = reader.ReadBoolean();
	}

	public override StaticMetrics GetStaticMetrics()
	{
		return base.ChildOperator.GetStaticMetrics();
	}

	protected override FieldDescription[] BuildProvidedFields()
	{
		SetupSourceMap();
		FieldDescription[] providedFields = base.ChildOperator.ProvidedFields;
		FieldDescription[] array = new FieldDescription[m_projections.Count];
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			int num = m_outputToSourceMap[i];
			ref FieldDescription reference = ref array[i];
			reference = providedFields[num];
			array[i].Name = SetSourceName(m_projections[i].OutputName);
			if (array[i].IsKey)
			{
				array[i].IsKey = !flag;
				flag = true;
			}
			if (m_projections[i].IsExplicitAlias)
			{
				array[i].HasBeenAliased = true;
			}
			array[i].IsHidden = m_projections[i].Hidden;
		}
		return array;
	}

	protected override IEnumerable<string> GetRequestedFields(IDictionary<string, QueryObjectParameter> parameters)
	{
		throw new NotSupportedException();
	}

	private string SetSourceName(string fieldName)
	{
		if (m_subQueryName != null)
		{
			fieldName = QueryUtilities.QualifyField(m_subQueryName, fieldName);
		}
		return fieldName;
	}

	private void SetupSourceMap()
	{
		FieldDescription[] providedFields = base.ChildOperator.ProvidedFields;
		m_outputToSourceMap = new int[m_projections.Count];
		m_rowEnumeratorIsNoOp = false;
		if (providedFields.Length == m_outputToSourceMap.Length)
		{
			m_rowEnumeratorIsNoOp = true;
		}
		int fieldIndex;
		for (fieldIndex = 0; fieldIndex < m_projections.Count; fieldIndex++)
		{
			m_outputToSourceMap[fieldIndex] = Array.FindIndex(base.ChildOperator.ProvidedFields, (FieldDescription field) => field.Name == m_projections[fieldIndex].SourceName);
			if (m_outputToSourceMap[fieldIndex] != fieldIndex)
			{
				m_rowEnumeratorIsNoOp = false;
			}
		}
	}

	private IEnumerable<object[]> GetRowsCore(ExecutionContext executionContext, BranchContext branchContext)
	{
		object[] outputValues = null;
		int arraySize = m_projections.Count;
		bool useNewArrayPerTuple = branchContext.NeedsStableTuple;
		if (!useNewArrayPerTuple)
		{
			outputValues = new object[arraySize];
		}
		branchContext.NeedsStableTuple = false;
		foreach (object[] sourceValues in base.ChildOperator.GetRows(executionContext, branchContext))
		{
			if (useNewArrayPerTuple)
			{
				outputValues = new object[arraySize];
			}
			for (int i = 0; i < m_outputToSourceMap.Length; i++)
			{
				outputValues[i] = sourceValues[m_outputToSourceMap[i]];
			}
			yield return outputValues;
		}
	}

	private BranchContext CreatePreProjectedBranchContext(BranchContext branchContext)
	{
		if (!branchContext.HasSemiJoinValueLists)
		{
			return branchContext;
		}
		BranchContext branchContext2 = branchContext.CloneWithoutSemiJoinLists();
		FieldDescription[] providedFields = base.ProvidedFields;
		FieldDescription[] providedFields2 = base.ChildOperator.ProvidedFields;
		for (int i = 0; i < providedFields.Length; i++)
		{
			string name = providedFields[i].Name;
			if (branchContext.TryGetSemiJoinValueList(name, out var semJoinValueList))
			{
				int num = m_outputToSourceMap[i];
				branchContext2.AddSemiJoinValueList(providedFields2[num].Name, semJoinValueList);
			}
		}
		return branchContext2;
	}

	private IBag<string, string> BuildSourceFieldToOutputFieldMap()
	{
		IBag<string, string> bag = new DictionaryBag<string, string>(StringComparer.Ordinal);
		foreach (OutputField projection in m_projections)
		{
			bag.Add(projection.SourceName, QueryUtilities.QualifyField(m_subQueryName, projection.OutputName));
		}
		return bag;
	}

	private IDictionary<string, string> BuildOutputFieldToSourceFieldMap()
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		InitDictionaryFromOutputFields(dictionary);
		return dictionary;
	}

	public override BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns)
	{
		IDictionary<string, string> dictionary = BuildOutputFieldToSourceFieldMap();
		if (primaryKeyName != null)
		{
			if (!dictionary.TryGetValue(primaryKeyName, out var value))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
			}
			primaryKeyName = value;
		}
		if (whatIfValues != null)
		{
			IDictionary<string, object> dictionary2 = new Dictionary<string, object>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, object> whatIfValue in whatIfValues)
			{
				if (!dictionary.TryGetValue(whatIfValue.Key, out var value2))
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
				}
				if (dictionary2.TryGetValue(value2, out var value3))
				{
					if (!object.Equals(whatIfValue.Value, value3))
					{
						ULS.SendTraceTag(1719171120u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Row refresh failed because ambiguous new values were provided for a field with multiple outputs. Base field: '{0}'. Conflicting values: '{1}', '{2}'.", value2, value3, whatIfValue.Value);
						throw new QueryException(AccessServerMessageId.QueryException_AmbiguousValuesProvided, whatIfValue.Key, value3, whatIfValue.Value);
					}
				}
				else
				{
					dictionary2.Add(value2, whatIfValue.Value);
				}
			}
			whatIfValues = dictionary2;
		}
		return base.PrepareForRequery(metaDataCache, primaryKeyName, whatIfValues, promoteCalculatedColumns);
	}

	public override IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field)
	{
		IDictionary<string, string> dictionary = BuildOutputFieldToSourceFieldMap();
		if (!dictionary.TryGetValue(field, out var value))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		return base.GetDependentFields(metaDataCache, value);
	}

	protected override IEnumerable<string> GetDependentFieldsInternal(IEnumerable<string> dependentFieldsFromChild)
	{
		IBag<string, string> renameMap = BuildSourceFieldToOutputFieldMap();
		foreach (string childField in dependentFieldsFromChild)
		{
			if (!renameMap.TryGetValue(childField, out var projectedChildFieldNameSet))
			{
				continue;
			}
			foreach (string item in projectedChildFieldNameSet)
			{
				yield return item;
			}
		}
	}

	public override BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		IDictionary<string, string> renameMap = new Dictionary<string, string>(m_projections.Count);
		InitDictionaryFromOutputFields(renameMap);
		foreach (AbstractSyntaxTreeNode astNode in astNodes)
		{
			WalkAndRenameNodes(astNode, renameMap);
		}
		return base.PushRestrictionsToSource(astNodes);
	}

	private static void WalkAndRenameNodes(AbstractSyntaxTreeNode astNode, IDictionary<string, string> renameMap)
	{
		AbstractSyntaxTreeNode.AstOperation operation = astNode.Operation;
		if (operation == AbstractSyntaxTreeNode.AstOperation.Variable || operation == AbstractSyntaxTreeNode.AstOperation.Property)
		{
			if (renameMap.TryGetValue((string)astNode.Value, out var value))
			{
				astNode.ReplaceWithName(value);
			}
			return;
		}
		foreach (AbstractSyntaxTreeNode item in QueryUtilities.AstNodeChildrenWrapper(astNode))
		{
			WalkAndRenameNodes(item, renameMap);
		}
	}

	private void InitDictionaryFromOutputFields(IDictionary<string, string> renameMap)
	{
		foreach (OutputField projection in m_projections)
		{
			renameMap.Add(QueryUtilities.QualifyField(m_subQueryName, projection.OutputName), projection.SourceName);
		}
	}
}
