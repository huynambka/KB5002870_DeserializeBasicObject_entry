using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators.Utilities;

public static class OperatorExtensions
{
	private static Dictionary<Type, List<Pair<string, Type>>> propertyCache = new Dictionary<Type, List<Pair<string, Type>>>();

	public static IEnumerable<OperatorBase> GetPredecessors(this OperatorBase op)
	{
		return op.Inputs.Select((Edge edge1) => edge1.Source);
	}

	public static IEnumerable<OperatorBase> GetSuccessors(this OperatorBase op)
	{
		return op.Outputs.Select((Edge edge1) => edge1.Target);
	}

	public static bool SetProperty(this object op, string name, string value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (op == null)
		{
			throw new ArgumentNullException("op", "Engine operator may not be null setting its properties");
		}
		Type type = op.GetType();
		PropertyInfo propertyInfo = OperatorPropertyUtils.FindPropertyInfo(type, name);
		if (propertyInfo != null)
		{
			try
			{
				return SetValue(op, propertyInfo, value);
			}
			catch (ArgumentException)
			{
			}
		}
		return false;
	}

	private static bool SetValue(object op, PropertyInfo propertyInfo, string value)
	{
		if (propertyInfo.PropertyType == typeof(string))
		{
			propertyInfo.SetValue(op, value, null);
		}
		else if (propertyInfo.PropertyType == typeof(char?))
		{
			char? c = (string.IsNullOrEmpty(value) ? ((char?)null) : new char?(value[0]));
			propertyInfo.SetValue(op, c, null);
		}
		else if (propertyInfo.PropertyType == typeof(bool))
		{
			if (!bool.TryParse(value, out var result))
			{
				result = false;
			}
			propertyInfo.SetValue(op, result, null);
		}
		else if (propertyInfo.PropertyType == typeof(int))
		{
			if (!int.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var result2))
			{
				result2 = 0;
			}
			propertyInfo.SetValue(op, result2, null);
		}
		else
		{
			if (!propertyInfo.PropertyType.IsEnum && !OperatorPropertyUtils.IsNullableEnum(propertyInfo.PropertyType))
			{
				return false;
			}
			object value2 = OperatorPropertyUtils.ParseEnum(value, propertyInfo.PropertyType);
			propertyInfo.SetValue(op, value2, null);
		}
		return true;
	}

	[Obsolete("Stop using at once, and use NamedPlugIn.PropertyToString() instead")]
	public static string GetProperty(this OperatorBase op, string name)
	{
		return op.GetNullableProperty(name) ?? string.Empty;
	}

	[Obsolete("Stop using at once, and use NamedPlugIn.PropertyToString() instead")]
	public static string GetNullableProperty(this OperatorBase op, string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (op == null)
		{
			throw new ArgumentNullException("op", "Engine operator may not be null getting its properties");
		}
		Type type = op.GetType();
		PropertyInfo propertyInfo = OperatorPropertyUtils.FindPropertyInfo(type, name);
		if (propertyInfo != null)
		{
			object value = propertyInfo.GetValue(op, null);
			if (value == null)
			{
				return null;
			}
			if (propertyInfo.PropertyType != typeof(char?) || ' ' != (char?)value)
			{
				return value.ToString();
			}
		}
		return null;
	}

	public static IEnumerable<Pair<string, Type>> GetProperties(this OperatorBase op)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		lock (propertyCache)
		{
			if (propertyCache.TryGetValue(op.GetType(), out var value))
			{
				return value;
			}
			value = new List<Pair<string, Type>>();
			PropertyInfo[] properties = op.GetType().GetProperties();
			PropertyInfo[] array = properties;
			foreach (PropertyInfo propertyInfo in array)
			{
				object[] customAttributes = propertyInfo.GetCustomAttributes(inherit: true);
				object[] array2 = customAttributes;
				foreach (object obj in array2)
				{
					if (obj is PropertyAttribute { Name: var name })
					{
						Type propertyType = propertyInfo.PropertyType;
						value.Add(Pair.Of<string, Type>(name, propertyType));
					}
				}
			}
			propertyCache[op.GetType()] = value;
			return value;
		}
	}

	private static bool NamespaceEquals(string firstNamespace, string secondNamespace)
	{
		if (firstNamespace == null && secondNamespace == null)
		{
			return true;
		}
		return firstNamespace?.Equals(secondNamespace) ?? false;
	}

	private static bool NamespaceEquals(OperatorBase op, string labelNamespace)
	{
		return NamespaceEquals(op.LabelNamespace, labelNamespace);
	}

	private static bool NamespaceEquals(OperatorBase first, OperatorBase second)
	{
		return NamespaceEquals(first.LabelNamespace, second.LabelNamespace);
	}

	private static OperatorBase GetUpstreamOperatorRecursive(OperatorBase root, string label, string labelNamespace, HashSet<OperatorBase> visited)
	{
		if (visited.Contains(root))
		{
			return null;
		}
		visited.Add(root);
		if (root.Label != null && root.Label.Equals(label) && NamespaceEquals(root, labelNamespace))
		{
			return root;
		}
		foreach (OperatorBase predecessor in root.GetPredecessors())
		{
			OperatorBase upstreamOperatorRecursive = GetUpstreamOperatorRecursive(predecessor, label, labelNamespace, visited);
			if (upstreamOperatorRecursive != null)
			{
				return upstreamOperatorRecursive;
			}
		}
		return null;
	}

	private static OperatorBase GetUpstreamOperatorRecursive(OperatorBase root, OperatorBase upstreamOp, HashSet<OperatorBase> visited)
	{
		if (visited.Contains(root))
		{
			return null;
		}
		visited.Add(root);
		if (root == upstreamOp)
		{
			return root;
		}
		foreach (OperatorBase predecessor in root.GetPredecessors())
		{
			OperatorBase upstreamOperatorRecursive = GetUpstreamOperatorRecursive(predecessor, upstreamOp, visited);
			if (upstreamOperatorRecursive != null)
			{
				return upstreamOperatorRecursive;
			}
		}
		return null;
	}

	public static int GetOutputPositionForDownstream(this OperatorBase op, string label, string labelNamespace)
	{
		int num = -1;
		int num2 = 0;
		foreach (OperatorBase successor in op.GetSuccessors())
		{
			OperatorBase operatorBase = ((!label.Equals(successor.Label) || !NamespaceEquals(successor, labelNamespace)) ? successor.GetDownstreamOperators((OperatorBase o) => NamespaceEquals(o, labelNamespace) && label.Equals(o.Label)).FirstOrDefault() : successor);
			if (operatorBase != null)
			{
				if (num >= 0)
				{
					throw new OperatorGraphException($"Cannot uniquely decide the output edge that leads to {label} from {op.FullLabel}.");
				}
				num = num2;
			}
			num2++;
		}
		return num;
	}

	public static int GetOutputPositionForDownstream(this OperatorBase op, OperatorBase downstream)
	{
		int num = -1;
		int num2 = 0;
		foreach (OperatorBase successor in op.GetSuccessors())
		{
			OperatorBase operatorBase = ((successor != downstream) ? successor.GetDownstreamOperators((OperatorBase o) => o == downstream).FirstOrDefault() : successor);
			if (operatorBase != null)
			{
				if (num >= 0)
				{
					throw new OperatorGraphException($"Cannot uniquely decide the output edge that leads to {downstream.FullLabel} from {op.FullLabel}.");
				}
				num = num2;
			}
			num2++;
		}
		return num;
	}

	public static int GetOutputPositionForDownstream(this OperatorBase op, string label)
	{
		int outputPositionForDownstream = op.GetOutputPositionForDownstream(label, op.LabelNamespace);
		if (outputPositionForDownstream == -1)
		{
			IEnumerable<OperatorBase> downstreamOperators = op.GetDownstreamOperators((OperatorBase o) => o.FullLabel != null && o.FullLabel.Equals(label));
			if (downstreamOperators.Count() == 0)
			{
				return -1;
			}
			if (downstreamOperators.Count() > 1)
			{
				return -2;
			}
			return op.GetOutputPositionForDownstream(downstreamOperators.First());
		}
		return outputPositionForDownstream;
	}

	public static OperatorGraph CreateDuplicateGraph(this OperatorBase fromOperator)
	{
		OperatorFlow operatorFlow = new OperatorFlow();
		CreateDuplicateGraph(fromOperator, operatorFlow);
		return operatorFlow;
	}

	private static void CreateDuplicateGraph(OperatorBase current, OperatorFlow targetFlow)
	{
		if (targetFlow.GetOperator(current.Label, current.LabelNamespace) != null)
		{
			return;
		}
		OperatorBase operatorBase = current.Duplicate();
		targetFlow.AddOperator(operatorBase);
		foreach (OperatorBase predecessor in current.GetPredecessors())
		{
			CreateDuplicateGraph(predecessor, targetFlow);
			targetFlow.AddPredecessor(operatorBase, targetFlow.GetOperator(predecessor.Label, predecessor.LabelNamespace));
		}
		foreach (OperatorBase successor in current.GetSuccessors())
		{
			CreateDuplicateGraph(successor, targetFlow);
		}
	}

	public static IEnumerable<OperatorBase> GetDownstreamOperators(this OperatorBase fromOperator, Predicate<OperatorBase> predicate)
	{
		return fromOperator.GetDownstreamOperators(predicate, traverseInputs: false);
	}

	public static IEnumerable<OperatorBase> GetDownstreamOperators(this OperatorBase fromOperator, Predicate<OperatorBase> predicate, bool traverseInputs)
	{
		if (predicate == null)
		{
			throw new ArgumentNullException("predicate");
		}
		HashSet<OperatorBase> visited = new HashSet<OperatorBase>();
		foreach (OperatorBase successor in fromOperator.GetSuccessors())
		{
			foreach (OperatorBase item in successor.GetDownstreamOperatorsRecursive(fromOperator, predicate, visited, traverseInputs))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<OperatorBase> GetDownstreamOperatorsRecursive(this OperatorBase fromOperator, OperatorBase start, Predicate<OperatorBase> predicate, HashSet<OperatorBase> visited, bool traverseInputs)
	{
		if (visited.Contains(fromOperator))
		{
			yield break;
		}
		visited.Add(fromOperator);
		if (predicate(fromOperator))
		{
			yield return fromOperator;
		}
		foreach (OperatorBase successor in fromOperator.GetSuccessors())
		{
			foreach (OperatorBase item in successor.GetDownstreamOperatorsRecursive(start, predicate, visited, traverseInputs))
			{
				yield return item;
			}
		}
		if (!traverseInputs)
		{
			yield break;
		}
		foreach (OperatorBase predecessor in fromOperator.GetPredecessors())
		{
			if (predecessor == start)
			{
				continue;
			}
			foreach (OperatorBase item2 in predecessor.GetDownstreamOperatorsRecursive(start, predicate, visited, traverseInputs: true))
			{
				yield return item2;
			}
		}
	}

	public static IEnumerable<OperatorBase> GetUpstreamOperators(this OperatorBase fromOperator, Predicate<OperatorBase> predicate)
	{
		return fromOperator.GetUpstreamOperators(predicate, traverseOutputs: false);
	}

	public static IEnumerable<OperatorBase> GetUpstreamOperators(this OperatorBase fromOperator, Predicate<OperatorBase> predicate, bool traverseOutputs)
	{
		if (predicate == null)
		{
			throw new ArgumentNullException("predicate");
		}
		HashSet<OperatorBase> visited = new HashSet<OperatorBase>();
		foreach (OperatorBase predecessor in fromOperator.GetPredecessors())
		{
			foreach (OperatorBase item in predecessor.GetUpstreamOperatorsRecursive(fromOperator, predicate, visited, traverseOutputs))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<OperatorBase> GetUpstreamOperatorsRecursive(this OperatorBase fromOperator, OperatorBase start, Predicate<OperatorBase> predicate, HashSet<OperatorBase> visited, bool traverseOutputs)
	{
		if (visited.Contains(fromOperator))
		{
			yield break;
		}
		visited.Add(fromOperator);
		if (predicate(fromOperator))
		{
			yield return fromOperator;
		}
		foreach (OperatorBase predecessor in fromOperator.GetPredecessors())
		{
			foreach (OperatorBase item in predecessor.GetUpstreamOperatorsRecursive(start, predicate, visited, traverseOutputs))
			{
				yield return item;
			}
		}
		if (!traverseOutputs)
		{
			yield break;
		}
		foreach (OperatorBase successor in fromOperator.GetSuccessors())
		{
			if (successor == start)
			{
				continue;
			}
			foreach (OperatorBase item2 in successor.GetUpstreamOperatorsRecursive(start, predicate, visited, traverseOutputs: true))
			{
				yield return item2;
			}
		}
	}

	public static int GetInputPositionForUpstream(this OperatorBase op, OperatorBase upstreamOp)
	{
		int num = -1;
		int num2 = 0;
		foreach (OperatorBase predecessor in op.GetPredecessors())
		{
			HashSet<OperatorBase> visited = new HashSet<OperatorBase>();
			OperatorBase upstreamOperatorRecursive = GetUpstreamOperatorRecursive(predecessor, upstreamOp, visited);
			if (upstreamOperatorRecursive != null)
			{
				if (num != -1)
				{
					return -2;
				}
				num = num2;
			}
			num2++;
		}
		return num;
	}

	public static int GetInputPositionForUpstream(this OperatorBase op, string upstreamLabel)
	{
		int num = -1;
		int num2 = 0;
		foreach (OperatorBase predecessor in op.GetPredecessors())
		{
			HashSet<OperatorBase> visited = new HashSet<OperatorBase>();
			OperatorBase upstreamOperatorRecursive = GetUpstreamOperatorRecursive(predecessor, upstreamLabel, op.LabelNamespace, visited);
			if (upstreamOperatorRecursive != null)
			{
				if (num != -1)
				{
					return -2;
				}
				num = num2;
			}
			num2++;
		}
		if (num == -1)
		{
			IEnumerable<OperatorBase> upstreamOperators = op.GetUpstreamOperators((OperatorBase o) => o.FullLabel != null && o.FullLabel.Equals(upstreamLabel));
			if (upstreamOperators.Count() == 0)
			{
				return -1;
			}
			if (upstreamOperators.Count() > 1)
			{
				return -2;
			}
			return op.GetInputPositionForUpstream(upstreamOperators.First());
		}
		return num;
	}

	public static int GetInputPositionOfPredecessor(this OperatorBase op, OperatorBase predecessor)
	{
		for (int i = 0; i < op.InputCount; i++)
		{
			if (predecessor == op.GetPredecessor(i))
			{
				return i;
			}
		}
		return -1;
	}

	public static string PrettyPrintOperatorSubgraph(this OperatorBase op)
	{
		StringBuilder stringBuilder = new StringBuilder();
		PrettyPrintRecursive(op, stringBuilder, 0);
		return stringBuilder.ToString();
	}

	private static void PrettyPrintRecursive(OperatorBase op, StringBuilder sb, int level)
	{
		for (int i = 0; i < level; i++)
		{
			sb.Append(" ");
		}
		sb.AppendLine(op.ToString());
		foreach (OperatorBase item in op.Inputs.Select((Edge e) => e.Source))
		{
			PrettyPrintRecursive(item, sb, level + 1);
		}
	}

	public static bool AllInputsAreErrorEdges(this OperatorBase op)
	{
		if (op.InputCount == 0)
		{
			return false;
		}
		return op.Inputs.All(AllInputsAreErrorEdges);
	}

	private static bool AllInputsAreErrorEdges(Edge input)
	{
		if (!string.IsNullOrEmpty(input.Source.ErrorTarget) && input.Source.ErrorTarget.Equals(input.Target.Label))
		{
			return true;
		}
		if (input.Source.InputCount == 0)
		{
			return false;
		}
		return input.Source.AllInputsAreErrorEdges();
	}
}
