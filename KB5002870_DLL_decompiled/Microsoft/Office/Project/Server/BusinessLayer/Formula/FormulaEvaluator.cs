using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FormulaEvaluator
{
	private IFormulaDataProvider provider;

	public FormulaEvaluator(IFormulaDataProvider provider)
	{
		this.provider = provider;
	}

	public void Evaluate(IPlatformContext context)
	{
		Dictionary<FieldInfo, int> vertex = new Dictionary<FieldInfo, int>();
		int num = NumberVertices(vertex);
		context.Error.SendTraceTag(8450456u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "FormulaFieldCount for current formula evaluation for Site:{0} is {1}", context.SiteId, num);
		FormulaEvaluationInfo[] array = CreateAdjacencyList(vertex, num);
		if (array.Length == 0)
		{
			context.Error.SendTraceTag(8450457u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Could not find formula evaluation info for formula calculation for Site:{0}", context.SiteId);
			return;
		}
		BFS(array);
		Array.Sort(array);
		int num2 = array.Max((FormulaEvaluationInfo t) => t.EntityId) + 1;
		Guid[][] array2 = new Guid[num2][];
		Dictionary<int, HashSet<int>> entityFormulaFields = CreateEntityFormulaFieldsMap();
		int num3 = array.Length - 1;
		while (num3 >= 0 && array[num3].Order != -1)
		{
			Expression formula = array[num3].Formula;
			int entityId = array[num3].EntityId;
			int fieldId = array[num3].FieldId;
			if (formula == null && provider.GetRollupType(entityId, fieldId) == RollupType.None)
			{
				context.Error.SendTraceTag(8450458u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Skipping formula calculation for EntityId:{0}, FieldId:{1}", entityId, fieldId);
			}
			else
			{
				int numNodes = 0;
				if (array2[entityId] == null)
				{
					array2[entityId] = OrderFormulaNodes(provider.FormulaNodes(entityId), entityId, out numNodes);
				}
				numNodes = array2[entityId].Length;
				for (int num4 = 0; num4 < numNodes; num4++)
				{
					Guid guid = array2[entityId][num4];
					if (!provider.UsesFormula(entityId, guid, fieldId))
					{
						continue;
					}
					try
					{
						context.Error.SendTraceTag(8450459u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Evaluating formula calculation for EntityId:{0}, FieldId:{1}, NodeId:{2}", entityId, fieldId, guid);
						Evaluate(context, formula, entityId, fieldId, guid, entityFormulaFields);
					}
					catch (Exception ex)
					{
						if (context != null)
						{
							context.Error.SendTraceTag(929182061u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Formula Evaluation Failed! - skipping the evaluation - (" + ex.ToString() + ") -- FieldId = " + fieldId + " -- NodeId = " + guid.ToString(string.Empty, CultureInfo.InvariantCulture) + " -- Formula = " + PIIUtility.FormatForPIIScrub(formula));
						}
						else
						{
							ULS.SendTraceTag(8450460u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Formula Evaluation Failed! - skipping the evaluation - (" + ex.ToString() + ") -- FieldId = " + fieldId + " -- NodeId = " + guid.ToString(string.Empty, CultureInfo.InvariantCulture) + " -- Formula = " + PIIUtility.FormatForPIIScrub(formula));
						}
					}
				}
			}
			num3--;
		}
	}

	private Dictionary<int, HashSet<int>> CreateEntityFormulaFieldsMap()
	{
		Dictionary<int, HashSet<int>> dictionary = new Dictionary<int, HashSet<int>>();
		IEnumerable<int> enumerable = provider.EntityIds();
		if (enumerable != null)
		{
			foreach (int item in enumerable)
			{
				IEnumerable<int> enumerable2 = provider.FormulaFields(item, includeNonFormulaGIFields: false);
				if (enumerable2 != null)
				{
					dictionary.Add(item, new HashSet<int>(enumerable2));
				}
			}
		}
		return dictionary;
	}

	private Guid[] OrderFormulaNodes(IEnumerable<Guid> formulaNodes, int entityId, out int numNodes)
	{
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		numNodes = 0;
		foreach (Guid formulaNode in formulaNodes)
		{
			dictionary[formulaNode] = numNodes++;
		}
		Guid[] array = new Guid[numNodes];
		Guid[][] array2 = new Guid[numNodes][];
		int[] array3 = new int[numNodes];
		foreach (Guid formulaNode2 in formulaNodes)
		{
			int num = dictionary[formulaNode2];
			array3[num] = 0;
			array[num] = formulaNode2;
		}
		foreach (Guid formulaNode3 in formulaNodes)
		{
			int num2 = dictionary[formulaNode3];
			array2[num2] = provider.GetChildNodes(entityId, formulaNode3);
			Guid[] array4 = array2[num2];
			foreach (Guid key in array4)
			{
				array3[dictionary[key]]++;
			}
		}
		Queue<int> queue = new Queue<int>();
		for (int j = 0; j < numNodes; j++)
		{
			if (array3[j] == 0)
			{
				queue.Enqueue(j);
			}
		}
		int num3 = numNodes;
		Guid[] array5 = new Guid[numNodes];
		while (queue.Count > 0)
		{
			int num4 = queue.Dequeue();
			ref Guid reference = ref array5[--num3];
			reference = array[num4];
			Guid[] array6 = array2[num4];
			foreach (Guid key2 in array6)
			{
				int num5 = dictionary[key2];
				array3[num5]--;
				if (array3[num5] == 0)
				{
					queue.Enqueue(num5);
				}
			}
		}
		return array5;
	}

	public int[] GetFieldNamesInFormulas(int entityId)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		IEnumerable<int> enumerable = provider.FormulaFields(entityId);
		if (enumerable != null)
		{
			foreach (int item in enumerable)
			{
				Expression formula = provider.GetFormula(entityId, item);
				dictionary[item] = true;
				if (formula == null)
				{
					continue;
				}
				FieldExpression[] dependentFields = formula.GetDependentFields();
				if (dependentFields != null)
				{
					for (int i = 0; i < dependentFields.Length; i++)
					{
						dictionary[dependentFields[i].FieldInfo.FieldId] = true;
					}
				}
			}
		}
		int[] array = new int[dictionary.Count];
		dictionary.Keys.CopyTo(array, 0);
		return array;
	}

	private void Evaluate(IPlatformContext context, Expression formula, int entityId, int fieldId, Guid nodeId, Dictionary<int, HashSet<int>> entityFormulaFields)
	{
		bool flag = true;
		object result = null;
		try
		{
			if (!provider.IsSummaryNode(entityId, nodeId))
			{
				result = ((formula == null) ? provider.GetData(entityId, nodeId, fieldId) : formula.Evaluate(provider, nodeId));
			}
			else
			{
				flag = EvaluateSummaryNode(formula, entityId, nodeId, fieldId, out result);
			}
			if (flag && result != null && (fieldId & 0xE0000000u) == 0)
			{
				FieldType fieldType = provider.FormulaFieldType(entityId, fieldId);
				result = FormulaConvert.ConvertToFieldType(provider.TextConverter, result, fieldType);
			}
		}
		catch (Exception ex)
		{
			if (!(ex is DataException) && !(ex is InvalidCastException) && !(ex is IndexOutOfRangeException) && !(ex is InvalidOperationException) && !(ex is NotImplementedException) && !(ex is NullReferenceException) && !(ex is StackOverflowException) && !(ex is FormatException) && !(ex is ArithmeticException) && !(ex is ArgumentException))
			{
				context.Error.SendTraceTag(8450461u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Formula Evaluation Failed! - Throw: - (" + ex.ToString() + ") + -- FieldId = " + fieldId + " -- NodeId = " + nodeId.ToString(string.Empty, CultureInfo.InvariantCulture) + " -- Formula = " + PIIUtility.FormatForPIIScrub(formula));
				throw;
			}
			result = null;
			context.Error.SendTraceTag(964193896u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Formula Evaluation Failed! - trying to continue - (" + ex.ToString() + ") + -- FieldId = " + fieldId + " -- NodeId = " + nodeId.ToString(string.Empty, CultureInfo.InvariantCulture) + " -- Formula = " + PIIUtility.FormatForPIIScrub(formula));
		}
		if (!flag)
		{
			return;
		}
		if (IsNonFormulaGI(entityFormulaFields, entityId, fieldId, out var underlyingFieldId))
		{
			object data = provider.GetData(entityId, nodeId, underlyingFieldId);
			FieldType fieldType2 = provider.FormulaFieldType(entityId, fieldId);
			data = FormulaConvert.ConvertToFieldType(provider.TextConverter, data, fieldType2);
			if (data == null)
			{
				context.Error.SendTraceTag(8450462u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Null value found for EntityId:{0}, FieldId:{1}", entityId, fieldId);
			}
			provider.SetData(entityId, nodeId, underlyingFieldId, ConvertBadDateForSetData(data));
		}
		provider.SetData(entityId, nodeId, fieldId, ConvertBadDateForSetData(result));
	}

	private object ConvertBadDateForSetData(object result)
	{
		if (!(result is DateTime) || !((DateTime)result == WinConst.s_bad_date))
		{
			return result;
		}
		return null;
	}

	private static bool IsNonFormulaGI(Dictionary<int, HashSet<int>> entityFormulaFields, int entityId, int fieldId, out int underlyingFieldId)
	{
		if ((fieldId & 0xE0000000u) == 0)
		{
			underlyingFieldId = 0;
			return false;
		}
		underlyingFieldId = fieldId & 0x1FFFFFFF;
		return !IsFormula(entityFormulaFields, entityId, underlyingFieldId);
	}

	private static bool IsFormula(Dictionary<int, HashSet<int>> entityFormulaFields, int entityId, int fieldId)
	{
		if (entityFormulaFields.TryGetValue(entityId, out var value))
		{
			return value.Contains(fieldId);
		}
		return false;
	}

	private bool EvaluateSummaryNode(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		result = null;
		bool result2;
		switch (provider.GetRollupType(entityId, fieldId))
		{
		case RollupType.None:
			result2 = true;
			result = null;
			break;
		case RollupType.Formula:
			if (formula == null)
			{
				return false;
			}
			result = formula.Evaluate(provider, nodeId);
			result2 = true;
			break;
		case RollupType.Average:
			result2 = EvaluateSummaryAverage(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.AverageFirstSubLevel:
			result2 = EvaluateSummaryAverageFirstSubLevel(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.Maximum:
			result2 = EvaluateSummaryMaximum(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.Minimum:
			result2 = EvaluateSummaryMinimum(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.Sum:
			result2 = EvaluateSummarySum(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.And:
			result2 = EvaluateSummaryAnd(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.Or:
			result2 = EvaluateSummaryOr(formula, entityId, nodeId, fieldId, out result);
			break;
		case RollupType.CountAll:
			result2 = EvaluateSummaryCount(formula, entityId, nodeId, fieldId, countSummaries: true, countSubtasks: true, out result);
			break;
		case RollupType.CountFirstSublevel:
			result2 = EvaluateSummaryCount(formula, entityId, nodeId, fieldId, countSummaries: true, countSubtasks: false, out result);
			break;
		case RollupType.CountNonSummary:
			result2 = EvaluateSummaryCount(formula, entityId, nodeId, fieldId, countSummaries: false, countSubtasks: true, out result);
			break;
		default:
			throw new ArgumentException("Invalid rollup type for formula field.");
		}
		return result2;
	}

	private bool EvaluateSummarySum(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			result = provider.GetData(entityId, childNodes[0], fieldId);
			for (int i = 1; i < childNodes.Length; i++)
			{
				object data = provider.GetData(entityId, childNodes[i], fieldId);
				result = FormulaConvert.Add(provider.TextConverter, result, data);
			}
			return true;
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryAverage(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			int num = 0;
			object data = provider.GetData(entityId, childNodes[0], fieldId);
			int num2 = provider.GetNumDescendants(childNodes[0]);
			if (num2 == 0)
			{
				num2 = 1;
			}
			num += num2;
			data = FormulaConvert.Multiply(provider.TextConverter, data, num2);
			for (int i = 1; i < childNodes.Length; i++)
			{
				object data2 = provider.GetData(entityId, childNodes[i], fieldId);
				num2 = provider.GetNumDescendants(childNodes[i]);
				if (num2 == 0)
				{
					num2 = 1;
				}
				num += ((num2 == 0) ? 1 : num2);
				data2 = FormulaConvert.Multiply(provider.TextConverter, data2, num2);
				data = FormulaConvert.Add(provider.TextConverter, data, data2);
			}
			result = FormulaConvert.Divide(provider.TextConverter, data, num);
			return true;
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryAverageFirstSubLevel(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			object obj = provider.GetData(entityId, childNodes[0], fieldId);
			for (int i = 1; i < childNodes.Length; i++)
			{
				object data = provider.GetData(entityId, childNodes[i], fieldId);
				obj = FormulaConvert.Add(provider.TextConverter, obj, data);
			}
			result = FormulaConvert.Divide(provider.TextConverter, obj, childNodes.Length);
			return true;
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryMaximum(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			result = provider.GetData(entityId, childNodes[0], fieldId);
			for (int i = 1; i < childNodes.Length; i++)
			{
				object data = provider.GetData(entityId, childNodes[i], fieldId);
				object obj = FormulaConvert.FormulaGreater(provider.TextConverter, data, result);
				if (result == null || (obj != null && (bool)obj))
				{
					result = data;
				}
			}
			return true;
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryMinimum(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			result = provider.GetData(entityId, childNodes[0], fieldId);
			for (int i = 1; i < childNodes.Length; i++)
			{
				object data = provider.GetData(entityId, childNodes[i], fieldId);
				object obj = FormulaConvert.FormulaGreater(provider.TextConverter, result, data);
				if (obj != null && (bool)obj)
				{
					result = data;
				}
			}
			return true;
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryAnd(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			bool valid = true;
			result = provider.GetData(entityId, childNodes[0], fieldId);
			bool flag = FormulaConvert.ToFlag(provider.TextConverter, result, ref valid);
			int num = 1;
			while (valid && num < childNodes.Length)
			{
				result = provider.GetData(entityId, childNodes[num], fieldId);
				flag &= FormulaConvert.ToFlag(provider.TextConverter, result, ref valid);
				num++;
			}
			if (valid)
			{
				result = flag;
				return true;
			}
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryOr(Expression formula, int entityId, Guid nodeId, int fieldId, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			bool valid = true;
			result = provider.GetData(entityId, childNodes[0], fieldId);
			bool flag = FormulaConvert.ToFlag(provider.TextConverter, result, ref valid);
			int num = 1;
			while (valid && num < childNodes.Length)
			{
				result = provider.GetData(entityId, childNodes[num], fieldId);
				flag |= FormulaConvert.ToFlag(provider.TextConverter, result, ref valid);
				num++;
			}
			if (valid)
			{
				result = flag;
				return true;
			}
		}
		result = null;
		return false;
	}

	private bool EvaluateSummaryCount(Expression formula, int entityId, Guid nodeId, int fieldId, bool countSummaries, bool countSubtasks, out object result)
	{
		Guid[] childNodes = provider.GetChildNodes(entityId, nodeId);
		if (childNodes != null && childNodes.Length > 0)
		{
			bool valid = true;
			int num = 0;
			int num2 = 0;
			while (valid && num2 < childNodes.Length)
			{
				if (!provider.IsSummaryNode(entityId, childNodes[num2]))
				{
					num++;
				}
				else
				{
					if (countSubtasks)
					{
						result = provider.GetData(entityId, childNodes[num2], fieldId);
						int num3 = FormulaConvert.ToInt32(provider.TextConverter, result, ref valid);
						if (valid)
						{
							num += num3;
						}
					}
					if (countSummaries)
					{
						num++;
					}
				}
				num2++;
			}
			if (valid)
			{
				result = num;
				return true;
			}
		}
		result = null;
		return false;
	}

	private int NumberVertices(Dictionary<FieldInfo, int> vertex)
	{
		int num = 0;
		IEnumerable<int> enumerable = provider.EntityIds();
		if (enumerable != null)
		{
			foreach (int item in enumerable)
			{
				IEnumerable<int> enumerable2 = provider.FormulaFields(item);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (int item2 in enumerable2)
				{
					vertex[new FieldInfo(item, item2, null)] = num;
					num++;
				}
			}
		}
		return num;
	}

	private FormulaEvaluationInfo[] CreateAdjacencyList(Dictionary<FieldInfo, int> vertex, int formulaFieldCount)
	{
		FormulaEvaluationInfo[] array = new FormulaEvaluationInfo[formulaFieldCount];
		formulaFieldCount = 0;
		IEnumerable<int> enumerable = provider.EntityIds();
		if (enumerable != null)
		{
			foreach (int item in enumerable)
			{
				IEnumerable<int> enumerable2 = provider.FormulaFields(item);
				if (enumerable2 == null)
				{
					continue;
				}
				foreach (int item2 in enumerable2)
				{
					Expression formula = provider.GetFormula(item, item2);
					int[] array2;
					if (formula == null)
					{
						ULS.SendTraceTag(8450463u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Null formula found in the formula evaluation for EntityId:{0}, FieldId:{1}.", item, item2);
						array2 = new int[0];
					}
					else
					{
						FieldExpression[] dependentFields = formula.GetDependentFields();
						if (dependentFields.Length > 0)
						{
							int num = 0;
							for (int i = 0; i < dependentFields.Length; i++)
							{
								if (vertex.ContainsKey(dependentFields[i].FieldInfo))
								{
									num++;
								}
							}
							if ((long)(0x20000000uL & (ulong)item2) > 0L || (long)(0x40000000uL & (ulong)item2) > 0L)
							{
								num++;
							}
							array2 = new int[num];
							num = 0;
							for (int j = 0; j < dependentFields.Length; j++)
							{
								if (vertex.ContainsKey(dependentFields[j].FieldInfo))
								{
									array2[num++] = vertex[dependentFields[j].FieldInfo];
								}
							}
							if ((long)(0x40000000uL & (ulong)item2) > 0L)
							{
								int id = (item2 & -1073741825) | int.MinValue;
								FieldInfo key = new FieldInfo(item, id, null);
								if (vertex.TryGetValue(key, out var value))
								{
									array2[num++] = value;
								}
							}
							else if ((long)(0x20000000uL & (ulong)item2) > 0L)
							{
								int id2 = (item2 & -536870913) | 0x40000000;
								FieldInfo key2 = new FieldInfo(item, id2, null);
								if (vertex.TryGetValue(key2, out var value2))
								{
									array2[num++] = value2;
								}
							}
						}
						else
						{
							array2 = new int[0];
						}
					}
					ref FormulaEvaluationInfo reference = ref array[formulaFieldCount++];
					reference = new FormulaEvaluationInfo(item, item2, formula, array2);
				}
			}
		}
		return array;
	}

	private static void BFS(FormulaEvaluationInfo[] adjacencyList)
	{
		if (adjacencyList == null || adjacencyList.Length == 0)
		{
			return;
		}
		for (int i = 0; i < adjacencyList.Length; i++)
		{
			adjacencyList[i].Visited = 0;
			adjacencyList[i].Order = -1;
			adjacencyList[i].numAntecessors = 0;
		}
		for (int j = 0; j < adjacencyList.Length; j++)
		{
			for (int k = 0; k < adjacencyList[j].Successors.Length; k++)
			{
				int num = adjacencyList[j].Successors[k];
				adjacencyList[num].numAntecessors++;
			}
		}
		Queue<int> queue = new Queue<int>();
		for (int l = 0; l < adjacencyList.Length; l++)
		{
			if (adjacencyList[l].numAntecessors == 0)
			{
				queue.Enqueue(l);
			}
		}
		int num2 = 0;
		while (queue.Count > 0)
		{
			int num3 = queue.Dequeue();
			adjacencyList[num3].Order = num2++;
			for (int m = 0; m < adjacencyList[num3].Successors.Length; m++)
			{
				int num4 = adjacencyList[num3].Successors[m];
				adjacencyList[num4].numAntecessors--;
				if (adjacencyList[num4].numAntecessors == 0)
				{
					queue.Enqueue(num4);
				}
			}
		}
		if (num2 < adjacencyList.Length)
		{
			ULS.SendTraceTag(8450464u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Cycle found in calculating adjacency list while getting the formula evaluation info");
		}
	}
}
