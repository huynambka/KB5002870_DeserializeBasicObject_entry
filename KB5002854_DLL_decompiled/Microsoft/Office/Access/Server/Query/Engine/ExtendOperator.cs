using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Compiler;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class ExtendOperator : BasePipeOperator, IRowRequery, IRestrictionOptimizations
{
	internal struct NamedExpression : ICustomSerializable
	{
		public string Name { get; set; }

		public QueryExpression Expression { get; set; }

		public Type Type { get; set; }

		public void Serialize(CustomBinaryWriter writer)
		{
			writer.Write(Name);
			writer.WriteObject(Expression);
		}

		public void Deserialize(CustomBinaryReader reader)
		{
			Name = reader.ReadString();
			Expression = (QueryExpression)reader.ReadObject();
		}
	}

	private List<NamedExpression> m_namedExpressions;

	private IDictionary<string, QueryObjectParameter> m_parameters;

	public ExtendOperator(int expressionCount)
	{
		m_namedExpressions = new List<NamedExpression>(expressionCount);
	}

	public void Add(string name, QueryExpression expression)
	{
		Add(name, expression, null);
	}

	public void Add(string name, QueryExpression expression, Type type)
	{
		m_namedExpressions.Add(new NamedExpression
		{
			Name = name,
			Expression = expression,
			Type = type
		});
	}

	public override IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext)
	{
		FieldDescription[] providedFields = base.ChildOperator.ProvidedFields;
		int childFieldCount = providedFields.Length;
		object[] outputValues = null;
		int arraySize = childFieldCount + m_namedExpressions.Count;
		string[] expressionNames = new string[m_namedExpressions.Count];
		string[] expressionFormulas = new string[m_namedExpressions.Count];
		IEnumerable<string> fieldNames = providedFields.Select((FieldDescription field) => field.Name);
		EngineAstCalcContext engineCalcContext = new EngineAstCalcContext(fieldNames, executionContext.QueryParameters, null, executionContext.WebCurrentUser);
		int lcid = executionContext.DataAccessLayer.DataLocale.LCID;
		engineCalcContext.SetUrlFieldIndexes(BaseOperator.GetUrlFieldIndexes(providedFields));
		int expressionIndex = 0;
		foreach (NamedExpression namedExpression in m_namedExpressions)
		{
			expressionNames[expressionIndex] = namedExpression.Name;
			expressionFormulas[expressionIndex] = namedExpression.Expression.Expression;
			expressionIndex++;
			branchContext.RemoveSemiJoinValueList(namedExpression.Name);
		}
		bool useNewArrayPerTuple = branchContext.NeedsStableTuple;
		if (!useNewArrayPerTuple)
		{
			outputValues = new object[arraySize];
		}
		branchContext.NeedsStableTuple = false;
		using IEnumerator<object[]> enumerator2 = base.ChildOperator.GetRows(executionContext, branchContext).GetEnumerator();
		while (enumerator2.MoveNext())
		{
			object[] childValues = (engineCalcContext.InputValues = enumerator2.Current);
			if (!AbstractSyntaxTreeNode.EvaluateExpressions(engineCalcContext, CompilerContext.AstFunctions, lcid, executionContext.DataAccessLayer.CollationLocale.LCID, 0, expressionNames, expressionFormulas, null, null, out var _, out var results))
			{
				throw new QueryException(AccessServerMessageId.QueryException_FailedCalculatedFieldEvaluation);
			}
			if (useNewArrayPerTuple)
			{
				outputValues = new object[arraySize];
			}
			childValues.CopyTo(outputValues, 0);
			results.CopyTo(outputValues, childFieldCount);
			yield return outputValues;
		}
	}

	public override void PushRequestedFieldsToSource(MetaDataCache metaDataCache, IDictionary<string, QueryObjectParameter> parameters, HashSet<string> requestedFields)
	{
		if (parameters.Count != 0)
		{
			m_parameters = new Dictionary<string, QueryObjectParameter>(parameters);
		}
		foreach (NamedExpression namedExpression in m_namedExpressions)
		{
			foreach (string key in namedExpression.Expression.AstExpression.VariableNames.Keys)
			{
				if (!parameters.ContainsKey(key))
				{
					requestedFields.Add(key);
				}
			}
		}
		foreach (NamedExpression namedExpression2 in m_namedExpressions)
		{
			requestedFields.Remove(namedExpression2.Name);
		}
		base.ChildOperator.PushRequestedFieldsToSource(metaDataCache, parameters, requestedFields);
	}

	public override void Serialize(CustomBinaryWriter writer)
	{
		SerializeCore(writer);
		writer.WriteObject(m_namedExpressions);
		writer.WriteObject(m_parameters);
	}

	public override void Deserialize(CustomBinaryReader reader)
	{
		DeserializeCore(reader);
		m_namedExpressions = (List<NamedExpression>)reader.ReadObject();
		m_parameters = (IDictionary<string, QueryObjectParameter>)reader.ReadObject();
	}

	public override StaticMetrics GetStaticMetrics()
	{
		StaticMetrics staticMetrics = base.ChildOperator.GetStaticMetrics();
		staticMetrics.NonRemotableQueries = true;
		staticMetrics.TotalCalculatedColumns += m_namedExpressions.Count;
		return staticMetrics;
	}

	protected override FieldDescription[] BuildProvidedFields()
	{
		FieldDescription[] providedFields = base.ChildOperator.ProvidedFields;
		int num = providedFields.Length;
		EnsureNamedExpressionsTypes(providedFields);
		FieldDescription[] array = new FieldDescription[num + m_namedExpressions.Count];
		providedFields.CopyTo(array, 0);
		int num2 = num;
		foreach (NamedExpression namedExpression in m_namedExpressions)
		{
			array[num2].Name = namedExpression.Name;
			Type nodeSystemType = namedExpression.Expression.AstExpression.NodeSystemType;
			if (nodeSystemType == typeof(Exception) && namedExpression.Type != null)
			{
				array[num2].Type = namedExpression.Type;
			}
			else
			{
				array[num2].Type = nodeSystemType;
			}
			array[num2].SchemaField = CreateSchemaFieldForCalculatedField(namedExpression);
			num2++;
		}
		return array;
	}

	protected override IEnumerable<string> GetRequestedFields(IDictionary<string, QueryObjectParameter> parameters)
	{
		throw new NotSupportedException();
	}

	private static SchemaField CreateSchemaFieldForCalculatedField(NamedExpression namedExpression)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		SchemaField schemaField = new SchemaField(namedExpression.Name, (SPFieldType)17, null, isKey: false, required: false, -1, updatable: false);
		schemaField.CalculatedOutputType = GetSPTypeForAstNode(namedExpression.Expression.AstExpression);
		return schemaField;
	}

	private static SPFieldType GetSPTypeForAstNode(AbstractSyntaxTreeNode node)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		return (SPFieldType)(node.ValueTypeInformation switch
		{
			AstValueTypeInformation.Undefined => 2, 
			AstValueTypeInformation.Number => 9, 
			AstValueTypeInformation.String => 2, 
			AstValueTypeInformation.Boolean => 8, 
			AstValueTypeInformation.Error => 2, 
			AstValueTypeInformation.Date => 4, 
			_ => 2, 
		});
	}

	private static AstValueTypeInformation AstTypeForQPParam(QueryObjectParameter param)
	{
		AstValueTypeInformation result = AstValueTypeInformation.Number;
		switch (param.Type)
		{
		case QueryObjectParameterType.Text:
			result = AstValueTypeInformation.String;
			break;
		case QueryObjectParameterType.Number:
			result = AstValueTypeInformation.Number;
			break;
		case QueryObjectParameterType.YesNo:
			result = AstValueTypeInformation.Boolean;
			break;
		case QueryObjectParameterType.DateTime:
			result = AstValueTypeInformation.Date;
			break;
		case QueryObjectParameterType.Currency:
			result = AstValueTypeInformation.Number;
			break;
		}
		return result;
	}

	private void EnsureNamedExpressionsTypes(FieldDescription[] childProvidedFields)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(childProvidedFields.Length);
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(m_namedExpressions.Count);
		Dictionary<string, List<string>> dictionary3 = new Dictionary<string, List<string>>(m_namedExpressions.Count);
		for (int i = 0; i < childProvidedFields.Length; i++)
		{
			dictionary.Add(childProvidedFields[i].Name, i);
		}
		for (int i = 0; i < m_namedExpressions.Count; i++)
		{
			dictionary2.Add(m_namedExpressions[i].Name, i);
		}
		foreach (NamedExpression namedExpression2 in m_namedExpressions)
		{
			AbstractSyntaxTreeNode astExpression = namedExpression2.Expression.AstExpression;
			foreach (DictionaryEntry variableName in astExpression.VariableNames)
			{
				string text = (string)variableName.Key;
				QueryObjectParameter value = null;
				List<string> value2;
				if (m_parameters != null && m_parameters.TryGetValue(text, out value))
				{
					AstValueTypeInformation valueTypeInformation = AstTypeForQPParam(value);
					astExpression.SetVariableTypeInformation(text, valueTypeInformation);
				}
				else if (dictionary.ContainsKey(text))
				{
					int i = dictionary[text];
					Type type = childProvidedFields[i].Type;
					astExpression.SetVariableSystemTypeInformation(text, type);
				}
				else if (dictionary3.TryGetValue(namedExpression2.Name, out value2))
				{
					value2.Add(text);
				}
				else
				{
					List<string> list = new List<string>(m_namedExpressions.Count);
					list.Add(text);
					dictionary3.Add(namedExpression2.Name, list);
				}
			}
		}
		while (dictionary3.Count != 0)
		{
			bool flag = false;
			List<string> list2 = new List<string>(m_namedExpressions.Count);
			foreach (KeyValuePair<string, List<string>> item in dictionary3)
			{
				string key = item.Key;
				List<string> value3 = item.Value;
				List<string> list3 = new List<string>();
				int index = dictionary2[key];
				foreach (string item2 in value3)
				{
					if (dictionary3.ContainsKey(item2))
					{
						continue;
					}
					bool flag2 = false;
					NamedExpression namedExpression = default(NamedExpression);
					foreach (NamedExpression namedExpression3 in m_namedExpressions)
					{
						if (namedExpression3.Name.Equals(item2, StringComparison.Ordinal))
						{
							namedExpression = namedExpression3;
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						ULS.SendTraceTag(1680963705u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "ExtendOperator.EnsureNamedExpressionsTypes: Did not find reference: ", item2);
						throw new QueryException(AccessServerMessageId.QueryException_InvalidExpression);
					}
					m_namedExpressions[index].Expression.AstExpression.SetVariableTypeInformation(item2, namedExpression.Expression.AstExpression.ValueTypeInformation);
					list3.Add(item2);
					flag = true;
				}
				foreach (string item3 in list3)
				{
					value3.Remove(item3);
				}
				if (value3.Count == 0)
				{
					list2.Add(key);
				}
			}
			foreach (string item4 in list2)
			{
				dictionary3.Remove(item4);
			}
			if (flag)
			{
				continue;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose))
			{
				StringBuilder stringBuilder = new StringBuilder(200);
				bool flag3 = true;
				foreach (KeyValuePair<string, List<string>> item5 in dictionary3)
				{
					string key2 = item5.Key;
					if (flag3)
					{
						stringBuilder.Append("'");
						flag3 = false;
					}
					else
					{
						stringBuilder.Append(", '");
					}
					stringBuilder.Append(key2);
					stringBuilder.Append("'");
				}
				ULS.SendTraceTag(1680963706u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "Circular reference in expressions: ", stringBuilder);
			}
			throw new QueryException(AccessServerMessageId.QueryException_InvalidCircularExpressionReference);
		}
	}

	public override BaseOperator PrepareForRequery(MetaDataCache metaDataCache, string primaryKeyName, IDictionary<string, object> whatIfValues, bool promoteCalculatedColumns)
	{
		if (primaryKeyName != null && m_namedExpressions.Any((NamedExpression namedExpr) => namedExpr.Name.Equals(primaryKeyName, StringComparison.Ordinal)))
		{
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		if (whatIfValues != null)
		{
			foreach (NamedExpression namedExpression in m_namedExpressions)
			{
				if (whatIfValues.ContainsKey(namedExpression.Name))
				{
					throw new QueryException(AccessServerMessageId.QueryException_CannotUpdateNonUpdatableColumn);
				}
			}
		}
		return base.PrepareForRequery(metaDataCache, primaryKeyName, whatIfValues, promoteCalculatedColumns);
	}

	private IEnumerable<string> StringAsEnumerable(string text)
	{
		yield return text;
	}

	public override IEnumerable<string> GetDependentFields(MetaDataCache metaDataCache, string field)
	{
		IEnumerable<string> childDependentFields = ((!m_namedExpressions.Any((NamedExpression namedExpr) => namedExpr.Name.Equals(field, StringComparison.Ordinal))) ? base.ChildOperator.GetDependentFields(metaDataCache, field) : StringAsEnumerable(field));
		return GetDependentFieldsPerExpression(null, childDependentFields);
	}

	private static Stack<NamedExpression> SortExpressionsForInterdependencies(ICollection<NamedExpression> namedExpressions)
	{
		Queue<NamedExpression> queue = new Queue<NamedExpression>(namedExpressions.Count);
		Stack<NamedExpression> stack = new Stack<NamedExpression>(namedExpressions.Count);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		int num = 0;
		int num2 = namedExpressions.Count * (namedExpressions.Count + 1) / 2;
		foreach (NamedExpression namedExpression2 in namedExpressions)
		{
			hashSet.Add(namedExpression2.Name);
			queue.Enqueue(namedExpression2);
		}
		while (queue.Count > 0)
		{
			NamedExpression namedExpression = queue.Dequeue();
			if (DoesExpressionReferenceInterdependentExpression(namedExpression, hashSet))
			{
				queue.Enqueue(namedExpression);
			}
			else
			{
				hashSet.Remove(namedExpression.Name);
				stack.Push(namedExpression);
			}
			if (++num > num2)
			{
				ULS.ShipAssertTag(1719171124u, ULSCat.msoulscat_ACCSRV14_Query, false, "Failure to exit expression dependency sorting.");
				throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
			}
		}
		return stack;
	}

	private static bool DoesExpressionReferenceInterdependentExpression(NamedExpression namedExpression, HashSet<string> interdependentFields)
	{
		foreach (string key in namedExpression.Expression.AstExpression.VariableNames.Keys)
		{
			if (interdependentFields.Contains(key))
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerable<string> GetDependentFieldsPerExpression(Stack<NamedExpression> sortedExpressions, IEnumerable<string> childDependentFields)
	{
		if (sortedExpressions == null)
		{
			sortedExpressions = SortExpressionsForInterdependencies(m_namedExpressions);
		}
		if (sortedExpressions.Count == 0)
		{
			foreach (string childDependentField in childDependentFields)
			{
				yield return childDependentField;
			}
			yield break;
		}
		NamedExpression currentExpression = sortedExpressions.Pop();
		IEnumerable<string> otherDependentFields = GetDependentFieldsPerExpression(sortedExpressions, childDependentFields);
		bool foundMatch = false;
		foreach (string otherSupportingField in otherDependentFields)
		{
			if (currentExpression.Expression.AstExpression.VariableNames.ContainsKey(otherSupportingField))
			{
				foundMatch = true;
			}
			yield return otherSupportingField;
		}
		if (foundMatch)
		{
			yield return currentExpression.Name;
		}
	}

	public override BaseOperator PushRestrictionsToSource(ICollection<AbstractSyntaxTreeNode> astNodes)
	{
		LinkedList<AbstractSyntaxTreeNode> linkedList = new LinkedList<AbstractSyntaxTreeNode>();
		LinkedList<AbstractSyntaxTreeNode> linkedList2 = new LinkedList<AbstractSyntaxTreeNode>();
		foreach (AbstractSyntaxTreeNode astNode in astNodes)
		{
			bool flag = false;
			foreach (NamedExpression namedExpression in m_namedExpressions)
			{
				if (astNode.VariableNames.ContainsKey(namedExpression.Name))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				linkedList2.AddLast(astNode);
			}
			else
			{
				linkedList.AddLast(astNode);
			}
		}
		base.PushRestrictionsToSource((ICollection<AbstractSyntaxTreeNode>)linkedList);
		return CreateNewRestrictParentIfNeeded(linkedList2);
	}
}
